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
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Dapplo.Ini;
using Greenshot.Base.Core;
using Greenshot.Base.Http;
using Greenshot.Base.Languages;
using log4net;

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// The other computers whose threads are listed. Each was paired by the user with a pairing link; the key TypicalShot asks for with it
/// can only read the threads, also when the link allows more. The keys are encrypted in the configuration.
/// </summary>
public sealed class T3Computers
{
    private const string ReadScope = "orchestration:read";
    private const string AccessTokenType = "urn:ietf:params:oauth:token-type:access_token";
    private static readonly ILog Log = LogManager.GetLogger(typeof(T3Computers));
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);
    private readonly IT3CodeConfiguration _configuration;
    private readonly Func<HttpService> _http;
    private readonly Action _save;
    // One at a time: a renewed key replaces the one before
    private readonly SemaphoreSlim _renewing = new SemaphoreSlim(1, 1);
    private List<T3Computer> _all;

    public T3Computers(IT3CodeConfiguration configuration) : this(configuration, () => HttpService.WithoutRedirects, () => IniConfigRegistry.Get()?.Save())
    {
    }

    /// <summary>
    /// For tests: what sends the requests and what writes the configuration
    /// </summary>
    internal T3Computers(IT3CodeConfiguration configuration, Func<HttpService> http, Action save)
    {
        _save = save;
        _configuration = configuration;
        _http = http;
    }

    private static IT3CodeLanguage Language => Texts.Get<IT3CodeLanguage>();

    public IReadOnlyList<T3Computer> All => _all ??= Load();

    /// <summary>
    /// Pair with the computer of the link
    /// </summary>
    /// <exception cref="InvalidOperationException">it didn't work, the message is for the user</exception>
    public async Task AddAsync(string pairingLink, CancellationToken cancellationToken)
    {
        var link = T3PairingLink.Parse(pairingLink) ?? throw new InvalidOperationException(Language.NoPairingLink);
        var computer = new T3Computer { Address = link.Address, Name = link.Address.Host, PrivateKey = T3ProofKey.Create() };
        await RunAsync(computer, async token =>
        {
            var description = await _http().SendAsync(new HttpRequestMessage(HttpMethod.Get, new Uri(computer.Address, "/.well-known/t3/environment")), token).ConfigureAwait(false);
            using var document = JsonDocument.Parse(description.EnsureSuccess().Content);
            computer.EnvironmentId = document.RootElement.GetProperty("environmentId").GetString();
            computer.Name = document.RootElement.TryGetProperty("label", out var label) && !string.IsNullOrWhiteSpace(label.GetString()) ? label.GetString() : computer.Name;
            await RequestTokenAsync(computer, link.Code, "urn:t3:params:oauth:token-type:environment-bootstrap", ReadScope, token).ConfigureAwait(false);
            return true;
        }, Language.PairingRefused, cancellationToken).ConfigureAwait(false);

        // Paired again: the new key replaces the one before
        _all = All.Where(other => other.EnvironmentId != computer.EnvironmentId).Append(computer).ToList();
        Save();
    }

    /// <summary>
    /// Forget the computer and its key
    /// </summary>
    public void Remove(T3Computer computer)
    {
        _all = All.Where(other => other != computer).ToList();
        Save();
    }

    /// <summary>
    /// The thread list of the computer, as JSON
    /// </summary>
    /// <exception cref="InvalidOperationException">it doesn't answer, or must be paired again</exception>
    public Task<string> GetThreadsAsync(T3Computer computer, CancellationToken cancellationToken) => RunAsync(computer, async token =>
    {
        for (bool retried = false;; retried = true)
        {
            string key = await GetTokenAsync(computer, retried, token).ConfigureAwait(false);
            var address = new Uri(computer.Address, T3CodeClient.ThreadsPath);
            var request = new HttpRequestMessage(HttpMethod.Get, address);
            request.Headers.TryAddWithoutValidation("Authorization", "DPoP " + key);
            request.Headers.TryAddWithoutValidation("DPoP", computer.PrivateKey.Sign("GET", address, key));
            request.Headers.TryAddWithoutValidation("x-t3-orchestration-protocol", "2");
            var result = await _http().SendAsync(request, token).ConfigureAwait(false);
            if (result.StatusCode != HttpStatusCode.Unauthorized || retried)
            {
                return result.EnsureSuccess().Content;
            }
        }
    }, Language.PairAgain, cancellationToken);

    /// <summary>
    /// The key lasts an hour. It can be renewed for 30 days after that, so a computer which is used now and then stays paired.
    /// </summary>
    private async Task<string> GetTokenAsync(T3Computer computer, bool renew, CancellationToken cancellationToken)
    {
        await _renewing.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (renew || DateTime.UtcNow > computer.TokenExpires - TimeSpan.FromMinutes(2))
            {
                await RequestTokenAsync(computer, computer.Token, AccessTokenType, null, cancellationToken).ConfigureAwait(false);
                Save();
            }

            return computer.Token;
        }
        finally
        {
            _renewing.Release();
        }
    }

    private async Task RequestTokenAsync(T3Computer computer, string subject, string subjectType, string scope, CancellationToken cancellationToken)
    {
        var fields = new Dictionary<string, string>
        {
            ["grant_type"] = "urn:ietf:params:oauth:grant-type:token-exchange",
            ["subject_token"] = subject,
            ["subject_token_type"] = subjectType,
            ["requested_token_type"] = AccessTokenType,
        };
        if (scope != null)
        {
            fields["scope"] = scope;
            fields["client_label"] = "TypicalShot";
            fields["client_device_type"] = "desktop";
            fields["client_os"] = "Windows";
        }

        var address = new Uri(computer.Address, "/oauth/token");
        var request = new HttpRequestMessage(HttpMethod.Post, address) { Content = new FormUrlEncodedContent(fields) };
        request.Headers.TryAddWithoutValidation("DPoP", computer.PrivateKey.Sign("POST", address, null));
        var result = await _http().SendAsync(request, cancellationToken).ConfigureAwait(false);
        if (result.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Forbidden)
        {
            throw new UnauthorizedAccessException();
        }

        using var document = JsonDocument.Parse(result.EnsureSuccess().Content);
        var root = document.RootElement;
        if (root.GetProperty("scope").GetString() != ReadScope || !string.Equals(root.GetProperty("token_type").GetString(), "DPoP", StringComparison.OrdinalIgnoreCase))
        {
            // Never keep a key which can do more than asked for
            throw new InvalidOperationException(string.Format(Language.Failed, "scope"));
        }

        computer.Token = root.GetProperty("access_token").GetString();
        computer.TokenExpires = DateTime.UtcNow.AddSeconds(root.GetProperty("expires_in").GetInt32());
    }

    /// <summary>
    /// With a time limit, and errors which tell the user what to do
    /// </summary>
    private static async Task<T> RunAsync<T>(T3Computer computer, Func<CancellationToken, Task<T>> work, string refused, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);
        try
        {
            return await work(timeout.Token).ConfigureAwait(false);
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new InvalidOperationException(string.Format(refused, computer.Name), exception);
        }
        catch (Exception exception) when (exception is HttpRequestException or TimeoutException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            Log.Warn("Another computer with T3 Code doesn't answer", exception);
            throw new InvalidOperationException(string.Format(Language.NoAnswer, computer.Name), exception);
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException)
        {
            throw new InvalidOperationException(string.Format(Language.Failed, exception.Message), exception);
        }
    }

    private List<T3Computer> Load()
    {
        try
        {
            string json = _configuration.Computers.Decrypt();
            return string.IsNullOrEmpty(json) ? new List<T3Computer>() : JsonSerializer.Deserialize<List<T3Computer>>(json);
        }
        catch (JsonException exception)
        {
            Log.Warn("The computers of T3 Code can't be read, they must be paired again", exception);
            return new List<T3Computer>();
        }
    }

    private void Save()
    {
        _configuration.Computers = All.Count == 0 ? "" : JsonSerializer.Serialize(All).Encrypt();
        _save();
    }
}
