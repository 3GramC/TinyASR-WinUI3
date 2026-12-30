namespace VoiceToText.Models;

/// <summary>
/// Result of exporting recognized text to a .txt file.
/// </summary>
public sealed class TextExportResult
{
    /// <summary>
    /// True when the file was written successfully.
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// Full path of the written file when successful.
    /// </summary>
    public string? SavedFilePath { get; init; }

    /// <summary>
    /// Human-readable error message when <see cref="IsSuccess"/> is false.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Creates a successful export result.
    /// </summary>
    public static TextExportResult Success(string savedFilePath)
    {
        return new TextExportResult
        {
            IsSuccess = true,
            SavedFilePath = savedFilePath,
            ErrorMessage = null
        };
    }

    /// <summary>
    /// Creates a failed export result.
    /// </summary>
    public static TextExportResult Failure(string errorMessage)
    {
        return new TextExportResult
        {
            IsSuccess = false,
            SavedFilePath = null,
            ErrorMessage = string.IsNullOrWhiteSpace(errorMessage)
                ? "Failed to export text."
                : errorMessage
        };
    }
}