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

namespace Greenshot.Base.Interfaces
{
    /// <summary>
    /// Creates printer destinations with their own options, for a recipe. The Print plugin registers it, without the plugin there is none.
    /// </summary>
    public interface IPrinterDestinationFactory
    {
        /// <param name="printerName">null for the default printer, or the one chosen in the print dialog</param>
        /// <param name="options">What differs from the settings</param>
        /// <param name="showPrinterDialog">Show the print dialog of Windows</param>
        IDestination Create(string printerName, PrintOptions options, bool showPrinterDialog);
    }
}
