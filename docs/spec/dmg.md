# SPEC-C · Schaden und Trefferauflösung — Ist-Kandidaten (DMG)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“ und kein Eintrag ist eine Soll-Regel.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #15. Basis: `main` @ `48432c0`.
- **Umfang:** Trefferauflösung eines direkten Grundschusses (Kampfverhältnis, Würfel, Kampftabelle, Schadensfolgen). Voraussetzungen des Schusses: [`fir.md`](fir.md). Deckung: [`ter.md`](ter.md) (R-TER-003). Erholung von Deaktivierung: [`trn.md`](trn.md) (R-TRN-003). Sieg/Niederlage: [`obj.md`](obj.md).
- **Profile und Belegarten:** wie [`mov.md`](mov.md). Eigene Quellproben sind gekennzeichnet; die Alttests wurden **nicht ausgeführt**, „Beleg“ heißt: Datei und Zeilen gelesen.
- **Nicht geglättet:** CORE und klassisches Altspiel (LEGACY) werden getrennt beschrieben. Gleichheit der Kampftabelle wurde zeilenweise verglichen (siehe R-DMG-004).

## 1. Kandidaten

### R-DMG-001 · Kampfverhältnis aus Angriffs- und Verteidigungswert
- **Profil:** CORE, LEGACY (gleiche Formel in beiden).
- **Beschreibung:** Aus Angriffswert A und Verteidigungswert V entsteht eine Verhältnisklasse. A wird nach unten auf 0 begrenzt, V nach unten auf 1. Ist `A ≥ 5·V`, ist die Klasse `5-1`. Ist `2·A < V`, ist sie `1-2`. Sonst ist sie `n-1` mit `n = floor(A / V)`, begrenzt auf 1…4. Beispiele aus der Formel: A=3, V=3 → `1-1`; A=1, V=2 → `1-1` (da `2·1 < 2` falsch); A=1, V=3 → `1-2`; A=14, V=3 → `4-1`; A=15, V=3 → `5-1`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `src/core/game-core.mjs:81-86` (`combatRatio`); `game.js:283` (`combatRatio`), @ `ce3f599`.
- **Beleg:** Code. **Eigene Quellprobe** (einmalig gegen `ce3f599`, `createGame`/`dispatch` mit `core-v2`, `phase-v2`, nicht Teil der Alttestsuite): (A,V) = (0,3)→`1-2`, (1,3)→`1-2`, (1,2)→`1-1`, (2,2)→`1-1`, (3,3)→`1-1`, (4,1)→`4-1`, (14,3)→`4-1`, (5,1)→`5-1`, (15,3)→`5-1`. Die klassische Funktion wurde nicht gesondert ausgeführt; gleiche Formel nur durch Lesen verglichen.
- **Abweichung:** Es gibt keinen Zwischenwert zwischen `1-2` und `1-1`: A=1 gegen V=2 ergibt bereits `1-1`.
- **Offen (Soll):** Entspricht die Klassen- und Rundungsregel dem Kampfmodell des Auftraggebers? — DMG-D1.

