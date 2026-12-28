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

using System.Linq;
using Greenshot.Base.Wpf;
using Greenshot.Plugins;
using Xunit;

namespace Greenshot.Tests.Forms
{
    public class UiIconsTests
    {
        [Fact]
        public void EveryIcon_CanBeRead()
        {
            Assert.NotEmpty(UiIcons.Names);
            Assert.All(UiIcons.Names, name =>
            {
                var bounds = UiIcons.Get(name).Geometry.Bounds;
                Assert.True(bounds.Left >= 0 && bounds.Top >= 0 && bounds.Right <= UiIcons.GridSize && bounds.Bottom <= UiIcons.GridSize, $"{name} is larger than the grid");
                Assert.True(bounds.Width > UiIcons.GridSize / 4 || bounds.Height > UiIcons.GridSize / 4, $"{name} is too small");
            });
        }

        [Fact]
        public void EveryPlugin_HasItsIconAndTexts()
        {
            TestEnvironment.EnsureInitialized();
            Assert.All(PluginCatalog.PluginNames, name =>
            {
                Assert.Contains(PluginCatalog.GetSymbol(name), UiIcons.Names);
                Assert.False(string.IsNullOrEmpty(PluginCatalog.GetDisplayName(name, null)));
                Assert.False(string.IsNullOrEmpty(PluginCatalog.GetDescription(name)));
            });
            Assert.Equal(PluginCatalog.PluginNames.Count(), PluginCatalog.PluginNames.Select(PluginCatalog.GetSymbol).Distinct().Count());
        }

        [Fact]
        public void UnknownPlugin_KeepsItsOwnName()
        {
            Assert.Equal("My plugin", PluginCatalog.GetDisplayName("Mine", "My plugin"));
            Assert.Null(PluginCatalog.GetDescription("Mine"));
            Assert.Contains(PluginCatalog.GetSymbol("Mine"), UiIcons.Names);
        }
    }
}
