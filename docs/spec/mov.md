# SPEC-B · Bewegung — Ist-Kandidaten (MOV)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“ und kein Eintrag ist eine Soll-Regel. Er beschreibt nur, was der Altbestand an der gepinnten Revision tut.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Pfade/Zeilen beziehen sich auf diesen Stand. Auftrag: Issue #9.
- **Profile und Belegarten:** wie `docs/spec/trn.md` §1 (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, nur Codebeleg). Zusätzlich **T-MOD**: Funktionstest eines einzelnen Moduls (z. B. `terrain-rules.js`, `supercover-line.mjs`, `skimmer-budget.js`), nicht des Dispatchers. T-PROBE und T-MOD belegen nur das jeweilige Modul, nicht den allgemeinen CORE.
- Gelände (Kosten, Deckung, Sichtblocker): `docs/spec/ter.md`. Sichtlinie: `docs/spec/los.md`. Zugfolge, Phasen: `docs/spec/trn.md`.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Testdatei und Zeilen gelesen, nicht gelaufen.
- **Nicht erfasst (Folgeaufträge):** Rammen, Einschiffen/Ausschiffen (Transport), Spezialisten-/Engineer-Bewegung, Gegnerbewegung als KI-Verhalten (`findEnemyStep`, `game.js` ≈:165; das ist Entscheidungslogik, keine Regel), Systemzustände (Ogre-Laufwerke) als Regel, Skimmer-Pilotprofile jenseits des Budgets. Die Ausführung eines Spielerzugs im klassischen LEGACY (Eingabepfad der Benutzeroberfläche) wurde nicht im Detail gelesen; gelesen wurden Pfadsuche und Budgets.

## 1. Kandidaten

### R-MOV-001 · Hexraster, Nachbarschaft, Kartenrand
- **Profil:** CORE, LEGACY (FULL nutzt die LEGACY-Funktionen).
- **Beschreibung:** Die Karte ist ein Raster aus `width × height` Hexfeldern mit ganzzahligen Koordinaten im „odd-row“-Offset-Schema (ungerade Zeilen nach rechts verschoben). Jedes Feld hat sechs Nachbarn. Felder außerhalb der Karte sind nicht betretbar. CORE rechnet intern in Axialkoordinaten und liefert/akzeptiert nur Offset.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `src/core/hex.mjs:7` (`inside`), `:10-20` (`axial`/`offset`/`neighbors`); LEGACY `game.js:132` (`hexNeighbors`), Kartenprüfung `:133`.
- **Beleg:** T-CORE `tests/core-game.test.mjs:41-51` (`OUT_OF_BOUNDS`, alle erreichbaren Felder innerhalb 12×8). Gleichheit der Nachbarschaft CORE ↔ LEGACY: **nur Codevergleich** (kein Test gelesen).
- **Offen (Soll):** Koordinatensystem im neuen Vertrag (Offset wie im Ist oder axial, Vorschlag O-8 in `docs/decisions.md`) — MOV-D1.

### R-MOV-002 · Hexdistanz
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Distanz ist die Anzahl der Hexschritte zwischen zwei Feldern (Maximum der drei Axialdifferenzen). Sie dient Reichweite und Bewegung; sie ignoriert Gelände und Einheiten.
- **Status:** Ist-Kandidat.
- **Herkunft:** `hex.mjs:13-16` (`hexDistance`), `game.js:134` (`dist`); `supercover-line.mjs:2` rechnet die Axialumwandlung mit `Math.floor(y/2)`, `hex.mjs` mit `(y&1)` — für nichtnegative Zeilen identisch.
- **Beleg:** T-CORE `core-game.test.mjs:53-56` (Distanz benachbarter Felder = 1).
- **Offen (Soll):** keine eigene; Teil von MOV-D1.

