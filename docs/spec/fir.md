# SPEC-C · Feuer (direkter Grundschuss) — Ist-Kandidaten (FIR)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“ und kein Eintrag ist eine Soll-Regel.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #15. Basis dieses Branches: `main` @ `48432c0`.
- **Umfang:** nur der **direkte Grundschuss** (Befehl `Fire`, klassisch `attack`/`enemyFire`). Trefferauflösung, Kampftabelle, Würfel und Schadensfolgen stehen in [`dmg.md`](dmg.md). Sichtlinie: [`los.md`](los.md); Deckung: [`ter.md`](ter.md) (R-TER-003); Phasen/Erholung: [`trn.md`](trn.md); Sieg nach dem Schuss: [`obj.md`](obj.md).
- **Profile und Belegarten:** wie [`mov.md`](mov.md) (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, T-MOD, nur Codebeleg). Eigene einmalige Quellproben sind als solche gekennzeichnet und nicht Teil der Alttestsuite.
- **Testpfade:** Alttests liegen im Altrepo unter `tests/`, Kernmodule unter `src/core/`.
- Es wurden die Alttests **nicht ausgeführt**; „Beleg“ heißt: Testdatei und Zeilen gelesen. Ausnahme: die ausdrücklich genannte eigene Quellprobe (§4).
- **Nicht zu einer Regel geglättet:** Der CORE-Pfad (`game-core.mjs`, reine Zustandsfunktion mit Befehlsprüfung) und der klassische Pfad (`game.js` mit überlagernden Wrappern) sind getrennte Kandidaten.

## 1. Profilzuordnung der Feuerarten

| Feuerart | Profil | Stand in diesem Dokument |
|---|---|---|
| `Fire` (Grundschuss, Angriffswert = `damage` der Einheit) | CORE `core-v1`…`core-v4` (Standard-, Terrain-, Supercover-Profil) | **erfasst** (R-FIR-001…006) |
| klassisches `attack` / `enemyFire` | LEGACY `FIELD_TEST_LEGACY_v1` | **erfasst** (R-FIR-007, 008), mit Vorbehalt Wrapper-Kette |
| `FireWeapon` (Waffenliste, Siege-Tank-Budget) | CORE-Probe v6 und Einheiten mit Waffenliste | **nicht erfasst** (R-FIR-009) |
| `FireArtillery` (Beobachter, Modi) | CORE-Probe v7 | **nicht erfasst** |
| `Fire` im Probe-Profil v5 (GEV nur Bewegung) | CORE-Probe v5 | wird mit `UNSUPPORTED_COMMAND` abgelehnt, siehe R-FIR-009 |
| Lenkflugkörper, Siegebreaker-Waffen, Ogre-Systemtreffer, Katalogfeuer, Pilot-Wrapper, Trainingsmodus | LEGACY-Wrapper / FULL | **nicht erfasst** |

## 2. Kandidaten

