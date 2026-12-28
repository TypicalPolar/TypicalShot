/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom, Francis Noel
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

using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Greenshot.Base.Threading;
using Greenshot.Plugin.T3Code.ViewModels;
using log4net;

namespace Greenshot.Plugin.T3Code.Views;

/// <summary>
/// The view of a <see cref="T3SendViewModel"/>
/// </summary>
public partial class T3SendWindow : Window
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(T3SendWindow));
    private readonly T3SendViewModel _viewModel;
    private readonly CancellationTokenSource _closed = new CancellationTokenSource();
    private T3SendChoice _choice;

    public T3SendWindow(T3SendViewModel viewModel)
    {
        _viewModel = viewModel;
        InitializeComponent();
        DataContext = viewModel;
        if (viewModel.IsText)
        {
            // The list keeps its height, the text comes on top of it
            Height += 180;
        }

        viewModel.PropertyChanged += ViewModel_PropertyChanged;
        Loaded += (_, _) =>
        {
            Activate();
            SearchBox.Focus();
            _viewModel.LoadAsync(_closed.Token).FireAndLog("Read the threads of T3 Code", Log);
        };
        Closed += (_, _) =>
        {
            viewModel.PropertyChanged -= ViewModel_PropertyChanged;
            _closed.Cancel();
        };
    }

    /// <summary>
    /// Show the window modally (on the UI thread)
    /// </summary>
    /// <returns>the choice of the user, null when discarded</returns>
    public static T3SendChoice Show(T3SendViewModel viewModel)
    {
        var window = new T3SendWindow(viewModel);
        return window.ShowDialog() == true ? window._choice : null;
    }

    private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(T3SendViewModel.Items):
                var view = new ListCollectionView((System.Collections.IList)_viewModel.Items);
                view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(T3TargetItem.Project)));
                TargetList.ItemsSource = view;
                break;
            case nameof(T3SendViewModel.Selected) when _viewModel.Selected != null:
                TargetList.ScrollIntoView(_viewModel.Selected);
                break;
        }
    }

    /// <summary>
    /// The arrow keys change the thread while the keyboard stays in the search box
    /// </summary>
    private void SearchBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        int step = e.Key == Key.Down ? 1 : e.Key == Key.Up ? -1 : 0;
        int index = TargetList.SelectedIndex + step;
        if (step == 0 || index < 0 || index >= TargetList.Items.Count)
        {
            return;
        }

        TargetList.SelectedIndex = index;
        e.Handled = true;
    }

    private void TargetList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if ((e.OriginalSource as FrameworkElement)?.DataContext is T3TargetItem)
        {
            Accept();
        }
    }

    /// <summary>
    /// Add or remove other computers, then list the threads again
    /// </summary>
    private void Computers_Click(object sender, RoutedEventArgs e)
    {
        var viewModel = new T3ComputersViewModel(_viewModel.Computers);
        new T3ComputersWindow(viewModel) { Owner = this }.ShowDialog();
        if (viewModel.HasChanged)
        {
            _viewModel.LoadAsync(_closed.Token).FireAndLog("Read the threads of T3 Code", Log);
        }

        SearchBox.Focus();
    }

    private void Send_Click(object sender, RoutedEventArgs e) => Accept();

    private void Accept()
    {
        if (!_viewModel.CanSend)
        {
            return;
        }

        _choice = _viewModel.Accept();
        DialogResult = true;
    }
}
