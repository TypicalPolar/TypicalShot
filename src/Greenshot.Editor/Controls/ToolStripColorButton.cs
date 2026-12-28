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
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Greenshot.Base.Core;
using Greenshot.Editor.Views;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// A color of the options bar: its name, a circle with the color and an arrow. The circle opens the quick picker with the pinned and
    /// recent colors, on a click or when the mouse rests on it. The arrow opens the full picker.
    /// </summary>
    public class ToolStripColorButton : ToolStripButton, INotifyPropertyChanged
    {
        // How long the mouse rests on the circle until the quick picker opens
        private const int HoverDelay = 500;
        private const int CircleSize = 16;
        private const int ArrowWidth = 16;
        private const int Space = 6;

        private readonly Timer _hoverTimer = new() { Interval = HoverDelay };
        private Color _selectedColor = Color.Transparent;
        private bool _isOverArrow;
        private ColorPopup _popup;
        private DateTime _popupClosed;
        private bool _wasFull;
        private bool _isClosingClick;

        public event PropertyChangedEventHandler PropertyChanged;

        public ToolStripColorButton()
        {
            DisplayStyle = ToolStripItemDisplayStyle.None;
            _hoverTimer.Tick += (_, _) =>
            {
                _hoverTimer.Stop();
                if (Selected && !_isOverArrow && _popup == null && Control.MouseButtons == MouseButtons.None)
                {
                    ShowPopup(isFull: false, activate: false);
                }
            };
        }

        /// <summary>
        /// The short name in front of the circle, <see cref="ToolStripItem.Text"/> is the tool tip
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// A fill can be transparent
        /// </summary>
        public bool AllowsTransparent { get; set; }

        public Color SelectedColor
        {
            get => _selectedColor;
            set
            {
                _selectedColor = value;
                // The color is only drawn, a screen reader reads it from the description
                AccessibleDescription = ColorDescription.Describe(value);
                Invalidate();
            }
        }

        private float Unit => (float)(Owner?.DeviceDpi ?? IconSizing.DefaultDpi) / IconSizing.DefaultDpi;

        private int Scaled(int value) => (int)Math.Round(value * Unit);

        public override Size GetPreferredSize(Size constrainingSize)
        {
            var label = TextRenderer.MeasureText(Label ?? string.Empty, Font, Size.Empty, TextFormatFlags.NoPadding);
            return new Size(Scaled(Space) + label.Width + Scaled(Space) + Scaled(CircleSize) + Scaled(ArrowWidth) + Scaled(2),
                Math.Max(label.Height, Scaled(CircleSize)) + Scaled(8));
        }

        private Rectangle ArrowBounds => new(Width - Scaled(ArrowWidth), 0, Scaled(ArrowWidth), Height);

        private Rectangle CircleBounds => new(Width - Scaled(ArrowWidth) - Scaled(CircleSize) - Scaled(1), (Height - Scaled(CircleSize)) / 2, Scaled(CircleSize), Scaled(CircleSize));

        protected override void OnPaint(PaintEventArgs e)
        {
            var theme = EditorTheme.Current;
            var graphics = e.Graphics;
            var foreground = Enabled ? theme.Foreground : theme.Muted;
            Owner?.Renderer.DrawButtonBackground(new ToolStripItemRenderEventArgs(graphics, this));
            var circle = CircleBounds;
            TextRenderer.DrawText(graphics, Label, Font, new Rectangle(Scaled(Space), 0, circle.Left - Scaled(Space), Height), foreground,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            var state = graphics.Save();
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            DrawColor(graphics, circle, _selectedColor, Unit);
            using (var border = new Pen(theme.IsHighContrast ? theme.Foreground : theme.Muted, Unit))
            {
                graphics.DrawEllipse(border, circle);
            }

            var arrow = ArrowBounds;
            graphics.Restore(state);
            CustomToolStripProfessionalRenderer.DrawChevron(graphics, new PointF(arrow.Left + arrow.Width / 2f, arrow.Height / 2f), 3 * Unit, foreground, ArrowDirection.Down);
        }

        /// <summary>
        /// A circle with the color: white with a red line for transparent, on squares when the color lets something through
        /// </summary>
        private static void DrawColor(Graphics graphics, Rectangle circle, Color color, float unit)
        {
            if (color.A < 255)
            {
                using var squares = new HatchBrush(HatchStyle.LargeCheckerBoard, color.A == 0 ? Color.White : Color.LightGray, Color.White);
                graphics.FillEllipse(squares, circle);
            }

            if (color.A > 0)
            {
                using var brush = new SolidBrush(color);
                graphics.FillEllipse(brush, circle);
                return;
            }

            float inset = circle.Width * 0.146f;
            using var pen = new Pen(Color.FromArgb(229, 52, 43), 1.6f * unit);
            graphics.DrawLine(pen, circle.Left + inset, circle.Bottom - inset, circle.Right - inset, circle.Top + inset);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _isOverArrow = ArrowBounds.Contains(e.Location);
            if (_isOverArrow)
            {
                _hoverTimer.Stop();
            }
            else if (!_hoverTimer.Enabled && _popup == null && Enabled && (DateTime.UtcNow - _popupClosed).TotalMilliseconds > HoverDelay)
            {
                _hoverTimer.Start();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverTimer.Stop();
            _isOverArrow = false;
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            // The picker loses the keyboard with this click and closes: the click doesn't open it again, however long the button is held
            _isClosingClick = _popup is { IsClosing: true } || _popup == null && (DateTime.UtcNow - _popupClosed).TotalMilliseconds < 250;
            base.OnMouseDown(e);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            _hoverTimer.Stop();
            bool isClosingClick = _isClosingClick;
            _isClosingClick = false;
            // The arrow still leads from the quick picker to the full one
            if (isClosingClick && (_wasFull || !_isOverArrow))
            {
                return;
            }

            ShowPopup(_isOverArrow, activate: true);
        }

        private void ShowPopup(bool isFull, bool activate)
        {
            if (Owner?.FindForm() is not { } window)
            {
                return;
            }

            if (_popup is { IsClosing: true })
            {
                _popup.Close();
            }

            if (_popup != null)
            {
                _popup.ShowMode(isFull);
                _popup.Activate();
                return;
            }

            var circle = CircleBounds;
            circle.Offset(Bounds.Location);
            _popup = new ColorPopup(window.Handle, Owner.RectangleToScreen(Bounds), Owner.RectangleToScreen(circle).Left, Label, AllowsTransparent, SelectedColor);
            _popup.ColorChanged += (_, color) =>
            {
                SelectedColor = color;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedColor)));
            };
            // The tool tip would be on top of the picker
            var toolStrip = Owner;
            toolStrip.ShowItemToolTips = false;
            _popup.Closed += (sender, _) =>
            {
                _wasFull = ((ColorPopup)sender).IsFull;
                if (!toolStrip.IsDisposed)
                {
                    toolStrip.ShowItemToolTips = true;
                }

                _popup = null;
                _popupClosed = DateTime.UtcNow;
            };
            _popup.Show(isFull, activate);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _hoverTimer.Dispose();
                _popup?.Close();
            }

            base.Dispose(disposing);
        }
    }
}
