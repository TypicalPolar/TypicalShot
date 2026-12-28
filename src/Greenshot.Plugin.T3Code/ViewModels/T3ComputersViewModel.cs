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

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Greenshot.Base.Languages;
using Greenshot.Plugin.T3Code.Api;

namespace Greenshot.Plugin.T3Code.ViewModels;

/// <summary>
/// The window with the other computers: add one with a pairing link, or remove it
/// </summary>
public sealed class T3ComputersViewModel : INotifyPropertyChanged
{
    private readonly T3Computers _computers;
    private string _link = "";
    private string _message;
    private bool _isBusy;
    private T3Computer _selected;

    public T3ComputersViewModel(T3Computers computers) => _computers = computers;

    public event PropertyChangedEventHandler PropertyChanged;

    public IReadOnlyList<T3Computer> Items => _computers.All;

    public T3Computer Selected
    {
        get => _selected;
        set
        {
            _selected = value;
            Changed();
            Changed(nameof(CanRemove));
        }
    }

    public string Link
    {
        get => _link;
        set
        {
            _link = value ?? "";
            Changed();
            Changed(nameof(CanAdd));
        }
    }

    public string Message
    {
        get => _message;
        private set
        {
            _message = value;
            Changed();
        }
    }

    public bool CanAdd => !_isBusy && !string.IsNullOrWhiteSpace(Link);
    public bool CanRemove => !_isBusy && Selected != null;

    /// <summary>
    /// The list of threads must be read again
    /// </summary>
    public bool HasChanged { get; private set; }

    public async Task AddAsync(CancellationToken cancellationToken)
    {
        SetBusy(true);
        Message = Texts.Get<IT3CodeLanguage>().Pairing;
        try
        {
            await _computers.AddAsync(Link, cancellationToken).ConfigureAwait(true);
            HasChanged = true;
            // The code in it works only once
            Link = "";
            Message = Texts.Get<IT3CodeLanguage>().Paired;
            Changed(nameof(Items));
        }
        catch (InvalidOperationException exception)
        {
            Message = exception.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    public void Remove()
    {
        string name = Selected.Name;
        _computers.Remove(Selected);
        HasChanged = true;
        Selected = null;
        Message = string.Format(Texts.Get<IT3CodeLanguage>().Removed, name);
        Changed(nameof(Items));
    }

    private void SetBusy(bool busy)
    {
        _isBusy = busy;
        Changed(nameof(CanAdd));
        Changed(nameof(CanRemove));
    }

    private void Changed([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
