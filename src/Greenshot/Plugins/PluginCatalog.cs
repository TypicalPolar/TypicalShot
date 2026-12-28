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
using Greenshot.Base.Languages;

namespace Greenshot.Plugins
{
    /// <summary>
    /// What the plugins page shows for the plugins which come with TypicalShot: a readable name, what the plugin does and its icon.
    /// It is here and not in the plugins, because a plugin which is switched off isn't loaded but still has its card.
    /// </summary>
    internal static class PluginCatalog
    {
        private const string UnknownPluginSymbol = "Extension";

        // By the name of the file: Box for Greenshot.Plugin.Box.dll
        private static readonly Dictionary<string, Entry> Entries = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Atlassian"] = new("Ticket", () => "Atlassian", () => Texts.Settings.PluginDescriptionAtlassian),
            ["Box"] = new("Package", () => "Box", () => Texts.Settings.PluginDescriptionBox),
            ["Collage"] = new("LayoutCollage", () => "Collage", () => Texts.Settings.PluginDescriptionCollage),
            ["CustomUploader"] = new("CloudUpload", () => Texts.Settings.PluginNameCustomuploader, () => Texts.Settings.PluginDescriptionCustomuploader),
            ["Dropbox"] = new("Dropbox", () => "Dropbox", () => Texts.Settings.PluginDescriptionDropbox),
            ["ExternalCommand"] = new("Terminal", () => Texts.Settings.PluginNameExternalcommand, () => Texts.Settings.PluginDescriptionExternalcommand),
            ["GreenBoard"] = new("Chalkboard", () => "GreenBoard", () => Texts.Settings.PluginDescriptionGreenboard),
            ["Office"] = new("Office", () => "Office", () => Texts.Settings.PluginDescriptionOffice),
            ["Pdf"] = new("FileTypePdf", () => "PDF", () => Texts.Settings.PluginDescriptionPdf),
            ["Print"] = new("Print", () => Texts.Settings.PluginNamePrint, () => Texts.Settings.PluginDescriptionPrint),
            ["RapidOcr"] = new("TextScan", () => "RapidOCR", () => Texts.Settings.PluginDescriptionRapidocr),
            ["RecipeEditor"] = new("ChefHat", () => Texts.Settings.PluginNameRecipeeditor, () => Texts.Settings.PluginDescriptionRecipeeditor),
            ["Stamps"] = new("RubberStamp", () => Texts.Settings.PluginNameStamps, () => Texts.Settings.PluginDescriptionStamps),
            ["T3Code"] = new("MessageCode", () => "T3 Code", () => Texts.Settings.PluginDescriptionT3code),
            ["Zxing"] = new("QrCode", () => "Zxing", () => Texts.Settings.PluginDescriptionZxing)
        };

        /// <summary>
        /// The names of the plugins with an entry
        /// </summary>
        internal static IEnumerable<string> PluginNames => Entries.Keys;

        /// <summary>
        /// The name to show, the one the plugin (or its file) has when it isn't one of TypicalShot
        /// </summary>
        internal static string GetDisplayName(string pluginName, string ownName) =>
            pluginName != null && Entries.TryGetValue(pluginName, out var entry) ? entry.Name() : ownName;

        /// <summary>
        /// What the plugin does, null when it isn't one of TypicalShot
        /// </summary>
        internal static string GetDescription(string pluginName) =>
            pluginName != null && Entries.TryGetValue(pluginName, out var entry) ? entry.Description() : null;

        /// <summary>
        /// The icon, a name of <see cref="Base.Wpf.UiIcons"/>
        /// </summary>
        internal static string GetSymbol(string pluginName) =>
            pluginName != null && Entries.TryGetValue(pluginName, out var entry) ? entry.Symbol : UnknownPluginSymbol;

        private sealed class Entry
        {
            internal Entry(string symbol, Func<string> name, Func<string> description)
            {
                Symbol = symbol;
                Name = name;
                Description = description;
            }

            internal string Symbol { get; }

            internal Func<string> Name { get; }

            internal Func<string> Description { get; }
        }
    }
}
