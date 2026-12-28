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
using System.Threading;
using System.Windows.Forms;
using Greenshot.Base.Controls;
using Greenshot.Base.Core;
using Greenshot.Base.Core.Enums;
using Greenshot.Base.Wpf;
using Greenshot.Editor.Configuration;
using Greenshot.Editor.Controls;
using Greenshot.Editor.Drawing;
using Greenshot.Editor.Forms;
using Xunit;

namespace Greenshot.Tests.Editor
{
    /// <summary>
    /// The icons of the editor are drawn from vector outlines in the colors of the theme.
    /// With GREENSHOT_EDITOR_ICONS_PREVIEW (a folder) pictures of the editor are saved there.
    /// </summary>
    [Collection(TestCollections.WpfThemeState)]
    public class EditorIconsTests
    {
        public EditorIconsTests()
        {
            TestEnvironment.EnsureInitialized();
            if (!string.IsNullOrEmpty(PreviewFolder))
            {
                // Without a display (a disconnected session) WinForms draws the tool strips and menus for 256 colors
                typeof(Form).Assembly.GetType("System.Windows.Forms.DisplayInformation")?.GetField("bitsPerPixel", BindingFlags.NonPublic | BindingFlags.Static)?.SetValue(null, (short)32);
            }
        }

        [Theory]
        [InlineData(16)]
        [InlineData(20)]
        [InlineData(24)]
        [InlineData(32)]
        public void EverySymbol_IsDrawnInTheSize(int pixelSize)
        {
            foreach (string symbol in UiIcons.Names.Concat(new[] { "Number:0", "Number:7", "Number:42", "Number:100" }))
            {
                using var bitmap = SymbolBitmap.Create(symbol, Color.Black, Color.Black, pixelSize);
                Assert.Equal(new Size(pixelSize, pixelSize), bitmap.Size);
                int visible = 0;
                for (int y = 0; y < pixelSize; y++)
                {
                    for (int x = 0; x < pixelSize; x++)
                    {
                        visible += bitmap.GetPixel(x, y).A > 128 ? 1 : 0;
                    }
                }

                // Something, but not only a filled box
                Assert.True(visible >= pixelSize / 2 && visible < pixelSize * pixelSize * 0.95, $"{symbol} at {pixelSize}: {visible} pixels");
            }
        }

        [Fact]
        public void UnknownSymbol_HasNoPicture()
        {
            Assert.Null(SymbolBitmap.Create("NoSuchIcon", Color.Black, Color.Black, 16));
            Assert.Null(SymbolBitmap.Create("Number:x", Color.Black, Color.Black, 16));
        }

