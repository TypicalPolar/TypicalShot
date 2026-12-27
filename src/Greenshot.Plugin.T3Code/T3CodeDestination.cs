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
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Greenshot.Base.Core;
using Greenshot.Base.Core.Enums;
using Greenshot.Base.Core.FileFormat;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Interfaces.Ocr;
using Greenshot.Base.Interfaces.Plugin;
using Greenshot.Base.Languages;
using Greenshot.Plugin.T3Code.Api;
using Greenshot.Plugin.T3Code.ViewModels;
using log4net;

namespace Greenshot.Plugin.T3Code;

/// <summary>
/// Asks for a thread and adds the capture to its message box, as image or as the text the OCR finds. The message isn't sent.
/// </summary>
public sealed class T3CodeDestination : DestinationBase
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(T3CodeDestination));
    private readonly bool _asText;
    private readonly T3CodeClient _client;
    private readonly IT3CodeConfiguration _configuration;

    internal T3CodeDestination(bool asText, T3CodeClient client, IT3CodeConfiguration configuration)
    {
        _asText = asText;
        _client = client;
        _configuration = configuration;
    }

    public override string Designation => _asText ? "T3CodeText" : "T3CodeImage";

    public override DestinationDescriptor Descriptor => new DestinationDescriptor(
        _asText ? Texts.Get<IT3CodeLanguage>().TextMenuItem : Texts.Get<IT3CodeLanguage>().ImageMenuItem, iconKey: T3CodePlugin.Icons.KeyFor("T3Code"));

    public override async Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
    {
        var texts = Texts.Get<IT3CodeLanguage>();
        try
        {
            string text = null;
            if (_asText)
            {
                // Only what the picture shows, as it is now with everything drawn on it. The capture can also have text which was read from
                // the application (more than is visible), or from before something was made unreadable: without its details that isn't used.
                var lines = await OcrLines.GetAsync(null, request.Source, null, request.Ui, cancellationToken).ConfigureAwait(false);
                text = string.Join(Environment.NewLine, lines.Select(line => line.Text));
                if (string.IsNullOrWhiteSpace(text))
                {
                    return ExportResult.Failed(texts.NoText);
                }
            }

            var choice = await request.Ui.ShowDialogAsync(new T3SendViewModel(text, _client.GetTargetsAsync, _configuration), cancellationToken).ConfigureAwait(false);
            if (choice == null)
            {
                // The image: like every cancelled export, another destination can be picked
                return _asText ? ExportResult.Discarded : ExportResult.Declined;
            }

            if (_asText)
            {
                await ClipboardService.Current.SetTextAsync(choice.Text, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                using var lease = await request.Source.RenderAsync(new SurfaceOutputSettings(WellKnownFileFormats.Png, 100, false) { DisableReduceColors = true }, cancellationToken).ConfigureAwait(false);
                // Only the picture: with HTML on the clipboard too the message box could take that instead
                await ClipboardService.Current.SetImageAsync(lease.Image, new[] { ClipboardFormat.PNG, ClipboardFormat.DIB }, cancellationToken: cancellationToken).ConfigureAwait(false);
            }

            await _client.OpenAsync(choice.Target, cancellationToken).ConfigureAwait(false);
            if (!await new T3CodeComposer().PasteAsync(choice.Target, cancellationToken).ConfigureAwait(false))
            {
                await request.Ui.NotifyAsync(new Notification(NotificationKind.Warning, texts.PasteYourself)).ConfigureAwait(false);
            }

            return ExportResult.Succeeded(target: "T3 Code", clearsModified: false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Log.Error("Could not add the capture to T3 Code.", exception);
            return ExportResult.Failed(exception.Message, exception);
        }
    }
}
