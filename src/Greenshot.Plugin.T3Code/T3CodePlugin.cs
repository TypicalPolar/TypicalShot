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
using System.Threading;
using System.Threading.Tasks;
using Greenshot.Base.Core;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Interfaces.Plugin;
using Greenshot.Base.Languages;
using Greenshot.Plugin.T3Code.Api;
using Greenshot.Plugin.T3Code.ViewModels;
using Greenshot.Plugin.T3Code.Views;

namespace Greenshot.Plugin.T3Code;

/// <summary>
/// Adds a capture, as image or as recognized text, to the message box of a thread in T3 Code. See docs/vNext/t3-code.md
/// </summary>
public sealed class T3CodePlugin : IGreenshotPlugin
{
    /// <summary>
    /// The icons in the resources of the plugin
    /// </summary>
    public static ResourceIconProvider Icons { get; } = new ResourceIconProvider("t3code", typeof(T3CodePlugin));

    public string Name => "T3 Code";

    public ValueTask DisposeAsync() => default;

    public void ConfigureServices(IPluginServices services)
    {
        Texts.Register<IT3CodeLanguage>(new T3CodeLanguageImpl());
        var configuration = new T3CodeConfigurationImpl();
        services.AddConfiguration(configuration);
        services.AddService<IIconProvider>(Icons);
        var computers = new T3Computers(configuration);
        var client = new T3CodeClient(null, computers);
        services.AddService<IDestination>(new T3CodeDestination(false, client, configuration, computers));
        services.AddService<IDestination>(new T3CodeDestination(true, client, configuration, computers));
    }

    public Task StartAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        services.GetService<IDialogViewRegistry>()?.Register<T3SendViewModel, T3SendChoice>(T3SendWindow.Show);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
