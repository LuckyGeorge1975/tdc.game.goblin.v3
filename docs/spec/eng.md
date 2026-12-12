# SPEC-G · Engineering und Reparatur — Ist-Kandidaten (ENG)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Soll-Zeilen kennzeichnen Aussagen des Auftraggebers aus #20/#17. Das Soll für Engineering ist seit C1-DRAFT-7 **gewählt** (DP-11a–d, DP-12g/h4, TER-REST-01; Nachführung: Issue #37, SPEC-H1), aber nicht „freigegeben“; Ist-Text, Herkunft und Beleg bleiben unverändert. O.G.R.E.-Vorbild wurde **nicht** geprüft (Engineering/Reparatur ist im Altbestand eine G.O.B.L.I.N.-Erweiterung).

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #33 (SPEC-G), Parent #17. Pfade und Zeilen beziehen sich auf diesen Stand.
- **Profile und Belegarten:** wie `trn.md` §1, `wpn.md`, `trp.md`. Die Aktion `Engineer` existiert nur im Wrapper `catalog-specialists-runtime.js`, aktiv bei `!IronDustBrowserV2.active` und (Profil `CATALOG_SPECIALISTS_v1` mit `GoblinCatalogSpecialistsModel.has(scenarioId)` **oder** `GoblinCatalogFullRuntime.active()`; `:3`): im eigenständigen **Profil `CATALOG_SPECIALISTS_v1`** (Spieler-/Phasenpfad über `worldPhase`/`actingTeam`, `:17-18`) und im beidseitigen **FULL-Pfad**; die Tests laden `specialistsScene('catalog-specialists')` und sind kein allgemeiner FULL-Test; im klassischen Spiel (`game.js`) und im CORE gibt es keine Engineering-Aktion (die dortigen Treffer auf `engineering` betreffen nur Passagier-/Schadensprüfungen: `game.js:275`, `:536`; `src/core/iron-dust-*-probe.mjs`). Der KI-Adapter bildet `Engineer` auf `engineering` ab (`src/core/full-catalog-ai-adapter.mjs:18`).
- **Datensatz:** `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json` (`dataVersion catalog-approved-data-v1`), `definitions.engineering["engineering-actions-v1"]`; Einheiten **U16** `field-engineers` (Infanterie, Material 3/3) und **U18** `forge-engineer` (System `vulcan`, Material 6/6, mindestens ein intaktes Werkzeug). Asset-Slug und Katalog-ID sind getrennt geführt.
- Es wurden **keine Tests ausgeführt**. „Beleg“ nennt gelesene Dateien/Zeilen. `tests/catalog-engineering.test.mjs` (24 Zeilen, fünf Tests) wurde **vollständig gelesen, nicht ausgeführt**. Die Datensatzabsicht wird nicht als aktiv verdrahtetes Verhalten ausgegeben: wo Datensatz und Code abweichen, steht es bei der Regel.
- **Nicht erfasst:** Transport (`trp.md`, nur Abhängigkeit über Werkzeug-/Buchtbereitschaft), vollständige Wracks-/Sichtbarkeitsregeln (nur soweit Bergen sie braucht), Artillerie/Spotter, Darstellung/Texte.

## 1. Kandidaten

