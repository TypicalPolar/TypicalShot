/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom, Francis Noel
 * 
 * For more information see: https://getgreenshot.org/
 * The Greenshot project is hosted on GitHub https://github.com/greenshot/greenshot
 * 
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// A project of T3 Code
/// </summary>
public sealed class T3Project
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string WorkspaceRoot { get; set; }

    /// <summary>
    /// The name of the computer it is on, null: this one
    /// </summary>
    public string Computer { get; set; }

    /// <summary>
    /// The header of the group in the list
    /// </summary>
    public override string ToString() => Computer == null ? Title : $"{Title} ({Computer})";
}

/// <summary>
/// Where a capture can go: a thread, or a new thread in a project
/// </summary>
public sealed class T3Target
{
    public string EnvironmentId { get; set; }
    public T3Project Project { get; set; }

    /// <summary>
    /// null for a new thread
    /// </summary>
    public string ThreadId { get; set; }
    public string Title { get; set; }
    public string Status { get; set; }
    public bool IsSettled { get; set; }
    public DateTimeOffset LastActivity { get; set; }

    public bool IsNewThread => ThreadId == null;

    /// <summary>
    /// For a new thread on another computer: the thread of the same project from which T3 Code starts it, null: not needed
    /// </summary>
    public T3Target StartFrom { get; set; }

    /// <summary>
    /// Remembered in the configuration. Projects of two computers can have the same id
    /// </summary>
    public string Key => !IsNewThread ? ThreadId : StartFrom == null ? "project:" + Project.Id : $"project:{EnvironmentId}:{Project.Id}";

    /// <summary>
    /// Opens the thread in the T3 Code app
    /// </summary>
    public string Link => IsNewThread ? null : $"t3code://threads/{Uri.EscapeDataString(EnvironmentId)}/{Uri.EscapeDataString(ThreadId)}";

    /// <summary>
    /// Is this what the T3 Code window shows? A new thread is a draft there until its first message is sent.
    /// </summary>
    /// <param name="address">the address of the page, e.g. t3code://app/#/environment/thread</param>
    public bool IsShownAt(string address)
    {
        int route = address?.IndexOf("#/", StringComparison.Ordinal) ?? -1;
        if (route < 0)
        {
            return false;
        }

        var parts = address.Substring(route + 2).Split('?')[0].Split('/').Select(Uri.UnescapeDataString).ToArray();
        return parts.Length >= 2 && (IsNewThread ? parts[0] == "draft" : parts[0] == EnvironmentId && parts[1] == ThreadId);
    }

    /// <summary>
    /// The targets in the thread list of the T3 Code server: per project a new thread first, then its threads. The projects and
    /// the threads with the latest activity come first; archived threads and the ones of sub agents are left out.
    /// </summary>
    /// <param name="json">the answer of the server</param>
    /// <param name="environmentId">the id of its computer</param>
    /// <param name="computer">the name of another computer, null: this one. T3 Code can't be told from outside to start a new thread
    /// on another computer, only from a thread of the project: a project there without threads isn't listed.</param>
    public static IReadOnlyList<T3Target> Parse(string json, string environmentId, string computer = null)
    {
        using var document = JsonDocument.Parse(json);
        var projects = document.RootElement.GetProperty("projects").EnumerateArray()
            .Where(project => !HasValue(project, "archivedAt") && !HasValue(project, "deletedAt"))
            .Select(project => new T3Project { Id = Text(project, "id"), Title = Text(project, "title"), WorkspaceRoot = Text(project, "workspaceRoot"), Computer = computer })
            .ToDictionary(project => project.Id);

        var threads = document.RootElement.GetProperty("threads").EnumerateArray()
            .Where(thread => !HasValue(thread, "archivedAt") && !HasValue(thread, "deletedAt") && !IsSubAgent(thread))
            .Where(thread => projects.ContainsKey(Text(thread, "projectId") ?? ""))
            .Select(thread => new T3Target
            {
                EnvironmentId = environmentId,
                Project = projects[Text(thread, "projectId")],
                ThreadId = Text(thread, "id"),
                Title = Text(thread, "title"),
                Status = Text(thread, "status"),
                IsSettled = HasValue(thread, "settledAt"),
                LastActivity = Date(thread, "latestUserMessageAt") ?? Date(thread, "updatedAt") ?? default
            })
            .ToLookup(thread => thread.Project);

        return projects.Values
            .OrderByDescending(project => threads[project].Select(thread => thread.LastActivity).DefaultIfEmpty().Max())
            .SelectMany(project => WithNewThread(project, threads[project].OrderByDescending(thread => thread.LastActivity).ToList()))
            .ToList();

        IEnumerable<T3Target> WithNewThread(T3Project project, IReadOnlyList<T3Target> own)
        {
            var newThread = new T3Target { EnvironmentId = environmentId, Project = project, StartFrom = computer == null ? null : own.FirstOrDefault() };
            return computer == null || newThread.StartFrom != null ? new[] { newThread }.Concat(own) : own;
        }
    }

    private static bool IsSubAgent(JsonElement thread) =>
        thread.TryGetProperty("lineage", out var lineage) && lineage.ValueKind == JsonValueKind.Object && Text(lineage, "relationshipToParent") == "subagent";

    private static bool HasValue(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null;

    private static string Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static DateTimeOffset? Date(JsonElement element, string name) =>
        DateTimeOffset.TryParse(Text(element, name), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var date) ? date : null;
}
