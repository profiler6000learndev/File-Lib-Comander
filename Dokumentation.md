# Dokumentation File Lib Comander

Stand: 0.2.0, 2026-12-08 15:05 (Europe/Berlin)

## 1. Zweck

Windows-App zum Arbeiten mit Dateien und Bibliotheken. Die fachliche Planung steht in [Planung/Planung.md](Planung/Planung.md).

## 2. Architektur

Die Lösung besteht aus drei Schichten und einem Testprojekt:

| Projekt | Aufgabe | Ziel |
|---|---|---|
| FileLibComander.App | Oberfläche, WPF nach MVVM | net10.0-windows |
| FileLibComander.Core | Models und Service-Schnittstellen, ohne UI und ohne Datenbank | net10.0 |
| FileLibComander.Data | Datenbankzugriff (PostgreSQL über EF Core) | net10.0 |
| FileLibComander.Core.Tests | Unit-Tests für Core | net10.0 |

Abhängigkeiten: App -> Core, Data; Data -> Core.

### MVVM

- Views (`App/Views`): XAML ohne Logik im Code-Behind, außer dem Setzen des DataContext
- ViewModels (`App/ViewModels`): erben von `ObservableObject` (CommunityToolkit.Mvvm). Eigenschaften werden mit `[ObservableProperty]` erzeugt, Befehle mit `[RelayCommand]`.
- Models (`Core/Models`): reine Datenklassen

### Datenbank

- PostgreSQL, Zugriff über Entity Framework Core mit dem Npgsql-Provider
- `AppDbContext` in `Data/` enthält noch keine Tabellen
- Die Verbindungszeichenfolge ist noch nicht festgelegt (offen)

## 3. Abhängigkeiten (NuGet)

| Paket | Version | Projekt | Status |
|---|---|---|---|
| CommunityToolkit.Mvvm | 8.4.2 | App | vorläufig |
| Microsoft.EntityFrameworkCore | 10.0.15 | Data | vorläufig |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.4 | Data | vorläufig |
| Microsoft.EntityFrameworkCore.Design | 10.0.15 | Data | vorläufig |
| Microsoft.NET.Test.Sdk | 18.12.0 | Core.Tests | vorläufig |
| xunit.v3 | 4.0.4 | Core.Tests | vorläufig |
| xunit.runner.visualstudio | 4.0.2 | Core.Tests | vorläufig |

## 4. Entwicklungsumgebung

Siehe [README.md](README.md), Abschnitt Voraussetzungen.

## 5. Wiki

`Wiki/index.html` lässt sich direkt im Browser öffnen. Unter `Wiki/dokumente/` liegen die Markdown-Dokumente als HTML-Seiten. Ändert sich ein Dokument, muss die passende Seite mit aktualisiert werden.

## 6. Konventionen

- Codestil nach `.editorconfig` (4 Leerzeichen, file-scoped Namespaces, CRLF für Code)
- Jede Änderung bekommt einen Eintrag in `ChangeLog.md` mit Version und Uhrzeit
- Struktur.md und Dokumentation.md werden bei Strukturänderungen mitgepflegt
