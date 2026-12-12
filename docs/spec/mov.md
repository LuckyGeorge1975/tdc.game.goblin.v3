# SPEC-B · Bewegung — Ist-Kandidaten (MOV)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Die Ist-Beschreibung gibt nur wieder, was der Altbestand an der gepinnten Revision tut. Seit C1-DRAFT-7 tragen die Kandidaten zusätzlich „Soll (gewählt, Auftraggeber, …)“-Zeilen mit Link auf den #17-Einzelbeleg (DP-05, MOV-REST-01/02, DP-12e/f/h/i; Nachführung: Issue #37, SPEC-H3); Ist-Text, Herkunft und Beleg bleiben unverändert; auch diese Soll-Zeilen sind nicht „freigegeben“.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Pfade/Zeilen beziehen sich auf diesen Stand. Auftrag: Issue #9.
- **Profile und Belegarten:** wie `docs/spec/trn.md` §1 (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, nur Codebeleg). Zusätzlich **T-MOD**: Funktionstest eines einzelnen Moduls (z. B. `terrain-rules.js`, `supercover-line.mjs`, `skimmer-budget.js`), nicht des Dispatchers. T-PROBE und T-MOD belegen nur das jeweilige Modul, nicht den allgemeinen CORE.
- Gelände (Kosten, Deckung, Sichtblocker): `docs/spec/ter.md`. Sichtlinie: `docs/spec/los.md`. Zugfolge, Phasen: `docs/spec/trn.md`.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Testdatei und Zeilen gelesen, nicht gelaufen.
- **Nicht erfasst (Folgeaufträge):** Rammen, Einschiffen/Ausschiffen (Transport), Spezialisten-/Engineer-Bewegung, Gegnerbewegung als KI-Verhalten (`findEnemyStep`, `game.js` ≈:165; das ist Entscheidungslogik, keine Regel), Systemzustände (Ogre-Laufwerke) als Regel, Skimmer-Pilotprofile jenseits des Budgets. Die Ausführung eines Spielerzugs im klassischen LEGACY (Eingabepfad der Benutzeroberfläche) wurde nicht im Detail gelesen; gelesen wurden Pfadsuche und Budgets.

## 1. Kandidaten