> **Stand der Offen-Zeilen (DOC-SYNC-2, 12.12.2026):** Zeilen, die als „technisch“, „Vertrag“ oder „C1-OPEN-08“ markiert sind, haben inzwischen einen technischen Kandidaten in [contracts.md](../contracts.md) und [contract-baseline.md](../contract-baseline.md) (main `79eef1d`); die unabhängigen Teilreviews (REV-A/B/C, C1-CODE, G-01/G-02) sind dort im Abschnitt [C1-BASE](../contract-baseline.md#abnahmevorlage-und-verbleibende-gates-c1-base) belegt. Das sind Kandidaten: weder eine Auftraggeber-Wirewahl noch ein Baselinebeschluss (G-04 steht aus) noch ein Implementierungsnachweis. Ältere `Offen (Soll)`-Zeilen können historisch sein; ob eine Frage noch offen ist, ist nach dem verlinkten Beschluss bzw. dem gewählten Profilumfang auszuwerten (Beschlüsse: [decisions.md](../decisions.md); außerhalb des gewählten Umfangs liegende Erweiterungen sind zurückgestellt, nicht Teil der Baseline).

### R-ENG-001 · Aktionsrahmen und Akteure
- **Profil:** `CATALOG_SPECIALISTS_v1` (Spieler-/Phasenpfad) und FULL (beidseitig); Gate siehe Einleitung. Klassisches Spiel (LEGACY) und CORE: keine Engineering-Aktion.
- **Beschreibung:** Eine `Engineer`-Aktion je Einheit und Zug, nur in der **Bewegungsphase**, mit Reichweite 1. Akteur: lebend, aktiv (nicht deaktiviert), nicht eingeschifft, **keine Bewegung verbraucht**, nicht in diesem Zug ausgestiegen, noch keine Aktion in diesem Zug (`jobTurn !== turn`). Die Aktion **verbraucht Bewegung und alles Feuer** des Akteurs (`moved`, `fired`, `acted`); bei Systemeinheiten werden alle nicht verbrauchbaren Waffen als abgefeuert markiert. Eine Systemeinheit (Forge) braucht mindestens **ein intaktes, bereites Werkzeug** (`kind tool`, nicht zerstört, `readyFromTurn <= turn`). Selbstreparatur ist ausgeschlossen. **Keine Zufallsziehung** (`rngRolls 0`; die Tests prüfen unveränderten RNG-Stand). Die Aktion wird journalisiert und lässt sich über das Phasen-Undo zurücknehmen.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:96-101` (`engineeringQuery`, Voraussetzungen), `:149-158` (`executeEngineering`), `:237-247` (Bereitschaftsabfrage), `:274` (Dispatch); Datensatz `engineering-actions-v1` (`phase`, `actionsPerTurn 1`, `range 1`, `consumes`, `actorRequirements`, `selfRepair false`, `rngRolls 0`), `units.forge-engineer.target.requiredIntactToolsForEngineering 1`.
- **Beleg:** Code und Datensatz gelesen; `catalog-engineering.test.mjs` vollständig gelesen, nicht ausgeführt (Tests „actual clear action consumes material, move and fire…“, „system repair … spends all Forge fire budgets“).
- **Soll (gewählt, Auftraggeber, [DP-11a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580041113)):** Nur **U16** (Feldpioniere) und **U18** (Forge Engineer, mit bereitem Werkzeug) können Engineering. **Ein Auftrag je eigener Aktivierung**, nur in der **Hauptbewegungsphase**; Voraussetzung: nicht bewegt, nicht ausgestiegen. Der Auftrag verbraucht die **restliche Bewegung und das Feuer** der Aktivierung. **Kein Zufall**, **keine Selbstreparatur**.
- **Abweichung Ist ↔ Soll:** Der Ist-Rahmen entspricht dem Soll bis auf den Zeitbezug: Der Ist-`jobTurn` vergleicht den **Rundenzähler**, das Soll zählt **eigene Aktivierungen** (Zähl-/Darstellungsunterschied, Wirkung nur in Grenzfällen: ENG-D6). Die Undo-Rücknahme der Aktion und die Reparaturwirkung `hp` (siehe R-ENG-006) sind im Soll **nicht übernommen**.
- **Abweichung Ist ↔ Datensatz:** `jobTurn` vergleicht mit dem **Rundenzähler** `turn`, der im Altbestand beim Beginn des Spielerzugs steigt (`game.js:375`, FULL `catalog-full-runtime.js:345`), nicht mit einer eigenen Aktivierungszahl. Das ist zunächst ein **Zähl-/Darstellungsunterschied**: bei genau einer eigenen Aktivierung je Runde kann beides denselben Zeitpunkt bezeichnen; eine andere Wartewirkung ist durch den Codevergleich nicht belegt (Grenzbeispiele: ENG-D6).
- **Offen (Soll):** Aufnahme in ein Profil (ENG-D1, vom Auftraggeber als Teil des Soll gewählt, Profilzuordnung beim Vertrag); technische Abbildung des Aktivierungsbezugs (ENG-D6).

### R-ENG-002 · Material
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Jede Engineering-Einheit trägt ganzzahliges **Material** `material`/`materialMax` (U16: 3/3, U18: 6/6). Jede Aktion kostet Material (siehe R-ENG-003…008); zu wenig Material lehnt vor jeder Zustandsänderung ab (`INSUFFICIENT_MATERIAL`). Bergen gewinnt Material bis zur Obergrenze (`min(materialMax, material − Kosten + Gewinn)`). Keine passive Regeneration (`passiveMaterialRegeneration 0`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:128`, `:155`; Datensatz `units.field-engineers.target.material`, `units.forge-engineer.target.material`, `passiveMaterialRegeneration`.
- **Beleg:** Code und Datensatz gelesen; Tests („forest costs two, … insufficient material reject before mutation“, Material 3 → 1 nach Räumen von Wald) nur gelesen.
- **Soll (gewählt, Auftraggeber, [DP-11a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580041113) / [DP-11b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580145309)):** Material ganzzahlig: **U16 3/3, U18 6/6**; keine passive Regeneration; Gewinn nur durch Bergen (siehe R-ENG-008), gedeckelt auf das Maximum. Kosten siehe R-ENG-003…008.
- **Abweichung Ist ↔ Soll:** keine belegt für Werte und Regeneration; zur Gewinn-Obergrenze siehe R-ENG-008 (Soll erlaubt Bergen bei vollem Vorrat, Überschuss verfällt).
- **Offen (Soll):** Material als Teil von Startsnapshot/Savegame/Editor (technisch, ENG-D3).

### R-ENG-003 · Räumen von Gelände
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Ein unbesetztes Zielfeld in Reichweite wird zu `open-ground`: Trümmerfeld (`rubble-field`) und Krater (`crater`) kosten 1 Material, Wald (`forest`) kostet 2. Die Geländeänderung wirkt sofort auf die Regelgelände-Daten (Bewegungskosten, Deckung, Sichtblockade).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:102-108`, `:150`; Datensatz `clear[]`.
- **Beleg:** Code und Datensatz gelesen; Test „actual clear action …“ nur gelesen (Zielfeld wird `open-ground`, Undo stellt `rubble-field` wieder her).
- **Soll (gewählt, Auftraggeber, [DP-11b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580145309)):** Kosten: Trümmerfeld/Krater → offenes Gelände **1**, Wald → offenes Gelände **2**; Zielfeld ein **fremdes, benachbartes** Feld (**nicht** das eigene), ohne lebende Einheit und ohne Wrack/Ruine. **Straßen bleiben als Überlagerung** erhalten. Die Änderung wirkt sofort auf Bewegung, Deckung und Sicht.
- **Abweichung Ist ↔ Soll:** keine belegt; „eigenes Feld nicht erlaubt“ entspricht dem gelesenen Code (nicht der Datensatzabsicht). Ob der Ist-Code Wracks/Ruinen als Hindernis für das Zielfeld prüft, ist nicht belegt (Wracks im Ist: `unit`-Einträge).
- **Abweichung Ist ↔ Datensatz:** Der Datensatz nennt als Ziel „unoccupied-own-or-adjacent-cell“ (`terrainTarget`); der Code verlangt Entfernung `<= 1` **und** ein **unbesetztes** Feld (`units.some(… x,y)` schließt auch den Akteur selbst ein). Das **eigene Feld** wird daher nach dem gelesenen Code abgelehnt (aus Code gelesen, nicht ausgeführt).
- **Offen (Soll):** Veränderlicher Geländezustand in Snapshot/Replay/Sicht (technisch, TER-D5/ENG-D2). Übergänge und eigenes Feld sind entschieden (ENG-D2/ENG-D10).

### R-ENG-004 · Feldstellung bauen
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Offenes Gelände (`open-ground`) oder Straße (`road`) wird zu `field-position` (1 Material). Die Feldstellung gibt Deckungsbonus 1, blockiert keine Sicht und erlaubt kein Stapeln (`coverBonus 1`, `blocksLos false`, `stacking false`, Bewegungskosten 1).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:102-108`; Datensatz `buildPosition`.
- **Beleg:** Code und Datensatz gelesen; Test „field-position shares canonical terrain cover/LOS/cost“ nur gelesen.
- **Soll (gewählt, Auftraggeber, [DP-11b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580145309)):** **Offenes Gelände → Feldstellung, Kosten 1.** Nur auf **offenem Untergrund**, auch mit Straße; Straße durch Wald genügt nicht (zuerst Wald räumen). Die Feldstellung gibt **Infanterie** Deckung ×2 (Deckungsmodell siehe `ter.md`/`fir.md`), keine Sichtblockade; Baufeld muss frei von lebenden Einheiten und Wracks/Ruinen sein; Zielfeld nicht das eigene.
- **Abweichung Ist ↔ Soll:** (1) Der Ist-Code behandelt `road` als eigenen Geländetyp mit Quelle `road`; im Soll ist Straße eine erhaltene Überlagerung auf dem Untergrund (nur offener Untergrund baubar). (2) Der Ist-Bonus 1 gilt **typunabhängig**; das Soll gibt den Vorteil nur Infanterie (×2). Andere Ziele erhalten laut Soll keinen zusätzlichen Deckungsbonus.
- **Offen (Soll):** Zuordnung zu den Deckungsregeln in `ter.md` (TER-D3, technisch).

### R-ENG-005 · Brücke bauen
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Ein Flussfeld (`river`) wird zu `bridge` (2 Material, Spannweite 1 Feld). Voraussetzung: Auf einer der drei Achsen liegen **beide gegenüberliegenden Nachbarfelder** innerhalb des Spielfelds, sind kein Wasser/Fluss/Brücke und für Kettenfahrzeuge passierbar (`bridgeLand`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:91-95` (`bridgeLand`, Offset-Koordinaten), `:107`; Datensatz `buildBridge`.
- **Beleg:** Code und Datensatz gelesen; Test „bridge requires opposite passable land“ nur gelesen.
- **Soll (gewählt, Auftraggeber, [DP-11b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580145309)):** **Fluss → Brücke, Kosten 2**, **ein** Flussfeld, **keine Bauzeit**. Voraussetzungen: das **Baufeld** ist ein **benachbartes**, **nicht das eigene** Feld, **frei von lebenden Einheiten und Wracks** (und, nach DP-12h4, frei von Ruinen: andere Geländeumbauten erst nach Entfernung aller Wracks/Ruinen); auf mindestens **einer** der Hex-Achsen liegen beide gegenüberliegenden Nachbarfelder **innerhalb der Karte**, sind **für Ketten passierbares Land** und **kein Wasser, Fluss oder Brücke**; die Ufer dürfen besetzt sein.
- **Abweichung Ist ↔ Soll:** keine belegt; der Ist-Code prüft Uferfelder auf Land und Passierbarkeit für Kettenfahrzeuge. Ob „besetzte Ufer“ im Ist unberührt bleiben, ist nicht belegt (der Code prüft nur das Gelände).
- **Offen (Soll):** Koordinatenmodell der Nachbarschaft (`mov.md` MOV-D1, der Altcode rechnet im Offset-System). **Nachführung 12.12.2026 (DOC-SYNC-2):** Siehe `mov.md` MOV-D1: Kandidat C1-GEOM (axial), unabhängig geprüft; O-8-Bestätigung mit G-04.

### R-ENG-006 · Fahrzeugreparatur
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Reparatur eines **lebenden, benachbarten (Entfernung genau 1), eigenen Fahrzeugs oder einer Drohne** für 1 Material mit **einer** Wirkung nach Wahl (`option`): `disabled` löst die Deaktivierung (`disabled = false`, `disabledUntil = 0`) oder `hp` stellt **einen** Lebenspunkt bis `maxHp` wieder her. Ausgeschlossen sind Infanterie, Strukturen und Kerne (`repairClass`-Prüfung, `core`), eingeschiffte Ziele und der Akteur selbst; keine Wiederbelebung, keine Munition.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:109-118`, `:151-152`; Datensatz `repairVehicle` (`effects clear-disabled, restore-one-hp`, `effectChoice one`, `cap initial-max-hp`, `revive false`, `refillAmmo false`), `units.*.target.repairClass`.
- **Beleg:** Code und Datensatz gelesen; Test „system repair …“ prüft die Wirkung `disabled` nur gelesen.
- **Soll (bestätigt, #20):** DMG-D4 bestätigt die Wirkungen D (deaktiviert, weiteres D zerstört) und X (zerstört).
- **Soll (gewählt, Auftraggeber, [DP-11c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580203868) / DP-06):** Fahrzeuge haben **keine HP** (Zustände aktiv/deaktiviert/zerstört). Die Reparatur **reaktiviert** ein deaktiviertes eigenes, benachbartes Fahrzeug **sofort**; es gibt **keine HP-Wiederherstellung** (Modus `hp` entfällt).
- **Abweichung Ist ↔ Soll:** Die Ist-Wirkung `hp` (ein Lebenspunkt) und die Wahl `option` entfallen im Soll; erhalten bleibt `disabled` (Deaktivierung lösen). Gewählt sind zusätzlich (DP-11c): Ziel Fahrzeug **einschließlich Drohne**, nur eigene, lebende, unmittelbar benachbarte, nicht eingeschiffte Ziele, keine Selbstreparatur, keine Wiederbelebung, keine Infanterieheilung, keine Gebäudereparatur (gemeinsame Grenzen: siehe R-ENG-007). Offen bleibt nur die technische Form von `repairClass`.
- **Offen (Soll):** `repairClass` als Datenfeld. Entschieden (DP-11c): Ziel Fahrzeug **einschließlich Drohne**; Kosten **1**; wirkungslose Reparatur (bereits aktives Fahrzeug) wird ohne Verbrauch abgelehnt; schon verbrauchte Bewegungs-/Feuerrechte kommen nicht zurück, ungenutzte bleiben in derselben Aktivierung nutzbar; andere Sperren (z. B. verzögerte Feuerbereitschaft frischer Drohne) bleiben.

### R-ENG-007 · System-, Komponenten- und Tread-Reparatur
- **Profil:** wie R-ENG-001 (beide Gates; Systemeinheiten mit `catalogSystems`).
- **Beschreibung:** Reparatur einer **lebenden, benachbarten, eigenen Systemeinheit** (nicht des Akteurs): **Treads** `+3` bis zur Obergrenze für 1 Material (abgelehnt bei vollen Treads) oder **eine zerstörte Komponente** für 2 Material (`destroyed = false`, `readyFromTurn = Systemzug + 1`). Nicht reparierbar: verbrauchte (`spent`) oder verbrauchbare Waffen (Raketen), nicht zerstörte Komponenten; keine Erzeugung von Fracht oder Drohnen. Die reparierte Komponente ist erst ab `readyFromTurn` nutzbar (Datensatz `restoredModuleUsable next-own-turn`); das ist der Rundenzähler des Systems, der beim eigenen Zugbeginn nachgeführt wird (`resetOwned`, `catalogResetFire` verlangt `Vorzug + 1`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:119-127`, `:232-233`; `ogre-systems.js:224-230` (`catalogResetFire`); Datensatz `repairSystem` (`treadsRestored 3`, `treadsMaterialCost 1`, `componentsRestored 1`, `componentMaterialCost 2`, `cap initial-max`, `restoredModuleUsable`, `excluded`).
- **Beleg:** Code und Datensatz gelesen; Test „system repair restores a destroyed module with next-own-turn readiness“ (Werkzeug `tool-1` → `[destroyed false, readyFromTurn 2]`) nur gelesen.
- **Soll (gewählt, Auftraggeber, [DP-11c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580203868)):** **Treads +3** für Kosten 1 (sofort wirksam; Obergrenze: Ausgangswert); **eine zerstörte Komponente** für Kosten 2, **ab der nächsten eigenen Aktivierung** bereit; **alle Einwegraketen sind ausgeschlossen**, auch unverschossene zerstörte (kein Nachladen); reparierbar sind nur zerstörte **wiederverwendbare Waffen, Werkzeuge und Drohnenbuchten**; eine reparierte **Bucht** ist leer (keine Erzeugung verlorener Drohnen). **Gemeinsame Grenzen der Reparatur (DP-11c, gelten für R-ENG-006 und R-ENG-007):** nur **eigene, lebende, unmittelbar benachbarte, nicht eingeschiffte** Ziele; keine Selbstreparatur; **keine Wiederbelebung** zerstörter Einheiten oder Plattformen; keine Auffüllung von Infanterie-Verluststufen, keine Gebäudereparatur; eine **wirkungslose** Reparatur (volle Treads, bereits aktives Fahrzeug) wird ohne Verbrauch abgelehnt.
- **Abweichung Ist ↔ Soll:** Zahlenwerte entsprechen dem Ist. „Nächste eigene Aktivierung“ gegen Ist-`readyFromTurn` (Rundenzähler des Systems): Zähl-/Darstellungsunterschied (ENG-D6); „reparierte Bucht leer“ entspricht dem Ist (keine Erzeugung von Fracht oder Drohnen).
- **Offen (Soll):** Verhältnis zur Tread-Sonderregel (DP-03, `wpn.md`); Reparatur toter Plattformen ist im Soll ausgeschlossen (keine Wiederbelebung, DP-11c).

### R-ENG-008 · Bergen (Salvage)
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Ein **benachbartes Wrack** (Entfernung genau 1; eigenes oder gegnerisches; gestorbene, nicht eingeschiffte, noch nicht geborgene Einheit) wird entfernt (`salvaged = true`) und bringt 1 Material bis zur Obergrenze; es braucht freie Materialkapazität (`material < materialMax`) und ist je Wrack-ID nur einmal möglich. Das Wrack wird über den Schlüssel `["wreck", sessionId, unitId]` angesprochen.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:90` (`wreckKey`), `:109-111`, `:153`; Datensatz `salvage` (`oncePerWreckId`, `requiresFreeMaterialCapacity`, `removeWreck`, `revive false`).
- **Beleg:** Code und Datensatz gelesen; Test „salvage uses a unique visible logical wreck once and Undo restores material, wreck and journal“ nur gelesen.
- **Soll (gewählt, Auftraggeber, [DP-11d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581357667) / [DP-12g](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584289747)):** Bergen bringt **Kosten 0** (Material +1); bei **vollem Vorrat erlaubt**, der **Überschuss verfällt**. **Einmal je Wrack**, auch über Speichern/Wiederaufnahme. Zielrahmen wie R-ENG-011 (DP-12h4): nur benachbarte Felder **ohne lebende, nicht eingeschiffte Einheit** (beider Seiten); eine Arbeit entfernt genau ein Wrack. Ein Wrack entsteht nur für gewöhnliche Fahrzeuge (einschließlich Skimmer, U07, stationärer Artillerie), **aufgestellte Drohnen** oder vollständig zerstörte Goblin-Plattformen (genau eines); **nicht** für Infanterie, Gebäude/Kern/Relais oder im Wasser/Fluss; **verlorene eingeschiffte Ladung** erzeugt kein zusätzliches Wrack.
- **Abweichung Ist ↔ Soll:** **Bewusste Abweichung vom Ist:** Der Ist-Code verlangt freie Materialkapazität (`requiresFreeMaterialCapacity`); das Soll erlaubt Bergen bei vollem Vorrat. Wrack-Entstehung (Fahrzeug, Drohne, Plattform) gegen Ist-Eintragsform: nicht belegt.
- **Offen (Soll):** Abbildung der Wrack-Referenz auf eine matchgebundene v3-Kennung. **Ist (nur Format/Namensraum):** `["wreck", legacySession.sessionId, unitId]` als JSON-String (`:90`); der FULL-Restore verlangt dieselbe `sessionId` (`catalog-full-runtime.js:897-903`). Ein Identitätsverlust bei Wiederaufnahme/Replay ist damit nicht belegt; das Stringformat muss nicht v3-IdText werden.

### R-ENG-009 · Befehlsform, Query und Ablehnungen
- **Profil:** wie R-ENG-001 (beide Gates).
- **Beschreibung:** Ein Befehl `Engineer { type, actorId, job, target, option }` mit geschlossenen Feldern. `job`: `clear`, `position`, `bridge`, `salvage`, `repair-vehicle`, `repair-treads`, `repair-component`; `target`: `{kind:'cell', x, y}`, `{kind:'wreck', wreckId}`, `{kind:'unit', runtimeUnitId}` oder `{kind:'component', runtimeUnitId, componentId}`; `option`: bei `repair-vehicle` `disabled` oder `hp`, sonst `null`. Ablehnungscodes (alle vor jeder Zustandsänderung): `INVALID_ENGINEER_COMMAND`, `ENGINEER_UNAVAILABLE`, `READY_TOOL_REQUIRED`, `INVALID_ENGINEER_CELL`, `ENGINEER_CELL_OCCUPIED`, `INVALID_ENGINEER_TERRAIN`, `INVALID_WRECK_TARGET`, `SALVAGE_UNAVAILABLE`, `INVALID_REPAIR_TARGET`, `REPAIR_UNAVAILABLE`, `INVALID_VEHICLE_REPAIR`, `REPAIR_EFFECT_UNAVAILABLE`, `INVALID_SYSTEM_REPAIR`, `TREADS_FULL`, `COMPONENT_REQUIRED`, `UNKNOWN_REPAIR_COMPONENT`, `NONREPAIRABLE_COMPONENT`, `UNKNOWN_ENGINEER_JOB`, `INSUFFICIENT_MATERIAL`. Eine Query (`query`) und die Ausführung prüfen dieselbe Funktion; die Bereitschaftsabfrage für die Phase probiert alle Jobs und Ziele.
- **Status:** Ist-Kandidat.
- **Herkunft:** `catalog-specialists-runtime.js:96-129`, `:237-247`, `:274`, `:279`, `:293-296`; `src/core/full-catalog-ai-adapter.mjs:18`.
- **Beleg:** nur Code gelesen; Tests prüfen mehrere Ablehnungen („reject“-Hilfsfunktion: unveränderter Zustand und RNG), nur gelesen.
- **Technischer Vertragsentwurf (kein Auftraggeber-Soll, nicht „gewählt“):** Befehlsform und Ablehnungen sind Vertragsgegenstand; der Ablehnungscode-Katalog in C1-DRAFT-7 ist ein Reviewentwurf, nicht final eingefroren. Die Zuordnung der 19 Ist-Codes zu den RuleFailureCodes steht in `contract-baseline.md` („Zuordnung der Engineering-Ablehnungen“).
- **Offen (Soll):** geschlossene Untervarianten statt gemeinsamer `Engineer`-Form (ENG-D8, Codex).

### R-ENG-010 · Brücke abbauen (nur Soll)
- **Profil:** nicht aus dem Ist-Code belegt (kein Ist-Kandidat); Soll-Eintrag.
- **Beschreibung:** Im Ist-Code von `catalog-specialists-runtime.js` ist kein Auftrag „Brücke abbauen“ gelesen worden.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [TER-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585909658)):** Ein Pionier kann eine Brücke **abbauen** (Brücke → Fluss), Kosten **1** Material, benachbarte Brücke, Aktionsrahmen DP-11a (Bewegung/Feuer verbraucht, kein Zufall); **auch eine besetzte Brücke** kann gesprengt werden. Gewöhnlicher Waffenbeschuss und Flächenraketen zerstören Brücken **nicht**. Die Folgen für Einheiten, Ladung und Wracks auf einer besetzten Brücke regelt der Brückeneinsturz (TER-REST-02, siehe `trp.md`). Der Wert 1 ist ein neuer gewählter Vorschlagswert, kein Alt-Tarif.
- **Abweichung Ist ↔ Soll:** Neu gegenüber dem Ist.
- **Offen (Soll):** keine weiteren offenen Punkte aus dem verlinkten Beleg; eindeutige Zielvorschau ist laut Beleg erforderlich (Darstellung/Vertrag).

### R-ENG-011 · Ruine räumen (nur Soll)
- **Profil:** nicht aus dem Ist-Code belegt (kein Ist-Kandidat); Soll-Eintrag.
- **Beschreibung:** Im gelesenen Engineering-Code gibt es keinen Auftrag „Ruine räumen“.
- **Status:** Soll (gewählt), kein Ist-Kandidat.
- **Soll (gewählt, Auftraggeber, [DP-12h4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584777008)):** Eine Gebäuderuine räumen: Kosten **2** Material, Materialertrag **0**, im Aktionsrahmen von DP-11a (kein Zufall). Nur benachbarte Felder ohne lebende, nicht eingeschiffte Einheiten (gleich welcher Seite); eine Arbeit entfernt genau ein Wrack bzw. eine Ruine; Straße/Untergrund bleiben erhalten (geräumte Ruine auf Stadtgelände bleibt Stadt); kein Entfernen durch Überfahren, Beschuss, Rammen oder Zeitablauf. Der Wert 2 ist ein neuer gewählter G.O.B.L.I.N.-Vorschlagswert, kein Alt-Tarif.
- **Abweichung Ist ↔ Soll:** Neu gegenüber dem Ist.
- **Offen (Soll):** keine weiteren offenen Punkte aus dem verlinkten Beleg; Balance der Kosten noch zu prüfen (laut Beleg).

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

Stand der Soll-Nachführung (10.12.2026): Fachlich entschieden sind ENG-D2/D3/D4/D5/D7/D9/D10; technisch bzw. nur im Vertrag offen bleiben ENG-D1 (Profilzuordnung), ENG-D6 (Aktivierungsbezug), ENG-D8 (Befehlsform).

1. **ENG-D1:** Engineering im ersten Profil oder zurückgestellt. **Offen** (Profilzuordnung beim Vertrag; Soll für Engineering liegt vor, siehe oben).
2. **ENG-D2:** Geländeumbau. **Entschieden durch** [DP-11b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580145309), [TER-REST-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585909658): Übergänge Räumen/Feldstellung/Brücke bauen/Brücke sprengen/Ruine räumen. Technisch offen: veränderlicher Geländezustand in Snapshot, Replay, Sicht und KI-Simulation.
3. **ENG-D3:** Materialmodell. **Entschieden durch** [DP-11a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580041113)–[DP-11d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581357667) (Werte 3/3 und 6/6, Kosten, Gewinn nur durch Bergen). Technisch offen: Platz im Startsnapshot/Editor; Kräftebudget `forceBudgetWeight` getrennt.
4. **ENG-D4:** Wirkung der Fahrzeugreparatur. **Entschieden durch** [DP-11c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580203868) und DP-06: nur Deaktivierung aufheben; kein HP-Modus.
5. **ENG-D5:** Komponenten-/Tread-Reparatur. **Entschieden durch** [DP-11c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580203868) (Treads +3, Komponente, Einwegraketen ausgeschlossen, reparierte Bucht leer). Gemeinsame Grenzen siehe R-ENG-007: Einwegraketen (auch unverschossen zerstörte) ausgeschlossen, keine Wiederbelebung toter Plattformen.
6. **ENG-D6:** „Nächster eigener Zug“ der Bereitschaft. **Fachlich entschieden** (nächste eigene Aktivierung, kein globaler +1-Offset, [DP-11c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580203868)); **technisch offen:** Abbildung über Eigentümer-/Aktivierungsbezug (`ActivationRef`) statt Rundenzähler.
7. **ENG-D7:** Aktionsverbrauch und Phase. **Entschieden durch** [DP-11a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580041113): ein Auftrag je eigener Aktivierung, nur Hauptbewegungsphase, verbraucht restliche Bewegung und Feuer.
8. **ENG-D8:** Befehlsform: geschlossene Untervarianten statt `Engineer`-Sammelform. **Offen** (Codex, Vertrag; siehe `contract-baseline.md`).
9. **ENG-D9:** Wrackmodell für Bergen. **Entschieden durch** [DP-11d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581357667), [DP-12g](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584289747): einmal je Wrack, Wrack nur für Fahrzeuggruppe/Drohne/vollständige Goblin-Plattform. Technisch offen: Abbildung der Wrack-Referenz auf eine matchgebundene Kennung.
10. **ENG-D10:** Eigenes Feld als Terrain-Ziel. **Entschieden durch** [DP-11b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580145309): nicht erlaubt.
