/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom, Francis Noel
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

using System.ComponentModel;
using Dapplo.Ini.Attributes;
using Dapplo.Ini.Interfaces;
using Dapplo.Ini.WindowsPolicies;
using Greenshot.Base.Core;

namespace Greenshot.Plugin.T3Code;

[IniSection("T3Code")]
[Description("TypicalShot T3 Code Plugin configuration")]
public interface IT3CodeConfiguration : IIniSection
{
    [Description("The thread (or the project, for a new thread) the last capture was added to, it is selected the next time")]
    string LastTarget { get; set; }

    [Description("The thread the last image was added to. 'Send to T3 Code as image, last thread' uses it without asking")]
    string LastImageThread { get; set; }

    [Description("Also list the settled threads")]
    [DefaultValue(false)]
    bool ShowSettled { get; set; }

    [Description("What reads the text for a message: the id of an OCR engine (RapidOcr or Windows). Empty: the one chosen for text recognition in the settings.")]
    [DefaultValue("RapidOcr")]
    string OcrEngine { get; set; }

    /// <summary>JSON, encrypted: use Decrypt() and Encrypt()</summary>
    [Description("The other computers whose threads are listed, with the keys to read them (stored encrypted)")]
    [NotAdministrable]
    [NotChangeableByLink]
    string Computers { get; set; }
}
