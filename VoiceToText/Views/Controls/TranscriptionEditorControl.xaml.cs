using Microsoft.UI.Xaml.Controls;
using VoiceToText.ViewModels;
using Windows.Storage.Pickers;

namespace VoiceToText.Views.Controls;

/// <summary>
/// Editor area for displaying and exporting the transcription result.
/// </summary>
public sealed partial class TranscriptionEditorControl : UserControl
{
    public MainViewModel ViewModel { get; set; } = null!;

    public TranscriptionEditorControl()
    {
        InitializeComponent();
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