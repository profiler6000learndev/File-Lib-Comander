# Planung File Lib Comander

Originaltexte, wortgetreu und unverändert in der Reihenfolge der Eingabe (Stand 2026-12-08). Hier kann direkt fortgesetzt werden.

---

Planung der App

1. Die App soll zur entwicklung ein reposetory in github haben
- eine windows app sein
- mit c# entwickelt werden
- eine Datenbank im Hintergrund als Backend haben

2. Folgende Features enthalten:

2.1 UI: oben eine Kopfleiste in der man verschiedene Menüs hat die wir im Moment Menü Datei Ansicht bearbeiten Platzhalter HD1 und Platzhalter HD2 benennen

Für Datei gibt es folgende Submenü einmal neu alles speichern neue Bibliothek Optionen exportieren importieren

Bei neu hat man die Optionen eine neue Aktion auszuführen eine neue Bibliothek anzulegen oder ein neues Projekt

Anmerkung die sind noch keine endgültigen Menüs nur Vorstellungen die noch angepasst werden im einzelnen

2.2 Überlegungen was die App an Features haben soll

Sie soll die Möglichkeit geben ein bis vier Datei Explorer Fenster zu öffnen oder sich öffnen der Bibliothek eine Bibliothek wiederzugeben die in der Datenbank im Hintergrund existiert die Datei Explorer Fenster sind wie bei Windows ganz normale Fenster mit der Dateistruktur des rechners/device

- unter den Kopf Menü sollen sich etwa 20% der Oberfläche der App als Platzhalter befinden darunter kann man die 1 bis 4 Fenster sich anzeigen lassen darunter entweder Datei Explorer das bearbeitungsmenü oder eine Bibliothek

- im bearbeitungsmenü soll man überbacken folgende Möglichkeit haben doppelte Dateien finden gleiche Dateien finden aber mit anderen versionsnamen Möglichkeiten zur Markierung von Dateien die man per Drag and Drop in eine Bibliothek verschieben kann ohne dass sie die Ordnerstruktur auf dem PC verändert wird aber auch mit einem radio button der aktiviert sein kann so dass die Datei in die Bibliothek mit dem jeweiligen Tag verschoben wird und auch physisch auf den Datenträger verschoben wird dabei ist der Tag immer ein Ordner

---

## Entscheidungen (2026-12-08, Originaltexte)

Ja, ich meinte PostgreSQL, richtig.

Also ich würde gerne das als WPF machen und das bitte nach MVVM. Des Weiteren würde ich als SQL-Server PostSQL verwenden und die Wikipedia würde ich als Webseite machen, sowie Dokumente da drin enthalten sind. Ein Planungsordner, da kommt alles Mögliche rein, was man zusätzlich benötigen würde.

Zusammengefasst:

- UI: WPF nach MVVM
- Datenbank: PostgreSQL
- Wiki als Webseite, enthält auch die Dokumente
- Ordner Planung/ für alles Zusätzliche

## Vorläufige Annahmen (noch nicht bestätigt)

- MVVM-Bibliothek: CommunityToolkit.Mvvm
- Datenbankzugriff: Entity Framework Core mit Npgsql
- Zielplattform: .NET 10 (LTS)
- Testframework: xUnit v3

---

## Offene Fragen

1. Was genau tut die App mit Dateien und Bibliotheken (Gesamtzweck)?
2. Menü Datei: Sind "neu" und "alles speichern" getrennte Menüpunkte?
3. Was kommt in den 20%-Platzhalter unter der Kopfleiste?
4. Ist das "bearbeitungsmenü" dasselbe wie das Menü "bearbeiten" in der Kopfleiste oder ein eigener Fenster-Typ?
5. Was bedeutet "überbacken" (vermutlich "überhaupt")?
6. Wie wird "gleiche Datei mit anderem Versionsnamen" erkannt (Inhalt/Hash, Name, Metadaten)?
7. Bedeutung von "oder sich öffnen der Bibliothek eine Bibliothek wiederzugeben": Zeigt ein Fenster wahlweise Dateisystem oder Bibliothek?
8. Bestätigung der vorläufigen Annahmen oben (CommunityToolkit.Mvvm, EF Core).
9. PostgreSQL lokal installiert oder in Docker?
10. Wird eine Lizenzdatei benötigt?

