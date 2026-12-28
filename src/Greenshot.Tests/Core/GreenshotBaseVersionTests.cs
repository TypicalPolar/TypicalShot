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

using System;
using System.Drawing;
using System.IO;
using System.Text;
using Greenshot.Base.Core;
using Greenshot.Base.Recipes;
using Greenshot.Plugin.Box;
using Greenshot.Recipes.Catalog;
using Xunit;

namespace Greenshot.Tests.Core
{
    /// <summary>
    /// TypicalShot has its own version, a lower one than Greenshot: what is about Greenshot must not be compared with it
    /// </summary>
    public class GreenshotBaseVersionTests
    {
        [Fact]
        public void TypicalShotHasItsOwnVersion_TheReportNamesBoth()
        {
            Assert.StartsWith("0.", EnvironmentInfo.GetGreenshotVersion(true));
            Assert.Equal(new Version(1, 4), new Version(EnvironmentInfo.GreenshotBaseVersion.Major, EnvironmentInfo.GreenshotBaseVersion.Minor));
            string report = EnvironmentInfo.EnvironmentToString(true);
            Assert.Contains(EnvironmentInfo.GetGreenshotVersion(), report);
            Assert.Contains("based on Greenshot " + EnvironmentInfo.GreenshotBaseVersion, report);
        }

        [Fact]
        public void GreenshotFile_HasTheMarkerOfGreenshot()
        {
            using var image = new Bitmap(2, 2);
            using var elements = new MemoryStream();
            using var file = new MemoryStream();
            ImageIO.WriteGreenshotFormat(file, image, elements, 0);
            string text = Encoding.ASCII.GetString(file.ToArray());
            Assert.EndsWith("Greenshot01.04", text);
        }

        [Fact]
        public void Recipes_AreComparedWithTheGreenshotVersion()
        {
            Assert.Equal(EnvironmentInfo.GreenshotBaseVersion, RecipeCatalogInstaller.GreenshotVersionProvider());
            Assert.Equal(EnvironmentInfo.GreenshotBaseVersion, RecipeValidator.GetExtensionVersion(typeof(BoxPlugin).Assembly));
            // A plugin of somebody else keeps its own version
            Assert.Equal(typeof(FactAttribute).Assembly.GetName().Version, RecipeValidator.GetExtensionVersion(typeof(FactAttribute).Assembly));
        }
    }
}
