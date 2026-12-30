using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Telegram.TinyASR;
using Telegram.TinyASR.Net;
using VoiceToText.Core.Abstractions;
using VoiceToText.Models;

namespace VoiceToText.Core.Transcription;

/// <summary>
/// Default implementation of <see cref="ITranscriptionService"/>.
/// Supports both fixed-language recognition and automatic language detection.
/// Works fully offline using bundled model packs.
/// </summary>
public sealed class TinyAsrTranscriptionService : ITranscriptionService, IDisposable
{
    private TinyAsrRecognizer? _recognizer;
    private TinyAsrAutoRecognizer? _autoRecognizer;
    private string? _recognizerLanguage;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    /// <inheritdoc />
    public async Task<TranscriptionResult> TranscribeAsync(
        string filePath,
        string? language,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(filePath))
        {
            return TranscriptionResult.Failure(
                filePath ?? string.Empty,
                "File path is empty.");
        }

        var isAuto = LanguageCatalog.IsAuto(language) || string.IsNullOrWhiteSpace(language);

        try
        {
            if (isAuto)
            {
                var auto = await GetOrCreateAutoRecognizerAsync(cancellationToken);

                var autoResult = await auto.TranscribeFileAsync(
                    filePath,
                    language: null,
                    cancellationToken: cancellationToken);

                return TranscriptionResult.Success(
                    autoResult.Text ?? string.Empty,
                    filePath,
                    autoResult.Language ?? LanguageCatalog.AutoCode);
            }

            var lang = language!.Trim();
            var recognizer = await GetOrCreateRecognizerAsync(lang, cancellationToken);

            var result = await recognizer.TranscribeFileAsync(
                filePath,
                cancellationToken: cancellationToken);

            return TranscriptionResult.Success(
                result.Text ?? string.Empty,
                filePath,
                lang);
        }
        catch (OperationCanceledException)
        {
            return TranscriptionResult.Failure(
                filePath,
                "Transcription was cancelled.");
        }
        catch (Exception ex)
        {
            return TranscriptionResult.Failure(
                filePath,
                $"Transcription failed: {ex.Message}");
        }
    }

    private async Task<TinyAsrRecognizer> GetOrCreateRecognizerAsync(
        string language,
        CancellationToken cancellationToken)
    {
        if (_recognizer is not null &&
            string.Equals(_recognizerLanguage, language, StringComparison.OrdinalIgnoreCase))
        {
            return _recognizer;
        }

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (_recognizer is not null &&
                string.Equals(_recognizerLanguage, language, StringComparison.OrdinalIgnoreCase))
            {
                return _recognizer;
            }

            _recognizer?.Dispose();
            _recognizer = null;

            var options = new TinyAsrOptions
            {
                ModelPack = ResolveModelPack(language),
                Language = language,
                AutoDownloadModels = false
            };

            _recognizer = await TinyAsrRecognizer.CreateAsync(options);
            _recognizerLanguage = language;
            return _recognizer;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private async Task<TinyAsrAutoRecognizer> GetOrCreateAutoRecognizerAsync(
        CancellationToken cancellationToken)
    {
        if (_autoRecognizer is not null)
        {
            return _autoRecognizer;
        }

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (_autoRecognizer is not null)
            {
                return _autoRecognizer;
            }

            var autoOptions = new TinyAsrAutoOptions
            {
                AutoDownloadModels = false
            };

            _autoRecognizer = await TinyAsrAutoRecognizer.CreateAsync(autoOptions);
            return _autoRecognizer;
        }
        finally
        {
            _initLock.Release();
        }
    }

    /// <summary>
    /// Maps a language code to the corresponding TinyASR model pack name.
    /// </summary>
    private static string ResolveModelPack(string language)
    {
        return language.ToLowerInvariant() switch
        {
            "fa" => "en-fa",
            "en" => "en-fa",
            "ru" or "uk" => "en-ru-uk",
            "de" or "fr" => "fr-de",
            "es" or "it" or "pt" => "en-es-it-pt",
            _ => language
        };
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _recognizer?.Dispose();
        _autoRecognizer?.Dispose();
        _recognizer = null;
        _autoRecognizer = null;
        _recognizerLanguage = null;
        _initLock.Dispose();
    }
}