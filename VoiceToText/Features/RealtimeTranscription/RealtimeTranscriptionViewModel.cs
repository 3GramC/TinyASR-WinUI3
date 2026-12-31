using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VoiceToText.Models;
using VoiceToText.ViewModels;

namespace VoiceToText.Features.RealtimeTranscription;

/// <summary>
/// View model for the realtime (streaming) transcription feature.
/// Manages the session lifecycle and exposes live/committed text to the UI.
/// </summary>
public partial class RealtimeTranscriptionViewModel : ViewModelBase, IAsyncDisposable
{
    private readonly IRealtimeTranscriptionService _service;

    public RealtimeTranscriptionViewModel(IRealtimeTranscriptionService service)
    {
        _service = service;
        _service.UpdateReceived += OnUpdateReceived;
        _service.StateChanged += OnStateChanged;

        Languages = LanguageCatalog.All;
        SelectedLanguage = LanguageCatalog.FindByCode(LanguageCatalog.AutoCode)
            ?? LanguageCatalog.All.First();
    }

    /// <summary>
    /// Available language options including auto-detect.
    /// </summary>
    public IReadOnlyList<LanguageOption> Languages { get; }

    [ObservableProperty]
    private LanguageOption? _selectedLanguage;

    [ObservableProperty]
    private string _liveText = string.Empty;

    [ObservableProperty]
    private string _committedText = string.Empty;

    [ObservableProperty]
    private string? _statusMessage;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isListening;

    [ObservableProperty]
    private bool _isTranscribing;

    [ObservableProperty]
    private RealtimeTranscriptionState _state = RealtimeTranscriptionState.Idle;

    [ObservableProperty]
    private string? _detectedLanguage;

    /// <summary>
    /// Combined text for display: committed text followed by the live partial text.
    /// </summary>
    public string DisplayText =>
        string.IsNullOrEmpty(LiveText)
            ? CommittedText
            : string.IsNullOrEmpty(CommittedText)
                ? LiveText
                : $"{CommittedText} {LiveText}";

    partial void OnLiveTextChanged(string value) => OnPropertyChanged(nameof(DisplayText));
    partial void OnCommittedTextChanged(string value) => OnPropertyChanged(nameof(DisplayText));

    /// <summary>
    /// Starts a realtime transcription session.
    /// </summary>
    [RelayCommand]
    private async Task StartAsync()
    {
        if (IsListening || IsTranscribing)
        {
            return;
        }

        ErrorMessage = null;
        LiveText = string.Empty;
        CommittedText = string.Empty;
        DetectedLanguage = null;
        StatusMessage = "Starting...";

        var options = new RealtimeTranscriptionOptions
        {
            Language = SelectedLanguage?.Code ?? LanguageCatalog.AutoCode,
            ModelPack = SelectedLanguage?.ModelPack
        };

        await _service.StartAsync(options);
    }

    /// <summary>
    /// Stops the current realtime transcription session.
    /// </summary>
    [RelayCommand]
    private async Task StopAsync()
    {
        if (!IsListening && !IsTranscribing)
        {
            return;
        }

        StatusMessage = "Stopping...";
        await _service.StopAsync();
    }

    private void OnUpdateReceived(object? sender, RealtimeTranscriptionResult result)
    {
        switch (result.Kind)
        {
            case RealtimeUpdateKind.Partial:
                LiveText = result.Text;
                break;

            case RealtimeUpdateKind.Commit:
                AppendCommitted(result.Text);
                LiveText = string.Empty;
                if (!string.IsNullOrWhiteSpace(result.Language))
                {
                    DetectedLanguage = result.Language;
                }
                break;

            case RealtimeUpdateKind.Replace:
                CommittedText = result.Text;
                LiveText = string.Empty;
                break;

            case RealtimeUpdateKind.Error:
                ErrorMessage = result.ErrorMessage;
                StatusMessage = null;
                break;
        }
    }

    private void AppendCommitted(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        CommittedText = string.IsNullOrEmpty(CommittedText)
            ? text
            : $"{CommittedText} {text}";
    }

    private void OnStateChanged(object? sender, RealtimeTranscriptionState state)
    {
        State = state;
        IsListening = state == RealtimeTranscriptionState.Listening;
        IsTranscribing = state == RealtimeTranscriptionState.Transcribing;

        StatusMessage = state switch
        {
            RealtimeTranscriptionState.Idle => "Ready",
            RealtimeTranscriptionState.Listening => "Listening...",
            RealtimeTranscriptionState.Transcribing => "Transcribing...",
            RealtimeTranscriptionState.Stopped => "Stopped",
            RealtimeTranscriptionState.Error => "Error",
            _ => StatusMessage
        };
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        _service.UpdateReceived -= OnUpdateReceived;
        _service.StateChanged -= OnStateChanged;
        await _service.DisposeAsync();
    }
}