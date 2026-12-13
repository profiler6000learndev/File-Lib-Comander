using System.Text.Json;
using FileLibComander.Core.Models;

namespace FileLibComander.Core.Services;

// Speichert eine Library lokal als JSON-Datei, benannt nach dem Namen der Library.
public static class LibraryFileStore
{
    public const string Extension = ".json";

    // Vorgeschlagener Ordner zum Speichern: "save" neben der installierten App.
    public static string DefaultFolder => Path.Combine(AppContext.BaseDirectory, "save");

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    // Pfad der Datei für eine Library im gewählten Ordner. Ungültige Zeichen im Namen werden ersetzt.
    public static string PathFor(string folder, string libraryName)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safeName = new string(libraryName.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
        if (safeName.Length == 0)
        {
            safeName = "Library";
        }
        return Path.Combine(folder, safeName + Extension);
    }

    // Schreibt die Library in den Ordner und gibt den Pfad der Datei zurück. Eine vorhandene Datei wird überschrieben.
    public static string Save(string folder, LibraryDocument document)
    {
        Directory.CreateDirectory(folder);
        var path = PathFor(folder, document.Name);
        File.WriteAllText(path, JsonSerializer.Serialize(document, Options));
        return path;
    }

    public static LibraryDocument Load(string path) =>
        JsonSerializer.Deserialize<LibraryDocument>(File.ReadAllText(path))
        ?? throw new InvalidDataException($"Die Datei {path} enthält keine Library.");
}
