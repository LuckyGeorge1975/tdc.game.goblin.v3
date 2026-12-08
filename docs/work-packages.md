# Arbeitspakete (Vorschlag)

Stand: 2026-12-08. Status: **Vorschlag, nicht freigegeben.** Konkretisiert `plan.md` (Phasen P0–P6) in einzeln vergebbare Pakete
mit festen Schnittstellen. Wie `plan.md` gilt diese Datei nur, bis die Pakete als GitHub-Issues geführt werden (keine zweite
Wahrheit). Verbindlich bleiben `AGENTS.md` und `decisions.md`. Unsicherheiten ⚠U-n: `decisions.md` bzw. Abschnitt 6.
Die wiederverwendbare KI-/Trainingsschicht (WP-70 ff.) ist in `ai-platform.md` beschrieben.

## 1. Arbeitsteilung (Vorschlag)

- **Codex führt**: Architect-Rolle (Projektstruktur, Verträge, Integration) und die großen Kernmodule.
- **Claude** übernimmt gezielte, klar abgegrenzte Pakete und reviewt. Er schreibt nur in die Schreibbereiche des jeweiligen Pakets.
- **Entwickler ≠ Reviewer** (V-10): Jedes Paket hat einen Entwickler und einen Reviewer des anderen Anbieters. Spalte „Dev / Rev“.
- Gleichzeitig schreibend: 2–4 Pakete (⚠U-3). Wellen in Abschnitt 3 zeigen, was parallel laufen kann.
- Pakete sind erst Aufträge, wenn sie als Issue mit Label `approved` vorliegen (`AGENTS.md` Regel 1). Das ist ein Vorschlag, keine Freigabe.

## 2. Verfahren für Schnittstellen

Eine Schnittstelle gilt als **eingefroren**, wenn (a) sie in `contracts.md` ohne ⚠-Vorbehalt steht, (b) `Goblin.Testing` einen Fake und
einen abstrakten Vertragstest dafür enthält und (c) Challenger-Review (anderer Anbieter) erfolgt ist. Ein Paket darf starten,
wenn seine „Braucht“-Schnittstellen eingefroren **oder** als Fake verfügbar sind; es darf nie gegen eine mündliche Absprache bauen.
Änderungen an eingefrorenen Schnittstellen laufen als ein Migrations-PR über alle Konsumenten (V-18).

## 3. Abhängigkeiten und Wellen

```
Welle 0 (sofort, voneinander unabhängig)
  WP-00 Projektstruktur      WP-10 Spezifikationskern (a–d)      WP-70 Tdc.Ai.Core (nur Spielzeugspiele)
  WP-20a Ids/HexCoord/Definitionen (spezifikationsunabhängig)

Welle 1
  WP-20c Session-/Replay-/Clock-/Content-Typen   WP-40a Hexgeometrie (nur HexCoord)   WP-72a Datenformate (ExperienceFile/ModelPackage)
  WP-10 abgeschlossen -> WP-20b Command/Event/PlayerView -> Vertrag v1 (P2)

Welle 2 (nach Vertrag v1, parallel gegen Fakes)
  WP-30 Testing   WP-40 Rules   WP-50 Runtime   WP-60 Content   WP-71 Goblin.Ai   WP-80 Client.Core

Welle 3
  WP-81 Stack-Check (P3)  ->  WP-82 Client.App/Köpfe  ->  WP-90 Walking Skeleton (P4) + Wechseltest
  WP-72 Training / Trainierte KI (nach P4; P5)
```

Die Reihenfolge Spezifikation → Verträge v1 → Stack-Check (B-5, B-11, ⚠U-16) bleibt. Vorgezogen werden nur die Teile, die nicht aus der
Spezifikation abgeleitet werden: Ids, `HexCoord`, Session/Replay/Clock/Content-Typen (WP-20a/c) sowie der spielunabhängige KI-Kern (WP-70).

## 4. Paketkatalog

Schreibbereiche folgen `working-model.md`. „Dev / Rev“ = Vorschlag. „Fertig, wenn“ kürzt die Akzeptanzkriterien (Prüfbefehl immer
`dotnet build` + `dotnet test` des Moduls, dazu Architekturtests).

