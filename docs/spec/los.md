# SPEC-B · Sichtlinie — Ist-Kandidaten (LOS)

Status des Dokuments: **Ist-Kandidaten, nicht normativ.** Kein Eintrag ist „freigegeben“. Soll-Zeilen sind seit C1-DRAFT-7 als „Soll (gewählt, Auftraggeber, …)“ mit Link auf den #17-Einzelbeleg gekennzeichnet (DP-05a, DP-12a/h1/h4, FR-01, FR-03; Nachführung: Issue #37, SPEC-H3); Ist-Text, Herkunft und Beleg bleiben unverändert.

- **Gepinnte Quelle:** `LuckyGeorge1975/tdc.game.goblin` @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c` (read-only). Auftrag: Issue #9.
- **Profile und Belegarten:** wie `docs/spec/mov.md` (CORE, LEGACY klassisch, FULL; T-CORE, T-PROBE, T-VM, T-FULL, T-MOD, nur Codebeleg).
- Gelände (Sichtblocker): `docs/spec/ter.md`. Sichtbarkeit/Tarnung/Sensoren (VIS), Feuer und Treffer (FIR/DMG), Artillerie mit Beobachter und Wracks (WRK) sind **Folgeaufträge**.
- Es wurden **keine Tests ausgeführt**; „Beleg“ heißt: Testdatei und Zeilen gelesen, nicht gelaufen.
- **Wichtig:** Es gibt im Altbestand **zwei** Sichtlinienmodelle (`legacy-pixel-los-v1` und `strict-supercover`), die je nach Profil gelten. Sie werden nicht zu einer Regel geglättet.

## 1. Profilzuordnung der Sichtlinienmodelle

| Modell | Profile / Stellen (Ist) | Fundstelle |
|---|---|---|
| **Pixel-Abtastung** (`legacy-pixel-los-v1`) | CORE standardmäßig (jede `rulesVersion` außer v4); LEGACY: `FIELD_TEST_LEGACY_v1`, `FIELD_TEST_LEGACY_v2` (Iron Dust, bestimmte Zielpolitik), `TRAINING_FIELD_TEST_v1` mit `losMode:'legacy-pixel-los-v1'`, `CATALOG_SIEGE_PILOT_v1`, `CATALOG_SKIMMER_PILOT_v1` | `hex.mjs:54-60`, `game.js:138-160` |
| **Strenge Supercover-Abdeckung** (`strict-supercover`) | CORE: `core-v4-supercover-v1` (`CORE_SUPERCOVER_PROBE_v1`); LEGACY: `LEGACY_SUPERCOVER_PROBE_v1`, `FIELD_TEST_SUPERCOVER_v1`, `CATALOG_ARTILLERY_PILOT_v1`, `CATALOG_BASE_TRANSPORT_v1`, `CATALOG_SPECIALISTS_v1`, `FULL_CATALOG_v1` (mit Zusatzbedingungen, R-LOS-004) | `hex.mjs:54-60`, `game.js:138-148`, `profile-contract.mjs:17-27` |

Nicht erfasst: Pilotprofile jenseits dieser Zuordnung (Nachweis der vollständigen Profilliste nicht geprüft), Sicht für Artillerie/Beobachter, Katalogwaffen.

## 2. Kandidaten

> **Stand der Offen-Zeilen (DOC-SYNC-2, 12.12.2026):** Zeilen, die als „technisch“, „Vertrag“ oder „C1-OPEN-08“ markiert sind, haben inzwischen einen technischen Kandidaten in [contracts.md](../contracts.md) und [contract-baseline.md](../contract-baseline.md) (main `79eef1d`); die unabhängigen Teilreviews (REV-A/B/C, C1-CODE, G-01/G-02) sind dort im Abschnitt [C1-BASE](../contract-baseline.md#abnahmevorlage-und-verbleibende-gates-c1-base) belegt. Das sind Kandidaten: weder eine Auftraggeber-Wirewahl noch ein Baselinebeschluss (G-04 steht aus) noch ein Implementierungsnachweis. Ältere `Offen (Soll)`-Zeilen können historisch sein; ob eine Frage noch offen ist, ist nach dem verlinkten Beschluss bzw. dem gewählten Profilumfang auszuwerten (Beschlüsse: [decisions.md](../decisions.md); außerhalb des gewählten Umfangs liegende Erweiterungen sind zurückgestellt, nicht Teil der Baseline).

### R-LOS-001 · Grundsatz: nur Zwischenfelder blockieren
- **Profil:** CORE, LEGACY, FULL.
- **Beschreibung:** Eine Sichtlinie von Feld A nach Feld B ist frei, wenn kein **Zwischenfeld** (weder Start noch Ziel) ein sichtblockierendes Gelände hat. Eine Einheit im Start- oder Zielfeld darf also sehen bzw. gesehen werden, auch wenn dieses Feld blockierendes Gelände ist. Sichtlinie wird für beide Teams gleich berechnet.
- **Status:** Ist-Kandidat.
- **Herkunft:** `hex.mjs:54-60` (`hasLineOfSight`), `game.js:138-160`; `docs/RULE_MATRIX.md` §4: „Nur Zwischenfelder blockieren eine Sichtlinie“.
- **Beleg:** T-CORE `core-game.test.mjs:53-67` (Berg blockiert Felder dahinter; das Berg-Feld selbst bleibt sichtbar); `core-phase.test.mjs:133-145` (Reichweite, Sichtlinie und legales Feuer sind getrennte Mengen; `TARGET_NOT_ATTACKABLE`); `core-actions.test.mjs:76-89` (blockiert → Ablehnung in Query und Dispatch identisch); T-VM `core-iron-dust-legacy-los-probe.test.mjs:64-86` (Vektoren: Endpunkt/Start auf Hindernis → sichtbar).
- **Soll (gewählt, Auftraggeber, [DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348)):** Direkte Sichtlinie nach **symmetrischem strengem Supercover** auf der geraden Linie zwischen den Mittelpunkten; **jedes berührte Zwischenfeld zählt**, bei Verlauf auf einer Feldgrenze **beide** angrenzenden Felder; ein blockierendes Zwischenfeld genügt; **Start- und Zielfeld sind keine Zwischenblocker**; A→B und B→A liefern dasselbe Ergebnis, unabhängig von Zoom, Darstellung und Auflösung. Die bestätigte LoS-Pflicht für direktes Feuer (B-25) und das offene Anfangs-Informationsprofil (B-18) bleiben getrennt: die Kenntnis eines Ziels macht eine blockierte Feuerlinie nicht frei; Reichweite, Bereitschaft und Waffen-/Zielverbote gelten zusätzlich.
- **Abweichung Ist ↔ Soll:** Der Grundsatz „nur Zwischenfelder blockieren“ entspricht dem Ist; das Soll legt zusätzlich das Supercover-Modell fest (R-LOS-003).
- **Offen (Soll):** Herkunft als OGRE-Basisregel oder Playtestregel bleibt ungeprüft (LOS-D1, laut Beleg als GOBLIN-Soll gewählt, kein OGRE-Buchabgleich).

### R-LOS-002 · Modell „Pixel-Abtastung“
- **Profil:** CORE-Standard, LEGACY (Profile in §1).
- **Beschreibung:** Auf der geraden Linie zwischen den Feldmittelpunkten (in Bildschirmkoordinaten des Altspiels) werden Punkte in gleichen Abständen entnommen (Anzahl = `max(2, 8 × max(|Δx|, |Δy|, |Δx+Δy|))` mit Offsetkoordinaten); jeder Punkt wird dem nächstgelegenen Hexfeld zugeordnet. Blockiert ein so getroffenes Zwischenfeld, ist die Sicht versperrt. Liegt die Linie exakt auf einer Hexgrenze, entscheidet die Nächstes-Feld-Zuordnung zugunsten eines der beiden Nachbarn („einseitige Nachbarwahl“). Davon zu unterscheiden ist die **Richtungsabhängigkeit** (A→B ≠ B→A), die auch bei nicht auf der Grenze liegenden Linien auftreten kann.
- **Status:** Ist-Kandidat.
- **Herkunft:** `hex.mjs:33-52` (`pixelCenter`, `nearestHexPixel`, `legacyPixelLos`, Pixelparameter `S=34`), `game.js:135-160` (`nearestHex`, `legacyLosSampleCount`, `lineOfSight`).
- **Beleg:** T-VM/T-PROBE `core-iron-dust-legacy-los-probe.test.mjs:64-86` (sieben feste Vektoren, jeweils beide Richtungen, gleiches Ergebnis in `game.js` und dem separaten Modul `iron-dust-legacy-los-probe.mjs`; Randfall „Grenzlinie: Pixel erlaubt, Supercover blockt“ `A(2,0)→A(6,1)`); T-VM `legacy-supercover-profile.test.mjs:97-110` („one-sided“: ein Blocker links vs. rechts der Grenze liefert unterschiedliche Sicht). Diese Tests vergleichen nicht das allgemeine CORE-Pixelmodell aus `hex.mjs` mit `game.js`; dessen Parität bleibt auch für die sieben Vektoren unbelegt.
- **Eigene Quellprobe zur Richtungsabhängigkeit** (einmalig ausgeführt gegen `ce3f599`, nicht Teil der Alttestsuite): Karte 6×6, sonst offen, Wald auf `(0,1)`; Sicht `(0,0)→(3,2)` = **true**, Rückrichtung `(3,2)→(0,0)` = **false**. Gleiches Ergebnis im Kern (`hex.mjs` `hasLineOfSight`, `rulesVersion 'core-v2'`) und in den unverändert extrahierten `game.js`-Funktionen (`terrainTypeAt`, `hexCenter`, `nearestHex`, `legacyLosSampleCount`, `lineOfSight`, eingefrorener `FIELD_TEST_LEGACY_v1`-Stub). Der Test `legacy-supercover-profile.test.mjs:97-110` belegt dagegen nur die einseitige Nachbarwahl am senkrechten Grenzfall `(2,2)↔(2,0)`, keine Richtungsumkehr.
- **Abweichung:** Das Ergebnis hängt von Bildschirm-/Renderingkoordinaten ab, nicht nur von Hexkoordinaten; richtungsabhängig (Probe oben), bei Grenzlinien einseitig.
- **Soll (gewählt, Auftraggeber, [DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348)):** Das Pixel-Abtastungsmodell ist **nicht** das gewählte Soll: es gilt das symmetrische, von Bildschirm-/Renderingkoordinaten unabhängige Supercover-Modell (R-LOS-003).
- **Abweichung Ist ↔ Soll:** Das Ist-Modell (Pixel, richtungsabhängig, einseitige Nachbarwahl) weicht vom Soll ab.
- **Offen (Soll):** keine fachliche Frage mehr offen (LOS-D2 entschieden).

### R-LOS-003 · Modell „strenge Supercover-Abdeckung“
- **Profil:** CORE (`core-v4-supercover-v1`) und LEGACY-/FULL-Profile in §1.
- **Beschreibung:** Zwischenfelder sind alle Felder, die die gerade Mittelpunktlinie berührt, **einschließlich** beider Nachbarn, wenn die Linie exakt auf einer Hexgrenze verläuft. Ein einziger sichtblockierender Treffer sperrt. Das Verfahren rechnet exakt in Ganzzahlen (kein Epsilon, keine Rundung), ist richtungssymmetrisch und schließt Start- und Zielfeld aus.
- **Status:** Ist-Kandidat.
- **Herkunft:** `src/core/supercover-line.mjs:1-49` (`supercoverIntermediateHexes`); LEGACY-Spiegel `legacy-supercover.js:1-38` (Parität verlangt per Kommentar); `docs/RULE_MATRIX.md` §4 (Showcase).
- **Beleg:** T-MOD `supercover-line.test.mjs:11-34,35-49` (Grenzlinie `A↔B` liefert beide Nachbarn in beiden Richtungen; Mittellinie; symmetrisch und eindeutig für 5×5 Felder); T-CORE `core-supercover-profile.test.mjs:56-84` (jeder Randblocker sperrt in beide Richtungen in Query und `Fire`; beide Teams); T-VM `legacy-supercover-profile.test.mjs:71-96` (`lineOfSight` für ausgewählte Blocker-/Mittellinien-/Endpunktfälle; der vollständige 4×4-Vergleich prüft ausschließlich die Geometrie-Helfer `GoblinHexSupercover.intermediateHexes` und `supercoverIntermediateHexes`, nicht `lineOfSight`).
- **Soll (gewählt, Auftraggeber, [DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348)):** **Ja**: strenges Supercover ist das gewählte Sichtmodell (exakt, symmetrisch, beide Nachbarn bei Grenzlinien).
- **Abweichung Ist ↔ Soll:** keine belegt für das Modell selbst; im Ist gilt es nur in den in §1 genannten Profilen.
- **Offen (Soll):** technische Ableitung (Ganzzahl-/Koordinatenform und Gleichstandsnamen) im Vertragsreview, keine weitere fachliche Wahl. **Nachführung 12.12.2026 (DOC-SYNC-2):** Kandidat C1-GEOM (strikter Supercover, B-31) und Gleichstandsnamen im Vertrag, im benannten Umfang unabhängig geprüft (REV-A, PR #43); G-04 offen.

### R-LOS-004 · Profilbindung und Schließen bei Unklarheit (fail-closed)
- **Profil:** LEGACY, FULL; CORE.
- **Beschreibung:** Die Sichtlinie ist an den Regelschnappschuss der Sitzung gebunden. In LEGACY liefert `lineOfSight` `false`, wenn Sitzung oder Regeln nicht eingefroren sind (`game.js:140`) oder das Profil in keiner der beiden Listen steht (`:149-156`). Für die **Supercover-Profile** muss zusätzlich die Szenario-/Profilkombination zugelassen, die Szenarioversion 1 und `losMode === 'strict-supercover'` sein, sonst `false` (`:141-145`). Eine Modusprüfung gibt es nur dort und bei `TRAINING_FIELD_TEST_v1` (`losMode === 'legacy-pixel-los-v1'`, `:150-151`). `FIELD_TEST_LEGACY_v1` und die Pilot-/Iron-Dust-v2-Zweige (`:149,152-156`) prüfen den `losMode` **nicht**: historische Ausnahme, dort wird bei jedem Modus die Pixel-Abtastung verwendet (nur Codebeleg). CORE lehnt veränderte Regelparameter mit `RULE_SNAPSHOT_MISMATCH` ab, bevor `Fire` Zustand oder RNG ändert.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:138-160` (Profil-/Registrierungsprüfung), `game-core.mjs` (Snapshot-Validierung).
- **Beleg:** T-FULL `full-migrated-los.test.mjs:95-` (unregistrierte Sitzungen, nicht unterstützte Profile/Versionen/Modi, ungeprüfte Daten → `lineOfSight` `false`; gilt für den FULL-/Supercover-Zweig, nicht für `FIELD_TEST_LEGACY_v1`); T-CORE `core-supercover-profile.test.mjs:95-106` (`RULE_SNAPSHOT_MISMATCH`, Zustand unverändert).
- **Offen (Soll):** Gehört die Modus-Wahl in den Startsnapshot (RuleProfile)? Vertrag CONTRACT/Content (`profiles.md`) — LOS-D3.

