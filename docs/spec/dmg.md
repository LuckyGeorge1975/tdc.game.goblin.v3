# SPEC-C · Schaden und Trefferauflösung — Ist-Kandidaten (DMG)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Seit SPEC-C2 (Issue #21) tragen Kandidaten zusätzlich die vom Auftraggeber in #20 am 08.12.2026 bestätigten **Soll-Aussagen** (DMG-D1…D6) mit O.G.R.E.-Vorbild und Abweichung zum Ist; sie sind keine freigegebenen Regeln. Nicht bestätigte Punkte bleiben „Offen“. Seit C1-DRAFT-7 enthalten die Kandidaten zusätzlich „Soll (gewählt, Auftraggeber, …)“-Zeilen mit Link auf den #17-Einzelbeleg (DP-03, DP-04, DP-06, DP-07d/e, DP-12, MOV-REST-02; Nachführung: Issue #37, SPEC-H2); Ist-Text, Herkunft und Beleg bleiben unverändert; auch diese Soll-Zeilen sind nicht „freigegeben“.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #15. Basis: `main` @ `48432c0`.
- **Umfang:** Trefferauflösung eines direkten Grundschusses (Kampfverhältnis, Würfel, Kampftabelle, Schadensfolgen). Voraussetzungen des Schusses: [`fir.md`](fir.md). Deckung: [`ter.md`](ter.md) (R-TER-003). Erholung von Deaktivierung: [`trn.md`](trn.md) (R-TRN-003). Sieg/Niederlage: [`obj.md`](obj.md).
- **Profile und Belegarten:** wie [`mov.md`](mov.md). Eigene Quellproben sind gekennzeichnet; die Alttests wurden **nicht ausgeführt**, „Beleg“ heißt: Datei und Zeilen gelesen.
- **Nicht geglättet:** CORE und klassisches Altspiel (LEGACY) werden getrennt beschrieben. Gleichheit der Kampftabelle wurde zeilenweise verglichen (siehe R-DMG-004).

## 1. Kandidaten

