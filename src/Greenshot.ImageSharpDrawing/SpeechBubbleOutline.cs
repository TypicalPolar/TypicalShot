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
using System.Numerics;

namespace Greenshot.ImageSharpDrawing
{
    /// <summary>
    /// The outline of the speech bubble: a box with round corners and a tail with one upright and one slanted side, as one closed line. Only numbers, so the
    /// editor (GDI+) and <see cref="SpeechBubbles"/> (ImageSharp) draw exactly the same shape.
    /// </summary>
    public static class SpeechBubbleOutline
    {
        private const float MaxCornerRadius = 16;
        private const float MinTailWidth = 8;
        private const float MaxTailWidth = 40;
        private const float MaxTipRadius = 2;
        private const float MaxJointRadius = 2;

        /// <summary>
        /// The outline as connected cubic Bezier curves, clockwise: the start point, then three points per curve (the format of
        /// GraphicsPath.AddBeziers). The last point is the first one.
        /// </summary>
        /// <param name="left">Left of the box</param>
        /// <param name="top">Top of the box</param>
        /// <param name="width">Width of the box, not negative</param>
        /// <param name="height">Height of the box, not negative</param>
        /// <param name="targetX">Where the tip of the tail ends; inside the box there is no tail</param>
        /// <param name="targetY">Where the tip of the tail ends</param>
        public static Vector2[] Create(float left, float top, float width, float height, float targetX, float targetY)
        {
            float right = left + width, bottom = top + height;
            float smallerSide = Math.Min(width, height);
            // At most a quarter of the side, the straight rest is where the tail starts
            float radius = Math.Min(MaxCornerRadius, smallerSide * 0.25f);
            var target = new Vector2(targetX, targetY);
            var center = new Vector2(left + width / 2, top + height / 2);

            // The tail starts at the side which the target is furthest away from
            float outsideX = Math.Max(left - targetX, targetX - right);
            float outsideY = Math.Max(top - targetY, targetY - bottom);
            int tailSide = -1;
            if (Math.Max(outsideX, outsideY) > 0 && smallerSide >= 1)
            {
                tailSide = outsideY >= outsideX ? (targetY < top ? 0 : 2) : (targetX > right ? 1 : 3);
            }

            // The corners, clockwise: side n goes from corner n to corner n + 1
            var corners = new[] { new Vector2(left, top), new Vector2(right, top), new Vector2(right, bottom), new Vector2(left, bottom) };
            var directions = new[] { Vector2.UnitX, Vector2.UnitY, -Vector2.UnitX, -Vector2.UnitY };

            var points = new List<Vector2> { corners[0] + directions[0] * radius };
            for (int side = 0; side < 4; side++)
            {
                var direction = directions[side];
                var end = corners[(side + 1) % 4] - direction * radius;
                if (side == tailSide)
                {
                    AddTail(points, points[points.Count - 1], end, direction, center, target, smallerSide);
                }
                AddLine(points, end);
                // From the middle of the round corner it's a quarter circle to the next side
                var nextDirection = directions[(side + 1) % 4];
                AddArc(points, end + nextDirection * radius, radius, (float)Math.Atan2(-nextDirection.Y, -nextDirection.X), (float)Math.PI / 2);
            }
            return points.ToArray();
        }

