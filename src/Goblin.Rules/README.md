# Goblin.Rules – interne Bausteine

## Zufallsquelle (erste Tranche)

Interner PCG32-/W6-Baustein gemäß [C1-RNG](../../docs/contract-baseline.md) und
[Auftrag #65](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/65).
Produktreferenz ausschließlich auf `Goblin.Contracts`; keine Drittbibliothek für Zufall.

`Pcg32.Create(RngStart)` prüft die drei Verfahrenskennungen und den Streambereich, führt die beiden
Warmups aus und liefert einen unveränderlichen Generator. `NextUInt32()` liefert Rohwort und Folgezustand;
`Capture()` benutzt den vorhandenen Hosttyp `RngState`. `Restore(snapshot, expectedStreamId)` setzt exakt
am gespeicherten State fort und prüft das Inkrement gegen den mitgespeicherten `RngStart.StreamId`.
Die Startparameter sind beim vollständigen Laden zusätzlich zu validieren; eine komplette Host-/Saveprüfung
oder eine neue Engineversionsregistrierung ist hier nicht enthalten.

Ungültige Parameter ergeben lokale `RngCreation.Invalid` mit bestehenden `ValidationIssue`-Codes:
unbekannte Verfahrenskennung → `UnsupportedRulesVersion`, ungültiger Stream/Inkrement → `InvalidValue`.
Pfade verwenden die Wire-Feldnamen `algorithm`, `initialization`, `dieMapping`, `streamId` und `increment`,
unabhängig von den C#-Eigenschaftsnamen. Sie sind relativ zum geprüften RNG-Objekt; `streamId` beim Restore
bezieht sich auf den übergebenen Startparameter (`RngStart.streamId`). Ein späterer Gesamtvalidator muss sie an seinen Objektpfad anbinden und die globale
Fehlerpriorität umsetzen. Kein nutzbarer Teilgenerator bei Ablehnung; null ist ein Programmierfehler.

`DieRoller.Roll` verwirft Rohwörter kleiner 4 und liefert einen W6-Wert, die Zahl der dafür verbrauchten
Rohziehungen sowie den Folgezustand. Ein Aufruf entspricht genau einem logischen Wurf. Warmups zählen
nicht; Rohziehungen bei Verwerfung zählen. Der interne generische Quellenadapter ermöglicht gezielte
Abbildungsfixtures mit derselben Schleife wie die echte PCG-Quelle. Er ist kein neuer öffentlicher Vertrag.
Alle früheren Zustände bleiben unverändert; der spätere Regelschritt übernimmt den Nachfolger erst beim Commit.

Tests: freigegebene Initial-/Rohwort-/Statevektoren, CT-31 (Grenzen und Host-Codec-Fortsetzung),
CT-34 (0/3/4 und uint32-Maximum), CT-66 (beide echten Verwerfungsseeds), W6-Folge und Versionsablehnungen.
Ausführung im Repo-Root mit gepinntem SDK über die dokumentierten Restore-/Build-/Testbefehle.

Kein vollständiger Regelkern, Kampf, Bewegung, Runtime oder vollständiger Replaynachweis. TEST-1 ist
keine Abhängigkeit; der Baustein benötigt weder Uhr noch I/O noch globale Zufallsquelle. Browser/WASM
wird durch die portablen Ganzzahloperationen berücksichtigt, hier aber noch nicht als Laufzeit getestet.


## Hexgeometrie und Pfadvorschläge (zweite Tranche)

[Auftrag #70](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/70) implementiert C1-GEOM/C1-PATH
aus derselben freigegebenen Baseline. Alle Bausteine sind intern; kein neuer Wiretyp und keine Engineversion.

- `HexCoordinates`: sechs fest indizierte Nachbarn, verbreiterte symmetrische Distanz, ausdrücklich odd-r
  deklarierter Import/Export mit floor bei negativen Zeilen. `Try*` liefert bei I32-Bereichsüberschreitung false
  statt Wraparound; ein nicht darstellbarer Nachbar wird nicht als Kartenfeld erfunden. Falsche Nachbarindizes
  sind ein Programmierfehler. Distanz ist kein Bewegungspreis.
- `Supercover`: exakter Schnitt des Mittelpunktsegments mit geschlossenen Hexpolygonen. Rationale Grenzen
  werden mit Int128-Kreuzprodukten verglichen, einschließlich reiner Eckberührung. Ausgangskoordinaten,
  Differenzen und Halbraumwerte aus I32-Eingaben passen in Int64; Produkte benötigen mehr als64 Bit.
  `IntermediateHexes` prüft ausschließlich endlich vorgegebene Kartenfelder, entfernt Endpunkte und sortiert
  eindeutig nach (r,q). `IsClear` prüft nur übergebene Blocker; ihre fachliche Auswahl sowie gültige Karte,
  Zielreferenzen, Reichweite und tatsächliche Feuer-/Beobachtungsrechte bleiben beim späteren Regelkontext.
- `PathFinder.Suggest`: Dijkstra mit Schlüssel (Gesamtkosten, vollständige Nachbarindexfolge). `PathCell`
  enthält bereits vom aufrufenden Kontext abgeleitete positive Eintrittskosten, Blockierung und Stoppwirkung;
  Auch die Startzelle muss positive Eintrittskosten tragen, obwohl ihr Eintritt nicht berechnet wird.
  Es ist keine zweite Gelände-/Einheitenmatrix. Gleiche Kosten werden lexikographisch entschieden, veraltete
  Queueeinträge ignoriert. Eintritt ins Stoppfeld darf Ziel sein, es wird danach nicht expandiert. Eigene
  Startbelegung bzw. Startstopp hindern das Verlassen nicht; andere blockierte Felder bleiben gesperrt.
  Summen/Budget sind verbreitert; vor Addition wird gegen das Restbudget geprüft. Zero-Cost-/Doppelzellen
  sind Programmierfehler. Fehlende/unerreichbare Ziele ergeben lokal null, kein neuer öffentlicher Fehlercode.
  Ein Vorschlag enthält nur betretende Felder ohne Start; Start=Ziel liefert leeren Weg/Kosten0, noch keine
  Zusage eines legalen Move-Befehls. Eine bestätigte manuelle Route wird hier weder geprüft noch umgeleitet.

Der Aufrufer bindet die Eingaben an den richtigen Zustand/Akteur und das nominale bzw. aktuelle Budget und
prüft Ressourcenlimits vor der Ausführung. Alle Karten-/Blockerfolgen müssen endlich und während des Aufrufs
stabil sein. Keine universelle Karte aus weit auseinanderliegenden I32-Endpunkten erzeugen. Das ist noch kein
WASM-Laufzeit-/Ressourcennachweis; eine optimierte Kandidatenerzeugung wäre später gegen dieselben Tests zu prüfen.
Keine RNG-Ziehung, Zustandsänderung, Gefahrenauswertung oder Außenwirkung in diesen Hilfsfunktionen.

CT60–63 werden mit allen freigegebenen Vektoren, Umkehrung/Translation/I32-Grenzen, unabhängiger BigInteger-
Polygon-/Segmentreferenz (statt derselben Halbraumrechnung) und vollständiger einfacher Pfadsuche auf kleinen
gewichteten Testgraphen geprüft. Aktuelle Bewegungsrechte, Belegung durch eigene und fremde Einheiten, Gelände-/Straßenregeln,
Gefahren und Phasenintegration müssen spätere echte Movement-/Areas-Operationen mit diesen Bausteinen verbinden.


## StartSnapshot-Validierung (dritte Tranche)

[Auftrag #75](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/75) ergänzt den internen,
reinen `StartSnapshotValidator`. Er verarbeitet bestehende typisierte Startdaten unmittelbar, ohne einen
ContentLoader vorauszusetzen, und liefert ausschließlich `Seq<ValidationIssue>`. Die Vertragsbaseline bleibt
`goblin.contracts.v1 @ 8ac297cbafa8f4b54207af90b9360183dfa60585`.

Die Komposition übergibt eine ausdrücklich **vertrauenswürdige, separat gebundene** `StartRulesBinding`:
Versionen, Profilregeln und unveränderliche Referenzdefinitionen einschließlich Kern-/Drohnentyp. Diese
Referenz muss aus dem freigegebenen Regelpaket stammen; der zu prüfende Snapshot darf sie nicht selbst liefern.
Bekannte IDs allein legitimieren keine geänderten Parameter, Preise oder Regelrollen unter derselben Version.
Das ist eine interne Datenbindung (D in C1-VERSION), keine neue Registry, öffentliche API oder Zulassung einer
ausführbaren Engine (E/N). `goblin.rules-engine.v1` bleibt reserviert. Ein produktives Regelpaket und dessen
Komposition werden hier nicht als vorhanden ausgegeben.

Geprüft werden:

- Versionen, Profilidentität/-revision, Phasenfolge, Befehlsmenge, Regelbindungen und positive aktivierte Uhr.
- Definitionen gegen den Referenzstand, alle benutzten Referenzen, Schadens-/Bewegungsmodelle, bijektive
  Waffen-/Systemslotbindungen, Treadband-Abdeckung, Material-/Werkzeug- und Cargo-Definitionen.
- Terrain einschließlich positiver Eintrittskosten (CT69), Kartenfelder, Sitze, Besitzer, normale Anfangs-
  und Wellenaufstellung, globale UnitIds, passierbare Eintrittskandidaten und Belegung. NoMove ist kein
  Landaufstellungsverbot; die Wasserzulassung bleibt von Straße und Bewegungsbudget getrennt.
- Eigene Ladung in derselben Formation, keine Transportketten/-zyklen, Kapazität/Mischung und echte Forge-
  Buchten. Alle Anfangs-, Ladungs- und Reserveneinheiten gehen einmal in die verbreiterte Budgetrechnung ein.
- Alle drei Zielarten, markierter anfangs vorhandener Verteidigerkern und Mindestaufstellung (CT95): bei
  Elimination beide Sitze mit Anfangstruppe, bei Core/CoreAndDefenders nur der Angreifer; Gebäude und Reserve
  genügen nicht, getragene Truppen zählen. Limits, Wellen-/Triggerreferenzen und nichtleere Once-Deklarationen.

Der vorhandene `ContractJson` prüft die geschlossene Struktur und Collection-Eindeutigkeit und liefert die
kanonische Darstellung; es gibt keinen zweiten produktiven Serializer. Auf diesem Weg gefundene strukturelle
Fehler werden vor der Referenzprüfung zurückgegeben. Nicht darstellbare typisierte Objektgraphen ergeben
InvalidValue am Wurzelpfad; null als Aufrufargument ist ein Programmierfehler. Erst bei fachlich gültigen Daten
wird der behauptete Digest geprüft: SHA-256 über `goblin.start.v1`, genau ein LF und die vorhandenen kanonischen
Bytes ohne ausschließlich das oberste `digest`-Feld. Ordered-Folgen bleiben erhalten. Keine globale neue
ValidationIssue-Primärpriorität; fachliche Diagnosen folgen der stabilen Eingabetraversierung mit Wire-Feldnamen
und Indizes des übergebenen Objekts. Der Prüfer verändert, ergänzt oder repariert keine Eingaben.

Die kleinen Testdaten bilden alle 26 gewählten Typen, vier Systemplattformen, beide Infanteriemodelle,
U07 ohne Systemslots, beide Transportformen und zwölf Grundgelände gemäß DP-01…12/MOV-REST ab.
Referenzkatalog und Kandidat werden getrennt komponiert. Deskriptive RuleRef-/Slot-/Ability-/Repair-Kennungen
in diesen Fixtures sind ausdrücklich **Testkennungen**, keine zusätzlich beschlossenen produktiven Regel-IDs.
Die Tests prüfen drei gültige Missionen, den realen Codec-Rundlauf, eine unabhängige Digestberechnung,
Sortier-/Prioritätsfolgen, Ablehnungen und unveränderte Eingaben. Sie ersetzen keine Spieltests der Regeln.

Noch kein MatchState, CreateMatch, Beginnketten-/Triggerausführung, Gefahrenwurf oder initialEvents.
ValidateStart hat vertragsgemäß keinen RngStart-Parameter (CT117); RNG-Prüfung bleibt beim späteren
Partiestart mit dem bestehenden RNG-Baustein. Auch Hostlimits, echte Enginezulassung, Content-Adapter und
Browser/WASM-Laufzeitnachweis sind damit nicht geliefert. Endliche Eingaben/Ressourcenlimits muss die
Host-/Contentgrenze vorgeben. Die spätere IRulesEngine.ValidateStart-Implementierung verwendet diesen Baustein.


### Reviewgrenzen der Startfixtures (PR77)

DP-07 legt für eine U14 auf dem U12-Deck genau drei Transportpunkte fest; U16/U17/U22 benötigen konstant
zwei Punkte. Im gewählten Katalog haben nur lebende Truppen Transportkapazität. Deshalb kann eine getragene
Truppe dort nicht die einzige vorhandene Truppe ihres Sitzes sein: ihr zulässiger Träger zählt bereits mit.
Der entsprechende positive Fall prüft die legale getragene Aufstellung, isoliert aber nicht den zusätzlichen
Mindestbestandsbeitrag der Ladung. Das ist eine Grenze dieses Nachweises, kein Grund, Ladung aus der Zählung
zu entfernen oder einen nicht gewählten Gebäudeträger als erlaubtes Produktprofil zu erfinden.

Ebenso ist U14 mit drei Punkten nur allein auf einem Deck mit Kapazität drei zulässig. Zusammen mit dem
Mischungsverbot ist ein mutierter Wert zwei in diesen gültigen Startkonstellationen nicht beobachtbar.
Die normative Drei stammt aus DP-07, nicht aus dieser Mutationsprobe. Ein kleineres produktives Deckprofil
wird für einen solchen Gegenfall nicht hinzugefügt; ein späterer Transfer-/Kapazitätsnachweis muss dieselbe
Regelbindung verwenden.

ChangeTerrain verlangt eine bekannte Zelle und verfügbares Zielgelände. Das erwartete Ausgangsgelände ist
durch den Transition-Tag festgelegt, muss aber nicht schon im Startzustand vorliegen: frühere Aktionen können
es ändern. Passt es bei der tatsächlichen Ausführung nicht, wird genau diese Aktion nach TER-REST mit Grund
übersprungen; Once bleibt verbraucht, weitere Aktionen laufen weiter. Der Startvalidator führt diese Aktionen
nicht aus. Der vorhandene Gegenfall mit ForestToOpen auf Open prüft diese bewusste Startzulassung.


## Privater Zustand, kanonischer Rundlauf und offene Projektion (#85)

[Auftrag #85](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/85), freigegeben am 14.12.2026,
liefert interne State-Bausteine auf derselben Vertragsbaseline. `RulesState` erbt den vorhandenen opaken
`MatchState`; Daten liegen in unveränderlichen Records und defensiven Seq-Kopien. Der Zustand speichert
keinen PlayerView als Wahrheit. Unabhängige Nachfolger teilen nur unveränderliche Werte.

**Abgrenzung:** `StateInitializer.Prepare` erzeugt Standardwerte und weist die Rechte für die erste eigene
Aktivierung zu. Der Gegner behält seinen Vergleichszähler 0 bis zum eigenen Beginn; Referenzen auf tatsächliche
Aktivierungen bleiben positiv. Das ist noch kein vollständiges CreateMatch und kein veröffentlichter Snapshot0.
#86 muss vor Created den vollständigen ersten Beginn einschließlich Folgen und Zielprüfung ausführen.
Kein IRulesEngine-/Projector-Adapter mit nicht implementierten Methoden, keine registrierte Produktengine.

### Geschlossenes privates Schema

`StateCodec.Serialize` erzeugt den vorhandenen C1-CANON-Umschlag mit genau `data`, `engineVersion`, `format`,
`rulesVersion`, `startDigest`, `stateVersion`. Format ist `goblin.rules-state.v1`, StateHash SHA-256 über
`goblin.state.v1` + LF + unveränderte vollständige kanonische Bytes. Der Hash selbst liegt ausschließlich außen.
StartSnapshot und Referenzkatalog werden separat gebunden; der Startdigest bindet die effektiven Definitionen.

| data-Feld | Inhalt / Ordnung |
|---|---|
| activations | Eigene zuletzt begonnene Nummer je Sitz, einschließlich Vergleichswert 0; Sorted nach SeatId |
| boundaryComplete | Explizite abgeschlossene Regelschritt-/Aktivierungsgrenze; nur true ist speicher-/lad-/projizierbar |
| cells | Aktuelles Terrain und Straßenoverlay, Sorted nach (r,q) |
| completedRounds | Volle abgeschlossene Runden, U64-Dezimalstring |
| counters | attack/effect/wreck/ruin sowie rohe Ziehungen/logische Würfe, jeweils U64; keine Warmups |
| emergencyStacks | Begrenzte Notausstiegsbelegung mit verlorener CarrierId, Hex und geretteten Infanterie-IDs; Sorted nach Hex, Mitglieder nach UnitId |
| limit | Verbleibende ursprüngliche Missionsgrenze oder entferntes Limit; kein neues erfundenes Limit |
| rng / streamId | Aktueller PCG-Zustand und überprüfbare Streambindung; kein Seed-Neustart |
| ruins / wrecks | Getrennte Reste mit Hex, eindeutiger ID und Herkunft; Sorted nach jeweiliger ID |
| triggers | Once-Marken exakt in Missionsarrayfolge, kein gespeicherter AtActivation-Latch |
| turn | Aktueller Running-/Finished-Zustand einschließlich letztem TurnStamp bei Finished |
| units | Tatsächlich vorhandene Einheiten einschließlich zerstörter Herkunftsobjekte, Sorted nach UnitId |
| waves | Status/Freigabe/Versuche/nächster eigener Versuch, exakt in Missionswellenfolge; geplante Units bleiben im StartSnapshot |

Eine private Unit besitzt genau `carrierUse`, `condition`, `engineeringUse`, `id`, `location`, `material`,
`movementUse`, `owner`, `transportTiming`, `typeId`, `weaponUse`. Darin bleiben letzte Ziele, Munitionsvorräte,
Readiness/Recovery, Verbrauch und Transfer-/Engineering-Sperren erhalten. WeaponUse ist nach AbilityId,
MovementUse nach Stufen-Tag und System-Modules nach ComponentId sortiert. **Definitionskomponenten und
Fähigkeiten behalten dagegen ihre bestehende Ordered-Priorität** im StartSnapshot bzw. in Stats.
Alle IDs sind gemäß bestehendem Vertrag ASCII; ordinales Sortieren entspricht hier der UTF-8-Ordnung.

Die privaten Records haben ausschließlich feste ASCII-Feldnamen. Deren Werte werden als kanonische Fragmente
mit dem bestehenden ContractJson geschrieben/gelesen. Es gibt keinen zweiten öffentlichen Codec und keinen
allgemeinen JSON-Erweiterungsbereich. Private Objekte prüfen ihre exakte Feldmenge einschließlich Doppelkeys.
Erneutes Schreiben muss bytegleich zur Eingabe sein; Whitespace, andere Zahlenformen oder private falsche
Sortierung werden nicht still repariert. Ordered-Missionsfolgen werden niemals zur Reparatur umsortiert.

`StateIntegrity` prüft Identitäten und tatsächliche Anfangs-/eingetretene Wellenzugehörigkeit, passende
Zustandsmodelle/Slots, Wertebereiche, Rechte- und Bereitschaftsbezüge, Grenzen, RNG/Stream, Cargo/Buchten,
Belegung samt begrenzter Ausnahme sowie Wrack-/Ruinenherkunft. Komplette Systemplattformen gehören ebenfalls
zur Wrackgruppe; einzelne Treads/Slots und Infanterie erzeugen keinen Fahrzeugrest. Das ist Zustandskonsistenz,
kein Rekonstruieren einer erlaubten kompletten Spielhistorie. Auch zeitliche Grenzen sind verbindlich:
Eine volle Runde kann erst nach dem zweiten Sitz abgeschlossen sein; bei aktivem Limit darf keine Running-Partie
nach der letzten vollständigen Runde fortgesetzt werden. Wellen haben höchstens einen tatsächlichen Versuch pro
eigenem Beginn, und ihr Wiederholungsversuch liegt nach dem zuletzt begonnenen eigenen Zug. Eine noch gespeicherte
Recovery muss erst künftig fällig werden; bereits verglichene Readiness.From darf dagegen vergangen bleiben. Eine solche beweist später der Replay gegen echte
CreateMatch-/Apply-Schritte; synthetische Schemafixtures werden nicht als bestandene Spieltests ausgegeben.

### Laden und Projektion

Der interne `StateLoad.Ready` entsteht erst nach Startvalidierung, bekannten äußeren Versionen, Header-/Hash-,
Privatschema- und Kanonprüfung. Unbekannte Engine/Rules ergeben die bestehenden Unsupported-Codes an den
äußeren Versionsfeldern; unbekanntes Format UnsupportedSchemaVersion an canonicalState. Widersprüche,
Privatschemafehler und nichtkanonische Bytes ergeben InvalidValue an canonicalState; ein falscher behaupteter
Hash DigestMismatch an stateHash. Direkte Startfehler behalten ihre vorhandenen StartSnapshot-Pfade.
Laden erzeugt keine Anfangsereignisse, Grenzen, Trigger oder RNG-Ziehung; der spätere Adapter überführt einen
vollständig geprüften gespeicherten Zustand in Created mit leerer initialEvents-Folge.

`StateProjection.Project` bildet nur das freigegebene offene Profil ab, mit externer MatchId und bekanntem Sitz.
Beide Seiten erhalten dieselben offenen Spielinformationen. Nicht anwendbare Eigenschaften (z. B. System-Grund-D,
fehlende GEV/Engineering/Transportfähigkeit) sind NotApplicable, anwendbare bekannte Werte Known. Stats nennen
aktuelles Grund-D/Truppstärke, nominale Typ-/Treadbudgets und verbleibende Feuerzähler/Munition; sie ersetzen keine
Aktionslegalität mit Phase, Leben, Readiness und Hostpause. `Ready` vergleicht ausschließlich den zeitlichen Bezug
zum eigenen Sitz, auch im Gegnerzug/Finished; es erteilt kein Aktionsrecht. Mission, Wellen, Reste und Truppzahlen
werden aus demselben Zustand projiziert. Der ViewHash bindet die kanonische PlayerView mit goblin.view.v1 + LF.
RNG, StateHash, rohe Hostbytes, Uhr und Runtimeepoche gelangen nicht in diese Projektion.

Nachweise: alle 26 Standardmodelle, Roundtrip und Feldabdeckung mit nichtstandardmäßigen privaten Prüfdaten,
RNG-Fortsetzung, Header-/Hash-/Version-/Schema-Gegenfälle, Ownership, eigene Aktivierungsvergleiche und unveränderte
Projektion. Resource-Limits gehören weiterhin an die Host-/Contentgrenze; nur endliche begrenzte Eingaben verwenden.
Die reservierte Enginekennung ist eine Datenbindung dieses internen Bausteins und noch keine Behauptung vollständiger
Engine-/Save-/Replay-/WASM-Konformität. Änderungen am später tatsächlich zugelassenen Privatschema müssen die
Engine-/Rulesversionsbindung beachten; keine parallele Legacy-Repräsentation wird eingeführt.


## Vollständiger erster Beginn (#86)

[Auftrag86](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/86) verbindet die vorhandene unabhängige
Startvalidierung und PCG-Parameterprüfung mit `MatchFactory.CreateMatch`. Sein Ergebnis verwendet die bestehende
StartResult-Union. Erst nach gültigen Startdaten wird der Generator initialisiert; Fehler ergeben StartRejected,
keinen Teilzustand und keine Anfangswirkung. Das ist eine interne tatsächliche Startoperation, noch keine vollständige
IRulesEngine oder Produktregistrierung. Host-/Content-/Clientadapter und übrige Engineoperationen bleiben Folgepakete.

Die Startseite erhält Aktivierung1, der andere Sitz behält Vergleichszähler0. `ActivationBegin.Resolve` setzt Rechte,
verarbeitet zuerst fällige automatische Erholung und dann Geländeerholung nach UnitId. Ammo, historische Transfer-/
Engineeringmarken sowie Readiness-/Recoverybezüge werden nicht zurückgesetzt. Fehlgeschlagene Geländeerholung setzt
den nächsten eigenen Check; Rohziehungen und logische Würfe werden getrennt fortgeführt. Ein bereits begonnener
Zug kann nicht nochmals geöffnet werden. Der äußere Phasen-/Versionswechsel bleibt beim späteren Aufrufer87.

Danach läuft die einmalige Missionskette: erster aktuell passender Trigger in Missionsarrayfolge, seine vollständige
Aktionsfolge und Folgen, danach erneute Auswahl ab Arrayanfang. Once wird vor den Aktionen markiert. Der Zeitkontext
ist nur ein Aufrufwert, kein gespeicherter Latch; verschwundene, noch nicht eingetretene Units gelten nicht als zerstört.
Der Beginnkontext gilt für die gesamte Kette. `BoundaryWork` kann für den späteren Endkontext denselben Mechanismus
verwenden; die EndPhase-/TimeExpired-Ausführung selbst und Rundenlimits liefert87.

Das Wellenfenster hält seine Teilnehmer genau einmal fest. Vorherige Freigabe erlaubt Eintritt jetzt, eine erst während
des Fensters freigegebene Welle wartet mindestens bis zum nächsten eigenen Beginn. Doppelte Freigaben ändern weder
Versuche noch Termin. Die Belegungssuche liefert den ersten vollständigen Kandidatenindex-Vektor in Definitionsfolge;
kein Greedy-Teilbeitritt. Frühere Wellen reservieren Felder, spätere prüfen die inzwischen geänderte Karte. Erst wenn die
ganze Welle passt, entstehen alle Units einschließlich Ladung mit Standardrechten. Andernfalls nächster eigener Versuch,
nach drei tatsächlichen Versuchen Discarded. WaveDiscarded.rule bindet die vorhandene Profile.triggerOrder, ohne neue
Produkt-RuleId zu erfinden. Suche und Eintritt erzeugen keinen Geländewurf.

Die Auswahl ist bereits in der freigegebenen Baseline8ac297c, §4, Absatz „Wellen in Missionsreihenfolge“ festgelegt:
erster vollständiger Kandidatenindex-Vektor; kein Greedy-Fehlversuch bei anderer vollständiger Belegung. Das ist
keine neue Fachentscheidung109. Zur Laufzeit werden keine Kandidatenpermutationen mehr aufgezählt: `WavePlacement`
prüft vollständige bipartite Matchings mit iterativen augmentierenden Wegen. Jeder Präfix behält den ersten Kandidaten,
für den der Rest noch vollständig zuordenbar ist. Die konkrete Zuordnung der Machbarkeitsprüfung entscheidet keinen
Gleichstand. Bei U ausgeschifften Einheiten und E Kandidateneinträgen genügen höchstens E+1 Machbarkeitsprüfungen
mit jeweils O(U·E) Arbeit; kein exponentieller Backtrackingbaum und keine rekursive Aufruftiefe. Große ungültig belegbare
Wellen werden ohne neue Spiel-/Zeitlimits als Pending behandelt; erreichbare vollständige Vektoren bleiben gleich.
Der Testvergleich umfasst alle512 kleinen 3×3-Graphen in zwei Kandidatenordnungen, jeweils mit/ohne belegtem Feld,
gegen eine unabhängige vollständige Referenzsuche. Große Gegenfälle prüfen blockierten letzten Platz, eine echte
Hall-Engstelle trotz ausreichender Gesamtfeldzahl und eine dicht verbundene erfolgreiche Welle.

**Objekte und Belegung beim Eintritt:** Lebende ausgeschiffte Einheiten belegen Felder; dies umfasst jeden einzelnen
lebenden Notaussteiger. Ein EmergencyStack ist nur die vorhandene Belegungsausnahme, kein Ersatz für diese Units:
eine weitere Welle darf dort nicht hinzukommen. Wracks/Ruinen sind nach §4 keine lebenden Einheiten und ersetzen
den Untergrund nicht. Nach DP-12 hindern sie die Bewegung durch Stoppwirkung, verbieten das Feld aber nicht.
Wellenaufstellung ist keine Bewegung; deshalb sind freie passierbare Restefelder als Eintritt erlaubt, ohne zusätzlichen
Verbrauch, Geländewurf oder Entfernen der Reste. Das ist die explizite Anwendung der vorhandenen Regeln, kein neuer
Objekttyp oder Bonus. Gegenfälle prüfen Wrack, Ruine und lebenden Notausstiegsstapel getrennt.


Startaufstellung und laufender Eintritt teilen `PlacementRules.CanStand`. Missionstransitionen haben feste Grundtypen;
die vertrauenswürdige Komposition bindet diese eindeutig über GroundKind, mehrdeutige Kataloge scheitern dort statt an
einem impliziten ID-Gleichstand. Der Startvalidator prüft das verfügbare Zielgelände. Falsches From überspringt nur die
betroffene Aktion mit Index/Grund. Die übrigen Aktionen laufen, Once bleibt verbraucht. Straße, Material und RNG bleiben
bei Nichtbrückenwechseln unverändert. Ein Brückeneinsturz verarbeitet Gelände, ausgeschiffte Umweltverluste, Ladungsfolgen
und versinkende Reste vollständig vor weiterem Trigger/Wellenversuch und Zielprüfung. U15/Skimmer und Ladung eines
lebenden U12 bleiben, verlorener Forge verliert seine Drohnen. System-Ganzverlust setzt EnvironmentLoss, keine fingierten
Slot-X/Tread-Verluste. Kein Wurf, keine neuen Wasserreste oder Materialbelohnung. Effekt-IDs kommen aus dem fortgeführten
Effektzähler, mit geprüfter Addition statt Überlauf-Wraparound.

Die drei normalen Ziele werden erst nach der ganzen Beginnkette ausgewertet: Pending-Reserve zählt nicht, eigener
Totalverlust hat bei Kernzielen Vorrang, beidseitige Vernichtung ergibt Draw. Anfangsereignisse bleiben geordnete
historische GameEvents; keine erfundene PhaseChanged-Vorpartie, kein PlayerEvent/Filter/ViewUpdate bei Version0.
Checkpoint und erste Projektion beziehen sich auf das vollständige Resultat einschließlich initial Finished.

**Publikationsgrenze:** Prepare trägt `boundaryComplete=false`. Serialize, Deserialize und Project lehnen das ab;
nur nach Abschluss aller Folgen und Zielprüfung wird true gesetzt. Ein veröffentlichter Pending-Wellentermin muss
auch vor seinem ersten Versuch künftig sein. Die alten StateFixtures markieren rein technische Schemazustände bewusst
selbst als vollständig; diese sind kein Beweis einer legalen Historie. Kein bestehender produktiver Savebestand wird
konvertiert: die Enginekennung ist weiterhin nur intern gebunden. Geschlossene Felder werden nicht still ergänzt.

**Laden und Grenzen der Prüfbarkeit:** MatchFactory.Deserialize übernimmt nur ein vollständig geprüftes Bild und liefert
Created.initialEvents leer, ohne Beginn/RNG/Trigger erneut auszuführen. Ein eindeutiger unbekannter Formatwert hat Vorrang
vor einem anderen zukünftigen Headersatz; bei bekanntem Format gelten exakte Felder, Kopien, Hash und Privatschema.
Die Ladegrenze fängt gezielte JSON-/Eingabe-/Referenzfehler. Arrayformen werden ausdrücklich geprüft; NullReferenceException,
OverflowException und pauschale InvalidOperationException werden nicht mehr als ungültige Daten versteckt.
Diagnosezähler rawDraws/logicalRolls werden erhalten und auf Wertebeziehungen geprüft, ohne RngStart/Seed nicht gegen eine
vollständige Ziehhistorie bewiesen. Ebenso ist ein gespeicherter Finished-Ausgang hier nicht historisch gegen jede mögliche
Missions-/Limitfolge bewiesen. Der Zustand ist keine Replay-Verifikation; die spätere Record-/Checkpointprüfung bleibt nötig.

Nachweise86: alle Zielarten/Startseiten, Ablehnung, deterministische Anfangsfolge/Version0/RNG, Once-Zeit-/Wellenfenster,
vollständige Belegung, Cargo, drei Versuche, Erholungsreihenfolge und Sperren, gezielte Geländeaktionen, besetzter Einsturz
aller26 Modelle, versinkende Reste und Laden ohne Refire. Zusätzlich Claudes P3-Gegenfälle aus107: Formatpriorität,
Limitabweichung/Cargokapazität/lebende Drohne in verlorener Bucht/Wasserreste mit unabhängig neu berechnetem Hash.


## Phasen, Aktivierungsende und Rundenlimit (#87)

[Auftrag87](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/87) ergänzt `TurnFlow.EndPhase` und
`TurnFlow.TimeExpired` als reine interne Operationen über die bestehenden ApplyResult-/RuleStep-Formen.
Das ist weiterhin kein IRulesEngine-Shell mit unimplementierten Operationsmethoden. Die übrigen Befehle/Abfragen,
produktive Registry/Runtime/Host und öffentliche Updatefilter folgen in ihren eigenen Paketen.

EndPhase ist in jeder der drei gewählten Phasen erlaubt, auch bei ungenutzten Aktionen und ohne GEV-Einheit.
Finished wird vor falschem Akteur und ausgeschlossenem EndPhase ausgewertet (C1-CODE/CT101).
Movement→Fire→Gev erhöht weder sitzeigene Aktivierung noch volle Runden und setzt keine Rechte oder Munition zurück.
Nur der nächste eigene Beginn setzt die zugehörigen Verbrauchsrechte zurück; historische Sperrmarken/Readiness
und verbrauchte Missionsmunition bleiben erhalten. Abgelehnte Aufrufe erzeugen keinen Schritt oder Verbrauch.

TimeExpired verwendet ausschließlich das vorhandene TurnToken=(Sitz,eigene Aktivierung), ohne Phasen- oder Zeitfeld.
CT110: Finished→MatchEnded; bei Running falscher Token→ExpiredTurnToken; danach NoClock→ProfileActionUnsupported.
Ein passender PerActivation-Token schließt jede aktuelle Phase über denselben normalen ganzen Aktivierungsabschluss
ab. Kein Client-EndPhase-Ersatz, kein Durchlaufen künstlicher Zwischenphasen, keine Uhr-/Pause-/Deadlineberechnung
in Rules. Runtime muss den autoritativen Ablaufzeitpunkt später selbst bestimmen. Ein alter Timeout kann weder neue
Seite noch Rechte oder Version fortschreiben. Technische Überläufe werfen ohne Wraparound; der Eingabezustand bleibt
unverändert, es entsteht kein teilweise veröffentlichter Schritt.

**Ein atomarer Abschluss:** End-Kontext → ganze Once-/Gelände-/Folgenkette → ggf. volle Runde zählen → normales Ziel →
noch aktives Limit → nur wenn Running nächster eigener Beginn über `ActivationBegin.Run`. Die volle Runde entsteht
nach dem zweiten Sitz relativ zur ausdrücklich gewählten Startseite, nicht relativ zur Arrayposition. Das Limit greift
vor BeginnN+1: Core/CAD Verteidigersieg, Elimination Draw. Normales Ziel hat Vorrang, ein End-Ereignis darf das Limit
vorher entfernen. Pending-Reserve verzögert weder Sieg noch Limit. Ein terminales Ergebnis öffnet keinen weiteren Beginn
oder Wellenversuch. Beendet erst der nächste Beginn die Partie, ist auch das vollständig Teil desselben akzeptierten
Schritts; davor gibt es keine öffentliche Running-Zwischensicht.

Der bestehende call-lokale `BoundaryWork` wird innerhalb dieses einen Schritts weiterverwendet; er kann einen neutralen,
End- oder Begin-Kontext tragen. Beim nächsten Beginn wird der End-Kontext ausdrücklich verworfen und ein neues einziges
Wellenfenster eröffnet. Keine gespeicherte Zeit-Latch und keine zweite Triggerengine. Die nach einem Teilkontext zuletzt
beobachtete GoalView wird fortgeführt, damit Endverlust und Wiederverstärkung im nächsten Beginn beide historisch korrekt
in den geordneten GameEvents bleiben, auch wenn der Endzustand wieder dieselbe Truppzahl hat.

**Ereignisse und Version:** reine Phasenwechsel beginnen mit einem PhaseChanged; bei Aktivierungswechsel stehen erst
die End-Folgen, dann ein PhaseChanged und die vollständigen Beginn-Folgen. PhaseChanged.After beschreibt den finalen
TurnState, gegebenenfalls bereits Finished im neuen Beginn. Ein terminales altes Ende öffnet keine neue Phase und
erzeugt dort kein zusätzliches PhaseChanged. Rundenlimitfortschritt liefert TurnLimitChanged nur bei noch aktivem Limit,
Ziel-/Endergebnis folgt danach; entfernte Limits werden nicht erneut eingesetzt. Jeder akzeptierte EndPhase-/Timeoutaufruf
erhöht StateVersion genau einmal, einschließlich aller End-/Beginnereignisse und RNG-Ziehungen. Create bleibt Version0.
Die historischen GameEvents sind keine zusätzliche Veröffentlichung eines Zwischenzustands; Project/Serialize erlauben
weiterhin ausschließlich `boundaryComplete=true`. Es gibt keine zusätzlichen Receipt-/Cursor-/Recordschritte in Rules.

Nachweise: beide Startseiten/Arrayreihenfolgen und volle Phasenfolge; Verbrauch/Ammo/Readiness über eigenen und fremden
Beginn; Finished-/Sitz-/Profil-/Tokenpriorität und unveränderte Rejections; passender Timeout in allen drei Phasen;
identische GEV-Ende-/Timeoutfolgen; alle drei Zielarten/Rundenlimits und deren Priorität; Limitentfernung im End-Kontext,
Reserve/Wellenfenster, genaue End-/Begin-Zeitbedingungen, terminaler nächster Beginn, Save/Load-RNG-/Ereignisfortsetzung
und technischer Versionsüberlauf. Diese Fälle sind M1-Regelabläufe, keine Abnahme von Kampf, Runtimeuhr, Replay oder UI.

## Bewegung, nominale Flächen und Sicht (#88)

[Auftrag88](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/88) liefert `MoveRules.Validate`,
`MoveRules.Apply`, `MoveRules.Areas` und `SightRules.Areas` als interne Bausteine mit bestehenden
Vertragsergebnissen. Keine unvollständige IRulesEngine, neuen Wirefelder oder Privatschemafelder.
Waffenreichweiten, LegalActions, vollständige Simulatorbindung und sämtliche anderen Befehle bleiben ihren
Folgepaketen zugeordnet. Dies ist keine vollständige Gameplay-/Session-/UI-/Browserabnahme.

`Traversal` liest den aktuellen Zustand, die gebundene Eintrittskostenmatrix und aktuelle lebende Belegung;
auch eigene oder deaktivierte Einheiten und einzelne Notaussteiger blockieren. Getragene und zerstörte
Einheiten belegen keinen eigenen Kartenplatz. Eine Straße kostet1 nur auf passierbarem Untergrund: sie ist
keine Ersatzbrücke. Straßen heben Untergrundgefahr/-stopp auf, weder Objektstopp noch Sichtblocker.
Wracks/Ruinen stoppen Fahrzeuge, Skimmer und Systeme ohne Zusatzkosten oder Entfernung. Infanterie
verwendet normale Eintrittskosten. Ein bestehender Startstopp verhindert das Herausgehen nicht.
Notaussteiger dürfen ihre Mehrbelegung verlassen; die gespeicherte Mitgliederliste folgt dabei ihren realen
Positionen, der Ursprungsrest bleibt erhalten. Andere lebende Startmitglieder blockieren eine Rückkehr.

Move nimmt ausschließlich den vollständig gewählten nichtleeren Nachbarweg ohne vorangestellten Ursprung
an: kein automatisches Umleiten, Kürzen oder Weitergehen hinter dem ersten zwingenden Stopp. Der reine
Validator und Apply liefern dieselbe Rejection nach C1-CODE, einschließlich unabhängig unzulässigem Ziel
vor Weg-/Budgetfehlern. Erst die ganze bekannte zusammenhängende Kostenfolge erlaubt eine Kostenablehnung.
Bei verbrauchter Bewegungsaktion beschreibt BudgetCase das Aktionsrecht0/1, andernfalls Eintrittskosten
gegen nominales Stufenbudget. Kein garantierter Mindestschritt, keine Mikrobewegungen. Ein akzeptierter Move
verbraucht die eine aktuelle Movement-/Gev-Aktion mit tatsächlichen Kosten; andere Phasenrechte, Munition,
Material, Readiness und Passagierzustände bleiben dabei erhalten. Getragene Einheiten bewegen nicht selbst.

Gefahren stammen aus MOV-REST: gewöhnliche Kettenfahrzeuge (auch U07) in Sumpf/Trümmern, Skimmer
(auch U26) in Wald/Sumpf/Trümmern. Stadt stoppt Skimmer ohne Wurf. Infanterie/Systeme haben keine
Untergrundgefahr. Jede tatsächliche Gefahr erzeugt genau einen logischen W6, 1–2 deaktiviert, 3–6 aktiv;
die Bewegung endet in beiden Fällen. Übereinstimmende Objekt-/Untergrundstopps erzeugen keine zweite
Ziehung. TerrainHazardChecked enthält den echten Eintrittswurf; UnitDisabled erhält die fortgeführte
Effekt-ID und den gebundenen Geländeregelbezug. Erholung frühestens am nächsten eigenen Beginn über
den bestehenden Ursachenpfad; niemals bei Vorschau/Load/Stehen/Verlassen. Der Trägerwurf trifft keine Ladung.

Ereignisfolge: UnitMoved, gegebenenfalls TerrainHazardChecked und UnitDisabled, danach die vollständige
bestehende Once-/Gelände-/Folgenkette im neutralen Kontext und normale Zielprüfung. Kein Begin-/End-Latch
und kein neues Wellenfenster. Erst danach boundaryComplete=true und exakt ein Versionsschritt; Rejections
wirken auf keinen Zähler/RNG/Zustand. Geprüfte Überläufe werfen technisch ohne Teilpublikation.

Die reine Movement-Area verwendet ausdrücklich die angefragte Stufe und das nominale Typ-/Treadbudget,
auch im Gegnerzug, nach Verbrauch, bei Disabled oder Finished. Das verleiht keine Aktionsrechte.
NoMove/immobile Treads liefern leere Felder; unerlaubte GEV-Stufe ist ProfileActionUnsupported erst nach
zulässiger lebender eigener MapCell-Referenz. Belegung/Kosten/Stopps gelten weiter. Ein gemeinsamer
C1-PATH-Dijkstra liefert alle erreichbaren Nichtursprungsfelder; keine neue Suche je Zielfeld. Reihenfolge
der Felder (r,q), je Feld ein Weg nach (Kosten,lexikographischer Nachbarindexfolge). Risiken zeigen nur die
deaktivierenden Würfelergebnisse1–2, keinen zukünftigen Würfel. Eine andere legale manuelle Route bleibt zulässig.

SightRules verwendet denselben exakten Supercover wie C1-GEOM: aktuelle Terrain.BlocksLos, lebende
Gebäude einschließlich Disabled sowie Ruinen blockieren Zwischenfelder. Mobile Truppen und Fahrzeugwracks
nicht; Straßen heben Blocker nicht auf. Start/Ziel allein blockieren nicht, auch beide Randnachbarn zählen.
Die reine Sicht-Area liefert (r,q)-geordnete Felder für einen lebenden eigenen anwendbaren Ursprung, ohne
Phasen-/Verbrauchs-/Terminalitätssperre. Eigene Bordinfanterie nutzt das Feld ihres lebenden Trägers,
auch bei dessen Disabled; getragene Drohnen haben keinen Ursprung. Geometrie verleiht kein Bordfeuer,
Beobachtungs- oder sonstiges Aktionsrecht. Der technische IsClear-Baustein verlangt echte Kartenendpunkte.

Nachweise: alle26 Typen ×12 Grundgelände ×Straße ja/nein als unabhängige Kosten-/Gefahrenmatrix;
alle W6-Folgen, freie manuelle Route, C1-CODE-Mehrfehler, GEV separat und auch ohne Hauptbewegung,
Treadbänder, Rechte beider Sitze, Save/Load bis zur echten Erholung, Objekt-/Untergrundstopps,
Notausstiegsbelegung, nominale Areas und konkrete Validate-Gleichheit; Sichtblocker/Endpunkte/Kanten/Bordursprünge.
Die erweiterte Mehrzielsuchfunktion wird zusätzlich gegen unabhängige exhaustive Kleinpfade verglichen.

## Direkter Fahrzeugbeschuss (#120)

`Combat.DirectFire` prüft in der Feuerphase einen Einzelschuss mit einer unbegrenzt versorgten
Direktwaffe auf ein gegnerisches Fahrzeug ohne Ladung. Die Referenzmission verwendet U03, U05,
U06, U10 und U11. Die Vorschau liest Reichweite, Sicht und Deckung aus dem gebundenen Zustand.
Stadt und Ruine stapeln sich nicht. Die Ausführung verwendet dieselbe Prüfung und gibt das
Feuerrecht auch bei automatischem NE aus. Nur Tabellenwürfe verändern den Zufallszustand.

Der interne Baustein setzt dieses Waffen- und Schadensmodell voraus. Andere Waffen- und Deckungsmodelle werden mit `ProfileActionUnsupported` abgewiesen. Der allgemeine Attack-Dispatcher, kombinierte Angriffe und
Sonderfälle bleiben in #89. Die Tests unter `Combat` decken die Tabelle aus R-DMG-001,
Ablehnungen, Deaktivierung, Erholung, Wrack und das bestehende Eliminationsziel ab.

## First Contact (#122)

`FirstContactRules` verbindet die vorhandenen Rules-Operationen hinter `IRulesEngine`
mit einer vertrauenswürdigen `StartRulesBinding`. Der Missionsablauf verwendet
`Move`, direkte Einzelschüsse regulärer Fahrzeuge und `EndPhase`. Trefferfolgen
und Elimination laufen über dieselbe Missionskette wie in den Einzelbausteinen.
Spezialfeuer und weitere Angriffsformen bleiben #89 zugeordnet.

`LegalActions` bietet mit `AtomicAndValidateCombinations` je erreichbarem Feld
einen legalen Bewegungsvorschlag und je gültiger Paarung einen Einzelschuss an.
Ohne Einheitenfilter enthält die Liste auch `EndPhase`. Konkrete andere Wege
lassen sich über `ValidateMove` prüfen. Sicht, Waffenreichweite und nominale
Bewegungsflächen bleiben geometrische Abfragen. Die eigentliche Angriffsprüfung
bestimmt Feuerrecht, Sicht, Reichweite und Quote über denselben Pfad wie Apply.

Die Rules-Fixtures prüfen beide Sieger, die sofortige Sperre weiterer Aktionen
nach Elimination, unveränderte Zustandsbilder nach Vorschau und Ablehnung sowie
Ereignisse, Wurfzähler und Zustandshash bei zweimaliger Wiedergabe. Die
Produktmission und ihr vollständiger Referenzlauf werden über #121 gebunden.

Die öffentliche Komposition von Rules und Content für den Host folgt mit #123.
