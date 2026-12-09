# SPEC-F · Transport — Ist-Kandidaten (TRP)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Soll-Zeilen kennzeichnen Aussagen des Auftraggebers aus #20; O.G.R.E.-Zeilen sind nur Vorbild/Beleg und keine G.O.B.L.I.N.-Regel.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #24 (SPEC-F). Pfade und Zeilen beziehen sich auf diesen Stand.
- **Profile und Belegarten:** wie `docs/spec/trn.md` §1 und `wpn.md` (CORE, LEGACY klassisch, FULL; zusätzlich **Datensatz** `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json`, `definitions.cargo`). Im CORE sind `Load`/`Unload` `UNSUPPORTED_COMMAND` (`dmg.md` R-DMG-010); ein CORE-Ist-Kandidat für Transport existiert nicht.
- **Drei Ist-Stände** werden getrennt geführt, nicht geglättet: **klassisch** (`game.js`, Profil ohne Katalog; Transporter ist die Einheit `gev-pc`/Asset `skimmer-carrier` mit `transportCapacity 3`, `atlas-level.js:55`), **Katalogbasis** (`CATALOG_BASE_TRANSPORT_v1`, `catalog-base-runtime.js`, überschreibt die klassischen Funktionen) und **FULL/Spezialisten** (Forge-Engineer-Drohnenbuchten, `catalog-specialists-runtime.js`).
- Es wurden **keine Tests ausgeführt**. „Beleg“ nennt gelesene Dateien und Zeilen; die Testtitel in `tests/catalog-transport*.test.mjs`, `catalog-forge-cargo.test.mjs`, `v2-transport-targets.test.mjs` wurden nur als Titel/Assertion-Anfänge gelesen (nicht ausgeführt, nicht vollständig geprüft).
- Verhältnis zu `dmg.md` (R-DMG-010/011: gemeinsamer Wurf, Auflösung je Passagier) und `fir.md` (R-FIR-004: eingeschiffte Ziele): hier nur transportspezifisch; Querverweise statt Duplikate. **Nicht erfasst:** Wracks/Bergung (`cargoRelation`), Darstellung, Replays, Artillerie-/Spotter-Regeln, Sensoren.
- Die Soll-Aussage (#20, DMG-D6/FIR-D4): Transport ist ein **eigener Katalogumfang** und blockiert den Grundschuss nicht; transportierte Einheiten sind nicht pauschal immun; der Feuer-/Ereignisvertrag muss Transporter, Passagiere und die aufgelösten Folgen identifizieren können.
- **Dateiname:** `trp.md` ist ein Vorschlag aus dem Issue; die Bereichsliste in `README.md` kennt kein Transportkürzel. Entscheidung und README-Eintrag liegen bei Codex.

## 1. Kandidaten

### R-TRP-001 · Kapazität und Ladungskosten
- **Profil:** LEGACY (klassisch), Katalogbasis (Datensatz `carrier-cargo-v1`, `infantry-passenger-v1`, `drone-cargo-v1`), FULL (Forge: `forge-drone-bays-v1`).
- **Beschreibung:** Klassisch trägt ein Transporter (`gev-pc`) bis zu **3** Ladungspunkte; Infanterie und Pioniere zählen mit `max(1, hp)` (`game.js:270`, `:275`). Die Katalogbasis führt Kapazität 3 und kennt zwei Ladungsarten: **Infanterie** (Kosten = aktuelle HP bzw. Trupps, `cargoCost current-hp-or-current-squads`) und **Drohne** (Einheit `artillery-drone`, Kosten 3, höchstens 1, **keine Mischung** mit Infanterie, `droneMax 1`, `mixedDroneAndInfantry false`). Zulässige Infanterie-Träger laut Datensatz: nur `skimmer-carrier`; zulässige Drohnen-Träger: `skimmer-carrier` und `forge-engineer`. Der Forge-Engineer hat **zwei einzelne Buchten** mit je einer Drohne und nimmt keine Infanterie auf (`bayCount 2`, `dronesPerBay 1`, `infantryAllowed false`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:269-270`, `:275`; `atlas-level.js:55`; `catalog-base-runtime.js:25-26`, `:69`, `:111`; `catalog-specialists-runtime.js:131-146`; Datensatz `definitions.cargo`.
- **Beleg:** Code und Datensatz gelesen. Die klassische Funktion `canEmbark` erlaubt als Ladung `infantry === true` **oder** `engineering === true` und nimmt `capacity` aus `transportCapacity`, bei Fehlen `3` nur für `id === 'gev-pc'` (`game.js:275`); die Katalogbasis prüft stattdessen `cargoRef`/`passengerRef` aus dem Datensatz. Tests nicht ausgeführt (Titel u. a. „explicit SP1/2/3 roster; two counters cost1+2, no fourth SP/mixed mechanical cargo“).
- **Soll (bestätigt, #20, 08.12.2026):** Transport ist ein eigener Katalogumfang (DMG-D6). Konkrete Kapazitäten sind **nicht** bestätigt.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §5.11.1 (rideable vehicles: u. a. GEV-PC drei Trupps, Superheavy zwei, Heavy/Light Tank je einer, Truck/Hovertruck zwei; Ogre rechnerisch Größe−3, im Normalfall nicht erlaubt); §5.11 (mitfahrende Infanterie zählt für die Stapelgrenze, §5.02).
- **Abweichung Ist ↔ Soll:** Das Soll nennt keine Kapazität. Ist ↔ O.G.R.E.-Muster: Die Kapazität 3 für den GEV-PC stimmt mit §5.11.1 im Wert überein; der Ist-Katalog kennt **nur** diesen Träger für Infanterie, O.G.R.E. nennt weitere Träger (Auswahl für G.O.B.L.I.N. offen). Pioniere und lokale Verteidigung als Passagiere (`passengerRef`: U04, U15, U16, U17, U22) sind Altbestand, nicht aus §5.11.1 belegt. Drohnen und Buchten sind G.O.B.L.I.N.-Erweiterungen des Altbestands.
- **Offen (Soll):** Träger- und Kapazitätstabelle (Frage 1); welche Passagierarten (Pioniere, Verteidigung); Ladungskosten bei Teilverlust; Aufnahme von Drohnen/Buchten in ein Profil; Stapelgrenze mit Passagieren (Zusammenspiel mit `mov.md`, Stapelung).

### R-TRP-002 · Einsteigen
- **Profil:** LEGACY (klassisch), Katalogbasis (Befehl `Embark`), FULL (Forge: `CatalogLoad`).
- **Beschreibung:** Einsteigen ist nur in der **Bewegungsphase** möglich (`turnPhase === 'movement'`; Katalogbasis `WRONG_PHASE`). Die Ladung muss ein eigener, lebender, nicht deaktivierter Verbund sein, dem Transporter **benachbart** (Entfernung 1; klassisch `≤ 1`), darf **keine Bewegung verbraucht** haben (`!moved`), nicht in diesem Zug ausgestiegen sein und nicht bereits an Bord. Einsteigen **verbraucht die Bewegung der Ladung** (`moved`, `acted`) und setzt `embarkedThisTurn`. Der Transporter darf nach dem Einsteigen von Infanterie noch bewegen (`infantryLoadCarrierMayMove true`). **Drohnen** brauchen unverbrauchte Bewegung **und** unverbrauchtes Feuer, der Transporter seine Hauptbewegung; Einsteigen verbraucht beides (`droneLoadConsumes`), die Drohne feuert erst im nächsten eigenen Zug. Die Ladung nimmt die Position des Transporters an.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:275-276` (`canEmbark`, `embark`), `catalog-base-runtime.js:20-28` (`loadQuery`), `:59`, `:72-77`, Datensatz `infantryLoadConsumes`, `droneLoadConsumes`; Forge `catalog-specialists-runtime.js:136-147`.
- **Beleg:** Code und Datensatz gelesen; Tests nur als Titel („infantry load consumes cargo movement only; no mixing and no same-turn unload“, „ground drone load consumes both main and fire“).
- **Soll (bestätigt, #20, 08.12.2026):** keine Aussage zu Zeitpunkt oder Bewegungsverbrauch.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §5.11.3 (Einsteigen verbraucht die gesamte Bewegung der Infanterie dieses Zuges; das Fahrzeug darf im Startfeld der Infanterie stehen oder es durchfahren und bewegt sich normal; kein Ein-/Aussteigen im selben Zug; Infanterie darf in Zügen, in denen sie ein-/aussteigt, normal feuern; kein Ein-/Aussteigen in der zweiten Bewegungsphase außer bei Ramm/Überrollen, §6.07.3 und §8.06.1).
- **Abweichung Ist ↔ Soll:** keine belegte Abweichung (kein Soll). Ist ↔ O.G.R.E.-Muster, **nicht entschieden**: (a) Ist-Einsteigen verlangt eine **benachbarte** Ladung als eigenen Befehl; O.G.R.E. beschreibt Aufsammeln im Start- oder Durchfahrtfeld des Fahrzeugs. (b) Das Ist erlaubt Einsteigen nur in der Bewegungsphase (`turnPhase === 'movement'`), nicht in der GEV-Phase; das entspricht dem Muster für die zweite Bewegung. Die Ausnahme des Musters für Ramm/Überrollen ist im Ist **nicht belegt**.
- **Offen (Soll):** Frage 2: Zeitpunkt, Bewegungsverbrauch, Reichweite des Einsteigens (benachbart/Durchfahrt), Verhalten bei zweiter Bewegung (GEV), Ausnahmen bei Rammen/Überrollen; ob Katalog-Sonderkosten für Drohnen übernommen werden.

### R-TRP-003 · Aussteigen
- **Profil:** LEGACY (klassisch), Katalogbasis (Befehl `Unload`), FULL (Forge: `CatalogDeploy`).
- **Beschreibung:** Aussteigen nur in der Bewegungsphase auf ein **freies, passierbares, benachbartes** Feld des Transporters; nicht im selben Zug wie das Einsteigen (`embarkedThisTurn`). Die ausgestiegene Einheit hat `moved`/`acted` gesetzt, kann also in diesem Zug **nicht** selbst bewegen oder erneut einsteigen (`disembarkedThisTurn`); der klassische Transporter bleibt unverändert (die spätere Definition `unloadAt`, `game.js:534`, setzt nur die Ladung). **Drohnen:** Aufstellen verbraucht Hauptbewegung des Transporters sowie Bewegung und Feuer der Drohne, nicht auf Wasser/Fluss, Feuer erst im nächsten eigenen Zug (`droneReadyTurn = turn + 1`); Forge-Buchten setzen dasselbe Muster mit `CatalogDeploy`. Infanterie: Katalogdatensatz `infantryUnloadCargoMayMoveOrReloadSameTurn false`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:271` (`canUnloadTo`), `:273`, `:534` (`unloadAt`, überschreibt `:277`); `catalog-base-runtime.js:30-41`, `:78-85`; `catalog-specialists-runtime.js:140`, `:146`; Datensatz `definitions.cargo`.
- **Beleg:** Code und Datensatz gelesen; Tests nur als Titel („previously moved carrier keeps movement state through infantry unload“, „drone deployment terrain“).
- **Soll (bestätigt, #20, 08.12.2026):** keine Aussage zu Aussteigen.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §5.11.3 (Aussteigen in jedem Feld der Fahrzeugbewegung an jedem späteren Zug; in dem Zug nicht „aus eigener Kraft“ bewegen; kein Ein- und Aussteigen im selben Zug; kein Ein-/Aussteigen in der zweiten Bewegungsphase außer Ramm/Überrollen); §6.01.2 (bei einem Ramm dürfen Mitfahrer im Ramm-Beginn in dasselbe Feld aussteigen, nicht wieder einsteigen; Infanterie in geschlossenen Fahrzeugen darf nicht aussteigen).
- **Abweichung Ist ↔ Soll:** keine belegte Abweichung (kein Soll). Ist ↔ O.G.R.E.-Muster, **nicht entschieden**: Das Ist kennt Aussteigen nur als eigenen Befehl auf ein **benachbartes** Feld des Standorts; ein Aussteigen entlang des Bewegungswegs (Muster: „in jedem Feld der Fahrzeugbewegung“) und die Ausnahme bei Ramm/Überrollen (`mov.md`, Rammen) sind im Ist **nicht belegt**. Aussteigen im Fahrzeugfeld (Muster §6.01.2) ist im Ist nicht möglich (nur benachbart).
- **Offen (Soll):** Frage 2: Aussteigen im Fahrzeugfeld oder benachbart; Aussteigen unterwegs; Wechselwirkung mit Rammen (K8/K9); Einsteigen/Aussteigen am selben Zug.

### R-TRP-004 · Passagierfeuer
- **Profil:** LEGACY (klassisch), Katalogbasis (`fireQuery`), FULL.
- **Beschreibung:** **Infanterie**-Passagiere dürfen an Bord feuern (`fireAboard true`, `infantryFireAboard true`), je Zug einmal; Reichweite und Sicht beginnen im Feld des Transporters. In der Katalogbasis feuert eine **Drohne** an Bord nicht (`droneFireAboard false`, `droneSpotterAboard false`, `ABOARD_FIRE`) und nach dem Aufstellen erst im nächsten eigenen Zug (`DRONE_NOT_READY`). Klassisch wird der Passagier in der Feuerphase über das Frachtfeld des Transporters ausgewählt (`showCarrierCargo`, zweite Definition `game.js:535`); ob im klassischen Weg die gleiche Reichweiten- und Sichtprüfung gilt wie bei freien Einheiten, ist nur codegelesen.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:535`, `:513` (`phaseCanAct`); `catalog-base-runtime.js:43-52` (`fireQuery`), `:109` (Gegnerfeuer), Datensatz `definitions.cargo`; Tests nur Titel (`v2-transport-targets`, „infantry fires aboard once; Undo restores SP, cargo identity and cached roll; retry uses no fresh RNG“).
- **Beleg:** Code/Datensatz gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** keine Aussage zur Feuerfähigkeit der Passagiere.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §5.11.1 (Infanterie in Truck/Hovertruck feuert nicht; auf anderen Fahrzeugen darf sie feuern); §5.11.2 (Fahrzeug und Infanterie feuern normal).
- **Abweichung Ist ↔ Soll:** keine belegte Abweichung (kein Soll). Ist ↔ Muster: Das Ist kennt nur offene Fahrzeuge (GEV-PC, Passagierfeuer erlaubt); ein „geschlossener“ Träger (Truck) ist im Ist-Katalog nicht definiert.
- **Offen (Soll):** Frage 3: Feuerfähigkeit je Transporttyp; zählt das Fahrzeugfeuer und das Passagierfeuer gemeinsam in der Feuerbudgetregel (`wpn.md` R-WPN-002); Drohne an Bord (Soll offen).

### R-TRP-005 · Transporter und Passagiere als Ziel
- **Profil:** LEGACY, Katalogbasis, FULL (Forge-Buchten).
- **Beschreibung:** Eingeschiffte Passagiere sind **keine** eigenen Klickziele (klassisch `renderUnit` und `handleHex` filtern `embarkedOn`, `game.js:209`, `:277`) und werden in der Zielliste nicht aufgeführt; ein Schuss trifft die **Kombination** aus Transporter und Passagieren: ein Würfelwurf, je Passagier eigene Quote (`dmg.md` R-DMG-010; Code `game.js:538`). Das CORE prüft eingeschiffte Ziele im generischen Fire nicht (Lücke, `fir.md` R-FIR-004).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:209`, `:538`; `catalog-base-runtime.js:48`; Querverweis `dmg.md` R-DMG-010/011, `fir.md` R-FIR-004.
- **Beleg:** nur Code, Tests nicht gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** Transportierte Einheiten sind nicht pauschal immun; für Angriffe auf Transporter und Passagiere gilt grundsätzlich das O.G.R.E.-Muster; der Feuer-/Ereignisvertrag muss Transporter, Passagiere und die Angriffsfolgen identifizieren können (DMG-D6, FIR-D4).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §5.11.2 (ein Wurf je Angriff auf die Kombination, Quoten getrennt für Fahrzeug und alle Mitfahrenden, Ergebnisse getrennt angewandt; Beispiel Haubitze gegen Superheavy mit zwei Trupps; gilt in Gefecht und Überrollen); §7.12.2 (kein Spillover zwischen Fahrzeug und Mitfahrenden).
- **Abweichung Ist ↔ Soll:** Das Ist entspricht im Muster der gemeinsamen Auflösung (`dmg.md`); belegte Abweichung: **keine**. Zielbarkeit der Kombination als Gesamtziel (nicht der Passagier einzeln) ist im Ist konsistent mit dem Muster; Flächenwirkung (Rakete, `wpn.md` R-WPN-006): Die äußere FULL-Opferliste schließt eingeschiffte Einheiten aus (`!u.embarkedOn`, `catalog-full-runtime.js:751`); das beweist keine Immunität, denn der anschließende `areaOutcome`-/`combatOutcome`-Pfad nimmt die Passagiere des getroffenen Trägers zusätzlich auf (`catalog-specialists-runtime.js:64-71`, `:74`). Konkrete Flächen-/Spillover-Soll-Regeln sind profilgebunden offen; keine pauschale Schutzregel ableiten.
- **Offen (Soll):** Frage 4: Zielbarkeit Kombination; Quoten/Deckung (Frage 6); Ereignisform (`outcomes[]` je Teil, DMG-D5, Vertragsentwurf offen); Flächenwirkung auf Passagiere.

### R-TRP-006 · Zerstörung des Transporters und Schicksal der Passagiere
- **Profil:** LEGACY, Katalogbasis, FULL (Forge-Buchten).
- **Beschreibung:** Drei getrennte Fälle. **(a) Gewöhnlicher Träger (klassisch/Katalogbasis):** Der Träger ist zerstört, wenn seine HP 0 erreichen: durch `X`, oder durch ein **weiteres `D` gegen einen bereits deaktivierten Träger** (`applyCombatRoll` setzt dann `hp = 0`, `game.js:536`); die erstmalige Deaktivierung allein ist keine Zerstörung. Dann steigen überlebende **Infanterie**-Passagiere am Ort des Trägers aus, gelten als bewegt (`moved`, `disembarkedThisTurn`) und bleiben im Feld des Trägers (`game.js:538`; Datensatz `survivors-remain-carrier-hex`; Ausnahme zur Stapelgrenze im Altbestand). **Mechanische** Ladung (Drohnen) geht mit dem Träger unter (`mechanicalCargoOnCarrierDestroyed destroy`): Die Katalogbasis setzt `hp = 0` und überschreibt das Ergebnis der Drohne mit `X` (`cause mechanical-carrier-loss`, `directResult` bleibt erhalten, `catalog-base-runtime.js:103-106`); Testtitel „carrier X + passenger D causes mechanical loss but infantry emergency survival“ (nur Titel gelesen). **(b) Forge, Buchtverlust:** Die Zerstörung **einer Bucht** zerstört nur deren Drohne (`DestroyBayCargo`, `bayDestroyedCargoEffect destroy`), auch wenn das Direktergebnis der Drohne `NE` ist; ein Wurf für den Angriff (Test `catalog-forge-cargo`, vollständig gelesen, nicht ausgeführt). **(c) Forge/Systemträger, Plattformzerstörung (FULL):** Der Lebenszustand folgt `catalogSystems` und `alive`, nicht der Gesamt-HP (`catalog-specialists-runtime.js:13-16`, `wpn.md`/`unt.md` R-UNT-005). Beim Übergang zur Hilflosigkeit entstehen `CatalogPlatformHelpless` und `DestroyPlatformCargo` (`ogre-systems.js:180-184`); `applyEffects` zerstört dann **alle** verbliebenen Drohnen des Trägers (`catalog-specialists-runtime.js:56-61`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:536-538`; `catalog-base-runtime.js:103-109`; `ogre-systems.js:180-184`; `catalog-specialists-runtime.js:13-16`, `:56-61`, `:64-71`; Datensatz `definitions.cargo`, `forge-drone-bays-v1`.
- **Beleg:** Code und Datensatz gelesen; Tests nur als Titel/Anfang.
- **Soll (bestätigt, #20, 08.12.2026):** keine Aussage zum Schicksal der Passagiere bei Feuer.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §5.11.2 (Ergebnisse getrennt angewandt; ein Panzer überlebt oft einen Treffer, der seine Mitfahrer tötet, und bei einem Truck können die gepanzerten Mitfahrer den Treffer überleben, der das Fahrzeug zerstört; das **mögliche getrennte Überleben bei Feuer ist damit im Vorbild belegt**). Ein konkreter **automatischer Absitzablauf nach Feuer** (Position, Aktionsflags, Stapelausnahme) wurde in den hier abgeglichenen Stellen **nicht** belegt; §6.01.2 beschreibt den besonderen Ablauf **beim Ramm** und gilt nicht als Beleg dafür.
- **Abweichung Ist ↔ Soll:** keine belegte Abweichung (kein Soll). Das Muster belegt die getrennte Anwendung der Ergebnisse und das mögliche Überleben der Mitfahrer; der konkrete Ablauf des Ist (Aussteigen im Trägerfeld, `moved`-Flag, Stapelausnahme) ist daraus nicht belegt.
- **Offen (Soll):** Frage 5: Ablauf für überlebende Passagiere bei Zerstörung durch Feuer (Position, Aktionsflags, Stapelung; das getrennte Überleben selbst ist im Vorbild belegt); Frage 7: mechanische Passagiere (Drohnen) als GOBLIN-Erweiterung; Verlust bei Deaktivierung (`D`) des Trägers; Ereignisse je Passagier.

### R-TRP-007 · Verteidigung der Mitfahrer
- **Profil:** LEGACY, Katalogbasis.
- **Beschreibung:** Jeder Passagier wird mit **seinem eigenen** Verteidigungswert aufgelöst; die Deckung richtet sich nach dem **Feld des Trägers** (`dmg.md` R-DMG-010; die Deckung ist im Ist typunabhängig, `game.js:512`). Infanterie behält ihre Stärke (SP) als Verteidigung (`strengthRef`; `applyCombatRoll`-Wrapper `catalog-base-runtime.js:101`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:538`, `:512`; `catalog-base-runtime.js:101`.
- **Beleg:** nur Code.
- **Soll (bestätigt, #20, 08.12.2026):** keine Aussage zur Deckung der Mitfahrer.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §5.11.2 (Mitfahrer erhalten den Geländebonus des **Fahrzeugs**, nicht den üblichen Infanteriebonus).
- **Abweichung Ist ↔ Soll:** keine belegte Abweichung (kein Soll). Ist ↔ Muster: Das Ist verwendet die Deckung des Trägerfelds für jeden Passagier; weil die Deckung im Ist typunabhängig ist, ist der Unterschied zwischen Fahrzeug- und Infanteriebonus im Ist nicht darstellbar; ob das Muster dadurch erfüllt ist, hängt von der Deckungsentscheidung (`ter.md` TER-D3) ab.
- **Offen (Soll):** Frage 6; Abhängigkeit von der Typ×Feld-Tabelle (TER-D3).

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Transporter wird bewegt | Ladung folgt dem Transporter (`carrierCargo(actor).forEach(c ⇒ c.x/c.y = …)`, `game.js:277`-Pfad der Bewegung; FULL `catalog-full-runtime.js:850`, `:858`); nur Code |
| Eingeschiffte Einheit als Bewegungsakteur/Feuerziel | ausgeschlossen (`!u.embarkedOn` an vielen Stellen, z. B. `game.js:200`, `:254`); eingeschiffte Ziele im CORE-Fire ungeprüft (`fir.md` R-FIR-004) |
| Aussteigen in belegtes Feld | abgelehnt (`DEPLOY_CELL`, klassisch `canUnloadTo`) |
| Drohne in Wasser/Fluss aufstellen | abgelehnt (`DRONE_LAND`, `droneDeployExcludedTerrain`) |
| Zerstörter oder deaktivierter Träger | Einsteigen/Aussteigen abgelehnt (`ready`, `!carrier.disabled`); Passagiere bei Zerstörung siehe R-TRP-006 |
| Undo | Katalogbasis und Forge-Wiederherstellung prüfen Ladungskennungen und Buchtbelegung (`catalog-specialists-runtime.js:286-289`); Soll-Zustandsvertrag offen (Replay) |

## 3. Entscheidungen, die Verträge blockieren

1. **TRP-D1:** Transportumfang im ersten Profil oder zurückgestellt (`C1-PATH`; Grundschuss bleibt unberührt). Empfehlung des Issues: Fragen sammeln, Umsetzung erst bei Aufnahme in ein Profil.
2. **TRP-D2:** Träger-, Kapazitäts- und Passagiertabelle (Frage 1); Zeitpunkt und Bewegungsverbrauch beim Ein-/Aussteigen (Frage 2).
3. **TRP-D3:** Feuerfähigkeit der Passagiere je Transporttyp (Frage 3).
4. **TRP-D4:** Zielbarkeit der Kombination und Ereignisform (`outcomes[]`, DMG-D5; Fragen 4 und 6).
5. **TRP-D5:** Schicksal überlebender Passagiere bei Feuer (Frage 5) und mechanische Passagiere (Frage 7).
6. **TRP-D6:** Eingeschiffte Ziele im generischen Fire und Befehle `Load`/`Unload` im Vertrag (`UNSUPPORTED_COMMAND` im CORE); Bereichskürzel `TRP` und README-Eintrag (Codex).
