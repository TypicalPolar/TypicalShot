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
    /// The properties bar only takes a row of the editor window when there is something to show in it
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
        public void NothingToShow_TheRowIsGone_AToolBringsItBackInItsPlace()
        {
            WithEditor((editor, surface) =>
            {
                var bar = Get<ToolStrip>(editor, "propertiesToolStrip");
                var destinations = Get<ToolStrip>(editor, "destinationsToolStrip");
                var content = Get<ToolStripContainer>(editor, "topToolStripContainer").ContentPanel;
                Assert.False(bar.Visible);
                Assert.InRange(content.Top - destinations.Bottom, 0, 5);
                SavePreview(editor, "select");

                for (int i = 0; i < 3; i++)
                {
                    Get<ToolStripButton>(editor, "btnRect").PerformClick();
                    Application.DoEvents();
                    Assert.True(bar.Visible);
                    Assert.True(bar.Top >= destinations.Bottom, $"{i}: menu {Get<ToolStrip>(editor, "menuStrip1").Bounds}, destinations {destinations.Bounds}, bar {bar.Bounds}");
                    Assert.InRange(content.Top - bar.Bottom, 0, 5);
                    SavePreview(editor, "rectangle");

                    Get<ToolStripButton>(editor, "btnCursor").PerformClick();
                    Application.DoEvents();
                    Assert.False(bar.Visible);
                    Assert.InRange(content.Top - destinations.Bottom, 0, 5);
                }
            });
        }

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
                Assert.False(bar.Visible);
            });
        }

        /// <summary>
        /// The captured mouse pointer is an icon: it has nothing to show in the bar
        /// </summary>
        [Fact]
        public void CapturedMousePointer_DoesntKeepTheRow()
        {
            WithEditor((editor, surface) =>
            {
                surface.SelectElement(surface.AddIconContainer(SystemIcons.Information, 10, 10));
                Application.DoEvents();
                Assert.False(Get<ToolStrip>(editor, "propertiesToolStrip").Visible);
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
