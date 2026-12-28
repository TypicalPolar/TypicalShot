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
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Greenshot.Base.Core;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// ToolStripComboBox containing installed font families, each with its name in the font of the editor and a sample of how it looks,
    /// implementing INotifyPropertyChanged for data binding
    /// </summary>
    public class FontFamilyComboBox : ToolStripComboBox, INotifyPropertyChanged
    {
        // In pixels at 100%
        private const int RowHeight = 24;
        private const int ListWidth = 330;
        private const int SampleWidth = 100;
        private const int SampleSize = 16;
        private const int ShownRows = 16;
        private const string Sample = "AaBbCc";
        private const int CbSetItemHeight = 0x0153;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        public event PropertyChangedEventHandler PropertyChanged;

        private static readonly Lazy<FontFamily[]> SharedFamilies = new Lazy<FontFamily[]>(() => FontFamily.Families);

        /// <summary>
        /// The installed font families, read once and shared by all editors (and the editor prewarm).
        /// FontFamily.Families creates new GDI+ objects for every installed font on each call.
        /// </summary>
        internal static FontFamily[] InstalledFamilies => SharedFamilies.Value;

        public FontFamily FontFamily
        {
            get { return (FontFamily) SelectedItem; }
            set
            {
                if (!SelectedItem.Equals(value))
                {
                    SelectedItem = value;
                }
            }
        }

        public FontFamilyComboBox()
        {
            if (ComboBox != null)
            {
                ComboBox.DataSource = InstalledFamilies;
                ComboBox.DisplayMember = "Name";
                SelectedIndexChanged += BindableToolStripComboBox_SelectedIndexChanged;
                ComboBox.DrawMode = DrawMode.OwnerDrawFixed;
                // Here, because this creates the window again: that must not happen while the list opens
                ComboBox.IntegralHeight = false;
                ComboBox.DrawItem += ComboBox_DrawItem;
                ComboBox.DropDown += (_, _) => SizeList();
                _ = new Frame(ComboBox);
            }
        }

        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            var theme = EditorTheme.Current;
            var foreground = e.ForeColor;
            if (theme.IsHighContrast)
            {
                e.DrawBackground();
            }
            else
            {
                // The highlight of Windows doesn't fit to the colors of the editor
                bool isSelected = e.State.HasFlag(DrawItemState.Selected) && !e.State.HasFlag(DrawItemState.ComboBoxEdit);
                using var background = new SolidBrush(isSelected ? theme.Hover : theme.Window);
                e.Graphics.FillRectangle(background, e.Bounds);
                foreground = theme.WindowText;
            }

            if (e.Index > -1 && Items[e.Index] is FontFamily fontFamily)
            {
                // The field shows only the name, the list also how it looks
                bool isField = e.State.HasFlag(DrawItemState.ComboBoxEdit);
                var name = e.Bounds;
                if (!isField)
                {
                    int space = Scaled(6);
                    var sample = new Rectangle(e.Bounds.Right - Scaled(SampleWidth), e.Bounds.Top, Scaled(SampleWidth) - space, e.Bounds.Height);
                    name = Rectangle.FromLTRB(e.Bounds.Left + space, e.Bounds.Top, sample.Left - space, e.Bounds.Bottom);
                    DrawSample(e.Graphics, fontFamily, sample, foreground);
                }

                TextRenderer.DrawText(e.Graphics, fontFamily.Name, ComboBox.Font, name, foreground,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }

            // Shows the item with the keyboard focus
            e.DrawFocusRectangle();
        }

        private int Scaled(int value) => (int)Math.Round(value * (double)ComboBox.DeviceDpi / IconSizing.DefaultDpi);

        /// <summary>
        /// Wider than the field, with more space between the names. Only the list: the height of the field stays.
        /// </summary>
        private void SizeList()
        {
            SendMessage(ComboBox.Handle, CbSetItemHeight, IntPtr.Zero, new IntPtr(Scaled(RowHeight)));
            ComboBox.DropDownWidth = Scaled(ListWidth);
            ComboBox.DropDownHeight = Scaled(RowHeight) * Math.Min(ShownRows, Math.Max(1, Items.Count)) + 2;
        }

        /// <summary>
        /// Smoothed: many fonts have ugly pixels in small sizes otherwise. A font without the style, or one which can't be drawn, has no sample.
        /// </summary>
        private void DrawSample(Graphics graphics, FontFamily fontFamily, Rectangle bounds, Color color)
        {
            var style = Array.Find(new[] { FontStyle.Regular, FontStyle.Bold, FontStyle.Italic, FontStyle.Bold | FontStyle.Italic }, fontFamily.IsStyleAvailable);
            var previousHint = graphics.TextRenderingHint;
            var previousClip = graphics.Clip;
            try
            {
                using var font = new Font(fontFamily, Scaled(SampleSize), style, GraphicsUnit.Pixel);
                using var brush = new SolidBrush(color);
                using var format = new StringFormat(StringFormatFlags.NoWrap) { LineAlignment = StringAlignment.Center };
                graphics.SetClip(bounds);
                graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
                graphics.DrawString(Sample, font, brush, bounds, format);
            }
            catch (Exception exception) when (exception is ArgumentException or ExternalException)
            {
                // Seen with 'Lucida Sans Typewriter', which said it has the style (BUG-1770): its name is enough
            }
            finally
            {
                graphics.TextRenderingHint = previousHint;
                graphics.Clip = previousClip;
                previousClip.Dispose();
            }
        }

        private void BindableToolStripComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PropertyChanged == null) return;
            PropertyChanged(this, new PropertyChangedEventArgs("Text"));
            PropertyChanged(this, new PropertyChangedEventArgs("FontFamily"));
            PropertyChanged(this, new PropertyChangedEventArgs("SelectedIndex"));
            PropertyChanged(this, new PropertyChangedEventArgs("SelectedItem"));
        }

        /// <summary>
        /// Windows draws a frame and a button which don't fit to the colors of the editor: they are painted over.
        /// The frame around the list is drawn by the tool strip.
        /// </summary>
        private sealed class Frame : NativeWindow
        {
            private const int WmPaint = 0x000F;
            private const int WmPrint = 0x0317;
            private const int WmPrintClient = 0x0318;

            private readonly ComboBox _comboBox;

            public Frame(ComboBox comboBox)
            {
                _comboBox = comboBox;
                comboBox.HandleCreated += (_, _) => AssignHandle(comboBox.Handle);
                if (comboBox.IsHandleCreated)
                {
                    AssignHandle(comboBox.Handle);
                }
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg is not (WmPaint or WmPrint or WmPrintClient) || EditorTheme.Current.IsHighContrast)
                {
                    return;
                }

                using var graphics = m.Msg != WmPaint && m.WParam != IntPtr.Zero ? Graphics.FromHdc(m.WParam) : Graphics.FromHwnd(Handle);
                Paint(graphics);
            }

            private void Paint(Graphics graphics)
            {
                var theme = EditorTheme.Current;
                float unit = _comboBox.DeviceDpi / 96f;
                int button = SystemInformation.VerticalScrollBarWidth;
                var bounds = _comboBox.ClientRectangle;
                using var brush = new SolidBrush(theme.Window);
                const int frame = 3;
                graphics.FillRectangle(brush, 0, 0, bounds.Width, frame);
                graphics.FillRectangle(brush, 0, bounds.Height - frame, bounds.Width, frame);
                graphics.FillRectangle(brush, 0, 0, frame, bounds.Height);
                graphics.FillRectangle(brush, bounds.Width - button - frame, 0, button + frame, bounds.Height);
                CustomToolStripProfessionalRenderer.DrawChevron(graphics, new PointF(bounds.Width - button / 2f - 1, bounds.Height / 2f), 3 * unit,
                    _comboBox.Enabled ? theme.Foreground : theme.Muted, ArrowDirection.Down);
            }
        }
    }
}
