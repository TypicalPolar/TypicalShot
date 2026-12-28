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

using System.Threading;
using System.Windows;
using Greenshot.Base.Threading;
using Greenshot.Plugin.T3Code.ViewModels;
using log4net;

namespace Greenshot.Plugin.T3Code.Views;

/// <summary>
/// The view of a <see cref="T3ComputersViewModel"/>
/// </summary>
public partial class T3ComputersWindow : Window
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(T3ComputersWindow));
    private readonly T3ComputersViewModel _viewModel;
    private readonly CancellationTokenSource _closed = new CancellationTokenSource();

    public T3ComputersWindow(T3ComputersViewModel viewModel)
    {
        _viewModel = viewModel;
        InitializeComponent();
        DataContext = viewModel;
        Loaded += (_, _) => LinkBox.Focus();
        Closed += (_, _) => _closed.Cancel();
    }

    private void Add_Click(object sender, RoutedEventArgs e) => _viewModel.AddAsync(_closed.Token).FireAndLog("Pair with another T3 Code", Log);

    private void Remove_Click(object sender, RoutedEventArgs e) => _viewModel.Remove();
}
