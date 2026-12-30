using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Telegram.TinyASR;
using Telegram.TinyASR.Net;
using VoiceToText.Core.Abstractions;
using VoiceToText.Models;

namespace VoiceToText.Core.Transcription;

/// <summary>
/// Default implementation of <see cref="IModelCatalogService"/>.
/// Checks the local cache for installed packs and triggers downloads via TinyASR.
/// </summary>
public sealed class ModelCatalogService : IModelCatalogService
{
    private readonly string _cacheDirectory;

    // Known packs from TinyASR documentation.
    private static readonly ModelPackInfo[] KnownPacks =
    {
        new() { PackId = "en-fa", DisplayName = "English + Persian", Languages = "en, fa", SizeMb = 38.9 },
        new() { PackId = "fa", DisplayName = "Persian", Languages = "fa", SizeMb = 35.8 },
        new() { PackId = "en-ru-uk", DisplayName = "English + Russian + Ukrainian", Languages = "en, ru, uk", SizeMb = 42.7 },
        new() { PackId = "en-es-it-pt", DisplayName = "English + Spanish + Italian + Portuguese", Languages = "en, es, it, pt", SizeMb = 41.3 },
        new() { PackId = "fr-de", DisplayName = "French + German", Languages = "fr, de", SizeMb = 41.4 },
        new() { PackId = "ar", DisplayName = "Arabic", Languages = "ar", SizeMb = 52.7 },
        new() { PackId = "zh", DisplayName = "Chinese", Languages = "zh", SizeMb = 55.0 },
        new() { PackId = "ja", DisplayName = "Japanese", Languages = "ja", SizeMb = 38.8 },
        new() { PackId = "ko", DisplayName = "Korean", Languages = "ko", SizeMb = 37.8 },
        new() { PackId = "tr-az", DisplayName = "Turkish + Azerbaijani", Languages = "tr, az", SizeMb = 41.4 },
        new() { PackId = "hi-mr-ur", DisplayName = "Hindi + Marathi + Urdu", Languages = "hi, mr, ur", SizeMb = 47.7 },
        new() { PackId = "id-ms", DisplayName = "Indonesian + Malay", Languages = "id, ms", SizeMb = 41.4 },
        new() { PackId = "pl-cs-sk", DisplayName = "Polish + Czech + Slovak", Languages = "pl, cs, sk", SizeMb = 44.3 },
        new() { PackId = "uz", DisplayName = "Uzbek", Languages = "uz", SizeMb = 43.7 },
        new() { PackId = "en-km", DisplayName = "English + Khmer", Languages = "en, km", SizeMb = 38.9 }
    };

    public ModelCatalogService(string? cacheDirectory = null)
    {
        _cacheDirectory = string.IsNullOrWhiteSpace(cacheDirectory)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VoiceToText", "tinyasr-models")
            : cacheDirectory;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<ModelPackInfo>> GetCatalogAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = new List<ModelPackInfo>();
        foreach (var pack in KnownPacks)
        {
            var filePath = Path.Combine(_cacheDirectory, pack.FileName);
            var installed = File.Exists(filePath);

            result.Add(new ModelPackInfo
            {
                PackId = pack.PackId,
                DisplayName = pack.DisplayName,
                Languages = pack.Languages,
                SizeMb = pack.SizeMb,
                IsInstalled = installed
            });
        }

        return Task.FromResult<IReadOnlyList<ModelPackInfo>>(result);
    }

    /// <inheritdoc />
    public async Task<bool> InstallPackAsync(
        ModelPackInfo pack,
        CancellationToken cancellationToken = default)
    {
        if (pack is null)
        {
            return false;
        }

        try
        {
            // Trigger the library to download the pack by creating a recognizer
            // configured for that pack. The library downloads missing files
            // automatically unless AutoDownloadModels is false.
            var options = new TinyAsrOptions
            {
                ModelPack = pack.PackId,
                Language = pack.PackId.Split('-')[0], // First language as default
                AutoDownloadModels = true
            };

            using var recognizer = await TinyAsrRecognizer.CreateAsync(options);
            // If creation succeeds, the model is now cached.
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}