### R-FIR-001 · Befehl `Fire`: Prüfreihenfolge und Ablehnungsgründe (CORE)
- **Profil:** CORE (Profile v1–v4).
- **Beschreibung:** `Fire` mit Schütze und Ziel wird in dieser Reihenfolge geprüft; der erste Fehler lehnt ab: (1) Profilvertrag/Regelschnappschuss; (2) Befehlsart je Profil (`UNSUPPORTED_COMMAND`); (3) Spielende (`GAME_ENDED`); (4) aktives Team (`NOT_ACTIVE_TEAM`); (5) Schütze existiert (`UNIT_NOT_FOUND`), gehört zum Team (`UNIT_NOT_OWNED`), lebt (`UNIT_DESTROYED`), ist nicht deaktiviert (`UNIT_DISABLED`), nicht eingeschifft (`UNIT_EMBARKED`); (6) Phase ist `fire` (`WRONG_PHASE`); (7) Schütze hat nicht bereits gefeuert (`ACTION_SPENT`); (8) Ziel existiert, lebt und gehört zum anderen Team (`INVALID_TARGET`); (9) Ziel in Reichweite und Sicht (`TARGET_NOT_ATTACKABLE`).
- **Status:** Ist-Kandidat.
- **Herkunft:** `src/core/game-core.mjs:113-157` (`preflight`, `validateActor` 95-103) und `:236-241` (Fire-Prüfung), @ `ce3f599`.
- **Beleg:** T-CORE `core-phase.test.mjs:140-143` (nicht angreifbares Ziel → `TARGET_NOT_ATTACKABLE`, RNG unverändert); `core-actions.test.mjs:12-34` (`queryCommand` und `dispatch` stimmen bei einzelnen `Fire`-Fällen überein, darunter Schuss auf die eigene Einheit und Schütze ohne Ziel; der exakte Fehlercode je Fall wurde nicht ausgelesen) und `:48,59` (`WRONG_PHASE`, `ACTION_SPENT` in der **Abfrage** `queryActions`). Direkte `Fire`-Dispatch-Tests für `ACTION_SPENT`, `UNIT_DISABLED`, `UNIT_DESTROYED` und `NOT_ACTIVE_TEAM` wurden **nicht** gefunden: `core-game.test.mjs:24` und `core-phase.test.mjs:146-` prüfen diese Gründe nur für `Move` (`core-game.test.mjs:33-39` für `Move`/`Load`). Alle übrigen Gründe nur Codebeleg.
- **Abweichung:** Die Reihenfolge ist Implementierungsdetail; sie bestimmt, welcher Grund bei mehreren Fehlern gemeldet wird.
- **Offen (Soll):** Ist die Fehlerreihenfolge Teil des Vertrags oder genügt ein Fehlercode-Satz? Welche Codes sind stabile Vertragsnamen? — FIR-D1.

### R-FIR-002 · Reichweite und Sicht als Voraussetzung (CORE)
- **Profil:** CORE.
- **Beschreibung:** Ein Ziel ist angreifbar, wenn die Hexdistanz Schütze→Ziel höchstens gleich der Reichweite des Schützen ist **und** Sichtlinie besteht (Modell je Profil, siehe `los.md`). Es gibt keine Mindestreichweite; Reichweite 0 erlaubt kein Ziel. Die Prüfung ist für beide Teams gleich.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:240` (`hexDistance(unit,target) > unit.range || !hasLineOfSight(...)`).
- **Beleg:** T-CORE `core-phase.test.mjs:133-145` (Reichweite, Sicht und legales Feuer sind getrennte Mengen); `core-actions.test.mjs:76-89` (Query und Dispatch stimmen bei blockierter Sicht überein). Das Fehlen einer Mindestreichweite ist nur Codebeleg (kein Test dazu gelesen).
- **Offen (Soll):** Mindestreichweite ja/nein, Distanzmaß. — FIR-D2.

### R-FIR-003 · Ein Schuss je Einheit und Feuerphase; Phasenbindung (CORE)
- **Profil:** CORE.
- **Beschreibung:** Feuer ist nur in der Phase `fire` des aktiven Teams möglich. Nach einem Schuss ist das Feuer der Einheit verbraucht (`fired = true`) bis zum Rücksetzen beim Wechsel zum nächsten Zug des Teams (TRN). Es gibt keine Bedingung an Bewegung oder Reihenfolge innerhalb der Feuerphase; eine Einheit, die sich bewegt hat, darf feuern (nur Codebeleg: kein `moved`-Test in der Fire-Prüfung).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:236-237,398-401` (`attacker.fired = true`).
- **Beleg:** T-CORE `core-phase.test.mjs:82-101` (Rücksetzen von `fired` beim Spielerstart des nächsten Zuges, Zeilen 92-93) und `core-actions.test.mjs:59` (Abfrage meldet nach dem Schuss `ACTION_SPENT`). Der Verbrauch im Dispatch ist nur Codebeleg.
- **Offen (Soll):** Ein Schuss je Einheit und Runde als Basisregel? Feuern nach Bewegung? — FIR-D3.

