using System;
using System.Threading;
using System.Threading.Tasks;
using Telegram.TinyASR;
using Telegram.TinyASR.Net;
using VoiceToText.Core.Abstractions;
using VoiceToText.Models;

namespace VoiceToText.Core.Transcription;

/// <summary>
/// Default implementation of <see cref="ITranscriptionService"/>.
/// Wraps the TinyASR recognizer and converts supported audio files into text.
/// </summary>
public sealed class TinyAsrTranscriptionService : ITranscriptionService, IDisposable
{
    private TinyAsrRecognizer? _recognizer;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    /// <inheritdoc />
    public async Task<TranscriptionResult> TranscribeAsync(
        string filePath,
        string language,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(filePath))
        {
            return TranscriptionResult.Failure(
                filePath ?? string.Empty,
                "File path is empty.");
        }

        try
        {
            var recognizer = await GetOrCreateRecognizerAsync(language, cancellationToken);

            var result = await recognizer.TranscribeFileAsync(
                filePath,
                cancellationToken: cancellationToken);

            return TranscriptionResult.Success(
                result.Text ?? string.Empty,
                filePath,
                string.IsNullOrWhiteSpace(language) ? "fa" : language);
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

    /// <summary>
    /// Lazily creates and caches a TinyASR recognizer instance.
    /// </summary>
    private async Task<TinyAsrRecognizer> GetOrCreateRecognizerAsync(
        string language,
        CancellationToken cancellationToken)
    {
        if (_recognizer is not null)
        {
            return _recognizer;
        }

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (_recognizer is not null)
            {
                return _recognizer;
            }

            var lang = string.IsNullOrWhiteSpace(language) ? "fa" : language.Trim();

            var options = new TinyAsrOptions
            {
                ModelPack = lang,
                Language = lang
            };

            _recognizer = await TinyAsrRecognizer.CreateAsync(options);
            return _recognizer;
        }
        finally
        {
            _initLock.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _recognizer?.Dispose();
        _recognizer = null;
        _initLock.Dispose();
    }
}