### R-DMG-001 · Kampfverhältnis aus Angriffs- und Verteidigungswert
- **Profil:** CORE, LEGACY (gleiche Formel in beiden).
- **Beschreibung (Ist):** Aus Angriffswert A und Verteidigungswert V entsteht eine Verhältnisklasse. A wird nach unten auf 0 begrenzt, V nach unten auf 1. Ist `A ≥ 5·V`, ist die Klasse `5-1`. Ist `2·A < V`, ist sie `1-2`. Sonst ist sie `n-1` mit `n = floor(A / V)`, begrenzt auf 1…4. Beispiele aus der Formel: A=3, V=3 → `1-1`; A=1, V=2 → `1-1` (da `2·1 < 2` falsch); A=1, V=3 → `1-2`; A=14, V=3 → `4-1`; A=15, V=3 → `5-1`.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `src/core/game-core.mjs:81-86` (`combatRatio`); `game.js:283` (`combatRatio`), @ `ce3f599`.
- **Beleg:** Code. **Eigene Quellprobe** (einmalig gegen `ce3f599`, `createGame`/`dispatch` mit `core-v2`, `phase-v2`, nicht Teil der Alttestsuite): (A,V) = (0,3)→`1-2`, (1,3)→`1-2`, (1,2)→`1-1`, (2,2)→`1-1`, (3,3)→`1-1`, (4,1)→`4-1`, (14,3)→`4-1`, (5,1)→`5-1`, (15,3)→`5-1`. Die klassische Funktion wurde nicht gesondert ausgeführt; gleiche Formel nur durch Lesen verglichen.
- **Abweichung:** Es gibt keinen Zwischenwert zwischen `1-2` und `1-1`: A=1 gegen V=2 ergibt bereits `1-1`.
- **Soll (bestätigt, #20, 08.12.2026):** Angriffsstärke wird mit Verteidigungsstärke ins Verhältnis gesetzt und **zugunsten des Verteidigers auf die nächstniedrigere Tabellenklasse abgerundet**. Klassen: 1:2, 1:1, 2:1, 3:1, 4:1. Unter 1:2: kein Effekt. Ab 5:1: automatisch X, ohne Würfelwurf (DMG-D1). Mit A als Angriffs- und V als Verteidigungsstärke ergibt das: A/V < 1/2 kein Effekt; 1/2 ≤ A/V < 1 Klasse 1:2; 1 ≤ A/V < 2 Klasse 1:1; 2 ≤ A/V < 3 Klasse 2:1; 3 ≤ A/V < 4 Klasse 3:1; 4 ≤ A/V < 5 Klasse 4:1; A/V ≥ 5 automatisch X. (Die Intervallform ist die Umsetzung des bestätigten Wortlauts; sie stammt aus dieser Spezifikation, nicht aus einer eigenen Auftraggeberaussage.) Bei effektivem D0: R-DMG-002.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.10 (Verhältnis „in the defender's favor“ reduziert; Beispiele: 2 gegen 1 = 2-1, 2 gegen 2 = 1-1, 3 gegen 2 = 1-1, **2 gegen 3 = 1-2**, 6 gegen 1 wie 5-1; ab 5-1 automatisch X, schlechter als 1-2 ohne Effekt).
- **Abweichung Ist ↔ Soll:** Das Ist weicht in zwei Fällen ab (K2): (1) 1/2 ≤ A/V < 1 ergibt im Ist Klasse 1:1 statt 1:2 (A=2, V=3: Ist 1:1, Soll 1:2; A=1, V=2: Ist 1:1, Soll 1:2; eigene Quellprobe bestätigt das Ist); (2) A/V < 1/2 führt im Ist in die Spalte 1:2 (D/X möglich), im Soll gibt es keinen Effekt (A=1, V=3). A=0 verhält sich im Ist wie (2). Ab 5:1 stimmt das Ist überein (`X` ohne Tabelle), verbraucht aber einen Wurf (R-DMG-003).
- **Offen (Soll):** Stehen Verteidigungsstärken unter 1 (D0) im Soll nur über R-DMG-002? Angriffsstärke 0 (kein Effekt nach der Intervallform, nicht ausdrücklich bestätigt).

### R-DMG-002 · Angriffswert und Verteidigungswert beim Grundschuss
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Der Angriffswert eines Grundschusses ist der Wert `damage` der schießenden Einheit; er hängt nicht von deren Trefferpunkten, Gelände oder Bewegung ab (nur Codebeleg: im Auflösungscode wird nur `attacker.damage` gelesen). Der Verteidigungswert ist der Wert `defense` des Ziels **plus Deckungsbonus** des Zielfeldes (R-TER-003). CORE kennt keinen Rückfall, wenn `defense` fehlt; klassisch fällt `defense` auf `maxHp` des Ziels zurück (`defense ?? maxHp`). Beim Gegnerfeuer wie beim Spielerfeuer gleich.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** CORE `game-core.mjs:406-410`; LEGACY `game.js:512` (`effectiveDefense`), `game.js:536` (`applyCombatRoll`).
- **Beleg:** Code. T-CORE `core-game.test.mjs:69-77` (Gelände `crater` am Ziel führt zur Klasse `2-1`, der Test prüft die Klasse, nicht die Rechnung im Einzelnen; ob `crater` Deckung gibt, siehe `ter.md`).
- **Abweichung:** Rückfall `maxHp` nur klassisch. In `game.js:283` steht eine ältere `combatOutcome`-Definition mit rohem `target.defense ?? target.maxHp` ohne Deckung; sie wird durch die spätere Definition `game.js:538` überschrieben und ist damit nicht wirksam (nur Codebeleg).
- **Soll (bestätigt, #20, 08.12.2026):** Der effektive D-Wert ergibt sich aus der Kombination von Einheitentyp und Feldtyp; Sichtlinie ist davon getrennt. Konkrete Einheiten-/Feldwertkombinationen dürfen nicht erfunden werden. Ein fehlender effektiver D-Wert ist beim Level-/Datenimport ein Fehler. Ein nicht definierter Geländemodifikator bedeutet „keine Änderung“ am Grund-D (nicht D0). Ein bewusst ermittelter effektiver D0 ist zulässig; ein zulässiger Angriff mit positiver Angriffsstärke gegen ein Ziel mit effektivem D0 führt automatisch zu X, sofern keine ausdrückliche Sonderregel greift. Der Verteidigungswert D0 ist nicht das Kampfergebnis D (DMG-D2).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.14 (typabhängig: Wald, Sumpf, Trümmer verdoppeln die Verteidigung nur von Infanterie, Stadt verdreifacht Infanterie und verdoppelt alle übrigen; sonstiges Gelände ändert nichts), §5.11.2 (mitfahrende Infanterie erhält das Fahrzeuggelände), §3.05 (D0-Kommandoposten wird von jedem Angriff zerstört; in der Stadt D1, §7.14.2). Nur als Vorbild; die konkreten Typ×Feld-Werte von G.O.B.L.I.N. sind **nicht** dokumentiert.
- **Abweichung Ist ↔ Soll:** (K3, K4) Das Ist addiert pauschal +1 Deckung (R-TER-003) für alle Einheitentypen und klemmt die Verteidigung auf mindestens 1, ein D0-Ziel wird im Ist wie D1 behandelt. Klassisch fällt ein fehlendes `defense` auf `maxHp` zurück; das Soll nennt hier einen Importfehler. Konkrete Typ×Feld-Werte für das Soll fehlen im Projekt und sind zu liefern.
- **Offen (Soll):** Typ×Feld-Tabelle (Werte vom Auftraggeber/Katalog), additiv oder multiplikativ, Angriffsstärke 0 gegen D0, ob bei D0-Automatik ein Wurf verbraucht wird — Folgeauftrag #22 (SPEC-D); DMG-D2 (Rest).

### R-DMG-003 · Würfelwurf: eine Zahl 0…5 je Schuss
- **Profil:** CORE (deterministisch aus Spielstand), LEGACY (Zufallsquelle), FULL und Training (andere Quelle; nicht erfasst).
- **Beschreibung:** CORE: Aus dem Startwert des Spiels (Seed) und dem laufenden Generatorzustand entsteht je Schuss genau eine Zahl: `state = (1664525 · state + 1013904223) mod 2³²`, Wurf = `state mod 6` (0…5). Der Zustand wird bei **jedem** Schuss fortgeschrieben, auch wenn das Ergebnis feststeht (Klasse `5-1`) und auch bei Klasse `1-2`. Abgelehnte Befehle verbrauchen keinen Wurf. LEGACY klassisch: `floor(Zufall · 6)` aus `Math.random`; im Vollkatalog wird stattdessen die Missionsquelle (`missionRandom`) verwendet; im Lernmodus des Trainings wird `Math.random` durch einen eigenen Generator der Sitzung ersetzt (nur teilweise gelesen). Im geladenen LEGACY-Pfad speichert `command-history.js:109-122` (`index.html:295`) außerdem die Spielerwürfe (`phaseRolls`, Cursor `phaseRollCursor`): Nach Rückgängig wird derselbe Wurf ohne neuen Zufallsaufruf wiederverwendet, sofern Spielerphase und keine Missionsquelle des Vollkatalogs; Cursor-Rücksetzung (Rückgängig) und Leerung des Caches beim Phasenabschluss sind in R-DMG-011 und `fir.md` §3 belegt (Quellcodelesung).
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game-core.mjs:77-80` (`nextRoll`), `:411`; `game.js:537-538` (`combatRandom`, Wurf), `training-runtime.js:117`.
- **Beleg:** T-CORE `core-game.test.mjs:15-22` (zwei Läufe mit gleichem Seed ergeben identische Spuren). **Eigene Quellprobe:** Seed 1/2/3 liefert beim ersten Schuss (A=1,V=3) die Würfe 0/5/4; der Generatorzustand ändert sich bei allen neun geprüften Fällen inklusive `5-1`. Abgelehnte Befehle lassen den Zustand unverändert: T-CORE `core-phase.test.mjs:140-143`; `Fire` verbraucht den Wurf: T-CORE `core-game.test.mjs:69-77` (Generatorzustand ändert sich).
- **Abweichung:** Die Reproduzierbarkeit klassischer Würfe beruht auf diesem Cache, nicht auf `Math.random` allein. Beobachtung (aus der Arithmetik, nicht getestet): Multiplikator und Summand sind ungerade; deshalb wechselt die Parität des Generatorzustands bei jedem Schuss, und die Parität des Wurfs wechselt mit. Aufeinanderfolgende CORE-Würfe sind also nicht unabhängig. Das klassische Spiel verwendet eine andere Quelle; CORE- und Klassik-Würfe sind **nicht** zueinander reproduzierbar.
- **Soll (bestätigt, Auftraggeber, in [#17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603) von Codex wiedergegeben, 08.12.2026):** PCG32 mit festgelegtem Seed-/Stream-Verfahren für die erste Baseline. Keine Zufallsziehung bei den automatischen Ergebnissen: ≥5:1 → X, unter 1:2 → kein Effekt, positiver Angriff gegen effektives D0 → X (weder Dummywurf noch Rohschritt). Nicht entschieden: A=0 gegen D0.
- **Soll (bestätigt, #20, 08.12.2026):** Alte JavaScript-Replays müssen nicht kompatibel sein. Spielstände und Replays sollen innerhalb derselben Regel- und Engine-Version bei gleichem Startzustand reproduzierbar sein. Während der Neukonzeption wird keine versionsübergreifende v3-Kompatibilität verlangt; später ist Migration vorgesehen. Seed und aktueller RNG-Zustand sind für die Reproduzierbarkeit zu berücksichtigen. Bei 5:1 oder besser wird nicht gewürfelt (DMG-D1/D3). (Generator: siehe die folgende Soll-Zeile zu #17; PCG32 ist bestätigt.)
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): Würfel: ein W6 (§7.10); der Generator ist keine Regel.
- **Abweichung Ist ↔ Soll:** Das Ist verbraucht auch bei Klasse `5-1` einen Wurf (eigene Quellprobe) und würfelt 0…5 statt 1…6. Die Änderung der Ziehungsanzahl (kein Wurf ab 5:1), der Würfelabbildung und gegebenenfalls der CRT ist eine **Soll-Änderung gegenüber dem Ist**, keine Korrektur eines Fehlers; Ist und Soll bleiben getrennt.
- **Offen (Soll):** Verbrauchsordnung weiterer Zufallsursachen je Profil und Angriff mit mehreren Empfängern; A=0 gegen effektives D0 (nicht entschieden). Die Generatorwahl (PCG32) und die Frage der automatischen Ergebnisse sind durch #17 entschieden (siehe Soll); die technische Form (Seed/Stream, W6-Abbildung) liegt als Entwurf in `contract-baseline.md` (PR #29) und ist dort unabhängig zu prüfen. — DMG-D3 (Rest).

### R-DMG-004 · Kampftabelle (CRT)
- **Profil:** CORE, LEGACY (identisch).
- **Beschreibung:** Das Ergebnis ist `NE` (kein Effekt), `D` (Deaktivierung/Schaden) oder `X` (Zerstörung). Tabelle je Klasse über Wurf 0…5:

| Klasse | 0 | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|---|
| 1-2 | NE | NE | NE | NE | D | X |
| 1-1 | NE | NE | D | D | D | X |
| 2-1 | NE | D | D | X | X | X |
| 3-1 | D | D | X | X | X | X |
| 4-1 | D | X | X | X | X | X |
| 5-1 | X (ohne Tabelle, unabhängig vom Wurf) | | | | | |

O.G.R.E.-Tabelle (§7.10, Seite 16, Würfel 1…6) zum Vergleich; abweichende Zelle fett:

| Klasse | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| 1-2 | NE | NE | NE | NE | D | X |
| 1-1 | NE | NE | D | D | **X** | X |
| 2-1 | NE | D | D | X | X | X |
| 3-1 | D | D | X | X | X | X |
| 4-1 | D | X | X | X | X | X |
| ab 5-1 | automatisch X, kein Wurf | | | | | |

- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** CORE `game-core.mjs:28-34` (`CRT`) und `:411`; LEGACY `game.js:30` (`COMBAT_RULES.crt`) und `:536` (`ratio==='5-1'?'X':band[roll]`). Zeilenvergleich der beiden Tabellen: gleiche Einträge.
- **Beleg:** Code. T-CORE `core-phase.test.mjs:39,108,123-130` prüft einzelne `D`-Ergebnisse an festen Seeds, nicht die ganze Tabelle. Eigenständige Tabellentests nicht gelesen (`tests/v2-crt-preview.test.mjs` und `src/core/iron-dust-crt-ratio.mjs` existieren, **nicht gelesen**).
- **Soll (bestätigt, #20, 08.12.2026):** Die Kampftabelle übernimmt das O.G.R.E.-Kampftabellenmodell (DMG-D1). Die Zellen der O.G.R.E.-Tabelle stehen unten neben dem Ist; ob der Auftraggeber sie Zelle für Zelle bestätigt hat, ist **nicht dokumentiert** (K1 offen).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.10, Tabelle Seite 16 (Wurf 1…6, Bild geprüft). **Spalte 1:1 weicht vom Ist ab: Wurf 5 ist X (Ist: D).** Alle übrigen Spalten stimmen überein. Die Treadregel §7.13.2 (Wurf 5–6 = X bei 1:1) setzt die O.G.R.E.-Spalte voraus.
- **Abweichung Ist ↔ Soll:** Zeile 1-1, Wurf 5: Ist `D`, O.G.R.E. `X`. Die Ist-Spalten sind sonst gleich (Wurfindex 0…5 im Ist = Augenzahl 1…6 bei O.G.R.E.).
- **Offen (Soll):** Soll die Spalte 1:1 die O.G.R.E.-Spalte (Wurf 5 = X) sein? — K1 / DMG-D1 (Rest). Alttests prüfen die Tabelle nicht vollständig (`tests/v2-crt-preview.test.mjs` nicht gelesen).

### R-DMG-005 · Ergebnis `NE`
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Gemeinsam (CORE und LEGACY): Trefferpunkte und Deaktivierung des Ziels bleiben unverändert, der Schuss und der Wurf sind verbraucht. CORE: zusätzlich entsteht ein Ereignis `ShotResolved` mit Wurf, Klasse, Ergebnis, Trefferpunkten vorher/nachher und Deaktivierungsstatus; der CORE-Zustand erhält sonst keine Änderung am Ziel. LEGACY: `applyCombatRoll` setzt auch bei `NE` `lastOutcome` am Ziel und liefert ein Ergebnisobjekt (Klasse, Ergebnis, Wurf, Passagiere); Protokoll und Darstellung ergänzt `combat-feedback.js`. Das Ereignis `ShotResolved` und seine Felder gibt es nur im CORE.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game-core.mjs:411-428`; LEGACY `game.js:536-538`, `combat-feedback.js:56-75`.
- **Beleg:** Code. Eigene Quellprobe: (A=3,V=3, Seed 7) → `ShotResolved` mit `hpBefore=hpAfter=2`, `result NE`, `disabled false`.
- **Soll (bestätigt, #20, 08.12.2026):** Pro aufgelöstem Angriff gibt es **ein** Ereignis, nicht eines je Waffe; ein Angriff kann mehrere Waffen zusammenfassen. Der Name `ShotResolved` ist möglicherweise zu eng. Mindestinhalt: Angreifer, Ziel bzw. Zielkomponente, eingesetzte Waffen, berechnetes Verhältnisband, Würfelwert oder Grund für „automatisch“, Kampfergebnis, betroffene Komponenten. Für tatsächliche Zustandsänderungen sind geordnete Folgeereignisse vorgesehen (DMG-D5). **Ein Ereignisvertrag ist nicht entschieden**; der Auftraggeber hat nur Semantik und Mindestinhalt bestätigt.
- **Abweichung Ist ↔ Soll:** Das Ist-`ShotResolved` (nur CORE) trägt Angreifer, Ziel, Wurf, Klasse, Ergebnis, HP vorher/nachher und Deaktivierung; es kennt keine Waffenliste, keine Zielkomponente und kein „automatisch“. Das Ist wirkt als ein Ereignis je Schuss.
- **Soll (gewählt, Auftraggeber, [DP-04a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554343898) / [DP-04b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555225049) / [DP-03a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553112979)):** Ein **angenommener** Schuss verbraucht Feuerrecht und gegebenenfalls Munition auch bei NE (auch beim automatischen NE unter 1:2, ohne Zufallsziehung); ein unzulässiger Angriff verändert weder Ressourcen noch RNG. Ein gemeinsamer Angriff (addierte A-Werte) hat **einen** logischen W6, soweit das Ergebnis nicht automatisch feststeht (dann keine Ziehung); Tread-Angriffe haben **je Waffe** einen eigenen Wurf und Treffer-/Verlustereignisse müssen die Einzelwürfe erhalten.
- **Offen (Soll):** Name, Feldmenge, Folgeereignisse, Autorität (GameEvent/PlayerEvent), Bezug zu Replay/Savegame/RNG — DMG-D5 (vertragsblockierend; Vertragsform bei Codex).

### R-DMG-006 · Ergebnis `D` gegen Fahrzeuge: Deaktivierung, zweites `D` zerstört
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Trifft `D` ein Ziel, das **nicht** Infanterie ist: War das Ziel noch nicht deaktiviert, wird es deaktiviert (`disabled = true`) mit `disabledUntil = aktueller Zug + 1`, wenn der Schütze zum Spielerteam gehört, `+ 2` wenn zum Gegnerteam. Ist es bereits deaktiviert, wird es zerstört (`hp = 0`). **CORE:** Ein deaktiviertes Fahrzeug kann nicht bewegt werden (`UNIT_DISABLED`, keine erreichbaren Felder; Test nur für `Move`) und feuert nicht (`UNIT_DISABLED`, Code `game-core.mjs:100`). **LEGACY:** klassisches `attack` meldet einen deaktivierten Schützen per Hinweis, `enemyFire` liefert `false` (`combat-feedback.js:56-59,95-96`); es gibt keine Fehlercodes. Die Erholung erfolgt beim Beginn der Aktivierung des betroffenen Teams (R-TRN-003); beim Spielerteam so, dass eine vom Gegner im Zug 1 erzeugte Deaktivierung erst im Zug 3 endet.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** CORE `game-core.mjs:413-422`; LEGACY `game.js:536`.
- **Beleg:** T-CORE `core-phase.test.mjs:82-101` (Spieler-`D` auf Gegnerfahrzeug: `disabledUntil 2`, Erholung `UnitRecovered` im Gegnerzug 2); `:103-118` (Gegner-`D` auf Spielerfahrzeug: `disabledUntil 3`, `UNIT_DISABLED` bei Bewegung, Erholung im Spielerzug 3); `:120-131` (zweites `D` → `hp 0`). LEGACY: Code; T-VM-Test zur klassischen Erholung nicht gelesen.
- **Abweichung:** Die Frist `+1`/`+2` hängt vom **Team des Schützen**, nicht vom Ziel, ab. Die Asymmetrie ist implementiert, ihre fachliche Begründung wurde nicht gesucht.
- **Soll (bestätigt, #20, 08.12.2026):** Bei gewöhnlicher Nicht-Infanterie führt `D` zur Deaktivierung; ein weiteres `D` während der Deaktivierung zerstört die Einheit. Deaktivierungs- und Erholungsfristen folgen dem O.G.R.E.-Modell nach Ursache und Zugfolge; Gelände-Deaktivierung schließt den Erholungswurf zu Beginn des nächsten eigenen Zuges ein. Die Regel ist mit eindeutigen Phasen- und Zuggrenzen zu beschreiben (DMG-D4).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §4.02 Schritt 1 (Erholung zu Beginn des eigenen Zuges), §7.11: Treffer im Zug des Gegners → deaktiviert durch diesen Gegnerzug, den eigenen nächsten Zug und den folgenden Gegnerzug, danach Erholung (automatisch, im Erholungsschritt); Selbstdeaktivierung durch Ramm → durch den Gegnerzug, Erholung im nächsten eigenen Zug; Geländedeaktivierung → durch den Gegnerzug, danach Erholungswurf je eigenem Zug (1–2 bleibt, 3–6 erholt, §4.02 Schritt 1b, §5.08.4). Ein D wirkt nicht auf Ogres und Züge (§7.11).
- **Abweichung Ist ↔ Soll:** Treffer durch Fahrzeugfeuer: Das Ist (`disabledUntil = Zug + 1` bei Spielerangriff, `+ 2` bei Feindangriff) ist bei Spielerbeginn gleichwertig zum O.G.R.E.-Modell, jeweils: die **nächste eigene Aktivierung des getroffenen Teams entfällt, die darauffolgende ist wieder aktiv** (eigene Herleitung gegen `core-phase.test.mjs:82-131`, nicht getestet). Es gibt im Ist **keinen** Kandidaten für Ramm-Selbstdeaktivierung und für Gelände-Deaktivierung mit Erholungswurf.
- **Soll (gewählt, Auftraggeber, [DP-06b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238)):** **Gewöhnliche Fahrzeuge** (einschließlich Skimmer, Drohnen, U07): **Aktiv / Deaktiviert / Zerstört**, **keine Fahrzeug-HP-Skala**; erstes D deaktiviert (keine Bewegung, kein Feuer, keine eigenen Fähigkeiten; weiter lebend und feldbelegend), ein weiteres D **während** der Deaktivierung zerstört, X zerstört sofort; die Deaktivierung senkt D nicht. **Ursachenspezifische Erholung** (nach eigenen Aktivierungen, nicht nach globalen Zugnummern): (a) **Feuer außerhalb der eigenen Aktivierung (gegnerisches Feuer; für Eigenbeschuss siehe FR-02 unten)** → die nächste eigene Aktivierung des Fahrzeugs entfällt vollständig, automatische Erholung zu Beginn der darauffolgenden; (b) **Selbstdeaktivierung durch eigenes Rammen** → automatische Erholung zu Beginn der nächsten eigenen Aktivierung; (c) **Gelände-Deaktivierung** → zu Beginn der nächsten eigenen Aktivierung und danach jeder weiteren je ein logischer W6: 1–2 bleibt deaktiviert, 3–6 erholt. Ein misslungener Erholungswurf erhält nur den Status und ist **kein weiteres D**; automatische Erholung verbraucht keinen Zufall; Erholung vor der Bewegung; betroffen ist nur das Fahrzeug, nicht die ganze Seite; gleiche Semantik für beide Seiten.
- **Soll (gewählt, Auftraggeber, [MOV-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585531656)):** Gelände-Deaktivierung entsteht beim tatsächlichen Hineinfahren: gewöhnliche Kettenfahrzeuge (einschl. U07) in Sumpf/Trümmer, Skimmer (einschl. U26) in Wald/Sumpf/Trümmer: Bewegung endet, **ein W6, 1–2 deaktiviert, 3–6 aktiv**; Skimmer in Stadt: Bewegung endet ohne Wurf; Infanterie und Goblin-Plattformen keine zusätzlichen Gefahren; Gelände-D am Träger betrifft nur den Träger (kein Kampfwurf gegen Mitfahrer, kein automatischer Notausstieg). Straßen heben zusätzliche Untergrundgefahren auf. Details: `mov.md`/`ter.md` (SPEC-H3).
- **Soll (gewählt, Auftraggeber, [DP-12f](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584213694)):** **Rammen** (nur U01/U20) deaktiviert den Rammer **nicht**: keine Tread-Verluste, kein Komponentenschaden, keine Selbstdeaktivierung, kein Wurf. Die Erholungszeile (b) gilt daher nur, falls künftig eine Ramm-Selbstdeaktivierung definiert wird (im gewählten Soll nicht vorgesehen).
- **Abweichung Ist ↔ Soll:** (1) **Alt-HP-Zustand** (`hp = 0` bei Zerstörung) und das Team-abhängige `disabledUntil` (Schützen-Team `+1`/`+2`) entfallen zugunsten aktivierungsbezogener Erholung; das Ergebnis für Feuer außerhalb der eigenen Aktivierung entspricht nach der Herleitung oben dem Ist (nicht getestet). (2) **Neu gegenüber dem Ist:** Gelände-Deaktivierung mit Erholungswurf (im Ist kein Kandidat) und die Ramm-Aussage (keine Selbstdeaktivierung).
- **Soll (gewählt, Auftraggeber, [FR-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588030430) / [FR-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588136920)):** Die Zustände und die Erholung gelten ebenso für die **Gebäude U19/U23/U24** (kein HP, aktiv/deaktiviert/zerstört, keine Gebäudereparatur, bei Zerstörung eine Ruine; ein deaktiviertes Gebäude blockiert weiter Sicht, beobachtet nicht). **Eigenbeschuss:** D durch die eigene U13-Flächenrakete in der eigenen Aktivierung deaktiviert eigene gewöhnliche Fahrzeuge und Gebäude **sofort**; Rest der laufenden Aktivierung gesperrt, nächste eigene Aktivierung ausgesetzt, automatische Erholung am Beginn der darauffolgenden (kein Wurf; Beispiel: getroffen in Aktivierung 3 → Aktivierung 4 ausgesetzt, ab Beginn 5 aktiv; sitzbezogene Aktivierungen, keine globalen Zugnummern). Die **vorzeitige Fahrzeugreaktivierung durch Engineering bleibt erlaubt** (`eng.md`), ohne Reset verbrauchter Rechte oder anderer Bereitschaftssperren. Die Erholungszeile (a) gilt damit für Feuer **jeder Herkunft** außerhalb bzw. innerhalb der eigenen Aktivierung nach dieser Frist. Keine allgemeine Infanterie-/Goblin-Deaktivierung.
- **Offen (Soll):** Technische Abbildung (Recovery-Ursache, Bereitschaftsgrenze, deterministische Reihenfolge mehrerer Erholungswürfe): unabhängig zu reviewen; Ereignisse DMG-D5; Goblin: R-DMG-012.

### R-DMG-007 · Ergebnis `D` gegen Infanterie: ein Trefferpunkt
- **Profil:** CORE, LEGACY (Einordnung als Infanterie unterscheidet sich).
- **Beschreibung:** Ist das Ziel Infanterie, kostet `D` einen Trefferpunkt (nicht unter 0) und deaktiviert nicht; es gibt kein `disabledUntil`. CORE: Ziel mit Eigenschaft `infantry === true` **oder** `type === 'infantry'`. LEGACY: `infantry === true` **oder** `engineering === true` **oder** `id === 'infantry'`.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** CORE `game-core.mjs:415`; LEGACY `game.js:536`.
- **Beleg:** T-CORE `core-phase.test.mjs:120-131` (Infanterie-`D`: `hp 2`, nicht deaktiviert, `disabledUntil 0`). Fixture-Unterschied zwischen Typfeld und Eigenschaft nicht untersucht.
- **Abweichung:** Die Infanterie-Erkennung ist in CORE und Klassik **nicht gleich**: Klassik zählt Ingenieure (`engineering`) und die ID `infantry` mit, CORE zählt `type`.
- **Soll (bestätigt, #20, 08.12.2026):** Bei Infanterie reduziert `D` die Zahl der Trupps; Infanterie erhält dadurch nicht denselben Deaktivierungsstatus (DMG-D4).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.11 (D: Infanterie sofort um einen Trupp reduziert).
- **Abweichung Ist ↔ Soll:** Das Ist (HP−1, kein `disabledUntil`) entspricht der Aussage; die Erkennung als Infanterie ist in CORE und klassischem Pfad uneinheitlich (s. o.).
- **Soll (gewählt, Auftraggeber, [DP-06a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556015362)):** D reduziert den jeweiligen Verlustzähler um **genau eins**; bei 0 ist die Einheit zerstört; X zerstört den gesamten angegriffenen Zähler. **U04/U15:** 1…3 Trupps, Angriff und Grundverteidigung folgen der aktuellen Truppzahl (U04 mit drei Trupps nach D: A3/D3 → A2/D2). **U16/U17/U22:** zwei Verluststufen, A/D bleiben bis zur Zerstörung konstant. Kein Deaktivierungsstatus; die Geländeverteidigung wirkt auf den jeweils gültigen Grund-D.
- **Abweichung Ist ↔ Soll:** Das Ist (HP−1, kein `disabledUntil`) entspricht dem Soll; die uneinheitliche Infanterie-Erkennung (CORE `type`, Klassik `engineering`/ID) bleibt eine technische Abweichung (Infanterie als Datenmerkmal). Die zwei nebeneinander bestehenden Modelle sind im Soll **bestätigt**, nicht vereinheitlicht.
- **Offen (Soll):** Infanterie als Datenmerkmal (UNT, `unt.md`); Behandlung von Spezialinfanterie (O.G.R.E. §3.02.4/§15 nicht geprüft); Aufteilen/Zusammenführen nicht freigegeben.

### R-DMG-008 · Ergebnis `X`: Zerstörung unabhängig von Trefferpunkten
- **Profil:** CORE, LEGACY.
- **Beschreibung:** `X` setzt die Trefferpunkte des Ziels sofort auf 0, unabhängig vom bisherigen Wert (auch bei mehr als einem Trefferpunkt). Das Ziel gilt danach als zerstört (R-OBJ-002/003). Bei Klasse `5-1` ist das Ergebnis immer `X`.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game-core.mjs:411-413`; `game.js:536`.
- **Beleg:** Code; eigene Quellprobe: `5-1` ergibt `X`. Alttest-Beleg für `X` an einem Ziel mit mehreren Trefferpunkten nicht gezielt gelesen (T-CORE `core-game.test.mjs:26-30` zerstört den Kern).
- **Soll (bestätigt, #20, 08.12.2026):** `X` zerstört das angegriffene Ziel. Bei gewöhnlichen Einheiten ist das die Einheit; beim Goblin die betroffene Komponente bzw. der regelgemäße Tread-Schaden. „`X` setzt die Gesamt-HP jeder Einheit auf 0“ ist **keine** universelle Regel (DMG-D4).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.11 (X zerstört die angegriffene Einheit), §7.13.1 (X gegen eine Ogre-Waffe zerstört diese Waffe).
- **Abweichung Ist ↔ Soll:** Die Ist-Beschreibung (`hp = 0`) gilt für gewöhnliche Einheiten; Komponentenziele (Ogre-Systeme im Altspiel) sind nicht erfasst.
- **Soll (gewählt, Auftraggeber, [DP-06b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238) / [DP-03b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554134562)):** X zerstört Fahrzeuge (auch deaktivierte) sofort; gegen Goblin-Komponenten zerstört X genau die angegriffene Komponente. Zerstörte Fahrzeuge, Drohnen und vollständig zerstörte Goblin-Plattformen hinterlassen genau ein bergbares Wrack (nicht Infanterie, Gebäude, im Wasser/Fluss; keine zusätzlichen Wracks für Ladung; [DP-12g](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584289747)).
- **Offen (Soll):** Komponentenmodell des Goblin — R-DMG-012 (fachlich entschieden), technisch: Vertrag.

### R-DMG-009 · Ereignisse und Reihenfolge der Wirkung (CORE)
- **Profil:** CORE (nicht LEGACY).
- **Beschreibung:** Ein Schuss wirkt in dieser Folge auf einer Kopie des Zustands: Feuerverbrauch (`fired`), Wurf (RNG fortschreiben), Ergebnis anwenden, Ereignis `ShotResolved` (`attackerId`, `targetId`, `roll`, `ratio`, `result`, `hpBefore`, `hpAfter`, `disabled`), Siegprüfung. Der Eingabezustand wird nicht verändert; das Ergebnis ist `{state, events}` bzw. `{error}`.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game-core.mjs:396-430`.
- **Beleg:** T-CORE `core-game.test.mjs:15-30` (Wiederholung ergibt gleiche Spur und Ereignisse), `:69-77` (Eingabezustand unverändert nach `Fire`, Wurf verbraucht). Dies gilt nur für CORE; der Ereignisvertrag ist CORE-spezifisch.
- **Soll (bestätigt, #20, 08.12.2026):** Siehe R-DMG-005 (ein Ereignis je aufgelöstem Angriff, geordnete Folgeereignisse für tatsächliche Zustandsänderungen wie Deaktivierung, Infanterieverlust, Waffenzerstörung, Tread-Verlust, Zerstörung einer Einheit). Das Verhältnis der Ereignisse zu Replays, Savegames und RNG (z. B. ob sie die maßgebliche Wahrheit sind) ist **nicht entschieden** und als Vorschlag darzustellen, nicht als bestätigtes Soll (DMG-D5).
- **Abweichung Ist ↔ Soll:** Das Ist erzeugt `ShotResolved` und danach gegebenenfalls `GameEnded`; Folgeereignisse für Zustandsänderungen gibt es nur teilweise (`UnitRecovered` aus TRN).
- **Offen (Soll):** Ereignisvertrag (Felder, Reihenfolge, Autorität, Sichtfilter) — DMG-D5 (Rest).

### R-DMG-010 · Klassisch: Passagiere werden mit demselben Wurf aufgelöst
- **Profil:** LEGACY (Transportprofile; CORE: `Load`/`Unload` sind `UNSUPPORTED_COMMAND`).
- **Beschreibung:** Trifft ein Schuss eine Einheit mit eingeschifften Passagieren, wird jeder Passagier **mit demselben Würfelwurf** und gegen seinen **eigenen** Verteidigungswert (inklusive Deckung am Ort des Trägers) aufgelöst. Wird der Träger zerstört, steigen überlebende Passagiere am Ort des Trägers aus und gelten als bewegt. Eine Katalogregel (Drohnen) lässt mechanische Passagiere mit dem Träger vergehen.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game.js:538` (`combatOutcome`), `catalog-base-runtime.js:103-109`.
- **Beleg:** nur Codebeleg.
- **Soll (bestätigt, #20, 08.12.2026):** Transport ist ein eigener Katalogumfang und blockiert den grundlegenden Feuervertrag nicht. Transportierte Einheiten sind nicht pauschal immun; für Angriffe auf Transporter und Passagiere gilt grundsätzlich das O.G.R.E.-Muster. Der Feuer-/Ereignisvertrag muss Transporter, Passagiere und die aufgelösten Angriffsfolgen identifizieren können (DMG-D6, FIR-D4).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §5.11.2 (ein Würfelwurf je Angriff auf die Kombination, Quoten für Fahrzeug und alle Mitfahrenden getrennt, Ergebnisse getrennt angewandt, kein Spillover zwischen Fahrzeug und Mitfahrenden, §7.12.2; Mitfahrende erhalten das Fahrzeuggelände).
- **Abweichung Ist ↔ Soll:** Das Ist löst Träger und Passagiere in einem `combatOutcome` mit demselben Wurf auf (`game.js:538`), je Passagier mit eigenem Verteidigungswert und der Deckung am Trägerfeld; das entspricht im Muster der gemeinsamen Auflösung bei O.G.R.E. Eine **belegte** Abweichung gibt es nicht; ob das Deckungsmodell (Deckung des Trägerfelds statt „Fahrzeuggelände“, Wirkung auf Passagierdeckung) mit §5.11.2 übereinstimmt, ist ungeprüft und für den Transportauftrag (#24) offen. Drohnen vergehen mit dem Träger (GOBLIN-Erweiterung).
- **Soll (gewählt, Auftraggeber, [DP-07d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557081504) / [DP-07e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557236850) / [DP-12d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581896758)):** Träger und Mitfahrer sind eine Kombination mit **einem gemeinsamen W6**, sofern mindestens ein Empfänger einen Wurf braucht (automatische Ergebnisse bleiben automatisch); jeder Empfänger löst gegen den eigenen Grund-D (Mitfahrer mit der Terraindeckung des Fahrzeugs, z. B. Stadt ×2) auf; erst die direkten Treffer, danach Trägerverluste, verlorene Drohnen und Notausstieg. Einzelheiten: `trp.md` (R-TRP-005/-006/-007).
- **Abweichung Ist ↔ Soll:** Der Ist-Pfad (ein Wurf, je Passagier eigener Verteidigungswert, Deckung des Trägerfelds) entspricht im Muster dem gewählten Soll; die genaue Deckungsregel der Mitfahrer folgt dem Soll (Fahrzeug-Terrainregel), nicht der Ist-„Deckung am Trägerfeld“ allgemein (nicht belegt, ob gleich).
- **Offen (Soll):** technische Ereignisform für Träger-/Passagierfolgen (DMG-D6/FIR-D4).

### R-DMG-011 · Klassisch: Auflösung läuft über Wrapper-Kette
- **Profil:** LEGACY.
- **Beschreibung:** Die Auflösung `combatOutcome` wird von mehreren Wrappern umhüllt (Katalog: `catalog-base-runtime.js:103`, Spezialisten `catalog-specialists-runtime.js:64`, Darstellung `legacy-presentation.js:86`, Training `training-runtime.js:117`, Würfelcache für Rückgängig `command-history.js:109-122`). Der Kommentar in `legacy-presentation.js` zusagt, dass der Basisrechner genau einmal aufgerufen wird. Für `FIELD_TEST_LEGACY_v1` ist die Wrapper-Ladetabelle samt `active()`-Gates in `fir.md` §3 aufgeführt (Quellcodelesung): im Regelfall greifen Grundwrapper, `legacy-presentation.js` und der Würfel-Cache; Katalog-/Pilot-/Ogre-/Trainingswrapper nicht. Cache-Lebenszyklus: Snapshot speichert `rollCursor` (`command-history.js:30`), Rückgängig stellt ihn wieder her (`:94`), `clearPhaseCommands` (`:16-23`) leert Cache und Cursor und läuft über `commitPhaseBefore` (`:157-166`) vor `setTurnPhase`, `enemyTurn`, `finish`.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** siehe oben.
- **Beleg:** nur Codebeleg (Kommentar und Zuweisungen gelesen).
- **Soll (bestätigt, #20, 08.12.2026):** Transport als eigener Katalogumfang (siehe R-DMG-010).
- **Offen (Soll):** Fällt mit dem Katalogumfang zusammen — Issue #24; DMG-D6.

### R-DMG-012 · Komponentenschaden des Goblin (Soll-Aussage, ohne Ist-Kandidat)
- **Profil:** noch keinem Profil zugeordnet (Soll).
- **Beschreibung:** Der G.O.B.L.I.N.-Goblin übernimmt das O.G.R.E.-Schadensmuster für Waffen und Treads: `D` wirkt nicht auf den Goblin; `X` gegen eine Waffe zerstört die angegriffene Waffe; Tread-Angriffe erfolgen nach der **bestätigten Sonderregel** und reduzieren die Tread-Zahl. Der Goblin wird nicht durch einen generischen Deaktivierungsstatus abgebildet. Sonderfälle (Ogre-/Goblin-Waffen, Treads, Infanterie, Transport) sind getrennt zu prüfen; aus der Aussage werden keine neuen Einheitenregeln abgeleitet.
- **Status:** Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); kein Ist-Kandidat in diesem Dokument, nicht freigegeben.
- **Herkunft:** Auftraggeber (#20, DMG-D4). O.G.R.E.-Vorbild (Rules 6.2, nur für den **Ogre** belegt): §7.11 (D wirkt nicht auf Ogres), §7.13.1 (X zerstört die Waffe, D wirkt nicht), §7.13.2 (Treads: Angriff einer einzelnen Einheit, immer 1:1, Wurf 5–6, Verlust gleich der Angriffsstärke; bis zu drei Infanterietrupps im selben Feld dürfen kombinieren; in der Stadt nur Wurf 6, §7.14.2), §7.13.3 (Ogre erst zerstört, wenn alle feuerbereiten Waffen und Treads fehlen).
- **Beleg:** im Projekt keiner. Die „bestätigte Sonderregel“ steht weder in `docs/` noch in `docs/spec/**`. Altrepo-Ogre-/Siegebreaker-Pfade (`ogre-runtime.js`, `siegebreaker-weapons.js`) sind **nicht** erfasst.
- **Abweichung:** nicht bestimmbar, solange Regel und Werte fehlen.
- **Soll (gewählt, Auftraggeber, [DP-03a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553112979) / [DP-03b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554134562)):** Tread-Sonderregel bestätigt (kein Tread-D; je Waffe eigener W6, 5/6 trifft, Verlust = A der Waffe bis zu den aktuellen Treads; keine CRT-Automatik; kein Summenwurf). Treads, Waffenwerte und Bewegungsbänder: `unt.md` R-UNT-004, `wpn.md` R-WPN-001/003. **Zerstörungskriterium:** Treads 0 **und** alle Waffen zerstört/verschossen **und** alle Werkzeuge zerstört (Drohnenbuchten zählen nicht); das ist das **natürliche Kampfkriterium**, kein notwendiger Zustand für jeden Verlust: der Brückeneinsturz ([TER-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586150109)) bewirkt Ganzverlust auch bei intakten Waffen/Treads (`ter.md` R-TER-010): `unt.md` R-UNT-005.
- **Abweichung Ist ↔ Soll:** Der Hinweis „nicht bestimmbar“ ist erledigt; ein Ist-Kandidat dieses Dokuments bleibt weiterhin nicht erfasst (Ist-Belege: `wpn.md`, `unt.md`).
- **Offen (Soll):** Verhältnis zu R-OBJ-002/003 (`obj.md`); technisch: Komponentenmodell im Vertrag.

## 2. Randfälle

Die Tabelle beschreibt das **Ist** (Spalte „Ergebnis“); das bestätigte Soll steht bei den Kandidaten.

| Fall | Ergebnis | Beleg |
|---|---|---|
| A=0 | Klasse `1-2`; Wurf wird verbraucht | eigene Quellprobe |
| V=0 oder negativ | V wird auf 1 gesetzt (nur Formel) | Code |
| A ≥ 5·V | `X`, Wurf wird dennoch verbraucht | eigene Quellprobe |
| Wurf 5 bei 1-2 | `X` (kleine Chance) | Tabelle, Code |
| Ziel hat 3 Trefferpunkte, `X` | `hp = 0` | Code |
| `D` auf deaktiviertes Fahrzeug | zerstört | T-CORE `core-phase.test.mjs:120-131` |
| `D` auf Infanterie | −1 Trefferpunkt | T-CORE `core-phase.test.mjs:120-131` |
| `D` durch Gegner auf Spielerfahrzeug | `disabledUntil = Zug+2` | T-CORE `core-phase.test.mjs:103-118` |
| Abgelehnter Schuss | kein Wurf, kein Zustand | T-CORE `core-phase.test.mjs:140-143` |
| Zwei Läufe mit gleichem Seed | identische Spur | T-CORE `core-game.test.mjs:15-22` |

## 3. Stand der Entscheidungen (Auftraggeber, #20, 08.12.2026)

| ID | Stand | Rest offen |
|---|---|---|
| DMG-D1 | Verhältnis abrunden, Klassen, unter 1:2 kein Effekt, ab 5:1 X ohne Wurf, O.G.R.E.-Tabellenmodell bestätigt | Spalte 1:1 Wurf 5 (K1); Intervallform ist Umsetzung durch diese Spezifikation |
| DMG-D2 | Typ×Feld, Importfehler, „keine Änderung“, D0 ⇒ X bestätigt | Typ×Feld-Werte, additiv/multiplikativ, Angriff 0 gegen D0 (#22) |
| DMG-D3 | Reproduzierbarkeit je Version, Seed + RNG-Zustand, kein Wurf ab 5:1 bestätigt | Verbrauchsordnung weiterer Zufallsursachen; A=0 gegen D0; technische PCG-Form unabhängig prüfen (Generator PCG32 und automatische Ergebnisse ohne Ziehung bestätigt, #17) |
| DMG-D4 | Deaktivierung, Infanterie, Goblin-Muster, X-Semantik bestätigt | Tread-Sonderregel, Gelände-/Ramm-Deaktivierung (#22, #23). **Seit C1-DRAFT-7 fachlich gewählt:** Tread-Sonderregel ([DP-03a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553112979)), Goblin-Zerstörungskriterium ([DP-03b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554134562)), Fahrzeuge ohne HP und ursachenspezifische Erholung ([DP-06b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238)), Gelände-Deaktivierung ([MOV-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585531656)); Rammen deaktiviert den Rammer nicht ([DP-12f](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584213694)). Offen: technische Abbildung |
| DMG-D5 | Semantik und Mindestinhalt bestätigt | Name, Felder, Autorität (vertragsblockierend) |
| DMG-D6 | Transport als Katalogumfang bestätigt | Einzelfragen (#24). **Seit C1-DRAFT-7 fachlich gewählt:** gemeinsamer W6 für Träger und Mitfahrer, Notausstieg ([DP-07d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557081504), [DP-07e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557236850)); technisch offen: Ereignisform |

## 4. Bewusst nicht erfasst

Waffenlisten und Kettenschaden (Siegebreaker), Systemtreffer (Ogre), Streuschaden (Lenkflugkörper), Artillerie mit Beobachter, Spezialistenwerte, Erholung als Regel (siehe TRN), Wracks (WRK), Sichtbarkeit (VIS) — als **Ist** nicht erfasst; das gewählte Soll dazu steht in `wpn.md` (R-WPN-006/007), `trp.md`, `eng.md` und, für Wracks/Ruinen und Sicht, in `ter.md`/`los.md` (SPEC-H3).
