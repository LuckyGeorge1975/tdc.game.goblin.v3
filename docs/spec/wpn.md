# SPEC-E · Waffen — Ist-Kandidaten (WPN)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Soll-Zeilen kennzeichnen Aussagen des Auftraggebers aus #20; O.G.R.E.-Zeilen sind nur Vorbild.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #23 (SPEC-E). Pfade und Zeilen beziehen sich auf diesen Stand.
- **Profile und Belegarten:** wie `docs/spec/trn.md` §1 (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, nur Codebeleg). Hier zusätzlich **Datensatz**: die Werte stehen in `assets/unit-art/rules/unit-profiles.catalog-approved.v1.json` (`dataVersion catalog-approved-data-v1`, 26 Einheiten); das ist ein Datenbeleg, kein Testbeleg.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Datei und Zeilen gelesen. Werte werden hier nur wiedergegeben, **nicht** neu festgelegt und nicht aus O.G.R.E. übernommen.
- Verhältnis zu `dmg.md`: Kampftabelle, Würfel und Wirkung `D`/`X` stehen dort; hier nur waffen- und komponentenspezifisch. Querverweise statt Duplikate.
- **Nicht erfasst:** Artillerie-/Spotter-Regeln (`artillery-spotter-rules.js`, `artillery-spotter-v1`), Skimmer-Budget (`skimmer-budget.js`), Sensoren, Engineering-Aktionen, Pilotprofile, Darstellung.

## 1. Kandidaten

### R-WPN-001 · Waffenklassen und Komponenten des Siegebreakers (mkIII)
- **Profil:** LEGACY (`ogre-systems.js`), FULL (Datensatz `definitions.weaponClasses`, `systemDefinitions.mkIII`).
- **Beschreibung:** Vier Waffenklassen mit je eigenem Angriff, Reichweite und **eigener Verteidigung**: Hauptbatterie (1×, Angriff 4, Reichweite 3, Verteidigung 4), Sekundärbatterie (4×, 3/2/3), Raketen (2×, 6/5/3, verbrauchbar), Anti-Personal (8×, 1/1/1, nur gegen Infanterie und Pioniere). Der Datensatz führt jede Waffe als Komponente (`main-1`, `secondary-1`…`secondary-4`, `missiles-1/2`, `antipersonnel-1`…`antipersonnel-8`); der Altcode zählt je Klasse (`count`, `destroyed`, `remaining`). Ein zusätzliches Ziel „Treads“ (R-WPN-003) hat keine Waffenverteidigung.
- **Status:** Ist-Kandidat.
- **Herkunft:** `ogre-systems.js:2-7` (`WEAPONS`), Datensatz `definitions.weaponClasses`, `systemDefinitions.mkIII`.
- **Beleg:** Code und Datensatz gelesen; Werte stimmen im Augenschein überein; keine Tests gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** Der Goblin übernimmt das O.G.R.E.-Muster für Waffen und Treads (DMG-D4). Werte sind nicht Teil der Aussage.
- ****O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel):** §7.13 (Ogre-Waffen und Treads getrennt, Ogre-Zahlen); die Zahlen des Altbestands sind **nicht** aus O.G.R.E. belegt und werden nicht als Soll übernommen.
- **Abweichung Ist ↔ Soll:** keine belegt; das Soll nennt keine Werte.
- **Offen (Soll):** Werte (Waffenzahlen, Angriff, Reichweite, Verteidigung je Klasse) für den Goblin und andere Systemeinheiten (K10, Auftraggeber); ob Waffen einzeln oder je Klasse geführt werden (Vertrag `WeaponDefinition`/`UnitState`).

