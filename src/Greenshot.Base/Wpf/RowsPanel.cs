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

using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;

namespace Greenshot.Base.Wpf
{
    /// <summary>
    /// The rows of a group of settings, one below the other with a thin line between them. A row which is hidden (or empty) has no line,
    /// and the line starts where the row starts: a setting which depends on the one above is indented with its Margin.
    /// Also the panel of an ItemsControl with one row per entry.
    /// </summary>
    public class RowsPanel : StackPanel
    {
        private List<Point> _dividers = new();

        public static readonly DependencyProperty DividerBrushProperty = DependencyProperty.Register(nameof(DividerBrush), typeof(Brush), typeof(RowsPanel),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public RowsPanel()
        {
            SetBinding(DividerBrushProperty, new Binding
            {
                Path = new PropertyPath("(0)." + nameof(ThemeManager.DividerBrush), ThemeScope.ThemeProperty),
                RelativeSource = RelativeSource.Self
            });
        }

        /// <summary>
        /// The color of the lines, the one of the theme when not set
        /// </summary>
        public Brush DividerBrush
        {
            get => (Brush)GetValue(DividerBrushProperty);
            set => SetValue(DividerBrushProperty, value);
        }

        protected override Size ArrangeOverride(Size arrangeSize)
        {
            var size = base.ArrangeOverride(arrangeSize);
            var dividers = new List<Point>();
            bool isFirst = true;
            foreach (var row in InternalChildren.OfType<FrameworkElement>())
            {
                if (row.Visibility == Visibility.Collapsed || row.DesiredSize.Height <= 0)
                {
                    continue;
                }

                if (!isFirst)
                {
                    dividers.Add(new Point(System.Math.Max(0, row.Margin.Left), LayoutInformation.GetLayoutSlot(row).Top));
                }

                isFirst = false;
            }

            if (!dividers.SequenceEqual(_dividers))
            {
                _dividers = dividers;
                InvalidateVisual();
            }

            return size;
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            // One pixel of the screen, not one unit: a wider line is blurred at 125 % or 150 %
            double thickness = 1 / VisualTreeHelper.GetDpi(this).DpiScaleY;
            foreach (var divider in _dividers)
            {
                var guidelines = new GuidelineSet(null, new[] { divider.Y, divider.Y + thickness });
                drawingContext.PushGuidelineSet(guidelines);
                drawingContext.DrawRectangle(DividerBrush, null, new Rect(divider.X, divider.Y, System.Math.Max(0, ActualWidth - divider.X), thickness));
                drawingContext.Pop();
            }
        }
    }
}
