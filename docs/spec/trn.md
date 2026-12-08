# SPEC-A · Züge und Phasen — Ist-Kandidaten (TRN)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“ und kein Eintrag ist eine Soll-Regel.
Er beschreibt nur, was der Altbestand an der unten gepinnten Revision tut.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Alle Pfade/Zeilen beziehen sich auf diesen Stand.
- **Format:** je Kandidat Profil/Geltungsbereich · Beschreibung (eigene Worte) · Status · Herkunft · Test-/Fixture-Beleg · Abweichungen/Widersprüche · offene Soll-Entscheidung.
- Zielbild: `docs/spec/README.md`. Siegbedingungen stehen in `docs/spec/obj.md`.
- Es wurden keine Tests ausgeführt; „Beleg“ heißt: Testdatei und Zeile gelesen, nicht gelaufen.

## 1. Profile und Geltungsbereiche

| Kürzel | Pfad im Altrepo | Rolle |
|---|---|---|
| **CORE** | `src/core/game-core.mjs` (+ `CONTRACT.md`) | neutraler, deterministischer `dispatch(state, command)`-Kern v1–v3 |
| **LEGACY** | `game.js` (Browser-Hauptpfad, Profil `FIELD_TEST_LEGACY_v1`) | gewachsene UI-nahe Spielschleife mit Menschen-Spieler und Feind-KI |
| **FULL** | `catalog-full-runtime.js` (Profil `FULL_CATALOG_v1`) | Vollkatalog-Laufzeit mit Zuglimit/Deadline/Wellen, hängt sich per Wrapper an LEGACY |

**Nicht erfasst (bewusst ausgelassen, in dieser Aufgabe nicht gelesen):** `TRAINING_FIELD_TEST_v1` (Lernziel, nur Spielerüberleben geprüft, s. `obj.md` R-OBJ-007), `CATALOG_*_PILOT`-Profile, `catalog-specialists-runtime.js` / `catalog-base-runtime.js` (Transport/Spezialisten) außer als Wrapper-Fundstelle, `artillery-pilot-runtime.js`, `siege-pilot-runtime.js`, `siegebreaker-weapons.js`, `strategic-missile.js`, Supercover-Proben, `full-phase-lifecycle.mjs` (UI-/KI-Sitzungslebenszyklus, keine Regel). Die Profile wurden **nicht** zu einer Regel geglättet; wo sie abweichen, steht es beim Kandidaten.

## 2. Kandidaten

### R-TRN-001 · Phasenfolge innerhalb eines Teamzugs
- **Profil:** CORE.
- **Beschreibung:** Ein Teamzug besteht aus den Phasen Bewegung → Feuer → GEV (zweite Bewegung); `EndPhase` schaltet genau eine Stufe weiter.
- **Status:** Ist-Kandidat.
- **Herkunft:** `src/core/game-core.mjs:105-109` (`nextPhaseInfo`), Phasenwechsel ab ≈`:360`; `src/core/CONTRACT.md` (Abschnitt `dispatch`).
- **Beleg:** `tests/core-game.test.mjs:79-87` (Reihenfolge fire → gev → movement, danach Teamwechsel).
- **Abweichung:** LEGACY führt `turnPhase` getrennt (`game.js`, `phaseCanAct` :513, `advanceNativePlayerPhase` :545); Gleichheit mit CORE nur für Menschenzug **unbelegt** (nicht gegengelesen).
- **Offen (Soll):** Ist GEV eine eigene Phase für alle Einheiten oder nur für GEV-Einheiten? Regelbuch-Abgleich fehlt.

