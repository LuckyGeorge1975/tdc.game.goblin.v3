# G.O.B.L.I.N. 2.0 – Vertragsentwurf v0

Status: Entwurf zur Prüfung (Stand 2026-12-07), nichts davon ist implementiert. Wird erst nach der Regelspezifikation finalisiert (D5). Signaturen sind Skizzen
(C#-ähnlich, nicht kompilierbar) und legen Semantik fest, nicht Syntax.
Grundlage: bisheriger Vertrag v1 (Altrepo: `docs/ARCHITECTURE_HANDOFF.md`, `src/core/CONTRACT.md`),
Entscheidungen aus der Diskussion, Antworten des Auftraggebers vom 2026-12-07.

---

## 0. Zielbild und Randbedingungen

| Nr | Randbedingung | Quelle |
|---|---|---|
| Z1 | Standalone im Browser (GitHub Pages, itch.io): Spiel Mensch–KI und KI–KI, regelbasierte KI bis „Mittel“, trainierte KI nur wenn Ressourcen reichen, außerdem Level-Editor. Kein Training. | Auftraggeber |
| Z2 | Grundsätzlich Client/Server. Später Multiplayer: rundenbasiert, aber live, mit Schachuhr (max. Zugzeit pro Spieler). | Auftraggeber |
| Z3 | Der Standalone-Pfad ist ein eingebetteter autoritativer Host. Es gibt keine zweite Logik. | abgeleitet |
| Z4 | Regelkern deterministisch, ohne I/O, ohne Uhr, ohne Zufall von außen. | Vertrag v1 |
| Z5 | KI sieht nie mehr als ein menschlicher Spieler an diesem Sitz. | Diskussion |
| Z6 | Regelwerk = OGRE (+ Erweiterungen) + eigene Erweiterungen (z. B. Wracks). Jede Regel hat eine Herkunft. | Auftraggeber |
| Z7 | Neues Repo, altes Repo nur lesend (Referenz/Orakel). | Auftraggeber |

Nicht-Ziele von v0: Lobby, Matchmaking, Authentifizierung, Persistenzformat des Servers,
Trainingswerkzeuge, UI-Gestaltung, konkrete KI-Algorithmen.

---

## 1. Assemblies und erlaubte Referenzen

| Assembly | Inhalt | Darf referenzieren |
|---|---|---|
| `Goblin.Domain` | Datenvokabular ohne Verhalten: Ids, `HexCoord`, Definitionen, `GameState`, `Command`, `GameEvent`, `PlayerView`, `MatchRecord` | nichts |
| `Goblin.Contracts` | Schnittstellen und Ergebnistypen (Abschnitte 3–8) | Domain |
| `Goblin.Rules` | `IRulesEngine`, `IViewProjector`, Match-Erzeugung, Simulation | Domain, Contracts |
| `Goblin.Ai` | Agenten, Profile, Modellinferenz | Domain, Contracts (**nie Rules**) |
| `Goblin.Content` | Schemas, Loader, Validatoren | Domain, Contracts |
| `Goblin.Runtime` | Session-Host, Sitze, Zugablauf, Uhr, Replay | Domain, Contracts (**nie Rules/Ai/Content direkt**) |
| `Goblin.Testing` | Fakes und abstrakte Vertragstests | Domain, Contracts |
| `Goblin.Client.Core` | ViewModels, Navigation, Präsentationszustand (kein UI-Toolkit) | Domain, Contracts |
| `Goblin.Client.App` | Views, Hex-Control, Startpunkt | Client.Core |
| `Goblin.Host.Standalone` | Komposition: Runtime + Rules + Ai + Content im selben Prozess | alle außer Client |
| `Goblin.Host.Server` (später) | dieselbe Runtime hinter ASP.NET Core/SignalR | alle außer Client |

Ein Architekturtest erzwingt die Tabelle. Zusätzlich gilt:
- `Domain` kennt keine I/O-, Zeit- und Zufalls-APIs (`System.IO`, `DateTime`, `Random`, `Guid.NewGuid`).
- `Client.Core` kennt kein UI-Toolkit.
- `Ai` darf keinen Typ aus dem Namespace `Goblin.Domain.Authoritative` (vollständiger `GameState`) referenzieren, nur `PlayerView`.

---

## 2. Domain (Vokabular)

**Ids** sind stark typisiert (`UnitId`, `SeatId`, `UnitTypeId`, `WeaponId`, `TerrainTypeId`,
`MissionId`, `RuleProfileId`, `ContentDigest`, `RuleRef`). Keine rohen Strings im Code.

**`HexCoord`**: ganzzahlig, axial. Die Content-Dateien dürfen Offset-Koordinaten verwenden,
umgerechnet wird ausschließlich in `Goblin.Content`. (Altes Format: `{x,y}`.)

**Definitionen** (unveränderlich, aus Content): `UnitDefinition` (Typ, Werte, Fähigkeiten),
`WeaponDefinition`, `TerrainDefinition`, `RuleProfile`, `MissionDefinition`.
- `RuleProfile` ist eine Menge aktivierter Regelmodule mit Herkunft (siehe Abschnitt 9). Es ist
  damit möglich, ein Profil „OGRE-pur“ und ein erweitertes Profil (z. B. mit Wracks) zu betreiben.
- `MissionDefinition` enthält Karte, Aufstellung, Ziele und **deklarative Ereignisse**
  (`Trigger { Condition, Actions }` aus einem geschlossenen Vokabular, keine Scripts).

**`GameState`** (autoritativ, vollständig, serialisierbar): `MatchId`, `RuleProfileId`,
`ContentDigest`, Karte, `UnitState`-Liste (sortiert nach `UnitId`), Sitze, `TurnNumber`,
`ActiveSeat`, `Phase`, `RngState`, `Status`, `StateVersion`.

**`Command`** (Absichten eines Sitzes) – Vorläufige Liste aus dem Altsystem, **vor Freigabe gegen die
Regelspezifikation zu prüfen**: `Move`, `Fire`, `Ram`, `FireArtillery`, `Load`, `Unload`,
`EndPhase`, `Resign`. Offen: Ist `SelectWeapon` ein Regelbefehl oder nur Ansicht (D5)?
Ein Befehl enthält nie Zeitstempel.

**`SystemCommand`** (nur Runtime): `TimeoutEndTurn`, `TimeoutForfeit`, `SeatAbandoned`.
Diese werden wie normale Befehle protokolliert.

**`GameEvent`** (fachliche Ergebnisse, vollständiger Zustand): `UnitMoved`, `ShotResolved`,
`UnitDamaged`, `UnitDestroyed`, `WreckCreated`, `PhaseChanged`, `TurnChanged`, `ObjectiveChanged`,
`GameEnded`, … Jedes Event trägt `StateVersion` und optional `RuleRef`.

**`PlayerView`**: der Zustand, den ein Sitz sehen darf (eigene Einheiten vollständig, gegnerische nur
wenn sichtbar, Karte, Phase, Zug, Sitzstatus). **`PlayerEvent`** ist die gefilterte Fassung eines
`GameEvent`. Gedächtnis („zuletzt gesehen“) ist reine Präsentation und gehört in `Client.Core`.

**`ViewState`** (Auswahl, Hover, Kamera, laufende Animation) ist nicht Teil der Domain.

---

## 3. Regelvertrag (`IRulesEngine`)

```
interface IRulesEngine
{
    Result<Step, Rejection> Apply(GameState state, SeatId actor, Command cmd);
    Result<Step, Rejection> ApplySystem(GameState state, SystemCommand cmd);
    AreaQuery QueryAreas(GameState state, UnitId unit);          // getrennt, siehe unten
    IReadOnlyList<LegalAction> LegalActions(GameState state, SeatId seat);
    GameState CreateMatch(MissionDefinition m, RuleProfile p, ContentDigest d, ulong seed);
}
record Step(GameState Next, IReadOnlyList<GameEvent> Events);
record Rejection(RejectionCode Code, RuleRef? Rule, IReadOnlyDictionary<string,string> Details);
record AreaQuery(HexSet MovementReachable, HexSet FireRange, HexSet LineOfSight, IReadOnlyList<UnitId> AttackableTargets);
```

Semantik:
1. **Rein und deterministisch.** Derselbe `(state, actor, cmd)` ergibt immer dasselbe `Step`.
   Ein Rejection ändert nichts, auch nicht `RngState`.
2. **Funktionale Schnittstelle, Implementierung frei.** Intern darf die Engine veränderlich arbeiten
   (Copy-on-Write), damit KI-Simulation und WASM nicht an Allokationen scheitern (D4).
3. **Ablehnungen sind Daten, keine Exceptions.** `Rejection.Rule` verweist auf die Regel-ID aus der
   Spezifikation.
4. `QueryAreas` trennt wie im Vertrag v1 Bewegungsreichweite, Feuerreichweite, Sichtlinie und
   angreifbare Ziele. `AttackableTargets` berücksichtigt Phase und Sichtbarkeit.
5. **Sichtbarkeit:** `IViewProjector` (in Rules) liefert `Project(state, seat) → PlayerView` und
   `Filter(events, seat) → PlayerEvent[]`. Nur dieser Weg erzeugt Sicht für Clients und KI.

---

## 4. KI-Vertrag

Die KI bekommt **keine** `IRulesEngine`.

```
interface IPlayerAgent
{
    ValueTask<AgentDecision> DecideAsync(DecisionContext ctx, CancellationToken ct);
}
record DecisionContext(PlayerView View, Phase Phase, IPlayerSimulator Sim,
                       ThinkBudget Budget, ulong Seed, AgentProfileRef Profile);
record AgentDecision(IReadOnlyList<Command> Plan, AgentDiagnostics? Info);
record ThinkBudget(TimeSpan SoftLimit, TimeSpan HardLimit, long? NodeLimit);

interface IPlayerSimulator            // arbeitet nur auf der Sicht des Sitzes
{
    IReadOnlyList<LegalAction> Legal(SimState s);
    SimStep Apply(SimState s, Command c);
    SimState Root { get; }
}
```

- **Informationsgrenze:** `IPlayerSimulator` wird aus `PlayerView` erzeugt (Determinisierung
  unbekannter Gegner ist AI-intern oder Teil der Simulation, nicht der Engine). Es gibt keinen
  Zugriff auf den autoritativen Zustand (D3).
- **Plan statt Einzelbefehl:** Die Runtime führt den ersten Befehl aus, projiziert neu und lässt die
  KI neu planen, wenn sich Sicht oder Lage ändert (Replanung). Ob sofort oder lazy, ist Policy der Runtime.
- **Zeit:** `ThinkBudget` kommt von der Runtime, nie von der KI selbst. `ct` wird ausnahmslos beachtet.
  Rückgabe nach `SoftLimit` mit bestem bisherigem Ergebnis ist erlaubt und erwünscht (anytime).
- **Profile sind Daten:**
  `AgentProfile { Id, NameKey, CostClass (Light|Medium|Heavy), Composition { Planner, Mover, Shooter }, ModelRef? }`.
  Zusammensetzung geschieht beim Erzeugen über `IAgentFactory`, nicht per `if` im Spiel.
- **Hostfähigkeit:** `IHostCapabilities { MaxCostClass, SupportsTrainedModels }`. Der Host filtert
  die verfügbaren Profile. Browser: `MaxCostClass = Medium`; trainierte Modelle nur, wenn der Host
  sie ausdrücklich zulässt. Keine automatische Benchmarkentscheidung (nicht reproduzierbar).
- **Modelle:** `ModelManifest { Id, Version, InputSchemaVersion, Digest }`. Eine Modellaktualisierung
  ist eine Inhaltsänderung mit Digest, nie implizit.
- **Determinismus der KI** ist nicht gefordert. Ihre Befehle werden protokolliert, damit sind
  Replays unabhängig von Gleitkomma- oder Plattformunterschieden der Inferenz.

---

## 5. Session-Vertrag (Client ↔ Host)

Der Client kennt nur `IGameSession`. Standalone: `LocalSession` (selber Prozess). Später:
`RemoteSession` (SignalR). Gleiche Semantik, gleiche Tests.

```
interface IGameSession
{
    Task<JoinResult> JoinAsync(JoinRequest r, CancellationToken ct);      // ContractVersion-Handshake
    Task<SubmitResult> SubmitAsync(CommandEnvelope e, CancellationToken ct);
    IAsyncEnumerable<SessionUpdate> UpdatesAsync(CancellationToken ct);
    Task<Snapshot> GetSnapshotAsync(CancellationToken ct);                // Wiedereinstieg
}
record CommandEnvelope(MatchId Match, SeatId Seat, long ClientSeq, long ExpectedVersion, Command Command);
record SubmitResult(Accepted | Rejected(Rejection) | Stale(long CurrentVersion));
abstract record SessionUpdate;   // EventsApplied(FromVersion, PlayerEvent[], StateHash?)
                                 // ClockUpdated, SeatStatusChanged, MatchEnded
record Snapshot(long Version, PlayerView View, ClockSnapshot? Clock);
```

- **Idempotenz:** Doppelt gesendete `ClientSeq` werden nicht doppelt ausgeführt.
- **Optimistische Versionierung:** `ExpectedVersion` verhindert, dass ein Befehl auf einem veralteten Stand wirkt.
- **Wiederverbindung:** `Snapshot` plus Events ab `Version`. Kein Client darf einen eigenen Spielzustand führen,
  nur eine Sicht.
- **Serialisierung:** Alle Typen aus Domain und Contracts müssen verlustfrei serialisierbar sein (polymorph mit
  Diskriminator). Ein Loopback-Vertragstest schickt die Standalone-Session durch die Serialisierung, damit der
  lokale und der entfernte Pfad nicht auseinanderlaufen. Im Normalbetrieb wird lokal nicht serialisiert.
- **Sitze:** Ein Sitz ist `Human` oder `Agent(profile)`. KI–KI-Partien sind Sitzkonfiguration, kein Sonderfall
  (Zuschauer: ein dritter, rein lesender Sitz mit eigener Projektion, optional mit Vollsicht für Auswertung).

---

## 6. Uhr (Runtime-Vertrag)

Die Uhr gehört **ausschließlich der Runtime**, nie den Rules.

```
record ClockPolicy(ClockMode Mode,            // zunächst nur: None | PerTurnCap (Zeit pro Spielerrunde)
                   TimeSpan? PerTurnCap,
                   TimeoutAction OnTimeout,   // ForceEndTurn | Forfeit (Details später)
                   TimeSpan LatencyGrace);
interface IClock { long NowTicks { get; } }   // injizierbar; Tests nutzen FakeClock
```

- Die Zeitquelle ist die **Hostuhr** (monoton). Die Clientanzeige ist nur eine Schätzung.
- Läuft die Zeit ab, erzeugt die Runtime einen `SystemCommand` (z. B. `TimeoutEndTurn`), der wie jeder Befehl
  protokolliert wird. Die Rules sehen nur diesen Befehl, nie die Zeit. Damit bleibt ihr Verhalten reproduzierbar.
- Nur aktive menschliche Sitze haben Uhr. KI-Sitze arbeiten mit `ThinkBudget`.
  Im Standalone-Spiel ist `ClockMode.None` zulässig.
- Pausen: Animationen und Darstellung verbrauchen keine Spielerzeit. Verbindungsverlust: Policy
  (Wartezeit, dann `SeatAbandoned`) ist festzulegen (D1).

---

## 7. Content-Vertrag

```
interface IContentSource { ValueTask<ContentPack> LoadAsync(ContentRequest r, CancellationToken ct); }
record ContentPack(ContentDigest Digest, ...Definitions);
record ContentError(string File, string Path, ContentErrorCode Code, string Message);
interface ILevelValidator { ValidationResult Validate(MissionDefinition m, RuleProfile p); }
```

- Pakete sind getrennt: `rules` (Einheiten, Waffen, Gelände), `levels`, `ai`, `presentation`, `l10n`.
  `rules` kennt keine Grafiken oder Texte. `presentation` und `l10n` verweisen nur per Id auf `rules`.
- Jedes Paket trägt `schemaVersion`. Der Loader validiert Schema **und** Referenzen (jede Id muss auflösbar sein).
  Unbekannte Ids sind Fehler, keine Warnungen.
- Der `ContentDigest` des Regelpakets wird im `GameState` und im `MatchRecord` festgehalten.
- **Quellen:** eingebettet (Standalone), Datei (Desktop), HTTP (später). Der Level-Editor im Browser erzeugt Level,
  die als **nicht vertrauenswürdig** gelten: Größenlimits, Schemaprüfung, `ILevelValidator`.
- Der Editor nutzt dieselben Validatoren wie das Spiel. Er ist ein Client, kein eigener Regelweg.

---

## 8. Replay und Determinismus

```
record MatchRecord(int FormatVersion, string RulesVersion, ContentDigest Digest, string RngAlgorithm,
                   MissionId Mission, RuleProfileId Profile, ulong Seed,
                   IReadOnlyList<RecordEntry> Entries, IReadOnlyList<Checkpoint> Checkpoints);
record RecordEntry(long Version, SeatId? Seat, CommandOrSystem Command, long HostTicks);
record Checkpoint(long Version, StateHash Hash);
```

Regeln für alles, was im Regelkern läuft:
- nur Ganzzahlarithmetik, keine `float`/`double`;
- kein `DateTime`, `Random`, `Guid`, keine Reihenfolgeabhängigkeit von Dictionaries/Hashsets;
- Einheiten, Ereignisse und Trigger werden in definierter Reihenfolge (aufsteigende Id) verarbeitet;
- `RngState` ist Teil des Zustands, der Algorithmus ist im Vertrag benannt (Implementierung getrennt testbar);
- kanonische Serialisierung für `StateHash`.

Ein Replay ist erst gültig, wenn alle `Checkpoints` reproduziert werden. Jedes Replay ist ein Test.
`HostTicks` ist reine Information und beeinflusst die Regeln nicht.

---

## 9. Spezifikationsanbindung

- Jede Regel hat eine **stabile ID** (z. B. `R-MOV-012`) und eine **Herkunft**:
  `OGRE-Basis` | `OGRE-Erweiterung(<Titel>)` | `GOBLIN-Erweiterung` (z. B. Wracks) | `Katalog`.
- Die Spezifikation formuliert Regeln **in eigenen Worten** und verweist auf Abschnitte der
  Originalregelwerke, ohne deren Text zu übernehmen. Der Auftraggeber prüft gegen die Bücher.
- `Rejection.Rule`, Testnamen und `RuleProfile`-Module referenzieren diese IDs.
- Die Datentabellen (Einheiten, Waffen, Gelände) werden aus `content/rules` generiert, die Semantik
  bleibt handgeschriebene Spezifikation. Die Implementierung ist nie ihre eigene Quelle.
- Die alten Replays (`tests/fixtures`) sind nur **Orakel-Kandidaten**: pro Regel entscheidet der Auftraggeber
  „übernehmen / korrigieren / bewusst ändern“. Übernommene Fixtures werden einmalig kuratiert in das neue
  Repo kopiert, mit Herkunft (Commit-Hash des Altrepos), nicht verlinkt.

---

## 10. Fehler und Versionierung

- Rejection statt Exception für fachliche Ablehnung. Exceptions nur für Programmierfehler.
- Eine `ContractVersion` in `Goblin.Contracts`, Handshake bei `JoinAsync`.
- Brechende Änderungen: ein einziger Migrations-PR über alle Konsumenten, nur an definierten
  Synchronisationspunkten zwischen Arbeitswellen. Keine `[Obsolete]`-Zyklen, kein Parallelbetrieb alt/neu.

---

## 11. Testvertrag (`Goblin.Testing`)

- `FakeRules` (skriptgesteuert, **keine Regellogik**), `ScriptedAgent`, `InMemorySession`, `FakeClock`.
- Abstrakte Vertragstests (`RulesEngineContract`, `SessionContract`, `AgentContract`, `ContentSourceContract`),
  die gegen Fake **und** echte Implementierung laufen.
- Replay-Konformität, Loopback-Serialisierung, Architekturtests und ein WASM-Kompatibilitätsbuild laufen in der CI.

---

## 12. Offene Entscheidungen (vor Freigabe)

| Nr | Frage | Optionen | Empfehlung |
|---|---|---|---|
| D1 | Uhr-Semantik | **Beschlossen:** Zeit pro Spielerrunde, kein absolutes Zeitkonto. Details (Timeout-Aktion, Verbindungsverlust, Runde = alle Phasen?) später. | – |
| D2 | Koordinaten | axial ganzzahlig / cube | axial, Umrechnung nur im Content |
| D3 | Unbekannte Gegner in der KI-Simulation | ignorieren / Annahmen (Determinisierung) / nur sichtbare Gegner | nur sichtbare + einfache Annahme; konkret mit KI-Rolle im Vertragsreview |
| D4 | Zustandsrepräsentation | unveränderliche Records / Copy-on-Write intern | Schnittstelle funktional, Implementierung nach WASM-Messung |
| D5 | Befehlsliste | **Beschlossen:** zuerst Regelspezifikation, Befehle werden daraus abgeleitet | Altliste nur als Hinweis |
| D6 | Aufgabenverwaltung | Anforderung beschlossen: Tracking muss von mehreren Rechnern und Agenten problemlos zugreifbar sein. Umsetzung (Vorschlag): GitHub Issues | Codex/Copilot-Einschätzung erbeten |
