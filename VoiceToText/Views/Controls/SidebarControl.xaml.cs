using Microsoft.UI.Xaml.Controls;
using VoiceToText.ViewModels;

namespace VoiceToText.Views.Controls;

/// <summary>
/// Sidebar containing language selection, microphone button, and settings.
/// </summary>
public sealed partial class SidebarControl : UserControl
{
    public MainViewModel ViewModel { get; set; } = null!;

    public SidebarControl()
    {
        InitializeComponent();
    }
}