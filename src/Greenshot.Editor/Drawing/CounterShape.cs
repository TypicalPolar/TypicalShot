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
using System.Collections.Generic;
using System.Numerics;

namespace Greenshot.Editor.Drawing
{
    /// <summary>
    /// The shape of a counter (<see cref="StepLabelContainer"/>). Stored with the element, so the names can't change.
    /// </summary>
    public enum CounterShape
    {
        /// <summary>
        /// A square with round corners, like the icon of the tool
        /// </summary>
        RoundedSquare,

        /// <summary>
        /// A circle
        /// </summary>
        Circle,

        /// <summary>
        /// A circle with a corner at the bottom left, which points to something
        /// </summary>
        Drop,

        /// <summary>
        /// The circle with the large number in the generic font, as every counter was before there was a choice
        /// </summary>
        ClassicCircle
    }

    /// <summary>
    /// The outline of the counter shapes (not of the classic circle) and the size of the number in them. Only numbers, so the editor (GDI+) and the
    /// ImageSharp drawing show exactly the same.
    /// </summary>
    internal static class CounterOutline
    {
        // How far the control points of a quarter circle are away from its ends
        private const float ArcHandle = 0.5522848f;

        /// <summary>
        /// The font of the number
        /// </summary>
        internal const string NumberFont = "Segoe UI";

        // The height and the width of the bold digits of the font, for a font size of 1. All digits have the same width.
        private const float DigitHeight = 0.7f;
        private const float DigitWidth = 0.576f;

        /// <summary>
        /// The outline as connected cubic Bezier curves, clockwise: the start point, then three points per curve (the format of
        /// GraphicsPath.AddBeziers). The line is inside the bounds and all straight edges are between two pixels, so they are sharp
        /// (the editor's coordinates are the middle of a pixel: PixelOffsetMode.None).
        /// </summary>
        /// <param name="shape">CounterShape</param>
        /// <param name="left">Left of the counter</param>
        /// <param name="top">Top of the counter</param>
        /// <param name="width">Width of the counter, not negative</param>
        /// <param name="height">Height of the counter, not negative</param>
        /// <param name="lineThickness">The width of the line, 0 for none</param>
        internal static Vector2[] Create(CounterShape shape, float left, float top, float width, float height, int lineThickness)
        {
            float inset = Math.Min(lineThickness, Math.Min(width, height) / 2) / 2;
            left += inset - 0.5f;
            top += inset - 0.5f;
            width -= 2 * inset;
            height -= 2 * inset;
            float right = left + width, bottom = top + height;

            var round = new Vector2(width / 2, height / 2);
            var small = new Vector2(Math.Min(width, height) * (shape == CounterShape.RoundedSquare ? 0.24f : 0.08f));
            var corner = shape == CounterShape.RoundedSquare ? small : round;
            var pointed = shape == CounterShape.Circle ? round : small;

            var points = new List<Vector2> { new Vector2(left + corner.X, top) };
            AddCorner(points, new Vector2(right, top), new Vector2(right - corner.X, top), new Vector2(right, top + corner.Y));
            AddCorner(points, new Vector2(right, bottom), new Vector2(right, bottom - corner.Y), new Vector2(right - corner.X, bottom));
            AddCorner(points, new Vector2(left, bottom), new Vector2(left + pointed.X, bottom), new Vector2(left, bottom - pointed.Y));
            AddCorner(points, new Vector2(left, top), new Vector2(left, top + corner.Y), points[0]);
            return points.ToArray();
        }

        /// <summary>
        /// The straight line to the start of the corner, then the quarter circle around it
        /// </summary>
        private static void AddCorner(List<Vector2> points, Vector2 corner, Vector2 start, Vector2 end)
        {
            var last = points[points.Count - 1];
            points.Add(Vector2.Lerp(last, start, 1 / 3f));
            points.Add(Vector2.Lerp(last, start, 2 / 3f));
            points.Add(start);
            points.Add(Vector2.Lerp(start, corner, ArcHandle));
            points.Add(Vector2.Lerp(end, corner, ArcHandle));
            points.Add(end);
        }

        /// <summary>
        /// The font size in pixels of the bold number. Numbers with as many digits have the same size. The digits are a whole number of pixels high
        /// with the same space above and below, so they are sharp.
        /// </summary>
        internal static float NumberFontSize(CounterShape shape, int width, int height, int lineThickness, string number)
        {
            // Inside the line
            float side = Math.Max(1, Math.Min(Math.Abs(width), Math.Abs(height)) - 2 * lineThickness);
            float widest = shape == CounterShape.RoundedSquare ? 0.7f : 0.64f;
            float size = Math.Min(side * 0.52f / DigitHeight, side * widest / (DigitWidth * Math.Max(1, number.Length)));
            int space = (int)Math.Round((Math.Abs(height) - size * DigitHeight) / 2);
            return Math.Max(1, Math.Abs(height) - 2 * space) / DigitHeight;
        }
    }
}
