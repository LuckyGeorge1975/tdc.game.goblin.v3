# SPEC-B · Gelände — Ist-Kandidaten (TER)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Soll-Zeilen sind „Soll (bestätigt, #20, …)“ oder, seit C1-DRAFT-7, „Soll (gewählt, Auftraggeber, …)“ mit Link auf den #17-Einzelbeleg (DP-02, DP-05a, DP-12g/h, MOV-REST-01/02, TER-REST-01/02; Nachführung: Issue #37, SPEC-H3); Ist-Text, Herkunft und Beleg bleiben unverändert.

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
- **Soll (gewählt, Auftraggeber, [DP-02b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553036839)):** Die gewählte Wertematrix kennt die Grundgelände `open-ground`, `forest`, `rubble-field`, `marsh`, `urban`, `mountain`, `ridge`, `crater`, `field-position`, `water`, `river`, `bridge`. **Straße ist kein eigener exklusiver Typ, sondern ein zusätzliches Feldmerkmal über dem Grundgelände**: Straße und Untergrund müssen gleichzeitig darstellbar sein (Straße durch Wald behält Walddeckung und -sicht); die einzelne `TerrainId` des Ist ist dafür nicht die vollständige Lösung (Vertrags-/Contentform technisch ausarbeiten).
- **Abweichung Ist ↔ Soll:** Im Ist ist `road` ein **exklusiver** Typ (ein Typ je Feld, R-TER-006); im Soll eine Überlagerung des Untergrunds. Die Typmenge sonst gleich.
- **Offen (Soll):** Welche Typen im Basisregelwerk oder Profil liegen; Herkunft je Typ (TER-D1).

### R-TER-002 · Bewegungskosten je Geländetyp und Bewegungsart
- **Profil:** CORE, LEGACY, FULL.
- **Beschreibung:** Die Kosten gelten für das **Betreten** eines Feldes. Standardwert (Ketten/Infanterie, `tracked`/`infantry`): offenes Gelände, Straße, Brücke, Feldstellung 1; Trümmerfeld, Berg, Höhenrücken, Wald, Stadtgebiet, Krater, Sumpf 2; Wasser und Fluss unpassierbar. Skimmer (`gev`): Sumpf, Wasser, Fluss, Krater 1, alle anderen wie Standard. Amphibische Infanterie: Wasser und Fluss 1, sonst Standard. Stationäre Einheiten (`fixed`) können kein Feld betreten.
- **Status:** Ist-Kandidat.
- **Herkunft:** `terrain-rules.js:21-27` (`movementCost`: Reihenfolge `fixed` → amphibisch → `gev`-Sonderkosten → Standard).
- **Beleg:** T-MOD `terrain-rules.test.mjs:18-27,28-33` (Wasser/Fluss: Ketten ∞, Infanterie ∞, amphibisch 1, Skimmer 1; Brücke 1; Sumpf Skimmer 1, Ketten 2); T-CORE `core-game.test.mjs:41-51` (Berg 2, Wasser für Kettenfahrzeug gesperrt); `core-phase.test.mjs:70-80` (Wald 2, Query und Befehl identisch). Weitere Typen: **nur Codebeleg** (Tabellenwerte).
- **Soll (gewählt, Auftraggeber, [MOV-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292)):** **Eintrittskosten** (Ketten/Goblins · Infanterie · Amphibische Infanterie · Skimmer): Offen/Brücke/Feldstellung 1·1·1·1; Wald/Trümmer/Berg/Höhenrücken/Stadt 2·2·2·2; Sumpf/Krater 2·2·2·1; Wasser/Fluss gesperrt·gesperrt·1·1. **Straße:** Eintrittskosten 1 auf grundsätzlich passierbarem Untergrund (keine Ersatzbrücke). Stationäre Einheiten bewegen nicht normal. Wrack-/Ruinenstopp für Fahrzeuge auch auf Straßen: `mov.md` R-MOV-011.
- **Abweichung Ist ↔ Soll:** Für die gelesenen Tabellenwerte keine belegte Abweichung (die Ist-Zeile nennt Sumpf für Skimmer 1, Wasser/Fluss für Skimmer 1 — wie Soll); neu im Soll: Straße als Überlagerung mit Kosten 1 auf dem Untergrund, die Ist-Straße ist ein Typ (R-TER-001).
- **Offen (Soll):** Quelle der Zahlen (Matrix oder `content/rules`, Vertrag/CONTENT-1) — TER-D2, technisch.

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
- **Soll (gewählt, Auftraggeber, [DP-02a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7552941094) / [DP-02b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553036839)):** **Multiplikative Geländeverteidigung nach dem Zielfeld** (Grund-D > 0): `open-ground` Grund-D (Infanterie wie andere); `forest`/`rubble-field`/`marsh`: Infanterie ×2, andere ×1; `urban`: Infanterie ×3, andere ×2; `mountain`/`ridge`/`crater`/`field-position`: Infanterie ×2, andere ×1; `water`/`river`/`bridge`: Grund-D. „Andere Ziele“ umfasst Fahrzeuge, Gebäude und einzeln angegriffene Goblin-Komponenten; **Treads erhalten keinen Verteidigungswert**. **Straße:** kein eigener Bonus; die Deckung des durchquerten Untergrunds bleibt (nicht doppelt addiert). Die **Feldstellung** schützt im gewählten Modell Infanterie; Fahrzeuge erhalten dort keinen D-Bonus. **Bewusstes Grund-D0:** in der Stadt effektives D1, sonst D0 (Straße ändert das nicht); positives A gegen effektives D0 → automatisch X ohne Wurf (B-24), effektives D1 wird nach CRT aufgelöst. Ein fehlendes anwendbares Grund-D bleibt ein **Fehler**, kein D0. **Mitfahrer an Bord:** eigener Grund-D mit der Fahrzeug-Geländeregel statt des Infanteriemultiplikators (Wald/Trümmer/Sumpf kein Multiplikator, Stadt ×2: [DP-07d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557081504)). **Wracks/Ruinen:** `ter.md` R-TER-008. Beste verfügbare Deckung gilt, keine Multiplikation von Untergrund, Wrack und Ruine.
- **Abweichung Ist ↔ Soll:** Das Ist-Modell (pauschal additiv `+1`, typunabhängig) ist **nicht** das gewählte Soll; die Typ×Feld-Tabelle ist im Soll vorhanden (multiplikativ).
- **Offen (Soll):** Zählung des Zielfeldgeländes (nicht des Angreifers) und die technische Wertematrix im Vertrag (TER-D3, technisch); Abgrenzung zu `C1-TER` (erstes Profil nur bewusst gewählte Geländetypen mit expliziten Daten).

