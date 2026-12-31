namespace VoiceToText.Models;

/// <summary>
/// Result of preparing the recognition model before transcription.
/// </summary>
public sealed class ModelPreparationResult
{
    /// <summary>
    /// True when the model is available and ready for transcription.
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// Full path to the model file or cache directory when successful.
    /// </summary>
    public string? ModelPath { get; init; }

    /// <summary>
    /// Human-readable error message when <see cref="IsSuccess"/> is false.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Creates a successful preparation result.
    /// </summary>
    public static ModelPreparationResult Success(
        string modelPath)
    {
        return new ModelPreparationResult
        {
            IsSuccess = true,
            ModelPath = modelPath,
            ErrorMessage = null
        };
    }

    /// <summary>
    /// Creates a failed preparation result.
    /// </summary>
    public static ModelPreparationResult Failure(string errorMessage)
    {
        return new ModelPreparationResult
        {
            IsSuccess = false,
            ModelPath = null,
            ErrorMessage = string.IsNullOrWhiteSpace(errorMessage)
                ? "Failed to prepare the recognition model."
                : errorMessage
        };
    }
}