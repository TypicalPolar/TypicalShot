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
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dapplo.Windows.Dpi;
using Dapplo.Windows.User32;
using Dapplo.Windows.User32.Enums;
using Greenshot.Base.Controls;
using Greenshot.Base.Core;
using Greenshot.Base.Interfaces;
using Greenshot.Base;
using Greenshot.Base.Languages;
using Greenshot.Base.Threading;
using Greenshot.Editor.Controls;

namespace Greenshot.Editor.Forms
{
    /// <summary>
    /// The layout of the editor: the title row with the menu and the actions, the tools on the left over the whole height, and next to them
    /// the options of the tool, the tabs, the canvas and the status bar.
    /// </summary>
    public partial class ImageEditorForm
    {
        private const int WmWindowPosChanged = 0x47;
        private const int WmNcCalcSize = 0x83;
        private const int WmNcHitTest = 0x84;
        private const int WmNcMouseMove = 0xA0;
        private const int WmNcLeftButtonDown = 0xA1;
        private const int WmNcLeftButtonUp = 0xA2;
        private const int WmNcLeftButtonDoubleClick = 0xA3;
        private const int WmNcMouseLeave = 0x2A2;
        private const int HtClient = 1;
        private const int HtTop = 12;
        private const int HtTopLeft = 13;
        private const int HtTopRight = 14;

        // The window can be resized at the top within this distance, the corners are larger
        private const int ResizeBorder = 5;
        private const int ResizeCorner = 12;

        // The number fields and lists in the options
        private const int FieldHeight = 24;
        // The magnifying glass in the status bar
        private const int StatusIconSize = 12;
        // The icons in the top row are larger than the ones of the menus and the options
        private const double ActionIconScale = 1.25;

        private static readonly int[] Thicknesses = { 0, 1, 2, 3, 4, 6, 8, 12, 16, 24 };

        private EditorTitleBar _titleBar;
        private ToolStripMenuItem _newImageMenuItem;
        private readonly ToolStripSeparator _newImageSeparator = new();
        private bool _isTabRowShown = true;
        private bool _isRestoring;

        private int Scaled(int value) => DpiCalculator.ScaleWithDpi(value, DeviceDpi);

        /// <summary>
        /// Put the tool strips of the designer in their places
        /// </summary>
        private void CreateLayout()
        {
            _titleBar = new EditorTitleBar(menuStrip1, destinationsToolStrip) { Name = "titleBar", TabIndex = 0 };
            toolsToolStrip.Dock = DockStyle.Left;
            toolsToolStrip.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
            topToolStripContainer.LeftToolStripPanelVisible = false;
            // Docking goes from the last control to the first
            Controls.Add(toolsToolStrip);
            Controls.Add(_titleBar);
            panel1.BorderStyle = BorderStyle.None;
            tableLayoutPanel1.Margin = panel1.Margin = Padding.Empty;
            foreach (var label in new[] { dimensionsLabel, statusLabel })
            {
                label.BorderSides = ToolStripStatusLabelBorderSides.None;
            }

            foreach (var field in propertiesToolStrip.Items.OfType<ToolStripNumericUpDown>())
            {
                field.UseThemedButtons();
            }

            topToolStripContainer.TopToolStripPanel.RowMargin = topToolStripContainer.BottomToolStripPanel.RowMargin = Padding.Empty;
            _newImageMenuItem = new ToolStripMenuItem();
            _newImageMenuItem.Click += (_, _) => AddNewImageTab();
            // In a narrow window the others go into the overflow first
            btnSave.Overflow = ToolStripItemOverflow.Never;
            // A placeholder: without an item there is no drop down which could be filled when it opens
            lineThicknessButton.DropDownItems.Add(new ToolStripMenuItem());
            lineThicknessButton.DropDownOpening += LineThicknessDropDownOpening;
            foreach (var item in new ToolStrip[] { toolsToolStrip, destinationsToolStrip, propertiesToolStrip }.SelectMany(strip => strip.Items.OfType<ToolStripDropDownItem>()))
            {
                item.DropDownOpening += (_, _) => EditorTheme.ApplyRenderer(item.DropDown);
            }

            Activated += (_, _) =>
            {
                _titleBar.IsActive = true;
                // The settings may have changed
                UpdateDestinationButtons();
                ShowCaptureTitle();
            };
            Deactivate += (_, _) => _titleBar.IsActive = false;
            SizeChanged += (_, _) => _titleBar.IsMaximized = WindowState == FormWindowState.Maximized;
            // The menu items which are only sometimes in the menu
            Disposed += (_, _) =>
            {
                _newImageMenuItem.Dispose();
                _newImageSeparator.Dispose();
            };
            TextChanged += (_, _) => ShowCaptureTitle();
        }

