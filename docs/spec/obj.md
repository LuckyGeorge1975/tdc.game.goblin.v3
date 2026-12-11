# SPEC-A · Sieg- und Niederlagebedingungen — Ist-Kandidaten (OBJ)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Der Ist-Text ist keine Soll-Regel; seit C1-DRAFT-7 tragen die Kandidaten zusätzlich „Soll (gewählt, Auftraggeber, …)“-Zeilen mit Link auf den #17-Einzelbeleg (DP-08a…e, OBJ-REST-01/02, FR-01; Nachführung: Issue #37, SPEC-H3). Auch diese Soll-Zeilen sind nicht „freigegeben“; Ist-Text, Herkunft und Beleg bleiben unverändert. Revision 2 (nach Codex-/Copilot-Review zu PR #7).

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Pfade/Zeilen beziehen sich auf diesen Stand.
- **Profile und Belegarten (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, Code):** siehe `docs/spec/trn.md` §1. Testbelege werden nicht vermischt: T-PROBE belegt nur die Probe, T-VM begrenzt LEGACY (extrahierte Funktionen), nichts davon belegt den allgemeinen CORE.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Testdatei und Zeilen gelesen.
- Zielarten `core-and-escort`, `eliminate-opponent`, `learning` gibt es nur in LEGACY/FULL; CORE kennt nur den Kernsieg.

## 1. Kandidaten

### R-OBJ-001 · Kernsieg: Sieg durch Zerstörung des feindlichen Kerns
Zwei Profile, **getrennt** beschrieben:

**CORE** — Das Spiel läuft, solange mindestens eine Spielereinheit lebt **und mindestens eine** feindliche Kerneinheit lebt (`some(u.core && hp>0)`). Fällt die letzte Kerneinheit bzw. die letzte Spielereinheit, endet das Spiel; Sieger ist der Spieler, wenn noch eine Spielereinheit lebt, sonst der Feind.
- Herkunft: `game-core.mjs:87-94` (`updateVictory`). Beleg: T-CORE `core-game.test.mjs:28` (`GameEnded`, Sieger `player`).

**LEGACY (ziel `core`)** — Geprüft wird nur der **erste** gefundene feindliche Kern (`roster.find(team==='enemy' && core)`); ist dieser nicht mehr am Leben und lebt ein Spieler, meldet `objectiveSnapshot` Sieg — auch wenn ein weiterer feindlicher Kern lebt (Ein-Kern-Szenarien sind davon nicht betroffen).
- Herkunft: `game.js:96-105` (`objectiveSnapshot`), `victoryProfile` `:84-95` (`requiresCore:true`, `requiresPlayerSurvival:true`).
- Beleg: T-VM `core-iron-dust-objective-probe.test.mjs:107-115` (Kern fällt → Sieg bei lebenden Feinden; `compareLegacy` lädt `victoryProfile`/`objectiveSnapshot`/`victoryOutcome`/`checkVictory` aus `game.js`, Szenario hat **einen** Kern). Mehrkern: **nur Codebeleg**.

- **Status:** Ist-Kandidat (je Profil).
- **Abweichung:** Bei mehreren Kernen unterscheiden sich CORE (alle zählen) und LEGACY (nur der erste).
- **Soll (gewählt, Auftraggeber, [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591)):** Zwei ausdrückliche Rollen **Angreifer/Verteidiger**, unabhängig von Mensch/KI; die Mission legt fest, welche Seite beginnt. **Genau ein ausdrücklich markierter Verteidigerkern** ist das Ziel (keine stillschweigende Auswahl des ersten aus mehreren Kernen). Der Angreifer muss den Zielkern zerstören und mindestens eine eigene lebende Truppe behalten. Ein lediglich **deaktivierter Kern gilt nicht als zerstört**. Konkrete andere Zielarten und Mehrkernmissionen sind dadurch nicht freigegeben (siehe R-OBJ-005).
- **Soll (gewählt, Auftraggeber, [S-02 A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390), 11.12.2026):** **Mindeststart bei Kernmissionen:** Der Angreifer braucht beim Start eine tatsächlich vorhandene eigene Truppe (getragene Truppe zählt; Reserve/Wellen und Gebäude allein nicht); ohne sie wird der Start abgelehnt. Der **Verteidiger** braucht den gültigen markierten Kern, aber **keine zusätzliche Truppe**. Das ersetzt nicht den Kernauftrag.
- **Abweichung Ist ↔ Soll:** Das Soll verlangt den ausdrücklich markierten **einen** Kern: Das ist weder das CORE-Verhalten (alle feindlichen Kerne zählen) noch das LEGACY-Verhalten (der **erste** gefundene Kern). Rollen Angreifer/Verteidiger sind im Ist nicht als Rollenpaar belegt (Alt-Ist kennt Spieler/Feind).
- **Offen (Soll):** Abbildung als Missions-/Zieldefinition (technisch, Vertrag); Kern als Einheitenmerkmal gegen Szenarioziel.

