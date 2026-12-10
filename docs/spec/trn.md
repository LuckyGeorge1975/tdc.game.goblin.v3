# SPEC-A · Züge und Phasen — Ist-Kandidaten (TRN)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“ und der Ist-Text ist keine Soll-Regel.
Er beschreibt nur, was der Altbestand an der unten gepinnten Revision tut. Seit C1-DRAFT-7 tragen die Kandidaten zusätzlich „Soll (gewählt, Auftraggeber, …)“-Zeilen mit Link auf den #17-Einzelbeleg (DP-06b, DP-08a…d, DP-10a/b, DP-12e/f, AI-01, FR-01…03, OBJ-REST-02; Nachführung: Issue #37, SPEC-H3); auch diese sind nicht „freigegeben“, Ist-Text, Herkunft und Beleg bleiben unverändert. Revision 2 (nach Codex-/Copilot-Review zu PR #7).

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
- **Soll (gewählt, Auftraggeber, [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086) / [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591)):** **Eigene Aktivierung** = vollständiger Zug einer Seite mit Bewegung → Feuer → GEV; je Seite beginnt die erste eigene Aktivierung mit 1. **Runde** = beide Seiten haben je eine Aktivierung abgeschlossen; Runde 1 beginnt mit der von der **Mission festgelegten Startseite**. Einzelne Bewegungen, Schüsse oder Phasenwechsel erhöhen die Zähler nicht; auch eine durch freiwilliges Phasenende schnell abgeschlossene Aktivierung zählt. Keine automatische Gleichsetzung von Aktivierungszahl, Runde und globaler Befehls-/StateVersion. Rollen Angreifer/Verteidiger sind unabhängig von Mensch/KI.
- **Abweichung Ist ↔ Soll:** Das Ist zählt **eine** Zugnummer pro Paar, die nur beim Wechsel zurück zum **Spieler** steigt (Spieler beginnt immer); das Soll zählt **je Seite** eigene Aktivierungen und lässt die Mission die Startseite wählen.
- **Offen (Soll):** technische Zählform (`TurnStamp`/Aktivierungsbezug, Vertrag).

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
- **Soll (gewählt, Auftraggeber, [DP-06b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238)):** **Ursachenspezifische Erholung nach eigenen Aktivierungen** (keine universelle Zugnummern-Offsetformel): (a) gegnerisches Feuer außerhalb der eigenen Aktivierung → die nächste eigene Aktivierung des Fahrzeugs entfällt vollständig, automatische Erholung zu Beginn der darauffolgenden (keine Zufallsziehung); (b) Selbstdeaktivierung durch eigenes Rammen → automatische Erholung zu Beginn der nächsten eigenen Aktivierung (im gewählten Rammen-Soll deaktiviert sich der Rammer nicht, siehe R-TRN-010); (c) Gelände-Deaktivierung → zu Beginn der nächsten eigenen Aktivierung und danach jeder weiteren je ein logischer W6 (1–2 bleibt deaktiviert, 3–6 erholt; Fehlschlag ist kein weiteres D). Erholung **vor der Bewegung**; die erholte Einheit erhält normale Aktionsrechte zurück, soweit keine weiteren Sperren gelten; für beide Seiten dieselbe Semantik; betroffen ist nur das Fahrzeug, nicht die ganze Seite.
- **Soll (gewählt, Auftraggeber, [FR-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588030430) / [FR-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588136920)):** **Gebäude** (U19, U23, U24): aktiv/deaktiviert/zerstört, erstes D deaktiviert, weiteres D zerstört; nach gegnerischem Feuer außerhalb der eigenen Aktivierung nächste eigene Aktivierung aussetzen, automatische Erholung zu Beginn der darauffolgenden, ohne Zufallsziehung. **Eigenbeschuss:** D durch die eigene U13-Flächenrakete während der eigenen Aktivierung deaktiviert eigene gewöhnliche Fahrzeuge und Gebäude **sofort**; die restlichen Aktionen dieser Aktivierung sind gesperrt, die **nächste** eigene Aktivierung entfällt, automatische Erholung zu Beginn der darauffolgenden (Beispiel: getroffen in Aktivierung 3 → Aktivierung 4 ausgesetzt, Beginn 5 wieder aktiv); kein Erholungswurf, kein Rechtereset; vorzeitige Fahrzeugreaktivierung durch zulässiges Engineering bleibt möglich (`eng.md`), Gebäude sind nicht reparierbar. Fristen nach sitzungsbezogenen Aktivierungen, nicht nach globalen Zug-/Rundennummern.
- **Abweichung Ist ↔ Soll:** (1) Der Ist-Kandidat (`disabledUntil` = Zug+1/+2 nach Team des Schützen) entspricht im Ergebnis dem Soll (a) (die erste eigene Aktivierung entfällt, Erholung in der darauffolgenden); das Soll formuliert das in **eigenen Aktivierungen** statt Zugnummern-Offsets. (2) **Neu gegenüber dem Ist:** Erholungswurf für Gelände (c), Eigenbeschussfrist, Gebäude-Deaktivierung und Engineering-Reaktivierung; die Ist-Offsets (Spielerangriff `+1`, Feindangriff `+2`) und die Reihenfolge Erholung/Rücksetzen sind durch „Erholung vor der Bewegung“ geklärt.
- **Offen (Soll):** Technische Abbildung (Recovery-Ursache, Bereitschaftsgrenze, deterministische Reihenfolge mehrerer Erholungswürfe) — unabhängig zu reviewen (C1-OPEN-08).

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
- **Soll (gewählt, Auftraggeber, [DP-10b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579992731) / [AI-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586828294)):** Fehlt ein gültiges KI-Ergebnis, wird **nur die aktuelle Phase beendet**, sofern `EndPhase` zulässig ist (Grund sichtbar); das ist keine allgemeine Phasenautomatik für Menschen. Eine Spieluhrablauf beendet die **ganze Aktivierung** (R-TRN-011).
- **Offen (Soll):** Phasenautomatik für den Menschen: Regel oder Client? (TRN-D4, weiter offen)