### R-FIR-004 · Zielwahl: nur Feindeinheiten, deaktivierte Ziele zulässig (CORE)
- **Profil:** CORE.
- **Beschreibung:** Ziel muss existieren, `hp > 0` haben und zum **anderen** Team gehören. Das Feuer auf eigene Einheiten ist im Grundschuss ausgeschlossen. Ein deaktiviertes Ziel bleibt zulässig (die Prüfung enthält keinen Deaktivierungstest). Eingeschiffte Ziele werden von der Fire-Prüfung nicht ausgeschlossen; weil `Load`/`Unload` im CORE ohnehin `UNSUPPORTED_COMMAND` sind (`game-core.mjs:151`), ist dieser Fall im CORE nicht erreichbar (Lücke nur für Szenarien mit vorbelegtem `embarkedOn`, nicht geprüft).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:238-239`, `:151`.
- **Beleg:** T-CORE `core-phase.test.mjs:120-131` (ein bereits deaktiviertes Fahrzeug wird erneut getroffen und zerstört; das setzt ein zulässiges Ziel voraus, siehe R-DMG-006). Rest nur Codebeleg.
- **Offen (Soll):** Dürfen deaktivierte Ziele beschossen werden? Eingeschiffte Ziele? — FIR-D4.

### R-FIR-005 · Abfrage und Ausführung stimmen überein (CORE)
- **Profil:** CORE.
- **Beschreibung:** Die Menge der in der Abfrage gebotenen Ziele (`fire.targetIds`) ist identisch mit `attackableTargets` aus `queryAreas`. Gibt es keines, nennt die Abfrage `NO_ATTACKABLE_TARGET`; außerhalb der Feuerphase `WRONG_PHASE`; nach dem Schuss `ACTION_SPENT`. Bei erfolgreicher Vorprüfung wird jedes angebotene Ziel von `dispatch` akzeptiert (nur Codebeleg, s. u.).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs` `queryActions`/`queryAreas` (Zeilen ca. 250-330, nicht vollständig gelesen).
- **Beleg:** T-CORE `core-actions.test.mjs:37-62` (`WRONG_PHASE`, `NO_ATTACKABLE_TARGET`, `targetIds == attackableTargets`, `ACTION_SPENT`) und `:12-34` (einzelne Abfrage-/Dispatch-Vergleiche). Eine Prüfung, dass **jedes** angebotene Feuerziel akzeptiert wird, wurde nicht gefunden (`core-phase.test.mjs:146-` tut das nur für Bewegungsziele). **Einschränkung:** Die Gleichheit gilt nur bei erfolgreicher Vorprüfung. Nach Spielende leert `queryActions` die `targetIds` (`GAME_ENDED`, `game-core.mjs:330-331`), `queryAreas.attackableTargets` berücksichtigt den Spielendestatus nicht; andere eigene Schützen können nach einem siegbringenden Schuss also noch `attackableTargets` haben, obwohl kein Befehl mehr zulässig ist.
- **Offen (Soll):** Gehört die Abfrage (`QueryAsync`, `contracts.md` §5) mit exakt dieser Gründe-Struktur in den Vertrag? — FIR-D1.

