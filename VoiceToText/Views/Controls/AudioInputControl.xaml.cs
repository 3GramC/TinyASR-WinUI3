using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using VoiceToText.Infrastructure;
using VoiceToText.ViewModels;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;

namespace VoiceToText.Views.Controls;

/// <summary>
/// Audio input area with drag-and-drop and file/transcribe actions.
/// </summary>
public sealed partial class AudioInputControl : UserControl
{
    public MainViewModel ViewModel { get; set; } = null!;

    public AudioInputControl()
    {
        InitializeComponent();
    }

    private async void OnChooseFileClick(object sender, RoutedEventArgs e)
    {
        var window = App.MainWindow;
        if (window is null) return;

        var path = await FilePickerHelper.PickAudioFileAsync(window);
        await ViewModel.SetSelectedFileAsync(path);
    }

    private void OnFileDragOver(object sender, DragEventArgs e)
    {
        e.AcceptedOperation = DataPackageOperation.Copy;
    }

    private async void OnFileDrop(object sender, DragEventArgs e)
    {
        if (!e.DataView.Contains(StandardDataFormats.StorageItems)) return;

        var items = await e.DataView.GetStorageItemsAsync();
        if (items.Count == 0 || items[0] is not StorageFile file) return;

        await ViewModel.SetSelectedFileAsync(file.Path);
    }
}