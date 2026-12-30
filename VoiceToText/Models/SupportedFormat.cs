using System;
using System.Collections.Generic;
using System.IO;

namespace VoiceToText.Models;

/// <summary>
/// Centralized list of supported audio file extensions.
/// Used by both FilePickerHelper (dialog filter) and AudioFileValidator
/// to keep the accepted formats consistent.
/// </summary>
public static class SupportedFormat
{
    /// <summary>
    /// Audio file extensions supported by the TinyASR decoder.
    /// </summary>
    public static readonly IReadOnlyList<string> Extensions = new[]
    {
        ".mp3",
        ".wav",
        ".flac",
        ".m4a",
        ".aac",
        ".ogg",
        ".opus",
        ".aiff",
        ".aif",
        ".webm"
    };

    private static readonly HashSet<string> ExtensionSet =
        new(Extensions, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Returns true if the given file path has a supported extension.
    /// Comparison is case-insensitive.
    /// </summary>
    public static bool IsSupported(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return false;
        }

        var extension = Path.GetExtension(filePath);
        return ExtensionSet.Contains(extension);
    }
}