### R-MOV-003 · Bewegungsallowance in der Bewegungsphase
- **Profil:** CORE, LEGACY.
- **Beschreibung:** In der Bewegungsphase darf jede eigene, handlungsfähige Einheit einmal bewegen; die Allowance ist ihr Bewegungswert (`move`). Einheiten mit Bewegungswert 0 (stationär) können nicht ziehen. Tote, deaktivierte oder eingeschiffte Einheiten bewegen nicht.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:227-235` (Prüfung), `hex.mjs:81-90` (`queryAreas` → `canMove`), `:388-393` (Ausführung: `moved=true`); LEGACY `game.js:508` (`movementBudget`), `:532` (`canMoveUnit`: `move>0`).
- **Beleg:** T-CORE `core-game.test.mjs:41-51`, `core-game.test.mjs:20-30` (`ACTION_SPENT`); T-PROBE `core-iron-dust-player-move-probe.test.mjs:16-44` (vier Bewegungsbudgets der Probe).
- **Offen (Soll):** Gelten Ausnahmen für Einheiten ohne Bewegung ausdrücklich im Regelwerk?

### R-MOV-004 · Pfadkosten und Erreichbarkeit
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Ein Ziel ist erreichbar, wenn ein Pfad existiert, dessen Eintrittskosten (Summe der Kosten der **betretenen** Felder, das Startfeld zählt nicht) die Allowance nicht überschreiten. Die Kosten je Feld hängen von Gelände und Bewegungsart ab (`ter.md`). Unpassierbare Felder (Kosten unendlich) sind ausgeschlossen. Maßgeblich ist der kostengünstigste Pfad; mehrere gleich teure Pfade sind möglich.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `hex.mjs:61-79` (`movementPaths`, Dijkstra; Gleichstand nach Kosten, dann `y`, dann `x`); LEGACY `game.js:133` (`findMovementPath`, Priorität nur nach Kosten, Nachbarreihenfolge `:132`).
- **Beleg:** T-CORE `core-game.test.mjs:41-51` (Berg kostet 2, Wasser für Kettenfahrzeug nicht betretbar); `core-phase.test.mjs:70-80` (Terrainkosten in Query und Befehl identisch); T-PROBE `player-move-probe.test.mjs:91-103` (Mehrfelderpfad, Umweg um besetztes Feld).
- **Abweichung:** Welcher von mehreren gleich teuren Pfaden gewählt wird, ist in CORE (Tie-Break `y`,`x`) und LEGACY (Einfügereihenfolge) unterschiedlich geregelt; die **Menge der erreichbaren Felder** ist unabhängig davon. Gleichheit der Pfadauswahl ist **unbelegt**.
- **Offen (Soll):** Soll der Pfad Teil des Befehls oder des Ergebnisses sein, und gibt es eine feste Auswahlregel bei Gleichstand? — MOV-D3.

### R-MOV-005 · Besetzte Felder
- **Profil:** CORE; LEGACY abweichend.
- **Beschreibung:** In CORE blockiert **jede** lebende, nicht eingeschiffte Einheit (eigenes oder gegnerisches Team) das betreffende Feld als Zwischen- und Zielfeld; es gibt kein Durchziehen durch eigene Einheiten. In LEGACY sind besetzte Zwischenfelder ebenfalls gesperrt; das besetzte **Zielfeld** wird vom Pfadfinder zugelassen, die Aufrufer (Rammen/Einschiffen) entscheiden. Die Planungsfunktion lässt nur dem Ogre das Ziel auf einer nichtkernigen Feindeinheit (Rammen).
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `hex.mjs:61-79` (belegte Zellen aller `hp>0` und `!embarkedOn` Einheiten); LEGACY `game.js:133`, `:514-526` (`hasMovementOption`); FULL: Belegung kommt aus `GoblinCatalogFullRuntime.roster(team)` (`game.js:133`).
- **Beleg:** T-CORE `core-game.test.mjs:41-51` (feindlich und eigen besetzt nicht erreichbar); T-PROBE `player-move-probe.test.mjs:104-140` (besetztes Ziel → `UNREACHABLE`). LEGACY-Ziel-Ausnahme und FULL-Belegungsquelle (`roster(team)`, ob verdeckte Einheiten blockieren): **nur Codebeleg bzw. unbelegt**.
- **Abweichung:** CORE sperrt auch das besetzte Ziel; LEGACY lässt es im Pfadfinder zu (Rammen/Einschiffen). Das ist ein belegter Altunterschied, kein Soll.
- **Offen (Soll):** Dürfen eigene Einheiten durchquert werden? Blockiert eine **verdeckte** Einheit (VIS)? Rammen/Einschiffen → Folgeaufträge. — MOV-D2.

### R-MOV-006 · Einmaligkeit, Ablehnung und Prüfreihenfolge
- **Profil:** CORE.
- **Beschreibung:** Vor der Bewegungsprüfung gelten allgemeine Vorbedingungen in dieser Reihenfolge: Befehlsform (`INVALID_COMMAND`), Profil-/Regelschnappschuss, profilbedingt nicht unterstützte Befehle (`UNSUPPORTED_COMMAND`), Spielende (`GAME_ENDED`). Erst danach wird ein `Move`-Befehl in fester Reihenfolge geprüft: aktives Team → Einheit gültig (gehört dem Befehlsgeber, lebt, nicht deaktiviert, nicht eingeschifft) → Phase (`movement` oder `gev`) → in der GEV-Phase nur GEV-Einheiten → Aktion nicht verbraucht → Ziel auf der Karte → Ziel erreichbar. Eine Ablehnung ändert weder Zustand noch RNG. Ein akzeptierter Befehl setzt `moved` (bzw. `secondMoved`), verschiebt die Einheit und erzeugt ein Ereignis mit Pfad.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:113-150` (Vorbedingungen; `GAME_ENDED` `:149` steht **vor** `NOT_ACTIVE_TEAM` `:150`, ein Zug der falschen Seite nach Spielende liefert also `GAME_ENDED`), `:227-235`, `:388-393`; Fehlercodes `NOT_ACTIVE_TEAM`, `UNIT_*`, `WRONG_PHASE`, `GEV_ONLY`, `ACTION_SPENT`, `OUT_OF_BOUNDS`, `UNREACHABLE`.
- **Beleg:** T-CORE `core-game.test.mjs:33-51`, `core-phase.test.mjs:51-69` (`GEV_ONLY`, `UNREACHABLE`), `:146-155`; T-PROBE `player-move-probe.test.mjs:104-140` (Ablehnungen ohne Zustandsänderung; dort zusätzliche Probe-Codes wie `MOVE_UNIT_UNSUPPORTED`, **nicht** CORE).
- **Offen (Soll):** Fehlercodes und Prüfreihenfolge gehören in den Vertrag; ob die Reihenfolge Regel oder Implementierungsdetail ist, ist offen.

