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

namespace Greenshot.Base.Wpf
{
    /// <summary>
    /// What an entry of the page list (PageListTabControlStyle in SettingsStyles.xaml) shows besides its header
    /// </summary>
    public static class PageList
    {
        public static readonly DependencyProperty SymbolProperty = DependencyProperty.RegisterAttached("Symbol", typeof(string), typeof(PageList));

        public static readonly DependencyProperty EndsGroupProperty = DependencyProperty.RegisterAttached("EndsGroup", typeof(bool), typeof(PageList));

        /// <summary>
        /// The icon left of the header, a name of <see cref="UiIcons"/>
        /// </summary>
        public static string GetSymbol(DependencyObject element) => (string)element.GetValue(SymbolProperty);

        public static void SetSymbol(DependencyObject element, string value) => element.SetValue(SymbolProperty, value);

        /// <summary>
        /// A line below the entry separates it from the next ones
        /// </summary>
        public static bool GetEndsGroup(DependencyObject element) => (bool)element.GetValue(EndsGroupProperty);

        public static void SetEndsGroup(DependencyObject element, bool value) => element.SetValue(EndsGroupProperty, value);
    }
}
