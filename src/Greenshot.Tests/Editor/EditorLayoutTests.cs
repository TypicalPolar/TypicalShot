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
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Dapplo.Ini;
using Greenshot.Base.Core;
using Greenshot.Base.Core.Enums;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Wpf;
using Greenshot.Base.Interfaces.Drawing;
using Greenshot.Base.Interfaces.Editor;
using Greenshot.Base.Languages;
using Greenshot.Base.Recipes;
using Greenshot.Base.Recipes.Triggers;
using Greenshot.Editor.Configuration;
using Greenshot.Editor.Controls;
using Greenshot.Editor.Drawing;
using Greenshot.Editor.Drawing.Fields;
using Greenshot.Editor.Forms;
using Greenshot.Editor.Views;
using Xunit;

namespace Greenshot.Tests.Editor
{
    /// <summary>
    /// The layout of the editor: the title row, the tools, the options bar with the colors and the tabs.
    /// With GREENSHOT_EDITOR_LAYOUT_PREVIEW (a folder) pictures are saved there.
    /// </summary>
    [Collection(TestCollections.WpfThemeState)]
    public class EditorLayoutTests
    {
        private const int WmNcHitTest = 0x84;
        private const int HtTransparent = -1;

        static EditorLayoutTests()
        {
            if (!string.IsNullOrEmpty(PreviewFolder))
            {
                // WPF and WinForms draw little while the session of Windows is disconnected
                AppContext.SetSwitch("Switch.System.Windows.Media.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable", true);
                typeof(Form).Assembly.GetType("System.Windows.Forms.DisplayInformation")?.GetField("bitsPerPixel", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, (short)32);
            }
        }

        public EditorLayoutTests() => TestEnvironment.EnsureInitialized();

