using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using VoiceToText.Core.Audio;
using VoiceToText.Core.Export;
using VoiceToText.Core.Transcription;
using VoiceToText.Features.RealtimeTranscription;
using VoiceToText.Infrastructure;
using VoiceToText.Models;
using VoiceToText.ViewModels;

namespace VoiceToText.Views;

public sealed partial class MainPage : Page
{
    public MainViewModel ViewModel { get; }

    public RealtimeTranscriptionViewModel RealtimeViewModel { get; }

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

        var realtimeService = new RealtimeTranscriptionService();
        RealtimeViewModel = new RealtimeTranscriptionViewModel(realtimeService);

        Sidebar.ViewModel = ViewModel;
        Sidebar.RealtimeViewModel = RealtimeViewModel;

        AudioInput.ViewModel = ViewModel;
        Editor.ViewModel = ViewModel;

        RealtimeOutput.RealtimeViewModel = RealtimeViewModel;

        Loaded += OnPageLoaded;
        Unloaded += OnPageUnloaded;
    }

    private async void OnPageLoaded(object sender, RoutedEventArgs e)
    {
        LanguageCatalog.RefreshAvailabilityStates(ModelDirectory);
        await ViewModel.LoadModelCatalogAsync();
    }

    private async void OnPageUnloaded(object sender, RoutedEventArgs e)
    {
        await RealtimeViewModel.DisposeAsync();
    }
}