# ChangeLog File Lib Comander

## 0.2.21 - 2026-12-13 16:45 (Europe/Berlin)

- Installer: Auswahl, ob ein Startmenü-Eintrag (standardmäßig an) und/oder eine Desktop-Verknüpfung (standardmäßig aus) erstellt wird
- Installer: Lizenz (MIT) wird vor der Installation angezeigt und muss akzeptiert werden
- Datei > Deinstallieren: startet den Deinstallierer des Setups nach Rückfrage und beendet die App (nur bei installierter Version)

## 0.2.20 - 2026-12-13 16:30 (Europe/Berlin)

- Im Abschnitt "Was ist Neu?" steht fett der Hinweis, dass der ausführliche Changelog per Klick auf die Versionsnummer rechts unten geöffnet wird

## 0.2.19 - 2026-12-13 16:20 (Europe/Berlin)

- Beim Start werden die Manuals nicht mehr angezeigt; das Info-Panel zeigt "Was ist Neu?" und "So wirds gemacht"
- Neuer Button "Library speichern" unter "Library laden": speichert eine offene Library (bei mehreren wird gefragt) in den Ordner "save" neben dem Programm, der sich ändern lässt
- Icons und Buttons haben Tooltips: erscheinen nach 2 Sekunden Hover und bleiben eine einstellbare Zeit stehen (Standard 10 Sekunden)
- Optionen (links und Datei > Optionen): Anzeigedauer der Tooltips, 1 bis 60 Sekunden, wirkt sofort und wird in settings.json gespeichert
- Core: AppSettings, SettingsStore, LibraryFileStore.DefaultFolder; Tests in SettingsStoreTests.cs

## 0.2.18 - 2026-12-13 16:05 (Europe/Berlin)

- Neuer Button "Manuals" unter "Wiki" im linken Menü: zeigt die Manuals im Fensterbereich
- Beim Start zeigt der Fensterbereich statt eines leeren Fensters die Manuals, darunter "Was ist Neu?" mit dem neuesten ChangeLog-Eintrag und "So wirds gemacht" mit einer Schnellstart-Anleitung
- Die Versionsnummer öffnet weiterhin das ChangeLog, jetzt im selben Info-Panel
- Manuals.md und Schnellstart.md sind neu und werden in die App eingebettet
- Core: ChangeLogParser (neuester Eintrag); Tests in ChangeLogParserTests.cs

## 0.2.17 - 2026-12-13 15:50 (Europe/Berlin)

- Beim Ziehen einer Zeile in eine andere Kategorie fragt die Library: verschieben oder zu beiden Kategorien gehören lassen (Abbrechen möglich)

## 0.2.16 - 2026-12-13 15:40 (Europe/Berlin)

- Abstand zwischen den Kategorie-Feldern und zwischen den Kategorie-Blöcken um 4 px vergrößert
- Innerhalb der Library: Zeilen aus einer Kategorie-Tabelle per Drag and Drop in eine andere Kategorie ziehen (verschieben, nur die Zuordnung)
- Ordner aus dem Explorer lassen sich wie Dateien auf eine Kategorie ziehen; ein Ordner steht als eine Zeile mit "Ordner" im Typ
- Ordner und Dateien werden nicht auf dem Datenträger verändert

## 0.2.15 - 2026-12-13 15:25 (Europe/Berlin)

- Neue Library: nach dem Namen öffnet sich direkt die Abfrage für die erste Kategorie
- Eine Datei kann in mehreren Kategorien stehen
- Jede Datei hat links einen 3 px breiten Balken pro Kategorie, zu der sie gehört, in der Kategorie-Farbe
- Jede Datei in der Kategorie-Tabelle hat einen 1 px Rahmen

## 0.2.14 - 2026-12-13 15:10 (Europe/Berlin)

- Drag and Drop aus dem Explorer funktioniert auch direkt auf die Dateiliste unten in einer Kategorie
- Zwischen den Dateien in der Kategorie-Tabelle ist 2 px Abstand

## 0.2.13 - 2026-12-13 15:00 (Europe/Berlin)

