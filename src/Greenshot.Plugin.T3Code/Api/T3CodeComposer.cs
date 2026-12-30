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
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;
using Dapplo.Windows.Desktop;
using Dapplo.Windows.Input.Enums;
using Dapplo.Windows.Input.Keyboard;
using Dapplo.Windows.User32;
using log4net;

namespace Greenshot.Plugin.T3Code.Api;

/// <summary>
/// Pastes the clipboard into the message box of T3 Code. T3 Code keeps a message which isn't sent in its window, there is no other
/// way to add a picture to it. Windows (UI Automation) tells which thread the window shows and what has the focus, so nothing is
/// pasted into another thread or program.
/// </summary>
internal sealed class T3CodeComposer
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(T3CodeComposer));
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(250);
    private readonly string _processName;
    private readonly TimeSpan _timeout;

    public T3CodeComposer(string processName = "T3 Code", TimeSpan? timeout = null)
    {
        _processName = processName;
        _timeout = timeout ?? TimeSpan.FromSeconds(12);
    }

    /// <summary>
    /// Wait until the window shows the target, then paste. A new thread on another computer is started first, from the thread the
    /// window was told to show.
    /// </summary>
    /// <param name="target">where to paste</param>
    /// <param name="newThreadKeys">start a new thread in the project of the shown one</param>
    /// <param name="cancellationToken">stops waiting</param>
    /// <returns>false when that didn't happen in time, nothing was pasted then</returns>
    public async Task<bool> PasteAsync(T3Target target, VirtualKeyCode[] newThreadKeys, CancellationToken cancellationToken) =>
        (target.StartFrom == null || await PressAsync(target.StartFrom, newThreadKeys, cancellationToken).ConfigureAwait(false))
        && await PressAsync(target, new[] { VirtualKeyCode.Control, VirtualKeyCode.KeyV }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Press the keys as soon as the window shows the target with the focus in its message box
    /// </summary>
    private async Task<bool> PressAsync(T3Target target, VirtualKeyCode[] keys, CancellationToken cancellationToken)
    {
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < _timeout)
        {
            // Also the first time: the app needs a moment to show another thread
            await Task.Delay(PollInterval, cancellationToken).ConfigureAwait(false);
            try
            {
                var window = FindWindow();
                if (window == IntPtr.Zero || !IsShown(window, target))
                {
                    continue;
                }

                if (User32Api.GetForegroundWindow() != window)
                {
                    await InteropWindowFactory.CreateFor(window).ToForegroundAsync(cancellationToken).ConfigureAwait(false);
                }

                if (!IsMessageBox(AutomationElement.FocusedElement))
                {
                    FindMessageBox(window)?.SetFocus();
                }

                // The page can still be busy with the change of the thread: look again before the keys
                await Task.Delay(PollInterval, cancellationToken).ConfigureAwait(false);
                if (User32Api.GetForegroundWindow() == window && IsShown(window, target) && IsMessageBox(AutomationElement.FocusedElement))
                {
                    KeyboardInputGenerator.KeyCombinationPress(keys);
                    return true;
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // The elements of a page come and go while it changes
                Log.Debug("The T3 Code window can't be read right now", exception);
            }
        }

        Log.Warn("The T3 Code window didn't show the thread in time, nothing was pasted.");
        return false;
    }

    private IntPtr FindWindow()
    {
        var processes = Process.GetProcesses();
        try
        {
            return processes.Where(process => process.ProcessName.StartsWith(_processName, StringComparison.OrdinalIgnoreCase))
                .Select(process => process.MainWindowHandle)
                .FirstOrDefault(handle => handle != IntPtr.Zero);
        }
        finally
        {
            foreach (var process in processes)
            {
                process.Dispose();
            }
        }
    }

    private static bool IsShown(IntPtr window, T3Target target) =>
        AutomationElement.FromHandle(window)
            .FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Document))
            .Cast<AutomationElement>()
            .Any(page => page.TryGetCurrentPattern(ValuePattern.Pattern, out var value) && target.IsShownAt(((ValuePattern)value).Current.Value));

    private static AutomationElement FindMessageBox(IntPtr window) =>
        AutomationElement.FromHandle(window)
            .FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit))
            .Cast<AutomationElement>()
            .FirstOrDefault(IsMessageBox);

    private static bool IsMessageBox(AutomationElement element) =>
        element?.Current.ClassName?.IndexOf("composer", StringComparison.OrdinalIgnoreCase) >= 0;
}
