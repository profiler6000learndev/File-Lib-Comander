namespace FileLibComander.Core.Models;

// Einstellungen der App, gespeichert in settings.json neben der Anwendung.
public sealed record AppSettings(int TooltipDurationSeconds = 10);
