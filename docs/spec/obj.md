# SPEC-A · Sieg- und Niederlagebedingungen — Ist-Kandidaten (OBJ)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“, keiner ist eine Soll-Regel.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Pfade/Zeilen beziehen sich auf diesen Stand.
- **Format und Profile:** wie `docs/spec/trn.md` (CORE / LEGACY / FULL). Ausgelassene Profile und Dateien stehen dort in Abschnitt 1.
- Es wurden keine Tests ausgeführt; „Beleg“ heißt: Testdatei und Zeile gelesen, nicht gelaufen.
- Die Profile wurden nicht zu einer Regel geglättet. Besonders: CORE kennt **nur** Kern-Sieg; die Zielarten `core-and-escort`, `eliminate-opponent`, `learning` gibt es nur in LEGACY/FULL.

## 1. Kandidaten

### R-OBJ-001 · Kernspiel: Sieg durch Zerstörung des feindlichen Kerns
- **Profil:** CORE (Neutralkern) und LEGACY-Ziel `core`.
- **Beschreibung:** Das Spiel läuft, solange mindestens eine Spielereinheit lebt **und** mindestens eine feindliche Kerneinheit lebt. Sobald eine der beiden Bedingungen entfällt, endet das Spiel; Sieger ist der Spieler, wenn noch eine Spielereinheit lebt, sonst der Feind.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `src/core/game-core.mjs:87-94` (`updateVictory`); LEGACY `game.js:96-111` (`objectiveSnapshot`, `core`-Zweig mit `requiresCore:true`, `requiresPlayerSurvival:true`).
- **Beleg:** `tests/core-game.test.mjs:28` (Ereignis `GameEnded`, Sieger `player`); `tests/core-iron-dust-objective-probe.test.mjs:107-115` (Kern fällt → Sieg, auch wenn andere Feinde leben).
- **Abweichung:** In CORE ist „Feind-Kern lebt nicht“ der einzige Zielzweig; in LEGACY steuert ein Profilobjekt (`victoryProfile`, `game.js:84-95`) die Bedingung.
- **Offen (Soll):** „Kern“ als Einheitenmerkmal (`core`-Flag) oder als Szenarioziel? Welche Einheit ist Kern bei mehreren?

### R-OBJ-002 · Zeitpunkt der Siegprüfung (CORE)
- **Profil:** CORE.
- **Beschreibung:** Die Prüfung läuft am Ende jedes aufgelösten Schusses/Artillerieschusses (für beide Teams). Phasenwechsel und Bewegung lösen keine Prüfung aus. Nach Spielende werden weitere Befehle mit `GAME_ENDED` abgelehnt.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:430` (einziger Aufruf von `updateVictory`), `:149` (Ablehnung).
- **Beleg:** `tests/core-iron-dust-rest-ogre-defeat.test.mjs:81-92`; `tests/core-game.test.mjs:28`.
- **Offen (Soll):** Soll auch Ramm-/Aufprallschaden, Transportverlust oder andere Zerstörungswege prüfen? Im gelesenen Code löst nur der Schusspfad die Prüfung aus; Ramm-Pfade in CORE **unbelegt**.

### R-OBJ-003 · Niederlage: alle Spielereinheiten zerstört
- **Profil:** CORE, LEGACY (`requiresPlayerSurvival`).
- **Beschreibung:** Gibt es keine lebende Spielereinheit mehr, ist der Spieler besiegt — auch wenn im selben Moment der Feind-Kern fällt (Niederlage hat Vorrang). Deaktivierte Einheiten zählen als lebend, solange `hp > 0`.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:88-93` (`winner = playerAlive ? 'player' : 'enemy'`); LEGACY `game.js:106` (`requiresPlayerSurvival && !playerAlive ? false`).
- **Beleg:** `tests/core-iron-dust-objective-probe.test.mjs:117-136` (gleichzeitiger Verlust → `outcome:false`); `tests/core-iron-dust-rest-ogre-defeat.test.mjs:81-92` (letzte Spielereinheit zerstört → `winner:'enemy'`) und `:94` (weitere Spieler halten das Spiel offen).
- **Abweichung:** CORE liefert bei gleichzeitigem Ende den Feind als Sieger (Zeile 91). LEGACY kennt zusätzlich ein **Unentschieden** (R-OBJ-005), nur für `eliminate-opponent`.
- **Offen (Soll):** Zählt „unfähig zu handeln“ (z. B. vollständig deaktiviert / hilflos) als verloren? Der Test `:117` nennt „helplessness“; dort fällt nur der Ogre (hilflos), andere Spielereinheiten leben → Spiel läuft weiter (`outcome:null`); der Fall „einzige Einheit hilflos“ ist unbelegt. Regelbuch-Abgleich fehlt.