| ID | Paket | Stufe | Schreibbereich | Dev / Rev | Braucht | Liefert | Fertig, wenn |
|---|---|---|---|---|---|---|---|
| WP-00 | Projektstruktur (= WO-0, `plan.md`) | Vertrag/Arch. | Wurzelkonfig, `src/Goblin.Contracts` (leer), `tests/Goblin.Architecture.Tests`, `.github/**` | Codex / Claude | Freigabe, .NET-SDK (⚠U-13, ⚠U-18) | baubares Gerüst, Architekturregeln inkl. `Tdc.*`-Regeln | grün auf Windows+Linux; Negativtest schlägt an |
| WP-10a | Spec `TRN`, `OBJ` (Züge, Phasen, Sieg) | Regel | `docs/spec/**` | Claude / Codex | Zugriff auf Altrepo (⚠U-20) | Entwurf, Status Ist-Kandidat | Auftraggeber gibt Bereich frei |
| WP-10b | Spec `MOV`, `TER`, `LOS` | Regel | `docs/spec/**` | Claude / Codex | wie 10a | wie 10a | wie 10a |
| WP-10c | Spec `FIR`, `DMG` | Regel | `docs/spec/**` | Claude / Codex | wie 10a | wie 10a | wie 10a |
| WP-10d | Spec `UNT`/`WPN` (Mindestmenge), `profiles.md` | Regel | `docs/spec/**` | Claude / Codex | wie 10a | wie 10a | wie 10a |
| WP-20a | Verträge: Ids, `HexCoord`, Definitionen, `RuleProfile` | Vertrag | `src/Goblin.Contracts/**` | Codex / Claude | WP-00 | IF-01 | Typen + Serialisierungstest, Architekturtest grün |
| WP-20c | Verträge: Session, Replay, Clock, Content, KI-Vertrag (`contracts.md` §4–8) | Vertrag | `src/Goblin.Contracts/**`, `docs/contracts.md` | Codex / Claude | WP-20a | IF-04, IF-05, IF-07, IF-08, IF-11 | Typen eingefroren (Abschnitt 2) |
| WP-20b | Verträge: `Command`, `GameEvent`, `PlayerView`, `Rejection`-Codes | Vertrag | `src/Goblin.Contracts/**`, `docs/contracts.md` | Codex / Claude | WP-10 abgeschlossen | IF-02, IF-03 | Befehlsliste aus der Spezifikation abgeleitet; Vertrag v1 freigegeben |
| WP-30 | `Goblin.Testing`: `FakeRules`, `ScriptedAgent`, `InMemorySession`, `FakeClock`, abstrakte Vertragstests | Feature | `src/Goblin.Testing/**`, `tests/Goblin.Integration.Tests/**` | Claude / Codex | IF-01..IF-08 | Fakes + `*Contract`-Tests | Pflichtfälle aus `contracts.md` §11 laufen gegen Fake |
| WP-40a | `Goblin.Rules`: Hexgeometrie (Distanz, Linie, Ring, Nachbarschaft) | Feature | `src/Goblin.Rules/Geometry/**` + Tests | Codex / Claude | IF-01 | interne Bibliothek | Property-Tests, keine Gleitkommaarithmetik |
| WP-40b | Rules: Zustand, `CreateMatch`, RNG, Serialisierung, `StateHash` | Feature | `src/Goblin.Rules/**` | Codex / Claude | IF-01, IF-03 | `MatchState` (opak), Hash/Serialize | Hash stabil über Plattformen; Rundreise |
| WP-40c | Rules je Bereich (`TRN`, `MOV`, `LOS`, `FIR`, `DMG`, `OBJ` …) | Feature | `src/Goblin.Rules/**`, `content/rules/**` | Codex / Claude | WP-10x freigegeben, IF-02/03 | `IRulesEngine.Apply/QueryAreas/LegalActions` | jede Regel mit ID, Test referenziert ID |
| WP-40d | Rules: `IViewProjector` | Feature | `src/Goblin.Rules/**` | Codex / Claude | IF-02, WP-40b | `PlayerView`, `Filter` (Vorher/Nachher) | Sichttests, keine Information zu viel (⚠U-9) |
| WP-40e | Rules: `ISimulatorFactory` (Sicht → `IPlayerSimulator`) | Feature | `src/Goblin.Rules/**` | Codex / Claude | IF-06 | IF-06 | Simulator greift nie auf autoritativen Zustand (⚠U-11) |
| WP-50a | Runtime: Sessionkern (Warteschlange je Partie, Versionierung, Idempotenz, `SubscribeAsync`) | Feature | `src/Goblin.Runtime/**` | Codex / Claude | IF-03 (FakeRules), IF-04 | `IGameSession` | `SessionContract` grün, Pflichtfälle |
| WP-50b | Runtime: Replay-Aufnahme/-Wiedergabe, Checkpoints | Feature | `src/Goblin.Runtime/**` | Codex / Claude | IF-03, IF-04 | `MatchRecord` | Replay einer Editor-Mission auf frischem Rechner (⚠U-8) |
| WP-50c | Runtime: Uhr, `SystemCommand`, Timeouts | Feature | `src/Goblin.Runtime/**` | Codex / Claude | IF-08 | `ClockPolicy`-Umsetzung | `FakeClock`-Tests; Rules kennen keine Zeit |
| WP-50d | Runtime: Think-Treiber (kooperative Schritte, Budget, Fallback) | Feature | `src/Goblin.Runtime/**` | Codex / Claude | IF-05 | KI-Sitze in Partien | Fallback-Fälle aus `contracts.md` §11 |
| WP-50e | `Host.Standalone` (Komposition) + Loopback-Serialisierungstest | Feature | `src/Goblin.Host.Standalone/**` | Codex / Claude | WP-40, 50a–d, 60, 71 | lauffähiger Host | Loopback-Test grün |
| WP-60 | Content: Schemas, Loader, Validatoren, eingebettete Quelle, Regeldaten | Feature | `src/Goblin.Content/**`, `content/schemas/**`, `content/levels/**`, `content/l10n/**` | Claude / Codex | IF-01, IF-07 | `IContentSource`, `ILevelValidator` | unbekannte Id = Fehler; Editor-Level nicht vertrauenswürdig |
| WP-70 | `Tdc.Ai.Core`: Abstraktionen, MCTS-Suche, Heuristik-Baseline, kooperatives `Step`, Spielzeugspiele | Feature | `src/Tdc.Ai.Core/**`, `tests/Tdc.Ai.Core.Tests/**` | Claude / Codex | WP-00 | IF-09 (`ai-platform.md` §3) | Spielzeugspiele laufen ohne Änderung am Kern; Architekturregeln §6 grün |
| WP-71a | `Goblin.Ai`: Adapter (`IPlayerSimulator` → `IForwardModel`, Kodierer, Aktionscodec) | Feature | `src/Goblin.Ai/**` | Claude / Codex | IF-02, IF-05, IF-06, IF-09 | Adapter | läuft gegen `FakeRules`-Simulator |
| WP-71b | `Goblin.Ai`: Regelbasierte Baseline (Light) | Feature | `src/Goblin.Ai/**`, `content/ai/**` | Claude / Codex | WP-71a | `IPlayerAgent` | `AgentContract` grün, gültige Pläne |
| WP-71c | `Goblin.Ai`: Medium (Suche) und `IAgentFactory`/Profile/`IHostCapabilities` | Feature | `src/Goblin.Ai/**`, `content/ai/**` | Claude / Codex | WP-70, 71a | Profile als Daten | Budget-/Fallbacktests, Browser-Kostenklasse |
| WP-72a | Datenformate `ExperienceFile`, `ModelPackage` + Leser/Schreiber + Inferenz | Feature | `src/Tdc.Ai.Core/**`, `src/Tdc.Ai.Training/**` | Claude / Codex | WP-70 | IF-10 | Rundreise, Spielzeugspiel lernt messbar |
| WP-72b | Training: Selbstspiel, Arena, Trainer-Anbindung, `tools/Goblin.Training` | Feature | `src/Tdc.Ai.Training/**`, `tools/**` | Claude / Codex | WP-72a, WP-50, 40 | trainiertes `ModelPackage` | Arena-Ergebnis im Issue, Digest in `content/ai/` |
| WP-80 | `Client.Core`: ViewModels, Navigation, Präsentationszustand gegen `IGameSession` | Feature | `src/Goblin.Client.Core/**` | Codex / Claude | IF-04, WP-30 | ViewModels ohne UI-Toolkit | läuft gegen `InMemorySession` |
| WP-81 | Stack-Check Avalonia/WASM (P3, Wegwerfcode) | Feature | nicht gemerged | Claude / Codex | Vertrag v1 | Zahlen zu ⚠U-1/2/12/19, Entscheidung O-1 | Messwerte im Issue |
| WP-82 | `Client.App`, `Client.Desktop`, `Client.Browser` | Feature | `src/Goblin.Client.*/**`, `content/presentation/**` | Codex / Claude | O-1, WP-80 | Köpfe (Composition Roots) | Mensch–KI-Partie läuft |
| WP-90 | Walking Skeleton + Wechseltest (P4) | Feature | `tests/Goblin.Integration.Tests/**` | beide | WP-40..82 | Abnahme | `working-model.md` Wechseltest bestanden (⚠U-4) |

