# Design-Entwurf Frontend (File Lib Comander)

> **Plan von Claude (Vorschlag).** Noch nicht freigegeben. Änderungen am Plan sind jederzeit möglich.

Zugehörig zu Issue #7 "Design Entwurf erstellen" (Architektur / Frontend).
Stand: 2026-12-10. Zielplattform: WPF (Windows, .NET 10), MVVM.

---

## 1. Was die Oberfläche leisten muss

- Ein Werkzeug für Dateiarbeit auf dem Rechner, kein Website-Layout.
- Zwei klar getrennte Fenstertypen: **Explorer** (echte Dateien des Rechners, bearbeiten, verschieben) und **Library** (private Bibliothek aus der Datenbank).
- Beim Start ist kein Explorer- und kein Library-Fenster offen. Die App zeigt ein neutrales Startfenster mit Kopfleiste und Hinweisen. Von dort öffnet der Nutzer über `Datei > Neu` (oder `Laden`, später) ein Explorer- oder Library-Fenster.
- Über `Ansicht` lassen sich bis zu vier Fenster insgesamt öffnen, jeweils als Explorer oder Library.
- Dichte ist ein Vorteil: Nutzer sehen viele Dateien gleichzeitig und vergleichen sie.

Zielgruppe: Menschen, die Ordner, Versionen und Dateien ordnen wollen und dabei Kontrolle über jede Verschiebung haben möchten.

---

## 2. Gestaltungsidee: "Registratur"

Eine Registratur ist ein Ort, an dem Dinge geordnet, beschriftet und wiedergefunden werden. Daraus folgen die Entscheidungen:

- **Ordnung sichtbar machen.** Jede Fläche hat genau eine Aufgabe. Keine Karten, keine Schatten, keine Verläufe.
- **Beschriftung ist Information.** Pfade und Zähler stehen dort, wo man sie braucht.
- **Die zwei Fenstertypen sind nicht nur über Farbe unterscheidbar.** Farbe, Titelbeschriftung und Aufbau unterscheiden sie unabhängig voneinander. So bleibt die Unterscheidung auch ohne Farbwahrnehmung erhalten.

Bewusst nicht gewählt: Cremefarbener Hintergrund mit Serife, Terrakotta-Akzent, dunkles Grau mit Neon-Akzent, Kachel-Raster, Hairline-Zeitungslayout.

---

## 3. Design-Tokens

### Farben

| Token | Hex | Verwendung |
|---|---|---|
| `Base.Stein` | `#DEDFDA` | Fensterhintergrund, Trennflächen |
| `Base.Papier` | `#F2F3EF` | Dateilisten, Eingabefelder |
| `Ink.Tinte` | `#1C2320` | Text, Icons |
| `Ink.Grau` | `#5E6A65` | Sekundärtext, Pfade, Zähler |
| `Explorer.Schiefer` | `#3A4A5C` | Explorer-Titelleiste, Auswahl, Fokusrahmen |
| `Library.Tiefsee` | `#1F5C5A` | Library-Titelleiste, Auswahl, Fokusrahmen |
| `Signal.Ocker` | `#D9A21B` | Ziel beim Drag & Drop, Warnung, Radio-Button "physisch verschieben" aktiv |

Regeln:
- Ein Fenster nutzt nur die Akzentfarbe seines Typs. Beide Akzente stehen nie im selben Fenster.
- Ocker ist die einzige Signalfarbe. Wenn Ocker auftaucht, soll der Nutzer hinsehen.

### Unterscheidung der Fenstertypen

| Merkmal | Explorer | Library |
|---|---|---|
| Titelleiste | Schiefer, Text "Explorer · Pfad" | Tiefsee, Text "Library · Name" |
| Pfadzeile | Ja, mit Pfad des Ordners | Nein, stattdessen Name der Library |
| Spalten | Name, Geändert, Größe | Name, Herkunft (Pfad auf dem Datenträger), Größe |
| Statusleiste | Anzahl Elemente, Auswahl | Anzahl Einträge |

### Typografie

