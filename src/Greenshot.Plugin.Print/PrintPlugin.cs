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
using System.Threading;
using System.Threading.Tasks;
using Greenshot.Base.Core;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Interfaces.Plugin;

namespace Greenshot.Plugin.Print;

/// <summary>
/// Prints a capture. Everything which talks to Windows about printers is in this plugin: when it is switched off its file isn't loaded,
/// so TypicalShot never waits for the print spooler, a printer driver or a printer which is offline.
/// </summary>
public sealed class PrintPlugin : IGreenshotPlugin, IPrinterDestinationFactory
{
    public string Name => "Print";

    public ValueTask DisposeAsync() => default;

    public void ConfigureServices(IPluginServices services)
    {
        services.AddService<IDestination>(new PrinterDestination());
        services.AddService<IPrinterDestinationFactory>(this);
    }

    public Task StartAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        services.GetService<IDialogViewRegistry>()?.Register<PrintRequest, bool>(PrintRequest.Print);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public IDestination Create(string printerName, PrintOptions options, bool showPrinterDialog) => new PrinterDestination(printerName, options, showPrinterDialog);
}
