# SPEC-B · Gelände — Ist-Kandidaten (TER)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“ und kein Eintrag ist eine Soll-Regel.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #9.
- **Profile und Belegarten:** wie `docs/spec/mov.md` (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, T-MOD, nur Codebeleg).
- Bewegung: `docs/spec/mov.md`; Sichtlinie: `docs/spec/los.md`. Deckungswirkung auf den Kampf gehört zu FIR/DMG (Folgeauftrag); hier nur der Geländewert.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Testdatei und Zeilen gelesen, nicht gelaufen.
- **Herkunft der Werte:** `docs/RULE_MATRIX.md` §4 nennt sie ausdrücklich „G.O.B.L.I.N.-Playtestregeln … keine Aussage über ein fremdes Originalregelwerk“. Sie sind also weder als OGRE-Basis noch als freigegebene GOBLIN-Erweiterung belegt; die Zuordnung (OGRE-Basis/-Erweiterung/GOBLIN-Erweiterung) und der Buchabgleich liegen beim Auftraggeber.
- **SPEC-D (Issue #22):** R-TER-003 um die Soll-Aussage aus #20 (Typ×Feld) ergänzt, neu R-TER-007 (geländebedingte Deaktivierung). Status bleibt „Ist-Kandidat“; Soll-Zeilen sind als solche gekennzeichnet, nichts ist freigegeben. Bestätigung von K4 laut Übertragungskommentar in #20 (folgt unmittelbar aus DMG-D2).
- **Nicht erfasst:** Pilotprofile mit Sondergelände, Engineering-Übergänge zwischen Geländetypen als Spielzug (nur der inaktive Datenvertrag in R-TER-006), Darstellung (`terrain-display.js`, `terrain-tiles.js`; Rendering ist nicht Regel).

## 1. Kandidaten

### R-TER-001 · Geländetypen und Regelschlüssel
- **Profil:** CORE, LEGACY, FULL (eine gemeinsame Tabelle `TerrainRules`).
- **Beschreibung:** Jedes Feld hat genau einen Geländetyp. Der Typschlüssel ist der einzige Träger der Regelwirkung (Bewegungskosten, Deckung, Sichtblockade); Aussehen ändert nichts. Es gibt zwölf Typen: `open-ground`, `rubble-field`, `mountain`, `ridge`, `forest`, `marsh`, `water`, `river`, `road`, `bridge`, `urban`, `crater`, dazu den virtuellen Typ `field-position` (Feldstellung), der durch Engineering entsteht.
- **Status:** Ist-Kandidat.
- **Herkunft:** `terrain-rules.js:4-18` (Tabelle), `terrain-rules-module.mjs` (ES-Modul-Hülle); `docs/RULE_MATRIX.md` §4 (Tabelle) und Zeile 244 (Feldstellung).
- **Beleg:** T-MOD `tests/terrain-rules.test.mjs:6-16` (zwölf Typen plus Feldstellung haben vollständige Regeln; die Bezeichnungen kommen in der Matrix vor — das prüft Namen, **nicht** die Zahlenwerte).
- **Abweichung:** Die Tabelle in `RULE_MATRIX.md` §4 führt `field-position` nicht; sie wird nur in einem späteren Abschnitt (Zeile 244) beschrieben. Zahlenwerte von Matrix und Code stimmen in den gelesenen Zeilen überein; das ist ein Augenscheinvergleich, kein Test.
- **Offen (Soll):** Welche Typen gehören ins Basisregelwerk, welche in Szenario-/Profilebene? Herkunft je Typ klären (TER-D1).

### R-TER-002 · Bewegungskosten je Geländetyp und Bewegungsart
- **Profil:** CORE, LEGACY, FULL.
- **Beschreibung:** Die Kosten gelten für das **Betreten** eines Feldes. Standardwert (Ketten/Infanterie, `tracked`/`infantry`): offenes Gelände, Straße, Brücke, Feldstellung 1; Trümmerfeld, Berg, Höhenrücken, Wald, Stadtgebiet, Krater, Sumpf 2; Wasser und Fluss unpassierbar. Skimmer (`gev`): Sumpf, Wasser, Fluss, Krater 1, alle anderen wie Standard. Amphibische Infanterie: Wasser und Fluss 1, sonst Standard. Stationäre Einheiten (`fixed`) können kein Feld betreten.
- **Status:** Ist-Kandidat.
- **Herkunft:** `terrain-rules.js:21-27` (`movementCost`: Reihenfolge `fixed` → amphibisch → `gev`-Sonderkosten → Standard).
- **Beleg:** T-MOD `terrain-rules.test.mjs:18-27,28-33` (Wasser/Fluss: Ketten ∞, Infanterie ∞, amphibisch 1, Skimmer 1; Brücke 1; Sumpf Skimmer 1, Ketten 2); T-CORE `core-game.test.mjs:41-51` (Berg 2, Wasser für Kettenfahrzeug gesperrt); `core-phase.test.mjs:70-80` (Wald 2, Query und Befehl identisch). Weitere Typen: **nur Codebeleg** (Tabellenwerte).
- **Offen (Soll):** Soll die Matrix Quelle der Zahlen sein, oder Daten in `content/rules` (Vertrag/CONTENT-1)? — TER-D2.

### R-TER-003 · Deckung
- **Profil:** CORE, LEGACY, FULL.
- **Beschreibung:** Deckung ist ein Geländewert: `+1` für Trümmerfeld, Berg, Höhenrücken, Wald, Stadtgebiet, Krater, Feldstellung; `0` sonst. Sie erhöht die effektive Verteidigung des Ziels. Deckung und Sichtblockade sind getrennte Eigenschaften (Krater: Deckung ja, Sichtblockade nein).
- **Status:** Ist-Kandidat.
- **Herkunft:** `terrain-rules.js:28` (`coverBonus`), Anwendung `game.js:512` (`effectiveDefense`).
- **Beleg:** T-MOD `terrain-rules.test.mjs:28-33` (Wald und Krater: Deckung 1; Wald blockiert Sicht, Krater nicht); T-CORE `core-game.test.mjs:69-77` (Krater erhöht Verteidigung; Quote 2-1). Berechnung der Quote gehört zu FIR/DMG.
- **Ist-Befund je Einheitenart (Quellcodelesung):** Die Deckung hängt nur vom Geländetyp des **Zielfelds** ab, nicht vom Einheitentyp: `effectiveDefense` addiert `coverBonus(terrainTypeAt(target))` für jede Einheit (`game.js:512`, CORE `game-core.mjs:409`; ebenso für Komponenten `catalog-specialists-runtime.js:188`, `combat-feedback.js:110`, Ogre `ogre-runtime.js:31`). Es gibt im Ist keine Tabelle Einheitentyp × Feldtyp. Passagiere werden mit der Deckung am Ort des Trägers aufgelöst (`dmg.md` R-DMG-010).
- **Soll (bestätigt, #20, 08.12.2026):** Die effektive Verteidigung ergibt sich aus Einheitentyp und Feldtyp (nicht pauschal +1). Konkrete Kombinationen werden nicht erfunden; **fehlende Werte sind als fehlend zu markieren**. Ein fehlender effektiver D-Wert beim Import ist ein Fehler; ein nicht definierter Geländemodifikator bedeutet keine Änderung am Grund-D (nicht D0). Bewusst ermitteltes D0 ist zulässig (positiver Angriff gegen effektives D0 → X, `dmg.md` R-DMG-002). LoS bleibt getrennt vom effektiven D-Wert.
**O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.14.1 (Wald, Sumpf, Trümmer verdoppeln die Verteidigung von **Infanterie**, andere Einheiten nicht), §7.14.2 (Stadt: Infanterie ×3, alle anderen ×2; D0-Einheit in der Stadt hat Verteidigung 1), §7.14.3 (Einheit auf Straße erhält den vollen Geländebonus ihres Feldes), §5.11.2/§5.11 (mitfahrende Infanterie erhält das Gelände des Fahrzeugs). Das O.G.R.E.-Muster ist multiplikativ und typabhängig; Zahlen daraus sind **keine** G.O.B.L.I.N.-Werte.
- **Abweichung Ist ↔ Soll:** Das Ist (pauschal `+1`, additiv, typunabhängig) widerspricht dem bestätigten Soll „Einheitentyp × Feldtyp“ (K4). Eine Typ×Feld-Tabelle existiert im Ist nicht; die Menge der Kombinationen und ihre Werte sind **nicht vorhanden**.
- **Offen (Soll):** Welche Einheitentypen und Feldtypen im ersten Profil Werte brauchen und welche Werte gelten (vom Auftraggeber/Katalog zu nennen, Wert fehlt bis dahin); additiv oder multiplikativ; Zählung des Zielfeldgeländes (nicht des Angreifers) — TER-D3 (Rest); Abgrenzung zu `C1-TER` (erstes Profil nur bewusst gewählte Geländetypen mit expliziten Daten).

### R-TER-004 · Sichtblockade als Geländeeigenschaft
- **Profil:** CORE, LEGACY, FULL.
- **Beschreibung:** Gelände mit Sichtblockade sind Trümmerfeld, Berg, Höhenrücken, Wald, Stadtgebiet. Alle übrigen Typen (offen, Sumpf, Wasser, Fluss, Straße, Brücke, Krater, Feldstellung) blockieren nicht. Wie die Blockade auf Linien wirkt, steht in `los.md`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `terrain-rules.js:5-17` (`blocksLos`), `:29`.
- **Beleg:** T-MOD `terrain-rules.test.mjs:28-33` (Wald/Krater), T-CORE `core-game.test.mjs:53-67` (Berg blockiert hinter sich). Übrige Typen: nur Codebeleg.
- **Offen (Soll):** Liste der Blocker im Soll; Höhenstufen/Berg als Höhe statt Blocker? — TER-D1.

### R-TER-005 · Unbekannter oder fehlender Geländetyp
- **Profil:** CORE, LEGACY unterschiedlich; Zustandsvalidierung strikt.
- **Beschreibung:** Ein Feld ohne Geländeeintrag gilt in CORE als `open-ground`. `TerrainRules.get` fällt für unbekannte Typschlüssel ebenfalls auf `open-ground` zurück. In LEGACY liefert `terrainTypeAt` den Typ aus einer Typkarte; ist keiner gesetzt, aber das Feld in der alten Geländemenge (`terrain`), gilt `rubble-field`, sonst `open-ground`. Der versionierte Terrain-Zustand (R-TER-006) verwirft dagegen unbekannte Typen, doppelte und außerhalb liegende Zellen mit eindeutigen Fehlercodes.
- **Status:** Ist-Kandidat.
- **Herkunft:** `hex.mjs:8` (`terrainAt`), `terrain-rules.js:20` (`get`), `game.js:11` (`terrainTypeAt`), `terrain-state.mjs:20-31`.
- **Beleg:** T-MOD `tests/terrain-state.test.mjs:52-83` (ungültige Snapshots werden abgelehnt, Eingaben unverändert). Der Rückfall auf `open-ground` und die Altregel `rubble-field`: **nur Codebeleg**.
- **Abweichung:** Stille Standardwerte widersprechen dem Vertragsvorschlag „Unbekannte IDs sind Fehler, keine stillen Defaults“ (`docs/contracts.md` §7). `RULE_MATRIX.md` §4 nennt für Altszenarien „Berg-/Trümmerfelder“, der Code setzt nur `rubble-field`.
- **Offen (Soll):** Fehler statt Default im Content-Loader; Behandlung von Altlevels — TER-D4.

### R-TER-006 · Versionierter Terrain-Zustand (inaktiver Datenvertrag)
- **Profil:** nur Probe/Datenvertrag (kein Gameplay-Aufrufer).
- **Beschreibung:** Ein Terrain-Snapshot (`schemaVersion 1`, Breite, Höhe, Zellen `{x,y,type}`) ist einfrierbar und serialisierbar; eine Projektion ersetzt einzelne Zellen. Bewegungskosten, Deckung und Zwischenfeld-Sicht werden danach aus dem neuen Gelände neu berechnet. Ausdrücklich keine erlaubte Übergangstabelle, kein Aktionsbudget, keine Replay-Bedeutung.
- **Status:** Ist-Kandidat, nur Hinweis auf die Datenform.
- **Herkunft:** `src/core/terrain-state.mjs:1-63`.
- **Beleg:** T-CORE-Funktionen auf geändertem Zustand: `terrain-state.test.mjs:28-51` (Bergfeld → offenes Gelände: Kosten 2→1, Deckung 1→0, Sicht frei); `:12-27` (einfrierbar, serialisierbar).
- **Offen (Soll):** Ist dynamisches Gelände (Engineering, Zerstörung) im Basisregelwerk? Wenn ja, eigener Vertrag mit Übergangstabelle — TER-D5.

### R-TER-007 · Geländebedingte Deaktivierung mit Erholungswurf (Soll-Aussage, kein Ist-Kandidat)
- **Profil:** noch keinem Profil zugeordnet (Soll).
- **Beschreibung:** Im Altbestand gibt es keine geländebedingte Deaktivierung. Suchbefund (Zuweisungen von `disabled`/`disabledUntil` im gepinnten Quelltext): `disabled` wird nur durch ein Kampfergebnis `D` gesetzt (`game.js:536` `applyCombatRoll`, CORE `game-core.mjs:417-418`, Probe-Module `src/core/iron-dust-*-probe.mjs`) und durch Reparatur wieder gelöscht (`catalog-specialists-runtime.js:152`). Sumpf, Trümmer und Wald wirken im Ist nur über Bewegungskosten und Deckung (R-TER-002, R-TER-003), nicht über Deaktivierung oder „Stuck“.
- **Status:** Soll-Aussage bestätigt (Auftraggeber, #20, DMG-D4); kein Ist-Kandidat, nicht freigegeben.
- **Herkunft:** Auftraggeber (#20, DMG-D4); O.G.R.E.-Vorbild unten.
- **Beleg:** Suchbefund über Zuweisungen (keine Vollsuche nach allen dynamischen Mustern); keine Tests gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** Gelände-Deaktivierung schließt den Erholungswurf zu Beginn des nächsten eigenen Zuges ein; die Beschreibung braucht eindeutige Phasen- und Zuggrenzen (siehe `trn.md` R-TRN-003). Welche Einheitenarten in welchem Gelände betroffen sind, ist damit nicht gesagt.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §4.02 Schritt 1(b) (Würfel je durch Wald, Trümmer oder Sumpf deaktivierter Einheit, unabhängig von der Dauer: 1–2 bleibt deaktiviert, 3–6 erholt), Schritt 2 (Einheiten, die in solches Gelände ziehen, müssen anhalten), Schritt 3 (Deaktivierungsprüfung für Panzer in Sumpf/Trümmer und GEV in Sumpf/Trümmer/Wald; wer in Schritt 2 schon geworfen hat, wirft nicht erneut), Schritt 5 (zweite GEV-Bewegung); §5.08.2 (GEV: Eintritt in Wald/Trümmer/Sumpf kostet 2, beendet die Bewegung, Wurf 1–2 deaktiviert; Erholungswurf zu Beginn jedes Zuges, 1–2 bleibt deaktiviert; Stadt wirkt wie Wald ohne Deaktivierungschance), §5.08.3 (schwere Kettenfahrzeuge im Sumpf: Wurf 1–2 = „Stuck“, dauerhaft unbeweglich, feuert weiter; Trümmer wirkt bei Ogre/Superschwer nicht, bei anderen schweren Kettenfahrzeugen wie Sumpf), §5.08.4 (leichte Kettenfahrzeuge im Sumpf/Trümmer: Wurf 1–2 deaktiviert, Erholungswurf zu Beginn des nächsten Zuges), §5.08.1 (Infanterie: keine weiteren Geländestrafen).
- **Abweichung Ist ↔ Soll:** Das Ist kennt weder Deaktivierung noch Erholungswurf durch Gelände. O.G.R.E. unterscheidet nach Einheitenart (GEV, schwere/leichte Ketten, Infanterie); das bestätigte Soll nennt diese Zuordnung nicht.
- **Offen (Soll):** Welche Einheitenarten und Geländetypen im ersten Profil betroffen sind (und ob „Stuck“ übernommen wird); wie der Wurf auf 1–6 abgebildet wird (RNG-Reihenfolge und Zählung gegenüber Kampfwürfen, `contract-baseline.md` C1-RNG/PCG32 ist technisch eine Folge, nicht diese Regel); Zeitpunkt der Prüfung (Eintritt, Phase) und der Erholungswurf in Phasenbegriffen — K8, TRN-D3.

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Wasser/Fluss für Ketten, Infanterie, amphibische Infanterie, Skimmer | T-MOD belegt |
| Sumpf Skimmer vs. Ketten | T-MOD belegt |
| Krater: Deckung ohne Sichtblockade, Kosten 2/1 | T-MOD belegt (Deckung/Sicht), Kosten nur Code |
| Mehrere Typen pro Feld | im Vertrag ausgeschlossen (ein Typ pro Zelle, `DUPLICATE_TERRAIN_CELL`); T-MOD `terrain-state.test.mjs:52-83` |
| Geländewechsel während der Partie | nur inaktiver Datenvertrag (R-TER-006) |
| Zahlenwerte gegen OGRE | nicht geprüft; Auftraggeber |

## 3. Entscheidungen, die Verträge blockieren

1. **TER-D1:** Typenliste, Herkunft je Typ (OGRE/GOBLIN) und Sichtblocker-Liste.
2. **TER-D2:** Quelle der Zahlen: Spezifikation, generierte Content-Daten; Datenformat für Kosten je Bewegungsart (Vertrag CONTENT/UNT).
3. **TER-D3:** Soll „Einheitentyp × Feldtyp“ bestätigt (#20), Werte und Typmengen fehlen; additiv oder multiplikativ; Zuordnung zum Zielfeld (an FIR übergeben).
4. **TER-D4:** Behandlung fehlender/unbekannter Typen (Fehler statt Default) und Altlevel-Migration.
5. **TER-D5:** Dynamisches Gelände (Engineering/Zerstörung) im Basisregelwerk?
6. **TER-D6:** Geländebedingte Deaktivierung (R-TER-007): betroffene Einheitenarten/Geländetypen, „Stuck“, Würfelabbildung (K8-Rest).
