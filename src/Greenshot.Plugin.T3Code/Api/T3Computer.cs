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

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// Another computer with T3 Code whose threads are listed too: where it answers, and the key it gave TypicalShot, which can only read
/// </summary>
public sealed class T3Computer
{
    public string Name { get; set; }
    public string EnvironmentId { get; set; }
    public Uri Address { get; set; }

    /// <summary>
    /// Only usable together with <see cref="PrivateKey"/>
    /// </summary>
    public string Token { get; set; }
    public DateTime TokenExpires { get; set; }
    public T3ProofKey PrivateKey { get; set; }

    /// <summary>
    /// For the list and a screen reader
    /// </summary>
    public override string ToString() => $"{Name} ({Address?.Authority})";
}
