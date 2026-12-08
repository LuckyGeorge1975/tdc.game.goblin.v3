# SPEC-A · Sieg- und Niederlagebedingungen — Ist-Kandidaten (OBJ)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“, keiner ist eine Soll-Regel. Revision 2 (nach Codex-/Copilot-Review zu PR #7).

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
- **Offen (Soll):** Kern als Einheitenmerkmal oder Szenarioziel; Verhalten bei mehreren Kernen.

### R-OBJ-002 · Zeitpunkt der Siegprüfung (CORE)
- **Profil:** CORE.
- **Beschreibung:** Geprüft wird am Ende jedes aufgelösten Schusses/Artillerieschusses, für beide Teams. Phasenwechsel und Bewegung lösen keine Prüfung aus. Nach Spielende werden Befehle mit `GAME_ENDED` abgelehnt.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:430` (einziger Aufruf von `updateVictory`), `:149`.
- **Beleg:** T-CORE `core-game.test.mjs:28` (Ende nach Schuss). `GAME_ENDED`/Zustandsfreiheit im allgemeinen CORE: **nur Codebeleg**; die B3a-Probe (T-PROBE `core-iron-dust-rest-ogre-defeat.test.mjs:81-92`) belegt dasselbe nur für die Probe.
- **Offen (Soll):** Ramm-/Transport-/andere Zerstörungswege: im CORE-Code löst nur der Schusspfad die Prüfung aus; Test fehlt.

### R-OBJ-003 · Niederlage: alle Spielereinheiten zerstört
- **Profil:** CORE, LEGACY (`requiresPlayerSurvival`).
- **Beschreibung:** Lebt keine Spielereinheit mehr, ist der Spieler besiegt — auch wenn im selben Moment der feindliche Kern fällt (Niederlage vor Sieg). Deaktivierte Einheiten zählen als lebend, solange `hp > 0`.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:88-93`; LEGACY `game.js:106` (`requiresPlayerSurvival && !playerAlive ? false`).
- **Beleg:** LEGACY: T-VM `core-iron-dust-objective-probe.test.mjs:117-136` (gleichzeitiger Verlust → `outcome:false`; nur Ogre-Verlust bei lebenden Spielereinheiten → `null`). Probe-Fixture (T-PROBE, **nicht** CORE): `core-iron-dust-rest-ogre-defeat.test.mjs:81-92` — Ogre ist die einzige lebende Spielereinheit, der Angriffszyklus zerstört Laufwerke und alle Waffen (`:49-63`), erwartet wird `winner:'enemy'`; `:94` weitere Spieler halten das Spiel offen. Das belegt den Fall „einzige Einheit hilflos“ für die B3a-Probe. Allgemeiner CORE: nur Codebeleg (`:88-93`).
- **Abweichung:** CORE liefert bei gleichzeitigem Ende den Feind als Sieger (Spieler tot), LEGACY `false`: im Zweiteam-Kernspiel dasselbe Ergebnis in unterschiedlicher Datenform, **kein** belegter Regelkonflikt. Ein Unentschieden gibt es nur im Vernichtungsziel (R-OBJ-005).
- **Offen (Soll):** Ob „hilflos, aber nicht zerstört“ allgemein als verloren gilt, ist Soll (OBJ-D4); die Probe zeigt nur, dass dort alle Systeme zerstört → Einheit tot.

### R-OBJ-004 · Zeitpunkt der Siegprüfung (klassisches LEGACY)
- **Profil:** LEGACY (klassisch). **Nicht** für FULL gültig (R-OBJ-010).
- **Beschreibung:** Nach einem Spielerschuss wird sofort geprüft (`checkVictory`). Feindschüsse in den gelesenen `enemyFire`-Varianten rufen **keine** eigene Siegprüfung auf; geprüft wird am **Ende** des Feindzugs in `finishEnemyTurn`. Bei Ende: `finish(outcome)`, der Zug wird nicht fortgesetzt.
- **Status:** Ist-Kandidat — auf den gelesenen klassischen Pfad begrenzt: weitere `enemyFire`-Wrapper (`catalog-base-runtime.js:109`, `catalog-specialists-runtime.js:217`, `legacy-presentation.js:101`) wurden nicht gelesen.
- **Herkunft:** `game.js:283` (`checkVictory`), `:370-371`; `combat-feedback.js:60-75,78-110`; `ogre-runtime.js:58-73`.
- **Beleg:** T-VM `core-iron-dust-enemy-phase-probe.test.mjs:30-110` stubbt `checkVictory` (Feindaktionen ohnehin nicht abgedeckt) — daher **kein** Beleg für Siegprüfung im Feindzug; nur Codebeleg.
- **Abweichung:** CORE prüft nach jedem Schuss (R-OBJ-002); klassisches LEGACY am Feindzugende; Folge laut Code: Feindeinheiten könnten nach dem Verlust des letzten Spielers weiter handeln (nicht per Test bestätigt).
- **Offen (Soll):** OBJ-D2.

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
- **Offen (Soll):** Welche Zielarten gehören ins Basisregelwerk, welche sind Szenarioziele? Das Unentschieden ist die einzige belegte Ergebnisform neben Sieg/Niederlage.