### R-OBJ-002 · Zeitpunkt der Siegprüfung (CORE)
- **Profil:** CORE.
- **Beschreibung:** Geprüft wird am Ende jedes aufgelösten Schusses/Artillerieschusses, für beide Teams. Phasenwechsel und Bewegung lösen keine Prüfung aus. Nach Spielende werden Befehle mit `GAME_ENDED` abgelehnt.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:430` (einziger Aufruf von `updateVictory`), `:149`.
- **Beleg:** T-CORE `core-game.test.mjs:28` (Ende nach Schuss). `GAME_ENDED`/Zustandsfreiheit im allgemeinen CORE: **nur Codebeleg**; die B3a-Probe (T-PROBE `core-iron-dust-rest-ogre-defeat.test.mjs:81-92`) belegt dasselbe nur für die Probe.
- **Soll (gewählt, Auftraggeber, [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591)):** Geprüft wird nach **jedem vollständig abgeschlossenen Regelschritt**, einschließlich aller direkten Schäden, Folgeverluste und Notausstiege; **nicht** mitten in einer Wirkungskette und **nicht nur im Schusspfad**. Die Zerstörung des letzten Transporters ist keine vorschnelle Niederlage, wenn seine Infanterie beim vollständig ausgewerteten Notausstieg überlebt.
- **Abweichung Ist ↔ Soll:** Das Ist (CORE) prüft nur nach dem Schusspfad; Ramm-/Transport-/andere Zerstörungswege sind im Soll eingeschlossen.
- **Offen (Soll):** Reihenfolge von Missionsereignissen und Prüfung an Aktivierungsgrenzen: fachlich durch S-01/S-03 ([#48](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390), [#50](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/50#issuecomment-7619598212)) und DP-08 beantwortet; technische Form als Kandidat C1-START ([PR #49](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/49)), unabhängig zu reviewen bleibt C1-OPEN-08.

### R-OBJ-003 · Niederlage: alle Spielereinheiten zerstört
- **Profil:** CORE, LEGACY (`requiresPlayerSurvival`).
- **Beschreibung:** Lebt keine Spielereinheit mehr, ist der Spieler besiegt — auch wenn im selben Moment der feindliche Kern fällt (Niederlage vor Sieg). Deaktivierte Einheiten zählen als lebend, solange `hp > 0`.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:88-93`; LEGACY `game.js:106` (`requiresPlayerSurvival && !playerAlive ? false`).
- **Beleg:** LEGACY: T-VM `core-iron-dust-objective-probe.test.mjs:117-136` (gleichzeitiger Verlust → `outcome:false`; nur Ogre-Verlust bei lebenden Spielereinheiten → `null`). Probe-Fixture (T-PROBE, **nicht** CORE): `core-iron-dust-rest-ogre-defeat.test.mjs:81-92` — Ogre ist die einzige lebende Spielereinheit, der Angriffszyklus zerstört Laufwerke und alle Waffen (`:49-63`), erwartet wird `winner:'enemy'`; `:94` weitere Spieler halten das Spiel offen. Das belegt den Fall „einzige Einheit hilflos“ für die B3a-Probe. Allgemeiner CORE: nur Codebeleg (`:88-93`).
- **Abweichung:** CORE liefert bei gleichzeitigem Ende den Feind als Sieger (Spieler tot), LEGACY `false`: im Zweiteam-Kernspiel dasselbe Ergebnis in unterschiedlicher Datenform, **kein** belegter Regelkonflikt. Ein Unentschieden gibt es nur im Vernichtungsziel (R-OBJ-005).
- **Soll (gewählt, Auftraggeber, [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591)):** **Für das Überleben zählen Truppen:** Fahrzeuge, Infanterie, Drohnen und Goblin-Systeme, auch deaktiviert, eingeschifft oder bewegungsunfähig. **Gebäude (Command Hub, Command Core, Relay Node) reichen allein nicht aus** (bestätigt für Gebäude auch durch [FR-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588030430): keine Truppe für Überleben/Vernichtung). **Bloße Handlungsunfähigkeit** löst keine automatische Niederlage aus; keine versteckte Erreichbarkeitsanalyse als Niederlagebedingung. Sind Zielkern **und** alle Angreifertruppen im selben Schritt zerstört, gewinnt der **Verteidiger** (kein Unentschieden).
- **Abweichung Ist ↔ Soll:** (1) Das Ist (`hp > 0` beliebiger Spielereinheiten, auch Gebäude) wird im Soll durch die **Truppenmenge** ersetzt; (2) gleichzeitiger Verlust: Ist CORE Feind siegt / LEGACY `false`, Soll **Verteidigersieg** (im Zweiteam-Kernspiel dasselbe Ergebnis, jetzt als Rollenregel formuliert); (3) „hilflos, aber nicht zerstört“ gilt im Soll **nicht** als verloren (OBJ-D4 entschieden).
- **Offen (Soll):** technische Form der Truppenzählung und Rollenzuordnung (Vertrag).

