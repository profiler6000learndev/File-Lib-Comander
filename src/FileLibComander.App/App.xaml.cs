using System.Windows;
using FileLibComander.App.Services;
using FileLibComander.Core.Services;

namespace FileLibComander.App;

public partial class App : Application
{
    // Gespeicherte Einstellungen (Tooltip-Dauer) laden, bevor das Hauptfenster erscheint.
    protected override void OnStartup(StartupEventArgs e)
    {
        var settings = SettingsStore.Load(SettingsStore.DefaultPath);
        ((TooltipSettings)Resources["TooltipSettings"]).DurationSeconds = settings.TooltipDurationSeconds;
        base.OnStartup(e);
    }
}
