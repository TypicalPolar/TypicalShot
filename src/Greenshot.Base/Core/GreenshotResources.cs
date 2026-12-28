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

using System.Drawing;

namespace Greenshot.Base.Core
{
    /// <summary>
    /// Centralized storage of the icons & bitmaps, these are embedded resources in Resources\GreenshotResources
    /// </summary>
    public static class GreenshotResources
    {
        public static Image GetImage(string imageName)
        {
            return EmbeddedResources.GetImage(typeof(GreenshotResources), imageName);
        }

        public static Icon GetIcon(string imageName)
        {
            return EmbeddedResources.GetIcon(typeof(GreenshotResources), imageName);
        }

        /// <summary>
        /// The name of the icon of the application
        /// </summary>
        internal const string ApplicationIcon = "Greenshot.Icon";

        /// <summary>
        /// The icon of the application with 32 pixels, the caller owns (disposes) it. In WPF use <see cref="Greenshot.Base.Wpf.AppIcon"/>.
        /// </summary>
        public static Icon GetGreenshotIcon()
        {
            return GetIcon(ApplicationIcon);
        }

        /// <summary>
        /// The icon of the application in the size, or the closest one it has; the caller owns (disposes) it.
        /// The small sizes are drawn on their own: the one with 32 pixels reduced to 16 is a blur.
        /// </summary>
        /// <param name="pixelSize">int with the size in pixels</param>
        public static Icon GetGreenshotIcon(int pixelSize)
        {
            using var icon = GetGreenshotIcon();
            return new Icon(icon, pixelSize, pixelSize);
        }
    }
}