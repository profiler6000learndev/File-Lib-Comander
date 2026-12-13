# Projektregeln für Claude Code

## Issues und Branches

1. **Issue zuerst.** Bevor an einer Änderung gearbeitet wird, muss ein GitHub-Issue existieren.
2. **Kategorie.** Das Issue muss mindestens einer Kategorie (GitHub-Label) zugeordnet sein, z. B. `feature`, `bug` oder `doku`. Fehlt eine passende Kategorie, wird vor dem Anlegen des Issues nachgefragt.
3. **Branch aus dem Issue.** Der Branch wird aus der Issue-Nummer abgeleitet und heißt `<kategorie>/<nummer>-<kurze-beschreibung>`, z. B. `feature/12-speichern-dialog`. Die Nummer im Branchnamen verbindet Branch und Issue.
4. **Keine automatischen Schließungen.** Commit-Nachrichten und Pull Requests verwenden keine Schlüsselwörter wie `Closes #12`, `Fixes #12` oder `Resolves #12`. Ein Issue wird durch das Mergen nicht geschlossen.
5. **Kennzeichnung nach dem Merge.** Sobald der Branch gepusht und in `main` gemerged ist, bekommt das Issue das Label `merged` und einen Kommentar mit dem Merge-Commit oder der PR-Nummer. Das Issue bleibt offen.
6. **Schließen nur durch den Menschen.** Das Schließen eines Issues erfolgt manuell, nicht durch Claude.