        private void ShowCaptureTitle() => _titleBar.Title = EditorConfiguration.ShowCaptureTitle ? SelectedTab?.Title : null;

        /// <summary>
        /// The space between the items for the DPI
        /// </summary>
        /// <param name="iconSize">int with the size of the icons in pixels</param>
        private void ApplyLayoutDpi(int iconSize)
        {
            int actionIconSize = (int)Math.Round(iconSize * ActionIconScale);
            IconBinder.Apply(statusStrip1, Scaled(StatusIconSize));
            IconBinder.Apply(destinationsToolStrip, actionIconSize);
            toolsToolStrip.Padding = new Padding(Scaled(6), Scaled(5), Scaled(7), Scaled(3));
            foreach (ToolStripItem item in toolsToolStrip.Items)
            {
                // All the same, also the one with an arrow
                item.AutoSize = false;
                item.Margin = new Padding(0, Scaled(1), 0, Scaled(1));
                item.Size = new Size(iconSize + Scaled(13), item is ToolStripSeparator ? Scaled(7) : iconSize + Scaled(8));
            }

            foreach (ToolStripItem item in destinationsToolStrip.Items)
            {
                SpaceAction(item);
            }

            btnSave.Padding = new Padding(Scaled(9), Scaled(3), Scaled(9), Scaled(3));
            propertiesToolStrip.Padding = new Padding(Scaled(6), 0, Scaled(6), 0);
            propertiesToolStrip.MinimumSize = new Size(Scaled(150), Math.Max(Scaled(36), iconSize + Scaled(14)));
            foreach (ToolStripItem item in propertiesToolStrip.Items)
            {
                item.Margin = item is ToolStripSeparator ? new Padding(Scaled(4), 0, Scaled(4), 0)
                    : item is ToolStripControlHost ? new Padding(Scaled(3), Scaled(2), Scaled(5), Scaled(2))
                    : new Padding(Scaled(1), Scaled(2), Scaled(1), Scaled(2));
                if (item is ToolStripButton or ToolStripDropDownButton && item is not ToolStripColorButton)
                {
                    item.Padding = new Padding(Scaled(3));
                }
            }

            statusStrip1.Padding = new Padding(Scaled(6), 0, Scaled(14), 0);
            // It measures the items
            _titleBar.ApplyDpi(actionIconSize);
        }

        private void SpaceAction(ToolStripItem item)
        {
            item.Margin = new Padding(Scaled(1), 0, Scaled(1), 0);
            item.Padding = item is ToolStripSeparator ? Padding.Empty : new Padding(Scaled(3));
        }

