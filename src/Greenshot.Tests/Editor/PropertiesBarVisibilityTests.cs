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
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Forms;
using Greenshot.Base.Interfaces;
using Greenshot.Editor.Drawing;
using Greenshot.Editor.Forms;
using Xunit;

namespace Greenshot.Tests.Editor
{
    /// <summary>
    /// The properties bar keeps its row of the editor window with the select tool, so the canvas doesn't move
    /// </summary>
    public class PropertiesBarVisibilityTests
    {
        public PropertiesBarVisibilityTests() => TestEnvironment.EnsureInitialized();

        private static T Get<T>(ImageEditorForm editor, string field) =>
            (T)typeof(ImageEditorForm).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(editor);

        private static void WithEditor(Action<ImageEditorForm, Surface> test)
        {
            Exception failure = null;
            var uiThread = new Thread(() =>
            {
                try
                {
                    using var surface = new Surface(new Bitmap(900, 500));
                    surface.DrawingMode = DrawingModes.None;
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
            Assert.True(uiThread.Join(TimeSpan.FromSeconds(30)), "The editor timed out.");
            if (failure != null)
            {
                ExceptionDispatchInfo.Capture(failure).Throw();
            }
        }

        private static void SavePreview(ImageEditorForm editor, string name)
        {
            var folder = Environment.GetEnvironmentVariable("GREENSHOT_PROPERTIES_BAR_PREVIEW");
            if (string.IsNullOrEmpty(folder))
            {
                return;
            }

            using var bitmap = new Bitmap(editor.Width, editor.Height);
            editor.DrawToBitmap(bitmap, new Rectangle(Point.Empty, editor.Size));
            bitmap.Save(Path.Combine(folder, name + ".png"));
        }

        [Fact]
        public void SelectTool_HasItsButtonsInTheBar_TheCanvasDoesntMoveWithAnotherTool()
        {
            WithEditor((editor, surface) =>
            {
                var bar = Get<ToolStrip>(editor, "propertiesToolStrip");
                Assert.True(bar.Visible);
                Assert.Equal(0, bar.Top);
                AssertElementButtons(editor, true);
                var location = surface.PointToScreen(Point.Empty);
                SavePreview(editor, "select");

                foreach (string tool in new[] { "btnRect", "btnText", "btnCrop" })
                {
                    Get<ToolStripButton>(editor, tool).PerformClick();
                    Application.DoEvents();
                    Assert.True(bar.Visible);
                    AssertElementButtons(editor, false);
                    Assert.Equal(location, surface.PointToScreen(Point.Empty));
                    SavePreview(editor, tool);
                    // The tools wait until a crop is confirmed or cancelled
                    if (tool == "btnCrop")
                    {
                        Get<ToolStripButton>(editor, "btnCancel").PerformClick();
                        Application.DoEvents();
                    }

                    Get<ToolStripButton>(editor, "btnCursor").PerformClick();
                    Application.DoEvents();
                    Assert.True(bar.Visible);
                    AssertElementButtons(editor, true);
                    Assert.Equal(location, surface.PointToScreen(Point.Empty));
                }
            });
        }

        [Fact]
        public void ElementButtons_AreEnabledWhenTheyCanDoSomething()
        {
            WithEditor((editor, surface) =>
            {
                bool IsEnabled(string name) => Get<ToolStripButton>(editor, name).Enabled;
                AssertEnabled(false, false, false);

                var bottom = new RectangleContainer(surface) { Left = 50, Top = 50, Width = 100, Height = 80 };
                var top = new RectangleContainer(surface) { Left = 90, Top = 90, Width = 100, Height = 80 };
                surface.AddElement(bottom, false);
                surface.AddElement(top, false);
                surface.SelectElement(bottom);
                Application.DoEvents();
                AssertEnabled(true, false, true);

                Get<ToolStripButton>(editor, "upToTopButton").PerformClick();
                Application.DoEvents();
                Assert.Same(bottom, surface.Elements[surface.Elements.Count - 1]);
                AssertEnabled(false, true, true);

                Get<ToolStripButton>(editor, "downOneLevelButton").PerformClick();
                Application.DoEvents();
                Assert.Same(top, surface.Elements[surface.Elements.Count - 1]);
                AssertEnabled(true, false, true);

                surface.DeselectAllElements();
                Application.DoEvents();
                AssertEnabled(false, false, false);

                void AssertEnabled(bool up, bool down, bool save)
                {
                    Assert.Equal((up, up, down, down, save, true), (IsEnabled("upToTopButton"), IsEnabled("upOneLevelButton"), IsEnabled("downOneLevelButton"),
                        IsEnabled("downToBottomButton"), IsEnabled("saveElementsButton"), IsEnabled("loadElementsButton")));
                }
            });
        }

        [Fact]
        public void EditMenu_HasSelectAllAndDelete()
        {
            WithEditor((editor, surface) =>
            {
                var items = Get<ToolStripMenuItem>(editor, "editToolStripMenuItem").DropDownItems;
                Assert.Contains(Get<ToolStripMenuItem>(editor, "selectAllToolStripMenuItem"), items.Cast<ToolStripItem>());
                Assert.Contains(Get<ToolStripMenuItem>(editor, "removeObjectToolStripMenuItem"), items.Cast<ToolStripItem>());
                surface.AddElement(new RectangleContainer(surface) { Left = 50, Top = 50, Width = 100, Height = 80 }, false);
                surface.AddElement(new RectangleContainer(surface) { Left = 90, Top = 90, Width = 100, Height = 80 }, false);

                Get<ToolStripMenuItem>(editor, "selectAllToolStripMenuItem").PerformClick();
                Application.DoEvents();
                Assert.Equal(2, surface.SelectedElements.Count);
                Get<ToolStripMenuItem>(editor, "removeObjectToolStripMenuItem").PerformClick();
                Assert.Empty(surface.Elements);
            });
        }

        private static void AssertElementButtons(ImageEditorForm editor, bool available) => Assert.All(
            new[] { "upToTopButton", "upOneLevelButton", "downOneLevelButton", "downToBottomButton", "saveElementsButton", "loadElementsButton" },
            name => Assert.Equal(available, Get<ToolStripButton>(editor, name).Available));

        [Fact]
        public void ElementWithProperties_TheRowStays_SoTheCanvasDoesntMoveWhileSelecting()
        {
            WithEditor((editor, surface) =>
            {
                var bar = Get<ToolStrip>(editor, "propertiesToolStrip");
                var rectangle = new RectangleContainer(surface) { Left = 50, Top = 50, Width = 100, Height = 80 };
                surface.AddElement(rectangle, false);
                surface.SelectElement(rectangle);
                Application.DoEvents();
                Assert.True(bar.Visible);
                var location = surface.PointToScreen(Point.Empty);

                surface.DeselectAllElements();
                Application.DoEvents();
                Assert.True(bar.Visible);
                Assert.Equal(location, surface.PointToScreen(Point.Empty));

                surface.RemoveElement(rectangle, false);
                surface.OnElementsChanged();
                Application.DoEvents();
                Assert.True(bar.Visible);
                Assert.Equal(location, surface.PointToScreen(Point.Empty));
            });
        }

        [Fact]
        public void WindowFittedToTheCapture_HasNoScrollBars_WhenAToolShowsTheBar()
        {
            WithEditor((editor, surface) =>
            {
                editor.Size = (Size)typeof(ImageEditorForm).GetMethod("GetOptimalWindowSize", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(editor, null);
                Application.DoEvents();
                Get<ToolStripButton>(editor, "btnRect").PerformClick();
                Application.DoEvents();
                Assert.True(Get<ToolStrip>(editor, "propertiesToolStrip").Visible);
                var panel = Get<Panel>(editor, "panel1");
                Assert.False(panel.VerticalScroll.Visible);
                Assert.False(panel.HorizontalScroll.Visible);
            });
        }
    }
}