        [DllImport("user32")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        private static string PreviewFolder => Environment.GetEnvironmentVariable("GREENSHOT_EDITOR_LAYOUT_PREVIEW");

        private static IEditorConfiguration Configuration => IniConfigHelper.EnsureSection<IEditorConfiguration>(() => new EditorConfigurationImpl());

        [Fact]
        public void TitleRow_IsAtTheTop_ToolsReachToTheBottom()
        {
            WithEditor((editor, _) =>
            {
                var titleBar = Get<EditorTitleBar>(editor, "_titleBar");
                var tools = Get<ToolStrip>(editor, "toolsToolStrip");
                Assert.Equal(0, titleBar.Top);
                Assert.Equal(editor.ClientSize.Width, titleBar.Width);
                // No title bar of Windows above it
                Assert.Equal(editor.Top, editor.PointToScreen(Point.Empty).Y);
                Assert.Equal(titleBar.Bottom, tools.Top);
                Assert.Equal(editor.ClientSize.Height, tools.Bottom);
                Assert.False(tools.OverflowButton.Visible);
            });
        }

        [Fact]
        public void TitleRow_TellsWindowsWhatIsUnderTheMouse()
        {
            WithEditor((editor, _) =>
            {
                var titleBar = Get<EditorTitleBar>(editor, "_titleBar");
                var menu = Get<ToolStrip>(editor, "menuStrip1");
                int middle = titleBar.Height / 2, width = titleBar.Width;
                Assert.Equal((int)TitleBarPart.SystemMenu, HitTest(editor, editor, new Point(12, middle)));
                Assert.Equal((int)TitleBarPart.Close, HitTest(editor, editor, new Point(width - 10, middle)));
                Assert.Equal((int)TitleBarPart.Maximize, HitTest(editor, editor, new Point(width - 60, middle)));
                Assert.Equal((int)TitleBarPart.Minimize, HitTest(editor, editor, new Point(width - 100, middle)));
                Assert.Equal((int)TitleBarPart.Caption, HitTest(editor, editor, new Point(menu.Right + 4, middle)));
                // The upper edge resizes the window
                Assert.Equal(12, HitTest(editor, editor, new Point(width / 2, 1)));
                Assert.Equal(13, HitTest(editor, editor, new Point(1, 1)));
                Assert.Equal(14, HitTest(editor, editor, new Point(width - 1, 1)));
                Assert.Equal(1, HitTest(editor, editor, new Point(width / 2, titleBar.Bottom + 20)));

                // The row lets the mouse through, a menu item doesn't
                Assert.Equal(HtTransparent, HitTest(editor, titleBar, new Point(menu.Right + 4, middle)));
                var file = menu.Items[0].Bounds;
                Assert.Equal(1, HitTest(editor, menu, new Point(file.Left + file.Width / 2, file.Top + file.Height / 2)));
            });
        }

        [Fact]
        public void Window_KeepsItsSize_AfterMaximizedAndMinimized()
        {
            WithEditor((editor, _) =>
            {
                var titleBar = Get<EditorTitleBar>(editor, "_titleBar");
                var bounds = editor.Bounds;
                var clientSize = editor.ClientSize;
                foreach (var state in new[] { FormWindowState.Maximized, FormWindowState.Minimized, FormWindowState.Maximized })
                {
                    editor.WindowState = state;
                    Application.DoEvents();
                    if (state == FormWindowState.Maximized)
                    {
                        // The row is completely on the screen, up to its edge
                        var area = Screen.FromControl(editor).WorkingArea;
                        Assert.Equal(area.Top, titleBar.PointToScreen(Point.Empty).Y);
                        Assert.Equal(area.Bottom, editor.PointToScreen(new Point(0, editor.ClientSize.Height)).Y);
                        Assert.Equal((int)TitleBarPart.Close, HitTest(editor, editor, new Point(editor.ClientSize.Width - 1, 0)));
                    }

                    editor.WindowState = FormWindowState.Normal;
                    Application.DoEvents();
                    Assert.Equal(bounds, editor.Bounds);
                    Assert.Equal(clientSize, editor.ClientSize);
                }
            });
        }

        [Fact]
        public void WindowButtons_MaximizeAndRestore()
        {
            const int buttonDown = 0xA1, buttonUp = 0xA2;
            WithEditor((editor, _) =>
            {
                foreach (var expected in new[] { FormWindowState.Maximized, FormWindowState.Normal })
                {
                    SendMessage(editor.Handle, buttonDown, new IntPtr((int)TitleBarPart.Maximize), IntPtr.Zero);
                    SendMessage(editor.Handle, buttonUp, new IntPtr((int)TitleBarPart.Maximize), IntPtr.Zero);
                    Application.DoEvents();
                    Assert.Equal(expected, editor.WindowState);
                }

                // Released on another button: nothing happens
                SendMessage(editor.Handle, buttonDown, new IntPtr((int)TitleBarPart.Close), IntPtr.Zero);
                SendMessage(editor.Handle, buttonUp, new IntPtr((int)TitleBarPart.Minimize), IntPtr.Zero);
                Application.DoEvents();
                Assert.True(editor.Visible);
                Assert.Equal(FormWindowState.Normal, editor.WindowState);
            });
        }

        /// <summary>
        /// Everything the editor could set before the options bar was arranged again
        /// </summary>
        [Fact]
        public void EveryOption_IsStillThere()
        {
            var expected = new Dictionary<string, string[]>
            {
                ["btnRect"] = new[] { "btnLineColor", "btnFillColor", "lineThicknessButton", "lineThicknessUpDown", "shadowButton" },
                ["btnEllipse"] = new[] { "btnLineColor", "btnFillColor", "lineThicknessUpDown", "shadowButton" },
                ["btnLine"] = new[] { "btnLineColor", "lineThicknessUpDown", "shadowButton" },
                ["btnArrow"] = new[] { "btnLineColor", "lineThicknessUpDown", "arrowHeadsDropDownButton", "shadowButton" },
                ["btnFreehand"] = new[] { "btnLineColor", "lineThicknessUpDown" },
                ["btnText"] = new[] { "btnLineColor", "btnFillColor", "lineThicknessUpDown", "fontFamilyComboBox", "fontSizeUpDown", "fontBoldButton", "fontItalicButton", "textAlignmentButton", "shadowButton" },
                ["btnSpeechBubble"] = new[] { "btnLineColor", "btnFillColor", "lineThicknessUpDown", "fontFamilyComboBox", "fontSizeUpDown", "fontBoldButton", "fontItalicButton", "textAlignmentButton", "shadowButton" },
                ["btnStepLabel"] = new[] { "btnLineColor", "btnFillColor", "counterShapeButton", "counterUpDown", "shadowButton" },
                ["btnHighlight"] = new[] { "highlightModeButton" },
                ["btnObfuscate"] = new[] { "obfuscateModeButton" },
                ["btnCrop"] = new[] { "btnCropDefault", "btnCropVertical", "btnCropHorizontal", "btnCropAuto", "cutMarkStyleButton", "btnConfirm", "btnCancel" }
            };
            WithEditor((editor, surface) =>
            {
                var bar = Get<ToolStrip>(editor, "propertiesToolStrip");
                foreach (var tool in expected)
                {
                    Get<ToolStripButton>(editor, tool.Key).PerformClick();
                    Application.DoEvents();
                    Save(editor, "light-" + tool.Key);
                    var shown = bar.Items.Cast<ToolStripItem>().Where(item => item.Available).ToList();
                    Assert.All(tool.Value, name => Assert.True(shown.Any(item => item.Name == name), $"{tool.Key}: {name} is missing"));
                    Assert.All(shown.Where(item => item is not ToolStripSeparator), item => Assert.True(item.Placement == ToolStripItemPlacement.Main, $"{tool.Key}: no space for {item.Name}"));
                    // No separator at the ends and never two of them
                    Assert.False(shown[0] is ToolStripSeparator || shown[shown.Count - 1] is ToolStripSeparator, tool.Key);
                    Assert.DoesNotContain(shown.Zip(shown.Skip(1), (first, second) => first is ToolStripSeparator && second is ToolStripSeparator), isDouble => isDouble);
                }

                surface.DrawingMode = DrawingModes.None;
                var menus = new[] { "menuStrip1" }.SelectMany(name => Get<ToolStrip>(editor, name).Items.OfType<ToolStripMenuItem>());
                Assert.Equal(new[] { "fileStripMenuItem", "editToolStripMenuItem" }, menus.Take(2).Select(menu => menu.Name));
                foreach (string button in new[] { "btnUndo", "btnRedo", "btnClipboard", "btnSave" })
                {
                    Assert.Equal(ToolStripItemPlacement.Main, Get<ToolStripItem>(editor, button).Placement);
                }
            });
        }

        [Fact]
        public void FontList_ShowsNamesWithASample_TheFieldKeepsItsHeight()
        {
            WithEditor((editor, _) =>
            {
                Get<ToolStripButton>(editor, "btnText").PerformClick();
                Application.DoEvents();
                var fonts = Get<FontFamilyComboBox>(editor, "fontFamilyComboBox");
                int height = fonts.ComboBox.Height;
                typeof(FontFamilyComboBox).GetMethod("SizeList", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(fonts, null);
                Assert.Equal(height, fonts.ComboBox.Height);
                int row = (int)SendMessage(fonts.ComboBox.Handle, 0x0154, IntPtr.Zero, IntPtr.Zero);
                Assert.Equal(24 * editor.DeviceDpi / 96, row);

                int count = Math.Min(20, fonts.Items.Count), first = Math.Max(0, Math.Min(fonts.Items.Count - count, fonts.FindStringExact("Microsoft Sans Serif") - 2));
                using var bitmap = new Bitmap(fonts.ComboBox.DropDownWidth, row * count);
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    // Every font of this computer can be drawn
                    for (int i = 0; i < fonts.Items.Count; i++)
                    {
                        Draw(i, 0);
                    }

                    for (int i = 0; i < count; i++)
                    {
                        Draw(first + i, i);
                    }

                    void Draw(int index, int line) => typeof(FontFamilyComboBox).GetMethod("ComboBox_DrawItem", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(fonts, new object[]
                    {
                        fonts, new DrawItemEventArgs(graphics, fonts.ComboBox.Font, new Rectangle(0, line * row, bitmap.Width, row), index, line == 2 ? DrawItemState.Selected : DrawItemState.None)
                    });
                }

                if (!string.IsNullOrEmpty(PreviewFolder))
                {
                    bitmap.Save(Path.Combine(PreviewFolder, "fonts.png"));
                }

                Save(editor, "font-field");
            });
        }

        [Fact]
        public void Menu_StaysCentered_WhateverChangesTheRow()
        {
            WithEditor((editor, _) =>
            {
                AssertMenuIsCentered(editor);
                var plugins = Get<ToolStripMenuItem>(editor, "pluginToolStripMenuItem");
                plugins.Visible = !plugins.Available;
                Application.DoEvents();
                AssertMenuIsCentered(editor);
                foreach (int dpi in new[] { 144, 192, 96 })
                {
                    Invoke(editor, "ApplyDpi", dpi);
                    Application.DoEvents();
                    AssertMenuIsCentered(editor);
                }

                Assert.All(Get<ToolStrip>(editor, "menuStrip1").Items.Cast<ToolStripItem>().Where(item => item.Available), item => Assert.Equal(ToolStripItemPlacement.Main, item.Placement));
                // Some are in the overflow then
                editor.Width = 560;
                Application.DoEvents();
                AssertMenuIsCentered(editor);
            });
        }

        [Fact]
        public void Destinations_AreButtons_InTheOrderOfTheSettings_AndFollowTheSwitches()
        {
            var core = IniConfigRegistry.GetSection<ICoreConfiguration>();
            var previousOrder = core.DestinationOrder;
            var previousExcluded = core.ExcludeDestinations;
            var destinations = new[] { new StubDestination("LayoutA"), new StubDestination("LayoutB"), new StubDestination("LayoutC", true) };
            SimpleServiceProvider.Current.AddService<IDestination>(destinations);
            try
            {
                core.DestinationOrder = new List<string> { "LayoutC", "layoutA" };
                core.ExcludeDestinations = new List<string>();
                WithEditor((editor, _) =>
                {
                    var strip = Get<ToolStrip>(editor, "destinationsToolStrip");
                    List<string> Shown() => strip.Items.Cast<ToolStripItem>().Select(item => (item.Tag as IDestination)?.Designation).Where(name => name?.StartsWith("Layout") == true).ToList();
                    Assert.Equal(new[] { "LayoutC", "LayoutA", "LayoutB" }, Shown());
                    Assert.DoesNotContain(strip.Items.Cast<ToolStripItem>(), item => item.Tag is IDestination { Designation: "Clipboard" or "FileDialog" or "FileNoDialog" });
                    Assert.Same(Get<ToolStripItem>(editor, "btnSave"), strip.Items[strip.Items.Count - 1]);

                    core.DestinationOrder = new List<string> { "LayoutB" };
                    core.ExcludeDestinations = new List<string> { "LayoutA" };
                    Invoke(editor, "UpdateDestinationButtons");
                    Assert.Equal(new[] { "LayoutB", "LayoutC" }, Shown());

                    // Slow to find, e.g. the printers: only asked when its menu opens
                    Assert.Equal(0, destinations[2].Asked);
                    Invoke(editor, "FileMenuDropDownOpening", editor, EventArgs.Empty);
                    var file = Get<ToolStripMenuItem>(editor, "fileStripMenuItem");
                    Assert.Same(Get<ToolStripMenuItem>(editor, "_newImageMenuItem"), file.DropDownItems[0]);
                    Application.DoEvents();
                    Assert.Equal(0, destinations[2].Asked);
                    file.ShowDropDown();
                    file.DropDownItems.OfType<ToolStripMenuItem>().Single(item => item.Text == "LayoutC").ShowDropDown();
                    for (int i = 0; i < 100 && destinations[2].Asked == 0; i++)
                    {
                        Application.DoEvents();
                        Thread.Sleep(10);
                    }

                    Assert.Equal(1, destinations[2].Asked);
                    file.HideDropDown();
                });
            }
            finally
            {
                core.DestinationOrder = previousOrder;
                core.ExcludeDestinations = previousExcluded;
                foreach (var destination in destinations)
                {
                    destination.IsRemoved = true;
                }
            }
        }

        [Fact]
        public void PluginsMenu_HasThePanelsAndTheRecipes_ALineBetweenThePlugins()
        {
            var provider = SimpleServiceProvider.Current;
            var panels = new IEditorPanel[] { new Greenshot.Plugin.Stamps.StampsPanel(() => null), new StubPanel("Layout one"), new StubPanel("Layout two") };
            var recipes = provider.GetInstance<IRecipeManager>(isOptional: true) == null ? new IRecipeManager[] { new Greenshot.Recipes.RecipeManager() } : Array.Empty<IRecipeManager>();
            var triggers = provider.GetInstance<ITriggerManager>(isOptional: true) == null ? new ITriggerManager[] { Greenshot.Recipes.Triggers.TriggerManager.Instance } : Array.Empty<ITriggerManager>();
            var recipeEditor = new StubRecipeEditor();
            provider.AddService<IEditorPanel>(panels);
            provider.AddService(recipes);
            provider.AddService(triggers);
            provider.AddService<IRecipeEditorService>(recipeEditor);
            try
            {
                WithEditor((editor, _) =>
                {
                    var menu = Get<ToolStripMenuItem>(editor, "pluginToolStripMenuItem");
                    Assert.True(menu.Available);
                    Assert.DoesNotContain(Get<ToolStrip>(editor, "menuStrip1").Items.Cast<ToolStripItem>(), item => item.Text == Texts.Core.ContextmenuRecipes);
                    var items = menu.DropDownItems.Cast<ToolStripItem>().ToList();
                    string Shown() => string.Join(",", menu.DropDownItems.Cast<ToolStripItem>().Select(item => item is ToolStripSeparator ? "-" : item.Text));
                    string before = Shown();
                    Assert.Contains("-,Layout one,Layout two,-", before);
                    Assert.EndsWith(Texts.Core.ContextmenuManagerecipes + "," + Texts.Core.ContextmenuRecipeeditor, before);
                    Assert.Equal(2, items.Count(item => item is ToolStripSeparator));
                    menu.ShowDropDown();
                    Application.DoEvents();
                    Save(menu.DropDown, "plugins");
                    menu.HideDropDown();
                    items[items.Count - 2].PerformClick();
                    Assert.Equal(1, recipeEditor.Opened);

                    AssertMenuIsCentered(editor);
                    // Nothing twice when the recipes change
                    Invoke(editor, "UpdateRecipeMenuItems");
                    Assert.Equal(before, Shown());
                });
            }
            finally
            {
                provider.RemoveService<IEditorPanel>(panels);
                provider.RemoveService(recipes);
                provider.RemoveService(triggers);
                provider.RemoveService<IRecipeEditorService>(recipeEditor);
            }
        }

        /// <summary>
        /// The menu is in the middle of the row, like the icons and the buttons
        /// </summary>
        private static void AssertMenuIsCentered(ImageEditorForm editor)
        {
            var row = Get<EditorTitleBar>(editor, "_titleBar");
            foreach (string name in new[] { "menuStrip1", "destinationsToolStrip" })
            {
                var strip = Get<ToolStrip>(editor, name);
                foreach (ToolStripItem item in strip.Items.Cast<ToolStripItem>().Where(item => item.Placement == ToolStripItemPlacement.Main && item is not ToolStripSeparator))
                {
                    double middle = strip.Top + item.Bounds.Top + item.Bounds.Height / 2.0;
                    Assert.True(Math.Abs(middle - (row.Height - 1) / 2.0) <= 1, $"{item.Name} {item.Bounds} in {strip.Bounds}, padding {strip.Padding}, row {row.Height}");
                }
            }
        }

        private sealed class StubPanel : IEditorPanel
        {
            public StubPanel(string text) => MenuText = text;
            public string Id => "Test." + MenuText;
            public string Title => MenuText;
            public int Order => 1000;
            public string MenuText { get; }
            public string Shortcut => null;
            public bool IsAvailable(IEditorPanelContext context) => true;
            public object CreateViewModel(IEditorPanelContext context) => new object();
            public object CreateView(object viewModel) => null;
        }

        private sealed class StubRecipeEditor : IRecipeEditorService
        {
            public int Opened { get; private set; }
            public bool IsEditorOpen => false;
            public void OpenEditor(string recipeId = null)
            {
            }

            public void OpenRecipeManager() => Opened++;
        }

        /// <summary>
        /// Only for the pictures: the usual destinations, with their icons
        /// </summary>
        [Fact]
        public void Destinations_Pictures()
        {
            if (string.IsNullOrEmpty(PreviewFolder))
            {
                return;
            }

            string system = Environment.SystemDirectory;
            var destinations = new[]
            {
                ("Printer", DestinationIcons.Symbol("PrintFilled"), true), ("EMail", DestinationIcons.Symbol("DraftsFilled"), false), ("Windows10OCR", DestinationIcons.Symbol("TextScan2"), false),
                ("Viewer", DestinationIcons.Symbol("PhotoSquareFilled"), false), ("WindowsShare", DestinationIcons.Symbol("WindowsFilled"), false), ("ZXing", DestinationIcons.Symbol("QrCodeScanner"), false),
                ("T3CodeImage", DestinationIcons.Symbol("PhotoAiFilled"), false), ("T3CodeText", DestinationIcons.Symbol("NotesAiFilled"), false), ("T3CodeLastThread", DestinationIcons.Symbol("BookmarkAiFilled"), false),
                ("Paint", DestinationIcons.Exe(Path.Combine(system, "mspaint.exe"), 0), false)
            }.Select(entry => new StubDestination(entry.Item1, entry.Item3, entry.Item2)).ToArray();
            SimpleServiceProvider.Current.AddService<IDestination>(destinations);
            try
            {
                WithEditor((editor, _) =>
                {
                    for (int i = 0; i < 60; i++)
                    {
                        Application.DoEvents();
                        System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.Background);
                        Thread.Sleep(20);
                    }

                    Save(editor, "destinations");
                    // There is enough space
                    Assert.All(Get<ToolStrip>(editor, "destinationsToolStrip").Items.Cast<ToolStripItem>(), item => Assert.Equal(ToolStripItemPlacement.Main, item.Placement));
                    editor.Width = 620;
                    Application.DoEvents();
                    Save(editor, "destinations-narrow");
                    Assert.Equal(ToolStripItemPlacement.Main, Get<ToolStripItem>(editor, "btnSave").Placement);
                    Assert.All(Get<ToolStrip>(editor, "menuStrip1").Items.Cast<ToolStripItem>().Where(item => item.Available), item => Assert.Equal(ToolStripItemPlacement.Main, item.Placement));
                });
            }
            finally
            {
                foreach (var destination in destinations)
                {
                    destination.IsRemoved = true;
                }
            }
        }

        private sealed class StubDestination : DestinationBase
        {
            private int _asked;

            public StubDestination(string name, bool isSlow = false, string iconKey = null)
            {
                Designation = name;
                Descriptor = new DestinationDescriptor(name, iconKey: iconKey, hasDynamicDestinations: isSlow, loadDynamicsWhenOpened: isSlow);
            }

            public bool IsRemoved { get; set; }
            public int Asked => _asked;
            public override string Designation { get; }
            public override DestinationDescriptor Descriptor { get; }
            public override bool IsAvailableFor(ICaptureDetails metadata) => !IsRemoved && base.IsAvailableFor(metadata);

            public override System.Threading.Tasks.ValueTask<IReadOnlyList<IDestination>> GetDynamicDestinationsAsync(ICaptureDetails metadata, CancellationToken cancellationToken)
            {
                Interlocked.Increment(ref _asked);
                return base.GetDynamicDestinationsAsync(metadata, cancellationToken);
            }

            public override System.Threading.Tasks.Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken) => throw new NotSupportedException();
        }

