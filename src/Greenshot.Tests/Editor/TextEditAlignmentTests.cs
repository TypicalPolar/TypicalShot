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
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Greenshot.Base.Interfaces.Drawing;
using Greenshot.Editor.Drawing;
using Greenshot.Editor.Drawing.Fields;
using Xunit;

namespace Greenshot.Tests.Editor
{
    /// <summary>
    /// The text stays where it is when its editing starts
    /// </summary>
    public class TextEditAlignmentTests
    {
        public TextEditAlignmentTests() => TestEnvironment.EnsureInitialized();

        [Theory]
        [InlineData(false, StringAlignment.Near, "one", "Tahoma", 20)]
        [InlineData(false, StringAlignment.Center, "one", "Tahoma", 20)]
        [InlineData(false, StringAlignment.Far, "one", "Tahoma", 20)]
        [InlineData(false, StringAlignment.Center, "one\r\ntwo", "Tahoma", 20)]
        [InlineData(true, StringAlignment.Center, "one", "Tahoma", 20)]
        [InlineData(true, StringAlignment.Far, "one\r\ntwo", "Tahoma", 20)]
        // Windows places these lines higher than Font.Height says
        [InlineData(false, StringAlignment.Far, "one", "Segoe UI", 20)]
        [InlineData(false, StringAlignment.Far, "one", "Arial", 11)]
        public void EditedText_IsWhereTheFinishedTextIs(bool bubble, StringAlignment alignment, string text, string family, float size) => Edit(bubble, alignment, text, (element, box) =>
        {
            element.SetFieldValue(FieldType.FONT_FAMILY, family);
            element.SetFieldValue(FieldType.FONT_SIZE, size);
            using var finished = new Bitmap(300, 200);
            using (var graphics = Graphics.FromImage(finished))
            {
                graphics.Clear(Color.White);
                // Only the letters, without the line around them
                TextContainer.DrawText(graphics, new Dapplo.Windows.Common.Structs.NativeRect(20, 20, 200, 120), 2, Color.Blue, false, element.StringFormat, element.Text, element.Font);
            }

            var expected = Ink(finished);
            var actual = EditedInk(box);
            Assert.InRange(actual.Top, expected.Top - 2, expected.Top + 2);
            Assert.InRange(actual.Bottom, expected.Bottom - 2, expected.Bottom + 2);
        });

        [Fact]
        public void WhileTyping_TheTextStaysInTheMiddle_AndTheCursorInTheText() => Edit(false, StringAlignment.Center, "one", (element, box) =>
        {
            int single = EditedInk(box).Top;
            box.Select(box.TextLength, 0);
            // As typed: Enter first scrolls, there is no room below the last line
            box.SelectedText = "\r\ntwo\r\nthree";
            var three = EditedInk(box);
            Assert.InRange(three.Top, single - 2 * box.Font.Height, single - box.Font.Height + 2);
            Assert.Equal(0, box.GetCharIndexFromPosition(new Point(box.Width / 2 - 20, three.Top - box.Top)));
            AssertCaretIsAtTheEnd(box);

            element.SetFieldValue(FieldType.TEXT_VERTICAL_ALIGNMENT, StringAlignment.Far);
            Assert.True(EditedInk(box).Bottom > three.Bottom + 10);

            element.SetFieldValue(FieldType.TEXT_VERTICAL_ALIGNMENT, StringAlignment.Center);
            box.Text = "one";
            Assert.InRange(EditedInk(box).Top, single - 1, single + 1);
        });

        [Fact]
        public void MoreTextThanFits_StartsAtTheTop() => Edit(false, StringAlignment.Center, "one", (_, box) =>
        {
            box.Text = string.Join("\r\n", Enumerable.Repeat("line", 40));
            Assert.InRange(box.GetPositionFromCharIndex(0).Y, 0, 2);
        });

        private static void AssertCaretIsAtTheEnd(TextBox box)
        {
            if (!box.Focused)
            {
                // Without the focus (e.g. a locked session) there is no cursor
                return;
            }

            Assert.True(GetCaretPos(out var caret));
            Assert.InRange(caret.Y, box.GetPositionFromCharIndex(box.TextLength - 1).Y - 2, box.GetPositionFromCharIndex(box.TextLength - 1).Y + 2);
        }

        private static Rectangle EditedInk(TextBox box)
        {
            // The selection is blue as well
            box.Select(box.TextLength, 0);
            using var bitmap = new Bitmap(box.Width, box.Height);
            box.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
            var ink = Ink(bitmap);
            ink.Offset(box.Location);
            return ink;
        }

        private static Rectangle Ink(Bitmap bitmap)
        {
            var points = Enumerable.Range(0, bitmap.Width * bitmap.Height).Select(index => new Point(index % bitmap.Width, index / bitmap.Width))
                .Where(point => bitmap.GetPixel(point.X, point.Y) is { B: > 150, R: < 120 }).ToList();
            Assert.NotEmpty(points);
            return Rectangle.FromLTRB(points.Min(point => point.X), points.Min(point => point.Y), points.Max(point => point.X), points.Max(point => point.Y));
        }

        private static void Edit(bool bubble, StringAlignment alignment, string text, Action<TextContainer, TextBox> check)
        {
            Exception failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    using var form = new Form { FormBorderStyle = FormBorderStyle.None, StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000), Size = new Size(320, 220), ShowInTaskbar = false };
                    using var surface = new Surface(new Bitmap(300, 200));
                    form.Controls.Add(surface);
                    form.Show();
                    TextContainer element = bubble ? new SpeechbubbleContainer(surface) : new TextContainer(surface);
                    element.Left = 20;
                    element.Top = 20;
                    element.Width = 200;
                    element.Height = 120;
                    (element as SpeechbubbleContainer)?.SetTailLocation(250, 180);
                    surface.AddElement(element, false, false);
                    element.SetFieldValue(FieldType.FONT_FAMILY, "Tahoma");
                    element.SetFieldValue(FieldType.FONT_SIZE, 20f);
                    element.SetFieldValue(FieldType.LINE_THICKNESS, 2);
                    element.SetFieldValue(FieldType.LINE_COLOR, Color.Blue);
                    element.SetFieldValue(FieldType.TEXT_VERTICAL_ALIGNMENT, alignment);
                    element.Text = text;
                    element.OnDoubleClick();
                    check(element, surface.Controls.OfType<TextBox>().Single());
                }
                catch (Exception exception)
                {
                    failure = exception;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            Assert.True(failure == null, failure?.ToString());
        }

        [DllImport("user32.dll")]
        private static extern bool GetCaretPos(out Point point);
    }
}
