using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Core.Abstractions;
using VoiceToText.Models;

namespace VoiceToText.Core.Audio;

/// <summary>
/// Default implementation of <see cref="IAudioFileValidator"/>.
/// Validates that a candidate file exists, has a supported audio extension,
/// is readable, and has a non-zero size.
/// </summary>
public sealed class AudioFileValidator : IAudioFileValidator
{
    private const long MinFileSizeBytes = 1;

    /// <inheritdoc />
    public Task<AudioValidationResult> ValidateAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(filePath))
        {
            return Task.FromResult(
                AudioValidationResult.Invalid("File path is empty."));
        }

        string fullPath;
        try
        {
            fullPath = Path.GetFullPath(filePath);
        }
        catch (Exception ex)
        {
            return Task.FromResult(
                AudioValidationResult.Invalid($"Invalid file path: {ex.Message}"));
        }

        if (!File.Exists(fullPath))
        {
            return Task.FromResult(
                AudioValidationResult.Invalid("File does not exist."));
        }

        if (!SupportedFormat.IsSupported(fullPath))
        {
            return Task.FromResult(
                AudioValidationResult.Invalid(
                    "Unsupported audio format. Supported formats: " +
                    string.Join(", ", SupportedFormat.Extensions)));
        }

        FileInfo info;
        try
        {
            info = new FileInfo(fullPath);
        }
        catch (Exception ex)
        {
            return Task.FromResult(
                AudioValidationResult.Invalid($"Cannot access file: {ex.Message}"));
        }

        if (info.Length < MinFileSizeBytes)
        {
            return Task.FromResult(
                AudioValidationResult.Invalid("File is empty."));
        }

        try
        {
            using var stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);
        }
        catch (Exception ex)
        {
            return Task.FromResult(
                AudioValidationResult.Invalid($"File is not readable: {ex.Message}"));
        }

        return Task.FromResult(AudioValidationResult.Valid(fullPath));
    }
}