        /// <summary>
        /// The texts of what isn't in the designer, or needs more than a text
        /// </summary>
        private void ApplyLayoutLanguage()
        {
            _newImageMenuItem.Text = Texts.Editor.NewImage;
            btnLineColor.Label = Texts.Editor.ColorLine;
            btnFillColor.Label = Texts.Editor.ColorFill;
            lineThicknessButton.Text = Texts.Editor.Thickness;
            lineThicknessUpDown.Control.AccessibleName = Texts.Editor.Thickness;
            fontSizeUpDown.Control.AccessibleName = Texts.Editor.Fontsize;
            textAlignmentButton.SetTexts(Texts.Editor.Alignment, new[] { Texts.Editor.AlignLeft, Texts.Editor.AlignCenter, Texts.Editor.AlignRight },
                new[] { Texts.Editor.AlignTop, Texts.Editor.AlignMiddle, Texts.Editor.AlignBottom });
            // These show the selected item, so its text must be known
            obfuscateModeButton.Label = Texts.Editor.ObfuscateMode;
            highlightModeButton.Label = Texts.Editor.HighlightMode;
            arrowHeadsDropDownButton.Label = Texts.Editor.Arrowheads;
            counterShapeButton.Label = Texts.Editor.CounterShape;
        }

        #region Tabs

        /// <summary>
        /// The row with the tabs, in all windows: a single capture doesn't need it. With captures in several windows it is shown,
        /// so a tab can be dragged from one window into another.
        /// </summary>
        private void UpdateTabRows()
        {
            var windows = OpenWindows.Where(window => !window.IsDisposed && !window.Disposing).ToList();
            if (!windows.Contains(this) && !IsDisposed && !Disposing)
            {
                windows.Add(this);
            }

            int captures = windows.Sum(window => window.Tabs.Count);
            foreach (var window in windows)
            {
                window.ShowTabRow(window.Tabs.Count > 1 || EditorConfiguration.EditorTabs && window.Tabs.Count == 1 && captures > 1);
            }
        }

        private void ShowTabRow(bool isShown)
        {
            if (isShown == _isTabRowShown)
            {
                return;
            }

            _isTabRowShown = isShown;
            tabStrip.Visible = isShown;
            // The canvas keeps its size
            if (Visible && WindowState == FormWindowState.Normal)
            {
                Height += isShown ? tabStrip.Height : -tabStrip.Height;
            }

            AlignCanvasPositionAfterResize();
        }

        #endregion

        #region Destinations

        // What Save and the copy button do already
        private static readonly string[] DestinationsWithoutButton =
        {
            nameof(WellKnownDestinations.Clipboard), nameof(WellKnownDestinations.FileDialog), nameof(WellKnownDestinations.FileNoDialog)
        };

        private readonly List<ToolStripItem> _destinationButtons = new();

        /// <summary>
        /// A button for every destination the user has switched on and which can take the capture, in the order of the settings.
        /// Does nothing when they are the same as before.
        /// </summary>
        private void UpdateDestinationButtons()
        {
            // While an element must be confirmed first everything is disabled, new buttons wouldn't be
            if (_surface == null || _controlsDisabledDueToConfirmable)
            {
                return;
            }

            var destinations = DestinationHelper.GetAllDestinations()
                .Where(destination => !IgnoreDestinations.Contains(destination.Designation) && !DestinationsWithoutButton.Contains(destination.Designation)
                                      && destination.IsAvailableFor(_surface.CaptureDetails))
                .ToList();
            if (_destinationButtons.Count > 0 && destinations.SequenceEqual(_destinationButtons.Select(button => button.Tag)))
            {
                return;
            }

            destinationsToolStrip.SuspendLayout();
            foreach (var button in _destinationButtons)
            {
                button.Dispose();
            }

            _destinationButtons.Clear();
            foreach (var destination in destinations)
            {
                var button = CreateDestinationButton(destination);
                _destinationButtons.Add(button);
                destinationsToolStrip.Items.Insert(destinationsToolStrip.Items.IndexOf(btnSave), button);
                SpaceAction(button);
            }

            toolStripSeparator6.Available = destinations.Count > 0;
            destinationsToolStrip.ResumeLayout(true);
            _titleBar.PerformLayout();
        }