### R-TER-004 · Sichtblockade als Geländeeigenschaft
- **Profil:** CORE, LEGACY, FULL.
- **Beschreibung:** Gelände mit Sichtblockade sind Trümmerfeld, Berg, Höhenrücken, Wald, Stadtgebiet. Alle übrigen Typen (offen, Sumpf, Wasser, Fluss, Straße, Brücke, Krater, Feldstellung) blockieren nicht. Wie die Blockade auf Linien wirkt, steht in `los.md`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `terrain-rules.js:5-17` (`blocksLos`), `:29`.
- **Beleg:** T-MOD `terrain-rules.test.mjs:28-33` (Wald/Krater), T-CORE `core-game.test.mjs:53-67` (Berg blockiert hinter sich). Übrige Typen: nur Codebeleg.
- **Soll (gewählt, Auftraggeber, [DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348)):** **Sichtblocker als Zwischenfelder: `forest`, `rubble-field`, `mountain`, `ridge`, `urban`.** Keine Blocker: `open-ground`, `marsh`, `water`, `river`, `bridge`, `crater`, `field-position`. **Straße erhält die Sichtwirkung des Untergrunds** (Straße durch Wald schafft keine freie Sichtschneise). Start- und Zielfeld sind keine Zwischenblocker; lebende Einheiten blockieren die Sicht nicht (Gebäude: siehe R-TER-008). **Zweidimensionales Sichtmodell**, keine zusätzlichen Höhenvorteile; Berge/Höhenrücken sind Blocker.
- **Abweichung Ist ↔ Soll:** Die Blockerliste des Ist (Trümmerfeld, Berg, Höhenrücken, Wald, Stadtgebiet) entspricht dem Soll; neu: Straße als Überlagerung, Wrack-/Ruinen-/Gebäudesicht (R-TER-008).
- **Offen (Soll):** Zuordnung der Blockerliste zu Profil/Szenario (TER-D1, technisch).

