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

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Greenshot.Base.Controls;
using Greenshot.Base.Core;

namespace Greenshot.Editor.Controls
{
    /// <summary>
    /// The icons of the editor: symbols of <see cref="Greenshot.Base.Wpf.UiIcons"/> in the colors of the <see cref="EditorTheme"/>.
    /// The tools have a subtle gradient, a selected tool or an option which is switched on is green.
    /// </summary>
    public static class EditorIcons
    {
        private sealed class ItemState
        {
            public bool IsTool;
        }

        // Weak like the bindings of the IconBinder, menu items come and go
        private static readonly ConditionalWeakTable<ToolStripItem, ItemState> States = new();

        /// <summary>
        /// The icons TypicalShot has for its own destinations
        /// </summary>
        private static readonly Dictionary<string, string> SymbolsOfKeys = new()
        {
            [DestinationIcons.Resource("Clipboard.Image")] = "ClipboardCopy",
            [DestinationIcons.Resource("Save.Image")] = "Save",
            [DestinationIcons.Resource("Printer.Image")] = "Print",
            [DestinationIcons.Resource("Email.Image")] = "Mail",
            [DestinationIcons.Resource("Close.Image")] = "Close"
        };

        /// <summary>
        /// The symbol for the icon key of a destination, null when it has a picture of its own (e.g. of a program)
        /// </summary>
        public static string SymbolOfKey(string iconKey) => iconKey != null && SymbolsOfKeys.TryGetValue(iconKey, out string symbol) ? symbol : null;

        /// <summary>
        /// Show the symbol on a menu item or a button
        /// </summary>
        /// <param name="item">ToolStripItem</param>
        /// <param name="symbol">A name of UiIcons</param>
        public static void Bind(ToolStripItem item, string symbol) => Bind(item, symbol, false);

        /// <summary>
        /// Show the symbol on a button of the tools, with the gradient
        /// </summary>
        /// <param name="item">ToolStripItem</param>
        /// <param name="symbol">A name of UiIcons</param>
        public static void BindTool(ToolStripItem item, string symbol) => Bind(item, symbol, true);

        /// <summary>
        /// The colors changed: draw the symbols of the tool strip and its drop downs again
        /// </summary>
        /// <param name="toolStrip">ToolStrip</param>
        public static void Recolor(ToolStrip toolStrip)
        {
            if (toolStrip == null)
            {
                return;
            }

            foreach (ToolStripItem item in toolStrip.Items)
            {
                Recolor(item);
                if (item is ToolStripDropDownItem { HasDropDownItems: true } dropDownItem)
                {
                    Recolor(dropDownItem.DropDown);
                }
            }
        }

        private static void Bind(ToolStripItem item, string symbol, bool isTool)
        {
            if (!States.TryGetValue(item, out var state))
            {
                state = new ItemState();
                States.Add(item, state);
                if (item is ToolStripButton button)
                {
                    button.CheckedChanged += (sender, _) => Recolor((ToolStripItem)sender);
                }
            }

            state.IsTool = isTool;
            Assign(item, symbol, isTool);
        }

        private static void Recolor(ToolStripItem item)
        {
            // A drop down button can show the symbol of its selected item, it isn't bound here then
            if (IconBinder.GetSource(item)?.Symbol is { } symbol)
            {
                Assign(item, symbol, States.TryGetValue(item, out var state) && state.IsTool);
            }
        }

        private static void Assign(ToolStripItem item, string symbol, bool isTool)
        {
            var theme = EditorTheme.Current;
            var source = item is ToolStripButton { Checked: true }
                ? IconSource.FromSymbol(symbol, theme.CheckedIconTop, theme.CheckedIconBottom)
                : isTool
                    ? IconSource.FromSymbol(symbol, theme.ToolIconTop, theme.ToolIconBottom)
                    : IconSource.FromSymbol(symbol, theme.Icon, theme.Icon);
            IconBinder.Bind(item, source);
        }
    }
}