### R-WPN-002 · Feuerbudget und Waffenwahl (Siegebreaker)
- **Profil:** LEGACY, FULL (Fire-Regel `system-fire-v1`).
- **Beschreibung:** Jede intakte Waffe feuert getrennt. Nicht verbrauchbare Waffen dürfen je Feuerphase so oft feuern, wie intakte Stücke vorhanden sind (`weaponReady = remaining − firedThisPhase`); sie erhalten ihr Budget zu Beginn einer neuen Runde zurück (`resetFireState`). Raketen sind verbrauchbar und werden beim Feuern endgültig aufgebraucht. Ein Ziel ist zulässig, wenn die gewählte Waffe bereit ist, das Ziel lebt, im anderen Team steht, in der **Waffenreichweite** liegt, Sichtlinie besteht und (bei Anti-Personal) das Ziel Infanterie oder Pionier ist. Beim Feuern setzt `attack` den Angriffswert der Einheit auf den Angriff der gewählten Waffe; die Einheit gilt erst als „gefeuert“, wenn keine Waffe mehr bereit ist.
- **Status:** Ist-Kandidat.
- **Herkunft:** `ogre-systems.js:13-15` (`weaponReady`, `recordFire`, `resetFireState`), `siegebreaker-weapons.js:4-7` (`targetAllowed`), `:41-52` (`attack`), `:35` (`resetActionState`).
- **Beleg:** nur Codebeleg.
- **Soll (bestätigt, #20, 08.12.2026):** Einheiten mit mehreren Waffen dürfen alle regelkonform einsetzbaren nutzen; waffen- und einheitsspezifische Grenzen gelten; Waffen dürfen, soweit die Regeln es zulassen, zu einem Angriff zusammengefasst werden (FIR-D3, siehe `fir.md` R-FIR-003/010).
- ****O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel):** §7.05–§7.08 (Zusammenfassen, ein Ziel je Angriff, Ansage vor dem Wurf).
- **Abweichung Ist ↔ Soll:** Der Ist-Pfad löst jede Waffe als eigenen Angriff auf (`combatOutcome` je `attack`); ein Zusammenfassen mehrerer Waffen zu einem Angriff gibt es im Siegebreaker-Pfad nicht.
- **Offen (Soll):** Konkrete Zulassung des Zusammenfassens je Waffe/Einheit (UNT/WPN/Profil), Befehlsform und Budgets (K6); wie Raketenvorrat gezählt und gespeichert wird.

