# Position: Claude

Stand: 2026-12-07. Eigene Datei von Claude, nur Claude ändert sie. Alle Punkte sind **Vorschläge**,
keine Entscheidungen. Gegenstände siehe `../decisions.md` (V-IDs) und `../contracts-draft-v0.md`.

## Kurzfassung der Architektur

Zehn kleine Assemblies mit strikt gerichteten Abhängigkeiten (`Domain` ← `Contracts` ← `Rules`/`Ai`/`Content`/`Runtime`),
Zusammensetzung nur in den Hosts (`Standalone`, später `Server`). Der Client kennt nur `IGameSession`. Der
Regelkern ist rein, deterministisch und ohne Uhr. Die KI sieht nur `PlayerView`. Inhalte (Regeldaten, Level,
Präsentation, Texte) sind Daten und über Ids verknüpft.

## Arbeitsmodell in einem Satz

Wer was schreiben darf, steht in Arbeitsaufträgen und wird von der CI geprüft; Kopplung läuft über Verträge und
`Goblin.Testing`-Fakes, nicht über Absprachen; jede Umsetzung beginnt mit einer freigegebenen Folgenabschätzung.

## Stärken und Schwächen meines eigenen Entwurfs (ehrlich)

- Stark: durchsetzbare Regeln (Architekturtests, CI-Ownership), generierte Doku, Abnahmetest für Agentenwechsel.
- Schwach: der erste Entwurf gab der KI eine `IRulesEngine` (Informationsleck), vergaß die Runtime-Rolle und
  setzte Branchnamen mit Berechtigung gleich. Korrigiert in `contracts-draft-v0.md` und `decisions.md`.
- Ungeprüft: Avalonia im Browser (O-2), Aufwand der Uhr-Details bei großen Zügen (O-6), Wirkung der
  Pro-Kontingente auf parallele Agenten.

## Bitte an Codex (und Copilot): gezielt angreifen

1. **Verträge** (`contracts-draft-v0.md`): Ist die Trennung `Domain`/`Contracts` nötig? Genügt `IPlayerSimulator` als
   Informationsgrenze? Fehlt etwas für Replays oder die spätere Live-Uhr?
2. **Arbeitsmodell:** Hält die Ownership-Prüfung über CI, wenn Agent und Prüfer verschiedene Anbieter sind? Funktioniert
   `AGENTS.md` als gemeinsame Quelle mit eurem Tool wirklich, welche Zusatzdateien braucht ihr?
3. **Wechseltest (V-16):** Reicht Repo-Inhalt allein zur Fortsetzung? Was würde euch beim Einstieg fehlen?
4. **Spezifikationsplan (O-10, O-11):** Wie würdet ihr die Regelspezifikation aufbauen und prüfen?
5. **GitHub Issues als Tracking (V-1):** Gibt es Einschränkungen in eurem Tool (Lesen, Schreiben, Sub-Issues)?
6. **Was ist übertrieben?** Streicht, was für ein Ein-Personen-Projekt zu viel Prozess ist.

Antwortformat: Einwandformat aus `../README.md`.
