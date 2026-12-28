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
using System.Windows.Forms;
using Greenshot.Base.Controls;
using Greenshot.Base.Wpf;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// The place of a text in its box, both directions with one click: the drop down is a grid of three by three
    /// </summary>
    public class ToolStripAlignmentButton : ToolStripDropDownButton, INotifyPropertyChanged
    {
        private const int Count = 3;
        private readonly ToolStripButton[] _cells = new ToolStripButton[Count * Count];
        private StringAlignment _horizontal = StringAlignment.Center;
        private StringAlignment _vertical = StringAlignment.Center;

        public event PropertyChangedEventHandler PropertyChanged;

        public ToolStripAlignmentButton()
        {
            var grid = new ToolStripDropDown
            {
                LayoutStyle = ToolStripLayoutStyle.Flow,
                Padding = new Padding(4)
            };
            // A drop down is a list by default
            var layout = (FlowLayoutSettings)grid.LayoutSettings;
            layout.FlowDirection = FlowDirection.LeftToRight;
            layout.WrapContents = true;
            for (int index = 0; index < _cells.Length; index++)
            {
                var cell = new ToolStripButton
                {
                    DisplayStyle = ToolStripItemDisplayStyle.Image,
                    Padding = new Padding(3),
                    Margin = new Padding(1),
                    Tag = index
                };
                cell.Click += CellClick;
                _cells[index] = cell;
                grid.Items.Add(cell);
                layout.SetFlowBreak(cell, index % Count == Count - 1);
            }

            DropDown = grid;
        }

        /// <summary>
        /// Left, center or right
        /// </summary>
        public StringAlignment HorizontalAlignment
        {
            get => _horizontal;
            set => Set(value, _vertical);
        }

        /// <summary>
        /// Top, middle or bottom
        /// </summary>
        public StringAlignment VerticalAlignment
        {
            get => _vertical;
            set => Set(_horizontal, value);
        }

        /// <summary>
        /// Show the icons, call it when the tool strip gets its images
        /// </summary>
        public void BindIcons()
        {
            for (int index = 0; index < _cells.Length; index++)
            {
                EditorIcons.Bind(_cells[index], SymbolBitmap.PlacePrefix + index % Count + index / Count);
            }

            UpdateState();
        }

        /// <summary>
        /// The names of the columns and rows, e.g. "Left" and "Top": a screen reader reads both, they are the tool tip too
        /// </summary>
        public void SetTexts(string text, string[] horizontal, string[] vertical)
        {
            Text = text;
            for (int index = 0; index < _cells.Length; index++)
            {
                _cells[index].Text = vertical[index / Count] + ", " + horizontal[index % Count];
            }

            UpdateState();
        }

        private void CellClick(object sender, EventArgs e)
        {
            int index = (int)((ToolStripItem)sender).Tag;
            Set((StringAlignment)(index % Count), (StringAlignment)(index / Count));
        }

        private void Set(StringAlignment horizontal, StringAlignment vertical)
        {
            bool horizontalChanged = horizontal != _horizontal;
            bool verticalChanged = vertical != _vertical;
            _horizontal = horizontal;
            _vertical = vertical;
            UpdateState();
            if (horizontalChanged)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HorizontalAlignment)));
            }

            if (verticalChanged)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(VerticalAlignment)));
            }
        }

        private void UpdateState()
        {
            int selected = (int)_vertical * Count + (int)_horizontal;
            for (int index = 0; index < _cells.Length; index++)
            {
                _cells[index].Checked = index == selected;
            }

            if (IconBinder.GetSource(_cells[selected]) != null)
            {
                EditorIcons.Bind(this, SymbolBitmap.PlacePrefix + (int)_horizontal + (int)_vertical);
            }

            AccessibleDescription = _cells[selected].Text;
        }
    }
}
