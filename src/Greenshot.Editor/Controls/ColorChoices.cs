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

using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Greenshot.Base.Core;
using Greenshot.Editor.Configuration;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// The pinned and the recently used colors of the editor, the same for the line and the fill color. Both are saved in the settings.
    /// </summary>
    public sealed class ColorChoices
    {
        /// <summary>
        /// More than this can't be pinned, the quick picker stays small
        /// </summary>
        public const int MaximumPinned = 10;

        /// <summary>
        /// How many recently used colors the pickers show
        /// </summary>
        public const int ShownRecent = 5;

        // The color dialog of the settings shows this many
        private const int KeptRecent = 12;

        /// <summary>
        /// The colors which are always offered, in rows of six. Transparent is the last one, where it is allowed
        /// </summary>
        public static readonly IReadOnlyList<Color> Standard = new[]
        {
            Color.Red, Color.Orange, Color.Yellow, Color.Green, Color.Blue, Color.Purple,
            Color.HotPink, Color.Brown, Color.Black, Color.Gray, Color.White
        };

        private readonly IEditorConfiguration _configuration;

        public ColorChoices(IEditorConfiguration configuration = null)
        {
            _configuration = configuration ?? IniConfigHelper.EnsureSection<IEditorConfiguration>(() => new EditorConfigurationImpl());
        }

        public IReadOnlyList<Color> Pinned => _configuration.PinnedColors;

        /// <summary>
        /// The last used colors, without the ones which are shown anyway: the pinned and the standard colors and transparent
        /// </summary>
        public IReadOnlyList<Color> Recent => _configuration.RecentColors
            .Where(color => color.A > 0 && !IsPinned(color) && !IsStandard(color)).Take(ShownRecent).ToList();

        public bool CanPin => Pinned.Count < MaximumPinned;

        public bool IsPinned(Color color) => Contains(Pinned, color);

        private static bool IsStandard(Color color) => Contains(Standard, color);

        /// <summary>
        /// A color was used: it becomes the first of the recent ones. A color which is shown already stays in its place.
        /// </summary>
        public void Use(Color color)
        {
            if (color.A == 0 || IsPinned(color) || IsStandard(color) || Contains(Recent, color))
            {
                return;
            }

            var recent = Without(_configuration.RecentColors, color);
            recent.Insert(0, color);
            _configuration.RecentColors = recent.Take(KeptRecent).ToList();
        }

        public void Pin(Color color)
        {
            if (color.A == 0 || IsPinned(color) || !CanPin)
            {
                return;
            }

            _configuration.PinnedColors = Pinned.Concat(new[] { color }).ToList();
        }

        /// <summary>
        /// The color isn't pinned any more, it is the first of the recent ones then (a standard color is still among those)
        /// </summary>
        public void Unpin(Color color)
        {
            _configuration.PinnedColors = Without(Pinned, color);
            _configuration.RecentColors = Without(_configuration.RecentColors, color);
            Use(color);
        }

        /// <summary>
        /// Remove the color from the pinned and the recent colors
        /// </summary>
        public void Remove(Color color)
        {
            _configuration.PinnedColors = Without(Pinned, color);
            _configuration.RecentColors = Without(_configuration.RecentColors, color);
        }

        // Color.Red and Color.FromArgb(255, 0, 0) are the same color here, for == they aren't
        private static bool Contains(IEnumerable<Color> colors, Color color) => colors.Any(other => other.ToArgb() == color.ToArgb());

        private static List<Color> Without(IEnumerable<Color> colors, Color color) => colors.Where(other => other.ToArgb() != color.ToArgb()).ToList();
    }
}