- Markierte Kategorie erscheint unten im Library-Fenster über die volle Breite, Name zentriert in der Kategorie-Farbe
- Darunter stehen ihre Dateien tabellarisch wie im Explorer; eine Kategorie kann mehrere Dateien enthalten
- Mehrere markierte Kategorien erscheinen untereinander
- Die Dateitabelle liegt in einem Scrollbereich, wenn sie nicht passt

## 0.2.12 - 2026-12-13 14:45 (Europe/Berlin)

- Datei > Laden (und "Library laden" links): gespeicherte Library öffnen
- Dateien aus dem Explorer per Drag and Drop auf eine Kategorie ziehen: die Datei wird nur logisch zugeordnet, auf der Festplatte wird nichts verschoben oder kopiert
- Dateien in der Library haben links einen vertikalen Balken in der Farbe ihrer Kategorie
- Eine Datei gehört zu einer Kategorie; ein erneutes Ziehen verschiebt die Zuordnung
- Core: LibraryCategory enthält die Dateipfade; Tests angepasst

## 0.2.11 - 2026-12-13 14:30 (Europe/Berlin)

- Datei > Alles speichern ist aktiv: speichert alle offenen Libraries als JSON-Datei mit dem Namen der Library in einen gewählten Ordner (Überschreiben nach Rückfrage)
- Core: LibraryDocument, LibraryFileStore (Speichern und Laden); Tests in LibraryFileStoreTests.cs

## 0.2.10 - 2026-12-13 14:20 (Europe/Berlin)

- Dialoge "Neue Library" und "Neue Kategorie": der Cursor steht sofort im Namensfeld

## 0.2.9 - 2026-12-13 14:15 (Europe/Berlin)

- Titelleiste oben um 10 % der Fensterhöhe verkleinert (20 % auf 10 %); der Bereich darunter wird um diese 10 % größer (75 % auf 85 %)

## 0.2.8 - 2026-12-13 14:10 (Europe/Berlin)

- Explorer-Icons stehen oben im Explorer-Fenster und sind mittig über ihm zentriert
- Library-Icons (Neue Kategorie, Kategorie markieren, Kategorie löschen) stehen oben im Library-Fenster und sind mittig über ihm zentriert
- Kategorien erscheinen als farbige Felder (mindestens 30 x 20 px) im Library-Fenster, nicht mehr im linken Menü; Klick markiert oder hebt die Markierung auf
- Arbeitsleiste oben zeigt nur noch den Titel
- Neue Kategorie: Dialog mit Name und 12 x 12 Farbraster. Die Farbe der Library und ihre Nachbarfelder sind durchgestrichen und nicht wählbar
- Kategorie löschen entfernt die markierten Kategorien nach Rückfrage (nur im Speicher, Datenanbindung folgt)
- Flacher Button-Stil und Icon-Stil in App.xaml zentral, damit alle Fenster ihn nutzen können

## 0.2.6 - 2026-12-13 13:50 (Europe/Berlin)

- Neue Library (Datei > Neu > Library-Fenster oder "Neues Library-Fenster" links): Explorer links, leere Library rechts, Dialog "Name der Library festlegen"
- Dialog: Name und Farbe sind Pflicht. Farbraster 12 x 12, daneben Vorschau; die gewählte Farbe wird Hintergrund der Library, der Name steht oben darin
- Abbrechen im Dialog entfernt die Library, der Explorer bleibt offen
- Library-Fenster hat den Aufbau des Explorer-Fensters: Arbeitsleiste mit Library-Icons, Pfadleiste, Spaltenliste, Hinweis bei leerer Liste (Befehle noch ohne Wirkung)
- Arbeitsleiste zeigt die Icons des zuletzt angeklickten Fensters (Explorer oder Library)
- Core: LibraryColorPalette (Farbraster und Schriftfarbe mit ausreichendem Kontrast); Tests in LibraryColorPaletteTests.cs
- Issue #23 "Design: Library-Oberfläche" (Branch planung/23-design-library-oberflaeche)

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
