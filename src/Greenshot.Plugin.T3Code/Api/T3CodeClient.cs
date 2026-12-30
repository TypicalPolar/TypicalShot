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
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Dapplo.Windows.Input.Enums;
using Greenshot.Base.Core;
using Greenshot.Base.Http;
using Greenshot.Base.Languages;
using Greenshot.Base.Threading;
using log4net;

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// Talks to the T3 Code which runs on this computer: its server lists the threads, the t3 command it installs gives the key for
/// that (which can only read) and opens a project. Nothing here sends a message to an agent.
/// </summary>
public sealed class T3CodeClient
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(T3CodeClient));
    internal const string ThreadsPath = "/api/orchestration/shell?omitIdleSubagents=1&compactShell=1";
    private static readonly TimeSpan KeyLifetime = TimeSpan.FromMinutes(30);
    private readonly string _home;
    private readonly T3Computers _computers;
    private string _key;
    private DateTime _keyExpires;

    public T3CodeClient(string home = null, T3Computers computers = null)
    {
        _computers = computers;
        _home = home ?? Environment.GetEnvironmentVariable("T3CODE_HOME");
        if (string.IsNullOrWhiteSpace(_home))
        {
            _home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".t3");
        }
    }

    private static IT3CodeLanguage Language => Texts.Get<IT3CodeLanguage>();

    /// <summary>
    /// The threads of this and the paired computers. One which doesn't answer doesn't keep the others from being listed.
    /// </summary>
    /// <exception cref="InvalidOperationException">there is nothing to list, the message says why</exception>
    public async Task<T3TargetList> GetTargetsAsync(CancellationToken cancellationToken)
    {
        var computers = _computers?.All ?? Array.Empty<T3Computer>();
        var answers = await Task.WhenAll(new[] { TryAsync(GetLocalTargetsAsync(cancellationToken)) }
            .Concat(computers.Select(computer => TryAsync(GetTargetsAsync(computer, cancellationToken))))).ConfigureAwait(false);
        // The own computer can be paired by accident, or the configuration was copied to it: its threads only once
        string local = answers[0].Targets.FirstOrDefault()?.EnvironmentId;
        var targets = answers.Where((_, index) => index == 0 || computers[index - 1].EnvironmentId != local).SelectMany(answer => answer.Targets);
        string problem = string.Join(Environment.NewLine, answers.Select(answer => answer.Problem).Where(text => text != null));
        var list = new T3TargetList(targets, problem);
        return list.Targets.Count > 0 || list.Problem == null ? list : throw new InvalidOperationException(list.Problem);
    }

    private static async Task<(IReadOnlyList<T3Target> Targets, string Problem)> TryAsync(Task<IReadOnlyList<T3Target>> work)
    {
        try
        {
            return (await work.ConfigureAwait(false), null);
        }
        catch (InvalidOperationException exception)
        {
            return (Array.Empty<T3Target>(), exception.Message);
        }
    }

    private async Task<IReadOnlyList<T3Target>> GetTargetsAsync(T3Computer computer, CancellationToken cancellationToken)
    {
        string threads = await _computers.GetThreadsAsync(computer, cancellationToken).ConfigureAwait(false);
        try
        {
            return T3Target.Parse(threads, computer.EnvironmentId, computer.Name);
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException)
        {
            throw new InvalidOperationException(string.Format(Language.Failed, exception.Message), exception);
        }
    }

    private async Task<IReadOnlyList<T3Target>> GetLocalTargetsAsync(CancellationToken cancellationToken)
    {
        var server = GetServer();
        try
        {
            string environment = await GetAsync(server, "/.well-known/t3/environment", cancellationToken).ConfigureAwait(false);
            string threads = await GetAsync(server, ThreadsPath, cancellationToken).ConfigureAwait(false);
            using var document = JsonDocument.Parse(environment);
            return T3Target.Parse(threads, document.RootElement.GetProperty("environmentId").GetString());
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException or HttpRequestException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException(string.Format(Language.Failed, exception.Message), exception);
        }
    }

    /// <summary>
    /// Show the thread, or a new thread of the project, in the T3 Code app. For a new thread on another computer this shows the
    /// thread to start it from, <see cref="T3CodeComposer"/> does the rest.
    /// </summary>
    public async Task OpenAsync(T3Target target, CancellationToken cancellationToken)
    {
        if (target.IsNewThread && target.StartFrom == null)
        {
            // Returns when the app shows the new thread. The path can't end with a backslash, that would escape the quote
            await RunAsync($"app \"{target.Project.WorkspaceRoot.TrimEnd('\\')}\"", cancellationToken).ConfigureAwait(false);
            return;
        }

        using var process = Process.Start(new ProcessStartInfo((target.StartFrom ?? target).Link) { UseShellExecute = true });
    }

    /// <summary>
    /// The keys which start a new thread in the project of the shown thread, the user can change them in T3 Code
    /// </summary>
    internal VirtualKeyCode[] GetNewThreadKeys()
    {
        try
        {
            using var bindings = JsonDocument.Parse(File.ReadAllText(Path.Combine(_home, "userdata", "keybindings.json")));
            // The last one counts
            var keys = bindings.RootElement.EnumerateArray()
                .Where(binding => binding.GetProperty("command").GetString() == "chat.newLocal")
                .Select(binding => ParseKeys(binding.GetProperty("key").GetString()))
                .LastOrDefault(parsed => parsed != null);
            if (keys != null)
            {
                return keys;
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            Log.Warn("The keyboard shortcuts of T3 Code can't be read, its default is used.", exception);
        }

        return ParseKeys("mod+shift+n");
    }

    /// <returns>null for keys which aren't a letter or digit with Ctrl or Alt</returns>
    private static VirtualKeyCode[] ParseKeys(string text)
    {
        var parts = (text ?? "").ToLowerInvariant().Split('+');
        string key = parts[parts.Length - 1];
        var modifiers = parts.Take(parts.Length - 1).Select(part => part switch
        {
            "mod" or "ctrl" or "control" => VirtualKeyCode.Control,
            "shift" => VirtualKeyCode.Shift,
            "alt" => VirtualKeyCode.Menu,
            _ => VirtualKeyCode.None
        }).ToList();
        bool valid = key.Length == 1 && key[0] is (>= 'a' and <= 'z') or (>= '0' and <= '9') && !modifiers.Contains(VirtualKeyCode.None)
            && (modifiers.Contains(VirtualKeyCode.Control) || modifiers.Contains(VirtualKeyCode.Menu));
        // The codes of letters and digits are those of the capital letters and digits
        return valid ? modifiers.Append((VirtualKeyCode)char.ToUpperInvariant(key[0])).ToArray() : null;
    }

    /// <summary>
    /// The address the running server wrote to its data folder. Only this computer: the key is sent there.
    /// </summary>
    internal Uri GetServer()
    {
        try
        {
            using var runtime = JsonDocument.Parse(File.ReadAllText(Path.Combine(_home, "userdata", "server-runtime.json")));
            var server = new Uri(runtime.RootElement.GetProperty("origin").GetString());
            using var process = Process.GetProcessById(runtime.RootElement.GetProperty("pid").GetInt32());
            if (server.IsLoopback)
            {
                return server;
            }
        }
        catch (Exception exception)
        {
            // No file, or the process of it ended
            throw new InvalidOperationException(Language.NotRunning, exception);
        }

        throw new InvalidOperationException(Language.NotRunning);
    }

    private async Task<string> GetAsync(Uri server, string path, CancellationToken cancellationToken)
    {
        for (bool retried = false;; retried = true)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, new Uri(server, path));
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + await GetKeyAsync(cancellationToken).ConfigureAwait(false));
            request.Headers.TryAddWithoutValidation("x-t3-orchestration-protocol", "2");
            var result = await HttpService.Current.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (result.StatusCode != HttpStatusCode.Unauthorized || retried)
            {
                return result.EnsureSuccess().Content;
            }

            // Revoked in T3 Code
            _key = null;
        }
    }

    /// <summary>
    /// A key which can only read the threads. It stays in memory and expires by itself.
    /// </summary>
    private async Task<string> GetKeyAsync(CancellationToken cancellationToken)
    {
        if (_key == null || DateTime.UtcNow > _keyExpires)
        {
            _keyExpires = DateTime.UtcNow + KeyLifetime - TimeSpan.FromMinutes(1);
            _key = (await RunAsync($"auth session issue --scope orchestration:read --ttl {KeyLifetime.TotalMinutes:0}m --label TypicalShot --token-only", cancellationToken).ConfigureAwait(false)).Trim();
        }

        return _key;
    }

    /// <summary>
    /// Run the t3 command of the app. Its output can be a key: it isn't logged.
    /// </summary>
    private async Task<string> RunAsync(string arguments, CancellationToken cancellationToken)
    {
        string command = Path.Combine(_home, "bin", "t3.cmd");
        if (!File.Exists(command))
        {
            throw new InvalidOperationException(string.Format(Language.Failed, command));
        }

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo(command, arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            },
            EnableRaisingEvents = true
        };
        var exited = Tcs.Create<bool>();
        process.Exited += (_, _) => exited.TrySetResult(true);
        process.Start();
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(20));
        using (timeout.Token.Register(() => exited.TrySetCanceled()))
        {
            try
            {
                await exited.Task.ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new InvalidOperationException(string.Format(Language.Failed, "t3 " + arguments.Split(' ')[0]));
            }
        }

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(string.Format(Language.Failed, (await error.ConfigureAwait(false)).Trim()));
        }

        return await output.ConfigureAwait(false);
    }
}