### R-DMG-002 · Angriffswert und Verteidigungswert beim Grundschuss
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Der Angriffswert eines Grundschusses ist der Wert `damage` der schießenden Einheit; er hängt nicht von deren Trefferpunkten, Gelände oder Bewegung ab (nur Codebeleg: im Auflösungscode wird nur `attacker.damage` gelesen). Der Verteidigungswert ist der Wert `defense` des Ziels **plus Deckungsbonus** des Zielfeldes (R-TER-003). CORE kennt keinen Rückfall, wenn `defense` fehlt; klassisch fällt `defense` auf `maxHp` des Ziels zurück (`defense ?? maxHp`). Beim Gegnerfeuer wie beim Spielerfeuer gleich.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:406-410`; LEGACY `game.js:512` (`effectiveDefense`), `game.js:536` (`applyCombatRoll`).
- **Beleg:** Code. T-CORE `core-game.test.mjs:69-77` (Gelände `crater` am Ziel führt zur Klasse `2-1`, der Test prüft die Klasse, nicht die Rechnung im Einzelnen; ob `crater` Deckung gibt, siehe `ter.md`).
- **Abweichung:** Rückfall `maxHp` nur klassisch. In `game.js:283` steht eine ältere `combatOutcome`-Definition mit rohem `target.defense ?? target.maxHp` ohne Deckung; sie wird durch die spätere Definition `game.js:538` überschrieben und ist damit nicht wirksam (nur Codebeleg).
- **Offen (Soll):** Wirkt Deckung auf den Verteidigungswert (+1) oder anders? Fehlender Verteidigungswert: Rückfall oder ungültige Einheit? — DMG-D2 (zusammen mit TER-D*).

### R-DMG-003 · Würfelwurf: eine Zahl 0…5 je Schuss
- **Profil:** CORE (deterministisch aus Spielstand), LEGACY (Zufallsquelle), FULL und Training (andere Quelle; nicht erfasst).
- **Beschreibung:** CORE: Aus dem Startwert des Spiels (Seed) und dem laufenden Generatorzustand entsteht je Schuss genau eine Zahl: `state = (1664525 · state + 1013904223) mod 2³²`, Wurf = `state mod 6` (0…5). Der Zustand wird bei **jedem** Schuss fortgeschrieben, auch wenn das Ergebnis feststeht (Klasse `5-1`) und auch bei Klasse `1-2`. Abgelehnte Befehle verbrauchen keinen Wurf. LEGACY klassisch: `floor(Zufall · 6)` aus `Math.random`; im Vollkatalog wird stattdessen die Missionsquelle (`missionRandom`) verwendet; im Lernmodus des Trainings wird `Math.random` durch einen eigenen Generator der Sitzung ersetzt (nur teilweise gelesen). Im geladenen LEGACY-Pfad speichert `command-history.js:109-122` (`index.html:295`) außerdem die Spielerwürfe (`phaseRolls`, Cursor `phaseRollCursor`): Nach Rückgängig wird derselbe Wurf ohne neuen Zufallsaufruf wiederverwendet, sofern Spielerphase und keine Missionsquelle des Vollkatalogs; Cursor-Rücksetzung und Phasenabschluss nicht im Detail gelesen.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:77-80` (`nextRoll`), `:411`; `game.js:537-538` (`combatRandom`, Wurf), `training-runtime.js:117`.
- **Beleg:** T-CORE `core-game.test.mjs:15-22` (zwei Läufe mit gleichem Seed ergeben identische Spuren). **Eigene Quellprobe:** Seed 1/2/3 liefert beim ersten Schuss (A=1,V=3) die Würfe 0/5/4; der Generatorzustand ändert sich bei allen neun geprüften Fällen inklusive `5-1`. Abgelehnte Befehle lassen den Zustand unverändert: T-CORE `core-phase.test.mjs:140-143`; `Fire` verbraucht den Wurf: T-CORE `core-game.test.mjs:69-77` (Generatorzustand ändert sich).
- **Abweichung:** Die Reproduzierbarkeit klassischer Würfe beruht auf diesem Cache, nicht auf `Math.random` allein. Beobachtung (aus der Arithmetik, nicht getestet): Multiplikator und Summand sind ungerade; deshalb wechselt die Parität des Generatorzustands bei jedem Schuss, und die Parität des Wurfs wechselt mit. Aufeinanderfolgende CORE-Würfe sind also nicht unabhängig. Das klassische Spiel verwendet eine andere Quelle; CORE- und Klassik-Würfe sind **nicht** zueinander reproduzierbar.
- **Offen (Soll):** Welcher Zufallsgenerator gilt (Replay-Kompatibilität zu Alt-Replays ja/nein)? Wird beim Verhältnis `5-1` gewürfelt (Verbrauch) oder nicht? — DMG-D3 (vertragsblockierend: Seed/RNG-Zustand im Spielstand).

### R-DMG-004 · Kampftabelle (CRT)
- **Profil:** CORE, LEGACY (identisch).
- **Beschreibung:** Das Ergebnis ist `NE` (kein Effekt), `D` (Deaktivierung/Schaden) oder `X` (Zerstörung). Tabelle je Klasse über Wurf 0…5:

