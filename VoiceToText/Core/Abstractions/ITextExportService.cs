using System.Threading;
using System.Threading.Tasks;
using VoiceToText.Models;

namespace VoiceToText.Core.Abstractions;

/// <summary>
/// Contract for saving recognized text into a plain-text (.txt) file.
/// Implementations live in Core/Export and must not depend on UI or ViewModels.
/// </summary>
public interface ITextExportService
{
    /// <summary>
    /// Writes the given text to a .txt file using UTF-8 encoding.
    /// Expected failures (e.g. invalid path, access denied) should be returned
    /// as an unsuccessful result, not thrown.
    /// </summary>
    /// <param name="text">The text content to save.</param>
    /// <param name="destinationPath">
    /// Full destination path. If the path does not end with ".txt",
    /// the implementation should append it.
    /// </param>
    /// <param name="cancellationToken">Cancels the export operation.</param>
    /// <returns>
    /// A <see cref="TextExportResult"/> describing success or failure.
    /// </returns>
    Task<TextExportResult> ExportAsync(
        string text,
        string destinationPath,
        CancellationToken cancellationToken = default);
}