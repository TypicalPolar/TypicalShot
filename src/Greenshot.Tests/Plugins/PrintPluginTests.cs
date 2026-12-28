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
using System.IO;
using System.Linq;
using System.Text;
using Greenshot.Base.Core;
using Greenshot.Base.Interfaces;
using Greenshot.Plugin.Print;
using Greenshot.Settings.ViewModels;
using Xunit;

namespace Greenshot.Tests.Plugins
{
    /// <summary>
    /// Printing can be switched off completely: only the plugin talks to Windows about printers
    /// </summary>
    public class PrintPluginTests
    {
        public PrintPluginTests() => TestEnvironment.EnsureInitialized();

        [Fact]
        public void OnlyThePlugin_UsesTheClassesForPrinting()
        {
            // The names of all used types are in the file of an assembly
            static bool UsesPrinting(System.Type type) => Encoding.UTF8.GetString(File.ReadAllBytes(type.Assembly.Location)) is var content
                && (content.Contains("System.Drawing.Printing") || content.Contains("PrintDialog") || content.Contains("System.Printing"));

            Assert.True(UsesPrinting(typeof(PrintPlugin)));
            Assert.False(UsesPrinting(typeof(SettingsViewModel)));
            Assert.False(UsesPrinting(typeof(DestinationHelper)));
            Assert.False(UsesPrinting(typeof(Greenshot.Editor.Forms.ImageEditorForm)));
        }

        [Fact]
        public void ThePrinters_AreOnlyListedWhenTheirMenuOpens()
        {
            var destination = new PrinterDestination();
            // The name in the settings and recipes stays
            Assert.Equal("Printer", destination.Designation);
            Assert.True(destination.Descriptor.HasDynamicDestinations);
            Assert.True(destination.Descriptor.LoadDynamicsWhenOpened);
            var printer = Assert.IsType<PrinterDestination>(((IPrinterDestinationFactory)new PrintPlugin()).Create("Office", new PrintOptions(), false));
            Assert.Contains("Office", printer.Descriptor.DisplayName);
        }

        [Fact]
        public void TheOrder_IsSaved_AndKeepsWhatIsntListed()
        {
            var viewModel = new SettingsViewModel();
            viewModel.CoreConfiguration.DestinationOrder = new List<string>();
            viewModel.SaveDestinationOrder();
            // Not changed: a new destination gets the place TypicalShot has for it
            Assert.Empty(viewModel.CoreConfiguration.DestinationOrder);

            viewModel.Destinations.Clear();
            foreach (string name in new[] { "A", "B", "C" })
            {
                viewModel.Destinations.Add(new DestinationViewModel { Designation = name });
            }

            viewModel.CoreConfiguration.DestinationOrder = new List<string> { "A", "SwitchedOffPlugin", "B", "C" };
            Assert.False(viewModel.MoveDestination(viewModel.Destinations[0], -1));
            Assert.True(viewModel.MoveDestination(viewModel.Destinations[2], 0));
            viewModel.SaveDestinationOrder();
            Assert.Equal(new[] { "C", "A", "SwitchedOffPlugin", "B" }, viewModel.CoreConfiguration.DestinationOrder.ToArray());
        }
    }
}
