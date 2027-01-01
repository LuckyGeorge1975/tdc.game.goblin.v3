# KI- und Trainingsplattform (wiederverwendbar)

Stand: ursprünglicher Claude-Vorschlag vom 2026-12-08, Statushinweis konsolidiert in PLAN-C2.
**Optionaler, nicht freigegebener Architektur-/Featurevorschlag. Keine Abhängigkeit des ersten spielbaren Kerns.**
Empfehlung aus [Issue #4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4): nach der vollst?ndigen Integration in M5 (WALK-1, #102) neu bewerten;
eine frühere Umsetzung benötigt einen gesonderten priorisierten Auftrag. Wiederverwendbarkeit wird nicht verworfen.
Maßgeblicher aktueller Entwurf: [architecture.md](architecture.md), [contracts.md](contracts.md),
[work-packages.md](work-packages.md). Die nachfolgenden ursprünglichen Signaturen, Paketnamen und Architekturtests sind
Diskussionsmaterial und weder freigegebene Contracts noch aktuelle Schreibaufträge. Die früheren WP-70/72 sind durch
den separat zu bewertenden Vorschlag AI-PLATFORM / TRAINING ersetzt. Offenes: O-10/O-11, U-19 in `decisions.md`.

Vor einer Freigabe zusätzlich klären: Zufallsübergänge und Informations-/Trainingsmodell; Loader-I/O gegenüber dem
reinen Kern; Unterteilbarkeit synchroner Inferenz; Reproduzierbarkeit bei Gleitkomma und Zeitbudgets. Die Behauptungen
zu reinem C# oder WASM-Tauglichkeit unten sind Zielannahmen, keine gemessenen Nachweise. Das generische Framework und
eigene Modell-/Experienceformate werden durch PLAN-C2 nicht implementiert oder in Contracts übernommen.

## 1. Ziel und Abgrenzung

KI und Training sollen später in anderen Spielen (rundenbasiert, Informationsgrenze, Brettspiel-ähnlich) weiterverwendbar sein.
Dafür gilt eine harte Trennung: **spielunabhängiger Kern** und **dünner Spieladapter**.

| Schicht | Assembly | kennt | kennt nie |
|---|---|---|---|
| Kern | `Tdc.Ai.Core` | nur sich selbst, .NET BCL | `Goblin.*`, UI, I/O, Rules |
| Training | `Tdc.Ai.Training` (nicht ausgeliefert, nur `tools/`) | `Tdc.Ai.Core` | `Goblin.*`, Client, Browser |
| Spieladapter | `Goblin.Ai` | `Goblin.Contracts`, `Tdc.Ai.Core` | `Goblin.Rules`, `Tdc.Ai.Training` |
| Trainingslauf | `tools/Goblin.Training` | Rules, Runtime, Ai, `Tdc.Ai.Training` (Composition Root, nur offline) | – |

`Tdc` ist das Präfix der Repos des Auftraggebers (`tdc.game.goblin`). Namensbestätigung: ⚠ O-11.

**Wiederverwendbarkeit gilt als erreicht, wenn** ein zweites Spiel (im Test: ein Spielzeugspiel) ausschließlich durch einen
Adapter (Abschnitt 3) KI und Training nutzt, ohne `Tdc.Ai.*` zu ändern. Das wird mit Spielzeugspielen in den Tests von
`Tdc.Ai.Core` nachgewiesen, nicht mit einem zweiten echten Spiel.

## 2. Was ändert sich gegenüber `contracts.md`

Nur **Ai-intern** und ein Typ im Vertrag. Der Kern des KI-Vertrags (§4: `IPlayerAgent`, `IThinkProcess`, `DecisionContext`,
`IPlayerSimulator`) bleibt, die Runtime sieht weiterhin nur ihn.

1. `ModelManifest` wandert nach `Tdc.Ai.Core`. In `Goblin.Contracts` bleibt nur `ModelRef(Id, Digest)` (im Profil).
2. `ThinkSlice`/`ThinkBudget`/`ThinkStatus` existieren zweimal: in `Goblin.Contracts` (Runtime-Vertrag) und generisch in
   `Tdc.Ai.Core`. `Goblin.Ai` übersetzt (wenige Zeilen). Gemeinsame Nutzung wäre nur über eine Referenz von `Contracts` auf
   `Tdc.Ai.Core` möglich und bricht „Contracts referenziert nichts“. Verworfen zugunsten der Duplikation.
3. `architecture.md` erhält die neuen Assemblies, `Architecture.Tests` die Regeln aus Abschnitt 6.
4. Neu zu klären: Wer implementiert `IPlayerSimulator`? Vorschlag: `Goblin.Rules` über `ISimulatorFactory` (nur Sicht → Simulator),
   vom Host in den `DecisionContext` gegeben. Damit bleibt `Ai ↛ Rules`. (Neue Schnittstelle IF-06 in `work-packages.md`.)

## 3. Schnittstellen des Kerns (`Tdc.Ai.Core`)

```
// Spielabstraktion, vom Spieladapter implementiert
interface IForwardModel<TAction>
{
    int ActivePlayer { get; }
    bool IsTerminal { get; }
    IReadOnlyList<TAction> LegalActions();           // Granularität bestimmt der Adapter (Einzelbefehl oder Teilplan)
    IForwardModel<TAction> Apply(TAction action);     // nach außen unveränderlich; Kosten ⚠U-12
    ReadOnlySpan<float> Outcome { get; }              // je Spieler, nur terminal
}

// Bewertung: Heuristik (Regelbasiert) oder Modell (Trainiert) – austauschbar
interface IEvaluator<TAction> { Evaluation Evaluate(IForwardModel<TAction> m, int perspective); }
record Evaluation(ReadOnlyMemory<float> ValuePerPlayer, ReadOnlyMemory<float>? Priors);

// Kooperative Suche (Browser-tauglich), spiegelt den Runtime-Vertrag
interface ISearch<TAction> { IThinkProcess<TAction> Begin(IForwardModel<TAction> root, SearchOptions o, ulong seed); }
interface IThinkProcess<TAction>
{
    ThinkStatus Step(ThinkSlice slice);               // begrenzter Schritt, kehrt zurück
    SearchResult<TAction>? BestSoFar { get; }
    void Cancel();
}
record SearchResult<TAction>(IReadOnlyList<TAction> Plan, float Value, SearchDiagnostics Info);

// Modellanbindung (nur Kodierung; Netz/Inferenz selbst: Abschnitt 4)
interface IObservationEncoder<TModel> { TensorSpec Spec { get; } void Encode(TModel m, int perspective, Span<float> dst); }
interface IActionCodec<TAction> { int ActionSpace { get; } int ToIndex(TAction a); TAction FromIndex(int i); void Mask(IReadOnlyList<TAction> legal, Span<bool> dst); }

// Inferenz (rein in C#, keine nativen Abhängigkeiten, WASM-tauglich; ⚠U-19)
interface IInferenceModel { ModelManifest Manifest { get; } void Evaluate(ReadOnlySpan<float> obs, Span<float> policy, out float value); }
```

Regeln für den Kern:
- Kein I/O, kein `DateTime`/`Random`/Thread-Blockieren. Zufall nur über übergebenen `ulong`-Seed (`RngAlgorithm` benannt), Zeit nur
  über `ThinkSlice`/`ThinkBudget`. Eine Suche ist bei gleichem Seed und Modell **reproduzierbar**, auch wenn der Vertrag das
  nicht verlangt (erleichtert Tests und Trainingsläufe).
- Genau ein Schritt `IForwardModel.Apply` bleibt kurz (kooperatives Verfahren, `contracts.md` §4).
- Mehrere Suchverfahren hinter `ISearch` (Start: MCTS mit austauschbarem `IEvaluator`; Zufallsrollouts und Heuristik als Baseline).
- Verfahren für verdeckte Information (⚠U-11, O-3) liegen **im Adapter** (er baut aus der `PlayerView` ein `IForwardModel`, das Annahmen
  trifft). Der Kern kennt nur ein vollständiges Modell; Determinisierung/Sampling kann als generischer Baustein später in den Kern.

## 4. Modell- und Datenformate (sprachneutral)

Der Trainer muss **nicht** in C# geschrieben sein. Entscheidend sind zwei versionierte Formate (Empfehlung; ⚠ O-10):

**ModelPackage** (Ordner oder Zip, Inhalt per Digest adressiert)
```
manifest.json  { id, version, formatVersion, inputSchemaVersion, observation: TensorSpec, actionSpace,
                 architecture: { kind, layers[] }, weightsFile, digest, trainedWith: { ... } }
weights.bin    little-endian, float32 oder int8 (Quantisierung), Layout im Manifest beschrieben
```
`Tdc.Ai.Core.Inference` lädt es **ohne native Bibliotheken** (kleine Architekturfamilie: dichte Schichten, ggf. Faltung; Umfang
entscheidet WP-72). Alternative ONNX: breiter, aber Browser-Eignung unklar (⚠U-19).

**ExperienceFile** (Selbstspiel → Trainer)
```
header { formatVersion, observation: TensorSpec, actionSpace, modelRef?, scenarioId, schemaDigest }
record { gameId, ply, perspective, obs: float32[], mask: bits, policyTarget: float32[], valueTarget: float32[], seed }
```
Blockweise, streamfähig, ohne Spielzustand: Der Trainer sieht nur Tensoren. So bleibt er spielunabhängig.

**Trainingsablauf**
```
tools/<Spiel>.Training  --selfplay--> ExperienceFile ──► Trainer (extern oder C#) ──► ModelPackage
        ▲                                                                              │
        └──────────────────────── gleiches Package für Evaluation/Arena ◄──────────────┘
interface ISelfPlayEnvironment<TAction> { IForwardModel<TAction> NewGame(ScenarioId s, ulong seed); IObservationEncoder<...> Encoder; IActionCodec<TAction> Codec; }
interface IExperienceSink : IDisposable { void Write(in ExperienceRecord r); }
interface IArena<TAction> { MatchupResult Play(IAgentSpec a, IAgentSpec b, ScenarioId s, int games, ulong seed); }
```
Freigabe eines Modells = Digest + Arena-Ergebnis im Issue, dann Inhaltsänderung unter `content/ai/` (Binärdateien/LFS ⚠U-14).
Trainingsläufe selbst gehören nicht ins Repo (`AGENTS.md` Regel 6).

## 5. Browser und Training

- `Tdc.Ai.Core` einschließlich Inferenz ist WASM-fähig (kein Threading, keine native Abhängigkeit, kooperatives `Step`). Ein
  WASM-Kompatibilitätsbuild gehört ab dem Stack-Check in die CI.
- `Tdc.Ai.Training` und `tools/*Training` sind **nie** im Browser-Kopf referenziert (Architekturtest). Training ist offline.
- `IHostCapabilities` (`contracts.md` §4) filtert weiter: `MaxCostClass`, `SupportsTrainedModels`.

## 6. Architekturtests (zu `Goblin.Architecture.Tests` ergänzen)

1. `Tdc.*` referenziert nie `Goblin.*` (Assembly- **und** Namespace-Ebene, damit keine Zeichenketten wie `"Goblin"` im Kern bleiben).
2. `Tdc.Ai.Core` ohne `System.IO`, `DateTime`, `Random`, `Guid.NewGuid`, `Thread`/`Task.Run`.
3. `Tdc.Ai.Training` ohne Referenz aus `Client.*`, `Host.*`, `Runtime`.
4. `Goblin.Ai` ohne `Goblin.Rules` und ohne `Tdc.Ai.Training`.
5. Kein Produktprojekt außer `tools/` referenziert `Tdc.Ai.Training`.

## 7. Alternativen und Einschätzung

| Alternative | Urteil |
|---|---|
| Alles in `Goblin.Ai`, später extrahieren | Billig am Anfang, aber Goblin-Typen sickern ein (Ids, `PlayerView`); die Extraktion wird zur Neuentwicklung. Verworfen |
| Sofort eigenes Repo/NuGet-Paket | Versionierung und Veröffentlichung ohne zweites Spiel = Overhead, bremst P4. Später sinnvoll |
| **Eigene Assemblies im selben Repo mit Verbotsregeln** | Empfohlen: Trennung wird erzwungen, Extraktion später per Ordnerverschiebung |
| Trainer ausschließlich in C# | einfach in der Toolchain, aber schwacher Ökosystemvorteil für ML; Entscheidung O-10 |
| ONNX als Modellformat | Standard, aber WASM-Tauglichkeit und Größe offen (⚠U-19); als Export-Option bewertbar |

**Risiken:** Zu früh gebaute Abstraktion für Spiele, die es nicht gibt (Gegenmittel: Spielzeugspiele als Nachweis, kein „Framework“
über den Bedarf hinaus); Aufteilung der Verantwortung zwischen Adapter und Kern bei verdeckter Information (⚠U-11); Float-
Determinismus zwischen Plattformen (betrifft nur KI-Auswahl, nicht Regeln).
