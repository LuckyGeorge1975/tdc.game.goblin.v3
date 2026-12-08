# SPEC-B · Gelände — Ist-Kandidaten (TER)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“ und kein Eintrag ist eine Soll-Regel.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #9.
- **Profile und Belegarten:** wie `docs/spec/mov.md` (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, T-MOD, nur Codebeleg).
- Bewegung: `docs/spec/mov.md`; Sichtlinie: `docs/spec/los.md`. Deckungswirkung auf den Kampf gehört zu FIR/DMG (Folgeauftrag); hier nur der Geländewert.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Testdatei und Zeilen gelesen, nicht gelaufen.
- **Herkunft der Werte:** `docs/RULE_MATRIX.md` §4 nennt sie ausdrücklich „G.O.B.L.I.N.-Playtestregeln … keine Aussage über ein fremdes Originalregelwerk“. Sie sind also weder als OGRE-Basis noch als freigegebene GOBLIN-Erweiterung belegt; die Zuordnung (OGRE-Basis/-Erweiterung/GOBLIN-Erweiterung) und der Buchabgleich liegen beim Auftraggeber.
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
- **Offen (Soll):** Deckung additiv (`+1`) oder anderes Modell; Zählung des Zielfeldgeländes (nicht des Angreifers) im Vertrag FIR festhalten — TER-D3.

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
3. **TER-D3:** Deckungsmodell (additiv +1) und Zuordnung zum Zielfeld (an FIR übergeben).
4. **TER-D4:** Behandlung fehlender/unbekannter Typen (Fehler statt Default) und Altlevel-Migration.
5. **TER-D5:** Dynamisches Gelände (Engineering/Zerstörung) im Basisregelwerk?
