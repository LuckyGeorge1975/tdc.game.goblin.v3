# Arbeitspakete für die spielbaren Meilensteine

[Roadmap](plan.md) · [Arbeitsmodell](working-model.md) · [#4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4)

Die nativen GitHub-Abhängigkeiten zeigen benötigte Ergebnisse. Der Elternauftrag bündelt die Abnahme.
Vorarbeiten dürfen gegen freigegebene Verträge und Fakes starten. Für eine spielbare Abnahme sind echte Komponenten erforderlich.

| Bereich | Frühes Ergebnis | Erweiterung |
|---|---|---|
| Plattform und UX | Browsernachweis [#99](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/99), Bedienkonzept [#119](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/119) | Client [#101](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/101), vollständige Integration [#102](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/102) |
| Daten | Loader [#94](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/94) und Referenzmission [#121](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/121) | Katalog [#95](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/95), Editor [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103), Altformate [#128](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/128) |
| Regeln | Bewegung [#88](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/88), Direktfeuer [#120](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/120), Vorschau und Spielende [#122](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/122) | Komponenten und Kombinationen [#89](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/89), Transport und Flächenfolgen [#90](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/90), Engineering [#91](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/91), Zielketten [#92](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/92), Simulation [#93](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/93) |
| Session | Lokaler Host und Session [#123](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/123) | Runtime [#96](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/96), Save/Replay [#97](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/97), Standalone [#98](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/98) |
| Bedienung und KI | Spielclient [#124](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/124), einfache KI [#125](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/125), Abnahme [#126](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/126) | KI [#100](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/100), taktische Vergleiche [#127](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/127) |
| Qualität | V2-Matrix [#117](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/117), Benchmarks [#118](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/118), Vertragstests [#104](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/104) | Tutorial und Kampagnen [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129), Releaseprüfung [#130](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/130) |

Die frühen Aufträge liefern Teile der späteren Implementierung. Folgetickets übernehmen Code und Tests.
Für M4 pro Welle einen bedienbaren Fall mit Daten und erwarteter Wirkung vereinbaren. Änderungen an gemeinsam
genutzten Dateien vorab koordinieren. Die Folgeaufträge für den Gesamtkatalog und die gesamte UI blockieren
diese einzelnen Nachweise nicht.

## Schnittstellenkatalog

Die Übersicht ordnet Zuständigkeiten zu. Maßgeblich sind [Verträge](contracts.md) und die Freigabe in [#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56).

| ID | Inhalt | Schreiber / Implementierung | Konsumenten |
|---|---|---|---|
| IF-01 | IDs, Koordinaten, Definitionen, Profile, Startdaten | Codex / Contracts; fachlicher Inhalt aus SPEC | alle |
| IF-02 | Command, Ereignisse, PlayerView/PlayerEvent, Rejection | Codex / Contracts | Rules, Runtime, Ai, Client |
| IF-03 | Rules, opaker MatchState, Projektion, Hostserialisierung | Codex / Rules; Fake in Testing | Runtime/Host und Tests |
| IF-04 | Session, Request, Cursor, Snapshot, Updates | Codex / Runtime; später Transport | Client, Host, Tests |
| IF-05 | Agent, kooperativer Think-Prozess, Budget/Profile | Codex / Ai; Fake in Testing | Runtime |
| IF-06 | Simulator und vorgeschlagene SimulatorFactory | Codex / Rules, Hostverdrahtung | Ai ohne Rules-Referenz |
| IF-07 | Contentquelle, Validierung, normalisierte Startdaten | Claude / Content | Host, Editor |
| IF-08 | injizierbare Uhr und freizugebende Hostpolicies | Codex / Runtime, FakeClock in Testing | Host, Tests |
| IF-11 | Hostfähigkeiten / Profilfreigabe | Codex / Host | Ai, Runtime |

IF-09/IF-10 des Claude-Vorschlags betreffen allgemeine KI-/Trainingsabstraktionen. Sie werden nicht in den Kernkatalog
übernommen, aber auch nicht neu vergeben; `ai-platform.md` bleibt ihr ausdrücklich nicht freigegebener Vorschlag.