| Klasse | 0 | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|---|
| 1-2 | NE | NE | NE | NE | D | X |
| 1-1 | NE | NE | D | D | D | X |
| 2-1 | NE | D | D | X | X | X |
| 3-1 | D | D | X | X | X | X |
| 4-1 | D | X | X | X | X | X |
| 5-1 | X (ohne Tabelle, unabhängig vom Wurf) | | | | | |

- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:28-34` (`CRT`) und `:411`; LEGACY `game.js:30` (`COMBAT_RULES.crt`) und `:536` (`ratio==='5-1'?'X':band[roll]`). Zeilenvergleich der beiden Tabellen: gleiche Einträge.
- **Beleg:** Code. T-CORE `core-phase.test.mjs:39,108,123-130` prüft einzelne `D`-Ergebnisse an festen Seeds, nicht die ganze Tabelle. Eigenständige Tabellentests nicht gelesen (`tests/v2-crt-preview.test.mjs` und `src/core/iron-dust-crt-ratio.mjs` existieren, **nicht gelesen**).
- **Offen (Soll):** Die Tabelle selbst und die Verhältnisbänder gegen das Kampfmodell des Auftraggebers prüfen. — DMG-D1.

### R-DMG-005 · Ergebnis `NE`
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Gemeinsam (CORE und LEGACY): Trefferpunkte und Deaktivierung des Ziels bleiben unverändert, der Schuss und der Wurf sind verbraucht. CORE: zusätzlich entsteht ein Ereignis `ShotResolved` mit Wurf, Klasse, Ergebnis, Trefferpunkten vorher/nachher und Deaktivierungsstatus; der CORE-Zustand erhält sonst keine Änderung am Ziel. LEGACY: `applyCombatRoll` setzt auch bei `NE` `lastOutcome` am Ziel und liefert ein Ergebnisobjekt (Klasse, Ergebnis, Wurf, Passagiere); Protokoll und Darstellung ergänzt `combat-feedback.js`. Das Ereignis `ShotResolved` und seine Felder gibt es nur im CORE.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:411-428`; LEGACY `game.js:536-538`, `combat-feedback.js:56-75`.
- **Beleg:** Code. Eigene Quellprobe: (A=3,V=3, Seed 7) → `ShotResolved` mit `hpBefore=hpAfter=2`, `result NE`, `disabled false`.
- **Offen (Soll):** Ereignisinhalt als Vertrag (Feldliste in `contracts.md`) — DMG-D5.

