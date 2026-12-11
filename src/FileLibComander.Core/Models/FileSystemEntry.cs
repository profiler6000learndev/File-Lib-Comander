namespace FileLibComander.Core.Models;

public enum FileSystemEntryKind
{
    Drive,
    Folder,
    File
}

// Ein Eintrag im Explorer: Laufwerk, Ordner oder Datei.
// Size bei Dateien: Dateigröße. Bei Laufwerken: Gesamtgröße, FreeSpace: freier Platz.
public sealed record FileSystemEntry(
    string Name,
    string FullPath,
    FileSystemEntryKind Kind,
    DateTime? Modified,
    long? Size,
    long? FreeSpace,
    DateTime? Created = null,
    FileAttributes? Attributes = null);

// Ergebnis einer Ordnerabfrage. Bei Fehlern (z. B. fehlende Rechte) bleibt Entries leer
// und Error enthält eine Meldung für den Nutzer.
public sealed record DirectoryListing(IReadOnlyList<FileSystemEntry> Entries, string? Error);