        private ToolStripItem CreateDestinationButton(IDestination destination)
        {
            var descriptor = destination.Descriptor;
            ToolStripItem button;
            if (descriptor.HasDynamicDestinations)
            {
                var splitButton = new ToolStripSplitButton();
                splitButton.ButtonClick += (_, _) => ExportTo(destination);
                FillWhenOpened(splitButton, destination);
                button = splitButton;
            }
            else
            {
                button = new ToolStripButton();
                button.Click += (_, _) => ExportTo(destination);
            }

            button.Name = "destination" + destination.Designation;
            button.DisplayStyle = ToolStripItemDisplayStyle.Image;
            // The tool tip and the name for a screen reader
            button.Text = descriptor.DisplayName;
            button.Tag = destination;
            if (string.IsNullOrEmpty(descriptor.IconKey))
            {
                EditorIcons.Bind(button, "Send");
            }
            else
            {
                DestinationMenuBuilder.AssignIcon(button, descriptor.IconKey);
            }

            return button;
        }

        /// <summary>
        /// The destination itself and what it finds, e.g. the open documents or the printers. It is only asked when the drop down opens.
        /// </summary>
        private void FillWhenOpened(ToolStripSplitButton button, IDestination destination)
        {
            // Without an item there is no drop down which could be filled
            button.DropDownItems.Add(new ToolStripMenuItem());
            int generation = 0;
            bool isReopening = false;
            button.DropDownOpening += (_, _) =>
            {
                EditorTheme.ApplyRenderer(button.DropDown);
                if (isReopening)
                {
                    // Shown again with all items
                    isReopening = false;
                    return;
                }

                ClearItems(button.DropDownItems);
                button.DropDownItems.Add(DestinationMenuBuilder.CreateMenuItem(destination, _surface.CaptureDetails, ExportTo, addDynamics: false));
                LoadAsync(++generation).FireAndLog($"Dynamic destinations of {destination.Designation}", Log);
            };

            async Task LoadAsync(int current)
            {
                var found = await DestinationMenuBuilder.LoadDynamicDestinationsAsync(destination, _surface.CaptureDetails).ConfigureAwait(true);
                // A slow answer can come after the next opening
                if (button.IsDisposed || current != generation)
                {
                    return;
                }

                DestinationMenuBuilder.UpdateDropDownItems(button, () =>
                {
                    foreach (var item in found.Where(item => item != null).OrderBy(item => item, DestinationComparer.Instance))
                    {
                        button.DropDownItems.Add(DestinationMenuBuilder.CreateMenuItem(item, _surface.CaptureDetails, ExportTo, addDynamics: false));
                    }
                }, () => isReopening = true);
            }
        }

        /// <summary>
        /// A menu item for every destination which can take the capture
        /// </summary>
        /// <param name="items">The items of the menu</param>
        private void AddDestinationItems(ToolStripItemCollection items)
        {
            foreach (IDestination destination in DestinationHelper.GetAllDestinations())
            {
                if (IgnoreDestinations.Contains(destination.Designation) || !destination.IsAvailableFor(_surface.CaptureDetails))
                {
                    continue;
                }

                var item = DestinationMenuBuilder.CreateMenuItem(destination, _surface.CaptureDetails, ExportTo);
                item.ShortcutKeys = DestinationMenuBuilder.ToKeys(destination.Descriptor.Shortcut);
                items.Add(item);
            }
        }

        #endregion

        #region Options

        /// <summary>
        /// The usual thicknesses, each as a line which is that thick. The field next to it takes every number.
        /// </summary>
        private void LineThicknessDropDownOpening(object sender, EventArgs e)
        {
            ClearItems(lineThicknessButton.DropDownItems);
            foreach (int thickness in Thicknesses)
            {
                var item = new ToolStripMenuItem($"{thickness} px")
                {
                    Checked = lineThicknessUpDown.Value == thickness,
                    ImageScaling = ToolStripItemImageScaling.None,
                    Image = CreateThicknessPicture(thickness)
                };
                item.Click += (_, _) => lineThicknessUpDown.Value = thickness;
                item.Disposed += (_, _) => item.Image?.Dispose();
                lineThicknessButton.DropDownItems.Add(item);
            }
        }

