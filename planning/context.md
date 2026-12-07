# Kontext

Stand: 2026-12-07. Pfleger: Claude. Änderungen nur durch den Pfleger (siehe `README.md`).

## Ziel

G.O.B.L.I.N. (Ground Operations, Battlefield Logistics & Intelligence Network) ist ein rundenbasiertes
Taktikspiel auf Hexkarte, basierend auf dem Spiel **OGRE** und seinen Erweiterungen, mit eigenen
Erweiterungen (z. B. Behandlung von Wracks). Es wird als **Neuaufbau** auf .NET umgesetzt, weil der
bisherige Browser-Prototyp architektonisch nicht überzeugt und das Agentensetup unzureichend war.

## Anforderungen des Auftraggebers

| Nr | Anforderung |
|---|---|
| A1 | Umstellung auf .NET, UI möglichst in XAML |
| A2 | Eigenständige Module: KI, Regeln, Client, optionaler Server (spätere Client/Server-Architektur) |
| A3 | Strikte Trennung von Logik, UI, Templates, Content |
| A4 | Saubere Ordnerstruktur |
| A5 | Jeweils aktuelle Dokumentation |
| A6 | Keine ständigen Artefakte (Berichte, Screenshots, Handoff-Dateien u. Ä. nicht dauerhaft im Repo) |
| A7 | Agenten blockieren sich nicht gegenseitig |
| A8 | Standalone-Spiel im Browser (GitHub Pages, itch.io) bleibt möglich, ggf. mit abgespeckten Features |
| A9 | Browser: nur Spiel mit regelbasierter KI (max. „Mittel“) oder trainierter KI, falls die Ressourcen reichen; außerdem Level-Editor. Kein Training. Mensch–KI und KI–KI müssen möglich sein |
| A10 | Grundsätzlich Client/Server-Architektur, später Multiplayer: rundenbasiert, aber live, mit Zeitlimit pro Spielerrunde (kein absolutes Zeitkonto, Details später) |
| A11 | **Jeder Vorschlag und jedes Feature ab Feature-Stufe wird hinterfragt und bewertet (Folgenabschätzung), bevor eine Implementierung beginnt.** Der Auftraggeber gibt frei. Bisherige Agenten waren zu unkritisch |
| A12 | Projekt muss jederzeit von verschiedenen Rechnern weitergeführt werden können |
| A13 | Wechsel zwischen Claude (Pro), Codex (ChatGPT Pro) und GitHub Copilot mit wenig Aufwand |
| A14 | Aufgaben (Issues) werden so geführt, dass mehrere Rechner und Agenten problemlos zugreifen können |
| A15 | Altrepo nur noch lesend; neues Repo ist dieses (`tdc.game.goblin.v3`) |
| A16 | Regelquelle: `RULE_MATRIX` des Altrepos soll das gesamte Regelwerk enthalten; zusätzliche Prüfung gegen die OGRE-Regelwerke durch den Auftraggeber |

## Befund zum Altrepo (nur lesend; Quelle: <https://github.com/LuckyGeorge1975/tdc.game.goblin>)

Beobachtet am 2026-12-07 (Version 0.1.33, JavaScript/ESM, nicht TypeScript):

- ca. 2034 Dateien, ca. 100 Dateien auf Wurzelebene (Regeln, UI, Katalog, Training gemischt), ca. 128 MB `.git`,
  ca. 118 MB `assets/`.
- Dauerhafte Artefakte: `qa-evidence/` (ca. 13 MB Screenshots), über 20 Dateien in `reports/`,
  Handoff-Dokumente, mehrere handgepflegte Testmatrizen mit Datumsständen.
- Kein `CLAUDE.md`, kein `AGENTS.md`, kein versioniertes Agentensetup. Aufgabenverwaltung über „Beads“.
- Agenten wurden über Prosa-Dokumente gekoppelt (`docs/ARCHITECTURE_HANDOFF.md`).
- `docs/RULE_MATRIX.md` beschreibt laut eigener Kopfzeile das **tatsächlich implementierte** Verhalten, nicht
  eine unabhängige Spezifikation.
- `reports/LEGAL-REVIEW.md` hat den Status „Not reviewed“: die Rechtelage OGRE-naher Namen und Grafiken ist
  im Altrepo nicht geklärt worden. (Keine Rechtsbewertung hier, nur Hinweis auf offenes Risiko.)
- Brauchbares Vorhandenes: Vertrag v1 (`GameState`, `Command`, `dispatch`, `queryAreas`, `GameEvent`),
  Replay-Fixtures (`tests/fixtures/catalog-full`), Regelmatrix, Levelformat `goblin-level-v3`,
  Lokalisierung (de, en, es, fr als JSON), Trainingsdaten.
- Das Altrepo bleibt Referenz und Orakel-Kandidat. Es wird nicht verlinkt oder als Submodul eingebunden;
  benötigte Fixtures werden später kuratiert und mit Herkunft (Commit-Hash) kopiert.

## Zustand dieses Repos

Leer außer `README.md` (UTF-16-kodiert, vermutlich Windows-Standard beim Anlegen; bei Aufsetzen auf
UTF-8 normalisieren, siehe `decisions.md`, Punkt R-6).