### R-TRN-002 · Teamwechsel und Zugzähler
- **Profil:** CORE.
- **Beschreibung:** Nach der GEV-Phase wechselt das aktive Team (Spieler ↔ Feind) und die Phase beginnt wieder bei Bewegung. Die Zugnummer steigt **nur**, wenn danach das Spielerteam aktiv wird. Der Feind spielt also innerhalb derselben Zugnummer nach dem Spieler.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:105-109`; `CONTRACT.md`: „nach dessen gev-Phase beginnt die nächste Zugnummer“.
- **Beleg:** `tests/core-game.test.mjs:79-87` (nach drei `EndPhase`: aktiv=enemy, turn=1). Die Inkrementierung beim Rückwechsel zum Spieler ist **nur aus dem Code** belegt, nicht durch einen gelesenen Test.
- **Offen (Soll):** Wer beginnt (Spieler/Feind), und zählt „Zug“ ein Team-Paar oder je Team?

### R-TRN-003 · Beginn des Teamzugs: Einheiten zurücksetzen und Erholung
- **Profil:** CORE.
- **Beschreibung:** Beim Eintritt in die Bewegungsphase eines Teams (nach `gev` des Vorgängers) werden `moved/fired/secondMoved` der Einheiten dieses Teams zurückgesetzt. Deaktivierte Einheiten werden wieder aktiv, wenn `disabledUntil <= neue Zugnummer`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:362-372`; Setzen von `disabledUntil` bei Ergebnis „D“: `:418` (`turn + 1` bei Spielerangriff, `turn + 2` bei Feindangriff).
- **Beleg:** Ereignis `UnitRecovered` im Code; ein gezielter Test hierfür wurde **nicht** gefunden/gelesen → **unbelegt**.
- **Abweichung:** LEGACY erholt über `recoverDisabled(team)` mit Vergleich `disabledUntil<=turn` (`game.js` bei `enemyTurn` ≈:433 für Feind, `finishEnemyTurn` :376 für Spieler). Zeitpunkt relativ zum Zugzähler ist in beiden Pfaden ähnlich, aber nicht identisch geprüft: In CORE hängt der Zähler am Spielerrückwechsel (R-TRN-002), in LEGACY wird `turn++` vor `recoverDisabled('player')` ausgeführt (`game.js:374-376`).
- **Offen (Soll):** Dauer „deaktiviert“ in Zügen; Asymmetrie 1 (Spieler) vs. 2 (Feind) beabsichtigt?

### R-TRN-004 · Aktion nur für aktives Team in passender Phase
- **Profil:** CORE.
- **Beschreibung:** Befehle werden abgelehnt, wenn die Einheit nicht dem Befehlsgeber gehört, zerstört, deaktiviert oder eingeschifft ist, das Spiel beendet ist (`GAME_ENDED`) oder die Aktion verbraucht ist (`ACTION_SPENT`). Abgelehnte Befehle verändern Zustand und RNG nicht.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:96-103` (`validateActor`), `:149` (`GAME_ENDED`); `CONTRACT.md`.
- **Beleg:** `tests/core-game.test.mjs:20-30` (`ACTION_SPENT`); `tests/core-iron-dust-rest-ogre-defeat.test.mjs:81-92` (`GAME_ENDED`, Zustand unverändert).
- **Offen (Soll):** Fehlercodes/Vertragsform gehören in den Vertrag (SPEC-Vertragsrunde), nicht in die Regel.

### R-TRN-005 · Feindzug in LEGACY
- **Profil:** LEGACY.
- **Beschreibung:** Der Feindzug läuft als Block: Erholung der Feindeinheiten, Wechsel in Phase „enemy“, Feindeinheiten handeln nacheinander (bewegen/feuern bzw. halten Position), danach `finishEnemyTurn`. Ist das Spiel dann nicht beendet, beginnt der Spielerzug: Spieleraktionen zurücksetzen, `turn++`, Erholung der Spielereinheiten, Phase Bewegung.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:370-390` (`finishEnemyTurn`), `:396-440` (`enemyTurn`, Start inkl. `recoverDisabled('enemy')` ≈:433).
- **Beleg:** `tests/core-iron-dust-enemy-phase-probe.test.mjs` (CORE-Probe der Feindphase, **nicht** der LEGACY-Schleife) — LEGACY-Ablauf direkt **unbelegt**.
- **Abweichung/Widerspruch zu CORE:** CORE kennt für den Feind dieselben drei Phasen wie für den Spieler (R-TRN-001); LEGACY kennt eine einzige Feindphase `turnPhase==='enemy'`. Beide Modelle koexistieren im Altrepo.
- **Offen (Soll):** Handelt der Feind phasenweise (Bewegung/Feuer/GEV) oder in einem Block?

### R-TRN-006 · Spielerphasen in LEGACY und Phasenautomatik
- **Profil:** LEGACY.
- **Beschreibung:** Der Spieler durchläuft Bewegung → Feuer → GEV; `phaseCanAct` entscheidet, ob eine Einheit in der Phase noch handeln kann (nicht tot, nicht deaktiviert, nicht Phase „enemy“). Optional rückt die Phase automatisch vor, wenn keine Einheit mehr bereit ist (`maybeAutoAdvancePhase`); nach einem Spielerschuss wird zuerst die Siegprüfung gemacht, dann ggf. automatisch vorgerückt.
- **Status:** Ist-Kandidat (UI-gesteuerte Komfortfunktion; ob Regel oder UI-Verhalten ist **offen**).
- **Herkunft:** `game.js:282` (`maybeAutoAdvancePhase`), `:513` (`phaseCanAct`), `:543-560` (`phaseReadyForEnemy`, `advanceNativePlayerPhase`); `combat-feedback.js:60-75` (Schuss → `checkVictory()` → `maybeAutoAdvancePhase()`).
- **Beleg:** `tests/catalog-full-phase-skip.test.mjs:8-10` (Auto-Phase im FULL-Pfad, UI-Benachrichtigung). Aussagen zur Regel selbst: **unbelegt**.
- **Offen (Soll):** Automatisches Weiterschalten ist Client-Verhalten (nicht Regel)? Erfordert Entscheidung vor Vertrag.

