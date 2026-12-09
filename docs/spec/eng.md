# SPEC-G · Engineering und Reparatur — Ist-Kandidaten (ENG)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Soll-Zeilen kennzeichnen Aussagen des Auftraggebers aus #20/#17; es gibt dazu **kein** bestätigtes Soll. O.G.R.E.-Vorbild wurde **nicht** geprüft (Engineering/Reparatur ist im Altbestand eine G.O.B.L.I.N.-Erweiterung).

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #33 (SPEC-G), Parent #17. Pfade und Zeilen beziehen sich auf diesen Stand.
- **Profile und Belegarten:** wie `trn.md` §1, `wpn.md`, `trp.md`. Die Aktion `Engineer` existiert nur im Wrapper `catalog-specialists-runtime.js`, aktiv bei `!IronDustBrowserV2.active` und (Profil `CATALOG_SPECIALISTS_v1` mit `GoblinCatalogSpecialistsModel.has(scenarioId)` **oder** `GoblinCatalogFullRuntime.active()`; `:3`): im eigenständigen **Profil `CATALOG_SPECIALISTS_v1`** (Spieler-/Phasenpfad über `worldPhase`/`actingTeam`, `:17-18`) und im beidseitigen **FULL-Pfad**; die Tests laden `specialistsScene('catalog-specialists')` und sind kein allgemeiner FULL-Test; im klassischen Spiel (`game.js`) und im CORE gibt es keine Engineering-Aktion (die dortigen Treffer auf `engineering` betreffen nur Passagier-/Schadensprüfungen: `game.js:275`, `:536`; `src/core/iron-dust-*-probe.mjs`). Der KI-Adapter bildet `Engineer` auf `engineering` ab (`src/core/full-catalog-ai-adapter.mjs:18`).
- **Datensatz:** `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json` (`dataVersion catalog-approved-data-v1`), `definitions.engineering["engineering-actions-v1"]`; Einheiten **U16** `field-engineers` (Infanterie, Material 3/3) und **U18** `forge-engineer` (System `vulcan`, Material 6/6, mindestens ein intaktes Werkzeug). Asset-Slug und Katalog-ID sind getrennt geführt.
- Es wurden **keine Tests ausgeführt**. „Beleg“ nennt gelesene Dateien/Zeilen. `tests/catalog-engineering.test.mjs` (24 Zeilen, fünf Tests) wurde **vollständig gelesen, nicht ausgeführt**. Die Datensatzabsicht wird nicht als aktiv verdrahtetes Verhalten ausgegeben: wo Datensatz und Code abweichen, steht es bei der Regel.
- **Nicht erfasst:** Transport (`trp.md`, nur Abhängigkeit über Werkzeug-/Buchtbereitschaft), vollständige Wracks-/Sichtbarkeitsregeln (nur soweit Bergen sie braucht), Artillerie/Spotter, Darstellung/Texte.

## 1. Kandidaten

