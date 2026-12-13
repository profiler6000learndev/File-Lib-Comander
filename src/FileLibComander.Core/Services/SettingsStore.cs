using System.Text.Json;
using FileLibComander.Core.Models;

namespace FileLibComander.Core.Services;

// Lädt und speichert die Einstellungen als JSON. Fehlende oder ungültige Dateien ergeben die Standardwerte.
public static class SettingsStore
{
    public const int MinTooltipSeconds = 1;
    public const int MaxTooltipSeconds = 60;

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "settings.json");

    public static AppSettings Load(string path)
    {
        if (!File.Exists(path))
        {
            return new AppSettings();
        }
        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path)) ?? new AppSettings();
            return Normalize(settings);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new AppSettings();
        }
    }

    public static void Save(string path, AppSettings settings) =>
        File.WriteAllText(path, JsonSerializer.Serialize(Normalize(settings), Options));

    // Werte in den erlaubten Bereich bringen.
    public static AppSettings Normalize(AppSettings settings) =>
        settings with { TooltipDurationSeconds = Math.Clamp(settings.TooltipDurationSeconds, MinTooltipSeconds, MaxTooltipSeconds) };
}
