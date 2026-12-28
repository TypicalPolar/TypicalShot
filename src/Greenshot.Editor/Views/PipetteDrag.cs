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
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Dapplo.Windows.Common.Structs;
using Dapplo.Windows.Messages.Enums;
using Dapplo.Windows.User32;
using Color = System.Drawing.Color;

namespace Greenshot.Editor.Views
{
    /// <summary>
    /// Pick a color from the screen: hold the mouse button on the pipette, drag it to the color and release it. Esc stops.
    /// </summary>
    internal sealed class PipetteDrag
    {
        private readonly Window _window;
        private readonly Func<Cursor> _cursor;
        private readonly Action<Color> _picked;
        private MovableShowColorWindow _showColorWindow;

        /// <param name="window">The window with the pipette, its handle must exist when the drag starts</param>
        /// <param name="cursor">The cursor while dragging, can return null</param>
        /// <param name="picked">Called with the color under the mouse when the button is released</param>
        public PipetteDrag(Window window, Func<Cursor> cursor, Action<Color> picked)
        {
            _window = window;
            _cursor = cursor;
            _picked = picked;
        }

        public bool IsDragging { get; private set; }

        public void Start()
        {
            User32Api.SetCapture(new WindowInteropHelper(_window).Handle);
            IsDragging = true;
            if (_cursor() is { } cursor)
            {
                Mouse.OverrideCursor = cursor;
            }

            _showColorWindow ??= new MovableShowColorWindow();
            _showColorWindow.Show();
            Move();
        }

        public void Close()
        {
            _showColorWindow?.Close();
            _showColorWindow = null;
        }

        /// <summary>
        /// The hook of the window, see HwndSource.AddHook
        /// </summary>
        public IntPtr Hook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (!IsDragging)
            {
                return IntPtr.Zero;
            }

            const int escape = 27;
            switch ((WindowsMessages)msg)
            {
                case WindowsMessages.WM_MOUSEMOVE:
                    Move();
                    handled = true;
                    break;
                case WindowsMessages.WM_LBUTTONUP:
                    // Before the capture is released, that ends the drag
                    var color = _showColorWindow?.Color;
                    Stop();
                    User32Api.ReleaseCapture();
                    if (color != null)
                    {
                        _picked(color.Value);
                    }

                    handled = true;
                    break;
                case WindowsMessages.WM_KEYDOWN when (int)wParam == escape:
                    Stop();
                    User32Api.ReleaseCapture();
                    handled = true;
                    break;
                case WindowsMessages.WM_CAPTURECHANGED:
                    Stop();
                    break;
            }

            return IntPtr.Zero;
        }

        private void Stop()
        {
            IsDragging = false;
            Mouse.OverrideCursor = null;
            _showColorWindow?.Hide();
        }

        private void Move()
        {
            var position = System.Windows.Forms.Cursor.Position;
            _showColorWindow?.MoveTo(new NativePoint(position.X, position.Y));
        }
    }
}