### R-TRN-007 · `EndPhase` als expliziter Befehl
- **Profil:** CORE; FULL: Befehl `EndPhase` über den Controller-Port (`full-shared-phases.test.mjs:29-55`).
- **Beschreibung:** `EndPhase` ist der Weg, eine Phase zu beenden. Der Kern enthält keine KI; der Aufrufer sendet auch Feindbefehle.
- **Status:** Ist-Kandidat.
- **Herkunft:** `CONTRACT.md`; `game-core.mjs`.
- **Beleg:** T-CORE `core-game.test.mjs:60,72,82`; T-FULL `full-shared-phases.test.mjs:29-55`.
- **Soll (gewählt, Auftraggeber, [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086)):** Eine durch **freiwilliges Phasenende** schnell abgeschlossene Aktivierung zählt als vollständige Aktivierung (B-20: freiwilliges Ende bleibt bestehen).
- **Offen (Soll):** Client-UI-Verhalten (nicht abschließend geprüft); Fehlerfall `EndPhase` unerwartet unzulässig: technischer Fehler (`DP-10b`, R-TRN-011).

### R-TRN-008 · FULL: Zugzählung je Seite, Zuglimit, Deadline
- **Profil:** FULL, nur wenn das Szenario `turnLimit`/`deadlineEvent` definiert.
- **Beschreibung:** `ownTurns[team]` wird in `beginTurn(team)` auf die **aktuelle** Zugnummer gesetzt, zählt also **begonnene**, nicht abgeschlossene Züge (beim Start des Spielers bereits 1; `beginTurn` verlangt Drift-Freiheit `ownTurn === ownTurns+1` und ist je Seite/Zug idempotent). Wellenzeitpunkte und Snapshots beziehen sich auf diese begonnene Zählung. Die **Limitprüfung** erfolgt erst am Ende des Feindzugs (`enemyEnd`): erreicht `ownTurns.enemy` das Limit, ist das Spiel verloren; effektiv also nach Abschluss des limit-ten Feindzugs. Ein `deadlineEvent` entfernt das Limit, sobald der Gegner-Kern **tot** ist; ein deaktivierter lebender Kern entfernt es nicht.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-full-runtime.js:862-884` (`beginTurn`), `:200-201`, `:204-212`, `:889` (`enemyEnd`).
- **Beleg:** T-FULL `full-draft-core-deadline.test.mjs:121-163` (Limit entfällt vor Sieg; deaktivierter Kern lässt Limit aktiv; Niederlage am zweiten Feindzugende).
- **Abweichung:** CORE kennt kein Zuglimit. Dieses ist ein **Szenario-Zuglimit** und nicht die geplante Multiplayer-Zugzeit/Schachuhr (Echtzeit); beide sind getrennte Konzepte.
- **Soll (gewählt, Auftraggeber, [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086) / [OBJ-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708) / [DP-08d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559480984)):** Das Limit ist eine **explizite Missionswahl** (kein Limit oder maximal N vollständige Runden); Zählung nach **abgeschlossenen** Aktivierungen/Runden (siehe R-TRN-002), Grenze nach Ende beider Aktivierungen der Runde; Folgen und Reihenfolge an der Grenze: `obj.md` R-OBJ-008. Ein limitaufhebendes Missionsereignis wirkt vor der Limitprüfung. **Verstärkungswellen** (DP-08c): die Mission legt Seite, Einheiten, Eintrittsfelder und eigene Aktivierungsnummer fest (Aktivierung 3 = Beginn des dritten eigenen Zugs); Eintritt **vor der Bewegung**, angekommene Einheiten handeln normal; eine **ganze Welle** tritt nur ein, wenn sie vollständig auf zulässigen freien Eintrittsfeldern aufstellbar ist, sonst wartet sie bis Beginn der nächsten eigenen Aktivierung; der **dritte** fehlgeschlagene Versuch lässt die Welle endgültig entfallen (kein Versuch mitten im Zug, kein Teilaufmarsch); feste Priorität der Eintrittsfelder, mehrere fällige Wellen in festgelegter Reihenfolge, keine Zufallsauswahl, keine Verdrängung; eine als Verstärkung eintreffende Drohne erhält keine Transport-Bereitschaftssperre; geplante Wellen sind im offenen Informationsprofil für beide Seiten sichtbar. **Ereignisgebundene Wellen:** der Termin ist der früheste Eintrittstermin, zusätzliche Freigabe nötig (DP-08d), Eintritt nur im regulären Wellenfenster, die drei Versuche zählen ab dem ersten tatsächlichen Eintrittsversuch; erneute Freigabe erzeugt keine zweite Welle. Ausstehende, freigegebene oder wartende Reserven zählen nicht als lebende Truppen (`obj.md` R-OBJ-006).
- **Abweichung Ist ↔ Soll:** (1) Der Ist-`ownTurns` zählt **begonnene** Züge und prüft das Limit am Feindzugende; das Soll zählt abgeschlossene Runden mit gemeinsamer Grenze. (2) Die Alt-Wellen (`catalog-waves.js`, feste Zweiwellenkonfiguration, drei Versuche, erste passende freie Eintrittsoption) sind laut Beleg nur teilweise Ist; ganze Mehr-Einheiten-Wellen und ereignisgebundene Freigabe sind **neu**. (3) Das Soll hebt das Limit nur durch ein definiertes Ereignis auf, nicht automatisch beim Kernverlust.
- **Offen (Soll):** Zählform und Wellenzustand im Vertrag (technisch); Platzierungs-/Gleichstandsauswahl ohne Abhängigkeit von Container-Reihenfolge (unabhängig reviewen).

### R-TRN-009 · FULL: gemeinsame Phasen für beide Seiten
- **Profil:** FULL (nativ, aktive Sitzung).
- **Beschreibung:** Bei aktiver FULL-Sitzung durchlaufen **beide** Seiten Bewegung → Feuer → GEV (`advancePhase`). Beim Wechsel Feuer → GEV schließt der `setTurnPhase`-Wrapper das Beschussfenster (`catalog-full-runtime.js:933`). Nach GEV: Siegprüfung (Spieler: `checkVictory()`, Feind: `enemyEnd()`), Seite wechseln, bei Rückkehr zum Spieler `turn++`, Erholung, Aktionszurücksetzen, `beginTurn`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:388-389`; `catalog-full-runtime.js:334-353`.
- **Beleg:** T-FULL `full-shared-phases.test.mjs:29-55` (je Seite movement/fire/gev, danach Zug 2, Seite player).
- **Abweichung:** klassischer Feindblock (R-TRN-005). Das ist ein belegter Altunterschied, der als Migrationsfrage zu behandeln ist.
- **Soll (gewählt, Auftraggeber, [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086)):** Jede Seite hat eine eigene Aktivierung mit Bewegung → Feuer → GEV, unabhängig von Mensch/KI; das entspricht dem **FULL**-Modell, nicht dem klassischen Feindblock (R-TRN-005).
- **Abweichung Ist ↔ Soll:** keine belegt gegenüber dem nativen FULL; der klassische Feindblock ist **nicht** das Soll.
- **Offen (Soll):** technische Abbildung der Phasenfolge im Vertrag (TRN-D1 fachlich entschieden).