Die Spalte „Dev / Rev“ ist ein Vorschlag, der die Stärken nutzt (Claude: Spezifikationsextraktion, Fakes/Tests, spielunabhängiger
KI-Kern, Content; Codex: Verträge, Regelkern, Runtime), und sich bei Auslastung (⚠U-3) umdrehen darf, solange Entwickler ≠ Reviewer bleibt.

## 5. Schnittstellenkatalog

Alle Schnittstellen stehen in `contracts.md` bzw. `ai-platform.md`. Spalte „Schreiber“ ist die einzige Rolle, die sie ändern darf.

| ID | Schnittstelle | Schreiber | Anbieter (implementiert) | Konsumenten | Stand |
|---|---|---|---|---|---|
| IF-01 | Vokabular: Ids, `HexCoord`, Definitionen, `RuleProfile`, `MissionDefinition` | Architect | Contracts | alle | Entwurf (`contracts.md` §2) |
| IF-02 | `Command`, `GameEvent`, `PlayerView`, `PlayerEvent`, `Rejection`/`RuleRef` | Architect | Contracts | Rules, Runtime, Ai, Client | **offen, aus Spezifikation abzuleiten** (B-5) |
| IF-03 | `IRulesEngine`, `IViewProjector`, `Step`, `MatchState` (opak) | Architect | Rules | Runtime | Entwurf (§3) |
| IF-04 | `IGameSession`, `CommandEnvelope`, `SessionUpdate`, `Snapshot` | Architect | Runtime (später `RemoteSession`) | Client.Core | Entwurf (§5) |
| IF-05 | `IPlayerAgent`, `IThinkProcess`, `DecisionContext`, `AgentProfile`, `IAgentFactory` | Architect | Ai | Runtime | Entwurf (§4); `ModelManifest` → `ModelRef` (`ai-platform.md` §2) |
| IF-06 | `IPlayerSimulator`, **neu** `ISimulatorFactory` (Sicht → Simulator) | Architect | Rules | Ai (über Host) | **neu**, `ai-platform.md` §2 |
| IF-07 | `IContentSource`, `ILevelValidator`, `ContentPack`, `ContentError` | Architect | Content | Host, Client (Editor) | Entwurf (§7) |
| IF-08 | `IClock`, `ClockPolicy`, `SystemCommand` | Architect | Runtime | Runtime, Tests | Entwurf (§6) |
| IF-09 | `Tdc.Ai.Core`: `IForwardModel`, `IEvaluator`, `ISearch`, `IThinkProcess<T>`, `IObservationEncoder`, `IActionCodec`, `IInferenceModel` | AI | `Tdc.Ai.Core` | `Goblin.Ai`, Training | **neu**, `ai-platform.md` §3 |
| IF-10 | `ExperienceFile`, `ModelPackage` (Dateiformate, versioniert) | AI | `Tdc.Ai.*` | Trainer, `Goblin.Ai` | **neu**, `ai-platform.md` §4 |
| IF-11 | `IHostCapabilities`, `ClockPolicy`-Konfiguration | Architect | Host | Ai, Runtime | Entwurf (§4, §6) |