### R-FIR-006 · Eigener Grundschuss löst Sieg-/Niederlagenprüfung aus (CORE)
- **Profil:** CORE.
- **Beschreibung:** Nach jedem Schuss wird die Siegprüfung ausgeführt (Prüfzeitpunkt). Die Bedingungen stehen in `obj.md` (R-OBJ-001…003); sie werden hier bewusst nicht verkürzt wiedergegeben (u. a. zählen alle lebenden Spielereinheiten, und das Spiel endet erst, wenn kein feindlicher Kern mehr lebt).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:430` (`updateVictory`).
- **Beleg:** T-CORE `core-game.test.mjs:26-30` (letzter Befehl: `GameEnded`, Sieger `player`).
- **Offen (Soll):** siehe OBJ-D*.

### R-FIR-007 · Klassischer Grundschuss des Spielers (`attack`)
- **Profil:** LEGACY `FIELD_TEST_LEGACY_v1` (Wrapper-Kette beachten, siehe §3).
- **Beschreibung:** In der klassischen Variante prüft der zuletzt auf `attack` gesetzte Grundwrapper in dieser Reihenfolge: (1) Schütze deaktiviert → Meldung „IST DEAKTIVIERT“, kein Schuss; (2) Ziel im Team `enemy` und keine Sichtlinie → „SICHTLINIE BLOCKIERT“; (3) Spielerschütze: nicht in Phase `fire` oder bereits `fired` → Meldung. Dann: `acted = true`, bei Spielerschütze `fired = true`, Auflösung über `combatOutcome` (DMG), Protokolleintrag mit Ergebnis und Verhältnis, anschließend Siegprüfung und gegebenenfalls Phasenautomatik. Eine Reichweiten- oder Teamprüfung des Ziels erfolgt **in dieser Funktion nicht**; sie liegt in der Zielauswahl der Bedienung (dort nicht gelesen) — **unbelegt**.
- **Status:** Ist-Kandidat.
- **Herkunft:** `combat-feedback.js:56-75` (`attack`), @ `ce3f599`; überlagert `game.js:284/540`.
- **Beleg:** nur Codebeleg. Kein Alttest für diesen Pfad gelesen.
- **Abweichung:** Anders als CORE existiert hier kein Fehlercode, nur Meldungen; Reihenfolge und Umfang der Prüfungen weichen ab (Teamprüfung und Reichweite fehlen in der Funktion, Sichtprüfung nur für Zielteam `enemy`).
- **Offen (Soll):** Gehört die klassische Ablehnungsreihenfolge zum Soll, oder gilt die CORE-Reihenfolge? — FIR-D1.

### R-FIR-008 · Klassisches Gegnerfeuer (`enemyFire`): Zielwahl nächstes Ziel
- **Profil:** LEGACY `FIELD_TEST_LEGACY_v1`.
- **Beschreibung:** Ein Gegner feuert nur, wenn er lebt und nicht deaktiviert ist. Kandidaten sind lebende Spielereinheiten, die nicht eingeschifft sind und in Reichweite (`dist ≤ range`) **und** Sicht stehen. Ohne Wahlfunktion (`choose`) wird das **nächste** Ziel (kleinste Distanz) beschossen; bei Gleichstand gilt die Reihenfolge der Einheitenliste nach stabiler Sortierung (Annahme, nicht geprüft). Mit Wahlfunktion kann die KI unter den erreichbaren Zielen wählen (`LegacyEnemyFire`-Befehl); bei nicht erreichbarem Ziel `ENEMY_FIRE_CHOICE_UNAVAILABLE`. Der Gegner setzt kein `fired`. Der Ogre-Systemzweig (Systemtreffer) ist **nicht erfasst**.
- **Status:** Ist-Kandidat.
- **Herkunft:** `combat-feedback.js:77-110` (`resolveEnemyFire`, `enemyFire`).
- **Beleg:** nur Codebeleg.
- **Offen (Soll):** Zielwahl des Gegners (nächstes Ziel / Bewertung) gehört zur KI-Spezifikation (AI), nicht zu FIR; Soll in KI-Auftrag klären. — FIR-D5.

### R-FIR-009 · Nicht erfasste Feuerarten und ihre Ablehnung im CORE
- **Profil:** CORE-Probeprofile v5/v6/v7 und Einheiten mit Waffenliste.
- **Beschreibung:** `Fire` wird mit `UNSUPPORTED_COMMAND` abgelehnt, wenn das Profil das Siege-Tank-Probe (v6) oder Artillerie-/Beobachter-Probe (v7) ist oder der Schütze eine Waffenliste hat; im Profil v5 (GEV nur Bewegung) lehnt der Kern `Fire` ebenfalls ab. Umgekehrt ist `FireWeapon` ohne Waffenliste/Probe und `FireArtillery` ausser v7 `UNSUPPORTED_COMMAND`. Inhalte von `FireWeapon` und `FireArtillery` sind **nicht** Teil dieses Auftrags.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:140-149`.
- **Beleg:** nur Codebeleg. Ob und welche Probe-Tests (`tests/core-iron-dust-*`) die Ablehnung prüfen, wurde nicht gelesen.
- **Offen (Soll):** Welche Feuerarten gehören in die erste spielbare Fassung? — Folgeauftrag WPN.

## 3. Vorbehalt Wrapper-Kette (LEGACY)

