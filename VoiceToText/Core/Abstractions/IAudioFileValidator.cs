using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Models;

namespace VoiceToText.Core.Abstractions;

/// <summary>
/// Contract for validating an audio file before transcription.
/// Implementations live in Core/Audio and must not depend on UI or ViewModels.
/// </summary>
public interface IAudioFileValidator
{
    /// <summary>
    /// Validates the given file path asynchronously.
    /// Expected failures should be returned as
    /// <see cref="AudioValidationResult.Invalid"/>, not thrown.
    /// </summary>
    /// <param name="filePath">Candidate audio file path.</param>
    /// <param name="cancellationToken">Cancels the validation operation.</param>
    Task<AudioValidationResult> ValidateAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}