### R-ENG-001 · Aktionsrahmen und Akteure
- **Profil:** `CATALOG_SPECIALISTS_v1` (Spieler-/Phasenpfad) und FULL (beidseitig); Gate siehe Einleitung. Klassisches Spiel (LEGACY) und CORE: keine Engineering-Aktion.
- **Beschreibung:** Eine `Engineer`-Aktion je Einheit und Zug, nur in der **Bewegungsphase**, mit Reichweite 1. Akteur: lebend, aktiv (nicht deaktiviert), nicht eingeschifft, **keine Bewegung verbraucht**, nicht in diesem Zug ausgestiegen, noch keine Aktion in diesem Zug (`jobTurn !== turn`). Die Aktion **verbraucht Bewegung und alles Feuer** des Akteurs (`moved`, `fired`, `acted`); bei Systemeinheiten werden alle nicht verbrauchbaren Waffen als abgefeuert markiert. Eine Systemeinheit (Forge) braucht mindestens **ein intaktes, bereites Werkzeug** (`kind tool`, nicht zerstört, `readyFromTurn <= turn`). Selbstreparatur ist ausgeschlossen. **Keine Zufallsziehung** (`rngRolls 0`; die Tests prüfen unveränderten RNG-Stand). Die Aktion wird journalisiert und lässt sich über das Phasen-Undo zurücknehmen.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:96-101` (`engineeringQuery`, Voraussetzungen), `:149-158` (`executeEngineering`), `:237-247` (Bereitschaftsabfrage), `:274` (Dispatch); Datensatz `engineering-actions-v1` (`phase`, `actionsPerTurn 1`, `range 1`, `consumes`, `actorRequirements`, `selfRepair false`, `rngRolls 0`), `units.forge-engineer.target.requiredIntactToolsForEngineering 1`.
- **Beleg:** Code und Datensatz gelesen; `catalog-engineering.test.mjs` vollständig gelesen, nicht ausgeführt (Tests „actual clear action consumes material, move and fire…“, „system repair … spends all Forge fire budgets“).
- **Soll (bestätigt):** keines.
- **Abweichung Ist ↔ Datensatz:** `jobTurn` vergleicht mit dem **Rundenzähler** `turn`, der im Altbestand beim Beginn des Spielerzugs steigt (`game.js:375`, FULL `catalog-full-runtime.js:345`), nicht mit einer eigenen Aktivierungszahl. Das ist zunächst ein **Zähl-/Darstellungsunterschied**: bei genau einer eigenen Aktivierung je Runde kann beides denselben Zeitpunkt bezeichnen; eine andere Wartewirkung ist durch den Codevergleich nicht belegt (Grenzbeispiele: ENG-D6).
- **Offen (Soll):** Aufnahme in ein Profil (ENG-D1); Zugbezug „Zug“ gegen `ActivationRef` (ENG-D6); Werkzeugvoraussetzung je Systemeinheit.

### R-ENG-002 · Material
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Jede Engineering-Einheit trägt ganzzahliges **Material** `material`/`materialMax` (U16: 3/3, U18: 6/6). Jede Aktion kostet Material (siehe R-ENG-003…008); zu wenig Material lehnt vor jeder Zustandsänderung ab (`INSUFFICIENT_MATERIAL`). Bergen gewinnt Material bis zur Obergrenze (`min(materialMax, material − Kosten + Gewinn)`). Keine passive Regeneration (`passiveMaterialRegeneration 0`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:128`, `:155`; Datensatz `units.field-engineers.target.material`, `units.forge-engineer.target.material`, `passiveMaterialRegeneration`.
- **Beleg:** Code und Datensatz gelesen; Tests („forest costs two, … insufficient material reject before mutation“, Material 3 → 1 nach Räumen von Wald) nur gelesen.
- **Soll (bestätigt):** keines.
- **Offen (Soll):** Anfangs-/Höchstwerte je Einheit, Kosten- und Gewinnwerte, Material als Teil von Startsnapshot/Savegame/Editor (ENG-D3).

### R-ENG-003 · Räumen von Gelände
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Ein unbesetztes Zielfeld in Reichweite wird zu `open-ground`: Trümmerfeld (`rubble-field`) und Krater (`crater`) kosten 1 Material, Wald (`forest`) kostet 2. Die Geländeänderung wirkt sofort auf die Regelgelände-Daten (Bewegungskosten, Deckung, Sichtblockade).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:102-108`, `:150`; Datensatz `clear[]`.
- **Beleg:** Code und Datensatz gelesen; Test „actual clear action …“ nur gelesen (Zielfeld wird `open-ground`, Undo stellt `rubble-field` wieder her).
- **Soll (bestätigt):** keines (dynamisches Gelände: TER-D5 offen, `ter.md`).
- **Abweichung Ist ↔ Datensatz:** Der Datensatz nennt als Ziel „unoccupied-own-or-adjacent-cell“ (`terrainTarget`); der Code verlangt Entfernung `<= 1` **und** ein **unbesetztes** Feld (`units.some(… x,y)` schließt auch den Akteur selbst ein). Das **eigene Feld** wird daher nach dem gelesenen Code abgelehnt (aus Code gelesen, nicht ausgeführt).
- **Offen (Soll):** Welche Übergänge das Soll enthält (ENG-D2); eigenes Feld ja/nein (ENG-D10).

### R-ENG-004 · Feldstellung bauen
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Offenes Gelände (`open-ground`) oder Straße (`road`) wird zu `field-position` (1 Material). Die Feldstellung gibt Deckungsbonus 1, blockiert keine Sicht und erlaubt kein Stapeln (`coverBonus 1`, `blocksLos false`, `stacking false`, Bewegungskosten 1).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:102-108`; Datensatz `buildPosition`.
- **Beleg:** Code und Datensatz gelesen; Test „field-position shares canonical terrain cover/LOS/cost“ nur gelesen.
- **Soll (bestätigt):** keines. Der **typunabhängige** Bonus 1 ist ein Ist-Wert und kein Typ×Feld-Modell (TER-D3).
- **Offen (Soll):** Aufnahme und Deckungsmodell (ENG-D2, TER-D3).

