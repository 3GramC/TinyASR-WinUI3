using System;
using System.Collections.Generic;
using System.IO;

namespace VoiceToText.Models;

public static class LanguageCatalog
{
    public const string AutoCode = "auto";

    public static IReadOnlyList<LanguageOption> All { get; } = new[]
    {
        new LanguageOption { Code = AutoCode, DisplayName = "Auto-detect", ModelPack = AutoCode },
        new LanguageOption { Code = "fa", DisplayName = "Persian (فارسی)", ModelPack = "en-fa" },
        new LanguageOption { Code = "en", DisplayName = "English", ModelPack = "en-fa" },
        new LanguageOption { Code = "ar", DisplayName = "Arabic (العربية)", ModelPack = "ar" },
        new LanguageOption { Code = "ru", DisplayName = "Russian (Русский)", ModelPack = "en-ru-uk" },
        new LanguageOption { Code = "de", DisplayName = "German (Deutsch)", ModelPack = "fr-de" },
        new LanguageOption { Code = "fr", DisplayName = "French (Français)", ModelPack = "fr-de" },
        new LanguageOption { Code = "es", DisplayName = "Spanish (Español)", ModelPack = "en-es-it-pt" },
        new LanguageOption { Code = "it", DisplayName = "Italian (Italiano)", ModelPack = "en-es-it-pt" },
        new LanguageOption { Code = "pt", DisplayName = "Portuguese (Português)", ModelPack = "en-es-it-pt" },
        new LanguageOption { Code = "tr", DisplayName = "Turkish (Türkçe)", ModelPack = "tr-az" },
        new LanguageOption { Code = "zh", DisplayName = "Chinese (中文)", ModelPack = "zh" },
        new LanguageOption { Code = "ja", DisplayName = "Japanese (日本語)", ModelPack = "ja" },
        new LanguageOption { Code = "ko", DisplayName = "Korean (한국어)", ModelPack = "ko" }
    };

    public static bool IsAuto(string? code) =>
        string.Equals(code, AutoCode, StringComparison.OrdinalIgnoreCase);

    public static LanguageOption? FindByCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        foreach (var o in All)
            if (string.Equals(o.Code, code, StringComparison.OrdinalIgnoreCase))
                return o;
        return null;
    }

    public static void RefreshDownloadStates(string cachePath)
    {
        if (string.IsNullOrWhiteSpace(cachePath)) return;

        foreach (var option in All)
        {
            if (IsAuto(option.Code))
            {
                option.IsDownloaded = true;
                continue;
            }

            var pack = string.IsNullOrWhiteSpace(option.ModelPack)
                ? option.Code
                : option.ModelPack;

            option.IsDownloaded = HasModelFile(cachePath, pack);
        }
    }

    private static bool HasModelFile(string cachePath, string pack)
    {
        if (!Directory.Exists(cachePath)) return false;

        var candidates = new[]
        {
            $"{pack}.tzf",
            $"{pack}.tzf.gz"
        };

        foreach (var fileName in candidates)
            if (File.Exists(Path.Combine(cachePath, fileName)))
                return true;

        return false;
    }
}