        /// <summary>
        /// The tail between the start and the end of the straight part of a side
        /// </summary>
        private static void AddTail(List<Vector2> points, Vector2 start, Vector2 end, Vector2 direction, Vector2 center, Vector2 target, float smallerSide)
        {
            float sideLength = Vector2.Distance(start, end);
            // Outwards is left of a clockwise direction
            var outwards = LeftOf(direction);
            float height = Vector2.Dot(target - start, outwards);
            // Where the target is along this side, and how far it is past the end of it: the tail has to lean that much
            float along = Vector2.Dot(target - start, direction);
            float past = Math.Max(0, Math.Max(-along, along - sideLength));
            float lean = past / (past + height);

            // A long or leaning tail starts wider, otherwise it looks thin
            float tailWidth = Math.Max(MinTailWidth, smallerSide * 0.3f + height * 0.08f) * (1 + lean * 0.5f);
            tailWidth = Math.Min(Math.Min(MaxTailWidth, tailWidth), sideLength * 0.7f);
            float half = tailWidth / 2;
            // The joints with the box are crisp, just not pointed
            float joint = Math.Min(Math.Min(MaxJointRadius, height * 0.4f), (sideLength - tailWidth) / 2);

            // The tail starts between the target and the middle of the box: the outer side goes straight to the tip, the inner one is slanted.
            // Close to the middle it turns over gradually, so the tail doesn't jump when the target is dragged across.
            float fromMiddle = along - Vector2.Dot(center - start, direction);
            float inwards = Math.Max(-1, Math.Min(1, fromMiddle / tailWidth));
            float middle = Math.Max(half + joint, Math.Min(sideLength - half - joint, along - inwards * half));
            var baseMiddle = start + direction * middle;
            var baseStart = baseMiddle - direction * half;
            var baseEnd = baseMiddle + direction * half;

            // The round tip touches the target, the sides of the tail are tangents to it
            float tipRadius = Math.Min(Math.Min(MaxTipRadius, tailWidth * 0.2f), height * 0.25f);
            var tipCenter = target - Vector2.Normalize(target - baseMiddle) * tipRadius;
            var tipStart = Tangent(baseStart, tipCenter, tipRadius, true);
            var tipEnd = Tangent(baseEnd, tipCenter, tipRadius, false);

            AddLine(points, baseStart - direction * joint);
            AddRoundedCorner(points, baseStart, baseStart + Vector2.Normalize(tipStart - baseStart) * joint);
            AddLine(points, tipStart);
            AddTipArc(points, tipCenter, tipRadius, target);
            AddTipArc(points, tipCenter, tipRadius, tipEnd);
            AddLine(points, baseEnd + Vector2.Normalize(tipEnd - baseEnd) * joint);
            AddRoundedCorner(points, baseEnd, baseEnd + direction * joint);
        }

        private static Vector2 LeftOf(Vector2 direction) => new Vector2(direction.Y, -direction.X);

        /// <summary>
        /// Where the line from a point touches a circle, on its left or right side as seen from the point
        /// </summary>
        private static Vector2 Tangent(Vector2 from, Vector2 center, float radius, bool leftSide)
        {
            float distance = Vector2.Distance(from, center);
            if (distance <= radius)
            {
                return center;
            }
            var direction = (center - from) / distance;
            float cos = radius / distance;
            float sin = (float)Math.Sqrt(1 - cos * cos);
            return center - direction * (radius * cos) + LeftOf(direction) * (leftSide ? radius * sin : -radius * sin);
        }

        private static void AddLine(List<Vector2> points, Vector2 end)
        {
            var start = points[points.Count - 1];
            if (Vector2.DistanceSquared(start, end) < 1e-6f)
            {
                return;
            }
            points.Add(Vector2.Lerp(start, end, 1 / 3f));
            points.Add(Vector2.Lerp(start, end, 2 / 3f));
            points.Add(end);
        }

        private static void AddRoundedCorner(List<Vector2> points, Vector2 corner, Vector2 end)
        {
            var start = points[points.Count - 1];
            points.Add(Vector2.Lerp(start, corner, 2 / 3f));
            points.Add(Vector2.Lerp(end, corner, 2 / 3f));
            points.Add(end);
        }

        /// <summary>
        /// Clockwise around the tip, from the last point to the end
        /// </summary>
        private static void AddTipArc(List<Vector2> points, Vector2 center, float radius, Vector2 end)
        {
            var from = points[points.Count - 1] - center;
            var to = end - center;
            double sweep = Math.Atan2(to.Y, to.X) - Math.Atan2(from.Y, from.X);
            if (sweep < 0)
            {
                sweep += 2 * Math.PI;
            }
            AddArc(points, center, radius, (float)Math.Atan2(from.Y, from.X), (float)sweep);
            // Exactly, without what the angles were rounded
            points[points.Count - 1] = end;
        }

        /// <summary>
        /// A part of a circle, less than a half, as a curve
        /// </summary>
        private static void AddArc(List<Vector2> points, Vector2 center, float radius, float startAngle, float sweep)
        {
            float handle = (float)(4d / 3d * Math.Tan(sweep / 4)) * radius;
            var from = new Vector2((float)Math.Cos(startAngle), (float)Math.Sin(startAngle));
            var to = new Vector2((float)Math.Cos(startAngle + sweep), (float)Math.Sin(startAngle + sweep));
            points.Add(center + from * radius - LeftOf(from) * handle);
            points.Add(center + to * radius + LeftOf(to) * handle);
            points.Add(center + to * radius);
        }
    }
}
