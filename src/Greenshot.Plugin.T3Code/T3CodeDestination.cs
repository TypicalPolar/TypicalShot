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
using Greenshot.Base.Interfaces.Plugin;
using Greenshot.Base.Languages;
using Greenshot.Plugin.T3Code.Api;
using Greenshot.Plugin.T3Code.ViewModels;
using log4net;

namespace Greenshot.Plugin.T3Code;

/// <summary>
/// What is sent, and whether the user is asked for the thread
/// </summary>
public enum T3SendMode
{
    Image,
    ImageToLastThread,
    Text
}

/// <summary>
/// Asks for a thread, or takes the one of the last image, and adds the capture to its message box, as image or as the text the OCR finds. The message isn't sent.
/// </summary>
public sealed class T3CodeDestination : DestinationBase
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(T3CodeDestination));
    private readonly T3SendMode _mode;
    private readonly T3CodeClient _client;
    private readonly IT3CodeConfiguration _configuration;
    private readonly T3TextReader _reader;
    private readonly T3Computers _computers;

    internal T3CodeDestination(T3SendMode mode, T3CodeClient client, IT3CodeConfiguration configuration, T3Computers computers)
    {
        _computers = computers;
        _mode = mode;
        _client = client;
        _configuration = configuration;
        _reader = new T3TextReader(configuration);
    }

    public override string Designation => _mode switch
    {
        T3SendMode.Text => "T3CodeText",
        T3SendMode.ImageToLastThread => "T3CodeLastThread",
        _ => "T3CodeImage"
    };

    public override DestinationDescriptor Descriptor => _mode switch
    {
        T3SendMode.Text => new DestinationDescriptor(Texts.Get<IT3CodeLanguage>().TextMenuItem, iconKey: DestinationIcons.Symbol("NotesAiFilled")),
        T3SendMode.ImageToLastThread => new DestinationDescriptor(Texts.Get<IT3CodeLanguage>().LastThreadMenuItem, iconKey: DestinationIcons.Symbol("BookmarkAiFilled")),
        _ => new DestinationDescriptor(Texts.Get<IT3CodeLanguage>().ImageMenuItem, iconKey: DestinationIcons.Symbol("PhotoAiFilled"))
    };

    public override async Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
    {
        var texts = Texts.Get<IT3CodeLanguage>();
        try
        {
            bool asText = _mode is T3SendMode.Text;
            string text = null, hint = null;
            if (asText)
            {
                (text, hint) = await _reader.ReadAsync(request.Source, request.Ui, cancellationToken).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(text))
                {
                    return ExportResult.Failed(texts.NoText);
                }
            }

            var choice = await ChooseAsync(request.Ui, text, hint, cancellationToken).ConfigureAwait(false);
            if (choice == null)
            {
                // The image: like every cancelled export, another destination can be picked
                return asText ? ExportResult.Discarded : ExportResult.Declined;
            }

            if (asText)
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
            if (!await new T3CodeComposer().PasteAsync(choice.Target, _client.GetNewThreadKeys(), cancellationToken).ConfigureAwait(false))
            {
                await request.Ui.NotifyAsync(new Notification(NotificationKind.Warning, choice.Target.StartFrom == null ? texts.PasteYourself : texts.StartYourself)).ConfigureAwait(false);
            }

            return ExportResult.Succeeded(target: "T3 Code", clearsModified: false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Log.Error("Could not add the capture to T3 Code.", exception);
            return ExportResult.Failed(exception.Message, exception);
        }
    }

    private async Task<T3SendChoice> ChooseAsync(IUserInteraction ui, string text, string hint, CancellationToken cancellationToken)
    {
        T3TargetList known = null;
        if (_mode is T3SendMode.ImageToLastThread && !string.IsNullOrEmpty(_configuration.LastImageThread))
        {
            known = await _client.GetTargetsAsync(cancellationToken).ConfigureAwait(false);
            var last = FindLastThread(known, _configuration.LastImageThread);
            if (last != null)
            {
                return new T3SendChoice(last, null);
            }
        }

        // The window reads the list again when a computer is added, the first time it is already here
        Task<T3TargetList> LoadAsync(CancellationToken token) => Interlocked.Exchange(ref known, null) is { } list ? Task.FromResult(list) : _client.GetTargetsAsync(token);
        return await ui.ShowDialogAsync(new T3SendViewModel(text, LoadAsync, _configuration, hint, _computers), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The thread of the last image, null when it is archived or deleted, or its computer doesn't answer: the user is asked then
    /// </summary>
    internal static T3Target FindLastThread(T3TargetList list, string threadId) =>
        string.IsNullOrEmpty(threadId) ? null : list.Targets.FirstOrDefault(target => target.ThreadId == threadId);
}
