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
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// The key pair a token of T3 Code is bound to (DPoP, RFC 9449): every request is signed for its address, a token without the key
/// is worth nothing
/// </summary>
public sealed class T3ProofKey
{
    public byte[] X { get; set; }
    public byte[] Y { get; set; }
    public byte[] D { get; set; }

    public static T3ProofKey Create()
    {
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var parameters = ecdsa.ExportParameters(true);
        return new T3ProofKey { X = parameters.Q.X, Y = parameters.Q.Y, D = parameters.D };
    }

    /// <summary>
    /// The value of the DPoP header of one request
    /// </summary>
    /// <param name="method">e.g. GET</param>
    /// <param name="address">the address of the request, its query isn't part of the proof</param>
    /// <param name="token">the token which goes with the request, null when it asks for one</param>
    public string Sign(string method, Uri address, string token)
    {
        var header = new Dictionary<string, object>
        {
            ["typ"] = "dpop+jwt",
            ["alg"] = "ES256",
            ["jwk"] = new Dictionary<string, string> { ["kty"] = "EC", ["crv"] = "P-256", ["x"] = Encode(X), ["y"] = Encode(Y) }
        };
        var payload = new Dictionary<string, object>
        {
            ["htm"] = method,
            ["htu"] = address.GetLeftPart(UriPartial.Path),
            ["jti"] = Guid.NewGuid().ToString("N"),
            ["iat"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };
        if (token != null)
        {
            using var sha256 = SHA256.Create();
            payload["ath"] = Encode(sha256.ComputeHash(Encoding.ASCII.GetBytes(token)));
        }

        string content = Encode(JsonSerializer.SerializeToUtf8Bytes(header)) + "." + Encode(JsonSerializer.SerializeToUtf8Bytes(payload));
        using var ecdsa = ECDsa.Create(new ECParameters { Curve = ECCurve.NamedCurves.nistP256, Q = new ECPoint { X = X, Y = Y }, D = D });
        return content + "." + Encode(ecdsa.SignData(Encoding.ASCII.GetBytes(content), HashAlgorithmName.SHA256));
    }

    private static string Encode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