### R-OBJ-004 · Zeitpunkt der Siegprüfung (klassisches LEGACY)
- **Profil:** LEGACY (klassisch). **Nicht** für FULL gültig (R-OBJ-010).
- **Beschreibung:** Nach einem Spielerschuss wird sofort geprüft (`checkVictory`). Feindschüsse in den gelesenen `enemyFire`-Varianten rufen **keine** eigene Siegprüfung auf; geprüft wird am **Ende** des Feindzugs in `finishEnemyTurn`. Bei Ende: `finish(outcome)`, der Zug wird nicht fortgesetzt.
- **Status:** Ist-Kandidat — auf den gelesenen klassischen Pfad begrenzt: weitere `enemyFire`-Wrapper (`catalog-base-runtime.js:109`, `catalog-specialists-runtime.js:217`, `legacy-presentation.js:101`) wurden nicht gelesen.
- **Herkunft:** `game.js:283` (`checkVictory`), `:370-371`; `combat-feedback.js:60-75,78-110`; `ogre-runtime.js:58-73`.
- **Beleg:** T-VM `core-iron-dust-enemy-phase-probe.test.mjs:30-110` stubbt `checkVictory` (Feindaktionen ohnehin nicht abgedeckt) — daher **kein** Beleg für Siegprüfung im Feindzug; nur Codebeleg.
- **Abweichung:** CORE prüft nach jedem Schuss (R-OBJ-002); klassisches LEGACY am Feindzugende; Folge laut Code: Feindeinheiten könnten nach dem Verlust des letzten Spielers weiter handeln (nicht per Test bestätigt).
- **Soll (gewählt, Auftraggeber, [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591)):** siehe R-OBJ-002: geprüft wird nach jedem vollständig abgeschlossenen Regelschritt, nicht erst am Feindzugende; Feindeinheiten handeln nach Spielende nicht weiter.
- **Abweichung Ist ↔ Soll:** Das klassische LEGACY prüft nach Spielerschüssen und am Feindzugende; das Soll ersetzt das durch die schrittbezogene Prüfung für beide Seiten.
- **Offen (Soll):** technische Abbildung (Endzustandswachen, OBJ-D2 für Details).

