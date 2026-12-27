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
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Greenshot.Base.Core;
using Greenshot.Base.Http;
using Greenshot.Base.Languages;
using Greenshot.Base.Threading;

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// Talks to the T3 Code which runs on this computer: its server lists the threads, the t3 command it installs gives the key for
/// that (which can only read) and opens a project. Nothing here sends a message to an agent.
/// </summary>
public sealed class T3CodeClient
{
    private static readonly TimeSpan KeyLifetime = TimeSpan.FromMinutes(30);
    private readonly string _home;
    private string _key;
    private DateTime _keyExpires;

    public T3CodeClient(string home = null)
    {
        _home = home ?? Environment.GetEnvironmentVariable("T3CODE_HOME");
        if (string.IsNullOrWhiteSpace(_home))
        {
            _home = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".t3");
        }
    }

    private static IT3CodeLanguage Language => Texts.Get<IT3CodeLanguage>();

    /// <summary>
    /// The threads and, per project, a new thread
    /// </summary>
    public async Task<IReadOnlyList<T3Target>> GetTargetsAsync(CancellationToken cancellationToken)
    {
        var server = GetServer();
        try
        {
            string environment = await GetAsync(server, "/.well-known/t3/environment", cancellationToken).ConfigureAwait(false);
            string threads = await GetAsync(server, "/api/orchestration/shell?omitIdleSubagents=1&compactShell=1", cancellationToken).ConfigureAwait(false);
            using var document = JsonDocument.Parse(environment);
            return T3Target.Parse(threads, document.RootElement.GetProperty("environmentId").GetString());
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException or HttpRequestException)
        {
            throw new InvalidOperationException(string.Format(Language.Failed, exception.Message), exception);
        }
    }

    /// <summary>
    /// Show the thread, or a new thread of the project, in the T3 Code app
    /// </summary>
    public async Task OpenAsync(T3Target target, CancellationToken cancellationToken)
    {
        if (target.IsNewThread)
        {
            // Returns when the app shows the new thread. The path can't end with a backslash, that would escape the quote
            await RunAsync($"app \"{target.Project.WorkspaceRoot.TrimEnd('\\')}\"", cancellationToken).ConfigureAwait(false);
            return;
        }

        using var process = Process.Start(new ProcessStartInfo(target.Link) { UseShellExecute = true });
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
