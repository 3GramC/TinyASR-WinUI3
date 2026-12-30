using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Models;

namespace VoiceToText.Core.Abstractions;

/// <summary>
/// Contract for ensuring the recognition model is available before transcription.
/// Implementations live in Core/Transcription and handle downloading, caching,
/// and offline mode.
/// </summary>
public interface IModelManager
{
    /// <summary>
    /// Ensures the model is available locally. May download it when not present
    /// and <see cref="AppSettings.OfflineMode"/> is false.
    /// Expected failures should be returned as
    /// <see cref="ModelPreparationResult.Failure"/>, not thrown.
    /// </summary>
    /// <param name="settings">
    /// Application settings providing language, cache path, model pack,
    /// and offline mode.
    /// </param>
    /// <param name="cancellationToken">Cancels the preparation operation.</param>
    Task<ModelPreparationResult> EnsureReadyAsync(
        AppSettings settings,
        CancellationToken cancellationToken = default);
}