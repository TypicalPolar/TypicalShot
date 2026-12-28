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
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Greenshot.Plugins.ViewModels;
using Greenshot.Settings.ViewModels;
using Greenshot.Settings.Views;

namespace Greenshot.Plugins.Views
{
    /// <summary>
    /// The plugins tab of the settings, on the <see cref="SettingsViewModel"/> of the settings window. Not in Greenshot Light.
    /// </summary>
    public partial class PluginsSettingsPage : UserControl
    {
        public PluginsSettingsPage()
        {
            InitializeComponent();
        }

        private void ShowOptions_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel viewModel && (sender as FrameworkElement)?.DataContext is PluginViewModel plugin)
            {
                viewModel.SelectedPlugin = plugin;
                FocusLater(AllPluginsButton);
            }
        }

        private void ShowAllPlugins_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel viewModel)
            {
                viewModel.SelectedPlugin = null;
                MoveFocusLater();
            }
        }

        /// <summary>
        /// The button which was clicked is hidden now: the keyboard goes on in what is shown instead, once it is laid out
        /// </summary>
        private void FocusLater(UIElement element) =>
            _ = Dispatcher.BeginInvoke(new Action(() => element.Focus()), DispatcherPriority.Input);

        private void MoveFocusLater() =>
            _ = Dispatcher.BeginInvoke(new Action(() => MoveFocus(new TraversalRequest(FocusNavigationDirection.First))), DispatcherPriority.Input);

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as SettingsWindow)?.SaveAndRestart();
        }

        private void AdministratorSettings_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as SettingsWindow)?.AdministratorSettings_Click(sender, e);
        }
    }
}
