namespace VoiceToText.Models;

/// <summary>
/// Describes a TinyASR model pack and its local installation state.
/// </summary>
public sealed class ModelPackInfo
{
    /// <summary>
    /// Pack identifier used by TinyASR (e.g. "en-fa", "fa", "en-ru-uk").
    /// </summary>
    public string PackId { get; init; } = string.Empty;

    /// <summary>
    /// Human-readable display name (e.g. "English + Persian").
    /// </summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>
    /// Language codes covered by this pack.
    /// </summary>
    public string Languages { get; init; } = string.Empty;

    /// <summary>
    /// Approximate download size in megabytes.
    /// </summary>
    public double SizeMb { get; init; }

    /// <summary>
    /// True when the model file exists in the local cache.
    /// </summary>
    public bool IsInstalled { get; set; }

    /// <summary>
    /// File name used in the cache (e.g. "en-fa.tzf.gz").
    /// </summary>
    public string FileName => $"{PackId}.tzf.gz";
}