- Eine Familie: **Bahnschrift** (in Windows enthalten). Für Menüs und Titelleisten die Breite `SemiCondensed`, für Dateinamen `Regular`, für Pfade und Zähler `Light`.
- Skala: 12 / 13 / 15 / 18 px. Mehr braucht die Oberfläche nicht.
- Keine Großbuchstaben für Beschriftungen. Keine Pfeile an Links oder Buttons.
- Dateinamen werden nie abgeschnitten, ohne dass der volle Name im Tooltip steht.

### Raster und Abstände

- Grundraster 4 px. Zeilenhöhe in Listen: 24 px.
- Keine Eckenrundung, Rahmen 1 px in `Base.Stein` dunkler. Scharfe Kanten wirken bei Desktop-Werkzeugen präziser.

---

## 4. Layout

### Start: Vollbild mit linkem Menü-Panel

```
+--------------------------------------------------------------------+
| Datei   Ansicht   Bearbeiten   HD1   HD2                    (Kopf) |
| Arbeitsleiste (Platzhalter, ca. 20 %, volle Breite)                |
+------------------+-------------------------------------------------+
| Neues Explorer-  |                                                 |
| Fenster          |           File Lib Comander                     |
| Neues Library-   |   Kein Fenster geöffnet. Fenster über das       |
| Fenster          |   Menü links öffnen.                            |
|                  |                                                 |
| Explorer laden   |                                                 |
| Library laden    |                                                 |
| Optionen         |                                                 |
| News             |                                                 |
| Updates          |                                                 |
| Wiki             |                                                 |
+------------------+-------------------------------------------------+
| Feed (Fußzeile, volle Breite, ca. 5 %)                             |
+--------------------------------------------------------------------+
```

- Die Arbeitsleiste oben bleibt volle Breite und 20 % hoch. Das linke Menü-Panel (240 px) beginnt darunter und ist immer sichtbar.
- Der Feed ist eine Fußzeile über die volle Breite, ca. 5 % der Fensterhöhe. Die Buttons "laden", "Optionen", "News", "Updates" und "Wiki" sind Platzhalter, bis ihre Funktion feststeht.
- Das Fenster startet im Vollbild.
- Sobald ein Fenster offen ist, ersetzt der Fensterbereich das Startfenster in der Mitte.

- **Kopf:** Menüleiste, Höhe 28 px, Hintergrund `Base.Stein`.
- **Arbeitsleiste:** Platzhalter. Nicht ausfüllen, bis die Funktion feststeht. Teilbar per `GridSplitter`.
- **Fensterbereich:** Mit einem Fenster füllt es die volle Breite. Mit mehreren Fenstern wird er gleichmäßig geteilt (2 nebeneinander, 3 nebeneinander, 4 als 2x2). Breiten per `GridSplitter` veränderbar.

### Menüs

- **Datei > Neu > Explorer-Fenster** oder **Datei > Neu > Library-Fenster**: öffnet das erste Fenster des gewählten Typs.
- **Ansicht > Fenster hinzufügen > Explorer** oder **Library**: fügt ein weiteres Fenster hinzu. Bei vier Fenstern ist der Menüpunkt deaktiviert.

### Explorer-Fenster

```
+------------------------------------------------------+
| Explorer · C:\Projekte\Archiv          [Suche]       |  Titelleiste Schiefer
| C:\Projekte\Archiv                     [Ansicht]     |  Pfadzeile
+------------------------------------------------------+
| Name                  Geändert       Größe           |  Spaltenköpfe, Ink.Grau
| bericht_v2.docx       10.12. 14:02   84 KB           |
| bericht_v3.docx  <--  10.12. 18:40   91 KB           |  <-- Auswahl: Schiefer, 15 % Deckkraft
| fotos/                09.12. 09:11   --              |
+------------------------------------------------------+
| 3 Elemente · 1 ausgewählt                            |  Statusleiste
+------------------------------------------------------+
```

### Library-Fenster

```
+------------------------------------------------------+
| Library · Privat                       [Suche]       |  Titelleiste Tiefsee
+------------------------------------------------------+
| Name                  Herkunft                Größe  |  Spaltenköpfe, Ink.Grau
| rechnung_2026_03.pdf  C:\Ablage\Rechnungen    212 KB |
| vertrag_alt.docx      D:\Dokumente\Verträge    48 KB |
+------------------------------------------------------+
| 2 Einträge                                           |  Statusleiste
+------------------------------------------------------+
```

