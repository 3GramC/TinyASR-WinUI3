using System.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using VoiceToText.Features.RealtimeTranscription;
using VoiceToText.ViewModels;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage.Pickers;

namespace VoiceToText.Views.Controls;

/// <summary>
/// Editor area for displaying and exporting transcription results.
/// Shows file transcription text normally, and switches to realtime text
/// while a realtime session is active or has produced text.
/// </summary>
public sealed partial class TranscriptionEditorControl : UserControl, INotifyPropertyChanged
{
    private MainViewModel? _viewModel;
    private RealtimeTranscriptionViewModel? _realtimeViewModel;

    public MainViewModel ViewModel
    {
        get => _viewModel!;
        set
        {
            if (_viewModel is not null)
            {
                _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
            }

            _viewModel = value;

            if (_viewModel is not null)
            {
                _viewModel.PropertyChanged += OnViewModelPropertyChanged;
            }

            OnPropertyChanged(nameof(DisplayText));
        }
    }

    public RealtimeTranscriptionViewModel RealtimeViewModel
    {
        get => _realtimeViewModel!;
        set
        {
            if (_realtimeViewModel is not null)
            {
                _realtimeViewModel.PropertyChanged -= OnViewModelPropertyChanged;
            }

            _realtimeViewModel = value;

            if (_realtimeViewModel is not null)
            {
                _realtimeViewModel.PropertyChanged += OnViewModelPropertyChanged;
            }

            OnPropertyChanged(nameof(DisplayText));
        }
    }

    /// <summary>
    /// Text currently shown in the editor:
    /// realtime display text while a realtime session is active or has produced text,
    /// otherwise the file transcription text.
    /// </summary>
    public string DisplayText
    {
        get
        {
            if (_realtimeViewModel is not null &&
                (_realtimeViewModel.IsListening
                 || _realtimeViewModel.IsTranscribing
                 || _realtimeViewModel.HasRealtimeText))
            {
                return _realtimeViewModel.DisplayText;
            }

            return _viewModel?.TranscribedText ?? string.Empty;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public TranscriptionEditorControl()
    {
        InitializeComponent();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(MainViewModel.TranscribedText)
            or nameof(RealtimeTranscriptionViewModel.DisplayText)
            or nameof(RealtimeTranscriptionViewModel.IsListening)
            or nameof(RealtimeTranscriptionViewModel.IsTranscribing)
            or nameof(RealtimeTranscriptionViewModel.HasRealtimeText))
        {
            OnPropertyChanged(nameof(DisplayText));
        }
    }

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private void OnCopyClick(object sender, RoutedEventArgs e)
    {
        var text = DisplayText;
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var dataPackage = new DataPackage();
        dataPackage.SetText(text);
        Clipboard.SetContent(dataPackage);
    }

    private async void OnSaveTxtClick(object sender, SplitButtonClickEventArgs e)
    {
        var window = App.MainWindow;
        if (window is null) return;

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = "transcription"
        };
        picker.FileTypeChoices.Add("Plain Text", new[] { ".txt" });

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null) return;

        await ViewModel.SaveTxtCommand.ExecuteAsync(file.Path);
    }
}