        [Fact]
        public void Editor_AllIconsAreSymbols_AndFollowTheThemeAndTheSelectedTool()
        {
            var configuration = IniConfigHelper.EnsureSection<IEditorConfiguration>(() => new EditorConfigurationImpl());
            var previousTheme = configuration.EditorTheme;
            try
            {
                configuration.EditorTheme = UiTheme.Light;
                EditorTheme.Refresh();
                WithEditor((editor, surface) =>
                {
                    var tools = Get<ToolStrip>(editor, "toolsToolStrip");
                    var rectangle = Get<ToolStripButton>(editor, "btnRect");
                    foreach (string name in new[] { "menuStrip1", "toolsToolStrip", "destinationsToolStrip", "propertiesToolStrip", "zoomMenuStrip" })
                    {
                        foreach (var item in WithSubItems(Get<ToolStrip>(editor, name)).Where(item => IconBinder.GetSource(item) is { Symbol: not null }))
                        {
                            Assert.True(item.Image != null, $"{item.Name} has no icon");
                        }
                    }

                    Assert.All(tools.Items.OfType<ToolStripButton>(), button => Assert.True(IconBinder.GetSource(button)?.Symbol != null, $"{button.Name} has no symbol"));
                    string light = IconBinder.GetSource(rectangle).Key;
                    Save(editor, "light-select");

                    rectangle.PerformClick();
                    Application.DoEvents();
                    string selected = IconBinder.GetSource(rectangle).Key;
                    Save(editor, "light-rectangle");

                    configuration.EditorTheme = UiTheme.Dark;
                    EditorTheme.Refresh();
                    Application.DoEvents();
                    string dark = IconBinder.GetSource(rectangle).Key;
                    foreach (string tool in new[] { "btnRect", "btnText", "btnStepLabel", "btnArrow", "btnHighlight", "btnObfuscate", "btnCrop", "btnEmoji" })
                    {
                        Get<ToolStripButton>(editor, tool).PerformClick();
                        Application.DoEvents();
                        Save(editor, "dark-" + tool);
                    }

                    foreach (string menu in new[] { "editToolStripMenuItem", "objectToolStripMenuItem", "fileStripMenuItem" })
                    {
                        SaveMenu(editor, menu);
                    }

                    var element = new RectangleContainer(surface) { Left = 20, Top = 20, Width = 60, Height = 40 };
                    surface.AddElement(element, false);
                    using (var menu = new ContextMenuStrip())
                    {
                        new DrawableContainerList { element }.AddContextMenuItems(menu, surface, new MouseEventArgs(MouseButtons.Right, 1, 30, 30, 0));
                        EditorTheme.ApplyRenderer(menu);
                        Assert.True(WithSubItems(menu).Count(item => IconBinder.GetSource(item)?.Symbol != null && item.Image != null) >= 13);
                        menu.Show(editor, 10, 10);
                        Application.DoEvents();
                        Save(menu, "menu-element");
                    }

                    // As on a display with 150%
                    typeof(ImageEditorForm).GetMethod("ApplyDpi", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(editor, new object[] { 144 });
                    Application.DoEvents();
                    Assert.Equal(IconSizing.PixelSize(144), rectangle.Image.Width);
                    Save(editor, "dark-150");

                    if (!SystemInformation.HighContrast)
                    {
                        Assert.Equal(3, new[] { light, selected, dark }.Distinct().Count());
                    }
                });
            }
            finally
            {
                configuration.EditorTheme = previousTheme;
                EditorTheme.Refresh();
            }
        }

        private static IEnumerable<ToolStripItem> WithSubItems(ToolStrip toolStrip) => toolStrip.Items.Cast<ToolStripItem>()
            .SelectMany(item => new[] { item }.Concat(item is ToolStripDropDownItem { HasDropDownItems: true } dropDownItem ? WithSubItems(dropDownItem.DropDown) : Enumerable.Empty<ToolStripItem>()));

        private static T Get<T>(ImageEditorForm editor, string field) where T : class =>
            (T)typeof(ImageEditorForm).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(editor);

        private static string PreviewFolder => Environment.GetEnvironmentVariable("GREENSHOT_EDITOR_ICONS_PREVIEW");

        private static void Save(Control control, string name)
        {
            if (string.IsNullOrEmpty(PreviewFolder))
            {
                return;
            }

            using var bitmap = new Bitmap(control.Width, control.Height);
            control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, control.Size));
            bitmap.Save(Path.Combine(PreviewFolder, name + ".png"));
        }

        private static void SaveMenu(ImageEditorForm editor, string field)
        {
            if (string.IsNullOrEmpty(PreviewFolder) || Get<ToolStripMenuItem>(editor, field) is not { } menu)
            {
                return;
            }

            menu.ShowDropDown();
            Application.DoEvents();
            Save(menu.DropDown, "menu-" + field);
            menu.HideDropDown();
        }

        private static void WithEditor(Action<ImageEditorForm, Surface> test)
        {
            Exception failure = null;
            var uiThread = new Thread(() =>
            {
                try
                {
                    using var surface = new Surface(new Bitmap(900, 500));
                    using var editor = new ImageEditorForm(surface, true, false);
                    editor.Show();
                    Application.DoEvents();
                    test(editor, surface);
                    editor.Hide();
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
