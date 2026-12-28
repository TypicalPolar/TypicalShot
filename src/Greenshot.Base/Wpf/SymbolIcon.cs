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

using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace Greenshot.Base.Wpf
{
    /// <summary>
    /// Shows an icon of <see cref="UiIcons"/> in the text color around it (or <see cref="Foreground"/>), sharp at every size:
    /// <code>&lt;wpf:SymbolIcon Symbol="Settings" Width="18" Height="18"/&gt;</code>
    /// It has no name for a screen reader, the button or list entry around it has one.
    /// </summary>
    public class SymbolIcon : FrameworkElement
    {
        private const double DefaultSize = 18;

        public static readonly DependencyProperty SymbolProperty = DependencyProperty.Register(nameof(Symbol), typeof(string), typeof(SymbolIcon),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(nameof(Source), typeof(ImageSource), typeof(SymbolIcon),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public SymbolIcon() => RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);

        public static readonly DependencyProperty ForegroundProperty = TextElement.ForegroundProperty.AddOwner(typeof(SymbolIcon),
            new FrameworkPropertyMetadata(SystemColors.ControlTextBrush, FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>
        /// The name of the icon in <see cref="UiIcons"/>
        /// </summary>
        public string Symbol
        {
            get => (string)GetValue(SymbolProperty);
            set => SetValue(SymbolProperty, value);
        }

        /// <summary>
        /// A picture, shown when there is no <see cref="Symbol"/>, e.g. the icon of a program
        /// </summary>
        public ImageSource Source
        {
            get => (ImageSource)GetValue(SourceProperty);
            set => SetValue(SourceProperty, value);
        }

        /// <summary>
        /// The color, the text color around the icon when not set
        /// </summary>
        public Brush Foreground
        {
            get => (Brush)GetValue(ForegroundProperty);
            set => SetValue(ForegroundProperty, value);
        }

        // Not more than there is: a smaller icon would be cut off
        protected override Size MeasureOverride(Size availableSize) =>
            new(System.Math.Min(DefaultSize, availableSize.Width), System.Math.Min(DefaultSize, availableSize.Height));

        protected override void OnRender(DrawingContext drawingContext)
        {
            var icon = UiIcons.Get(Symbol);
            double size = System.Math.Min(ActualWidth, ActualHeight);
            if (icon == null && Source is { Width: > 0, Height: > 0 } source && size > 0)
            {
                double fit = System.Math.Min(size / source.Width, size / source.Height);
                double width = source.Width * fit, height = source.Height * fit;
                drawingContext.DrawImage(source, new Rect((ActualWidth - width) / 2, (ActualHeight - height) / 2, width, height));
            }

            if (icon == null || size <= 0)
            {
                return;
            }

            double scale = size / UiIcons.GridSize;
            drawingContext.PushTransform(new MatrixTransform(scale, 0, 0, scale, (ActualWidth - size) / 2, (ActualHeight - size) / 2));
            icon.Draw(drawingContext, Foreground);
            drawingContext.Pop();
        }
    }
}