### R-OBJ-004 · Zeitpunkt der Siegprüfung (LEGACY)
- **Profil:** LEGACY.
- **Beschreibung:** Nach einem Spielerschuss wird sofort geprüft (`checkVictory`). Beim Feindzug werden die Feindschüsse (`enemyFire`-Varianten in `combat-feedback.js`/`ogre-runtime.js`) ohne eigene Siegprüfung gelesen; geprüft wird am **Ende** des Feindzugs in `finishEnemyTurn` (`gameOver || full?.enemyEnd() || checkVictory()`). Bei Ende wird `finish(outcome)` aufgerufen und der Zug nicht fortgesetzt.
- **Status:** Ist-Kandidat — **nicht vollständig geprüft**: weitere `enemyFire`-Wrapper (`catalog-base-runtime.js:109`, `catalog-specialists-runtime.js:217`, `legacy-presentation.js:101`) wurden nicht gelesen; ein Abbruch mitten im Feindzug dort ist daher **unbelegt**.
- **Herkunft:** `game.js:283` (`checkVictory`), `:370-371` (`finishEnemyTurn`); `combat-feedback.js:60-75`, `:78-110`; `ogre-runtime.js:58-73`.
- **Beleg:** kein Test für den Feindzug-Ablauf in LEGACY gelesen → **unbelegt**.
- **Abweichung/Widerspruch zu CORE:** CORE prüft nach **jedem** Schuss (auch Feindschuss); LEGACY wartet bis Feindzug-Ende. Konsequenz laut Code: Feindeinheiten könnten nach dem Verlust des letzten Spielers weiter handeln. Verhalten **nicht** per Test bestätigt.
- **Offen (Soll):** Siegprüfung nach jedem Ereignis (CORE) oder am Zugende (LEGACY)? Blockiert Vertrag (`TRN-D6`).