### R-TER-005 · Unbekannter oder fehlender Geländetyp
- **Profil:** CORE, LEGACY unterschiedlich; Zustandsvalidierung strikt.
- **Beschreibung:** Ein Feld ohne Geländeeintrag gilt in CORE als `open-ground`. `TerrainRules.get` fällt für unbekannte Typschlüssel ebenfalls auf `open-ground` zurück. In LEGACY liefert `terrainTypeAt` den Typ aus einer Typkarte; ist keiner gesetzt, aber das Feld in der alten Geländemenge (`terrain`), gilt `rubble-field`, sonst `open-ground`. Der versionierte Terrain-Zustand (R-TER-006) verwirft dagegen unbekannte Typen, doppelte und außerhalb liegende Zellen mit eindeutigen Fehlercodes.
- **Status:** Ist-Kandidat.
- **Herkunft:** `hex.mjs:8` (`terrainAt`), `terrain-rules.js:20` (`get`), `game.js:11` (`terrainTypeAt`), `terrain-state.mjs:20-31`.
- **Beleg:** T-MOD `tests/terrain-state.test.mjs:52-83` (ungültige Snapshots werden abgelehnt, Eingaben unverändert). Der Rückfall auf `open-ground` und die Altregel `rubble-field`: **nur Codebeleg**.
- **Abweichung:** Stille Standardwerte widersprechen dem Vertragsvorschlag „Unbekannte IDs sind Fehler, keine stillen Defaults“ (`docs/contracts.md` §7). `RULE_MATRIX.md` §4 nennt für Altszenarien „Berg-/Trümmerfelder“, der Code setzt nur `rubble-field`.
- **Soll (gewählt, Auftraggeber, [DP-02b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553036839)):** Ein fehlendes anwendbares Grund-D bleibt ein **Fehler, kein D0** (ebenso fehlende Werte beim Import, #20).
- **Offen (Soll):** Fehler statt Default im Content-Loader; Behandlung von Altlevels — TER-D4 (technisch).

### R-TER-006 · Versionierter Terrain-Zustand (inaktiver Datenvertrag)
- **Profil:** nur Probe/Datenvertrag (kein Gameplay-Aufrufer).
- **Beschreibung:** Ein Terrain-Snapshot (`schemaVersion 1`, Breite, Höhe, Zellen `{x,y,type}`) ist einfrierbar und serialisierbar; eine Projektion ersetzt einzelne Zellen. Bewegungskosten, Deckung und Zwischenfeld-Sicht werden danach aus dem neuen Gelände neu berechnet. Ausdrücklich keine erlaubte Übergangstabelle, kein Aktionsbudget, keine Replay-Bedeutung.
- **Status:** Ist-Kandidat, nur Hinweis auf die Datenform.
- **Herkunft:** `src/core/terrain-state.mjs:1-63`.
- **Beleg:** T-CORE-Funktionen auf geändertem Zustand: `terrain-state.test.mjs:28-51` (Bergfeld → offenes Gelände: Kosten 2→1, Deckung 1→0, Sicht frei); `:12-27` (einfrierbar, serialisierbar).
- **Soll (gewählt, Auftraggeber, [DP-11b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580145309) / [TER-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585909658)):** Dynamisches Gelände ist **gewählt**: Engineering-Übergänge (`eng.md`: Räumen, Feldstellung, Brücke bauen/sprengen) und ein **begrenzter Missionskatalog** (R-TER-009); Straßen bleiben bei Geländeumbau als Überlagerung erhalten.
- **Abweichung Ist ↔ Soll:** Der Ist-Datenvertrag kennt **keine** Übergangstabelle, kein Aktionsbudget und keine Replay-Bedeutung (siehe Beschreibung); das Soll verlangt geschlossene Übergänge.
- **Offen (Soll):** Eigener Vertrag mit Übergangstabelle, Snapshot-/Replay-Form des veränderlichen Geländes — TER-D5 (technisch).

### R-TER-007 · Geländebedingte Deaktivierung mit Erholungswurf (Soll-Aussage, kein Ist-Kandidat)
- **Profil:** noch keinem Profil zugeordnet (Soll).
- **Beschreibung:** Im Altbestand gibt es keine geländebedingte Deaktivierung. Suchbefund (Zuweisungen von `disabled`/`disabledUntil` im gepinnten Quelltext): `disabled` wird nur durch ein Kampfergebnis `D` gesetzt (`game.js:536` `applyCombatRoll`, CORE `game-core.mjs:417-418`, Probe-Module `src/core/iron-dust-*-probe.mjs`) und durch Reparatur wieder gelöscht (`catalog-specialists-runtime.js:152`). Sumpf, Trümmer und Wald wirken im Ist nur über Bewegungskosten und Deckung (R-TER-002, R-TER-003), nicht über Deaktivierung oder „Stuck“.
- **Status:** Soll-Aussage bestätigt (Auftraggeber, #20, DMG-D4); kein Ist-Kandidat, nicht freigegeben.
- **Herkunft:** Auftraggeber (#20, DMG-D4); O.G.R.E.-Vorbild unten.
- **Beleg:** Suchbefund über Zuweisungen (keine Vollsuche nach allen dynamischen Mustern); keine Tests gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** Gelände-Deaktivierung schließt den Erholungswurf zu Beginn des nächsten eigenen Zuges ein; die Beschreibung braucht eindeutige Phasen- und Zuggrenzen (siehe `trn.md` R-TRN-003). Welche Einheitenarten in welchem Gelände betroffen sind, ist damit nicht gesagt.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §4.02 Schritt 1(b) (Würfel je durch Wald, Trümmer oder Sumpf deaktivierter Einheit, unabhängig von der Dauer: 1–2 bleibt deaktiviert, 3–6 erholt), Schritt 2 (Einheiten, die in solches Gelände ziehen, müssen anhalten), Schritt 3 (Deaktivierungsprüfung für Panzer in Sumpf/Trümmer und GEV in Sumpf/Trümmer/Wald; wer in Schritt 2 schon geworfen hat, wirft nicht erneut), Schritt 5 (zweite GEV-Bewegung); §5.08.2 (GEV: Eintritt in Wald/Trümmer/Sumpf kostet 2, beendet die Bewegung, Wurf 1–2 deaktiviert; Erholungswurf zu Beginn jedes Zuges, 1–2 bleibt deaktiviert; Stadt wirkt wie Wald ohne Deaktivierungschance), §5.08.3 (schwere Kettenfahrzeuge im Sumpf: Wurf 1–2 = „Stuck“, dauerhaft unbeweglich, feuert weiter; Trümmer wirkt bei Ogre/Superschwer nicht, bei anderen schweren Kettenfahrzeugen wie Sumpf), §5.08.4 (leichte Kettenfahrzeuge im Sumpf/Trümmer: Wurf 1–2 deaktiviert, Erholungswurf zu Beginn des nächsten Zuges), §5.08.1 (Infanterie: keine weiteren Geländestrafen).
- **Abweichung Ist ↔ Soll:** Das Ist kennt weder Deaktivierung noch Erholungswurf durch Gelände. O.G.R.E. unterscheidet nach Einheitenart (GEV, schwere/leichte Ketten, Infanterie); das bestätigte Soll nennt diese Zuordnung nicht.
- **Soll (gewählt, Auftraggeber, [MOV-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585531656) / [DP-06b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238)):** **Gefahrenmatrix** beim tatsächlichen Hineinfahren: gewöhnliche Kettenfahrzeuge einschließlich U07 in Sumpf/Trümmer: Bewegung endet, ein W6 (1–2 deaktiviert, 3–6 aktiv); Skimmer einschließlich U26 in Wald/Sumpf/Trümmer: ebenso; Skimmer in Stadt: Bewegung endet ohne Wurf; Infanterie und Goblin-Plattformen: keine zusätzlichen Gefahren. **Kein „Stuck“-Modell** (keine eigene dauerhafte Festfahrregel). Erholung: zu Beginn der nächsten eigenen Aktivierung und danach jeder weiteren ein W6 (1–2 bleibt, 3–6 erholt; Fehlschlag kein weiteres D). Straßen heben zusätzliche Untergrundgefahren auf. Details: `mov.md` R-MOV-010, `dmg.md` R-DMG-006.
- **Abweichung Ist ↔ Soll:** Das Ist kennt keine Gelände-Deaktivierung; das Soll ist gegenüber dem O.G.R.E.-Vorbild bewusst vereinfacht (einheitliche gewöhnliche Kettenfahrzeuge, kein „Stuck“, Goblin-Plattformen ausgenommen).
- **Offen (Soll):** Technische Würfelabbildung und RNG-Reihenfolge (`contract-baseline.md` C1-RNG/PCG32 ist technisch eine Folge, nicht diese Regel); Zeitpunkt der Prüfung in Phasenbegriffen (technisch, TRN-D3).

### R-TER-008 · Wracks und Ruinen als Geländeobjekte (nur Soll)
- **Profil:** kein Ist-Kandidat (regelwirksame Wracks/Ruinen gibt es im Ist nicht; SPEC-G R-ENG-008 verweist nur auf ein logisches Wrack für Bergen); Soll-Eintrag.
- **Beschreibung:** Siehe Soll.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [DP-12g](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584289747) / [DP-12h1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584622358) / [DP-12h3](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584702318) / [DP-12h4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584777008)):** **Entstehung:** ein bergbares Wrack je zerstörtem gewöhnlichen Fahrzeug (einschließlich Skimmer/U07/stationärer Artillerie), aufgestellter Drohne und vollständig zerstörter Goblin-Plattform; **nicht** für Infanterie, Gebäude/Kern/Relais, im Wasser/Fluss oder für eingeschiffte Ladung; jede Einheit höchstens ein Wrack, mehrere Wracks auf einem Feld sind getrennte Gegenstände; keine automatische Auflösung nach Runden. **Deckung:** Fußinfanterie im Wrackfeld Grund-D ×2, in einer **Gebäuderuine ×3** (wie Stadt); Fahrzeuge/Goblin-Komponenten im Wrackfeld kein Bonus, in der Ruine ×2; eingeschiffte Infanterie: Fahrzeugregel; **beste Deckung gilt, keine Multiplikation** (offen + Wrack ×2, Stadt + Wrack ×3, mehrere Wracks addieren nichts); Bewusstes Grund-D0 in Ruinen wie Stadt → D1. **Sicht:** Fahrzeugwracks blockieren die Sicht **nicht**; **Gebäuderuinen blockieren** sie durch ihr Feld; **intakte Gebäude blockieren die Sicht ebenfalls** (schon vor dem Verlust, kein neuer Blocker durch Einsturz); bewegliche Truppen blockieren weiterhin nicht (Korrektur zu DP-05a); eine Einheit in einer Ruine kann herausfeuern und von außen angegriffen werden. **Bewegung:** `mov.md` R-MOV-011. **Entfernung:** nur durch Bergung/Räumung (`eng.md`; Ruine Kosten 2); nicht durch Überfahren, Beschuss, Rammen oder Zeitablauf; Ausnahme: **Versinken beim Brückeneinsturz** (R-TER-010).
- **Abweichung Ist ↔ Soll:** Neu gegenüber dem Ist.
- **Offen (Soll):** Ruinen-IDs/-Zustand und die geschlossene Räumaktion technisch ableiten; Gebäudeverlust erzeugt nach DP-12h3/FR-01 eine **nicht bergbare Ruine** (kein Truppen-/Fahrzeugwrackstatus); die Ausnahmen für Wasser/Fluss und Brückeneinsturz bleiben (siehe `obj.md`).

### R-TER-009 · Missions-Geländeeffekte (nur Soll)
- **Profil:** kein Ist-Kandidat; Soll-Eintrag.
- **Beschreibung:** Siehe Soll.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [TER-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585909658)):** **Begrenzter Missionskatalog** einmaliger, vorab für beide Seiten sichtbarer Geländeeffekte: Wald räumen (Wald → offen), Trümmer räumen (Trümmer → offen), Krater einebnen (Krater → offen), Trümmer entstehen lassen (offen → Trümmer), Brücke einstürzen lassen (Brücke → Fluss). Betroffenes Feld und **erwarteter Ausgangstyp** sind festgelegt; ist das Feld inzwischen anders verändert, **entfällt genau diese Geländeaktion** mit sichtbarer Begründung; Ereignis nicht wiederholen, andere Aktionen desselben Ereignisses laufen weiter; Nicht-Brücken-Änderungen sind auch unter Einheiten zulässig (nur Geländeänderung, kein Schaden/Gefahrenwurf); vorhandene Wracks/Ruinen bleiben; ohne handelnden Pionier und ohne Materialverbrauch. Keine beliebige Skript-/Objekt-Payload.
- **Abweichung Ist ↔ Soll:** Neu gegenüber dem Ist.
- **Offen (Soll):** technisch: geschlossene Triggeraktionen, Erwarteter-Vorzustand-Prüfung, Persistenz der Einmaligkeit trotz ausgefallener Geländeaktion.

### R-TER-010 · Besetzter Brückeneinsturz (nur Soll)
- **Profil:** kein Ist-Kandidat; Soll-Eintrag.
- **Beschreibung:** Siehe Soll.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [TER-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586150109)):** Feste Regel **ohne Zufallswurf**; das Brückenfeld wird Fluss. Nicht eingeschiffte Einheiten auf dem Feld: **Skimmer (auch deaktivierte)** und **Amphibische Infanterie U15** überleben unverändert (U15 mit unveränderter Truppzahl); **alle übrigen Einheiten sind verloren** (einschließlich Kettenfahrzeuge, stationärer Artillerie, aufgestellter Drohnen, Goblin-Plattformen und gegebenenfalls Gebäude); der **Goblinverlust ist eine neue Umwelt-Verlustursache** unabhängig von intakten Waffen/Treads und kein normaler CRT-Komponententreffer. Überlebende bleiben auf dem Flussfeld (kein zusätzlicher Schaden, keine Uferverlagerung). **Ladung:** ein überlebender U12 behält die gesamte Ladung; eine untergehende Forge verliert geladene Drohnen; kein zusätzlicher Angriffswurf gegen Ladung, kein erzwungenes Aussteigen. **Reste:** bestehende Wracks/Ruinen auf dem Einsturzfeld **versinken** und werden ohne Materialertrag entfernt; neue Verluste im Fluss erzeugen keine bergbaren Wracks oder Ruinen; versunkene Reste erscheinen nach Neubau nicht wieder. Überlebende behalten noch verfügbare Rechte; alle Verluste und ausgelösten Missionsereignisse werden vor dem Missionsergebnis abgearbeitet. Neubau weiterhin Kosten 2 (`eng.md`).
- **Abweichung Ist ↔ Soll:** Neu gegenüber dem Ist.
- **Offen (Soll):** technisch: echte Entfernung der Reste (nicht bloß Ausblenden), Idempotenz, keine doppelten Verlust-/Ladungs-/Wrackereignisse.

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

