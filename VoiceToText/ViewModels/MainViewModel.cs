using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Telegram.TinyASR;
using Telegram.TinyASR.Net;
using VoiceToText.Core.Abstractions;
using VoiceToText.Infrastructure;
using VoiceToText.Models;

namespace VoiceToText.ViewModels;

/// <summary>
/// View model for the main page.
/// Coordinates validation, transcription, language selection, and model management.
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IAudioFileValidator _validator;
    private readonly IModelManager _modelManager;
    private readonly ITranscriptionService _transcriptionService;
    private readonly ITextExportService _exportService;
    private readonly SettingsService _settingsService;
    private readonly IModelCatalogService _modelCatalogService;

    private CancellationTokenSource? _cts;

    public MainViewModel(
        IAudioFileValidator validator,
        IModelManager modelManager,
        ITranscriptionService transcriptionService,
        ITextExportService exportService,
        SettingsService settingsService,
        IModelCatalogService modelCatalogService)
    {
        _validator = validator;
        _modelManager = modelManager;
        _transcriptionService = transcriptionService;
        _exportService = exportService;
        _settingsService = settingsService;
        _modelCatalogService = modelCatalogService;

        Languages = LanguageCatalog.All;
        SelectedLanguage = LanguageCatalog.FindByCode("fa") ?? LanguageCatalog.All.First();
    }

    /// <summary>
    /// Available language options including auto-detect.
    /// </summary>
    public IReadOnlyList<LanguageOption> Languages { get; }

    /// <summary>
    /// Known model packs with their installation state.
    /// </summary>
    public ObservableCollection<ModelPackInfo> ModelPacks { get; } = new();

    [ObservableProperty]
    private string? _selectedFilePath;

    [ObservableProperty]
    private string _transcribedText = string.Empty;

    [ObservableProperty]
    private string? _statusMessage;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _hasResult;

    [ObservableProperty]
    private LanguageOption? _selectedLanguage;

    [ObservableProperty]
    private string? _detectedLanguage;

    [ObservableProperty]
    private bool _isLoadingModels;

    [ObservableProperty]
    private string? _modelInstallStatus;

    /// <summary>
    /// Called after the user picks a file from the picker.
    /// </summary>
    public async Task SetSelectedFileAsync(string? filePath)
    {
        SelectedFilePath = filePath;
        ErrorMessage = null;
        StatusMessage = null;
        TranscribedText = string.Empty;
        DetectedLanguage = null;
        HasResult = false;

        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        var validation = await _validator.ValidateAsync(filePath);
        if (!validation.IsValid)
        {
            ErrorMessage = validation.ErrorMessage;
            SelectedFilePath = null;
            return;
        }

        SelectedFilePath = validation.FullPath;
        StatusMessage = "File is ready for transcription.";
    }

    /// <summary>
    /// Loads the model catalog and refreshes installation states.
    /// </summary>
    [RelayCommand]
    public async Task LoadModelCatalogAsync()
    {
        IsLoadingModels = true;
        try
        {
            var packs = await _modelCatalogService.GetCatalogAsync();
            ModelPacks.Clear();
            foreach (var pack in packs)
            {
                ModelPacks.Add(pack);
            }
        }
        catch (Exception ex)
        {
            ModelInstallStatus = $"Failed to load model list: {ex.Message}";
        }
        finally
        {
            IsLoadingModels = false;
        }
    }

    /// <summary>
    /// Checks whether the bundled model for a language option exists locally.
    /// No download is attempted; models must be shipped with the application.
    /// </summary>
    [RelayCommand]
    private async Task DownloadLanguageModelAsync(LanguageOption? option)
    {
        if (option is null || option.IsDownloaded || option.IsDownloading)
        {
            return;
        }

        option.IsDownloading = true;
        try
        {
            await Task.Run(() =>
            {
                var pack = string.IsNullOrWhiteSpace(option.ModelPack)
                    ? option.Code
                    : option.ModelPack;

                var modelDir = Path.Combine(AppContext.BaseDirectory, "tinyasr-models");
                var modelPath = Path.Combine(modelDir, $"{pack}.tzf.gz");
                var modelPathUncompressed = Path.Combine(modelDir, $"{pack}.tzf");

                if (!File.Exists(modelPath) && !File.Exists(modelPathUncompressed))
                {
                    throw new FileNotFoundException(
                        $"Model file for '{pack}' was not found in: {modelDir}");
                }
            });

            option.IsDownloaded = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Model for {option.DisplayName} is not available: {ex.Message}";
        }
        finally
        {
            option.IsDownloading = false;
        }
    }

    /// <summary>
    /// Installs a model pack that is not yet cached locally.
    /// Kept for compatibility; in offline mode this only verifies local files.
    /// </summary>
    [RelayCommand]
    private async Task InstallModelAsync(ModelPackInfo? pack)
    {
        if (pack is null || pack.IsInstalled || IsBusy)
        {
            return;
        }

        IsBusy = true;
        ModelInstallStatus = $"Checking {pack.DisplayName}...";

        try
        {
            var success = await Task.Run(() =>
                _modelCatalogService.InstallPackAsync(pack));

            if (success)
            {
                ModelInstallStatus = $"{pack.DisplayName} installed.";
                await LoadModelCatalogAsync();
            }
            else
            {
                ModelInstallStatus = $"Failed to install {pack.DisplayName}.";
            }
        }
        catch (Exception ex)
        {
            ModelInstallStatus = $"Failed to install {pack.DisplayName}: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Runs the full transcription pipeline for the selected file.
    /// </summary>
    [RelayCommand]
    private async Task TranscribeAsync()
    {
        if (IsBusy || string.IsNullOrWhiteSpace(SelectedFilePath))
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        StatusMessage = "Preparing model...";
        DetectedLanguage = null;
        HasResult = false;

        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        try
        {
            var settings = await _settingsService.LoadAsync(ct);

            var languageCode = SelectedLanguage?.Code ?? LanguageCatalog.AutoCode;
            settings.Language = languageCode;
            settings.ModelPack = SelectedLanguage?.ModelPack;
            settings.OfflineMode = true;

            var modelResult = await _modelManager.EnsureReadyAsync(settings, ct);
            if (!modelResult.IsSuccess)
            {
                ErrorMessage = modelResult.ErrorMessage;
                StatusMessage = null;
                return;
            }

            StatusMessage = "Transcribing...";

            var result = await Task.Run(() =>
                _transcriptionService.TranscribeAsync(
                    SelectedFilePath!,
                    languageCode,
                    ct), ct);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                StatusMessage = null;
                return;
            }

            TranscribedText = result.Text;
            HasResult = !string.IsNullOrWhiteSpace(result.Text);
            DetectedLanguage = LanguageCatalog.IsAuto(languageCode)
                ? result.Language
                : languageCode;
            StatusMessage = "Transcription completed.";
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Transcription cancelled.";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unexpected error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        _cts?.Cancel();
    }

    [RelayCommand]
    private async Task SaveTxtAsync(string? destinationPath)
    {
        if (string.IsNullOrWhiteSpace(TranscribedText))
        {
            ErrorMessage = "There is no text to save.";
            return;
        }

        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var exportResult = await _exportService.ExportAsync(
                TranscribedText,
                destinationPath);

            if (!exportResult.IsSuccess)
            {
                ErrorMessage = exportResult.ErrorMessage;
                return;
            }

            StatusMessage = $"Saved to: {exportResult.SavedFilePath}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Unexpected error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}