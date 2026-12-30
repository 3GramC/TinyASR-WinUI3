using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Models;

namespace VoiceToText.Core.Abstractions;

/// <summary>
/// Contract for converting a supported audio file into text.
/// Implementations live in Core/Transcription and hide library-specific details.
/// </summary>
public interface ITranscriptionService
{
    /// <summary>
    /// Transcribes the given audio file and returns a structured result.
    /// </summary>
    /// <param name="filePath">Full path to a supported audio file.</param>
    /// <param name="language">
    /// Language code for recognition (e.g. "fa", "en").
    /// If null, empty, or whitespace, the implementation should fall back
    /// to its configured default (typically AppSettings.Language, or "fa").
    /// </param>
    /// <param name="cancellationToken">Cancels the transcription operation.</param>
    /// <returns>
    /// A <see cref="TranscriptionResult"/> describing success or failure.
    /// Implementations should not throw for expected failures; use
    /// <see cref="TranscriptionResult.Failure"/> instead.
    /// </returns>
    Task<TranscriptionResult> TranscribeAsync(
        string filePath,
        string language,
        CancellationToken cancellationToken = default);
}