/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026  Thomas Braun, Jens Klingen, Robin Krom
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
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.Serialization;
using Dapplo.Windows.Common.Extensions;
using Dapplo.Windows.Common.Structs;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Interfaces.Drawing;
using Greenshot.Editor.Drawing.Fields;
using Greenshot.Editor.Helpers;
using Greenshot.ImageSharpDrawing;

namespace Greenshot.Editor.Drawing
{
    /// <summary>
    /// Description of SpeechbubbleContainer.
    /// </summary>
    [Serializable]
    public class SpeechbubbleContainer : TextContainer
    {
        private Point _initialGripperPoint;

        // Only used for serializing the TargetGripper location
        private Point _storedTargetGripperLocation;

        /// <summary>
        /// Store the current location of the target gripper
        /// </summary>
        /// <param name="context"></param>
        [OnSerializing]
        private void SetValuesOnSerializing(StreamingContext context)
        {
            if (TargetAdorner != null)
            {
                _storedTargetGripperLocation = TargetAdorner.Location;
            }
        }

        /// <summary>
        /// Restore the target gripper
        /// </summary>
        /// <param name="streamingContext">StreamingContext</param>
        protected override void OnDeserialized(StreamingContext streamingContext)
        {
            base.OnDeserialized(streamingContext);
            InitTargetAdorner(_storedTargetGripperLocation);
        }

        public SpeechbubbleContainer(ISurface parent) : base(parent)
        {
        }

        /// <summary>
        /// We set our own field values
        /// </summary>
        protected override void InitializeFields()
        {
            AddField(GetType(), FieldType.LINE_THICKNESS, 2);
            AddField(GetType(), FieldType.LINE_COLOR, Color.Blue);
            AddField(GetType(), FieldType.SHADOW, false);
            AddField(GetType(), FieldType.FONT_ITALIC, false);
            AddField(GetType(), FieldType.FONT_BOLD, true);
            AddField(GetType(), FieldType.FILL_COLOR, Color.White);
            AddField(GetType(), FieldType.FONT_FAMILY, FontFamily.GenericSansSerif.Name);
            AddField(GetType(), FieldType.FONT_SIZE, 20f);
            AddField(GetType(), FieldType.TEXT_HORIZONTAL_ALIGNMENT, StringAlignment.Center);
            AddField(GetType(), FieldType.TEXT_VERTICAL_ALIGNMENT, StringAlignment.Center);
        }

        /// <summary>
        /// Called from Surface (the _parent) when the drawing begins (mouse-down)
        /// </summary>
        /// <returns>true if the surface doesn't need to handle the event</returns>
        public override bool HandleMouseDown(int mouseX, int mouseY)
        {
            if (TargetAdorner == null)
            {
                _initialGripperPoint = new NativePoint(mouseX, mouseY);
                InitTargetAdorner(_initialGripperPoint);
            }

            return base.HandleMouseDown(mouseX, mouseY);
        }

        /// <summary>
        /// Overriding the HandleMouseMove will help us to make sure the tail is always visible.
        /// Should fix BUG-1682
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns>base.HandleMouseMove</returns>
        public override bool HandleMouseMove(int x, int y)
        {
            bool returnValue = base.HandleMouseMove(x, y);

            bool leftAligned = _boundsAfterResize.Right - _boundsAfterResize.Left >= 0;
            bool topAligned = _boundsAfterResize.Bottom - _boundsAfterResize.Top >= 0;

            int xOffset = leftAligned ? -20 : 20;
            int yOffset = topAligned ? -20 : 20;

            NativePoint initialGripperPoint = _initialGripperPoint;
            NativePoint newGripperLocation = initialGripperPoint.Offset(xOffset, yOffset);

            if (TargetAdorner.Location != newGripperLocation)
            {
                Invalidate();
                TargetAdorner.Location = newGripperLocation;
                Invalidate();
            }

            return returnValue;
        }

        [NonSerialized] private (int Left, int Top, int Width, int Height, int LineThickness, bool Shadow, NativePoint Target)? _drawingBoundsKey;
        [NonSerialized] private NativeRect _drawingBounds;

        /// <summary>
        /// The DrawingBound should be so close as possible to the shape, so we don't invalidate to much.
        /// </summary>
        public override NativeRect DrawingBounds
        {
            get
            {
                if (Status == EditStatus.UNDRAWN) return NativeRect.Empty;

                int lineThickness = GetFieldValueAsInt(FieldType.LINE_THICKNESS);
                bool shadow = GetFieldValueAsBool(FieldType.SHADOW);
                var key = (Left, Top, Width, Height, lineThickness, shadow, TargetAdorner.Location);
                // The paint asks several times per element, the outline is only measured when its inputs change
                if (_drawingBoundsKey == key)
                {
                    return _drawingBounds;
                }

                int inflateValue = lineThickness + 2 + (shadow ? 6 : 0);
                using GraphicsPath outline = CreateOutline();
                _drawingBounds = new NativeRect(Left, Top, Width, Height).Normalize()
                    .Union(Rectangle.Round(outline.GetBounds()))
                    .Inflate(inflateValue, inflateValue);
                _drawingBoundsKey = key;
                return _drawingBounds;
            }
        }