### R-TRN-010 · Rammen: Ziel und Selbstfolgen, Gegner im selben Feld (Ist-Befund; Umfang offen)
- **Profil:** LEGACY klassisch (nativ und Katalog-Spezialisten); FULL mit Kollisionsfall; `game-core.mjs` kennt kein Rammen, aber ein Probemodul `src/core/iron-dust-ram-probe.mjs` (`iron-dust-siegebreaker-ram-v1`, T-PROBE; kein CORE-Beleg) setzt das gerammte Ziel ebenfalls auf `hp = 0` (`:100`, `:137`) und meldet den RNG-Zustand unverändert.
- **Beschreibung:** Rammen ist im Alt-Ist ein Bewegungsbefehl, der das Ziel **ohne Wurf** zerstört. Nativ: Der Ogre in der Bewegungsphase, noch nicht bewegt, zieht auf das Feld eines Feindes (kein `core`-Ziel; Pfad nach Bewegungsreichweite): `unit.hp = 0`, der Angreifer steht danach im Zielfeld, `moved`/`acted` gesetzt, Meldung „RAMMSTOSS: ZIEL ZERSTÖRT“ (`game.js:277`, Funktion `handleHex`). Katalog (`CatalogRam`): nur für die Katalogkennungen `U01`/`U20`, Ziel ist eine feindliche Nicht-Infanterie-Fahrzeugeinheit (`repairClass === 'vehicle'`), nicht eingeschifft, kein `core`, kein System; das Ziel erhält `hp = 0`, Ergebnis `X`; Passagiere des Ziels steigen aus (Drohnen vergehen), der Angreifer steht im Zielfeld (`catalog-specialists-runtime.js:257-266`). FULL: `ramCollision` hält den Zug vor dem Ziel an, wenn die Sichtbarkeit (VIS) eine Kollision ergibt (`catalog-full-runtime.js:853-858`; Einzelheiten nicht gelesen). Eine Selbstdeaktivierung, Treadverlust oder ein Erholungswurf des Rammenden existiert in keinem gelesenen Pfad.
- **Status:** Ist-Befund; kein Soll; Aufnahme in das erste Profil nicht entschieden.
- **Herkunft:** siehe Beschreibung, @ `ce3f599`.
- **Beleg:** Codebeleg gelesen (Probe: Test `tests/core-iron-dust-ram-probe.test.mjs` existiert, nicht im Einzelnen gelesen). Tests mit `CatalogRam` existieren (`tests/catalog-full-boundaries.test.mjs:10`, `tests/catalog-specialists-turn.test.mjs:9`, `tests/full-shared-phases.test.mjs:126`, `tests/full-shared-ui-contract.test.mjs:30`); ihr Inhalt wurde nicht im Einzelnen gelesen.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §6.01.2/§6.08 (Ogre endet Bewegung im Feld eines Feindes, der nicht zerstört wird: Angriff wie auf Nachbarfeld, der Feind kann bleiben und den Ogre beschießen), §6.08.1 (deaktivierte Einheit im selben Feld erholt normal), §6.03 und Größentabelle (Treadverlust des Ogre je gerammter Einheit), §6.07.2 (anderes Panzerfahrzeug rammt Ogre: Fahrzeug zerstört, Ogre verliert Treads), §6.07 (Infanterie kann nie rammen oder gerammt werden), §4.02 Schritt 1(a) (durch Rammen deaktivierte Einheiten erholen automatisch). Nicht gelesen: §6.01, §6.02, §6.05, §6.06.
- **Abweichung:** Das Alt-Ist zerstört das Ziel automatisch, ohne Wurf, ohne Selbstfolgen und ohne dass Gegner im selben Feld verbleiben. O.G.R.E. kennt Rammwürfe/Folgen für den Rammenden und Gegner im selben Feld (§6.08). Die Aussage „Ramm-Selbstdeaktivierung hat keinen Ist-Kandidaten“ (K8) ist damit belegt.
- **Soll (gewählt, Auftraggeber, [DP-12e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581985567)):** **Rammende Einheiten nur U01 und U20**; Voraussetzungen: lebend, aktiv, bewegungsfähig, noch nicht bewegt; **Hauptbewegungsphase**, höchstens einmal je eigener Aktivierung; verbraucht die verbleibende Hauptbewegung (Feuerrechte bleiben erhalten); Ziele: gegnerische lebende, nicht eingeschiffte gewöhnliche Fahrzeuge (auch deaktivierte), Skimmer, U07, stationäre Artillerie, aufgestellte Drohnen; **nicht** Infanterie, Gebäude/Kerne, andere Goblin-Systemeinheiten. Rammen wird **ausdrücklich gewählt** (normales Bewegen auf Gegner löst es nicht aus); der Spieler wählt einen legalen Weg im Bewegungsbudget, nur das angesagte Zielfeld darf besetzt sein, keine Geländesperre wird überwunden; nach dem Rammversuch keine weitere Hauptbewegung.
- **Soll (gewählt, Auftraggeber, [DP-12f](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584213694)):** Rammziel wird **automatisch zerstört** (ohne Würfel, unabhängig von D und Deckung); **keine** eigenen Rammverluste (keine Tread-Verluste, kein Komponentenschaden, keine Selbstdeaktivierung); **Endposition: der Rammer endet auf dem letzten Wegfeld unmittelbar vor dem Rammziel** (bei benachbartem Ziel bleibt er auf dem Ausgangsfeld; der Anprallschritt zählt zum Bewegungsbudget); gerettete Infanterie und ein entstehendes Wrack bleiben im Zielfeld; Mitfahrer eines gerammten U12: Drohne verloren, Infanterie Notausstieg (`trp.md`).
- **Abweichung Ist ↔ Soll:** Das Ist zerstört das Ziel automatisch ohne Selbstfolgen (wie das Soll), aber der Angreifer **steht im Zielfeld** (Ist) gegenüber **vor dem Zielfeld** (Soll, bewusste v3-Abweichung). Das Soll begrenzt Rammen auf U01/U20 (der klassische `game.js`-Sonderpfad ist breiter und nicht das Soll). Nicht gewählt ist ein Gegner im selben Feld nach Rammen (K9 entfällt durch die Endposition vor dem Ziel).
- **Offen (Soll):** Pfad-/Anprallkosten technisch eindeutig spezifizieren; Grenzen bei Wracks/Ruinen: `ter.md`/`mov.md`.