Stand der Soll-Nachführung (10.12.2026): fachlich entschieden TER-D1 (Sichtblocker), TER-D3, TER-D4 (Fehler statt D0), TER-D5, TER-D6; technisch offen: Datenform, Quelle der Zahlen, Würfel-/Snapshot-Form.

1. **TER-D1:** Typenliste, Herkunft und Sichtblocker-Liste. **Sichtblocker entschieden durch** [DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348); Straße als Überlagerung ([DP-02b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553036839)); Typenliste je Profil und Herkunft je Typ offen.
2. **TER-D2:** Quelle der Zahlen/Datenformat. **Offen** (Vertrag CONTENT/UNT, technisch); Kostenwerte gewählt ([MOV-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292)).
3. **TER-D3:** Typ×Feld-Verteidigung. **Entschieden durch** [DP-02a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7552941094) und [DP-02b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553036839) (multiplikativ); technische Wertematrix offen.
4. **TER-D4:** Fehlende/unbekannte Typen. **Entschieden:** fehlendes Grund-D ist ein Fehler ([DP-02b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553036839)); Altlevel-Migration technisch offen.
5. **TER-D5:** Dynamisches Gelände. **Entschieden durch** [TER-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585909658), [TER-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586150109) und `eng.md`; Snapshot-/Replay-Form technisch offen.
6. **TER-D6:** Geländebedingte Deaktivierung. **Entschieden durch** [MOV-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585531656) und [DP-06b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238); Würfelabbildung (K8-Rest) technisch offen.
