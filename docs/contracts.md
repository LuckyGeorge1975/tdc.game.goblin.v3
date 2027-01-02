# Verträge (CONTRACT-1 · goblin.contracts.v1)

Die freigegebene Baseline `goblin.contracts.v1` ist in [#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56) am Stand `8ac297cb` belegt. [#62](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/62) liefert die C#-Verträge.

Die folgenden Entwurfs- und Prüfvermerke dokumentieren den damaligen Stand. Für die spätere Freigabe gelten ausschließlich der ausgewählte Umfang und die Vorbehalte aus [#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56).

### Historischer Prüfstand

Stand: 2026-12-11. **C1-DRAFT-11 konsolidiert die bestätigten Fachentscheidungen; kein produktiver Freeze,
keine freigegebene ContractVersion und keine fachliche API-Implementierung.**
Auftrag: [Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17), Basis main
@ `1837df1e034f924a9e7c3c2bf2d37d0fe34720c9`. PR #43, #45, #46, #49, #51, #53, #55, #57 und #59 sind integriert. C1-DRAFT-11 ergänzt
S-01/S-02 aus [Issue #48](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390) und den technischen Startkandidaten C1-START aus Review #47.
C1-HOST/C1-RUNTIME konkretisieren weiterhin Runtime-/Hostoperationen,
Historienepoche/Restore, Annahmereihenfolge und Resume-/Querybindung aus Review #44. Technischer Kandidat,
keine neue Fach-/Durabilitätszusage; DP-10b bleibt maßgeblich.
[decisions.md](decisions.md) benennt Beschluss und Beleg; der [Baseline-Kandidat](contract-baseline.md)
führt DP-01…12, MOV/OBJ/TER-REST, erste Spieltestpreise und KI-Phasenbudgets zusammen.

Die vollständigen ausgewählten 26 Typen sind Zielumfang des Entwurfs. Profil A war eine frühere kleinere
Auswahlvorlage; daraus folgt keine heutige Fünf-Typen-Grenze. Alte HP-/HiddenModel-/Gesamtzeitkonto-Varianten werden
migriert, keine parallele API bleibt bestehen. FR-01…03 sind jetzt ausdrücklich gewählt: Gebäude im Deaktivierungsmodell,
Erholung nach Eigenbeschuss mit Reparaturausnahme und reine Vorschauen auch außerhalb eigener Aktivierung.
[Belege und Grenzen](contract-baseline.md#fachliche-restfragen-aus-dem-schlussabgleich); technische Formen benötigen
die in C1-BASE belegten unabhängigen Teilreviews; das P3-Nachtragsdelta wird gesondert geprüft.
Keine neue Fachfreigabeschleife für diese drei beantworteten Fragen.

## 0. Baseline und Reihenfolge

| Zustand | Bedeutung | Erlaubte Arbeit |
|---|---|---|
| Entwurf (C1-DRAFT-11) | gewählte Fachregeln, belegte Ergänzungen, explizite Restfragen und technische Formen | beauftragte Dokumentation/Review |
| Baseline freigegeben | Nutzerfreigabe nach Spezifikationsabgleich und unabhängigem Review; Commit, ContractVersion und Umfang benannt | Fakes/Vertragstests und jeweils freigegebene Implementierungspakete |
| Konformität nachgewiesen | echte Implementierungen und Fakes erfüllen die vereinbarten Vertragstests | weitere freigegebene Konsumenten-/Integrationspakete |

CONTRACT-1 spezifiziert Tests; TEST-1 implementiert sie später. Kein existierender Fake ist Voraussetzung seiner
eigenen Beauftragung, und seine Existenz allein beweist keine Regelkonformität. Gemeinsame Schnittstellen integriert
Codex, SPEC-Änderungen bleiben bei Claude. Änderungen betreffen eine benannte Baseline mit Version, Auswirkungen
und Migration sämtlicher betroffener Konsumenten. Dokumentationsauftrag und Fachzustimmung autorisieren weder
Code noch Merge oder eine unbenannte Gesamtfreigabe. Frühere Quellenreviews sind keine Prüfung dieses neuen Katalogs.

[C1-VERSION](contract-baseline.md#versions--und-unterstützungsmatrix-c1-version) legt konkrete reservierte
Versionskennungen, Feldbindungen und vorhandene Ablehnungspfade als technischen Kandidaten vor.
[C1-BASE](contract-baseline.md#abnahmevorlage-und-verbleibende-gates-c1-base) enthält das Abnahmeblatt,
vor dem Freeze nötige Gates und die getrennten späteren Implementierungsnachweise. Das konkrete Blatt mit
40-stelliger SHA wird in Issue #56 nach Veröffentlichung ausgefüllt; keine Selbstreferenz auf einen noch
entstehenden Git-Commit, keine bereits erteilte Freigabe. TYPES-0 geht später TEST-1/RULES-1 voraus;
Dokumentationsabnahme beauftragt keines dieser Produktpakete automatisch.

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

IDs sind getrennte Werttypen; axiale Ganzzahlkoordinaten und Importumrechnung bleiben technischer Vorschlag O-8.
UnitDefinition beschreibt Typ, UnitState die Rules-interne Instanz, UnitView ihre autoritative Projektion.
UnitCategory, TerrainAccess, Kostenmodus, Budget/GEV und Schadensmodell sind getrennt: U26 ist Skimmer ohne GEV,
U07 Fahrzeug ohne Treads, U14 stationär und trotzdem transportierbar. Gebäude sind weder Fahrzeuge für Reparatur
noch Truppen für Missionsüberleben. Ihre D-Regel ist durch FR-01 ohne HP gewählt: erstes D deaktiviert, weiteres D/X zerstört. Disabled-Gebäude blockiert
weiter Sicht, beobachtet nicht. Reparatur-/Truppen-/Wrackrolle bleibt von Fahrzeugen getrennt; beim Verlust Ruine.

MatchState ist eine opake, hostinterne, nach außen unveränderliche Abstraktion. Rules besitzt sämtlichen
regelwirksamen Zustand einschließlich echter RNG-Folge; Zusammenfassung nennt Version/TurnState, keine offene Payload.
HostStateImage/RuntimeSave sind niemals Session-/Agenteneingaben. Ein Fake darf eigene interne Daten verwenden.

PlayerView enthält genau ein Missionsziel, öffentliche Wellen-/Limitangaben, Zellen mit Grundgelände und Straße,
Einheiten und getrennte Wracks/Ruinen. Stats/Aktionsrechte, Cargo-/Engineering-/Bewegungsverbrauch und
Bereitschaft sind projiziert; Client/AI rechnen keine zweite autoritative Regelinstanz.
Im gewählten offenen Profil sind alle freigegebenen anwendbaren Fakten Known. Fact.Unknown/NotApplicable sind
keine Nullwerte oder Freigabe eines verdeckten Profils. Gedächtnis, Tarnung, HiddenModel und Marker sind zurückgestellt.
Auch offene Sicht veröffentlicht keinen echten RNG, StateHash oder Hostsave. ViewState bleibt reine Präsentation.

## 3. Regelkern und Projektion

```text
Rules.CreateMatch(StartSnapshot, RngStart) -> StartResult
Rules.Apply(MatchState, SeatId, Command) -> ApplyResult
Rules.ApplySystem(MatchState, SystemCommand) -> ApplyResult
Rules.QueryAreas / LegalActions / ValidateAttack / ValidateMove / ValidateRam -> reine Ergebnisse
Projector.Project(MatchState, MatchId, SeatId) -> PlayerView
Projector.Filter(before, RuleStep, MatchId, SeatId) -> ProjectedStep
RuleStep = unveränderlicher Folgezustand + geordnete fachliche Ereignisse
```

Derselbe Eingang erzeugt denselben Folgezustand. Ablehnung ändert weder Zustand noch Ressourcen/RNG.
Alle Beiträge eines Angriffs bzw. der gesamte gewählte Weg werden vor Wirkung geprüft.
Vollständiger Schritt mit direkten Ergebnissen, Ladungs-/Umwelt-/Reste-Folgen, Erholung/Eintritt und
Once-Missionskette, danach normales Ziel und erst danach noch aktives Rundenlimit.
Ein akzeptierter Schritt erhöht StateVersion genau um1; nach terminalem Ergebnis kein weiterer Schritt.
C1-START legt den technischen Kandidaten für Start und Aktivierungsgrenzen fest: vollständiger erster Beginn
bei Version0, danach normale Apply-Schritte mit genau einem Versionsfortschritt. S-01/S-02 sind fachlich
bestätigt; Ereignis-/Checkpointform bleibt unabhängig zu reviewen. Keine vorzeitige Siegauswertung mitten in einer Explosion.

Move transportiert den gewählten Weg; Ram denselben Weg bis einschließlich deklariertem Impact.
Kein stilles Umleiten, Abschneiden eines ungültigen Wegs oder automatisches Rammen/Laden.
Pure Vorprüfung wird in Queries und Apply geteilt. Vorschau enthält Kosten/Stopps/Risiken, keine künftigen Würfe.
Client nutzt ausschließlich Session.Query; MatchState bleibt intern. Vorschau reserviert keine spätere Annahme.

## 3a. Angriff, Ursachen und Ereignisse

Attack besteht aus positiven Beiträgen und genau einem Ziel: Einheit, Komponente, Treads oder Flächen-Zielhex.
Ein Beitrag genügt für Einzelfeuer. Zulässige direkte/indirekte CRT-Beiträge können A gemeinsam einsetzen;
Treads werden getrennt je Waffe angegriffen, U13 hat genau einen Beitrag. Die technischen Detailformen stehen in §12
und im Kandidaten §4; keine ungewählten Sammelwürfe auf Treads.

AttackResolved enthält Beiträge, Ziel, Wurfgruppen und Auswertung je Empfänger. CRT mit eigenem D/Quotenband und
Tread-Verfahren ohne D sind getrennt. Automatik hat Grund und keinen Dummywürfel.
Träger+Mitfahrer teilen genau einen W6, soweit irgendein Empfänger ihn benötigt; automatische Empfänger bleiben
automatisch. Alle direkten Ergebnisse aus dem maßgeblichen Vorzustand, dann ursachenbezogene Folgeverluste/
Notausstieg. Flächenopfer und Systemkomponenten vorher bestimmen. Keine erneute Explosion auf Notaussteiger.

EffectId referenziert tatsächliche geordnete Änderungsfakten desselben Schritts. Outcome, Konsequenz und
UnitDestroyed wenden denselben Verlust nicht mehrfach an. UnitDisabled/InfantryReduced/Slot-/Treadverlust sind
konkret; BridgeCollapse ist eine Umweltursache für kompletten Systemverlust ohne fingierte zerstörte Waffen.
Wrack/Ruine mit eigener ID, Herkunft und Entfernung/Versinken sind separate persistente Objekte.
TerrainHazardChecked unterscheidet Eintritt/Erholung, Würfel und Ergebnis; automatische Erholung ohne Wurf.

PlayerEvents sind freigegebene Darstellung. ViewUpdate ersetzt die vollständige Sicht am Commit; der Client
spielt Änderungsfakten nicht als zweite Regelberechnung ein. Replay protokolliert tatsächliche Commands/
Systemursachen und vollständige Startdaten, nicht nur Animationsereignisse.

## 4. KI und sichtbasierte Simulation

```text
Agent.Begin(DecisionContext) -> AgentBeginResult
ThinkHandle.Step(ThinkSlice) -> ThinkStatus
ThinkHandle.BestSoFar -> Option<AgentPlan>; Cancel()
SimulatorFactory.Create(SimulationRequest) -> SimulationCreateResult
SimulatorHandle.Legal -> SimulationLegalResult; Apply -> SimulationResult
```

Host verdrahtet Rules-Simulator und Agent über Contracts; Ai kennt keine konkrete Rules-Assembly.
Eigene Simulationszustände und Suchzufallsquelle, keine echte MatchState-/RNG-Instanz; auch bei offener Information.
Der Simulationszustand bestimmt den handelnden Sitz; die Quellsicht bleibt an ihren ursprünglichen Sitz gebunden.
Nach einem hypothetischen Aktivierungsende kann der neue aktive Sitz im selben Suchzweig handeln, ohne echte
Aktionsrechte zu erhalten. Handlungssitz, Horizont und Planübernahme sind in C1-HOST konkretisiert.
Keine Wirkung auf echte Ressourcen, Cursor oder Spieluhr durch hypothetische Schritte.
Jeder übernommene Planbefehl wird erneut auf aktuelle Sicht/Version/Zulässigkeit geprüft.

Gewählte weiche Phasenbudgets: Gering 250 ms, Mittel 2000 ms, Stark 10000 ms, Trainiert 2000 ms.
Ein gemeinsamer Resttopf je Aktivierung/Phase über sämtliche Planungen/Befehle/Neuplanungen.
Mit Uhr gilt höchstens deren verbleibende Zeit; auch NoClock hat KI-Budget. Keine künstliche Wartezeit,
kein Reset bei Neuplanung oder Save/Resume; Pause stoppt Suche. RuntimeSave bewahrt den Resttopf.
ThinkBudget begrenzt weiche Dauer/Planlänge, ThinkSlice.workUnits einen einzelnen kooperativen Aufruf.
Kein separater persistenter Phasen-Arbeitszähler; Runtime misst aktive Suchdauer. Das sind technische Grenzen,
keine weiteren persönlich gewählten Zahlen.

Runtime treibt kooperative Schritte und lässt die UI dazwischen laufen. Auch Apply/Inferenz muss zum Zeitmodell passen;
kein hartes Echtzeitversprechen. Gültigen BestSoFar übernehmen, sonst aktuelle legale Phase mit Diagnose beenden.
Stale-Plan verwerfen, unerwartet illegales EndPhase als Technikfehler behandeln; Uhrtimeout beendet ganze Aktivierung.
Agentenfehler sind keine erfundene Bewegung/Niederlage. Modellzulassung/Laden vor Partiebeginn, kein stiller Ersatz.

Profile setzen Planner/Mover/Shooter aus Daten zusammen. Browser regelbasiert höchstens Medium;
Trained nur nach Kompatibilitäts-/Ressourcennachweis, kein Browsertraining. Bibliothek/Modellformat/Algorithmen
nicht mitgewählt. Schnellere Rechner dürfen mehr suchen, keine plattformidentische KI-Stärke zugesagt.
Replay nutzt die tatsächlichen Commands. Ressourcen-/Abbruch-/WASM-Nachweise fehlen weiterhin.

## 5. Session, Wiederaufnahme und Idempotenz

```text
IGameSession.JoinAsync(request, ct) -> Joined | RequestRefused | MatchUnavailable
Joined = ContractVersion + Snapshot mit RuntimeStamp und erlaubter Sicht-/Writerinformation (NextClientSeq, letzter Receipt)
IGameSession.SubmitAsync(CommandEnvelope, ct) -> Accepted | Rejected | Stale | Conflict | OutOfOrder | RequestRefused | MatchUnavailable
IGameSession.SubscribeAsync(afterCursor?, ct) -> Subscribed(Subscription) | RequestRefused | MatchUnavailable
Subscription = optionaler InitialSnapshot + Replay bis C + Synchronized(C, RuntimeStatus, Clock?) + Livefolge
Snapshot = Cursor + PlayerView(StateVersion) + ViewHash + RuntimeStatus(Stamp) + optionale Host-Uhr + WriterResumeInfo
CommandEnvelope = MatchId + RuntimeEpochId + SeatId + ClientSeq + ExpectedStateVersion + Command
IGameSession.QueryAsync(QueryEnvelope, ct) -> QueryResult | StaleQuery | StaleRuntime | Rejected | RequestRefused | MatchUnavailable
QueryEnvelope = MatchId + SeatId + StateVersion + RuntimeStamp + Query   (Query = Areas | LegalActions | ValidateAttack | ValidateMove | ValidateRam)
QueryResult = StateVersion + RuntimeStamp + ViewHash + sitzgefilterte Variante (AreaResult | LegalActionsResult | AttackLegality | MovementLegality)
```

**Konkretisierter Kandidat:** Wiederaufnahme-Cursor und fachliche Zustandsversion haben verschiedene
Aufgaben. Der entworfene Cursor ordnet alle dauerhaften Sessionupdates (auch Sitzstatus), während StateVersion nur
Regelschritte versioniert. Cursor = sitzgebundene StreamEpoch plus Position. Erfolgreiches Create und jedes Restore
vergeben neben der neuen RuntimeEpochId auch für jeden Sitz eine frische EpochId; keine Wiederverwendung aus dem
Save oder einem früheren Lauf, auch bei mehrfachem Restore desselben Saves. Die Typen bleiben getrennt: eine
Runtimeepoche bindet die Hosthistorie, eine Stream-Epoche einen Sitzstrom. Alte Subscribe-Cursor führen zu
Snapshot plus Synchronized der neuen Stream-Epoche, nicht zu HistoryChanged (nur Submit). Gewöhnlicher Resume
und Pause/Freigabe innerhalb derselben laufenden Instanz wechseln keine Stream-Epoche.
Zähler auf Wire als verlustfreie uint64-Dezimalstrings. Flüchtige Uhranzeigen dürfen die
Befehlsversion nicht bei jeder Anzeigeänderung veralten lassen und ersetzen keinen dauerhaften Spielzustand.
Sequenz-/Receipt-/Abbruchdetails: [Baseline-Kandidat, Abschnitt 5](contract-baseline.md#session-wiederaufnahme-und-idempotenz).
[Geschlossene Ergebnisse und Fehlerkatalog](contract-baseline.md#geschlossene-ergebnisse-und-fehlerkatalog-zur-prüfung)
konkretisieren die technische Ausarbeitung. OutOfOrder, RequestRefused und MatchUnavailable waren semantisch bereits
benannt und werden in der Signaturskizze nicht mehr unterschlagen. Accepted/Rejected/Stale sind gespeicherte Receipts;
die übrigen Submit-Antworten verbrauchen keine neue autorisierte ClientSeq. Technische Ausnahmen/Transportabbruch sind
keine fachlichen Rejected-Ergebnisse.

- Atomarer Start ohne Cursor: Snapshot mit Cursor C; mit gültigem Cursor Wiederholung danach bis zum Schnitt C.
  Danach immer Synchronized-Barriere mit Runtime-/Uhrstatus, dann Livefolge nach C; außerhalb des Fensters Snapshot-Resync. Snapshot, Anmeldung und
  Pufferung sind ein atomarer Hostvorgang. Puffergrenzen und Überlauf -> expliziter Resync, kein stiller Verlust.
- Regelupdates tragen Ausgangs-/Ziel-StateVersion und Cursor. Ist ein Regelschritt vollständig unsichtbar, erhält der
  Sitz den erforderlichen Versionsfortschritt ohne verborgene Ereignisinhalte. Verdeckte Profile sind zurückgestellt; vor deren Freigabe ist bereits dieser Informationsfortschritt zu prüfen (O-2/O-3).
- Uhranzeige ist eine Hostschätzung mit Bezugsstand. Eine frische Anzeige braucht keine zusätzliche Regelversion.
  Reine Uhrsamples sind im Kandidaten flüchtig, ohne Cursor-/Replayeintrag, mit aktuellem RuntimeStamp. Spielwirksame Timeout-Systembefehle sind
  davon getrennte Regelschritte und folgen DP-10.
- **Abfragepfad (Weg 1, Entscheidung zu Copilot-Review PR #6):** UI-Reichweiten- und Zielabfragen laufen ausschließlich über
  `IGameSession.QueryAsync`. Der Host ruft intern `IRulesEngine.QueryAreas`/`LegalActions` auf dem `MatchState` auf und
  filtert das Ergebnis über den `IViewProjector` für den Sitz; `MatchState` bleibt host-intern, der Client baut keine Regeln nach.
  Eine Abfrage ist lesend: sie ändert weder Zustand, RNG, Cursor noch StateVersion und ist nicht idempotenzpflichtig.
  Geometrische Vorschau, aktionsgefilterte Zielangebote und konkrete Befehlsprüfung sind verschiedene Ergebnisformen.
  Für zusammengesetzte Angriffe ist eine typisierte `ValidateAttack(Contributions, Target)`-Abfrage vorgesehen; sie muss
  keine exponentielle Liste sämtlicher Waffenkombinationen vorab erzeugen. Rules nutzt hierfür dieselbe reine Vorprüfung
  wie Apply; Query darf nicht probeweise einen zufallswirksamen Angriff ausführen. AttackLegality nennt Zulässigkeit/
  öffentliche Gründe, keine zukünftigen Würfe. Die konkrete geschlossene Ergebnisform ist Teil der Baseline.
  - Sie ist an `StateVersion` und `RuntimeStamp` gebunden. Bei Stampabweichung `StaleRuntime`; weicht die Version
    vom Hoststand ab, antwortet der Host `StaleQuery` mit aktuellem
    Stand. Erst bei beiden passenden Bindungen folgt bei Aktionsqueries `MatchPaused` vor fachlichen Codes
    wie MatchEnded/InactiveSeat/WrongPhase. Areas bleibt rein geometrisch. Diese lesende Priorität unterscheidet
    sich bewusst von Submit (Pause vor Stale mit möglichem Seq-Verbrauch); keine Query verbraucht eine Seq.
    Der technische Kandidat C1-CODE im Baseline-Dokument legt Primärcode/Rangfolge und Referenzabhängigkeiten
    innerhalb der Rules-Vorprüfung zur unabhängigen Prüfung vor. Er ersetzt keine dieser äußeren Stufen;
    Mehrfehler-Fixtures CT-101…112 binden nur diesen neuen Kandidaten, keinen bereits freigegebenen Freeze.
    Die Antwort wird nie für eine andere Version ausgegeben. Das Ergebnis trägt `StateVersion` und Sichthash.
  - Sitzbindung wie bei Befehlen (kein Vertrauen in die mitgeschickte SeatId allein). Ergebnisse enthalten nur Informationen,
    die der Sitz sehen darf; Ablehnungsdetails werden wie `Rejection` auf Informationslecks geprüft.
  - Reine `Areas`-Vorschau eigener sichtbarer lebender Einheiten ist gemäß FR-03 auch im Gegnerzug, bei Pause und nach
    Partieende zulässig. `LegalActions`/`ValidateAttack`/`ValidateMove`/`ValidateRam` betreffen dagegen aktuelle
    Aktionszulässigkeit: eigene laufende Aktivierung, gültige Phase/Rechte; bei Hostpause `RequestRefused.MatchPaused`,
    nach Partieende `MatchEnded`. Keine Aktionsberechtigung, Vormerkung oder zusätzliche KI-Planungszeit durch Areas.
  - `LegalAction` und die Bereichsformen sind Vertragstypen (CONTRACT-1) und enthalten keine verborgenen Daten; sie tragen die typisierte reine Kosten-/Stop-/Angriffsvorschau aus §12.
  - Lokaler Standalone-Host beantwortet direkt im Prozess; Server-Betrieb überträgt dieselbe Form über Transport. Hover-
    Abfragen dürfen vom Client gedrosselt/gecacht werden (nur im Rahmen von Epoche/Sichthash/StateVersion); Round-Trip-Kosten im Servermodus
    sind ein bekannter Nachteil gegenüber Vorberechnung in `PlayerView` (verworfene Alternative) und werden vor Client/Server-
    Baseline gemessen.
- Idempotenzschlüssel: MatchId, RuntimeEpochId, SeatId, ClientSeq. Derselbe Schlüssel und derselbe kanonische Request (einschließlich
  ExpectedStateVersion und Befehlsinhalt) liefert das ursprüngliche Ergebnis; vor erneuter Versionsprüfung nachschlagen.
  Anderer Request beim selben Schlüssel -> Conflict. Retry verändert den ursprünglichen Request nicht.
- ClientSeq wird bei Wiederverbindung nicht einfach auf null gesetzt. Fortsetzung, Aufbewahrung der Ergebnisse und
  Verhalten nach Ablauf sind im Kandidaten konkretisiert: Receipts für die gespeicherte Partie behalten/auslagern;
  keine erneute Wirkung alter Seq. Nicht mehr vorhandenes Match -> MatchUnavailable. Lokale Prozesspersistenz wird
  dadurch nicht bereits implementiert oder als bestanden behauptet.
- Clientzustandsverlust: Writer-Join liefert explizit NextClientSeq und letzten Receipt am seriellen Annahmeschnitt und
  sperrt vorherige Writerbindungen gegen neue Commits. Auch wartende Requests prüfen diese Bindung erneut. Ein
  ReadOnly-Join verdrängt keinen Writer. Gespeicherte unklare Requests unverändert wiederholen; verlorene Absichten
  nicht automatisch unter neuer Seq senden. Gewöhnlicher Resync liefert aktuellen Kontrollstand ohne neue Writerbindung innerhalb derselben Runtimeepoche.
  Details/CT-13 im Baseline-Kandidaten; StateVersion/Cursor sind kein Ersatz für diesen Sequenzstand.
- Session bindet Requests an den berechtigten Sitz, vertraut nicht allein einer vom Client mitgeschickten SeatId.
  Authentifizierung/Netzwerkimplementierung folgen später; die Grenze gilt auch für das lokale API.
- Session-Wire-Daten sind verlustfrei serialisierbar mit eindeutigen Diskriminatoren. Ein Snapshot enthält einen
  **Sichthash**, keinen autoritativen StateHash. Clients führen nur ihre Sicht, keine zweite Regelinstanz.

Erste Verbindung verlangt exakt passende ContractVersion; spätere Kompatibilität nur mit ausdrücklicher Matrix.
Unbekannte Wirevarianten/-Felder werden vor Ausführung abgelehnt. Abbruch nach Commit ist keine Rücknahme;
bei verlorener/unklarer Antwort klärt ein unveränderter Retry denselben Receipt. Das ist spezifizierte Kandidatensemantik,
keine Zusage eines bereits fertigen Hosts/Servers. Abstrakte Prüffälle CT-01 bis CT-123 im Baseline-Kandidaten bilden die Umsetzungsvorlage.

C1-HOST und C1-RUNTIME konkretisieren die vorgeschlagene Semantik dieser C1-DRAFT-11-Skizzen;
keine zweite alternative Submit-/Restore-/Steuerfolge. Die beschriebenen Live-Commits sind keine WAL-Zusage.

## 6. Uhr und Hostreihenfolge

Runtime misst mit injizierbarer monotoner Hostuhr, Rules verarbeitet nur deterministische Systemursachen.
Gewählt: NoClock als Standalone-Standard oder PerActivation über alle drei Phasen, voreingestellt120 s, vor Partie
änderbar, beide Sitze gleich. Kein MatchBudget, kein Phasenreset/Übertrag.
PerActivation hat die feste Timeoutfolge EndActivation, kein wählbares timeoutAction-Feld oder Ein-Wert-Enum.
Normale Abschluss-/Ziel-/Limitpfade gelten; keine erzwungene Aktion/Forfeit. Andere Timeoutfolgen brauchen eine
neue ausdrückliche Fach-/Baselineentscheidung, keinen vorsorglichen Erweiterungspunkt.
Disconnect läuft weiter. Am seriellen Annahmepunkt now≥deadline zuerst Timeout; davor angenommene Befehle
vollständig, keine Clientzeitstempel. TurnToken bindet die eigene Aktivierung und verhindert verspätete Timeouts.

Standalone-Pause am Schrittende stoppt Uhr und KI, Multiplayer kein Spielerpauserecht. Pause ist
lokale Runtime-Steuerung gemäß C1-HOST, kein zusätzlicher Client-Command und kein Regelversionsschritt. Nur autorisierter lokaler Host
darf sie auslösen; die lokale Steuerform steht in C1-HOST, noch nicht implementiert.
Save allein pausiert nicht. Hostrestore pausiert am letzten konsistenten Save, Ausfallzeit wird nicht bezahlt;
neue monotone Bezugszeit erst bei Hostfreigabe. NoClock-Pause ist über RuntimeStatus sichtbar; NoClock erzeugt kein ClockSample.
Save/Resume erhält Aktivierungs- und KI-Phasenrest statt neue volle Budgets. Keine Clientdatei ersetzt Serverzustand.

## 7. Content und Editor

Pakete: rules, levels, ai, presentation, l10n. Loader prüft Schema, Versionen, Referenzen, Limits und regelwirksame
Konsistenz. Unbekannte IDs sind Fehler, keine stillen Defaults. Quellen können eingebettet, Datei oder später HTTP sein.
Der Browser-Editor bearbeitet Missionen und nutzt dieselbe Validierung wie das Spiel. Auch im Editor erzeugte
oder importierte Daten mit EntryCost.Cost.value=0 werden über Content.Load/ContentResult.Invalid und vor
Partiestart über Rules.ValidateStart/CreateMatch mit InvalidValue am selben Feldpfad abgelehnt (CT-69).
Ein syntaktischer U32-Wert0 wird weder aufgerundet noch als Impassable umgedeutet; kein Editor-Sonderdefault.
Importierte Level sind
nicht vertrauenswürdig; externe Scripts und beliebige Pfadzugriffe sind kein Teil des Content-Vertrags.
Normierte Daten und sämtliche regelwirksamen Definitionen bilden den Startsnapshot.

## 8. Replay und Determinismus

```text
MatchRecord = FormatVersion + EngineVersion + RulesVersion + RngStart + StartSnapshot
              + initialEvents bei Version0 + geordnete RecordEntries ab Version1 + Checkpoints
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
kein Effekt unter 1:2 und X bei positivem Angriff gegen effektives D0 verbrauchen keine Zufallsziehung. A=0-Beiträge sind nach DP-04 unzulässig; bei gewöhnlichem Würfeln kann Rejection Sampling mehrere Rohziehungen je logischem W6-Wurf benötigen.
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
ContractVersion und Replay-/Content-Schemaversionen haben getrennte Zuständigkeit. C1-VERSION im
Baseline-Kandidaten bindet alle 19 VersionId-Feldpositionen, exakte Verfahrens-/Formatkennungen und die
Annahme-/Ablehnungsmatrix an den konkreten Eingabepfad. Bekannte Datenform, tatsächlich ausführbare Engine
und Konformitätsnachweis sind verschiedene Aussagen. Kein stiller Alias-/Minor-/Patch-/Backendwechsel.
Für lokale Versions-/Schemafehler gelten vorhandene ValidationCode/Resultformen; nur am Sessionprotokoll
RequestRefused.UnsupportedContractVersion. Modellzulassung bleibt CapabilityFailure, kein neuer Schemafehler.
Fachliche Ablehnung ist kein technischer Crash, ein technischer Fehler keine stillschweigende
Zugentscheidung. Öffentliche Fehler dürfen keine verborgenen Gegnerdaten enthalten.

[C1-CODE](contract-baseline.md#fachliche-fehlerpriorität-c1-code) konkretisiert auf Auftrag #54 die bislang
unbestimmte Mehrfachgrund-Policy als technischen Kandidaten: kleinster anwendbarer Rang über alle Beteiligten,
sichere Referenzabhängigkeiten und festgelegter Bezug bei gleichem Code. Kein Ableiten aus Enum-/Altcode-/
Dictionaryreihenfolge, keine vollständige Fehlerliste oder Probeausführung. MatchEnded hat fachlich Vorrang;
ExpiredTurnToken ist ausschließlich für ApplySystem anwendbar. Areas behält seine eigenen FR-03-Grenzen.
Die Vorprüfung für konkrete Validate*-Abfragen und Apply wählt dieselbe Rejection am gleichen Rules-Eingang.
Session.Validate* transportiert das vorhandene Illegal-Ergebnis in der Success-Legality-Payload;
Areas-/LegalActions-Gesamtfehler verwenden QueryResult.Rejected. Äußere Runtime-Ergebnisse bleiben davor.
Der bereits vorhandene Query.LegalActions.unitId-Filter wird als Option<UnitId> an Rules.LegalActions
weitergegeben; der Host erhält dadurch keine eigene Regelprüfung und der Wirekatalog kein neues Feld.
FIR-D1 macht die bisherige Implementierungsreihenfolge nicht zum Vertrag; C1-CODE ist eine neue prüfbare
öffentliche Auswahlkonkretisierung, noch keine persönlich bestätigte Rangfolge/ContractVersion/Implementierung.

## 10. Offene Baseline-Fragen

| Thema | Status / verbleibende Grenze nach C1-BASE |
|---|---|
| FR-01…03 | gewählt, Soll synchronisiert und im benannten REV-B/REV-C/CODE-Umfang geprüft; echte Implementierungsnachweise bleiben später |
| Spezifikation | benannter SPEC-Soll-Abgleich vollständig, DOC-SYNC integriert; endgültigen Abnahmestand/G-03 belegen, keine historische Ist-Gesamtabnahme |
| C1-OPEN-08 | Teilreviews REV-A/B/C/CODE erhalten. [C1-REV-D auf 180ca85](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/58#issuecomment-7625628071) schließt G-02 für den benannten Dokumentenumfang ab. Zwölf Operationsketten geprüft, keine P1/P2. P3-A…E im Nachtrag konkretisiert; gezieltes Delta-Review vor endgültiger Abnahme, siehe C1-BASE. |
| Versionen | Versionsmatrix auf e8793af unabhängig geprüft und redaktionell nachgeführt. PR #57 ist seit [30227d1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/commit/30227d13488e4b20dee4fa89e6bb2ac92aa26a45) als Dokumentationskandidat integriert. Der persönliche Baselinebeschluss G-04 steht aus. |
| Nachweise | echte CT/FT/Serializer/Rules-private Engine-Schemata und Browser/WASM/Abbruch/Modellressourcen/Wechseltest nach gesonderter Implementierungsfreigabe; kein Zirkel vor Vertragsfreigabe |

Verdeckte Profile, Training, zusätzliche Startzustände und Bibliothekswahl sind zurückgestellt bzw. eigene Aufträge.
Keine pauschale Wiedereröffnung bereits beantworteter DP-Punkte und keine Konsumentenfreigabe durch diesen Entwurf.

## 11. Geplante Vertragstests

FakeRules, ScriptedAgent, InMemorySession und FakeClock modellieren Verträge; keine zweite Regelimplementierung.
Der Kandidat spezifiziert CT-01…123 und FT-01…27. Erwartungswerte folgen dem jeweils freigegebenen Soll;
FR-01…03 sind gewähltes Soll; technische Fälle und Formen sind vor Implementierung zu reviewen. Dies sind **keine bestandenen Tests**. Die vorhandenen fünf
BOOT-0-Architekturtests prüfen ausgewertete Projektreferenzen, keine Spielfähigkeit oder Vertragskonformität.

## 12. Vollständiger Feld- und Variantenkatalog (C1-DRAFT-11)

Einziger Feldkatalog dieses Entwurfs für IF-01…08/11; Skizzen ordnen sich ihm unter.
Keine generischen object-/JSON-Payloads, kein paralleles Fire und kein Fahrzeug-HP-/MatchBudget-/HiddenModel-Ausweichpfad.
Formen sind technische Vorschläge, Fachregeln und Belege stehen im Kandidaten §9. Varianten aktivieren sich nicht
durch ihre bloße Existenz; Rules/Content prüfen das gebundene Profil. FR-01/02 sind in das gemeinsame
Disabling-Modell übertragen; produktive Nutzung erst gegen eine ausdrücklich benannte freigegebene Baseline.

### Notation, Geltung und geschlossene Formen

Die JSON-Blöcke beschreiben **Typen**, keine fertige Serializerimplementierung oder Produktfixtures.
Records nennen sämtliche Felder. Unionobjekte werden flach als `{"kind":"Case", ...CaseFelder}` kodiert;
die hier benannten Case-Schreibweisen sind exakt. Unbekannte Felder, Tags und Enumwerte werden abgelehnt,
nicht in Erweiterungsdaten gesammelt. Keine zweite Fire-Variante neben Attack. Generische Konstruktionen:

- `Seq<T>`: Liste mit expliziter feldspezifischer Ordered-/Sorted-Semantik aus C1-ORDER unten;
  keine implizite Mengendeutung. `Option<T>`: None oder Some(value:T), niemals implizites JSON-null.
- `Fact<T>`: Known(value:T), Unknown oder NotApplicable. Unknown ist kein 0-/Leerwert.
  Das ist eine Darstellungsform, keine Freigabe neuer VIS-Regeln. Im offenen Anfangsprofil sind anwendbare
  freigegebene Fakten Known; echte RNG-/Hostdaten sind unabhängig davon nie PlayerView.
- Primitive: Bool, String, I32/U32 und I64/U64. I32/U32 sind JSON-Ganzzahltoken im jeweiligen Bereich;
  Dezimalpunkt/Exponent, Pluszeichen, führende Nullen und -0 werden abgelehnt, nicht normalisiert.
  I64/U64 sind verlustfreie kanonische Dezimalstrings ohne führende Nullen/Pluszeichen/Minusnull.
  IdText folgt dem ID-Muster aus dem Baseline-Kandidaten; Uuid ist nichtleer, Hex64 sind 64 kleine Hexziffern.
  Bytes ist kanonisches Base64 **nur an ausdrücklich hostinternen Grenzen**.
- Die sieben opaken Typen sind lokale Handle-/Zustandsabstraktionen, keine Wire-Payloads. Eine Wireantwort
  Subscribed eröffnet einen gebundenen Stream; der lokale SubscriptionHandle selbst wird nicht serialisiert.
  Bei Remote-Simulation/Agenten ist damit kein neuer Netzvertrag freigegeben.
- Sammlungs-/Framegrenzen sind explizite RequestLimits des Hosts, keine hier erfundenen Spielwerte.
  Übergröße liefert RequestLimitExceeded bzw. HostLimitExceeded; nie stille Kürzung/letztes-Element-gewinnt.
  Gültige Regeln und Startdaten dürfen solche Fehler nicht als Niederlage oder fachliches NE interpretieren.

### IDs, Werte, Records und geschlossene Varianten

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
    "RoleId": "IdText",
    "RuinId": "IdText",
    "RuntimeEpochId": "Uuid"
  }
}
```

<!-- C1-SCHEMA:enums -->
```json
{
  "enums": {
    "Phase": ["Movement","Fire","Gev"],
    "MovementKind": ["Tracked","Skimmer","Infantry","AmphibiousInfantry","Fixed","System"],
    "UnitActivity": ["Active","Disabled","Destroyed"],
    "ModuleLife": ["Intact","Destroyed","Spent"],
    "CrtResult": ["NE","D","X"],
    "OddsBand": ["OneToTwo","OneToOne","TwoToOne","ThreeToOne","FourToOne"],
    "AutomaticReason": ["HighOdds","BelowMinimumOdds","ZeroDefense"],
    "RuleBasedClass": ["Low","Medium","High"],
    "KnownHostFeature": ["CooperativeSteps","ModelInference","Threads","Networking","FileSource"],
    "Boundary": ["BeforeActivation","AfterActivation"],
    "ConditionMode": ["All","Any"],
    "DisconnectPolicy": ["KeepClockRunning"],
    "AgentStopReason": ["Cancelled","BudgetExhausted","NoResult","InvalidPlan","Unavailable","Failed"],
    "RequestRefusalCode": ["InvalidFrame","UnsupportedContractVersion","UnsupportedVariant","Unauthorized","WriterReplaced","RequestLimitExceeded","MatchPaused","HistoryChanged"],
    "RuleFailureCode": ["MatchEnded","InactiveSeat","WrongPhase","ActorUnavailable","AbilityUnavailable","TargetUnavailable","OutOfRange","LineOfSightBlocked","DestinationUnavailable","PathUnavailable","BudgetExceeded","InvalidContributionSet","ProfileActionUnsupported","CargoCapacityExceeded","CargoTypeUnsupported","CargoTimingBlocked","CargoNotReady","ExpiredTurnToken"],
    "ValidationCode": ["UnsupportedRulesVersion","UnsupportedProfile","UnknownDefinition","DuplicateId","InvalidValue","InvalidMap","InvalidRoster","InvalidObjective","DigestMismatch","HostLimitExceeded","UnsupportedSchemaVersion","UnsupportedEngineVersion"],
    "StreamEndReason": ["Disposed","Cancelled","MatchUnavailable","ResyncRequired","TransportLost"],
    "CommandKind": ["Move","Attack","EndPhase","Embark","Disembark","Engineer","Ram"],
    "RecipientRole": ["DeclaredTarget","Carrier","Passenger","Component"],
    "ActionCoverage": ["Complete","AtomicAndValidateCombinations"],
    "TriggerRepeat": ["Once"],
    "WaveStatus": ["Pending","Entered","Discarded"],
    "SeatConnection": ["Connected","Disconnected","Resuming"],
    "WriterStatus": ["ReadOnly","ActiveWriter","Replaced"],
    "CapabilityFailureCode": ["RuleClassTooHigh","MissingFeature","ModelFormatUnsupported","InputSchemaMismatch","ResourcesUnverified","ModelUnavailable"],
    "MovementStage": ["Movement","Gev"],
    "UnitCategory": ["Vehicle","Infantry","System","Building"],
    "TerrainAccess": ["Land","Amphibious","Skimmer"],
    "GroundKind": ["Open","Forest","Rubble","Marsh","Crater","Mountain","Ridge","Urban","Water","River","Bridge","FieldPosition"],
    "RemnantRemovalReason": ["Engineering","BridgeCollapse"],
    "HazardResult": ["StayedActive","Disabled","StillDisabled","Recovered"],
    "TerrainActionSkipReason": ["GroundChanged"],
    "MissionTerrainTransition": ["ForestToOpen","RubbleToOpen","CraterToOpen","OpenToRubble","BridgeToRiver"],
    "AgentRuntimeReason": ["Planning","PlanReady","BudgetExhausted","NoResult","StalePlan","InvalidPlan","AgentFailed","Paused"],
    "WaveTerminalStatus": ["Entered","Discarded"],
    "HostControlRefusalCode": ["Unauthorized","PauseNotAllowed","MatchUnavailable","MatchFinished","HostLimitExceeded","MatchIdUnavailable"]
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
    "SimulatorHandle",
    "HostHandle",
    "HostControlHandle"
  ]
}
```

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
    "UnitDefinition": {"id":"UnitTypeId","movementKind":"MovementKind","movement":"MovementBudget","gevEligible":"Bool","damage":"DamageDefinition","weapons":"Seq<AbilityDefinition>","repairClass":"RepairClassId","cargoPolicy":"Option<CargoDefinition>","defense":"DefenseModel","engineering":"Option<EngineeringDefinition>","category":"UnitCategory","terrainAccess":"TerrainAccess","setupCost":"SetupCost"},
    "AbilityDefinition": {"id":"AbilityId","weaponTypeId":"WeaponTypeId"},
    "DefenseEntry": {"unitTypeId":"UnitTypeId","adjustment":"DefenseAdjustment"},
    "MovementCostEntry": {"kind":"MovementKind","cost":"EntryCost"},
    "TerrainDefinition": {"id":"TerrainId","entryCosts":"Seq<MovementCostEntry>","defense":"Seq<DefenseEntry>","blocksLos":"Bool","entryEffect":"Option<RuleRef>","ground":"GroundKind"},
    "CargoDefinition": {"id":"CargoPolicyId","allowedTypes":"Seq<UnitTypeId>","capacity":"U32","costRule":"RuleRef","mixRule":"RuleRef","transferRule":"RuleRef","fireRule":"RuleRef","lossRule":"RuleRef"},
    "TransportTiming": {"lastEmbark":"PastActivation","lastDisembark":"PastActivation","passengerFireReadiness":"Readiness"},
    "WeaponUse": {"abilityId":"AbilityId","activation":"ActivationRef","usesConsumed":"U32","ammunition":"AmmunitionState","lastTarget":"Option<TargetRef>"},
    "InitialUnit": {"id":"UnitId","typeId":"UnitTypeId","owner":"SeatId","placement":"InitialPlacement","squads":"Option<U32>"},
    "TerrainCell": {"hex":"Hex","terrainId":"TerrainId","road":"Bool"},
    "SeatDefinition": {"id":"SeatId","role":"RoleId"},
    "MissionTurnLimit": {"maximumRounds":"U64"},
    "ForceBudget": {"seatId":"SeatId","maximum":"U32"},
    "ReinforcementWave": {"id":"WaveId","owner":"SeatId","earliest":"ActivationRef","release":"WaveRelease","units":"Seq<WaveUnit>"},
    "MissionTrigger": {"id":"TriggerId","mode":"ConditionMode","conditions":"Seq<TriggerCondition>","actions":"Seq<TriggerAction>","rule":"RuleRef","repeat":"TriggerRepeat"},
    "MissionDefinition": {"id":"MissionId","seats":"Seq<SeatDefinition>","startingSeat":"SeatId","cells":"Seq<TerrainCell>","initialUnits":"Seq<InitialUnit>","goal":"GoalDefinition","turnLimit":"Option<MissionTurnLimit>","waves":"Seq<ReinforcementWave>","triggers":"Seq<MissionTrigger>","forceBudgets":"Seq<ForceBudget>"},
    "RuleProfile": {"id":"ProfileId","revision":"VersionId","rules":"Seq<RuleRef>","visibility":"RuleRef","phaseOrder":"Seq<Phase>","los":"RuleRef","path":"RuleRef","goalCheck":"RuleRef","clock":"ClockPolicy","commandKinds":"Seq<CommandKind>","triggerOrder":"RuleRef"},
    "StartSnapshot": {"versions":"VersionSet","profile":"RuleProfile","mission":"MissionDefinition","unitDefinitions":"Seq<UnitDefinition>","weapons":"Seq<WeaponDefinition>","systems":"Seq<SystemDefinition>","terrain":"Seq<TerrainDefinition>","digest":"Digest"},
    "Contribution": {"unitId":"UnitId","abilityId":"AbilityId","method":"FireMethod"},
    "CommandEnvelope": {"matchId":"MatchId","runtimeEpoch":"RuntimeEpochId","seatId":"SeatId","clientSeq":"U64","expectedStateVersion":"U64","command":"Command"},
    "DirectEvaluation": {"groupId":"IdText","evaluation":"CombatEvaluation"},
    "Consequence": {"rule":"RuleRef","cause":"LossCause","effectIds":"Seq<EffectId>"},
    "AttackOutcome": {"recipient":"TargetRef","role":"RecipientRole","direct":"Option<DirectEvaluation>","consequences":"Seq<Consequence>","finalEffects":"Seq<EffectId>"},
    "AttackResolution": {"id":"AttackId","contributions":"Seq<Contribution>","target":"TargetRef","groups":"Seq<ResolutionGroup>","outcomes":"Seq<AttackOutcome>"},
    "RuleStep": {"next":"MatchState","events":"Seq<GameEvent>"},
    "Rejection": {"code":"RuleFailureCode","rule":"Option<RuleRef>","details":"FailureDetails"},
    "UnitView": {"id":"UnitId","typeId":"Fact<UnitTypeId>","owner":"Fact<SeatId>","location":"Fact<UnitLocation>","condition":"Fact<UnitCondition>","weaponUse":"Fact<Seq<WeaponUse>>","transportTiming":"Fact<TransportTiming>","material":"Fact<U32>","activity":"Fact<UnitActivity>","movementUse":"Fact<Seq<MovementUse>>","engineeringUse":"Fact<EngineeringUse>","stats":"Fact<UnitStatsView>","carrierUse":"Fact<CarrierUse>"},
    "PlayerView": {"matchId":"MatchId","seatId":"SeatId","stateVersion":"U64","profileId":"ProfileId","turn":"TurnState","cells":"Seq<TerrainCell>","units":"Seq<UnitView>","wrecks":"Seq<WreckView>","waves":"Seq<WaveView>","turnLimit":"Fact<Option<TurnLimitView>>","goal":"GoalView","ruins":"Seq<RuinView>"},
    "PublicAttack": {"attackId":"AttackId","target":"Fact<TargetRef>","outcomes":"Fact<Seq<AttackOutcome>>"},
    "Cursor": {"epoch":"EpochId","position":"U64"},
    "ViewUpdate": {"cursor":"Cursor","fromVersion":"U64","toVersion":"U64","viewAfter":"PlayerView","viewHash":"Digest","events":"Seq<PlayerEvent>"},
    "ClockSample": {"token":"TurnToken","remaining":"DurationMs","running":"Bool","runtime":"RuntimeStamp"},
    "Snapshot": {"cursor":"Cursor","view":"PlayerView","viewHash":"Digest","clock":"Option<ClockSample>","writerResume":"Option<WriterResumeInfo>","sessionStatus":"Seq<SessionStatus>","runtime":"RuntimeStatus"},
    "ReceiptRef": {"matchId":"MatchId","runtimeEpoch":"RuntimeEpochId","seatId":"SeatId","clientSeq":"U64"},
    "WriterResumeInfo": {"bindingId":"WriterBindingId","nextClientSeq":"U64","lastReceipt":"Option<SubmitReceipt>","runtimeEpoch":"RuntimeEpochId"},
    "JoinRequest": {"matchId":"MatchId","seatId":"SeatId","contractVersion":"VersionId","mode":"JoinMode"},
    "QueryEnvelope": {"matchId":"MatchId","seatId":"SeatId","stateVersion":"U64","runtime":"RuntimeStamp","query":"Query"},
    "LegalActionsResult": {"actions":"Seq<Command>","coverage":"ActionCoverage"},
    "ValidationIssue": {"code":"ValidationCode","path":"Seq<PathPart>","inputId":"Option<IdText>","rule":"Option<RuleRef>"},
    "ContentRequest": {"source":"ContentSource","expectedSchema":"VersionId","expectedDigest":"Option<Digest>"},
    "RngStart": {"algorithm":"VersionId","initialization":"VersionId","dieMapping":"VersionId","seed":"U64","streamId":"U64"},
    "RngState": {"algorithm":"VersionId","state":"U64","increment":"U64"},
    "RecordEntry": {"fromVersion":"U64","toVersion":"U64","cause":"RecordedCause","hostTimeDiagnostic":"Option<String>"},
    "Checkpoint": {"stateVersion":"U64","stateHash":"Digest"},
    "MatchRecord": {"matchId":"MatchId","versions":"VersionSet","start":"StartSnapshot","rngStart":"RngStart","entries":"Seq<RecordEntry>","checkpoints":"Seq<Checkpoint>","initialEvents":"Seq<GameEvent>"},
    "HostStateImage": {"engineVersion":"VersionId","rulesVersion":"VersionId","stateVersion":"U64","canonicalState":"Bytes","stateHash":"Digest"},
    "RuntimeClockSave": {"policy":"ClockPolicy","activation":"Option<TurnToken>","remaining":"Option<DurationMs>","paused":"Bool"},
    "SeatReceiptLog": {"seatId":"SeatId","nextClientSeq":"U64","receipts":"Seq<ReceiptLogEntry>"},
    "RuntimeSave": {"matchId":"MatchId","start":"StartSnapshot","state":"HostStateImage","record":"MatchRecord","receiptLogs":"Seq<SeatReceiptLog>","clock":"RuntimeClockSave","rngStart":"RngStart","aiBudgets":"Seq<AiPhaseBudgetSave>","aiAllowances":"Seq<AiPhaseAllowance>","agents":"Seq<SeatAgentBinding>","runtime":"RuntimeStamp"},
    "ThinkBudget": {"softDuration":"DurationMs","maximumPlanLength":"U32"},
    "ThinkSlice": {"workUnits":"U32","softDuration":"DurationMs"},
    "ModelRef": {"id":"ModelId","version":"VersionId","inputSchema":"VersionId","format":"IdText","digest":"Digest"},
    "AgentProfile": {"id":"ProfileId","behavior":"AgentBehavior"},
    "HostCapabilities": {"platformId":"IdText","ruleBasedMaximum":"RuleBasedClass","features":"Seq<KnownHostFeature>","modelFormats":"Seq<IdText>","modelInputSchemas":"Seq<VersionId>","trainedResourcesVerified":"Bool"},
    "CapabilityFailure": {"profileId":"ProfileId","missingFeatures":"Seq<KnownHostFeature>","model":"Option<ModelRef>","code":"CapabilityFailureCode"},
    "AgentPlan": {"sourceVersion":"U64","sourceViewHash":"Digest","commands":"Seq<Command>","sourceRuntime":"RuntimeStamp"},
    "DecisionContext": {"view":"PlayerView","viewHash":"Digest","simulator":"SimulatorHandle","budget":"ThinkBudget","searchSeed":"SearchSeed","profile":"AgentProfile","phaseBudget":"AiPhaseBudgetSave","runtime":"RuntimeStamp"},
    "SimulationRequest": {"view":"PlayerView","viewHash":"Digest","assumptions":"SimulationAssumptions","searchSeed":"SearchSeed"},
    "SimulationRoot": {"id":"SimulationId","state":"SimulationState","sourceVersion":"U64","sourceViewHash":"Digest"},
    "SimulationStep": {"state":"SimulationState","events":"Seq<PlayerEvent>"},
    "SimulatorBinding": {"handle":"SimulatorHandle","root":"SimulationRoot"},
    "ReceiptLogEntry": {"request":"CommandEnvelope","receipt":"SubmitReceipt"},
    "MaterialDefinition": {"initial":"U32","maximum":"U32"},
    "EngineeringDefinition": {"rule":"RuleRef","material":"MaterialDefinition","tools":"ToolRequirement"},
    "WreckView": {"id":"WreckId","hex":"Hex","sourceUnitId":"UnitId","sourceType":"Fact<UnitTypeId>"},
    "BlastBand": {"distance":"U32","attack":"Magnitude"},
    "RequestLimits": {"maximumFrameBytes":"U32","maximumCollectionItems":"U32","maximumTextBytes":"U32","maximumValidationIssues":"U32"},
    "AttackPreviewTarget": {"target":"Fact<TargetRef>","evaluation":"Fact<PreviewEvaluation>"},
    "AttackPreview": {"targets":"Seq<AttackPreviewTarget>"},
    "GoalView": {"definition":"Fact<GoalDefinition>","progress":"Fact<GoalProgress>"},
    "WaveView": {"id":"WaveId","owner":"Fact<SeatId>","status":"Fact<WaveStatus>","earliest":"Fact<ActivationRef>","released":"Fact<Bool>","attempts":"Fact<U32>","nextAttempt":"Fact<Option<ActivationRef>>","units":"Fact<Seq<WaveUnit>>"},
    "TurnLimitView": {"maximumRounds":"U64","completedRounds":"U64","remainingRounds":"U64"},
    "MatchSummary": {"stateVersion":"U64","turn":"TurnState"},
    "ProjectedStep": {"fromVersion":"U64","toVersion":"U64","viewAfter":"PlayerView","viewHash":"Digest","events":"Seq<PlayerEvent>"},
    "SessionStatus": {"seatId":"SeatId","connection":"SeatConnection","writer":"WriterStatus"},
    "SessionStatusUpdate": {"cursor":"Cursor","status":"SessionStatus"},
    "MovementUse": {"stage":"MovementStage","activation":"ActivationRef","actionsConsumed":"U32","costSpent":"U32"},
    "EngineeringUse": {"lastAction":"PastActivation"},
    "AbilityView": {"id":"AbilityId","attack":"Fact<U64>","range":"Fact<U32>","usesRemaining":"Fact<U32>","ammunition":"Fact<AmmunitionState>"},
    "ComponentDefenseView": {"id":"ComponentId","defense":"Fact<U32>"},
    "UnitStatsView": {"defense":"Fact<U32>","movementBudget":"Fact<U32>","gevBudget":"Fact<U32>","abilities":"Seq<AbilityView>","components":"Seq<ComponentDefenseView>"},
    "WaveUnit": {"unit":"InitialUnit","entryCandidates":"Seq<Hex>"},
    "AiPhaseBudgetSave": {"seatId":"SeatId","activation":"ActivationRef","phase":"Phase","profileId":"ProfileId","allowance":"DurationMs","remaining":"DurationMs"},
    "AiPhaseAllowance": {"profileId":"ProfileId","allowance":"DurationMs"},
    "RuntimeStatus": {"stamp":"RuntimeStamp","stateVersion":"U64","paused":"Bool","agents":"Seq<AgentRuntimeStatus>"},
    "AgentRuntimeStatus": {"seatId":"SeatId","reason":"AgentRuntimeReason","phaseBudget":"AiPhaseBudgetSave"},
    "RuinView": {"id":"RuinId","hex":"Hex","sourceUnitId":"UnitId","sourceType":"Fact<UnitTypeId>"},
    "CarrierUse": {"activation":"ActivationRef","droneTransfersConsumed":"U32"},
    "PathPreview": {"path":"Seq<Hex>","entryCost":"U32","end":"Hex","stop":"MovementStop","risks":"Seq<TerrainRiskPreview>"},
    "TerrainRiskPreview": {"hex":"Hex","recovery":"Bool","disablingFaces":"Seq<U32>"},
    "SeatTroopCount": {"seatId":"SeatId","living":"U32"},
    "GoalProgress": {"coreAlive":"Option<Bool>","troops":"Seq<SeatTroopCount>","outcome":"Option<MatchOutcome>"},
    "SeatAgentBinding": {"seatId":"SeatId","profile":"AgentProfile"},
    "MovementPreviewCell": {"hex":"Hex","preview":"PathPreview"},
    "RuntimeStamp": {"epoch":"RuntimeEpochId","revision":"U64"},
    "HostStartRequest": {"matchId":"MatchId","start":"StartSnapshot","rngStart":"RngStart","agents":"Seq<SeatAgentBinding>","aiAllowances":"Seq<AiPhaseAllowance>"},
    "SeatAdmissionFailure": {"seatId":"SeatId","failure":"CapabilityFailure"}
  }
}
```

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
    "DamageDefinition": {"Squads":{"maximum":"U32","damageRule":"RuleRef"},"FixedInfantry":{"initialStages":"U32","damageRule":"RuleRef"},"System":{"systemTypeId":"SystemTypeId"},"Disabling":{"damageRule":"RuleRef","recoveryRule":"RuleRef"}},
    "DefenseAdjustment": {"Unchanged":{},"Add":{"value":"I32"},"Multiply":{"factor":"Rational","roundingRule":"RuleRef"}},
    "EntryCost": {"Impassable":{},"Cost":{"value":"U32"}},
    "Readiness": {"Ready":{},"From":{"activation":"ActivationRef"}},
    "PastActivation": {"Never":{},"At":{"activation":"ActivationRef"}},
    "MountRef": {"OpenDeck":{},"DroneBay":{"componentId":"ComponentId"}},
    "UnitLocation": {"MapCell":{"hex":"Hex"},"CarriedBy":{"carrierId":"UnitId","mount":"MountRef"}},
    "AmmunitionState": {"MissionUnlimited":{},"MissionRemaining":{"count":"U32"}},
    "UnitCondition": {"Squads":{"current":"U32"},"FixedInfantry":{"stages":"U32"},"System":{"treads":"U32","modules":"Seq<ComponentState>","environmentLoss":"Option<EnvironmentLoss>"},"Disabling":{"status":"UnitActivity","recovery":"Option<RecoveryState>"}},
    "TriggerCondition": {"AtActivation":{"activation":"ActivationRef","boundary":"Boundary"},"UnitDestroyed":{"unitId":"UnitId"},"WaveResolved":{"waveId":"WaveId","result":"WaveTerminalStatus"}},
    "TriggerAction": {"ActivateWave":{"waveId":"WaveId"},"RemoveTurnLimit":{},"ChangeTerrain":{"hex":"Hex","transition":"MissionTerrainTransition"}},
    "ClockPolicy": {"NoClock":{},"PerActivation":{"allowance":"DurationMs","disconnect":"DisconnectPolicy"}},
    "TargetRef": {"Unit":{"unitId":"UnitId"},"Component":{"unitId":"UnitId","componentId":"ComponentId"},"Treads":{"unitId":"UnitId"},"Hex":{"hex":"Hex"}},
    "Command": {"Move":{"unitId":"UnitId","path":"Seq<Hex>"},"Attack":{"contributions":"Seq<Contribution>","target":"TargetRef"},"EndPhase":{},"Embark":{"cargoId":"UnitId","carrierId":"UnitId","mount":"MountRef"},"Disembark":{"cargoId":"UnitId","destination":"Hex"},"Engineer":{"unitId":"UnitId","job":"EngineeringJob"},"Ram":{"unitId":"UnitId","targetId":"UnitId","path":"Seq<Hex>"}},
    "SystemCommand": {"TimeExpired":{"token":"TurnToken"}},
    "ResolutionGroup": {"Rolled":{"id":"IdText","die":"U32"},"Automatic":{"id":"IdText","reason":"AutomaticReason"}},
    "CombatEvaluation": {"Crt":{"attack":"U64","defense":"U32","band":"Option<OddsBand>","result":"CrtResult"},"Treads":{"rule":"RuleRef","attack":"U64","success":"Bool","loss":"U32"}},
    "LossCause": {"CarrierLost":{"carrierId":"UnitId"},"BayLost":{"carrierId":"UnitId","bayId":"ComponentId"},"WaterExposure":{"hex":"Hex"}},
    "GameEvent": {"UnitMoved":{"unitId":"UnitId","from":"Hex","to":"Hex","path":"Seq<Hex>","phase":"Phase","cost":"U32","stop":"MovementStop"},"AttackResolved":{"resolution":"AttackResolution"},"UnitRecovered":{"unitId":"UnitId","activation":"ActivationRef"},"CargoEmbarked":{"cargoId":"UnitId","carrierId":"UnitId","mount":"MountRef","from":"Hex"},"CargoDisembarked":{"cargoId":"UnitId","carrierId":"UnitId","to":"Hex","cause":"Option<LossCause>","mount":"MountRef"},"PhaseChanged":{"before":"TurnStamp","after":"TurnState"},"MatchEnded":{"outcome":"MatchOutcome"},"TerrainChanged":{"cell":"TerrainCell"},"WaveEntered":{"waveId":"WaveId","units":"Seq<UnitId>"},"UnitDisabled":{"effectId":"EffectId","unitId":"UnitId","recovery":"RecoveryState","cause":"EffectCause"},"InfantryReduced":{"effectId":"EffectId","unitId":"UnitId","before":"U32","after":"U32","cause":"EffectCause"},"WeaponDestroyed":{"effectId":"EffectId","unitId":"UnitId","componentId":"ComponentId","cause":"EffectCause"},"TreadsLost":{"effectId":"EffectId","unitId":"UnitId","before":"U32","after":"U32","cause":"EffectCause"},"BayDestroyed":{"effectId":"EffectId","unitId":"UnitId","bayId":"ComponentId","cause":"EffectCause"},"UnitDestroyed":{"effectId":"EffectId","unitId":"UnitId","cause":"EffectCause"},"MaterialChanged":{"unitId":"UnitId","before":"U32","after":"U32","rule":"RuleRef"},"UnitRepaired":{"unitId":"UnitId","change":"RepairChange","rule":"RuleRef"},"WreckRemoved":{"wreckId":"WreckId","rule":"RuleRef","reason":"RemnantRemovalReason"},"TriggerFired":{"triggerId":"TriggerId"},"GoalChanged":{"goal":"GoalView"},"WaveDiscarded":{"waveId":"WaveId","rule":"RuleRef"},"TurnLimitChanged":{"limit":"Option<TurnLimitView>"},"RamResolved":{"unitId":"UnitId","targetId":"UnitId","rule":"RuleRef","effectIds":"Seq<EffectId>","path":"Seq<Hex>","end":"Hex","impactCost":"U32"},"WreckCreated":{"wreck":"WreckView"},"RuinCreated":{"ruin":"RuinView"},"RuinRemoved":{"ruinId":"RuinId","reason":"RemnantRemovalReason","rule":"RuleRef"},"BridgeCollapsed":{"hex":"Hex","cause":"EffectCause"},"TerrainHazardChecked":{"unitId":"UnitId","hex":"Hex","die":"U32","recovery":"Bool","result":"HazardResult"},"TriggerActionSkipped":{"triggerId":"TriggerId","actionIndex":"U32","hex":"Hex","reason":"TerrainActionSkipReason"},"WaveAttempted":{"waveId":"WaveId","activation":"ActivationRef","attempt":"U32","entered":"Bool"}},
    "FailureDetails": {"None":{},"Actor":{"unitId":"UnitId"},"Ability":{"unitId":"UnitId","abilityId":"AbilityId"},"Target":{"target":"TargetRef"},"Destination":{"hex":"Hex"},"Cargo":{"cargoId":"UnitId","carrierId":"UnitId"},"Budget":{"unitId":"UnitId","available":"U32","required":"U32"}},
    "ApplyResult": {"Applied":{"step":"RuleStep"},"Rejected":{"rejection":"Rejection"}},
    "PlayerEvent": {"UnitShown":{"unit":"UnitView"},"AttackShown":{"attack":"PublicAttack"},"PhaseShown":{"turn":"TurnState"},"MatchShown":{"outcome":"MatchOutcome"},"TerrainShown":{"cell":"TerrainCell"},"WreckShown":{"wreck":"WreckView"},"GoalShown":{"goal":"GoalView"},"WaveShown":{"wave":"WaveView"},"TurnLimitShown":{"limit":"Fact<Option<TurnLimitView>>"},"RuinShown":{"ruin":"RuinView"}},
    "SubmitReceipt": {"Accepted":{"request":"ReceiptRef","stateVersion":"U64","cursor":"Cursor"},"Rejected":{"request":"ReceiptRef","stateVersion":"U64","rejection":"Rejection"},"Stale":{"request":"ReceiptRef","expected":"U64","actual":"U64"}},
    "JoinMode": {"ReadOnly":{},"Writer":{}},
    "JoinResult": {"Joined":{"snapshot":"Snapshot","contractVersion":"VersionId"},"RequestRefused":{"code":"RequestRefusalCode"},"MatchUnavailable":{}},
    "SubmitResult": {"Receipt":{"receipt":"SubmitReceipt"},"Conflict":{"clientSeq":"U64"},"OutOfOrder":{"nextClientSeq":"U64"},"RequestRefused":{"code":"RequestRefusalCode"},"MatchUnavailable":{}},
    "StreamItem": {"Snapshot":{"snapshot":"Snapshot"},"Update":{"update":"ViewUpdate"},"Clock":{"sample":"ClockSample"},"End":{"reason":"StreamEndReason"},"Status":{"update":"SessionStatusUpdate"},"Runtime":{"status":"RuntimeStatus"},"Synchronized":{"cursor":"Cursor","runtime":"RuntimeStatus","clock":"Option<ClockSample>"}},
    "SubscribeResult": {"Subscribed":{"handle":"SubscriptionHandle"},"RequestRefused":{"code":"RequestRefusalCode"},"MatchUnavailable":{}},
    "Query": {"Areas":{"request":"AreaRequest"},"LegalActions":{"unitId":"Option<UnitId>"},"ValidateAttack":{"contributions":"Seq<Contribution>","target":"TargetRef"},"ValidateMove":{"unitId":"UnitId","path":"Seq<Hex>"},"ValidateRam":{"unitId":"UnitId","targetId":"UnitId","path":"Seq<Hex>"}},
    "AttackLegality": {"Legal":{"preview":"AttackPreview"},"Illegal":{"rejection":"Rejection"}},
    "QueryPayload": {"Areas":{"result":"AreaResult"},"LegalActions":{"result":"LegalActionsResult"},"AttackLegality":{"result":"AttackLegality"},"MovementLegality":{"result":"MovementLegality"}},
    "QueryResult": {"Success":{"stateVersion":"U64","viewHash":"Digest","payload":"QueryPayload","runtime":"RuntimeStamp"},"StaleQuery":{"requested":"U64","actual":"U64"},"Rejected":{"rejection":"Rejection"},"RequestRefused":{"code":"RequestRefusalCode"},"MatchUnavailable":{},"StaleRuntime":{"requested":"RuntimeStamp","actual":"RuntimeStamp"}},
    "PathPart": {"Field":{"name":"String"},"Index":{"value":"U32"}},
    "StartResult": {"Created":{"state":"MatchState","initialEvents":"Seq<GameEvent>"},"StartRejected":{"issues":"Seq<ValidationIssue>"}},
    "ContentSource": {"Embedded":{"id":"ContentId"},"RelativeFile":{"path":"String"},"Https":{"uri":"String"}},
    "ContentResult": {"Loaded":{"snapshot":"StartSnapshot"},"Invalid":{"issues":"Seq<ValidationIssue>"},"Unavailable":{"source":"ContentSource"}},
    "RecordedCause": {"Client":{"seatId":"SeatId","command":"Command"},"System":{"command":"SystemCommand"}},
    "ReplayResult": {"Verified":{"lastVersion":"U64"},"Mismatch":{"stateVersion":"U64","expected":"Digest","actual":"Digest"},"Rejected":{"issues":"Seq<ValidationIssue>"}},
    "ProfileAdmission": {"Allowed":{},"Rejected":{"failure":"CapabilityFailure"}},
    "ThinkStatus": {"Running":{"workUsed":"U32"},"Completed":{"plan":"Option<AgentPlan>","workUsed":"U32"},"Stopped":{"reason":"AgentStopReason","best":"Option<AgentPlan>","workUsed":"U32"}},
    "SimulationAssumptions": {"OpenInformation":{}},
    "SimulationResult": {"Applied":{"step":"SimulationStep"},"Rejected":{"rejection":"Rejection"}},
    "SimulationCreateResult": {"Created":{"binding":"SimulatorBinding"},"Rejected":{"issues":"Seq<ValidationIssue>"}},
    "DefenseModel": {"Scalar":{"value":"Magnitude"},"ByComponent":{}},
    "ComponentState": {"Weapon":{"id":"ComponentId","life":"ModuleLife","readiness":"Readiness"},"Tool":{"id":"ComponentId","destroyed":"Bool","readiness":"Readiness"},"Bay":{"id":"ComponentId","destroyed":"Bool","readiness":"Readiness"}},
    "EffectCause": {"DirectAttack":{"attackId":"AttackId"},"Consequential":{"cause":"LossCause","rule":"RuleRef"},"RuleAction":{"actorId":"UnitId","rule":"RuleRef"},"Environment":{"loss":"EnvironmentLoss"},"MissionAction":{"triggerId":"TriggerId","actionIndex":"U32","rule":"RuleRef"}},
    "AgentBehavior": {"RuleBased":{"class":"RuleBasedClass","planner":"StrategyId","mover":"StrategyId","shooter":"StrategyId"},"Trained":{"model":"ModelRef","planner":"StrategyId","mover":"StrategyId","shooter":"StrategyId"}},
    "ToolRequirement": {"NoTool":{},"AtLeast":{"minimum":"U32","eligible":"Seq<ComponentId>"}},
    "EngineeringJob": {"ClearTerrain":{"hex":"Hex"},"BuildPosition":{"hex":"Hex"},"BuildBridge":{"hex":"Hex"},"RepairVehicle":{"targetId":"UnitId"},"RepairTreads":{"targetId":"UnitId"},"RepairComponent":{"targetId":"UnitId","componentId":"ComponentId"},"Salvage":{"wreckId":"WreckId"},"ClearRuin":{"ruinId":"RuinId"},"DemolishBridge":{"hex":"Hex"}},
    "RepairChange": {"VehicleEnabled":{},"TreadsRestored":{"before":"U32","after":"U32"},"ComponentRestored":{"componentId":"ComponentId","readiness":"Readiness"}},
    "FireMethod": {"Direct":{},"Spotted":{"spotterId":"UnitId"}},
    "WeaponDelivery": {"DirectFire":{},"SpotterFire":{"rule":"RuleRef"},"HexMissile":{"rule":"RuleRef","bands":"Seq<BlastBand>"}},
    "PreviewEvaluation": {"Crt":{"attack":"U64","defense":"U32","band":"Option<OddsBand>","automatic":"Option<AutomaticReason>"},"Treads":{"attack":"U64","rule":"RuleRef"}},
    "SetupCost": {"PerUnit":{"points":"U32"},"PerInitialSquad":{"points":"U32"}},
    "InitialPlacement": {"MapCell":{"hex":"Hex"},"CarriedBy":{"carrierId":"UnitId","mount":"MountRef"},"WaveEntry":{}},
    "GoalDefinition": {"Core":{"id":"GoalId","attacker":"SeatId","defender":"SeatId","coreId":"UnitId"},"CoreAndDefenders":{"id":"GoalId","attacker":"SeatId","defender":"SeatId","coreId":"UnitId"},"Elimination":{"id":"GoalId","seats":"Seq<SeatId>"}},
    "WaveRelease": {"Automatic":{},"ByTrigger":{}},
    "RecoveryState": {"OwnRam":{"readyFrom":"ActivationRef"},"Terrain":{"nextCheck":"ActivationRef"},"Combat":{"readyFrom":"ActivationRef"}},
    "EnvironmentLoss": {"BridgeCollapse":{"hex":"Hex"}},
    "MovementStop": {"ChosenEnd":{},"Ground":{"hex":"Hex"},"Wreck":{"hex":"Hex"},"Ruin":{"hex":"Hex"}},
    "MovementLegality": {"Legal":{"preview":"PathPreview"},"Illegal":{"rejection":"Rejection"}},
    "AreaRequest": {"Movement":{"unitId":"UnitId","stage":"MovementStage"},"WeaponRange":{"unitId":"UnitId","abilityId":"AbilityId"},"LineOfSight":{"unitId":"UnitId"}},
    "AreaResult": {"Movement":{"unitId":"UnitId","stage":"MovementStage","origin":"Hex","nominalBudget":"U32","cells":"Seq<MovementPreviewCell>"},"WeaponRange":{"unitId":"UnitId","abilityId":"AbilityId","origin":"Hex","cells":"Seq<Hex>"},"LineOfSight":{"unitId":"UnitId","origin":"Hex","cells":"Seq<Hex>"}},
    "HostStartResult": {"Created":{"host":"HostHandle","runtime":"RuntimeStatus"},"Invalid":{"issues":"Seq<ValidationIssue>"},"AdmissionFailed":{"failures":"Seq<SeatAdmissionFailure>"},"Refused":{"code":"HostControlRefusalCode"},"Cancelled":{},"Failed":{"diagnosticId":"IdText"}},
    "HostRestoreResult": {"Restored":{"host":"HostHandle","runtime":"RuntimeStatus","restoredFrom":"RuntimeStamp","savedStateVersion":"U64"},"Invalid":{"issues":"Seq<ValidationIssue>"},"AdmissionFailed":{"failures":"Seq<SeatAdmissionFailure>"},"Refused":{"code":"HostControlRefusalCode"},"Cancelled":{},"Failed":{"diagnosticId":"IdText"}},
    "HostCaptureResult": {"Captured":{"save":"RuntimeSave"},"Refused":{"code":"HostControlRefusalCode"},"Cancelled":{},"Failed":{"diagnosticId":"IdText"}},
    "HostControlResult": {"Changed":{"runtime":"RuntimeStatus"},"Unchanged":{"runtime":"RuntimeStatus"},"Refused":{"code":"HostControlRefusalCode"},"Cancelled":{},"Failed":{"diagnosticId":"IdText"}},
    "AgentBeginResult": {"Started":{"handle":"ThinkHandle"},"Stopped":{"reason":"AgentStopReason"}},
    "SimulationLegalResult": {"Legal":{"actions":"LegalActionsResult"},"Rejected":{"rejection":"Rejection"}}
  }
}
```

### Sammlungsordnung und Eindeutigkeit (C1-ORDER)

Jedes der **94 Seq-Felder** des Katalogs ist hier erfasst, auch hinter Fact.Known.
Ordered erhält die Eingabefolge unverändert; eine andere Permutation bleibt ein anderer kanonischer Wert,
selbst wenn eine einzelne reine Bedingung zufällig dasselbe Ergebnis hat. Sorted(key) normalisiert nur die
äußere Liste nach dem ausdrücklich benannten Schlüssel; innere Arrays folgen ihren eigenen Tabellenzeilen.
Eingangsreihenfolge einer Sorted-Liste ist beliebig, doppelte Schlüssel werden **vor** Normalisierung/Hashen
abgelehnt, niemals entfernt oder durch den letzten Wert ersetzt. Es gibt keine heuristische Sortierung nach
vorhandenem id-Feld und keine pauschale Mengendeutung eines Seq-Typs.

Schlüsselteile werden lexikographisch verglichen: Zahlen nach ihrem ganzzahligen Wert (auch U64-Dezimalstrings),
IDs und Enum-Tags nach **vorzeichenlosen UTF-8-Bytes**, nicht nach sprachabhängiger Ordnung oder UTF-16-Code-Units.
Zusammengesetzte Schlüssel nutzen die angegebene Reihenfolge, z. B. (r,q). Gleiche Schlüssel sind unzulässig,
auch wenn der übrige Datensatz gleich ist. Bei Ordered gelten die in der Zeile und den fachlichen Invarianten
genannten Eindeutigkeiten; keine Sortierung zur angeblichen Reparatur. Ein neu hinzugefügtes Seq-Feld benötigt
vor Baselinefreigabe ebenfalls eine explizite Zeile. Diagnose-/Hostlisten werden dadurch nicht zu Replayeingängen.

| Feld | Modus | Schlüssel-/Folgenbedeutung und Eindeutigkeit |
|---|---|---|
| SystemDefinition.components | Ordered | Definitionspriorität; eindeutige id |
| UnitDefinition.weapons | Ordered | Fähigkeitsreihenfolge; eindeutige id |
| TerrainDefinition.entryCosts | Sorted(kind) | genau ein Eintrag je MovementKind |
| TerrainDefinition.defense | Sorted(unitTypeId) | genau ein Eintrag je UnitTypeId |
| CargoDefinition.allowedTypes | Sorted(value) | eindeutige UnitTypeId |
| ReinforcementWave.units | Ordered | Wellen-/Kandidatenpriorität; eindeutige unit.id |
| MissionTrigger.conditions | Ordered | deklarierte Bedingungsfolge; keine implizite Sortierung |
| MissionTrigger.actions | Ordered | Ausführungsfolge; keine implizite Sortierung |
| MissionDefinition.seats | Sorted(id) | eindeutige SeatId; startingSeat bleibt explizit |
| MissionDefinition.cells | Sorted(hex.r,hex.q) | eindeutige Hexkoordinate |
| MissionDefinition.initialUnits | Sorted(id) | eindeutige UnitId |
| MissionDefinition.waves | Ordered | Missionspriorität; eindeutige id |
| MissionDefinition.triggers | Ordered | Once-Auswertungspriorität; eindeutige id |
| MissionDefinition.forceBudgets | Sorted(seatId) | höchstens ein Budget je SeatId |
| RuleProfile.rules | Sorted(id) | eine Version je RuleId; gleiche id auch mit anderer version unzulässig |
| RuleProfile.phaseOrder | Ordered | genau Movement,Fire,Gev in dieser Reihenfolge |
| RuleProfile.commandKinds | Sorted(value) | eindeutige CommandKind-Tags |
| StartSnapshot.unitDefinitions | Sorted(id) | eindeutige UnitTypeId |
| StartSnapshot.weapons | Sorted(id) | eindeutige WeaponTypeId |
| StartSnapshot.systems | Sorted(id) | eindeutige SystemTypeId |
| StartSnapshot.terrain | Sorted(id) | eindeutige TerrainId |
| Consequence.effectIds | Ordered | ursächliche Effektfolge; eindeutige EffectId je Liste |
| AttackOutcome.consequences | Ordered | Reihenfolge der Folgeverarbeitung |
| AttackOutcome.finalEffects | Ordered | tatsächliche Effektfolge; eindeutige EffectId je Liste |
| AttackResolution.contributions | Ordered | Befehlsbeitragsfolge unverändert |
| AttackResolution.groups | Ordered | stabile Wurfgruppenfolge; eindeutige id |
| AttackResolution.outcomes | Ordered | stabile Empfänger-/Auswertungsfolge |
| RuleStep.events | Ordered | tatsächliche Ereignisfolge |
| UnitView.weaponUse | Sorted(abilityId) | bei Fact.Known; höchstens ein Stand je AbilityId |
| UnitView.movementUse | Sorted(stage) | bei Fact.Known; höchstens ein Stand je MovementStage |
| PlayerView.cells | Sorted(hex.r,hex.q) | eindeutige Hexkoordinate |
| PlayerView.units | Sorted(id) | eindeutige UnitId |
| PlayerView.wrecks | Sorted(id) | eindeutige WreckId |
| PlayerView.waves | Ordered | Missionswellenpriorität erhalten; eindeutige id |
| PlayerView.ruins | Sorted(id) | eindeutige RuinId |
| PublicAttack.outcomes | Ordered | bei Fact.Known; öffentliche Empfängerfolge |
| ViewUpdate.events | Ordered | öffentliche Ereignisfolge |
| Snapshot.sessionStatus | Sorted(seatId) | höchstens ein Status je SeatId |
| LegalActionsResult.actions | Ordered | ausgegebene Angebotsfolge; keine Befehlsumsortierung |
| ValidationIssue.path | Ordered | Pfadsegmente vom Wurzelobjekt zum Feld |
| MatchRecord.entries | Ordered | Commitfolge ab Version1 nach vollständiger Initialisierung; lückenlose Regelschrittversionen |
| MatchRecord.initialEvents | Ordered | vollständige ursprüngliche Anfangsfolge bei Version0, unverändert aus CreateMatch |
| MatchRecord.checkpoints | Sorted(stateVersion) | genau ein Checkpoint je erforderlicher Version |
| SeatReceiptLog.receipts | Sorted(request.clientSeq) | genau ein Originalreceipt je ClientSeq dieses Sitzes |
| RuntimeSave.receiptLogs | Sorted(seatId) | höchstens ein Log je SeatId |
| RuntimeSave.aiBudgets | Sorted(seatId) | höchstens ein aktueller Phasenrest je KI-Sitz |
| RuntimeSave.aiAllowances | Sorted(profileId) | genau eine gebundene Allowance je ProfileId |
| RuntimeSave.agents | Sorted(seatId) | höchstens eine Agentenbindung je SeatId |
| HostCapabilities.features | Sorted(value) | eindeutige Feature-Tags |
| HostCapabilities.modelFormats | Sorted(value) | eindeutige IdText |
| HostCapabilities.modelInputSchemas | Sorted(value) | eindeutige VersionId |
| CapabilityFailure.missingFeatures | Sorted(value) | eindeutige Feature-Tags |
| AgentPlan.commands | Ordered | beabsichtigte Befehlsfolge |
| SimulationStep.events | Ordered | hypothetische Ereignisfolge |
| AttackPreview.targets | Ordered | stabile hypothetische Empfängerfolge ohne echten Wurf |
| WaveView.units | Ordered | bei Fact.Known; Reihenfolge der ReinforcementWave.units |
| ProjectedStep.events | Ordered | gefilterte Ereignisfolge des Schritts |
| UnitStatsView.abilities | Ordered | Reihenfolge der UnitDefinition.weapons |
| UnitStatsView.components | Ordered | Reihenfolge der SystemDefinition.components |
| WaveUnit.entryCandidates | Ordered | Feldpriorität, nicht nach Koordinate sortieren |
| RuntimeStatus.agents | Sorted(seatId) | höchstens ein zulässiger Status je SeatId |
| PathPreview.path | Ordered | gewählter/vorgeschlagener Weg |
| PathPreview.risks | Ordered | Risiken in Wegreihenfolge |
| TerrainRiskPreview.disablingFaces | Sorted(value) | eindeutige W6-Seiten 1…6 |
| GoalProgress.troops | Sorted(seatId) | genau ein Truppstand je Missionssitz |
| MovementBudget.ByTreads.bands | Ordered | Definitionsfolge; eindeutige, nicht überlappende Intervalle |
| UnitCondition.System.modules | Sorted(id) | eindeutige ComponentId; Priorität aus Definition, nicht dieser Zustandsliste |
| Command.Move.path | Ordered | Befehlsweg, Bestandteil des Requestvergleichs |
| Command.Attack.contributions | Ordered | Beitragsfolge, Bestandteil des Requestvergleichs |
| Command.Ram.path | Ordered | Weg einschließlich kostenpflichtigem Impact |
| GameEvent.UnitMoved.path | Ordered | tatsächlich ausgeführter Weg |
| GameEvent.WaveEntered.units | Ordered | Eintrittsfolge gemäß ReinforcementWave.units |
| GameEvent.RamResolved.effectIds | Ordered | tatsächliche Effektfolge; eindeutige EffectId je Liste |
| GameEvent.RamResolved.path | Ordered | Rammweg einschließlich Impact |
| Query.ValidateAttack.contributions | Ordered | konkret zu prüfende Beitragsfolge |
| Query.ValidateMove.path | Ordered | konkret zu prüfender Weg |
| Query.ValidateRam.path | Ordered | konkret zu prüfender Rammweg |
| StartResult.Created.initialEvents | Ordered | CreateMatch: Anfangsfolge bei Version0; Deserialize: leer, kein erneuter Beginn |
| StartResult.StartRejected.issues | Ordered | ausgegebene Diagnosereihenfolge |
| ContentResult.Invalid.issues | Ordered | ausgegebene Diagnosereihenfolge |
| ReplayResult.Rejected.issues | Ordered | ausgegebene Diagnosereihenfolge |
| SimulationCreateResult.Rejected.issues | Ordered | ausgegebene Diagnosereihenfolge |
| ToolRequirement.AtLeast.eligible | Sorted(value) | eindeutige ComponentId |
| WeaponDelivery.HexMissile.bands | Ordered | definierte Zonenfolge, hier Zentrum vor Nachbarn; eindeutige distance |
| GoalDefinition.Elimination.seats | Sorted(value) | genau die beiden verschiedenen Missionssitze |
| AreaResult.Movement.cells | Sorted(hex.r,hex.q) | ein Vorschlag je eindeutigem Zielhex |
| AreaResult.WeaponRange.cells | Sorted(r,q) | eindeutige Hexkoordinate |
| AreaResult.LineOfSight.cells | Sorted(r,q) | eindeutige Hexkoordinate |
| HostStartRequest.agents | Sorted(seatId) | höchstens eine Agentenbindung je SeatId |
| HostStartRequest.aiAllowances | Sorted(profileId) | genau eine Allowance je gebundenem ProfileId |
| HostStartResult.Invalid.issues | Ordered | ausgegebene Diagnosereihenfolge |
| HostStartResult.AdmissionFailed.failures | Sorted(seatId) | höchstens ein zusammengefasster Zulassungsfehler je Sitz |
| HostRestoreResult.Invalid.issues | Ordered | ausgegebene Diagnosereihenfolge |
| HostRestoreResult.AdmissionFailed.failures | Sorted(seatId) | höchstens ein zusammengefasster Zulassungsfehler je Sitz |

Doppelte Objektfelder sind ein Formatfehler. Doppelte Sortierschlüssel sind semantische Validierungsfehler
am konkreten Collection-/Elementpfad (InvalidValue; bei tatsächlichen doppelten IDs DuplicateId, bei ungültigen
Kartenfeldern InvalidMap). Die bestehenden Regeln versprechen keine Priorität bei mehreren Fehlern.
Syntaktisch ungültige öffentliche Frames werden vor Submitaufnahme ohne autorisierte Seq verworfen.
Fachlich abgelehnte syntaktisch gültige Commands behalten dagegen ihre bestehende Rejected-/Receipt-/Seq-Semantik.
Ein ungültiger Content-/Startsnapshot liefert Invalid/StartRejected mit ValidationIssue statt einer Teilpartie.

### Verbindungs- und Konsistenzbedingungen des Kandidaten

**Definition und Instanz:** UnitDefinition.category klassifiziert Vehicle/Infantry/System/Building unabhängig von
MovementKind. TerrainAccess bestimmt grundsätzliche Land-/Wasserzulassung auch bei NoMove; NoMove verbietet
Bewegung, nicht Aufstellung/Transport auf zulässigem Land. Skimmer bezeichnet Kostenmodus, GEV ist ein separates
Recht/Budget. U14 bleibt Land, U15 amphibisch, Systemplattformen Land.
EntryCost.Cost.value ist trotz U32-Typ **mindestens 1**. Content.Load und Rules.ValidateStart/CreateMatch
lehnen 0 als InvalidValue am betroffenen entryCosts-/cost.value-Pfad ab, bevor eine Partie/RNG-Wirkung entsteht;
kein Normalisieren auf 1 oder Impassable. Kostenfreie Übergänge sind im gewählten Profil nicht vorgesehen.
Alle Seq-Felder folgen C1-ORDER; Sorted-Schlüssel sind eindeutig, Ordered-Prioritäten bleiben erhalten.

SystemDefinition.components ist eine semantisch geordnete Liste (Waffen-/Werkzeug-/Buchtslots); nicht nach ID
umordnen, denn DP-12 nutzt Definitionspriorität. Jeder WeaponSlot verweist auf genau eine eigene AbilityId.
Bei Systemen ist UnitDefinition.weapons nicht ein zweiter Satz Waffen: die Liste enthält die AbilityDefinition-
Metadaten, auf die die WeaponSlots über ihre AbilityId verweisen. Jeder WeaponSlot hat genau eine eigene
AbilityId, jede System-Waffenfähigkeit genau einen solchen Slot; fehlende oder doppelte Bindungen sind ungültig.
Für Komponentenpriorität und Flächenzielwahl ist ausschließlich SystemDefinition.components maßgeblich;
UnitDefinition.weapons und UnitStatsView.abilities behalten ihre eigene Fähigkeits-/Darstellungsfolge, ohne
Slots oder Waffenrechte zu verdoppeln. Nicht-Systeme wie U07 erhalten dadurch kein System-Slotmodell (CT-38/52).
Intakt/unbereit/Spent/Destroyed getrennt;
Spent nur für verbrauchbare Waffe. U07 hat vier AbilityIds und Fahrzeugzustand, keine System-Slotverluste.

UnitView.activity ist autoritativ; Client berechnet es nicht aus Treads/Slots. Beim System ist environmentLoss=None
für normalen Zustand, Some(BridgeCollapse) für den vollständigen Umweltverlust auch mit intakten Komponenten.
System.stats.defense ist NotApplicable; Komponenten haben eigenes D, Treads keines.
Nicht zugelassene GEV ist NotApplicable, kein geratenes0. WreckView/RuinView sind getrennt von Grundgelände und
lebenden Units; zerstörte Units belegen nicht zusätzlich das Feld. Eindeutige Reste-ID und Herkunft erhalten.

**Rechte und Erholung:** ActivationRef.number/TurnToken.activation/TurnStamp.activation sind dieselbe sitzbezogene
eigene Aktivierung, Beginn1; round ist die volle Runde, Beginn1. Bereitschaft nur innerhalb desselben Sitzes vergleichen.
MovementUse erfasst getrennt Movement/Gev, höchstens eine Aktion je Phase. Bei GEV-zugelassenem Typ ist
die GEV-Bewegung auch ohne vorherige Hauptbewegung möglich; aktuelle eigene GEV-Phase, Budget und übrige
Zustandssperren bleiben erforderlich, kein Übertrag ungenutzten Hauptbudgets (MOV-REST, FT-02). WeaponUse inklusive lastTarget bindet
angenommene U07-Hauptwaffenziele auch bei NE; nur derselbe Schuss mit beiden Hauptbeiträgen darf dasselbe normale
Ziel nutzen. Tread-Ausnahme bleibt. EngineeringUse und CarrierUse.droneTransfersConsumed verhindern
Neuverbrauch/zweiten Drohnentransfer, auch nach Save/Load. TransportTiming erhält Übertrittsfolge/Feuerbereitschaft.
Reparatur setzt weder bereits verbrauchte Rechte noch andere Readiness-Sperren zurück.
Readiness.From ist am geprüften Bezugsstand bereit, wenn die aktuelle **eigene** Aktivierungsnummer des
gebundenen Sitzes mindestens die gespeicherte From.activation.number erreicht hat; fremde Sitznummern werden
nicht verglichen. Auch im Gegnerzug und nach Partieende gilt die zuletzt **begonnene** eigene Nummer dieses
Sitzes, vor dessen erstem Beginn der Vergleichswert0. Das erzeugt keine tatsächliche Aktivierung0 oder
Eingabefreigabe. Rules muss den Vergleichswert im MatchState auch bei Finished erhalten/herleiten können;
kein externer Record, Queryfortschritt oder globaler Rundenzähler ersetzt ihn. Das ist eine Auswertung, kein zusätzlicher Regelschritt oder pauschaler Reset. Query/Load
ändern weder Grenze noch Verbrauch; Leben/Phase/Rechte/Recovery bleiben zusätzliche Voraussetzungen (CT-36/55).

DamageDefinition.Disabling und UnitCondition.Disabling bilden Active/Disabled/Destroyed ohne HP für Fahrzeuge und
Gebäude ab; die alten Vehicle-Tags entfallen vollständig. UnitCategory bleibt getrennt und bestimmt weiter
Reparatur-/Truppen-/Rest- und Fähigkeitszulassung. Buildings haben keine Fahrzeugreparatur und hinterlassen Ruinen.
RecoveryState.Combat enthält den sitzbezogenen readyFrom-Bezug. Nach gegnerischem Feuer außerhalb eigener
Aktivierung: nächste eigene Aktivierung auslassen, Beginn der folgenden automatisch erholen. Nach eigenem
U13-Feuer in eigener Aktivierung n: sofort Disabled, n+1 auslassen, Beginn n+2 automatisch erholen (FR-02).
Beispiel n=3: Rest3 gesperrt,4 auslassen, Beginn5 aktiv; kein weiterer Wurf. Bestehende zulässige vorzeitige
Fahrzeugreparatur bleibt Ausnahme, ohne Rückgabe verbrauchter Rechte/anderer Bereitschaft; Gebäude unreparierbar.
Infanterie-/Systemmodelle unverändert. OwnRam reserviert den bestätigten Ursachenfall, aktiviert aber
keinen Eigenschaden für U01/U20. Terrain speichert nextCheck; bei Fehlschlag auf nächsten eigenen Beginn fortschreiben.
Keine universelle globale +1/+2-Rechnung, kein Erholungswurf in Query/Serialize/Resume.
Mehrere fällige Geländeerholungswürfe nach UnitId in der bereits vorgeschlagenen ordinalen UTF-8-Ordnung
(Kandidat §4, CT-44). Automatische Erholung davor, ohne Ziehung; vollständige Beginnfolge siehe C1-START.
FixedInfantry.stages ist ein Verlustzähler mit festem A/D, kein Fahrzeug-HP-/Reparaturziel.

**Start, Ziel und Wellen:** MissionDefinition.goal ist genau eine geschlossene GoalDefinition, kein beliebiges
Goal[]/RuleRef-Script. Genau zwei verschiedene Sitze, Core/CoreAndDefenders mit verschiedenen Rollen und genau
einem markierten anfangs vorhandenen Verteidigerkern; Elimination benennt genau die Missionssitze.
Vor erstem Beginn muss Elimination je Sitz mindestens eine tatsächlich vorhandene Anfangstruppe besitzen.
Core/CoreAndDefenders verlangen dies nur vom Angreifer; Verteidigerkern ohne weitere Truppe ist zulässig (S-02).
Getragene Truppen zählen, reine Reserve/Gebäude nicht; verletzter Mindestbestand ergibt StartRejected mit
InvalidRoster am mission.initialUnits-Pfad mit betroffenem Sitz als inputId vor Startwirkung.
Content.Load und Rules.ValidateStart/CreateMatch verwenden dieselbe Mindestbestandsprüfung; der Editor zeigt
denselben Grund. Bei CoreAndDefenders ohne Verteidigertruppe ist diese Teilbedingung bereits
erfüllt, der Kern muss weiterhin fallen. Keine Vorwegnahme des Ergebnisses vor vollständigem Beginn.
GoalProgress liefert öffentliche Truppzahlen und, wenn anwendbar, Kernstatus; outcome=None für laufend,
Some(MatchOutcome) für terminal muss TurnState.Finished.outcome entsprechen. TurnLimitView nennt volle abgeschlossene Runden, kein Hostzeitkonto.

InitialPlacement.MapCell nur für normale Anfangsaufstellung; CarriedBy muss auf eigenen zulässigen in derselben
Aufstellung/Welle enthaltenen Träger zeigen, keine Ketten/Zyklen/doppelte Aufstellung; WaveEntry nur in Wellen.
WaveUnit.entryCandidates ist für ausgeschiffte WaveEntry-Einheiten nichtleer, geordnet und passierbar, bei Ladung leer.
Alle UnitIds global im Match eindeutig, keine Wiederverwendung einer Anfangseinheit als Verstärkung.
Release.ByTrigger startet gesperrt; ActivateWave öffnet einmalig, setzt niemals attempts zurück.
ReinforcementWave.earliest bezieht sich auf den Besitzer. WaveView hält earliest/released/attempts/nextAttempt sowie
Planung/Endzustand; Pending umfasst auch blockierte oder noch nicht freigegebene Welle.
Rules-intern persistieren Trigger-Fired, nächste Eintrittsgrenze und alle erfolgten Versuche. Kein bloßer Statuswechsel
Pending→Pending als Ersatz für die Versuchszählung. Ein vollständiger Einstieg benötigt für alle ausgeschifften
Einheiten eine konfliktfreie Feldzuordnung; technische stabile Auswahl siehe Kandidat §4.
TriggerCondition.AtActivation verwendet nur BeforeActivation=Begin und AfterActivation=End einer benannten
eigenen Aktivierung. [S-03](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/50#issuecomment-7619598212): AtActivation ist nur im passenden vollständigen
Grenzkontext des exakten Sitzes, der Nummer und der Grenzart wahr, danach wieder falsch; kein dauerhaftes
„hat begonnen/geendet“. Innerhalb derselben Kette später wahr werdendes UnitDestroyed/WaveResolved kann All
erfüllen. Any kann außerhalb über seinen anderen passenden Zweig auslösen, sofern noch nicht Fired. Query,
Save, Deserialize und Restore erzeugen keine Grenze. End-Kontext endet vor dem folgenden Begin-Kontext.
AfterStep ist kein gewähltes Zeitfenster und entfällt aus Boundary. Das entfernt weder
UnitDestroyed/WaveResolved-Bedingungen noch ihre vollständige Once-Verkettung nach einem Regelschritt.
TriggerCondition.WaveResolved nennt Entered/Discarded. Conditions und actions nichtleer; Once, feste Reihenfolge.
Die Priorität ist die **Arrayreihenfolge MissionDefinition.triggers**. RuleProfile.triggerOrder referenziert die
versionierte Regel für genau diesen Once-/Scan-/Verkettungsalgorithmus, keine zweite Sortierung oder alternative
Prioritätsliste. Im gewählten Profil muss die Regel die Arrayreihenfolge verwenden; ein widersprechender
Regelverweis ist kein zugelassener Profilersatz. Actions behalten ihre deklarierte Folge (C1-ORDER, CT-64).
ChangeTerrain ist einer der fünf MissionTerrainTransition-Werte mit implizit bestimmtem erwartetem From/To,
keine freie Zielterrain-Payload. GroundChanged überspringt genau diese Aktion und dokumentiert den Grund.

UnitDefinition.setupCost ist stets vorhanden: PerUnit oder PerInitialSquad nur für U04/U15.
ForceBudget.maximum ist eine ganzzahlige Obergrenze; fehlender Eintrag eines Sitzes bedeutet NoBudget für ihn.
Alle Anfangs-/Wellen-/Cargo-IDs einmal zählen, keine Rabatte nach späteren Verlusten.
Grund-D/Preise/Bezüge fehlen: definierter Startfehler, niemals 0/1 einsetzen. NoBudget hebt Definitionsvalidität nicht auf.

**Koordinaten und Gleichstände:** Hex bleibt axial (q,r) aus I32. Der exakte technische Kandidat
[C1-GEOM](contract-baseline.md#exakte-koordinaten-und-supercover-geometrie-c1-geom) definiert Nachbarn/Distanz,
ausdrücklichen odd-r-Import mit mathematischem floor und rationale geschlossene Hex-/Segmentberührung.
Start/Ziel sind keine Zwischenblocker; auch reine Eckberührung und beide Kantenfelder zählen, keine Float-Epsilon.
[C1-PATH](contract-baseline.md#eindeutiger-automatischer-wegvorschlag-c1-path) definiert als einzige Vorschlagsordnung
minimalen Eintrittspreis, dann lexikographisch kleinste Folge fester Nachbarindizes. Keine alternative
Warteschlangenordnung nach Zielkoordinaten als versteckte Gleichstandsregel. Fachliche freie Pfadwahl, Kosten,
Stopps und konkrete Aktionsvorprüfung bleiben unverändert. CT-60…63 sind technische Prüffallspezifikationen;
kein ausgeführter produktiver Geometrie-/WASM-Nachweis und keine neue fachliche Baselinefreigabe.

**Weg und Vorschau:** Command.Move.path enthält nur tatsächlich zu betretende Nachbarfelder, ohne Startfeld,
nichtleer. Ram.path enthält zusätzlich als letztes Feld das deklarierte Zielhex/den kostenpflichtigen Impact;
PathPreview.end ist dort der Vorgänger (bei nur Impact das Starthex).
Gesamter Weg passierbar/belegungs-/budgetkonform, Ende spätestens am ersten zwingenden Stopp;
kein ungewählter weiterer Weg wird nach Zufallswurf ausgeführt. Start in Resten darf verlassen werden.
TerrainRiskPreview zeigt mögliche W6-Folgen, keinen gezogenen Würfel; mehrere Stoppursachen am selben Feld lösen
nur die ausdrücklich gewählte Untergrundgefahr aus, kein Würfeln wegen eines Wracks.
MovementStop nennt eine zutreffende Endursache, keine neue fachliche Vorrangwirkung.

AreaRequest/AreaResult sind geschlossene Varianten Movement/WeaponRange/LineOfSight statt AreaKind mit optionaler
AbilityId. Movement benennt die gewünschte MovementStage ausdrücklich, damit ein Gegnerzug nicht dessen aktuelle
Phase als eigene Bewegungsphase verwendet. Result echoiert Stufe/Ursprung und nominalBudget. MovementPreviewCell
enthält genau einen geometrisch zulässigen Vorschlagsweg samt Kosten/Ende/Stopps/Risiken, keinen ausführbaren Command.
WeaponRange benennt genau eine eigene AbilityId, LineOfSight braucht keine Waffenreferenz; Ergebnisse sind Felder,
keine zulässigen Feindziele. AreaCell/suggestion entfallen, kein paralleler alter Ergebniszweig.

Areas verwendet den aktuellen erlaubten Zustand, feste Typ-/Treadbudgets und gewünschte zugelassene Stufe,
ohne Verbrauchs-/Disabled-/Feuerbereitschaft als Aktionsfreigabe zu interpretieren. Movement nur für eine lebende
eigene sichtbare MapCell-Einheit; kein hypothetisches Absitzen/Wiederbeleben und keine neue GEV-Zulassung.
NoMove liefert keine Bewegungsfelder, eine unzulässige GEV-Stufe ProfileActionUnsupported.
Belegung, Eintrittskosten und zwingende Stopps bleiben maßgeblich; keine zukünftigen Würfe.
Waffen-/LoS-Vorschau verwendet den regeldefinierten aktuellen Ursprung, bei zulässigem Bordfeuer das Trägerfeld;
sie verleiht insbesondere weder einer getragenen Drohne Feuer/Beobachtung noch einem Disabled-Gebäude Beobachtung.
Ohne anwendbaren Ursprung/Fähigkeit definierte Rejection, keine geratene Zukunftsposition.
Bereits verbrauchte Rechte oder Disabled dürfen geometrische Reichweite nicht als wiederhergestellte Rechte darstellen.

ValidateMove/ValidateRam liefern dagegen MovementLegality der konkreten aktuellen Aktion; dieselbe Vorprüfung wie Apply
ohne RNG. LegalActionsResult.coverage=AtomicAndValidateCombinations bedeutet tatsächlich legale Grundbefehle plus
Validate*-Abfragen statt exponentieller vollständiger Weg-/Waffenenumeration. Complete nur bei vollständiger Abdeckung.
Außerhalb eigener laufender Aktivierung keine aktuellen Aktionsangebote; Hostpause ist Runtime-Zustand und wird
für neue Submits/Aktionsqueries als RequestRefused.MatchPaused vor Regelwirkung/Seq-Verbrauch geprüft.
Ein bereits gespeicherter unveränderter Submit-Retry liefert auch bei Pause seinen ursprünglichen Receipt;
Pause erzeugt weder Rollback noch neue Wirkung. Rules selbst misst/kennt keine Hostpause.
Areas/Join/Subscribe bleiben rein lesend bei Pause; nach Partieende ist Areas kein MatchEnded-Fehler allein wegen
Terminalität. Sitzbindung, Sichtrechte, aktuelle Version und RequestLimits gelten weiterhin.
Client kennzeichnet Vorschau getrennt von aktuell ausführbar, verwirft veraltete Cacheeinträge.
Aktionscaches zusätzlich bei Runtime-Pause/Freigabe invalidieren, auch wenn StateVersion unverändert ist; Kein Vormerken,
Uhrstopp oder zusätzliches KI-Suchen durch Queries; Host begrenzt Aufwand/Größe, keine stille Kürzung.
Späterer Zustands-/Pausewechsel reserviert keine zuvor angebotene Aktion.

**Angriff und Fakten:** Direkte Auswertung und endgültige Folge getrennt. AttackOutcome.finalEffects und
Consequence.effectIds referenzieren tatsächliche EffectIds desselben Schritts und Empfängers, keine doppelte Wirkung.
Ein Empfänger ohne direkte Prüfung hat direct=None. Direkte Prüfung referenziert genau eine vorhandene
ResolutionGroup; Rolled.die in1…6. Automatik hat keinen Würfel und kein gewürfeltes Quotenband.
Verschiedene Empfänger derselben Transportgruppe können unterschiedliche D/Bänder haben und nur den W6 teilen.
Hex ist Zielpunkt, kein Empfänger mit D. Ein Tread-Angriff trägt im Entwurf genau einen Waffenbeitrag, mehrere
Waffen werden nacheinander separat eingereicht (DP-04: getrennte Angriffe). Kein Batch mit Würfeln nach Treads 0;
Kombinationsbedienung auf CRT-Beiträge begrenzt. Diese technische Ausgestaltung ist unabhängig zu reviewen.
Für U13 konkretisiert C1-U13 die Feld-/Wurfgruppenfolge: Zentrum, dann C1-GEOM-Nachbarindizes0…5, je Feld
ausgeschiffte Einheiten nach UnitId (ordinale UTF-8-Ordnung), Träger/Ladung eine Gruppe an der Träger-ID.
Kanonische (r,q)-Feldlisten sind keine alternative Ziehungsordnung. Automatische/Leergruppen keine Dummywürfe;
ResolutionGroups/Outcomes folgen derselben Auswertungsfolge. Der Indexablauf ist technischer Kandidat,
keine persönlich bestätigte neue Fachwahl. Opfer/Ladung/ausgewählte Systemziele vor direkter Wirkung einfrieren, dann alle Folgen;
keine Zusatzattacke gegen neue Notaussteiger und kein Abbruch beim Schützentod.
BridgeCollapsed und Wreck/RuinRemoved(reason=BridgeCollapse) dokumentieren Versinken ohne Bergungsertrag.
Environment/MissionAction/RuleAction/DirectAttack/Consequential sind Ursachen, keine doppelten Schadensbefehle.

**Receipt und Projektion:** Host autorisiert Match/Sitz/Writerkontext; Felder allein sind kein Berechtigungsnachweis.
C1-RUNTIME bestimmt die Stufen und den Restore-Historienschnitt. ReceiptRef.runtimeEpoch entspricht seinem
Originalrequest; RuntimeStatus.stamp entspricht dem aktuellen Host, alte Receipts werden nicht umgeschrieben.
WriterBinding gehört nicht zum kanonischen Idempotenzrequest. ReceiptLogEntry enthält exakten Originalrequest und
Ergebnis; Digest allein reicht nicht. Beitrags-/Pfadreihenfolge gehört zum Requestvergleich.
SeatReceiptLog.receipts hat auch über verschiedene Ursprungsepochen hinweg höchstens einen Eintrag je ClientSeq
innerhalb der gespeicherten Historie. Restore führt nur diese Historie fort, kein Zusammenführen mit einem
verlorenen späteren Zweig oder anderen Restores. Solche Seq-Dopplung ergibt bei Restore ausdrücklich
HostRestoreResult.Invalid mit ValidationIssue.code=InvalidValue und Feldpfad zum zweiten kollidierenden
request.clientSeq, keine Refused-/Failed-Variante und keinen Teilhost (C1-RUNTIME).
Originalreceipt nach aktueller Writerprüfung, vor Pause/Stale; nur erstmaliges Accepted/Rejected/Stale verbraucht eine Seq.
Conflict/OutOfOrder/RequestRefused/MatchUnavailable nicht. Technischer Abbruch keine neue Rejection-Variante.
Projector erhält MatchId vom Host; Rules erzeugt keine UUID. ProjectedStep ohne Cursor, Runtime bindet ihn atomar.
ViewUpdate.viewAfter samt Sichthash ersetzt Sicht; Events werden nicht noch einmal als Regelupdates angewandt.
Goal/Wave/Limit/Stats sind autoritative Projektionen, keine Berechnung im Client.
Offenes Profil hebt LoS nicht auf; Session/Agent/Query enthalten nie echten RNG/StateHash/Hostbytes.

**Save/Replay und Reihenfolge:** StartSnapshot ist selbsttragend, alle Definitionen inklusive gewählter Preise und
System-Slotordnung enthalten. VersionSet-Duplikate müssen gleich sein.
HostStateImage.canonicalState ist der kanonische UTF-8-JSON-Umschlag goblin.rules-state.v1 aus
[C1-CANON](contract-baseline.md#kanonische-bytes-und-hashbindung-c1-canon), mit genau format, engineVersion,
rulesVersion, stateVersion, startDigest und data. Versionen müssen den äußeren Image-/Startfeldern entsprechen;
startDigest bindet den geprüften StartSnapshot. stateHash=SHA256(UTF8(goblin.state.v1) + LF + canonicalState).
Header und vollständige Rules-private data liegen innerhalb der gehashten Bytes; stateHash selbst nicht.
Deserialize prüft Kanonform, Format, Hash, alle Gleichheiten und das zur Engine-/Rulesversion geschlossene
private Schema vor Created; keine generischen Ersatzbytes. Deserialize liefert Created.initialEvents leer,
führt keinen Aktivierungsbeginn aus und zieht nicht erneut. CreateMatch liefert dagegen die vollständige
Anfangsfolge nach C1-START; Runtime übernimmt sie unverändert nach MatchRecord.initialEvents, ausschließlich
aus CreateMatch, niemals aus Deserialize. Sie wird nicht durch Projector.Filter zu PlayerEvents oder
ViewUpdates verarbeitet; der erste Snapshot zeigt den vollständig initialisierten Stand (C1-START).
data enthält sämtlichen aktuellen Regelzustand:
RNG-State/Inkrement, Rechte, U07-Zielbindung,
Ein-/Ausstiegs- und Carrierhistorie, Readiness, ursachenbezogene Erholung, Wellenversuche/Freigaben,
Once-Fired, aktuelle Zellen/Straßen/Reste und Herkunft/Entfernung. Kein Wiedereintritt versunkener Reste.
RngState beschreibt diese interne RNG-Form, keine zweite unabhängige Kopie im HostStateImage.
RuntimeSave umfasst konsistent Start/State/Record/Receipts/Uhr/KI-Reste und RuntimeStamp an demselben seriellen Schnitt.
RuntimeSave.runtime und Accepted.cursor gespeicherter Receipts sind historisch; Restore erzeugt neuen Stamp mit
neuer Runtimeepoche/revision0 und frische sitzgebundene Stream-Epochen mit Position0. Nur der autoritative neue
Snapshot-/Synchronized-Schnitt darf niedrigere gespeicherte StateVersion/NextSeq übernehmen. Ein Cursor aus dem
alten Stream darf neue Updates weder als Duplikate verwerfen noch als Resumeanker gelten (C1-RUNTIME).
RuntimeSave.matchId=record.matchId, start=record.start einschließlich Digest/aller normalisierten Felder,
rngStart=record.rngStart in allen fünf Feldern. Versions- und aktueller Record-/Checkpointstand müssen ebenfalls
passen. Checkpoint0 ist verpflichtend und bindet den vollständig initialisierten Zustand bei Version0 nach
der Anfangsfolge; RngStart beschreibt die Generatorinitialisierung davor und liegt außerhalb des Startdigests.
Replay.Verify erzeugt Anfangsfolge/Checkpoint0 aus Start/RngStart erneut. Nach struktureller/Versions-/
Startvalidierung zuerst initialEvents exakt vergleichen: Abweichung → Rejected mit InvalidValue am Feldpfad.
Nur bei gleicher Anfangsfolge danach Checkpoint0 prüfen: abweichender Zustandshash → Mismatch an Version0.
Bei beiden Abweichungen gewinnt also der Ereignisfehler. Der derzeitige Standardstart zieht keine Spielwürfe:
der nach dem gewählten Verfahren aus Seed/Stream initialisierte interne RngState bleibt bei Version0 erhalten,
einschließlich Initialisierungs-Warmups, aber ohne zusätzliche Roh-/W6-Ziehung. RngStart ist die Konfiguration,
kein identischer Rohzustand oder Seed als Zustandsersatz. Restore spielt die Anfangsfolge nicht erneut ab.
RngStart.streamId≤9223372036854775807 trotz U64-Wiretyp; größere Werte InvalidValue, kein Abschneiden.
Keine dieser Startdaten ersetzt den laufenden Generatorstand.

RuntimeClockSave.activation ist Some(currentToken) nur bei Running, sonst None; remaining ist bei NoClock
und Finished None, sonst Some(Restzeit). paused beschreibt den Speicherschnitt, Restore startet immer pausiert.
Kein Konto je Sitz. ClockSample existiert nur für eine laufende Partie mit Uhr und trägt den aktuellen RuntimeStamp.
AiPhaseBudgetSave bindet Sitz=Aktivierungsbesitzer, Phase und Profil, allowance und remaining;
0≤remaining≤allowance. RuntimeSave.agents enthält die Sitz-/AgentProfile-Bindung einschließlich ModelRef (Version/Schema/Digest);
fehlende Bindung bedeutet menschlicher Sitz, doppelte/fremde Bindungen sind ungültig. RuntimeSave.aiAllowances
enthält die vor Partie gewählten Budgets je eindeutigem gebundenem ProfileId, damit nach
Phasenwechsel aus dem Restore kein anderer Katalog zufällig neue Budgets liefert.
Pro KI-Sitz höchstens ein aktueller Phasenrest, keine durch Replan erzeugten Duplikate; zu TurnState passend.
Bei Finished RuntimeSave.aiBudgets leer; gebundene agents/aiAllowances bleiben erhalten.
ThinkBudget.softDuration höchstens KI-Phasenrest und bei Uhrbetrieb Aktivierungsrest.
Verbraucht ist aktive Such-/Planungszeit, Pause nicht. Neuplanungen teilen den Rest.
ThinkSlice.workUnits ist ein Aufruflimit, ThinkStatus.workUsed berichtet diesen Aufruf; Runtime misst aktive
Suchdauer. Kein gesondertes Phasen-Workkonto im Save. Konkrete Slice-/Planlimits und Abbruchlatenzen bleiben Nachweisaufgaben.
Andere Rechner müssen dieselben gebundenen Profile und bei Trainiert die passenden Modelle bereitstellen und erneut
zulassen. Save lädt keine beliebige Ersatz-KI; fehlendes/abweichendes Modell bleibt Preflightfehler.
Replay der gespeicherten Befehle braucht das KI-Modell dagegen nicht als versteckten Regelinput.

Save erfasst nur abgeschlossene Regelschritte und am kooperativen Think-Schnitt Suchdauer/Rest; allein Capture
verwirft weder laufenden ThinkHandle/Suchfortschritt noch BestSoFar. Danach denselben Handle fortsetzen, ohne
Spieluhrpause oder neue Allowance. Eine am Schnitt fällige Deadline zuerst samt normalen Folgen abarbeiten;
dadurch tatsächlich überholte Suche darf regulär enden. Timeoutcommit und geordnete Update-Veröffentlichung
liegen vor dem Save-Schnitt; physische Clientzustellung darf später erfolgen. Failed/Cancelled des Captures
nach diesem Systemcommit rollt weder Zustand noch Updates zurück (C1-HOST). Keine Suche serialisieren.
Restore startet pausiert und plant nach Hostfreigabe aus demselben gespeicherten Rest neu; einfache Pause kann dagegen ein unverändertes
BestSoFar nach vollständiger Prüfung als neue, auf die aktuelle Revision gebundene Plankopie erhalten.
Kopier-/Prüfzeit dafür zählt als tatsächlich gemessene aktive Rechenzeit gegen denselben KI-Phasenrest,
keine neue Allowance, kein Pauschalabzug; normale Aktivierungsuhr bleibt wirksam (C1-HOST).
Inkonsistente Versionen/Bezüge/Reststände vor Veröffentlichung ablehnen, keine halb benutzbare Partie.
Restore pausiert, neue monotone Bezugszeit erst bei Hostfreigabe. Alte Writer/Streams können nicht weitercommitten;
neue Epoch/Snapshot möglich, alte Receipts bleiben exakt abrufbar. Sichere Persistenz-/Authentifizierungs-I/O folgt separat.
Pause/RuntimeStatus/ClockSample gehören nicht zum Regelhash oder Regelreplay; tatsächliches TimeExpired dagegen schon.
Snapshot.runtime.stateVersion=Snapshot.view.stateVersion; clock.Some.runtime=runtime.stamp,
writerResume.Some.runtimeEpoch=runtime.stamp.epoch. Die Synchronized-Barriere bindet denselben Schnittcursor.
HostStartRequest.agents/aiAllowances folgen denselben Sitz-/Profil-/Allowance-Bindungen wie RuntimeSave.
RuntimeSave.clock.policy=start.profile.clock; bei Uhrbetrieb verbleibende Zeit≤allowance und Token zum TurnState.
AiPhaseBudgetSave.allowance muss zur gebundenen AiPhaseAllowance des ProfileId passen, keine neue Allowance beim Laden.
Receipt.request-Identität muss der vollständigen Originalrequest-Identität entsprechen; Accepted verweist auf den
passenden Record-Regelschritt mit derselben Seite/Befehl/Resultversion. Historische Receipts bleiben historisch.

RuntimeStatus nur freigegebene Statusdaten mit aktuellem Stamp/StateVersion, Agentenstatus für eigenen Sitz,
keine Suchseeds/Privatdiagnosen; bei Finished keine laufenden Agenten-/Phasenbudgetstände.
NoClock-Pause ist über RuntimeStatus sichtbar, nicht über ein ClockSample. Flüchtige Statussamples ersetzen keinen Save.
In derselben Runtimeepoche laufen Live-Revisionen monoton; niedrigere Revisionen oder veraltete TurnTokens
verwerfen. Gleiche Revisionen folgen der geordneten Verbindung. Eine fremde Epoche ersetzt den Stand nur über
den autoritativen Snapshot-/Synchronisationsschnitt, nie durch ein verspätetes Live-Item (C1-RUNTIME).

Checkpoint0 bindet Initialisierung, weitere jeden akzeptierten Schritt/Endzustand. Quellenänderung nach Aufnahme
verändert Replay nicht; passende Engine/Rules bleibt notwendig, keine alte JavaScript-Kompatibilität zugesagt.
Unbekannte Tags/Felder/Versionen, fehlende Definitionen oder Digestabweichung definiert ablehnen.

### Operationen mit sämtlichen Ergebnissen

Lokale Host-/Agenten-/Simulationshandles sind kein serialisierter Session-Netzvertrag. C1-HOST normiert
Autorisierung, Bindung, sichere Schnitte, Fehler und Abbruch; C1-RUNTIME die Submit-/Restore-/Resume-Reihenfolge.
Der vertrauenswürdige Kompositions-/Transportadapter bindet IGameSession an die konkrete HostHandle-Instanz
und den berechtigten Match-/Sitz-/Lese-/Writerkontext. Herstellung und Credentialdarstellung sind lokale
Implementierungsgrenzen, kein zusätzlicher serialisierter Berechtigungsnachweis. Host.Pause und Release bei
Finished liefern beide Refused.MatchFinished, vor der Prüfung auf Unchanged.
Host.Release bedeutet ausschließlich Freigabe/Wiederaufnahme nach Pause, keine Entsorgung des HostHandle.
Hostabbau und Freigabe lokaler Ressourcen liegen beim vertrauenswürdigen Besitzer, nicht in diesem Spieler-Netzvertrag.

**Lokale Rules-Ergebnisbindung (P3-B):** Die bisherige Schreibweise `AreaResult | Rejection` bzw.
`LegalActionsResult | Rejection` wird für TYPES-0 durch zwei benannte geschlossene lokale Helfer konkretisiert:

| Lokaler Ergebnistyp | Genau zwei Alternativen | Abbildung nach erfolgreicher äußerer Queryprüfung |
|---|---|---|
| AreaQueryResult | Success(result: AreaResult) oder Rejected(rejection: Rejection) | Success → QueryResult.Success.payload = QueryPayload.Areas(result); Rejected → QueryResult.Rejected(rejection) |
| LegalActionsQueryResult | Success(result: LegalActionsResult) oder Rejected(rejection: Rejection) | Success → QueryResult.Success.payload = QueryPayload.LegalActions(result); Rejected → QueryResult.Rejected(rejection) |

Diese Namen sind lokale C#-Bindungshilfen außerhalb des serialisierten Feld-/Variantenkatalogs, keine zusätzlichen
Wiretags/-felder und kein `object`-Ersatz. Der Host ergänzt bei Success StateVersion/ViewHash/RuntimeStamp vom
geprüften Queryschnitt. Rejection wird nach denselben Informationsgrenzen ausgegeben. Stale/RequestRefused und
andere äußere Queryfehler entstehen weiterhin in der Session, nicht als zusätzliche Rules-Helfervarianten.

```text
Rules.CreateMatch(StartSnapshot, RngStart) -> StartResult
Rules.Summarize(MatchState) -> MatchSummary
Rules.Apply(MatchState, SeatId, Command) -> ApplyResult
Rules.ApplySystem(MatchState, SystemCommand) -> ApplyResult
Rules.QueryAreas(MatchState, SeatId, AreaRequest) -> AreaQueryResult (lokal)
Rules.LegalActions(MatchState, SeatId, Option<UnitId>) -> LegalActionsQueryResult (lokal)
Rules.ValidateAttack(MatchState, SeatId, Seq<Contribution>, TargetRef) -> AttackLegality
Rules.ValidateMove(MatchState, SeatId, UnitId, Seq<Hex>) -> MovementLegality
Rules.ValidateRam(MatchState, SeatId, UnitId, UnitId, Seq<Hex>) -> MovementLegality
Projector.Project(MatchState, MatchId, SeatId) -> PlayerView
Projector.Filter(before, RuleStep, MatchId, SeatId) -> ProjectedStep
Runtime bindet Cursor am atomaren Commit an ProjectedStep -> ViewUpdate
Session.Join(JoinRequest, autorisierter Kontext) -> JoinResult
Session.Submit(CommandEnvelope, Writerkontext) -> SubmitResult
Session.Query(QueryEnvelope, Sitzkontext) -> QueryResult
Session.Subscribe(Cursor?, Sitzkontext) -> SubscribeResult
SubscriptionHandle.ReadAllAsync(ct) -> asynchrone geordnete Folge von StreamItem (Snapshot/Replay, Synchronized, Livefolge, terminales End)
SubscriptionHandle.DisposeAsync() -> lokale Abmeldung/Ressourcenfreigabe; keine Wireantwort
Content.Load(ContentRequest, RequestLimits) -> ContentResult
Rules.ValidateStart(StartSnapshot) -> ValidationIssue[]
Replay.Verify(MatchRecord) -> ReplayResult
Rules.Serialize(MatchState) -> HostStateImage; Deserialize(HostStateImage, StartSnapshot) -> StartResult (nur Host)
Agent.Begin(DecisionContext) -> AgentBeginResult; Step(ThinkSlice) -> ThinkStatus; BestSoFar -> Option<AgentPlan>; Cancel()
SimulatorFactory.Create(SimulationRequest) -> SimulationCreateResult
SimulatorHandle.Legal(SimulationState) -> SimulationLegalResult; Apply(SimulationState, Command) -> SimulationResult
Host.Create(HostStartRequest, HostCapabilities, RequestLimits, HostControlHandle, ct) -> HostStartResult
Host.Restore(RuntimeSave, HostCapabilities, RequestLimits, HostControlHandle, ct) -> HostRestoreResult
Host.CaptureSave(HostHandle, HostControlHandle, ct) -> HostCaptureResult
Host.Pause / Release(HostHandle, HostControlHandle, ct) -> HostControlResult (Release = Wiederaufnahme, kein Dispose)
Host.CheckAdmission(AgentProfile, HostCapabilities) -> ProfileAdmission
Clock.Now -> DurationMs (monotone Hostzeit); TimeExpired ist ausschließlich eine hostgebundene Systemursache
```

ReadAllAsync liest genau das bestehende Abonnement, erzeugt weder einen zweiten Subscribe noch einen neuen
Schnitt/Cursor. Abbruch/Dispose und erreichbares terminales End sind in C1-HOST konkretisiert; keine garantierte
Endzustellung an einen bereits abgebrochenen Leser. Technische Abbruchausnahmen sind keine Spielablehnung.
Alle Resultformen sind oben typisiert; lokale Bindungshilfen werden nicht als neue Wiretypen serialisiert.
C1-OPEN-08 umfasst die belegten unabhängigen Reviews von Signaturen, Abbruch, Datenbesitz, Bytes und Grenzordnung;
das P3-Nachtragsdelta bleibt gezielt nachzuprüfen.
Noch kein C#-/Wire-/Browser-Konformitätsnachweis oder produktiver Freeze.

## Genehmigte Ergänzung zu #89 · Werkzeugzerstörung

Der Auftraggeber hat die Umsetzung dieser Ergänzung am 02.01.2027 freigegeben.
Der eingefrorene Feldkatalog bleibt als Basis erhalten. Diese Ergänzung fügt
dem autoritativen `GameEvent` genau eine Variante hinzu. Bestehende Ereignisse
behalten Form und Bedeutung. Ein älterer Decoder kann die neue Variante nicht
lesen. Profile mit Werkzeugzerstörung setzen einen Decoder mit dieser
Ergänzung voraus.

<!-- C1-EXTENSION: TOOL-DESTROYED -->
```json
{"ToolDestroyed":{"effectId":"EffectId","unitId":"UnitId","componentId":"ComponentId","cause":"EffectCause"}}
```

Bei X gegen ein intaktes Werkzeug enthält `AttackResolved` die verknüpfte
Effekt-ID. Danach folgt `ToolDestroyed`. Wird die Plattform dadurch vollständig
zerstört, folgen Einheitenverlust und gegebenenfalls Wrack in dieser Reihenfolge.
D verändert das Werkzeug nicht. Die offene Spielerprojektion liefert wie bei
anderen Komponenten die aktualisierte Einheit und das Angriffsergebnis.
