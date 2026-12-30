using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace VoiceToText.Infrastructure;

/// <summary>
/// Converts a bool to Visibility with inverted logic.
/// True -> Collapsed, False -> Visible.
/// Useful for showing an "Install" button only when a model is not installed.
/// </summary>
public sealed class InverseBoolToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Converts a bool value to a Visibility value.
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return value is bool b && !b ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// Converts a Visibility value back to a bool.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        return value is Visibility v && v == Visibility.Collapsed;
    }
}