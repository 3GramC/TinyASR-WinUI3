using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Core.Abstractions;
using VoiceToText.Models;

namespace VoiceToText.Core.Transcription;

/// <summary>
/// Default implementation of <see cref="IModelManager"/>.
/// Ensures the recognition model is available locally before transcription.
/// Handles cache directory resolution, offline mode, and download coordination.
/// </summary>
public sealed class ModelManager : IModelManager
{
    private const string DefaultModelPack = "fa";
    private const string ModelsFolderName = "tinyasr-models";

    /// <inheritdoc />
    public async Task<ModelPreparationResult> EnsureReadyAsync(
        AppSettings settings,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (settings is null)
        {
            return ModelPreparationResult.Failure("Settings are null.");
        }

        var language = string.IsNullOrWhiteSpace(settings.Language)
            ? DefaultModelPack
            : settings.Language.Trim();

        var modelPack = string.IsNullOrWhiteSpace(settings.ModelPack)
            ? language
            : settings.ModelPack.Trim();

        var cachePath = ResolveCachePath(settings);

        if (settings.OfflineMode)
        {
            return CheckLocalAvailability(cachePath, modelPack, language);
        }

        // Online mode: the library itself handles downloading from Hugging Face
        // when the model files are missing. We only need to ensure the cache
        // directory exists and report the resolved path.
        try
        {
            Directory.CreateDirectory(cachePath);
        }
        catch (Exception ex)
        {
            return ModelPreparationResult.Failure(
                $"Cannot create model cache directory: {ex.Message}");
        }

        return await Task.FromResult(
            ModelPreparationResult.Success(cachePath, wasDownloaded: false));
    }

    /// <summary>
    /// Resolves the cache directory from settings or falls back to LocalAppData.
    /// </summary>
    private static string ResolveCachePath(AppSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.ModelCachePath))
        {
            return settings.ModelCachePath.Trim();
        }

        var localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        return Path.Combine(localAppData, "VoiceToText", ModelsFolderName);
    }

    /// <summary>
    /// In offline mode, verifies that model files already exist in the cache.
    /// </summary>
    private static ModelPreparationResult CheckLocalAvailability(
        string cachePath,
        string modelPack,
        string language)
    {
        if (!Directory.Exists(cachePath))
        {
            return ModelPreparationResult.Failure(
                $"Model cache directory does not exist: {cachePath}");
        }

        // The library stores model files as "<pack>.tzf" inside the cache.
        // We check for a file matching the requested pack or language.
        var candidates = new[]
        {
            Path.Combine(cachePath, $"{modelPack}.tzf"),
            Path.Combine(cachePath, $"{language}.tzf")
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return ModelPreparationResult.Success(cachePath, wasDownloaded: false);
            }
        }

        return ModelPreparationResult.Failure(
            $"No model file found for pack '{modelPack}' or language '{language}' " +
            $"in cache directory: {cachePath}");
    }
}