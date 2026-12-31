using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Core.Abstractions;
using VoiceToText.Models;

namespace VoiceToText.Core.Transcription;

/// <summary>
/// Default implementation of <see cref="IModelManager"/>.
/// Verifies that bundled model files exist locally before transcription.
/// No downloads are performed; the application is fully offline.
/// </summary>
public sealed class ModelManager : IModelManager
{
    private const string DefaultLanguage = "auto";
    private const string ModelsFolderName = "tinyasr-models";

    /// <inheritdoc />
    public Task<ModelPreparationResult> EnsureReadyAsync(
        AppSettings settings,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (settings is null)
        {
            return Task.FromResult(ModelPreparationResult.Failure("Settings are null."));
        }

        var language = string.IsNullOrWhiteSpace(settings.Language)
            ? DefaultLanguage
            : settings.Language.Trim();

        var isAuto = LanguageCatalog.IsAuto(language);

        var modelPack = string.IsNullOrWhiteSpace(settings.ModelPack)
            ? ResolveModelPack(language)
            : settings.ModelPack.Trim();

        var modelDir = ResolveModelDirectory(settings);

        if (!Directory.Exists(modelDir))
        {
            return Task.FromResult(ModelPreparationResult.Failure(
                $"Model directory does not exist: {modelDir}"));
        }

        if (isAuto)
        {
            var tinylidPath = Path.Combine(modelDir, "tinylid.bin.gz");
            if (!File.Exists(tinylidPath))
            {
                return Task.FromResult(ModelPreparationResult.Failure(
                    $"Auto-detect model (tinylid.bin.gz) was not found in: {modelDir}"));
            }

            return Task.FromResult(ModelPreparationResult.Success(modelDir));
        }

        return Task.FromResult(CheckLocalAvailability(modelDir, modelPack, language));
    }

    /// <summary>
    /// Resolves the model directory from settings or falls back to the folder
    /// next to the application executable.
    /// </summary>
    private static string ResolveModelDirectory(AppSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.ModelCachePath))
        {
            return settings.ModelCachePath.Trim();
        }

        return Path.Combine(AppContext.BaseDirectory, ModelsFolderName);
    }

    /// <summary>
    /// Verifies that the required model file exists in the directory.
    /// </summary>
    private static ModelPreparationResult CheckLocalAvailability(
        string modelDir,
        string modelPack,
        string language)
    {
        var candidates = new[]
        {
            Path.Combine(modelDir, $"{modelPack}.tzf"),
            Path.Combine(modelDir, $"{modelPack}.tzf.gz"),
            Path.Combine(modelDir, $"{language}.tzf"),
            Path.Combine(modelDir, $"{language}.tzf.gz")
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return ModelPreparationResult.Success(modelDir);
            }
        }

        return ModelPreparationResult.Failure(
            $"No model file found for pack '{modelPack}' or language '{language}' " +
            $"in directory: {modelDir}");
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
            "zh" => "zh",
            "ja" => "ja",
            "ko" => "ko",
            _ => language
        };
    }
}