        [Fact]
        public void ColorPopup_SecondClickClosesIt_TheEditorStaysInFront()
        {
            WithEditor((editor, _) =>
            {
                Get<ToolStripButton>(editor, "btnRect").PerformClick();
                Application.DoEvents();
                var bar = Get<ToolStrip>(editor, "propertiesToolStrip");
                var color = Get<ToolStripColorButton>(editor, "btnLineColor");
                object Popup() => typeof(ToolStripColorButton).GetField("_popup", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(color);
                void Send(string method) => typeof(ToolStripColorButton).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)
                    .Invoke(color, new object[] { method == "OnClick" ? EventArgs.Empty : new MouseEventArgs(MouseButtons.Left, 1, 20, 8, 0) });

                Send("OnMouseDown");
                Send("OnClick");
                var popup = Assert.IsType<Greenshot.Editor.Views.ColorPopup>(Popup());
                // The tool tip would be on top of it
                Assert.False(bar.ShowItemToolTips);

                // What Windows does first with a click in the editor
                typeof(System.Windows.Window).GetMethod("OnDeactivated", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(popup, new object[] { EventArgs.Empty });
                // Not closed yet, Windows is still activating the editor
                Assert.Same(popup, Popup());
                Assert.True(popup.IsClosing);
                Send("OnMouseDown");
                var wait = DateTime.UtcNow.AddMilliseconds(400);
                while (DateTime.UtcNow < wait)
                {
                    Application.DoEvents();
                    System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Background);
                }

                Send("OnClick");
                Assert.Null(Popup());
                Assert.True(bar.ShowItemToolTips);
            });
        }

