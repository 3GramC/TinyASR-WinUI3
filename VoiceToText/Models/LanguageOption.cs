namespace VoiceToText.Models;

/// <summary>
/// Represents a selectable language option in the UI.
/// </summary>
public sealed class LanguageOption
{
    /// <summary>
    /// Language code passed to the recognizer (e.g. "fa", "en").
    /// Use "auto" to enable automatic language detection.
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// Human-readable display name shown in the UI.
    /// </summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>
    /// Returns the display name for easy binding and debugging.
    /// </summary>
    public override string ToString() => DisplayName;
}