---

## Notiz 2026-12-09 11:21 (Europe/Berlin)

Es ist zu trennen einmal die Library und einmal der Explorer, die API und das Backend ist zu trennen.

Anmerkung: Es sind unterschiedliche Features. Das eine ist der Datei-Explorer, in dem man bearbeiten kann. Und das andere ist die Library, die für sich privat angelegt wird.

---

## Issue-Kategorien (GitHub-Labels), festgelegt 2026-12-09

Namensformat: Hauptkategorie als eigenes Label, Unterkategorien als "Haupt: Unter". Unterkategorien haben jeweils eine hellere Farbe der Hauptkategorie. Die Standard-Labels von GitHub bleiben unverändert.

| Hauptkategorie | Farbe | Unterkategorien | Farbe Unter |
|---|---|---|---|
| Features | #0E8A16 | Explorer, Library, Explorer/Library | #C2EDC6 |
| Architektur | #5319E7 | Frontend, API, Backend, Configuration, Projektstruktur | #D8C8FA |
| documentation (GitHub-Standard-Label) | #0075CA | ChangeLog, Blog, Wiki, Planung, Documents | #B3E5FC |
| Technik | #D93F0B | Building, Tests, Release | #FAD3C2 |
| Bugs | #B60205 | keine | |
| To-Dos | #FBCA04 | keine | |
| All Other | #6E7781 | keine | |

Hinweis: Bei documentation heißen die Unterlabels "Documentation: ChangeLog" usw. Issues sind noch nicht angelegt.

---

## Notiz 2026-12-11 (Explorer, Europe/Berlin)

Anforderungen wortgetreu aus dem Gespräch:

- "wenn man im hauptmenu auf neuen Explorer drückt soll auf dem aktuellen ein dateiexplorer ähnlich dem arbeitsplatz des device dargestellt werden"
- "im oberen platzhalter sollen sich im explorer icons für neuer ordner neue datei kopieren verschieben markieren ausschneiden löschen enthalten sein ebenfalls soll der datei explorer alle 5 von allen eigenschaften tabelarisch der datei anzeigen können"
- "die icons sollen im panel unter dem header stehen wo die überschrift steht sobald ein neuer explorer aufgemacht wird verschwindet die überschrift und ein komplett neues Fenster soll entstehen sprich der explorer ist ein neues fenster"

Umsetzungsentscheidungen (Stand 2026-12-11):

- Der Explorer füllt die Fensterfläche. Die Arbeitsleiste oben zeigt dann die Icons statt des Titels. Ein eigenes Betriebssystem-Fenster ist nicht vorgesehen.
- Spalten: Name (fest) plus Größe, Erstellt, Geändert, Typ, Rechte. Die Anforderung nannte fünf Eigenschaften, die Liste hatte sechs Einträge; Name wurde als feste Spalte gelesen.
- Kopieren und Ausschneiden merken die Auswahl in einer Zwischenablage. Einfügen kopiert bzw. verschiebt in den aktuellen Ordner. "Verschieben" und "Ausschneiden" sind ein Icon.
- Löschen ist endgültig nach Rückfrage, nicht über den Papierkorb.
- Umsetzung und Umfang: siehe Issue #9 (GitHub).

## Notiz 2026-12-11 (Europe/Berlin): Hinweis zu Issues

Der Hinweis im Abschnitt "Issue-Kategorien" (Originaltext oben, unverändert) "Issues sind noch nicht angelegt" ist überholt. Issues sind inzwischen angelegt, mit den Labels aus der Tabelle oben: #9 (Explorer, Features: Explorer, Architektur: Frontend, Technik: Tests) und #10 (To-Do, To-Dos).
