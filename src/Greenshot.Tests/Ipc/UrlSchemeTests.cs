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

using Greenshot.Ipc;
using Xunit;

namespace Greenshot.Tests.Ipc
{
    public class UrlSchemeTests
    {
        [Theory]
        [InlineData("typicalshot://settings?tab=general", "settings?tab=general")]
        [InlineData("typicalshot:config?Core.Language=de-DE", "config?Core.Language=de-DE")]
        [InlineData("greenshot://about", "about")]
        [InlineData("GREENSHOT:about", "about")]
        public void OwnAndGreenshotUrls_AreRecognized(string url, string rest)
        {
            Assert.True(UrlScheme.IsMatch(url));
            Assert.Equal(rest, UrlScheme.Strip(url));
        }

        [Theory]
        [InlineData("https://example.com/")]
        [InlineData("typicalshot.png")]
        [InlineData("")]
        public void OtherText_IsLeftAlone(string text)
        {
            Assert.False(UrlScheme.IsMatch(text));
            Assert.Equal(text, UrlScheme.Strip(text));
        }
    }
}
