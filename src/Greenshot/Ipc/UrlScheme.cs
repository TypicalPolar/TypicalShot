/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom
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

namespace Greenshot.Ipc
{
    /// <summary>
    /// The URL scheme of TypicalShot. Only typicalshot: is registered in Windows, so greenshot: links keep opening an installed
    /// Greenshot. Greenshot's scheme is understood when such a link is passed on the command line.
    /// </summary>
    internal static class UrlScheme
    {
        private static readonly string[] Schemes = { "typicalshot:", "greenshot:" };

        /// <summary>
        /// True for a typicalshot: or greenshot: URL
        /// </summary>
        public static bool IsMatch(string text)
        {
            return Array.Exists(Schemes, scheme => text != null && text.StartsWith(scheme, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// The URL without its scheme and the slashes behind it, other text is returned as it is
        /// </summary>
        public static string Strip(string text)
        {
            var scheme = Array.Find(Schemes, s => text.StartsWith(s, StringComparison.OrdinalIgnoreCase));
            if (scheme == null)
            {
                return text;
            }
            text = text.Substring(scheme.Length);
            return text.StartsWith("//", StringComparison.Ordinal) ? text.Substring(2) : text;
        }
    }
}
