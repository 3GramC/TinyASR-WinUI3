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
    /// Model pack identifier used for downloading/loading (e.g. "en-fa", "fa").
    /// When null or empty, the language code is used as the pack identifier.
    /// </summary>
    public string? ModelPack { get; set; }

    /// <summary>
    /// Directory used to cache downloaded model files.
    /// If null, ModelManager falls back to the default LocalAppData path.
    /// </summary>
    public string? ModelCachePath { get; set; }

    /// <summary>
    /// When true, ModelManager is not allowed to download models from the internet
    /// and only loads models already present in ModelCachePath.
    /// </summary>
    public bool OfflineMode { get; set; }
}