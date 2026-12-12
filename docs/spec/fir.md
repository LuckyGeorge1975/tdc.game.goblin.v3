# SPEC-C · Feuer (direkter Grundschuss) — Ist-Kandidaten (FIR)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Seit SPEC-C2 (Issue #21) tragen Kandidaten zusätzlich die vom Auftraggeber in #20 am 08.12.2026 bestätigten **Soll-Aussagen** (FIR-D1…D5) mit O.G.R.E.-Vorbild und Abweichung zum Ist; sie sind keine freigegebenen Regeln. Nicht bestätigte Punkte bleiben „Offen“. Seit C1-DRAFT-7 enthalten die Kandidaten zusätzlich „Soll (gewählt, Auftraggeber, …)“-Zeilen mit Link auf den #17-Einzelbeleg (DP-04, DP-07d, DP-12a–d, DP-12i; Nachführung: Issue #37, SPEC-H2); Ist-Text, Herkunft und Beleg bleiben unverändert; auch diese Soll-Zeilen sind nicht „freigegeben“.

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
| `FireWeapon` (Waffenliste, Siege-Tank-Budget) | CORE-Probe v6 und Einheiten mit Waffenliste | **nicht erfasst** (R-FIR-009; Soll: `wpn.md` R-WPN-002/005) |
| `FireArtillery` (Beobachter, Modi) | CORE-Probe v7 | **nicht erfasst** (Soll: `wpn.md` R-WPN-007) |
| `Fire` im Probe-Profil v5 (GEV nur Bewegung) | CORE-Probe v5 | wird mit `UNSUPPORTED_COMMAND` abgelehnt, siehe R-FIR-009 |
| Lenkflugkörper, Siegebreaker-Waffen, Ogre-Systemtreffer, Katalogfeuer, Pilot-Wrapper, Trainingsmodus | LEGACY-Wrapper / FULL | **nicht erfasst** |

## 2. Kandidaten

