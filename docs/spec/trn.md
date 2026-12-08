# SPEC-A · Züge und Phasen — Ist-Kandidaten (TRN)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“ und kein Eintrag ist eine Soll-Regel.
Er beschreibt nur, was der Altbestand an der unten gepinnten Revision tut. Revision 2 (nach Codex-/Copilot-Review zu PR #7).

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Alle Pfade/Zeilen beziehen sich auf diesen Stand.
- **Format:** je Kandidat Profil/Geltungsbereich · Beschreibung (eigene Worte) · Status · Herkunft · Beleg · Abweichungen/Widersprüche · offene Soll-Entscheidung.
- Siegbedingungen: `docs/spec/obj.md`. Zielbild des Formats: `docs/spec/README.md`.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Testdatei und Zeilen gelesen, nicht gelaufen.

## 1. Profile, Geltungsbereiche und Belegarten

| Kürzel | Pfad im Altrepo | Rolle |
|---|---|---|
| **CORE** | `src/core/game-core.mjs` (+ `CONTRACT.md`) | neutraler, deterministischer `dispatch(state, command)`-Kern |
| **LEGACY (klassisch)** | `game.js`, Profil `FIELD_TEST_LEGACY_v1`, ohne aktive FULL-Sitzung | gewachsene UI-nahe Schleife; Feind als ein Block |
| **FULL (nativ)** | `catalog-full-runtime.js`, Profil `FULL_CATALOG_v1` | Vollkatalog-Laufzeit; bei aktiver Sitzung verzweigt `enemyTurn` zu `advancePhase()` (`game.js:388-389`) |

Belegarten — Testbelege werden **nicht** vermischt:

| Kürzel | Bedeutung | Gilt als Beleg für |
|---|---|---|
| **T-CORE** | Test gegen `game-core.mjs` (`core-game.test.mjs`, `core-phase.test.mjs`) | CORE |
| **T-PROBE** | Test gegen separate Probe-Module in `src/core/iron-dust-*-probe.mjs` (z. B. Objective-, Enemy-Phase-, B3a-Action-Probe); diese lehnen `createGame` ausdrücklich ab (`UNSUPPORTED_RULE_PROFILE`) | nur die Probe, **nicht** CORE |
| **T-VM** | Test lädt Funktionen aus `game.js` in eine VM und führt sie aus | begrenzt LEGACY (nur die extrahierten Funktionen, mit Stubs) |
| **T-FULL** | Test gegen `catalog-full-runtime.js`/Editor-Draft | FULL |
| **Code** | nur Quelltext gelesen, kein passender Test gefunden/gelesen | „nur Codebeleg“ |

**Nicht vollständig erfasst:** `TRAINING_FIELD_TEST_v1`, `CATALOG_*_PILOT`-Profile, Spezialisten/Transport sowie `artillery-pilot-runtime.js`, `siege-pilot-runtime.js`, `siegebreaker-weapons.js`, `strategic-missile.js`, Supercover-Proben und `full-phase-lifecycle.mjs` (Sitzungssteuerung). Aus `catalog-specialists-runtime.js` ist für OBJ nur der native `CatalogFire`-Siegprüfpfad gelesen (R-OBJ-010); das ist keine vollständige Prüfung des Moduls oder seiner `enemyFire`-Wrapper. `catalog-base-runtime.js` bleibt ausgelassen. Profile wurden nicht zu einer Regel geglättet.

## 2. Kandidaten

### R-TRN-001 · Phasenfolge innerhalb eines Teamzugs
- **Profil:** CORE; gleiche Folge in FULL (R-TRN-009).
- **Beschreibung:** Ein Teamzug besteht aus Bewegung → Feuer → GEV (zweite Bewegung); `EndPhase` schaltet genau eine Stufe weiter.
- **Status:** Ist-Kandidat.
- **Herkunft:** `src/core/game-core.mjs:105-109` (`nextPhaseInfo`), Phasenwechsel ≈`:360-372`; `src/core/CONTRACT.md`.
- **Beleg:** T-CORE `core-game.test.mjs:79-87`; `core-phase.test.mjs:82-118`.
- **Abweichung:** Klassisches LEGACY kennt für den Feind keine drei Phasen (R-TRN-005).
- **Offen (Soll):** Ist GEV eine Phase für alle Einheiten oder nur GEV-Einheiten (Regelbuch-Abgleich fehlt)?

### R-TRN-002 · Teamwechsel und Zugzähler
- **Profil:** CORE; FULL gleichwertig (`catalog-full-runtime.js:334-353`).
- **Beschreibung:** Nach der GEV-Phase wechselt das aktive Team; Phase beginnt bei Bewegung. Die Zugnummer steigt nur beim Wechsel zurück zum Spieler. Der Feind spielt also innerhalb derselben Nummer nach dem Spieler.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:105-109`; `CONTRACT.md`; FULL `:344-345` (`if(phase==='player')turn++`).
- **Beleg:** T-CORE `core-game.test.mjs:79-87` (aktiv=enemy, turn=1); `core-phase.test.mjs:82-118` (Spielerbeginn `turn===2`); T-FULL `full-shared-phases.test.mjs:29-55` (nach beiden Seiten Zug 2, Seite player).
- **Offen (Soll):** Wer beginnt; zählt „Zug“ ein Team-Paar oder je Team?

### R-TRN-003 · Beginn des Teamzugs: Zurücksetzen und Erholung
- **Profil:** CORE (FULL: `recoverDisabled(phase)` und `resetActionState()` im selben Übergang, `catalog-full-runtime.js:348-350`).
- **Beschreibung:** Beim Eintritt in die Bewegungsphase eines Teams werden `moved/fired/secondMoved` seiner Einheiten zurückgesetzt. Deaktivierte Einheiten werden wieder aktiv, wenn `disabledUntil <= aktuelle Zugnummer`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:362-372`; Setzen von `disabledUntil` bei Ergebnis „D“: `:418` (`turn + 1` bei Spielerangriff, `turn + 2` bei Feindangriff).
- **Beleg:** T-CORE `core-phase.test.mjs:82-118`: Spieler deaktiviert Feindfahrzeug (`disabledUntil` 2), Rücksetzen nur des aktiven Teams, `UnitRecovered` für den Feind zu Beginn seiner nächsten Aktivierung (Zug 2); Feind deaktiviert Spielerfahrzeug (`disabledUntil` 3), `UNIT_DISABLED` in Zug 2, Erholung in Zug 3.
- **Befund zur Dauer:** Die Offsets `+1`/`+2` sind Datenform: In beiden Fällen entfällt die **erste eigene Aktivierung** des getroffenen Teams nach dem Treffer; die Erholung erfolgt am Beginn der **darauffolgenden** eigenen Aktivierung (Beispiele: Spielerschuss in Runde 1 → Feind noch deaktiviert zu Beginn der Runde 1, erholt zu Beginn der Runde 2; Feindschuss in Runde 1 → Spieler noch deaktiviert zu Beginn der Runde 2, erholt zu Beginn der Runde 3). Eine fachliche Asymmetrie ist damit **nicht** belegt (siehe TRN-D3).
- **Abweichung:** Klassisches LEGACY ruft `turn++` vor `recoverDisabled('player')` (`game.js:374-376`) und `recoverDisabled('enemy')` am Feindzugbeginn (≈`:433`); relativer Effekt zu CORE nur Code, kein Test.
- **Soll (bestätigt, #20, 08.12.2026) (DMG-D4):** Fristen und Erholung folgen dem O.G.R.E.-Muster (Ursache, Zugfolge); die Beschreibung braucht eindeutige Phasen- und Zuggrenzen. Gelände-Deaktivierung schließt den Erholungswurf zu Beginn des nächsten eigenen Zuges ein (`ter.md` R-TER-007).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §4.02 Schritt 1: (a) alle vor dem letzten Gegnerzug durch Rammen oder gegnerisches Feuer deaktivierten eigenen Einheiten erholen automatisch; (b) für jede durch Wald, Trümmer oder Sumpf deaktivierte Einheit wird gewürfelt (1–2 bleibt deaktiviert, 3–6 erholt), unabhängig davon, wie lange sie schon deaktiviert ist.
- **Abweichung Ist ↔ Soll:** Das Ist entspricht im Ergebnis Schritt 1(a): wer vor dem letzten Gegnerzug deaktiviert wurde, erholt automatisch; im Ist entfällt die erste eigene Aktivierung nach dem Treffer, die Erholung folgt am Beginn der darauffolgenden (Offsets `+1`/`+2`, siehe Befund zur Dauer). Der genaue Zeitpunkt je Ursache und die Reihenfolge von Erholung und Zurücksetzen sind eine eigene Ableitung und noch zu beschreiben. Schritt 1(b) (Erholungswurf) und die Rammursache haben keinen Ist-Kandidaten (siehe R-TER-007, R-TRN-010).
- **Offen (Soll):** Soll „deaktiviert“ als „nächste Aktivierung entfällt“ spezifiziert werden (Dauer in Aktivierungen statt Zügen)? Phasen-/Zuggrenzen des Erholungswurfs im Ablauf (vor Bewegung, vor Rücksetzen?) — TRN-D3 (Rest), K8.

### R-TRN-004 · Aktion nur für aktives Team in passender Phase
- **Profil:** CORE.
- **Beschreibung:** Befehle werden abgelehnt, wenn die Einheit nicht dem Befehlsgeber gehört, zerstört, deaktiviert oder eingeschifft ist, das Spiel beendet ist (`GAME_ENDED`) oder die Aktion verbraucht ist (`ACTION_SPENT`). Abgelehnte Befehle verändern weder Zustand noch RNG.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:96-103` (`validateActor`), `:149` (`GAME_ENDED`); `CONTRACT.md`.
- **Beleg:** T-CORE `core-game.test.mjs:20-30` (`ACTION_SPENT`); `core-phase.test.mjs` (`UNIT_DISABLED`, Zeilen ≈100-110). `GAME_ENDED` im allgemeinen CORE: **nur Codebeleg** (`:149`). Das Verhalten in der B3a-Probe (T-PROBE `core-iron-dust-rest-ogre-defeat.test.mjs:81-92`) belegt nur diese Probe.
- **Offen (Soll):** Fehlercodes gehören in den Vertrag, nicht in die Regel.

### R-TRN-005 · Klassischer LEGACY-Feindzug (ein Block)
- **Profil:** LEGACY (klassisch, keine aktive FULL-Sitzung).
- **Beschreibung:** Der Feindzug läuft als Block: Erholung der Feindeinheiten, Phase „enemy“, Feindeinheiten handeln nacheinander (bewegen/feuern bzw. halten), danach `finishEnemyTurn`. Ist das Spiel nicht beendet, beginnt der Spielerzug: Aktionen zurücksetzen, `turn++`, Erholung der Spielereinheiten, Phase Bewegung.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:370-390` (`finishEnemyTurn`), `:396-440` (`enemyTurn`; `:388-389` Verzweigung zu FULL).
- **Beleg:** T-VM `core-iron-dust-enemy-phase-probe.test.mjs:30-75,77-110`: `legacyNoActionCycle()` lädt `recoverDisabled`, `setTurnPhase`, `finishEnemyTurn`, `enemyTurn` u. a. aus `game.js` und prüft Phasen-/Zugpunkte movement→fire→gev→enemy→movement (Zug 2) und zurückgesetzte Aktionen **für den Fall ohne Feindaktion**; `checkVictory`, `enemyFire` und Feindschritte sind dort gestubbt. Der Vergleich mit der Probe (T-PROBE) belegt nur die Probe.
- **Abweichung:** FULL verläuft anders (R-TRN-009). Feindhandlungen im klassischen Pfad: nur Code.
- **Offen (Soll):** Migrationsfrage: Das klassische Altmodell (ein Feindblock) und das native FULL-Modell (R-TRN-009) unterscheiden sich; für die Neufassung ist das belegte Altverhalten einzuordnen, nicht neu zu entscheiden.

### R-TRN-006 · Spielerphasen und Phasenautomatik (klassisch)
- **Profil:** LEGACY (klassisch). Bei aktivem FULL-`controllerPort()` kehrt `maybeAutoAdvancePhase` sofort zurück.
- **Beschreibung:** Spieler: Bewegung → Feuer → GEV. `phaseCanAct` entscheidet, ob eine Einheit noch handeln kann. Optional rückt die Phase automatisch vor, wenn keine Einheit mehr bereit ist; nach einem Spielerschuss erst Siegprüfung, dann ggf. Automatik.
- **Status:** Ist-Kandidat (UI-Komfortfunktion; Regel oder Client-Verhalten ist offen).
- **Herkunft:** `game.js:282` (inkl. Rückkehr bei `controllerPort()`), `:513`, `:543-560`; `combat-feedback.js:60-75`.
- **Beleg:** `catalog-full-phase-skip.test.mjs:8-10` belegt die Benachrichtigung der klassischen Auto-Phase; es belegt **nicht** pauschal eine FULL-Sitzung mit nativem Controller. Regelverhalten: nur Code.
- **Offen (Soll):** Phasenautomatik Regel oder Client? (TRN-D4)

### R-TRN-007 · `EndPhase` als expliziter Befehl
- **Profil:** CORE; FULL: Befehl `EndPhase` über den Controller-Port (`full-shared-phases.test.mjs:29-55`).
- **Beschreibung:** `EndPhase` ist der Weg, eine Phase zu beenden. Der Kern enthält keine KI; der Aufrufer sendet auch Feindbefehle.
- **Status:** Ist-Kandidat.
- **Herkunft:** `CONTRACT.md`; `game-core.mjs`.
- **Beleg:** T-CORE `core-game.test.mjs:60,72,82`; T-FULL `full-shared-phases.test.mjs:29-55`.
- **Offen (Soll):** Phasen auslassen, obwohl Aktionen verfügbar sind? (CORE erlaubt; Client-UI-Verhalten nicht abschließend geprüft.)

### R-TRN-008 · FULL: Zugzählung je Seite, Zuglimit, Deadline
- **Profil:** FULL, nur wenn das Szenario `turnLimit`/`deadlineEvent` definiert.
- **Beschreibung:** `ownTurns[team]` wird in `beginTurn(team)` auf die **aktuelle** Zugnummer gesetzt, zählt also **begonnene**, nicht abgeschlossene Züge (beim Start des Spielers bereits 1; `beginTurn` verlangt Drift-Freiheit `ownTurn === ownTurns+1` und ist je Seite/Zug idempotent). Wellenzeitpunkte und Snapshots beziehen sich auf diese begonnene Zählung. Die **Limitprüfung** erfolgt erst am Ende des Feindzugs (`enemyEnd`): erreicht `ownTurns.enemy` das Limit, ist das Spiel verloren; effektiv also nach Abschluss des limit-ten Feindzugs. Ein `deadlineEvent` entfernt das Limit, sobald der Gegner-Kern **tot** ist; ein deaktivierter lebender Kern entfernt es nicht.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-full-runtime.js:862-884` (`beginTurn`), `:200-201`, `:204-212`, `:889` (`enemyEnd`).
- **Beleg:** T-FULL `full-draft-core-deadline.test.mjs:121-163` (Limit entfällt vor Sieg; deaktivierter Kern lässt Limit aktiv; Niederlage am zweiten Feindzugende).
- **Abweichung:** CORE kennt kein Zuglimit. Dieses ist ein **Szenario-Zuglimit** und nicht die geplante Multiplayer-Zugzeit/Schachuhr (Echtzeit); beide sind getrennte Konzepte.
- **Offen (Soll):** Gehört ein Szenario-Zuglimit zum Basisregelwerk oder nur zu Szenarien? Zählung (begonnen vs. abgeschlossen) festlegen.

### R-TRN-009 · FULL: gemeinsame Phasen für beide Seiten
- **Profil:** FULL (nativ, aktive Sitzung).
- **Beschreibung:** Bei aktiver FULL-Sitzung durchlaufen **beide** Seiten Bewegung → Feuer → GEV (`advancePhase`). Beim Wechsel Feuer → GEV schließt der `setTurnPhase`-Wrapper das Beschussfenster (`catalog-full-runtime.js:933`). Nach GEV: Siegprüfung (Spieler: `checkVictory()`, Feind: `enemyEnd()`), Seite wechseln, bei Rückkehr zum Spieler `turn++`, Erholung, Aktionszurücksetzen, `beginTurn`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:388-389`; `catalog-full-runtime.js:334-353`.
- **Beleg:** T-FULL `full-shared-phases.test.mjs:29-55` (je Seite movement/fire/gev, danach Zug 2, Seite player).
- **Abweichung:** klassischer Feindblock (R-TRN-005). Das ist ein belegter Altunterschied, der als Migrationsfrage zu behandeln ist.
- **Offen (Soll):** welches Modell im Basisregelwerk gilt (entspricht TRN-D1 als Einordnung, nicht als ungeklärtes aktuelles FULL-Modell).

### R-TRN-010 · Rammen: Ziel und Selbstfolgen, Gegner im selben Feld (Ist-Befund; Umfang offen)
- **Profil:** LEGACY klassisch (nativ und Katalog-Spezialisten); FULL mit Kollisionsfall; `game-core.mjs` kennt kein Rammen, aber ein Probemodul `src/core/iron-dust-ram-probe.mjs` (`iron-dust-siegebreaker-ram-v1`, T-PROBE; kein CORE-Beleg) setzt das gerammte Ziel ebenfalls auf `hp = 0` (`:100`, `:137`) und meldet den RNG-Zustand unverändert.
- **Beschreibung:** Rammen ist im Alt-Ist ein Bewegungsbefehl, der das Ziel **ohne Wurf** zerstört. Nativ: Der Ogre in der Bewegungsphase, noch nicht bewegt, zieht auf das Feld eines Feindes (kein `core`-Ziel; Pfad nach Bewegungsreichweite): `unit.hp = 0`, der Angreifer steht danach im Zielfeld, `moved`/`acted` gesetzt, Meldung „RAMMSTOSS: ZIEL ZERSTÖRT“ (`game.js:277`, Funktion `handleHex`). Katalog (`CatalogRam`): nur für die Katalogkennungen `U01`/`U20`, Ziel ist eine feindliche Nicht-Infanterie-Fahrzeugeinheit (`repairClass === 'vehicle'`), nicht eingeschifft, kein `core`, kein System; das Ziel erhält `hp = 0`, Ergebnis `X`; Passagiere des Ziels steigen aus (Drohnen vergehen), der Angreifer steht im Zielfeld (`catalog-specialists-runtime.js:257-266`). FULL: `ramCollision` hält den Zug vor dem Ziel an, wenn die Sichtbarkeit (VIS) eine Kollision ergibt (`catalog-full-runtime.js:853-858`; Einzelheiten nicht gelesen). Eine Selbstdeaktivierung, Treadverlust oder ein Erholungswurf des Rammenden existiert in keinem gelesenen Pfad.
- **Status:** Ist-Befund; kein Soll; Aufnahme in das erste Profil nicht entschieden.
- **Herkunft:** siehe Beschreibung, @ `ce3f599`.
- **Beleg:** Codebeleg gelesen (Probe: Test `tests/core-iron-dust-ram-probe.test.mjs` existiert, nicht im Einzelnen gelesen). Tests mit `CatalogRam` existieren (`tests/catalog-full-boundaries.test.mjs:10`, `tests/catalog-specialists-turn.test.mjs:9`, `tests/full-shared-phases.test.mjs:126`, `tests/full-shared-ui-contract.test.mjs:30`); ihr Inhalt wurde nicht im Einzelnen gelesen.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §6.01.2/§6.08 (Ogre endet Bewegung im Feld eines Feindes, der nicht zerstört wird: Angriff wie auf Nachbarfeld, der Feind kann bleiben und den Ogre beschießen), §6.08.1 (deaktivierte Einheit im selben Feld erholt normal), §6.03 und Größentabelle (Treadverlust des Ogre je gerammter Einheit), §6.07.2 (anderes Panzerfahrzeug rammt Ogre: Fahrzeug zerstört, Ogre verliert Treads), §6.07 (Infanterie kann nie rammen oder gerammt werden), §4.02 Schritt 1(a) (durch Rammen deaktivierte Einheiten erholen automatisch). Nicht gelesen: §6.01, §6.02, §6.05, §6.06.
- **Abweichung:** Das Alt-Ist zerstört das Ziel automatisch, ohne Wurf, ohne Selbstfolgen und ohne dass Gegner im selben Feld verbleiben. O.G.R.E. kennt Rammwürfe/Folgen für den Rammenden und Gegner im selben Feld (§6.08). Die Aussage „Ramm-Selbstdeaktivierung hat keinen Ist-Kandidaten“ (K8) ist damit belegt.
- **Offen (Soll):** Liegt Rammen im ersten Profil? Wenn ja: Ziel-/Rammerfolgsregel, Selbstfolgen, Gegner im selben Feld (K9; Auswirkung auf die Reichweite-0-Annahme in `fir.md` R-FIR-002) und Einordnung in `mov.md` (nicht Teil von SPEC-D, solange nicht entschieden) — K8-Rest, K9.

## 3. Randfälle

| Randfall | Stand |
|---|---|
| Phasenwechsel im Team | CORE belegt (T-CORE `core-game.test.mjs:79`), FULL belegt (T-FULL `full-shared-phases:29-55`) |
| Spielerwechsel Spieler→Feind→Spieler, Zugzähler | CORE belegt (`core-phase.test.mjs:82-118`), FULL belegt |
| `EndPhase`/Befehl nach Spielende | CORE: nur Codebeleg (`:149`); B3a-Probe belegt nur die Probe |
| Spielende im Feindzug | CORE: nach jedem aufgelösten Schuss (`obj.md` R-OBJ-002); klassisch: erst am Feindzugende (R-OBJ-004); FULL: R-OBJ-010 |
| Spielende bei Phasenübergang ohne Schuss | CORE: keine Prüfung (Codebeleg `updateVictory` nur `:430`), Test fehlt; FULL: Prüfung nach GEV (R-TRN-009) |
| Erholung über Teamgrenze | CORE belegt (`core-phase.test.mjs:82-118`) |
| Mehr als zwei Teams | nur `player`/`enemy` gelesen; unbelegt |

## 4. Entscheidungen, die Verträge blockieren

Belegte Altunterschiede (klassisch vs. FULL, CORE vs. LEGACY) sind **Migrationseinordnung**, keine zusätzlichen Benutzerfragen. Offene Soll-Fragen:

1. **TRN-D1:** Welches Feindphasenmodell gilt im Basisregelwerk (drei Phasen wie der Spieler, belegt in CORE/FULL, oder ein Block, belegt im klassischen LEGACY)?
2. **TRN-D2:** Zugnummer: Paar- oder Einzelzählung; wer beginnt?
3. **TRN-D3:** Deaktivierung als „erste eigene Aktivierung nach dem Treffer entfällt, Erholung am Beginn der darauffolgenden“ (belegt) — formulieren und bestätigen; keine fachliche Asymmetrie belegt. Soll aus #20 (DMG-D4): Phasen-/Zuggrenzen der Erholung eindeutig beschreiben; Erholungswurf für Gelände (R-TER-007) offen.
4. **TRN-D4:** Phasenautomatik: Regel oder Client? (beeinflusst `EndPhase`-Vertrag)
5. **TRN-D5:** Szenario-Zuglimit/Deadline: Basisregel oder Szenarioattribut; Zählung begonnen vs. abgeschlossen. Getrennt von der Multiplayer-Zugzeit (B-4).
6. **TRN-D6** (= `OBJ-D2`): Zeitpunkt der Siegprüfung — gilt klassisch nur für den klassischen Pfad.