        private Bitmap CreateThicknessPicture(int thickness)
        {
            var picture = new Bitmap(Scaled(40), Scaled(26));
            using var graphics = Graphics.FromImage(picture);
            using var brush = new SolidBrush(EditorTheme.Current.Icon);
            graphics.FillRectangle(brush, 0, (picture.Height - thickness) / 2, picture.Width, Math.Min(thickness, picture.Height));
            return picture;
        }

        /// <summary>
        /// A line between groups of options, only where there is something on both sides
        /// </summary>
        private void UpdateOptionSeparators()
        {
            ToolStripSeparator pending = null;
            bool hasItem = false;
            foreach (ToolStripItem item in propertiesToolStrip.Items)
            {
                if (item is ToolStripSeparator separator)
                {
                    separator.Available = false;
                    if (hasItem)
                    {
                        pending ??= separator;
                    }

                    continue;
                }

                if (!item.Available)
                {
                    continue;
                }

                if (pending != null)
                {
                    pending.Available = true;
                    pending = null;
                }

                hasItem = true;
            }
        }

        #endregion

        #region The frame of the window

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (_titleBar != null)
            {
                UpdateFrame();
            }
        }

        /// <summary>
        /// The title bar is a part of the client area, only the borders at the other sides are added
        /// </summary>
        protected override Size SizeFromClientSize(Size clientSize)
        {
            var size = base.SizeFromClientSize(clientSize);
            return _titleBar == null ? size : new Size(size.Width, clientSize.Height + (size.Width - clientSize.Width) / 2);
        }

        /// <summary>
        /// When the window is restored, WinForms sets its size again. It calculates it from the client area with a title bar, without
        /// asking <see cref="SizeFromClientSize"/>: the window would grow each time. Windows has restored the right size already.
        /// </summary>
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (_isRestoring && (specified & BoundsSpecified.Height) != 0)
            {
                int titleBarHeight = base.SizeFromClientSize(Size.Empty).Height - SizeFromClientSize(Size.Empty).Height;
                User32Api.GetWindowRect(Handle, out var bounds);
                if (height == bounds.Height + titleBarHeight)
                {
                    height = bounds.Height;
                }
            }

