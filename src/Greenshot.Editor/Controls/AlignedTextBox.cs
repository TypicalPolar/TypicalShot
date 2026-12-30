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
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// A text box with several lines which can also have its text in the middle or at the bottom. Windows only knows left, center and
    /// right, but the area in which the lines are written can be moved inside the box.
    /// </summary>
    internal sealed class AlignedTextBox : TextBox
    {
        private const int WM_GETFONT = 0x31;
        private const int EM_GETRECT = 0xB2;
        private const int EM_SETRECT = 0xB3;
        private const int EM_LINESCROLL = 0xB6;
        private const int EM_GETLINECOUNT = 0xBA;
        private const int EM_GETFIRSTVISIBLELINE = 0xCE;

        private StringAlignment _verticalAlignment = StringAlignment.Near;
        private bool _isAligning;

        public AlignedTextBox()
        {
            Multiline = true;
        }

        /// <summary>
        /// Where the lines are: Near is the top
        /// </summary>
        public StringAlignment VerticalAlignment
        {
            get => _verticalAlignment;
            set
            {
                if (_verticalAlignment != value)
                {
                    _verticalAlignment = value;
                    AlignLines();
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            AlignLines();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            AlignLines();
        }

        // Windows makes the area as large as the box again for another size or font
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            AlignLines();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            AlignLines();
        }

        private void AlignLines()
        {
            if (!IsHandleCreated || _isAligning)
            {
                return;
            }

            _isAligning = true;
            try
            {
                int lines = (int) SendMessage(Handle, EM_GETLINECOUNT, IntPtr.Zero, IntPtr.Zero);
                // More text than fits starts at the top, so it can be scrolled
                int space = Math.Max(0, ClientSize.Height - lines * GetLineHeight());
                // The height of the finished text: Graphics.DrawString leaves an eighth of the font size below the last line, and the
                // box is a pixel higher than the area it draws in
                float height = lines * Font.GetHeight(96) + Font.Size / 8 + 1;
                float share = _verticalAlignment switch
                {
                    StringAlignment.Center => 0.5f,
                    StringAlignment.Far => 1,
                    _ => 0
                };
                int top = Math.Max(0, Math.Min(space, (int) Math.Round((ClientSize.Height - height) * share)));

                var area = new Area();
                SendMessage(Handle, EM_GETRECT, IntPtr.Zero, ref area);
                if (area.Top != top || area.Bottom != ClientSize.Height)
                {
                    area.Top = top;
                    area.Bottom = ClientSize.Height;
                    SendMessage(Handle, EM_SETRECT, IntPtr.Zero, ref area);
                    Invalidate();
                }

                if (space > 0)
                {
                    // A new line was scrolled into view before there was room for it
                    int hidden = (int) SendMessage(Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero);
                    if (hidden > 0)
                    {
                        SendMessage(Handle, EM_LINESCROLL, IntPtr.Zero, (IntPtr) (-hidden));
                    }
                }
            }
            finally
            {
                _isAligning = false;
            }
        }

        /// <summary>
        /// As Windows places the lines, that can be a pixel more than Font.Height
        /// </summary>
        private int GetLineHeight()
        {
            using var graphics = CreateGraphics();
            IntPtr context = graphics.GetHdc();
            try
            {
                IntPtr previous = SelectObject(context, SendMessage(Handle, WM_GETFONT, IntPtr.Zero, IntPtr.Zero));
                // The first field is the height
                var metrics = new int[32];
                bool known = GetTextMetrics(context, metrics);
                SelectObject(context, previous);
                return known ? metrics[0] : Font.Height;
            }
            finally
            {
                graphics.ReleaseHdc(context);
            }
        }

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr context, IntPtr item);

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetTextMetrics(IntPtr context, [Out] int[] metrics);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, ref Area area);

        [StructLayout(LayoutKind.Sequential)]
        private struct Area
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
    }
}
