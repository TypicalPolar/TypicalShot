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

using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;

namespace Greenshot.Base.Wpf
{
    /// <summary>
    /// One setting in a <see cref="RowsPanel"/>: its name on the left, below it an optional explanation, and the control on the right:
    /// <code>&lt;wpf:SettingRow Header="{wpf:Text Settings.Language}"&gt;&lt;ComboBox .../&gt;&lt;/wpf:SettingRow&gt;</code>
    /// The control gets the header as its name for a screen reader, unless it has one. A setting which is on or off is a CheckBox
    /// without this row, SettingsStyles.xaml draws it as a row with a switch.
    /// </summary>
    public class SettingRow : ContentControl
    {
        public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(nameof(Header), typeof(string), typeof(SettingRow));

        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(nameof(Description), typeof(string), typeof(SettingRow));

        public static readonly DependencyProperty HeaderWidthProperty = DependencyProperty.Register(nameof(HeaderWidth), typeof(GridLength), typeof(SettingRow),
            new PropertyMetadata(new GridLength(1, GridUnitType.Star)));

        public static readonly DependencyProperty ContentWidthProperty = DependencyProperty.Register(nameof(ContentWidth), typeof(GridLength), typeof(SettingRow),
            new PropertyMetadata(GridLength.Auto));

        /// <summary>
        /// The name of the setting
        /// </summary>
        public string Header
        {
            get => (string)GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        /// <summary>
        /// What the setting does, below the name
        /// </summary>
        public string Description
        {
            get => (string)GetValue(DescriptionProperty);
            set => SetValue(DescriptionProperty, value);
        }

        /// <summary>
        /// The width of the name, all the room the control leaves when not set
        /// </summary>
        public GridLength HeaderWidth
        {
            get => (GridLength)GetValue(HeaderWidthProperty);
            set => SetValue(HeaderWidthProperty, value);
        }

        /// <summary>
        /// The width of the control, its own when not set; "*" for a box which takes the rest of the row
        /// </summary>
        public GridLength ContentWidth
        {
            get => (GridLength)GetValue(ContentWidthProperty);
            set => SetValue(ContentWidthProperty, value);
        }

        protected override void OnContentChanged(object oldContent, object newContent)
        {
            base.OnContentChanged(oldContent, newContent);
            // A panel with several controls names them itself
            if (newContent is Control control
                && DependencyPropertyHelper.GetValueSource(control, AutomationProperties.NameProperty).BaseValueSource == BaseValueSource.Default
                && AutomationProperties.GetLabeledBy(control) == null)
            {
                control.SetBinding(AutomationProperties.NameProperty, new Binding(nameof(Header)) { Source = this, TargetNullValue = string.Empty });
            }
        }
    }
}