### R-TRN-011 · Zeitprofile, Pausen, Save/Resume und KI-Budgets (nur Soll)
- **Profil:** nicht als Ist-Kandidat erfasst (Hinweis in R-TRN-008: Szenario-Zuglimit und Multiplayer-Zugzeit sind getrennte Konzepte); Soll-Eintrag.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [DP-10a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579677128)):** Zeitprofile: **ohne Uhr** (Voreinstellung für Standalone) oder **Zeit je eigener Aktivierung** als gemeinsames Budget für Bewegung → Feuer → GEV, **120 Sekunden Voreinstellung**, vor Partiebeginn einstellbar, beide Seiten gleich; keine Ansammlung nicht verbrauchter Zeit. Der Host startet die Uhr, sobald er die Aktivierung freigibt; Phasenwechsel setzen sie nicht zurück; Mensch und KI haben dieselbe Spieluhr. **Timeout:** die gesamte aktuelle Aktivierung endet, verbleibende Aktionsmöglichkeiten verfallen (keine automatischen Schüsse oder Bewegungen), der normale Aktivierungsabschluss samt Missionsereignissen und Limitprüfung findet statt, **keine Aufgabe nur durch Zeitablauf**. Maßgeblich ist die **Annahme durch den Host**: vor Fristablauf angenommene Befehle werden vollständig abgeschlossen, ab Erreichen der Frist hat der Zeitablauf Vorrang; Verbindungsabbruch hält die Uhr nicht an.
- **Soll (gewählt, Auftraggeber, [DP-10b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579992731)):** Standalone ist zwischen vollständig abgeschlossenen Regelschritten pausierbar (Spieluhr und KI-Suche halten an); Multiplayer: zunächst keine spielerseitige Pause, Clientdisconnect pausiert nicht; echter Hostausfall: Wiederaufnahme aus dem letzten vollständig gespeicherten Hostzustand, zunächst pausiert, Ausfallzeit wird keiner Seite belastet. Speicherstand konsistent mit Partie, RNG, verbrauchten Aktionen und **Restzeit** (kein Auffüllen auf 120 s); im Multiplayer ist der Host-Speicherstand maßgeblich; ein Clientsave setzt die laufende Multiplayer-Partie nicht zurück, die Wiederaufnahme gibt der Host frei. **Normales Speichern pausiert die laufende Spieluhr nicht automatisch**; Standalone kann ausdrücklich pausieren und anschließend speichern/beenden. Ist die Frist am Host-Annahmepunkt bereits erreicht, **hat der Timeout Vorrang vor einer Pausenanforderung** (siehe Fristpriorität oben). **Startvoraussetzung (vor der Partie):** Modellladen und Kompatibilitätsprüfung erfolgen **vor Partiestart**; ein fehlendes oder inkompatibles Modell wird **vor dem Start diagnostiziert, es gibt keine stille KI-Ersetzung** (AI-01, DP-10b). **Laufzeit:** der folgende Fallback gilt nur für fehlende/ungültige/veraltete **Laufzeitergebnisse** einer gestarteten Partie, nicht für ein fehlendes Modell. **Fehlende/ungültige/veraltete KI-Ergebnisse:** gültigen Zwischenstand erneut prüfen, sonst nur die aktuelle Phase beenden (falls `EndPhase` zulässig, Grund sichtbar); veraltete Pläne verwerfen, Neuplanung gibt keine zusätzliche Spieluhrzeit; ist `EndPhase` unerwartet unzulässig, technischer Fehler, kein erfundener Zug.
- **Soll (gewählt, Auftraggeber, [AI-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586828294)):** Weiche KI-Planungsbudgets je Phase: Gering 250 ms, Mittel 2000 ms, Stark 10000 ms (nicht im Browser), Trainiert 2000 ms (nur nach Ressourcen-/Kompatibilitätsnachweis); **ein gemeinsamer Resttopf je Phase**, kein Übertrag; auch ohne Spieluhr gültig, mit Uhr höchstens die verbleibende Aktivierungszeit; Neuplanung setzt nicht zurück; Pause stoppt die Suche, Save/Resume bewahrt das Restbudget; Replay enthält die tatsächlichen Befehle, keine plattformidentische KI-Stärke.
- **Abweichung Ist ↔ Soll:** nicht bestimmbar (kein Ist-Kandidat); das Szenario-Zuglimit (R-TRN-008) bleibt von der Uhr getrennt.
- **Offen (Soll):** technische Abbildung (Uhr-/Timeout-Token, ClockSave, Rechenbudgetzählung): C1-OPEN-08; numerische Budgets sind weiche Startwerte ohne Messnachweis.

