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
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Greenshot.Views
{
    /// <summary>
    /// The animated TypicalShot "T" (Greenshot.svg): its dots pop in along the T when it's shown, then a wave or a few sparkles run through them now and then.
    /// </summary>
    public partial class AnimatedLogo : UserControl
    {
        private const int Rows = 7;
        private const int Columns = 8;
        private const double DotSize = 8;

        /// <summary>
        /// A dot of the T, which can move and change its color
        /// </summary>
        private sealed class Dot
        {
            public Color Color { get; set; }
            public SolidColorBrush Brush { get; set; }
            public ScaleTransform Scale { get; set; }
        }

        private readonly Random _rand = new();
        private readonly DispatcherTimer _highlightTimer;

        /// <summary>
        /// The dots of the T, in the order they are drawn: the bar from left to right, then the stem downwards
        /// </summary>
        private readonly IReadOnlyList<Dot> _dots;

        public AnimatedLogo()
        {
            InitializeComponent();

            _dots = CreateDots();

            // Setup highlight timer for periodic animations
            _highlightTimer = new DispatcherTimer();
            _highlightTimer.Tick += OnHighlightTimerTick;

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        /// <summary>
        /// The dots only move when Windows shows animations ("Animation effects") and not over remote desktop, else the T is shown as it is
        /// </summary>
        private static bool IsAnimated => SystemParameters.ClientAreaAnimation && !SystemParameters.IsRemoteSession;

        /// <summary>
        /// Add the grid of dots to the canvas, those outside of the T are dimmed and never move
        /// </summary>
        /// <returns>the dots of the T</returns>
        private IReadOnlyList<Dot> CreateDots()
        {
            var dimmed = new SolidColorBrush(Color.FromRgb(0x33, 0x60, 0x5F));
            dimmed.Freeze();
            var bar = new List<(int Column, Dot Dot)>();
            var stem = new List<Dot>();
            for (int row = 0; row < Rows; row++)
            {
                for (int column = 0; column < Columns; column++)
                {
                    double x = 64 + (column - 3.5) * 10.8;
                    double y = 64 + (row - 3) * 11.2;
                    var shape = new Ellipse { Width = DotSize, Height = DotSize, Fill = dimmed };
                    Canvas.SetLeft(shape, x - DotSize / 2);
                    Canvas.SetTop(shape, y - DotSize / 2);
                    LogoCanvas.Children.Add(shape);

                    bool isBar = row < 2 && column is > 0 and < Columns - 1;
                    if (!isBar && column is not (3 or 4))
                    {
                        continue;
                    }

                    var color = GetColor((x + y - 46) / 160);
                    var dot = new Dot { Color = color, Brush = new SolidColorBrush(color), Scale = new ScaleTransform() };
                    shape.Fill = dot.Brush;
                    shape.RenderTransformOrigin = new Point(0.5, 0.5);
                    shape.RenderTransform = dot.Scale;
                    if (isBar)
                    {
                        bar.Add((column, dot));
                    }
                    else
                    {
                        stem.Add(dot);
                    }
                }
            }
            return bar.OrderBy(entry => entry.Column).Select(entry => entry.Dot).Concat(stem).ToList();
        }

        /// <summary>
        /// The color between the top left (0) and the bottom right (1) of the logo
        /// </summary>
        private static Color GetColor(double position)
        {
            var from = Color.FromRgb(0xB6, 0xF0, 0x4E);
            var middle = Color.FromRgb(0x5F, 0xD5, 0x92);
            var to = Color.FromRgb(0x22, 0xC0, 0xCC);
            return position < 0.5 ? Mix(from, middle, position * 2) : Mix(middle, to, position * 2 - 1);
        }

        private static Color Mix(Color from, Color to, double part)
        {
            byte Channel(byte a, byte b) => (byte) Math.Round(a + (b - a) * part);
            return Color.FromRgb(Channel(from.R, to.R), Channel(from.G, to.G), Channel(from.B, to.B));
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!IsAnimated)
            {
                return;
            }
            for (int i = 0; i < _dots.Count; i++)
            {
                PopIn(_dots[i], TimeSpan.FromMilliseconds(i * 50));
            }
            // The first highlight comes some time after the last dot is there
            _highlightTimer.Interval = TimeSpan.FromMilliseconds(_dots.Count * 50 + 2800 + _rand.Next(3000));
            _highlightTimer.Start();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            _highlightTimer.Stop();
        }

        private void OnHighlightTimerTick(object sender, EventArgs e)
        {
            // The user may have switched off the animations of Windows meanwhile
            if (!IsAnimated)
            {
                _highlightTimer.Stop();
                return;
            }

            // Reset timer with next randomized interval (between 3.5s and 7s)
            _highlightTimer.Interval = TimeSpan.FromMilliseconds(3500 + _rand.Next(3500));

            // Randomly choose between a wave along the T or sparkles on a few of its dots
            if (_rand.Next(3) == 0)
            {
                for (int i = 0; i < _dots.Count; i++)
                {
                    Highlight(_dots[i], TimeSpan.FromMilliseconds(i * 40), TimeSpan.FromSeconds(0.36));
                }
                return;
            }
            int count = _rand.Next(2, 6);
            for (int i = 0; i < count; i++)
            {
                Highlight(_dots[_rand.Next(_dots.Count)], TimeSpan.FromMilliseconds(i * 120), TimeSpan.FromSeconds(0.45));
            }
        }

        private static void PopIn(Dot dot, TimeSpan begin)
        {
            // Hidden until its turn, FillBehavior holds the end
            var scale = new DoubleAnimationUsingKeyFrames();
            scale.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            scale.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromTimeSpan(begin)));
            scale.KeyFrames.Add(new EasingDoubleKeyFrame(1, KeyTime.FromTimeSpan(begin + TimeSpan.FromSeconds(0.35)), new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.6 }));
            dot.Scale.BeginAnimation(ScaleTransform.ScaleXProperty, scale);
            dot.Scale.BeginAnimation(ScaleTransform.ScaleYProperty, scale);
        }

        /// <summary>
        /// Let a dot grow and light up white, and go back to what it was
        /// </summary>
        private static void Highlight(Dot dot, TimeSpan begin, TimeSpan duration)
        {
            var middle = KeyTime.FromTimeSpan(TimeSpan.FromTicks(duration.Ticks / 2));
            var end = KeyTime.FromTimeSpan(duration);

            var color = new ColorAnimationUsingKeyFrames { BeginTime = begin };
            color.KeyFrames.Add(new LinearColorKeyFrame(dot.Color, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            color.KeyFrames.Add(new LinearColorKeyFrame(Colors.White, middle));
            color.KeyFrames.Add(new LinearColorKeyFrame(dot.Color, end));

            var scale = new DoubleAnimationUsingKeyFrames { BeginTime = begin };
            scale.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            scale.KeyFrames.Add(new LinearDoubleKeyFrame(1.35, middle));
            scale.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, end));

            dot.Brush.BeginAnimation(SolidColorBrush.ColorProperty, color);
            dot.Scale.BeginAnimation(ScaleTransform.ScaleXProperty, scale);
            dot.Scale.BeginAnimation(ScaleTransform.ScaleYProperty, scale);
        }
    }
}
