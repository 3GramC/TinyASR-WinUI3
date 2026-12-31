using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using VoiceToText.Models;
using VoiceToText.ViewModels;

namespace VoiceToText.Features.RealtimeTranscription;

public partial class RealtimeTranscriptionViewModel : ViewModelBase, IAsyncDisposable
{
    private readonly IRealtimeTranscriptionService _service;
    private readonly DispatcherQueue _dispatcherQueue;

    public RealtimeTranscriptionViewModel(IRealtimeTranscriptionService service)
    {
        _service = service;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread()
            ?? throw new InvalidOperationException("RealtimeTranscriptionViewModel must be created on the UI thread.");

        _service.UpdateReceived += OnUpdateReceived;
        _service.StateChanged += OnStateChanged;

        Languages = LanguageCatalog.All;
        SelectedLanguage = LanguageCatalog.FindByCode(LanguageCatalog.AutoCode)
            ?? LanguageCatalog.All.First();
    }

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

    /// <summary>
    /// True when the current (or last) realtime session has produced text.
    /// Keeps the realtime text visible after Stop until a new session starts.
    /// </summary>
    [ObservableProperty]
    private bool _hasRealtimeText;

    [ObservableProperty]
    private RealtimeTranscriptionState _state = RealtimeTranscriptionState.Idle;

    [ObservableProperty]
    private string? _detectedLanguage;

    public string DisplayText =>
        string.IsNullOrEmpty(LiveText)
            ? CommittedText
            : string.IsNullOrEmpty(CommittedText)
                ? LiveText
                : $"{CommittedText} {LiveText}";

    partial void OnLiveTextChanged(string value) => OnPropertyChanged(nameof(DisplayText));
    partial void OnCommittedTextChanged(string value) => OnPropertyChanged(nameof(DisplayText));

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
        HasRealtimeText = false;
        StatusMessage = "Starting...";

        var options = new RealtimeTranscriptionOptions
        {
            Language = SelectedLanguage?.Code ?? LanguageCatalog.AutoCode,
            ModelPack = SelectedLanguage?.ModelPack
        };

        Debug.WriteLine($"[VM] Start command: lang={options.Language}, pack={options.ModelPack}");
        await _service.StartAsync(options);
    }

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
        Debug.WriteLine($"[VM] UpdateReceived: Kind={result.Kind}, Text='{result.Text}', Error='{result.ErrorMessage}'");

        _dispatcherQueue.TryEnqueue(() =>
        {
            switch (result.Kind)
            {
                case RealtimeUpdateKind.Partial:
                    LiveText = result.Text;
                    HasRealtimeText = true;
                    break;

                case RealtimeUpdateKind.Commit:
                    AppendCommitted(result.Text);
                    LiveText = string.Empty;
                    HasRealtimeText = true;
                    if (!string.IsNullOrWhiteSpace(result.Language))
                    {
                        DetectedLanguage = result.Language;
                    }
                    break;

                case RealtimeUpdateKind.Replace:
                    CommittedText = result.Text;
                    LiveText = string.Empty;
                    HasRealtimeText = true;
                    break;

                case RealtimeUpdateKind.Error:
                    ErrorMessage = result.ErrorMessage;
                    StatusMessage = null;
                    break;
            }
        });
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
        Debug.WriteLine($"[VM] StateChanged: {state}");

        _dispatcherQueue.TryEnqueue(() =>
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
        });
    }

    public async ValueTask DisposeAsync()
    {
        _service.UpdateReceived -= OnUpdateReceived;
        _service.StateChanged -= OnStateChanged;
        await _service.DisposeAsync();
    }
}