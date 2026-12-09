# Verträge (CONTRACT-1 · Entwurf v5)

Stand: 2026-12-09. **Ausgearbeiteter Baseline-Kandidat zur Prüfung; kein produktiver Freeze und keine fachliche API-Implementierung.**
Befehle, Events, Definitionen und Sichtbarkeit werden aus dem fachlich freigegebenen Spezifikationskern abgeleitet.
Signaturen sind Skizzen, nicht kompilierbare API-Zusagen. Entscheidungen/Offenes: [decisions.md](decisions.md).
Auftrag: [CONTRACT-1 / Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17).
[Baseline-Kandidat](contract-baseline.md) enthält konkrete fachliche Alternativen, technische Festlegungen,
Abhängigkeiten und CT-/FT-Prüffälle. Dieser Text beschreibt die Vertragsfamilien; der Kandidat konkretisiert ihre
Semantik, ohne fehlende Spielentscheidungen als bestätigt auszugeben.

C1-DRAFT-5 führt die bestätigten FIR-/DMG-Aussagen aus [Issue #20](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/20)
und die [Nutzerwahl in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603) fort: PCG32 mit festgelegtem Seed-/Stream-Verfahren,
keine Zufallsziehung bei den benannten automatischen Kampfergebnissen und freie Sichtlinie für direktes Feuer.
Die technischen Daten-/Ereignisformen bleiben Vorschläge; kein Name oder Feld wird durch diesen Text produktiv eingefroren.
PR #28 ist integriert und der gezielte P2-Nachtrag auf Head `349a7d5` nachgeprüft; Quellen und Prüfgrenze stehen
im Baseline-Kandidaten. Bestätigte Beschlüsse sind in [decisions.md](decisions.md) nachgeführt (B-22…B-25);
verbleibende Auswahl und technisches Review sind dort und in Issue #17 getrennt benannt.
C1-DRAFT-5 konkretisiert [Erstprofil A](contract-baseline.md#konkrete-auswahlvorlage-erstprofil-a):
fünf belegte Einheitentypen, Waffen-/Bewegungsrechte, Terrain-/Erholungs-/Zielvorschläge, Beispielmission und
acht erwartete Abnahmefälle. PA-01…PA-07 sind eine Auswahlvorlage, keine bereits bestätigte Regelmenge.
SPEC-F #32 ist als Ist-Quelle integriert; Transport ist dadurch nicht automatisch Teil dieses Erstprofils.
Die Profil-A-Auswahl ist zurückgestellt; sie ist keine Voraussetzung für die vollständige Vertragsausarbeitung.
C1-DRAFT-5 ergänzt den [vollständigen Abdeckungsplan](contract-baseline.md#vollständigkeitsziel-und-verhältnis-zum-ersten-spielprofil)
einschließlich IF-11 sowie geschlossene Ergebnis-/Fehlerformen. Vollständiger Entwurf, freigegebene Baseline und
ausführbares Spielprofil sind verschiedene Ergebnisse; die erste kleine Typmenge begrenzt das Vertragsmodell nicht.

## 0. Baseline und Reihenfolge

| Zustand | Bedeutung | Erlaubte Arbeit |
|---|---|---|
| Entwurf (jetzt C1-DRAFT-5) | konkrete Empfehlungen und technische Semantik, fachliche Abhängigkeiten benannt | beauftragte Ausarbeitung/Review; noch kein Konsumentenstart und kein Ersatz fehlender Regeln durch generische Payloads |
| Baseline freigegeben | Nutzerfreigabe nach Spezifikationsprüfung und unabhängigem Review; Commit, ContractVersion und Umfang benannt | Fakes/Vertragstests und konkret freigegebene Implementierungspakete gegen genau diese Baseline |
| Konformität nachgewiesen | Fakes und echte Implementierungen erfüllen die vereinbarten Vertragstests | Freigabe weiterer Konsumenten-/Integrationspakete nach ihren Kriterien |

Ein Fake ist **keine alternative Freigabe**. CONTRACT-1 braucht noch keinen existierenden Fake: es legt die Testspezifikation
fest. TEST-1 setzt sie anschließend um. RULES-1 darf parallel mit seinen eigenen Regeltests beginnen; Integration und
weitere Konsumenten brauchen die jeweils vereinbarte Testbaseline. Keine zirkuläre Pflicht, bereits TEST-1 zum Freigeben
seiner eigenen Voraussetzung abgeschlossen zu haben.

Gemeinsame Schnittstellen ändert/integriert Codex. Vorschläge anderer Bearbeiter ins Issue/Review, nicht direkt in Contracts.
Eine freigegebene Baseline wird nicht beiläufig erweitert: Änderung mit Folgenabschätzung, betroffenen Konsumenten,
neuer Version und Freigabe; Migration als zusammenhängender PR. Gleichzeitige Pakete bleiben an ihre Baseline gebunden.
Ein neuerer Entwurf überschreibt sie nicht. Die Beauftragung von CONTRACT-1 ist keine Antwort auf alle offenen Spielregeln.
FIR/DMG liegen einschließlich SPEC-C2-Nacharbeit #28 integriert vor. Die gezielte Nachprüfung hat den P2-Befund
zur dokumentierten UI-v2-Zielfreigabe erledigt; Vollkatalog-/Spezialwaffenpfade wurden damit nicht insgesamt geprüft.
Bestätigte Soll-Aussagen aus #20 und die Auswahl in #17 sind übernommen. SPEC-D und UNT/WPN aus SPEC-E liegen
nach #30/#31 als geprüfte, integrierte Ist-Kandidaten vor. Ihre konkrete Auswahl und Übernahme als v3-Soll,
Profilzusammensetzung und weitere benannte Fachdetails fehlen für den Freeze;
die konkrete C#-Vertragsbaseline folgt deren Ableitung. Bereits erteilte Autorisierung bleibt gültig, ohne erneute Grundsatzfreigabe.

## 1. Assemblies und erlaubte direkte Projektreferenzen

| Assembly | Verantwortung | Darf direkt referenzieren |
|---|---|---|
| `Goblin.Contracts` | Vokabular, Interfaces, öffentliche Ergebnis-/Wire-Daten; keine Spielregeln | keine Produktassembly |
| `Goblin.Rules` | einzige Regelimplementierung, konkreter autoritativer Zustand, Projektion, sichtbasierte Simulation | Contracts |
| `Goblin.Ai` | Profile, regelbasierte Strategien, Agentenanbindung | Contracts; optionale KI-Bibliothek erst nach eigener Freigabe |
| `Goblin.Content` | Loader, Schemas, Validatoren, normalisierte Startdaten | Contracts |
| `Goblin.Runtime` | Sessions, Befehlsreihenfolge, Uhr, KI-Treiber und Replay | Contracts |
| `Goblin.Testing` | Fakes und abstrakte Vertragstests | Contracts |
| `Goblin.Client.Core` | ViewModels und Präsentationszustand | Contracts |
| `Goblin.Client.App` | Views und Controls, Bibliothek | Client.Core, Contracts |
| `Goblin.Host.Standalone` | Komposition des lokalen Hosts, Bibliothek | Contracts, Runtime, Rules, Ai, Content |
| `Goblin.Client.Desktop`, `Goblin.Client.Browser` | ausführbare Composition Roots | Contracts, Client.App, Host.Standalone |
| später `Goblin.Host.Server` | Server-Composition-Root | Contracts, Runtime, Rules, Ai, Content |
| später `Goblin.Transport` | Wire-Anbindung und RemoteSession | Contracts |

BCL-Wert-/Schnittstellentypen wie `TimeSpan`, `Task` und `CancellationToken` sind zulässig. Contracts enthält keine
Dateizugriffe, aktive Zeitmessung, Zufallserzeugung oder Hintergrundarbeit. Architekturprüfungen sollen konkrete Aufrufe
und direkte Projektreferenzen unterscheiden; ein Verbot aller asynchronen Typen würde die Session-Signaturen verbieten.
Rules hat keine äußeren Effekte; Client.Core kennt kein UI-Toolkit; Ai kennt keine konkrete Rules-Assembly.
BOOT-0 prüft vorhandene Produktprojekte und ihre ausgewerteten direkten Projektreferenzen auf Windows/Linux gegen
diese Tabelle. Paket-/I/O-Grenzen, künftige fehlende Module und konkrete Regel-/Vertragskonformität sind damit nicht geprüft.

## 2. Zustände, Daten und Informationsgrenze

- Stark typisierte IDs für Einheiten, Sitze, Typen, Waffen, Gelände, Missionen und Regeln; Digests/Versionen explizit.
- Ganzzahlige axiale Hexkoordinaten sind Vorschlag O-8/C1-COORD. Content darf Offsetkoordinaten beim Laden normalisieren;
  gültige Kartenfelder und Paritätsumrechnung werden explizit geprüft. Keine implizite axiale Rechteckannahme.
- `UnitDefinition` beschreibt einen Typ, `UnitState` eine konkrete Einheit. Mission, RuleProfile und Trigger-Vokabular
  werden aus dem Spezifikationskern abgeleitet, nicht vorab als spezifikationsunabhängig eingefroren.
- **MatchState:** vorgeschlagene Form ist eine abstrakte, nur lesbare Zustandsabstraktion in Contracts mit öffentlicher
  Zusammenfassung (Version, aktive Seite, Phase, Status). Rules besitzt die konkrete interne Repräsentation und sämtliche
  regelwirksamen Daten einschließlich RNG-Zustand. Testing darf einen eigenen skriptgesteuerten Fakezustand liefern.
  Kein öffentliches Payload/`object`-Feld mit beliebig auslesbarem Zustand. Datenbesitz/Unveränderlichkeit stehen im
  Baseline-Kandidaten; konkrete Syntax und fachliche Zusammenfassung folgen der Profilableitung.
- MatchState bleibt host-intern. Seine Serialisierung ist Rules-Aufgabe für Replay/Checkpoint, kein Session-Wire-Format.
  Ein Fake muss dasselbe Interface erfüllen, aber keine Spielregeln oder reale Zustandsstruktur nachbauen.
- `Command` ist eine Sitzabsicht ohne Zeitstempel; `SystemCommand` ist eine nur vom Host erzeugbare Ursache wie Timeout.
  Listen aus dem Altspiel sind Kandidaten. Keinen Default-EndPhase-/Timeout-Befehl vor Spezifikationsfreigabe festlegen.
- `GameEvent` kann autoritative Fakten enthalten; `PlayerEvent` und `PlayerView` ausschließlich die freigegebenen
  Informationen des Sitzes. Weder Autoritätszustand noch sein Hash dürfen in Session/Agenten-Eingaben gelangen.
- Persistentes Erinnerungswissen ist O-2, **nicht entschieden**. Lokale Marker sind ebenfalls Information für Menschen;
  ihre Zulässigkeit, Wiederverbindung und Gleichbehandlung der KI sind gemeinsam zu klären. Keine implizite Regel
  „Mensch erinnert, KI nicht“. `ViewState` (Kamera, Hover, Animation) ist reine Präsentation.

Bestätigte Wahl C1-VIS/B-18: erste ausführbare Teilbaseline mit ausdrücklich offenem Informationsprofil. Das ist eine
auf den Anfangsumfang begrenzte Entscheidung; keine Entfernung späterer Sicht-/Tarnungsregeln. Unbekannte
Informationsfelder sind weder 0 noch automatisch öffentlich. Host-Replayexport und PlayerView sind verschiedene Rechte.

## 3. Regelkern und Projektion

```text
IRulesEngine:
  CreateMatch(StartSnapshot, RngStart) -> Created(MatchState) | StartRejected
  Apply(MatchState, actor, Command) -> Step | Rejection
  ApplySystem(MatchState, SystemCommand) -> Step | Rejection
  QueryAreas(MatchState, unit) -> getrennte Bewegungs-/Feuer-/LOS-/Zielabfragen
  LegalActions(MatchState, seat) -> LegalAction[]
  ValidateAttack(MatchState, actor, contributions, target) -> AttackLegality | Rejection
  Hash / Serialize / Deserialize -> nur host-intern
IViewProjector:
  Project(MatchState, seat) -> PlayerView
  Filter(before, Step, seat) -> PlayerUpdate
Step = nächster Zustand + geordnete fachliche Ereignisse
Rejection = stabiler Code + RuleRef? + öffentliche, zulässige Details
```

Derselbe Eingang erzeugt denselben Folgezustand. Eine Ablehnung ändert weder Zustand noch RNG.
Intern veränderliche Optimierung darf einen bereits ausgegebenen Vorzustand nicht nachträglich verändern; das ist auch
Voraussetzung für die Vorher/Nachher-Projektion. Reihenfolge von Ereignissen und Sichtwechseln muss eindeutig sein.
Kandidat C1-GOAL-CHECK: gesamte Wirkung eines atomaren Regelschritts, danach Zielprüfung, zusammen ein Versionsfortschritt.
Diese Regelentscheidung braucht fachliche Zustimmung. Die vorgeschlagenen Befehlsformen Move/Attack/EndPhase werden
erst nach den ausgewählten Fachregeln geschlossen, ohne alle Alt-Probe-Befehle zu übernehmen. `Attack` bezeichnet einen
aufgelösten Angriff mit einer Liste
zulässiger Waffen-/Fähigkeitsbeiträge und einem Zielbezug. Er ersetzt im Entwurf die zu enge Skizze `Fire(unit,target)`;
die konkrete Zulassung mehrerer Einheiten und Budgets folgt UNT/WPN/Profil. Eine Ein-Beitrags-Liste bildet den einfachen
Grundangriff ab, ohne einen zweiten konkurrierenden Feuerbefehl einzuführen.
`QueryAreas` und `LegalActions` sind host-intern; der Client erreicht sie nur über `IGameSession.QueryAsync` (§5).
Legale und hypothetische UI-Abfragen nicht vermischen. Die bestätigte LoS-Pflicht gilt unabhängig vom offenen
Informationsprofil: Kenntnis eines Ziels macht die Feuerlinie nicht frei. Der konkrete LOS-Algorithmus (C1-LOS) bleibt
vom bestätigten Erfordernis einer freien Linie getrennt. Queries reservieren keine spätere Aktion, müssen aber für den
ausgewiesenen Zustand und Sitz korrekt sein; erneute Ausführung prüft aktuelle Version, Zulässigkeit und Ressourcen.
Fachliche Ablehnungen sind Daten, technische Fehler keine
verdeckten alternativen Spielregeln. Rejection-Details werden vor Ausgabe ebenso auf Informationslecks geprüft.

## 3a. Angriff und Ereignisse (Vorschlag nach bestätigtem FIR/DMG-Soll)

Stabile maschinenlesbare Fehlercodes sind bestätigt; ihre konkrete Benennung und die Mehrfachgrund-Policy bleiben
zu konkretisieren. Die Reihenfolge interner Prüfungen ist kein öffentliches Vertragsversprechen. Der Vorschlag bleibt:
Ablehnung vor Zustands-/RNG-/Ressourcenwirkung, atomare Annahme eines gesamten Angriffs, kein stilles Teilfeuern.

Die Ereignisform `AttackResolved` fasst einen aufgelösten Angriff zusammen: zulässige Beiträge, Zielbezug,
Wurfgruppen und Ergebnisse je betroffenem Empfänger. Ein globales Quotenband reicht für verschiedene Empfänger mit
eigenem effektivem D nicht. Ein geteilter Wurf ist eine gemeinsame Wurfgruppe; kein zusätzlicher Wurf je Empfänger.
Automatik enthält einen benannten Grund und keinen erfundenen Würfelwert. Transporter-/Passagier- und Komponentenziele
sind identifizierbar, ohne ihre noch fehlenden Regeln oder Werte festzulegen. Genaue Formen: Baseline-Kandidat §4.
Dessen vollständiger Feldzuschnitt unterscheidet Unit-/Component-/TreadsTarget, direkte CRT-/Tread-Auswertung mit
ursachenbezogenen Folgeeffekten und MapCell-/CarriedBy-Position sowie Waffen-/Werkzeug-/Buchtslots. Transportabsichten und Verlustfakten sind konkret
benannt; Zahlen, Zulassung und Wirkungen bleiben fachlich auszuwählen. TransportTiming/Buchtbereitschaft sind
aktivierungsbezogene Zustandsdaten; die direkte Auswertung bleibt auch bei anschließendem Träger-/Buchtfolgeverlust
erhalten. Kein zusätzlicher Wurf oder doppelter Zerstörungsfakt für denselben Verlust, kein universeller HP-/CRT-Vertrag
für Treads. Die zugehörigen Transportablehnungen sind dem vorgeschlagenen Codekatalog ausdrücklich zugeordnet.

Vorgeschlagene geordnete Änderungsfakten sind UnitDisabled, InfantryReduced, WeaponDestroyed, TreadsLost und UnitDestroyed.
AttackResolved beschreibt die Auflösung, die Folgeereignisse die tatsächlichen Änderungen. Ein Verbrauch/Schaden wird
im neuen Zustand genau einmal berücksichtigt; PlayerUpdate darf ihn nicht durch Zusammenfassung plus Folgefakten
doppelt anwenden. Alle Fakten desselben Regelschritts teilen eine StateVersion. Missionsende folgt erst nach der
gesamten Wirkung gemäß C1-GOAL-CHECK; diese Zielprüfpolicy bleibt ein Vorschlag.

Der Vorschlag zur Autorität bleibt: Rules liefert neuen autoritativen Zustand und Fakten; Session projiziert zulässige
PlayerEvents, der Client verarbeitet ausschließlich seine PlayerView/Updates. Name/Felder/Folgeereignisse sind noch
kein freigegebener Ereignisvertrag. Replay aus Befehlen und Checkpoints und Savegame aus vollständigem Zustand/RNG
sind von einer bloßen Animationsspur zu unterscheiden. Ein zukünftiges Profil braucht nur seine enthaltenen Varianten.

## 4. KI und sichtbasierte Simulation

```text
IPlayerAgent.Begin(DecisionContext) -> IThinkProcess
IThinkProcess.Step(ThinkSlice) -> ThinkStatus
IThinkProcess.BestSoFar -> AgentDecision?
IThinkProcess.Cancel()
DecisionContext = PlayerView + Simulator + ThinkBudget + Seed + Profil
IPlayerSimulator = Root + Legal(SimState) + Apply(SimState, Command)
ISimulatorFactory.Create(PlayerView, freigegebene Simulationsannahmen, seed) -> IPlayerSimulator
```

`ISimulatorFactory` ist ein **Entwurf zur Schließung der bisher fehlenden Simulatoranbindung** (IF-06), keine neue
freigegebene API. Implementierungsvorschlag: Rules stellt Simulation bereit, der Host verdrahtet sie; Ai kennt nur
Contracts. Der Simulator darf gemeinsame Regelalgorithmen auf einem sichtbasiert konstruierten Simulationszustand nutzen,
aber weder die echte MatchState-Instanz noch deren verborgene Daten/RNG-Folge übernehmen. O-3 bleibt offen.
Simulationszustand und Suchseed gehören der Simulation. Apply liefert Modell-Folgezustand und geordnete Ereignisse;
eine stochastische Stichprobe ist nicht als vollständige Chance-Verteilung auszugeben. C1-VIS entscheidet, ob zum
ersten Kern überhaupt Annahmen über verborgene Einheiten nötig sind.

Runtime gibt Budget vor und treibt begrenzte Schritte; im Browser erhält die UI zwischen Schritten Ausführungszeit.
Auch ein einzelnes Apply oder eine Inferenz muss hinreichend kurz bzw. unterteilbar sein. Keine Threadpflicht, kein
garantiertes hartes Echtzeitlimit. Abbruch, Überbudget, kein Ergebnis, leerer/ungültiger Plan und Agentenfehler erhalten
definierte Diagnosen und eine fachlich freigegebene Fallback-Policy; keinen beliebigen legalen Befehl erfinden.
Jeder tatsächlich übernommene Planbefehl wird durch Rules erneut geprüft.

Profile sind Daten (Planner/Mover/Shooter, Kostenklasse, optionale Modellreferenz), durch Factory zusammengesetzt.
Hostfähigkeiten begrenzen im Browser regelbasierte Profile auf Mittel; Trainiert benötigt Ressourcen-/Kompatibilitätsnachweis.
KI-Auswahl muss nicht plattformdeterministisch sein: protokollierte Befehle tragen das Replay.
Modelle haben Version, Eingabeschema und Digest; Bibliothek/Modellformat sind separat zu entscheiden.
`Tdc.Ai.*`, MCTS und Trainingsformate sind keine Abhängigkeit dieser Baseline.

## 5. Session, Wiederaufnahme und Idempotenz

```text
IGameSession.JoinAsync(request, ct) -> Joined | RequestRefused | MatchUnavailable
Joined = ContractVersion + erlaubte Sicht-/Writerinformation (Sitz-/Writerbindung, NextClientSeq, letzter Receipt)
IGameSession.SubmitAsync(CommandEnvelope, ct) -> Accepted | Rejected | Stale | Conflict | OutOfOrder | RequestRefused | MatchUnavailable
IGameSession.SubscribeAsync(afterCursor?, ct) -> Subscribed(Subscription) | RequestRefused | MatchUnavailable
Subscription = optionaler InitialSnapshot + geordneter Update-Strom
Snapshot = Cursor + StateVersion + PlayerView + ViewHash + optionale Host-Uhr + WriterResumeInfo (nur berechtigt)
CommandEnvelope = MatchId + SeatId + ClientSeq + ExpectedStateVersion + Command
IGameSession.QueryAsync(QueryEnvelope, ct) -> QueryResult | StaleQuery | Rejected | RequestRefused | MatchUnavailable
QueryEnvelope = MatchId + SeatId + StateVersion + Query   (Query = Areas(unit) | LegalActions(unit?) | ValidateAttack(contributions, target))
QueryResult = StateVersion + ViewHash + sitzgefilterte Variante (AreasResult | LegalActionsResult | AttackLegality)
```

**Konkretisierter Kandidat:** Wiederaufnahme-Cursor und fachliche Zustandsversion haben verschiedene
Aufgaben. Der entworfene Cursor ordnet alle dauerhaften Sessionupdates (auch Sitzstatus), während StateVersion nur
Regelschritte versioniert. Cursor = sitzgebundene StreamEpoch plus Position; Zähler auf Wire als verlustfreie
uint64-Dezimalstrings. Flüchtige Uhranzeigen dürfen die
Befehlsversion nicht bei jeder Anzeigeänderung veralten lassen und ersetzen keinen dauerhaften Spielzustand.
Sequenz-/Receipt-/Abbruchdetails: [Baseline-Kandidat, Abschnitt 5](contract-baseline.md#session-wiederaufnahme-und-idempotenz).
[Geschlossene Ergebnisse und Fehlerkatalog](contract-baseline.md#geschlossene-ergebnisse-und-fehlerkatalog-zur-prüfung)
konkretisieren die technische Ausarbeitung. OutOfOrder, RequestRefused und MatchUnavailable waren semantisch bereits
benannt und werden in der Signaturskizze nicht mehr unterschlagen. Accepted/Rejected/Stale sind gespeicherte Receipts;
die übrigen Submit-Antworten verbrauchen keine neue autorisierte ClientSeq. Technische Ausnahmen/Transportabbruch sind
keine fachlichen Rejected-Ergebnisse.

- Atomarer Start ohne Cursor: Snapshot mit Cursor C plus anschließend lückenlose Updates nach C. Mit gültigem Cursor:
  Wiederholung danach; außerhalb des Fensters: neuer Snapshot plus anschließender Strom. Snapshot, Anmeldung und
  Pufferung sind ein atomarer Hostvorgang. Puffergrenzen und Überlauf -> expliziter Resync, kein stiller Verlust.
- Regelupdates tragen Ausgangs-/Ziel-StateVersion und Cursor. Ist ein Regelschritt vollständig unsichtbar, erhält der
  Sitz den erforderlichen Versionsfortschritt ohne verborgene Ereignisinhalte. Ob bereits dieser Fortschritt bei
  verdeckter Information zulässig ist, vor VIS-Freigabe prüfen (O-2/O-3).
- Uhranzeige ist eine Hostschätzung mit Bezugsstand. Eine frische Anzeige braucht keine zusätzliche Regelversion.
  Reine Uhrsamples sind im Kandidaten flüchtig, ohne Cursor-/Replayeintrag. Spielwirksame Timeout-Systembefehle sind
  davon getrennte Regelschritte und benötigen eine freigegebene Uhr-/Timeoutpolicy.
- **Abfragepfad (Weg 1, Entscheidung zu Copilot-Review PR #6):** UI-Reichweiten- und Zielabfragen laufen ausschließlich über
  `IGameSession.QueryAsync`. Der Host ruft intern `IRulesEngine.QueryAreas`/`LegalActions` auf dem `MatchState` auf und
  filtert das Ergebnis über den `IViewProjector` für den Sitz; `MatchState` bleibt host-intern, der Client baut keine Regeln nach.
  Eine Abfrage ist lesend: sie ändert weder Zustand, RNG, Cursor noch StateVersion und ist nicht idempotenzpflichtig.
  Geometrische Vorschau, aktionsgefilterte Zielangebote und konkrete Befehlsprüfung sind verschiedene Ergebnisformen.
  Für zusammengesetzte Angriffe ist eine typisierte `ValidateAttack(Contributions, Target)`-Abfrage vorgesehen; sie muss
  keine exponentielle Liste sämtlicher Waffenkombinationen vorab erzeugen. Rules nutzt hierfür dieselbe reine Vorprüfung
  wie Apply; Query darf nicht probeweise einen zufallswirksamen Angriff ausführen. AttackLegality nennt Zulässigkeit/
  öffentliche Gründe, keine zukünftigen Würfe. Die konkrete geschlossene Ergebnisform ist Teil der Baseline.
  - Sie ist an eine `StateVersion` gebunden. Weicht diese vom Hoststand ab, antwortet der Host `StaleQuery` mit aktuellem
    Stand; die Antwort wird nie für eine andere Version ausgegeben. Das Ergebnis trägt `StateVersion` und Sichthash.
  - Sitzbindung wie bei Befehlen (kein Vertrauen in die mitgeschickte SeatId allein). Ergebnisse enthalten nur Informationen,
    die der Sitz sehen darf; Ablehnungsdetails werden wie `Rejection` auf Informationslecks geprüft.
  - Nur der Sitz, der gerade handeln darf, erhält Aktionsabfragen (`LegalActions`); reine Bereichsvorschau (Bewegungs-/Feuer-/
    LOS-Bereich einer sichtbaren eigenen Einheit) ist für den Sitz zulässig, ob auch außerhalb des eigenen Zugs, ist
    Regelentscheidung (offen, SPEC-A).
  - `LegalAction` und die Bereichsformen sind Vertragstypen (CONTRACT-1) und enthalten keine verborgenen Daten; ob sie
    Kosten/Treffer-Vorschauen tragen, wird mit der Projektion geklärt.
  - Lokaler Standalone-Host beantwortet direkt im Prozess; Server-Betrieb überträgt dieselbe Form über Transport. Hover-
    Abfragen dürfen vom Client gedrosselt/gecacht werden (nur im Rahmen der StateVersion); Round-Trip-Kosten im Servermodus
    sind ein bekannter Nachteil gegenüber Vorberechnung in `PlayerView` (verworfene Alternative) und werden vor Client/Server-
    Baseline gemessen.
- Idempotenzschlüssel: MatchId, SeatId, ClientSeq. Derselbe Schlüssel und derselbe kanonische Request (einschließlich
  ExpectedStateVersion und Befehlsinhalt) liefert das ursprüngliche Ergebnis; vor erneuter Versionsprüfung nachschlagen.
  Anderer Request beim selben Schlüssel -> Conflict. Retry verändert den ursprünglichen Request nicht.
- ClientSeq wird bei Wiederverbindung nicht einfach auf null gesetzt. Fortsetzung, Aufbewahrung der Ergebnisse und
  Verhalten nach Ablauf sind im Kandidaten konkretisiert: Receipts für die gespeicherte Partie behalten/auslagern;
  keine erneute Wirkung alter Seq. Nicht mehr vorhandenes Match -> MatchUnavailable. Lokale Prozesspersistenz wird
  dadurch nicht bereits implementiert oder als bestanden behauptet.
- Clientzustandsverlust: Writer-Join liefert explizit NextClientSeq und letzten Receipt am seriellen Annahmeschnitt und
  sperrt vorherige Writerbindungen gegen neue Commits. Auch wartende Requests prüfen diese Bindung erneut. Ein
  ReadOnly-Join verdrängt keinen Writer. Gespeicherte unklare Requests unverändert wiederholen; verlorene Absichten
  nicht automatisch unter neuer Seq senden. Gewöhnlicher Resync liefert aktuellen Kontrollstand ohne neue Writerbindung.
  Details/CT-13 im Baseline-Kandidaten; StateVersion/Cursor sind kein Ersatz für diesen Sequenzstand.
- Session bindet Requests an den berechtigten Sitz, vertraut nicht allein einer vom Client mitgeschickten SeatId.
  Authentifizierung/Netzwerkimplementierung folgen später; die Grenze gilt auch für das lokale API.
- Session-Wire-Daten sind verlustfrei serialisierbar mit eindeutigen Diskriminatoren. Ein Snapshot enthält einen
  **Sichthash**, keinen autoritativen StateHash. Clients führen nur ihre Sicht, keine zweite Regelinstanz.

Erste Verbindung verlangt exakt passende ContractVersion; spätere Kompatibilität nur mit ausdrücklicher Matrix.
Unbekannte Wirevarianten/-Felder werden vor Ausführung abgelehnt. Abbruch nach Commit ist keine Rücknahme;
bei verlorener/unklarer Antwort klärt ein unveränderter Retry denselben Receipt. Das ist spezifizierte Kandidatensemantik,
keine Zusage eines bereits fertigen Hosts/Servers. Abstrakte Prüffälle CT-01 bis CT-18 bilden die Umsetzungsvorlage.

## 6. Uhr und Hostreihenfolge

Runtime verwendet eine injizierbare monotone Hostuhr; Tests eine FakeClock. Anzeigen sind Schätzungen.
Pausen und Eingabefreigabe sind hostbestimmt; Clients dürfen keine Uhr durch ausbleibende Bestätigung anhalten.
Partiebefehle und Timeouts werden seriell verarbeitet. Gleichzeitigkeit, Annahmeschluss und Timeout-Reihenfolge
werden als explizite Policy vor dem zugehörigen Auftrag festgelegt und als SystemCommand protokolliert.
Rules misst keine Zeit, sondern verarbeitet die freigegebene Timeout-Folge deterministisch.

Zeit pro Spielerrunde ohne Gesamtzeitkonto ist die überlieferte Aussage B-4 mit noch offenem Bestätigungsstatus.
„Alle Phasen?“, Timeout-Aktion, Verbindungsverlust und Uhr für unterschiedliche Sitztypen bleiben O-4.
Standalone ohne Uhr ist ein Vorschlag; KI erhält unabhängig davon ein Rechenbudget.
Der Baseline-Kandidat konkretisiert C1-CLOCK und eine mögliche Grenzordnung mit Aktivierungs-Token. Eine Empfehlung
zum uhrlosen ersten Umfang bestätigt B-4 nicht nachträglich und legt keinen Timeout-Spielzug durch Technikdefault fest.

## 7. Content und Editor

Pakete: rules, levels, ai, presentation, l10n. Loader prüft Schema, Versionen, Referenzen, Limits und regelwirksame
Konsistenz. Unbekannte IDs sind Fehler, keine stillen Defaults. Quellen können eingebettet, Datei oder später HTTP sein.
Der Browser-Editor bearbeitet Missionen und nutzt dieselbe Validierung wie das Spiel. Importierte Level sind
nicht vertrauenswürdig; externe Scripts und beliebige Pfadzugriffe sind kein Teil des Content-Vertrags.
Normierte Daten und sämtliche regelwirksamen Definitionen bilden den Startsnapshot.

## 8. Replay und Determinismus

```text
MatchRecord = FormatVersion + EngineVersion + RulesVersion + RngStart + StartSnapshot
              + geordnete RecordEntries + Checkpoints
StartSnapshot = normalisierte Mission + effektive Regeldefinitionen/Profile + Digest
RecordEntry = Version + actor? + CommandOrSystem + optionale Hostzeit zur Diagnose
Checkpoint = Version + kanonischer StateHash
```

Der entworfene Standard ist **selbsttragend**: Mission, Aufstellung, Ziele, Trigger und effektive regelwirksame Daten
liegen im Startsnapshot. Reine MissionId/aktueller Katalog/Digest reichen nicht. Ein optionaler externer Paketverweis
wäre eine eigene Optimierung mit nachgewiesener unveränderlicher Verfügbarkeit, keine implizite Ausnahme.
Nicht verfügbare Daten, nicht unterstützte Regel-/Formatversionen oder Digestabweichungen werden definiert abgelehnt,
bevor das Replay läuft. Ein Snapshot ersetzt nicht die passende Regelimplementierung; kein automatischer Nachbau
historischer Engines und kein Parallelbetrieb alter/neuer Implementierung als Nebenwirkung.

Regelkern: Ganzzahlen, benannter RNG mit Zustand, definierte Reihenfolgen statt Dictionary-/Hashset-Iteration,
kanonische Hash-/Serialisierungsregeln. Der Kandidat konkretisiert Sortierung und Überlaufbehandlung; fachliche Zahlen-
und Inhaltsgrenzen folgen der Regel-/Definitionsabnahme.
Checkpoints müssen reproduziert werden; ein leeres Checkpoint-Array beweist allein keine Konformität.
Editor-Mission aufnehmen, lokale Quellen ändern/löschen und auf frischem Rechner wiedergeben ist ein Pflichtfall.
Hostzeit beeinflusst die Wiedergabe nicht.

Die Partiezufallsquelle ist nach Nutzerwahl PCG32 XSH-RR mit explizitem Seed-/Stream-Verfahren. Initialisierung,
Wortbreiten, vollständiger Fortsetzungszustand und W6-Abbildung stehen im Baseline-Kandidaten. Automatisches X ab 5:1,
kein Effekt unter 1:2 und X bei positivem Angriff gegen effektives D0 verbrauchen keine Zufallsziehung. A=0 gegen D0
bleibt offen; bei gewöhnlichem Würfeln kann Rejection Sampling mehrere Rohziehungen je logischem W6-Wurf benötigen.
Ein Savegame/Checkpoint enthält den aktuellen PCG-Zustand samt Streamparameter; Seed allein ersetzt ihn nicht.
Die Alt-LCG-Vektoren sind kein Produkt-RNG-Nachweis. Gleiche Engine-/Rules-/RNG-Version und geschlossene Startdaten
sind die Reproduzierbarkeitsgrenze; keine zugesicherte Wiedergabe alter JavaScript-Replays.
Der Start-Digest bindet den kanonischen Snapshot-Body ohne sein oberstes Wire-Feld `digest`; nicht durch null/Leerstring
ersetzen. Berechneten Wert erst anschließend eintragen und beim Lesen vergleichen. Andere Schemafelder bleiben im Body.
Der [Baseline-Kandidat](contract-baseline.md#replay-kanonisierung-und-zufall) legt kanonische Byte-/Sortierregeln,
getrennte SHA-256-Domänen, Checkpointabdeckung und mathematische RNG-Prüfvektoren vor. Algorithmus-/Regelwahl und
Ziehverbrauch werden im Kandidaten nach bestätigten und weiterhin offenen Fällen getrennt. Keine Hash-/Seedparität als fachliche Altspielparität ausgeben.

## 9. Regeln, Versionierung und Fehler

Jede implementierte Regel braucht freigegebene ID, Geltungsbereich und Soll aus `spec/`; Tests und Ablehnungen
referenzieren diese Quelle. Alt-Fixtures erst nach bewusster Übernahme/Korrektur als Orakel verwenden.
ContractVersion und Replay-/Content-Schemaversionen haben getrennte Zuständigkeit; Kompatibilitäts-/Ablehnungsmatrix
vor Baseline festlegen. Fachliche Ablehnung ist kein technischer Crash, ein technischer Fehler keine stillschweigende
Zugentscheidung. Öffentliche Fehler dürfen keine verborgenen Gegnerdaten enthalten.

## 10. Offene Baseline-Fragen

| Thema | Vor Finalisierung klären |
|---|---|
| Fachlicher Umfang | integrierte SPEC-C2-/SPEC-D-/SPEC-E-/SPEC-F-Stände als Quellen, Erstprofil-Vorlage PA-01…PA-07 und daraus ausgewählte UNT/WPN/Profile und verbleibende Auswahl C1-TRN bis C1-RNG; bestätigte #20-/#17-Aussagen nicht erneut öffnen, kein pauschales Abnehmen des Alt-Ist |
| Sicht / Simulator | O-2/O-3, erlaubtes Erinnerungswissen, Annahmen/Informationsfluss und Simulatorgranularität |
| MatchState | konkrete Abstraktion, Ownership/Fakebarkeit, unveränderte Vorzustände |
| Session | konkretisierte Cursor-/Seq-/Receipt-/Resync-/Wire-Semantik unabhängig reviewen; Informationsfortschritt bei verdeckter Sicht und Querytypen/-limits/-zulässigkeit vor entsprechender Baseline klären |
| Policies | O-4 sowie Agenten-Fallback; keine Regelentscheidung durch Framework-Default |
| Replay | Format-/Engine-/RulesVersion, vollständiger Snapshot, Kanonisierung, genaue PCG-Form und Checkpointabdeckung |

Diese Punkte verhindern einen pauschalen Freeze. Kleine unabhängig prüfbare Teile dürfen als Entwurf bearbeitet werden;
produktive Teilbaselines benötigen benannten Umfang und dürfen keine offene Abhängigkeit verstecken.

## 11. Geplante Vertragstests

`FakeRules`, `ScriptedAgent`, `InMemorySession` und `FakeClock` modellieren Verträge, keine zweite Regellogik.
Abstrakte Tests laufen später gegen Fake und echte Implementierung. Ihre bloße Existenz beweist nicht die fachliche
Korrektheit des Fakes; Erwartungswerte stammen aus der freigegebenen Baseline.

Die Testspezifikation für die spätere TEST-1-Umsetzung ist im Kandidaten als CT-01 bis CT-37 mit Vorbedingungen und erwarteten
Ergebnissen formuliert; fachliche Fälle FT-01 bis FT-13 bleiben bis zur jeweiligen Sollauswahl bedingt.
Das ist kein behaupteter Testlauf und noch keine Fake-/Rules-Implementierung. BOOT-0s fünf Architekturtests prüfen
andere Eigenschaften. Beide Nachweisarten bleiben in der Übergabe getrennt.
