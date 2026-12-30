using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VoiceToText.Core.Abstractions;
using VoiceToText.Infrastructure;
using VoiceToText.Models;

namespace VoiceToText.ViewModels;

/// <summary>
/// View model for the main page.
/// Coordinates validation, transcription, and TXT export.
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IAudioFileValidator _validator;
    private readonly IModelManager _modelManager;
    private readonly ITranscriptionService _transcriptionService;
    private readonly ITextExportService _exportService;
    private readonly SettingsService _settingsService;

    private CancellationTokenSource? _cts;

    public MainViewModel(
        IAudioFileValidator validator,
        IModelManager modelManager,
        ITranscriptionService transcriptionService,
        ITextExportService exportService,
        SettingsService settingsService)
    {
        _validator = validator;
        _modelManager = modelManager;
        _transcriptionService = transcriptionService;
        _exportService = exportService;
        _settingsService = settingsService;
    }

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

    /// <summary>
    /// Called after the user picks a file from the picker.
    /// </summary>
    public async Task SetSelectedFileAsync(string? filePath)
    {
        SelectedFilePath = filePath;
        ErrorMessage = null;
        StatusMessage = null;
        TranscribedText = string.Empty;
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
        HasResult = false;

        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        try
        {
            var settings = await _settingsService.LoadAsync(ct);

            var modelResult = await _modelManager.EnsureReadyAsync(settings, ct);
            if (!modelResult.IsSuccess)
            {
                ErrorMessage = modelResult.ErrorMessage;
                StatusMessage = null;
                return;
            }

            StatusMessage = "Transcribing...";

            var result = await _transcriptionService.TranscribeAsync(
                SelectedFilePath!,
                settings.Language,
                ct);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                StatusMessage = null;
                return;
            }

            TranscribedText = result.Text;
            HasResult = !string.IsNullOrWhiteSpace(result.Text);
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