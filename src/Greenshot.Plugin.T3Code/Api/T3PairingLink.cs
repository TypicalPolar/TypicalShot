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
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// A pairing link of T3 Code: the address of the computer and a code which works once, e.g. http://192.168.1.20:3773/pair#token=ABC
/// </summary>
internal sealed class T3PairingLink
{
    private T3PairingLink(Uri address, string code)
    {
        Address = address;
        Code = code;
    }

    public Uri Address { get; }
    public string Code { get; }

    /// <summary>
    /// null when the text isn't a pairing link, or would send the code unencrypted over the internet
    /// </summary>
    public static T3PairingLink Parse(string text)
    {
        if (!Uri.TryCreate(text?.Trim(), UriKind.Absolute, out var link))
        {
            return null;
        }

        // The link which opens the T3 Code app has the other one in it
        if (link.Scheme.StartsWith("t3code", StringComparison.OrdinalIgnoreCase) && !Uri.TryCreate(Value(link.Query, "pairingUrl"), UriKind.Absolute, out link))
        {
            return null;
        }

        if (link.Scheme != Uri.UriSchemeHttp && link.Scheme != Uri.UriSchemeHttps)
        {
            return null;
        }

        string code = Value(link.Fragment, "token") ?? Value(link.Query, "token");
        // A link over the website of T3 Code names the computer in "host"
        string host = Value(link.Query, "host");
        if (host != null && !Uri.TryCreate(host, UriKind.Absolute, out link))
        {
            return null;
        }

        if (string.IsNullOrEmpty(code) || !(link.Scheme == Uri.UriSchemeHttps || (link.Scheme == Uri.UriSchemeHttp && IsOwnNetwork(link))))
        {
            return null;
        }

        return new T3PairingLink(new Uri(link.GetLeftPart(UriPartial.Authority)), code);
    }

    private static string Value(string parameters, string name) => parameters.TrimStart('#', '?').Split('&')
        .Select(parameter => parameter.Split(new[] { '=' }, 2))
        .Where(parameter => parameter.Length == 2 && parameter[0] == name)
        .Select(parameter => Uri.UnescapeDataString(parameter[1]))
        .FirstOrDefault();

    /// <summary>
    /// This computer, the local network or a Tailscale network (which encrypts itself)
    /// </summary>
    private static bool IsOwnNetwork(Uri address)
    {
        if (address.IsLoopback)
        {
            return true;
        }

        if (!IPAddress.TryParse(address.DnsSafeHost, out var ip))
        {
            string host = address.Host;
            return !host.Contains(".") || host.EndsWith(".local", StringComparison.OrdinalIgnoreCase) || host.EndsWith(".ts.net", StringComparison.OrdinalIgnoreCase);
        }

        var bytes = ip.GetAddressBytes();
        if (ip.AddressFamily == AddressFamily.InterNetworkV6)
        {
            return ip.IsIPv6LinkLocal || (bytes[0] & 0xFE) == 0xFC;
        }

        return bytes[0] == 10 || (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) || (bytes[0] == 192 && bytes[1] == 168)
               || (bytes[0] == 169 && bytes[1] == 254) || (bytes[0] == 100 && bytes[1] >= 64 && bytes[1] <= 127);
    }
}
