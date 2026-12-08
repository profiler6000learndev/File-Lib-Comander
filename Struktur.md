# Projektstruktur File Lib Comander

Stand: 0.2.0, 2026-12-08 15:05 (Europe/Berlin)

```
File-Lib-Comander/
  FileLibComander.sln                 Lösung für Visual Studio und VS Code
  global.json                         .NET-SDK-Version (10.0)
  .editorconfig                       Codestil
  .gitignore
  .gitattributes                      Zeilenenden
  README.md                           Beschreibung, Voraussetzungen, Build
  ChangeLog.md                        Änderungen mit Version und Uhrzeit
  Struktur.md                         Diese Datei
  Dokumentation.md                    Technische Dokumentation
  .vscode/
    extensions.json                   Empfohlene Erweiterungen
    tasks.json                        Build und Test
    launch.json                       Starten und Debuggen
  Planung/
    Planung.md                        Originaltexte, Entscheidungen, offene Fragen
    Diagramme/                        draw.io-Dateien (noch leer)
    Entwuerfe/                        Skizzen, UI-Entwürfe (noch leer)
    Notizen/                          (noch leer)
  Wiki/
    index.html                        Startseite
    css/style.css
    seiten/                           ueberblick, ui, features, technik, offene-fragen
    dokumente/                        readme, changelog, struktur, dokumentation, planung
  src/
    FileLibComander.App/              WPF-App (net10.0-windows), MVVM
      App.xaml, App.xaml.cs
      Views/MainWindow.xaml(.cs)      Hauptfenster (leer)
      ViewModels/MainWindowViewModel.cs
      Resources/                      Styles, Icons (noch leer)
    FileLibComander.Core/             Models und Service-Schnittstellen (net10.0)
      Models/                         (noch leer)
      Services/                       (noch leer)
    FileLibComander.Data/             PostgreSQL-Zugriff über EF Core (net10.0)
      AppDbContext.cs                 Datenbankkontext (noch ohne Tabellen)
      Repositories/                   (noch leer)
  tests/
    FileLibComander.Core.Tests/       xUnit v3 (noch ohne Tests)
```

## Projektabhängigkeiten

- App -> Core, Data
- Data -> Core
- Core.Tests -> Core
