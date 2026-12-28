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
using System.Linq;
using System.Windows.Forms;
using Greenshot.Base.Core;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// The parts of the title row which Windows handles, with the numbers of WM_NCHITTEST
    /// </summary>
    public enum TitleBarPart
    {
        None = 0,
        Caption = 2,
        SystemMenu = 3,
        Minimize = 8,
        Maximize = 9,
        Close = 20
    }

    /// <summary>
    /// The first row of the editor: the icon, the menu, the actions and the buttons of the window. It takes the place of the title bar
    /// of Windows. The mouse passes through everything which isn't a menu or a button (see <see cref="ToolStripMouse"/>) to the window,
    /// which tells Windows what is there: so moving, a double click, the system menu and the snap layouts are those of Windows.
    /// </summary>
    public sealed class EditorTitleBar : Panel
    {
        private const int WmNcHitTest = 0x84;
        private static readonly IntPtr HtTransparent = new(-1);
        private const int RowHeight = 38;
        private const int ButtonWidth = 42;
        private const int IconSize = 20;
        private const int Space = 9;
        // The title is left out when it has less space
        private const int MinimumTitleWidth = 70;

        private static readonly TitleBarPart[] Buttons = { TitleBarPart.Minimize, TitleBarPart.Maximize, TitleBarPart.Close };

        private readonly ToolStrip _menu;
        private readonly ToolStrip _actions;
        private Image _icon;
        private TitleBarPart _hotPart;
        private TitleBarPart _pressedPart;
        private bool _isActive = true;
        private bool _isMaximized;
        private bool _isPlacing;
        private bool _isRetrying;
        private string _title;

        public EditorTitleBar(ToolStrip menu, ToolStrip actions)
        {
            _menu = menu;
            _actions = actions;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Dock = DockStyle.Top;
            foreach (var toolStrip in new[] { menu, actions })
            {
                toolStrip.Dock = DockStyle.None;
                toolStrip.AutoSize = false;
                toolStrip.Stretch = false;
                toolStrip.CanOverflow = true;
                toolStrip.GripStyle = ToolStripGripStyle.Hidden;
                Controls.Add(toolStrip);
                toolStrip.LayoutCompleted += (_, _) =>
                {
                    PerformLayout();
                    TakeOutOfOverflow(toolStrip);
                };
            }
        }

        private int Scaled(int value) => (int)Math.Round(value * (double)DeviceDpi / IconSizing.DefaultDpi);

        /// <summary>
        /// The height of the row for the DPI
        /// </summary>
        /// <param name="iconSize">int with the size of the icons on the buttons in pixels, the row is higher for large ones</param>
        public void ApplyDpi(int iconSize)
        {
            Height = Math.Max(Scaled(RowHeight), iconSize + Scaled(16));
            _icon?.Dispose();
            _icon = null;
            PerformLayout();
            Invalidate();
        }

        /// <summary>
        /// The name of the capture, shown where the menu leaves space
        /// </summary>
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                Invalidate();
            }
        }

        public bool IsActive
        {
            set
            {
                _isActive = value;
                Invalidate();
            }
        }

        public bool IsMaximized
        {
            set
            {
                if (_isMaximized != value)
                {
                    _isMaximized = value;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// The window button under the mouse
        /// </summary>
        public TitleBarPart HotPart
        {
            get => _hotPart;
            set
            {
                if (_hotPart != value)
                {
                    _hotPart = value;
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// The window button on which the mouse was pressed
        /// </summary>
        public TitleBarPart PressedPart
        {
            get => _pressedPart;
            set
            {
                _pressedPart = value;
                Invalidate();
            }
        }

        public static bool IsButton(TitleBarPart part) => Array.IndexOf(Buttons, part) >= 0;

        /// <summary>
        /// What is at the place in this row, None outside of it
        /// </summary>
        public TitleBarPart PartAt(Point location)
        {
            if (!ClientRectangle.Contains(location))
            {
                return TitleBarPart.None;
            }

            foreach (var button in Buttons)
            {
                if (BoundsOf(button).Contains(location))
                {
                    return button;
                }
            }

            return location.X < Scaled(Space) + Scaled(IconSize) ? TitleBarPart.SystemMenu : TitleBarPart.Caption;
        }

        private Rectangle BoundsOf(TitleBarPart button)
        {
            int width = Scaled(ButtonWidth);
            return new Rectangle(Width - (Buttons.Length - Array.IndexOf(Buttons, button)) * width, 0, width, Height - 1);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            // Placing a strip lays it out, which would come back here
            if (_menu == null || Width <= 0 || _isPlacing)
            {
                return;
            }

            _isPlacing = true;
            try
            {
                PlaceStrips();
            }
            finally
            {
                _isPlacing = false;
            }

            Invalidate();
        }

        private void PlaceStrips()
        {
            int left = Scaled(Space) + Scaled(IconSize) + Scaled(5);
            int right = Width - Buttons.Length * Scaled(ButtonWidth) - Scaled(6);
            // In a narrow window the destinations go into the overflow before the menu does
            int needed = _actions.Padding.Horizontal + 2 + _actions.OverflowButton.GetPreferredSize(Size.Empty).Width
                         + _actions.Items.Cast<ToolStripItem>().Where(item => item.Available && item.Tag == null).Sum(WidthOf);
            int space = Math.Max(0, right - left);
            int actionsWidth = Math.Min(WidthOf(_actions), Math.Min(space, Math.Max(needed, space - WidthOf(_menu))));
            int menuWidth = Math.Min(WidthOf(_menu), Math.Max(0, right - actionsWidth - left));
            Place(_menu, left, menuWidth);
            Place(_actions, right - actionsWidth, actionsWidth);
        }

        /// <summary>
        /// The width for all items. ToolStrip.GetPreferredSize leaves out those which are in the overflow, they would stay there.
        /// </summary>
        private static int WidthOf(ToolStrip toolStrip) => toolStrip.Padding.Horizontal + 2 + toolStrip.Items.Cast<ToolStripItem>()
            .Where(item => item.Available).Sum(WidthOf);

        private static int WidthOf(ToolStripItem item) => item.GetPreferredSize(Size.Empty).Width + item.Margin.Horizontal;

        private static bool IsOverflowNotNeeded(ToolStrip toolStrip) =>
            toolStrip.Width >= WidthOf(toolStrip) && toolStrip.Items.Cast<ToolStripItem>().Any(item => item.Placement == ToolStripItemPlacement.Overflow);

        /// <summary>
        /// While a strip is laying out its items it ignores the wider size it gets: once more when that is done, e.g. after an icon has arrived
        /// </summary>
        private void TakeOutOfOverflow(ToolStrip toolStrip)
        {
            if (_isRetrying || !IsHandleCreated || !IsOverflowNotNeeded(toolStrip))
            {
                return;
            }

            _isRetrying = true;
            BeginInvoke(new MethodInvoker(() =>
            {
                if (!toolStrip.IsDisposed)
                {
                    toolStrip.PerformLayout();
                }

                _isRetrying = false;
            }));
        }

        private void Place(ToolStrip toolStrip, int left, int width)
        {
            // As high as the row, the space above and below the items keeps them in its middle, however high they turn out
            int height = Height - 1;
            int itemHeight = toolStrip.Items.Cast<ToolStripItem>().Where(item => item.Available && item is not ToolStripSeparator)
                .Select(item => item.GetPreferredSize(Size.Empty).Height).DefaultIfEmpty(height).Max();
            int above = Math.Max(0, (height - itemHeight) / 2);
            var padding = new Padding(toolStrip.Padding.Left, above, toolStrip.Padding.Right, Math.Max(0, height - itemHeight - above));
            if (toolStrip.Padding != padding)
            {
                toolStrip.Padding = padding;
            }

            var bounds = new Rectangle(left, 0, width, height);
            if (toolStrip.Bounds != bounds)
            {
                toolStrip.Bounds = bounds;
            }

            // Items which went into the overflow while the strip was smaller stay there without this
            if (IsOverflowNotNeeded(toolStrip))
            {
                toolStrip.PerformLayout();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var theme = EditorTheme.Current;
            var graphics = e.Graphics;
            using (var border = new Pen(theme.Border))
            {
                graphics.DrawLine(border, 0, Height - 1, Width, Height - 1);
            }

            _icon ??= CreateIcon();
            graphics.DrawImage(_icon, Scaled(Space), (Height - 1 - Scaled(IconSize)) / 2, Scaled(IconSize), Scaled(IconSize));

            var title = Rectangle.FromLTRB(_menu.Right + Scaled(12), 0, _actions.Left - Scaled(8), Height - 1);
            if (title.Width >= Scaled(MinimumTitleWidth))
            {
                TextRenderer.DrawText(graphics, _title, Font, title, theme.Muted,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }

            foreach (var button in Buttons)
            {
                DrawButton(graphics, theme, button);
            }
        }

        private Image CreateIcon()
        {
            using var icon = GreenshotResources.GetGreenshotIcon(Scaled(IconSize));
            return icon.ToBitmap();
        }

        private void DrawButton(Graphics graphics, EditorTheme theme, TitleBarPart button)
        {
            var bounds = BoundsOf(button);
            bool isHot = _hotPart == button && (_pressedPart == TitleBarPart.None || _pressedPart == button);
            var foreground = _isActive || isHot ? theme.Foreground : theme.Muted;
            if (isHot)
            {
                bool isPressed = _pressedPart == button;
                var background = isPressed ? theme.Pressed : theme.Hover;
                if (button == TitleBarPart.Close && !theme.IsHighContrast)
                {
                    background = isPressed ? Color.FromArgb(200, 45, 40) : Color.FromArgb(224, 58, 50);
                    foreground = Color.White;
                }

                using var brush = new SolidBrush(background);
                graphics.FillRectangle(brush, bounds);
            }

            var state = graphics.Save();
            float unit = DeviceDpi / (float)IconSizing.DefaultDpi;
            float size = 10 * unit;
            float left = (float)Math.Round(bounds.Left + (bounds.Width - size) / 2), top = (float)Math.Round(bounds.Top + (bounds.Height - size) / 2);
            using var pen = new Pen(foreground, Math.Max(1, (float)Math.Round(unit)));
            switch (button)
            {
                case TitleBarPart.Minimize:
                    graphics.DrawLine(pen, left, top + size / 2, left + size, top + size / 2);
                    break;
                case TitleBarPart.Maximize when _isMaximized:
                    float offset = (float)Math.Round(2 * unit);
                    graphics.DrawRectangle(pen, left, top + offset, size - offset, size - offset);
                    graphics.DrawLines(pen, new[]
                    {
                        new PointF(left + offset, top + offset), new PointF(left + offset, top), new PointF(left + size, top),
                        new PointF(left + size, top + size - offset), new PointF(left + size - offset, top + size - offset)
                    });
                    break;
                case TitleBarPart.Maximize:
                    graphics.DrawRectangle(pen, left, top, size, size);
                    break;
                case TitleBarPart.Close:
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.DrawLine(pen, left, top, left + size, top + size);
                    graphics.DrawLine(pen, left + size, top, left, top + size);
                    break;
            }

            graphics.Restore(state);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WmNcHitTest)
            {
                // To the window below, see ImageEditorForm.TryHandleFrameMessage
                m.Result = HtTransparent;
                return;
            }

            base.WndProc(ref m);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _icon?.Dispose();
                _icon = null;
            }

            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// The tool strips of the title row let the mouse through where they have no item, so the window can be moved there
    /// </summary>
    internal static class ToolStripMouse
    {
        private const int WmNcHitTest = 0x84;

        /// <summary>
        /// Handle the question of Windows what is under the mouse
        /// </summary>
        /// <returns>true when there is no item and the message is answered</returns>
        public static bool TryPassThrough(ToolStrip toolStrip, ref Message m)
        {
            if (m.Msg != WmNcHitTest || toolStrip.Parent is not EditorTitleBar)
            {
                return false;
            }

            var item = toolStrip.GetItemAt(toolStrip.PointToClient(ToPoint(m.LParam)));
            if (item != null && item is not ToolStripSeparator)
            {
                return false;
            }

            m.Result = new IntPtr(-1);
            return true;
        }

        /// <summary>
        /// The position of a mouse message, it is negative on a screen left of or above the main one
        /// </summary>
        public static Point ToPoint(IntPtr parameter)
        {
            int position = unchecked((int)parameter.ToInt64());
            return new Point((short)(position & 0xFFFF), (short)(position >> 16));
        }
    }
}
