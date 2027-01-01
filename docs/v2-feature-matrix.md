# V2-Featurematrix

Auftrag [#117](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/117), M2. Stand 01.01.2027, V3-Basis `1c2a0c9`.
Die Matrix ordnet den Funktionsumfang von V2 für V3 ein. Sie gibt nichts frei. Regeln stehen in der
[Spezifikation](spec/README.md), Beschlüsse in den [Entscheidungen](decisions.md), die Reihenfolge in der [Roadmap](plan.md).

## Quelle und Lesart

Quelle ist `LuckyGeorge1975/tdc.game.goblin` in Version 0.1.33 (Build 33, 24.11.2026) am Commit
`ce3f599fe294bd865315a2cfc7d3529e8e597b8c`, Tag `v0.1.33` ([`release.js:2`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/release.js#L2)). Alle V2-Links zeigen auf diesen Commit.

- **V2-Ist** beschreibt gelesenen Code oder Daten. Es ist kein Soll für V3.
- **Beschlossen** nennt nur Festlegungen mit Beleg im Entscheidungsregister (B-Nummern) oder in der Baseline.
- **Empfehlung** ist ein Vorschlag dieses Auftrags: übernehmen, ändern, verschieben oder streichen.
- **Zielwelle** folgt der Roadmap. Wo dort keine Zuordnung steht, gehört sie zur Empfehlung.
- **Entscheidung** zeigt den heutigen Stand. „Offen (E-n)“ verweist auf die [offenen Entscheidungen](#offene-entscheidungen).

## Übersicht

| ID | V2-Funktion | Empfehlung | Zielwelle | Entscheidung |
|---|---|---|---|---|
| KAM-1 | Kampagne Relay Line, 2 Missionen | ändern | M7 · [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129) | offen (E-1) |
| KAM-2 | Kampagne Scorched Earth, 12 Missionen | ändern | M7 · [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129) | offen (E-1) |
| KAM-3 | Freischaltung und gespeicherter Fortschritt | übernehmen | M7 · [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129) | offen (E-1) |
| KAM-4 | Einzelmissionen und Showcases | ändern, als Auswahl | ab M4 · [#95](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/95) | offen (E-1) |
| TUT-1 | Tutorial T01 und T02 | ändern, neu aufbauen | M7 · [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129) | offen (E-2) |
| TUT-2 | Lektion T03 zu Gelände und Sicht | ändern, ins Tutorial aufnehmen | M7 · [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129) | offen (E-2) |
| BACK-1 | Befehl in der laufenden Phase zurücknehmen | ändern, eng begrenzen | M5 · [#97](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/97) | offen (E-3) |
| LVL-1 | Editor | übernehmen, auf V3-Validierung | M6 · [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103) | Editor beschlossen (B-2), Umfang offen (E-11) |
| LVL-2 | Eigene Level im Browser speichern | übernehmen | M6 · [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103) | offen (E-11) |
| LVL-3 | Dialogereignisse und Hotspots | ändern | M6 · [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103) | offen (E-5) |
| FMT-1 | `goblin-level-v3` und `goblin-level-package-v3` | ändern, höchstens als Import | M6 · [#128](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/128) | offen (E-4) |
| FMT-2 | Ältere Entwürfe v1 und v2 | streichen | keine | offen (E-4) |
| FMT-3 | Aufzeichnungen und Trainingsarchive | streichen, durch V3-Replay ersetzen | M5 · [#97](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/97) | alte Replays ausgeschlossen (B-22), Archive offen (E-6) |
| KI-1 | Gering und Mittel | ändern, neu umsetzen | M3 · [#125](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/125), M5 · [#100](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/100) | Stufen beschlossen (B-2, B-35, B-44) |
| KI-2 | Stark | verschieben, nur Desktop | nach M5 | Browser ausgeschlossen (B-44), Desktop offen (E-6) |
| KI-3 | Trainiert, vier Modelle | streichen, Modelle nicht übernehmen | keine | offen (E-6) |
| KI-4 | KI-Sperre und Mindeststufe je Level | verschieben | M6 · [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103) | offen (E-7) |
| KI-5 | Lokales Training und Autoplay | verschieben | nach M5 | Browsertraining ausgeschlossen (B-2), Werkzeug offen (E-6) |
| ANA-1 | Rundenanalyse | ändern | M5 · [#101](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/101) | offen (E-8) |
| ANA-2 | Zuschauen bei KI gegen KI | übernehmen | M5 · [#102](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/102) | Modus beschlossen (B-2), Bedienung offen (E-8) |
| AST-1 | Einheiten, Karte und Wracks im Laufzeitset | übernehmen nach Prüfung | M3 · [#124](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/124), M5 · [#101](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/101) | offen (E-9) |
| AST-2 | Übrige Stilsets und Kartenstudien | streichen | keine | offen (E-9) |
| SPR-1 | Deutsch, Englisch, Spanisch, Französisch | übernehmen, gestaffelt | M3 · [#124](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/124), M7 · [#130](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/130) | offen (E-10) |
| SPR-2 | Übersetzung durch Abgleich von Quelltexten | streichen | keine | offen (E-10) |

## Kampagnen und Missionen

**V2-Ist**

- Relay Line hat zwei, Scorched Earth zwölf Missionen in fester Reihenfolge ([`ui-v2-flow.js:110`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/ui-v2-flow.js#L110-L116)).
  Alle 14 laufen auf 12 × 8 Feldern im Profil `FULL_CATALOG_v1` mit dem Ziel `core-and-escort`.
- Ein Sieg schaltet die nächste Mission frei. Der Fortschritt liegt je Kampagne im `localStorage`
  ([`ui-v2-flow.js:876`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/ui-v2-flow.js#L876-L887), [`ui-v2-flow.js:921`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/ui-v2-flow.js#L921-L930)). Gespeichert wird nur die Zahl freigeschalteter Missionen.
- Scorched Earth bringt Briefings in vier Sprachen mit. Elf der zwölf Missionen zeigen einen Dialog, sobald eine bestimmte
  Einheit handelt ([`scorched-earth.v3.json`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/unit-art/levels/scorched-earth.v3.json)).
- Daneben gibt es 16 migrierte Missionen ([`full-migrated-missions.v3.json`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/unit-art/levels/full-migrated-missions.v3.json)), fünf
  Vollkatalog-Missionen ([`catalog-full-levels.v3.json`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/unit-art/levels/catalog-full-levels.v3.json)) und vier symmetrische Missionen mit
  8 × 8 bis 24 × 24 Feldern ([`ai-training-missions.v3.json`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/unit-art/levels/ai-training-missions.v3.json)).

**Beschlossen:** Jede Mission hat genau eine von drei Zielarten (B-41). Für das Überleben zählen Truppen, Gebäude allein
reichen nicht ([DP-08](contract-baseline.md#dp-08--mission-zählung-wellen-und-budget)). Über Kampagnen gibt es keinen Beschluss.

**Empfehlung:** Missionsideen, Reihenfolge und Briefings übernehmen. Aufstellung und Balance neu prüfen, weil V3 andere
Einheitenwerte, Geländewerte und Siegregeln verwendet. Aus den Einzelmissionen nur solche wählen, die in M4 eine Regelwelle
zeigen. Erster Kandidat ist eine Atlas-Mission, weil sie alle 26 Typen enthält.

**Abnahme**

- KAM-1, KAM-2: Jede ausgewählte Mission besteht `Content.Load` und `Rules.ValidateStart`. Je eine Partie mit protokolliertem
  Seed endet mit Sieg und mit Niederlage.
- KAM-3: Ein Sieg schaltet genau die nächste Mission frei. Niederlage und Abbruch ändern nichts. Der Stand übersteht das
  Neuladen. Fehlender oder beschädigter Speicher zeigt einen Hinweis und verhindert das Spielen nicht.
- KAM-4: Zu jeder gewählten Mission steht fest, welche Regelwelle sie zeigt.

## Tutorials

**V2-Ist**

- T01 und T02 bilden die Tutorialkampagne. Ihr Fortschritt geht beim Verlassen oder Neuladen verloren
  ([`localization.js:880`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/localization.js#L880)). T03 ist nur über die Levelwahl erreichbar ([`README.md:20`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/README.md#L20)).
- Die Lektionen sind geskriptet, mit 10, 9 und 14 Schritten ([`scripts.v1.json`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/training/scripts.v1.json)). T01 übt Auswahl,
  Vorschau, Abbruch, Bewegung und BACK. T02 übt Phasenwechsel und Feuer. T03 übt Gelände, blockierte Sicht und Deckung.
- Die Lektionen haben ein eigenes Profil mit Trefferpunkten und eigenen Werten ([`training-model.js:3`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/training-model.js#L3-L11)). Für ihr Ziel
  `learning` gibt es in V3 keine Zielart.

**Beschlossen:** Fahrzeuge haben in V3 keine Trefferpunkte (B-32). Die Lernwerte aus V2 passen deshalb nicht. Zum Umfang des
Tutorials gibt es keinen Beschluss. [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129) plant einen Einstieg ohne Entwicklerhilfe.

**Empfehlung:** Lernziele übernehmen, Missionen mit V3-Regeln neu bauen. T03 gehört in die Folge, weil direktes Feuer freie
Sicht braucht (B-25). Der BACK-Schritt in T01 hängt an E-3.

**Abnahme**

- TUT-1, TUT-2: Eine Person ohne Vorkenntnis schließt jede Lektion ohne Hilfe ab. Beobachtung und Dauer stehen in [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129).
- Die Lektionen nutzen dieselben Regeln und Werte wie normale Missionen.
- Falsche Eingaben führen zu einer Erklärung. Jeder Schritt lässt sich abschließen oder neu beginnen.

## BACK

**V2-Ist**

- BACK nimmt Befehle einzeln zurück, solange die Phase läuft ([`command-history.js:74`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/command-history.js#L74-L105)). Ein Phasenwechsel leert den
  Verlauf ([`command-history.js:157`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/command-history.js#L157-L166)).
- Auch Schüsse lassen sich zurücknehmen. Der Wurf bleibt erhalten und gilt für den nächsten Schuss
  ([`command-history.js:107`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/command-history.js#L107-L119), [`catalog-full-runtime.js:377`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/catalog-full-runtime.js#L377-L430), Test [`full-shared-phases.test.mjs:179`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/tests/full-shared-phases.test.mjs#L179)). Die Würfe
  folgen der Reihenfolge und sind an kein Ziel gebunden. Nach einer Rücknahme ist der nächste Wurf also bekannt und lässt sich
  auf ein anderes Ziel anwenden.
- Ein ausgelöstes Missionsereignis macht die vorherigen Befehle der Phase endgültig ([`command-history.js:60`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/command-history.js#L60-L67)).
- Iron Dust V2 bietet kein BACK ([`localization.js:1077`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/localization.js#L1077)).

**Beschlossen:** Zu BACK gibt es keinen Beschluss. [#97](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/97) sieht eine gesonderte Bewertung gegen Replay und Multiplayer vor.
Der Vertrag kennt keine Rücknahme. Jeder angenommene Schritt erhöht die `StateVersion` um eins
([Verträge §3](contracts.md#3-regelkern-und-projektion)), der `MatchRecord` hält die Schritte geordnet fest
([§8](contracts.md#8-replay-und-determinismus)). Echte RNG-Daten und künftige Würfe bleiben verborgen
([DP-09](contract-baseline.md#dp-09--informations--und-simulationsgrenze)).

| Variante | Wirkung | Folge |
|---|---|---|
| A · kein BACK | Vorschau und Abbruch vor der Bestätigung | keine Vertragsänderung, bestätigte Fehlklicks bleiben endgültig |
| B · begrenztes BACK | nur lokale Partie, nur eigene Befehle der laufenden Phase, nur bis zum letzten Wurf oder Missionsereignis | Vertragsänderung für Version, Aufzeichnung und Uhr |
| C · BACK wie V2 | auch nach Würfen | gibt den nächsten Wurf preis, steht gegen DP-09 |

**Empfehlung:** M3 mit Variante A abnehmen. Danach anhand der Fehlklicks aus [#126](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/126) über B entscheiden. C nicht übernehmen.

**Abnahme**

- Variante A: Vor jedem Befehl sind Ziel, Kosten und mögliche Folgen sichtbar. Abbruch ändert weder Zustand noch RNG.
- Variante B zusätzlich: Nach der Rücknahme entspricht der Spielzustand samt RNG dem Stand vor dem Befehl. Nach einem Wurf oder
  Missionsereignis ist BACK gesperrt. Speichern, Replay und Uhr sind mit eigenen Fällen geprüft.

## Editor und eigene Level

**V2-Ist**

- Karten sind 6 bis 24 Felder breit und 5 bis 24 Felder hoch ([`editor-draft.js:13`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/editor-draft.js#L13-L15)). Der Editor prüft Gelände, Belegung,
  Kern, Fracht und Ereignisse ([`editor-draft.js:54`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/editor-draft.js#L54-L165)) und startet ein Probespiel ([`editor-ui.js:444`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/editor-ui.js#L444-L448)).
- Gespeicherte Level und Arbeitsstand liegen getrennt im `localStorage` ([`saved-levels.js:2`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/saved-levels.js#L2-L3)). Beschädigte Daten und
  Konflikte werden abgelehnt ([`saved-levels.js:4`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/saved-levels.js#L4-L32)). Das Speichermodul hat keine Funktion zum Löschen gespeicherter Level.
- Dialoge reagieren auf handelnde, bewegte oder zerstörte Einheiten und auf Hotspots ([`level-events.js:20`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/level-events.js#L20-L31)). Die
  Kampagnen nutzen davon nur „Einheit handelt“.
- Verstärkungen folgen einer festen Vorlage mit genau zwei Wellen ([`catalog-waves.js:11`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/catalog-waves.js#L11-L24)).

**Beschlossen:** Der Editor gehört zum Browserumfang (B-2). Missionstrigger kennen Aktivierungsgrenzen, zerstörte Einheiten und
abgeschlossene Wellen. Ihre Aktionen sind Welle freigeben, Limit entfernen und Gelände ändern
([DP-08](contract-baseline.md#dp-08--mission-zählung-wellen-und-budget)). Dialoge, „Einheit handelt“ und Hotspots fehlen dort.
Nach [Vertrag §7](contracts.md#7-content-und-editor) nutzt der Editor dieselbe Validierung wie das Spiel.

**Empfehlung:** Bedienumfang aus V2 übernehmen, V3-Wellen und V3-Trigger ergänzen, Löschen nachrüsten. Dialoge als reine Anzeige
neben der Mission führen, damit sie weder Regeln noch Replay beeinflussen. Vor [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103) prüfen, ob öffentliche Spielereignisse
als Auslöser genügen.

**Abnahme**

- LVL-1: Neue Mission anlegen, prüfen, starten und zum Editor zurückkehren. Fehler nennen denselben Feldpfad wie beim Spielstart.
- LVL-2: Speichern, Neuladen, Umbenennen und Löschen funktionieren. Bei vollem oder beschädigtem Speicher bleibt der offene
  Entwurf erhalten und lässt sich exportieren.
- LVL-3: Ein Dialog erscheint einmal. Mit und ohne Dialog entstehen dieselben Zustände und Würfe.

## Formate

**V2-Ist**

- `goblin-level-v3` ist JSON mit Größe, Ziel, Gelände und Einheiten. `goblin-level-package-v3` bündelt mehrere Level mit
  eindeutigen IDs ([`editor-draft.js:183`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/editor-draft.js#L183-L203)). Importe sind auf 65.536 Zeichen begrenzt ([`editor-draft.js:6`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/editor-draft.js#L6)).
- Die Kampagnendateien sind Arrays mit zwei bzw. zwölf Missionen. V2 prüft die Länge, liest jeden Eintrag einzeln
  und ordnet die Missions-ID nach Kampagne und Index zu ([Laden](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/ui-v2-flow.js#L895-L900),
  [ID-Liste](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/ui-v2-flow.js#L111-L115), [Zuordnung](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/ui-v2-flow.js#L917)).
  Als Gesamtdokument überschreitet [Scorched Earth](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/unit-art/levels/scorched-earth.v3.json)
  mit 70.859 Zeichen im Git-Stand bereits das V2-Editorlimit.
- Build 29 las laut Changelog auch v1 und v2 ([`CHANGELOG.md:45`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/CHANGELOG.md#L45)). In Build 33 akzeptiert die Prüfung nur v3
  ([`editor-draft.js:56`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/editor-draft.js#L56)).
- Beendete Partien lassen sich je nach Missionsprofil als Trainingsarchiv exportieren ([`ui-v2-flow.js:2121`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/ui-v2-flow.js#L2121-L2125)). Ein
  Spielstand zum Fortsetzen wurde im Code nicht gefunden.

**Beschlossen:** Alte JS-Replays werden nicht unterstützt (B-22, DMG-D3). V3 lädt derzeit `goblin.content.v1`
([Goblin.Content](../src/Goblin.Content/README.md)). Einen Beschluss zum Levelimport gibt es nicht. Das „v3“ im Altformat
bezeichnet eine Formatversion von V2 und keine Verwandtschaft mit GOBLIN V3.

**Bekannte Hürden für einen Levelimport**

Gezählt wurden 42 Level: 16 migrierte, 5 Vollkatalog, 4 symmetrische, 2 Relay Line, 12 Scorched Earth und 3 Lektionen.

| Punkt | V2-Daten | V3 | Folge |
|---|---|---|---|
| Straße | eigener Geländetyp, in 31 von 42 Leveln | Merkmal `road` auf einem Grundgelände | Grundgelände fehlt in der Quelle und muss gewählt werden |
| Ziel | `core-and-escort` in 35, `eliminate-opponent` in 4, `learning` in 3 Leveln | `CoreAndDefenders`, `Elimination` | erste zwei ähnlich, Gebäude und Wellen zählen anders; `learning` ohne Gegenstück |
| Dialoge | in 11 Leveln | kein Gegenstück | gehen ohne Lösung für E-5 verloren |
| Koordinaten | Spalte und Zeile mit versetzten Zeilen | axial (`q`, `r`) | Umrechnung für odd-r ist beschrieben ([C1-GEOM](contract-baseline.md#exakte-koordinaten-und-supercover-geometrie-c1-geom)) |
| ID | fehlt in den 14 Kampagnenleveln, steht im Programmcode | Pflicht | stabile Zuordnung je Kampagne und Index prüfen |
| Seiten | `player` und `enemy` | Sitze mit Rolle und Startseite | Rollen und Startseite ausdrücklich setzen |

**Empfehlung:** In [#128](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/128) je ein Level mit Straße, Fracht, Wellen und Dialog prüfen. Ein Import meldet jede Lücke und ergänzt
nichts still. Für beide Arrays beim erneuten Import dieselben 14 IDs gegen die V2-Liste prüfen. Fehlende, zusätzliche oder vertauschte Einträge anhand der Referenzinhalte melden. Für 14 Kampagnenmissionen kann die Neuanlage im V3-Editor günstiger sein als ein Konverter. v1 und v2 entfallen,
weil schon Build 33 sie ablehnt.

**Abnahme**

- FMT-1: Dieselbe Datei ergibt denselben Digest. Unbekannte Felder, fehlende Werte und nicht abbildbare Ereignisse führen zu einer
  Meldung mit Feldpfad. Ein importiertes Level lässt sich im V3-Format exportieren und unverändert wieder laden.
- FMT-2: v1- und v2-Dateien werden mit verständlicher Meldung abgelehnt.
- FMT-3: Save und Replay aus [#97](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/97) sind abgenommen. Altarchive werden mit klarer Meldung abgelehnt.

## KI

**V2-Ist**

- Für beide Seiten sind Gering, Mittel und Stark registriert ([`full-standard-seat-owner.mjs:154`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/full-standard-seat-owner.mjs#L154-L162)). Gering und Mittel wählen
  nach Regeln ([`full-catalog-difficulty.mjs:67`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/src/core/full-catalog-difficulty.mjs#L67), [`full-catalog-difficulty.mjs:128`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/src/core/full-catalog-difficulty.mjs#L128)). Stark sucht voraus und
  kann auf großen Karten lange rechnen ([`README.md:29`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/README.md#L29)).
- „Trainiert“ nutzt je Seite ein Modell, getrennt für Vollkatalog und Iron Dust V2 ([`CONTENT-NOTICES.md:11`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/docs/CONTENT-NOTICES.md#L11-L15)). Ein Vorteil
  in der Spielstärke ist nicht belegt ([`README.md:29`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/README.md#L29)).
- Ein Level kann KI verbieten oder eine Mindeststufe verlangen ([`scenario-profile-manifest.js:105`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/scenario-profile-manifest.js#L105-L123)). Kein mitgeliefertes
  Level setzt eine Mindeststufe.
- Training und Autoplay laufen lokal über Node und PowerShell. Trainiert wird nur die Wahl des Feuerziels
  ([`AI-TRAINING.md:3`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/docs/AI-TRAINING.md#L3)). Dafür liegen zwölf Karten bei ([`README.md`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/training-levels/README.md)).

**Beschlossen**

- Browser: Mensch gegen KI und KI gegen KI, regelbasiert höchstens Mittel, kein Training (B-2, B-35).
- Planungszeit je Phase: Gering 250 ms, Mittel 2000 ms, Stark 10000 ms und nicht im Browser, Trainiert 2000 ms nur nach Nachweis
  (B-44, [AI-01](contract-baseline.md#ergänzung-ai-01--phasenbudget-und-uhrkopplung)). Die Werte sind weich und ungemessen.
- Mensch und KI kennen dieselben offenen Informationen (B-35). Tarnung wie in V2 ist zurückgestellt.

Stark entfällt damit im Browser gegenüber V2. Das sollte im Veröffentlichungstext stehen.

**Empfehlung:** Code und Gewichte nicht übernehmen. Das geprüfte Angreifermodell ist an V2-Engine und Profil gebunden
([`full-attack-2a.mjs:9`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/src/core/full-attack-2a.mjs#L9-L12)). Taktische Fälle aus V2 dienen als Ideen für [#127](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/127). Training nach M5 neu bewerten, wie
V-26 vorschlägt. Die Mindeststufe erst mit dem Editor klären. Die `MissionDefinition` hat dafür kein Feld.

**Abnahme**

- KI-1: Die KI gibt nur legale Befehle, beendet jede Phase und hält Budget und Abbruch ein. Vergleich nach [#127](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/127) mit
  getauschten Seiten und festen Seeds.
- KI-2: Auf dem Desktop messbarer Vorteil gegen Mittel im selben Verfahren. Der Browser bietet Stark nicht an.
- KI-3: Eine spätere Aufnahme braucht ein V3-Modell mit belegten Trainingsdaten, Messung im Zielbrowser und Vergleich gegen Mittel.
- KI-4: Eine gesperrte Auswahl nennt den Grund. Die Grenze gilt auch nach Import und Neustart.
- KI-5: Eigener Auftrag mit Nutzen, Kosten und Abbruchkriterium.

## Analyse und Zuschauen

**V2-Ist**

- Die Rundenanalyse zeigt die letzte vollständige Runde und den abgeschlossenen Teil der Endrunde ([`CHANGELOG.md:26`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/CHANGELOG.md#L26)). Je nach
  Sicht gibt es zu einer Aktion Karte, Weg, Ziel, Ergebnis und den aufgezeichneten Grund ([`round-analysis-ui.mjs:22`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/round-analysis-ui.mjs#L22-L103)).
- Alternativen und Wertungen fehlen in der Spielersicht ([`round-view-producer.mjs:47`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/round-view-producer.mjs#L47)). Zuschauer und die Auswertung nach
  Missionsende können die aufgezeichneten Entscheidungen einsehen ([`README.md:21`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/README.md#L21)).
- Bei KI gegen KI gibt es Pause, Fortsetzen, Neustart und Verlassen ([`ui-v2-flow.js:352`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/ui-v2-flow.js#L352-L364)).

**Beschlossen:** KI gegen KI gehört zum Umfang (B-2). Karte und Einheiten sind für beide Seiten offen (B-18). Zur Rundenanalyse gibt
es keinen Beschluss. Der `AgentPlan` im [Vertrag](contracts.md#ids-werte-records-und-geschlossene-varianten) enthält Befehle und keine
Gründe.

**Empfehlung:** Zuerst einen Rundenverlauf aus vorhandenen Ereignissen und Replay bauen. Gründe und Alternativen der KI später als
Diagnose ergänzen, getrennt von Regeln und Aufzeichnung. Pläne der gegnerischen KI bleiben bis zum Ende der Partie verborgen.

**Abnahme**

- ANA-1: Jede Aktion der letzten Runde ist mit Ausgangsort, Ziel, Wurf und Folge nachvollziehbar. Die Ansicht ändert weder Zustand
  noch RNG. Während der Partie zeigt sie keine Pläne des Gegners.
- ANA-2: Eine ganze Partie KI gegen KI läuft bis zum Ergebnis. Pause stoppt die Suche. Nach dem Verlassen läuft keine Berechnung weiter.

## Assets

**V2-Ist**

- Im Spiel ist das Set `02-technical-illustration` fest eingestellt ([`unit-visuals.js:6`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/unit-visuals.js#L6)). Es enthält Bilder für 26 Einheiten,
  Kartensymbole für beide Seiten und Wracks. Geländekacheln liegen getrennt ([`manifest.json`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/terrain-tiles/manifest.json)).
- Die elf Bildsets belegen rund 80 MB, das Laufzeitset davon 27 MB. Alle Dateien unter `assets/` umfassen rund 120 MB. Die übrigen
  Sets sind historisch, dienen der Galerie oder als Fallback ([`README.md`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/unit-art/README.md)).
- Die Hinweise nennen mit ChatGPT erzeugte Bilder der Einheitenbibliothek. Die Rechte an den Bildvorlagen wurden nicht unabhängig
  geprüft. V2 erscheint als nichtkommerzielle öffentliche Vorschau ([`CONTENT-NOTICES.md:5`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/docs/CONTENT-NOTICES.md#L5-L9)).
- Der Commit enthält keine Audio- oder Schriftdateien in gängigen Formaten.

**Beschlossen:** Nichts. Quelle, Übernahme, Größe und Git LFS sind offen (O-5, U-7, U-14).

**Empfehlung:** Nur Laufzeitset, Gelände und Markierungen als Kandidaten führen. Mit den Motiven für [#121](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/121) beginnen. Je Datei
Quelle, Hash und Freigabe festhalten. V3 trennt Gebäuderuinen von Fahrzeugwracks (B-39). Ob die V2-Wrackbilder der Gebäude
dafür taugen, ist zu prüfen.

**Abnahme**

- AST-1: Jedes ausgelieferte Bild hat Herkunft, Hash und Freigabe. Alle 26 Typen sind in Kartengröße für beide Seiten
  unterscheidbar, auch ohne Farbe. Die Ladezeit bleibt im Zielwert aus [#99](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/99).
- AST-2: Im V3-Paket liegen keine ungenutzten Sets.

## Sprachen

**V2-Ist**

- Deutsch, Englisch, Spanisch und Französisch ([`localization.js:4`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/localization.js#L4)). Die Wahl folgt URL, gespeicherter Auswahl, Browsersprache
  und zuletzt Deutsch ([`localization.js:1185`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/localization.js#L1185-L1189)).
- Neue Ansichten nutzen Textschlüssel. Ältere Texte werden anhand des Quelltexts übersetzt ([`README.md`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/ui-copy/README.md)).
- Das Prüfskript bestätigt für das Textpaket CONTENT-02 200 übereinstimmende Schlüssel und Platzhalter in allen vier Sprachen
  ([`validate-locales.mjs`](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/ui-copy/validate-locales.mjs)). Sprachliche Qualität prüft es nicht.

**Beschlossen:** Logik, Darstellung und Lokalisierung bleiben getrennt ([Architektur](architecture.md#leitprinzipien), B-1). Umfang und
Zeitpunkt der Sprachen sind nicht beschlossen.

**Empfehlung:** Ab M3 nur Textschlüssel verwenden und Deutsch und Englisch pflegen. Spanisch und Französisch zu M7 ergänzen und
von sprachkundigen Personen prüfen lassen. Regelbegriffe neu abgleichen, weil V3-Regeln abweichen.

**Abnahme**

- SPR-1: Alle Schlüssel und Platzhalter sind je ausgelieferter Sprache vorhanden. Ein Sprachwechsel ändert keinen Spielzustand.
  Die längsten Texte passen in die kleinste unterstützte Ansicht.
- SPR-2: Jeder Anzeigetext kommt aus einem Schlüssel.

## Offene Entscheidungen

Die Entscheidung liegt beim Auftraggeber. Der Zeitpunkt ist ein Vorschlag.

| ID | Frage | Empfehlung | Spätestens |
|---|---|---|---|
| E-1 | Welche Kampagnen und Einzelmissionen kommen in V3? | beide Kampagnen neu abgestimmt, Einzelmissionen je Regelwelle | Einzelmissionen vor [#95](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/95), Kampagnen vor [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129) |
| E-2 | Ein Tutorial mit drei Lektionen statt zwei plus Einzellektion? | ja, mit V3-Regeln | vor [#129](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/129) |
| E-3 | BACK nach Variante A, B oder C? | M3 mit A, danach über B entscheiden | vor [#97](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/97) |
| E-4 | V2-Level importieren oder neu anlegen? | nach dem Befund aus [#128](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/128), v1 und v2 nicht | Abschluss [#128](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/128) |
| E-5 | Missionsdialoge und ihre Auslöser in V3? | ja, als reine Anzeige | vor [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103) |
| E-6 | Stark auf Desktop, trainierte KI und Trainingswerkzeug? | Stark nach M5 messen, V2-Modelle und Archive nicht übernehmen | nach [#102](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/102) |
| E-7 | KI-Sperre und Mindeststufe je Mission? | nur bei Bedarf des Editors | vor [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103) |
| E-8 | Umfang von Rundenanalyse und Zuschaueransicht? | Verlauf und Pause zuerst, KI-Gründe später | vor [#101](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/101) |
| E-9 | Welche Assets dürfen übernommen werden? | nur Laufzeitset, Gelände und Markierungen nach Herkunftsprüfung | vor [#124](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/124) |
| E-10 | Welche Sprachen zu welchem Zeitpunkt? | Deutsch und Englisch ab M3, alle vier zu M7 | vor [#124](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/124) |
| E-11 | Welcher Editorumfang und Speicher für eigene Level? | V2-Umfang plus Löschen, V3-Wellen und V3-Trigger | vor [#103](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/103) |

## Grenzen der Prüfung

- Gelesen wurden Code, Daten und Dokumente am genannten Commit. Das Spiel wurde nicht im Browser gespielt. Aussagen zur Bedienung
  stammen aus Code und README.
- Ausgewählte V2-Tests liefen in einem temporären Export. Sie belegen V2-Verhalten und keine V3-Konformität. Umfang und Ergebnis
  stehen im PR.
- Die Levelzählung prüft nur die Struktur. Kein V2-Level wurde mit V3 geladen.
- Spielregeln, Einheitenbibliothek, Einstellungen, mobile Ansicht, lokaler Sitzwechsel und Verteilung über Pages und itch.io sind
  nicht Teil dieser Matrix. Vor der Veröffentlichung verlangt die [Roadmap](plan.md#ausbau-und-freigabe) auch dafür eine Einordnung.
- Die Herkunftshinweise wurden gelesen. Das ersetzt keine Rechtsprüfung.
