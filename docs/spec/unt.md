# SPEC-E · Einheiten — Ist-Kandidaten (UNT)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Soll-Zeilen sind als „Soll (bestätigt, #20, …)“ gekennzeichnet; sie sind Aussagen des Auftraggebers, keine Freigabe der Regel. O.G.R.E.-Zeilen sind nur Vorbild.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #23 (SPEC-E). Pfade und Zeilen beziehen sich auf diesen Stand.
- **Profile und Belegarten:** wie `docs/spec/trn.md` §1 (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, nur Codebeleg). Hier zusätzlich **Datensatz**: die Werte stehen in `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json` (`dataVersion catalog-approved-data-v1`, 26 Einheiten); das ist ein Datenbeleg, kein Testbeleg.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Datei und Zeilen gelesen. Werte werden hier nur wiedergegeben, **nicht** neu festgelegt und nicht aus O.G.R.E. übernommen.
- **Nicht erfasst:** Darstellung/Unit Guide, Szenario-Aufstellungen (SCN), Sichtbarkeit/Tarnung (`phantom-stealth-v1`), Engineering-Aktionen, Transport-Details (Issue #24), Trainingsprofile.
- Der Programmcode nennt den Siegebreaker mit der Einheitenkennung `ogre` (z. B. `game.js:35`, `ogre-runtime.js:3`; `assetId goblin-siegebreaker`). Das ist ein Altname, keine Aussage über O.G.R.E.-Regeln.

## 1. Kandidaten

### R-UNT-001 · Einheitendatensatz mit zwei Wertesätzen (Legacy und Ziel)
- **Profil:** LEGACY (liest `legacy`), FULL (liest `target`); Datensatz `catalog-approved-data-v1`, `legacyProfile field-test-atlas-v1`, `targetProfile full-catalog-approved-v1`.
- **Beschreibung:** Jede der 26 Einheiten hat einen Katalogeintrag (`U01`…`U26`) mit zwei getrennten Wertesätzen. `legacy` ist ein Tupel `[HP, Verteidigung, Reichweite, Bewegung, Angriff, Kürzel, Rolle]`; `target` nennt `attack`, `range`, `defense`, `movement` (Liste: erste Bewegung, zweites Element bei Skimmern das Manöverbudget), dazu Modus, Schadensmodell und Feuerregel. Die Gesamtmenge: Goblin Siegebreaker, Skimmer Scout, Rocket Artillery, Infantry Squad, Assault Tank, Recon Tank, Siege Tank, Long-Range Battery, Mobile Siege Gun, Combat Skimmer, Light Skimmer, Skimmer Carrier, Strategic Missile Carrier, Artillery Drone, Amphibious Infantry, Field Engineers, Local Defense, Forge Engineer, Command Hub, Goblin Dreadnaught, Phantom Platform, Infantry Platoon, Command Core, Relay Node, Guard Tank, Raider Skimmer.
- **Status:** Ist-Kandidat.
- **Herkunft:** `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json`; Tabelle `docs/UNIT_RULE_PROFILES.md`; Kurzübersicht `docs/RULE_MATRIX.md` §2–3. **Schlüssel:** Die Schlüssel von `units` sind Asset-Slugs (z. B. `goblin-siegebreaker`); die Katalogkennung (`U01`) steht im Eintrag als `catalogId`. Quellenpfad also `units["goblin-siegebreaker"].target` mit `catalogId: "U01"`, nicht `units.U01`.
- **Zeilen je Einheit (Ist, `target`-Wertesatz; Datenlücken markiert):** Spalten: Asset-Slug · Katalogkennung · Modus · Angriff · Reichweite · Grund-D · Bewegung (erster Wert; bei `gev`-Einheiten mit Zweitbudget `erste/zweite`) · GEV-Zweitbewegung zugelassen (`gevPhaseEligible`) · HP · Feuerregelbezug (`fireRuleRef`; Feuerbudget und Reset siehe `wpn.md`). „squads“ = Trupp-Zahl (R-UNT-003). Systemeinheiten haben keine Gesamtwerte (R-UNT-004).

| Asset-Slug | Kat. | Modus | A | R | D | Bew. | GEV | HP | Feuerregel |
|---|---|---|---|---|---|---|---|---|---|
| `goblin-siegebreaker` | U01 | ogre / `mkIII` | Komponenten | Komponenten | — | Treads-Bänder | nein | — | `system-fire-v1` |
| `skimmer-scout` | U02 | gev | 1 | 3 | 3 | 3/2 | ja | 3 | `single-fire-v1` |
| `rocket-artillery` | U03 | tracked | 3 | 4 | 2 | 2 | nein | 3 | `single-fire-v1` |
| `infantry-squad` | U04 | infantry | squads | 1 | squads | 2 | nein | squads | `single-fire-v1` |
| `assault-tank` | U05 | tracked | 4 | 2 | 3 | 3 | nein | 3 | `single-fire-v1` |
| `recon-tank` | U06 | tracked | 2 | 2 | 2 | 3 | nein | 2 | `single-fire-v1` |
| `siege-tank` | U07 | ogre | 6 | 3 | 5 | 3 | nein | 5 | `siege-tank-fire-budget-v1` |
| `long-range-battery` | U08 | fixed | 6 | 8 | 1 | 0 | nein | 2 | `artillery-spotter-v1` |
| `mobile-siege-gun` | U09 | tracked | 6 | 6 | 2 | 1 | nein | 3 | `artillery-spotter-v1` |
| `combat-skimmer` | U10 | gev | 2 | 2 | 2 | 4/3 | ja | 2 | `single-fire-v1` |
| `light-skimmer` | U11 | gev | 1 | 2 | 1 | 4/3 | ja | 1 | `single-fire-v1` |
| `skimmer-carrier` | U12 | gev | 1 | 2 | 2 | 3/2 | ja | 2 | `single-fire-v1` |
| `strategic-missile-carrier` | U13 | tracked | 6 | 8 | 2 | 1 | nein | 2 | `single-fire-v1` |
| `artillery-drone` | U14 | fixed | 2 | 8 | 1 | 0 | nein | 2 | `single-fire-v1` |
| `amphibious-infantry` | U15 | infantry | squads | 1 | squads | 2 | nein | squads | `single-fire-v1` |
| `field-engineers` | U16 | infantry | 2 | 1 | 2 | 2 | nein | 2 | `single-fire-v1` |
| `local-defense` | U17 | infantry | 1 | 1 | 1 | 2 | nein | 2 | `single-fire-v1` |
| `forge-engineer` | U18 | ogre / `vulcan` | Komponenten | Komponenten | — | Treads-Bänder | nein | — | `system-fire-v1` |
| `command-hub` | U19 | fixed | 0 | 0 | 2 | 0 | nein | 5 | `no-fire-v1` |
| `goblin-dreadnaught` | U20 | ogre / `mkV` | Komponenten | Komponenten | — | Treads-Bänder | nein | — | `system-fire-v1` |
| `phantom-platform` | U21 | ogre / `ninja` | Komponenten | Komponenten | — | Treads-Bänder | nein | — | `system-fire-v1` |
| `infantry-platoon` | U22 | infantry | 1 | 1 | 2 | 2 | nein | 2 | `single-fire-v1` |
| `command-core` | U23 | fixed | 0 | 0 | 5 | 0 | nein | 5 | `no-fire-v1` |
| `relay-node` | U24 | fixed | 0 | 0 | 4 | 0 | nein | 4 | `no-fire-v1` |
| `guard-tank` | U25 | tracked | 1 | 2 | 3 | 1 | nein | 3 | `single-fire-v1` |
| `raider-skimmer` | U26 | gev | 1 | 2 | 2 | 2 | nein | 2 | `single-fire-v1` |

  **Datenlücken/Anmerkungen:** Das Ist liefert diese Werte für alle 26 Einheiten; **nicht vorhanden** sind Typ×Feld-Verteidigung (`ter.md` R-TER-003) und eine Zuordnung zum ersten Profil (Auftraggeber). `U13` trägt zusätzlich `missileRuleRef hex-missile-v1` (R-WPN-006), obwohl `fireRuleRef` `single-fire-v1` lautet. `U07` hat Modus `ogre`, aber `vehicle-crt-v1` (kein Systemmodell). Ein globales Einmalfeuern je Einheit ist **nicht** festgelegt: Feuerbudget und Reset gehören zur jeweiligen Feuerregel (`single-fire-v1`: ein Schuss je Zug; übrige siehe `wpn.md`). Symbolische Infanteriewerte (`squads`) und Systemeinheiten sind getrennt von den acht numerischen Abweichungen zu betrachten.
- **Beleg:** Datensatz gelesen (alle 26 Einträge); die acht Zahlenabweichungen sind zusätzlich durch Codex' JSON-Vergleich bestätigt. Ein Test, der alle Werte prüft, wurde nicht gelesen.
- **Abweichung (Ist, belegt):** Legacy- und Zielwerte unterscheiden sich bei acht Einheiten, ohne dass das als Fehler gekennzeichnet ist: `U03` Rocket Artillery (Angriff 2→3, Verteidigung 3→2, Bewegung 1→2), `U08` Long-Range Battery (Angriff 3→6, Reichweite 6→8, Verteidigung 2→1), `U09` Mobile Siege Gun (Angriff 3→6, Reichweite 4→6, Verteidigung 3→2), `U10` Combat Skimmer und `U11` Light Skimmer (Bewegung 3→4), `U14` Artillery Drone (Reichweite 4→8, Verteidigung 2→1, Bewegung 2→0), `U17` Local Defense (Angriff 2→1, Reichweite 2→1, Verteidigung 2→1, Bewegung 0→2), `U19` Command Hub (Verteidigung 5→2). `docs/RULE_MATRIX.md` §2 (Basiseinheiten) und §3 (Katalog) nennen zudem abweichende Zahlen (Rocket Artillery: §2 HP 3, Bewegung 1, Reichweite 4; §3 Angriff 3, Reichweite 4, Verteidigung 2, Bewegung 2) und weisen auf „Prototypwerte“ bzw. abweichende Katalogwerte hin. Welcher Wertesatz fachlich gilt, ist nicht festgelegt.
- **Soll (bestätigt, #20, 08.12.2026) (DMG-D2):** Die effektive Verteidigung ergibt sich aus Einheitentyp und Feldtyp; fehlende Werte werden als fehlend markiert, **nicht erfunden**; ein fehlender effektiver D-Wert beim Import ist ein Fehler.
- **Offen (Soll):** Welche Einheiten und welcher Wertesatz im ersten Profil gelten (Auftraggeber); ob der Datensatz Quelle der Zahlen oder nur Ist-Beleg ist (Content/CONTENT-1, Vertrag `UnitDefinition`); Herkunft/Freigabe je Wert.

### R-UNT-002 · Einheitenmodi, Schadensmodelle und Gewichte
- **Profil:** FULL (`target`); LEGACY kennt die Modi nur über Einheitenfelder.
- **Beschreibung:** Jede Einheit trägt `mode` (`tracked`, `gev`, `infantry`, `fixed`, `ogre`), `movementKind` (`single-budget`, `phase-budgets`, `tread-thresholds`), `damageModel` (`vehicle-crt-v1`, `infantry-strength-v1`, `infantry-fixed-crt-v1`, `system-components-v1`), `repairClass` (`vehicle`, `infantry`, `structure`), `fireRuleRef` und `forceBudgetWeight` (0,5 für Recon Tank und Light Skimmer, 2 für Long-Range Battery und Mobile Siege Gun, sonst 1; Bedeutung des Gewichts nicht gelesen). Schadensmodelle: `vehicle-crt-v1`: D deaktiviert, zweites D zerstört, X zerstört; `infantry-fixed-crt-v1`: D verliert einen HP, X zerstört; `system-components-v1`: keine Gesamt-HP (siehe R-UNT-004).
- **Status:** Ist-Kandidat.
- **Herkunft:** `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json` (`units[<slug>].target`, `definitions.damage`).
- **Beleg:** Datensatz gelesen; keine Tests gelesen.
- **Soll (bestätigt, #20, 08.12.2026) (DMG-D4):** Nicht-Infanterie: D deaktiviert, weiteres D während der Deaktivierung zerstört. Infanterie: D reduziert die Trupps, kein Deaktivierungsstatus. Der Goblin verwendet das Komponentenmuster (R-UNT-004), keinen generischen Deaktivierungsstatus.
- **Abweichung Ist ↔ Soll:** `infantry-fixed-crt-v1` (Infanterieeinheiten mit festen HP: Infantry Platoon, Field Engineers, Local Defense) und `infantry-strength-v1` (Trupps) stehen im Ist nebeneinander; das Soll nennt nur „Infanterie: D reduziert die Trupps“.
- **Offen (Soll):** Zuordnung der Einheiten zu den Modellen im ersten Profil; Bedeutung von `forceBudgetWeight`; ob beide Infanteriemodelle im Soll bestehen.

### R-UNT-003 · Infanterie-Stärke (Trupps)
- **Profil:** FULL (`infantry-strength-v1`); ATLAS-Anfangswert 2.
- **Beschreibung:** Infantry Squad und Amphibious Infantry haben 1…3 Trupps; HP, Angriff und Verteidigung entsprechen der aktuellen Trupp-Zahl; `D` verliert einen Trupp, `X` zerstört das Zähler-Objekt; Aufteilen und Zusammenführen gibt es nicht; ein Schuss je Zähler und Feuerphase. Anfangswert verlangt der Szenariowert.
- **Status:** Ist-Kandidat.
- **Herkunft:** `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json` (`definitions.strength`).
- **Beleg:** Datensatz gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** Infanterie: D reduziert die Trupps (DMG-D4).
- ****O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel):** Infanterie ist in O.G.R.E. an Squad-Marker gebunden; Zahlen nicht übernommen.
- **Offen (Soll):** Verhältnis zu den festen-HP-Infanterieeinheiten (R-UNT-002); Transportkosten (Issue #24).

### R-UNT-004 · Systemeinheiten (Siegebreaker, Dreadnaught, Phantom, Forge Engineer)
- **Profil:** LEGACY (nur Siegebreaker, Einheitenkennung `ogre`: `ogre-runtime.js`), FULL (alle vier); CORE kennt nur Probemodule (`iron-dust-system-probe.mjs`).
- **Beschreibung:** Vier Einheiten besitzen statt Gesamt-HP ein Komponentenmodell: `U01` Goblin Siegebreaker (`mkIII`, 45 Treads; 1 Hauptbatterie, 4 Sekundär, 2 Raketen, 8 Anti-Personal), `U20` Goblin Dreadnaught (`mkV`, 60 Treads; 2/6/6/12), `U21` Phantom Platform (`ninja`, 30 Treads; 1/2/0/4; Tarnung), `U18` Forge Engineer (`vulcan`, 45 Treads; 0/0/0/2; Engineering, Drohnen). Die Bewegung folgt den Treads in drei Bändern (mkIII/vulcan: 31–45 → 3, 16–30 → 2, 1–15 → 1, 0 → 0; mkV: 41–60/21–40/1–20; ninja: 21–30/11–20/1–10). Komponenten und Wirkung stehen in `wpn.md`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json` (`systemDefinitions`; `units["goblin-siegebreaker"]` (U01), `forge-engineer` (U18), `goblin-dreadnaught` (U20), `phantom-platform` (U21)); `ogre-systems.js:2-16` (mkIII, `movementForTreads`), `ogre-runtime.js:2-10`.
- **Beleg:** Datensatz und Code gelesen; keine Tests gelesen. Dass die Datensatzwerte mit dem Code von `ogre-systems.js` für mkIII übereinstimmen, ist ein Augenscheinvergleich (Waffenzahlen, 45 Treads, Bänder 31/16).
- **Soll (bestätigt, #20, 08.12.2026) (DMG-D4):** Der Goblin hat Waffen und Treads statt generischem Deaktivierungsstatus; Einzelheiten siehe `wpn.md`.
- **Abweichung:** Der Altcode nennt den Siegebreaker `ogre` und liest die Zahlen für mkIII aus `ogre-systems.js` statt aus dem Datensatz (nur FULL liest den Datensatz).
- **Offen (Soll):** Welche Systemeinheiten im ersten Profil liegen (Auftraggeber); Behandlung von Dreadnaught/Phantom/Forge Engineer.

### R-UNT-005 · Zerstörungskriterium der Systemeinheit (Legacy/Probe und FULL getrennt)
- **Profil:** LEGACY und CORE-Probe (Zustand `ogreSystems`), FULL/Spezialisten (Zustand `catalogSystems`). **Nicht gleichzusetzen.**
- **Beschreibung (LEGACY/Probe):** Der Siegebreaker gilt als zerstört (`hp = 0`), wenn alle Treads verloren sind **und** alle Waffen `remaining <= 0` sind: `isHelpless` (`ogre-systems.js:41`), `syncUnit` setzt dann `unit.hp = 0` (`ogre-runtime.js:6-10`); die Probe ebenso (`iron-dust-system-probe.mjs`, `helpless`). Es gibt nur die Waffenklassen (kein Werkzeug, keine Drohnenschächte).
- **Beschreibung (FULL):** Der Zustand `catalogSystems` führt Treads und Komponenten (`kind`: `weapon`, `tool`, `drone-bay`) als Slots mit `destroyed`/`spent`. `catalogIsHelpless` (`ogre-systems.js:145-153`) ist wahr, wenn `treads === 0` und jede Komponente entweder ein Drohnenschacht ist (zählt **nicht**) oder zerstört bzw. verbraucht ist. Das Systemleben liegt in einem eigenen Feld: `sync` setzt `unit.alive = !catalogIsHelpless(...)` (`catalog-specialists-runtime.js:13-16`); die DTO-Sicht gibt `hp` nur als 1 oder 0 aus (`dtoHp`, `:13`). Ein Forge Engineer ist also bei Treads 0 und allen Waffen weg noch **nicht** zerstört, solange ein intaktes Werkzeug (`tool`) vorhanden ist; intakte Drohnenschächte allein erhalten die Plattform nicht.
- **Status:** Ist-Kandidat.
- **Herkunft:** siehe Beschreibung; Datensatz `systemDefinitions.*.destroyedWhen` (`{treads: 0, allUsableModulesGone: true}`; „verwendbare Module“ ist dort nicht ausgeführt).
- **Beleg:** Code und Datensatz gelesen; keine Tests gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** X zerstört das angegriffene Ziel (Einheit bzw. Komponente); „X setzt Gesamt-HP jeder Einheit auf 0“ ist keine universelle Regel (DMG-D4). Ein **Zerstörungskriterium** der Systemeinheit ist damit **nicht** bestätigt.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.13 (Ogre; Waffen und Treads getrennt). Das Kriterium wird nicht als G.O.B.L.I.N.-Regel eingetragen.
- **Abweichung (Ist):** LEGACY und FULL unterscheiden sich in Zustandsform und Kriterium (Waffenklassen allein gegenüber Waffen **und** Werkzeugen, Drohnenschächte ausgenommen, getrenntes `alive` statt `hp`). Das Soll nennt kein Kriterium.
- **Offen (Soll):** Zerstörungskriterium und Zustandsform im Vertrag (K10, `UnitState`), Verhältnis zu `obj.md` (R-OBJ-002/003).

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Strukturen (Command Core/Hub, Relay Node) | Datensatz: Angriff 0, `repairClass structure`, HP 5/5/4; Legacy- und Zielwerte weichen nur bei `U19` ab (Verteidigung 5→2) |
| Halbe Einheiten (Recon Tank, Light Skimmer) | `halfUnit`, Gewicht 0,5; Bedeutung nicht gelesen |
| Skimmer-Bewegung `[Bewegung, Manöver]` | Datensatz; Bewegungsbudgets in `skimmer-budget.js` (nicht im Einzelnen gelesen) |
| Stationäre Einheiten | `mode fixed`, Bewegung 0 (Long-Range Battery, Artillery Drone, Strukturen) |

## 3. Entscheidungen, die Verträge blockieren

1. **UNT-D1:** Einheitenmenge des ersten Profils und gültiger Wertesatz (Legacy oder Ziel je Einheit).
2. **UNT-D2:** Datenquelle der Zahlen (Datensatz, Matrix, `content/rules`).
3. **UNT-D3:** Schadensmodelle je Einheit; Systemeinheiten im ersten Profil; Zerstörungskriterium (K10).
4. **UNT-D4:** Infanteriemodell (Trupps oder feste HP).
