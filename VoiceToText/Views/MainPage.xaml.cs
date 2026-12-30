using System;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using VoiceToText.Core.Audio;
using VoiceToText.Core.Export;
using VoiceToText.Core.Transcription;
using VoiceToText.Infrastructure;
using VoiceToText.Models;
using VoiceToText.ViewModels;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace VoiceToText.Views;

/// <summary>
/// Main page code-behind.
/// Wires UI events to MainViewModel and handles file dialogs.
/// </summary>
public sealed partial class MainPage : Page
{
    public MainViewModel ViewModel { get; }

    private static string ModelDirectory =>
        Path.Combine(AppContext.BaseDirectory, "tinyasr-models");

    public MainPage()
    {
        InitializeComponent();

        var validator = new AudioFileValidator();
        var modelManager = new ModelManager();
        var transcriptionService = new TinyAsrTranscriptionService();
        var exportService = new TxtExportService();
        var settingsService = new SettingsService();
        var modelCatalogService = new ModelCatalogService(ModelDirectory);

        ViewModel = new MainViewModel(
            validator,
            modelManager,
            transcriptionService,
            exportService,
            settingsService,
            modelCatalogService);

        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object sender, RoutedEventArgs e)
    {
        // Refresh bundled model availability in the UI.
        LanguageCatalog.RefreshDownloadStates(ModelDirectory);

        await ViewModel.LoadModelCatalogAsync();
    }

    /// <summary>
    /// Opens the file picker and forwards the selected path to the ViewModel.
    /// </summary>
    private async void OnChooseFileClick(object sender, RoutedEventArgs e)
    {
        var window = App.MainWindow;
        if (window is null)
        {
            return;
        }

        var path = await FilePickerHelper.PickAudioFileAsync(window);
        await ViewModel.SetSelectedFileAsync(path);
    }

    /// <summary>
    /// Allows dropping files onto the drop area.
    /// </summary>
    private void OnFileDragOver(object sender, DragEventArgs e)
    {
        e.AcceptedOperation = DataPackageOperation.Copy;
    }

    /// <summary>
    /// Handles a dropped file and forwards its path to the ViewModel.
    /// </summary>
    private async void OnFileDrop(object sender, DragEventArgs e)
    {
        if (!e.DataView.Contains(StandardDataFormats.StorageItems))
        {
            return;
        }

        var items = await e.DataView.GetStorageItemsAsync();
        if (items.Count == 0 || items[0] is not StorageFile file)
        {
            return;
        }

        await ViewModel.SetSelectedFileAsync(file.Path);
    }

    /// <summary>
    /// Opens a save dialog and exports the recognized text as a .txt file.
    /// </summary>
    private async void OnSaveTxtClick(object sender, SplitButtonClickEventArgs e)
    {
        var window = App.MainWindow;
        if (window is null)
        {
            return;
        }

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = "transcription"
        };
        picker.FileTypeChoices.Add("Plain Text", new[] { ".txt" });

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null)
        {
            return;
        }

        await ViewModel.SaveTxtCommand.ExecuteAsync(file.Path);
    }
}