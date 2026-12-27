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
using Dapplo.Ini.Internationalization.Attributes;

namespace Greenshot.Plugin.T3Code
{
    /// <summary>
    /// The texts of the [T3Code] section of greenshot.t3code.{ietf}.ini, the English text is shown per property.
    /// </summary>
    [IniLanguageSection("T3Code", ModuleName = "t3code")]
    public interface IT3CodeLanguage : INotifyPropertyChanged
    {
        /// <summary>
        /// Discard
        /// </summary>
        string Discard { get; }

        /// <summary>
        /// It is added to the message box of the thread. Nothing is sent to the agent until you send the message in T3 Code.
        /// </summary>
        string DraftHint { get; }

        /// <summary>
        /// {0} would read this more accurately, but it isn't downloaded. TypicalShot offers the download again after a restart.
        /// </summary>
        string EngineNotReady { get; }

        /// <summary>
        /// {0} would read this more accurately. Switch on the plugin {0} on the Plugins tab of the settings.
        /// </summary>
        string EngineSwitchedOff { get; }

        /// <summary>
        /// T3 Code did not answer as expected, maybe after an update of T3 Code: {0}
        /// </summary>
        string Failed { get; }

        /// <summary>
        /// Send to T3 Code as image
        /// </summary>
        string ImageMenuItem { get; }

        /// <summary>
        /// Send the image to T3 Code
        /// </summary>
        string ImageTitle { get; }

        /// <summary>
        /// Reading the threads of T3 Code...
        /// </summary>
        string Loading { get; }

        /// <summary>
        /// New thread
        /// </summary>
        string NewThread { get; }

        /// <summary>
        /// No text was found in the capture.
        /// </summary>
        string NoText { get; }

        /// <summary>
        /// No threads found
        /// </summary>
        string NoThreads { get; }

        /// <summary>
        /// T3 Code is not running. Start it and try again.
        /// </summary>
        string NotRunning { get; }

        /// <summary>
        /// The capture is on the clipboard: click the message box in T3 Code and press Ctrl+V.
        /// </summary>
        string PasteYourself { get; }

        /// <summary>
        /// Recognized text, you can correct it before you send it:
        /// </summary>
        string RecognizedText { get; }

        /// <summary>
        /// Running
        /// </summary>
        string Running { get; }

        /// <summary>
        /// Search threads and projects
        /// </summary>
        string Search { get; }

        /// <summary>
        /// Send
        /// </summary>
        string Send { get; }

        /// <summary>
        /// Show settled threads
        /// </summary>
        string ShowSettled { get; }

        /// <summary>
        /// Send to T3 Code as text (OCR)
        /// </summary>
        string TextMenuItem { get; }

        /// <summary>
        /// Send the text to T3 Code
        /// </summary>
        string TextTitle { get; }

        /// <summary>
        /// Waiting for you
        /// </summary>
        string Waiting { get; }
    }
}
