using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using ElysiumAudio.Localization;
using System;

namespace ElysiumAudio.Views
{
    // Diálogo de confirmación al cerrar la app durante un procesamiento.
    // Close(false) = seguir procesando (No), Close(true) = cancelar y salir (Sí).
    public partial class ConfirmExitWindow : Window
    {
        public ConfirmExitWindow()
        {
            InitializeComponent();
            RefreshTitle();
            KeyDown += OnKeyDown;
            LocalizationManager.Instance.LanguageChanged += OnLanguageChanged;
            Closed += (_, _) => LocalizationManager.Instance.LanguageChanged -= OnLanguageChanged;
        }

        // Window.Title no admite binding, así que se actualiza a mano.
        private void RefreshTitle() => Title = LocalizationManager.Instance.Get("ConfirmExitTitle");

        private void OnLanguageChanged(object? sender, EventArgs e) => RefreshTitle();

        // Escape equivale a la opción segura: seguir procesando.
        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close(false);
            }
        }

        private void OnContinueClick(object? sender, RoutedEventArgs e) => Close(false);

        private void OnExitClick(object? sender, RoutedEventArgs e) => Close(true);
    }
}