### R-OBJ-006 · Rangfolge der Ergebnisse (LEGACY/FULL)
- **Profil:** LEGACY, FULL.
- **Beschreibung:** Rangfolge im Code: (1) von FULL gesetztes Endergebnis (`terminalOutcome`); (2) `draw` bei beidseitiger Auslöschung (nur `eliminate-opponent`); (3) Niederlage, wenn der Spieler nicht überlebt; (4) Spiel läuft, solange das Ziel unvollständig; (5) sonst Sieg. Niederlage schlägt also gleichzeitigen Sieg.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:99-107`.
- **Beleg:** T-VM `core-iron-dust-objective-probe.test.mjs:117-136` (Niederlage vor Sieg); `draw`: T-FULL `full-shared-phases.test.mjs:157-176`. Stufe (1) Vorrang von `terminalOutcome`: nur Code.
- **Offen (Soll):** Gilt dieselbe Rangfolge im Basisregelwerk? Zählen ausstehende Wellen als lebende Feinde (im Code ja, `pending`)?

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
- **Offen (Soll):** Basisregel oder Szenarioattribut? (= TRN-D5)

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

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Gleichzeitiger Verlust Spieler und Feindkern | CORE: Feind siegt (Codebeleg `:91`); LEGACY: `false` (T-VM `:117-136`); gleiches Ergebnis in verschiedener Form |
| Spieler ausgelöscht, Feindkern lebt | LEGACY: T-VM; B3a-Probe: T-PROBE `rest-ogre-defeat:81-92`; allgemeiner CORE: nur Codebeleg |
| Kern fällt, andere Feinde leben | LEGACY: T-VM `objective-probe:107-115`; CORE: nur Codebeleg |
| Mehrere feindliche Kerne | CORE: alle zählen; LEGACY: nur der erste (Codebelege), unterschiedlich |
| Zielverlust durch Ramm-/Transportweg | unbelegt (CORE-Prüfung nur im Schusspfad) |
| Spielende nach Phasenwechsel ohne Schuss | CORE keine Prüfung, Test fehlt; FULL Prüfung nach GEV (nur Code) |
| Gleichzeitige Auslöschung beider Seiten | `draw` nur bei `eliminate-opponent`, T-FULL `full-shared-phases:157-176` |
| Konkurrenz Kern-Ziel und Szenario-Zuglimit | FULL: Deadline-Entfernung vor Sieg; Limit-Niederlage am Feindzugende (T-FULL `full-draft-core-deadline:121-163`) |

## 3. Entscheidungen, die Verträge blockieren

Belegte Altunterschiede (CORE vs. LEGACY, klassisch vs. FULL) sind Migrationseinordnung. Offene Soll-Fragen:

1. **OBJ-D1:** Zielarten im Basisregelwerk (nur Kern; Eskorte; Vernichtung mit `draw`)?
2. **OBJ-D2** (= TRN-D6): Welche regelwirksamen Aktionen und Übergänge lösen im Soll eine Siegprüfung aus? Ist: CORE nach aufgelösten Schüssen; klassisches LEGACY nach Spielerschüssen und am Feindzugende; natives FULL nach `CatalogFire` beider Seiten und zusätzlich nach GEV. Andere Schadenswege sind nicht vollständig geprüft. Keine pauschale Ist-Aussage „nach jedem Ereignis“ oder „FULL nur am Zugende“ (R-OBJ-002/004/010).
3. **OBJ-D3:** Mehrere Kerne: alle (CORE) oder erster (LEGACY)? *(ersetzt die frühere Frage nach „Niederlage vs. Feind siegt“, die im Zweiteam-Kernspiel dasselbe Ergebnis meint.)*
4. **OBJ-D4:** Gilt „nicht handlungsfähig, aber nicht zerstört“ als verloren?
5. **OBJ-D5:** Zählen ausstehende Wellen/Verstärkung als lebende Feinde?
6. **OBJ-D6** (= TRN-D5): Szenario-Zuglimit/Deadline als Regel oder Szenarioattribut — getrennt von Multiplayer-Zugzeit (B-4).