> **Stand der Offen-Zeilen (DOC-SYNC-2, 12.12.2026):** Zeilen, die als „technisch“, „Vertrag“ oder „C1-OPEN-08“ markiert sind, haben inzwischen einen technischen Kandidaten in [contracts.md](../contracts.md) und [contract-baseline.md](../contract-baseline.md) (main `79eef1d`); die unabhängigen Teilreviews (REV-A/B/C, C1-CODE, G-01/G-02) sind dort im Abschnitt [C1-BASE](../contract-baseline.md#abnahmevorlage-und-verbleibende-gates-c1-base) belegt. Das sind Kandidaten: weder eine Auftraggeber-Wirewahl noch ein Baselinebeschluss (G-04 steht aus) noch ein Implementierungsnachweis. Ältere `Offen (Soll)`-Zeilen können historisch sein; ob eine Frage noch offen ist, ist nach dem verlinkten Beschluss bzw. dem gewählten Profilumfang auszuwerten (Beschlüsse: [decisions.md](../decisions.md); außerhalb des gewählten Umfangs liegende Erweiterungen sind zurückgestellt, nicht Teil der Baseline).

### R-FIR-001 · Befehl `Fire`: Prüfreihenfolge und Ablehnungsgründe (CORE)
- **Profil:** CORE (Profile v1–v4).
- **Beschreibung:** `Fire` mit Schütze und Ziel wird in dieser Reihenfolge geprüft; der erste Fehler lehnt ab: (1) Profilvertrag/Regelschnappschuss; (2) Befehlsart je Profil (`UNSUPPORTED_COMMAND`); (3) Spielende (`GAME_ENDED`); (4) aktives Team (`NOT_ACTIVE_TEAM`); (5) Schütze existiert (`UNIT_NOT_FOUND`), gehört zum Team (`UNIT_NOT_OWNED`), lebt (`UNIT_DESTROYED`), ist nicht deaktiviert (`UNIT_DISABLED`), nicht eingeschifft (`UNIT_EMBARKED`); (6) Phase ist `fire` (`WRONG_PHASE`); (7) Schütze hat nicht bereits gefeuert (`ACTION_SPENT`); (8) Ziel existiert, lebt und gehört zum anderen Team (`INVALID_TARGET`); (9) Ziel in Reichweite und Sicht (`TARGET_NOT_ATTACKABLE`).
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `src/core/game-core.mjs:113-157` (`preflight`, `validateActor` 95-103) und `:236-241` (Fire-Prüfung), @ `ce3f599`.
- **Beleg:** T-CORE `core-phase.test.mjs:140-143` (nicht angreifbares Ziel → `TARGET_NOT_ATTACKABLE`, RNG unverändert); `core-actions.test.mjs:12-34` (`queryCommand` und `dispatch` stimmen bei einzelnen `Fire`-Fällen überein, darunter Schuss auf die eigene Einheit und Schütze ohne Ziel; der exakte Fehlercode je Fall wurde nicht ausgelesen) und `:48,59` (`WRONG_PHASE`, `ACTION_SPENT` in der **Abfrage** `queryActions`). Direkte `Fire`-Dispatch-Tests für `ACTION_SPENT`, `UNIT_DISABLED`, `UNIT_DESTROYED` und `NOT_ACTIVE_TEAM` wurden **nicht** gefunden: `core-game.test.mjs:24` und `core-phase.test.mjs:146-` prüfen diese Gründe nur für `Move` (`core-game.test.mjs:33-39` für `Move`/`Load`). Alle übrigen Gründe nur Codebeleg.
- **Abweichung:** Die Reihenfolge ist Implementierungsdetail; sie bestimmt, welcher Grund bei mehreren Fehlern gemeldet wird.
- **Soll (bestätigt, #20, 08.12.2026):** Fehlercodes sind stabil und maschinenlesbar. Die Prüf- und Rückgabereihenfolge ist **kein** Vertrag. Eine Zulässigkeitsabfrage ist ein eigener Query-Vertrag, getrennt vom Fire-Auftrag. `Fire` prüft bei der Ausführung erneut anhand des aktuellen Zustands (FIR-D1).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): kein Beleg (Softwarevertrag, keine Spielregel).
- **Abweichung Ist ↔ Soll:** Die Ist-Reihenfolge (s. o.) ist damit nur Implementierungsdetail; Tests dürfen sie nicht als Vertrag fixieren. Einzelne Ist-Fehlercodes sind weiterhin belegt.
- **Offen (Soll):** Bei mehreren zutreffenden Gründen: ein Code mit Priorität, eine Liste oder beliebig? (`contracts.md` §3 kennt genau einen Code je `Rejection`.) Gehören abgelehnte Befehle ins Replay? Welche Codes sind die stabilen Vertragsnamen? — FIR-D1 (Rest, K7). **Nachführung 12.12.2026 (DOC-SYNC-2):** Die Mehrfachgrund-Auswahl ist als Kandidat C1-CODE ausgearbeitet und unabhängig geprüft ([PR #55-Review](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/55#issuecomment-7622248623)): genau ein Primärcode nach öffentlicher Rangfolge der 18 Codes mit Referenzabhängigkeiten, die Implementierungsreihenfolge bleibt frei (FIR-D1). Abgelehnte Befehle gehören nicht in den Record (nur Receipt; G-02 Pfad 5). Stabile Namen sind die Katalogwerte `RuleFailureCode`. Kandidat; Baselinebeschluss G-04 offen.

### R-FIR-002 · Reichweite und Sicht als Voraussetzung (CORE)
- **Profil:** CORE.
- **Beschreibung:** Ein Ziel ist angreifbar, wenn die Hexdistanz Schütze→Ziel höchstens gleich der Reichweite des Schützen ist **und** Sichtlinie besteht (Modell je Profil, siehe `los.md`). Es gibt keine Mindestreichweite. Die Prüfung ist für beide Teams gleich. Reichweite 0 wird **nicht** gesondert behandelt: Der Dispatcher prüft nur `Distanz > Reichweite`; ein Ziel im selben Feld (Distanz 0) wird daher von `Fire` akzeptiert (siehe Abweichung).
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game-core.mjs:240` (`hexDistance(unit,target) > unit.range || !hasLineOfSight(...)`).
- **Beleg:** T-CORE `core-phase.test.mjs:133-145` (Reichweite, Sicht und legales Feuer sind getrennte Mengen); `core-actions.test.mjs:76-89` (Query und Dispatch stimmen bei blockierter Sicht überein). Das Fehlen einer Mindestreichweite ist nur Codebeleg (kein Test dazu gelesen).
- **Soll (bestätigt, #20, 08.12.2026):** Reichweite wird in Hexschritten gemessen; keine zusätzliche Mindestreichweite. Bei Reichweite 0 gibt es unter den derzeitigen Belegungs- und Zielregeln kein gegnerisches Ziel im selben Feld; das ist keine zusätzliche Feuerregel. Bei späterer Zulassung gemischten Stackings ist diese Annahme neu zu prüfen (FIR-D2).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.02 (Reichweite = maximale Hexzahl); eine Mindestreichweite ist in der PDF nicht gefunden. Einschränkung der Annahme: Gegner im selben Feld entstehen bei O.G.R.E. auch durch Ramm, Überrennen und Absitzen (§6.01.2, §6.08.1, §5.02.1), nicht nur durch Stacking. **Sichtlinie:** §7.02 nennt für Angriffe keine Sichtbeschränkung (Ausnahme Laser, §12.02).
- **Abweichung Ist ↔ Soll (Reichweite 0, eigene Quellcode-Probe, Codex-Befund A3):** Die Soll-Annahme „bei Reichweite 0 gibt es kein Ziel im selben Feld“ ist im Ist **nicht** durchgesetzt: `createGame` lehnt gleiche Koordinaten verschiedener Einheiten nicht ab; `Fire` akzeptiert Distanz 0 (der Dispatcher prüft nur `dist > range`); `queryAreas` schließt Distanz 0 aus der Zielmenge aus, `queryActions` meldet dann `NO_ATTACKABLE_TARGET`, `queryCommand(Fire)` meldet dennoch `available: true`. Das ist eine Ist-Abweichung (Query ≠ Dispatch), getrennt von der Frage K9 (Ramm/Überrennen/Absitzen); sie ist **kein** Soll.
- **Abweichung Ist ↔ Soll (Sicht):** Die Ist-Prüfung verlangt Sichtlinie (s. o.). Die bestätigte Aussage trennt LoS nur vom effektiven D-Wert (DMG-D2) und entscheidet nicht, ob LoS Feuervoraussetzung bleibt.
- **Soll (bestätigt, Auftraggeber, in [#17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603) von Codex wiedergegeben, 08.12.2026):** Direktes Feuer braucht weiterhin freie Sichtlinie, auch im offenen Informationsprofil (bewusste GOBLIN-Erweiterung gegenüber O.G.R.E.). K5 ist damit entschieden; Ist und Soll stimmen hier überein. Der konkrete LoS-Algorithmus ist nicht entschieden (LOS-D1, Rest).
- **Offen (Soll):** Gilt die Annahme zu Reichweite 0 auch bei Ramm/Überrennen/Absitzen? — K9. **Nachführung 12.12.2026 (DOC-SYNC-2, Codex-Review):** für das gewählte Profil erledigt – gewähltes Rammen endet vor dem Gegnerfeld (K9 entfällt durch die Endposition vor dem Ziel, siehe trn.md); nicht gewähltes Überrennen und Szenarien mit gemischter Gegnerbelegung sind Erweiterungsumfang, zurückgestellt.

### R-FIR-003 · Ein Schuss je Einheit und Feuerphase; Phasenbindung (CORE)
- **Profil:** CORE.
- **Beschreibung:** Feuer ist nur in der Phase `fire` des aktiven Teams möglich. Nach einem Schuss ist das Feuer der Einheit verbraucht (`fired = true`) bis zum Rücksetzen beim Wechsel zum nächsten Zug des Teams (TRN). Es gibt keine Bedingung an Bewegung oder Reihenfolge innerhalb der Feuerphase; eine Einheit, die sich bewegt hat, darf feuern (nur Codebeleg: kein `moved`-Test in der Fire-Prüfung).
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game-core.mjs:236-237,398-401` (`attacker.fired = true`).
- **Beleg:** T-CORE `core-phase.test.mjs:82-101` (Rücksetzen von `fired` beim Spielerstart des nächsten Zuges, Zeilen 92-93) und `core-actions.test.mjs:59` (Abfrage meldet nach dem Schuss `ACTION_SPENT`). Der Verbrauch im Dispatch ist nur Codebeleg.
- **Soll (bestätigt, #20, 08.12.2026):** Eine Einheit darf nach ihrer Bewegung in der Feuerphase angreifen, sofern Status und die für sie geltenden Regeln es erlauben. Mehrere Feuerbefehle je Phase sind zulässig. Eine Einheit mit mehreren Waffen darf alle regelkonform einsetzbaren Waffen nutzen; waffen- und einheitsspezifische Grenzen gelten weiter. Status-, Gelände-, Transport- und Munitionsregeln können Feuer verhindern oder einschränken. KI-Zielauswahl gehört nicht zu den Feuerregeln (FIR-D3). Kombinierter Angriff: R-FIR-010.
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §4.01/§4.02 (Feuerphase nach Bewegung, jede Einheit feuert höchstens einmal je Zug), §7.05 (jede Einheit bzw. Waffe wendet ihre Stärke einmal je Zug an), §7.01 (kein Feuer nach der GEV-Zweitbewegung).
- **Abweichung Ist ↔ Soll:** Das Ist-`Fire` kennt genau einen Schützen mit genau einem Ziel und höchstens einen Schuss je Einheit und Phase (`fired`). „Mehrere Feuerbefehle je Phase“ ist mit dem Ist vereinbar, solange sie von verschiedenen Einheiten bzw. Waffen stammen; mehrere Waffen einer Einheit setzen eine andere Befehlsform voraus (Probe-Profile v6/v7 sind nicht erfasst).
- **Soll (gewählt, Auftraggeber, [DP-04a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554343898)):** Gewöhnliche Single-Fire-Einheit: **ein Schuss je eigener Aktivierung** mit vollem Angriffswert; Infanterie-Zähler: ein Schuss mit voller aktueller Stärke (kein Aufteilen); System mit mehreren Waffen: **jede intakte, bereite wiederverwendbare Waffe einmal** je eigener Aktivierung; verbrauchbare Rakete einmal, danach dauerhaft verbraucht; Geschossen wird in der Feuerphase; wiederverwendbare Waffen erhalten das Feuerrecht mit Beginn der nächsten eigenen Aktivierung zurück. Ein **angenommener** Schuss verbraucht das Feuerrecht (und Munition) auch bei NE (auch beim automatischen NE ohne Wurf); ein **unzulässiger** Angriff ändert weder Ressourcen noch RNG; eine Waffe mit **A0** liefert keinen Beitrag (auch nicht gegen D0). Die Einmal-Grenze je Einheit/Waffe ist damit entschieden (Dieselbe Waffe feuert nicht zweimal in einer Aktivierung).
- **Abweichung Ist ↔ Soll:** Das Ist zählt je **Zug** (`fired`), das Soll je **eigener Aktivierung**; mehrere Waffen einer Einheit setzen eine andere Befehlsform voraus (Probe-Profile v6/v7 sind nicht erfasst).
- **Offen (Soll):** Befehlsform für mehrere Waffen und kombinierte Angriffe — K6 (technisch, Codex). **Nachführung 12.12.2026 (DOC-SYNC-2):** Kandidat: `Command.Attack{contributions (Ordered), target}` und `Query.ValidateAttack` (DP-04/B-30; `contracts.md` §3a/§12), im benannten Umfang unabhängig geprüft (REV-C, G-02 Pfad 2).

### R-FIR-004 · Zielwahl: nur Feindeinheiten, deaktivierte Ziele zulässig (CORE)
- **Profil:** CORE.
- **Beschreibung:** Ziel muss existieren, `hp > 0` haben und zum **anderen** Team gehören. Das Feuer auf eigene Einheiten ist im Grundschuss ausgeschlossen. Ein deaktiviertes Ziel bleibt zulässig (die Prüfung enthält keinen Deaktivierungstest). Eingeschiffte Ziele: `Load`/`Unload` sind im CORE `UNSUPPORTED_COMMAND` (`game-core.mjs:151`), aber `createGame` akzeptiert vorbelegtes `embarkedOn`. Der Fall ist damit **erreichbar**: `queryAreas`/`queryActions` filtern Passagiere aus den angebotenen Zielen, `queryCommand(Fire)` und `dispatch` akzeptieren sie dagegen (Query ≠ Dispatch). Codex-Probe (Seed 1): Schütze (0,0) Reichweite 2, Passagier und Träger bei (1,0) → angeboten nur der Träger, direktes `Fire` auf den Passagier ergibt `ShotResolved` NE, Wurf 0.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game-core.mjs:238-239`, `:151`; Abfragefilter in `queryAreas`/`queryActions`; eigene Quellcode-Probe und Codex-Probe (Seed 1), nicht Teil der Testsuite.
- **Beleg:** T-CORE `core-phase.test.mjs:120-131` (ein bereits deaktiviertes Fahrzeug wird erneut getroffen und zerstört; das setzt ein zulässiges Ziel voraus, siehe R-DMG-006). Rest nur Codebeleg.
- **Soll (bestätigt, #20, 08.12.2026):** Deaktivierte gegnerische Einheiten bleiben direkt beschießbare Ziele. Eigene Einheiten sind keine zulässigen direkten Ziele; mögliche Kollateraltreffer durch Spillover oder andere Flächenwirkungen richten sich nach den jeweiligen Wirkungsregeln. Transportierte Einheiten sind nicht pauschal immun; für Angriffe auf Transporter und Passagiere gilt grundsätzlich das O.G.R.E.-Muster (Fahrzeug-Passagier-Kombination, Schaden nach Transportregeln). Transportdetails gehören in den Transportkatalog und werden nicht ohne Beleg verallgemeinert (FIR-D4).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): §7.03 (deaktivierte Einheiten verteidigen weiter), §7.11 (zweites D zerstört), §7.12/§7.12.2 (Spillover trifft auch eigene Einheiten, nur bei Stacking), §5.11.2 (Fahrzeug und Passagiere: ein Wurf, getrennte Quoten).
- **Abweichung Ist ↔ Soll:** Der Ist-CORE schließt eingeschiffte Ziele im Dispatch nicht aus, die Abfrage filtert sie aber (Ist-Abweichung Query ↔ Dispatch, Codex-Befund A2). Das bestätigte Soll („nicht pauschal immun“) ist damit offen; welche Seite gilt, ist Teil des Transportkatalogs (#24).
- **Soll (gewählt, Auftraggeber, [DP-07d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557081504)):** Ein Träger samt Ladung (z. B. U12) ist als **Kombination** das angegriffene Ziel; **eingeschiffte Mitfahrer sind keine separat wählbaren Direktziele**; Anti-Personal kann Infanterie an Bord weder separat noch über das unzulässige Trägerziel beschießen; bei U18 Forge bleibt die konkrete Komponente oder Treads wählbar (geladene Drohnen werden als Mitfahrer mitausgewertet). Einzelheiten: `trp.md` R-TRP-005.
- **Soll (gewählt, Auftraggeber, [DP-12c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581750255) / [DP-12d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581896758)):** Flächenfeuer (U13) trifft eigene Einheiten (Eigenbeschuss ja, einschließlich des Schützen); Kollateral/Flächenwirkung folgt den Flächenregeln (`wpn.md` R-WPN-006).
- **Abweichung Ist ↔ Soll:** Der Ist-CORE lässt eingeschiffte Ziele im Dispatch zu (Query filtert sie): im Soll sind sie **nicht** direkt zielbar; das Ist ist damit in diesem Punkt **nicht** das Soll (Ist-Abweichung Query ↔ Dispatch ist technisch zu bereinigen).
- **Offen (Soll):** weitere Transportdetails: `trp.md`; Folgen für die Wirkung: `dmg.md` R-DMG-010.

### R-FIR-005 · Abfrage und Ausführung stimmen überein (CORE)
- **Profil:** CORE.
- **Beschreibung:** Es sind vier Ebenen zu trennen (gepinnt `hex.mjs:81-108`): (a) die geometrische Vorschau (`fireRange`, `lineOfSight`); (b) `queryAreas.attackableTargets`: bereits aktions- und profilgefilterte Zielmenge (Profil, Feuerphase, aktive Seite, `fired`, `disabled`, Ziel nicht eingeschifft; nur der Spielendestatus fehlt); (c) `queryActions` (`fire.targetIds`): Angebot mit konkreter Vorprüfung und Fehlerpriorität; (d) die konkrete Befehlsprüfung (`queryCommand`/`dispatch`). Gleichheit gilt nur für den jeweils bezeichneten Bereich (bei erfolgreicher Vorprüfung (c) = (b)); die Abfrage ist aber **keine** vollständige Vorhersage von (d) (Abweichungen: Spielende, Reichweite 0, eingeschiffte Ziele; s. R-FIR-002/004). Gibt es keines, nennt die Abfrage `NO_ATTACKABLE_TARGET`; außerhalb der Feuerphase `WRONG_PHASE`; nach dem Schuss `ACTION_SPENT`. Ob jedes angebotene Ziel von `dispatch` akzeptiert wird, ist nicht durch Tests belegt (nur Codebeleg).
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `game-core.mjs` `queryActions`/`queryAreas` (Zeilen ca. 250-330, nicht vollständig gelesen).
- **Beleg:** T-CORE `core-actions.test.mjs:37-62` (`WRONG_PHASE`, `NO_ATTACKABLE_TARGET`, `targetIds == attackableTargets`, `ACTION_SPENT`) und `:12-34` (einzelne Abfrage-/Dispatch-Vergleiche). Eine Prüfung, dass **jedes** angebotene Feuerziel akzeptiert wird, wurde nicht gefunden (`core-phase.test.mjs:146-` tut das nur für Bewegungsziele). **Einschränkung:** Die Gleichheit gilt nur bei erfolgreicher Vorprüfung. Nach Spielende leert `queryActions` die `targetIds` (`GAME_ENDED`, `game-core.mjs:330-331`), `queryAreas.attackableTargets` berücksichtigt den Spielendestatus nicht; andere eigene Schützen können nach einem siegbringenden Schuss also noch `attackableTargets` haben, obwohl kein Befehl mehr zulässig ist.
- **Soll (bestätigt, #20, 08.12.2026):** Die Zulässigkeitsabfrage ist ein eigener Query-Vertrag, getrennt vom Fire-Auftrag. `Fire` prüft die Zulässigkeit bei der Ausführung erneut; eine vorherige Abfrage garantiert nicht, dass die Aktion später noch zulässig ist (FIR-D1).
- **O.G.R.E.-Vorbild** (Rules 6.2, nur Vorbild/Beleg, keine G.O.B.L.I.N.-Regel): kein Beleg (Softwarevertrag).
- **Abweichung Ist ↔ Soll:** Die bestätigte Aussage betrifft die **spätere** Annahme (keine Reservierung, keine Zukunftszusage). Der Vertragsentwurf (`contracts.md` §5) verlangt dagegen korrekte, sitzgefilterte Aussagen zur ausgewiesenen StateVersion: Konsistenz für denselben maßgeblichen Zustand ist nicht ausgeschlossen. Die Ist-Unterschiede (Spielende; Reichweite 0: Query bietet kein Ziel, `Fire` akzeptiert es; eingeschiffte Ziele: Query filtert, `Fire` akzeptiert) sind **Ist-Abweichungen**, nicht vom Soll gedeckte Ausnahmen; ob sie behoben oder als Soll festgeschrieben werden, ist offen.
- **Offen (Soll):** Struktur der Abfrageergebnisse und Fehlergründe im Vertrag (`contracts.md` §5, `QueryAsync`). — FIR-D1 (Rest). **Nachführung 12.12.2026 (DOC-SYNC-2):** Kandidat: `QueryResult` mit `AttackLegality`/`MovementLegality`/`Rejection` und die Fehlerauswahl C1-CODE; G-02 Pfade 2–3 sind belegt, die P3-Nachträge aus C1-REV-D sind in [PR #60](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/60) integriert ([Delta-Review](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/60#issuecomment-7626629252)).

### R-FIR-006 · Eigener Grundschuss löst Sieg-/Niederlagenprüfung aus (CORE)
- **Profil:** CORE.
- **Beschreibung:** Nach jedem Schuss wird die Siegprüfung ausgeführt (Prüfzeitpunkt). Die Bedingungen stehen in `obj.md` (R-OBJ-001…003); sie werden hier bewusst nicht verkürzt wiedergegeben (u. a. zählen alle lebenden Spielereinheiten, und das Spiel endet erst, wenn kein feindlicher Kern mehr lebt).
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:430` (`updateVictory`).
- **Beleg:** T-CORE `core-game.test.mjs:26-30` (letzter Befehl: `GameEnded`, Sieger `player`).
- **Offen (Soll):** siehe OBJ-D*.

### R-FIR-007 · Klassischer Grundschuss des Spielers (`attack`)
- **Profil:** LEGACY `FIELD_TEST_LEGACY_v1` (Wrapper-Kette beachten, siehe §3).
- **Beschreibung:** In der klassischen Variante prüft der zuletzt auf `attack` gesetzte Grundwrapper in dieser Reihenfolge: (1) Schütze deaktiviert → Meldung „IST DEAKTIVIERT“, kein Schuss; (2) Ziel im Team `enemy` und keine Sichtlinie → „SICHTLINIE BLOCKIERT“; (3) Spielerschütze: nicht in Phase `fire` oder bereits `fired` → Meldung. Dann: `acted = true`, bei Spielerschütze `fired = true`, Auflösung über `combatOutcome` (DMG), Protokolleintrag mit Ergebnis und Verhältnis, anschließend Siegprüfung und gegebenenfalls Phasenautomatik. Eine Reichweiten- oder Teamprüfung des Ziels erfolgt **in dieser Funktion nicht**. Sie liegt in der Zielauswahl der Bedienung: `weaponTargetAllowed` (`game.js:249`) ruft `canSelectedWeaponTarget` (mehrfach überschrieben, siehe §3). Im Standardpfad UI v2 prüft der Adapter `query(command)` vor `handleHex` (`ui-v2.js:322-325`, Rückgabe der Query bei `:284`); im nativen Fallback prüft `handleUnitClick`/`handleHex` (`game.js:277`) vor dem Aufruf von `attack`. Die Zielfreigabe im klassischen Pfad ist unten als Tabelle belegt (Quellcodelesung, kein Test).
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `combat-feedback.js:56-75` (`attack`), @ `ce3f599`; überlagert `game.js:284/540`.
- **Beleg:** nur Codebeleg. Kein Alttest für diesen Pfad gelesen.
- **Abweichung:** Anders als CORE existiert hier kein Fehlercode, nur Meldungen; Reihenfolge und Umfang der Prüfungen weichen ab (Teamprüfung und Reichweite fehlen in der Funktion, Sichtprüfung nur für Zielteam `enemy`).
- **Soll (bestätigt, #20, 08.12.2026):** Die Prüfreihenfolge ist kein Vertrag (FIR-D1); damit ist die klassische Ablehnungsreihenfolge kein Soll.
- **Offen (Soll):** Welche Ablehnungsgründe des klassischen Pfades im Soll bestehen bleiben, entscheidet der Auftraggeber mit dem Fehlercode-Satz. — FIR-D1 (Rest). **Nachführung 12.12.2026 (DOC-SYNC-2):** Der Fehlercode-Satz liegt als Kandidat vor (18 Codes, C1-CODE). Der Satz ist technisch ausgearbeitet und geprüft (Kandidat bis G-04); offen ist nur die persönliche Annahme der technischen Vertragsbaseline in #56, kein neuer fachlicher Fehlercode-Satz und keine Rückkehr zu klassischen Altpfaden.

### R-FIR-008 · Klassisches Gegnerfeuer (`enemyFire`): Zielwahl nächstes Ziel
- **Profil:** LEGACY `FIELD_TEST_LEGACY_v1`.
- **Beschreibung:** Ein Gegner feuert nur, wenn er lebt und nicht deaktiviert ist. Kandidaten sind lebende Spielereinheiten, die nicht eingeschifft sind und in Reichweite (`dist ≤ range`) **und** Sicht stehen. Ohne Wahlfunktion (`choose`) wird das **nächste** Ziel (kleinste Distanz) beschossen; bei Gleichstand gilt die Reihenfolge der Einheitenliste nach stabiler Sortierung (Annahme, nicht geprüft). Mit Wahlfunktion kann die KI unter den erreichbaren Zielen wählen (`LegacyEnemyFire`-Befehl); bei nicht erreichbarem Ziel `ENEMY_FIRE_CHOICE_UNAVAILABLE`. Der Gegner setzt kein `fired`. Der Ogre-Systemzweig (Systemtreffer) ist **nicht erfasst**.
- **Status:** Ist-Kandidat. Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); die Regel ist nicht freigegeben.
- **Herkunft:** `combat-feedback.js:77-110` (`resolveEnemyFire`, `enemyFire`).
- **Beleg:** nur Codebeleg.
- **Soll (bestätigt, #20, 08.12.2026):** Die Feuerregeln bestimmen nur zulässige Ziele. Die Zielauswahl der KI gehört in einen separaten KI-Auftrag. Es gibt keine feste Grundregel „immer das nächste Ziel“ (FIR-D5).
- **Abweichung Ist ↔ Soll:** Die Ist-Zielwahl „nächstes Ziel“ ist damit Altverhalten der KI, keine Feuerregel.
- **Offen (Soll):** KI-Zielwahl — künftiger KI-Auftrag.

### R-FIR-009 · Nicht erfasste Feuerarten und ihre Ablehnung im CORE
- **Profil:** CORE-Probeprofile v5/v6/v7 und Einheiten mit Waffenliste.
- **Beschreibung:** `Fire` wird mit `UNSUPPORTED_COMMAND` abgelehnt, wenn das Profil das Siege-Tank-Probe (v6) oder Artillerie-/Beobachter-Probe (v7) ist oder der Schütze eine Waffenliste hat; im Profil v5 (GEV nur Bewegung) lehnt der Kern `Fire` ebenfalls ab. Umgekehrt ist `FireWeapon` ohne Waffenliste/Probe und `FireArtillery` ausser v7 `UNSUPPORTED_COMMAND`. Inhalte von `FireWeapon` und `FireArtillery` sind **nicht** Teil dieses Auftrags.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:140-149`.
- **Beleg:** nur Codebeleg. Ob und welche Probe-Tests (`tests/core-iron-dust-*`) die Ablehnung prüfen, wurde nicht gelesen.
- **Soll (gewählt, Auftraggeber, [DP-12a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581460986) / [DP-12d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581896758) / [DP-12c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581750255)):** Als Feuerarten sind gewählt: Direktfeuer, **Indirektfeuer mit Beobachter** (U08/U09, `wpn.md` R-WPN-007), **Flächenrakete U13** (`wpn.md` R-WPN-006), kombinierte Angriffe (R-FIR-010).
- **Offen (Soll):** Zuordnung der Feuerarten zu Profilen und Befehlsformen — Vertrag/Codex.

### R-FIR-010 · Kombinierter Angriff (Soll-Aussage, ohne Ist)
- **Profil:** noch keinem Profil zugeordnet (Soll).
- **Beschreibung:** Angriffe dürfen, soweit die Regeln es zulassen, mehrere Waffen (bzw. Einheiten) zu **einem** Angriff zusammenfassen. Ein zusammengefasster Angriff wird als ein Angriff aufgelöst (ein Kampfverhältnis aus der Summe der Angriffsstärken, DMG-D1). Waffen- und einheitsspezifische Grenzen sowie Status-, Gelände-, Transport- und Munitionsregeln gelten weiter. Die Bedingung „soweit die Regeln es zulassen“ ist bei der Vertragsableitung zu erhalten: Welche konkreten Einheiten/Waffen gemeinsam teilnehmen dürfen, ist eine Profil-/UNT-/WPN-Frage.
- **Status:** Soll-Aussage bestätigt (Auftraggeber, #20, 08.12.2026); kein Ist-Kandidat, nicht freigegeben.
- **Herkunft:** Auftraggeber (#20, FIR-D3). O.G.R.E.-Vorbild (Rules 6.2, nur Vorbild): §7.06 (beliebig viele Einheiten/Waffen zusammenfassen, außer gegen Ogre-Treads), §7.07 (ein Ziel je Angriff), §7.08 (Ansage vor dem Wurf), §7.10 (Stärken addiert, ein Wurf).
- **Beleg:** keiner im Ist. CORE-`Fire` kennt nur den Angriffswert `damage` einer Einheit (`game-core.mjs:406-410`).
- **Abweichung:** Das Ist besitzt keinen kombinierten Angriff (siehe R-FIR-003).
- **Soll (gewählt, Auftraggeber, [DP-04b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555225049)):** Mehrere eigene Einheiten bzw. Waffen dürfen gegen **dasselbe konkrete Ziel** (eine Einheit oder eine bestimmte Systemkomponente) zusammenwirken: A-Werte der zulässigen Beiträge werden addiert, **ein gemeinsamer logischer W6**, sofern das Ergebnis nicht automatisch feststeht. Jede Waffe ist einzeln bereit, in Reichweite, mit Sicht und innerhalb ihrer Zielbeschränkung (Anti-Personal nur Infanterie, auch als Beitrag). **Alle Beiträge werden vor der Wirkung gemeinsam geprüft**; kein Nachschieben nach bekanntem Ergebnis. **Treads ausgenommen** (getrennte Würfe je Waffe, [DP-03a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553112979)); Flächen-/Beobachterfeuer ist kein automatischer Direktfeuerbeitrag; U07: Hauptwaffen A3/A3 zusammen A6 oder getrennt gegen zwei verschiedene normale Ziele (Tread-Ausnahme: derselbe Goblin zulässig).
- **Soll (gewählt, Auftraggeber, [DP-12i](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584904596)):** **Direkte und indirekte Beiträge gegen dasselbe Ziel sind gemeinsam zulässig** (jeder Beitrag mit eigener Reichweite, eigenem Feuerrecht und eigener Sicht bzw. gültigem Beobachter); Flächenraketen ausgeschlossen. Keine Pflichtkombination, keine nachträgliche Kombination schon ausgeführter Schüsse.
- **Soll (gewählt, Auftraggeber, [DP-12b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581615303)):** **Optionaler Bedienablauf:** Einzelangriffe bleiben Standard; gemeinsamer Angriff wird gezielt vorbereitet (Ziel wählen, zusätzliche Einheiten/Waffen auswählen, ausdrücklich gemeinsam feuern); zulässige Beiträge hervorgehoben, Übersicht mit Beiträgen, Gesamtangriff, Zielverteidigung und Verhältnis; die Zusammenstellung ist vorübergehend, verbraucht nichts und kann ohne Verbrauch abgebrochen werden (aktive Spieluhr läuft weiter); die gesamte Auswahl wird vor Ausführung erneut geprüft, ein inzwischen unzulässiger Beitrag führt zur **Korrektur der Auswahl**, nicht zu stillschweigend abgeschwächtem Angriff. Die KI muss keinen sichtbaren UI-Modus durchlaufen. Die Bildschirmgestaltung bleibt ein späteres UI-Arbeitspaket.
- **Abweichung:** Das Ist besitzt keinen kombinierten Angriff (siehe R-FIR-003); alle Soll-Zeilen sind neu gegenüber dem Ist.
- **Offen (Soll):** Befehlsform (Angreiferliste) und Reihenfolge der Auflösung, atomare Auflösung — K6, CONTRACT-1; teilbare Angriffe von Infanterie/Sternchen-Einheiten nach O.G.R.E. §7.07.1/§7.02 sind **nicht** als G.O.B.L.I.N.-Regel gewählt (Infanterie-Zähler schießt mit voller aktueller Stärke, kein Aufteilen, DP-04a). **Nachführung 12.12.2026 (DOC-SYNC-2):** Kandidat: `Command.Attack{contributions (Ordered), target}` und `Query.ValidateAttack` (DP-04/B-30; `contracts.md` §3a/§12), im benannten Umfang unabhängig geprüft (REV-C, G-02 Pfad 2).

## 3. Vorbehalt Wrapper-Kette (LEGACY)

`attack` und `enemyFire` werden im Altspiel von mehreren später geladenen Skripten umhüllt (Ladereihenfolge `index.html:265-297`: `game.js`, `ogre-runtime`, `combat-feedback`, `siegebreaker-weapons`, `strategic-missile`, `siege-pilot-runtime`, `artillery-pilot-runtime`, `catalog-base-runtime`, `catalog-specialists-runtime`, `catalog-full-runtime`, dann `legacy-presentation.js:294`, zuletzt `command-history.js:295`; später geladene Wrapper umschließen frühere, der Würfelcache umschließt also den Darstellungswrapper). Je Profil `FIELD_TEST_LEGACY_v1` (eigene Quellcodelesung, `active()`-Gates):

| Wrapper | Zeile | Greift im LEGACY-Profil? |
|---|---|---|
| `combat-feedback.js` (`attack`, `enemyFire`) | 56, 95 | ja (Grundwrapper) |
| `ogre-runtime.js` (`enemyFire`) | 58 | **nicht wirksam:** `combat-feedback.js:95` (später geladen, `index.html:266-267`) ersetzt `enemyFire` vollständig, ohne den Vorgänger aufzurufen; Systemangriffe laufen über dessen Zweig `target.ogreSystems` (`:78`) und den exportierten Auflöser |
| `siegebreaker-weapons.js` (`attack`) | 41 | Weitergabe, wenn `unit.ogreSystems` fehlt |
| `strategic-missile.js` (`attack`) | 31 | nur Träger mit `strategicMissile === true` |
| `siege-pilot-/artillery-pilot-runtime.js` | 73 / 76 | nur ihre Szenarien/Einheiten |
| `catalog-base-runtime.js` | 100-109 | `active()` ist für dieses Profil falsch |
| `catalog-specialists-runtime.js` | 64, 81, 217 | `active()` verlangt `CATALOG_SPECIALISTS_v1`/Vollprofil |
| `catalog-full-runtime.js` | 928 | nur Vollprofil |
| `training-runtime.js` | 90, 117 | nur Trainingsmodus |
| `legacy-presentation.js` | 86-101 | immer; erfasst Ergebnis, ruft Basis genau einmal |
| `command-history.js` (`combatOutcome`) | 109-122 | immer (siehe Cache) |

Damit gilt für `FIELD_TEST_LEGACY_v1` in der Regel der Grundwrapper; Sonderfälle (Ogre-Einheit, Träger, Piloten) sind **nicht** erfasst. Die Spalte „Greift“ beruht auf Quellcodelesung der Gates, nicht auf Tests.

**Würfel-Cache (`command-history.js`):** `combatOutcome` ersetzt `Math.random` im Spielerzug (nicht bei Vollprofil-Missionszufall, `:109-113`) durch einen Cache `phaseRolls` mit Cursor `phaseRollCursor` (`:6`, `:114-115`). Der Befehlssnapshot speichert `rollCursor` (`:30`), Rückgängig stellt den Cursor wieder her (`:94`); der erneute Schuss nutzt daher denselben Wurf. `clearPhaseCommands` leert Cache und Cursor (`:16-23`) und wird über `commitPhaseBefore` (`:157-166`) vor `setTurnPhase`, `enemyTurn` und `finish` aufgerufen. Die Wiederholbarkeit beruht dort also nicht allein auf `Math.random` (siehe `dmg.md` R-DMG-003, R-DMG-011).

**Zielfreigabe im klassischen Pfad (Spielerschuss, Quellcodelesung, `FIELD_TEST_LEGACY_v1`):** `attack` prüft Reichweite und Zielteam nicht selbst; sie liegen vor dem Aufruf. Es gibt zwei Bedienpfade, die nicht geglättet werden dürfen.

*Standardpfad: UI v2.* Aktiv, wenn der URL-Parameter `ui` fehlt oder `v2` ist und kein Bootprofilfehler vorliegt (`ui-v2.js:1-3`), auch über einer Legacy-Session. Kette:

| Stufe | Beleg | Wirkung |
|---|---|---|
| Klickabfang | `ui-v2.js:2037-2042` | Capture-Listener auf der Karte verhindert den nativen Klick (`stopImmediatePropagation`) und ruft `chooseHex` auf (`:1043`); Taste F/L wird abgefangen (`:2085-2088`) |
| Zielwahl | `chooseHex` `ui-v2.js:1043-1062` | Ziel nur, wenn ein Eintrag der Zielliste `ok` ist; sonst Auswahlwechsel oder Meldung; bei Erfolg Zielkarte, Bestätigung durch den Spieler |
| Adapter `dispatch` | `ui-v2.js:308-352` | prüft Revision, dann **`query(command)` vor Ausführung** (`:322-325`); bei Fehler keine Ausführung |
| `query` für Grundfeuer | `ui-v2.js:228-285` | Befehlstyp bekannt; Akteur existiert, Team `player`, lebt, nicht deaktiviert; Koordinaten im Feld; Ziel ist **lebende, nicht eingeschiffte** Einheit im Team `enemy` (sonst `TARGET_NOT_ATTACKABLE`); Phase `fire` und `phaseCanAct` (sonst `WRONG_PHASE`/`NO_ATTACKABLE_TARGET`); `dist ≤ actor.range` und `lineOfSight`; zuletzt `weaponTargetAllowed` (`:284`, **Rückgabepunkt der Query, kein `handleUnitClick`**) |
| Ausführung | `ui-v2.js:332-352` | wählt Akteur, ruft `handleHex(x,y)` (letzter, vom `command-history` umhüllter Pfad, prüft erneut) |
| Schuss | `handleHex` `game.js:277` → `attack` | siehe R-FIR-007 |

*Fallback: natives Altspiel* (nur bei gewähltem Nicht-v2-UI, z. B. `?ui=` mit anderem Wert). Klick auf Einheit: `handleUnitClick` (`game.js:277`) verlangt `selected.team==='player'`, `turnPhase==='fire'`, `dist ≤ attackRange(selected)` (`game.js:507`: im Profil LEGACY `unit.range`), `lineOfSight` und `weaponTargetAllowed` (`game.js:249`); eigene Einheiten sind nie Ziel. Klick auf Feld: `handleHex` mit denselben Bedingungen für Ziele im Team `enemy`. Den Ausschluss eingeschiffter und toter Klickziele leistet dort `renderUnit` (`game.js:209-232`: eingeschiffte Einheiten werden nicht gezeichnet, Tote sind nicht klickbar), nicht `handleUnitClick`. Zusätzlich besitzt dieser Pfad den F-Tastenpfad (`game.js:565`), den UI v2 abfängt.

*Gemeinsam: `canSelectedWeaponTarget`-Überschreibungen* (`weaponTargetAllowed` ohne Überschreibung `true`):

| Überschreibung | Beleg | Verhalten im LEGACY-Grundfall |
|---|---|---|
| Siegebreaker | `siegebreaker-weapons.js:29` | Weitergabe, wenn `unit.ogreSystems` fehlt |
| Katalog-Basis | `catalog-base-runtime.js:99` | Weitergabe; `record` verlangt aktives Katalogprofil |
| Siege-/Artillerie-Pilot | `siege-pilot-runtime.js:51`, `artillery-pilot-runtime.js:61` | nur Szenario-/Profil-/Einheiten-Gates, sonst Weitergabe |
| Strategische Rakete (`weaponTargetAllowed`-Wrapper) | `strategic-missile.js:19` | nur Einheiten mit `strategicMissile === true` |

Ergebnis für den LEGACY-Grundfall (Einheit ohne Ogre-System, Raketenträger, Pilotszenario oder Katalogprofil): Ziel ist eine lebende, nicht eingeschiffte Feindeinheit; Reichweite `dist ≤ range`, Sichtlinie und Feuerphase müssen vorliegen; deaktivierte Ziele sind zulässig; ein deaktivierter Akteur wird abgelehnt. Das gilt für UI v2 (Query vor `handleHex`) und für den nativen Fallback. Gates (`active()`) und Handlerketten wurden gelesen, nicht durch Tests oder Browserbedienung belegt. Nicht erfasst: Vollkatalog-/Spezialwaffenpfade (`CatalogFire`, `FireArtillery`, Siege-Waffen, Ogre-Systeme). Ein direkter Aufruf von `attack` umgeht beide Prüfpfade (Abweichung von CORE, wo `Fire` selbst prüft).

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

## 5. Stand der Entscheidungen (Auftraggeber, #20, 08.12.2026)

| ID | Stand | Rest offen |
|---|---|---|
| FIR-D1 | stabile Codes, Reihenfolge kein Vertrag, Query getrennt, Re-Check bei `Fire` bestätigt | **Priorität bei mehreren Gründen, Codenamen, Replay abgelehnter Befehle (vertragsblockierend, K7)** |
| FIR-D2 | Hexschritte, keine Mindestreichweite, Annahme Reichweite 0 bestätigt | Sichtlinie als Feuerpflicht: **entschieden, #17**; konkreter LoS-Algorithmus offen. Gegner im selben Feld durch Ramm/Absitzen (K9) |
| FIR-D3 | Feuer nach Bewegung, mehrere Befehle/Waffen, Zusammenfassen bestätigt | Befehlsform (K6, #23). **Seit C1-DRAFT-7 fachlich gewählt:** Einmal-Grenze je Einheit/Waffe und Aktivierung ([DP-04a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554343898)), konkrete Kombinationszulassung ([DP-04b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555225049), [DP-12i](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584904596)), optionaler Bedienablauf ([DP-12b](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581615303)) |
| FIR-D4 | deaktivierte Ziele, keine eigenen Ziele, Transport nach O.G.R.E.-Muster bestätigt | Kollateral/Fläche, Transportdetails (#24). **Seit C1-DRAFT-7 fachlich gewählt:** Zielbarkeit von Träger/Mitfahrern ([DP-07d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557081504)), Flächenrakete mit Eigenbeschuss ([DP-12c](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581750255), [DP-12d](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581896758)) |
| FIR-D5 | KI-Zielwahl nicht Teil der Feuerregeln bestätigt | KI-Auftrag |

## 6. Bewusst nicht erfasst

Lenkflugkörper (Streuschaden, Verbündete), Siegebreaker-Waffen und Kettenschaden, Ogre-Systemtreffer, Artillerie mit Beobachter (als **Ist**; das gewählte Soll steht in `wpn.md` R-WPN-007), Katalog-/Spezialistenfeuer, Piloten- und FULL-Pfade, Trainingsmodus mit eigenem RNG, Passagier-Folgen (siehe `dmg.md`), Sichtbarkeit/Tarnung (VIS). Sie sind Folgeaufträge (WPN/VIS/WRK/UNT).
