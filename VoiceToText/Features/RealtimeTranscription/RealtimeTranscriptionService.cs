using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Telegram.TinyASR;
using Telegram.TinyASR.Net;
using VoiceToText.Models;

namespace VoiceToText.Features.RealtimeTranscription;

/// <summary>
/// Default implementation of <see cref="IRealtimeTranscriptionService"/>.
/// Captures microphone audio, streams it to TinyASR, and emits incremental text updates.
/// </summary>
public sealed class RealtimeTranscriptionService : IRealtimeTranscriptionService
{
    private readonly MicrophoneCapture _capture = new();
    private readonly SemaphoreSlim _lifecycleLock = new(1, 1);

    private TinyAsrRecognizer? _recognizer;
    private TinyAsrAutoRecognizer? _autoRecognizer;
    private CancellationTokenSource? _sessionCts;
    private Task? _processingTask;

    /// <inheritdoc />
    public event EventHandler<RealtimeTranscriptionResult>? UpdateReceived;

    /// <inheritdoc />
    public event EventHandler<RealtimeTranscriptionState>? StateChanged;

    /// <inheritdoc />
    public RealtimeTranscriptionState State { get; private set; } = RealtimeTranscriptionState.Idle;

    /// <inheritdoc />
    public async Task StartAsync(
        RealtimeTranscriptionOptions options,
        CancellationToken cancellationToken = default)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        await _lifecycleLock.WaitAsync(cancellationToken);
        try
        {
            if (State is RealtimeTranscriptionState.Listening or RealtimeTranscriptionState.Transcribing)
            {
                return;
            }

            SetState(RealtimeTranscriptionState.Listening);

            _sessionCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            var modelDir = ResolveModelDirectory(options);
            if (!Directory.Exists(modelDir))
            {
                SetState(RealtimeTranscriptionState.Error);
                RaiseUpdate(RealtimeTranscriptionResult.Error(
                    $"Model directory does not exist: {modelDir}"));
                return;
            }

            var isAuto = LanguageCatalog.IsAuto(options.Language);

            if (isAuto)
            {
                _autoRecognizer = await TinyAsrAutoRecognizer.CreateAsync();
            }
            else
            {
                var pack = string.IsNullOrWhiteSpace(options.ModelPack)
                    ? ResolveModelPack(options.Language)
                    : options.ModelPack!;

                var asrOptions = new TinyAsrOptions
                {
                    ModelPack = pack,
                    Language = options.Language,
                    AutoDownloadModels = false
                };

                _recognizer = await TinyAsrRecognizer.CreateAsync(asrOptions);
            }

            _capture.Start(options.BufferMilliseconds);

            SetState(RealtimeTranscriptionState.Transcribing);

            var token = _sessionCts.Token;
            _processingTask = Task.Run(() => ProcessAsync(options, token), token);
        }
        catch (Exception ex)
        {
            SetState(RealtimeTranscriptionState.Error);
            RaiseUpdate(RealtimeTranscriptionResult.Error($"Failed to start: {ex.Message}"));
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    private async Task ProcessAsync(RealtimeTranscriptionOptions options, CancellationToken token)
    {
        try
        {
            var stream = _capture.ReadAllAsync(token);

            if (_autoRecognizer is not null)
            {
                await foreach (var update in _autoRecognizer.TranscribeStreamingAsync(
                    stream, language: null, cancellationToken: token))
                {
                    switch (update.Kind)
                    {
                        case TinyAsrUpdateKind.Partial:
                            RaiseUpdate(RealtimeTranscriptionResult.Partial(update.Text));
                            break;

                        case TinyAsrUpdateKind.Commit:
                            RaiseUpdate(RealtimeTranscriptionResult.Commit(
                                string.Join(" ", update.Words.Select(w => w.Text)),
                                update.Language));
                            break;

                        case TinyAsrUpdateKind.Replace:
                            RaiseUpdate(RealtimeTranscriptionResult.Replace(
                                string.Join(" ", update.Words.Select(w => w.Text))));
                            break;
                    }
                }
            }
            else if (_recognizer is not null)
            {
                await foreach (var update in _recognizer.TranscribeStreamingAsync(
                    stream, cancellationToken: token))
                {
                    switch (update.Kind)
                    {
                        case TinyAsrUpdateKind.Partial:
                            RaiseUpdate(RealtimeTranscriptionResult.Partial(update.Text));
                            break;

                        case TinyAsrUpdateKind.Commit:
                            RaiseUpdate(RealtimeTranscriptionResult.Commit(
                                string.Join(" ", update.Words.Select(w => w.Text))));
                            break;

                        case TinyAsrUpdateKind.Replace:
                            RaiseUpdate(RealtimeTranscriptionResult.Replace(
                                string.Join(" ", update.Words.Select(w => w.Text))));
                            break;
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Normal cancellation during stop.
        }
        catch (Exception ex)
        {
            SetState(RealtimeTranscriptionState.Error);
            RaiseUpdate(RealtimeTranscriptionResult.Error($"Streaming failed: {ex.Message}"));
        }
    }

    /// <inheritdoc />
    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        await _lifecycleLock.WaitAsync(cancellationToken);
        try
        {
            if (State is RealtimeTranscriptionState.Idle or RealtimeTranscriptionState.Stopped)
            {
                return;
            }

            _capture.Stop();
            _sessionCts?.Cancel();

            if (_processingTask is not null)
            {
                try
                {
                    await _processingTask.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);
                }
                catch (TimeoutException)
                {
                    // Ignore timeout during shutdown.
                }
                catch (OperationCanceledException)
                {
                    // Ignore.
                }
            }

            DisposeRecognizers();
            SetState(RealtimeTranscriptionState.Stopped);
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    private void DisposeRecognizers()
    {
        _recognizer?.Dispose();
        _recognizer = null;

        _autoRecognizer?.Dispose();
        _autoRecognizer = null;

        _sessionCts?.Dispose();
        _sessionCts = null;
        _processingTask = null;
    }

    private static string ResolveModelDirectory(RealtimeTranscriptionOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.ModelDirectory))
        {
            return options.ModelDirectory!;
        }

        return Path.Combine(AppContext.BaseDirectory, "tinyasr-models");
    }

    private static string ResolveModelPack(string language)
    {
        return language.ToLowerInvariant() switch
        {
            "fa" => "en-fa",
            "en" => "en-fa",
            "ru" or "uk" => "en-ru-uk",
            "de" or "fr" => "fr-de",
            "es" or "it" or "pt" => "en-es-it-pt",
            "zh" => "zh",
            "ja" => "ja",
            "ko" => "ko",
            _ => language
        };
    }

    private void SetState(RealtimeTranscriptionState state)
    {
        State = state;
        StateChanged?.Invoke(this, state);
    }

    private void RaiseUpdate(RealtimeTranscriptionResult result)
    {
        UpdateReceived?.Invoke(this, result);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await StopAsync();
        await _capture.DisposeAsync();
        _lifecycleLock.Dispose();
    }
}