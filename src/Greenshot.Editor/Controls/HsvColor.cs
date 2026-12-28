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
using System.Drawing;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// A color as hue (0 to 360), saturation and value (0 to 1), the way the color picker shows it
    /// </summary>
    public readonly struct HsvColor
    {
        public HsvColor(double hue, double saturation, double value)
        {
            Hue = hue;
            Saturation = saturation;
            Value = value;
        }

        public double Hue { get; }

        public double Saturation { get; }

        public double Value { get; }

        public static HsvColor FromColor(Color color)
        {
            double red = color.R / 255d, green = color.G / 255d, blue = color.B / 255d;
            double maximum = Math.Max(red, Math.Max(green, blue));
            double range = maximum - Math.Min(red, Math.Min(green, blue));
            double hue = 0;
            if (range > 0)
            {
                hue = maximum == red ? (green - blue) / range % 6
                    : maximum == green ? (blue - red) / range + 2
                    : (red - green) / range + 4;
            }

            return new HsvColor((hue * 60 + 360) % 360, maximum > 0 ? range / maximum : 0, maximum);
        }

        public Color ToColor(int alpha = 255)
        {
            var color = this;
            return Color.FromArgb(alpha, Part(5), Part(3), Part(1));

            int Part(int offset)
            {
                double position = (offset + color.Hue / 60) % 6;
                double part = color.Value - color.Value * color.Saturation * Math.Max(0, Math.Min(Math.Min(position, 4 - position), 1));
                return (int)Math.Round(part * 255);
            }
        }
    }
}
