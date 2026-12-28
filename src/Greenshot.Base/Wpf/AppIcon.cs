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
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Greenshot.Base.Core;

namespace Greenshot.Base.Wpf
{
    /// <summary>
    /// The icon of the application in WPF. Its small sizes are drawn on their own, pixel by pixel (see Make-Icons.ps1): another size
    /// reduced to 16 pixels is a blur, so everything which shows the icon takes the image with the size it needs from here.
    /// </summary>
    public static class AppIcon
    {
        private static readonly Lazy<IReadOnlyList<BitmapSource>> Images = new Lazy<IReadOnlyList<BitmapSource>>(LoadImages);

        /// <summary>
        /// The icon for <see cref="Window.Icon"/>: with all its sizes, WPF gives Windows the ones for the title bar and the task bar.
        /// It belongs to the thread which calls this, so every window needs its own.
        /// </summary>
        public static ImageSource CreateWindowIcon()
        {
            using var stream = OpenIcon();
            return BitmapFrame.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        }

        /// <summary>
        /// The image for a size, frozen: the smallest one which isn't smaller
        /// </summary>
        /// <param name="pixels">the size in pixels of the screen</param>
        public static BitmapSource ForPixels(double pixels) => Pick(Images.Value, pixels);

        /// <summary>
        /// The image for a small icon (16 units) with the scaling of the system, for where the monitor isn't known yet
        /// </summary>
        public static BitmapSource Small => ForPixels(System.Windows.Forms.SystemInformation.SmallIconSize.Width);

        /// <summary>
        /// Is this one of the images of the application icon?
        /// </summary>
        public static bool IsAppIcon(ImageSource source) => source is BitmapSource bitmap && Images.IsValueCreated && Images.Value.Contains(bitmap);

        /// <summary>
        /// The image of an icon with several sizes which fits to the monitor of the element; an icon with one size as it is
        /// </summary>
        /// <param name="source">ImageSource, e.g. the icon of a window</param>
        /// <param name="element">the element which shows it</param>
        /// <param name="size">the size in WPF units</param>
        public static ImageSource Fit(ImageSource source, Visual element, double size)
        {
            double pixels = size * VisualTreeHelper.GetDpi(element).DpiScaleX;
            if (IsAppIcon(source))
            {
                return ForPixels(pixels);
            }

            return source is BitmapFrame { Decoder: { Frames: { Count: > 1 } frames } } ? Pick(frames, pixels) : source;
        }

        /// <summary>
        /// Let the image show the size of the application icon which fits, also on a monitor with another scaling
        /// </summary>
        /// <param name="image">Image with a width in WPF units</param>
        public static void Attach(Image image)
        {
            void Update()
            {
                double pixels = image.Width * VisualTreeHelper.GetDpi(image).DpiScaleX;
                image.Source = ForPixels(pixels);
            }

            Update();
            // Only in its window the image knows the monitor
            image.Loaded += (_, _) => Update();
        }

        private static BitmapSource Pick(IEnumerable<BitmapSource> images, double pixels)
        {
            var bySize = images.OrderBy(image => image.PixelWidth).ToList();
            // Rounded: with a scaling like 125% the size isn't always a whole number
            return bySize.FirstOrDefault(image => image.PixelWidth >= Math.Round(pixels)) ?? bySize.Last();
        }

        private static IReadOnlyList<BitmapSource> LoadImages()
        {
            using var stream = OpenIcon();
            var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
            return decoder.Frames.Select(frame =>
            {
                // A copy without the decoder, which belongs to this thread; and with 96 DPI
                var pixels = new FormatConvertedBitmap(frame, PixelFormats.Pbgra32, null, 0);
                int stride = pixels.PixelWidth * 4;
                var data = new byte[stride * pixels.PixelHeight];
                pixels.CopyPixels(data, stride, 0);
                var image = BitmapSource.Create(pixels.PixelWidth, pixels.PixelHeight, 96, 96, PixelFormats.Pbgra32, null, data, stride);
                image.Freeze();
                return image;
            }).ToList();
        }

        private static Stream OpenIcon() => new MemoryStream(EmbeddedResources.GetBytes(typeof(GreenshotResources), GreenshotResources.ApplicationIcon));
    }
}
