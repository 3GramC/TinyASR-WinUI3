namespace VoiceToText.Models;

/// <summary>
/// Application settings that can be persisted.
/// Holds data only and has no dependency on other layers.
/// </summary>
public sealed class AppSettings
{
    /// <summary>
    /// Speech recognition language code (e.g. "fa", "en", or "auto").
    /// Default: auto-detect.
    /// </summary>
    public string Language { get; set; } = "auto";

    /// <summary>
    /// Optional explicit model pack identifier (e.g. "en-fa", "fr-de").
    /// When null or empty, it is resolved from the language code.
    /// </summary>
    public string? ModelPack { get; set; }

    /// <summary>
    /// Optional directory containing the bundled model files.
    /// When null, the application uses:
    /// <ApplicationDirectory>\tinyasr-models
    /// </summary>
    public string? ModelCachePath { get; set; }
}