        /// <summary>
        /// The bubble and its tail as one closed path
        /// </summary>
        internal GraphicsPath CreateOutline()
        {
            var rect = new NativeRect(Left, Top, Width, Height).Normalize();
            var points = SpeechBubbleOutline.Create(rect.Left, rect.Top, rect.Width, rect.Height, TargetAdorner.Location.X, TargetAdorner.Location.Y);
            var outline = new GraphicsPath();
            outline.AddBeziers(points.Select(point => new PointF(point.X, point.Y)).ToArray());
            outline.CloseFigure();
            return outline;
        }

        /// <summary>
        /// The tail moves along with the bubble
        /// </summary>
        public override void MoveBy(int dx, int dy)
        {
            base.MoveBy(dx, dy);
            MoveTailBy(dx, dy);
        }

        /// <summary>
        /// New bounds of the same size are a move (e.g. snapped to an edge, or a new position in the panel), the tail moves along.
        /// When the bubble is resized the tail keeps pointing to its target.
        /// </summary>
        public override void ApplyBounds(NativeRectFloat newBounds)
        {
            int left = Left, top = Top, width = Width, height = Height;
            base.ApplyBounds(newBounds);
            if (Width == width && Height == height)
            {
                MoveTailBy(Left - left, Top - top);
            }
        }

        private void MoveTailBy(int dx, int dy)
        {
            if (TargetAdorner != null)
            {
                TargetAdorner.Location = TargetAdorner.Location.Offset(dx, dy);
            }
        }

        /// <summary>
        /// Explicitly set the location of the speech bubble tail gripper.
        /// </summary>
        public void SetTailLocation(NativePoint location)
        {
            if (TargetAdorner == null)
            {
                InitTargetAdorner(location);
            }
            else
            {
                TargetAdorner.Location = location;
            }
        }

        public void SetTailLocation(int x, int y)
        {
            SetTailLocation(new NativePoint(x, y));
        }

        /// <summary>
        /// This is to draw the actual container
        /// </summary>
        /// <param name="graphics"></param>
        /// <param name="renderMode"></param>
        public override void Draw(Graphics graphics, RenderMode renderMode)
        {
            if (TargetAdorner == null)
            {
                var rectInit = new NativeRect(Left, Top, Width, Height).Normalize();
                InitTargetAdorner(new NativePoint(rectInit.Left - 20, rectInit.Bottom + 25));
            }

            graphics.SmoothingMode = SmoothingMode.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.PixelOffsetMode = PixelOffsetMode.None;
            SetTextRendering(graphics);

            Color lineColor = GetFieldValueAsColor(FieldType.LINE_COLOR);
            Color fillColor = GetFieldValueAsColor(FieldType.FILL_COLOR);
            bool shadow = GetFieldValueAsBool(FieldType.SHADOW);
            int lineThickness = GetFieldValueAsInt(FieldType.LINE_THICKNESS);

            bool lineVisible = lineThickness > 0 && Colors.IsVisible(lineColor);
            var rect = new NativeRect(Left, Top, Width, Height).Normalize();

            if (Selected && renderMode == RenderMode.EDIT)
            {
                DrawSelectionBorder(graphics, rect);
            }

            using GraphicsPath outline = CreateOutline();
            bool fillVisible = Colors.IsVisible(fillColor);

            //draw shadow first
            if (shadow && (lineVisible || fillVisible))
            {
                using Matrix shadowMatrix = new Matrix();
                using GraphicsPath shadowPath = (GraphicsPath) outline.Clone();
                shadowMatrix.Translate(1, 1);
                DrawShadow(lineThickness, (_, _, shadowPen, _) =>
                {
                    shadowPath.Transform(shadowMatrix);
                    graphics.DrawPath(shadowPen, shadowPath);
                });
            }

            if (fillVisible)
            {
                using Brush brush = new SolidBrush(fillColor);
                graphics.FillPath(brush, outline);
            }

            if (lineVisible)
            {
                using Pen pen = new Pen(lineColor, lineThickness);
                graphics.DrawPath(pen, outline);
            }

            // Draw the text
            DrawText(graphics, rect, lineThickness, lineColor, shadow, StringFormat, Text, Font);
        }

        public override bool Contains(int x, int y)
        {
            if (base.Contains(x, y))
            {
                return true;
            }

            if (Status == EditStatus.UNDRAWN)
            {
                return false;
            }

            // A thin tail can be clicked as well
            using Pen pen = new Pen(Color.Black, Math.Max(5, GetFieldValueAsInt(FieldType.LINE_THICKNESS)));
            using GraphicsPath outline = CreateOutline();
            return outline.IsVisible(x, y) || outline.IsOutlineVisible(x, y, pen);
        }

        public override bool ClickableAt(int x, int y)
        {
            return Contains(x, y);
        }

        /// <summary>
        /// Additional to the Transform of the TextContainer the bubble tail coordinates also need to be moved
        /// </summary>
        /// <param name="matrix">Matrix</param>
        public override void Transform(Matrix matrix)
        {
            Point[] points =
            {
                TargetAdorner.Location
            };
            matrix.TransformPoints(points);
            TargetAdorner.Location = points[0];
            base.Transform(matrix);
        }
    }
}