namespace VoiceToText.Features.RealtimeTranscription;

/// <summary>
/// Options for starting a realtime transcription session.
/// </summary>
public sealed class RealtimeTranscriptionOptions
{
    /// <summary>
    /// Language code (e.g. "fa", "en") or "auto" for automatic detection.
    /// </summary>
    public string Language { get; init; } = "auto";

    /// <summary>
    /// Optional explicit model pack identifier (e.g. "en-fa", "fr-de").
    /// When null or empty, it is resolved from the language code.
    /// </summary>
    public string? ModelPack { get; init; }

    /// <summary>
    /// Directory containing the bundled model files.
    /// When null, the default folder "tinyasr-models" next to the executable is used.
    /// </summary>
    public string? ModelDirectory { get; init; }

    /// <summary>
    /// Target sample rate required by TinyASR (16 kHz).
    /// </summary>
    public int SampleRate { get; init; } = 16000;

    /// <summary>
    /// Number of audio channels required by TinyASR (mono).
    /// </summary>
    public int Channels { get; init; } = 1;

    /// <summary>
    /// Size of each audio buffer chunk in milliseconds.
    /// Smaller values reduce latency but increase overhead.
    /// </summary>
    public int BufferMilliseconds { get; init; } = 100;
}