        [Fact]
        public void Tabs_AreShownFromTheSecondCaptureOn_TheCanvasKeepsItsSize()
        {
            WithEditor((editor, _) =>
            {
                var tabs = Get<Control>(editor, "tabStrip");
                var panel = Get<Control>(editor, "panel1");
                Assert.False(tabs.Visible);
                int height = panel.Height;
                Invoke(editor, "AddNewImageTab");
                Application.DoEvents();
                Assert.True(tabs.Visible);
                Assert.Equal(height, panel.Height);
                Save(editor, "tabs");

                using var other = new ImageEditorForm(new Surface(new Bitmap(100, 80)), true, false);
                other.Show();
                Application.DoEvents();
                // A tab can be dragged into the other window
                Assert.True(Get<Control>(other, "tabStrip").Visible);
                other.Dispose();

                editor.CloseTab(editor.SelectedTab);
                Application.DoEvents();
                Assert.False(tabs.Visible);
                Assert.Equal(height, panel.Height);
            });
        }

        [Fact]
        public void AlignmentGrid_SetsBothDirectionsWithOneClick()
        {
            WithEditor((editor, surface) =>
            {
                Get<ToolStripButton>(editor, "btnText").PerformClick();
                Application.DoEvents();
                var alignment = Get<ToolStripAlignmentButton>(editor, "textAlignmentButton");
                alignment.DropDown.Items[6].PerformClick();
                Assert.Equal(StringAlignment.Near, surface.FieldAggregator.GetField(FieldType.TEXT_HORIZONTAL_ALIGNMENT).Value);
                Assert.Equal(StringAlignment.Far, surface.FieldAggregator.GetField(FieldType.TEXT_VERTICAL_ALIGNMENT).Value);
                Assert.True(((ToolStripButton)alignment.DropDown.Items[6]).Checked);
                Assert.Equal("Place:02", Greenshot.Base.Controls.IconBinder.GetSource(alignment).Symbol);

                surface.FieldAggregator.GetField(FieldType.TEXT_HORIZONTAL_ALIGNMENT).Value = StringAlignment.Far;
                Assert.Equal(StringAlignment.Far, alignment.HorizontalAlignment);
                alignment.ShowDropDown();
                Application.DoEvents();
                var cells = alignment.DropDown.Items.Cast<ToolStripItem>().Select(item => item.Bounds.Location).ToList();
                Assert.Equal(9, cells.Distinct().Count());
                Assert.Equal(3, cells.Select(cell => cell.X).Distinct().Count());
                Assert.Equal(3, cells.Select(cell => cell.Y).Distinct().Count());
                Save(alignment.DropDown, "alignment");
                alignment.HideDropDown();
                if (!string.IsNullOrEmpty(PreviewFolder))
                {
                    var thickness = Get<ToolStripDropDownButton>(editor, "lineThicknessButton");
                    thickness.ShowDropDown();
                    Application.DoEvents();
                    Save(thickness.DropDown, "thickness");
                    thickness.HideDropDown();
                }
            });
        }