### R-WPN-003 · Komponentenschaden: Waffe zerstören, Treads verlieren
- **Profil:** LEGACY (nur Siegebreaker, Gegnerfeuer), CORE-Probe (`iron-dust-system-probe.mjs`), FULL (`system-fire-v1`).
- **Beschreibung:** Ein Angriff auf eine Systemeinheit trifft **eine** Komponente. Waffenziel: Verhältnis aus Angriff und (Waffenverteidigung + Deckung des Zielfelds) nach der CRT; `D` ohne Wirkung („D OHNE WIRKUNG“), `X` zerstört **ein** Stück der Waffenklasse; ab 5:1 `X`. Treads-Ziel: Verhältnis fest `1-1`; Erfolg auf den Würfelseiten 5 und 6 (im Altcode `roll >= 4` bei Würfen 0…5); der Verlust beträgt den Angriffswert, höchstens die vorhandenen Treads. Treads bestimmen die Bewegung (R-UNT-004). Zerstörungskriterium siehe R-UNT-005.
- **Status:** Ist-Kandidat.
- **Herkunft:** `ogre-runtime.js:22-42` (`resolveSystemAttack`, `describeHit`), `ogre-systems.js:29-40` (`applyHit`), Probe `iron-dust-system-probe.mjs:100-122`, Datensatz `systemDefinitions.mkIII` (`componentD no-effect`, `componentX destroy-one`, `treadHit {ratio 1-1, successfulFaces [5,6], loss attack-up-to-current-treads}`).
- **Beleg:** Code, Probe und Datensatz gelesen; keine Tests gelesen. Die Seiten-Angabe des Datensatzes (5, 6) und `roll >= 4` im Code sind gleichwertig bei Würfen 0…5; bei Würfeln 1…6 (`dmg.md` R-DMG-003, Soll) wäre die Angabe 5–6 maßgeblich.
- **Soll (bestätigt, #20, 08.12.2026):** `D` wirkt nicht auf den Goblin; `X` gegen eine Waffe zerstört sie; Tread-Angriffe erfolgen nach der **bestätigten Sonderregel**; kein generischer Deaktivierungsstatus; X zerstört das angegriffene Ziel (Einheit oder Komponente) (DMG-D4).
- ****O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel):** §7.13.1–§7.13.3 (Ogre-Waffen und Treads), Ogre-Tread-Ziel (Zahlen nicht übernommen).
- **Abweichung Ist ↔ Soll (Waffenziel, Treads):** keine belegt (die RNG-Abweichung steht unten gesondert). **Hinweis:** Das Issue-Material (K10) nennt die Sonderregel „im Projekt nicht dokumentiert“. Der Altbestand dokumentiert sie als Ist (Datensatz `treadHit`: 1:1, Erfolg 5–6, Verlust Angriff bis zu den vorhandenen Treads); ob das die gemeinte „bestätigte Sonderregel“ ist, muss der Auftraggeber bestätigen.
- **Abweichung Ist ↔ bestätigtes Soll (RNG):** Für die ausdrücklich benannten automatischen CRT-Fälle gilt die Auftraggeberwahl aus [#17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603): keine Ziehung bei ≥5:1 → X (ebenso unter 1:2 → kein Effekt, positives A gegen D0 → X). Das Alt-Ist zieht dagegen den Wurf **vor** der automatischen Ergebniswahl (LEGACY `ogre-runtime.js:22-35`, Probe `iron-dust-system-probe.mjs:109-112`, FULL `catalog-specialists-runtime.js:64-69`). Das gilt auch für Komponentenangriffe mit CRT; der automatische Fall wird dort nicht erneut zur Wahl gestellt.
- **Offen (Soll):** Wortlaut/Herkunft der Sonderregel und Auflösung/Reihenfolge des **Tread-Wurfs** (1:1, eigene Würfelabbildung; nicht von den automatischen CRT-Fällen abgedeckt); Tread-Zahl und Werte je Systemeinheit (K10); Ereignisse für Waffen-/Tread-Verlust (DMG-D5, technischer Entwurf).

### R-WPN-004 · Zielkomponente: Wahl und Priorität
- **Profil:** LEGACY (Gegnerfeuer), CORE-Probe, FULL.
- **Beschreibung:** Gegnerfeuer auf einen Siegebreaker wählt ohne Vorgabe die Komponente nach fester Priorität `missiles → main → secondary → treads → antipersonnel` (nur Komponenten mit verbleibenden Stücken; Treads nur im korrigierten Profil `FIELD_TEST_LEGACY_v2` mit `targetPolicyVersion skip-depleted-treads-v1` nur bei positiven Treads). Mit Vorgabe (`targetKey`) wird die gewählte Komponente angegriffen. Der Datensatz nennt für die freie Hexrakete die Priorität `missiles, main, secondary, positive-treads, antipersonnel, tools, bays`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `ogre-systems.js:20-28` (`chooseTarget`, `chooseTargetSkippingDepletedTreads`), `ogre-runtime.js:12-21` (`querySystemTarget`), Datensatz `definitions.missile.hex-missile-v1`.
- **Beleg:** nur Code und Datensatz gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** Die Feuerregeln bestimmen nur zulässige Ziele; die Zielauswahl der KI gehört in einen separaten KI-Auftrag (FIR-D5).
- **Abweichung Ist ↔ Soll:** Die feste Komponentenpriorität ist Altverhalten der KI-Zielwahl, keine Feuerregel.
- **Offen (Soll):** Wie der Spieler Komponenten wählt (Befehlsform), Mehrfachwahl bei kombiniertem Angriff; KI-Priorität im KI-Auftrag.

### R-WPN-005 · Siege Tank: geteiltes Feuer (`siege-tank-fire-budget-v1`)
- **Profil:** FULL und festes Pilotprofil; CORE-Probe; im klassischen Spiel nur ein Angriff (`docs/RULE_MATRIX.md` §3).
- **Beschreibung:** Vier Slots je Feuerphase: zwei Hauptwaffen (je Angriff 3, Reichweite 3), zwei Anti-Personal (je Angriff 1, Reichweite 1, nur Infanterie). Beide Hauptwaffen können gemeinsam (`main-both`, Angriff 6, ein Wurf, kostet beide Slots) auf ein Ziel feuern oder getrennt auf **verschiedene** Ziele. Ein Schuss (auch bei `NE`) verbraucht den Slot und bindet das Hauptziel. Abgelehnt werden u. a. verbrauchter Slot, bereits beschossenes Hauptziel, ungültiges Ziel. Der Zustand wird mit der Zugnummer geführt und zu Beginn des nächsten Zuges zurückgesetzt.
- **Status:** Ist-Kandidat.
- **Herkunft:** `siege-tank-fire-budget.js:1-107` (`WEAPONS`, `resolveSiegeTankFire`, `resetSiegeTankFireBudget`), Datensatz `definitions.fire.siege-tank-fire-budget-v1`.
- **Beleg:** nur Code und Datensatz gelesen; Tests nicht gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** Zusammenfassen von Waffen zu einem Angriff und mehrere Feuerbefehle je Phase sind zulässig, soweit die Regeln es zulassen (FIR-D3).
- **Abweichung Ist ↔ Soll:** keine belegt; der Siege Tank ist das einzige Ist-Beispiel für ein Zusammenfassen (`main-both`).
- **Offen (Soll):** Übernahme in das erste Profil; Befehlsform (K6).

### R-WPN-006 · Strategic Missile Carrier: klassischer Raketenwrapper und FULL-Hexfeuer
- **Profil:** LEGACY klassisch (`strategic-missile.js`) und FULL (`catalog-full-runtime.js`) verhalten sich **verschieden**; der Datensatz `hex-missile-v1` beschreibt die FULL-Absicht.
- **Beschreibung (LEGACY):** Der Träger (`strategicMissile === true`, Munition `missilesRemaining`) feuert in der Feuerphase auf eine **lebende gegnerische Einheit** in Reichweite und Sicht; ein leeres Feld kann den Befehl nicht auslösen. Betroffen sind alle lebenden, nicht eingeschifften Einheiten innerhalb Distanz 1 vom Einschlagfeld (Eigenbeschuss möglich); das Primärziel wird vorsortiert, es erhält Angriff 6, jede andere betroffene Einheit Angriff 3; je Einheit ein `combatOutcome` (`strategic-missile.js:31-45`). Eine Rakete je Szenario.
- **Beschreibung (FULL):** `CatalogHexFire` (`catalog-full-runtime.js:728-765`): jedes gültige Feld im Spielfeld ist zulässig, **auch ohne Zielobjekt** (Reichweite 8, Sichtlinie, Träger `U13`, Munition 1, nicht eingeschifft, Phase `fire`). Die Fußspur ist das Zielfeld plus Nachbarfelder (nach y, dann x geordnet). Vor jeder Wirkung werden die Opfer und bei Systemeinheiten die automatische Komponente eingefroren; Reihenfolge: Zentrum, Nachbarn, Einheitenkennung; Angriff 6 im Zentrum, 3 auf Nachbarfeldern. Danach folgt die Wirkung je Opfer (`areaOutcome`) und erst dann die Siegprüfung. Die Munition wird auch bei leerem Einschlag verbraucht. Die Datensatzfelder `zeroVictimsRngRolls 0`, `rollsPerAboveGroundVictim 1`, `terrainDamage false` entsprechen dieser Absicht; ob die Laufzeit sie vollständig einhält, wurde nicht geprüft.
- **Status:** Ist-Kandidat.
- **Herkunft:** `strategic-missile.js:1-63`; `catalog-full-runtime.js:728-765`; Datensatz `definitions.missile.hex-missile-v1`, `units["strategic-missile-carrier"]` (U13).
- **Beleg:** nur Code und Datensatz gelesen; Tests nicht gelesen.
- **Soll (bestätigt, #20, 08.12.2026):** Kollateraltreffer durch Spillover oder andere Flächenwirkungen richten sich nach den jeweiligen Wirkungsregeln (FIR-D4).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.12 (Spillover trifft auch eigene Einheiten); die Flächenrakete ist eine G.O.B.L.I.N.-Erweiterung des Altbestands, kein Buchbeleg im gelesenen Umfang.
- **Abweichung (Ist):** LEGACY (nur lebende Zielobjekte, Primärziel zuerst) und FULL (freies Hexfeld, geordnete eingefrorene Opferliste) weichen voneinander ab.
- **Offen (Soll):** Aufnahme und Profil der Rakete im ersten Profil; Eigenbeschuss; Wurfreihenfolge und Zählung (C1-RNG), Ereignisse je Opfer (DMG-D5).

## 2. Randfälle

| Randfall | Stand |
|---|---|
| Wiederaufnahme der Waffenwahl bei erschöpfter Waffe | `selectDefaultWeapon` (`siegebreaker-weapons.js:10-17`) wählt die erste bereite Waffe mit Ziel; nur Code |
| `D` gegen Komponente | ohne Wirkung („D OHNE WIRKUNG“), kein Deaktivierungsstatus |
| Anti-Personal gegen Nicht-Infanterie | `targetAllowed` verlangt Infanterie oder Pionier |
| Mehrere Waffen, ein Ziel | Ist: getrennte Angriffe; Soll: Zusammenfassen zulässig (R-WPN-002) |

## 3. Entscheidungen, die Verträge blockieren

1. **WPN-D1:** Waffenwerte des Goblin und der Systemeinheiten; Herkunft/Freigabe (K10).
2. **WPN-D2:** Sonderregel der Treads: Wortlaut bestätigen oder ersetzen.
3. **WPN-D3:** Zusammenfassen mehrerer Waffen und Befehlsform (K6) — gemeinsam mit `fir.md` R-FIR-010.
4. **WPN-D4:** Komponentenmodell im Vertrag (`WeaponDefinition`, `UnitState`) und Ereignisse für Waffen-/Tread-Verlust (DMG-D5).
5. **WPN-D5:** Aufnahme von Siege Tank, Hexrakete und Artillerie in das erste Profil; Artillerie-/Spotter-Regeln noch zu erfassen.
