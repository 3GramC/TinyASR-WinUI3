using CommunityToolkit.Mvvm.ComponentModel;

namespace VoiceToText.Models;

/// <summary>
/// Represents a selectable language option in the UI.
/// </summary>
public sealed partial class LanguageOption : ObservableObject
{
    /// <summary>
    /// Language code passed to the recognizer (e.g. "fa", "en").
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// Model pack identifier used for downloading (e.g. "en-fa", "fa").
    /// </summary>
    public string ModelPack { get; init; } = string.Empty;

    /// <summary>
    /// Human-readable display name shown in the UI.
    /// </summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>
    /// True when the model for this language is available locally.
    /// </summary>
    [ObservableProperty]
    private bool _isDownloaded;

    /// <summary>
    /// True while the model for this language is being downloaded.
    /// </summary>
    [ObservableProperty]
    private bool _isDownloading;

    public override string ToString() => DisplayName;
}