        [Fact]
        public void LineThickness_OfTheMenu_GoesIntoTheField()
        {
            WithEditor((editor, surface) =>
            {
                Get<ToolStripButton>(editor, "btnRect").PerformClick();
                var button = Get<ToolStripDropDownButton>(editor, "lineThicknessButton");
                Invoke(editor, "LineThicknessDropDownOpening", button, EventArgs.Empty);
                button.DropDownItems.Cast<ToolStripItem>().Single(item => item.Text == "8 px").PerformClick();
                Assert.Equal(8, surface.FieldAggregator.GetField(FieldType.LINE_THICKNESS).Value);
            });
        }

        [Fact]
        public void Pictures_DarkNarrowAndLarge()
        {
            if (string.IsNullOrEmpty(PreviewFolder))
            {
                return;
            }

            var previousTheme = Configuration.EditorTheme;
            try
            {
                Configuration.EditorTheme = UiTheme.Dark;
                EditorTheme.Refresh();
                WithEditor((editor, _) =>
                {
                    foreach (string tool in new[] { "btnCursor", "btnRect", "btnText", "btnArrow", "btnObfuscate", "btnCrop" })
                    {
                        Get<ToolStripButton>(editor, tool).PerformClick();
                        Application.DoEvents();
                        Save(editor, "dark-" + tool);
                        Get<ToolStripButton>(editor, "btnCancel").PerformClick();
                    }

                    Get<ToolStripButton>(editor, "btnText").PerformClick();
                    editor.Width = 560;
                    Application.DoEvents();
                    Save(editor, "dark-narrow");
                    editor.Width = 1300;
                    typeof(ImageEditorForm).GetMethod("ApplyDpi", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(editor, new object[] { 144 });
                    Application.DoEvents();
                    Save(editor, "dark-150");
                    var arrows = Get<ToolStripDropDownButton>(editor, "arrowHeadsDropDownButton");
                    arrows.ShowDropDown();
                    Application.DoEvents();
                    Save(arrows.DropDown, "arrows");
                    arrows.HideDropDown();
                    Assert.All(new[] { "btnUndo", "btnClipboard", "btnSave" }, button => Assert.Equal(ToolStripItemPlacement.Main, Get<ToolStripItem>(editor, button).Placement));
                    var zoom = Get<ToolStripDropDownButton>(editor, "zoomStatusDropDownBtn");
                    Assert.True(zoom.Image.Height < Get<ToolStripItem>(editor, "btnUndo").Image.Height);
                    zoom.ShowDropDown();
                    Application.DoEvents();
                    Save(zoom.DropDown, "zoom");
                    zoom.HideDropDown();
                });
            }
            finally
            {
                Configuration.EditorTheme = previousTheme;
                EditorTheme.Refresh();
            }
        }

        [Fact]
        public void ColorPopup_TakesAColor_AndPinsIt()
        {
            var pinned = Configuration.PinnedColors.ToList();
            var recent = Configuration.RecentColors.ToList();
            var previousTheme = Configuration.EditorTheme;
            try
            {
                Configuration.PinnedColors.Clear();
                Configuration.RecentColors.Clear();
                Configuration.PinnedColors.AddRange(new[] { Color.FromArgb(230, 60, 50), Color.FromArgb(20, 160, 131), Color.FromArgb(255, 200, 0) });
                Configuration.RecentColors.AddRange(new[] { Color.Black, Color.White, Color.RoyalBlue, Color.FromArgb(120, 240, 140, 20) });
                foreach (var theme in new[] { UiTheme.Dark, UiTheme.Light })
                {
                    Configuration.EditorTheme = theme;
                    EditorTheme.Refresh();
                    RunSta(() =>
                    {
                        foreach (bool isFull in new[] { false, true })
                        {
                            var popup = new ColorPopup(IntPtr.Zero, new Rectangle(300, 200, 80, 26), 340, "Fill", true, Color.RoyalBlue);
                            Color? picked = null;
                            popup.ColorChanged += (_, color) => picked = color;
                            popup.Show(isFull, activate: false);
                            Pump();
                            SavePopup(popup, $"color-{theme}-{(isFull ? "full" : "quick")}");
                            if (isFull)
                            {
                                popup.HtmlBox.Text = "336699";
                                Assert.Equal(Color.FromArgb(0x33, 0x66, 0x99).ToArgb(), picked?.ToArgb());
                                Assert.Equal("51", popup.RedBox.Text);
                                popup.OpacityBox.Text = "50";
                                Assert.InRange((int)(picked?.A ?? 0), 126, 129);
                                popup.BlueBox.Text = "0";
                                Assert.Equal(0, (int)(picked?.B ?? 1));
                            }

                            popup.Close();
                        }
                    });
                }
            }
            finally
            {
                Configuration.EditorTheme = previousTheme;
                EditorTheme.Refresh();
                Configuration.PinnedColors.Clear();
                Configuration.PinnedColors.AddRange(pinned);
                Configuration.RecentColors.Clear();
                Configuration.RecentColors.AddRange(recent);
            }
        }

        [Theory]
        [InlineData("FF8000", 255, 255, 128, 0)]
        [InlineData("#F80", 255, 255, 136, 0)]
        [InlineData("80FF8000", 128, 255, 128, 0)]
        [InlineData(" orange ", 255, 255, 165, 0)]
        public void ColorPopup_ReadsColors(string text, int alpha, int red, int green, int blue)
        {
            Assert.True(ColorPopup.TryParse(text, 255, out var color));
            Assert.Equal(Color.FromArgb(alpha, red, green, blue).ToArgb(), color.ToArgb());
        }

        [Theory]
        [InlineData("")]
        [InlineData("FF80")]
        [InlineData("nocolor")]
        public void ColorPopup_IgnoresOtherTexts(string text) => Assert.False(ColorPopup.TryParse(text, 255, out _));

        [Fact]
        public void ColorChoices_KeepPinnedAndRecentApart()
        {
            var configuration = new EditorConfigurationImpl();
            var choices = new ColorChoices(configuration);
            choices.Use(Color.Crimson);
            choices.Use(Color.RoyalBlue);
            choices.Use(Color.Transparent);
            Assert.Equal(new[] { Color.RoyalBlue.ToArgb(), Color.Crimson.ToArgb() }, choices.Recent.Select(color => color.ToArgb()));
            // A color which is shown stays in its place
            choices.Use(Color.Crimson);
            Assert.Equal(Color.RoyalBlue.ToArgb(), choices.Recent[0].ToArgb());

            choices.Pin(Color.Crimson);
            Assert.True(choices.IsPinned(Color.FromArgb(220, 20, 60)));
            Assert.Equal(new[] { Color.RoyalBlue.ToArgb() }, choices.Recent.Select(color => color.ToArgb()));
            choices.Unpin(Color.Crimson);
            Assert.False(choices.IsPinned(Color.Crimson));
            choices.Remove(Color.RoyalBlue);
            Assert.DoesNotContain(choices.Recent, color => color.ToArgb() == Color.RoyalBlue.ToArgb());

            for (int i = 1; i <= ColorChoices.MaximumPinned + 2; i++)
            {
                choices.Pin(Color.FromArgb(i, i, i));
                choices.Use(Color.FromArgb(i, 100, 100));
            }

            Assert.Equal(ColorChoices.MaximumPinned, choices.Pinned.Count);
            Assert.False(choices.CanPin);
            Assert.Equal(ColorChoices.ShownRecent, choices.Recent.Count);
        }

        [Fact]
        public void ColorChoices_StandardColors_AreNotAmongTheRecentOnes_ButCanBePinned()
        {
            var choices = new ColorChoices(new EditorConfigurationImpl());
            choices.Use(Color.FromArgb(255, 0, 0));
            Assert.Empty(choices.Recent);
            choices.Pin(Color.Red);
            Assert.True(choices.IsPinned(Color.Red));
            choices.Unpin(Color.Red);
            Assert.False(choices.IsPinned(Color.Red));
            Assert.Empty(choices.Recent);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void ColorPopup_OffersTheStandardColors(bool allowsTransparent) => RunSta(() =>
        {
            var popup = new ColorPopup(IntPtr.Zero, new Rectangle(300, 200, 80, 26), 340, "Fill", allowsTransparent, Color.RoyalBlue);
            Color? picked = null;
            popup.ColorChanged += (_, color) => picked = color;
            popup.Show(isFull: false, activate: false);
            Pump();
            var dots = popup.StandardPanel.Children.Cast<System.Windows.Controls.RadioButton>().ToList();
            Assert.Equal(ColorChoices.Standard.Count + (allowsTransparent ? 1 : 0), dots.Count);
            dots[0].RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert.Equal(Color.Red.ToArgb(), picked?.ToArgb());
            Assert.True(popup.IsClosing);
        });

        [Fact]
        public void HsvColor_GoesBackToTheSameColor()
        {
            foreach (var color in new[] { Color.Black, Color.White, Color.Red, Color.FromArgb(51, 102, 153), Color.FromArgb(203, 222, 250), Color.FromArgb(1, 2, 3), Color.Magenta })
            {
                Assert.Equal(color.ToArgb(), HsvColor.FromColor(color).ToColor().ToArgb());
            }
        }

        private static int HitTest(Form editor, Control control, Point location)
        {
            var screen = control.PointToScreen(location);
            return (int)SendMessage(control.Handle, WmNcHitTest, IntPtr.Zero, new IntPtr((screen.Y << 16) | (screen.X & 0xFFFF)));
        }

        private static T Get<T>(ImageEditorForm editor, string field) where T : class =>
            (T)typeof(ImageEditorForm).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(editor);

        private static void Invoke(ImageEditorForm editor, string method, params object[] arguments) =>
            typeof(ImageEditorForm).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(editor, arguments);

        private static void Save(Control control, string name)
        {
            if (string.IsNullOrEmpty(PreviewFolder))
            {
                return;
            }

            using var bitmap = new Bitmap(control.Width, control.Height);
            control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, control.Size));
            if (control is ImageEditorForm editor)
            {
                // Without the desktop composition Windows draws its old title bar over the row
                var titleBar = Get<EditorTitleBar>(editor, "_titleBar");
                var location = editor.PointToScreen(titleBar.Location);
                titleBar.DrawToBitmap(bitmap, new Rectangle(new Point(location.X - editor.Left, location.Y - editor.Top), titleBar.Size));
            }

            bitmap.Save(Path.Combine(PreviewFolder, name + ".png"));
        }