Stand 2026-12-13 (Issue #23): Das Library-Fenster hat den Aufbau des Explorer-Fensters mit Arbeitsleiste, Pfadleiste und Liste. Sein Hintergrund ist die gewählte Library-Farbe, der Name steht oben darin.

### Neue Library (Dialog)

- "Neue Library" öffnet links ein Explorer-Fenster, rechts ein leeres Library-Fenster und den Dialog "Name der Library festlegen".
- Der Dialog hat ein Eingabefeld für den Namen und ein 12 x 12 Farbraster. Das Raster ist die Palette, daneben steht eine Vorschau mit dem Namen.
- OK ist erst aktiv, wenn Name und Farbe gewählt sind. Abbrechen entfernt die Library, der Explorer bleibt.
- Nach OK stehen beide Fenster nebeneinander: Explorer links, Library rechts.

Die Unterschiede sind absichtlich mehrfach kodiert: Titelleiste in anderer Farbe, Wortlaut "Explorer" bzw. "Library", Pfadzeile nur im Explorer, andere Spalten.

---

## 5. Interaktion

- **Drag & Drop Explorer → Library:** Das Library-Fenster leuchtet in `Signal.Ocker` auf, sobald eine Datei darüber gezogen wird. Die Ordnerstruktur auf dem PC bleibt unverändert, sofern der Radio-Button "physisch verschieben" nicht aktiv ist.
- **Radio-Button "physisch verschieben" aktiv:** Eine Statuszeile mit Ocker-Kante erscheint und benennt den Zielpfad, bevor etwas verschoben wird. Zweiter Schritt: Bestätigen.
- **Auswahl:** Mehrfachauswahl mit Strg und Umschalt, wie im Windows-Explorer.
- **Fensterwechsel:** Klick in ein Fenster setzt den Fokus. Nur das fokussierte Fenster zeigt den Fokusrahmen.

Motion: keine. Ein Werkzeug soll sofort reagieren.

---

## 6. Copy (Deutsch)

- Sprache: sachlich, Verb zuerst, Satzschreibweise. Beispiel: "Verschieben" statt "Verschiebung durchführen".
- Gleiche Begriffe überall: Was der Button "Verschieben" nennt, heißt die Meldung danach "Verschoben".
- Fehler sagen, was passiert ist und was zu tun ist: "Der Zielordner ist schreibgeschützt. Schreibrechte prüfen oder anderen Zielordner wählen."
- Leerer Zustand als Hinweis zum Handeln: "Keine Dateien in diesem Ordner. Datei hierher ziehen oder Ordner wechseln."
- Vier Fenster erreicht: "Maximal 4 Fenster geöffnet."

---

## 7. Qualitätsminimum (vor Abnahme prüfen)

- Tastatur: alle Menüpunkte und Fenster per Tab und Pfeiltasten erreichbar. Fokus immer sichtbar.
- Kontrast: Text auf `Base.Papier` mindestens 4.5 : 1. Berechnet (WCAG-Relativluminanz): `Ink.Tinte` auf `Base.Papier` ca. 15 : 1, `Ink.Grau` auf `Base.Papier` ca. 5,1 : 1. Beide bestehen. Vor Abnahme mit dem fertigen Rendering nachmessen.
- Unterscheidbarkeit der Fenstertypen ohne Farbe prüfen (Titelwort und Spalten reichen aus).
- Skalierung: Layout bleibt bei 125 % und 150 % Windows-Skalierung lesbar.
- Die Arbeitsleiste darf bei kleiner Fensterhöhe nicht verschwinden, sie schrumpft auf eine Zeile.

---

## 8. Offene Punkte

1. Dunkles Design: nur wenn Windows-Theme es verlangt. Erst nach der hellen Version.
2. Icons: Windows-eigene Dateisymbole für Explorer, Library-Einträge mit eigenem Symbol.
3. Was in der Arbeitsleiste steht (Planung.md, Frage 3).
4. Ob "Neu" und "Alles speichern" getrennte Menüpunkte sind (Planung.md, Frage 2).
5. Ob "Datei > Neu" nur Fenster öffnet oder auch neue Bibliotheken und Projekte anlegt (Planung.md, Abschnitt 2.1).
