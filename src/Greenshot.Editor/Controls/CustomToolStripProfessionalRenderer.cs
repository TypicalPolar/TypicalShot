/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026  Thomas Braun, Jens Klingen, Robin Krom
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

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Greenshot.Base.Core;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// Prevent having a gradient background in the toolstrip, and the overflow button
    /// See: https://stackoverflow.com/a/16926979
    /// All colors come from the <see cref="EditorTheme"/>, in high contrast the system colors stay.
    /// </summary>
    internal class CustomProfessionalColorTable : ProfessionalColorTable
    {
        private static EditorTheme Theme => EditorTheme.Current;

        private static bool IsThemed => !Theme.IsHighContrast;

        public override Color ToolStripGradientBegin => Theme.Background;

        public override Color ToolStripGradientMiddle => Theme.Background;

        public override Color ToolStripGradientEnd => Theme.Background;

        public override Color OverflowButtonGradientBegin => Theme.Background;

        public override Color OverflowButtonGradientMiddle => Theme.Background;

        public override Color OverflowButtonGradientEnd => Theme.Background;

        public override Color MenuStripGradientBegin => IsThemed ? Theme.Background : base.MenuStripGradientBegin;

        public override Color MenuStripGradientEnd => IsThemed ? Theme.Background : base.MenuStripGradientEnd;

        public override Color StatusStripGradientBegin => IsThemed ? Theme.Background : base.StatusStripGradientBegin;

        public override Color StatusStripGradientEnd => IsThemed ? Theme.Background : base.StatusStripGradientEnd;

        public override Color ToolStripDropDownBackground => IsThemed ? Theme.MenuBackground : base.ToolStripDropDownBackground;

        public override Color ToolStripBorder => IsThemed ? Theme.Border : base.ToolStripBorder;

        public override Color MenuBorder => IsThemed ? Theme.Border : base.MenuBorder;

        public override Color ImageMarginGradientBegin => IsThemed ? Theme.MenuBackground : base.ImageMarginGradientBegin;

        public override Color ImageMarginGradientMiddle => IsThemed ? Theme.MenuBackground : base.ImageMarginGradientMiddle;

        public override Color ImageMarginGradientEnd => IsThemed ? Theme.MenuBackground : base.ImageMarginGradientEnd;

        public override Color MenuItemSelected => IsThemed ? Theme.Hover : base.MenuItemSelected;

        public override Color MenuItemSelectedGradientBegin => IsThemed ? Theme.Hover : base.MenuItemSelectedGradientBegin;

        public override Color MenuItemSelectedGradientEnd => IsThemed ? Theme.Hover : base.MenuItemSelectedGradientEnd;

        public override Color MenuItemBorder => IsThemed ? Theme.Border : base.MenuItemBorder;

        public override Color MenuItemPressedGradientBegin => IsThemed ? Theme.Pressed : base.MenuItemPressedGradientBegin;

        public override Color MenuItemPressedGradientMiddle => IsThemed ? Theme.Pressed : base.MenuItemPressedGradientMiddle;

        public override Color MenuItemPressedGradientEnd => IsThemed ? Theme.Pressed : base.MenuItemPressedGradientEnd;

        public override Color ButtonSelectedHighlight => IsThemed ? Theme.Hover : base.ButtonSelectedHighlight;

        public override Color ButtonSelectedHighlightBorder => IsThemed ? Theme.Border : base.ButtonSelectedHighlightBorder;

        public override Color ButtonSelectedBorder => IsThemed ? Theme.Border : base.ButtonSelectedBorder;

        public override Color ButtonSelectedGradientBegin => IsThemed ? Theme.Hover : base.ButtonSelectedGradientBegin;

        public override Color ButtonSelectedGradientMiddle => IsThemed ? Theme.Hover : base.ButtonSelectedGradientMiddle;

        public override Color ButtonSelectedGradientEnd => IsThemed ? Theme.Hover : base.ButtonSelectedGradientEnd;

        public override Color ButtonPressedHighlight => IsThemed ? Theme.Pressed : base.ButtonPressedHighlight;

        public override Color ButtonPressedHighlightBorder => IsThemed ? Theme.Border : base.ButtonPressedHighlightBorder;

        public override Color ButtonPressedBorder => IsThemed ? Theme.Border : base.ButtonPressedBorder;

        public override Color ButtonPressedGradientBegin => IsThemed ? Theme.Pressed : base.ButtonPressedGradientBegin;

        public override Color ButtonPressedGradientMiddle => IsThemed ? Theme.Pressed : base.ButtonPressedGradientMiddle;

        public override Color ButtonPressedGradientEnd => IsThemed ? Theme.Pressed : base.ButtonPressedGradientEnd;

        public override Color ButtonCheckedHighlight => IsThemed ? Theme.Checked : base.ButtonCheckedHighlight;

        public override Color ButtonCheckedHighlightBorder => IsThemed ? Theme.Border : base.ButtonCheckedHighlightBorder;

        public override Color ButtonCheckedGradientBegin => IsThemed ? Theme.Checked : base.ButtonCheckedGradientBegin;

        public override Color ButtonCheckedGradientMiddle => IsThemed ? Theme.Checked : base.ButtonCheckedGradientMiddle;

        public override Color ButtonCheckedGradientEnd => IsThemed ? Theme.Checked : base.ButtonCheckedGradientEnd;

        public override Color CheckBackground => IsThemed ? Theme.Checked : base.CheckBackground;

        public override Color CheckSelectedBackground => IsThemed ? Theme.Hover : base.CheckSelectedBackground;

        public override Color CheckPressedBackground => IsThemed ? Theme.Pressed : base.CheckPressedBackground;

        public override Color SeparatorDark => IsThemed ? Theme.Border : base.SeparatorDark;

        public override Color SeparatorLight => IsThemed ? Theme.Background : base.SeparatorLight;

        public override Color GripDark => IsThemed ? Theme.Border : base.GripDark;

        public override Color GripLight => IsThemed ? Theme.Background : base.GripLight;
    }

    /// <summary>
    /// ToolStripProfessionalRenderer without having a visual artifact
    /// See: https://stackoverflow.com/a/16926979 and https://stackoverflow.com/a/13418840
    /// The texts and arrows follow the <see cref="EditorTheme"/>.
    /// </summary>
    public class CustomToolStripProfessionalRenderer : ToolStripProfessionalRenderer
    {
        public CustomToolStripProfessionalRenderer() : base(new CustomProfessionalColorTable())
        {
            RoundedEdges = false;
        }

        /// <summary>
        /// The strips have no frame, only a line where they meet the canvas. Opened menus keep theirs.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                base.OnRenderToolStripBorder(e);
                return;
            }

            var strip = e.ToolStrip;
            using var pen = new Pen(EditorTheme.Current.Border);
            if (strip is StatusStrip)
            {
                e.Graphics.DrawLine(pen, 0, 0, strip.Width, 0);
            }
            else if (strip.Dock == DockStyle.Left)
            {
                e.Graphics.DrawLine(pen, strip.Width - 1, 0, strip.Width - 1, strip.Height);
            }
            else if (strip.Parent is ToolStripPanel)
            {
                e.Graphics.DrawLine(pen, 0, strip.Height - 1, strip.Width, strip.Height - 1);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            var theme = EditorTheme.Current;
            if (!theme.IsHighContrast)
            {
                // Items with their own color (e.g. the HDR badge on its yellow background) keep it
                if (!e.Item.Enabled)
                {
                    e.TextColor = theme.Muted;
                }
                else if (e.Item is ToolStripAccentButton)
                {
                    e.TextColor = theme.HighlightText;
                }
                else if (e.TextColor == SystemColors.ControlText || e.TextColor == SystemColors.MenuText || e.TextColor == SystemColors.WindowText)
                {
                    e.TextColor = theme.Foreground;
                }
            }

            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            var theme = EditorTheme.Current;
            if (theme.IsHighContrast)
            {
                base.OnRenderArrow(e);
                return;
            }

            float unit = (float)(e.Item?.Owner?.DeviceDpi ?? IconSizing.DefaultDpi) / IconSizing.DefaultDpi;
            var bounds = e.ArrowRectangle;
            DrawChevron(e.Graphics, new PointF(bounds.Left + bounds.Width / 2f, bounds.Top + bounds.Height / 2f), 3 * unit,
                e.Item?.Enabled == false ? theme.Muted : theme.Foreground, e.Direction);
        }

        /// <summary>
        /// The arrow of a drop down or a sub menu: two thin lines
        /// </summary>
        /// <param name="graphics">Graphics</param>
        /// <param name="center">PointF</param>
        /// <param name="size">Half of its width</param>
        /// <param name="color">Color</param>
        /// <param name="direction">ArrowDirection</param>
        internal static void DrawChevron(Graphics graphics, PointF center, float size, Color color, ArrowDirection direction)
        {
            float tip = direction is ArrowDirection.Up or ArrowDirection.Left ? -size / 2 : size / 2;
            var points = direction is ArrowDirection.Up or ArrowDirection.Down
                ? new[] { new PointF(center.X - size, center.Y - tip), new PointF(center.X, center.Y + tip), new PointF(center.X + size, center.Y - tip) }
                : new[] { new PointF(center.X - tip, center.Y - size), new PointF(center.X + tip, center.Y), new PointF(center.X - tip, center.Y + size) };
            var state = graphics.Save();
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            using var pen = new Pen(color, size * 0.43f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            graphics.DrawLines(pen, points);
            graphics.Restore(state);
        }

        /// <summary>
        /// Buttons are filled with rounded corners, without a frame
        /// </summary>
        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
        {
            if (EditorTheme.Current.IsHighContrast || e.Item is not ToolStripButton button)
            {
                base.OnRenderButtonBackground(e);
                return;
            }

            FillButton(e, button.Checked);
        }

        protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e)
        {
            if (EditorTheme.Current.IsHighContrast)
            {
                base.OnRenderDropDownButtonBackground(e);
                return;
            }

            FillButton(e, false);
        }

        /// <summary>
        /// A checked menu item: its icon on a green square, a check mark when it has no icon
        /// </summary>
        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            var theme = EditorTheme.Current;
            if (theme.IsHighContrast)
            {
                base.OnRenderItemCheck(e);
                return;
            }

            var bounds = e.ImageRectangle;
            using (var brush = new SolidBrush(theme.Checked))
            {
                e.Graphics.FillRectangle(brush, Rectangle.Inflate(bounds, 2, 2));
            }

            if (e.Item.Image != null)
            {
                return;
            }

            var state = e.Graphics.Save();
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float unit = bounds.Height / 16f, x = bounds.Left + bounds.Width / 2f, y = bounds.Top + bounds.Height / 2f;
            using var pen = new Pen(theme.CheckedIconBottom, 1.7f * unit) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            e.Graphics.DrawLines(pen, new[] { new PointF(x - 4 * unit, y), new PointF(x - 1.2f * unit, y + 3 * unit), new PointF(x + 4.2f * unit, y - 3 * unit) });
            e.Graphics.Restore(state);
        }

        /// <summary>
        /// The button for the items which don't fit: a small arrow in the color of the texts, the one of Windows is always black
        /// </summary>
        protected override void OnRenderOverflowButtonBackground(ToolStripItemRenderEventArgs e)
        {
            var theme = EditorTheme.Current;
            if (theme.IsHighContrast)
            {
                base.OnRenderOverflowButtonBackground(e);
                return;
            }

            FillButton(e, false);
            float unit = (float)(e.Item.Owner?.DeviceDpi ?? IconSizing.DefaultDpi) / IconSizing.DefaultDpi;
            bool isHorizontal = e.ToolStrip.Orientation == Orientation.Horizontal;
            DrawChevron(e.Graphics, new PointF(e.Item.Width / 2f, e.Item.Height / 2f), 3 * unit, theme.Foreground, isHorizontal ? ArrowDirection.Down : ArrowDirection.Right);
        }

        private static void FillButton(ToolStripItemRenderEventArgs e, bool isChecked)
        {
            var theme = EditorTheme.Current;
            bool isEnabled = e.Item.Enabled;
            Color? color = e.Item is ToolStripAccentButton ? (!isEnabled ? theme.Hover : e.Item.Pressed || e.Item.Selected ? theme.HighlightHover : theme.Highlight)
                : isEnabled && e.Item.Pressed ? theme.Pressed
                : isChecked ? theme.Checked
                : isEnabled && e.Item.Selected ? theme.Hover
                : null;
            if (color == null || e.Item.Width < 3 || e.Item.Height < 3)
            {
                return;
            }

            float corner = 8f * (e.Item.Owner?.DeviceDpi ?? IconSizing.DefaultDpi) / IconSizing.DefaultDpi;
            var bounds = new RectangleF(0, 0, e.Item.Width, e.Item.Height);
            using var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, corner, corner, 180, 90);
            path.AddArc(bounds.Right - corner, bounds.Top, corner, corner, 270, 90);
            path.AddArc(bounds.Right - corner, bounds.Bottom - corner, corner, corner, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - corner, corner, corner, 90, 90);
            path.CloseFigure();
            var state = e.Graphics.Save();
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            using var brush = new SolidBrush(color.Value);
            e.Graphics.FillPath(brush, path);
            e.Graphics.Restore(state);
        }

        /// <summary>
        /// Between buttons a thin line, not as long as the buttons. Menus keep their own.
        /// </summary>
        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            var theme = EditorTheme.Current;
            if (theme.IsHighContrast || e.ToolStrip is ToolStripDropDown)
            {
                base.OnRenderSeparator(e);
                return;
            }

            using var pen = new Pen(theme.Border);
            int length = (e.Vertical ? e.Item.Height : e.Item.Width) * 2 / 3;
            if (e.Vertical)
            {
                int top = (e.Item.Height - length) / 2;
                e.Graphics.DrawLine(pen, e.Item.Width / 2, top, e.Item.Width / 2, top + length);
            }
            else
            {
                int left = (e.Item.Width - length) / 2;
                e.Graphics.DrawLine(pen, left, e.Item.Height / 2, left + length, e.Item.Height / 2);
            }
        }

        /// <summary>
        /// The icon of a disabled item is only fainter. The gray version of Windows is brighter than the normal icon on a dark background.
        /// </summary>
        protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
        {
            if (e.Image == null || EditorTheme.Current.IsHighContrast)
            {
                base.OnRenderItemImage(e);
                return;
            }

            if (e.Item.Enabled)
            {
                // The base draws the frame of Windows around a checked menu item, OnRenderItemCheck has filled it already
                e.Graphics.DrawImage(e.Image, e.ImageRectangle);
                return;
            }

            using var attributes = new ImageAttributes();
            attributes.SetColorMatrix(new ColorMatrix { Matrix33 = 0.35f });
            e.Graphics.DrawImage(e.Image, e.ImageRectangle, 0, 0, e.Image.Width, e.Image.Height, GraphicsUnit.Pixel, attributes);
        }
    }

    /// <summary>
    /// The main button of a tool strip, filled with the accent color
    /// </summary>
    internal sealed class ToolStripAccentButton : ToolStripButton
    {
    }
}