### R-MOV-007 · Zweitbewegung der GEV/Skimmer in der GEV-Phase
- **Profil:** CORE; klassisches LEGACY, FULL und Skimmer-Pilot abweichend im Budget (siehe Abweichung).
- **Beschreibung (CORE):** In der GEV-Phase ihres Teams dürfen Einheiten mit Bewegungsart `gev` einmal zusätzlich bewegen; die Allowance beträgt fest **2** Bewegungskosten und ist **unabhängig** davon, ob die Einheit in der Bewegungsphase gezogen ist. Andere Einheiten werden mit `GEV_ONLY` abgelehnt. Die Zweitbewegung zählt eigene Aktion (`secondMoved`).
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:229-233`, `hex.mjs:81-90`; LEGACY `game.js:508-510` (`movementBudget`: Zweitbudget `2` nur für Spielerseite-Skimmer), `skimmer-budget.js` (`sessionBudget`: Spieler-Skimmer-IDs, Gegner `0`); FULL `catalog-base-runtime.js:67` (Budget je Einheit aus der Spezifikation: Zweitbudget `movement[1]` nur wenn `gevPhaseEligible`, sonst 0; `spec(u)` `:6` hängt nicht von der Teamzugehörigkeit ab; Wrapper `catalog-specialists-runtime.js:255`: Zweitbudget 0 **nur** bei aktiver Sitzung und `u.catalogSystems` (Systemeinheiten), sonst Delegation an das vorherige Budget, also gegebenenfalls das Katalogbudget); Skimmer-Pilot `CATALOG_SKIMMER_PILOT_v1`: `skimmer-budget.js:46-52` (Budget aus Profil-Snapshot), Daten `assets/unit-art/rules/skimmer-pilot.v1.js`.
- **Beleg:** T-CORE `core-phase.test.mjs:51-80` (Zweitbewegung mit Budget 2, `GEV_ONLY`, `UNREACHABLE` bei 4,1, Terrainkosten); T-PROBE `player-move-probe.test.mjs:45-74` (GEV allein bekommt Zweitbewegung, Folgerunde setzt zurück); T-MOD `skimmer-budget.test.mjs:9-37` (klassisch 3+2; Entwurfsdaten 4+3 unterscheiden Typen); T-VM `skimmer-pilot.test.mjs:92-93` (nach Wechsel zu Iron Dust: gegnerischer Skimmer erhält Zweitbudget 0), `:158` (im Skimmer-Piloten: nicht registrierter `raider-skimmer` wird abgelehnt), `:165` (Pilot: `move 4`, `secondaryMove 3` für `combat-skimmer`; Iron Dust klassisch `secondaryMove 2`, `:166`). T-FULL `full-shared-phases.test.mjs:59-75` (nativer FULL-Pfad, `combat-skimmer` je Seite: Erstbewegung, Wechsel in die GEV-Phase, Zweitbewegung, Einmaligkeit; belegt die Zweitbewegung **beider** Seiten, nicht jeden numerischen Katalogwert). Die Budgethöhe je Typ in FULL: Codebeleg (`catalog-base-runtime.js:67`).
- **Abweichung (nach Profil getrennt):** (a) CORE: Zweitbewegung für **jedes** Team mit Bewegungsart `gev`, fest 2. (b) Klassisches LEGACY (`FIELD_TEST_LEGACY_v1`): nur Spielerseite-Skimmer, Budget 3+2, Gegenseite 0. (c) FULL: Zweitbudget aus den Katalogdaten der Einheit (`movement[1]` bei `gevPhaseEligible`), ohne Teambeschränkung in `spec(u)` (Codebeleg) und für beide Seiten durch T-FULL belegt; Systemeinheiten (`catalogSystems`) haben im Wrapper Zweitbudget 0, andere Einheiten delegieren. (d) Skimmer-Pilot (`CATALOG_SKIMMER_PILOT_v1`): `combat-skimmer` 4+3; die feste Mission enthält keinen gegnerischen Skimmer, ein nicht registrierter `raider-skimmer` wird mit `INVALID_PILOT_BUDGET` abgelehnt. Die Aussage in `RULE_MATRIX.md` §5, die Katalogangabe `+3` sei „noch nicht umgesetzt“, beschreibt nur das klassische Profil (b), nicht (c) und (d).
- **Offen (Soll):** Wer erhält die Zweitbewegung (beide Teams wie CORE/FULL oder nur der Spieler wie klassisch) und mit welchem Budget (festes 2 oder Katalogdaten wie 4+3)? Heißt die Phase GEV oder Skimmer-Manöver? — MOV-D4.

### R-MOV-008 · Bewegungsarten
- **Profil:** Kostenhelfer in CORE/LEGACY/FULL; GEV-Zulassung je Profil verschieden (siehe Abweichung).
- **Beschreibung:** Der **Kostenhelfer** `TerrainRules.movementCost` leitet die Bewegungsart für die Geländekosten ab (`ter.md`): `fixed` (Bewegungswert 0 ⇒ unpassierbar), sonst `gev`, `infantry` oder `tracked` (Standard); optional ist Infanterie `amphibious`. Ist `movementMode` nicht gesetzt, wird sie dort aus Flags abgeleitet (`gev`-Flag, `infantry`-Flag, Bewegungswert 0, sonst `tracked`). Das ist **keine** einheitliche Typnormalisierung und keine Validierung der vier Werte; die Zulassung zur GEV-Zweitbewegung arbeitet profilabhängig anders.
- **Status:** Ist-Kandidat.
- **Herkunft:** Kostenhelfer `terrain-rules.js:21-26`; GEV-Zulassung CORE `game-core.mjs:229` und `hex.mjs:86-90` (verlangt ausdrücklich `unit.movementMode === 'gev'`); klassisches LEGACY `game.js:509-510` (`isGevUnit`: `movementMode === 'gev'` **oder** `gev === true` **oder** `id === 'gev'`; `movementMode()` leitet daneben `infantry`/`fixed`/`tracked` ab).
- **Beleg:** T-MOD `terrain-rules.test.mjs:18-27` (Kosten je Bewegungsart; reine Funktionsprüfung der Geländeregeln, nicht des Dispatchers). Eigene Quellprobe (nicht Teil der Alttestsuite, einmalig ausgeführt gegen `ce3f599`): Einheit mit `gev:true`, `move:3`, ohne `movementMode` ⇒ Wasserkosten 1 (Kostenhelfer behandelt sie als `gev`), `isGevUnit` in LEGACY wahr, aber `queryAreas` des Kerns liefert in der GEV-Phase **keine** Bewegung (und der Move-Pfad lehnt mit `GEV_ONLY` ab).
- **Abweichung:** Kostenmodus (Flag-Ableitung) und GEV-Zulassung stimmen nicht überein: CORE verlangt explizites `movementMode:'gev'`, LEGACY akzeptiert zusätzlich Flag und ID. Eine Gleichheit der Typableitung zwischen CORE und LEGACY ist **nicht** belegt.
- **Offen (Soll):** Soll die Bewegungsart explizites, validiertes Datenfeld der Einheitendefinition sein (Vertrag UNT)? Gleiche Ableitung für Kosten und Zulassung?

### R-MOV-009 · Veränderliches Bewegungsbudget (nur Probe)
- **Profil:** nur Probe `iron-dust-player-move-probe` (kein CORE, kein LEGACY-Beleg).
- **Beschreibung:** In der Probe hängt das Bewegungsbudget des Ogre vom Zustand der Laufwerke ab (weniger Laufwerkspunkte → kleinere Allowance, bei 0 keine Bewegung).
- **Status:** Ist-Kandidat, nur Hinweis.
- **Herkunft:** `src/core/iron-dust-player-move-probe.mjs` (nicht gelesen), Test `player-move-probe.test.mjs:75-90`.
- **Beleg:** T-PROBE `player-move-probe.test.mjs:75-90`. Gehört fachlich in UNT/DMG; hier nur als Randfall aufgeführt.
- **Offen (Soll):** Folgeauftrag UNT/DMG.

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Bewegung außerhalb der Karte | T-CORE belegt (`OUT_OF_BOUNDS`) |
| Ziel besetzt (eigen/feindlich) | CORE belegt (nicht erreichbar); LEGACY Zielausnahme nur Code |
| Bewegung in GEV-Phase für Nicht-GEV | T-CORE belegt (`GEV_ONLY`) |
| Zweitbewegung ohne Erstbewegung | T-CORE belegt (`core-phase.test.mjs:51-69`) |
| Deaktivierte Einheit | T-CORE belegt (`UNIT_DISABLED`, `core-phase.test.mjs:103-118`) |
| Allowance genau ausgeschöpft | durch Kostengrenze (`cost > allowance`) abgedeckt; als eigener Test nicht ausgewiesen |
| Pfadwahl bei Gleichstand | CORE/LEGACY verschieden, unbelegt |
| Rammen, Ein-/Ausschiffen | ausgelassen (Folgeaufträge) |
| Verdeckte Einheit im Pfad | unbelegt (VIS) |

## 3. Entscheidungen, die Verträge blockieren

1. **MOV-D1:** Koordinatensystem (Ist: odd-row Offset; Vorschlag O-8 axial).
2. **MOV-D2:** Besetzte Felder: Durchziehen eigener Einheiten, Zielfeld-Ausnahmen, verdeckte Einheiten.
3. **MOV-D3:** Pfad im Befehl vs. Ergebnis; deterministische Auswahl bei Gleichstand.
4. **MOV-D4:** GEV-/Skimmer-Zweitbewegung: Team (beide wie CORE/FULL oder nur Spieler wie klassisch), Budget (festes 2 oder Katalogdaten wie 4+3), Phasenname.
5. **MOV-D5:** Bewegungsart als Datenfeld; Ausnahmen für Bewegungswert 0.
