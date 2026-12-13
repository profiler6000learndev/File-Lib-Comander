using System.IO;
using System.Windows;
using FileLibComander.App.Services;
using FileLibComander.Core.Models;
using FileLibComander.Core.Services;

namespace FileLibComander.App.Views;

public partial class OptionsDialog : Window
{
    private readonly TooltipSettings _settings;
    private readonly int _original;

    public OptionsDialog()
    {
        InitializeComponent();
        _settings = (TooltipSettings)Application.Current.Resources["TooltipSettings"];
        _original = _settings.DurationSeconds;
        DataContext = _settings;
    }

    // Speichern: die Einstellung bleibt für den nächsten Start erhalten.
    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            SettingsStore.Save(SettingsStore.DefaultPath, new AppSettings(_settings.DurationSeconds));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Einstellungen konnten nicht gespeichert werden: " + ex.Message,
                "Optionen", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        DialogResult = true;
    }

    // Abbrechen oder Schließen ohne OK: die vorherige Tooltip-Dauer wieder einstellen.
    protected override void OnClosed(EventArgs e)
    {
        if (DialogResult != true)
        {
            _settings.DurationSeconds = _original;
        }
        base.OnClosed(e);
    }
}
