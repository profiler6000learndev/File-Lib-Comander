using FileLibComander.Core.Models;

namespace FileLibComander.Core.Services;

public interface IFileSystemService
{
    // Alle bereiten Laufwerke (Startansicht "Arbeitsplatz").
    IReadOnlyList<FileSystemEntry> GetDrives();

    // Inhalt eines Ordners: Ordner zuerst, dann Dateien, je alphabetisch.
    DirectoryListing GetEntries(string path);

    // Übergeordneter Ordner, oder null, wenn path bereits eine Laufwerkswurzel ist.
    string? GetParent(string path);

    // Legt einen neuen Ordner an. Existiert der Name schon, wird " (2)", " (3)" usw. angehängt.
    // Gibt den vollständigen Pfad des neuen Ordners zurück.
    string CreateFolder(string parentPath, string name);

    // Legt eine neue leere Datei an, mit Namensnummerierung wie bei CreateFolder.
    string CreateFile(string parentPath, string name);

    // Kopiert Datei oder Ordner (mit Inhalt) in den Zielordner.
    void Copy(string sourcePath, string targetDirectory);

    // Verschiebt Datei oder Ordner in den Zielordner.
    void Move(string sourcePath, string targetDirectory);

    // Löscht Datei oder Ordner (mit Inhalt) endgültig.
    void Delete(string path);
}