### R-TRN-012 · Reine Vorschauen außerhalb der eigenen Aktivierung (nur Soll)
- **Profil:** nicht als Ist-Kandidat erfasst; Soll-Eintrag.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [FR-03](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588460026), Option B):** **Reine Vorschauen** eigener sichtbarer lebender Einheiten sind auch während des Gegnerzugs, in der Pause und nach Partieende erlaubt: Bewegungs- und Waffenreichweite, Bewegungskosten/Belegung und Sichtlinie aus dem **aktuellen erlaubten Zustand**, keine Vorhersage des nächsten Zugs. Die geometrische Vorschau ist von aktuell legalen Aktionsangeboten und konkreter Commandprüfung zu **trennen**: keine Befehle vormerken, keine Aktionsberechtigung ableiten, bei Ausführung erneut prüfen. Keine Ressourcen-/RNG-/Regelversions-/Uhrwirkung, keine zusätzliche KI-Planungszeit, kein neuer Zugriff auf Gegnereinheiten oder verdeckte Modelle; bestehende Pausenrechte unverändert; Abfragen sind zu begrenzen/zu cachen/zu versionieren.
- **Abweichung Ist ↔ Soll:** nicht bestimmbar (kein Ist-Kandidat; die Ist-Abfragen `queryAreas`/`queryActions` stehen in `mov.md`/`fir.md`).
- **Offen (Soll):** konkrete Wirefelder und Abfragegrenzen sind nicht gewählt (technisch, C1-OPEN-08).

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

