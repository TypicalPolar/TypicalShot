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
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Greenshot.Editor.Controls
{
    [ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
    [ClassInterface(ClassInterfaceType.None)]
    public class ToolStripNumericUpDown : ToolStripControlHost, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public ToolStripNumericUpDown() : base(new NumericUpDown())
        {
        }

        public NumericUpDown NumericUpDown => Control as NumericUpDown;

        /// <summary>
        /// Without the frame of Windows (the tool strip draws one around it) and with arrows in the colors of the editor
        /// </summary>
        public void UseThemedButtons()
        {
            NumericUpDown.BorderStyle = BorderStyle.None;
            var buttons = NumericUpDown.Controls[0];
            buttons.Paint += (_, e) => PaintButtons(buttons, e.Graphics);
            // They are painted by Windows too, on every move of the mouse
            buttons.MouseLeave += (_, _) => buttons.Invalidate();
        }

        private void PaintButtons(Control buttons, Graphics graphics)
        {
            var theme = EditorTheme.Current;
            if (theme.IsHighContrast)
            {
                return;
            }

            graphics.Clear(theme.Window);
            float unit = buttons.DeviceDpi / 96f;
            var mouse = buttons.PointToClient(Cursor.Position);
            int half = buttons.Height / 2;
            using var hover = new SolidBrush(theme.Hover);
            foreach (bool isUp in new[] { true, false })
            {
                var part = new Rectangle(0, isUp ? 0 : half, buttons.Width, isUp ? half : buttons.Height - half);
                if (part.Contains(mouse))
                {
                    graphics.FillRectangle(hover, part);
                }

                CustomToolStripProfessionalRenderer.DrawChevron(graphics, new PointF(part.Width / 2f, part.Top + part.Height / 2f), 2.5f * unit,
                    NumericUpDown.Enabled ? theme.Foreground : theme.Muted, isUp ? ArrowDirection.Up : ArrowDirection.Down);
            }
        }

        public decimal Value
        {
            get { return NumericUpDown.Value; }
            set
            {
                var control = NumericUpDown;
                var clampedValue = Math.Min(control.Maximum, Math.Max(control.Minimum, value));
                control.Value = clampedValue;
            }
        }

        public decimal Minimum
        {
            get { return NumericUpDown.Minimum; }
            set { NumericUpDown.Minimum = value; }
        }

        public decimal Maximum
        {
            get { return NumericUpDown.Maximum; }
            set { NumericUpDown.Maximum = value; }
        }

        public decimal Increment
        {
            get { return NumericUpDown.Increment; }
            set { NumericUpDown.Increment = value; }
        }

        public int DecimalPlaces
        {
            get { return NumericUpDown.DecimalPlaces; }
            set { NumericUpDown.DecimalPlaces = value; }
        }


        protected override void OnSubscribeControlEvents(Control control)
        {
            base.OnSubscribeControlEvents(control);
            NumericUpDown.ValueChanged += _valueChanged;
        }

        protected override void OnUnsubscribeControlEvents(Control control)
        {
            base.OnUnsubscribeControlEvents(control);
            NumericUpDown.ValueChanged -= _valueChanged;
        }

        private void _valueChanged(object sender, EventArgs e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
        }
    }
}