> **Stand der Offen-Zeilen (DOC-SYNC-2, 12.12.2026):** Zeilen, die als „technisch“, „Vertrag“ oder „C1-OPEN-08“ markiert sind, haben inzwischen einen technischen Kandidaten in [contracts.md](../contracts.md) und [contract-baseline.md](../contract-baseline.md) (main `79eef1d`); die unabhängigen Teilreviews (REV-A/B/C, C1-CODE, G-01/G-02) sind dort im Abschnitt [C1-BASE](../contract-baseline.md#abnahmevorlage-und-verbleibende-gates-c1-base) belegt. Das sind Kandidaten: weder eine Auftraggeber-Wirewahl noch ein Baselinebeschluss (G-04 steht aus) noch ein Implementierungsnachweis. Ältere `Offen (Soll)`-Zeilen können historisch sein; ob eine Frage noch offen ist, ist nach dem verlinkten Beschluss bzw. dem gewählten Profilumfang auszuwerten (Beschlüsse: [decisions.md](../decisions.md); außerhalb des gewählten Umfangs liegende Erweiterungen sind zurückgestellt, nicht Teil der Baseline).

### R-MOV-001 · Hexraster, Nachbarschaft, Kartenrand
- **Profil:** CORE, LEGACY (FULL nutzt die LEGACY-Funktionen).
- **Beschreibung:** Die Karte ist ein Raster aus `width × height` Hexfeldern mit ganzzahligen Koordinaten im „odd-row“-Offset-Schema (ungerade Zeilen nach rechts verschoben). Jedes Feld hat sechs Nachbarn. Felder außerhalb der Karte sind nicht betretbar. CORE rechnet intern in Axialkoordinaten und liefert/akzeptiert nur Offset.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `src/core/hex.mjs:7` (`inside`), `:10-20` (`axial`/`offset`/`neighbors`); LEGACY `game.js:132` (`hexNeighbors`), Kartenprüfung `:133`.
- **Beleg:** T-CORE `tests/core-game.test.mjs:41-51` (`OUT_OF_BOUNDS`, alle erreichbaren Felder innerhalb 12×8). Gleichheit der Nachbarschaft CORE ↔ LEGACY: **nur Codevergleich** (kein Test gelesen).
- **Offen (Soll):** Koordinatensystem im neuen Vertrag (Offset wie im Ist oder axial, Vorschlag O-8 in `docs/decisions.md`) — MOV-D1. **Nachführung 12.12.2026 (DOC-SYNC-2):** Technischer Kandidat: axiale Ganzzahlkoordinaten (C1-GEOM, O-8), integriert und im benannten Umfang unabhängig geprüft ([REV-A #42](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/42#issuecomment-7591648614), [PR #43](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/43#issuecomment-7592150322)). Die persönliche Bestätigung von O-8 steht mit der Baselinefreigabe (G-04) aus.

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
- **Soll (gewählt, Auftraggeber, [MOV-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292)):** **Je Einheit höchstens eine normale Bewegung** in der Hauptbewegungsphase, zusätzlich höchstens eine GEV-Bewegung bei zugelassenem Typ; je Bewegung ein **vollständiger zusammenhängender gewählter Weg** (keine Aufteilung in mehrere kleine Befehle); Haupt- und GEV-Budget getrennt, **kein Übertrag**; **strikte Budgetgrenze** (Budget 1 kann ein Feld mit Kosten 2 nicht betreten, **keine garantierte Mindestbewegung**). Stationäre Einheiten haben keine normale Bewegung; bestätigte Transportmöglichkeiten bleiben.
- **Abweichung Ist ↔ Soll:** Der Ist-CORE kennt eine Bewegung je Einheit und Phase mit der Allowance `move` (entspricht dem Soll); „vollständiger Weg in einem Befehl“ und „keine Mindestbewegung“ sind im Ist nicht ausdrücklich belegt.
- **Offen (Soll):** Ausnahmen für Einheiten ohne Bewegung beschränken sich laut Soll auf die bestätigten Transportmöglichkeiten (`trp.md`).

### R-MOV-004 · Pfadkosten und Erreichbarkeit
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Ein Ziel ist erreichbar, wenn ein Pfad existiert, dessen Eintrittskosten (Summe der Kosten der **betretenen** Felder, das Startfeld zählt nicht) die Allowance nicht überschreiten. Die Kosten je Feld hängen von Gelände und Bewegungsart ab (`ter.md`). Unpassierbare Felder (Kosten unendlich) sind ausgeschlossen. Maßgeblich ist der kostengünstigste Pfad; mehrere gleich teure Pfade sind möglich.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `hex.mjs:61-79` (`movementPaths`, Dijkstra; Gleichstand nach Kosten, dann `y`, dann `x`); LEGACY `game.js:133` (`findMovementPath`, Priorität nur nach Kosten, Nachbarreihenfolge `:132`).
- **Beleg:** T-CORE `core-game.test.mjs:41-51` (Berg kostet 2, Wasser für Kettenfahrzeug nicht betretbar); `core-phase.test.mjs:70-80` (Terrainkosten in Query und Befehl identisch); T-PROBE `player-move-probe.test.mjs:91-103` (Mehrfelderpfad, Umweg um besetztes Feld).
- **Abweichung:** Welcher von mehreren gleich teuren Pfaden gewählt wird, ist in CORE (Tie-Break `y`,`x`) und LEGACY (Einfügereihenfolge) unterschiedlich geregelt; die **Menge der erreichbaren Felder** ist unabhängig davon. Gleichheit der Pfadauswahl ist **unbelegt**.
- **Soll (gewählt, Auftraggeber, [DP-05b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555891775)):** Das Spiel **schlägt** einen Weg mit möglichst geringen Bewegungskosten vor und zeigt ihn vor der Bestätigung; der **Spieler darf einen anderen legalen Weg wählen** (zusammenhängend, passierbar, innerhalb der Karte und des Budgets); **Kosten sind Eintrittskosten, das Startfeld kostet nichts**; der bestätigte Weg wird **verbindlich ausgeführt** und für Replay erhalten; gleichwertige automatische Vorschläge werden nach einer festen, rechnerunabhängigen Regel gewählt. Ein reiner Zielbefehl reicht daher nicht: der gewählte Pfad ist Teil des Befehls.
- **Soll (gewählt, Auftraggeber, [MOV-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292)):** **Eintrittskosten** (Ketten/Goblins · Infanterie · Amphibische Infanterie · Skimmer): Offen/Brücke/Feldstellung 1·1·1·1; Wald/Trümmer/Berg/Höhenrücken/Stadt 2·2·2·2; Sumpf/Krater 2·2·2·1; Wasser/Fluss gesperrt·gesperrt·1·1. **Straße:** Eintrittskosten 1 auf grundsätzlich passierbarem Untergrund; Untergrunddeckung/-sicht bleibt (`ter.md`); keine Ersatzbrücke.
- **Abweichung Ist ↔ Soll:** Der Ist-CORE wählt den Pfad selbst (Tie-Break `y`, dann `x`), nicht der Spieler; das Soll verlangt einen gewählten Pfad im Befehl. Die Kostenwerte stehen in `ter.md` R-TER-002; hier nur der Soll-Stand.
- **Offen (Soll):** Gleichstandsform und technische Pfadform im Befehl (technisch, MOV-D3). **Nachführung 12.12.2026 (DOC-SYNC-2):** Kandidat C1-PATH (eindeutiger automatischer Wegvorschlag, [`contract-baseline.md`](../contract-baseline.md#eindeutiger-automatischer-wegvorschlag-c1-path)), geprüft in REV-A/PR #43; freier gewählter Weg mit automatischem Vorschlag: B-31.

### R-MOV-005 · Besetzte Felder
- **Profil:** CORE; LEGACY abweichend.
- **Beschreibung:** In CORE blockiert **jede** lebende, nicht eingeschiffte Einheit (eigenes oder gegnerisches Team) das betreffende Feld als Zwischen- und Zielfeld; es gibt kein Durchziehen durch eigene Einheiten. In LEGACY sind besetzte Zwischenfelder ebenfalls gesperrt; das besetzte **Zielfeld** wird vom Pfadfinder zugelassen, die Aufrufer (Rammen/Einschiffen) entscheiden. Die Planungsfunktion lässt nur dem Ogre das Ziel auf einer nichtkernigen Feindeinheit (Rammen).
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `hex.mjs:61-79` (belegte Zellen aller `hp>0` und `!embarkedOn` Einheiten); LEGACY `game.js:133`, `:514-526` (`hasMovementOption`); FULL: Belegung kommt aus `GoblinCatalogFullRuntime.roster(team)` (`game.js:133`).
- **Beleg:** T-CORE `core-game.test.mjs:41-51` (feindlich und eigen besetzt nicht erreichbar); T-PROBE `player-move-probe.test.mjs:104-140` (besetztes Ziel → `UNREACHABLE`). LEGACY-Ziel-Ausnahme und FULL-Belegungsquelle (`roster(team)`, ob verdeckte Einheiten blockieren): **nur Codebeleg bzw. unbelegt**.
- **Abweichung:** CORE sperrt auch das besetzte Ziel; LEGACY lässt es im Pfadfinder zu (Rammen/Einschiffen). Das ist ein belegter Altunterschied, kein Soll.
- **Soll (gewählt, Auftraggeber, [DP-05b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555891775)):** **Normalerweise höchstens eine nicht eingeschiffte Einheit je Feld.** Eine **eigene lebende** Einheit sperrt Zwischen- und Zielfeld (**kein Durchziehen**), ebenso eine gegnerische und eine **deaktivierte, aber lebende** Einheit; eine eingeschiffte Einheit belegt keinen Kartenplatz; ein Infanterie-Zähler mit mehreren Trupps ist eine Einheit; die ziehende Einheit sperrt nicht ihr Startfeld. Transport, Notausstieg und Rammen haben eigene Sonderregeln; ein normaler Move löst sie nicht aus.
- **Soll (gewählt, Auftraggeber, [DP-12e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581985567)):** **Rammen** (nur U01/U20) ist die Ausnahme: das ausdrücklich angesagte Zielfeld darf vom Rammziel besetzt sein; siehe R-MOV-012.
- **Abweichung Ist ↔ Soll:** Der Ist-CORE entspricht dem Soll (kein Durchziehen, besetztes Ziel gesperrt); das **LEGACY**-Zugeständnis für besetzte Zielfelder (Rammen/Einschiffen) ist im Soll nur für das angesagte Rammen übernommen.
- **Offen (Soll):** Ob eine verdeckte Einheit blockiert (Informationsprofil/VIS, nicht hier entschieden).

### R-MOV-006 · Einmaligkeit, Ablehnung und Prüfreihenfolge
- **Profil:** CORE.
- **Beschreibung:** Vor der Bewegungsprüfung gelten allgemeine Vorbedingungen in dieser Reihenfolge: Befehlsform (`INVALID_COMMAND`), Profil-/Regelschnappschuss, profilbedingt nicht unterstützte Befehle (`UNSUPPORTED_COMMAND`), Spielende (`GAME_ENDED`). Erst danach wird ein `Move`-Befehl in fester Reihenfolge geprüft: aktives Team → Einheit gültig (gehört dem Befehlsgeber, lebt, nicht deaktiviert, nicht eingeschifft) → Phase (`movement` oder `gev`) → in der GEV-Phase nur GEV-Einheiten → Aktion nicht verbraucht → Ziel auf der Karte → Ziel erreichbar. Eine Ablehnung ändert weder Zustand noch RNG. Ein akzeptierter Befehl setzt `moved` (bzw. `secondMoved`), verschiebt die Einheit und erzeugt ein Ereignis mit Pfad.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:113-150` (Vorbedingungen; `GAME_ENDED` `:149` steht **vor** `NOT_ACTIVE_TEAM` `:150`, ein Zug der falschen Seite nach Spielende liefert also `GAME_ENDED`), `:227-235`, `:388-393`; Fehlercodes `NOT_ACTIVE_TEAM`, `UNIT_*`, `WRONG_PHASE`, `GEV_ONLY`, `ACTION_SPENT`, `OUT_OF_BOUNDS`, `UNREACHABLE`.
- **Beleg:** T-CORE `core-game.test.mjs:33-51`, `core-phase.test.mjs:51-69` (`GEV_ONLY`, `UNREACHABLE`), `:146-155`; T-PROBE `player-move-probe.test.mjs:104-140` (Ablehnungen ohne Zustandsänderung; dort zusätzliche Probe-Codes wie `MOVE_UNIT_UNSUPPORTED`, **nicht** CORE).
- **Offen (Soll):** Fehlercodes und Prüfreihenfolge gehören in den Vertrag; ob die Reihenfolge Regel oder Implementierungsdetail ist, ist offen. **Nachführung 12.12.2026 (DOC-SYNC-2):** Die öffentliche Auswahl bei mehreren Gründen ist als Kandidat C1-CODE ausgearbeitet und unabhängig geprüft; die interne Implementierungsreihenfolge bleibt kein Vertrag (FIR-D1).

### R-MOV-007 · Zweitbewegung der GEV/Skimmer in der GEV-Phase
- **Profil:** CORE; klassisches LEGACY, FULL und Skimmer-Pilot abweichend im Budget (siehe Abweichung).
- **Beschreibung (CORE):** In der GEV-Phase ihres Teams dürfen Einheiten mit Bewegungsart `gev` einmal zusätzlich bewegen; die Allowance beträgt fest **2** Bewegungskosten und ist **unabhängig** davon, ob die Einheit in der Bewegungsphase gezogen ist. Andere Einheiten werden mit `GEV_ONLY` abgelehnt. Die Zweitbewegung zählt eigene Aktion (`secondMoved`).
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:229-233`, `hex.mjs:81-90`; LEGACY `game.js:508-510` (`movementBudget`: Zweitbudget `2` nur für Spielerseite-Skimmer), `skimmer-budget.js` (`sessionBudget`: Spieler-Skimmer-IDs, Gegner `0`); FULL `catalog-base-runtime.js:67` (Budget je Einheit aus der Spezifikation: Zweitbudget `movement[1]` nur wenn `gevPhaseEligible`, sonst 0; `spec(u)` `:6` hängt nicht von der Teamzugehörigkeit ab; Wrapper `catalog-specialists-runtime.js:255`: Zweitbudget 0 **nur** bei aktiver Sitzung und `u.catalogSystems` (Systemeinheiten), sonst Delegation an das vorherige Budget, also gegebenenfalls das Katalogbudget); Skimmer-Pilot `CATALOG_SKIMMER_PILOT_v1`: `skimmer-budget.js:46-52` (Budget aus Profil-Snapshot), Daten `assets/unit-art/rules/skimmer-pilot.v1.js`.
- **Beleg:** T-CORE `core-phase.test.mjs:51-80` (Zweitbewegung mit Budget 2, `GEV_ONLY`, `UNREACHABLE` bei 4,1, Terrainkosten); T-PROBE `player-move-probe.test.mjs:45-74` (GEV allein bekommt Zweitbewegung, Folgerunde setzt zurück); T-MOD `skimmer-budget.test.mjs:9-37` (klassisch 3+2; Entwurfsdaten 4+3 unterscheiden Typen); T-VM `skimmer-pilot.test.mjs:92-93` (nach Wechsel zu Iron Dust: gegnerischer Skimmer erhält Zweitbudget 0), `:158` (im Skimmer-Piloten: nicht registrierter `raider-skimmer` wird abgelehnt), `:165` (Pilot: `move 4`, `secondaryMove 3` für `combat-skimmer`; Iron Dust klassisch `secondaryMove 2`, `:166`). T-FULL `full-shared-phases.test.mjs:59-75` (nativer FULL-Pfad, `combat-skimmer` je Seite: Erstbewegung, Wechsel in die GEV-Phase, Zweitbewegung, Einmaligkeit; belegt die Zweitbewegung **beider** Seiten, nicht jeden numerischen Katalogwert). Die Budgethöhe je Typ in FULL: Codebeleg (`catalog-base-runtime.js:67`).
- **Abweichung (nach Profil getrennt):** (a) CORE: Zweitbewegung für **jedes** Team mit Bewegungsart `gev`, fest 2. (b) Klassisches LEGACY (`FIELD_TEST_LEGACY_v1`): nur Spielerseite-Skimmer, Budget 3+2, Gegenseite 0. (c) FULL: Zweitbudget aus den Katalogdaten der Einheit (`movement[1]` bei `gevPhaseEligible`), ohne Teambeschränkung in `spec(u)` (Codebeleg) und für beide Seiten durch T-FULL belegt; Systemeinheiten (`catalogSystems`) haben im Wrapper Zweitbudget 0, andere Einheiten delegieren. (d) Skimmer-Pilot (`CATALOG_SKIMMER_PILOT_v1`): `combat-skimmer` 4+3; die feste Mission enthält keinen gegnerischen Skimmer, ein nicht registrierter `raider-skimmer` wird mit `INVALID_PILOT_BUDGET` abgelehnt. Die Aussage in `RULE_MATRIX.md` §5, die Katalogangabe `+3` sei „noch nicht umgesetzt“, beschreibt nur das klassische Profil (b), nicht (c) und (d).
- **Soll (gewählt, Auftraggeber, [MOV-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292)):** Zusätzlich zur normalen Bewegung höchstens **eine GEV-Bewegung** bei zugelassenem Typ; Haupt-/GEV-Budget getrennt; die GEV-Bewegung ist **auch bei ausgelassener Hauptbewegung** möglich (sonstige Zustandssperren gelten). **U02/U12: 3+2; U10/U11: 4+3; U26: nur Hauptbudget 2, keine GEV-Zulassung** (Skimmer-Kosten wie Skimmer). Gleiche Kosten und Rechte für **beide Seiten** und Mensch/KI.
- **Abweichung Ist ↔ Soll:** Das Soll folgt der FULL-/Katalogform (Budget je Typ, beide Seiten); die klassische Beschränkung auf Spielerseite-Skimmer (3+2) und das feste CORE-Budget 2 sind **nicht** das Soll. Das Ist-FULL gibt U26 (`raider-skimmer`) im Katalog bewegungsart-bezogene Daten: die Zulassung ist im Soll ausdrücklich verneint.
- **Offen (Soll):** Phasenname (GEV oder Skimmer-Manöver) bleibt eine Vertrags-/Darstellungsfrage (MOV-D4, technisch).

### R-MOV-008 · Bewegungsarten
- **Profil:** Kostenhelfer in CORE/LEGACY/FULL; GEV-Zulassung je Profil verschieden (siehe Abweichung).
- **Beschreibung:** Der **Kostenhelfer** `TerrainRules.movementCost` leitet die Bewegungsart für die Geländekosten ab (`ter.md`): `fixed` (Bewegungswert 0 ⇒ unpassierbar), sonst `gev`, `infantry` oder `tracked` (Standard); optional ist Infanterie `amphibious`. Ist `movementMode` nicht gesetzt, wird sie dort aus Flags abgeleitet (`gev`-Flag, `infantry`-Flag, Bewegungswert 0, sonst `tracked`). Das ist **keine** einheitliche Typnormalisierung und keine Validierung der vier Werte; die Zulassung zur GEV-Zweitbewegung arbeitet profilabhängig anders.
- **Status:** Ist-Kandidat.
- **Herkunft:** Kostenhelfer `terrain-rules.js:21-26`; GEV-Zulassung CORE `game-core.mjs:229` und `hex.mjs:86-90` (verlangt ausdrücklich `unit.movementMode === 'gev'`); klassisches LEGACY `game.js:509-510` (`isGevUnit`: `movementMode === 'gev'` **oder** `gev === true` **oder** `id === 'gev'`; `movementMode()` leitet daneben `infantry`/`fixed`/`tracked` ab).
- **Beleg:** T-MOD `terrain-rules.test.mjs:18-27` (Kosten je Bewegungsart; reine Funktionsprüfung der Geländeregeln, nicht des Dispatchers). Eigene Quellprobe (nicht Teil der Alttestsuite, einmalig ausgeführt gegen `ce3f599`): Einheit mit `gev:true`, `move:3`, ohne `movementMode` ⇒ Wasserkosten 1 (Kostenhelfer behandelt sie als `gev`), `isGevUnit` in LEGACY wahr, aber `queryAreas` des Kerns liefert in der GEV-Phase **keine** Bewegung (und der Move-Pfad lehnt mit `GEV_ONLY` ab).
- **Abweichung:** Kostenmodus (Flag-Ableitung) und GEV-Zulassung stimmen nicht überein: CORE verlangt explizites `movementMode:'gev'`, LEGACY akzeptiert zusätzlich Flag und ID. Eine Gleichheit der Typableitung zwischen CORE und LEGACY ist **nicht** belegt.
- **Soll (gewählt, Auftraggeber, [MOV-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292)):** **Bewegungsart und GEV-Zulassung sind getrennt:** U26 hat Skimmer-Kosten, aber keine zweite Bewegung. Die Kosten gelten je Gruppe (Ketten/Goblins, Infanterie, Amphibische Infanterie, Skimmer).
- **Offen (Soll):** Bewegungsart als validiertes Datenfeld der Einheitendefinition (Vertrag UNT, technisch/Codex); gleiche Ableitung für Kosten und Zulassung ist damit fachlich bestimmt.

### R-MOV-009 · Veränderliches Bewegungsbudget (nur Probe)
- **Profil:** nur Probe `iron-dust-player-move-probe` (kein CORE, kein LEGACY-Beleg).
- **Beschreibung:** In der Probe hängt das Bewegungsbudget des Ogre vom Zustand der Laufwerke ab (weniger Laufwerkspunkte → kleinere Allowance, bei 0 keine Bewegung).
- **Status:** Ist-Kandidat, nur Hinweis.
- **Herkunft:** `src/core/iron-dust-player-move-probe.mjs` (nicht gelesen), Test `player-move-probe.test.mjs:75-90`.
- **Beleg:** T-PROBE `player-move-probe.test.mjs:75-90`. Gehört fachlich in UNT/DMG; hier nur als Randfall aufgeführt.
- **Offen (Soll):** Folgeauftrag UNT/DMG.

### R-MOV-010 · Geländegefahren beim Hineinfahren (nur Soll)
- **Profil:** kein Ist-Kandidat (der Altcode kennt diese Prüfungen nicht, siehe `ter.md` R-TER-007); Soll-Eintrag.
- **Beschreibung:** Im gelesenen Altbestand gibt es keine Gefahrenwürfe beim Betreten von Gelände.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [MOV-REST-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585531656)):** Bei jedem **tatsächlichen Hineinfahren** (auch GEV): **gewöhnliche Kettenfahrzeuge einschließlich U07** in Sumpf/Trümmer und **Skimmer einschließlich U26** in Wald/Sumpf/Trümmer: Bewegung endet, **ein Gefahrenwurf (W6: 1–2 deaktiviert, 3–6 aktiv)**; **Skimmer in Stadt:** Bewegung endet ohne Wurf; **Infanterie und Goblin-Plattformen:** keine zusätzlichen Gefahren (Kosten und Wrack-/Ruinenstopps bleiben). Bloßes Stehenbleiben oder Herausfahren löst keinen weiteren Wurf aus; der gewählte Weg endet am ersten erzwungenen Stopp; **Straßen** heben zusätzliche Untergrundgefahren und -stopps auf (Wrack-/Ruinenstopps bleiben); Aufstellung, Verstärkungseintritt und Absetzen transportierter Einheiten lösen keinen Fahr-Gefahrenwurf aus; Gelände-D am Träger betrifft nur den Träger (kein Kampfwurf gegen Mitfahrer, kein automatischer Notausstieg). Die Vorschau zeigt Stopp und Risiko, die Würfelziehung erfolgt erst bei Ausführung; eine abgelehnte Vorschau/Validierung verbraucht keinen Zufall. Erholung: `dmg.md` R-DMG-006.
- **Abweichung Ist ↔ Soll:** Neu gegenüber dem Ist.
- **Offen (Soll):** Beabsichtigter und tatsächlich ausgeführter Weg sind zu unterscheiden (Stopp, Receipts, Erholungsreihenfolge): technisch, unabhängig zu reviewen; keine eigene dauerhafte Festfahrregel.

### R-MOV-011 · Wracks und Ruinen: Bewegungsende für Fahrzeuge (nur Soll)
- **Profil:** kein Ist-Kandidat; Soll-Eintrag.
- **Beschreibung:** Wracks/Ruinen sind im Ist keine regelwirksamen Felder (SPEC-G R-ENG-008 verweist nur auf ein logisches Wrack für Bergen).
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [DP-12h1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584622358) / [DP-12h3](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584702318)):** Für **Kettenfahrzeuge, Skimmer und Goblins** endet beim **Betreten** eines Wrack- oder Ruinenfelds die Bewegung dieser Einheit in der aktuellen Phase; es gelten die normalen Untergrundkosten (**kein zusätzlicher Aufschlag**); Feuer und eine zulässige spätere GEV-Phase bleiben möglich; wer die Bewegung bereits im Feld beginnt, darf normal herausfahren; **Infanterie** ist von der Bewegungswirkung ausgenommen (normale Kosten, darf weiterziehen); die Sperre betrifft nur die Bewegung der betroffenen Einheit in der aktuellen Phase (kein globales Phasenende); auf Straßen bleibt der Fahrzeugstopp bestehen.
- **Abweichung Ist ↔ Soll:** Neu gegenüber dem Ist.
- **Offen (Soll):** Wrack-Feldpräsenz und Endposition technisch ableiten (kein beliebiger Restweg durch mehrere Move-Befehle nach dem Bewegungsende).

### R-MOV-012 · Rammbewegung (nur Soll)
- **Profil:** kein Ist-Kandidat in diesem Dokument (Rammen ist als Folgeauftrag ausgewiesen; der FULL-Altpfad steht in `catalog-specialists-runtime.js:257-267`, hier nicht erfasst); Soll-Eintrag.
- **Beschreibung:** Siehe oben „Nicht erfasst“.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [DP-12e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581985567) / [DP-12f](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584213694) / [DP-12i](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584904596)):** Nur **U01 Siegebreaker und U20 Dreadnaught** dürfen rammen (lebend, aktiv, bewegungsfähig, **noch nicht bewegt**), in der Hauptbewegungsphase, **höchstens einmal je eigener Aktivierung**; der Rammversuch **verbraucht die restliche Hauptbewegung**, Feuerrechte bleiben. Ziele: gegnerische lebende, nicht eingeschiffte **gewöhnliche Fahrzeuge** (auch deaktivierte, Skimmer, U07, stationäre Artillerie, aufgestellte Drohnen); nicht Infanterie, Gebäude/Kerne oder andere Goblin-Systemeinheiten. Rammen wird **ausdrücklich gewählt** (normales Bewegen löst es nicht aus); der Spieler wählt einen legalen Weg innerhalb des Budgets; Zwischenfelder nach normalen Regeln frei, nur das angesagte Zielfeld darf vom Rammziel besetzt sein; keine Geländesperre wird überwunden. **Wirkung:** Rammziel automatisch zerstört (ohne Wurf, unabhängig von D und Deckung); keine eigenen Verluste, keine Selbstdeaktivierung. **Endposition (bewusste v3-Abweichung):** der Rammer endet immer auf dem **letzten Wegfeld unmittelbar vor dem Rammziel** (bei bereits benachbartem Ziel bleibt er auf dem Ausgangsfeld); der Anprallschritt zum Zielfeld zählt trotzdem zum benötigten Budget. **Wrack/Ruine:** Ein Rammpfad darf vor dem Zielfeld kein neu zu betretendes Wrack-/Ruinenfeld enthalten (der Rammer müsste dort anhalten, der Stoß wäre nicht abschließbar → Ablehnung, keine stille Teilbewegung); das Rammziel selbst darf auf einem Wrack-/Ruinenfeld stehen (der Rammer endet davor); bestehende Wracks/Ruinen bleiben. Mitfahrer eines gerammten U12: `trp.md`.
- **Abweichung Ist ↔ Soll:** Der Altpfad setzt `actor.x/y = target.x/y` (Endposition im Zielfeld); das Soll ersetzt das ausdrücklich durch die Endposition vor dem Ziel. Der klassische `game.js`-Sonderpfad ist breiter und kein Soll.
- **Offen (Soll):** Pfad-/Anprallkostenableitung technisch und unabhängig zu reviewen; Ramm-Interaktion mit Geländegefahren.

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
| Rammen, Ein-/Ausschiffen | Ist ausgelassen (Folgeaufträge); Soll: R-MOV-012, `trp.md` |
| Verdeckte Einheit im Pfad | unbelegt (VIS) |

## 3. Entscheidungen, die Verträge blockieren

Stand der Soll-Nachführung (10.12.2026): fachlich entschieden MOV-D2, MOV-D3 (Pfad im Befehl), MOV-D4 (Budgets/Teams), MOV-D5 (Datenfeld offen); technisch offen: Koordinatensystem, Gleichstandsform.

1. **MOV-D1:** Koordinatensystem (Ist: odd-row Offset; Vorschlag O-8 axial). **Offen** (technisch, Codex).
2. **MOV-D2:** Besetzte Felder. **Entschieden durch** [DP-05b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555891775) (kein Durchziehen eigener Einheiten, deaktivierte lebende Einheiten sperren; Rammen als angesagte Ausnahme: [DP-12e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581985567)); verdeckte Einheiten: nicht hier entschieden.
3. **MOV-D3:** Pfad im Befehl vs. Ergebnis. **Entschieden durch** [DP-05b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555891775) (Pfad ist Teil des Befehls, Spieler darf abweichen); Gleichstandsform technisch offen.
4. **MOV-D4:** GEV-/Skimmer-Zweitbewegung. **Entschieden durch** [MOV-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292) (beide Seiten, U02/U12 3+2, U10/U11 4+3, U26 ohne GEV); Phasenname offen.
5. **MOV-D5:** Bewegungsart als Datenfeld; Ausnahmen für Bewegungswert 0. **Fachlich entschieden** ([MOV-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292)); Datenfeld im Vertrag offen.
