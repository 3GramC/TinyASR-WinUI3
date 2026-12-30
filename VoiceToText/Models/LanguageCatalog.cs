using System;
using System.Collections.Generic;

namespace VoiceToText.Models;

/// <summary>
/// Centralized list of language options available in the UI.
/// </summary>
public static class LanguageCatalog
{
    /// <summary>
    /// Special code that enables automatic language detection.
    /// </summary>
    public const string AutoCode = "auto";

    /// <summary>
    /// All selectable language options, including auto-detect.
    /// </summary>
    public static IReadOnlyList<LanguageOption> All { get; } = new[]
    {
        new LanguageOption { Code = AutoCode, DisplayName = "Auto-detect" },
        new LanguageOption { Code = "fa", DisplayName = "Persian (فارسی)" },
        new LanguageOption { Code = "en", DisplayName = "English" },
        new LanguageOption { Code = "ar", DisplayName = "Arabic (العربية)" },
        new LanguageOption { Code = "ru", DisplayName = "Russian (Русский)" },
        new LanguageOption { Code = "de", DisplayName = "German (Deutsch)" },
        new LanguageOption { Code = "fr", DisplayName = "French (Français)" },
        new LanguageOption { Code = "es", DisplayName = "Spanish (Español)" },
        new LanguageOption { Code = "it", DisplayName = "Italian (Italiano)" },
        new LanguageOption { Code = "pt", DisplayName = "Portuguese (Português)" },
        new LanguageOption { Code = "tr", DisplayName = "Turkish (Türkçe)" },
        new LanguageOption { Code = "zh", DisplayName = "Chinese (中文)" },
        new LanguageOption { Code = "ja", DisplayName = "Japanese (日本語)" },
        new LanguageOption { Code = "ko", DisplayName = "Korean (한국어)" }
    };

    /// <summary>
    /// Returns true if the given code represents automatic language detection.
    /// </summary>
    public static bool IsAuto(string? code)
    {
        return string.Equals(code, AutoCode, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Finds a language option by its code, or returns null when not found.
    /// </summary>
    public static LanguageOption? FindByCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        foreach (var option in All)
        {
            if (string.Equals(option.Code, code, StringComparison.OrdinalIgnoreCase))
            {
                return option;
            }
        }

        return null;
    }
}