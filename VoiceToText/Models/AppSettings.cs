namespace VoiceToText.Models;

/// <summary>
/// Application settings that can be persisted.
/// Holds data only and has no dependency on other layers.
/// </summary>
public sealed class AppSettings
{
    /// <summary>
    /// Speech recognition language code (e.g. "fa" for Persian, "en" for English).
    /// Default: Persian.
    /// </summary>
    public string Language { get; set; } = "fa";

    /// <summary>
    /// Model pack identifier used for loading (e.g. "en-fa", "fr-de").
    /// When null or empty, the language code is used as the pack identifier.
    /// </summary>
    public string? ModelPack { get; set; }

    /// <summary>
    /// Directory containing bundled model files.
    /// When null, ModelManager resolves the default bundled directory
    /// (ApplicationDirectory/tinyasr-models).
    /// </summary>
    public string? ModelCachePath { get; set; }

    /// <summary>
    /// When true, no model downloads are attempted and only bundled/local models
    /// are used. Default is true so the application works fully offline.
    /// </summary>
    public bool OfflineMode { get; set; } = true;
}