### R-LOS-005 · FULL: gleiche Sicht für beide Seiten, Editor und registrierte Missionen
- **Profil:** FULL (`FULL_CATALOG_v1`).
- **Beschreibung:** Mit validierter Missionsmigration nutzt FULL dieselbe Supercover-Sichtprüfung für beide Seiten; Angebote für Feuer und beobachtete Zellen sind für registrierte und im Editor erstellte Missionen identisch.
- **Status:** Ist-Kandidat.
- **Herkunft:** `game.js:138-148` (FULL-Profil in der Supercover-Liste), `catalog-full-runtime.js` (Beobachtung; nicht im Detail gelesen).
- **Beleg:** T-FULL `full-migrated-los.test.mjs:40-62` (frühe Feuerzustände: gleiche Angebote registriert/Editor, städtische Blockade erhalten, `DIRECT_LOS_REQUIRED`), `:63-94` (vier neue Missionen plus eine migrierte, beide Seiten).
- **Offen (Soll):** Verhältnis zu VIS (beobachtete Zellen, Nebel) ist **nicht** Gegenstand dieses Dokuments.

### R-LOS-006 · Einheiten als Sichthindernis
- **Profil:** CORE, LEGACY.
- **Beschreibung:** Im gelesenen Code blockiert nur Gelände die Sicht; Einheiten (lebend, zerstört/Wrack, eingeschifft) beeinflussen die Sichtlinie nicht. Das ist als Ist-Beobachtung festgehalten; ein Test, der „Einheit blockiert Sicht nicht“ ausdrücklich prüft, wurde nicht gefunden.
- **Status:** Ist-Kandidat, **unbelegt** (kein Test).
- **Herkunft:** `hex.mjs:54-60`, `game.js:138-160` (Prüfung nur `TerrainRules.blocksLos`).
- **Soll (gewählt, Auftraggeber, [DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348) / [DP-12h4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584777008) / [FR-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588030430)):** **Lebende Einheiten blockieren die Sicht nicht** (bewegliche Truppen auch künftig nicht). **Fahrzeugwracks blockieren die Sicht nicht**; **Gebäuderuinen** blockieren die Sicht durch ihr Feld; **intakte Gebäude** blockieren sie ebenfalls (schon vor dem Verlust; kein neuer Blocker erst durch Einsturz); ein **deaktiviertes Gebäude blockiert weiterhin**, kann aber nicht beobachten (FR-01). Eine Einheit in einer Ruine kann herausfeuern und von außen angegriffen werden (normale Deckung, auch für Artilleriebeobachtung).
- **Abweichung Ist ↔ Soll:** Im Ist blockiert nur Gelände die Sicht (Einheiten nicht): für bewegliche Einheiten und Wracks entspricht das dem Soll; **neu im Soll:** Gebäude und Ruinen als Sichtblocker.
- **Offen (Soll):** eingeschiffte Einheiten und Sichtbarkeit/Tarnung (VIS, nicht hier).

