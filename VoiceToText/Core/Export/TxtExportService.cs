using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Core.Abstractions;
using VoiceToText.Models;

namespace VoiceToText.Core.Export;

/// <summary>
/// Default implementation of <see cref="ITextExportService"/>.
/// Writes recognized text to a .txt file using UTF-8 encoding.
/// </summary>
public sealed class TxtExportService : ITextExportService
{
    private static readonly Encoding Utf8WithBom =
        new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

    /// <inheritdoc />
    public async Task<TextExportResult> ExportAsync(
        string text,
        string destinationPath,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            return TextExportResult.Failure("Destination path is empty.");
        }

        var fullPath = EnsureTxtExtension(destinationPath);

        try
        {
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                return TextExportResult.Failure(
                    $"Destination directory does not exist: {directory}");
            }

            await using var stream = new FileStream(
                fullPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                useAsync: true);

            await using var writer = new StreamWriter(stream, Utf8WithBom);
            await writer.WriteAsync(text ?? string.Empty);
            await writer.FlushAsync();

            return TextExportResult.Success(fullPath);
        }
        catch (Exception ex)
        {
            return TextExportResult.Failure($"Failed to write file: {ex.Message}");
        }
    }

    /// <summary>
    /// Ensures the destination path ends with ".txt".
    /// </summary>
    private static string EnsureTxtExtension(string path)
    {
        return path.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
            ? path
            : path + ".txt";
    }
}