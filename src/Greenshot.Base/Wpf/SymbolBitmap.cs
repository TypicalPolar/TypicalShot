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
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Media;
using Greenshot.Base.Core;
using WpfPathGeometry = System.Windows.Media.PathGeometry;

namespace Greenshot.Base.Wpf
{
    /// <summary>
    /// Draws an icon of <see cref="UiIcons"/> into a bitmap, for the tool strips and menus of WinForms. It is drawn in exactly the size
    /// which is needed, not scaled, so it is sharp at every scaling of the display. Drawn with GDI+: WPF makes empty pictures while the
    /// session of Windows is disconnected.
    /// </summary>
    public static class SymbolBitmap
    {
        /// <summary>
        /// A filled box with the number of the next counter: "Number:7"
        /// </summary>
        public const string NumberPrefix = "Number:";

        /// <summary>
        /// A box with two lines of text at a place in it: "Place:" with the column (0 to 2) and the row (0 to 2), "Place:02" is at the bottom left
        /// </summary>
        public const string PlacePrefix = "Place:";

        // Most icons keep free space around them, up to this much is cut off: on a tool strip the button has free space already
        private const double FreeSpace = 2.5;

        /// <summary>
        /// Draw the icon, from the first color at the top to the second at the bottom
        /// </summary>
        /// <param name="symbol">A name of <see cref="UiIcons"/>, or <see cref="NumberPrefix"/> with a number</param>
        /// <param name="top">Color</param>
        /// <param name="bottom">Color</param>
        /// <param name="pixelSize">int with the width and height</param>
        /// <returns>Bitmap which the caller owns, null when there is no such icon</returns>
        public static Bitmap Create(string symbol, System.Drawing.Color top, System.Drawing.Color bottom, int pixelSize)
        {
            if (symbol == null || pixelSize <= 0)
            {
                return null;
            }

            using var path = symbol.StartsWith(NumberPrefix, StringComparison.Ordinal) ? CreateNumber(symbol.Substring(NumberPrefix.Length))
                : symbol.StartsWith(PlacePrefix, StringComparison.Ordinal) ? CreatePlace(symbol.Substring(PlacePrefix.Length))
                : CreatePath(UiIcons.Get(symbol));
            if (path == null)
            {
                return null;
            }

            var bounds = path.GetBounds();
            double free = new[] { FreeSpace, bounds.Left, bounds.Top, UiIcons.GridSize - bounds.Right, UiIcons.GridSize - bounds.Bottom }.Min();
            free = Math.Max(0, free);
            float scale = (float)(pixelSize / (UiIcons.GridSize - 2 * free));

            var bitmap = new Bitmap(pixelSize, pixelSize, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            bitmap.SetResolution(IconSizing.DefaultDpi, IconSizing.DefaultDpi);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            graphics.ScaleTransform(scale, scale);
            graphics.TranslateTransform((float)-free, (float)-free);
            using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(new PointF(0, 0), new PointF(0, (float)UiIcons.GridSize), top, bottom)
            {
                WrapMode = WrapMode.TileFlipXY
            };
            graphics.FillPath(brush, path);
            return bitmap;
        }

        private static GraphicsPath CreatePath(UiIcons.Drawing icon)
        {
            if (icon == null)
            {
                return null;
            }

            WpfPathGeometry flat = icon.GetArea().GetFlattenedPathGeometry(0.01, ToleranceType.Absolute);
            var path = new GraphicsPath(flat.FillRule == FillRule.Nonzero ? FillMode.Winding : FillMode.Alternate);
            foreach (var figure in flat.Figures)
            {
                var points = new[] { figure.StartPoint }
                    .Concat(figure.Segments.SelectMany(segment => segment switch
                    {
                        PolyLineSegment lines => lines.Points,
                        LineSegment line => new[] { line.Point },
                        _ => Enumerable.Empty<System.Windows.Point>()
                    }))
                    .Select(point => flat.Transform == null ? point : flat.Transform.Transform(point))
                    .Select(point => new PointF((float)point.X, (float)point.Y))
                    .ToArray();
                if (points.Length > 2)
                {
                    path.AddPolygon(points);
                }
            }

            return path;
        }

        /// <summary>
        /// A square with rounded corners in the middle of the grid
        /// </summary>
        private static void AddBox(GraphicsPath path, float left, float corner)
        {
            float end = (float)UiIcons.GridSize - left - corner;
            path.AddArc(left, left, corner, corner, 180, 90);
            path.AddArc(end, left, corner, corner, 270, 90);
            path.AddArc(end, end, corner, corner, 0, 90);
            path.AddArc(left, end, corner, corner, 90, 90);
            path.CloseFigure();
        }

        /// <summary>
        /// The frame of a box and two lines of text in it
        /// </summary>
        private static GraphicsPath CreatePlace(string text)
        {
            if (text.Length != 2 || text[0] is < '0' or > '2' || text[1] is < '0' or > '2')
            {
                return null;
            }

            const float line = 1.7f, free = 6.2f, height = 5.4f;
            float size = (float)UiIcons.GridSize;
            float column = (text[0] - '0') / 2f, row = (text[1] - '0') / 2f;
            float top = free + (size - 2 * free - height) * row;
            var path = new GraphicsPath(FillMode.Alternate);
            AddBox(path, 2.5f, 5);
            AddBox(path, 2.5f + line, 3);
            foreach (var (width, offset) in new[] { (9f, 0f), (5.5f, height - line) })
            {
                path.AddRectangle(new RectangleF(free + (size - 2 * free - width) * column, top + offset, width, line));
            }

            return path;
        }

        /// <summary>
        /// A box with rounded corners, the number is cut out of it
        /// </summary>
        private static GraphicsPath CreateNumber(string text)
        {
            if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int number))
            {
                return null;
            }

            var path = new GraphicsPath(FillMode.Alternate);
            AddBox(path, 2.5f, 5);

            using var digits = new GraphicsPath(FillMode.Winding);
            using (var family = new System.Drawing.FontFamily("Segoe UI"))
            {
                digits.AddString(number > 99 ? "99+" : number.ToString(CultureInfo.InvariantCulture), family, (int)FontStyle.Bold, 16, PointF.Empty, StringFormat.GenericTypographic);
            }

            // As large as it fits, in the middle
            var bounds = digits.GetBounds();
            float scale = Math.Min(15 / bounds.Width, 12.5f / bounds.Height);
            using var matrix = new System.Drawing.Drawing2D.Matrix();
            matrix.Translate((float)UiIcons.GridSize / 2, (float)UiIcons.GridSize / 2);
            matrix.Scale(scale, scale);
            matrix.Translate(-bounds.Left - bounds.Width / 2, -bounds.Top - bounds.Height / 2);
            digits.Transform(matrix);
            path.AddPath(digits, false);
            return path;
        }
    }
}
