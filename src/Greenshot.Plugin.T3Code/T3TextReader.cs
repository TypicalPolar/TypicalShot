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
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Greenshot.Base.Core;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Interfaces.Ocr;
using Greenshot.Base.Languages;
using Greenshot.Base.Threading;
using log4net;

namespace Greenshot.Plugin.T3Code;

/// <summary>
/// Reads the text of a capture with the OCR engine of the setting (RapidOCR, the most accurate one), else with the OCR of the settings
/// </summary>
internal sealed class T3TextReader
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(T3TextReader));
    private readonly IT3CodeConfiguration _configuration;
    private readonly Func<IEnumerable<IOcrEngine>> _engines;
    private readonly Func<IUiDispatcher> _ui;
    // "Not now" (or a download which failed) counts until the next start, else every capture would ask
    private bool _asked;

    public T3TextReader(IT3CodeConfiguration configuration) : this(configuration, () => SimpleServiceProvider.Current.GetAllInstances<IOcrEngine>(),
        () => SimpleServiceProvider.Current.GetInstance<IUiDispatcher>(isOptional: true))
    {
    }

    /// <summary>
    /// For tests: where the engines and the UI thread come from
    /// </summary>
    internal T3TextReader(IT3CodeConfiguration configuration, Func<IEnumerable<IOcrEngine>> engines, Func<IUiDispatcher> ui)
    {
        _configuration = configuration;
        _engines = engines;
        _ui = ui;
    }

    /// <summary>
    /// Only what the picture shows. The capture can also have text which was read from the application (more than is visible), or from
    /// before something was made unreadable: that isn't used.
    /// </summary>
    /// <returns>The text, and what to tell the user when another engine than the one of the setting read it</returns>
    public async Task<(string Text, string Hint)> ReadAsync(IExportSource source, IUserInteraction userInteraction, CancellationToken cancellationToken)
    {
        string id = _configuration.OcrEngine?.Trim();
        var engine = string.IsNullOrEmpty(id) ? null : _engines().FirstOrDefault(candidate => string.Equals(candidate.Id, id, StringComparison.OrdinalIgnoreCase));
        if (engine != null && (engine.IsReady || await PrepareAsync(engine, userInteraction, cancellationToken).ConfigureAwait(false)))
        {
            string text = await ReadWithAsync(engine).ConfigureAwait(false);
            // Not ready anymore: it found out while reading that its files aren't the expected ones
            if (engine.IsReady)
            {
                return (text, null);
            }
        }

        string hint = null;
        if (!string.IsNullOrEmpty(id))
        {
            Log.InfoFormat("OCR engine {0} is {1}, the OCR of the settings reads the text", id, engine == null ? "not available" : "not ready");
            var texts = Texts.Get<IT3CodeLanguage>();
            hint = string.Format(engine == null ? texts.EngineSwitchedOff : texts.EngineNotReady, id);
        }

        return (await ReadWithAsync(null).ConfigureAwait(false), hint);

        async Task<string> ReadWithAsync(IOcrProvider provider)
        {
            var lines = await OcrLines.ReadPictureAsync(source, provider, userInteraction, cancellationToken).ConfigureAwait(false);
            return string.Join(Environment.NewLine, lines.Select(line => line.Text));
        }
    }

    /// <summary>
    /// Offer the download, once per start
    /// </summary>
    private async Task<bool> PrepareAsync(IOcrEngine engine, IUserInteraction userInteraction, CancellationToken cancellationToken)
    {
        if (_asked || userInteraction?.IsInteractive != true || _ui() is not { } ui)
        {
            return false;
        }

        _asked = true;
        try
        {
            return await ui.InvokeAsync(() => engine.PrepareAsync(IntPtr.Zero, false, cancellationToken), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Log.Warn($"OCR engine {engine.Id} couldn't get ready", exception);
            return false;
        }
    }
}