        private static void SavePopup(System.Windows.Window popup, string name)
        {
            if (string.IsNullOrEmpty(PreviewFolder))
            {
                return;
            }

            const int scale = 2;
            var content = (System.Windows.FrameworkElement)popup.Content;
            var target = new RenderTargetBitmap((int)popup.ActualWidth * scale, (int)popup.ActualHeight * scale, 96 * scale, 96 * scale, System.Windows.Media.PixelFormats.Pbgra32);
            target.Render(content);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(target));
            using var stream = File.Create(Path.Combine(PreviewFolder, name + ".png"));
            encoder.Save(stream);
        }

        private static void Pump()
        {
            var frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(() => frame.Continue = false));
            Dispatcher.PushFrame(frame);
        }

        private static void WithEditor(Action<ImageEditorForm, Surface> test) => RunSta(() =>
        {
            using var surface = new Surface(new Bitmap(900, 500));
            using var editor = new ImageEditorForm(surface, true, false);
            editor.Bounds = new Rectangle(60, 60, 1080, 660);
            editor.Show();
            Application.DoEvents();
            test(editor, surface);
            editor.Hide();
        });

        private static void RunSta(Action test)
        {
            Exception failure = null;
            var uiThread = new Thread(() =>
            {
                try
                {
                    test();
                }
                catch (Exception exception)
                {
                    failure = exception;
                }
            });
            uiThread.SetApartmentState(ApartmentState.STA);
            uiThread.Start();
            Assert.True(uiThread.Join(TimeSpan.FromSeconds(60)), "The editor timed out.");
            if (failure != null)
            {
                ExceptionDispatchInfo.Capture(failure).Throw();
            }
        }
    }
}