Belegte Altunterschiede (klassisch vs. FULL, CORE vs. LEGACY) sind **Migrationseinordnung**, keine zusätzlichen Benutzerfragen. Stand der Soll-Nachführung (10.12.2026):

1. **TRN-D1:** Feindphasenmodell. **Entschieden durch** [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086): jede Seite hat eine Aktivierung Bewegung → Feuer → GEV (kein klassischer Feindblock).
2. **TRN-D2:** Zugnummer: Paar- oder Einzelzählung; wer beginnt? **Entschieden durch** [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086) und [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591): eigene Aktivierungen je Seite, Runde nach beiden Aktivierungen, die Mission legt die Startseite fest.
3. **TRN-D3:** Deaktivierung und Erholung. **Entschieden durch** [DP-06b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238) (ursachenspezifisch, nach eigenen Aktivierungen), [FR-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588030430) (Gebäude), [FR-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588136920) (Eigenbeschuss); technisch offen: Recovery-Ursache, Bereitschaftsgrenze und Reihenfolge mehrerer Erholungswürfe.
4. **TRN-D4:** Phasenautomatik: Regel oder Client? **Offen** (nur der KI-Fallback „aktuelle Phase beenden“ ist gewählt, [DP-10b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579992731)).
5. **TRN-D5:** Szenario-Zuglimit/Deadline. **Entschieden durch** [DP-08b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086) und [OBJ-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708): ausdrückliche Missionswahl (kein Limit oder N vollständige Runden), Zählung nach abgeschlossenen Runden; getrennt von der Multiplayer-Zugzeit (B-4, [DP-10a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579677128)).
6. **TRN-D6** (= `OBJ-D2`): Zeitpunkt der Siegprüfung. **Entschieden durch** [DP-08a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591): nach jedem vollständig abgeschlossenen Regelschritt; technische Abbildung offen.
