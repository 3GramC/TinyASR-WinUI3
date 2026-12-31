using System;
using System.Threading;
using System.Threading.Tasks;

namespace VoiceToText.Features.RealtimeTranscription;

/// <summary>
/// Contract for realtime (streaming) speech-to-text transcription.
/// Implementations capture microphone audio, convert it to the format required
/// by TinyASR, and emit incremental text updates.
/// </summary>
public interface IRealtimeTranscriptionService : IAsyncDisposable
{
    /// <summary>
    /// Raised whenever a new transcription update (partial, commit, replace, error) is available.
    /// </summary>
    event EventHandler<RealtimeTranscriptionResult>? UpdateReceived;

    /// <summary>
    /// Raised whenever the session state changes.
    /// </summary>
    event EventHandler<RealtimeTranscriptionState>? StateChanged;

    /// <summary>
    /// Current state of the realtime session.
    /// </summary>
    RealtimeTranscriptionState State { get; }

    /// <summary>
    /// Starts a realtime transcription session with the given options.
    /// Returns when the session has started (not when it ends).
    /// </summary>
    Task StartAsync(
        RealtimeTranscriptionOptions options,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops the current session gracefully and flushes pending audio.
    /// </summary>
    Task StopAsync(CancellationToken cancellationToken = default);
}