### R-DMG-006 · Ergebnis `D` gegen Fahrzeuge: Deaktivierung, zweites `D` zerstört
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Trifft `D` ein Ziel, das **nicht** Infanterie ist: War das Ziel noch nicht deaktiviert, wird es deaktiviert (`disabled = true`) mit `disabledUntil = aktueller Zug + 1`, wenn der Schütze zum Spielerteam gehört, `+ 2` wenn zum Gegnerteam. Ist es bereits deaktiviert, wird es zerstört (`hp = 0`). **CORE:** Ein deaktiviertes Fahrzeug kann nicht bewegt werden (`UNIT_DISABLED`, keine erreichbaren Felder; Test nur für `Move`) und feuert nicht (`UNIT_DISABLED`, Code `game-core.mjs:100`). **LEGACY:** klassisches `attack` meldet einen deaktivierten Schützen per Hinweis, `enemyFire` liefert `false` (`combat-feedback.js:56-59,95-96`); es gibt keine Fehlercodes. Die Erholung erfolgt beim Beginn der Aktivierung des betroffenen Teams (R-TRN-003); beim Spielerteam so, dass eine vom Gegner im Zug 1 erzeugte Deaktivierung erst im Zug 3 endet.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:413-422`; LEGACY `game.js:536`.
- **Beleg:** T-CORE `core-phase.test.mjs:82-101` (Spieler-`D` auf Gegnerfahrzeug: `disabledUntil 2`, Erholung `UnitRecovered` im Gegnerzug 2); `:103-118` (Gegner-`D` auf Spielerfahrzeug: `disabledUntil 3`, `UNIT_DISABLED` bei Bewegung, Erholung im Spielerzug 3); `:120-131` (zweites `D` → `hp 0`). LEGACY: Code; T-VM-Test zur klassischen Erholung nicht gelesen.
- **Abweichung:** Die Frist `+1`/`+2` hängt vom **Team des Schützen**, nicht vom Ziel, ab. Die Asymmetrie ist implementiert, ihre fachliche Begründung wurde nicht gesucht.
- **Offen (Soll):** Frist der Deaktivierung, zweites `D` zerstört? — DMG-D4 (zusammen mit TRN-D*).

### R-DMG-007 · Ergebnis `D` gegen Infanterie: ein Trefferpunkt
- **Profil:** CORE, LEGACY (Einordnung als Infanterie unterscheidet sich).
- **Beschreibung:** Ist das Ziel Infanterie, kostet `D` einen Trefferpunkt (nicht unter 0) und deaktiviert nicht; es gibt kein `disabledUntil`. CORE: Ziel mit Eigenschaft `infantry === true` **oder** `type === 'infantry'`. LEGACY: `infantry === true` **oder** `engineering === true` **oder** `id === 'infantry'`.
- **Status:** Ist-Kandidat.
- **Herkunft:** CORE `game-core.mjs:415`; LEGACY `game.js:536`.
- **Beleg:** T-CORE `core-phase.test.mjs:120-131` (Infanterie-`D`: `hp 2`, nicht deaktiviert, `disabledUntil 0`). Fixture-Unterschied zwischen Typfeld und Eigenschaft nicht untersucht.
- **Abweichung:** Die Infanterie-Erkennung ist in CORE und Klassik **nicht gleich**: Klassik zählt Ingenieure (`engineering`) und die ID `infantry` mit, CORE zählt `type`.
- **Offen (Soll):** Einheitenklasse „Infanterie“ als Datenmerkmal (UNT); gilt `D` auf Infanterie wie hier? — DMG-D4.

### R-DMG-008 · Ergebnis `X`: Zerstörung unabhängig von Trefferpunkten
- **Profil:** CORE, LEGACY.
- **Beschreibung:** `X` setzt die Trefferpunkte des Ziels sofort auf 0, unabhängig vom bisherigen Wert (auch bei mehr als einem Trefferpunkt). Das Ziel gilt danach als zerstört (R-OBJ-002/003). Bei Klasse `5-1` ist das Ergebnis immer `X`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:411-413`; `game.js:536`.
- **Beleg:** Code; eigene Quellprobe: `5-1` ergibt `X`. Alttest-Beleg für `X` an einem Ziel mit mehreren Trefferpunkten nicht gezielt gelesen (T-CORE `core-game.test.mjs:26-30` zerstört den Kern).
- **Offen (Soll):** Trefferpunktmodell der Einheiten (alles oder nichts) — DMG-D4.

### R-DMG-009 · Ereignisse und Reihenfolge der Wirkung (CORE)
- **Profil:** CORE (nicht LEGACY).
- **Beschreibung:** Ein Schuss wirkt in dieser Folge auf einer Kopie des Zustands: Feuerverbrauch (`fired`), Wurf (RNG fortschreiben), Ergebnis anwenden, Ereignis `ShotResolved` (`attackerId`, `targetId`, `roll`, `ratio`, `result`, `hpBefore`, `hpAfter`, `disabled`), Siegprüfung. Der Eingabezustand wird nicht verändert; das Ergebnis ist `{state, events}` bzw. `{error}`.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game-core.mjs:396-430`.
- **Beleg:** T-CORE `core-game.test.mjs:15-30` (Wiederholung ergibt gleiche Spur und Ereignisse), `:69-77` (Eingabezustand unverändert nach `Fire`, Wurf verbraucht). Dies gilt nur für CORE; der Ereignisvertrag ist CORE-spezifisch.
- **Offen (Soll):** Ereignisvertrag (Felder, Reihenfolge `ShotResolved` vor `GameEnded`). — DMG-D5.

### R-DMG-010 · Klassisch: Passagiere werden mit demselben Wurf aufgelöst
- **Profil:** LEGACY (Transportprofile; CORE: `Load`/`Unload` sind `UNSUPPORTED_COMMAND`).
- **Beschreibung:** Trifft ein Schuss eine Einheit mit eingeschifften Passagieren, wird jeder Passagier **mit demselben Würfelwurf** und gegen seinen **eigenen** Verteidigungswert (inklusive Deckung am Ort des Trägers) aufgelöst. Wird der Träger zerstört, steigen überlebende Passagiere am Ort des Trägers aus und gelten als bewegt. Eine Katalogregel (Drohnen) lässt mechanische Passagiere mit dem Träger vergehen.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:538` (`combatOutcome`), `catalog-base-runtime.js:103-109`.
- **Beleg:** nur Codebeleg.
- **Offen (Soll):** Transport und Passagierschaden gehören zum Katalogumfang (UNT/WPN), nicht zum Grundschuss. — DMG-D6.

