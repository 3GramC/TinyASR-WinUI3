namespace VoiceToText.Features.RealtimeTranscription;

/// <summary>
/// Kind of a realtime transcription update.
/// </summary>
public enum RealtimeUpdateKind
{
    /// <summary>
    /// Temporary text that may still change.
    /// </summary>
    Partial,

    /// <summary>
    /// Confirmed text that will not change.
    /// </summary>
    Commit,

    /// <summary>
    /// Replacement of previously committed text.
    /// </summary>
    Replace,

    /// <summary>
    /// An error occurred during processing.
    /// </summary>
    Error
}

/// <summary>
/// A single update produced by the realtime transcription service.
/// </summary>
public sealed class RealtimeTranscriptionResult
{
    /// <summary>
    /// The kind of update.
    /// </summary>
    public RealtimeUpdateKind Kind { get; init; }

    /// <summary>
    /// The text associated with this update.
    /// </summary>
    public string Text { get; init; } = string.Empty;

    /// <summary>
    /// Detected or configured language code, when available.
    /// </summary>
    public string? Language { get; init; }

    /// <summary>
    /// Human-readable error message when <see cref="Kind"/> is Error.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Creates a Partial update.
    /// </summary>
    public static RealtimeTranscriptionResult Partial(string text)
        => new() { Kind = RealtimeUpdateKind.Partial, Text = text ?? string.Empty };

    /// <summary>
    /// Creates a Commit update.
    /// </summary>
    public static RealtimeTranscriptionResult Commit(string text, string? language = null)
        => new() { Kind = RealtimeUpdateKind.Commit, Text = text ?? string.Empty, Language = language };

    /// <summary>
    /// Creates a Replace update.
    /// </summary>
    public static RealtimeTranscriptionResult Replace(string text)
        => new() { Kind = RealtimeUpdateKind.Replace, Text = text ?? string.Empty };

    /// <summary>
    /// Creates an Error update.
    /// </summary>
    public static RealtimeTranscriptionResult Error(string errorMessage)
        => new()
        {
            Kind = RealtimeUpdateKind.Error,
            Text = string.Empty,
            ErrorMessage = string.IsNullOrWhiteSpace(errorMessage)
                ? "Realtime transcription error."
                : errorMessage
        };
}