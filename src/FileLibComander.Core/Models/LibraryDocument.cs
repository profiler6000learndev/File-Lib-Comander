namespace FileLibComander.Core.Models;

// Inhalt einer Library zum Speichern als Datei: Name, Hintergrundfarbe und Kategorien.
public sealed record LibraryDocument(string Name, string ColorHex, IReadOnlyList<LibraryCategory> Categories);

// Eine Kategorie einer Library mit Name, Farbe und den logisch zugeordneten Dateien.
// Die Dateien werden nur als Pfade gespeichert; auf der Festplatte werden sie nicht verschoben.
public sealed record LibraryCategory(string Name, string ColorHex, IReadOnlyList<string> FilePaths);