### R-OBJ-005 · Zielarten `core`, `core-and-escort`, `eliminate-opponent`
- **Profil:** LEGACY (`objectiveVersion === 1`), FULL.
- **Beschreibung:** Das Ziel wählt ein Profilobjekt:
  - `core`: Kern muss fallen (R-OBJ-001).
  - `core-and-escort`: Kern **und** alle Feinde (inkl. noch ausstehender Wellenverstärkung) müssen fallen.
  - `eliminate-opponent`: Vernichtung der gegnerischen Streitmacht, Überleben der eigenen; sind beide Seiten gleichzeitig ausgelöscht → `draw`. Kommandokerne zählen dabei als gewöhnliche Streitkräfte; deaktivierte lebende Einheiten zählen weiter als lebend.
  Andere Ziele oder `objectiveVersion !== 1` werden abgelehnt.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:84-95`, `:96-111`.
- **Beleg:** `eliminate-opponent`: T-FULL `full-elimination-goal.test.mjs:27-98` (symmetrisches Streitkräfteziel für beide Seiten, Kerne ordinär, deaktivierte lebende Einheiten zählen, Endzustandswachen), `:142` (Ablehnung asymmetrischer Limits/Wellen: `Unsupported elimination objective combination`); `draw`: T-FULL `full-shared-phases.test.mjs:157-176`. `core-and-escort`: T-FULL `full-draft-core-deadline.test.mjs:64-144` mit Fixture `tests/fixtures/full-draft-core-deadline.v3.json` (Kernzerstörung bei verbleibender Eskorte beendet das Spiel nicht; finaler Sieg ohne verbleibende Eskorte). Kombination mit ausstehenden Wellen: kein Testbeleg gelesen.
- **Soll (gewählt, Auftraggeber, [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591) / [OBJ-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585611259) / [OBJ-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708)):** **Pro Mission genau eine** von drei Zielarten, keine frei kombinierbaren Siegformeln: (1) **bestätigte Kernmission** (R-OBJ-001); (2) **Kern und Verteidiger vernichten** (Altbezeichnung `core-and-escort`; meint Gegnervernichtung zusätzlich zum Kern, keinen bewegten Eskortauftrag): der Angreifer gewinnt nur, wenn der markierte Kern zerstört ist, keine gegnerische Truppe mehr lebt und mindestens eine eigene überlebt; ist der Angreifer ausgelöscht, gewinnt der Verteidiger auch bei erfülltem Angriffsziel; (3) **symmetrische Vernichtung** (`eliminate-opponent`): beide Seiten gleiches Ziel, Sieg bei vollständiger Vernichtung der gegnerischen Truppen und eigener überlebender Truppe; im selben vollständig aufgelösten Regelschritt beide ausgelöscht → **Unentschieden**. Truppen: Fahrzeuge, Infanterie, aufgestellte oder eingeschiffte Drohnen, Goblin-Plattformen; deaktiviert, bewegungsunfähig oder ohne Munition zählt als lebend; Gebäude/Wracks/Ruinen halten die Streitmacht nicht allein im Spiel. **Vernichtungsmissionen** brauchen beim Start auf beiden Seiten mindestens eine tatsächlich vorhandene Truppe (reine Reserveaufstellung ungültig).
- **Soll (gewählt, Auftraggeber, [S-02 A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390), 11.12.2026):** Mindeststart je Zielart: **Elimination** braucht auf beiden Seiten eine tatsächliche Anfangstruppe; **Core** und **CoreAndDefenders** brauchen sie vom Angreifer. Bei CoreAndDefenders ist die Teilbedingung „keine Verteidigertruppe mehr“ schon erfüllt, wenn der Verteidiger anfangs nur den Kern hat; der Kern muss trotzdem fallen und der Angreifer überleben. Getragene Truppen zählen; Reserve und Gebäude allein zählen nicht. Die Prüfung liegt vor dem ersten Beginn (technischer Fehlerpfad: Kandidat C1-START, [PR #49](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/49)).
- **Abweichung Ist ↔ Soll:** (1) Der Ist-`eliminate-opponent` zählt Kommandokerne als gewöhnliche Streitkräfte und deaktivierte Einheiten als lebend; das Soll zählt **Truppen** (keine Gebäude). (2) Kern plus Verteidiger: das Ist zählt **ausstehende Wellen** als lebende Feinde; das Soll **nicht** (siehe R-OBJ-006). (3) `learning` und `objectiveVersion` sind im Soll nicht vorgesehen. Die Ablehnung asymmetrischer Limits/Wellen im Ist-`eliminate-opponent` (`full-elimination-goal.test.mjs:142`) hat im Soll kein Gegenstück (siehe R-OBJ-008).
- **Offen (Soll):** geschlossene Zielarten und genau eine je Mission im Vertrag (C1-DRAFT-7 enthält die geschlossenen Zielarten als Entwurf; die unabhängige technische Abnahme, C1-OPEN-08, steht aus); Szenarioziele darüber hinaus sind nicht gewählt.

### R-OBJ-006 · Rangfolge der Ergebnisse (LEGACY/FULL)
- **Profil:** LEGACY, FULL.
- **Beschreibung:** Rangfolge im Code: (1) von FULL gesetztes Endergebnis (`terminalOutcome`); (2) `draw` bei beidseitiger Auslöschung (nur `eliminate-opponent`); (3) Niederlage, wenn der Spieler nicht überlebt; (4) Spiel läuft, solange das Ziel unvollständig; (5) sonst Sieg. Niederlage schlägt also gleichzeitigen Sieg.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:99-107`.
- **Beleg:** T-VM `core-iron-dust-objective-probe.test.mjs:117-136` (Niederlage vor Sieg); `draw`: T-FULL `full-shared-phases.test.mjs:157-176`. Stufe (1) Vorrang von `terminalOutcome`: nur Code.
- **Soll (gewählt, Auftraggeber, [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591) / [DP-08c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558828121) / [OBJ-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708)):** Ergebnispriorität der Kernmission: Zielkern lebt und mind. eine Angreifertruppe lebt → läuft weiter; Kern zerstört, Angreifer lebt → Angreifersieg; Kern lebt, Angreifer alle zerstört → Verteidigersieg; **beide zerstört → Verteidigersieg**. **Ausstehende, freigegebene oder wegen belegter Eintrittsfelder wartende Verstärkungen zählen nicht als lebende Truppen** (für alle drei Zielarten); letzte eigene Truppe verloren → Niederlage trotz Reserve; eine beendete Mission wird durch eine spätere Welle nicht wiedergeöffnet; Kern plus letzte Verteidigertruppe zerstört → Angreifersieg bei eigener Überlebender, auch bei angekündigter Verteidigerreserve; symmetrische Vernichtung bei gleichzeitiger beidseitiger Auslöschung bleibt Unentschieden.
- **Abweichung Ist ↔ Soll:** Der Ist-Code zählt ausstehende Wellen (`pending`) als lebende Feinde: das Soll **nicht** (bewusste Abweichung, [OBJ-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708)). Die Ist-Rangfolge (Endergebnis, `draw`, Niederlage, Sieg) entspricht dem Soll im Muster „Niederlage schlägt gleichzeitigen Sieg“ in der Kernmission.
- **Offen (Soll):** Prüfreihenfolge an Start und Aktivierungsbeginn: fachlich durch S-01/S-02/S-03 beantwortet; technische Prüfstufen als Kandidat C1-START, [PR #49](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/49)); technische Form und Gesamtabnahme bleiben C1-OPEN-08.

### R-OBJ-007 · Lernziel `learning` (Trainingsprofil)
- **Profil:** `TRAINING_FIELD_TEST_v1` — nicht Teil dieser Aufgabe.
- **Beschreibung:** Nur Hinweis: `checkVictory` gibt dort „kein Spieler mehr am Leben“ zurück und ignoriert `victoryProfile`.
- **Status:** Ist-Kandidat, nur Hinweis. **Herkunft:** `game.js:283`, `:84`. **Beleg/Offen:** nicht untersucht; die Einordnung als Tooling statt Spielziel ist eine Vermutung, keine Spec.

### R-OBJ-008 · FULL: Niederlage durch Szenario-Zuglimit, Deadline entfällt bei Kernverlust
- **Profil:** FULL.
- **Beschreibung:** Ist das Szenario-Zuglimit erreicht (R-TRN-008), endet das Spiel am Ende des Feindzugs als Niederlage (`finish(false)`). Ein `deadlineEvent` entfernt das Limit, sobald der Gegner-Kern **tot** ist; ein deaktivierter, lebender Kern lässt es bestehen. Die Deadline-Entfernung wird vor der Basis-Siegprüfung angewendet und im Log festgehalten. Das ist ein **Szenario-Zuglimit**, nicht die Multiplayer-Zugzeit/Schachuhr.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-full-runtime.js:204-212`, `:889`, `:927-932`.
- **Beleg:** T-FULL `full-draft-core-deadline.test.mjs:121-163` (Deadline-Entfernung vor terminalem Sieg, Log `v2.full.limit.removed`; deaktivierter Kern lässt Limit aktiv; Niederlage am zweiten Feindzugende).
- **Soll (gewählt, Auftraggeber, [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086) / [OBJ-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708) / [DP-08d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559480984)):** Das Missionslimit ist eine **explizite Missionswahl**: kein Limit oder maximal N vollständige Runden (N positive ganze Zahl, kein verstecktes Standardlimit); beide Seiten haben gleich viele mögliche Aktivierungen, die Grenze ist das Ende beider Aktivierungen der Runde. **Folge nach Runde N** ohne reguläres Ergebnis: Kernmission und Kern plus Verteidiger → **Verteidigersieg**; symmetrische Vernichtung → **Unentschieden**. Reihenfolge an der Grenze: letzten Regelschritt samt Folgen und Missionsereignissen abschließen → reguläre Sieg-/Niederlagebedingungen prüfen → nur wenn die Mission noch läuft und das Limit aktiv ist: Limitfolge vor Runde N+1. Ein ausdrücklich definiertes **limitaufhebendes Missionsereignis** (DP-08d) wirkt vor der Limitprüfung; ein bloß deaktivierter Kern hebt nichts auf; Kernverlust allein hebt das Limit nicht auf. Ausstehende Wellen verlängern das Limit nicht; das Limit zählt Spielrunden, keine Sekunden (Echtzeituhr: `trn.md`).
- **Abweichung Ist ↔ Soll:** Der Ist-Pfad prüft das Limit am Feindzugende (`enemyEnd`) und entfernt es durch einen `deadlineEvent`, sobald der Gegnerkern **tot** ist; das Soll nutzt gemeinsame vollständige Runden und hebt das Limit **nicht** automatisch bei Kernverlust auf, sondern nur durch ein ausdrücklich definiertes Ereignis.
- **Offen (Soll):** technische Form (`MissionDefinition`/`TurnLimitView`); Szenarioattribut gegen Basisregel entschieden: Missionswahl (= TRN-D5).

### R-OBJ-009 · Spielende friert den Zustand ein; Replay
- **Profil:** CORE, FULL.
- **Beschreibung:** CORE lehnt nach Spielende Befehle mit `GAME_ENDED` ab (Zustand/RNG unverändert). FULL schließt offene Beschussfenster, verwirft ausstehende Wellen und schreibt einen Journaleintrag `mission-end`; ein Archiv der Partie reproduziert das Ergebnis.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:149`; `catalog-full-runtime.js:937-945` (`finish`).
- **Beleg:** FULL: T-FULL `full-shared-phases.test.mjs:157-176` (`mission-end`, `draw`, reproduzierbares Replay). CORE: nur Codebeleg (`:149`); B3a-Probe (T-PROBE) belegt nur die Probe.

### R-OBJ-010 · FULL: Zeitpunkt der Siegprüfung
- **Profil:** FULL (nativ).
- **Beschreibung:** Siegprüfung nach nativen `CatalogFire`-Schüssen beider Seiten über `checkVictory` (inkl. `applyDeadlineEvent`) und zusätzlich am Ende der GEV-Phase jeder Seite (`advancePhase`: Spieler → `checkVictory()`, Feind → `enemyEnd()`, dort anschließend nur bei ausbleibendem Endergebnis die Limitprüfung).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:81-87`; `catalog-full-runtime.js:334-353,889,927-932`.
- **Beleg:** T-FULL `full-elimination-goal.test.mjs:73-98` (unmittelbares Spielende nach finalem `CatalogFire` für beide Seiten); `full-draft-core-deadline.test.mjs:121-163` (Deadline-Entfernung vor finalem Sieg und Limit-Niederlage). Phasenende-Prüfung: nur Code.
- **Offen (Soll):** OBJ-D2.

### R-OBJ-011 · Missionsereignisse und gezielte Geländeeffekte (nur Soll)
- **Profil:** nicht als eigener Ist-Kandidat erfasst (Alt-Bezüge: `deadlineEvent`, R-OBJ-008; Wellen: `trn.md` R-TRN-008); Soll-Eintrag.
- **Status:** Soll (gewählt), kein eigener Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [DP-08d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559480984)):** **Zulässige Bedingungen:** Beginn oder Ende einer benannten eigenen Aktivierung; eine bestimmte Einheit wurde zerstört (eine noch nicht eingetroffene zählt nicht); eine bestimmte Welle ist abgeschlossen (eingetroffen oder endgültig ausgefallen, ausdrücklich zu wählen); mehrere Bedingungen ausdrücklich mit „alle müssen gelten“ oder „mindestens eine muss gelten“. **Wirkungen:** eine bereits definierte Verstärkungswelle freigeben, das Missionsrundenlimit aufheben. **Jedes Missionsereignis höchstens einmal**, gleichzeitig passende in fester Missionsreihenfolge; Wirkungen können weitere einmalige Ereignisse auslösen, danach wird das Missionsergebnis geprüft; Laden/Fortsetzen löst erledigte Ereignisse nicht erneut aus; im offenen Informationsprofil sind Missionsregeln vorab für beide Seiten sichtbar. Kein allgemeines Skriptsystem, keine wiederholbaren Ereignisse.
- **Soll (gewählt, Auftraggeber, [TER-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585909658)):** Begrenzter **Missionskatalog** einmaliger Geländeeffekte: Wald → offen, Trümmer → offen, Krater → offen, offen → Trümmer, Brücke → Fluss; betroffenes Feld und erwarteter Ausgangstyp sind festgelegt; ist das Feld inzwischen anders verändert, entfällt genau diese Geländeaktion mit sichtbarer Begründung; Nicht-Brücken-Änderungen sind auch unter Einheiten zulässig (nur Geländeänderung, kein direkter Schaden); vorhandene Wracks/Ruinen bleiben erhalten; Missionswirkung ohne Pionier und ohne Materialverbrauch. Folgen eines besetzten Brückeneinsturzes: `trp.md`/`ter.md`.
- **Soll (gewählt, Auftraggeber, [S-01 A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390) / [S-03 A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/50#issuecomment-7619598212), 11.12.2026):** Missionsereignisse mit Zeitbedingung sind **Grenzereignisse**: „Beginn/Ende einer benannten eigenen Aktivierung“ ist nur im vollständigen passenden Kontext wahr (Beispiel: `All[Beginn A3, Einheit u zerstört]` löst nicht mehr aus, wenn u erst im Feuer von A3 fällt; fällt u innerhalb derselben Beginnkette, kann es noch auslösen; `Any[Beginn A4, u zerstört]` kann schon im Feuer von A3 über den anderen Zweig auslösen und feuert bei Beginn A4 nicht nochmals). Beginn-Ereignisse laufen vor dem einzigen Wellenfenster; eine dadurch freigegebene Welle kann am selben Beginn teilnehmen, eine erst im Fenster freigegebene frühestens am nächsten eigenen Beginn (Primärbelege: S-01 in #48, S-03 in #50).
- **Abweichung Ist ↔ Soll:** nicht bestimmbar (kein Ist-Kandidat); der Ist-`deadlineEvent` ist die einzige belegte Verwandtschaft (R-OBJ-008).
- **Offen (Soll):** Zustandsrepräsentation und persistierte Einmaligkeit (technisch; Kandidat C1-START, [PR #49](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/49), unabhängig zu reviewen bleibt C1-OPEN-08). Die Reihenfolge der Freigaben am Aktivierungsbeginn ist durch S-01 fachlich beantwortet.

### R-OBJ-012 · Optionales Kräftebudget (nur Soll)
- **Profil:** nicht als Ist-Kandidat erfasst (Alt: `forceBudgetWeight`, `unt.md` R-UNT-002); Soll-Eintrag.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [DP-08e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559581798)):** Explizite Missionswahl: **kein Kräftebudget** oder **Kräftebudget je Seite** (Grenzen dürfen zwischen Angreifer und Verteidiger verschieden sein). Das Budget ist **Aufstellungs-/Missionsvalidierung**, kein laufendes Punktekonto und keine Nachkauf-/Respawnmöglichkeit. Bei aktivem Budget zählen **Startaufstellung und sämtliche geplanten Verstärkungen** (auch nur bedingt freigegebene Wellen); jede Einheit genau einmal; eingeschiffte Infanterie/Drohnen zählen zusätzlich zum Träger; Verluste und endgültig ausgefallene Wellen erstatten keine Punkte; jeder mitgezählte Typ braucht einen festgelegten Aufstellungswert (fehlend = Fehler, kein 0/1); Editor und Spielstart verwenden dieselbe Rechnung; überbudgetierte Aufstellungen werden abgelehnt, nicht gekürzt. **Aufstellungswerte:** erste Spieltestpreise für alle 26 Typen liegen vor ([PTS-03](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586566705) und `unt.md` R-UNT-001); lebende Truppen und Aufstellungskosten sind verschiedene Mengen.
- **Abweichung Ist ↔ Soll:** Das Ist kennt typkonstante Gewichte `forceBudgetWeight` (für die vier Systemplattformen fehlend); die Mechanik (Start + Reserven + Cargo, keine Erstattung) ist im Ist nicht als Regel belegt.
- **Offen (Soll):** Bruchdarstellung/Versionsbindung, Referenzprüfung und Validatorform (technisch); Balance der Preise nicht belegt.

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Gleichzeitiger Verlust Spieler und Feindkern | CORE: Feind siegt (Codebeleg `:91`); LEGACY: `false` (T-VM `:117-136`); gleiches Ergebnis in verschiedener Form |
| Spieler ausgelöscht, Feindkern lebt | LEGACY: T-VM; B3a-Probe: T-PROBE `rest-ogre-defeat:81-92`; allgemeiner CORE: nur Codebeleg |
| Kern fällt, andere Feinde leben | LEGACY: T-VM `objective-probe:107-115`; CORE: nur Codebeleg |
| Mehrere feindliche Kerne | CORE: alle zählen; LEGACY: nur der erste (Codebelege), unterschiedlich. **Soll:** genau ein markierter Kern ([DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591)) |
| Zielverlust durch Ramm-/Transportweg | unbelegt (CORE-Prüfung nur im Schusspfad). **Soll:** Prüfung nach jedem vollständigen Regelschritt ([DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591)) |
| Spielende nach Phasenwechsel ohne Schuss | CORE keine Prüfung, Test fehlt; FULL Prüfung nach GEV (nur Code) |
| Gleichzeitige Auslöschung beider Seiten | `draw` nur bei `eliminate-opponent`, T-FULL `full-shared-phases:157-176` |
| Konkurrenz Kern-Ziel und Szenario-Zuglimit | FULL: Deadline-Entfernung vor Sieg; Limit-Niederlage am Feindzugende (T-FULL `full-draft-core-deadline:121-163`) |

## 3. Entscheidungen, die Verträge blockieren

Belegte Altunterschiede (CORE vs. LEGACY, klassisch vs. FULL) sind Migrationseinordnung. Stand der Soll-Nachführung (10.12.2026): fachlich entschieden OBJ-D1…D6; offen bleibt die technische Abbildung (Vertrag, C1-OPEN-08).

1. **OBJ-D1:** Zielarten im Basisregelwerk. **Entschieden durch** [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591), [OBJ-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585611259): genau eine von drei Zielarten je Mission (Kernmission, Kern plus Verteidiger, symmetrische Vernichtung mit Unentschieden); Szenarioziele darüber hinaus nicht gewählt.
2. **OBJ-D2** (= TRN-D6): Zeitpunkt der Siegprüfung. **Entschieden durch** [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591): nach jedem vollständig abgeschlossenen Regelschritt; technische Abbildung offen.
3. **OBJ-D3:** Mehrere Kerne. **Entschieden durch** [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591): genau ein ausdrücklich markierter Verteidigerkern; Mehrkernmissionen nicht freigegeben.
4. **OBJ-D4:** „nicht handlungsfähig, aber nicht zerstört“. **Entschieden durch** [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591): gilt nicht automatisch als verloren; es zählen Truppen, Gebäude reichen allein nicht ([FR-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588030430)).
5. **OBJ-D5:** Ausstehende Wellen/Verstärkung. **Entschieden durch** [DP-08c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558828121) und [OBJ-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708): zählen nicht als lebende Truppen, für alle drei Zielarten.
6. **OBJ-D6** (= TRN-D5): Szenario-Zuglimit/Deadline. **Entschieden durch** [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086) und [OBJ-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708): ausdrückliche Missionswahl (kein Limit oder N vollständige Runden), getrennt von der Zeit (B-4/DP-10).