### R-LOS-007 · Sicht, Reichweite und legales Ziel
- **Profil:** CORE.
- **Beschreibung (generischer Fire-Pfad):** `queryAreas` liefert getrennt Feuerreichweite (Hexdistanz ≤ Reichweite), Sichtfelder und angreifbare Ziele. Im generischen Pfad (v1–v4) ist ein Ziel angreifbar, wenn es in Reichweite liegt, sichtbar ist, die aktive Seite in der Feuerphase ist und die Einheit nicht verbraucht/deaktiviert ist. Ein im jeweiligen Profil zulässiger `Fire`-Befehl ohne Sicht wird mit `TARGET_NOT_ATTACKABLE` abgelehnt.
- **Profilausnahmen:** Für die Probeprofile v5 (GEV-Probe), v6 (Siege-Tank-Probe) und v7 (Artillery-Spotter-Probe) unterdrückt `queryAreas` `attackableTargets` ausdrücklich (`hex.mjs:102-106`); generisches `Fire` wird dort teils schon vor der Sichtprüfung mit `UNSUPPORTED_COMMAND` abgewiesen (`game-core.mjs:140-148`). v5 ist eine reine Bewegungsprobe ohne Feuerbefehle; v6/v7 unterstützen andere Feuerbefehle, die hier **nicht** erfasst sind (FIR/WPN).
- **Status:** Ist-Kandidat.
- **Herkunft:** `hex.mjs:81-109` (Ausnahmen `:102-106`), `game-core.mjs:140-148`, `:240`.
- **Beleg:** T-CORE `core-game.test.mjs:53-67`, `core-phase.test.mjs:133-145` (generischer Pfad). Eigene Quellprobe (einmalig gegen `ce3f599`; Helfernachweis, kein Dispatcher-/Startzustandstest): sichtbarer, benachbarter lebender Gegner in der aktiven Feuerphase liefert in v2/v4 ein Ziel, in v5/v6/v7 `[]` (von Codex im Review zu #9 gemeldet und von mir unabhängig mit `queryAreas` und den `rulesVersion`-Werten aus `profile-contract.mjs` reproduziert).
- **Soll (gewählt, Auftraggeber, [DP-12a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581460986) / [FR-03](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588460026)):** **Indirekte Sichtausnahme nur für Indirektfeuer:** Das Geschütz braucht keine eigene Sichtlinie, wenn ein ausdrücklich benannter zulässiger Beobachter freie Sicht zum Ziel hat; die allgemeine direkte LoS-Pflicht bleibt (Details: `wpn.md` R-WPN-007). Die **Flächenrakete U13** braucht die eigene freie Sichtlinie zum Einschlagfeld (`wpn.md` R-WPN-006). **Reine Vorschauen** (Reichweite, Kosten, Sichtlinie eigener sichtbarer lebender Einheiten) sind auch während des Gegnerzugs, in der Pause und nach Partieende zulässig, getrennt von aktuell legalen Aktionsangeboten (FR-03, Option B).
- **Offen (Soll):** Reichweitenform mit mehreren Waffen/Beobachter (FIR, technisch); Vorschauabfragen: technische Form und Begrenzung (C1-OPEN-08). **Nachführung 12.12.2026 (DOC-SYNC-2):** Vorschauabfragen: `Query.Areas`/`AreaResult` und `Query.ValidateAttack` als Kandidat; reine Vorschau eigener sichtbarer lebender Einheiten auch im Gegnerzug/bei Pause/nach Partieende: B-48 (FR-03).

## 3. Randfälle

| Randfall | Stand |
|---|---|
| Hindernis auf Start- oder Zielfeld | T-CORE/T-VM belegt (sichtbar) |
| Linie exakt auf Hexgrenze | Pixel: einseitig (T-VM); Supercover: beide Nachbarn (T-MOD/T-CORE/T-VM) |
| Richtungssymmetrie | Supercover belegt (5×5/4×4); Pixel nur für sieben feste Vektoren belegt |
| Unbekannter `losMode` | Supercover-Profile und Training: `false`; `FIELD_TEST_LEGACY_v1`/Pilotzweige: Modus nicht geprüft, Pixel-Abtastung (nur Codebeleg) |
| Wechsel des Modus mitten in der Sitzung | LEGACY: Sitzungsmodus eingefroren, äußere Änderung wirkungslos (T-VM `legacy-supercover-profile.test.mjs:97-110`) |
| Einheiten/Wracks als Hindernis | unbelegt |
| Sicht auf eingeschiffte Einheiten | unbelegt |
| Mehrere Blocker in der Linie | durch `some`-Logik abgedeckt; ein eigener Test nicht ausgewiesen |

## 4. Entscheidungen, die Verträge blockieren

Stand der Soll-Nachführung (10.12.2026): fachlich entschieden LOS-D2, LOS-D4; technisch/vertraglich offen bleiben LOS-D3, LOS-D5.

1. **LOS-D1:** Sichtlinie als Basisregel (OGRE) prüfen; Playtestherkunft klären. **Teilweise erledigt:** als GOBLIN-Soll gewählt ([DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348)), kein OGRE-Buchabgleich.
2. **LOS-D2:** Welches Modell gilt im Soll? **Entschieden durch** [DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348): strenges Supercover.
3. **LOS-D3:** Sichtmodell im RuleProfile/Startsnapshot und Versionierung. **Offen** (technisch, Codex).
4. **LOS-D4:** Einheiten und Wracks als Sichthindernis. **Entschieden durch** [DP-05a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348) / [DP-12h4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584777008) (Einheiten, Fahrzeugwracks nein; Ruinen und Gebäude ja).
5. **LOS-D5:** Verhältnis zu VIS und zur Session-Abfrage. **Offen**; Vorschauabfragen: [FR-03](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588460026) (Option B), technische Form C1-OPEN-08.