            base.SetBoundsCore(x, y, width, height, specified);
        }

        [DllImport("user32", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool TrackMouseEvent(ref TrackMouseEventOptions options);

        [StructLayout(LayoutKind.Sequential)]
        private struct TrackMouseEventOptions
        {
            public int Size;
            public int Flags;
            public IntPtr Window;
            public int HoverTime;
        }

        /// <summary>
        /// Windows calculates the frame again, without the title bar
        /// </summary>
        private void UpdateFrame()
        {
            User32Api.SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0,
                WindowPos.SWP_FRAMECHANGED | WindowPos.SWP_NOMOVE | WindowPos.SWP_NOSIZE | WindowPos.SWP_NOZORDER | WindowPos.SWP_NOACTIVATE | WindowPos.SWP_NOOWNERZORDER);
        }

        /// <summary>
        /// The window keeps the frame of Windows with its shadow, borders and animations, only the title bar belongs to the client area:
        /// the title row takes its place. Windows is told what is in the row, so it moves, maximizes and snaps the window as always.
        /// </summary>
        /// <returns>true when the message is handled</returns>
        private bool TryHandleFrameMessage(ref Message m)
        {
            // The first messages come while the constructor of Form creates things
            if (_titleBar == null)
            {
                return false;
            }

            switch (m.Msg)
            {
                case WmNcCalcSize when m.WParam != IntPtr.Zero:
                    return RemoveTitleBar(ref m);
                case WmWindowPosChanged:
                    bool wasRestoring = _isRestoring;
                    _isRestoring = true;
                    base.WndProc(ref m);
                    _isRestoring = wasRestoring;
                    return true;
                case WmNcHitTest:
                    base.WndProc(ref m);
                    if (m.Result.ToInt64() == HtClient)
                    {
                        m.Result = new IntPtr(HitTest(PointToClient(ToolStripMouse.ToPoint(m.LParam))));
                    }

                    return true;
                case WmNcMouseMove:
                    var part = (TitleBarPart)m.WParam.ToInt64();
                    _titleBar.HotPart = EditorTitleBar.IsButton(part) ? part : TitleBarPart.None;
                    TrackMouseLeave();
                    return false;
                case WmNcMouseLeave:
                    _titleBar.HotPart = TitleBarPart.None;
                    _titleBar.PressedPart = TitleBarPart.None;
                    return false;
                // Windows would draw its own buttons while the mouse is pressed
                case WmNcLeftButtonDown or WmNcLeftButtonDoubleClick when EditorTitleBar.IsButton((TitleBarPart)m.WParam.ToInt64()):
                    _titleBar.PressedPart = (TitleBarPart)m.WParam.ToInt64();
                    m.Result = IntPtr.Zero;
                    return true;
                case WmNcLeftButtonUp:
                    var pressed = _titleBar.PressedPart;
                    _titleBar.PressedPart = TitleBarPart.None;
                    if (pressed == TitleBarPart.None || pressed != (TitleBarPart)m.WParam.ToInt64())
                    {
                        return false;
                    }

                    m.Result = IntPtr.Zero;
                    UseWindowButton(pressed);
                    return true;
                default:
                    return false;
            }
        }

        private bool RemoveTitleBar(ref Message m)
        {
            // The first rectangle of NCCALCSIZE_PARAMS: the window before, the client area after the call
            const int topOffset = 4, bottomOffset = 12;
            int top = Marshal.ReadInt32(m.LParam, topOffset);
            int bottom = Marshal.ReadInt32(m.LParam, bottomOffset);
            base.WndProc(ref m);
            // The frame of a maximized window is outside of the screen
            var style = (WindowStyleFlags)User32Api.GetWindowLongWrapper(Handle, WindowLongIndex.GWL_STYLE).ToInt64();
            int frame = style.HasFlag(WindowStyleFlags.WS_MAXIMIZE) ? Math.Max(0, bottom - Marshal.ReadInt32(m.LParam, bottomOffset)) : 0;
            Marshal.WriteInt32(m.LParam, topOffset, top + frame);
            return true;
        }

        private int HitTest(Point location)
        {
            if (WindowState != FormWindowState.Maximized && location.Y < Scaled(ResizeBorder))
            {
                return location.X < Scaled(ResizeCorner) ? HtTopLeft
                    : location.X >= ClientSize.Width - Scaled(ResizeCorner) ? HtTopRight
                    : HtTop;
            }

            var part = _titleBar.PartAt(_titleBar.PointToClient(PointToScreen(location)));
            return part == TitleBarPart.None ? HtClient : (int)part;
        }

        /// <summary>
        /// Without this Windows doesn't tell when the mouse leaves the window buttons
        /// </summary>
        private void TrackMouseLeave()
        {
            const int leave = 2, nonClient = 0x10;
            var options = new TrackMouseEventOptions { Size = Marshal.SizeOf(typeof(TrackMouseEventOptions)), Flags = leave | nonClient, Window = Handle };
            TrackMouseEvent(ref options);
        }

        private void UseWindowButton(TitleBarPart button)
        {
            switch (button)
            {
                case TitleBarPart.Minimize:
                    WindowState = FormWindowState.Minimized;
                    break;
                case TitleBarPart.Maximize:
                    WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
                    break;
                case TitleBarPart.Close:
                    Close();
                    break;
            }
        }

        #endregion
    }
}