### R-DMG-011 · Klassisch: Auflösung läuft über Wrapper-Kette
- **Profil:** LEGACY.
- **Beschreibung:** Die Auflösung `combatOutcome` wird von mehreren Wrappern umhüllt (Katalog: `catalog-base-runtime.js:103`, Spezialisten `catalog-specialists-runtime.js:64`, Darstellung `legacy-presentation.js:86`, Training `training-runtime.js:117`, Würfelcache für Rückgängig `command-history.js:109-122`). Der Kommentar in `legacy-presentation.js` zusagt, dass der Basisrechner genau einmal aufgerufen wird. Welche Wrapper für `FIELD_TEST_LEGACY_v1` aktiv sind, wurde nicht je Wrapper bestätigt.
- **Status:** Ist-Kandidat (unvollständig).
- **Herkunft:** siehe oben.
- **Beleg:** nur Codebeleg (Kommentar und Zuweisungen gelesen).
- **Offen (Soll):** Fällt mit dem Katalogumfang zusammen — DMG-D6.

## 2. Randfälle

| Fall | Ergebnis | Beleg |
|---|---|---|
| A=0 | Klasse `1-2`; Wurf wird verbraucht | eigene Quellprobe |
| V=0 oder negativ | V wird auf 1 gesetzt (nur Formel) | Code |
| A ≥ 5·V | `X`, Wurf wird dennoch verbraucht | eigene Quellprobe |
| Wurf 5 bei 1-2 | `X` (kleine Chance) | Tabelle, Code |
| Ziel hat 3 Trefferpunkte, `X` | `hp = 0` | Code |
| `D` auf deaktiviertes Fahrzeug | zerstört | T-CORE `core-phase.test.mjs:120-131` |
| `D` auf Infanterie | −1 Trefferpunkt | T-CORE `core-phase.test.mjs:120-131` |
| `D` durch Gegner auf Spielerfahrzeug | `disabledUntil = Zug+2` | T-CORE `core-phase.test.mjs:103-118` |
| Abgelehnter Schuss | kein Wurf, kein Zustand | T-CORE `core-phase.test.mjs:140-143` |
| Zwei Läufe mit gleichem Seed | identische Spur | T-CORE `core-game.test.mjs:15-22` |

## 3. Vertragsblockierende Entscheidungen (Auftraggeber)

- **DMG-D1:** Kampfverhältnis (Formel, Bänder) und Kampftabelle als Soll.
- **DMG-D2:** Verteidigungswert (Deckung, fehlender Wert).
- **DMG-D3:** Zufall: Generator, Wurf bei `5-1`, Seed/RNG-Zustand im Spielstand und in Replays. Blockiert CONTRACT (Spielstand/Replay) und Tests.
- **DMG-D4:** Deaktivierung (Frist `+1`/`+2`, zweites `D`), Infanterie-Erkennung, Trefferpunktmodell.
- **DMG-D5:** Ereignisvertrag `ShotResolved` und Folgeereignisse (existiert im Altbestand nur im CORE; LEGACY hat Ergebnisobjekte und Protokolltexte).
- **DMG-D6:** Passagiere/Transport (Katalog), nicht Grundschuss.

## 4. Bewusst nicht erfasst

Waffenlisten und Kettenschaden (Siegebreaker), Systemtreffer (Ogre), Streuschaden (Lenkflugkörper), Artillerie mit Beobachter, Spezialistenwerte, Erholung als Regel (siehe TRN), Wracks (WRK), Sichtbarkeit (VIS).
