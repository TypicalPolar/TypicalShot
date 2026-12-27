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
using System.IO;
using Greenshot.Base.Core;
using Greenshot.Plugins;
using Greenshot.Plugins.ViewModels;
using Greenshot.Settings.ViewModels;
using Xunit;

namespace Greenshot.Tests.Plugins
{
    /// <summary>
    /// The plugins which weren't chosen in the setup are installed, but switched off until the user switches them on
    /// </summary>
    public class PluginSetupChoiceTests
    {
        public PluginSetupChoiceTests()
        {
            TestEnvironment.EnsureInitialized();
        }

        private static CoreConfigurationImpl NewConfiguration(params string[] excluded)
        {
            var config = new CoreConfigurationImpl();
            config.ResetToDefaults();
            config.ExcludePluginNames = new List<string>(excluded);
            config.SetupExcludedPluginNames = new List<string>();
            return config;
        }

        [Fact]
        public void ReadSwitchedOff_ReadsOnlyItsSection()
        {
            var names = PluginSetupChoice.ReadSwitchedOff(new[] { "[Setup]", "Version=1.4.1", "", "[SwitchedOff]", "Box=1", "Dropbox=1", "[Other]", "Pdf=1" });

            Assert.Equal(new[] { "Box", "Dropbox" }, names);
        }

        [Fact]
        public void Apply_FirstStart_SwitchesOffWhatWasNotChosen_KeepsTheUsersOwn()
        {
            var config = NewConfiguration("Pdf");

            PluginSetupChoice.Apply(config, new[] { "Box", "Dropbox" });

            Assert.Equal(new[] { "Pdf", "Box", "Dropbox" }, config.ExcludePluginNames);
        }

        [Fact]
        public void Apply_SameChoiceAfterAnUpdate_KeepsWhatTheUserSwitchedOn()
        {
            var config = NewConfiguration();
            PluginSetupChoice.Apply(config, new[] { "Box", "Dropbox" });
            config.ExcludePluginNames = new List<string> { "Dropbox" };

            PluginSetupChoice.Apply(config, new[] { "Box", "Dropbox" });

            Assert.Equal(new[] { "Dropbox" }, config.ExcludePluginNames);
        }

        [Fact]
        public void Apply_ChosenWhenTheSetupRunsAgain_SwitchesOnOnlyThat()
        {
            var config = NewConfiguration("Pdf");
            PluginSetupChoice.Apply(config, new[] { "Box", "Dropbox" });

            PluginSetupChoice.Apply(config, new[] { "Dropbox" });

            Assert.Equal(new[] { "Pdf", "Dropbox" }, config.ExcludePluginNames);
        }

        [Fact]
        public void Apply_FindsTheFileInThePluginsFolder_WithoutItNothingChanges()
        {
            var plugins = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "GreenshotTests-" + Guid.NewGuid().ToString("N"))).FullName;
            try
            {
                var pluginFiles = new[] { Path.Combine(plugins, "Greenshot.Plugin.Box", "Greenshot.Plugin.Box.dll") };
                var config = NewConfiguration();

                PluginSetupChoice.ApplyFromFile(config, pluginFiles);
                Assert.Empty(config.ExcludePluginNames);

                File.WriteAllText(Path.Combine(plugins, PluginSetupChoice.FileName), "[Setup]\r\nVersion=1.4.1\r\n[SwitchedOff]\r\nBox=1\r\n");
                PluginSetupChoice.ApplyFromFile(config, pluginFiles);
                Assert.Equal(new[] { "Box" }, config.ExcludePluginNames);
            }
            finally
            {
                Directory.Delete(plugins, true);
            }
        }

        [Theory]
        [InlineData(true, true, true)]
        [InlineData(false, true, false)]
        [InlineData(true, false, false)]
        public void IsRestartNeeded_PluginWhichIsNotLoaded(bool isAllowed, bool switchedOffAtStart, bool expected)
        {
            var item = new PluginViewModel { PluginName = "Box", IsAllowed = isAllowed };

            Assert.Equal(expected, SettingsViewModel.IsRestartNeeded(item, switchedOffAtStart ? new[] { "box" } : new string[0]));
        }
    }
}
