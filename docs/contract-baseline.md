# CONTRACT-1 · Baseline-Kandidat und fachliche Entscheidungen

Stand: 2026-12-08. Auftrag: [Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17).
**Ausarbeitungsstand C1-DRAFT-1; keine produktive Vertragsbaseline.**
Die Ausarbeitung ist beauftragt. Fachliche Zustimmung, unabhängiges Review und Konformitätsnachweise haben eigene Status.
Dieser Kandidat enthält konkrete Vorschläge; er erhebt Alt-Ist nicht durch Aufnahme zum Soll.

## 1. Grundlage und Abnahmegrenze

- Integrationsbasis nach Synchronisierung: `48432c0bbdbd5f81eb1136ec81c754163fd83b94`, einschließlich BOOT-0 und SPEC-B-Korrektur.
- TRN/OBJ: [SPEC-A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/5), Ist-Kandidaten.
- MOV/TER/LOS: [SPEC-B](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/9); Korrektur-PR
  [#16](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/16) integriert, die drei beanstandeten Stellen im Diff nachgeprüft.
- FIR/DMG: [SPEC-C](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/15), Entwurf auf
  `claude/spec-fir-dmg` @ `aa1db9bf4ce9d85d975a57f5b3ebee52156a34a8`:
  [FIR](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/aa1db9bf4ce9d85d975a57f5b3ebee52156a34a8/docs/spec/fir.md),
  [DMG](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/aa1db9bf4ce9d85d975a57f5b3ebee52156a34a8/docs/spec/dmg.md).
  Noch keine fachlich abgenommene/in diese Basis integrierte Spezifikation.
- Minimale UNT/WPN und verbindliche Profilzusammensetzung fehlen. VIS/Erinnerung und Uhrpolicies sind offen.
- Originalquellen: ausschließlich lesend bei `ce3f599fe294bd865315a2cfc7d3529e8e597b8c`.

Ein Merge dieses Dokuments akzeptiert den dokumentierten Entwurf, solange keine ausdrückliche fachliche Freigabe mit
Umfang/Commit hinzukommt. `Goblin.Contracts` bleibt bis zur fachlichen Ableitung typfrei. TEST-1/RULES-1 starten nicht
allein wegen dieses Kandidaten oder einer verfügbaren Fake-Implementierung.

Für eine produktive Baseline muss eine Freigabe benennen: Commit, ContractVersion, Profil und Regelrevisionen, gewählte
Alternativen der folgenden Tabelle, tatsächlich enthaltene APIs und Prüffälle sowie verbleibende ausdrücklich ausgeschlossene
Funktionen. Ein unaufgelöster Einwand im enthaltenen Umfang verhindert den Freeze; ein späteres Feature außerhalb dieses
Umfangs nicht. Keine pauschale Pflicht, vor dem ersten Kern das gesamte Katalogregelwerk zu spezifizieren.

## 2. Erster Kern: Empfehlungen zur fachlichen Auswahl

Alle Einträge dieser Tabelle sind **Vorschläge mit offener fachlicher Freigabe**. Auswahl je ID im Issue genügt;
abweichende Festlegungen werden mit Begründung aufgenommen. Es ist kein neuer Auftrag für die bereits beauftragte
Ausarbeitung nötig. Offene Spielentscheidungen werden dadurch aber nicht automatisch beantwortet.

| ID | Empfehlung für den ersten Kern | Alternative und Auswirkung | Fachliche Grundlage / API-Folge |
|---|---|---|---|
| C1-TRN | Zwei Sitze, beide Bewegung → Feuer → GEV. Startseite explizit in den Startdaten. Angezeigte Runde zählt ein Seitenpaar; eine eigene Aktivierungsnummer zählt jeden Seitenzug. | Klassischer Feindblock: andere Aktivierungs-/Feuerbudgets; eigene Profilversion erforderlich. | R-TRN-001, R-TRN-002, R-TRN-005, R-TRN-009; Phase, aktive Seite, Aktivierung und Runde getrennt, keine `player`-Sonderrolle im Protokoll. |
| C1-END | `EndPhase` darf verbliebene Aktionen auslassen. Automatisches Weiterschalten ist Client-/Agentenentscheidung über denselben Befehl. | Verpflichtende Restaktionen: EndPhase-Ablehnung und andere KI-/Timeout-Fallbacks. | R-TRN-006, R-TRN-007; Rechtslage aus Rules, kein UI-Nachbau. |
| C1-GEV | Zulassung und Erst-/Zweitbudget ausdrücklich in der Einheitendefinition bzw. im Profil; dieselben Regeln für beide Sitze. Kein Ableiten aus ID oder Grafik. | Festes Zusatzbudget 2 für ein bewusst gewähltes Profil; ebenso möglich, aber nicht mit Katalogwerten vermischen. | R-MOV-007, R-MOV-008, offenes UNT/WPN; `gev`-Kostenmodus verleiht keine Zweitbewegung. Zahlen erst nach Fachprüfung übernehmen. |
| C1-DISABLED | Standardfahrzeug setzt die nächste eigene Aktivierung aus; erneutes D zerstört es. Infanterie-Schadensfolge separat aus SPEC-C. | Andere Erholungsdauer/-wirkung benötigt eigene Regelentscheidung und Orakel. | R-TRN-003; keine Übertragung auf Systemeinheiten ohne deren Spezifikation. |
| C1-OBJ | Kernziel als erste Mission: genau ein markierter Zielkern; angreifende Seite gewinnt bei zerstörtem Kern und eigener überlebender Streitmacht, verliert bei eigener Auslöschung. Bei beidem gleichzeitig geht die eigene Niederlage vor. Die Gegenseite erhält das dazu passende Missionsziel. | Symmetrisches Vernichtungsziel mit explizitem Unentschieden ist als zweite Profil-/Zielauswahl möglich; Eskorte/Wellen/Deadline folgen separat. | R-OBJ-001, R-OBJ-003, R-OBJ-005, R-OBJ-006; kein generischer Sieg nur aufgrund des Namens `player`. Kernzahl/Startaufstellung beim Laden validieren. |
| C1-TER | Im ersten Profil nur die bewusst ausgewählten statischen Geländetypen mit expliziten Daten. Keine Übernahme der Zahlenliste ohne Prüfung. Fehlender Eintrag kann nur durch eine ausdrücklich deklarierte Grundgelände-Regel erklärt werden; unbekannte IDs sind Fehler. | Stille Legacy-Defaults erschweren Editorvalidierung und Replays; dynamisches Gelände benötigt Übergangsregeln. | R-TER-001, R-TER-002, R-TER-005, R-TER-006; Contentprüfung unterscheidet fehlenden Zelleintrag von unbekanntem Typ. |
| C1-LOS | Strenges Supercover; nur Zwischenfelder als Gelände-Sichtblocker. | Pixelmodell hat reproduzierbare Richtungs-/Grenzfälle; gewünschte Alt-Replays benötigen genau die zugehörige Regelversion. | R-LOS-001, R-LOS-002, R-LOS-003; keine Zeichnungs-/Pixelkoordinaten als Rules-Eingabe. |
| C1-COORD | Ganzzahlige axiale Koordinaten für Contracts. Offsetdaten nur beim Import/Export umrechnen; Form/Menge gültiger Kartenfelder explizit. | Offset auch öffentlich spart Umrechnung, bindet APIs aber an dessen Paritätskonvention. | MOV-D1/O-8; int32-Koordinaten, keine implizite Rechteckannahme im axialen Raum. |
| C1-PATH | `Move(unit, destination)`; Rules bestimmt einen billigsten Pfad, Ausgabe enthält den tatsächlich genommenen Pfad. Lebende nicht eingeschiffte Einheiten blockieren Zwischen- und Zielfeld; Rammen/Transport bleiben eigene Regeln. | Pfad als Absicht oder Durchziehen eigener Einheiten ist möglich, benötigt aber zusätzliche Legalitäts-/Belegungsregeln. | R-MOV-004, R-MOV-005; deterministische Auswahl unten, spätere Kollisions-/Triggerregeln dürfen den Pfad nicht aus bloßer Zieldistanz erraten. |
| C1-FIRE | Zunächst generisches direktes `Fire(unit,target)` für Standardfahrzeug/Infanterie; Zulässigkeit, CRT, Ergebnis und Ereignisfolge aus SPEC-C ableiten. | Mehrfachwaffen, Beobachter und Systemziele benötigen zusätzliche, ausdrücklich versionierte Befehle. | FIR/DMG noch nicht fachlich abgenommen, UNT/WPN fehlen; aktuell keine bestätigten Schadenswerte, CRT-Solltabelle oder endgültigen Eventfelder. |
| C1-GOAL-CHECK | Nach jedem akzeptierten atomaren Regelschritt dessen gesamte Regelwirkung auflösen, danach Ziele einmal auf dem entstandenen Zustand prüfen. Ereignisse in genau dieser Reihenfolge ausgeben. | Verzögerung bis Zugende ändert Spielverhalten und muss als solche freigegeben werden. | R-OBJ-002, R-OBJ-004, R-OBJ-010; gilt auch für künftig beauftragte Schadenswege, ohne sie jetzt zu implementieren. |
| C1-VIS | Für die erste ausführbare Regel-/Vertragsbaseline ein ausdrücklich offenes Informationsprofil: beide Sitze kennen die ganze Karte und alle Einheiten. Das langfristige Sicht-/Tarnungsziel bleibt bestehen. | Sofort FULL-Sicht/Erinnerung: zuerst VIS, erlaubte Abfragen und sichtbasierte Simulation spezifizieren; keine implizite Kürzung vornehmen. | O-2/O-3 und R-LOS-005, R-LOS-007; erhebliche Umfangsentscheidung. Ohne Zustimmung bleibt PlayerView/Simulator-Freeze offen. |
| C1-CLOCK | Erste Standalonebaseline ohne Spieluhr; KI-Rechenbudget getrennt. Zeitgesteuerter Multiplayer bleibt vorbereitet, aber kein automatisch zulässiger Timeout-Zug. | Uhr sofort: B-4/O-4 einschließlich Zeitkonto, Phasen, Timeout-Folge und Disconnect verbindlich festlegen. | B-3/B-4/O-4; Uhrpolicy im Startsnapshot, nicht im Client verstecken. |
| C1-RNG | RNG ausschließlich in Rules, mit benanntem Algorithmus und Referenzvektoren. Den dokumentierten Alt-LCG zunächst als Vergleichskandidaten prüfen; Produktwahl ausdrücklich treffen. | Ein anderer geprüfter Generator vermeidet Alt-LCG-Schwächen; Referenzvektoren, Replayversion und Orakelzuordnung ändern sich. | Alt-CORE `nextRoll`; dessen Würfelparität alterniert. RNG-Verbrauch/CRT-Soll aus SPEC-C fehlt; kein Qualitäts- oder Altspielparitätsnachweis allein durch gleiche Seeds. |

Das empfohlene Anfangsprofil ist damit eine **bewusste, noch zu bestätigende Teilmenge**, kein Ersatz des Produktumfangs.
Browser-Editor, Mensch–KI, KI–KI, spätere Sicht-/Katalogerweiterungen und späterer Server bleiben Projektziele.
Assets, Namen und alte Spielregeltexte werden durch diese Auswahl nicht zur Übernahme freigegeben.

## 3. Abhängigkeit der Vertragsfamilien

| Familie | Jetzt konkretisierbar | Vor fachlichem/API-Freeze erforderlich |
|---|---|---|
| IF-01 IDs/Startdaten | Identität, Versionen, Eigentum an Daten, geschlossener Snapshot | C1-COORD/TER/GEV, minimale UNT/WPN und Profilzusammensetzung; typisierte Definitionen/Trigger nicht erraten |
| IF-02 Befehle/Events/Sicht | Getrennte Client-/Systembefehle und öffentliche/autoritative Daten | C1-TRN/END/OBJ/FIRE/GOAL-CHECK/VIS, geprüfte SPEC-C-Felder; geschlossene Varianten ohne `object`-Payload |
| IF-03 Rules/Projektion | Unveränderter Vorzustand, atomarer Schritt, Ablehnung ohne RNG-Verbrauch | Freigegebene Regeln, zulässige Projektionsfelder und deterministische Reihenfolgen |
| IF-04 Session/Query | Nachfolgende Version-/Cursor-/Retry-/Abbruchsemantik | Konkrete Wire-Varianten und C1-VIS; Limits aus expliziter Hostkonfiguration |
| IF-05 Agent | Kooperative Schritte, Planbindung, Prüfung jedes übernommenen Befehls | C1-END und freigegebene Fallbacks/Budgets; kein erfundener legaler Zug |
| IF-06 Simulation | Eigenes sichtbasiertes Modell, eigener Suchseed | C1-VIS/O-3, Zufallsübergänge und zulässige Annahmen; keine echte RNG-Zukunft |
| IF-07 Content/Replay | Versions-/Digestprüfung und geschlossene Eingaben | Effektive Definitionen, Mission/Profil, Kanonisierungs- und Orakelabnahme |
| IF-08 Uhr | Hostzuständigkeit, monotone Zeit, serielle Annahme | Bei Uhrbetrieb C1-CLOCK/O-4; ohne Uhr kein Timeout-Soll erfinden |

Die technischen Festlegungen unten gehören zum ausgearbeiteten **Entwurf**, nicht zu einem selbst erteilten Release.
Eine Freigabe eines Teilumfangs darf ausschließlich die tatsächlich erfüllten Abhängigkeiten einschließen.

## 4. Vorgeschlagene Daten- und Ereignisformen

Diese Tabelle konkretisiert die spätere C#-Ableitung. Sie ist **kein bereits kompilierter oder freigegebener Typensatz**.
Fachlich offene Felder sind benannt statt durch beliebiges JSON, Vererbung mit unbekannten Payloads oder eine zweite
Regelimplementierung in einem Fake ersetzt. Ein Codebaseline-PR muss die gewählten Formen exakt und serialisierbar abbilden.

| Form | Inhalt des Kandidaten | Noch benötigte fachliche Ableitung |
|---|---|---|
| `UnitDefinition` | Typ-ID, expliziter Kostenmodus, Erst-/Zweitbudget und Zulassung, Waffenreferenz, Verteidigung, Ausgangs-HP, Schadensklasse | minimale UNT; keine Erkennung der Infanteriewirkung aus Anzeigename/Grafik oder zufälliger Instanz-ID |
| `WeaponDefinition` | Waffen-ID, Angriff, Reichweite; im ersten Profil genau eine generische Direktfeuerfähigkeit pro dazu berechtigter Einheit | WPN/FIR; Werte und Einheiten mit keinem Feuer ausdrücklich definieren, keine Multislot-/Artilleriebehauptung |
| `TerrainDefinition` | Terrain-ID, Kosten je zugelassener Bewegungsart, Deckung, LOS-Blocker; Unpassierbarkeit explizit | freigegebene TER-Liste/-Werte, keine Float-Infinity im Wireformat |
| `RuleProfile` | Profil-ID/Revision, enthaltene freigegebene Regel-IDs, Phasenfolge, Ziel-/LOS-/Bewegungs-/RNG-/Uhrpolicies | Auswahl aus Abschnitt 2; unbekannte Kombinationen vor Matchbeginn abweisen |
| `MissionDefinition` | gültige Hexfelder/Terrainbelegung, Sitze/Startseite, Anfangseinheiten mit eindeutigen IDs/Positionen, sitzbezogene Ziele | C1-COORD/OBJ/TER, zulässige Aufstellungen/Kernzahl; kein beliebiger Skripttext |
| `StartSnapshot` | normalisierte Mission plus effektive Definitionen/Profil, Schema-/Rulesversion und Digest; Seed/RNG-Kennung eindeutig im MatchRecord gebunden | geschlossenes Schema nach UNT/WPN/Profil; kein aktueller Katalog als zusätzliche Pflichtquelle |
| `UnitState` | host-interne Instanz-ID/Typreferenz, Besitzer, Position, HP/Deaktivierung/Erholung, verbrauchte Aktionen | Wirkung der jeweiligen Felder nach TRN/MOV/FIR/DMG; nicht ungefiltert als View wiederverwenden |
| `PlayerView` | Match/Sitz, öffentliche Version/Phase/aktive Seite/Runde/Aktivierung/Status, erlaubte Karten-/Einheiten-/Zielfakten | C1-VIS; auch Metadaten und ausgelassene Felder auf Lecks prüfen; keine Gleichsetzung unbekannt mit 0 |
| `Command` | geschlossene Varianten `Move(UnitId, Destination)`, `Fire(UnitId, TargetId)`, `EndPhase` für das ausgewählte erste Profil | C1-END/PATH/FIRE; nicht jedes Alt-Probe-Profil unterstützt jeden Befehl |
| `SystemCommand` | eigene host-interne Variantenfamilie; bei freigegebenem Uhrprofil z. B. `TimeExpired(SeatId, TurnToken)` | C1-CLOCK/O-4; im uhrlosen Profil keine Timeoutwirkung; nicht im Client-Commanddecoder akzeptieren |
| `GameEvent` | geordnete geschlossene Varianten für UnitMoved, ShotResolved, UnitRecovered, PhaseChanged, MatchEnded | siehe folgende Tabelle; GameEvent kann host-interne Fakten tragen, ist kein automatisches Wire-Event |
| `PlayerEvent` | ausschließlich die erlaubte, typisierte Projektion der für den Sitz freigegebenen GameEvent-Fakten | C1-VIS/O-2; gleicher Typname allein garantiert keinen Sichtfilter |
| `Rejection` | stabiler Code, optionale freigegebene RuleRef, ausschließlich typisierte zulässige Details | konkrete Fehlerpriorität aus den gewählten Regeln; interne Diagnose ist keine beliebige öffentliche Datenlast |
| `CommandEnvelope` | MatchId, gebundener SeatId, ClientSeq, ExpectedStateVersion, Command | Serialisierung/Versionen/Idempotenz gemäß Abschnitt 5 |
| `SubmitReceipt` | Seq/Requestbindung, Accepted oder fachliche Ablehnung/Stale, zugehörige Version/Cursor und erlaubter Code | keine neue PlayerView; Conflict/OutOfOrder getrennt, kein Zurücksetzen durch alten Retry |
| `QueryEnvelope/Result` | Match/Sitz/StateVersion und geschlossene Query; Ergebnis mit Bezugsstand/ViewHash oder StaleQuery/Rejected | LegalActions und Vorschauen getrennt; fachliche Zulässigkeit/öffentliche Felder konkretisieren |
| `Subscription` | atomarer Anfangssnapshot oder Wiederholung ab Cursor, danach geordneter Strom; explizites Ende/Resync und Dispose | endliche Hostlimits, keine stille Drop-/Disconnect-Regel |

| Ereignis | Vorgeschlagener Mindestinhalt | Abgrenzung |
|---|---|---|
| UnitMoved | Einheit, vorheriges/tatsächliches Zielfeld, tatsächlich genommener Pfad, Phase | Verdeckte Zwischeninformationen nur nach erlaubter PlayerEvent-Projektion ausgeben. |
| ShotResolved | Angreifer/Ziel, RNG-Würfelindex, Quotenband/Ergebnis, wirksame HP-/Statusänderung | Feldmenge/RNG-Ziehverbrauch aus SPEC-C; interne RNG-Zukunft gehört nicht hinein. |
| UnitRecovered | Einheit und wirksame Aktivierung | Kein unklarer `+1/+2`-Zugoffset als öffentliche Erholungsregel. |
| PhaseChanged | vorherige/nächste Phase, aktive Seite, Runde, Aktivierung | Eine Phasenautomatik erzeugt keine zweite unabhängige Regelimplementierung. |
| MatchEnded | eindeutiges terminales Ergebnis und freigegebener Ziel-/Grundbezug | Kein `false`/`null`, das je nach Empfänger verschiedene Ergebnisse bedeutet. |

Contentvalidierung liefert vor Matchbeginn benannte Fehler für ungültige Starts/IDs/Versionen; unerwartete technische
Fehler sind davon getrennt. `CreateMatch` muss ungültige Starts ebenfalls definiert ablehnen, auch wenn ein Aufrufer den
Loader umgeht. Die endgültige Ergebnis-/Fehlerunion gehört zum selben Baseline-Review wie die oben genannten Formen.

Bewusst noch nicht vorgezogen: konkrete Trigger-DSL, sämtliche Waffenslots/Systemziele, Trainingsformate, Transport-
Authentifizierung, UI-Typen und Fakes. Ein erstmalig nicht benötigtes Modul bekommt dadurch kein Leerprojekt.

## 5. Technische Festlegungen des Kandidaten

### Identität, Versionen und Datenbesitz

- IDs sind getrennte Werttypen, keine austauschbaren Strings. Für Regel-/Content-IDs gilt
  `[A-Za-z0-9][A-Za-z0-9._:-]{0,95}`, Vergleich ordinal und groß-/kleinschreibungsabhängig.
  Match-/Strom-Epochen sind nichtleere UUIDs. Keine lokalen Pfade oder lokalisierten Anzeigenamen als Identität.
- Zustandsversion, ClientSeq, Cursorposition und Aktivierungsnummer sind getrennte nichtnegative uint64-Werte.
  Auf JSON/Wire als Dezimalstrings ohne führende Nullen, damit JavaScript sie nicht oberhalb 2^53 rundet.
  Erster ClientSeq-Wert ist 1; Zustandsversion und Cursorposition beginnen bei 0. Überlauf ist ein technischer Fehler,
  keine Rücksetzung auf 0 und keine neue Partie durch Zufall.
- Öffentlicher Cursor: `StreamEpoch + Position`, an Match und berechtigten Sitz gebunden. Er ist keine Regelversion.
  Andere Epoche, fremder Sitz, zukünftige Position oder zu alter Cursor führen zu ausdrücklichem Resync.
- `MatchState` bleibt abstrakt und host-intern; Rules besitzt die Repräsentation einschließlich RNG.
  Die gemeinsame Zusammenfassung enthält Version/Status/aktive Seite/Phase, keine auslesbare generische Datenlast.
  Ein Fake darf eine andere interne Form haben. Frühere Zustände und zurückgegebene Snapshots bleiben unverändert.
- Öffentliche Records und Sammlungen besitzen unveränderliche Werte bzw. eigene Kopien. `IReadOnlyList` über einer
  nachträglich veränderten Fremdliste und `ReadOnlyMemory` über fremd beschreibbaren Bytes reichen nicht als Garantie.
- Ergebnisse unterscheiden laufend, Sieg/Niederlage und Unentschieden ausdrücklich. Ein leeres Gewinnerfeld wird nicht
  abhängig vom Aufrufer als laufend oder als Unentschieden interpretiert. Ziele/Ergebnispriorität bleiben C1-OBJ.

### Session, Wiederaufnahme und Idempotenz

`IGameSession` gehört zu einem vom Host gebundenen Sitz und dessen Berechtigung. `Join` prüft die ContractVersion und
liefert die Bindung; ein mitgeschicktes SeatId allein autorisiert weder Submit noch Query. Ein lesender Beobachter kann
eine erlaubte Sicht erhalten, besitzt damit aber kein Befehlsrecht. Netzwerk-Authentifizierung bleibt Transportaufgabe.

1. `Subscribe` ohne brauchbaren Cursor erzeugt atomar einen sitzgefilterten Snapshot mit Cursor C und meldet anschließend
   alle Updates nach C. Aufnahme/Pufferung und Snapshot besitzen denselben Schnitt. Ein dazwischen akzeptierter Befehl
   darf weder fehlen noch doppelt wirksam werden. Mit gültigem Cursor wird nach ihm wiederholt.
2. Der Host hat explizite endliche Grenzen für Wiederholungsfenster und Abonnentenpuffer; keine ungemessene Zahl wird als
   Spielregel festgelegt. Bei zu altem Cursor/neuer Epoche gibt es Snapshot-Resync. Bei Pufferüberlauf endet das Abonnement
   ausdrücklich mit Resync-Bedarf, statt unbemerkt Updates wegzulassen. Abbruch/Dispose entfernt die Anmeldung.
3. Ein akzeptierter atomarer Regelschritt erhöht StateVersion genau um 1, auch wenn er mehrere Ereignisse enthält.
   Ablehnungen/Abfragen ändern StateVersion und RNG nicht. Dauerhafte Sitz-/Statusmeldungen können den Cursor erhöhen,
   ohne die Regelversion zu ändern. Flüchtige Uhrsamples verändern weder Cursor noch Regelversion.
4. Der Kandidat kann im offenen Informationsprofil den Versionsfortschritt öffentlich ausgeben. Bei verdeckten Regeln
   ist noch zu prüfen, ob schon Update-Anzahl oder Versionszähler unzulässige Information liefern. Leere Eventlisten
   allein lösen dieses Problem nicht. Eine solche VIS-Baseline ist mit diesem Entwurf nicht freigegeben.
5. Idempotenzschlüssel ist `(MatchId, SeatId, ClientSeq)`. Derselbe Schlüssel und derselbe kanonische Request einschließlich
   ExpectedStateVersion liefern das ursprüngliche Ergebnis; diese Prüfung erfolgt **vor** einer neuen Stale-Prüfung.
   Anderer Request bei demselben Schlüssel liefert Conflict, keine zweite Wirkung.
6. Für erstmalige autorisierte, syntaktisch gültige Requests gilt die nächste Sequenznummer. Größere Lücken werden
   als OutOfOrder mit erlaubter Fortsetzungsinformation abgelehnt. Accepted/Rejected/Stale werden als Receipt gespeichert
   und verbrauchen jeweils eine Sequenznummer; Conflict, OutOfOrder und ungültige/unautorisierte Frames nicht.
   Nach Stale benötigt ein korrigierter Request eine neue Seq; ein Retry verändert seinen alten Request nicht.
7. Receipts bleiben für die Lebensdauer der gespeicherten Partie einschließlich Wiederverbindungen erhalten. Ein Host
   darf ältere Receipts auslagern, aber dieselbe Seq nicht erneut ausführen. Nach dokumentiertem Verlust/Ablauf eines
   gespeicherten Matchs gibt es MatchUnavailable; keine neue Partie unter derselben Identität. Persistenzimplementierung
   ist RUNTIME-/Serverarbeit. Ein lokaler Prozessneustart ist ohne beauftragte Persistenz kein stilles Resume-Versprechen.
8. Atomarer Commit umfasst Zustand, geordnete dauerhafte Updates und Receipt. Erst danach wird Accepted bestätigt.
   Verlorene Antwort erzeugt beim unveränderten Retry keine neue Wirkung. Abbruch vor Commit kann ohne Wirkung enden;
   Abbruch/Verbindungsverlust nach Commit rollt nichts zurück. Bei unklarer Antwort mit derselben Seq wiederholen.

Ein Submit-Receipt bestätigt ein bestimmtes Ergebnis samt zugehöriger Version, ist aber keine neue PlayerView.
Insbesondere darf der Receipt eines alten erfolgreichen Retries eine inzwischen neuere Sicht nicht zurücksetzen.
Die Sicht wird über Snapshot und geordneten Update-Strom fortgeschrieben; doppelt empfangene Updates werden anhand
ihres sitzgebundenen Cursors nicht noch einmal angewandt. Queryantworten gelten nur für ihren angegebenen Bezugsstand.

### Abfragen, Projektion und Fehler

- `QueryAsync` bleibt der Clientpfad für Areas/LegalActions. Query und Antwort sind an StateVersion gebunden.
  Nach zwischenzeitlichem Fortschritt gibt es StaleQuery, keine als aktuell bezeichnete Antwort auf alte Daten.
  Clientcache höchstens für denselben Sitz, dieselbe Sicht, dieselbe Version und denselben Queryinhalt verwenden.
- Abfragen verändern weder Zustand, RNG, Cursor, ClientSeq noch Receipts. Keine Eintragung als Spielbefehl ins Replay.
  Abfragen während/nach der Partie oder außerhalb eigener Aktivierung werden ausdrücklich nach Profil beantwortet.
- Legale Aktionsangebote sind von Bereichs-/Treffer-Vorschauen getrennte Varianten. Ein Vorschauwert ist keine Zusage,
  dass ein Befehl legal ist. Nur sichtbare eigene Einheiten dürfen über ihren Sitz abgefragt werden. Die Zulässigkeit
  von Vorschauen außerhalb eigener Aktivierung bleibt eine fachliche Auswahl; kein Frameworkdefault entscheidet sie.
- Autoritative GameEvents werden mit Vorher-/Nachher-Kontext in PlayerEvents übersetzt. PlayerView/PlayerEvents,
  Queryantworten, Agenteneingaben und öffentliche Fehler enthalten weder MatchState, echten RNG-Zustand noch StateHash.
  Sichtfilterung erfasst auch indirekte Lecks durch erreichbare Felder/LegalActions. C1-VIS/O-2 sind deshalb echte Grenzen.
- Fachliche Ablehnung ist ein stabiler Code mit zulässiger RuleRef; unbekannte/unsichtbare fremde Ziele dürfen nicht
  allein durch verschiedene öffentliche Fehler aufgedeckt werden. Interne Diagnosen bleiben host-intern.
  Technische Fehler sind keine alternative Schadens-/Zugregel und werden nicht als fachlich abgelehnter Zug umetikettiert.
- Initial exakt passende ContractVersion; kein stilles Minor-/Patch-Downgrade. Unbekannte Wire-Varianten/-Felder,
  nicht unterstützte Profile oder Versionen werden definiert vor Ausführung abgelehnt. Zulässige Erweiterungen brauchen
  eine explizite Kompatibilitätsmatrix. Start-/Replayversion, RuleVersion und ContractVersion sind getrennt.

### Replay, Kanonisierung und Zufall

- Ein Replay besitzt normalisierte Mission, Aufstellung, effektive Definitionen/Profil, Regeln-/Formatversion, RNG-Kennung
  und Seed sowie geordnete akzeptierte Client-/Systembefehle. MissionId oder Hash allein ersetzen diese Daten nicht.
  Nicht spielwirksame Anzeigen/Assets sind nicht stillschweigend RNG-/Regelinput. Kein Zugriff auf den aktuellen Katalog
  als fehlender Teil der alten Startdaten und kein automatisches Wiederbeleben historischer Engines.
- Hostzeit ist Diagnose, kein Replayeingang. Timeouts werden nur als freigegebene Systemursache aufgezeichnet. Export
  von Host-Replaydaten ist nicht die Spielersicht; bei verdeckter Information braucht die Herausgabe eigene Berechtigung.
- Kanonische Bytes: UTF-8 ohne BOM/Abschlusszeile; feste Schemafelder, Objektkeys ordinal sortiert, keine Whitespace-
  Dekoration, Ganzzahlen dezimal ohne Exponent/Minusnull. Strings enthalten gültige Unicode-Skalarwerte; keine stille
  Normalisierung. Anführungszeichen U+0022 werden als Backslash plus Anführungszeichen geschrieben, Backslash U+005C
  als zwei Backslashes; Kontrollzeichen U+0000–U+001F als Backslash, `u00` und zwei kleine Hexziffern. Andere Zeichen als UTF-8.
  Ungeordnete Definitionen nach ID, Kartenfelder nach `(r,q)` sortieren; Befehls-/Ereignis-/Pfadarrays behalten ihre Ordnung.
  Doppelte IDs/Felder und nicht eindeutige Eingaben werden verworfen statt durch letzte Werte ersetzt.
- Digest: SHA-256 über Domäne plus kanonische Daten. Getrennte Domänen `goblin.start.v1`, `goblin.state.v1`,
  `goblin.view.v1`; jeweils genau ein LF nach dem Domänennamen. StateHash enthält alle regelwirksamen internen Daten,
  ViewHash ausschließlich die erlaubte Projektion ohne flüchtige Uhr-/UI-Werte. Start-/Rulesversion bestimmen das Schema.
- Checkpoints bei Version 0, nach jedem akzeptierten Regelschritt und am terminalen Stand. Größe später messen/optimieren;
  das allein ist keine Erlaubnis, Nachweisstellen wegzulassen. Deserialisierung verlangt passende Version/Digests,
  keine fehlenden Regeln oder Platzhalterdaten. Replays werden gegen die Checkpoints geprüft.
- Ganzzahlige Regelrechnung mit expliziten Grenzen und Überlaufprüfung; RNG-Modulo ist die ausdrücklich benannte Ausnahme.
  Kein Float-/Dictionary-Iterationsverhalten als unausgesprochene Regel. Grenzen und konkrete Fachdaten erst mit UNT/WPN
  und den Regeln abschließen; unerwarteter Rechenüberlauf bleibt technischer Fehler.
- C1-PATH konkretisiert die Auswahl: Dijkstra-Warteschlange nach `(Kosten,r,q)`, Nachbarn nach `(r,q)` untersuchen;
  einen bereits gefundenen gleich teuren Pfad behalten. Startkosten 0, Eintrittskosten der Folgezellen addieren.
  Das ist eine deterministische Empfehlung, keine behauptete Gleichheit mit jeder Legacy-Pfadauswahl.

**RNG-Kandidat** `lcg32-1664525-1013904223-v1`: Seed und Zustand uint32, Seed 0 erlaubt.
`next = (1664525 * state + 1013904223) mod 2^32`, Würfelindex `next mod 6` (0–5).
Diese mathematisch berechneten Vektoren prüfen den Algorithmus; sie genehmigen noch keine CRT oder Anzahl der Ziehungen:

Nachteil des Alt-LCG: ungerader Multiplikator plus ungerader Zuschlag wechseln die Zustandsparität bei jeder Ziehung;
`mod 6` erhält diese Parität. Gerade/ungerade Würfelindizes alternieren daher. Das ist bei der Produktwahl ausdrücklich
zu bewerten; die Tabelle ist ein Reproduzierbarkeitsnachweis des Kandidaten, keine Qualitätsbewertung des Zufalls.

| Seed | Zustand nach Ziehung 1 / Index | Ziehung 2 / Index | Ziehung 3 / Index |
|---|---|---|---|
| 0 | 1013904223 / 1 | 1196435762 / 2 | 3519870697 / 1 |
| 1 | 1015568748 / 0 | 1586005467 / 3 | 2165703038 / 2 |
| 4294967295 | 1012239698 / 2 | 806866057 / 1 | 579071060 / 2 |

### Agenten, Simulation und Uhr

- Ein Agent beginnt mit PlayerView, sichtbasiertem Simulator, eigenem Suchseed, Profil und Budget. Er bekommt keinen
  host-internen Zustand. Auch die Simulation startet nicht mit der echten RNG-Zukunft. Gleiche freigegebene Sicht und
  gleiche Simulationsannahmen müssen unabhängig von unterschiedlichen realen verborgenen Gegnerdaten funktionieren.
- Simulation liefert legale Aktionen, Folgezustand und geordnete Ereignisse in ihrem Modell. Zufallsübergänge werden
  ausdrücklich mit dem Simulationsseed erzeugt; einzelne Stichproben sind keine vollständige Chance-Verteilung.
  Annahmen für unbekannte Einheiten/Erinnerung benötigen O-2/O-3. Das offene Anfangsprofil vereinfacht diesen Teil bewusst.
- Runtime treibt begrenzte kooperative Think-Schritte, gibt zwischen ihnen UI-Ausführungszeit frei und prüft jeden
  übernommenen Planbefehl neu. Eine BestSoFar-Entscheidung ist an ihre Ausgangssicht/-version gebunden. Kein garantiertes
  hartes Echtzeitlimit für beliebige synchrone Aufrufe; einzelne Rules-/Simulationsoperationen müssen zum Budget passen.
- Empfehlung bei fehlendem/ungültigem Ergebnis: nur dann auf legales EndPhase zurückfallen, wenn C1-END und dieser
  Fallback freigegeben sind. Sonst kontrollierte Hostdiagnose; kein erfundener Befehl. KI-Rechenbudget ist keine Spieluhr.
- Bei Uhrbetrieb: monotone injizierbare Hostuhr, hostbestimmte Eingabefreigabe/Pausen, keine clientbestimmte Dauerpause.
  Vorschlag zur Grenzordnung: am seriellen Annahmepunkt `now >= deadline` zuerst den zuständigen Timeout verarbeiten;
  davor angenommene Befehle nach Hostreihenfolge. TurnToken verhindert Timeout der alten Aktivierung in der neuen.
  Folge des Timeouts, Umfang des Zeitkontos und Disconnect bleiben O-4; im uhrlosen Profil keine TimeExpired-Aktion.

## 6. Spezifikation der technischen Vertragstests

Dies sind **erwartete Prüffälle für TEST-1**, keine bereits implementierten oder bestandenen Vertragstests.
Fakes und spätere echte Implementierungen müssen dieselbe freigegebene Semantik erfüllen. Ein Beispiel-Fenster von
zwei Updates ist Testkonfiguration, kein Produktionsdefault. Live-Transport/Persistenz brauchen zusätzliche Integration.

| ID | Vorbedingung / Aktion | Erwartetes Ergebnis |
|---|---|---|
| CT-01 | Schritt genau während Snapshot/Subscribe-Start | Entweder im Snapshot oder genau einmal danach; kein Loch, keine doppelte Wirkung. |
| CT-02 | Cursor zwei Updates zurück, Fenster reicht | Beide Updates in Reihenfolge, Versionskette passt. |
| CT-03 | Cursor zu alt, fremder Sitz/Epoche oder voraus | Expliziter Snapshot-Resync; kein Warten auf erfundene Zukunft. |
| CT-04 | Langsamer Abonnent überschreitet Puffer | Resync-Bedarf und Ende; kein unbemerkter Drop. Dispose entfernt Anmeldung. |
| CT-05 | Ein akzeptierter Schritt erzeugt drei Ereignisse | Eine neue StateVersion, geordnete Ereignisse; keine drei Regelschritte. |
| CT-06 | Sitzstatus oder flüchtiges Uhrsample | Dauerhafter Status: Cursor darf steigen; Uhrsample: kein Cursor-/StateVersion-Fortschritt. |
| CT-07 | Gleicher Request/Seq nach verlorener Accepted-Antwort | Ursprünglicher Receipt trotz heute anderer Version; keine neue Regel-/RNG-Wirkung und kein Zurücksetzen einer neueren PlayerView. |
| CT-08 | Gleiche Seq mit geändertem Befehl oder ExpectedVersion | Conflict; ursprünglicher Receipt unverändert. |
| CT-09 | Erwartet Seq 3, Request mit Seq 4 | OutOfOrder ohne Wirkung; Seq 3 bleibt möglich. |
| CT-10 | Erstmaliger syntaktisch gültiger Request ist Stale/Rejected | Ergebnis wird Receipt, Seq verbraucht; unveränderter Retry liefert es wieder. |
| CT-11 | Fremder Sitz oder ungültiger Frame | Keine autorisierte SeatSeq verbraucht; keine fremden Informationen. |
| CT-12 | Abbruch vor/nach Commit, Antwort verloren | Vor Commit keine zugesicherte Wirkung; nach Commit kein Rollback. Identischer Retry klärt denselben Receipt. |
| CT-13 | Wiederverbindung nach akzeptierter Seq | Fortsetzung mit nächster Seq; kein Reset. Verlorenes gespeichertes Match: MatchUnavailable. |
| CT-14 | Query passend zur aktuellen Version | Daten tragen Version/Sichthash; Zustand/RNG/Cursor/Seq/Receipts unverändert. |
| CT-15 | Zustand läuft zwischen Request und Queryantwort weiter | StaleQuery; keine falsch als aktuell bezeichneten Bereiche. |
| CT-16 | Bereichsvorschau, LegalActions, fremde Einheit | Varianten getrennt, Sitzberechtigung/Profile geprüft; keine verborgenen Ziele/Blocker verraten. VIS-Variante benötigt O-2. |
| CT-17 | Serialisierung von Seq 9007199254740993 und uint64-Maximum | Verlustfreier Loopback als Dezimalstrings; Überlauf/ungültige Schreibweise abgelehnt. |
| CT-18 | Unbekannte Vertrags-/Replay-/Rulesversion oder Wirevariante | Stabile Versions-/Formatablehnung vor Ausführung; kein stiller Default. |
| CT-19 | Eingabe-Listen/Bytes nach Snapshot/Schritt verändern | Bereits ausgegebener Vorzustand und Snapshot bleiben gleich. |
| CT-20 | Zwei verschieden angeordnete gleichwertige Definitionsmengen | Identische kanonische Startbytes/Digest; Pfad-/Eventreihenfolge wird dagegen nicht weg-sortiert. |
| CT-21 | Editor-Mission aufnehmen, Quelldateien/Katalog ändern oder entfernen | Replay nur aus geschlossenem Startsnapshot identisch; passende Engineversion vorausgesetzt. |
| CT-22 | Snapshot/Digest oder Checkpoint manipuliert | Ablehnung bzw. klar benannte Abweichung an der betroffenen Version; kein behaupteter erfolgreicher Replaylauf. |
| CT-23 | RNG-Kandidat mit den drei Seeds oben | Alle Zustands-/Indexvektoren stimmen; Ablehnungen/Queries ziehen nicht. Spielwirksame Ziehzahl erst nach SPEC-C. |
| CT-24 | Autoritäts- und Sichtdaten serialisieren | Session/Agent/Query enthalten weder echten RNG noch StateHash/MatchState; Host-Replayexport separat berechtigt. |
| CT-25 | Gleiche erlaubte Sicht, andere versteckte echte Daten | Agent/Simulationsroot unverändert bei gleichem Suchseed/Annahmen. Vor verdeckter Baseline zusätzlich VIS-Regeln prüfen. |
| CT-26 | Agent bricht ab, überschreitet Budget, liefert ungültigen Plan | Definierte Diagnose/Fallback gemäß freigegebener Policy; jeder tatsächlich übernommene Befehl erneut geprüft. |
| CT-27 | Nach Planberechnung ändert sich die Ausgangsversion | Veraltete Entscheidung nicht ungeprüft übernehmen; neu planen bzw. passend ablehnen. |
| CT-28 | Uhr aktiviert, Befehl vor/genau/nach Deadline | Vorher annehmbar; Gleichstand/nachher Timeout zuerst gemäß bestätigter Policy. Ohne Uhr kein Timeout. |
| CT-29 | Verspäteter Timeout der vorigen Aktivierung | TurnToken passt nicht: keine Wirkung auf neue Seite/Phase. |
| CT-30 | Client hält Animationsbestätigung zurück | Keine unbegrenzte Hostuhrpause oder unautorisierte Eingabefreigabe. |

## 7. Fachliche Prüffälle nach Auswahl und Spezifikation

Die erwarteten Ergebnisse dieser Fälle sind **Vorschläge**, bis die zugehörigen Regeln bestätigt sind. Ihre bloße
Formulierung ist kein Orakel und keine Berechtigung zur Rules-Implementierung.

| ID | Bezug | Vorgeschlagener Abnahmefall |
|---|---|---|
| FT-01 | C1-TRN/END | Beide Sitze durchlaufen drei Phasen; EndPhase mit Restaktionen möglich; Runde und Aktivierung korrekt verschieden zählen. |
| FT-02 | C1-GEV | Zwei Einheiten mit gleichem Kostenmodus, aber unterschiedlicher Zulassung/Budget; keine Zweitbewegung nur aufgrund der Grafik/ID. |
| FT-03 | C1-DISABLED | D aus beiden Seitenpositionen lässt genau nächste eigene Aktivierung aus; erneutes D und Infanterie gemäß SPEC-C getrennt. |
| FT-04 | C1-OBJ | Kern fällt bei lebender eigener Streitmacht; eigene Auslöschung; beides gleichzeitig; mehrere/kein Kern gemäß Missionsvalidierung. |
| FT-05 | C1-TER/COORD | Import/Export beider Zeilenparitäten, Kartenrand, Grundgelände vs. unbekannter Typ, nicht passierbares Gelände. |
| FT-06 | C1-PATH | Gleich teure Alternativen, besetzte Zwischen-/Zielfelder, exakt aufgebrauchtes Budget; Pfad und Ergebnis reproduzierbar. |
| FT-07 | C1-LOS | Blocker auf Start/Ziel/Zwischenfeld und beiden Seiten einer Hexgrenze; Richtungssymmetrie bei Supercover. |
| FT-08 | C1-FIRE | Quotengrenzen, Deckung, NE/D/X und hoher Quotient einschließlich RNG-Ziehverbrauch; Query/Ablehnung und Ereignisfolge konsistent. |
| FT-09 | C1-GOAL-CHECK | Gesamte Wirkung eines akzeptierten Schritts vor Zielprüfung; nach terminalem Ergebnis keine zweite Aktion. |
| FT-10 | C1-VIS | Offenes Profil: beide Sichten zeigen freigegebene Fakten; verdeckte Profile nicht versehentlich als unterstützt zulassen. |

## 8. Nächster Synchronisationspunkt

1. SPEC-C abnehmen, minimale UNT/WPN und explizite Profilzuordnung beschaffen; SPEC-B-Korrektur #16 ist bereits integriert.
2. Die fachlichen Auswahlzeilen oben im Issue bestätigen/ändern, einschließlich des Umfangs bei Sicht und Uhr.
3. Daraus endgültige Befehls-/Event-/Definitions-/Viewformen in `Goblin.Contracts` ausarbeiten, Wire-/Kompatibilitätsmatrix
   und Regeln verknüpfen; keine catch-all JSON-/`object`-Payload zur Umgehung fehlender Fachdaten.
4. Unabhängiges Review; Baselinecommit/-version und Teilumfang freigeben. Danach TEST-1 und RULES-1 konkret beauftragen.

Der Auftrag zu CONTRACT-1 läuft über diese Schritte weiter. Ein fertig formulierter Kandidat wird als überprüfbarer
Zwischenstand übergeben; offene fachliche Entscheidungen und fehlende Quellen werden nicht als erledigt markiert.