`attack` und `enemyFire` werden im Altspiel von mehreren später geladenen Skripten umhüllt. Im Quellcode gefundene Überschreibungen: `combat-feedback.js:56,95` (Grundwrapper), `ogre-runtime.js:58` (`enemyFire`), `siegebreaker-weapons.js:41` (greift nur, wenn die Einheit einen Waffenzustand hat, sonst Weitergabe), `strategic-missile.js:31` (nur Träger), `legacy-presentation.js:86-101` (Darstellung; ruft die Basis genau einmal), `catalog-base-runtime.js:100,102,103,109`, `catalog-specialists-runtime.js:64,81,217`, `catalog-full-runtime.js:928`, `artillery-pilot-runtime.js:76`, `siege-pilot-runtime.js:73`, `training-runtime.js:117`. Zusätzlich speichert `command-history.js:109-122` (geladen über `index.html:295`) im geladenen LEGACY-Pfad die Spielerwürfe: Nach Rückgängig und erneutem Schuss wird derselbe Wurf aus dem Cache wiederverwendet (kein neuer Zufallsaufruf; nur bei Spielerphase und ohne Missionsquelle des Vollkatalogs), mit Cursor-Rücksetzung; Einzelheiten zum Phasenabschluss nicht gelesen. Die Wiederholbarkeit ergibt sich dort also nicht allein aus `Math.random` (siehe `dmg.md` R-DMG-003). Welche davon im Profil `FIELD_TEST_LEGACY_v1` tatsächlich greifen (`active()`-Bedingungen), wurde **nicht** je Wrapper bestätigt; die Beschreibungen R-FIR-007/008 gelten für den Grundwrapper, wenn kein Spezialwrapper greift.

## 4. Randfälle

| Fall | Ergebnis | Beleg |
|---|---|---|
| Zweiter Schuss derselben Einheit in der Feuerphase | `ACTION_SPENT` (Abfrage belegt: `core-actions.test.mjs:59`; Dispatch nur Code `game-core.mjs:237`) | Abfrage T-CORE, Dispatch nur Code |
| Ziel außer Sicht, aber in Reichweite | `TARGET_NOT_ATTACKABLE`, RNG unverändert | T-CORE `core-phase.test.mjs:140-143` |
| Schütze deaktiviert | `UNIT_DISABLED` | Code `game-core.mjs:100` (Test nur für `Move`) |
| Eigene Einheit als Ziel | `INVALID_TARGET` | Code `game-core.mjs:239` |
| Ziel schon zerstört | `INVALID_TARGET` | Code `game-core.mjs:239` |
| Ziel deaktiviert | zulässig | Code (kein Test gelesen) |
| `Fire` bei Einheit mit Waffenliste | `UNSUPPORTED_COMMAND` | Code `game-core.mjs:142` |
| `Fire` außerhalb Feuerphase | `WRONG_PHASE` | T-CORE `core-actions.test.mjs:48` |
| Abgelehnter Befehl | Zustand und RNG unverändert | T-CORE `core-phase.test.mjs:140-143` (`Fire`), `:146-` (nur `Move`) |
| Klassisch: Ziel eigenes Team | nicht in `attack` geprüft | unbelegt |

## 5. Vertragsblockierende Entscheidungen (Auftraggeber)

- **FIR-D1:** Befehls- und Fehlervertrag für `Fire` (Codes, Reihenfolge, Abfragestruktur). Blockiert CONTRACT (`docs/contracts.md` §3, §5).
- **FIR-D2:** Reichweite: Distanzmaß, Mindestreichweite.
- **FIR-D3:** Ein Schuss je Einheit und Phase; Feuern nach Bewegung.
- **FIR-D4:** Zulässige Ziele (deaktiviert, eingeschifft, Verbündete).
- **FIR-D5:** Zielwahl des Gegners (an AI-Auftrag).

## 6. Bewusst nicht erfasst

Lenkflugkörper (Streuschaden, Verbündete), Siegebreaker-Waffen und Kettenschaden, Ogre-Systemtreffer, Artillerie mit Beobachter, Katalog-/Spezialistenfeuer, Piloten- und FULL-Pfade, Trainingsmodus mit eigenem RNG, Passagier-Folgen (siehe `dmg.md`), Sichtbarkeit/Tarnung (VIS). Sie sind Folgeaufträge (WPN/VIS/WRK/UNT).
