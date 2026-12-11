# File Lib Comander

Windows-App in C# (WPF, MVVM) mit PostgreSQL als Datenbank im Hintergrund.

Status: Version 0.2.5. Umgesetzt sind das Hauptmenü und der Explorer mit Arbeitsplatz, Dateiliste und Icon-Leiste (Issue #9). Library und Datenbank folgen.

## Geplante Funktionen (vorläufig)

- Kopfleiste mit den Menüs Datei, Ansicht, Bearbeiten, Platzhalter HD1 und Platzhalter HD2
- Ein bis vier Fenster, die jeweils einen Datei-Explorer, das Bearbeitungsmenü oder eine Bibliothek zeigen
- Bibliotheken, die in der Datenbank existieren
- Doppelte Dateien finden und gleiche Dateien mit anderen Versionsnamen finden
- Dateien per Drag and Drop in eine Bibliothek verschieben, wahlweise auch physisch auf dem Datenträger (ein Tag ist immer ein Ordner)

Details stehen in [Planung/Planung.md](Planung/Planung.md).

## Technik

| Bereich | Wahl | Status |
|---|---|---|
| Plattform | .NET 10 (LTS), Windows | vorläufig |
| UI | WPF nach MVVM | entschieden |
| MVVM-Bibliothek | CommunityToolkit.Mvvm | vorläufig |
| Datenbank | PostgreSQL | entschieden |
| Datenzugriff | Entity Framework Core mit Npgsql | vorläufig |
| Tests | xUnit v3, Testlauf mit Microsoft.Testing.Platform | vorläufig |

## Voraussetzungen

- Windows 10 oder 11
- .NET 10 SDK: https://dotnet.microsoft.com/download
- PostgreSQL, lokal installiert oder in Docker (noch offen)
- Eine der beiden Entwicklungsumgebungen:
  - Visual Studio 2026 mit dem Workload ".NET-Desktopentwicklung"
  - VS Code mit den Erweiterungen "C# Dev Kit" und "C#" (werden beim Öffnen vorgeschlagen)
- Optional für Datenbank-Migrationen: `dotnet tool install --global dotnet-ef`

## Bauen und starten

Visual Studio: Öffne `FileLibComander.sln`, wähle `FileLibComander.App` als Startprojekt und drücke F5.

VS Code: Öffne den Ordner. Mit Strg+Umschalt+B baust du, mit F5 startest du ("File Lib Comander starten").

Kommandozeile:

```
dotnet restore
dotnet build
dotnet run --project src/FileLibComander.App
dotnet test
```

## Ordner

- `src/`: Quellcode (App, Core, Data)
- `tests/`: Tests
- `Planung/`: Planung, Diagramme, Entwürfe, Notizen
- `Wiki/`: Wiki als Webseite mit allen Dokumenten (`Wiki/index.html` im Browser öffnen)

Weitere Dokumente: [Struktur.md](Struktur.md), [Dokumentation.md](Dokumentation.md), [ChangeLog.md](ChangeLog.md)
