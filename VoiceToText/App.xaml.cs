using System;
using Microsoft.UI.Xaml;
using VoiceToText.Views;

namespace VoiceToText;

/// <summary>
/// Application entry point.
/// Holds a static reference to the main window for picker initialization.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// The main application window. Used by pickers to obtain a window handle.
    /// </summary>
    public static Window? MainWindow { get; private set; }

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new MainWindow();
        MainWindow.Activate();
    }
}