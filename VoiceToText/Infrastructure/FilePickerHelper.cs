using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Windows.Storage.Pickers;
using VoiceToText.Models;

namespace VoiceToText.Infrastructure;

/// <summary>
/// Helper for opening a file picker filtered to supported audio formats.
/// </summary>
public static class FilePickerHelper
{
    /// <summary>
    /// Opens a file picker dialog and returns the selected file path,
    /// or null if the user cancels.
    /// </summary>
    /// <param name="window">The window that owns the picker.</param>
    public static async Task<string?> PickAudioFileAsync(Window window)
    {
        if (window is null)
        {
            throw new ArgumentNullException(nameof(window));
        }

        var picker = new FileOpenPicker
        {
            SuggestedStartLocation = PickerLocationId.MusicLibrary,
            ViewMode = PickerViewMode.List
        };

        foreach (var extension in SupportedFormat.Extensions)
        {
            picker.FileTypeFilter.Add(extension);
        }

        // WinUI 3 requires associating the picker with a window handle.
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        var file = await picker.PickSingleFileAsync();
        return file?.Path;
    }
}