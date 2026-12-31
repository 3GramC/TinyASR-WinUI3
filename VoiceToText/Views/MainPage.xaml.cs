using Microsoft.UI.Xaml.Controls;
using System.IO;
using VoiceToText.Core.Audio;
using VoiceToText.Core.Export;
using VoiceToText.Core.Transcription;
using VoiceToText.Infrastructure;
using VoiceToText.Models;
using VoiceToText.ViewModels;

namespace VoiceToText.Views;

public sealed partial class MainPage : Page
{
    public MainViewModel ViewModel { get; }

    private static string ModelDirectory =>
        Path.Combine(System.AppContext.BaseDirectory, "tinyasr-models");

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

        Sidebar.ViewModel = ViewModel;
        AudioInput.ViewModel = ViewModel;
        Editor.ViewModel = ViewModel;

        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        LanguageCatalog.RefreshAvailabilityStates(ModelDirectory);
        await ViewModel.LoadModelCatalogAsync();
    }
}