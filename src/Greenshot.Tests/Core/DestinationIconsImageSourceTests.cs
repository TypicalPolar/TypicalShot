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
using System.Threading.Tasks;
using Dapplo.Windows.Shell32.Enums;
using Greenshot.Base.Core;
using Xunit;

namespace Greenshot.Tests.Core
{
    /// <summary>
    /// The built in icons are converted to a WPF image source once, the picker gets the same frozen source every time it opens
    /// </summary>
    public class DestinationIconsImageSourceTests
    {
        [Theory]
        [InlineData("symbol:Save", "Save")]
        [InlineData("resource:Printer.Image", "PrintFilled")]
        [InlineData("resource:Other.Image", null)]
        [InlineData("exe:0:C:\\cmd.exe", null)]
        [InlineData(null, null)]
        public void SymbolOf_IsTheIconOfTypicalShot(string key, string symbol) => Assert.Equal(symbol, DestinationIcons.SymbolOf(key));

        [Fact]
        public async Task Symbol_IsAPictureWhereItCantFollowTheTheme()
        {
            TestEnvironment.EnsureInitialized();
            using var picture = await DestinationIcons.GetIconAsync(DestinationIcons.Symbol("TextScan2"), 32);
            Assert.Equal(32, picture.Width);
            Assert.Null(await DestinationIcons.GetIconAsync(DestinationIcons.Symbol("NoSuchIcon"), 32));
        }

        /// <summary>
        /// A wrong name would leave the place empty, without an error
        /// </summary>
        [Fact]
        public void Destinations_UseIconsWhichExist()
        {
            TestEnvironment.EnsureInitialized();
            var source = new System.IO.DirectoryInfo(System.AppDomain.CurrentDomain.BaseDirectory);
            while (source != null && !System.IO.File.Exists(System.IO.Path.Combine(source.FullName, "Greenshot.sln")))
            {
                source = source.Parent;
            }

            Assert.NotNull(source);
            var names = source.EnumerateFiles("*.cs", System.IO.SearchOption.AllDirectories)
                .Where(file => file.Name.EndsWith("Destination.cs"))
                .SelectMany(file => System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText(file.FullName), "DestinationIcons\\.Symbol\\(([^)]*)\\)").Cast<System.Text.RegularExpressions.Match>())
                .SelectMany(match => System.Text.RegularExpressions.Regex.Matches(match.Groups[1].Value, "\"(\\w+)\"").Cast<System.Text.RegularExpressions.Match>())
                .Select(match => match.Groups[1].Value).ToList();
            Assert.True(names.Count >= 20);
            Assert.All(names, name => Assert.Contains(name, Greenshot.Base.Wpf.UiIcons.Names));
        }

        public DestinationIconsImageSourceTests()
        {
            TestEnvironment.EnsureInitialized();
        }

        [Fact]
        public async Task ResourceIcon_IsTheSameSourceEachTime()
        {
            string key = DestinationIcons.Resource("Close.Image");

            var first = await DestinationIcons.GetImageSourceAsync(key);
            var second = await DestinationIcons.GetImageSourceAsync(key);

            Assert.NotNull(first);
            Assert.True(first.IsFrozen);
            Assert.Same(first, second);
        }

        [Fact]
        public async Task StockIcon_IsTheSameSourceEachTime()
        {
            string key = DestinationIcons.Stock(StockIconId.Find);

            var first = await DestinationIcons.GetImageSourceAsync(key);
            var second = await DestinationIcons.GetImageSourceAsync(key);

            Assert.NotNull(first);
            Assert.Same(first, second);
        }

        [Fact]
        public async Task UnknownKey_IsNull()
        {
            Assert.Null(await DestinationIcons.GetImageSourceAsync("nobody-provides-this:icon"));
            Assert.Null(await DestinationIcons.GetImageSourceAsync(null));
        }
    }
}
