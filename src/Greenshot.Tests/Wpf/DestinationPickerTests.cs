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
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using Greenshot.Base.Core;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Wpf;
using Xunit;

namespace Greenshot.Tests.Wpf
{
    /// <summary>
    /// A left click on an item with a sub menu (e.g. "Open in image editor") uses the destination itself
    /// </summary>
    public class DestinationPickerTests
    {
        private static void RunOnSta(Action action)
        {
            Exception threadEx = null;
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    threadEx = ex;
                }
                finally
                {
                    Dispatcher.CurrentDispatcher.InvokeShutdown();
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (threadEx != null)
            {
                throw new Exception("Failed on the STA thread", threadEx);
            }
        }

        /// <summary>
        /// Its dynamic destinations never arrive, so the item keeps the sub menu with the placeholder
        /// </summary>
        private sealed class StubDestination : DestinationBase
        {
            public StubDestination(bool useDynamicsOnly)
            {
                Descriptor = new DestinationDescriptor("Stub", hasDynamicDestinations: true, useDynamicsOnly: useDynamicsOnly);
            }

            public override string Designation => "Stub";
            public override DestinationDescriptor Descriptor { get; }

            public override ValueTask<IReadOnlyList<IDestination>> GetDynamicDestinationsAsync(ICaptureDetails metadata, CancellationToken cancellationToken) =>
                new ValueTask<IReadOnlyList<IDestination>>(new TaskCompletionSource<IReadOnlyList<IDestination>>().Task);

            public override Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken) => throw new NotSupportedException();
        }

        private static void Click(MenuItem source, MouseButton button = MouseButton.Left)
        {
            source.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, button) { RoutedEvent = Mouse.PreviewMouseDownEvent });
            source.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, button) { RoutedEvent = Mouse.PreviewMouseUpEvent });
        }

        private static List<IDestination> ClicksOf(StubDestination destination, Action<MenuItem> click)
        {
            var clicked = new List<IDestination>();
            RunOnSta(() => click(DestinationPicker.CreateItem(destination, null, clicked.Add, true)));
            return clicked;
        }

        [Fact]
        public void LeftClick_OnTheItem_UsesTheDestinationItself()
        {
            var destination = new StubDestination(false);
            Assert.Same(destination, Assert.Single(ClicksOf(destination, item => Click(item))));
        }

        [Fact]
        public void OtherClicks_DontUseTheDestination()
        {
            Assert.Empty(ClicksOf(new StubDestination(false), item => Click(item, MouseButton.Right)));
            Assert.Empty(ClicksOf(new StubDestination(false), item => Click((MenuItem)item.Items[0])));
            // The destination itself can't be used, only its sub items
            Assert.Empty(ClicksOf(new StubDestination(true), item => Click(item)));
        }

        [Fact]
        public void LeftClick_InAnOpenMenu_ClosesItAndRunsOnce()
        {
            var destination = new StubDestination(false);
            RunOnSta(() =>
            {
                var clicked = new List<IDestination>();
                var item = DestinationPicker.CreateItem(destination, null, clicked.Add, true);
                var menu = ThemedMenu.CreateContextMenu();
                menu.StaysOpen = true;
                menu.Items.Add(item);
                menu.IsOpen = true;
                Pump(() => false, 300);

                Click(item);
                Pump(() => clicked.Count > 0, 5000);
                Pump(() => false, 300);

                Assert.False(menu.IsOpen);
                Assert.Same(destination, Assert.Single(clicked));
            });
        }

        /// <summary>
        /// With an access key the text has several runs: the mouse is on a run then, which isn't in the visual tree
        /// </summary>
        [Fact]
        public void LeftClick_OnTheTextWithAnAccessKey_UsesTheDestinationItself()
        {
            var destination = new StubDestination(false);
            RunOnSta(() =>
            {
                var clicked = new List<IDestination>();
                var item = DestinationPicker.CreateItem(destination, null, clicked.Add, true);
                item.Header = new AccessText { Text = "S_tub" };
                var menu = ThemedMenu.CreateContextMenu();
                menu.StaysOpen = true;
                menu.Items.Add(item);
                menu.IsOpen = true;
                Pump(() => false, 300);

                var text = (AccessText)item.Header;
                var run = Enumerable.Range(1, (int)text.ActualWidth - 1)
                    .Select(x => text.InputHitTest(new Point(x, text.ActualHeight / 2)))
                    .OfType<System.Windows.Documents.Run>().First();
                run.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.PreviewMouseDownEvent });
                run.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.PreviewMouseUpEvent });
                Pump(() => clicked.Count > 0, 2000);

                bool isOpen = menu.IsOpen;
                menu.IsOpen = false;
                Assert.Same(destination, Assert.Single(clicked));
                Assert.False(isOpen);
            });
        }

        [Fact]
        public void ShowAsync_LeftClickOnTheItem_PicksIt_EscapeStillDeclines()
        {
            var destination = new StubDestination(false);
            RunOnSta(() =>
            {
                var picked = DestinationPicker.ShowAsync(new IDestination[] { destination }, new CaptureDetails());
                Pump(() => OpenMenu() != null, 5000);
                Click((MenuItem)OpenMenu().Items[0]);
                Pump(() => picked.IsCompleted, 5000);
                Assert.True(picked.IsCompleted);
                Assert.Same(destination, picked.Result);

                var declined = DestinationPicker.ShowAsync(new IDestination[] { destination }, new CaptureDetails());
                Pump(() => OpenMenu() != null, 5000);
                OpenMenu().IsOpen = false;
                Pump(() => declined.IsCompleted, 5000);
                Assert.True(declined.IsCompleted);
                Assert.Null(declined.Result);
            });
        }

        private static ContextMenu OpenMenu() =>
            PresentationSource.CurrentSources.Cast<PresentationSource>()
                .Where(source => source.Dispatcher == Dispatcher.CurrentDispatcher)
                .Select(source => (source.RootVisual as FrameworkElement)?.Parent is Popup { Child: ContextMenu { IsOpen: true } menu } ? menu : null)
                .FirstOrDefault(menu => menu != null);

        private static void Pump(Func<bool> until, int milliseconds)
        {
            var watch = Stopwatch.StartNew();
            while (!until() && watch.ElapsedMilliseconds < milliseconds)
            {
                Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
                Thread.Sleep(10);
            }
        }
    }
}
