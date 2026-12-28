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
using System.Linq;
using Greenshot.Base.Core;
using log4net;

namespace Greenshot.Plugins
{
    /// <summary>
    /// The setup installs every plugin and writes the ones which weren't chosen to Plugins\setup-choice.ini. Those start switched off
    /// (ExcludePluginNames), so the user can switch them on in the settings without running the setup again.
    /// </summary>
    internal static class PluginSetupChoice
    {
        internal const string FileName = "setup-choice.ini";
        private const string SwitchedOffSection = "[SwitchedOff]";
        private static readonly ILog Log = LogManager.GetLogger(typeof(PluginSetupChoice));

        /// <summary>
        /// Apply what changed in the setup since the last start. No file (portable, a build of the solution): nothing changes.
        /// </summary>
        /// <param name="configuration">ICoreConfiguration</param>
        /// <param name="pluginFiles">the plugin files, each in a folder of its own in the Plugins folder</param>
        public static void ApplyFromFile(ICoreConfiguration configuration, IEnumerable<string> pluginFiles)
        {
            var choiceFile = pluginFiles
                .Select(file => Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(file)) ?? string.Empty, FileName))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault(File.Exists);
            if (choiceFile == null)
            {
                return;
            }

            try
            {
                Apply(configuration, ReadSwitchedOff(File.ReadAllLines(choiceFile)));
            }
            catch (Exception ex)
            {
                Log.Warn("Couldn't apply the plugins chosen in the setup from " + choiceFile, ex);
            }
        }

        /// <summary>
        /// Only the difference to the last time is applied: a plugin the user switched on stays on after an update with the same
        /// choice, and running the setup again to choose a plugin switches it on.
        /// </summary>
        internal static void Apply(ICoreConfiguration configuration, IReadOnlyList<string> switchedOff)
        {
            // An administrator decides, the user's list isn't used
            if (ConfigurationRestrictions.ArePluginExclusionsFixed(configuration))
            {
                return;
            }

            var previous = ConfigurationRestrictions.Names(configuration.SetupExcludedPluginNames).ToList();
            var newlyOff = switchedOff.Except(previous, StringComparer.OrdinalIgnoreCase).ToList();
            var newlyOn = previous.Except(switchedOff, StringComparer.OrdinalIgnoreCase).ToList();
            if (newlyOff.Count == 0 && newlyOn.Count == 0)
            {
                return;
            }

            configuration.ExcludePluginNames = ConfigurationRestrictions.ReplaceListed(configuration.ExcludePluginNames, newlyOff.Concat(newlyOn), newlyOff);
            configuration.SetupExcludedPluginNames = switchedOff.ToList();
            Log.InfoFormat("The setup switched off: {0}; switched on: {1}", string.Join(", ", newlyOff), string.Join(", ", newlyOn));
        }

        /// <summary>
        /// The keys of the section SwitchedOff
        /// </summary>
        internal static IReadOnlyList<string> ReadSwitchedOff(IEnumerable<string> lines)
        {
            var names = new List<string>();
            bool inSection = false;
            foreach (var line in lines.Select(line => line.Trim()))
            {
                if (line.StartsWith("[", StringComparison.Ordinal))
                {
                    inSection = string.Equals(line, SwitchedOffSection, StringComparison.OrdinalIgnoreCase);
                    continue;
                }

                int separator = line.IndexOf('=');
                if (inSection && separator > 0)
                {
                    names.Add(line.Substring(0, separator).Trim());
                }
            }
            return names;
        }
    }
}
