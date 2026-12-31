using Microsoft.UI.Xaml.Controls;
using VoiceToText.Features.RealtimeTranscription;

namespace VoiceToText.Views.Controls;

public sealed partial class RealtimeOutputControl : UserControl
{
    public RealtimeTranscriptionViewModel RealtimeViewModel { get; set; } = null!;

    public RealtimeOutputControl()
    {
        InitializeComponent();
    }
}