### R-TRN-007 · `EndPhase` als expliziter Befehl; Teams werden vom Aufrufer gesteuert
- **Profil:** CORE.
- **Beschreibung:** `EndPhase` ist der einzige Weg, eine Phase zu beenden. Der Kern enthält keine KI; im ersten Schnitt sendet der Aufrufer auch Feindbefehle.
- **Status:** Ist-Kandidat.
- **Herkunft:** `CONTRACT.md` (Absatz zu `EndPhase`); `game-core.mjs` (Befehlsverarbeitung).
- **Beleg:** `tests/core-game.test.mjs:60,72,82`.
- **Offen (Soll):** Darf ein Spieler Phasen überspringen/auslassen, wenn Aktionen verfügbar sind? CORE erlaubt es, LEGACY-UI ggf. nicht — **Abweichung nicht abschließend geprüft**.

### R-TRN-008 · FULL: Zugzählung je Seite, Zuglimit, Deadline
- **Profil:** FULL (`FULL_CATALOG_v1`), nur wenn Szenario ein Limit definiert.
- **Beschreibung:** FULL zählt abgeschlossene eigene Züge je Seite (`ownTurns`). Hat das Szenario ein `turnLimit` und hat der Feind dieses Limit an abgeschlossenen Zügen erreicht, endet das Spiel am Ende des Feindzugs als Niederlage des Spielers, sofern nicht vorher gewonnen/verloren. Ein `deadlineEvent` entfernt das Limit, sobald der Gegner-Kern tot ist.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-full-runtime.js:200-201` (`turnLimit`), `:204-212` (`applyDeadlineEvent`), `:889` (`enemyEnd`), `:48` (Anfangszustand `ownTurns`).
- **Beleg:** keiner der gelesenen Tests prüft das Zuglimit direkt → **unbelegt** (Tests im Altrepo dazu nicht gesucht).
- **Abweichung:** CORE kennt kein Zuglimit. Kombination mit `eliminate-opponent` wird in LEGACY ausdrücklich abgelehnt (`game.js:84-93`).
- **Offen (Soll):** Gehört ein Zeitlimit zum Basisregelwerk oder nur zu Szenarien? Zählung ab wann?

## 3. Randfälle

| Randfall | Stand | Fundstelle |
|---|---|---|
| Phasenwechsel innerhalb eines Teams | belegt für CORE (R-TRN-001) | `core-game.test.mjs:79` |
| Spielerwechsel (Spieler→Feind→Spieler) | CORE: belegt bis Feindbeginn; Zugzähler-Inkrement nur Code | R-TRN-002 |
| `EndPhase` nach Spielende | belegt: `GAME_ENDED`, Zustand unverändert | `core-iron-dust-rest-ogre-defeat.test.mjs:81-92` |
| Spielende mitten im Feindzug | CORE: nach jedem aufgelösten Schuss geprüft (`obj.md` R-OBJ-002); LEGACY: nicht nach jedem Feindschuss, s. R-OBJ-004 | |
| Spielende bei Phasenübergang (ohne Schuss) | CORE: **nicht** geprüft (`updateVictory` nur am Ende der Schusslogik `:430`); Test **fehlt** | |
| Erholung deaktivierter Einheiten über Teamgrenze | Code ja, Test **unbelegt** | R-TRN-003 |
| Mehrere gleichzeitige Spieler (>2 Teams) | nur Teams `player`/`enemy` gelesen; Mehrspielerfall **unbelegt** | |

## 4. Entscheidungen, die Verträge blockieren

1. **TRN-D1:** Phasenmodell des Feindes: dieselben drei Phasen wie der Spieler (CORE) oder ein Block (LEGACY)?
2. **TRN-D2:** Zugnummer: pro Spieler-Feind-Paar (CORE) — und wer beginnt?
3. **TRN-D3:** Dauer der Deaktivierung und Asymmetrie 1 vs. 2 Züge.
4. **TRN-D4:** Gehört Phasenautomatik zur Regel oder zum Client? (beeinflusst `EndPhase`-Vertrag und Zeitbudget pro Spielerrunde)
5. **TRN-D5:** Zuglimit/Deadline: Basisregel oder Szenarioattribut?
6. **TRN-D6:** Siegprüfung nach jedem Ereignis oder nur zu festen Zeitpunkten (siehe `obj.md`)?