Kopplungsregel: Zwei Pakete verständigen sich nie direkt. Fehlt eine Schnittstelle, wird sie als Issue für den Schreiber beantragt;
bis dahin wird gegen den Fake aus WP-30 gebaut (`AGENTS.md` Regel 10).

## 6. Neue offene Punkte und Unsicherheiten (Vorschlag für `decisions.md`)

| Nr | Punkt | Wirkung | Klärung |
|---|---|---|---|
| O-10 | Trainer in C# oder extern (z. B. Python)? Empfehlung: Selbstspiel in C#, Trainer austauschbar über `ExperienceFile`/`ModelPackage` | Toolchain, Reproduzierbarkeit | Auftraggeber, vor WP-72b |
| O-11 | Namenspräfix `Tdc.*` für spielunabhängige Assemblies | Namensraum | Auftraggeber |
| U-18 | Plan nennt .NET 10 LTS (V-2); lokal installiert sind SDK 9.0.200 und 9.0.304, kein SDK 10 (Prüfung 2026-12-08) | `global.json`-Pin, WP-00 | SDK-Stand vor WP-00 festlegen |
| U-19 | Modellinferenz im Browser: reine C#-Inferenz vs. ONNX Runtime (Browser-Eignung nicht geprüft) | Browser-KI „Trainiert“ (B-2) | Messung in WP-81/72a |
| U-20 | Zugriff auf das Altrepo für Spezifikationsextraktion (lokal/Cloud) nicht geprüft | WP-10 | Auftraggeber nennt Quelle |

Zur Aufnahme in `decisions.md` (Pfleger übernimmt nach Freigabe; diese Datei ändert `decisions.md` nicht):
- **V-26** Spielunabhängige Assemblies `Tdc.Ai.Core` und `Tdc.Ai.Training` im selben Repo mit Architekturverboten; Extraktion erst bei einem zweiten Spiel (`ai-platform.md`).
- **V-27** Arbeitsteilung: Codex führt, Claude gezielte Pakete und Reviews, Entwickler ≠ Reviewer (V-10).
- **V-28** Schnittstellenfreeze-Verfahren (Abschnitt 2).
