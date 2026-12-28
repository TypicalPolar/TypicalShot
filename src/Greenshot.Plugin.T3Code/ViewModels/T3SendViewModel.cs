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
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Languages;
using Greenshot.Plugin.T3Code.Api;

namespace Greenshot.Plugin.T3Code.ViewModels;

/// <summary>
/// What the user chose: where the capture goes and, for text, the corrected text
/// </summary>
public sealed class T3SendChoice
{
    public T3SendChoice(T3Target target, string text)
    {
        Target = target;
        Text = text;
    }

    public T3Target Target { get; }
    public string Text { get; }
}

/// <summary>
/// A line of the list
/// </summary>
public sealed class T3TargetItem
{
    public T3TargetItem(T3Target target) => Target = target;

    public T3Target Target { get; }
    public T3Project Project => Target.Project;
    public string Title => Target.IsNewThread ? "+ " + Texts.Get<IT3CodeLanguage>().NewThread : Target.Title;

    public string Details => Target.Status switch
    {
        null => null,
        "running" or "starting" or "preparing" or "queued" => Texts.Get<IT3CodeLanguage>().Running,
        "waiting" => Texts.Get<IT3CodeLanguage>().Waiting,
        _ => Target.LastActivity.LocalDateTime.ToString("g")
    };

    /// <summary>
    /// The name for a screen reader
    /// </summary>
    public override string ToString() => $"{Title}, {Project}{(Details == null ? "" : ", " + Details)}";
}

/// <summary>
/// The window to pick a thread, with the recognized text when it's sent as text
/// </summary>
public sealed class T3SendViewModel : IDialogViewModel<T3SendChoice>, INotifyPropertyChanged
{
    private readonly Func<CancellationToken, Task<T3TargetList>> _load;
    private readonly IT3CodeConfiguration _configuration;
    private IReadOnlyList<T3Target> _targets = Array.Empty<T3Target>();
    private IReadOnlyList<T3TargetItem> _items = Array.Empty<T3TargetItem>();
    private T3TargetItem _selected;
    private string _text;
    private string _search = "";
    private string _message;
    private string _problem;

    public T3SendViewModel(string text, Func<CancellationToken, Task<T3TargetList>> load, IT3CodeConfiguration configuration, string hint = null, T3Computers computers = null)
    {
        Computers = computers;
        Hint = hint;
        IsText = text != null;
        _text = text;
        _load = load;
        _configuration = configuration;
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public bool IsText { get; }

    /// <summary>
    /// How the text could be read better, null: nothing to say
    /// </summary>
    public string Hint { get; }

    public bool HasHint => !string.IsNullOrEmpty(Hint);

    /// <summary>
    /// For the window which adds and removes them
    /// </summary>
    public T3Computers Computers { get; }

    /// <summary>
    /// Computers which are missing in the list, null: none
    /// </summary>
    public string Problem
    {
        get => _problem;
        private set
        {
            _problem = value;
            Changed();
            Changed(nameof(HasProblem));
        }
    }

    public bool HasProblem => Problem != null;
    public string WindowTitle => IsText ? Texts.Get<IT3CodeLanguage>().TextTitle : Texts.Get<IT3CodeLanguage>().ImageTitle;

    public string CancelText => IsText ? Texts.Get<IT3CodeLanguage>().Discard : Texts.Core.Cancel;

    public string Text
    {
        get => _text;
        set
        {
            _text = value;
            Changed();
            Changed(nameof(CanSend));
        }
    }

    public string Search
    {
        get => _search;
        set
        {
            _search = value ?? "";
            Changed();
            Filter();
        }
    }

    public bool ShowSettled
    {
        get => _configuration.ShowSettled;
        set
        {
            _configuration.ShowSettled = value;
            Changed();
            Filter();
        }
    }

    public IReadOnlyList<T3TargetItem> Items
    {
        get => _items;
        private set
        {
            _items = value;
            Changed();
        }
    }

    public T3TargetItem Selected
    {
        get => _selected;
        set
        {
            _selected = value;
            Changed();
            Changed(nameof(CanSend));
        }
    }

    /// <summary>
    /// Shown in place of the list: it's loading, empty, or T3 Code can't be reached
    /// </summary>
    public string Message
    {
        get => _message;
        private set
        {
            _message = value;
            Changed();
        }
    }

    public bool CanSend => Selected != null && (!IsText || !string.IsNullOrWhiteSpace(Text));

    /// <summary>
    /// Read the threads, called on the UI thread when the window is shown
    /// </summary>
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        Message = Texts.Get<IT3CodeLanguage>().Loading;
        try
        {
            var list = await _load(cancellationToken).ConfigureAwait(true);
            _targets = list.Targets;
            Problem = list.Problem;
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception exception)
        {
            _targets = Array.Empty<T3Target>();
            Items = Array.Empty<T3TargetItem>();
            Selected = null;
            Problem = null;
            Message = exception.Message;
            return;
        }

        Filter();
    }

    /// <summary>
    /// The user wants the capture in the selected thread: it's selected again the next time
    /// </summary>
    public T3SendChoice Accept()
    {
        _configuration.LastTarget = Selected.Target.Key;
        if (!IsText)
        {
            // Not known for a new thread, T3 Code creates it when its first message is sent
            _configuration.LastImageThread = Selected.Target.ThreadId;
        }

        return new T3SendChoice(Selected.Target, Text);
    }

    private void Filter()
    {
        if (_targets.Count == 0 && Message != null && Message != Texts.Get<IT3CodeLanguage>().Loading)
        {
            // The error stays
            return;
        }

        string selected = Selected?.Target.Key ?? _configuration.LastTarget;
        var words = Search.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var items = _targets
            .Where(target => ShowSettled || !target.IsSettled)
            .Select(target => new T3TargetItem(target))
            .Where(item => words.All(word => Contains(item.Title, word) || Contains(item.Project.ToString(), word)))
            .ToList();
        Items = items;
        Message = items.Count == 0 ? Texts.Get<IT3CodeLanguage>().NoThreads : null;
        // Not a new thread by accident: the first real thread, unless the user took a new one the last time
        Selected = items.FirstOrDefault(item => item.Target.Key == selected) ?? items.FirstOrDefault(item => !item.Target.IsNewThread) ?? items.FirstOrDefault();
    }

    private static bool Contains(string text, string word) => text?.IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0;

    private void Changed([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
