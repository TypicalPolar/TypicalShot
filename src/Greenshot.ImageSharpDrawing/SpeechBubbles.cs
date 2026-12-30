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

using System.Linq;
using System.Numerics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;

namespace Greenshot.ImageSharpDrawing
{
    /// <summary>
    /// The speech bubble of the editor (SpeechbubbleContainer) drawn with ImageSharp into an image of any pixel type: the box with round corners and
    /// the tail to its target. Its text is <see cref="Texts.Draw"/> with the box. Colors 8-bit sRGB like the editor's, put into the image by its
    /// <see cref="ImageValues"/>.
    /// </summary>
    public static class SpeechBubbles
    {
        /// <summary>
        /// Like SpeechbubbleContainer.Draw without the text: the shadow (the outline, 1 to 5 pixels away), the inside, then the line
        /// around box and tail
        /// </summary>
        /// <param name="image">The image, any pixel type</param>
        /// <param name="values">The values of the image's pixels</param>
        /// <param name="rect">The box, normalized, in the editor's coordinates (GDI+ PixelOffsetMode.None)</param>
        /// <param name="target">Where the tail points to</param>
        /// <param name="lineThickness">The width of the line, 0 for none</param>
        /// <param name="lineColor">The color of the line</param>
        /// <param name="fillColor">The color of the inside, transparent for none</param>
        /// <param name="shadow">Draw the shadow</param>
        /// <param name="turn">Turns (moves, scales) the drawing, e.g. around the centre of a turned box; the target is where the tail points to before
        /// that; null for none</param>
        public static void Bubble(Image image, ImageValues values, Rectangle rect, Point target, int lineThickness, Rgba32 lineColor, Rgba32 fillColor, bool shadow,
            Matrix3x2? turn = null)
        {
            var bubble = Outline(rect, target);
            // The editor's bubble shadow starts one pixel further than that of the other elements
            Shapes.Draw(image, values, bubble, lineThickness, lineColor, fillColor, shadow, shadowOffset: 1, turn: turn);
        }

        /// <summary>
        /// Box and tail as one shape, the same as the editor's (SpeechbubbleContainer.CreateOutline)
        /// </summary>
        internal static IPath Outline(Rectangle rect, Point target)
        {
            var points = SpeechBubbleOutline.Create(rect.X, rect.Y, rect.Width, rect.Height, target.X, target.Y);
            return new Polygon(new CubicBezierLineSegment(points.Select(point => new PointF(point.X, point.Y)).ToArray()));
        }
    }
}
