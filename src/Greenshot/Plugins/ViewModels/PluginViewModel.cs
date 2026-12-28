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


using System.ComponentModel;
using System.Windows;
using Greenshot.Base.Core;
using Greenshot.Base.Interfaces.Plugin;
using Greenshot.Base.Languages;

namespace Greenshot.Plugins.ViewModels
{
    public class PluginViewModel : INotifyPropertyChanged
    {
        private bool _isAllowed = true;
        private string _signature;
        private bool _isSignedLikeGreenshot;

        /// <summary>
        /// The loaded plugin, null when it isn't loaded
        /// </summary>
        public IGreenshotPlugin Plugin { get; set; }

        /// <summary>
        /// The name in ExcludePluginNames and AllowedPluginNames: Box for Greenshot.Plugin.Box.dll
        /// </summary>
        public string PluginName { get; set; }

        public string Name { get; set; }

        /// <summary>
        /// The name on the plugin's card
        /// </summary>
        public string DisplayName => PluginCatalog.GetDisplayName(PluginName, Name);

        /// <summary>
        /// What the plugin does, null when it isn't known
        /// </summary>
        public string Description => PluginCatalog.GetDescription(PluginName);

        /// <summary>
        /// The icon on the card, a name of <see cref="Base.Wpf.UiIcons"/>
        /// </summary>
        public string Symbol => PluginCatalog.GetSymbol(PluginName);

        /// <summary>
        /// The version, or why the plugin isn't loaded
        /// </summary>
        public string Version { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public bool IsConfigurable => Plugin is IConfigurablePlugin;

        /// <summary>
        /// The card has a link to the options: the plugin has some and is switched on
        /// </summary>
        public bool CanShowOptions => IsConfigurable && IsAllowed;

        /// <summary>
        /// The link as a screen reader says it: the word alone is the same on every card
        /// </summary>
        public string OptionsText => string.Format(Texts.Settings.PluginsOptionsOf, DisplayName);

        /// <summary>
        /// The plugin is loaded at the next start, unchecked it is in ExcludePluginNames
        /// </summary>
        public bool IsAllowed
        {
            get => _isAllowed;
            set
            {
                if (_isAllowed != value)
                {
                    _isAllowed = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsAllowed)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanShowOptions)));
                }
            }
        }

        /// <summary>
        /// False when the administrator blocked the plugin, or doesn't let the user switch plugins off
        /// </summary>
        public bool CanChangeAllowed { get; set; } = true;

        /// <summary>
        /// Who signed the plugin's file, empty until it is checked and for a plugin which isn't loaded
        /// </summary>
        public string Signature
        {
            get => _signature;
            set
            {
                _signature = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Signature)));
            }
        }

        /// <summary>
        /// The plugin's file has a valid signature with the same certificate as TypicalShot.exe
        /// </summary>
        public bool IsSignedLikeGreenshot
        {
            get => _isSignedLikeGreenshot;
            set
            {
                _isSignedLikeGreenshot = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSignedLikeGreenshot)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// The drafts of the settings window, the page of the plugin binds to them
        /// </summary>
        public SettingsDrafts Drafts { get; set; }

        private UIElement _configControl;
        private bool _controlCreated;

        public UIElement GetConfigurationControl()
        {
            if (!_controlCreated)
            {
                _controlCreated = true;
                _configControl = Plugin == null ? null : PluginHelper.Instance.CreateSettingsView(Plugin, Drafts) as UIElement;
            }
            return _configControl;
        }

        /// <summary>
        /// The text a screen reader reads for the row of the plugin list
        /// </summary>
        public override string ToString() => Name ?? base.ToString();
    }
}
