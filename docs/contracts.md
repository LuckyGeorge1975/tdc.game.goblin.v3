# Verträge (CONTRACT-1 · Entwurf v6)

Stand: 2026-12-09. **Ausgearbeiteter Baseline-Kandidat zur Prüfung; kein produktiver Freeze und keine fachliche API-Implementierung.**
Befehle, Events, Definitionen und Sichtbarkeit werden aus dem fachlich freigegebenen Spezifikationskern abgeleitet.
Signaturen sind Skizzen, nicht kompilierbare API-Zusagen. Entscheidungen/Offenes: [decisions.md](decisions.md).
Auftrag: [CONTRACT-1 / Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17).
[Baseline-Kandidat](contract-baseline.md) enthält konkrete fachliche Alternativen, technische Festlegungen,
Abhängigkeiten und CT-/FT-Prüffälle. Dieser Text beschreibt die Vertragsfamilien; der Kandidat konkretisiert ihre
Semantik, ohne fehlende Spielentscheidungen als bestätigt auszugeben.

C1-DRAFT-6 führt die bestätigten FIR-/DMG-Aussagen aus [Issue #20](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/20)
und die [Nutzerwahl in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603) fort: PCG32 mit festgelegtem Seed-/Stream-Verfahren,
keine Zufallsziehung bei den benannten automatischen Kampfergebnissen und freie Sichtlinie für direktes Feuer.
Die technischen Daten-/Ereignisformen bleiben Vorschläge; kein Name oder Feld wird durch diesen Text produktiv eingefroren.
PR #28 ist integriert und der gezielte P2-Nachtrag auf Head `349a7d5` nachgeprüft; Quellen und Prüfgrenze stehen
im Baseline-Kandidaten. Bestätigte Beschlüsse sind in [decisions.md](decisions.md) nachgeführt (B-22…B-25);
verbleibende Auswahl und technisches Review sind dort und in Issue #17 getrennt benannt.
C1-DRAFT-6 konkretisiert [Erstprofil A](contract-baseline.md#konkrete-auswahlvorlage-erstprofil-a):
fünf belegte Einheitentypen, Waffen-/Bewegungsrechte, Terrain-/Erholungs-/Zielvorschläge, Beispielmission und
acht erwartete Abnahmefälle. PA-01…PA-07 sind eine Auswahlvorlage, keine bereits bestätigte Regelmenge.
SPEC-F #32 ist als Ist-Quelle integriert; Transport ist dadurch nicht automatisch Teil dieses Erstprofils.
Die Profil-A-Auswahl ist zurückgestellt; sie ist keine Voraussetzung für die vollständige Vertragsausarbeitung.
C1-DRAFT-6 ergänzt den [vollständigen Abdeckungsplan](contract-baseline.md#vollständigkeitsziel-und-verhältnis-zum-ersten-spielprofil)
einschließlich IF-11 sowie geschlossene Ergebnis-/Fehlerformen. Vollständiger Entwurf, freigegebene Baseline und
ausführbares Spielprofil sind verschiedene Ergebnisse; die erste kleine Typmenge begrenzt das Vertragsmodell nicht.

Der vollständige Feld-/Variantenkatalog steht in Abschnitt 12; seine genauen Feldnamen, Tags und Ergebnisformen
konkretisieren die vorigen Skizzen. Keine zwei alternative APIs werden parallel eingefroren. Die aus dem integrierten
Entwurf übernommenen Kurzformen werden dem Katalog zugeordnet; Spiel-/Produktwahl bleibt in DP-01…12 offen.

## 0. Baseline und Reihenfolge

| Zustand | Bedeutung | Erlaubte Arbeit |
|---|---|---|
| Entwurf (jetzt C1-DRAFT-6) | konkrete Empfehlungen und technische Semantik, fachliche Abhängigkeiten benannt | beauftragte Ausarbeitung/Review; noch kein Konsumentenstart und kein Ersatz fehlender Regeln durch generische Payloads |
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
  ValidateAttack(MatchState, actor, contributions, target) -> AttackLegality
  Hash / Serialize / Deserialize -> nur host-intern
IViewProjector:
  Project(MatchState, MatchId, seat) -> PlayerView
  Filter(before, Step, MatchId, seat) -> ProjectedStep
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
keine Zusage eines bereits fertigen Hosts/Servers. Abstrakte Prüffälle CT-01 bis CT-42 im Baseline-Kandidaten bilden die Umsetzungsvorlage.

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

Die Testspezifikation für die spätere TEST-1-Umsetzung ist im Kandidaten als CT-01 bis CT-42 mit Vorbedingungen und erwarteten
Ergebnissen formuliert; fachliche Fälle FT-01 bis FT-13 bleiben bis zur jeweiligen Sollauswahl bedingt.
Das ist kein behaupteter Testlauf und noch keine Fake-/Rules-Implementierung. BOOT-0s fünf Architekturtests prüfen
andere Eigenschaften. Beide Nachweisarten bleiben in der Übergabe getrennt.

## 12. Vollständiger Feld- und Variantenkatalog (C1-DRAFT-6)

Dieser Abschnitt ist der **einzige vollständige Feldkatalog des aktuellen Entwurfs** für IF-01…08/11.
Die bisherigen Signaturskizzen erläutern ihn; bei Benennungsabweichungen ist die Zuordnung unten maßgeblich.
Kein C#-Code, keine ContractVersion und keine offene Spielregel werden dadurch freigegeben.
Die alte Skizze Step bezeichnet RuleStep; ApplyResult/SubmitResult benennen jetzt auch die äußeren
geschlossenen Erfolgs-/Fehlerhüllen. Keine produktive Parallel- oder Kompatibilitäts-API wird daraus abgeleitet.
Der Nutzerauftrag zur Vollausarbeitung ist [in Issue #17 dokumentiert](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7550168580).
Die [Entscheidungspakete DP-01…12](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline)
trennen Produktwahl, technische Reviewfragen und noch fehlende Quellen. Profil A bleibt optional.

### Notation, Geltung und geschlossene Formen

Die JSON-Blöcke beschreiben **Typen**, keine fertige Serializerimplementierung oder Produktfixtures.
Records nennen sämtliche Felder. Unionobjekte werden flach als `{"kind":"Case", ...CaseFelder}` kodiert;
die hier benannten Case-Schreibweisen sind exakt. Unbekannte Felder, Tags und Enumwerte werden abgelehnt,
nicht in Erweiterungsdaten gesammelt. Keine zweite Fire-Variante neben Attack. Generische Konstruktionen:

- `Seq<T>`: geordnete Liste; `Option<T>`: None oder Some(value:T), niemals implizites JSON-null.
- `Fact<T>`: Known(value:T), Unknown oder NotApplicable. Unknown ist kein 0-/Leerwert.
  Das ist eine Darstellungsform, keine Freigabe neuer VIS-Regeln. Im offenen Anfangsprofil sind anwendbare
  freigegebene Fakten Known; echte RNG-/Hostdaten sind unabhängig davon nie PlayerView.
- Primitive: Bool, String, I32/U32 und I64/U64. I32/U32 sind exakte JSON-Zahlen im jeweiligen Bereich;
  I64/U64 sind verlustfreie kanonische Dezimalstrings ohne führende Nullen/Pluszeichen/Minusnull.
  IdText folgt dem ID-Muster aus dem Baseline-Kandidaten; Uuid ist nichtleer, Hex64 sind 64 kleine Hexziffern.
  Bytes ist kanonisches Base64 **nur an ausdrücklich hostinternen Grenzen**.
- Die fünf opaken Typen sind lokale Handle-/Zustandsabstraktionen, keine Wire-Payloads. Eine Wireantwort
  Subscribed eröffnet einen gebundenen Stream; der lokale SubscriptionHandle selbst wird nicht serialisiert.
  Bei Remote-Simulation/Agenten ist damit kein neuer Netzvertrag freigegeben.
- Sammlungs-/Framegrenzen sind explizite RequestLimits des Hosts, keine hier erfundenen Spielwerte.
  Übergröße liefert RequestLimitExceeded bzw. HostLimitExceeded; nie stille Kürzung/letztes-Element-gewinnt.
  Gültige Regeln und Startdaten dürfen solche Fehler nicht als Niederlage oder fachliches NE interpretieren.

### IDs, Werte und Variantenkennungen

<!-- C1-SCHEMA:aliases -->
```json
{
  "aliases": {
    "UnitId": "IdText",
    "UnitTypeId": "IdText",
    "AbilityId": "IdText",
    "WeaponTypeId": "IdText",
    "ComponentId": "IdText",
    "SystemTypeId": "IdText",
    "TerrainId": "IdText",
    "RuleId": "IdText",
    "ProfileId": "IdText",
    "MissionId": "IdText",
    "WaveId": "IdText",
    "GoalId": "IdText",
    "TriggerId": "IdText",
    "AttackId": "IdText",
    "EffectId": "IdText",
    "StrategyId": "IdText",
    "ModelId": "IdText",
    "ContentId": "IdText",
    "MatchId": "Uuid",
    "EpochId": "Uuid",
    "WriterBindingId": "Uuid",
    "SimulationId": "Uuid",
    "SeatId": "IdText",
    "Digest": "Hex64",
    "VersionId": "IdText",
    "DurationMs": "U64",
    "SearchSeed": "U64",
    "WreckId": "IdText",
    "CargoPolicyId": "IdText",
    "RepairClassId": "IdText",
    "RoleId": "IdText"
  }
}
```

<!-- C1-SCHEMA:enums -->
```json
{
  "enums": {
    "Phase": ["Movement","Fire","Gev"],
    "MovementKind": ["Tracked","Gev","Infantry","Fixed","System"],
    "UnitActivity": ["Active","Disabled","Destroyed"],
    "ModuleLife": ["Intact","Destroyed","Spent"],
    "CrtResult": ["NE","D","X"],
    "OddsBand": ["OneToTwo","OneToOne","TwoToOne","ThreeToOne","FourToOne"],
    "AutomaticReason": ["HighOdds","BelowMinimumOdds","ZeroDefense"],
    "RuleBasedClass": ["Low","Medium","High"],
    "KnownHostFeature": ["CooperativeSteps","ModelInference","Threads","Networking","FileSource"],
    "Boundary": ["BeforeActivation","AfterActivation","AfterStep"],
    "ConditionMode": ["All","Any"],
    "TimeoutAction": ["EndPhase","EndActivation","Forfeit"],
    "DisconnectPolicy": ["KeepClockRunning","HostControlledPause"],
    "AgentStopReason": ["Cancelled","BudgetExhausted","NoResult","InvalidPlan","Unavailable","Failed"],
    "RequestRefusalCode": ["InvalidFrame","UnsupportedContractVersion","UnsupportedVariant","Unauthorized","WriterReplaced","RequestLimitExceeded"],
    "RuleFailureCode": ["MatchEnded","InactiveSeat","WrongPhase","ActorUnavailable","AbilityUnavailable","TargetUnavailable","OutOfRange","LineOfSightBlocked","DestinationUnavailable","PathUnavailable","BudgetExceeded","InvalidContributionSet","ProfileActionUnsupported","CargoCapacityExceeded","CargoTypeUnsupported","CargoTimingBlocked","CargoNotReady","ExpiredTurnToken"],
    "ValidationCode": ["UnsupportedRulesVersion","UnsupportedProfile","UnknownDefinition","DuplicateId","InvalidValue","InvalidMap","InvalidRoster","InvalidObjective","DigestMismatch","HostLimitExceeded","UnsupportedSchemaVersion"],
    "StreamEndReason": ["Disposed","Cancelled","MatchUnavailable","ResyncRequired","TransportLost"],
    "CommandKind": ["Move","Attack","EndPhase","Embark","Disembark","Engineer","Ram"],
    "RecipientRole": ["DeclaredTarget","Carrier","Passenger","Component"],
    "AreaKind": ["Movement","WeaponRange","LineOfSight"],
    "ActionCoverage": ["Complete","AtomicAndValidateCombinations"],
    "VehicleRepairMode": ["ClearDisabled","RestoreHealth"],
    "TriggerRepeat": ["Once","EveryMatchingBoundary"],
    "GoalStatus": ["Pending","Satisfied","Failed"],
    "WaveStatus": ["Pending","Entered","Discarded"],
    "SeatConnection": ["Connected","Disconnected","Resuming"],
    "WriterStatus": ["ReadOnly","ActiveWriter","Replaced"],
    "CapabilityFailureCode": ["RuleClassTooHigh","MissingFeature","ModelFormatUnsupported","InputSchemaMismatch","ResourcesUnverified","ModelUnavailable"],
    "MovementStage": ["Movement","Gev"]
  }
}
```

<!-- C1-SCHEMA:opaque -->
```json
{
  "opaque": [
    "MatchState",
    "SimulationState",
    "SubscriptionHandle",
    "ThinkHandle",
    "SimulatorHandle"
  ]
}
```


### Sämtliche Records und referenzierte Felder

<!-- C1-SCHEMA:records -->
```json
{
  "records": {
    "RuleRef": {"id":"RuleId","version":"VersionId"},
    "VersionSet": {"contract":"VersionId","rules":"VersionId","engine":"VersionId","content":"VersionId","replay":"VersionId"},
    "Hex": {"q":"I32","r":"I32"},
    "Rational": {"numerator":"I64","denominator":"U64"},
    "ActivationRef": {"seatId":"SeatId","number":"U64"},
    "TurnToken": {"seatId":"SeatId","activation":"U64"},
    "TurnStamp": {"activeSeat":"SeatId","phase":"Phase","round":"U64","activation":"U64"},
    "TreadBand": {"minimum":"U32","maximum":"U32","movement":"U32"},
    "WeaponDefinition": {"id":"WeaponTypeId","attack":"Magnitude","range":"U32","usesPerActivation":"U32","supply":"FireSupply","targetPolicy":"RuleRef","combinationPolicy":"RuleRef","componentDefense":"Option<U32>","delivery":"WeaponDelivery"},
    "WeaponSlot": {"id":"ComponentId","weaponTypeId":"WeaponTypeId","abilityId":"AbilityId"},
    "ToolSlot": {"id":"ComponentId","rule":"RuleRef","defense":"U32"},
    "BaySlot": {"id":"ComponentId","cargoPolicyId":"CargoPolicyId","defense":"U32"},
    "SystemDefinition": {"id":"SystemTypeId","initialTreads":"U32","components":"Seq<ComponentDefinition>","movement":"MovementBudget","destructionPolicy":"RuleRef"},
    "UnitDefinition": {"id":"UnitTypeId","movementKind":"MovementKind","movement":"MovementBudget","gevEligible":"Bool","damage":"DamageDefinition","weapons":"Seq<AbilityDefinition>","repairClass":"RepairClassId","cargoPolicy":"Option<CargoDefinition>","forceWeight":"Option<Rational>","defense":"DefenseModel","engineering":"Option<EngineeringDefinition>"},
    "AbilityDefinition": {"id":"AbilityId","weaponTypeId":"WeaponTypeId"},
    "DefenseEntry": {"unitTypeId":"UnitTypeId","adjustment":"DefenseAdjustment"},
    "MovementCostEntry": {"kind":"MovementKind","cost":"EntryCost"},
    "TerrainDefinition": {"id":"TerrainId","entryCosts":"Seq<MovementCostEntry>","defense":"Seq<DefenseEntry>","blocksLos":"Bool","entryEffect":"Option<RuleRef>"},
    "CargoDefinition": {"id":"CargoPolicyId","allowedTypes":"Seq<UnitTypeId>","capacity":"U32","costRule":"RuleRef","mixRule":"RuleRef","transferRule":"RuleRef","fireRule":"RuleRef","lossRule":"RuleRef"},
    "TransportTiming": {"lastEmbark":"PastActivation","lastDisembark":"PastActivation","passengerFireReadiness":"Readiness"},
    "WeaponUse": {"abilityId":"AbilityId","activation":"ActivationRef","usesConsumed":"U32","ammunition":"AmmunitionState"},
    "RecoveryState": {"cause":"RuleRef","readyFrom":"ActivationRef"},
    "InitialUnit": {"id":"UnitId","typeId":"UnitTypeId","owner":"SeatId","hex":"Hex","squads":"Option<U32>"},
    "TerrainCell": {"hex":"Hex","terrainId":"TerrainId"},
    "SeatDefinition": {"id":"SeatId","role":"RoleId"},
    "GoalDefinition": {"id":"GoalId","owner":"SeatId","policy":"RuleRef","targetUnits":"Seq<UnitId>"},
    "MissionTurnLimit": {"boundary":"Boundary","countingPolicy":"RuleRef","maximum":"U64","expiryRule":"RuleRef"},
    "ForceBudget": {"seatId":"SeatId","limit":"Rational","countingRule":"RuleRef"},
    "ReinforcementWave": {"id":"WaveId","owner":"SeatId","units":"Seq<InitialUnit>","entryPolicy":"RuleRef"},
    "MissionTrigger": {"id":"TriggerId","mode":"ConditionMode","conditions":"Seq<TriggerCondition>","actions":"Seq<TriggerAction>","rule":"RuleRef","repeat":"TriggerRepeat"},
    "MissionDefinition": {"id":"MissionId","seats":"Seq<SeatDefinition>","startingSeat":"SeatId","cells":"Seq<TerrainCell>","initialUnits":"Seq<InitialUnit>","goals":"Seq<GoalDefinition>","turnLimit":"Option<MissionTurnLimit>","waves":"Seq<ReinforcementWave>","triggers":"Seq<MissionTrigger>","forceBudgets":"Seq<ForceBudget>"},
    "RuleProfile": {"id":"ProfileId","revision":"VersionId","rules":"Seq<RuleRef>","visibility":"RuleRef","phaseOrder":"Seq<Phase>","los":"RuleRef","path":"RuleRef","goalCheck":"RuleRef","clock":"ClockPolicy","commandKinds":"Seq<CommandKind>","triggerOrder":"RuleRef"},
    "StartSnapshot": {"versions":"VersionSet","profile":"RuleProfile","mission":"MissionDefinition","unitDefinitions":"Seq<UnitDefinition>","weapons":"Seq<WeaponDefinition>","systems":"Seq<SystemDefinition>","terrain":"Seq<TerrainDefinition>","digest":"Digest"},
    "Contribution": {"unitId":"UnitId","abilityId":"AbilityId","method":"FireMethod"},
    "CommandEnvelope": {"matchId":"MatchId","seatId":"SeatId","clientSeq":"U64","expectedStateVersion":"U64","command":"Command"},
    "DirectEvaluation": {"groupId":"IdText","evaluation":"CombatEvaluation"},
    "Consequence": {"rule":"RuleRef","cause":"LossCause","effectIds":"Seq<EffectId>"},
    "AttackOutcome": {"recipient":"TargetRef","role":"RecipientRole","direct":"Option<DirectEvaluation>","consequences":"Seq<Consequence>","finalEffects":"Seq<EffectId>"},
    "AttackResolution": {"id":"AttackId","contributions":"Seq<Contribution>","target":"TargetRef","groups":"Seq<ResolutionGroup>","outcomes":"Seq<AttackOutcome>"},
    "RuleStep": {"next":"MatchState","events":"Seq<GameEvent>"},
    "Rejection": {"code":"RuleFailureCode","rule":"Option<RuleRef>","details":"FailureDetails"},
    "UnitView": {"id":"UnitId","typeId":"Fact<UnitTypeId>","owner":"Fact<SeatId>","location":"Fact<UnitLocation>","condition":"Fact<UnitCondition>","weaponUse":"Fact<Seq<WeaponUse>>","transportTiming":"Fact<TransportTiming>","material":"Fact<U32>","activity":"Fact<UnitActivity>","movementUse":"Fact<Seq<MovementUse>>","engineeringUse":"Fact<EngineeringUse>","stats":"Fact<UnitStatsView>"},
    "PlayerView": {"matchId":"MatchId","seatId":"SeatId","stateVersion":"U64","profileId":"ProfileId","turn":"TurnState","cells":"Seq<TerrainCell>","units":"Seq<UnitView>","goals":"Seq<GoalView>","wrecks":"Seq<WreckView>","waves":"Seq<WaveView>","turnLimit":"Fact<Option<TurnLimitView>>"},
    "PublicAttack": {"attackId":"AttackId","target":"Fact<TargetRef>","outcomes":"Fact<Seq<AttackOutcome>>"},
    "Cursor": {"epoch":"EpochId","position":"U64"},
    "ViewUpdate": {"cursor":"Cursor","fromVersion":"U64","toVersion":"U64","viewAfter":"PlayerView","viewHash":"Digest","events":"Seq<PlayerEvent>"},
    "ClockSample": {"token":"TurnToken","remaining":"DurationMs","running":"Bool"},
    "Snapshot": {"cursor":"Cursor","view":"PlayerView","viewHash":"Digest","clock":"Option<ClockSample>","writerResume":"Option<WriterResumeInfo>","sessionStatus":"Seq<SessionStatus>"},
    "ReceiptRef": {"matchId":"MatchId","seatId":"SeatId","clientSeq":"U64"},
    "WriterResumeInfo": {"bindingId":"WriterBindingId","nextClientSeq":"U64","lastReceipt":"Option<SubmitReceipt>"},
    "JoinRequest": {"matchId":"MatchId","seatId":"SeatId","contractVersion":"VersionId","mode":"JoinMode"},
    "AreaRequest": {"unitId":"UnitId","kind":"AreaKind","abilityId":"Option<AbilityId>"},
    "QueryEnvelope": {"matchId":"MatchId","seatId":"SeatId","stateVersion":"U64","query":"Query"},
    "AreaCell": {"hex":"Hex","cost":"Option<U32>"},
    "AreaResult": {"kind":"AreaKind","unitId":"UnitId","cells":"Seq<AreaCell>"},
    "LegalActionsResult": {"actions":"Seq<Command>","coverage":"ActionCoverage"},
    "ValidationIssue": {"code":"ValidationCode","path":"Seq<PathPart>","inputId":"Option<IdText>","rule":"Option<RuleRef>"},
    "ContentRequest": {"source":"ContentSource","expectedSchema":"VersionId","expectedDigest":"Option<Digest>"},
    "RngStart": {"algorithm":"VersionId","initialization":"VersionId","dieMapping":"VersionId","seed":"U64","streamId":"U64"},
    "RngState": {"algorithm":"VersionId","state":"U64","increment":"U64"},
    "RecordEntry": {"fromVersion":"U64","toVersion":"U64","cause":"RecordedCause","hostTimeDiagnostic":"Option<String>"},
    "Checkpoint": {"stateVersion":"U64","stateHash":"Digest"},
    "MatchRecord": {"matchId":"MatchId","versions":"VersionSet","start":"StartSnapshot","rngStart":"RngStart","entries":"Seq<RecordEntry>","checkpoints":"Seq<Checkpoint>"},
    "HostStateImage": {"engineVersion":"VersionId","rulesVersion":"VersionId","stateVersion":"U64","canonicalState":"Bytes","stateHash":"Digest"},
    "RuntimeClockSave": {"policy":"ClockPolicy","remainingBySeat":"Seq<SeatTime>","paused":"Bool"},
    "SeatTime": {"seatId":"SeatId","remaining":"DurationMs"},
    "SeatReceiptLog": {"seatId":"SeatId","nextClientSeq":"U64","receipts":"Seq<ReceiptLogEntry>"},
    "RuntimeSave": {"matchId":"MatchId","start":"StartSnapshot","state":"HostStateImage","record":"MatchRecord","receiptLogs":"Seq<SeatReceiptLog>","clock":"RuntimeClockSave","rngStart":"RngStart"},
    "ThinkBudget": {"workUnits":"U64","softDuration":"DurationMs","maximumPlanLength":"U32"},
    "ThinkSlice": {"workUnits":"U32","softDuration":"DurationMs"},
    "ModelRef": {"id":"ModelId","version":"VersionId","inputSchema":"VersionId","format":"IdText","digest":"Digest"},
    "AgentProfile": {"id":"ProfileId","behavior":"AgentBehavior"},
    "HostCapabilities": {"platformId":"IdText","ruleBasedMaximum":"RuleBasedClass","features":"Seq<KnownHostFeature>","modelFormats":"Seq<IdText>","modelInputSchemas":"Seq<VersionId>","trainedResourcesVerified":"Bool"},
    "CapabilityFailure": {"profileId":"ProfileId","missingFeatures":"Seq<KnownHostFeature>","model":"Option<ModelRef>","code":"CapabilityFailureCode"},
    "AgentPlan": {"sourceVersion":"U64","sourceViewHash":"Digest","commands":"Seq<Command>"},
    "DecisionContext": {"view":"PlayerView","viewHash":"Digest","simulator":"SimulatorHandle","budget":"ThinkBudget","searchSeed":"SearchSeed","profile":"AgentProfile"},
    "AssumedUnit": {"typeId":"UnitTypeId","owner":"SeatId","location":"Hex","condition":"UnitCondition"},
    "SimulationRequest": {"view":"PlayerView","viewHash":"Digest","assumptions":"SimulationAssumptions","searchSeed":"SearchSeed"},
    "SimulationRoot": {"id":"SimulationId","state":"SimulationState","sourceVersion":"U64","sourceViewHash":"Digest"},
    "SimulationStep": {"state":"SimulationState","events":"Seq<PlayerEvent>"},
    "SimulatorBinding": {"handle":"SimulatorHandle","root":"SimulationRoot"},
    "ReceiptLogEntry": {"request":"CommandEnvelope","receipt":"SubmitReceipt"},
    "MaterialDefinition": {"initial":"U32","maximum":"U32"},
    "EngineeringDefinition": {"rule":"RuleRef","material":"MaterialDefinition","tools":"ToolRequirement"},
    "WreckView": {"id":"WreckId","hex":"Hex","sourceType":"Fact<UnitTypeId>"},
    "BlastBand": {"distance":"U32","attack":"Magnitude"},
    "RequestLimits": {"maximumFrameBytes":"U32","maximumCollectionItems":"U32","maximumTextBytes":"U32","maximumValidationIssues":"U32"},
    "AttackPreviewTarget": {"target":"Fact<TargetRef>","evaluation":"Fact<PreviewEvaluation>"},
    "AttackPreview": {"targets":"Seq<AttackPreviewTarget>"},
    "GoalView": {"id":"GoalId","owner":"SeatId","status":"Fact<GoalStatus>","targetUnits":"Fact<Seq<UnitId>>"},
    "WaveView": {"id":"WaveId","owner":"Fact<SeatId>","status":"Fact<WaveStatus>","due":"Fact<Option<ActivationRef>>","unitIds":"Fact<Seq<UnitId>>"},
    "TurnLimitView": {"maximum":"U64","current":"U64","remaining":"U64","seatId":"Option<SeatId>"},
    "MatchSummary": {"stateVersion":"U64","turn":"TurnState"},
    "ProjectedStep": {"fromVersion":"U64","toVersion":"U64","viewAfter":"PlayerView","viewHash":"Digest","events":"Seq<PlayerEvent>"},
    "SessionStatus": {"seatId":"SeatId","connection":"SeatConnection","writer":"WriterStatus"},
    "SessionStatusUpdate": {"cursor":"Cursor","status":"SessionStatus"},
    "MovementUse": {"stage":"MovementStage","activation":"ActivationRef","actionsConsumed":"U32","costSpent":"U32"},
    "EngineeringUse": {"lastAction":"PastActivation"},
    "AbilityView": {"id":"AbilityId","attack":"Fact<U64>","range":"Fact<U32>","usesRemaining":"Fact<U32>","ammunition":"Fact<AmmunitionState>"},
    "ComponentDefenseView": {"id":"ComponentId","defense":"Fact<U32>"},
    "UnitStatsView": {"defense":"Fact<U32>","movementBudget":"Fact<U32>","gevBudget":"Fact<U32>","abilities":"Seq<AbilityView>","components":"Seq<ComponentDefenseView>"}
  }
}
```


### Sämtliche geschlossenen Unionvarianten

<!-- C1-SCHEMA:unions -->
```json
{
  "unions": {
    "MatchOutcome": {"Winner":{"seatId":"SeatId","reason":"RuleRef","goalId":"Option<GoalId>"},"Draw":{"reason":"RuleRef"}},
    "TurnState": {"Running":{"stamp":"TurnStamp"},"Finished":{"lastStamp":"TurnStamp","outcome":"MatchOutcome"}},
    "Fact": {"Known":{"value":"T"},"Unknown":{},"NotApplicable":{}},
    "Magnitude": {"Constant":{"value":"U32"},"CurrentSquads":{}},
    "MovementBudget": {"NoMove":{},"OnePhase":{"movement":"U32"},"TwoPhases":{"movement":"U32","gev":"U32"},"ByTreads":{"bands":"Seq<TreadBand>"}},
    "FireSupply": {"MissionUnlimited":{},"MissionLimited":{"initial":"U32"}},
    "ComponentDefinition": {"Weapon":{"slot":"WeaponSlot"},"Tool":{"slot":"ToolSlot"},"Bay":{"slot":"BaySlot"}},
    "DamageDefinition": {"Vehicle":{"damageRule":"RuleRef","recoveryRule":"RuleRef"},"Squads":{"maximum":"U32","damageRule":"RuleRef"},"FixedInfantry":{"initialHealth":"U32","damageRule":"RuleRef"},"System":{"systemTypeId":"SystemTypeId"}},
    "DefenseAdjustment": {"Unchanged":{},"Add":{"value":"I32"},"Multiply":{"factor":"Rational","roundingRule":"RuleRef"}},
    "EntryCost": {"Impassable":{},"Cost":{"value":"U32"}},
    "Readiness": {"Ready":{},"From":{"activation":"ActivationRef"}},
    "PastActivation": {"Never":{},"At":{"activation":"ActivationRef"}},
    "MountRef": {"OpenDeck":{},"DroneBay":{"componentId":"ComponentId"}},
    "UnitLocation": {"MapCell":{"hex":"Hex"},"CarriedBy":{"carrierId":"UnitId","mount":"MountRef"}},
    "AmmunitionState": {"MissionUnlimited":{},"MissionRemaining":{"count":"U32"}},
    "UnitCondition": {"Vehicle":{"status":"UnitActivity","recovery":"Option<RecoveryState>"},"Squads":{"current":"U32"},"FixedInfantry":{"health":"U32"},"System":{"treads":"U32","modules":"Seq<ComponentState>"}},
    "TriggerCondition": {"AtActivation":{"activation":"ActivationRef","boundary":"Boundary"},"UnitDestroyed":{"unitId":"UnitId"},"WaveResolved":{"waveId":"WaveId"}},
    "TriggerAction": {"ActivateWave":{"waveId":"WaveId"},"RemoveTurnLimit":{},"ChangeTerrain":{"cell":"TerrainCell"}},
    "ClockPolicy": {"NoClock":{},"PerActivation":{"allowance":"DurationMs","timeoutAction":"TimeoutAction","disconnect":"DisconnectPolicy"},"MatchBudget":{"perSeat":"DurationMs","timeoutAction":"TimeoutAction","disconnect":"DisconnectPolicy"}},
    "TargetRef": {"Unit":{"unitId":"UnitId"},"Component":{"unitId":"UnitId","componentId":"ComponentId"},"Treads":{"unitId":"UnitId"},"Hex":{"hex":"Hex"}},
    "Command": {"Move":{"unitId":"UnitId","destination":"Hex"},"Attack":{"contributions":"Seq<Contribution>","target":"TargetRef"},"EndPhase":{},"Embark":{"cargoId":"UnitId","carrierId":"UnitId","mount":"MountRef"},"Disembark":{"cargoId":"UnitId","destination":"Hex"},"Engineer":{"unitId":"UnitId","job":"EngineeringJob"},"Ram":{"unitId":"UnitId","targetId":"UnitId"}},
    "SystemCommand": {"TimeExpired":{"token":"TurnToken"}},
    "ResolutionGroup": {"Rolled":{"id":"IdText","die":"U32"},"Automatic":{"id":"IdText","reason":"AutomaticReason"}},
    "CombatEvaluation": {"Crt":{"attack":"U64","defense":"U32","band":"Option<OddsBand>","result":"CrtResult"},"Treads":{"rule":"RuleRef","attack":"U64","success":"Bool","loss":"U32"}},
    "LossCause": {"CarrierLost":{"carrierId":"UnitId"},"BayLost":{"carrierId":"UnitId","bayId":"ComponentId"}},
    "GameEvent": {"UnitMoved":{"unitId":"UnitId","from":"Hex","to":"Hex","path":"Seq<Hex>","phase":"Phase"},"AttackResolved":{"resolution":"AttackResolution"},"UnitRecovered":{"unitId":"UnitId","activation":"ActivationRef"},"CargoEmbarked":{"cargoId":"UnitId","carrierId":"UnitId","mount":"MountRef","from":"Hex"},"CargoDisembarked":{"cargoId":"UnitId","carrierId":"UnitId","to":"Hex","cause":"Option<LossCause>","mount":"MountRef"},"PhaseChanged":{"before":"TurnStamp","after":"TurnState"},"MatchEnded":{"outcome":"MatchOutcome"},"TerrainChanged":{"cell":"TerrainCell"},"WaveEntered":{"waveId":"WaveId","units":"Seq<UnitId>"},"UnitDisabled":{"effectId":"EffectId","unitId":"UnitId","recovery":"RecoveryState","cause":"EffectCause"},"InfantryReduced":{"effectId":"EffectId","unitId":"UnitId","before":"U32","after":"U32","cause":"EffectCause"},"WeaponDestroyed":{"effectId":"EffectId","unitId":"UnitId","componentId":"ComponentId","cause":"EffectCause"},"TreadsLost":{"effectId":"EffectId","unitId":"UnitId","before":"U32","after":"U32","cause":"EffectCause"},"BayDestroyed":{"effectId":"EffectId","unitId":"UnitId","bayId":"ComponentId","cause":"EffectCause"},"UnitDestroyed":{"effectId":"EffectId","unitId":"UnitId","cause":"EffectCause"},"MaterialChanged":{"unitId":"UnitId","before":"U32","after":"U32","rule":"RuleRef"},"UnitRepaired":{"unitId":"UnitId","change":"RepairChange","rule":"RuleRef"},"WreckRemoved":{"wreckId":"WreckId","rule":"RuleRef"},"TriggerFired":{"triggerId":"TriggerId"},"GoalChanged":{"goalId":"GoalId","status":"GoalStatus"},"WaveDiscarded":{"waveId":"WaveId","rule":"RuleRef"},"TurnLimitChanged":{"limit":"Option<TurnLimitView>"},"RamResolved":{"unitId":"UnitId","targetId":"UnitId","rule":"RuleRef","effectIds":"Seq<EffectId>"}},
    "FailureDetails": {"None":{},"Actor":{"unitId":"UnitId"},"Ability":{"unitId":"UnitId","abilityId":"AbilityId"},"Target":{"target":"TargetRef"},"Destination":{"hex":"Hex"},"Cargo":{"cargoId":"UnitId","carrierId":"UnitId"},"Budget":{"unitId":"UnitId","available":"U32","required":"U32"}},
    "ApplyResult": {"Applied":{"step":"RuleStep"},"Rejected":{"rejection":"Rejection"}},
    "PlayerEvent": {"UnitShown":{"unit":"UnitView"},"AttackShown":{"attack":"PublicAttack"},"PhaseShown":{"turn":"TurnState"},"MatchShown":{"outcome":"MatchOutcome"},"TerrainShown":{"cell":"TerrainCell"},"WreckShown":{"wreck":"WreckView"},"GoalShown":{"goal":"GoalView"},"WaveShown":{"wave":"WaveView"},"TurnLimitShown":{"limit":"Fact<Option<TurnLimitView>>"}},
    "SubmitReceipt": {"Accepted":{"request":"ReceiptRef","stateVersion":"U64","cursor":"Cursor"},"Rejected":{"request":"ReceiptRef","stateVersion":"U64","rejection":"Rejection"},"Stale":{"request":"ReceiptRef","expected":"U64","actual":"U64"}},
    "JoinMode": {"ReadOnly":{},"Writer":{}},
    "JoinResult": {"Joined":{"snapshot":"Snapshot","contractVersion":"VersionId"},"RequestRefused":{"code":"RequestRefusalCode"},"MatchUnavailable":{}},
    "SubmitResult": {"Receipt":{"receipt":"SubmitReceipt"},"Conflict":{"clientSeq":"U64"},"OutOfOrder":{"nextClientSeq":"U64"},"RequestRefused":{"code":"RequestRefusalCode"},"MatchUnavailable":{}},
    "StreamItem": {"Snapshot":{"snapshot":"Snapshot"},"Update":{"update":"ViewUpdate"},"Clock":{"sample":"ClockSample"},"ResyncRequired":{},"End":{"reason":"StreamEndReason"},"Status":{"update":"SessionStatusUpdate"}},
    "SubscribeResult": {"Subscribed":{"handle":"SubscriptionHandle"},"RequestRefused":{"code":"RequestRefusalCode"},"MatchUnavailable":{}},
    "Query": {"Areas":{"request":"AreaRequest"},"LegalActions":{"unitId":"Option<UnitId>"},"ValidateAttack":{"contributions":"Seq<Contribution>","target":"TargetRef"}},
    "AttackLegality": {"Legal":{"preview":"AttackPreview"},"Illegal":{"rejection":"Rejection"}},
    "QueryPayload": {"Areas":{"result":"AreaResult"},"LegalActions":{"result":"LegalActionsResult"},"AttackLegality":{"result":"AttackLegality"}},
    "QueryResult": {"Success":{"stateVersion":"U64","viewHash":"Digest","payload":"QueryPayload"},"StaleQuery":{"requested":"U64","actual":"U64"},"Rejected":{"rejection":"Rejection"},"RequestRefused":{"code":"RequestRefusalCode"},"MatchUnavailable":{}},
    "PathPart": {"Field":{"name":"String"},"Index":{"value":"U32"}},
    "StartResult": {"Created":{"state":"MatchState"},"StartRejected":{"issues":"Seq<ValidationIssue>"}},
    "ContentSource": {"Embedded":{"id":"ContentId"},"RelativeFile":{"path":"String"},"Https":{"uri":"String"}},
    "ContentResult": {"Loaded":{"snapshot":"StartSnapshot"},"Invalid":{"issues":"Seq<ValidationIssue>"},"Unavailable":{"source":"ContentSource"}},
    "RecordedCause": {"Client":{"seatId":"SeatId","command":"Command"},"System":{"command":"SystemCommand"}},
    "ReplayResult": {"Verified":{"lastVersion":"U64"},"Mismatch":{"stateVersion":"U64","expected":"Digest","actual":"Digest"},"Rejected":{"issues":"Seq<ValidationIssue>"}},
    "ProfileAdmission": {"Allowed":{},"Rejected":{"failure":"CapabilityFailure"}},
    "ThinkStatus": {"Running":{},"Completed":{"plan":"Option<AgentPlan>"},"Stopped":{"reason":"AgentStopReason","best":"Option<AgentPlan>"}},
    "SimulationAssumptions": {"OpenInformation":{},"ExplicitHiddenModel":{"rule":"RuleRef","units":"Seq<AssumedUnit>"}},
    "SimulationResult": {"Applied":{"step":"SimulationStep"},"Rejected":{"rejection":"Rejection"}},
    "SimulationCreateResult": {"Created":{"binding":"SimulatorBinding"},"Rejected":{"issues":"Seq<ValidationIssue>"}},
    "DefenseModel": {"Scalar":{"value":"Magnitude"},"ByComponent":{}},
    "ComponentState": {"Weapon":{"id":"ComponentId","life":"ModuleLife","readiness":"Readiness"},"Tool":{"id":"ComponentId","destroyed":"Bool","readiness":"Readiness"},"Bay":{"id":"ComponentId","destroyed":"Bool","readiness":"Readiness"}},
    "EffectCause": {"DirectAttack":{"attackId":"AttackId"},"Consequential":{"cause":"LossCause","rule":"RuleRef"},"RuleAction":{"actorId":"UnitId","rule":"RuleRef"}},
    "AgentBehavior": {"RuleBased":{"class":"RuleBasedClass","planner":"StrategyId","mover":"StrategyId","shooter":"StrategyId"},"Trained":{"model":"ModelRef","planner":"StrategyId","mover":"StrategyId","shooter":"StrategyId"}},
    "ToolRequirement": {"NoTool":{},"AtLeast":{"minimum":"U32","eligible":"Seq<ComponentId>"}},
    "EngineeringJob": {"ClearTerrain":{"hex":"Hex"},"BuildPosition":{"hex":"Hex"},"BuildBridge":{"hex":"Hex"},"RepairVehicle":{"targetId":"UnitId","mode":"VehicleRepairMode"},"RepairTreads":{"targetId":"UnitId"},"RepairComponent":{"targetId":"UnitId","componentId":"ComponentId"},"Salvage":{"wreckId":"WreckId"}},
    "RepairChange": {"VehicleEnabled":{},"HealthRestored":{"before":"U32","after":"U32"},"TreadsRestored":{"before":"U32","after":"U32"},"ComponentRestored":{"componentId":"ComponentId","readiness":"Readiness"}},
    "FireMethod": {"Direct":{},"Spotted":{"spotterId":"UnitId"}},
    "WeaponDelivery": {"DirectFire":{},"SpotterFire":{"rule":"RuleRef"},"HexMissile":{"rule":"RuleRef","bands":"Seq<BlastBand>"}},
    "PreviewEvaluation": {"Crt":{"attack":"U64","defense":"U32","band":"Option<OddsBand>","automatic":"Option<AutomaticReason>"},"Treads":{"attack":"U64","rule":"RuleRef"}}
  }
}
```


### Verbindungs- und Konsistenzbedingungen des Kandidaten

**Definition und Instanz:** UnitDefinition beschreibt den Typ; UnitView ist eine Projektion einer konkreten Einheit.
Die tatsächliche UnitState-Repräsentation bleibt Rules-intern und wird nicht als öffentliches HP-DTO eingefroren.
Systeme verwenden DefenseModel.ByComponent und ihre Komponentenverteidigung; Treads haben keinen erfundenen D-Wert.
Jeder WeaponSlot bindet eine konkrete AbilityId; Contribution identifiziert mit UnitId/AbilityId genau ein Einsatzrecht.
UnitView.stats und die Bewegungs-/Feuer-/Engineering-Verbrauchsangaben sind ebenfalls autoritative Projektionen:
UI leitet effektives D, Tread-Bewegung oder verfügbare Einsätze nicht selbst aus Regeldefinitionen ab.
Systeme haben defense=NotApplicable und eigene Komponentenverteidigung; unzulässige GEV-Phase ist NotApplicable,
nicht ein geratener Nullwert. Fact.Unknown bleibt von beidem getrennt.
UnitView.activity ist die autoritative projizierte Aktivitäts-/Lebensangabe; der Client berechnet sie nicht aus
Treads/Slots neu. Sie muss zur sichtbaren condition konsistent sein. Spent gilt nur für verbrauchbare Waffenslots, nicht für Werkzeuge oder Buchten. Intakte Module können noch unbereit sein.
MovementKind, GEV-Zulassung und Schadensmodell sind unabhängige Daten: z. B. ist U07 kein Tread-System allein wegen
seines Alt-`mode ogre`. Alle Referenzen müssen im geschlossenen Startsnapshot bzw. bekannten Engine-Regelkatalog auflösbar sein.

**Aktivierungsbezug:** ActivationRef.number, TurnToken.activation und TurnStamp.activation bezeichnen dieselbe
sitzbezogene eigene Aktivierungszählung, keinen globalen Zug- oder Rundenzähler. Für die laufende Aktivierung gilt
ActivationRef.seatId = TurnToken.seatId = TurnStamp.activeSeat und
ActivationRef.number = TurnToken.activation = TurnStamp.activation. Die unterschiedliche Feldschreibweise ist damit
eine ausdrückliche Zuordnung, keine Umrechnung. Ein Bereitschaftsvergleich nutzt nur Referenzen desselben Sitzes;
der Sitz ist bei fremder aktueller Aktivierung nicht aus TurnStamp.activeSeat zu erraten. TransportTiming,
RecoveryState und EngineeringUse behalten ihren jeweils gespeicherten Sitzbezug. TurnStamp.round bleibt getrennt;
die fachliche Grenzwirkung aus ENG-D6 ist durch diese technische Zuordnung nicht entschieden.

**Auswertungen und Fakten:** Direkte CRT-/Tread-Auswertung und nachgelagerter Verlust bleiben getrennt.
AttackOutcome.finalEffects und Consequence.effectIds verweisen auf **EffectIds tatsächlicher Änderungsereignisse**
desselben Regelschritts. Die Werte werden nicht zusätzlich im Outcome noch einmal angewandt. Eine Konsequenz
beschreibt die Ursache vorhandener UnitDestroyed-/BayDestroyed-Fakten, keine zweite Zerstörung.
Ein Empfänger ohne direkte Prüfung hat direct=None, keine erfundene Quote oder Wurfgruppe.
Jede direkte Auswertung referenziert genau eine vorhandene ResolutionGroup; Rolled.die liegt in 1…6.
Ein Hex-Target ist ein deklarierter Zielpunkt, kein Empfänger mit erfundenem D; Outcomes adressieren tatsächliche
Einheiten/Komponenten/Treads. Flächen-/Terrainwirkung braucht ihre ausdrückliche Profilregel.
Automatic enthält keinen Würfelwert. CRT-Bänder gelten nur für D>0 im gewürfelten Bereich; automatische Grenzfälle
verwenden band=None und den Gruppen-Grund. Geordnete Gruppen, Empfänger und Fakten brauchen die gewählte Profilpolicy.
Nach terminalem Ergebnis erzeugt kein zweiter Command einen weiteren Regelschritt.

**Numerik und Startprüfung:** Rational hat einen positiven Nenner, wird gekürzt und ohne Float übertragen;
Geld-/Kräftebudgeteinheiten werden nicht durch die technische Bruchdarstellung festgelegt. Negative Gewichte/Kosten,
Werte außerhalb ihrer fachlich gewählten Grenzen, doppelte IDs/Zellen, inkonsistente Sitz-/Typ-/Komponentenbezüge,
unpassende condition-/Definition-Kombinationen und unzulässige Startziele werden definiert abgelehnt.
Magnitude.CurrentSquads setzt ein bestätigtes Truppmodell voraus. Fehlende anwendbare Grundwerte sind Fehler;
ein fehlender zulässiger Terrainmodifikator lässt gültiges Grund-D unverändert. Eintrittskosten 0 sind nur zulässig,
wenn die gewählte Regel sie ausdrücklich erlaubt; kein Float-Infinity für unpassierbar.
Alle Additionen/Produkte werden geprüft; die PCG-Moduloausnahme bleibt ausdrücklich begrenzt.
Werte für tatsächliche Einheitentypen/Terrain/Starttruppen werden durch diesen Typenkatalog nicht ausgewählt.

**Sitz, Writer, Receipt:** Aufrufe erhalten einen vom Host autorisierten Kontext; ein MatchId/SeatId/WriterBindingId-Feld
allein ist kein Berechtigungsnachweis. Die Writerbindung gehört nicht zum kanonischen Idempotenzrequest.
ReceiptRef bindet Match, Sitz und Seq. ReceiptLogEntry speichert **Originalrequest samt ExpectedStateVersion und
Befehlsinhalt** und Ergebnis; ein Digest allein ersetzt den exakten Vergleich nicht. Gleiche Seq mit anderer
Beitragsreihenfolge ist ein anderer kanonischer Request, auch wenn ein Profil beide fachlich gleich auflösen würde.
Originalreceipt vor erneuter Stale-Prüfung nachschlagen. Nur erstmaliges Accepted/Rejected/Stale verbraucht eine Seq;
Conflict/OutOfOrder/RequestRefused/MatchUnavailable tun das nicht. Die Union SubmitResult.Receipt enthält diese drei
gespeicherten Fälle; die frühere Skizze `Accepted | Rejected | Stale` bezeichnet dieselben Inhalte ohne äußere Hülle.
Technischer Abbruch/Exception ist keine weitere fachliche Rejection-Variante. Eine verlorene Antwort wird durch
unveränderten Retry geklärt, nicht durch einen erfundenen Ersatzbefehl.

**PlayerUpdate und Query:** Der Projektor erhält MatchId explizit vom gebundenen Host; Rules erzeugt keine UUID. ProjectedStep hat keinen Cursor.
Erst Runtime bindet den sitzbezogenen Streamcursor am atomaren Commit daran.
ViewUpdate ist die präzisierte Form von PlayerUpdate: eine vollständige viewAfter mit
zugehörigem ViewHash und Ereignissen am selben atomaren Schnitt. Der Client ersetzt seine Sicht; er wendet Ereignisse
nicht als zweite Regelberechnung an. Das ist zunächst einfacher prüfbar, kostet aber O(Sichtgröße) je Update.
Eine spätere Deltaoptimierung braucht ein eigenes Schema/Review/Messung; sie ist keine unbenannte zweite Variante.
Cursor/Version/Wirkung bleiben wie in §5 getrennt. SessionStatusUpdate trägt ausschließlich für den Sitz freigegebene Verbindungs-/Writerfakten; kein fremder
Resume-/Sequenzstand und keine neue Disconnect-Spielregel. Sitzstatus darf dauerhaft den Cursor ohne Regelversion ändern;
dafür kann ein ViewUpdate fromVersion=toVersion tragen. Ein Regelschritt erhöht genau um 1. ClockSamples sind flüchtig.
GoalView/WaveView/TurnLimitView sind autoritative projizierte Fortschritts-/Limitangaben; der Client berechnet
Zielerfüllung, Pending-Zählung oder Limitpriorität nicht aus GoalDefinition/Einheiten neu.
Nicht freigegebene Wellen/Ziele werden auch nicht durch unbekannte Platzhaltereinträge oder Listenlängen offengelegt.
PublicAttack/Fact verschaffen keine Berechtigung: Projektor prüft **jedes** enthaltene Ziel, Ergebnis und Referenz,
darf unzulässige Fakten weglassen und gibt auch über ausgelassene Events keine echte RNG-Zukunft preis.
Offene Kartenkenntnis hebt die direkte LoS-Pflicht nicht auf.

LegalActionsResult nennt seine Abdeckung: Complete oder AtomicAndValidateCombinations. Im zweiten Fall sind gelieferte
Commands tatsächlich legal, aber nicht sämtliche Kombinationen aufgezählt. Zusammengesetzte Kandidaten werden über
ValidateAttack rein und atomar geprüft. Ein gültiger ValidateAttack-Query liefert Success mit Legal/Illegal;
Rejected ist für den nicht zulässigen Abfragekontext, nicht eine zweite beliebige Kodierung desselben konkreten Prüfergebnisses.
Legal enthält nur eine freigegebene, versionierte Vorschau, keine künftigen Würfe. Keine exponentielle Vollauflistung und kein Probe-Apply mit Match-RNG.
AreasResult ist Vorschau, keine Aktionszusage. StaleQuery bezieht sich auf den geprüften aktuellen Schnitt; danach
weiterlaufende Partie macht eine korrekt versionierte Antwort nicht rückwirkend falsch.
Bei übergroßen Ergebnissen definiert ablehnen, nicht unbemerkt als Complete kürzen. Paginierung ist keine
unfertig versteckte Variante dieses Entwurfs.

**Save/Replay und Datenbesitz:** StartSnapshot ist selbsttragend; Model-/Präsentationsassets sind keine heimlichen
Regelinputs. VersionSet-Duplikate in MatchRecord/StartSnapshot müssen exakt übereinstimmen.
HostStateImage.canonicalState ist Rules-eigenes kanonisches Schema und enthält **sämtlichen aktuellen** regelwirksamen
Zustand einschließlich PCG-State/Inkrement, Transferhistorie, Bereitschaft, Trigger-/Wellenzustand und Ressourcen.
RngState beschreibt diese interne RNG-Form; es ist keine zusätzlich unabhängige zweite Kopie im HostStateImage.
RuntimeSave.rngStart und MatchRecord.rngStart müssen gleich sein; RngStart ersetzt nie den aktuellen Generatorstand.
Runtime ist alleiniger Erzeuger und Konsument von RuntimeSave an der autorisierten hostinternen Speicher-/Ladegrenze.
Beim Speichern erfasst Runtime Rules.Serialize, StartSnapshot, MatchRecord, Receiptlogs und Uhr am selben seriellen
Commit-Schnitt; währenddessen darf kein weiterer Commit dazwischenlaufen. Beim Laden prüft Runtime die zusammengehörigen
Versionen, Match-/Sitz-/Receiptbezüge und Zustands-/Recordversionen vor der Veröffentlichung, lässt Rules.Deserialize
den Rules-Zustand einschließlich des internen RngState rekonstruieren und stellt Receipt-/Uhrzustand wieder her.
Ein inkonsistenter Save erzeugt keine teilweise benutzbare Partie. Eine konkrete Speicher-I/O-/Dateiformat-API ist
damit nicht implementiert oder freigegeben; RuntimeSave ist weder Session-Request noch Spieler-/Agentenexport.
Unveränderliche eigene Daten/Kopien statt Fremdlisten; kein I/O/RNG/Threadstart beim bloßen Lesen/Serialisieren.
Ein wiederhergestellter RuntimeSave erhält neue Writerbindungen und darf eine neue StreamEpoch/Snapshot-Resync
verwenden; alte Receipts bleiben exakt abrufbar, alte Streams/Writer dürfen nicht weitercommitten. Transportauthentifizierung
und sichere Aufbewahrung von Host-Saves gehören zum späteren Runtime-/Serverauftrag, nicht zur Spielersicht.
Checkpoint 0 bindet auch die Initialisierung; weitere Checkpoints jeden akzeptierten Schritt/Endzustand.
Unbekannte Version/Policy, Digest-/Checkpointabweichung oder fehlende Startdefinitionen werden nicht still repariert.

**Agent, Simulation, Uhr:** DecisionContext enthält nur PlayerView, sichtbasierten SimulatorHandle, Suchseed und
freigegebene Profile/Budgets. SimulationState ist niemals ein Alias auf die echte MatchState-Instanz; auch bei offener
Information wird nicht die echte RNG-Folge übernommen. SimulationRequest/SimulationRoot binden Version und ViewHash;
explizite HiddenModel-Varianten brauchen O-2/O-3-Freigabe. Hypothetische PlayerEvents sind keine Host-Updates und
dürfen nicht in die echte Session eingespielt werden. Der Agent liefert Commands, keinen autoritativen Folgezustand.
ThinkSlice/softDuration sind kooperative Budgets, keine Garantie harter Unterbrechbarkeit.
Runtime prüft BestSoFar/Planversion und jeden tatsächlich übernommenen Befehl erneut.
Trained-Zulassung setzt Format-/Schema-/Digestkompatibilität und tatsächlich belegte Hostressourcen voraus;
ein Bool-Feld ist kein bestandener Browser-Performancebeleg. Browser regelbasiert höchstens Medium bleibt bestätigt.
ClockPolicy-Varianten beschreiben die ausdrücklichen Optionen aus DP-10; keine davon wird durch den Katalog ausgewählt.
RuntimeClockSave ist hostintern; Wiederanlauf/Disconnect/Pausen erfordern die gewählte Policy, keine Wiederverwendung
fremder monotonic-clock-Ticks nach Prozesswechsel.

### Operationen mit sämtlichen Ergebnissen

```text
Rules.CreateMatch(StartSnapshot, RngStart) -> StartResult
Rules.Summarize(MatchState) -> MatchSummary (Host/Fake-Metadaten, keine Zustandsdatenlast)
Rules.Apply(MatchState, SeatId, Command) -> ApplyResult
Rules.ApplySystem(MatchState, SystemCommand) -> ApplyResult
Rules.QueryAreas(MatchState, SeatId, AreaRequest) -> AreaResult | Rejection
Rules.LegalActions(MatchState, SeatId) -> LegalActionsResult | Rejection
Rules.ValidateAttack(MatchState, SeatId, Seq<Contribution>, TargetRef) -> AttackLegality
Projector.Project(MatchState, MatchId, SeatId) -> PlayerView
Projector.Filter(before, RuleStep, MatchId, SeatId) -> ProjectedStep
Runtime bindet Cursor am atomaren Commit an ProjectedStep -> ViewUpdate
Session.Join(JoinRequest, authorisierter Kontext) -> JoinResult
Session.Submit(CommandEnvelope, Writerkontext) -> SubmitResult
Session.Query(QueryEnvelope, Sitzkontext) -> QueryResult
Session.Subscribe(Cursor?, Sitzkontext) -> SubscribeResult; Handle liefert StreamItem bis explizitem Ende
Content.Load(ContentRequest, RequestLimits) -> ContentResult
Rules.ValidateStart(StartSnapshot) -> ValidationIssue[]; dieselbe gewählte Zulässigkeit wie CreateMatch
Replay.Verify(MatchRecord) -> ReplayResult
Rules.Serialize(MatchState) -> HostStateImage; Deserialize(HostStateImage, StartSnapshot) -> StartResult (nur Host)
Agent.Begin(DecisionContext) -> ThinkHandle; Step(ThinkSlice) -> ThinkStatus; BestSoFar -> Option<AgentPlan>; Cancel
SimulatorFactory.Create(SimulationRequest) -> SimulationCreateResult
SimulatorHandle.Legal(SimulationState) -> LegalActionsResult; Apply(SimulationState, Command) -> SimulationResult
Host.CheckAdmission(AgentProfile, HostCapabilities) -> ProfileAdmission
Clock.Now -> monotone Hostzeit; TimeExpired ist ausschließlich eine hostgebundene Systemursache
```

Der Katalog enthält auch **ausdrücklich noch nicht regelgeschlossene** Varianten: Engineer/EngineeringJob und Ram/RamResolved
(Quellen-/Entscheidungsentwurf [SPEC-G #33](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/33)),
Hex-/Spotterfeuer, WreckView/Salvage, MissionTrigger und Zeitspiel/HiddenModel. Auch VehicleRepairMode.RestoreHealth
und RepairChange.HealthRestored sind ausdrücklich **gesperrte Modellkandidaten** (DP-06, DP-11 / ENG-D4):
UnitCondition.Vehicle besitzt kein health-Feld; FixedInfantry.health ist kein Fahrzeug-Reparaturziel. Mit dem
derzeit beschriebenen Fahrzeugzustand darf daher weder RestoreHealth ausgeführt noch HealthRestored erzeugt werden.
Bei späterer HP-Wahl sind zuerst die Fahrzeug-Definitions-/Zustands-/Sicht-/Start-/Ereignisformen ausdrücklich zu
ergänzen und unabhängig zu reviewen; Rules-interne Daten allein schließen diese öffentliche Modelllücke nicht.
Der Engineering-Ist aus PR #34 ist geprüft und integriert; Quellbelege sind noch keine Sollfreigabe.
Ein Engine-/Profilmanifest muss deren
konkrete Regelversionen unterstützen und freigegeben haben, bevor Daten/Commands akzeptiert werden.
Das Vorhandensein eines Tags aktiviert keine Fähigkeit. Fehlt die bestätigte Semantik, bleibt die Variante unfreigegeben;
keine leere Erfolgsimplementierung, kein Platzhalterhandler und kein generischer JSON-/object-Ausweg.
Werkzeug-/Material-/Reparaturwerte aus SPEC-G stehen als geprüfte Ist-Kandidaten in DP-11, nicht als gewählte v3-Regeln.

### Auswirkungen und offene technische Reviewwahl

Empfohlen sind geschlossene Tags/Records, vollständige Viewupdates, exakte Request-/Receipt-Persistenz und
profilgebundene Fähigkeitszulassung. Alternativen sind Delta-Wireupdates, volle Aktionskombinationsenumeration oder
ein globaler generischer Ability-Command; letztere beiden erhöhen Suche/Validierung bzw. verschieben Regeln in
untypisierte Payloads. Die konkrete Bibliothek/JSON-Implementierung wird hier nicht gewählt.
Kosten/Risiken: größerer, dafür explizit prüfbarer Wortschatz; vollständige Views und Hostreceipt-Aufbewahrung haben
messbaren Speicher-/Transportaufwand. Es gibt noch keinen Performance-, Browser-, Wire- oder C#-Konformitätsnachweis.
Der neue Feldkatalog braucht gezieltes unabhängiges Review; frühere Zustimmung zu C1-DRAFT-5 ersetzt dieses nicht.
