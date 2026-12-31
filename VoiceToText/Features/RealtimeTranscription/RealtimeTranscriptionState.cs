namespace VoiceToText.Features.RealtimeTranscription;

/// <summary>
/// Lifecycle state of a realtime transcription session.
/// </summary>
public enum RealtimeTranscriptionState
{
    /// <summary>
    /// No session is running.
    /// </summary>
    Idle,

    /// <summary>
    /// Microphone capture is active and audio is being streamed to the recognizer.
    /// </summary>
    Listening,

    /// <summary>
    /// The recognizer is processing audio and producing text updates.
    /// </summary>
    Transcribing,

    /// <summary>
    /// The session was stopped gracefully.
    /// </summary>
    Stopped,

    /// <summary>
    /// The session stopped due to an error.
    /// </summary>
    Error
}