### R-OBJ-005 · Zielarten in LEGACY: `core`, `core-and-escort`, `eliminate-opponent`
- **Profil:** LEGACY (`config.objectiveVersion === 1`), FULL.
- **Beschreibung:** Das Ziel wählt ein Profilobjekt:
  - `core`: Kern muss fallen.
  - `core-and-escort`: Kern **und** alle Feinde (inkl. noch ausstehender Wellenverstärkung) müssen fallen.
  - `eliminate-opponent`: alle Feinde müssen fallen, Spieler muss überleben; sind beide Seiten gleichzeitig ausgelöscht → Unentschieden (`'draw'`).
  Andere Ziele oder `objectiveVersion !== 1` werden abgelehnt (`Unsupported objective…`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:84-95` (`victoryProfile`), `:96-111` (`objectiveSnapshot`, Ergebnis `outcome`).
- **Beleg:** `core`: `core-iron-dust-objective-probe.test.mjs:71-137`. `core-and-escort`, `eliminate-opponent`, Unentschieden: **unbelegt** (kein gelesener Test).
- **Abweichung:** `eliminate-opponent` wird bei Kombination mit Wellen/Zuglimit/Deadline ausdrücklich abgelehnt (`game.js:88-90`) — keine Aussage, wie sie zusammenspielen sollen.
- **Offen (Soll):** Welche Zielarten kommen ins Basisregelwerk, welche sind Szenarioziele? Wird Unentschieden eingeführt?

### R-OBJ-006 · Rangfolge der Ergebnisse (LEGACY/FULL)
- **Profil:** LEGACY, FULL.
- **Beschreibung:** Die Rangfolge im Code ist: (1) ein von FULL gesetztes Endergebnis (`terminalOutcome`); (2) Unentschieden bei beidseitiger Auslöschung (nur `eliminate-opponent`); (3) Niederlage, wenn der Spieler nicht überlebt; (4) Spiel läuft, solange das Ziel unvollständig ist; (5) sonst Sieg. Daraus folgt: Niederlage schlägt gleichzeitigen Sieg.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:99-107` (Ausdruck `outcome = terminal!==null?terminal : bothEliminated?'draw' : …`).
- **Beleg:** nur der Fall „Niederlage vor Sieg“ bei gleichzeitigem Verlust (`core-iron-dust-objective-probe.test.mjs:117-136`); übrige Rangstufen **unbelegt**.
- **Offen (Soll):** Gilt dieselbe Rangfolge im Basisregelwerk? Sind ausstehende Wellen „lebende Feinde“ (im Code ja: `pending`)?

### R-OBJ-007 · Lernziel `learning` (Trainingsprofil)
- **Profil:** `TRAINING_FIELD_TEST_v1` — **nicht Teil dieser Aufgabe**.
- **Beschreibung:** Nur der Vollständigkeit halber: `checkVictory` gibt dort einfach „kein Spieler mehr am Leben“ zurück und ignoriert `victoryProfile`.
- **Status:** Ist-Kandidat, nur Hinweis.
- **Herkunft:** `game.js:283` (Zeilenanfang `checkVictory`), `game.js:84` (`learning`-Zweig).
- **Beleg/Offen:** nicht untersucht. Ob das Lernziel ein Spielziel oder Trainingswerkzeug ist, bleibt offen; der Browser-Standalone-Scope (kein Training) spricht für „Szenario/Tooling“ — **das ist eine Vermutung, keine Spec**.

### R-OBJ-008 · FULL: Niederlage durch Zuglimit, Deadline entfällt bei Kernverlust
- **Profil:** FULL.
- **Beschreibung:** Läuft das Zuglimit ab (R-TRN-008), endet das Spiel als Niederlage des Spielers (`finish(false)`). Ist ein `deadlineEvent` definiert, entfällt das Limit dauerhaft, sobald der Gegner-Kern tot ist. FULL ruft vor der Basis-Siegprüfung `applyDeadlineEvent()` auf.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-full-runtime.js:204-212`, `:889`, `:927-932` (Wrapper `checkVictory`).
- **Beleg:** **unbelegt**.
- **Offen (Soll):** Sind Szenarioregeln mit Zeitdruck Teil der Spec oder nur Szenarioinhalt?

### R-OBJ-009 · Spielende friert den Zustand ein; Replays
- **Profil:** CORE, FULL.
- **Beschreibung:** Nach dem Ende liefert CORE `GAME_ENDED` für Befehle und lässt Zustand/RNG unverändert. FULL schließt offene Beschusszeitfenster (`fireBoundary`), verwirft ausstehende Wellen und schreibt einen Journaleintrag `mission-end`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:149`; `catalog-full-runtime.js:937-945` (Wrapper `finish`).
- **Beleg:** `core-iron-dust-rest-ogre-defeat.test.mjs:81-92` (CORE); FULL **unbelegt**.

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Gleichzeitiger Verlust Spieler und Feind-Kern | CORE: Feind siegt (`:91`); LEGACY: `false`; **beide** per Test/Code belegt (`objective-probe:117-136`) |
| Spieler ausgelöscht, Feind-Kern lebt | belegt (`rest-ogre-defeat:81-92`) |
| Kern fällt, andere Feinde leben | belegt (`objective-probe:107-115`) |
| Zielverlust durch Ramm-/Transportweg | **unbelegt** |
| Spielende nach Phasenwechsel ohne Schuss | CORE: keine Prüfung; Test fehlt |
| Mehrere Kerne / kein Kern im Szenario | **unbelegt** (LEGACY nimmt `roster.find(core)` → erster Kern; `game.js:99`) |
| Unentschieden | nur `eliminate-opponent`, **unbelegt** |
| Konkurrierende Ziele (Kern + Zuglimit) | FULL: Kern-Sieg/-Niederlage zuerst, dann Limit (`:889`), Reihenfolge nur Code |

## 3. Entscheidungen, die Verträge blockieren

1. **OBJ-D1:** Zielarten im Basisregelwerk: nur Kern, auch Eskorte/Vernichtung/Unentschieden?
2. **OBJ-D2:** Siegprüfung: nach jedem Ereignis (CORE) oder zu festen Zeitpunkten (LEGACY)? (= `TRN-D6`)
3. **OBJ-D3:** Rangfolge bei Gleichzeitigkeit: Niederlage vor Sieg (LEGACY) vs. „Feind siegt“ (CORE) — gleich oder verschieden?
4. **OBJ-D4:** Gilt „hilflos/nicht handlungsfähig“ als verloren?
5. **OBJ-D5:** Sind Wellen/Verstärkung „lebende Feinde“?
6. **OBJ-D6:** Zuglimit/Deadline: Regel oder Szenarioattribut? (= `TRN-D5`)
