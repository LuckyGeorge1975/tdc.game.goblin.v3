# Verträge (Entwurf v1)

Stand: 2026-12-07. Status: **Entwurf**. Wird nach dem Spezifikationskern (B-5) finalisiert; Befehle, Events und Sichtbarkeit
werden aus der Spezifikation abgeleitet. Signaturen sind Skizzen (C#-ähnlich, nicht kompilierbar) und legen Semantik fest,
nicht Syntax. Unsicherheiten ⚠U-n siehe `decisions.md`.

Änderungen gegenüber v0 (aus den Codex-Reviews): geschlossene Replays, lückenloser Snapshot/Stream, kooperative KI-Schritte,
Sichtprojektion mit Vorher/Nachher, Composition Roots, opaker Zustand statt separater Domain-Assembly.

## 1. Assemblies und erlaubte Referenzen

| Assembly | Inhalt | Darf referenzieren |
|---|---|---|
| `Goblin.Contracts` | Vokabular (Ids, `HexCoord`, Definitionen, `Command`, `GameEvent`, `PlayerView`, `MatchRecord`), Schnittstellen, opaker Zustandshandle `MatchState`. Keine Logik | nichts |
| `Goblin.Rules` | Regelkern; **besitzt die Struktur des autoritativen Zustands** (`MatchState` ist dort konkret) | Contracts |
| `Goblin.Ai` | Agenten, Profile, Modellinferenz | Contracts (**nie Rules**) |
| `Goblin.Content` | Schemas, Loader, Validatoren | Contracts |
| `Goblin.Runtime` | Session-Host, Sitze, Zugablauf, Uhr, Replay; kennt `IRulesEngine` nur als Interface | Contracts |
| `Goblin.Testing` | Fakes, abstrakte Vertragstests | Contracts |
| `Goblin.Client.Core` | ViewModels, Navigation, Präsentationszustand (kein UI-Toolkit) | Contracts |
| `Goblin.Client.App` | Views, Controls (Bibliothek) | Client.Core |
| `Goblin.Host.Standalone` | Komposition Runtime + Rules + Ai + Content im selben Prozess (Bibliothek) | Contracts, Runtime, Rules, Ai, Content |
| `Goblin.Client.Desktop`, `Goblin.Client.Browser` | ausführbare Köpfe = **Composition Roots**: verdrahten `Client.App` mit `Host.Standalone` | Client.App, Host.Standalone |
| später: `Goblin.Host.Server`, `Goblin.Transport` | derselbe Runtime hinter ASP.NET Core/SignalR, Wire-Format, `RemoteSession` | Runtime, Contracts |

ViewModels erhalten `IGameSession` nur über den Konstruktor. Erst die Köpfe kennen konkrete Implementierungen.
Architekturtests erzwingen die Tabelle sowie: `Contracts` ohne I/O-, Zeit- und Zufalls-APIs (`System.IO`, `DateTime`,
`Random`, `Guid.NewGuid`); `Client.Core` ohne UI-Toolkit; `Ai` ohne Referenz auf `Rules`. Weitere Projekte (Theme, Controls,
Transport …) entstehen erst bei Bedarf.

## 2. Vokabular (in `Goblin.Contracts`)

- **Ids**, stark typisiert: `UnitId`, `SeatId`, `UnitTypeId`, `WeaponId`, `TerrainTypeId`, `MissionId`, `RuleProfileId`,
  `ContentDigest`, `RuleRef`.
- **`HexCoord`**: ganzzahlig, axial. Offsets im Content werden nur in `Goblin.Content` umgerechnet. (O-8)
- **Definitionen** (unveränderlich): `UnitDefinition`, `WeaponDefinition`, `TerrainDefinition`, `RuleProfile`,
  `MissionDefinition` (Karte, Aufstellung, Ziele, deklarative Trigger aus einem geschlossenen Vokabular, keine Scripts).
  `RuleProfile` = Menge aktivierter Regelmodule mit Herkunft; damit sind „OGRE-pur“ und erweiterte Profile (Wracks) möglich.
- **`MatchState`**: opaker Handle des autoritativen Zustands. Sichtbar sind nur Zusammenfassung (`StateVersion`,
  `ActiveSeat`, `Phase`, `Status`). Serialisierung, Hash und Projektion laufen ausschließlich über Rules-Schnittstellen.
- **`Command`**: Absichten eines Sitzes. Die endgültige Liste wird **aus der Spezifikation** abgeleitet (B-5). Hinweis aus dem
  Altrepo (nicht verbindlich): Move, Fire, Ram, FireArtillery, Load, Unload, EndPhase, Resign. Kein Befehl enthält Zeit.
- **`SystemCommand`** (nur Runtime): `TimeoutEndTurn`, `TimeoutForfeit`, `SeatAbandoned`; wird wie jeder Befehl protokolliert.
- **`GameEvent`**: fachliche Ergebnisse mit `StateVersion` und optional `RuleRef`.
- **`PlayerView`**: was ein Sitz sehen darf. **`PlayerEvent`**: gefilterte Fassung. ⚠U-9: Eine persistente
  „Zuletzt gesehen“-Regel gibt es nicht, bis O-2 entschieden ist. Clients dürfen lokal Marker rendern; sie gehören nicht zur
  Information und gehen nicht in die KI ein.
- **`ViewState`** (Auswahl, Hover, Kamera, Animation) ist kein Vertragstyp, sondern Sache von `Client.Core`.

## 3. Regelvertrag

```
interface IRulesEngine
{
    Result<Step, Rejection> Apply(MatchState s, SeatId actor, Command cmd);
    Result<Step, Rejection> ApplySystem(MatchState s, SystemCommand cmd);
    AreaQuery QueryAreas(MatchState s, UnitId unit);   // Bewegung, Feuerreichweite, Sichtlinie, angreifbare Ziele getrennt
    IReadOnlyList<LegalAction> LegalActions(MatchState s, SeatId seat);
    MatchState CreateMatch(StartSnapshot start, ulong seed);
    StateHash Hash(MatchState s);          // nur host-intern und für Replays/Tests, nie an Clients
    byte[] Serialize(MatchState s);  MatchState Deserialize(byte[] data);
}
interface IViewProjector
{
    PlayerView Project(MatchState s, SeatId seat);
    PlayerUpdate Filter(MatchState before, Step step, SeatId seat);  // Vorher+Nachher => Sichtwechsel (Contact erscheint/verschwindet) ableitbar
}
record Step(MatchState Next, IReadOnlyList<GameEvent> Events);
record Rejection(RejectionCode Code, RuleRef? Rule, IReadOnlyDictionary<string,string> Details);
```

1. Rein und deterministisch. Derselbe `(state, actor, cmd)` ergibt dasselbe `Step`. Eine Ablehnung ändert nichts,
   auch nicht den Zufallszustand.
2. Funktional nach außen; innen darf Rules veränderlich arbeiten (Copy-on-Write). ⚠U-12
3. Ablehnungen sind Daten mit Regel-ID, keine Exceptions.
4. Nur `IViewProjector` erzeugt Sicht für Clients und KI. Der autoritative Zustand und sein Hash verlassen den Host nicht.

## 4. KI-Vertrag (kooperativ, ⚠U-2)

Die KI erhält **keine** `IRulesEngine`.

```
interface IPlayerAgent { IThinkProcess Begin(DecisionContext ctx); }
interface IThinkProcess
{
    ThinkStatus Step(ThinkSlice slice);        // begrenzter Rechenschritt, kehrt zurück (Browser: zwischen UI-Frames)
    AgentDecision? BestSoFar { get; }
    void Cancel();
}
record DecisionContext(PlayerView View, Phase Phase, IPlayerSimulator Sim, ThinkBudget Budget, ulong Seed, AgentProfileRef Profile);
record ThinkSlice(int MaxNodes, TimeSpan SoftWall);      // Richtwerte, keine Garantie
record ThinkBudget(int TotalNodes, TimeSpan SoftTotal);
record AgentDecision(IReadOnlyList<Command> Plan, AgentDiagnostics? Info);
```

- Die Runtime ruft `Step` wiederholt auf: im Browser zwischen UI-Frames, auf Desktop/Server wahlweise im Hintergrund.
  **Es gibt keine Garantie eines harten Echtzeitlimits.** Ein einzelnes `Simulator.Apply` muss kurz sein.
- Bei überschrittenem Budget nimmt die Runtime `BestSoFar`; fehlt es oder ist der Plan leer/ungültig, greift ein definierter
  Fallback (billigstes Profil, sonst `EndPhase`). Der Fehlerfall wird als Diagnose protokolliert.
- `IPlayerSimulator` entsteht aus der `PlayerView`. Er hat keinen Zugriff auf den autoritativen Zustand. ⚠U-11
- Profile sind Daten: `AgentProfile { Id, NameKey, CostClass (Light|Medium|Heavy), Composition { Planner, Mover, Shooter }, ModelRef? }`,
  erzeugt über `IAgentFactory`. Der Host filtert nach `IHostCapabilities { MaxCostClass, SupportsTrainedModels }`; Browser:
  `MaxCostClass = Medium`, Trainiert nur ausdrücklich freigegeben (B-2). Kein automatischer Benchmark (nicht reproduzierbar).
- Modelle: `ModelManifest { Id, Version, InputSchemaVersion, Digest }`. Aktualisierung = Inhaltsänderung mit Digest.
- KI-Entscheidungen müssen nicht deterministisch sein; ihre Befehle werden protokolliert.

## 5. Session-Vertrag (lückenlos)

```
interface IGameSession
{
    Task<JoinResult> JoinAsync(JoinRequest r, CancellationToken ct);      // ContractVersion-Handshake
    Task<SubmitResult> SubmitAsync(CommandEnvelope e, CancellationToken ct);
    Task<Subscription> SubscribeAsync(long? afterVersion, CancellationToken ct);   // atomar
}
record Subscription(Snapshot? Initial, IAsyncEnumerable<SessionUpdate> Updates);
record CommandEnvelope(MatchId Match, SeatId Seat, long ClientSeq, long ExpectedVersion, Command Command);
record SubmitResult(Accepted | Rejected(Rejection) | Stale(long CurrentVersion) | Conflict);
abstract record SessionUpdate(long ToVersion);   // EventsApplied, VersionAdvanced, ClockUpdated, SeatStatusChanged, MatchEnded
record Snapshot(long Version, PlayerView View, ViewHash Hash, ClockSnapshot? Clock);
```

- **Atomarer Start:** `SubscribeAsync(null)` liefert `Initial` (Version V) und danach lückenlos die Updates ab V+1.
  `SubscribeAsync(N)` liefert nur Updates ab N+1, wenn N im Wiederholungsfenster liegt, sonst `Initial` (Resync).
- **Kein Versionsloch:** Jedes Update trägt `ToVersion`. Ist ein Schritt für den Sitz komplett weggefiltert, kommt ein
  `VersionAdvanced(ToVersion)`.
- **Idempotenz:** Schlüssel (`MatchId`, `SeatId`, `ClientSeq`) plus Inhaltshash des Befehls. Gleicher Schlüssel und
  gleicher Hash → ursprüngliches Ergebnis (verlorene Antwort); gleicher Schlüssel und anderer Hash → `Conflict`.
- **Optimistische Versionierung:** `ExpectedVersion` verhindert Wirkung auf veraltetem Stand.
- Kein Client führt einen eigenen Spielzustand, nur eine Sicht. Ein Snapshot trägt den Hash der **Sicht**, nicht des autoritativen Zustands.
- Alle Typen sind verlustfrei serialisierbar (polymorph mit Diskriminator). Ein Loopback-Test schickt die lokale Session durch
  die Serialisierung, damit lokaler und entfernter Pfad nicht auseinanderlaufen.
- Sitze: `Human` oder `Agent(profile)`. KI–KI ist Sitzkonfiguration. Zuschauer sind rein lesende Sitze.

## 6. Uhr (nur Runtime)

```
record ClockPolicy(ClockMode Mode,          // zunächst: None | PerTurnCap (Zeit pro Spielerrunde)
                   TimeSpan? PerTurnCap, TimeoutAction OnTimeout, TimeSpan LatencyGrace);
interface IClock { long NowTicks { get; } }  // injizierbar; Tests nutzen FakeClock
```

- Zeitquelle ist die **Hostuhr** (monoton). Anzeigen im Client sind Schätzungen. Ein Client kann seine Uhr nicht durch
  Verzögern von Bestätigungen anhalten; Eingabefreigabe und Pausen bestimmt der Host.
- Einlaufende Befehle und Timeouts werden von einer **einzelnen Warteschlange pro Partie** in Empfangsreihenfolge verarbeitet.
- Timeout erzeugt einen protokollierten `SystemCommand`. Rules kennen keine Zeit.
- Nur aktive menschliche Sitze haben eine Uhr; KI-Sitze nutzen `ThinkBudget`. Standalone: `None` zulässig.
- Offen (O-4, ⚠U-10): „Runde = alle Phasen?“, Timeout-Aktion, Verbindungsverlust.

## 7. Content

```
interface IContentSource { ValueTask<ContentPack> LoadAsync(ContentRequest r, CancellationToken ct); }
interface ILevelValidator { ValidationResult Validate(MissionDefinition m, RuleProfile p); }
record ContentError(string File, string Path, ContentErrorCode Code, string Message);
```

- Pakete getrennt: `rules`, `levels`, `ai`, `presentation`, `l10n`. `rules` kennt keine Grafiken/Texte; `presentation` und
  `l10n` verweisen per Id auf `rules`. Jedes Paket trägt `schemaVersion`; Loader validiert Schema **und** Referenzen,
  unbekannte Ids sind Fehler.
- Mission-/Regeländerungen erzeugen einen neuen Digest. Der **Replay hängt nicht an Ids oder Digests allein** (Abschnitt 8).
- Quellen: eingebettet (Standalone), Datei, später HTTP. Editor-Level sind nicht vertrauenswürdig (Größenlimits,
  Schemaprüfung, `ILevelValidator`); der Editor nutzt dieselben Validatoren wie das Spiel.

## 8. Replay und Determinismus

```
record MatchRecord(int FormatVersion, string RulesVersion, string RngAlgorithm,
                   StartSnapshot Start, ulong Seed,
                   IReadOnlyList<RecordEntry> Entries, IReadOnlyList<Checkpoint> Checkpoints);
record StartSnapshot(NormalizedMission Mission, RuleDefinitions Definitions, ContentDigest Digest);
record RecordEntry(long Version, SeatId? Seat, CommandOrSystem Command, long HostTicks);
record Checkpoint(long Version, StateHash Hash);
```

- **Geschlossen:** `StartSnapshot` bettet die normalisierte Mission und alle regelwirksamen Definitionen ein (für ausgelieferte
  Inhalte genügt ein auflösbarer Digest-Verweis auf das mitgelieferte Paket). Fehlende Daten oder Versionen führen zu einer
  definierten Ablehnung (`ReplayRejected`). ⚠U-8
- Prüffall: Editor-Mission aufnehmen, lokale Daten ändern oder löschen, auf frischem Rechner identisch wiedergeben.
- Im Regelkern: nur Ganzzahlarithmetik; kein `DateTime`, `Random`, `Guid`, keine Abhängigkeit von Dictionary-/Hashset-Reihenfolge;
  Einheiten, Ereignisse und Trigger in aufsteigender Id-Reihenfolge; `RngState` im Zustand, Algorithmus benannt; kanonische
  Serialisierung für `StateHash`.
- Ein Replay ist gültig, wenn alle `Checkpoints` reproduziert werden. Jedes Replay ist ein Test.
  `HostTicks` ist Information und beeinflusst keine Regeln.

## 9. Spezifikationsanbindung

Regeln haben stabile IDs, Herkunft und Prüfstatus (`spec/README.md`). `Rejection.Rule`, Testnamen und `RuleProfile`-Module
referenzieren diese IDs. Datentabellen werden aus `content/rules` generiert, die Semantik ist handgeschriebene Spezifikation.

## 10. Fehler und Versionierung

- Fachliche Ablehnung als Daten, Exceptions nur für Programmierfehler.
- Eine `ContractVersion` in `Goblin.Contracts`, Handshake bei `JoinAsync`.
- Brechende Änderungen: ein einziger Migrations-PR über alle Konsumenten an Synchronisationspunkten.
  Kein `[Obsolete]`-Zyklus, kein Parallelbetrieb alt/neu.

## 11. Testvertrag (`Goblin.Testing`)

- `FakeRules` (skriptgesteuert, **keine Regellogik**), `ScriptedAgent`, `InMemorySession`, `FakeClock`.
- Abstrakte Vertragstests (`RulesEngineContract`, `SessionContract`, `AgentContract`, `ContentSourceContract`), die gegen Fake
  **und** echte Implementierung laufen.
- Pflichtfälle aus den Reviews: Schritt während Wiederverbindung; doppelter Befehl nach verlorener Antwort; gleicher
  `ClientSeq` mit anderem Inhalt; Update ohne sichtbare Ereignisse; Replay einer Editor-Mission auf frischem Rechner;
  KI-Budget überschritten; leerer oder ungültiger KI-Plan; Loopback durch Serialisierung.
- CI zusätzlich: Architekturtests, Replay-Konformität, WASM-Kompatibilitätsbuild (ab dem Stack-Check).
