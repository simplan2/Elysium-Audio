using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using ElysiumAudio.Localization;
using System;

namespace ElysiumAudio;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        RefreshTitle();
        KeyDown += OnKeyDown;
        LocalizationManager.Instance.LanguageChanged += OnLanguageChanged;
        Closed += (_, _) => LocalizationManager.Instance.LanguageChanged -= OnLanguageChanged;
    }

    // Window.Title no admite binding, así que se actualiza a mano.
    private void RefreshTitle() => Title = LocalizationManager.Instance.Get("AboutTitle");

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshTitle();

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
