using System;

namespace VoiceToText.Models;

/// <summary>
/// Structured result of a single audio-to-text transcription operation.
/// Transferred between Core services and upper layers without exposing
/// library-specific types.
/// </summary>
public sealed class TranscriptionResult
{
    /// <summary>
    /// The recognized text. Empty when transcription failed.
    /// </summary>
    public string Text { get; init; } = string.Empty;

    /// <summary>
    /// Full path of the source audio file.
    /// </summary>
    public string SourceFilePath { get; init; } = string.Empty;

    /// <summary>
    /// Language code used for recognition (e.g. "fa", "en").
    /// </summary>
    public string Language { get; init; } = string.Empty;

    /// <summary>
    /// Duration of the source audio, if available.
    /// </summary>
    public TimeSpan Duration { get; init; }

    /// <summary>
    /// UTC timestamp when the transcription completed.
    /// </summary>
    public DateTimeOffset CompletedAt { get; init; }

    /// <summary>
    /// True if transcription completed successfully.
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// Human-readable error message when <see cref="IsSuccess"/> is false.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    public static TranscriptionResult Success(
        string text,
        string sourceFilePath,
        string language,
        TimeSpan duration = default)
    {
        return new TranscriptionResult
        {
            Text = text ?? string.Empty,
            SourceFilePath = sourceFilePath ?? string.Empty,
            Language = language ?? string.Empty,
            Duration = duration,
            CompletedAt = DateTimeOffset.UtcNow,
            IsSuccess = true,
            ErrorMessage = null
        };
    }

    /// <summary>
    /// Creates a failed result with an error message.
    /// </summary>
    public static TranscriptionResult Failure(
        string sourceFilePath,
        string errorMessage,
        string language = "")
    {
        return new TranscriptionResult
        {
            Text = string.Empty,
            SourceFilePath = sourceFilePath ?? string.Empty,
            Language = language ?? string.Empty,
            Duration = default,
            CompletedAt = DateTimeOffset.UtcNow,
            IsSuccess = false,
            ErrorMessage = string.IsNullOrWhiteSpace(errorMessage)
                ? "Unknown error"
                : errorMessage
        };
    }
}