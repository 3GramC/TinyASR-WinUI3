namespace VoiceToText.Models;

/// <summary>
/// Result of validating an audio file before transcription.
/// </summary>
public sealed class AudioValidationResult
{
    /// <summary>
    /// True when the file exists, is readable, has a supported extension,
    /// and passes basic size checks.
    /// </summary>
    public bool IsValid { get; init; }

    /// <summary>
    /// Human-readable reason when <see cref="IsValid"/> is false.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Normalized full path of the validated file, when valid.
    /// </summary>
    public string? FullPath { get; init; }

    /// <summary>
    /// Creates a successful validation result.
    /// </summary>
    public static AudioValidationResult Valid(string fullPath)
    {
        return new AudioValidationResult
        {
            IsValid = true,
            ErrorMessage = null,
            FullPath = fullPath
        };
    }

    /// <summary>
    /// Creates a failed validation result.
    /// </summary>
    public static AudioValidationResult Invalid(string errorMessage)
    {
        return new AudioValidationResult
        {
            IsValid = false,
            ErrorMessage = string.IsNullOrWhiteSpace(errorMessage)
                ? "Invalid audio file."
                : errorMessage,
            FullPath = null
        };
    }
}