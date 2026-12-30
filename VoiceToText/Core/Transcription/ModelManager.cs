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
/// Handles cache directory resolution, offline mode, and auto-detect mode.
/// </summary>
public sealed class ModelManager : IModelManager
{
    private const string DefaultLanguage = "fa";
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
            ? DefaultLanguage
            : settings.Language.Trim();

        var isAuto = LanguageCatalog.IsAuto(language);

        var modelPack = string.IsNullOrWhiteSpace(settings.ModelPack)
            ? (isAuto ? LanguageCatalog.AutoCode : language)
            : settings.ModelPack.Trim();

        var cachePath = ResolveCachePath(settings);

        if (settings.OfflineMode)
        {
            if (isAuto)
            {
                // In offline auto mode, verify the cache directory exists.
                // The library will use whatever language models are cached
                // and tinylid for detection.
                if (!Directory.Exists(cachePath))
                {
                    return ModelPreparationResult.Failure(
                        $"Model cache directory does not exist: {cachePath}");
                }

                return ModelPreparationResult.Success(cachePath, wasDownloaded: false);
            }

            return CheckLocalAvailability(cachePath, modelPack, language);
        }

        // Online mode: ensure the cache directory exists.
        // The library itself handles downloading when model files are missing.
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

        var candidates = new[]
        {
            Path.Combine(cachePath, $"{modelPack}.tzf"),
            Path.Combine(cachePath, $"{modelPack}.tzf.gz"),
            Path.Combine(cachePath, $"{language}.tzf"),
            Path.Combine(cachePath, $"{language}.tzf.gz")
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