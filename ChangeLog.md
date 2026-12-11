# ChangeLog File Lib Comander

## 0.2.5 - 2026-12-11 04:51 (Europe/Berlin)

- Arbeitsleiste oben: Solange ein Explorer aktiv ist, verschwindet der Titel und Icons erscheinen: neue Datei, neuer Ordner, alles markieren, kopieren, ausschneiden (verschieben), einfügen, löschen
- Zwischenablage: Kopieren und Ausschneiden merken die Auswahl, Einfügen kopiert bzw. verschiebt in den aktuellen Ordner
- Dateiliste zeigt Name, Größe, Erstellt, Geändert, Typ und Rechte; Mehrfachauswahl möglich
- Tastenkürzel: Entf (löschen), Strg+C, Strg+X, Strg+V, Strg+A, Enter (öffnen)
- Löschen nach Rückfrage, endgültig (nicht in den Papierkorb)
- Core: FileSystemService um Erstellen, Kopieren, Verschieben und Löschen erweitert; Tests in FileOperationTests.cs (17 Tests insgesamt)
- Testprojekt auf den Microsoft.Testing.Platform-Runner umgestellt (global.json, Test-Projektdatei)
- Planung/Planung.md: Notiz zum Explorer mit den Anforderungen und Umsetzungsentscheidungen angehängt
- GitHub-Issue #9 angelegt (Labels: Features: Explorer, Architektur: Frontend, Technik: Tests)

## 0.2.4 - 2026-12-11 04:27 (Europe/Berlin)

- Explorer-Fenster zeigt jetzt einen Dateiexplorer statt des Platzhalters: Startansicht "Arbeitsplatz" mit den Laufwerken, Doppelklick oder Enter öffnet Ordner, "↑" geht eine Ebene hoch, Pfadleiste und "Aktualisieren"
- Fehlende Ordnerrechte oder nicht vorhandene Ordner zeigen eine Meldung statt eines Absturzes
- Core: Models/FileSystemEntry.cs, Services/IFileSystemService.cs, Services/FileSystemService.cs, Services/SizeFormatter.cs
- App: ViewModels/ExplorerWindowViewModel.cs, Views/ExplorerView.xaml(.cs), MainWindow zeigt die Ansicht im Explorer-Fenster
- Tests: FileSystemServiceTests.cs mit 9 Tests (Sortierung, Fehlerfälle, Eltern-Ordner, Größenformat)
- Library-Fenster unverändert (Platzhalter)

## 0.2.3 - 2026-12-09 20:11 (Europe/Berlin)

- Planung/Planung.md: Abschnitt "Issue-Kategorien" mit Haupt- und Unterkategorien und Label-Farben angehängt (bestehende Texte unverändert)
- Wiki/dokumente/planung.html und Wiki/dokumente/changelog.html entsprechend aktualisiert
- Keine Code- oder Strukturänderung
## 0.2.2 - 2026-12-09 18:40 (Europe/Berlin)

- NuGet-Paket CommunityToolkit.Mvvm 8.4.2 als PackageReference eingetragen in FileLibComander.Core, FileLibComander.Data und FileLibComander.Core.Tests (lokal vom Nutzer ergänzt, übernommen)

## 0.2.1 - 2026-12-09 11:21 (Europe/Berlin)

- Planung/Planung.md: Notiz zur Trennung von Library und Explorer sowie API und Backend wortgetreu angehängt
- Planung/Planung.md: Anmerkung zu den unterschiedlichen Features (Datei-Explorer, private Library) im selben Eintrag wortgetreu angehängt
- Wiki/dokumente/planung.html entsprechend aktualisiert
- Keine Code- oder Strukturänderung

## 0.2.0 - 2026-12-08 15:05 (Europe/Berlin)

- GitHub-Repository File-Lib-Comander angelegt (vom Nutzer, derzeit öffentlich), erster Commit gepusht
- Lösung FileLibComander.sln mit den Projekten App (WPF, MVVM), Core, Data (EF Core, PostgreSQL) und Core.Tests (xUnit v3)
- Konfiguration: global.json (.NET 10), .editorconfig, .gitignore, .gitattributes, .vscode (Erweiterungen, Build, Test, Start)
- Ordner Planung/ mit Diagramme/, Entwuerfe/ und Notizen/ angelegt, Planung.md dorthin verschoben
- Planung.md um die Entscheidungen (WPF/MVVM, PostgreSQL, Wiki, Planungsordner) und vorläufige Annahmen ergänzt
- Wiki nach Wiki/ verschoben (Unterordner seiten/ und dokumente/), die Dokumente sind im Wiki enthalten
- Dokumentation.md neu angelegt, README.md und Struktur.md aktualisiert

## 0.1.0 - 2026-12-08 14:55 (Europe/Berlin)

- Angelegt: Planung.md mit den Originaltexten der Planung und offenen Fragen
- Angelegt: Struktur.md
- Angelegt: ChangeLog.md
- Angelegt: README.md
- Angelegt: Wiki-Webseite (wiki/index.html, ui.html, features.html, offene-fragen.html, style.css)