### R-ENG-005 · Brücke bauen
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Ein Flussfeld (`river`) wird zu `bridge` (2 Material, Spannweite 1 Feld). Voraussetzung: Auf einer der drei Achsen liegen **beide gegenüberliegenden Nachbarfelder** innerhalb des Spielfelds, sind kein Wasser/Fluss/Brücke und für Kettenfahrzeuge passierbar (`bridgeLand`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:91-95` (`bridgeLand`, Offset-Koordinaten), `:107`; Datensatz `buildBridge`.
- **Beleg:** Code und Datensatz gelesen; Test „bridge requires opposite passable land“ nur gelesen.
- **Soll (bestätigt):** keines.
- **Offen (Soll):** Aufnahme (ENG-D2); Koordinatenmodell der Nachbarschaft (`mov.md` MOV-D1, der Altcode rechnet im Offset-System).

### R-ENG-006 · Fahrzeugreparatur
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Reparatur eines **lebenden, benachbarten (Entfernung genau 1), eigenen Fahrzeugs oder einer Drohne** für 1 Material mit **einer** Wirkung nach Wahl (`option`): `disabled` löst die Deaktivierung (`disabled = false`, `disabledUntil = 0`) oder `hp` stellt **einen** Lebenspunkt bis `maxHp` wieder her. Ausgeschlossen sind Infanterie, Strukturen und Kerne (`repairClass`-Prüfung, `core`), eingeschiffte Ziele und der Akteur selbst; keine Wiederbelebung, keine Munition.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:109-118`, `:151-152`; Datensatz `repairVehicle` (`effects clear-disabled, restore-one-hp`, `effectChoice one`, `cap initial-max-hp`, `revive false`, `refillAmmo false`), `units.*.target.repairClass`.
- **Beleg:** Code und Datensatz gelesen; Test „system repair …“ prüft die Wirkung `disabled` nur gelesen.
- **Soll (bestätigt, #20):** DMG-D4 bestätigt die Wirkungen D (deaktiviert, weiteres D zerstört) und X (zerstört). Eine Reparaturwirkung ist nicht bestätigt; ein Ausschluss oder Erhalt eines HP-Felds ist es ebenfalls nicht.
- **Abweichung Ist ↔ Soll:** keine belegt. DMG-D4 (#20) bestätigt nur die Wirkungen D/X; eine Reparaturwirkung oder ein HP-Feld ist weder bestätigt noch ausgeschlossen. **Abhängigkeit:** die Alt-Wirkung `hp` setzt die Alt-HP-Skala voraus; der **nicht ausgewählte** Vorschlag PA-01 (CONTRACT-1) führt Fahrzeug-HP nicht als Schadensskala. Das v3-Gesundheits-/Reparaturmodell ist offen (ENG-D4).
- **Offen (Soll):** Wirkung je Reparatur (ENG-D4); Zielarten (Drohne ja/nein), `repairClass` als Datenfeld.

### R-ENG-007 · System-, Komponenten- und Tread-Reparatur
- **Profil:** wie R-ENG-001 (beide Gates; Systemeinheiten mit `catalogSystems`).
- **Beschreibung:** Reparatur einer **lebenden, benachbarten, eigenen Systemeinheit** (nicht des Akteurs): **Treads** `+3` bis zur Obergrenze für 1 Material (abgelehnt bei vollen Treads) oder **eine zerstörte Komponente** für 2 Material (`destroyed = false`, `readyFromTurn = Systemzug + 1`). Nicht reparierbar: verbrauchte (`spent`) oder verbrauchbare Waffen (Raketen), nicht zerstörte Komponenten; keine Erzeugung von Fracht oder Drohnen. Die reparierte Komponente ist erst ab `readyFromTurn` nutzbar (Datensatz `restoredModuleUsable next-own-turn`); das ist der Rundenzähler des Systems, der beim eigenen Zugbeginn nachgeführt wird (`resetOwned`, `catalogResetFire` verlangt `Vorzug + 1`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:119-127`, `:232-233`; `ogre-systems.js:224-230` (`catalogResetFire`); Datensatz `repairSystem` (`treadsRestored 3`, `treadsMaterialCost 1`, `componentsRestored 1`, `componentMaterialCost 2`, `cap initial-max`, `restoredModuleUsable`, `excluded`).
- **Beleg:** Code und Datensatz gelesen; Test „system repair restores a destroyed module with next-own-turn readiness“ (Werkzeug `tool-1` → `[destroyed false, readyFromTurn 2]`) nur gelesen.
- **Soll (bestätigt):** keines; Komponenten-/Tread-Modell nach DMG-D4/WPN-D2 offen (`wpn.md`).
- **Offen (Soll):** Zahlenwerte (Tread +3, Komponente +1), Bereitschaftsgrenze (ENG-D6), Verhältnis zur Tread-Sonderregel WPN-D2, Reparatur zerstörter Buchten/Plattformen (ENG-D5).

### R-ENG-008 · Bergen (Salvage)
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Ein **benachbartes Wrack** (Entfernung genau 1; eigenes oder gegnerisches; gestorbene, nicht eingeschiffte, noch nicht geborgene Einheit) wird entfernt (`salvaged = true`) und bringt 1 Material bis zur Obergrenze; es braucht freie Materialkapazität (`material < materialMax`) und ist je Wrack-ID nur einmal möglich. Das Wrack wird über den Schlüssel `["wreck", sessionId, unitId]` angesprochen.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:90` (`wreckKey`), `:109-111`, `:153`; Datensatz `salvage` (`oncePerWreckId`, `requiresFreeMaterialCapacity`, `removeWreck`, `revive false`).
- **Beleg:** Code und Datensatz gelesen; Test „salvage uses a unique visible logical wreck once and Undo restores material, wreck and journal“ nur gelesen.
- **Soll (bestätigt):** keines; ein regelwirksames Wrack-Modell (WRK) ist nicht spezifiziert.
- **Offen (Soll):** Wrackmodell (ENG-D9); Abbildung der Wrack-Referenz auf eine matchgebundene v3-Kennung. **Ist (nur Format/Namensraum):** `["wreck", legacySession.sessionId, unitId]` als JSON-String (`:90`); der FULL-Restore verlangt dieselbe `sessionId` (`catalog-full-runtime.js:897-903`). Ein Identitätsverlust bei Wiederaufnahme/Replay ist damit nicht belegt; das Stringformat muss nicht v3-IdText werden.

### R-ENG-009 · Befehlsform, Query und Ablehnungen
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Ein Befehl `Engineer { type, actorId, job, target, option }` mit geschlossenen Feldern. `job`: `clear`, `position`, `bridge`, `salvage`, `repair-vehicle`, `repair-treads`, `repair-component`; `target`: `{kind:'cell', x, y}`, `{kind:'wreck', wreckId}`, `{kind:'unit', runtimeUnitId}` oder `{kind:'component', runtimeUnitId, componentId}`; `option`: bei `repair-vehicle` `disabled` oder `hp`, sonst `null`. Ablehnungscodes (alle vor jeder Zustandsänderung): `INVALID_ENGINEER_COMMAND`, `ENGINEER_UNAVAILABLE`, `READY_TOOL_REQUIRED`, `INVALID_ENGINEER_CELL`, `ENGINEER_CELL_OCCUPIED`, `INVALID_ENGINEER_TERRAIN`, `INVALID_WRECK_TARGET`, `SALVAGE_UNAVAILABLE`, `INVALID_REPAIR_TARGET`, `REPAIR_UNAVAILABLE`, `INVALID_VEHICLE_REPAIR`, `REPAIR_EFFECT_UNAVAILABLE`, `INVALID_SYSTEM_REPAIR`, `TREADS_FULL`, `COMPONENT_REQUIRED`, `UNKNOWN_REPAIR_COMPONENT`, `NONREPAIRABLE_COMPONENT`, `UNKNOWN_ENGINEER_JOB`, `INSUFFICIENT_MATERIAL`. Eine Query (`query`) und die Ausführung prüfen dieselbe Funktion; die Bereitschaftsabfrage für die Phase probiert alle Jobs und Ziele.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:96-129`, `:237-247`, `:274`, `:279`, `:293-296`; `src/core/full-catalog-ai-adapter.mjs:18`.
- **Beleg:** nur Code gelesen; Tests prüfen mehrere Ablehnungen („reject“-Hilfsfunktion: unveränderter Zustand und RNG), nur gelesen.
- **Soll (bestätigt):** keines.
- **Offen (Soll):** geschlossene Untervarianten statt gemeinsamer `Engineer`-Form (ENG-D8); Zuordnung der Codes zum Fehlerkatalog von CONTRACT-1 (Codex).

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Wald räumen ändert Sichtlinie und Kosten | `terrainTypes`/Deckungsmenge werden im Ist verändert (`:150`); Rules-Zustand des Geländes ist dadurch veränderlich (Snapshot/Replay-Folge, `ter.md` TER-D5) |
| Forge arbeitet, Werkzeug zerstört | abgelehnt (`READY_TOOL_REQUIRED`); ein repariertes Werkzeug ist erst ab `readyFromTurn` nutzbar (Code `:100`; der Test prüft nur `[destroyed false, readyFromTurn 2]`) |
| Eigenes Feld als Terrain-Ziel | nach Code abgelehnt (Akteur besetzt es), Datensatz sagt „own-or-adjacent“ |
| Reparatur einer Forge durch Feldpioniere | Komponenten-/Tread-Reparatur erlaubt (Systemeinheit), Fahrzeugreparatur nicht (`repairClass` der Forge ist leer) |
| Verbrauchte Rakete | nicht reparierbar (`spent`/verbrauchbar) |
| Zerstörte Bucht | eine Bucht ist eine Komponente (`drone-bay`); ein **lebender** Träger kann sie reparieren lassen; Absicht im Material nicht belegt |
| Zerstörte (tote) Plattform | die Zielprüfung verlangt eine lebende Plattform (`:114`); eine bereits tote Plattform besteht sie nicht |

## 3. Entscheidungen, die Verträge blockieren

1. **ENG-D1:** Engineering im ersten Profil oder zurückgestellt. Empfehlung: zurückstellen (kein Soll, Gelände wird veränderlich).
2. **ENG-D2:** Geländeumbau im Soll (TER-D5): Übergänge (`clear`, `position`, `bridge`) und Deckungsmodell. Folgen: veränderlicher Geländezustand in Snapshot, Replay, Sicht und KI-Simulation.
3. **ENG-D3:** Materialmodell (Anfangs-/Höchstwerte, Kosten, Gewinn) und Platz im Startsnapshot/Editor; Kräftebudget `forceBudgetWeight` getrennt.
4. **ENG-D4:** Wirkung der Fahrzeugreparatur: nur Deaktivierung lösen, oder zusätzlich `hp`. Hängt am Schadensmodell der Fahrzeuge (HP-Skala oder lebend/deaktiviert/zerstört).
5. **ENG-D5:** Komponenten-/Tread-Reparatur (Zahlen, Ausschlüsse, Buchten/Plattformen) abhängig von WPN-D2/UNT-D3.
6. **ENG-D6:** „Nächster eigener Zug“ der Bereitschaft: Rundenzähler (Ist) oder `ActivationRef` (CONTRACT-1); kein universeller +1-Offset; beidseitige Grenzbeispiele (z. B. Reparatur in der eigenen Runde n: Bereitschaft in n+1 nach Rundenzähler gegenüber der nächsten eigenen Aktivierung) sind vor dem Vertrag zu bestimmen.
7. **ENG-D7:** Aktionsverbrauch und Phase: Bewegung und Feuer verbraucht, nur vor der Bewegung, eine Aktion je Zug (Runde oder Aktivierung).
8. **ENG-D8:** Befehlsform: geschlossene Untervarianten (`ClearTerrain`, `BuildPosition`, `BuildBridge`, `RepairVehicle`, `RepairSystem`, `Salvage`) statt einer `Engineer`-Sammelform mit `option`/`target`-Varianten; keine Objekt-Payload.
9. **ENG-D9:** Wrackmodell (WRK) für Bergen; Abbildung der Wrack-Referenz auf eine matchgebundene Kennung.
10. **ENG-D10:** Eigenes Feld als Terrain-Ziel (Datensatzabsicht gegen gelesenen Code).
