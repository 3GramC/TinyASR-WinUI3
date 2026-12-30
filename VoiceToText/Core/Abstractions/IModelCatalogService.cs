using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Models;

namespace VoiceToText.Core.Abstractions;

/// <summary>
/// Contract for listing available model packs and installing them.
/// Implementations live in Core/Transcription.
/// </summary>
public interface IModelCatalogService
{
    /// <summary>
    /// Returns all known model packs with their local installation state.
    /// </summary>
    Task<IReadOnlyList<ModelPackInfo>> GetCatalogAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads and caches the specified model pack.
    /// Returns true when the model is available locally after the call.
    /// Expected failures should return false, not throw.
    /// </summary>
    Task<bool> InstallPackAsync(
        ModelPackInfo pack,
        CancellationToken cancellationToken = default);
}