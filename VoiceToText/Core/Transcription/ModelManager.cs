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
/// Handles bundled model directory resolution, offline mode, and auto-detect mode.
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
            ? ResolveModelPack(language)
            : settings.ModelPack.Trim();

        var cachePath = ResolveCachePath(settings);

        if (settings.OfflineMode)
        {
            if (isAuto)
            {
                // In offline auto mode, verify the model directory and tinylid exist.
                if (!Directory.Exists(cachePath))
                {
                    return ModelPreparationResult.Failure(
                        $"Model directory does not exist: {cachePath}");
                }

                var tinylidPath = Path.Combine(cachePath, "tinylid.bin.gz");
                if (!File.Exists(tinylidPath))
                {
                    return ModelPreparationResult.Failure(
                        $"Auto-detect model (tinylid.bin.gz) was not found in: {cachePath}");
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
    /// Resolves the model directory from settings or falls back to the folder
    /// next to the application executable.
    /// </summary>
    private static string ResolveCachePath(AppSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.ModelCachePath))
        {
            return settings.ModelCachePath.Trim();
        }

        return Path.Combine(AppContext.BaseDirectory, ModelsFolderName);
    }

    /// <summary>
    /// In offline mode, verifies that model files already exist in the directory.
    /// </summary>
    private static ModelPreparationResult CheckLocalAvailability(
        string cachePath,
        string modelPack,
        string language)
    {
        if (!Directory.Exists(cachePath))
        {
            return ModelPreparationResult.Failure(
                $"Model directory does not exist: {cachePath}");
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
            $"in directory: {cachePath}");
    }

    /// <summary>
    /// Maps a language code to the corresponding TinyASR model pack name.
    /// </summary>
    private static string ResolveModelPack(string language)
    {
        return language.ToLowerInvariant() switch
        {
            "fa" => "en-fa",
            "en" => "en-fa",
            "ru" or "uk" => "en-ru-uk",
            "de" or "fr" => "fr-de",
            "es" or "it" or "pt" => "en-es-it-pt",
            _ => language
        };
    }
}