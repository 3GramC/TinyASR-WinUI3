using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using VoiceToText.Features.RealtimeTranscription;
using VoiceToText.ViewModels;

namespace VoiceToText.Views.Controls;

public sealed partial class SidebarControl : UserControl
{
    public MainViewModel ViewModel { get; set; } = null!;

    public RealtimeTranscriptionViewModel RealtimeViewModel { get; set; } = null!;

    public SidebarControl()
    {
        InitializeComponent();
    }

    private async void OnMicrophoneClick(object sender, RoutedEventArgs e)
    {
        Debug.WriteLine("[UI] Microphone clicked");

        if (RealtimeViewModel is null)
        {
            Debug.WriteLine("[UI] RealtimeViewModel is null");
            return;
        }

        if (RealtimeViewModel.IsListening || RealtimeViewModel.IsTranscribing)
        {
            Debug.WriteLine("[UI] Stopping realtime");
            await RealtimeViewModel.StopCommand.ExecuteAsync(null);
        }
        else
        {
            Debug.WriteLine("[UI] Starting realtime");
            await RealtimeViewModel.StartCommand.ExecuteAsync(null);
        }
    }
}