# Vertragsbaseline – goblin.contracts.v1

Die freigegebene Baseline `goblin.contracts.v1` ist in [#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56) am Stand `8ac297cb` belegt. [#62](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/62) liefert die C#-Verträge.

Die folgenden Entwurfs- und Prüfvermerke dokumentieren den damaligen Stand. Für die spätere Freigabe gelten ausschließlich der ausgewählte Umfang und die Vorbehalte aus [#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56).

### Historischer Prüfstand

Stand: 2026-12-11. **Fachliche Beschlüsse konsolidiert, technische Formen zur unabhängigen Prüfung.**
Kein produktiver Freeze, keine ContractVersion, keine Code-/Mergefreigabe.
Auftrag [CONTRACT-1 #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17);
Feld-/Variantenkatalog [contracts.md §12](contracts.md#12-vollständiger-feld--und-variantenkatalog-c1-draft-11).

## 1. Grundlage und Abnahmegrenze

Basis main @ `1837df1e034f924a9e7c3c2bf2d37d0fe34720c9`, einschließlich PR #43, #45, #46, #49, #51, #53, #55, #57 und #59.
C1-DRAFT-11 konkretisiert die R1/S1/S2/S3-Lücken und verbundene P3 aus [C1-REV-B/#44](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/44#issuecomment-7593022411).
Die bereits gewählte Wiederaufnahme des letzten vollständigen Saves bleibt erhalten; Accepted wird nicht
nachträglich als crash-dauerhaftes Journal versprochen. Die positive Delta-Prüfung auf7217c31 schließt
C1-REV-B im geprüften Dokumentenbereich; keine technische Gesamtabnahme. C1-DRAFT-11 ergänzt die bestätigten
Startgrenzen S-01/S-02 und den unabhängig zu prüfenden Start-/Ereignis-/Checkpointkandidaten C1-START.
Die bestätigten FR-01…03 bleiben integriert; kein produktiver Freeze oder Implementierungsauftrag.
Die bestätigten Dialogentscheidungen vom09./10.12. sind mit Einzelbelegen in §9 übernommen.
Schreibumfang dieses Nachtrags genau contracts.md und contract-baseline.md. S-01/S-02 sind mit Beleg in Issue #48,
S-03 in Issue #50 übernommen. decisions.md und SPEC liegen außerhalb dieses Schreibbereichs; ihre separate
Synchronisation in DOC-SYNC #52/PR53 ist auf d3130f9 von Codex geprüft und als main6ed0126 integriert;
#52 ist geschlossen (siehe §8). PR #57 baut auf main762c69e auf und ist seit [30227d1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/commit/30227d13488e4b20dee4fa89e6bb2ac92aa26a45)
als Dokumentationskandidat auf main integriert.
Keine Architektur-, Arbeitsmodell-, CI-, Setup- oder Produktänderung.
C1-CODE / [Issue #54](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/54) baut als separater
Dokumentationsnachtrag historisch auf PR51-Head33bc17ec3075cb65affdb8b8e2769870a95fbf29 auf.
[PR51 ist als e7d01e2 integriert](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/commit/e7d01e28fd9fa4c1d0a684def6634558904c3e29);
[PR55 als 762c69e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/commit/762c69ef218dfeadcafc5293801a90f2a6b5899a).
Nur Fehlerauswahl/Resultzuordnung und Prüffälle konkretisieren; Schema und gewählte §9-Fachregeln unverändert.
C1-VERSION/C1-BASE / [Issue #56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56) setzt auf
PR55-Head54f58049474479fb2e128ae1e4c3d19816867120 auf (historische Ausgangsbasis);
PR57 ist inzwischen auf main30227d1 integriert. Versionskennungen und Abnahme bleiben Kandidaten.
Der beauftragte P3-Nachtrag zu C1-REV-D/#58 konkretisiert lokale Bindungen und den Simulationskontext;
sein gezieltes Delta-Review und der persönliche Baselinebeschluss werden im Abnahmeblatt #56 getrennt geführt.
Daten-/Engineunterstützung/Konformitätsnachweis trennen, keine aktuelle Engine-/Modellzulassung behaupten.

Quellenstand: [SPEC-A #5](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/5),
[SPEC-B #9](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/9) mit Korrektur #16,
[SPEC-C2 #28](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/28) @349a7d5,
[SPEC-D #30](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/30) @4dd77bb,
[SPEC-E #31](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/31) @a66f092,
[SPEC-F #32](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/32) und
[SPEC-G #34](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/34) @2e189cf.
Für eindeutige Dateiinhalte gilt der genannte Main-Commit, nicht ein nachträglich veränderter Branchname.
Original ausschließlich read-only @ `ce3f599fe294bd865315a2cfc7d3529e8e597b8c`:
[Einheiten-/Target-Daten](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/assets/unit-art/rules/unit-profiles.v1.json),
[Terrain](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/terrain-rules.js).
Keine neue Behauptung einer Buchprüfung oder unveränderten OGRE-/Altspielparität.
SPEC-H-Sollnachführung aus [#37](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/37), PR #38…40, ist in der
Basis integriert und nach Korrekturen von Codex nachgeprüft. Das ersetzt keine unabhängige technische C1-OPEN-08-Abnahme.

FIR-/DMG-Soll [#20](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/20) und B-18…25 bleiben gültig:
offene Information, drei Phasen/freiwilliges Ende, Kernziel, PCG32, benannte automatische Ergebnisse ohne Ziehung,
direktes Feuer mit LoS und korrigierte CRT-Zelle1:1/W6=5=X.
Ist-SPEC, freigegebenes Soll, technische Form und ausgeführter Nachweis bleiben getrennte Status.
Der Schlussabgleich ist ein Dokumentationsreview, kein neu ausgeführter Spiel-/Browser-/Balance-/Serializernachweis.

## 2. Erster Kern: Empfehlungen zur fachlichen Auswahl

### Konkrete Auswahlvorlage: Erstprofil A

Historische PA-01…07/Fünf-Typen-Vorlage ist [im Stand C1-DRAFT-6](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/7c8460cd58982bcb56f1437a8d18b394c9b4d964/docs/contract-baseline.md#konkrete-auswahlvorlage-erstprofil-a)
erreichbar. Sie wurde nicht als Pflichtumfang gewählt. Der Auftrag wurde auf die vollständige Baseline erweitert;
DP-01…12 und Restpakete bestimmen nun §9. Keine zweite konkurrierende Regelliste oder alte PA-Defaults.
Ein späteres kleines Implementierungspaket darf schrittweise liefern, aber keine gewählte Variante heimlich ändern.

C1-OPEN-01…07 (Typen/Waffen/Gelände, Schaden/Transport, Belegung/LoS, Ziele, A0, Uhr/RNG) sind im in §9 belegten
Umfang beantwortet. Ihre alten Frageformulierungen sind keine erneut erforderlichen Freigaben.
**FR-01…03 sind fachlich beantwortet** (Belege in §8/§9). C1-OPEN-08 ist durch die in C1-BASE belegten
Teilreviews einschließlich G-02 im benannten Dokumentenumfang geprüft. Rest: gezieltes Review des P3-Nachtrags,
Bindung des endgültigen integrierten Stands und persönlicher Baselinebeschluss. Es wird keine Vollständigkeit des gesamten künftigen Spiels behauptet.

## 3. Abhängigkeit der Vertragsfamilien

| Familie | Ausgewählter Umfang / technische Form | Reststatus nach C1-BASE |
|---|---|---|
| IF-01 IDs/Start | alle 26 Typen, Systemslots, beide Infanteriemodelle, Standardstart/Cargo, Straße, ganzzahlige SetupCost | C1-GEOM/C1-PATH im benannten Umfang geprüft; G-01/G-02 im benannten Umfang geprüft, P3-Delta/G-03/G-04 nach C1-BASE; Sonderstarts ausgeschlossen |
| IF-02 Command/Event/View | gewählter Weg, Angriff/Fläche, Transport, Engineering/Ram, Reste/Umwelt, genau ein Missionsziel | Soll-/Wirkungsabgleich REV-C und C1-CODE geprüft; G-02 im benannten Umfang geprüft; gezieltes P3-Delta-Review nach C1-BASE |
| IF-03 Rules/Projektion | atomarer ganzer Schritt, reine Vorprüfung, eindeutige Ursachen/Verbrauch | Start-/Grenzkandidat unabhängig geprüft; echte private State-/Rules-Konformität im nachfolgenden Implementierungsauftrag |
| IF-04 Session/Query | Cursor≠StateVersion, exakte Seq/Receipt, Full-View, ValidateAttack/Move/Ram | REV-B/C1-CODE/G-01 geprüft; lokale Ergebnis-/Streambindung als P3-Nachtrag, echte Session-/Wire-Konformität später |
| IF-05 Agent | kooperativ, Planbindung, BestSoFar/EndPhase-Fallback, aggregiertes Phasenbudget | REV-B/G-02 im benannten Umfang geprüft; reale Laufzeit-/Abbruchnachweise später |
| IF-06 Simulation | offene Sicht, eigener Zustand/Such-RNG | G-02 im benannten Umfang geprüft; Handlungssitz/Horizont im P3-Nachtrag, echte Konformität später |
| IF-07 Content/Replay | geschlossener Snapshot mit Regeln/Preisen, Kanonisierung/PCG, vollständiger aktueller Save | C1-VERSION/G-01 geprüft; reale Serializer-/Start-/Replay-CT nach separater Implementierungsfreigabe |
| IF-08 Uhr | NoClock/PerActivation120 s, EndActivation, Deadline/Pause/Restore | REV-B im benannten Dokumentenumfang abgeschlossen; reale Uhr-/Restorekonformität später |
| IF-11 Hostfähigkeiten | Browser≤Medium, Trainiert nur belegt, Preflight | Modell-/Versionszulassung in G-01/G-02 geprüft; reale Ressourcen-/Abbruch-/WASM-Nachweise nach Implementierungsfreigabe |

### Vollständigkeitsziel und Verhältnis zum ersten Spielprofil

Vollständig bezeichnet den benannten Vertragsumfang einschließlich aller gewählten Feld-/Variantenfamilien.
Es ist keine Zusage jeder denkbaren späteren Regel und keine Freigabe sämtlicher Konsumenten.
Nicht enthalten: verdeckte Profile, Training, zusätzliche KI-Bibliotheken/Modelle, nichtstandardisierte Anfangsschäden/
Rabatte, beliebige Missionsscripts oder weitere Mehrkern-/Eskortziele.
Keine generischen Payloads als Ersatz für unvollständiges Design. Zurückgestelltes bleibt ausdrücklich unsupported.

## 4. Vorgeschlagene Daten- und Ereignisformen

Der einzige vollständige Katalog steht in contracts.md §12. Die folgenden Zuordnungen konkretisieren die Migration,
statt eine zweite konkurrierende API zu definieren.

| Gegenstand | C1-DRAFT-11-Form | Wichtigste Invariante |
|---|---|---|
| Gewählter Weg | Command.Move.path; ValidateMove/ValidateRam; PathPreview | ohne Start, vollständig legal; Ram inkl. Impact mit Endposition davor |
| Gelände/Objekte | TerrainCell.road, TerrainDefinition.ground; WreckView/RuinView | Straße Overlay, Reste keine lebende Einheit und kein Ersatzgrundgelände |
| Schaden/Erholung | Disabling für Fahrzeuge/Gebäude ohne HP, FixedInfantry.stages; RecoveryState; System.environmentLoss | keine HealthRestored; Umweltverlust ohne fingierte Slot-X |
| Rechte | WeaponUse.lastTarget, MovementUse, EngineeringUse, CarrierUse | U07-Zielbindung/Einmalbewegung/Drohnentransfer über Restore erhalten |
| Mission | GoalDefinition Core/CoreAndDefenders/Elimination, goal singular | Ergebnispriorität nicht im Client rekonstruieren |
| Wellen | earliest, release, geordnete WaveUnits/Feldkandidaten; WaveView.attempts/nextAttempt | ganze Welle oder warten, maximal 3 tatsächliche Versuche |
| Once | WaveResolved.result, MissionTerrainTransition; TriggerActionSkipped | Fired/Versuche/Freigaben persistiert, kein Refire bei Laden |
| Budget | SetupCost PerUnit/PerInitialSquad; ForceBudget.maximum | Initial+alleWellen+Cargo, UnitId genau einmal |
| Runtime | Clock-Save aktiver Token/Rest; AI-Allowances und Phase-Rest; RuntimeStatus | NoClock-Pause darstellbar, keine neuen Budgets beim Restore |
| Folgen | EnvironmentLoss/EffectCause, Wreck/RuinCreated/Removed, BridgeCollapsed | vollständige Effekte vor Missionsende, kein doppelter Verlust |

**Tread-Commandausgestaltung (technischer Vorschlag):** genau ein Beitrag pro Tread-Attack, einzelne Waffen nacheinander
einreichen und prüfen. Entspricht den in DP-04 gewählten getrennten Angriffen/Würfen; UI kann eine Befehlsfolge
vorbereiten. Dadurch kein ungeklärter Batch mit nutzlosen Würfen nach Treads 0. CRT-Kombination bleibt eine Attacke
mit mehreren Beiträgen, U07-Ausnahme erlaubt zwei einzelne A3-Tread-Angriffe. Unabhängig reviewen.

**Technisch zu prüfende feste Ordnung:** Kanonische Kartenfeldlisten nach (r,q), IDs ordinal. Axiale Nachbarordnung und exaktes
Supercover: C1-GEOM (§5); automatische Wege ausschließlich C1-PATH (§5), gewählte andere legale Wege unverändert.
U13-Auswertung gemäß C1-U13: Zentrum vor Nachbarn in C1-GEOM-Indexordnung0…5, nicht nach (r,q);
Units je Feld nach UnitId. Erholungswürfe nach UnitId, Systemkomponenten behalten Definitionsreihenfolge. Diese technischen Ordnungen sind keine persönlich bestätigten Wire-/C#-Detailentscheidungen.

Wellen in Missionsreihenfolge, innerhalb Welle vollständige konfliktfreie Belegung suchen: erster vollständiger
Kandidatenindex-Vektor in Definitionsreihenfolge, der für alle ausgeschifften Einheiten passt.
Kein Greedy-Fehlversuch, wenn ein anderer erlaubter vollständiger Vektor existiert; spätere Wellen nutzen nur noch
freie Felder. Aufstell-/Transfer-/Wellenprüfung löst keine Fahrgefahr aus. C1-START konkretisiert die Start-/Aktivierungsgrenzen
(Erholung, Once-Kette, Eintritt und abschließende Zielprüfung) gemäß S-01/S-02 als technischen Kandidaten;
kein zirkulärer Trigger, kein zusätzlicher Eintritt außerhalb des bestätigten Fensters.

### Typisierte Nachrichtenbeispiele

Diese Fragmente erläutern Tags/Zahl-/Feldform, sind **keine kompletten Missionen oder ausgeführten Tests**.
Move-Beispiel setzt freien passierbaren Weg, Budget und korrekte Phase voraus, Ram-Beispiel ein dort zulässiges
Fahrzeugziel. Legale Query/Apply-Ergebnisse können erst aus einer vollständigen freigegebenen Fixture folgen.

<!-- C1-EXAMPLE:Command -->
Gewählter Move:

```json
{
  "kind": "Move",
  "unitId": "tank-a",
  "path": [
    {
      "q": 1,
      "r": 0
    },
    {
      "q": 2,
      "r": 0
    }
  ]
}
```

<!-- C1-EXAMPLE:Command -->
Ram-Weg mit Impact; tatsächliches Ende (1,0):

```json
{
  "kind": "Ram",
  "unitId": "goblin-a",
  "targetId": "tank-b",
  "path": [
    {
      "q": 1,
      "r": 0
    },
    {
      "q": 2,
      "r": 0
    }
  ]
}
```

<!-- C1-EXAMPLE:GoalDefinition -->
Genau ein Missionsziel:

```json
{
  "kind": "CoreAndDefenders",
  "id": "goal",
  "attacker": "a",
  "defender": "b",
  "coreId": "core-b"
}
```

<!-- C1-EXAMPLE:TriggerCondition -->
Expliziter Wellen-Endzustand:

```json
{
  "kind": "WaveResolved",
  "waveId": "wave-b1",
  "result": "Discarded"
}
```

<!-- C1-EXAMPLE:TriggerAction -->
Geschlossener Geländeübergang:

```json
{
  "kind": "ChangeTerrain",
  "hex": {
    "q": 2,
    "r": 0
  },
  "transition": "BridgeToRiver"
}
```

<!-- C1-EXAMPLE:EngineeringJob -->
Ruine getrennt vom bergbaren Wrack:

```json
{
  "kind": "ClearRuin",
  "ruinId": "ruin-core-b"
}
```

<!-- C1-EXAMPLE:AiPhaseBudgetSave -->
Kein neues Budget bei Resume:

```json
{
  "seatId": "a",
  "activation": {
    "seatId": "a",
    "number": "3"
  },
  "phase": "Fire",
  "profileId": "medium",
  "allowance": "2000",
  "remaining": "350"
}
```

<!-- C1-EXAMPLE:RuntimeClockSave -->
37 s statt voller120 s nach Restore:

```json
{
  "policy": {
    "kind": "PerActivation",
    "allowance": "120000",
    "disconnect": "KeepClockRunning"
  },
  "activation": {
    "kind": "Some",
    "value": {
      "seatId": "a",
      "activation": "3"
    }
  },
  "remaining": {
    "kind": "Some",
    "value": "37000"
  },
  "paused": true
}
```

<!-- C1-EXAMPLE:UnitCondition -->
Gemeinsame Form für deaktiviertes Fahrzeug oder Gebäude; Kategorie separat:

```json
{
  "kind": "Disabling",
  "status": "Disabled",
  "recovery": {
    "kind": "Some",
    "value": {
      "kind": "Combat",
      "readyFrom": {
        "seatId": "a",
        "number": "5"
      }
    }
  }
}
```

<!-- C1-EXAMPLE:AreaRequest -->
Bewegungsstufe ausdrücklich wählen; reine Vorschau:

```json
{
  "kind": "Movement",
  "unitId": "skimmer-a",
  "stage": "Gev"
}
```

<!-- C1-EXAMPLE:AreaResult -->
Geometrischer Weg bei nominalem Budget; keine Ausführungszusage:

```json
{
  "kind": "Movement",
  "unitId": "skimmer-a",
  "stage": "Movement",
  "origin": {
    "q": 0,
    "r": 0
  },
  "nominalBudget": 3,
  "cells": [
    {
      "hex": {
        "q": 1,
        "r": 0
      },
      "preview": {
        "path": [
          {
            "q": 1,
            "r": 0
          }
        ],
        "entryCost": 1,
        "end": {
          "q": 1,
          "r": 0
        },
        "stop": {
          "kind": "ChosenEnd"
        },
        "risks": []
      }
    }
  ]
}
```

<!-- C1-EXAMPLE:AreaResult -->
Geometrische Sichtfelder; insbesondere keine Beobachterberechtigung:

```json
{
  "kind": "LineOfSight",
  "unitId": "building-a",
  "origin": {
    "q": 0,
    "r": 0
  },
  "cells": [
    {
      "q": 1,
      "r": 0
    }
  ]
}
```

<!-- C1-EXAMPLE:CommandEnvelope -->
Neue Absicht ist an die aktuelle Runtimeepoche gebunden:

```json
{
  "matchId": "00000000-0000-4000-8000-000000000001",
  "runtimeEpoch": "00000000-0000-4000-8000-000000001001",
  "seatId": "a",
  "clientSeq": "8",
  "expectedStateVersion": "7",
  "command": {
    "kind": "EndPhase"
  }
}
```

<!-- C1-EXAMPLE:QueryEnvelope -->
Queryschnitt enthält Regel- und Runtimeversion:

```json
{
  "matchId": "00000000-0000-4000-8000-000000000001",
  "seatId": "a",
  "stateVersion": "7",
  "runtime": {
    "epoch": "00000000-0000-4000-8000-000000001001",
    "revision": "4"
  },
  "query": {
    "kind": "Areas",
    "request": {
      "kind": "LineOfSight",
      "unitId": "tank-a"
    }
  }
}
```

<!-- C1-EXAMPLE:StreamItem -->
Resume-Barriere auf neuem Stream, hier ohne Uhr:

```json
{
  "kind": "Synchronized",
  "cursor": {
    "epoch": "00000000-0000-4000-8000-000000002002",
    "position": "3"
  },
  "runtime": {
    "stamp": {
      "epoch": "00000000-0000-4000-8000-000000001002",
      "revision": "0"
    },
    "stateVersion": "7",
    "paused": true,
    "agents": []
  },
  "clock": {
    "kind": "None"
  }
}
```

<!-- C1-EXAMPLE:HostRestoreResult -->
Lokale Restore-Ablehnung, kein nutzbarer Teilhost:

```json
{
  "kind": "Invalid",
  "issues": [
    {
      "code": "InvalidValue",
      "path": [
        {
          "kind": "Field",
          "name": "stateVersion"
        }
      ],
      "inputId": {
        "kind": "None"
      },
      "rule": {
        "kind": "None"
      }
    }
  ]
}
```

## 5. Technische Festlegungen des Kandidaten

### Identität, Versionen und Datenbesitz

- IDs sind getrennte Werttypen, keine austauschbaren Strings. Für Regel-/Content-IDs gilt
  `[A-Za-z0-9][A-Za-z0-9._:-]{0,95}`, Vergleich ordinal und groß-/kleinschreibungsabhängig.
  Match-/Strom-Epochen sind nichtleere UUIDs. Keine lokalen Pfade oder lokalisierten Anzeigenamen als Identität.
- Zustandsversion, ClientSeq, Cursorposition und Aktivierungsnummer sind getrennte nichtnegative uint64-Werte.
  Auf JSON/Wire als Dezimalstrings ohne führende Nullen, damit JavaScript sie nicht oberhalb 2^53 rundet.
  Erster ClientSeq-Wert ist 1; Zustandsversion und Cursorposition beginnen bei 0. Überlauf ist ein technischer Fehler,
  keine Rücksetzung auf 0 und keine neue Partie durch Zufall.
- Öffentlicher Cursor: `StreamEpoch + Position`, an Match und berechtigten Sitz gebunden. Er ist keine Regelversion.
  Andere Epoche, fremder Sitz, zukünftige Position oder zu alter Cursor führen zu ausdrücklichem Resync.
- `MatchState` bleibt abstrakt und host-intern; Rules besitzt die Repräsentation einschließlich RNG.
  Die gemeinsame Zusammenfassung enthält Version/Status/aktive Seite/Phase, keine auslesbare generische Datenlast.
  Ein Fake darf eine andere interne Form haben. Frühere Zustände und zurückgegebene Snapshots bleiben unverändert.
- Öffentliche Records und Sammlungen besitzen unveränderliche Werte bzw. eigene Kopien. `IReadOnlyList` über einer
  nachträglich veränderten Fremdliste und `ReadOnlyMemory` über fremd beschreibbaren Bytes reichen nicht als Garantie.
- Ergebnisse unterscheiden laufend, Sieg/Niederlage und Unentschieden ausdrücklich. Ein leeres Gewinnerfeld wird nicht
  abhängig vom Aufrufer als laufend oder als Unentschieden interpretiert. Ziele/Ergebnispriorität folgen DP-08 und OBJ-REST.

### Geschlossene Ergebnisse und Fehlerkatalog zur Prüfung

Diese Formen konkretisieren C1-OPEN-08 **als technischen Vorschlag**, mit der ausgewählten Fachsemantik aus §9.
Ein fehlender Erfolgswert ist kein Fehlercode; ein Protokollfehler ist kein fachlich abgelehnter Spielzug.

| Vorgang | Vorgeschlagene geschlossene Ergebnisse |
|---|---|
| CreateMatch / Startvalidierung | Created(state,initialEvents) nach vollständigem ersten Beginn oder StartRejected(ValidationIssue[]); keine nutzbare Teilpartie bei Fehlern |
| Join | Joined mit erlaubter Sicht-/Writerinformation, RequestRefused oder MatchUnavailable |
| Submit | Accepted(Receipt), Rejected(Receipt), Stale(Receipt), Conflict, OutOfOrder, RequestRefused oder MatchUnavailable |
| Query | QueryResult.Success, StaleRuntime, StaleQuery, Rejected mit öffentlicher Rejection, RequestRefused oder MatchUnavailable |
| Subscribe-Start | Subscribed(Subscription) oder RequestRefused/MatchUnavailable; danach geordneter Strom; Resync bei Überlauf nur durch terminales End(reason=ResyncRequired) |

Accepted/Rejected/Stale sind die gespeicherten **Receipt-Varianten**; nur sie verbrauchen gemäß der beschriebenen
Sequenzpolicy eine erstmalige ClientSeq. Conflict und OutOfOrder sind Submit-Antworten, keine neuen gespeicherten
Receipts. RequestRefused bezeichnet einen ungültigen/unberechtigten Protokollrequest, MatchUnavailable ein nicht
verfügbares Match. Beide sind ohne Regel-/RNG-Wirkung und ohne Verbrauch einer autorisierten Sequenz.
Eine technische Ausnahme bzw. ein Transportabbruch bleibt davon getrennt; nach möglicherweise erfolgtem Commit gilt
die Retryregel. Es wird keine technische Störung als fachliches NE oder Rejected gespeichert.

Vorgeschlagene RequestRefused-Codes: InvalidFrame, UnsupportedContractVersion, UnsupportedVariant, Unauthorized,
WriterReplaced, HistoryChanged (Request aus verworfener, nicht gespeicherter Epoche), MatchPaused (neue Submits/Aktionsqueries bei Hostpause) und RequestLimitExceeded (explizite technische Frame-/Sammlungsgrenze). Unbekannte Felder/falsche Zahlform sind InvalidFrame; ein unbekannter Diskriminator ist UnsupportedVariant.
Fremde/ungültige Bindungen erhalten keine fremden Sequenz-, Versions- oder Matchinformationen. Nur eine berechtigte
Bindung darf erwartete Sequenzen bzw. aktuelle Versionen in OutOfOrder/Stale/StaleQuery erhalten. Die konkrete
Authentifizierung bleibt Transportaufgabe, die Berechtigungsprüfung gilt auch für Standalone.

| Vorgeschlagener fachlicher Code | Nachzuweisender Grund; Details nur soweit dem Sitz erlaubt |
|---|---|
| MatchEnded | Partie ist terminal |
| InactiveSeat | berechtigter Sitz ist für die angefragte Aktion nicht am Zug |
| WrongPhase | konkrete Aktion ist in der aktuellen Phase unzulässig |
| ActorUnavailable | Akteur fehlt, ist nicht verfügbar oder darf von diesem Sitz nicht benutzt werden |
| AbilityUnavailable | gewählte Fähigkeit/Instanz ist nicht vorhanden oder aktuell nicht einsetzbar |
| TargetUnavailable | Ziel ist unbekannt, nicht verfügbar oder kein zulässiges Ziel; keine unterschiedlichen Codes zur Offenlegung verborgener Einheiten |
| OutOfRange | konkrete Aktion verletzt die gültige Reichweiten-/Abstandsregel |
| LineOfSightBlocked | benötigte freie Sichtlinie fehlt |
| DestinationUnavailable | Zielzelle ist für die konkrete Bewegung, Aufstellung oder Terrainaktion nicht zulässig |
| PathUnavailable | der konkret gewählte Weg ist nach Profil unzulässig; ein anderer möglicher Weg ersetzt ihn nicht |
| BudgetExceeded | die konkrete Aktion überschreitet ihr verfügbares Einsatzbudget |
| InvalidContributionSet | Beiträge sind leer, doppelt oder als Zusammenstellung unzulässig |
| ProfileActionUnsupported | bekannte Vertragsaktion ist im gewählten Profil nicht enthalten |
| CargoCapacityExceeded | gewählte Ladung überschreitet die ausdrücklich festgelegte Kapazität |
| CargoTypeUnsupported | Fracht-/Mischtyp ist für diesen Träger oder diese Bucht nicht zugelassen |
| CargoTimingBlocked | Transferfolge verletzt eine ausgewählte Aktivierungs-/Zugfristenregel |
| CargoNotReady | Passagier oder intakte Bucht hat die ausgewählte Bereitschaftsgrenze noch nicht erreicht |
| ExpiredTurnToken | hostseitige Zeitursache gehört nicht zur aktuellen Aktivierung; keine Wirkung auf neue Seite/Phase |

Diese Liste definiert keine neue Reichweiten-, Ressourcen-, Transport- oder Phasenregel. Jeder ausgegebene Code muss
aus der für den konkreten Request tatsächlich verletzten freigegebenen Regel folgen. Für mehrere Gründe liegt die
öffentliche Auswahlregel als technischer Kandidat C1-CODE unten vor; keine vollständige Fehlerliste. Eine
optionale RuleRef verweist auf die maßgebliche freigegebene Regelversion, nicht auf eine dynamisch geänderte Dokuzeile.
Weitere aufgenommene Fähigkeiten benötigen ihre konkret benannten Codes im selben Baseline-Review.

#### Zuordnung der Transportablehnungen

Der folgende Zuordnungsvorschlag konkretisiert den Katalog für ausdrücklich aufgenommene Transportregeln.
Die Alt-Codes sind Belege für Prüfstellen, keine übernommenen öffentlichen v3-Codes oder neue Spielregeln.
Altprüfungen fassen teilweise verschiedene Ursachen zusammen; dann ist die tatsächlich verletzte v3-Regel maßgeblich.

| Belegter Altfall / Prüfcode | Vorgeschlagener öffentlicher Code | Abgrenzung |
|---|---|---|
| Kapazität überschritten; CARGO_CAPACITY | CargoCapacityExceeded | Zulässige Kapazität/Kosten aus gewählter CargoPolicy; keine feste 3 als Vertragsdefault |
| nicht zulässiger Fracht-/Mischtyp; UNSUPPORTED_CARGO bzw. CARGO_CAPACITY bei Mischung | CargoTypeUnsupported | Typ-/Mischregel konkret, nicht als fehlender Bewegungspunkt melden |
| Transfer im selben gesperrten Zug; CARGO_TURN oder entsprechender CARGO_SPENT-Teilgrund | CargoTimingBlocked | Bezug auf TransportTiming und ausgewählte Aktivierungsregel |
| Drohnenfeuer zu früh; DRONE_NOT_READY | CargoNotReady | FireReadiness am geprüften Bezugsstand, kein Wurf/Reset durch die Query |
| intakte Bucht noch nicht bereit; BAY_UNAVAILABLE-Teilgrund | CargoNotReady | zerstörte Bucht dagegen AbilityUnavailable, unbekannte/unzulässige Referenz TargetUnavailable |
| verbrauchtes Lade-/Aufstellbudget; DRONE_LOAD_BUDGET, DRONE_DEPLOY_BUDGET oder CARGO_SPENT-Teilgrund | BudgetExceeded oder AbilityUnavailable bei verbrauchter Fähigkeit | tatsächlich verletztes Einsatzrecht benennen; die alte Sammelprüfung bestimmt keine neue Fehlerpriorität |
| unzulässiges Aufstellfeld oder Terrain; DEPLOY_CELL, DRONE_LAND, DEPLOY_TERRAIN | DestinationUnavailable | Karten-/Abstands-/Belegungs-/Terrainregel des konkreten Vorgangs |
| verbotener Schuss an Bord; ABOARD_FIRE | AbilityUnavailable | FireAboard-Policy des konkreten Passagier-/Trägertyps |
| falsche Phase/Seite bzw. Ladeentfernung | WrongPhase / InactiveSeat / OutOfRange, nach tatsächlicher Ursache | alte Sammelcodes nicht als vollständige Aussage über den Ablehnungsgrund lesen |

#### Zuordnung der Engineering-Ablehnungen

Technischer Vorschlag zu R-ENG-009, Quelle `catalog-specialists-runtime.js:96–129` @ ce3f599;
die 19 dortigen Ist-Codes sind keine öffentlichen v3-Codes. Die geschlossenen v3-Jobs ersetzen die alten
job/target/option-Kombinationen. Decoderfehler bleiben von einer fachlich abgelehnten, wohlgeformten Aktion getrennt.
Die Zuordnung übersetzt Fehler; die gewählten Material-/Bereitschafts-/Reparaturregeln stehen in DP-11.

| Belegter Altcode | Vorgeschlagene v3-Antwort | Abgrenzung nach tatsächlichem Grund |
|---|---|---|
| INVALID_ENGINEER_COMMAND | RequestRefused.InvalidFrame; bei unbekanntem Tag UnsupportedVariant | fehlende/falsche/zusätzliche Felder gehören zum Decoder, nicht zum gespeicherten Regel-Rejected |
| ENGINEER_UNAVAILABLE | ActorUnavailable / InactiveSeat / WrongPhase / BudgetExceeded / AbilityUnavailable | Akteur fehlt/unzulässig/deaktiviert/eingeschifft; falscher Sitz; falsche Phase; verbrauchtes Bewegungs-/Engineeringrecht; Engineering nach Ausstieg durch gewählte Regel gesperrt (AbilityUnavailable mit RuleRef); Auswahl nach C1-CODE |
| READY_TOOL_REQUIRED | AbilityUnavailable | fehlendes, zerstörtes oder noch unbereites erforderliches Werkzeug; RuleRef der gewählten Werkzeug-Zulässigkeitsregel mitgeben, erlaubte Details.Actor; keine erfundene AbilityId für ein Werkzeug und kein CargoNotReady |
| INVALID_ENGINEER_CELL | InvalidFrame bei falscher Form, sonst DestinationUnavailable / OutOfRange | keine vorhandene Kartenzelle bzw. verletzte Entfernung; Abstandsfehler nicht als unbekannte Variante melden |
| ENGINEER_CELL_OCCUPIED | DestinationUnavailable | belegtes Terrain-Zielfeld nach gewählter Belegungsregel; eigenes Terrainziel gemäß DP-11 gesperrt |
| INVALID_ENGINEER_TERRAIN | DestinationUnavailable | Terrainübergang/Brückenumgebung für den gewählten Job unzulässig |
| INVALID_WRECK_TARGET | InvalidFrame bei falscher Form | WreckId ist in Salvage bereits strukturell vorgeschrieben; wohlgeformte unbekannte Referenz fällt unter TargetUnavailable |
| SALVAGE_UNAVAILABLE | TargetUnavailable / OutOfRange / AbilityUnavailable | kein zulässiges verfügbares Wrack oder verletzte Entfernung/Belegungsregel; voller Materialvorrat ist gemäß DP-11d ausdrücklich KEIN Ablehnungsgrund, Überschuss verfällt |
| INVALID_REPAIR_TARGET | InvalidFrame bei falscher Form | geschlossener Job bestimmt UnitId/ComponentId; keine optionale freie target-Payload |
| REPAIR_UNAVAILABLE | TargetUnavailable / OutOfRange | totes/fremdes/eingeschifftes Ziel oder Selbstreparatur unzulässig; Entfernung getrennt |
| INVALID_VEHICLE_REPAIR | TargetUnavailable | Zielklasse/repairClass passt nicht zur Fahrzeugreparatur; keine Freigabe einer konkreten Zielklasse |
| REPAIR_EFFECT_UNAVAILABLE | AbilityUnavailable; ProfileActionUnsupported bei nicht aufgenommenem bekannten Modus | kein wiederherstellbarer Effekt (z. B. bereits aktiv/volles Treadmaximum); RestoreHealth ist aus dem geschlossenen Katalog entfernt, ein solcher Tag ist UnsupportedVariant |
| INVALID_SYSTEM_REPAIR | TargetUnavailable; InvalidFrame für alte option-Payload | Ziel ist kein zulässiges System; v3-RepairTreads/RepairComponent besitzt kein freies option-Feld |
| TREADS_FULL | AbilityUnavailable | kein nach gewählter Regel wiederherstellbarer Tread-Verlust; RuleRef der Reparaturregel |
| COMPONENT_REQUIRED | InvalidFrame | fehlende/leere/ungültige ComponentId ist bereits Form-/ID-Validierung |
| UNKNOWN_REPAIR_COMPONENT | TargetUnavailable | gültige Kennung bezeichnet keine zulässige Zielkomponente; keine Offenlegung verborgener Komponenten |
| NONREPAIRABLE_COMPONENT | AbilityUnavailable | Komponente vorhanden, aber intakt/verbraucht/verbrauchbar oder nach gewählter Regel nicht reparierbar; RuleRef der Reparaturregel |
| UNKNOWN_ENGINEER_JOB | RequestRefused.UnsupportedVariant | unbekannter EngineeringJob-Tag; bekannter, im Profil nicht aufgenommener Job dagegen ProfileActionUnsupported |
| INSUFFICIENT_MATERIAL | BudgetExceeded | erlaubte Details.Budget mit Akteur, available/required und RuleRef der Materialkostenregel; kein RNG-/Zustandsverbrauch |

AbilityUnavailable ist bewusst der gemeinsame fachliche Code für eine vorhandene, aber nicht einsetzbare
Engineeringfähigkeit. Die konkrete ausgewählte Werkzeug-/Reparatur-/Kapazitätsregel steht in RuleRef; Actor- oder
Target-Details nur soweit sichtbar, sonst None. Er bezeichnet keine Transportbereitschaft und benötigt keine neue
öffentliche Kopie aller Altfehler. BudgetExceeded umfasst Material und Aktionsbudgets; RuleRef bestimmt die Ressource,
available/required sind deren ganzzahlige Einheiten, kein Kräftebudgetgewicht. Die konkrete Regelkennung wird mit der
ausgewählten Regelversion festgelegt, nicht aus R-ENG-Dokumentnummern geraten. Queries und Apply müssen denselben
versionierten Ablehnungsgrund liefern; abgelehnte Aktionen verändern weder Material/Verbrauch/Gelände noch RNG.

Damit umfasst der vorgeschlagene fachliche Katalog in C1-DRAFT-11 weiterhin 18 Codes einschließlich ExpiredTurnToken. Öffentliche Details dürfen nur typisierte, erlaubte
Akteurs-/Träger-/Fähigkeits-/Zielreferenzen und zulässige Grenzangaben enthalten; interne Altcode-Texte werden nicht als
Datenlast weitergereicht. Für mehrere gleichzeitig zutreffende Gründe gilt die technische Auswahlkonkretisierung C1-CODE.
Lade-/Absitz-/Feuerfristen, Kapazitäten und Feuer an Bord folgen den Einzelbeschlüssen in DP-07.

StartRejected enthält mindestens einen typisierten ValidationIssue aus dem konkret gewählten Schema. Vorgeschlagene
Codes: UnsupportedEngineVersion, UnsupportedRulesVersion, UnsupportedProfile, UnknownDefinition, DuplicateId, InvalidValue, InvalidMap,
InvalidRoster, InvalidObjective, DigestMismatch, HostLimitExceeded und UnsupportedSchemaVersion; dazu ein typisierter Eingabepfad und ggf. erlaubte Eingabe-IDs,
kein Exceptions-Stacktrace. Jeder Fehler ist einzeln wahr; eine vollständige Fehlerliste wird nicht versprochen.
Loader und Rules-Start dürfen denselben ungültigen Eingang nicht unterschiedlich als gültig behandeln. Das legt keine
nicht ausgewählter weiterer Roster-/Zielvarianten fest. Parser-/Vertragsformatfehler bleiben von Regelvalidierung getrennt.

Die vorhandenen CT-09…13/CT-18 und der ergänzte CT-35 spezifizieren diese Grenzen für die spätere Testimplementierung: alle Ergebnisvarianten
abbilden, gültige Codes erhalten, unzulässige Felder/Varianten vor Ausführung ablehnen, Sequenzverbrauch richtig
unterscheiden und Clientzustandsverlust klären. Der Katalog ist noch kein durch C# oder Wire-Loopback bestandener Nachweis.

### Versions- und Unterstützungsmatrix (C1-VERSION)

**Technischer Kandidat zu [Issue #56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56).**
Die folgenden Kennungen sind zur Abnahme vorgeschlagen, noch keine aktive ContractVersion oder Liste
implementierter Produkte. Eine reservierte Kennung, ein grüner Architekturtest und ein syntaktisch passender
Snapshot beweisen keine vorhandene Engine. Keine automatische Minor-/Patch-Kompatibilität, Versionsalias,
Groß-/Kleinschreibungsanpassung, Migration alter JavaScript-Replays oder Auswahl der „nächstbesten“ Engine.

**Drei getrennte Aussagen:** (D) Daten-/Formatstand ist bekannt; (E) eine konkrete konfigurierte Implementierung
kann den exakten Stand ausführen; (N) die dafür vereinbarten Nachweise sind erbracht. D impliziert weder E noch N.
Der öffentliche Vertragsfreeze legt die Daten-/Operationssemantik fest; eine Enginezulassung braucht zusätzlich
ihre tatsächliche Implementierung, ihr geschlossenes privates Schema und die beauftragten Nachweise.
Kein neues Registry-/Plug-in-API: die konkrete Komposition muss die unterstützten Stände eindeutig binden.

#### Kennungen und Feldbindungen

| Familie | Konkreter Kandidat / bereits ausgearbeitete Kennung | Bestehende Bindung und Bedeutung |
|---|---|---|
| Öffentlicher Vertrag | goblin.contracts.v1 | VersionSet.contract; JoinRequest.contractVersion; JoinResult.Joined.contractVersion. Exakte Gleichheit des zugelassenen Vertrags; spätere Frames nutzen die autorisierte Join-/Transportbindung, kein neues Feld in CommandEnvelope/QueryEnvelope. |
| Regelsemantik | goblin.rules.v1 | VersionSet.rules; HostStateImage.rulesVersion; inneres canonicalState.rulesVersion. Gewählte §9-Semantik/Parameter und zugelassene Regelbindungen; keine Gleichsetzung mit der Zustandsnummer. |
| Erste echte Rules-Engine | goblin.rules-engine.v1, ausschließlich reserviert | VersionSet.engine; HostStateImage.engineVersion; inneres canonicalState.engineVersion. Konkrete Implementierungs-/Privatschemaidentität. Derzeit keine produktive Engine als vorhanden/unterstützt erklärt. |
| Content-/Snapshot-Datenform | goblin.content.v1 | VersionSet.content und ContentRequest.expectedSchema. Form der normalisierten Startdaten; deren konkrete Mission/Definitionen stehen vollständig im Snapshot und werden vom Startdigest gebunden. |
| Replay-Datenform | goblin.replay.v1 | VersionSet.replay in MatchRecord.versions und MatchRecord.start.versions. Geschlossene Record-/Cause-/Checkpoint-/initialEvents-Form. |
| Gewählte offene Profilfamilie | ProfileId goblin.open-complete.v1, RuleProfile.revision r1 | Alle 26 gewählten Typen/Varianten, offene Information, drei Phasen, genau eine gewählte Zielart je Mission. Bestehende zulässige Einstellungen einschließlich NoClock/PerActivation stehen konkret im Snapshot; ID/Revision ersetzen ihn nicht. Kein verdecktes Profil, kein Training und keine Sonderstarts. |
| Einzelregelbindung | RuleRef.version des exakt aufgelösten RuleRef.id/version-Paars | Keine automatische Gleichsetzung mit VersionSet.rules oder RuleProfile.revision. Alle benutzten Referenzen müssen im konkret gebundenen Regelpaket auflösbar sein; eine bloß passende globale Versionszeichenfolge reicht nicht. |
| RNG-Algorithmus | pcg32-xsh-rr-setseq-v1 | RngStart.algorithm und RngState.algorithm; exakt gleich bei Start/Fortsetzung. |
| RNG-Initialisierung | pcg32-seed-stream-v1 | RngStart.initialization; gewähltes Seed-/Stream-Verfahren samt Warmups. |
| Logischer W6 | u32-reject4-mod6-plus1-v1 | RngStart.dieMapping; bestehende Verwerfung raw<4, danach 1+raw mod6. |
| Modellartefakt | keine konkrete Modellversion zugelassen | ModelRef.version zusammen mit id/digest benennt das genaue Artefakt. Nicht VersionSet.engine/rules; kein Beispielmodell als tatsächlich verfügbar behandeln. |
| Modelleingang | artefaktgebundene Kennung, derzeit kein bestimmter Eingang zugelassen | ModelRef.inputSchema muss exakt in HostCapabilities.modelInputSchemas unterstützt sein. ModelRef.format ist IdText, kein zusätzlicher VersionSet- oder VersionId-Schlüssel. |

Damit sind alle 19 VersionId-Feldpositionen des unveränderten Katalogs erfasst, einschließlich der
Seq<VersionId>-Position in HostCapabilities. Die drei RNG-Kennungen und die Bindung an Seed/Stream ändern
C1-RNG nicht. Seed ist 0…2^64−1, Stream 0…2^63−1; RngState enthält Fortsetzungszustand/Inkrement, keine
Neuinitialisierung aus Seed.

Ein neues zulässiges Szenario unter demselben freigegebenen Regelsatz ändert den Startdigest, nicht automatisch
die Schema-/Regelversion. Eine Änderung gewählter Regelparameter, Preise oder zulässiger Semantik darf dagegen
nicht als beliebiger unvermerkter Contentwechsel passieren: freigegebene Änderung und eindeutige Paket-/Versionsbindung
sind nötig. „Datenform kompatibel“ bedeutet keine Freigabe beliebiger neuer Einheitenwerte/Regeln.
Die Profilfamilie lässt nur die bereits gewählten Einstellungen zu; konkrete ClockPolicy/allowance ist weiterhin
Teil von StartSnapshot.profile und dessen Digest. Keine versteckte Profilkonfiguration außerhalb des Snapshots.

**Feste Formatkennungen, keine zusätzlichen VersionSet-Felder:**

- C1-CANON benutzt unverändert goblin.start.v1, goblin.state.v1 und goblin.view.v1 als Hashdomänen.
- HostStateImage.canonicalState benutzt unverändert den geschlossenen Umschlag goblin.rules-state.v1.
  Sein data-Schema ist an das exakte Engine-/Rulespaar gebunden; gleiche Formatkennung bedeutet keine
  beliebige Kompatibilität der privaten data-Felder.
- RuntimeSave hat im Katalog kein eigenes formatVersion-Feld. Seine typisierte Form folgt dem Vertrag in RuntimeSave.start.versions.contract,
  die Recordform dem gebundenen Replaystand; alle duplizierten VersionSet-Werte müssen übereinstimmen.
  Ein äußerer Datei-/Kompressions-/Transportcontainer ist hier nicht freigegeben. Kein erfundenes Save-Wirefeld.
- Ein ScriptedFake darf später eine eigene eindeutig benannte Test-Engineidentität mit eigenem geschlossenen
  privatem Schema benutzen, nicht die reservierte Produktengine vortäuschen. Gleiche Contracts heißt weder
  gleiche Engine noch identische private Bytes oder vollständige Spielregelkonformität.

#### Änderung und Beibehaltung von Kennungen

Vor persönlicher Freigabe bleiben die obigen Werte Kandidaten. Danach bezeichnet dieselbe Kennung keine
heimlich geänderte Bedeutung; betroffene Konsumenten werden gemeinsam migriert, keine parallelen Aliasfelder
oder Obsolete-Zyklen. Ein neuer Git-Commit allein ist dagegen keine neue ContractVersion.

| Änderung | Erforderliche Versionsentscheidung |
|---|---|
| Öffentliche Feld-/Varianten-/Operationssemantik | Neue ContractVersion und ausdrückliche Migration/Matrix; lokale C#-Repräsentationsdetails ohne geänderte vertragliche Form gesondert nachvollziehbar binden, nicht still neue Payloads einführen. |
| Content-/Snapshot-Datenform oder Replay-Recordform | Betroffene versions.content bzw. versions.replay ändern; Parser-/Encoder-/Fehlerzuordnung und Konsumenten migrieren. |
| Gewählte Regelsemantik/Parameter oder zugelassene Profilfamilie | Neues freigegebenes Rulespaket und betroffene RuleRef-/Profilrevision; passende Engineunterstützung belegen. Zulässige konkrete Missions-/Uhrparameter unter unveränderter Familie bleiben Snapshotdaten, kein automatischer Versionsbump. |
| Privates Engine-Schema, kanonische Statebytes oder sonstige reproduktionsrelevante Enginewirkung | Neue engine-Identität, geschlossenes Schema und Kompatibilitätsentscheidung. Gleiche Enginekennung nur bei erhaltener gebundener Semantik/Byteform; Optimierung oder redaktionelle Dokuänderung ist keine automatische neue Datenform. |
| Modellartefakt/-eingang | Geändertes Artefakt eindeutig über ModelRef.id/version/digest, geänderter Eingang über inputSchema binden; entsprechende Zulassung erneut belegen. Kein automatischer Rules-/Replayversionswechsel bloß durch andere KI-Gewichte. |
| Nur redaktionelle Dokumentation | Neue geprüfte Commitbindung und angemessenes Delta-Review, kein erfundener Schema-/Regelbump. Ein bereits signierter Abnahmestand wird nicht still auf einen neuen Head umgeschrieben. |

Ein Befehlsreplay benötigt nach dem bestehenden Vertrag kein KI-Modell: seine Eingaben sind die gespeicherten
Client-/Systembefehle plus vollständiger Start/RNG und passende Rules-Engine. Für Host.Restore mit aktiver
trainierter KI bleibt das exakt gespeicherte Modell erforderlich; sonst AdmissionFailed, kein Ersatzmodell.
Ein deshalb nicht wiederaufnehmbarer Hostsave ist kein Beweis, dass sein an sich gültiger Befehlsrecord
nicht ohne Modell verifiziert werden kann.

#### Annahme, Ablehnung und Kohärenz

Die folgenden Zeilen benennen **isolierte** Fehler bei ansonsten gültigem, autorisiertem Eingang.
Mehrere gleichzeitig wahre ValidationIssue dürfen nach bestehender Policy ausgegeben werden; keine neue
Primärpriorität für ValidationCode. C1-CODE ordnet RuleFailureCode, nicht diese Versionsdiagnosen.
Pfade beziehen sich auf das jeweils genannte Eingangsobjekt; beim zusammengesetzten Hostrequest gelten
z. B. start.versions.rules oder rngStart.algorithm, bei Rules.CreateMatch der benannte StartSnapshot-
bzw. RngStart-Parameter. Diagnoseargumente erfinden keine zusätzlichen Wireobjekte.

| Eingang / geprüfte Tatsache | Bedingung für Annahme | Isolierter Ablehnungspfad, vorhandene Resultform |
|---|---|---|
| Session.Join / gebundener Protokollvertrag | JoinRequest.contractVersion exakt zum zugelassenen Vertrag; Joined echoiert genau diesen Wert. Authentisierte Folgebindung bleibt gleich. | RequestRefused.UnsupportedContractVersion; kein Joined/Writerrecht/Seq-Verbrauch durch einen unpassenden Vertrag. Unbekannte Tags/Formfehler bleiben UnsupportedVariant/InvalidFrame nach bestehenden Framegrenzen. |
| Content.Load: erwartete Datenform | ContentRequest.expectedSchema ist bekannt und gleich dem erkannten StartSnapshot.versions.content. Alle Schema-/Datenbedingungen gelten weiterhin. | ContentResult.Invalid mit ValidationCode.UnsupportedSchemaVersion am expectedSchema- bzw. versions.content-Pfad. Keine Kürzung, kein stilles Umdeuten. Unzugängliche Quelle allein bleibt ContentResult.Unavailable. |
| Gespeicherte Start-/Recorddaten: contract/content/replay | Die jeweiligen VersionSet-Felder sind für die betreffende Datenform exakt bekannt; Start und Record stimmen in allen fünf Werten überein. | UnsupportedSchemaVersion am betroffenen versions.contract/content/replay-Pfad; bekannte, aber untereinander widersprüchliche Kopien InvalidValue. In ContentResult.Invalid, StartResult.StartRejected, ReplayResult.Rejected oder HostStartResult.Invalid/HostRestoreResult.Invalid entsprechend dem Eingang. Kein neuer ValidationCode.UnsupportedContractVersion. |
| Rules-/Profil-/RuleRef-Bindung | rules bekannt; Profilfamilie/Revision zugelassen; verwendete RuleRef-Paare auflösbar. | UnsupportedRulesVersion bei nicht unterstützter rules-Version oder Version einer bekannten Einzelregel; UnsupportedProfile bei unbekanntem/unzulässigem Profil oder dessen Revision; UnknownDefinition bei unbekannter Regel-ID. Konkreter Eingabepfad, nicht C1-CODE-ProfileActionUnsupported einer einzelnen aktuellen Aktion. |
| Datenkenntnis versus echte Enginezulassung | Content.Load kann einen datenvaliden Snapshot mit bekannter deklarierter Engine-/Rulesbindung liefern. Rules.CreateMatch/Host.Create/Replay/Restore brauchen zusätzlich die tatsächlich konfigurierte ausführbare exakte Engine und unterstützte Kombination. | Unbekannte deklarierte engine-Kennung: UnsupportedEngineVersion. Bekannte Datenbindung, aber keine passende ausführbare Engine: spätestens Start-/Replay-/Hostvalidierung UnsupportedEngineVersion; kein Teilhost, kein anderes Backend. Loaded allein ist keine Startzusage. |
| Rules.ValidateStart / CreateMatch | ValidateStart prüft seinen StartSnapshot einschließlich Versions-/Profil-/Datenbedingungen. CreateMatch prüft zusätzlich den tatsächlich übergebenen RngStart und führt erst danach C1-START aus. | ValidateStart liefert ValidationIssue[], CreateMatch liefert StartResult.StartRejected(issues); keine nutzbare Partie/Initialwirkung. ValidateStart hat keinen RngStart-Parameter und darf dessen Prüfung nicht vortäuschen. Für dieselben Datenbedingungen gilt derselbe Gültigkeitsmaßstab wie beim Loader; zusätzliche Engineausführbarkeit ist kein Datenvalidierungswiderspruch. |
| RngStart / RngState | Exakte drei Verfahrenskennungen zum gebundenen Rulesstand; zulässige Seed-/Streamwerte, passender Fortsetzungsalgorithmus/ungerades Inkrement. | Unbekannte oder im Rulesstand nicht unterstützte Verfahrenskennung/-kombination UnsupportedRulesVersion am algorithm/initialization/dieMapping-Pfad; ungültiger Stream oder Widerspruch bei bekannten unterstützten Fortsetzungsdaten InvalidValue. Keine neue Generatorwahl oder verlorene hohe Bits. |
| Replay.Verify | Record-/Start-Versionen und RngStart vollständig gültig; exakte passende Engine verfügbar; danach erneutes CreateMatch, initialEvents-Vergleich, Checkpoint0 und folgende Schritte nach bestehender Reihenfolge. | ReplayResult.Rejected(issues) bei fehlender Unterstützung/ungültigen Eingaben. Mismatch nur für tatsächlich ermittelte Hashabweichung eines ansonsten gültigen Replaylaufs. Keine Versionsablehnung als Mismatch oder fingiertes Verified. |
| Rules.Deserialize | Äußere engine/rules bekannt, passend zum Start und zum kanonischen inneren Umschlag; goblin.rules-state.v1, Hash und vollständiges geschlossenes privates Schema gültig. | StartRejected: UnsupportedEngineVersion/UnsupportedRulesVersion für fehlende Unterstützung; UnsupportedSchemaVersion für unbekanntes Umschlagformat; InvalidValue für widersprüchliche Kopien oder verletztes bekanntes Privatschema; DigestMismatch für falschen behaupteten Hash. Innere Byte-/Formatfehler am äußeren canonicalState-Pfad melden. Created erst nach vollständiger Prüfung, initialEvents leer, kein Refire. |
| Host.Restore | Sämtliche start/record/rngStart/Image-/Receipt-/Uhr-/KI-Kohärenzbedingungen und Enginezulassung erfüllt; kein Zusammenführen verschiedener Zweige. | HostRestoreResult.Invalid(issues), nicht Refused/Failed/Teilhost bei Versions-/Schemadatenfehler. Erst danach Zulassung tatsächlicher KI-/Modellartefakte; AdmissionFailed bleibt getrennt. Restore bleibt pausiert mit neuer Runtime-/Sitzstream-Epoche. |
| Host.Create | Start/RNG/Engine gültig; Modell-/Fähigkeitszulassung gemäß konkreten Agentenbindungen erfüllt. | HostStartResult.Invalid(issues) für Daten-/Versionsfehler, AdmissionFailed(failures) für die gesonderte KI-Zulassung. Kein stiller Modell-/Engineersatz. Authentisierungs-/Hostkontrollfehler behalten Refused; technische Störung keine fachliche NE. |
| Modellversion/Eingang/Format | Genaues id/version/digest-Artefakt verfügbar, inputSchema und format unterstützt, Ressourcen geprüft. | ProfileAdmission.Rejected(CapabilityFailure) bzw. HostStart/Restore.AdmissionFailed: ModelUnavailable, InputSchemaMismatch, ModelFormatUnsupported oder ResourcesUnverified je isolierter Ursache. Kein ValidationCode/RequestRefusal für eine bloße Modellzulassungslücke erfinden. |

Die Versionsmatrix ändert keine äußere Query-/Submit-/Receipt-/Pause-/Deadline-Reihenfolge.
VersionSet, RuleRef/Profilrevision, Modellversion, StateVersion und Runtime-/Stream-Epochen sind unterschiedliche
Bezüge. Ein Spielzug erhöht die Regelzustandsnummer, nicht die ContractVersion; Restore vergibt Epochen,
verhandelt aber keine neue Content-/Rulesversion. Semantische oder private Schemaänderungen benötigen eine
ausgewiesene Versions-/Kompatibilitätsentscheidung statt eines automatischen Casts.

Deserialize prüft seine tatsächlichen Image-/Startparameter; die äußere RngStart-/Record-/Save-Kohärenz
prüfen Host/Replay an den dort vorhandenen Eingängen. Kein neuer RngStart-Parameter für Deserialize.
Alle angenommenen Produkte müssen diese Pflichten erfüllen. **Aktueller Nachweisstand bleibt:**
kein produktiver Rules-/Content-/Replay-/Hostadapter für die Kandidatentupel nachgewiesen. Die Matrix ist
keine ausführbare Zulassungsliste und verlangt keinen solchen Adapter als Voraussetzung, um seine
öffentlichen Verträge persönlich freizugeben. Tatsächliche Nutzung startet erst im gesonderten Implementierungsauftrag.

### Fachliche Fehlerpriorität (C1-CODE)

**Technischer Kandidat zu [Issue #54](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/54), kein Freeze.**
FIR-D1 bestätigt stabile Codes und erklärt die bisherige Prüf-/Rückgabereihenfolge ausdrücklich nicht zum Vertrag;
R-FIR-001 lässt die Mehrfachgrund-Policy offen. Dieser neue Kandidat beantwortet genau diesen technischen Rest,
ohne die Altcode-Reihenfolge zu übernehmen oder eine bereits persönlich bestätigte Rangfolge zu behaupten.
Er braucht unabhängiges Review und die spätere benannte Baseline-Abnahme. Die Implementierung darf intern anders
prüfen oder reine Ergebnisse wiederverwenden, muss aber dieselbe öffentliche Auswahl liefern.

**Auswahlregel:** Es gibt genau einen Primärcode, keine vollständige Fehlerliste. Die folgende Rangfolge gilt nur
für tatsächlich anwendbare, nach bestätigtem Soll verletzte Prädikate der konkreten Operation:

1. Zunächst die äußeren C1-RUNTIME-Grenzen prüfen. Ein RequestRefused, Stale oder historischer Receipt gelangt
   nicht erneut in diese fachliche Auswahl. Rules kennt keine Hostpause, Writerbindung oder monotone Uhr.
2. Referenzen sicher und rein auflösen. Eine wohlgeformte unbekannte ID ist kein Decoderfehler; fehlende Referenzen
   werden nicht als D0, Budget0, leere Bucht, Position(0,0) oder unendliche Entfernung ersetzt.
3. Das verletzte **anwendbare** Prädikat mit der kleinsten Rangzahl auswählen, über alle Beteiligten hinweg.
   Nicht den ersten Fehler eines Beitrags zurückgeben und dadurch einen höherrangigen Fehler eines späteren
   Beitrags übergehen. Keine Regeln-/RNG-Probeausführung, kein Verbrauch und keine Teilwirkung.
4. Eine abhängige Prüfung ist erst anwendbar, wenn ihre benötigten Fakten bekannt und die erforderlichen
   Referenzrollen zulässig sind. Das bedeutet nicht,
   dass alle davor oder danach rangierenden Regeln schon erfüllt sein müssen. Beispielsweise sind Distanz und
   Materialmangel bei gültigen Referenzen unabhängig prüfbar; LoS nach fehlendem Akteur dagegen nicht.
5. Bei mehreren Verletzungen desselben Codes den Bezug in folgender festgelegter Reihenfolge wählen:
   Attack: Contributions in ihrer **deklarierten Ordered-Eingangsfolge**, dann Ziel; Embark: cargoId, carrierId,
   mount; Disembark: cargoId, zugehöriger Träger, destination; Move/Ram: Akteur, explizites Ziel, Pfadindizes;
   Engineer: Akteur, Ziel seines geschlossenen Jobs. Mehrere betroffene Pfadstellen nach Eingangsindex.
   Bei BudgetExceeded je Bezug: Bewegungsbudget der aktuellen Stufe, Engineeringaktionsrecht,
   Drohnentransferrecht, Material. Weitere gleichrangige Regeln desselben Bezugs nach RuleRef.id/version
   in ordinaler UTF-8-Ordnung, vorhandene RuleRef vor None. Keine Dictionary-/JSON-Objektfeldreihenfolge.
6. Rejection.rule/details müssen zu genau diesem gewählten Grund gehören; zulässige Details anhand desselben
   Sitzes filtern, andernfalls None. Nicht nach dem Filtern auf einen anderen Code ausweichen. Gleiches
   Rules-Eingangstupel ergibt dieselbe Rejection; ein anderer Host-/Versionsschnitt ist kein gleicher Eingang.
   Verdeckte Profile bleiben zurückgestellt, die Rangfolge ist kein Nachweis ihrer Informationssicherheit.

Die Ränge sind Dokumentationswerte, keine neuen Wirefelder und keine Ordinalwerte des bestehenden Enums.
Bei einheitenabhängiger GEV-Zulassung muss der Akteur vorhanden, eigen und lebend sowie für den jeweiligen
Geometrie-/Aktionsursprung zulässig sein; erst dann ist ProfileActionUnsupported für diese Stufe anwendbar.
Ein fremder/fehlender/zerstörter Akteur ergibt ActorUnavailable, keine vorgezogene Typauskunft.
Der profilweite Ausschluss eines bekannten CommandKind braucht dagegen keine Einheitenreferenz.

**Rang gilt nur für anwendbare, verletzte Prädikate; Referenzvoraussetzungen aus Schritt 4 und den folgenden
Einzelfällen beachten.** Ein kleinerer Rang allein erzeugt keinen zulässigen Ablehnungsgrund.

| Rang | RuleFailureCode | Anwendbarkeit und Abgrenzung |
|---:|---|---|
| 1 | MatchEnded | Alle aktuellen Aktionen und ApplySystem bei Finished; nicht reine Areas. |
| 2 | ExpiredTurnToken | Nur ApplySystem(TimeExpired): bei Running passt das Token nicht exakt zu aktivem Sitz und eigener Aktivierungsnummer. Kein Clientcode, keine Phasenbindung im Token. |
| 3 | InactiveSeat | Berechtigter Sitz ist für die aktuelle Aktion nicht aktiv; nicht ApplySystem oder Areas. |
| 4 | WrongPhase | Die konkrete Aktion ist in der aktuellen Phase unzulässig. EndPhase ist in jeder der drei gewählten Phasen erlaubt. |
| 5 | ProfileActionUnsupported | Bekannter CommandKind/Modus vom gebundenen Profil ausgeschlossen; außerdem die bereits definierte nicht zugelassene GEV-Stufe und TimeExpired bei NoClock. Ein unbekannter Wiretag ist vorher UnsupportedVariant, eine fehlende individuelle Fähigkeit dagegen AbilityUnavailable. |
| 6 | InvalidContributionSet | Nur Attack: leerer Beitragssatz, doppelte (unitId,abilityId) auch bei verschiedenem FireMethod oder unzulässige Kombination. Form der Liste ist gültig; semantische Kombination erst mit zulässigen Akteur-/Zielreferenzen und aufgelösten benötigten Waffendefinitionen prüfen; bloßer Verbrauch verhindert diese Definition nicht. |
| 7 | ActorUnavailable | Ein erforderlicher Akteur fehlt, ist fremd, zerstört oder im für diese Aktion unzulässigen Grundzustand. Eingeschiffter Engineer unzulässig; zulässiges Infanterie-Bordfeuer bleibt erlaubt. |
| 8 | TargetUnavailable | Explizites Einheiten-/Komponenten-/Tread-/Wrack-/Ruinen-/Angriffshexziel fehlt oder ist nach Zielregel unzulässig. Unbekannte oder nicht zugehörige DroneBay-Referenz ebenfalls hier; eine vorhandene zerstörte Bucht ist AbilityUnavailable. |
| 9 | CargoTypeUnsupported | Transportvorgang mit bekannter CargoPolicy: Frachtart oder Mischung unzulässig. Fehlende Transportfähigkeit nicht durch erfundene Kapazität/Typregel ersetzen. |
| 10 | CargoNotReady | Ausdrückliche Transport-Feuerbereitschaft oder intakte, aber noch unbereite Trägerbucht. Fähigkeit/Bucht muss als solche aufgelöst und vorhanden sein. Nicht für zerstörte Buchten oder Engineeringwerkzeuge. |
| 11 | CargoTimingBlocked | Gewählte Ein-/Aussteige-/Wiederladefrist verletzt. Kein Ersatzcode für überschrittenen Zähler des einen Drohnentransfers; dieser ist BudgetExceeded. |
| 12 | AbilityUnavailable | Fähigkeit/Instanz fehlt, ist zerstört/verbraucht oder nach konkreter Regel nicht einsetzbar; auch A0, unzulässiges Bordfeuer, NoMove bei tatsächlichem Move, wirkungslose Reparatur und fehlendes/unbereites Engineeringwerkzeug. Erschöpfte Waffenrechte/Munition hier; Bewegung/Engineering/Transferzähler und Material unter BudgetExceeded. |
| 13 | CargoCapacityExceeded | Zulässige Kapazität mit bekannten Transportkosten überschritten. Typ-/Mischfehler hat Vorrang; unbekannte Kosten sind nicht0. |
| 14 | DestinationUnavailable | Bestimmtes Zielhex fehlt auf der Karte oder ist für Bewegung, Absitzen bzw. Terrainjob unzulässig, etwa durch Belegung/Untergrund. Bloße Entfernung ist OutOfRange. |
| 15 | PathUnavailable | Gewählter Weg leer, nicht benachbart, mit unzulässigem Zwischenfeld oder jenseits zwingenden Stopps fortgesetzt; Ram-Impact stimmt nicht mit aufgelöstem Ziel überein. Kein automatischer Ersatzweg; kein Ablehnen nur wegen einer anderen automatischen Wegpräferenz. |
| 16 | OutOfRange | Mit bekannten Ursprüngen/Zielen verletzte Angriffs-/Transfer-/Engineeringentfernung. Bewegungskostenüberschreitung ist BudgetExceeded, kein zusätzliches OutOfRange. |
| 17 | LineOfSightBlocked | Für den konkreten Feuermodus erforderliche LoS fehlt; keine neue LoS-Pflicht für Transport/Engineering. |
| 18 | BudgetExceeded | Bewegungs-/Engineeringaktions-/Drohnentransferbudget oder Material reicht nicht; bekannte verfügbare und erforderliche Menge. Kein neues Kosten-, Waffenrecht- oder Kräftebudgetmodell. |

**Referenzabhängigkeiten und Einzelfälle:**

- Contribution-Leere/Dopplung ist ohne Einheitenzustand erkennbar. Ein fehlender Contributor verhindert dagegen
  erfundene Kombinations-, Reichweiten- und LoS-Verletzungen für ihn. Mit zwei gültigen Waffendefinitionen kann
  eine tatsächlich verbotene Kombination auch dann vor AbilityUnavailable liegen, wenn eine Waffe verbraucht ist.
  Ein einzelner Beitrag mit A0 bleibt AbilityUnavailable, keine Umdeutung in einen zulässigen Angriff.
- Bei Embark sind cargoId und carrierId eigene lebende aktive Mitakteure. Bei Disembark wird der Träger rein
  aus der tatsächlichen Unterbringung abgeleitet; eine ausgeschiffte Einheit hat keine Absitzfähigkeit,
  keinen erfundenen Träger. Ein Ladeversuch an einer vorhandenen aktiven Nichtträgereinheit liefert
  AbilityUnavailable, nicht eine aus Nullwerten berechnete CargoCapacityExceeded.
- Unbekannte Zielkomponente: TargetUnavailable; bekannte zerstörte Bucht: AbilityUnavailable; bekannte intakte
  Bucht mit Readiness.From in der Zukunft: CargoNotReady. Werkzeugbereitschaft beim Engineer bleibt
  AbilityUnavailable. Transport-Readiness geht dem allgemeinen verbrauchten Feuerrecht bewusst vor, damit
  die verzögerte Feuerbereitschaft einer gerade abgesetzten U14 einen eigenen zutreffenden Code behalten kann.
- Ein bestimmtes Zielhex lässt sich auch bei sonst unzulässigem Weg prüfen. Ohne Zielhex, z. B. leerer Move-Pfad,
  kein erfundener DestinationUnavailable. Budget eines Wegs erst mit vollständiger zusammenhängender
  Kostenfolge berechnen; keine Summen aus unverbundenen oder unbekannten Feldern. Ein belegtes bekanntes
  Zielfeld mit bekanntem Eintrittspreis kann dagegen zugleich DestinationUnavailable und BudgetExceeded begründen.
- Grundsätzlich unzulässige Zielart/Beziehung ist TargetUnavailable; die vom Angriffsziel abhängige Sperre einer
  bekannten Waffe (z. B. U07-Zielbindung) ist AbilityUnavailable. Gesamte verbotene Beitragskombination bleibt
  InvalidContributionSet. Keiner dieser Codes legitimiert eine nach Fachregeln unzulässige Aktion.

**Operationsbezug und Ergebnisformen:**

| Eingang | Auswahl und Ergebnis im Kandidaten |
|---|---|
| Rules.Apply mit Move/Attack/Embark/Disembark/Engineer/Ram | Anwendbare Ränge aus derselben reinen Vorprüfung; Rejected(Rejection) oder vollständiger Applied-Schritt. Keine allgemein erfundenen Phasen-, Ziel- oder Fähigkeitsprüfungen für einen Command ohne diese Bestandteile. |
| Rules.Apply mit EndPhase | MatchEnded, InactiveSeat, ggf. tatsächlich ausgeschlossener CommandKind; keine Einheiten-/Budgetprüfung und kein Ablehnen wegen noch möglicher Aktionen. |
| Rules.ApplySystem(TimeExpired) | Finished zuerst MatchEnded; bei Running falscher Token ExpiredTurnToken; bei PerActivation passender Token in jeder aktuellen Phase normaler vollständiger Aktivierungsabschluss; bei NoClock nach Tokenprüfung ProfileActionUnsupported. Kein InactiveSeat/WrongPhase aus dem Tokensitz, keine Zeitmessung in Rules. |
| Rules.ValidateAttack/ValidateMove/ValidateRam | Exakt dieselbe Rejection wie entsprechendes Apply bei identischem Rules-Zustand/Sitz/Command; Illegal(rejection) statt ApplyResult.Rejected. Legale Prüfung zieht/verbraucht ebenfalls nichts. |
| Session.Query mit Validate* nach äußeren Stufen | Das reine Validatorergebnis als Success mit bestehender AttackLegality-/MovementLegality-Payload, auch bei Illegal. Success bezeichnet hier erfolgreiche Abfrage, keine Aktionsfreigabe. StaleRuntime/StaleQuery/MatchPaused verbleiben davor als äußere Ergebnisse. |
| LegalActions | Globale aktuelle Zulässigkeit zuerst (MatchEnded/InactiveSeat); bei explizitem unzulässigem Einheitenfilter ActorUnavailable. Sonst nur tatsächlich legale Angebote/coverage; keine Ablehnung der ganzen Abfrage wegen irgendeines unzulässigen Einzelkandidaten, leere legale Angebotsmenge bleibt Erfolg. Der vorhandene optionale Sessionfilter wird unverändert an Rules.LegalActions durchgereicht; keine eigene Host-Regelprüfung oder Zusatzrechte. |
| Areas | Kein MatchEnded/InactiveSeat/WrongPhase/CargoNotReady allein wegen Terminalität, fremdem Zug, Phase oder Verbrauch. Nur anwendbare Geometrie-/Referenzgründe nach derselben Rangfolge; nicht zugelassene GEV-Stufe ProfileActionUnsupported, NoMove weiterhin leere Bewegungsfelder. Fehlender Akteur vor davon abhängiger GEV-/Fähigkeitsprüfung. |
| Session.Query mit Areas/LegalActions | Erfolgreiche Daten in bestehender Success-Payload; fachlicher Gesamtfehler dieser Abfrage in QueryResult.Rejected. Keine neue Ergebnisvariante. |

Die Zuordnung der vorhandenen Query-Resultzweige ist hier ausdrücklich konkretisiert, keine zusätzliche
Wireform. Rules.LegalActions erhält als drittes Argument Option<UnitId> aus der schon vorhandenen
Query.LegalActions.unitId-Form; None bedeutet kein Filter. Die reine Rules-Vorprüfung prüft einen Some-Filter
nach den globalen Kontextgründen auf vorhandene eigene lebende Einheit; Disabled oder aktuell ohne legale
Aktion bedeutet dagegen eine leere Angebotsmenge, keinen neuen Filterfehler. Runtime reicht den Filter durch
und implementiert keine zweite Akteur-/Aktionsregel. Dies schließt eine bisher unvollständige Operationsbindung,
fügt kein Wirefeld hinzu und bleibt mit der Rangfolge unabhängig zu reviewen. Bei Validate* ist die Rejection
innerhalb Illegal zu vergleichen, bei Areas/LegalActions im
äußeren Rejected; nicht beide Hüllen zugleich ausgeben. Validate*-Gleichheit gilt für Rules-Eingänge,
nicht für einen zuvor durch Runtime wegen Stale/Pause verworfenen Request. ReadOnly darf autorisiert
abfragen, aber nicht Submit ausführen; kein zusätzlicher Writercheck für die reine fachliche Gleichheit.

**Folgen und Alternativen:** Eine globale Rangfolge hält Mehrfehlerfälle über Operationen vergleichbar;
Anwendbarkeitsbedingungen verhindern unsinnige Folgegründe. Das braucht gezielte Mehrbeitrags-/Referenztests.
Eine je Operation andere Priorität wäre länger und leichter widersprüchlich; beliebige zutreffende Codes
würden eindeutige Mehrfehler-Assertions weiter ausschließen. Weder die öffentliche Rangfolge noch ihre
Begründung schreiben die interne Ausführungsreihenfolge vor. Kein Schema-/Enum-/Hash-/RNG-/Fachwertwechsel;
nur die bislang offene Auswahl und Resultzuordnung werden als prüfbarer technischer Vorschlag konkret.
CT-101…112 spezifizieren die Gegenfälle, keine bestandenen Produkt-/Runtime-/WASM-Tests.

### Flächenraketen-Auswertungsfolge (C1-U13)

**Technischer Kandidat zu [#47/P2-1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/47#issuecomment-7619984154):**
Die gewählte feste U13-Reihenfolge wird wie folgt konkretisiert; kein zweites Laufzeit-Wahlfeld und keine
persönlich bestätigte neue Indexwahl des Auftraggebers. Die gebundene Rulesversion verwendet genau diese Folge:

1. Erst das Einschlagzentrum, dann dessen sechs Nachbarfelder in den **C1-GEOM-Indizes0…5**.
   Nicht aufsteigend nach (r,q) sortieren; diese Ordnung gilt für kanonische Feldlisten, nicht die Ziehungsfolge.
   Felder außerhalb der Karte auslassen.
2. Innerhalb eines Feldes ausgeschiffte Einheiten nach UnitId in ordinaler UTF-8-Ordnung. Ein Träger mit Ladung
   bleibt eine Gruppe an der Träger-UnitId; Mitfahrer werden nicht als zusätzliche ausgeschiffte Gruppen sortiert.
   Zulässige Notaussteigermehrbelegung sind dagegen getrennte ausgeschiffte Einheiten.
3. Opfer/Ladung/automatische Komponentenwahl vor direkter Wirkung einfrieren. Die Ordered-Folgen der
   ResolutionGroups/Outcomes und die logischen W6-Ziehungen folgen derselben Feld-/Gruppenordnung.
   Leere Felder und Gruppen mit ausschließlich automatischen Ergebnissen ziehen nicht; sie verschieben die
   nächste tatsächliche Ziehung nicht durch Dummywürfe.
4. Vollständige direkte Auswertung, dann Folgen/Once-Kette/Ziel nach bestehenden Regeln; Schützentod unterbricht
   die eingefrorene Explosion nicht. Ein bereits ausgelöster Notausstieg erzeugt keine neue direkte Opfergruppe.

CT-99 unterscheidet diese Folge ausdrücklich von (r,q): Mittelpunkt zuerst, Nachbarindex0 vor Index4, am Feld
von Index4 zwei eigenständige Notaussteiger in UnitId-Ordnung. CT-100 ergänzt einen U12 mit zwei Mitfahrern
als eine gemeinsame Gruppe zwischen zwei Einzelgruppen; die folgende Einzelgruppe behält ihren nächsten W6.
Konkrete C1-RNG-Startkonfigurationen stehen in den CT;
kein zusätzlicher echter RNG-Zugriff für Client/Agent. Allgemeine Kartensortierung, Nachbar-/Dictionary-
Aufzählung oder zufällige Sammlungsreihenfolge darf die Wurfzuordnung nicht ändern.

### Start und Aktivierungsgrenzen (C1-START)

**S-01/S-02 fachlich bestätigt:** [Auftraggeberdialog in #48](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390).
Die folgende Ereignis-/Versions-/Checkpointform ist dagegen ein **technischer Kandidat zu #47**, kein
persönlich gewählter API-Typ oder produktiver Freeze. Die unabhängigen Teilreviews sind in C1-BASE belegt;
die P3-A-Klarstellung zur Startprojektion bleibt Teil des gezielt zu prüfenden Nachtrags.

**Startvalidierung vor Wirkung:** Standardanfangsbestand, Definitionen/IDs, Cargo, Budget, genau ein gültiges
Ziel und Kernrollen prüfen. Elimination benötigt je Sitz mindestens eine tatsächlich vorhandene Anfangstruppe;
Core/CoreAndDefenders benötigen sie vom Angreifer. Getragen zählt, nur Gebäude oder Wellen/Reserve nicht.
Fehlender Mindestbestand → StartRejected mit InvalidRoster, ohne nutzbare Partie oder Startwirkung.
ValidationIssue.path verweist auf mission.initialUnits, inputId auf den betroffenen Sitz. Content.Load meldet
dieselbe Verletzung als ContentResult.Invalid; Editor und Rules-Start verwenden dasselbe Soll.
Verteidigerkern ohne weitere Truppe ist bei Core/CAD erlaubt; bei CAD ist dann allein die Truppen-Teilbedingung
bereits erfüllt. Das entfernt weder den Kernauftrag noch die abschließende Überlebensprüfung und erlaubt
keine neuen nichtstandardisierten Anfangszustände.

**Gemeinsamer eigener Beginn, auch Aktivierung1 der Startseite:**

| Stufe | Geordnete Verarbeitung |
|---|---|
| 1 | Sitzbezogene Aktivierungsnummer setzen; bestehende Bewegungs-/Feuer-/Engineering-/Transferrechte für diese Aktivierung zurücksetzen, ohne fremde Readiness-/Recovery-Sperren aufzuheben. Readiness.From wirkt durch Vergleich mit dieser eigenen Aktivierungsnummer, nicht durch einen zusätzlichen Zustandsschritt (CT-36/55). |
| 2 | Fällige automatische Erholung des aktiven Sitzes ohne RNG, danach fällige Geländeerholung nach UnitId in ordinaler UTF-8-Ordnung. Das ist der bereits in §4 vorgeschlagene deterministische Wurfablauf. |
| 3 | BeforeActivation=Begin für diesen Sitz/Nummer aktivieren und passende Once-Ereigniskette in Missionsarrayordnung samt allen Folgen abschließen. |
| 4 | Das einzige Wellenfenster öffnen: fällige Pending-Wellen dieses Sitzes nach earliest/nextAttempt und bereits vorhandener Freigabe als Teilnehmer festhalten. Feste Missionswellen- und Eintrittsfeldpriorität, höchstens ein tatsächlicher Versuch je Teilnehmer. |
| 5 | Jeden Versuch vollständig verarbeiten, anschließend seine ausgelösten Folgen/Once-Kette. Bereits eingetretene Einheiten/Feldänderungen beeinflussen spätere Teilnehmer. Erst jetzt freigegebene Wellen werden nicht nachträglich Teilnehmer; ihr erster Versuch liegt frühestens im nächsten eigenen Fenster unter Beachtung von earliest. |
| 6 | Restliche einmalige Folgen abschließen, normales Missionsziel prüfen; nur bei Running Bewegung freigeben. Keine Zwischen-Siegprüfung während Erholung/Ereigniskette/Wellenfenster. |

Beginn-Freigabe in Stufe3 kann also noch beim selben k eintreten. Eine durch WaveResolved in Stufe5 neu
freigegebene Welle wartet mindestens bis k+1; Warten auf Freigabe verbraucht keinen Versuch. Doppelte Freigabe
ändert weder Teilnahme noch attempts/nextAttempt. Pro Fenster keine Wiederholungsrunde und kein erneutes
Begin-Ereignis. Der Begin-Grenzbezug gilt für die vollständige Beginnkette; eine dort später wahr werdende
All-Bedingung kann einmalig auslösen, öffnet aber kein zweites Wellenfenster.
[S-03 ist bestätigt](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/50#issuecomment-7619598212): AtActivation ist ausschließlich im passenden vollständigen Begin-/End-Kontext des
exakten Sitzes und der benannten Nummer wahr. Danach wieder falsch; keine gespeicherte „war einmal wahr“-Latch.
All[Begin A3, UnitDestroyed(u)] kann während Beginn A3 auslösen, wenn u schon zerstört ist oder durch Folgen
derselben Kette zerstört wird. Fällt u erst im Feuer A3, löst dieses All weder dann noch bei A4 aus.
Any[Begin A4, UnitDestroyed(u)] kann dagegen bereits im Feuer A3 über den anderen passenden Zweig auslösen;
beim Beginn A4 feuert dieses bereits erledigte Once-Ereignis nicht nochmals. UnitDestroyed/WaveResolved
behalten ihre Zustands-/Abschlussbedeutung; noch nicht erschienene Units sind nicht zerstört. End-Kontext gilt nur in der Endkette und endet vor dem folgenden Begin-Kontext.
Query/Save/Load/Restore erzeugen oder verlängern keinen Grenzkontext und feuern nichts erneut.
Ein Missions-Brückeneinsturz in Stufe3 wird mit allen Verlusten/Ladungs-/Reste-Folgen vor Stufe4 abgeschlossen;
Eintritt prüft danach die tatsächlich gültige Karte. Ein Einsturz in Stufe5 kann Felder späterer Teilnehmer
ändern, ergänzt aber keine Teilnehmer und erzeugt keine zweite direkte Trefferprüfung auf Notaussteiger.

Ende der GEV-Phase oder TimeExpired schließt zunächst die alte Aktivierung mit AfterActivation=End,
vollständigen Folgen/Once-Kette, normalem Ziel und gegebenenfalls Rundenlimit ab. Nur wenn sie danach Running
bleibt, folgt der nächste eigene Beginn. Ein beendetes Match öffnet keine neue Welle; Limit nach voller Runde N
wirkt vor Beginn von N+1. Bei diesem Übergang bleibt alles Teil desselben akzeptierten Apply-Regelschritts:
ein RecordEntry, ein StateVersion-Fortschritt und ausschließlich Projektion des vollständigen Ergebnisses.

**Atomare Initialisierung bei Version0:** CreateMatch verarbeitet nach erfolgreicher Validierung den vollständigen
ersten Beginn und liefert Created.state samt geordneter Created.initialEvents. Running/Finished ist bereits
durch TurnState ausdrückbar. Die Initialisierung ist kein Apply- oder Clientcommit; weder RecordEntry noch
ClientSeq-Verbrauch oder eine unvollständige Sicht davor. MatchRecord.initialEvents übernimmt diese Folge
exakt und ausschließlich aus CreateMatch, niemals aus Deserialize. Checkpoint0 bindet den Zustand **nach**
der Folge; RngStart beschreibt die Generatorinitialisierung davor.
Danach beginnen normale RecordEntries/akzeptierte Schritte mit Version1.

Replay.Verify führt CreateMatch aus Start/RngStart erneut aus. Nach struktureller/Versions-/Startvalidierung
zuerst initialEvents exakt vergleichen: Abweichung → Rejected(InvalidValue am Feldpfad). Nur bei gleicher Folge
danach Checkpoint0 vergleichen: abweichender Zustandshash → Mismatch(stateVersion0). Sind beide falsch,
meldet der Replayprüfer den Ereignisfehler vor der Hashabweichung. Die erste öffentliche Sicht ist der
vollständig projizierte Snapshot0; Anfangsereignisse
sind historische Host-/Replaydaten, keine vom Client erneut anzuwendenden Schritte. **P3-A:** Sie werden weder
als PlayerEvent-Folge veröffentlicht noch in ein ViewUpdate bei Version0 umgewandelt; Projector.Filter wird
dafür nicht aufgerufen und erhält keinen erfundenen Vorzustand. Beim Start sieht der Client das vollständige
Ergebnis ausschließlich im Snapshot0. Erst ein nachfolgender akzeptierter Regelschritt kann das erste
reguläre ViewUpdate von Version0 auf1 erzeugen; bei initial Finished entsteht keines. Ein späterer Join/Resync
liefert den dann aktuellen Snapshot statt einer erneuten Anfangsereignisfolge. Keine rohe GameEvent-,
RNG- oder Hostzustandsliste in Session/Agent ergänzen. Ein vor erster Eingabefreigabe terminales Match hat
keinen laufenden Uhr-/KI-Token.

Deserialize verwendet dieselbe StartResult-Form, aber Created.initialEvents **immer leer**: es übernimmt
den gespeicherten Zustand, führt keinen Beginn oder RNG-Wurf erneut aus. Runtime.Restore erhält die historische
Anfangsfolge im gespeicherten Record und überschreibt sie nicht mit diesem leeren Ladeergebnis. Synchronized,
neue Runtime-/Stream-Epochen und erhaltene Restbudgets folgen weiterhin C1-RUNTIME/C1-HOST.
Readiness.From wird jeweils gegen die aktuelle eigene Aktivierungsnummer desselben Sitzes ausgewertet:
From.activation.number≤aktuelle Nummer bedeutet zeitlich bereit. Im Gegnerzug/nach Partieende bleibt die
zuletzt begonnene eigene Nummer maßgeblich; vor erstem eigenen Beginn gilt Vergleichswert0, keine tatsächliche
Aktivierung0. Der Rules-Zustand erhält/ermöglicht diesen Vergleich auch bei Finished; kein externer Record,
Query-/Lade-/Rundenzählerfortschritt oder fremder Sitz ersetzt oder erhöht ihn.
Das erzeugt keinen weiteren Zustandsschritt, hebt keine
anderen Lebens-/Phasen-/Rechte-/Recovery-Sperren auf und gibt verbrauchte Rechte nicht erneut frei. Query/Load
verändert Grenze und Verbrauch nicht; die Hostprojektion/Legalitätsprüfung verwendet denselben Bezugsstand.
Konkretes privates Schema und Laufzeit-/Projektion-/Abbruchnachweise bleiben offen.

### Runtime-Historie, Annahme und Wiederverbindung (C1-RUNTIME)

**Technischer Kandidat zu C1-REV-B/#44.** Die bereits gewählte DP-10b-Grenze bleibt: Wiederaufnahme des letzten
vollständigen Saves; spätere ungesicherte Aktionen sind nicht als wiederherstellbar zugesagt. Accepted ist die
Bestätigung eines atomaren **Live-Commits**, keine zusätzliche Zusage eines dauerhaft geschriebenen Journals.
Ein anderer Haltbarkeitsmodus wäre eine eigene Entscheidung, kein stilles Versprechen dieses Vertrags.

**RuntimeStamp und Historienschnitt:** RuntimeStamp=(epoch,revision). Die nichtleere RuntimeEpochId wird vom
autorisierten Host erzeugt, unabhängig vom Partiegenerator. Create und jedes Restore erhalten eine neue Epoche;
Pause/Freigabe erhöht revision innerhalb derselben Epoche.
Jedes erfolgreiche Create/Restore vergibt zusätzlich für **jeden Sitz eine frische Cursor.EpochId**, unabhängig
von RuntimeEpochId und von anderen Sitzströmen. EpochId darf weder aus dem Save/Accepted.cursor noch aus einem
früheren Lauf übernommen werden, auch nicht beim wiederholten Restore desselben Saves. Streamposition beginnt
bei0; StateVersion/NextSeq stammen beim Restore dagegen aus dem gespeicherten Schnitt. Die beiden Epochen-
typen bleiben getrennt: RuntimeEpochId bindet Hosthistorie/Requests, EpochId einen sitzgebundenen Stream.
Gewöhnlicher Resume und Pause/Freigabe derselben Instanz behalten die Stream-Epoche. Kein Zählerrückschritt
innerhalb derselben Runtimeepoche durch einen bloßen Streamwechsel; kein Überlauf-Wraparound.
Epochen werden nur auf Gleichheit verglichen; ausschließlich der autoritative Join-/Resume-Schnitt des aktuell
gebundenen Hosts darf die bekannte Epoche ersetzen, keine lexikographische GUID- oder globale Revisionsordnung. Neue Runtimeepoche beginnt mit revision0. Überlauf ist technischer
Fehler, kein Wraparound. Stamp liegt außerhalb Rules-StateHash, ViewHash und Regelreplay; StateVersion bleibt
ausschließlich die Regelschrittversion. Auch NoClock hat einen RuntimeStatus mit stamp/stateVersion/paused.

CommandEnvelope und ReceiptRef tragen runtimeEpoch; der Idempotenzschlüssel ist
(MatchId,RuntimeEpochId,SeatId,ClientSeq). RuntimeSave.runtime hält den Stand am Speicherschnitt.
Receipts enthalten ihre **ursprüngliche** Epoche und ihren unveränderten Request; sie werden beim Restore nicht
umgeschrieben. SeatReceiptLog.receipts enthält **höchstens einen Eintrag je ClientSeq über alle Ursprungsepochen hinweg**
innerhalb dieser gespeicherten Historie; Sorted(request.clientSeq) ist zugleich ein Eindeutigkeitsschlüssel.
Ursprungsepochen dürfen wechseln, NextClientSeq wird beim Epochenwechsel nicht neu initialisiert. Doppelte Seq
auch bei verschiedenen request.runtimeEpoch sind InvalidValue. Restore übernimmt nur den gespeicherten Zweig,
kein Zusammenführen mit einem späteren verlorenen Verlauf oder parallelen Restores. Eine Restorefolge erfindet
keine Receipts für verlorene spätere Commits. Restore eines Saves mit solchen Seq-Dopplungen scheitert vor Veröffentlichung mit
**HostRestoreResult.Invalid(issues)**; mindestens ein ValidationIssue.code=InvalidValue, nicht Refused/Failed.
Der Issuepfad zeigt über receiptLogs/[Sitzlogindex]/receipts/[Index des zweiten gleichen Schlüssels]/request/clientSeq
auf die in Eingangsreihenfolge zweite doppelte Seq (Field-/Index-PathParts). Kein Teilhost und kein Umnummerieren.

**Vorgeschlagene feste Submit-Prüfstufen am seriellen Annahmepunkt:**

1. Frame-/Versions-/Limitprüfung. Fehler liefert RequestRefused ohne autorisierte Seq oder Regelwirkung.
2. Gebundene Match-/Sitzberechtigung und Schreibmodus prüfen, dann verfügbares Match; ersetzte Writerbindung
   liefert WriterReplaced **auch für alte Retries**. Context muss zum aktuellen Host passen. Request.runtimeEpoch
   kann dagegen die Epoche eines gespeicherten Originalreceipts sein. Unberechtigte Kontexte erhalten keine
   fremden Receipt-/Seq-Daten. MatchUnavailable bleibt ohne Seq.
3. Vorhandenen Receipt zum vollständigen Idempotenzschlüssel suchen. Exakter kanonischer Originalrequest:
   ursprünglicher Receipt; anderer Inhalt/ExpectedStateVersion beim selben Schlüssel: Conflict.
   Beides vor Pause, erneuter Stale-/Aktivitäts-/Terminalprüfung, ohne zweite Wirkung/Seq.
4. Kein Receipt und Request.runtimeEpoch ist nicht die aktuelle Epoche: RequestRefused.HistoryChanged.
   Insbesondere einen beim Restore verlorenen alten Request **nicht** erneut ausführen.
5. Seq ist nicht NextClientSeq: OutOfOrder mit zulässiger Fortsetzungsinformation. Weder größere Lücke noch
   nicht zuordenbare kleinere Seq erzeugt Wirkung; keine stille Reservierung oder Auffüllung.
6. Host pausiert: RequestRefused.MatchPaused, ohne Seq, auch wenn zusätzlich InactiveSeat oder MatchEnded
   zutreffen würde. Historische Receipts/Conflicts sind bereits in Stufe3 entschieden.
7. Bei unpausiertem laufendem Match mit erreichter Deadline zuerst TimeExpired mit aktuellem TurnToken samt
   sämtlichen normalen Abschluss-/Missionsfolgen committen. Dann den eingereichten Request gegen den **neuen**
   Zustand weiterprüfen. Mit der vorherigen ExpectedStateVersion folgt Stale, gespeichert mit Seq-Verbrauch.
   Ein alter Timeouttoken wirkt nicht; NoClock hat keinen solchen Timeout.
8. ExpectedStateVersion abweichend: Stale-Receipt speichern, Seq verbrauchen, keine Befehlswirkung.
9. Fachliche Vorprüfung/Apply: Rejected oder Accepted jeweils samt Receipt/Seq atomar committen.
   Ohne Pause ist z. B. MatchEnded ein fachliches Rejected mit Seq-Verbrauch.

Die Stufen legen die äußere Ergebnis- und Seq-Priorität unverändert fest; erst innerhalb der fachlichen
Vorprüfung folgt der technische Auswahlkandidat C1-CODE. Ein reiner historischer Receipt-/Conflict-Lookup ist kein neuer
Regelbefehl; normale Host-Timer laufen unabhängig davon weiter. Keine neue Wirkung darf eine erreichte Deadline
überholen. Ungültige/unautorisierte Frames gewähren keine zusätzliche Zeit. Abbruch vor dem Commit kann ohne
Wirkung enden; nach Commit kein Rollback. Verlorene Antwort über denselben Originalrequest klären.

**Restore eines älteren Saves:** Beispiel: Save bei Version7/NextSeq8, danach Accepted für Seq8/Version8,
Hostausfall, Restore dieses Saves. Neuer Host besitzt Version7/NextSeq8, **neue Runtimeepoche und neue Stream-
/Writerbindungen**, zunächst pausiert. Das ist der ausdrücklich erlaubte Wiederaufnahmeschnitt, keine Fortsetzung
des ungesicherten Live-Verlaufs. Writer-Join/Snapshot des neuen Hosts ist maßgeblich; ein vorheriger Client darf
dabei seine Sicht und lokale NextSeq von9 auf den gespeicherten Hostwert8 zurücksetzen. Nur innerhalb derselben
Epoche gilt weiterhin kein View-/Seq-Rückschritt durch verspätete Receipts/Updates.

Client verwirft nach Epochenwechsel alte Aktionscaches, Pläne, Writer-/Streambindungen und automatische
Wiederholungen. Originalrequest aus der alten Epoche darf nur zur Klärung seines gespeicherten Receipts dienen:
vorhanden → exakter alter Receipt; nicht vorhanden → HistoryChanged, kein Wiederholen unter neuer Epoche.
Eine neue Absicht nach dem autoritativen Snapshot benötigt ausdrücklich einen neuen aktuellen Request.
Keine verlorene Absicht oder alte Bestätigung still in den neuen Verlauf kopieren. Der Vertrag rekonstruiert
weder verlorene Aktionen noch deren ehemalige Bestätigungen. Ein gespeicherter Accepted.cursor bleibt historisch;
nach Stream-Epochenwechsel ist er kein gültiger Resumeanker und setzt keine neue Sicht zurück.

Aufbewahren aller gespeicherten Receipts bedeutet nicht eine zusätzliche öffentliche Historienleseoperation.
Abruf eines älteren Receipts setzt den erhaltenen Originalrequest voraus; Join liefert nur lastReceipt und
NextClientSeq. Ein Client mit verlorenen Absichten synchronisiert die Sicht statt Requests zu erraten.
Der unterstützte Writer hält höchstens einen unklaren Request offen; absichtliches Pipelining erhält dadurch
keine zusätzliche vollständige History-API.

**Subscribe-Barriere:** Anmeldung und SchnittC sind atomar mit StateVersion/RuntimeStatus/optionaler Uhr.
Ohne brauchbaren Cursor: Snapshot anC. Insbesondere führt ein Cursor einer alten Stream-Epoche nach Restore
zu Snapshot plus Barriere der **neuen** Stream-Epoche, nicht zu HistoryChanged (nur unbekannter alter Submit).
Bei gültigem Cursor derselben sitzgebundenen Stream-Epoche: dauerhafte Updates danach bis einschließlichC.
Danach kommt in **jedem** neuen Stream genau ein StreamItem.Synchronized(cursor=C,runtime,clock), anschließend
die Livefolge nachC. Dieser Barriereneintrag erzeugt keinen Cursorfortschritt oder Replayeintrag.
RuntimeStatus und ClockSample stammen vom selben SchnittC, ClockSample.runtime=RuntimeStatus.stamp;
NoClock und Finished haben clock=None. Vor der Barriere gelten Aktionscaches/Live-Planung als unsynchronisiert,
auch wenn der letzte bekannte StateVersion gleich geblieben ist. Streambruch vor der Barriere verlangt erneute
Synchronisation. Die Barriere kommt auch bei null nachzuholenden Updates; Snapshot alleine ersetzt sie nicht.
Nachgelagerte live Runtime-/Clock-Items bleiben flüchtig, gehören aber zur geordneten Verbindung.
Client verwirft Items alter Abonnementgenerationen. Snapshot, Synchronized und dauerhafte Updates eines
Abonnements gehören zur selben Stream-Epoche; ein notwendiger Wechsel beendet es mit End(ResyncRequired),
danach neues Subscribe mit Snapshot/Barriere. Deduplizierung nur nach (Stream-Epoche,Position) des eigenen Sitzes;
bei autoritativem Epochenwechsel keine alte Position gegen den neuen Strom vergleichen.
Innerhalb derselben Runtimeepoche sind live RuntimeStamp.revision monoton nicht fallend; Items mit niedrigerer
Revision als dem bereits übernommenen Stand verwerfen. Bei gleicher Revision gilt die Verbindungsreihenfolge.
ClockSample.token muss zusätzlich zur aktuellen Aktivierung passen; alte Token auch bei gleicher Revision
verwerfen. RuntimeStatus für eine noch nicht empfangene StateVersion erst nach deren ViewUpdate anwenden;
Status älterer StateVersion verwerfen, keine Sicht aus Statusdaten rekonstruieren. Ein Live-Item einer anderen
Runtimeepoche ersetzt den Stand nie selbst; Wechsel nur durch autoritativen Join-/Snapshot-/Barrieren-Schnitt
des gebundenen Hosts, ohne UUID-Ordnung.
Bei Pufferüberlauf genau ein terminales End(reason=ResyncRequired), danach nichts; die zusätzliche
StreamItem.ResyncRequired-Variante entfällt.

**Queryschnitt:** QueryEnvelope trägt StateVersion und RuntimeStamp. Zuerst Frame/Sitz/Match, dann aktuelle
Stampbindung: bei Abweichung StaleRuntime, danach StateVersion/StaleQuery. Erst bei passenden Bindungen folgt
Areas bzw. aktuelle Legalität. Aktionsqueries bei Pause liefern RequestRefused.MatchPaused **vor** fachlichen
Codes wie MatchEnded/InactiveSeat/WrongPhase. Areas bleibt auch bei Pause/Finished geometrisch zulässig;
innerhalb mehrerer fachlicher Gründe gilt der technische Kandidat C1-CODE mit seinen Referenzabhängigkeiten.
Dieser Rest ändert nicht die bereits feste äußere Prüfstufen-/Seq-Priorität. Diese lesende Reihenfolge ist bewusst
anders als Submit: dort Pause vor versionsabhängiger Stale-Annahme mit Seq-Verbrauch. Query verbraucht in
allen Fällen keine Seq. Success trägt beide Bezugsstände. ReadOnly darf autorisierte eigene Areas und auch aktuelle Aktionsabfragen
lesen; Handeln erhält es dadurch nicht. Aktive Seite/Phase/Pause bleiben zusätzliche Aktionsvoraussetzungen.
Pause/Freigabe macht alte Aktionsantworten über revision erkennbar, auch ohne neue StateVersion.
Client verwirft überholte Antworten und wartet nach Wiederverbindung auf die Barriere; vor vollständigem Erhalt
neuer Statusdaten gibt es keine Zusage sofortiger globaler Kenntnis. Submit prüft stets aktuell nach Stufen1…9.
Reine Geometrie kann bei gleichem Sitz/Epoche/Sichthash/StateVersion/Stufe gecacht werden; aktueller
Request-/Antwortstamp bleibt geprüft. Keine neue KI-Planungszeit, Uhr-/RNG-/Seq-Wirkung oder Vormerkung.

**KI-Sitz:** Öffentlicher Writer-Join für einen durch SeatAgentBinding gebundenen KI-Sitz ist Unauthorized,
kein stiller Human-Takeover. Autorisierte ReadOnly-Sicht bleibt möglich. Die Runtime besitzt den internen
Controller-/Writerkontext für diesen Sitz und übergibt Planbefehle **durch dieselben Submit-Stufen**,
mit aktueller Epoche, NextClientSeq, ExpectedStateVersion und Receipts in denselben Logs.
RecordedCause.Client bezeichnet hier einen Sitzbefehl, unabhängig von Mensch/KI und Inprozess/Netzwerk;
kein neuer zweiter Regelpfad. Zur Übergabe muss AgentPlan.sourceRuntime zum aktuellen DecisionContext.runtime
passen, ebenso Version/Sichthash. Eine einfache Pause erlaubt nur die unten genannte geprüfte neue Plankopie;
Restore oder abweichender Regel-/Sicht-/Aktivierungsstand verwirft alte Pläne. Kein zusätzlicher Phasenrest.

### Lokale Host-Steuerung und Save-Grenze (C1-HOST)

**Kein Spieler-Netzvertrag:** HostHandle/HostControlHandle sind lokale opake Handles aus der vertrauenswürdigen
Host-Komposition. Der vertrauenswürdige Kompositions-/Transportadapter erzeugt die IGameSession-Bindung an die
konkrete HostHandle-Instanz und den autorisierten Match-/Sitzkontext; für Join wird auch der erlaubte Modus,
für Submit die aktuelle Writerbindung geprüft. Subscribe/Query benutzen denselben berechtigten Sitzkontext.
Herstellung und Credentialdarstellung dieses lokalen Kontexts bleiben Implementierungsgrenzen, kein fehlendes
serialisierbares Sessionfeld; bloße MatchId/SeatId/HostHandle-Daten verleihen keine Rechte.
Control ist an Besitzer/Host und zulässige Operationen gebunden; Clients können es nicht
durch Serialisieren einer SeatId erzeugen. Explizites Pause-Recht nur für Standalone; Multiplayer erhält
kein spielerseitiges Pausenrecht. Host-Wiederaufnahme/Freigabe bleibt autorisierte Hostverwaltung.

| Operation | Grenze und Ergebnis |
|---|---|
| Host.Create(request,capabilities,limits,control,ct) → HostStartResult | Vollständigen Start/Profile/Allowances/Modelle prüfen, neue Epoche, Host zunächst pausiert; Created erst nach vollständiger Veröffentlichung. |
| Host.Restore(save,capabilities,limits,control,ct) → HostRestoreResult | Geschlossenen Save/Hash/Versionen/Referenzen/Receipts/Uhr-/KI-Reste und Modellzulassung prüfen; neue Epoche/Bindings, Paused, Reststände erhalten; savedStateVersion/restoredFrom benannt. |
| Host.CaptureSave(host,control,ct) → HostCaptureResult | Einen konsistenten abgeschlossenen seriellen Schnitt erfassen, Captured mit RuntimeSave; keine Dateipersistenz-/WAL-Zusage und keine implizite Pause. |
| Host.Pause(host,control,ct) → HostControlResult | Am abgeschlossenen Regelschritt und sicheren kooperativen Think-Schnitt wirksam; bis dahin laufende Uhr-/Suchzeit zählt, Deadline vor Pause; Changed/Unchanged oder Refused. |
| Host.Release(host,control,ct) → HostControlResult | Pause aufheben/Wiederaufnahme, kein Dispose des Hosts. Neue monotone Bezugszeit, gespeicherte Reste statt neuer Allowances; bei abgelaufenem Rest Timeout vor neuer Eingabefreigabe; kein neues Budget durch Wiederholung. |

Create lehnt eine bereits belegte oder als alte Partie bekannte MatchId mit Refused.MatchIdUnavailable ab;
keine neue Partie unter einer verworfenen Identität. Restore ist der ausdrückliche Weg für dieselbe Partie.
Create/Restore sind transaktionale lokale Factoryoperationen: Invalid mit bestehenden ValidationIssues, z. B.
DigestMismatch/InvalidValue/UnsupportedEngineVersion/UnsupportedRulesVersion/UnsupportedSchemaVersion;
AdmissionFailed mit sitzgebundenem CapabilityFailure; Refused für Autorisierung/Limits; Cancelled vor Veröffentlichung;
Failed nur mit hostinternem Diagnosebezug. Keine nutzbare Teilpartie oder stille Ersatz-KI.
Ein parallel laufender autoritativer Host wird dadurch nicht automatisch ersetzt; der vertrauenswürdige Besitzer
muss alte Instanz/Transporte aus dem Verkehr nehmen. Dieses API implementiert keine verteilte Host-Lease.
Eine nicht autorisierte Clientdatei ersetzt keine Multiplayer-Partie.

**P3-E – Lebensdauer:** Release gibt eine pausierte Instanz für den Betrieb frei; es beendet sie nicht und
entsorgt weder HostHandle noch Abonnements. Hostabbau/Dispose und Ressourcenfreigabe sind lokale Aufgaben
des vertrauenswürdigen Besitzers. Sie sind kein zusätzlicher Spielerbefehl, keine Niederlage, kein Save und
keine neue Host.Release-Variante. Eine fertige lokale C#-Lebensdauerbindung wird im Implementierungsauftrag
nachgewiesen; dadurch wird kein entfernter Hostabbau-Vertrag eingeführt.

**P3-C – Lokaler Abonnement-Lesevertrag:** SubscriptionHandle.ReadAllAsync(ct) stellt die geordnete
asynchrone Folge der vorhandenen StreamItem-Varianten bereit. Ein Handle gehört genau einem Abonnement
mit einem Leser; Lesen startet kein zweites Subscribe und keinen neuen Snapshot-/Barriereschnitt.
SubscriptionHandle.DisposeAsync() meldet lokal ab und gibt zugehörige Ressourcen frei; Abbruch des Lesens
meldet ebenfalls ab. Wiederholtes Dispose erzeugt weder ein neues Abonnement noch ein weiteres End.
Der regulär lesbare Strom endet mit genau einem StreamItem.End, danach liefert er keine Items mehr.
Cancelled bezeichnet den Abbruch, Disposed die lokale Beendigung durch Dispose/Hostabbau;
ResyncRequired/MatchUnavailable/TransportLost behalten ihre vorhandenen Bedeutungen. Ist das Ende noch
auslieferbar, verwendet es diesen bestehenden End-Grund. An einen bereits abgebrochenen/entsorgten Leser
oder über eine verlorene Verbindung wird keine abschließende Endzustellung garantiert. Eine lokale
Cancellation-/Transportausnahme ersetzt keine fachliche Rejection und keinen rückgängig gemachten Commit.
Das Beenden nur dieses Abonnements pausiert/beendet die Partie nicht; ein neuer Leser muss Subscribe
mit seinem Cursor/Resyncpfad erneut aufrufen. Keine neue Wirevariante, kein zusätzlicher Cursor/Recordeintrag.

Capture wartet einen abgeschlossenen Regelschritt und kooperativen ThinkSlice-Schnitt ab und erfasst dort
verbrauchte Suchdauer und Restbudget. **Allein Capture ruft weder Cancel auf noch verwirft es ThinkHandle,
Suchfortschritt oder BestSoFar**; anschließend denselben Handle mit unverändertem Fortschritt und verbliebenem
Rest fortsetzen. Häufiges Speichern darf so keinen Suchneustart erzwingen; keine neue Autosave-Funktion zugesagt.
Suchzustand wird trotzdem nicht serialisiert: ein separater Restore plant aus dem gespeicherten Rest neu.
Am seriellen Speicherschnitt gilt bei Running/PerActivation und unpausiertem Host: ist now≥deadline, zuerst
TimeExpired mit aktuellem TurnToken und allen normalen Folgen committen, **dann** das neue konsistente Abbild
erfassen, auch wenn der Timerdispatch noch aussteht. Ein dadurch fachlich überholter Suchhandle darf regulär
enden. Bei NoClock/pausiertem Host kein solcher Timeout, bei Finished kein neuer Aktivierungstoken.
**Capture ist damit nicht ausnahmslos lesend:** Der fällige Timeout ist ein normaler eigenständiger Systemcommit,
kein bloßer Bestandteil eines noch abbrechbaren Speichertransaktionsversuchs. Zustand, Record und sitzgefilterte
Updates werden an demselben seriellen Commitpunkt veröffentlicht bzw. in die geordneten Abonnementpuffer
aufgenommen; erst danach entsteht das unveränderliche Save-Abbild an seinem konsistenten Schnitt. Captured
folgt nach diesem Schnitt. Physische Zustellung/Bestätigung beim Client darf asynchron später erfolgen und ist
keine Voraussetzung der Save-Rückgabe; Pufferüberlauf behält das terminale Resync-Verhalten.
Scheitert oder endet Capture nach diesem Commit mit Failed/Cancelled, bleiben Timeout, neue Zustandsversion
und veröffentlichte Updates gültig; kein Rollback, kein erfundenes Captured und keine Wiederholung desselben
Timeouts. Auch ein späterer Speicher-I/O-Fehler rollt den Commit nicht zurück; ein bereits erfasstes Abbild
bleibt gültig. Ein späterer Regelschritt gehört nicht rückwirkend zum gewählten Abbild. Ungültige bzw.
unautorisierte Hostkontexte lösen durch Capture keinen solchen Systemcommit aus.
Capture stoppt die Spieluhr nicht. Copy-/I/O-Zeit ist keine zusätzliche Aktivierungszeit; auf dem Livehost läuft
die Uhr weiter. Suchzeit nur nach tatsächlicher aktiver Planung verbrauchen, keine Allowance auffüllen.
Nur ausdrückliche Pause hält Uhr/Suche an; bis zu ihrem Wirksamwerden zählt Zeit. Kein halber Angriff oder
halbes Apply als Speicherpunkt, keine harte Latenz-/identische Suchqualitätszusage für zusätzliche Speicher-I/O.
Abbruch nach einem Captured-Resultat macht weder das Abbild ungültig noch Live-Commits rückgängig; Speicher-I/O
folgt außerhalb dieses Vertrags. Capture-Wiederholung darf einen anderen vollständig konsistenten Schnitt liefern.

RuntimeClockSave.activation=Some(currentTurnToken) nur bei laufender Partie, bei Finished=None.
NoClock.remaining=None und keine ClockSamples; Pause ist **über RuntimeStatus** sichtbar.
Finished hat ebenfalls remaining=None/clock=None, auch wenn die gespeicherte policy PerActivation heißt.
RuntimeClockSave.paused beschreibt den Stand **zum Speichern**; Restore startet unabhängig davon pausiert.
Nach Berechtigungsprüfung sind Host.Pause und Host.Release bei bereits Finished beide Refused.MatchFinished,
**vor** Unchanged prüfen;
Capture/Areas/Subscribe bleiben zulässig. Nur bei Running ist wiederholtes Pause/Release im unveränderten
Zielzustand Unchanged, ohne neue Revision/Restzuteilung.

**BestSoFar nach einfacher Pause:** Während Pause weder suchen noch Planbefehle einreichen. Ein bereits
berechneter Kandidat bleibt als unveränderliche Daten erhalten. Nach Freigabe darf die Runtime ihn nur bei
derselben Runtimeepoche, StateVersion, Sichthash, Sitz-/Phasen-/Aktivierungs- und Profil-/Modellbindung wieder
verwenden. Erst nach dieser Herkunfts-/Kontextprüfung darf die Runtime eine **neue unveränderliche Plankopie**
mit aktuellem sourceRuntime erstellen. Jeden Befehl unmittelbar vor seinem Submit wie üblich gegen den dann
aktuellen Zustand prüfen; keine Vorabzusage der Gültigkeit einer ganzen Folge. Originalplan und bereits
gebildete Requests/Receipts bleiben unverändert.
Kopieren des Plans und Validieren verbraucht nur die tatsächlich gemessene aktive Rechenzeit aus demselben
KI-Phasenrest: keine neue Allowance, kein Pauschalabzug und keine zusätzliche freie Planungszeit. Die normale
Aktivierungsuhr läuft unpausiert ebenfalls weiter. Erschöpfter Rest wird nicht durch die Kopie aufgefüllt.
Suchhandle-Fortsetzung über Pause ist keine portable Serialisierungszusage. Bei abweichendem Stand verwerfen und mit vorhandenem Rest neu planen. Restore mit neuer
Runtimeepoche verwirft alte Kandidaten immer, auch bei gleicher numerischer Version und gleichem Sichthash.

Create/Restore erzeugen eine neue RuntimeEpochId mit revision0, Pause/Freigabe je tatsächlichem Wechsel revision+1.
Rules-Zustand/Record bleiben dadurch unverändert; Timeout ist weiterhin ein eigener deterministischer
Systemregelschritt. runtime-Epochen in alten gespeicherten ReceiptRefs dürfen von RuntimeSave.runtime abweichen,
müssen aber ihren Originalrequests entsprechen; sie werden nicht auf die neue Epoche umgeschrieben.

Agent.Begin liefert AgentBeginResult.Started oder Stopped mit AgentStopReason statt eines erfundenen
ThinkHandles bei ungültigem Kontext/verlorenem Modell. Runtime prüft aktuelle Bindung und nutzt den bestätigten
Diagnose-/EndPhase-Fallback, keine neue KI-Ersetzung. SimulatorHandle.Legal liefert SimulationLegalResult,
also Legal oder Rejected. Technische Ausnahmen werden nicht zu einem angenommenen Spielzug.

**P3-D – Simulierter Handlungssitz und Horizont (technische Präzisierung):** Die Factory bindet den lokalen
Simulator an SimulationRequest.view.seatId, sourceVersion/sourceViewHash und die eigene Suchzufallsquelle.
Dieser ursprüngliche Sicht-/Plansitz wechselt nicht. Davon getrennt ist der hypothetisch aktive Sitz:
Legal(state) und Apply(state,command) verwenden bei Running den Aktivierungsbesitzer aus dem TurnState
des übergebenen SimulationState, an der Wurzel also aus der Quellsicht. Sie beziehen sich auf diesen
simulierten Sitz und dessen Phase/Rechte, nicht immer auf den ursprünglichen Plansitz und nicht auf den
inzwischen echten Hostzug. Der Zustand muss zu demselben Simulator gehören.
**P3-F:** Ein fremder oder beschädigter lokaler SimulationState ist ein technischer Aufruffehler an der
Handlegrenze (lokale Ausnahme), keine fachliche Rejection und kein neuer RuleFailureCode. Er wird nicht
als Fortsetzung einer anderen Wurzel interpretiert. Der Agententreiber behandelt ihn als technischen
Agentenfehler (Failed) mit dem bestehenden Diagnose-/EndPhase-Fallback; kein angenommener Spielzug oder
Rollback. SimulationLegalResult.Rejected/SimulationResult.Rejected bleiben fachlichen Gründen auf einem
gültigen Simulationszustand vorbehalten, etwa MatchEnded. SimulationState ist kein serialisierter
Session-/Contenteingang; dessen Prüfung ist kein zusätzlicher Wirefehlerpfad.

EndPhase verarbeitet dieselben hypothetischen Phasen-/Aktivierungs-/Beginn-/Ziel-/Limitübergänge wie der
Regelvertrag. Wechselt Running dadurch zum anderen Sitz, kann der Suchzweig mit dessen legalen Commands
fortgesetzt werden; der Simulator endet nicht allein am Ende der ursprünglichen Aktivierung. Bei Finished
liefern Legal und Apply Rejected mit MatchEnded statt weiterer Aktionen. Suchtiefe, ThinkBudget/ThinkSlice
und Abbruch begrenzen die tatsächlich gerechnete Suche, keine zusätzliche Spielregel oder feste Zugzahl.
Alle Ereignisse bleiben für den ursprünglichen Sichtkontext projizierte PlayerEvents; ein Gegenzug
gewährt weder zusätzliche Informationen noch echte Sitz-/Writerrechte. Die Simulation ist ausschließlich
OpenInformation mit eigenem Zustand/Zufall. Sie lässt keine echte Uhr ablaufen und erfindet kein TimeExpired
aus Such-/Wanduhrzeit. AgentPlan enthält daraus nur für den echten ursprünglichen Sitz zur Ausführung
vorgesehene Commands; hypothetische Gegenzüge sind Suchdaten. Runtime prüft Herkunft/Kontext und jeden
übernommenen Command weiterhin aktuell, keine Zusage einer vorab gültigen Folge über künftige Aktivierungen.

ThinkStatus nennt pro Step workUsed≤ThinkSlice.workUnits; Runtime misst aktive Begin-/Step-/Planungsdauer selbst.
Cancel ist eine Abbruchanforderung, kein Rollback. Runtime ruft Handleoperationen nicht parallel auf;
am sicheren Schnitt wird die Suche terminal Stopped(Cancelled). Weiteres Step auf einem gestoppten Handle
liefert denselben Stoppgrund mit workUsed=0; kein heimlicher Neustart. BestSoFar verleiht keine Aktionsrechte.
ThinkSlice.workUnits begrenzt nur diesen kooperativen Aufruf. ThinkBudget enthält **keinen separaten
Phasen-Arbeitszähler** mehr: der gewählte persistente Phasentopf misst Dauer, kein frei rücksetzbares U64-Arbeitskonto.
maximumPlanLength bleibt technische Hostgrenze. Konkrete Slicegrößen/Abbruchlatenzen und Ressourcenmessungen
sind ausstehende Implementierungsnachweise. Flüchtige Agentendiagnosen sind sichtbar, werden aber nicht durch
diesen Vertrag dauerhaft als Replayinhalt zugesagt; Actual Commands/Rules bleiben reproduzierbar.


### Session, Wiederaufnahme und Idempotenz

`IGameSession` gehört zu einem vom Host gebundenen Sitz und dessen Berechtigung. `Join` prüft die ContractVersion und
liefert die Bindung; ein mitgeschicktes SeatId allein autorisiert weder Submit noch Query. Ein lesender Beobachter kann
eine erlaubte Sicht erhalten, besitzt damit aber kein Befehlsrecht. Netzwerk-Authentifizierung bleibt Transportaufgabe.

**Wiederaufnahme nach Clientzustandsverlust:** Ein autorisierter Writer-Join wird am selben seriellen Annahmepunkt wie
Befehlscommits bearbeitet. Er erzeugt eine neue Writerbindung für den Sitz; vorherige Writerbindungen dürfen danach
keine neuen Requests mehr committen. Auch bereits wartende Requests müssen ihre Bindung vor dem Commit erneut prüfen.
Ein davor abgeschlossener Request bleibt im Receipt-/Sequenzstand enthalten. Ein reiner ReadOnly-Join verdrängt keinen
Writer. Die Writerbindung ist Host-/Transportkontext und kein Teil des kanonischen Idempotenzrequests.

JoinResult und Writer-Snapshot/Resync liefern explizites `WriterResumeInfo`: Bindung, `NextClientSeq`, letzter verarbeiteter
Receipt (wenn vorhanden), jeweils vom atomaren Kontrollstand. Sequenzstand ist nicht aus Cursor oder StateVersion
ableitbar, da auch Stale/Rejected Sequenzen verbrauchen. Ein gewöhnlicher Resync aktualisiert diesen Stand, ohne selbst
die Writerbindung zu ersetzen. Der Verlust lokaler Seq-/Pending-Daten erfordert den oben beschriebenen neuen Writer-Join.

Ein Client mit gespeicherter unklarer Anfrage wiederholt **denselben** kanonischen Request/dieselbe Seq auf der neuen
Bindung, bevor er frische Absichten sendet: Receipt vorhanden -> ursprüngliches Ergebnis, in aktueller Runtimeepoche
nicht committed -> normale Prüfung ohne doppelte Wirkung. Unbekannter Request einer alten Epoche -> HistoryChanged
nach C1-RUNTIME, keine neue Ausführung. Hat er die Anfrage verloren, rekonstruiert er keine vermutete Absicht unter einer neuen
Seq, sondern synchronisiert die Sicht und beginnt erst mit einer ausdrücklich neuen Absicht bei `NextClientSeq`.
Ein Writer hält höchstens einen unklaren Originalrequest offen (identische Retries ausgenommen). NextClientSeq ist ein
Kontrollstand, kein reservierter Spielzug. Unautorisierte/lesende Bindungen erhalten dadurch keine Schreibberechtigung.

1. `Subscribe` ohne brauchbaren Cursor erzeugt atomar einen sitzgefilterten Snapshot mit Cursor C und meldet anschließend
   alle Updates nach C. Der Snapshot-/Replay-Schnitt endet mit Synchronized samt Runtime-/Uhrstatus.
   Aufnahme/Pufferung besitzen denselben Schnitt. Ein dazwischen akzeptierter Befehl
   darf weder fehlen noch doppelt wirksam werden. Mit gültigem Cursor wird nach ihm wiederholt.
2. Der Host hat explizite endliche Grenzen für Wiederholungsfenster und Abonnentenpuffer; keine ungemessene Zahl wird als
   Spielregel festgelegt. Bei zu altem Cursor/neuer Epoche gibt es Snapshot-Resync. Bei Pufferüberlauf endet das Abonnement
   ausdrücklich mit Resync-Bedarf, statt unbemerkt Updates wegzulassen. Abbruch/Dispose entfernt die Anmeldung.
3. Ein akzeptierter atomarer Regelschritt erhöht StateVersion genau um 1, auch wenn er mehrere Ereignisse enthält.
   Ablehnungen/Abfragen ändern StateVersion und RNG nicht. Dauerhafte Sitz-/Statusmeldungen können den Cursor erhöhen,
   ohne die Regelversion zu ändern. Flüchtige Uhrsamples verändern weder Cursor noch Regelversion.
4. Der Kandidat kann im offenen Informationsprofil den Versionsfortschritt öffentlich ausgeben. Bei verdeckten Regeln
   ist noch zu prüfen, ob schon Update-Anzahl oder Versionszähler unzulässige Information liefern. Leere Eventlisten
   allein lösen dieses Problem nicht. Eine solche VIS-Baseline ist mit diesem Entwurf nicht freigegeben.
5. Idempotenzschlüssel ist `(MatchId, RuntimeEpochId, SeatId, ClientSeq)`. Derselbe Schlüssel und derselbe kanonische Request einschließlich
   ExpectedStateVersion liefern das ursprüngliche Ergebnis; diese Prüfung erfolgt **vor** einer neuen Stale-Prüfung.
   Anderer Request bei demselben Schlüssel liefert Conflict, keine zweite Wirkung.
6. Für erstmalige autorisierte, syntaktisch gültige Requests gilt die nächste Sequenznummer. Größere Lücken werden
   als OutOfOrder mit erlaubter Fortsetzungsinformation abgelehnt. Accepted/Rejected/Stale werden als Receipt gespeichert
   und verbrauchen jeweils eine Sequenznummer; Conflict, OutOfOrder und ungültige/unautorisierte Frames nicht.
   Nach Stale benötigt ein korrigierter Request eine neue Seq; ein Retry verändert seinen alten Request nicht.
7. Receipts der gespeicherten Historie bleiben für deren Lebensdauer einschließlich Wiederverbindungen erhalten;
   nicht gesicherte spätere Receipts sind nach Restore ausdrücklich nicht zugesagt (C1-RUNTIME). Ein Host
   darf ältere Receipts auslagern, aber dieselbe Seq nicht erneut ausführen. Nach dokumentiertem Verlust/Ablauf eines
   gespeicherten Matchs gibt es MatchUnavailable; keine neue Partie unter derselben Identität. Persistenzimplementierung
   ist RUNTIME-/Serverarbeit. Ein lokaler Prozessneustart ist ohne beauftragte Persistenz kein stilles Resume-Versprechen.
8. Atomarer Live-Commit umfasst Zustand, geordnete Sessionupdates/Record und Receipt. Erst danach wird Accepted bestätigt;
   dies ist keine Zusage dauerhaft geschriebener Crashdaten. Wiederaufnahme eines älteren Saves nur über neue Runtimeepoche (C1-RUNTIME).
   Verlorene Antwort erzeugt beim unveränderten Retry keine neue Wirkung. Abbruch vor Commit kann ohne Wirkung enden;
   Abbruch/Verbindungsverlust nach Commit rollt nichts zurück. Bei unklarer Antwort mit derselben Seq wiederholen.

Ein Submit-Receipt bestätigt ein bestimmtes Ergebnis samt zugehöriger Version, ist aber keine neue PlayerView.
Die explizite Restore-/Epochenwechsel-Ausnahme und die vollständige Prüfreihenfolge stehen in C1-RUNTIME.
Insbesondere darf der Receipt eines alten erfolgreichen Retries eine inzwischen neuere Sicht derselben Runtimeepoche nicht zurücksetzen.
Die Sicht wird über Snapshot und geordneten Update-Strom fortgeschrieben; doppelt empfangene Updates werden anhand
ihres sitzgebundenen Cursors nicht noch einmal angewandt. Queryantworten gelten nur für ihren angegebenen Bezugsstand.

### Abfragen, Projektion und Fehler

- `QueryAsync` bleibt der Clientpfad für Areas/LegalActions. Query und Antwort sind an StateVersion und RuntimeStamp gebunden.
  Nach zwischenzeitlichem Fortschritt gibt es StaleQuery, keine als aktuell bezeichnete Antwort auf alte Daten.
  Clientcache nur bei demselben Sitz/Runtimeepoche, derselben Sicht/Version und demselben Queryinhalt verwenden.
  Aktionsangebote zusätzlich bei geänderter Runtime-Revision/Pause/Freigabe invalidieren; reine Areas-Geometrie erteilt keine Rechte.
- Abfragen verändern weder Zustand, RNG, Cursor, ClientSeq noch Receipts. Keine Eintragung als Spielbefehl ins Replay.
  Reine Areas-Vorschau ist nach FR-03 auch im Gegnerzug, bei Pause und nach Partieende zulässig;
  aktuelle Aktionsangebote/Validate*-Abfragen erfordern den zulässigen aktiven Kontext, Hostpause sperrt sie.
- Legale Aktionsangebote sind von Bereichs-/Treffer-Vorschauen getrennte Varianten. Ein Vorschauwert ist keine Zusage,
  dass ein Befehl legal ist. Nur sichtbare eigene Einheiten dürfen über ihren Sitz abgefragt werden. FR-03 erlaubt diese reine Geometrie außerhalb eigener Aktivierung; sie erteilt keine Aktionsberechtigung.
- Autoritative GameEvents werden mit Vorher-/Nachher-Kontext in PlayerEvents übersetzt. PlayerView/PlayerEvents,
  Queryantworten, Agenteneingaben und öffentliche Fehler enthalten weder MatchState, echten RNG-Zustand noch StateHash.
  Sichtfilterung erfasst auch indirekte Lecks durch erreichbare Felder/LegalActions. C1-VIS/O-2 sind deshalb echte Grenzen.
- Die Query reserviert keine spätere Annahme. Bei gleicher maßgeblicher Version/Sitz und gültigen Eingaben dürfen
  Legalitätsangebot und konkrete Prüfung nicht ohne benannte fachliche Ursache widersprechen. Geometrische Vorschau
  ist kein Legalitätsangebot; ValidateAttack prüft die konkret gewählte Zusammenstellung ohne Zustand/RNG-Wirkung.
- Fachliche Ablehnung ist ein stabiler Code mit zulässiger RuleRef; unbekannte/unsichtbare fremde Ziele dürfen nicht
  allein durch verschiedene öffentliche Fehler aufgedeckt werden. Interne Diagnosen bleiben host-intern.
  Technische Fehler sind keine alternative Schadens-/Zugregel und werden nicht als fachlich abgelehnter Zug umetikettiert.
- Initial exakt passende ContractVersion; kein stilles Minor-/Patch-Downgrade. Unbekannte Wire-Varianten/-Felder,
  nicht unterstützte Profile oder Versionen werden definiert vor Ausführung abgelehnt. Zulässige Erweiterungen brauchen
  eine explizite Kompatibilitätsmatrix. Start-/Replayversion, RuleVersion und ContractVersion sind getrennt.

### Replay, Kanonisierung und Zufall

- Ein Replay besitzt normalisierte Mission, Aufstellung, effektive Definitionen/Profil, Engine-/Regeln-/Formatversion,
  RngStart mit Seed-/Stream-/Verfahrenskennungen sowie geordnete akzeptierte Client-/Systembefehle. MissionId oder Hash allein ersetzen diese Daten nicht.
  Nicht spielwirksame Anzeigen/Assets sind nicht stillschweigend RNG-/Regelinput. Kein Zugriff auf den aktuellen Katalog
  als fehlender Teil der alten Startdaten und kein automatisches Wiederbeleben historischer Engines.
- Hostzeit ist Diagnose, kein Replayeingang. Timeouts werden nur als freigegebene Systemursache aufgezeichnet. Export
  von Host-Replaydaten ist nicht die Spielersicht; bei verdeckter Information braucht die Herausgabe eigene Berechtigung.
- Kanonische Bytes: UTF-8 ohne BOM/Abschlusszeile; feste Schemafelder, Objektkeys nach vorzeichenlosen UTF-8-Bytes
  sortiert, keine Whitespace-Dekoration, Ganzzahlen dezimal ohne Exponent/Minusnull. Strings enthalten gültige
  Unicode-Skalarwerte; keine stille
  Normalisierung. Anführungszeichen U+0022 werden als Backslash plus Anführungszeichen geschrieben, Backslash U+005C
  als zwei Backslashes; Kontrollzeichen U+0000–U+001F als Backslash, `u00` und zwei kleine Hexziffern. Andere Zeichen als UTF-8.
  Jede Arrayordnung und jeder eindeutige Sortierschlüssel sind feldspezifisch in contracts.md C1-ORDER definiert;
  Befehls-/Ereignis-/Pfad-/Trigger-/Wellen-/Slotfolgen nicht heuristisch umsortieren. Doppelte IDs/Felder/Schlüssel
  werden verworfen statt durch letzte Werte ersetzt. Wire-/Token-/Hashdetails und Vergleichsbytes: C1-CANON unten.
- Digest: SHA-256 über Domäne plus kanonische Daten. Getrennte Domänen `goblin.start.v1`, `goblin.state.v1`,
  `goblin.view.v1`; jeweils genau ein LF nach dem Domänennamen. StateHash enthält alle regelwirksamen internen Daten,
  ViewHash ausschließlich die erlaubte Projektion ohne flüchtige Uhr-/UI-Werte. Start-/Rulesversion bestimmen das Schema.
- Für `goblin.start.v1` ist der Body exakt der vollständige StartSnapshot **ohne das oberste Wire-Feld `digest`**.
  Das Feld wird entfernt, nicht durch null oder einen Leerstring ersetzt. Alle anderen gültigen Schemafelder bleiben
  enthalten; etwaige gleichnamige Felder in untergeordneten Definitionen werden nicht pauschal entfernt. Der aus
  Domäne, einem LF und diesem Body berechnete Digest wird danach als `digest` eingetragen. Beim Lesen wird derselbe
  Body berechnet und der behauptete Digest damit verglichen. Reine Änderung des behaupteten Digest bleibt somit erkennbar.
  StateHash-/ViewHash-Cachefelder sind ebenso keine eigenen Hash-Eingaben; ihre Quellen sind die definierten
  regelwirksamen Zustandsdaten bzw. die erlaubte PlayerView, nicht ein selbstreferenzieller Snapshot-Umschlag.
  Digestwerte werden als genau 64 kleine Hexziffern ausgegeben und strikt geprüft.
- Checkpoints bei Version 0, nach jedem akzeptierten Regelschritt und am terminalen Stand. Größe später messen/optimieren;
  das allein ist keine Erlaubnis, Nachweisstellen wegzulassen. Deserialisierung verlangt passende Version/Digests,
  keine fehlenden Regeln oder Platzhalterdaten. Replays werden gegen die Checkpoints geprüft.
- Ganzzahlige Regelrechnung mit expliziten Grenzen und Überlaufprüfung; RNG-Modulo ist die ausdrücklich benannte Ausnahme.
  Kein Float-/Dictionary-Iterationsverhalten als unausgesprochene Regel. Grenzen und konkrete Fachdaten erst mit UNT/WPN
  und den Regeln abschließen; unerwarteter Rechenüberlauf bleibt technischer Fehler.
- C1-GEOM/C1-PATH unten konkretisieren exakt Koordinaten, Berührungen und die einzige automatische
  Pfad-Gleichstandsregel. Keine Bildschirm-/Float- oder Dictionary-Iteration als ungeschriebener Eingang.

### Kanonische Bytes und Hashbindung (C1-CANON)

**Technischer Kandidat zu Review #42, keine produktive Serializer-/Sicherheitszusage.**
Kanonisierung arbeitet erst nach erfolgreichem Parsing, Schema- und Referenzprüfung. Unbekannte Felder/Tags,
doppelte Objektkeys, ungültige Unicode-Skalarwerte und doppelte Collection-Schlüssel nicht still reparieren.
Die vollständige äußere Arrayordnung steht pro Feld in
[contracts.md C1-ORDER](contracts.md#sammlungsordnung-und-eindeutigkeit-c1-order).

**Wire gegenüber Kanonform:** Normale JSON-Nachrichten dürfen syntaktisch zulässigen Whitespace und beliebige
Objektkey-Reihenfolge verwenden. Parser dürfen bei Unions kein zuerst auftretendes kind verlangen; z. B. kann es
nach cells stehen. Die flache Form mit genau einem kind-Tag bleibt erhalten; ein normales Record-Feld namens kind
(wie MovementCostEntry.kind) wird nicht als Union missdeutet. Geparste gleiche Strings sind unabhängig von der
zulässigen JSON-Escape-Schreibweise gleich; keine Unicode-Normalisierung. Kanonische Ausgabe für Hashing,
Idempotenzvergleich und ausdrücklich kanonische Hostbytes hat **alle** Objektkeys nach vorzeichenlosen UTF-8-Bytes
sortiert, keine Dekorationsleerzeichen, genau die vorgegebene String-/Zahlform und feldspezifische Arrayordnung.
Eine normale Wire-Nachricht wird vor dem Vergleich normalisiert; Ordered-Arrays werden dabei nie vertauscht.
Dies erlaubt keine unbekannten Felder, stillen Defaults oder nachträgliche Änderung eines Originalrequests.

**Zahlform:** I32-Token haben genau die Form 0, eine positive Ziffer 1…9 gefolgt von Dezimalziffern oder ein Minus
vor einer solchen positiven Zahl; U32 nur die nichtnegative Form. Zusätzlich gelten die jeweiligen Wertebereiche.
1.0, 1e0, -0, +1 und führende Nullen werden **abgelehnt**, nicht zu 1/0 normalisiert.
I64/U64 bleiben die bereits definierten kanonischen Dezimalstrings; kein Zahlen-/String-Cast.
Bei JSON-Strukturlücken/ungültiger Tokenschreibweise Formatfehler, bei semantisch ungültigen Content-/Startwerten
ValidationIssue am Feldpfad. Dadurch wird kein fachlicher Submit-Fehler als Transportfehler umetikettiert.

**Escape-Prüfstring:** Die Skalarfolge
a, U+0022, b, U+005C, c, U+0001, U+001F, U+007F, é, U+2028, 😀
hat als kanonischer JSON-String genau die folgenden UTF-8-Bytes (Hex, ohne BOM oder Abschluss-LF):

```text
22 61 5c 22 62 5c 5c 63 5c 75 30 30 30 31 5c 75 30 30 31 66 7f c3 a9 e2 80 a8 f0 9f 98 80 22
```

DEL/U+2028/Nicht-ASCII werden hier nicht zusätzlich escaped. Das ist eine Encoderfixture, kein neuer Freitext
im StartSnapshot. Für einen reinen Keyvergleich kommt U+FFEE (ef bf ae) vor U+1F600 (f0 9f 98 80);
eine UTF-16-Code-Unit-Ordnung würde anders entscheiden. Die derzeit erlaubten Schema-Keys/IDs sind ASCII,
also wird dadurch keine Nicht-ASCII-ID freigegeben.

**Exakte Hash-Eingänge:** D(domain,body)=SHA256(UTF8(domain) ‖ 0a ‖ body), Ausgabe 64 kleine Hexziffern.
Kein BOM, CR oder weiterer Abschlussumbruch; body muss die für seinen Typ vorgeschriebene Kanonform haben.

| Digest | Exakter Body |
|---|---|
| StartSnapshot.digest | kanonischer StartSnapshot ohne genau sein oberstes Feld digest |
| HostStateImage.stateHash | die **unveränderten Bytes HostStateImage.canonicalState**, nach den folgenden Headerprüfungen |
| ViewHash | kanonische vollständige PlayerView, kein Snapshot-/Clock-/Runtime-/ViewHash-Umschlag |

Die Domänen sind unverändert goblin.start.v1, goblin.state.v1 und goblin.view.v1.

**HostStateImage.canonicalState:** Kein beliebiges Byteformat. Die Bytes sind das kanonische UTF-8-JSON eines
geschlossenen Rules-Formatumschlags goblin.rules-state.v1 mit genau diesen Feldern:

| Feld | Inhalt / Prüfung |
|---|---|
| format | exakt goblin.rules-state.v1 |
| engineVersion | VersionId, gleich HostStateImage.engineVersion und StartSnapshot.versions.engine |
| rulesVersion | VersionId, gleich HostStateImage.rulesVersion und StartSnapshot.versions.rules |
| stateVersion | U64-Dezimalstring, gleich HostStateImage.stateVersion |
| startDigest | Digest, gleich dem erfolgreich geprüften StartSnapshot.digest |
| data | der vollständige Rules-private Zustand im geschlossenen Schema des genannten Engine-/Rulesversionspaares |

Alle sechs Felder liegen **innerhalb der gehashten Bytes**; stateHash selbst liegt außerhalb.
Rules.Serialize erzeugt den kanonischen Umschlag; Rules.Deserialize verlangt kanonische Bytes, prüft Hash,
Formatkennung, alle Gleichheiten und das private Zustandsschema **vor** einer nutzbaren Created-Antwort.
Nur eine äußere stateVersion von 7 auf 8 zu ändern ist deshalb ungültig, auch wenn Bytes/Hash gleich blieben;
ein innerer Versionswechsel verändert den Hashbody und muss zusätzlich zum äußeren Image passen.
Änderung von data, Format oder startDigest verändert ebenfalls den Hashbody.
Unbekanntes Format/Schema oder fehlende/zusätzliche Headerfelder definiert ablehnen; kein Fallback auf rohe
Serializerbytes. Fachliche Arrayfolgen innerhalb data nicht heuristisch nach IDs sortieren.

data gehört zu MatchState, bleibt hostintern und ist **kein generisches Wire-/Client-JSON-Erweiterungsfeld**.
Jede akzeptierte konkrete Engine-/Rulesversion muss ihr geschlossenes privates Schema samt Arrayordnungen,
vollständigen regelwirksamen Feldern/RNG und Versionierung definieren; ein nicht unterstütztes Paar wird abgelehnt.
Das gemeinsame Dokument legt Hashrahmen/Deckung fest, nicht eine zweite interne Rules-Repräsentation.
Ein anderer Rules-/Fake-intern verwendeter Zustand ist keine Zusage identischer Bytes zwischen verschiedenen
Engineversionen. Seine korrekte Serialisierung und vollständige private Schemaabdeckung bleiben ausstehende
Implementierungs-/Konformitätsnachweise, kein bestandener CT allein durch diesen Text.

**RngStart und Save-Kohärenz:** RngStart liegt außerhalb StartSnapshot und ist daher nicht im Startdigest.
Der verpflichtende Checkpoint0 bindet nach vollständiger Rules-Initialisierung einschließlich erstem Beginn
den Zustand bei Version0 an Start und RngStart. RngStart bezeichnet den Generatoranfang vor dieser Folge;
im derzeit gewählten Standardstart gibt es keine Spielziehungen: alle Standardanfangseinheiten unbeschädigt,
keine fällige Geländeerholung, Aufstellung/Wellen und zugelassene Missionsaktionen ohne Zufall. Der interne
Generator steht damit auf dem Ergebnis des gewählten Seed-/Stream-Initialisierungsverfahrens einschließlich
seiner Warmups, ohne weitere Roh-/W6-Ziehung. Nicht mit Seed oder dem RngStart-Konfigurationsrecord gleichsetzen.
Ein künftiger Start mit zusätzlichem Zufall wäre gesondert zu entscheiden. MatchRecord.initialEvents hält die geordnete
Anfangsfolge; Replay erzeugt und vergleicht sie nach C1-START. Ohne Checkpoint0 ist ein Record nicht gültig.
Aktuelle Checkpoints ersetzen Checkpoint0 nicht.
RuntimeSave.matchId=record.matchId; RuntimeSave.start=record.start einschließlich Digest und aller normalisierten
Felder; RuntimeSave.rngStart=record.rngStart in **allen fünf Feldern**. Doppelte VersionSet-Felder, aktuelles
HostStateImage und passender Record-/Checkpointstand müssen ebenfalls zusammenpassen.
Bei Abweichung keine Teilpartie veröffentlichen. RngStart.streamId muss trotz U64-Wiretyp ≤9223372036854775807
sein; Werte ab 2^63 sind InvalidValue, kein Abschneiden. Laufenden RNG nie aus Seed neu initialisieren.

**Integrität, keine Authentizität:** Digests/Checkpoints erkennen einen Widerspruch zu den behaupteten Bytes,
keinen berechtigten Absender. Wer Daten und alle Digests/Checkpoints gemeinsam neu berechnet, wird durch reine
Hashprüfung nicht authentifiziert; Authentifizierung/vertrauenswürdige Persistenz sind getrennte Hostaufgaben.

**Domänen-Bytefixtures:** Nur für den Präfix-/Hashaufbau mit exakt dem künstlichen Body {} (7b7d), **kein gültiger
Start-/State-/View-Datensatz**. Die Hashwerte sind unabhängig mit SHA-256 nachgerechnet:

| Domäne | D(Domäne, UTF8({})) |
|---|---|
| goblin.start.v1 | 1bbb1fa18d14d56a9781ff673bac67891a26a2bd600e8c5c1462f3db2b5d0680 |
| goblin.state.v1 | 7fa2a1059f6b55b9378334bcbe7fc1b24be8d9993615d451e7a5bf09b57a1c91 |
| goblin.view.v1 | e75274d982c318901ba1276541ea285022bebf5b6be7072c14d4489115ec2cdb |

Echte komplette Start-/Save-/Viewfixtures benötigen gültige gebundene Definitionen und bleiben TEST-1-Arbeit.

### Exakte Koordinaten und Supercover-Geometrie (C1-GEOM)

**Technischer Kandidat zu O-8/DP-05a, kein neuer Fachbeschluss.** Dieser Abschnitt konkretisiert das gewählte
symmetrische strenge Supercover; unveränderte Sichtblocker/Start-/Zielausnahmen aus §9 und SPEC gelten zusätzlich.
Der aktuelle Wire-Typ Hex bleibt (q,r) aus zwei I32; keine Pixelkoordinaten, neue Wirefelder oder Float-Epsilon.

**Axial und Import:** s=−q−r ist eine nur rechnerische dritte Koordinate, kein weiteres Wirefeld.
Nachbarn in der festen Indexordnung 0…5: (1,0),(0,1),(−1,1),(−1,0),(0,−1),(1,−1).
Hexdistanz A↔B = max(|dq|,|dr|,|dq+dr|); Differenzen/Summen vor der Rechnung in einen ausreichend breiten
Ganzzahltyp heben. Die Distanz ist nicht der Bewegungspreis: Wegkosten und Aktionsbudgets bleiben getrennt.

Für einen ausdrücklich als **odd-r offset** deklarierten Import: r=row, q=col−floor(row/2);
zurück: row=r, col=q+floor(r/2). floor rundet auch bei negativen Zeilen gegen −∞ (nicht gegen 0);
z. B. (col,row)=(0,−1) ↔ (q,r)=(1,−1), (0,1) ↔ (0,1), (0,2) ↔ (−1,2).
Zwischenrechnungen verbreitern, danach I32-Grenzen prüfen; unpassende Werte nicht abschneiden.
Andere Offset-/Pixel-/Altdatenformate nicht still als odd-r behandeln. Das ist eine Importabbildung,
keine Zusage, beliebige historische Missionen bereits semantisch übernehmen zu können.

**Exakte Berührungsprüfung pro Zwischenhex H:** Die folgende ganzzahlige Einbettung stellt dieselben regelmäßigen
Hexfelder dar: Mittelpunkt C(q,r)=(2q+r,3r), Hex-Ecken relativ dazu
(1,1),(0,2),(−1,1),(−1,−1),(0,−2),(1,−1).
Die Achsenskalierung ist nur eine invertierbare geometrische Abbildung, keine Bildschirmgröße.
Ein Punkt relativ zu C(H) gehört zum **geschlossenen** Hexpolygon genau dann, wenn
|x|≤1, |y+x|≤2 und |y−x|≤2.

Für A≠B prüfe das geschlossene Mittelpunktsegment P(t)=C(A)+t·(C(B)−C(A)), 0≤t≤1.
H ist berührt, wenn das folgende rationale Intervall nicht leer wird:

1. Beginne L=0/1, U=1/1. Für jede der sechs Halbräume n·(P−C(H))≤k
   mit (n,k)=((1,0),1),((−1,0),1),((1,1),2),((−1,−1),2),((1,−1),2),((−1,1),2):
   a=n·(C(A)−C(H)), b=n·(C(B)−C(A)).
2. b=0 und a>k: kein Schnitt; b=0 und a≤k: keine neue Grenze.
   b>0: U=min(U,(k−a)/b). b<0: L=max(L,(a−k)/(−b)).
   Nenner bleiben positiv; rationale Werte durch exakte Kreuzprodukte vergleichen, nicht durch Division mit Rundung.
3. Sobald L>U: kein Schnitt. Sonst zählt der Schnitt **auch bei L=U** (reine Eckberührung).
   Ein Verlauf auf einer gemeinsamen Kante zählt beide Nachbarpolygone.
4. Entferne A und B aus der Zwischenfeldmenge; A=B hat keine Zwischenfelder.
   Kein Start-/Zielblocker allein sperrt die Linie. Die Sichtprüfung wendet die gewählten Blocker auf die übrige
   Menge an; A→B und B→A erhalten dieselbe Menge. Eine ausgegebene Feldmenge wird eindeutig nach (r,q) geordnet,
   ohne daraus eine neue Wurf-/Wirkungsreihenfolge abzuleiten.

Die Funktion ist geometrisch pro Hex definiert. Einfache Referenzprüfung kann alle endlich vorgegebenen
Kartenfelder prüfen; eine spätere schnellere Kandidatenerzeugung muss dieselbe Menge liefern.
Vorprüfung zulässiger Karte/Ziele bleibt getrennt; dies erfindet keine Sichtregel für nicht vorhandene Kartenfelder.
Für I32-Eingaben reichen verbreiterte Ganzzahlkoordinaten und vorzeichenbehaftete 128-Bit-Kreuzprodukte;
eine reine 64-Bit-Multiplikation kann überlaufen. Gleichwertige beliebig genaue Ganzzahlrechnung ist zulässig.
Kein stiller Wraparound oder Epsilon. Ressourcenlimits vor der Ausführung prüfen; kein stilles Weglassen von Blockern.
Das ist kein Komplexitäts-/WASM-Leistungsnachweis.

**Vergleichsfälle** (Zwischenfelder jeweils nach (r,q), nicht entlang des Strahls):

| A | B | Erwartete Zwischenfelder |
|---|---|---|
| (0,0) | (3,0) | (1,0), (2,0) |
| (0,0) | (1,1) | (1,0), (0,1); beide Randnachbarn zählen |
| (0,0) | (2,2) | (1,0), (0,1), (1,1), (2,1), (1,2) |
| (0,−3) | (1,1) | (0,−2), (1,−2), (0,−1), (1,−1), (0,0), (1,0); H=(1,−2) nur bei t=1/3 berührt |
| (0,0) | (0,0) | leer |

Jeden Fall umkehren; schon ein gewählter Zwischenblocker genügt, freies Zwischenfeld nicht.
Die Zahlen sind mathematische Referenzfälle, **keine bestandenen produktiven Rules-/Querytests**.

### Eindeutiger automatischer Wegvorschlag (C1-PATH)

**Technischer Kandidat, kein Eingriff in die freie manuelle Pfadwahl.** Ein Wegvorschlag minimiert zuerst
die Summe der positiven Eintrittskosten. Unter gleich teuren vollständigen Wegen gewinnt die **lexikographisch
kleinste Folge der Nachbarindizes 0…5 aus C1-GEOM**, verglichen als Ganzzahlen; bei einer echten Präfixbeziehung
ist die kürzere Folge kleiner. Das ist eine einzige Regel für Vorschau/automatischen Vorschlag, kein Wechsel
zwischen Lexikographie und einer anderen Warteschlangenordnung nach Zielkoordinaten.

Reproduzierbare Referenz: Dijkstra mit Warteschlangenschlüssel (Gesamtkosten, vollständige Indexfolge).
Pro Feld beste Kosten und Indexfolge speichern; bei gleichen Kosten eine lexikographisch kleinere Folge
übernehmen, nicht den zufällig zuerst eingetragenen Vorgänger. Veraltete Warteschlangeneinträge überspringen.
Positive Eintrittskosten sind Voraussetzung; ein kostenfreier Übergang darf nicht still in diesen Kandidaten gelangen.
Nachbar- oder Dictionary-Aufzählungsreihenfolge verändert das Ergebnis nicht.
Felder außerhalb der Karte, unpassierbares Gelände und lebende Belegung nach den gewählten Regeln sperren;
die eigene Startbelegung nicht. Kosten in verbreiterten Ganzzahlen addieren und vor Übernahme mit dem
zutreffenden Budget vergleichen, kein Überlauf oder garantierter Mindestschritt.

Ein zu betretendes erzwungenes Stoppfeld darf Ziel sein, wird aber nicht als Zwischenfeld weiter expandiert;
ein Startfeld mit Wrack/Ruine darf verlassen werden. Straßen/Gefahren/Reste und Stufenzulassung bleiben
nach den gewählten Regeln wirksam. Kein Gefahrenwurf in der Wegsuche. Die reine Areas-Vorschau nutzt ihr
nominales Budget; ein ausführbarer Befehl dagegen aktuelle Rechte und das aktuelle Aktionsbudget.
Ein vom Spieler bestätigter anderer legaler Weg wird unverändert geprüft/ausgeführt, weder auf den Vorschlag
umgeleitet noch still gekürzt. Rammen bleibt eine eigene konkrete Pfadprüfung inklusive Impact, kein automatisch
ausgelöster Move- oder Zielvorschlags-Sonderfall.

**Unterscheidender Gegenfall:** Start (0,0), Ziel (−1,2), alle nötigen Felder frei/offen mit Kosten 1:
Vorschlag [(0,1),(−1,2)], Indexfolge [1,2], Kosten 2.
Der ebenfalls legale Weg [(−1,1),(−1,2)], Indexfolge [2,1], Kosten 2 bleibt manuell zulässig, ist aber nicht der
automatische Vorschlag. Die frühere alleinige Dijkstra-Reihenfolge (Kosten,r,q) mit Behalten des ersten
gleich teuren Vorgängers würde den zweiten Weg wählen und widersprach der bereits beschriebenen
lexikographischen Nachbarfolge. Diese konkurrierende Empfehlung wird ersetzt, kein paralleler Altpfad.

### Gewählte Zufallsquelle und technische PCG-Konkretisierung

**Fachliche Auswahl bestätigt in #17:** PCG32 mit festgelegtem Seed-/Stream-Verfahren. Folgende genaue technische Form
ist die Ausarbeitung dazu und benötigt unabhängige Prüfung, keine erneute Auswahl eines anderen Generators:
`pcg32-xsh-rr-setseq-v1`, Referenz [pcg-c-basic @ bc39cd7](https://github.com/imneme/pcg-c-basic/blob/bc39cd76ac3d541e618606bcc6e1e5ba5e5e6aa3/pcg_basic.c).
Keine Paket-/Implementierungsübernahme durch diesen Dokumentations-PR.

- RngStart: Algorithmus-ID, Initialisierungs-ID `pcg32-seed-stream-v1`, W6-ID `u32-reject4-mod6-plus1-v1`,
  `Seed` im Bereich 0…2^64−1 und `StreamId` im Bereich 0…2^63−1. Keine still verworfenen hohen Streambits;
  Werte auf Wire als verlustfreie uint64-Dezimalstrings. Für jede Partie Parameter explizit setzen, kein Zeit-/Threaddefault.
- RngState: aktuelles uint64-Statewort und konstantes ungerades uint64-Inkrement `inc = 2*StreamId+1`.
  Seed 0 ist zulässig; gerades/abweichendes Inkrement und unbekannte Verfahrenskennung sind ungültig. Seed/Stream
  reproduzieren den Anfang; ein Savegame übernimmt den vollständigen aktuellen Zustand, initialisiert ihn nicht erneut.
- Initialisierung gemäß Referenz: State=0, Inkrement setzen, ein Rohschritt ohne Ausgabe; Seed modulo 2^64 addieren;
  ein zweiter Rohschritt ohne Ausgabe. Erst danach beginnt die Partiefolge. Diese beiden Initialisierungsschritte sind
  keine Kampfwürfe; ein optionaler Rohziehungszähler der Partie beginnt anschließend bei 0.
- Rohschritt: altes Statewort `s` merken; neues Statewort ist `(s*6364136223846793005+inc) mod 2^64`.
  Ausgabe aus dem alten Wort: `x = uint32(((s >> 18) XOR s) >> 27)`, Rotation `r = s >> 59`, Ausgabe
  `RotateRight32(x,r)`. Alle Shifts logisch, uint32-Kürzung vor Rotation; Wraparound ist hier beabsichtigt.
- Ein W6-Wurf: Rohwörter ziehen, solange Wert <4; erstes Wort ≥4 ergibt `1 + (Wort mod 6)`.
  Damit ist die akzeptierte Ergebnismenge durch 6 teilbar. Ein logischer Wurf kann mehrere Rohschritte benötigen.
  Vorschau, Ablehnung, KI-Suche und Darstellung ziehen nicht aus dem Partiegenerator.
- **Bestätigt ohne Zufallsziehung:** automatisches X ab 5:1; automatisch kein Effekt unter 1:2; X bei positivem A
  gegen effektives D0. Kein Dummywurf und kein Rohschritt. A=0-Beiträge sind nach DP-04 unzulässig, auch gegen D0. Ein Angriff mit mehreren
  Empfängern kann nur für die nichtautomatischen Wurfgruppen ziehen; keine neue Ziehung je Empfänger einer geteilten Gruppe.
- Speicher-/Replaystand bindet Engine-/Rules-/RNG-/Initialisierungs-/W6-Verfahrensversionen. Checkpoints enthalten
  State und Streamparameter, nicht nur den Seed. Reale RNG-Daten bleiben aus PlayerView/PlayerEvents heraus.
  Geländeeintritt und Gelände-Erholung folgen MOV-REST/DP-06; die stabile technische Ziehreihenfolge wird in §4 und C1-OPEN-08 behandelt.

Mathematisch mit unabhängiger BigInt-Modulorechnung ermittelte Vergleichswerte; Hexfelder sind feste Diagnosewerte,
kein abweichendes Wireformat. Die ersten sechs Rohwerte für Seed 42/Stream 54 entsprechen der veröffentlichten
[Minimalreferenz-Demonstration](https://www.pcg-random.org/using-pcg-c-basic.html):
`a15c02b7 7b47f409 ba1d3330 83d2f293 bfa4784b cbed606e`. Das ist noch kein Test einer C#-Implementierung.

| Seed / StreamId (dezimal) | State nach Initialisierung (Hex) | Rohwerte 1…3 (Hex) | States nach Rohschritt 1…3 (Hex) |
|---|---|---|---|
| 0 / 0 | 5851f42d4c957f2e | e4c14788, 379c6516, 5c4ab3bb | c0b18ccf4e252d17, cbb5f646404a560c, c7033129d2bd141d |
| 42 / 54 | 185706b82c2e03f8 | a15c02b7, 7b47f409, ba1d3330 | 2b47fed88766bb05, 8b33296d19bf5b4e, f7079824c154bf23 |
| 18446744073709551615 / 9223372036854775807 | 4f5c17a566d501a5 | 2675c047, 7779a837, a145aa13 | d6eeda8eb04b2500, 2945a042cd9080ff, 3daf93f29ad02dd2 |

W6-Vergleich aus jeweils frisch initialisiertem Zustand: Seed 42/Stream 54 → 4,4,3,2,2,5 bei sechs Rohziehungen.
Gesonderte Abbildungsfixture mit vorgegebenen Rohwörtern 0,3,4 → ein W6-Ergebnis 5 nach drei Rohziehungen;
Wort 4294967295 → W6=4. Diese Fixture prüft die Abbildung, keine behauptete PCG-Zufallsfolge.
Save/Load nach Rohschritt 3 muss mit Rohwert 4 (`83d2f293`) und danach derselben Folge fortsetzen.

Zusätzliche echte PCG-Rejection-Vektoren aus [Claudes unabhängigem Teilreview #42](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/42#issuecomment-7591648614),
hier erneut unabhängig mit BigInt-Modulorechnung bestätigt:

| Seed / StreamId | State nach Initialisierung (Hex) | Rohwerte 1…3 (Hex) | Erster logischer W6 |
|---|---|---|---|
| 166426116 / 54 | 8000380009eae14a | 00000003, c8b84375, dbd01987 | 2 nach zwei Rohziehungen |
| 1739563282 / 54 | 800020000de864c0 | 00000000, d5ee6ff0, cd366011 | 5 nach zwei Rohziehungen |

In beiden Fällen wird das erste Wort verworfen und das zweite akzeptiert, ohne Reinitialisieren oder Zählerreset.
Partiesaves bleiben an vollständig abgeschlossene Regelschritte gebunden. Die bisherigen drei Vektoren enthalten keine Verwerfung;
sie bleiben zusammen mit der synthetischen 0,3,4-Fixture gültig. Mathematische Werte, kein C#-Nachweis.

Der alte LCG mit alternierender Würfelparität ist damit nur Alt-Ist, nicht die Produktquelle. Seine früheren Vektoren
werden nicht als Konformitätsnachweis für PCG32 weitergeführt. Die konkreten Zahlen oben bestimmen keine Waffenwerte,
keine unbestätigten Sonderregeln und keinen Leistungsnachweis für Browser/WASM.

### Agenten, Simulation und Uhr

Die gewählten Informations-, Fallback-, Uhr-/Pause- und Budgetregeln stehen geschlossen in DP-09/10 und AI-01 (§9).
DecisionContext/Simulator erhalten nur PlayerView, eigene Modellzustände/Suchzufallsquelle und Budget, niemals echte
RNG-Zukunft. Runtime prüft Planbindung und jeden übernommenen Command erneut.
ThinkSlice kooperativ, kein hartes Unterbrechbarkeitsversprechen. Eigene Suchzeit je Phase aggregieren, keine
Neuzuteilung bei Neuplanung/Resume. RuntimeSave enthält AiPhaseBudgetSave, gebundene AiPhaseAllowance-Werte und SeatAgentBinding mit vollständigem
AgentProfile/ModelRef. Auf anderem Rechner dieselben Profile/Modelle erneut prüfen, kein stiller Ersatz;
Befehlsreplay benötigt dagegen kein KI-Modell als Regelinput.
Timeout nur TimeExpired mit aktuellem TurnToken, feste Folge EndActivation bei PerActivation.
Kein wählbares timeoutAction-Feld/TimeoutAction-Enum; unbekannte zusätzliche Felder vor Ausführung als
InvalidFrame ablehnen. Keine MatchBudget-/Forfeit-/EndPhase-Timeoutvariante oder vorsorgliche alternative Policy.
RuntimeStamp/Pause/ClockSample/RuntimeStatus ändern keine Regelversion oder Replayfolge; TimeExpired dagegen schon.
Die genauen Wirksamkeits-/Restore-Schnitte sind Teil C1-OPEN-08, reale Implementierung/Nachweise folgen getrennt.

## 6. Spezifikation der technischen Vertragstests

Dies sind **erwartete Prüffälle für TEST-1**, keine bereits implementierten oder bestandenen Vertragstests.
Fakes und spätere echte Implementierungen müssen dieselbe freigegebene Semantik erfüllen. Ein Beispiel-Fenster von
zwei Updates ist Testkonfiguration, kein Produktionsdefault. Live-Transport/Persistenz brauchen zusätzliche Integration.

| ID | Vorbedingung / Aktion | Erwartetes Ergebnis |
|---|---|---|
| CT-01 | Schritt genau während Snapshot/Subscribe-Start | Entweder im Snapshot oder genau einmal danach; kein Loch, keine doppelte Wirkung. |
| CT-02 | Cursor zwei Updates zurück, Fenster reicht | Beide Updates in Reihenfolge, Versionskette passt. |
| CT-03 | Cursor zu alt, fremder Sitz/Epoche oder voraus | Expliziter Snapshot-Resync; kein Warten auf erfundene Zukunft. |
| CT-04 | Langsamer Abonnent überschreitet Puffer | Resync-Bedarf und Ende; kein unbemerkter Drop. Dispose entfernt Anmeldung. |
| CT-05 | Ein akzeptierter Schritt erzeugt drei Ereignisse | Eine neue StateVersion, geordnete Ereignisse; keine drei Regelschritte. |
| CT-06 | Sitzstatus oder flüchtiges Uhrsample | Dauerhafter Status: Cursor darf steigen; Uhrsample: kein Cursor-/StateVersion-Fortschritt. |
| CT-07 | Gleicher Request/Seq/runtimeEpoch nach verlorener Accepted-Antwort innerhalb derselben gespeicherten Historie | Ursprünglicher Receipt trotz heute anderer Version; keine neue Regel-/RNG-Wirkung und kein Zurücksetzen einer neueren PlayerView derselben Runtimeepoche. |
| CT-08 | Gleiche Seq/Epoche mit geändertem Befehl oder ExpectedVersion | Conflict; ursprünglicher Receipt unverändert. |
| CT-09 | Erwartet Seq 3, Request mit Seq 4 | OutOfOrder ohne Wirkung; Seq 3 bleibt möglich. |
| CT-10 | Erstmaliger syntaktisch gültiger Request ist Stale/Rejected | Ergebnis wird Receipt, Seq verbraucht; unveränderter Retry liefert es wieder. |
| CT-11 | Fremder Sitz oder ungültiger Frame | Keine autorisierte SeatSeq verbraucht; keine fremden Informationen. |
| CT-12 | Abbruch vor/nach Commit, Antwort verloren | Vor Commit keine zugesicherte Wirkung; nach Commit kein Rollback. Identischer Retry klärt denselben Receipt. |
| CT-13 | Browser-Neuladen innerhalb derselben Runtimeepoche verliert lokale Seq/Pending-Daten, zuletzt auch Stale/Rejected; alter Writer hat noch einen Request in der Warteschlange | Writer-Join liefert explizit NextClientSeq/letzten Receipt; alte Bindung kann danach nicht committen. Bekannter unklarer Request wird unverändert geklärt; verlorene Absicht nicht automatisch neu gesendet. Kein Reset auf 1. Verlorenes gespeichertes Match: MatchUnavailable. |
| CT-14 | Query passend zur aktuellen Version | Daten tragen Version/Sichthash; Zustand/RNG/Cursor/Seq/Receipts unverändert. |
| CT-15 | Version weicht am seriellen Query-Prüfschnitt ab; bzw. Zustand läuft erst nach diesem Schnitt weiter | Im ersten Fall StaleQuery; sonst korrekt an den geprüften Schnitt gebundene Antwort. Keine als aktuell bezeichneten Daten eines anderen Schnitts. |
| CT-16 | Bereichsvorschau, LegalActions, fremde Einheit | Varianten getrennt, Sitzberechtigung/Profile geprüft; keine verborgenen Ziele/Blocker verraten. VIS-Variante benötigt O-2. |
| CT-17 | Serialisierung von Seq 9007199254740993 und uint64-Maximum | Verlustfreier Loopback als Dezimalstrings; Überlauf/ungültige Schreibweise abgelehnt. |
| CT-18 | Unbekannte Vertrags-/Replay-/Rulesversion oder Wirevariante | Stabile Versions-/Formatablehnung vor Ausführung; kein stiller Default. |
| CT-19 | Eingabe-Listen/Bytes nach Snapshot/Schritt verändern | Bereits ausgegebener Vorzustand und Snapshot bleiben gleich. |
| CT-20 | Sorted-Definitionslisten aus C1-ORDER anders anordnen; oberstes `digest` ändern/entfernen | Identische Hash-Body-Bytes ohne oberstes digest, kein null-/Leerwert-Platzhalter; andere Felder bleiben gebunden. Ordered-Arrays (auch Pfade/Events/Trigger/Wellen/Slots) nicht weg-sortieren. |
| CT-21 | Editor-Mission aufnehmen, Quelldateien/Katalog ändern oder entfernen | Replay nur aus geschlossenem Startsnapshot identisch; passende Engineversion vorausgesetzt. |
| CT-22 | Snapshot/Digest oder Checkpoint manipuliert | Ablehnung bzw. klar benannte Abweichung an der betroffenen Version; kein behaupteter erfolgreicher Replaylauf. |
| CT-23 | Gewählte PCG32-Form mit den drei Seed-/Streampaaren oben | Initialzustand, Rohwerte und Folgezustände stimmen; Initialisierung/W6-Abbildung eindeutig. Kein Nachweis durch alte LCG-Vektoren. |
| CT-24 | Autoritäts- und Sichtdaten serialisieren | Session/Agent/Query enthalten weder echten RNG noch StateHash/MatchState; Host-Replayexport separat berechtigt. |
| CT-25 | Gleiche erlaubte Sicht, andere versteckte echte Daten | Agent/Simulationsroot unverändert bei gleichem Suchseed/Annahmen. Vor verdeckter Baseline zusätzlich VIS-Regeln prüfen. |
| CT-26 | Agent bricht ab, überschreitet Budget, liefert ungültigen Plan | Definierte Diagnose/Fallback gemäß freigegebener Policy; jeder tatsächlich übernommene Befehl erneut geprüft. |
| CT-27 | Nach Planberechnung ändert sich die Ausgangsversion | Veraltete Entscheidung nicht ungeprüft übernehmen; neu planen bzw. passend ablehnen. |
| CT-28 | Uhr aktiviert, Befehl vor/genau/nach Deadline | Vorher annehmbar; Gleichstand/nachher Timeout zuerst. Request mit vorheriger ExpectedStateVersion anschließend Stale-Receipt mit Seq-Verbrauch. Ohne Uhr kein Timeout. |
| CT-29 | Verspäteter Timeout der vorigen Aktivierung | TurnToken passt nicht: keine Wirkung auf neue Seite/Phase. |
| CT-30 | Client hält Animationsbestätigung zurück | Keine unbegrenzte Hostuhrpause oder unautorisierte Eingabefreigabe. |
| CT-31 | PCG-Save/Load nach Rohschritt 3; Seed/Stream-Grenzen, gerades Inkrement | Exakte Fortsetzung statt Reinitialisierung; ungültige Parameter definiert abgelehnt. |
| CT-32 | Angriff mit zwei Beiträgen und mehreren Outcomereferenzen serialisieren | Geschlossene Ziel-/Beitrags-/Wurfvarianten, IDs und Reihenfolge erhalten; ein Regelschritt/eine Zusammenfassung, keine doppelte Schadensanwendung. |
| CT-33 | ValidateAttack bei derselben bzw. veralteter Sichtversion | Konsistente konkrete Prüfung oder StaleQuery; keine Reservierung, keine Ressourcen-/RNG-/Seq-Wirkung. |
| CT-34 | W6-Abbildung erhält Rohfolge 0,3,4 sowie uint32-Maximum; echte PCG-Verwerfungen zusätzlich CT-66 | Verwerfungen gezählt; Ergebnis 5 nach drei Rohziehungen bzw. Ergebnis 4. Logische Würfe und Rohschritte getrennt. |
| CT-35 | Jede geschlossene Start-/Join-/Submit-/Query-Antwort und der vorgeschlagene Codekatalog; mehrere zutreffende Gründe | Jede Antwort eindeutig abbildbar; kein unbekannter Variantenfallback. Nur erstmaliges Accepted/Rejected/Stale verbraucht eine autorisierte Seq; nur Accepted wirkt als Regelschritt. Ein tatsächlich zutreffender öffentlicher Code genügt, keine zugesicherte Priorität/Fehlervollständigkeit. StartRejected liefert keine Teilpartie; fremde Bindungen erhalten keine fremden Kontrollstände. |
| CT-36 | TransportTiming/Komponentenbereitschaft vor/an/nach eigener From-Grenze; Gegnerzug vor erstem eigenen Beginn sowie nach eigener A1, Save/Load/Query | Eigener Vergleichswert0 vor erstem Beginn, danach zuletzt begonnene eigene Nummer; fremde Nummer/Runde erzeugt keine Bereitschaft. From A2 bleibt während fremder Aktivierung nach eigener A1 unbereit. Keine Aktivierung0, Zusatzschritte, Refire oder Rechteresets; übrige Lebens-/Phasen-/Recovery-/Verbrauchssperren gelten. |
| CT-37 | Fixture eines ausdrücklich gewählten Träger-/Buchtverlustprofils: direkte Passagierauswertung NE, anschließender Folgeverlust | Direkte Auswertung bleibt erhalten; ursächlicher Träger/Buchtverlust und endgültiges DestroyUnit sind getrennt referenziert. Keine neue Wurfgruppe/RNG-Ziehung für den Folgeverlust und nur eine tatsächliche Zerstörung pro Empfänger. NotDirectlyEvaluated braucht keine erfundenen CRT-Werte. |
| CT-38 | Vollständigen Feldkatalog/Beispielnachrichten lesen; unbekannte Tags/Felder, gebrochene Typ-/ID-Referenzen, doppelte oder fehlende System-WeaponSlot↔AbilityId-Bindungen und große U64 | Alle Referenzen/Unionfälle geschlossen, Zahl-/Option-/Fact-Form eindeutig; verlustfrei oder definierte Ablehnung, kein catch-all. System-Slot und Fähigkeitenliste bezeichnen dieselbe Waffe, keine doppelten Rechte; Komponentenpriorität aus SystemDefinition.components. |
| CT-39 | Runtime erfasst RuntimeSave am selben seriellen Schnitt von Rules-Zustand, Record, Receipts und Uhr; ursprünglicher Request mit Stale-/Rejected-Receipt; Wiederaufnahme mit neuer Writerbindung/Epoche | Inkonsistente Save-/Record-/Receiptversionen vor Veröffentlichung ablehnen; internen RNG-Stand über Rules.Deserialize restaurieren. Exakter Requestvergleich bleibt möglich; gleicher Idempotenzschlüssel/anderer Inhalt ist Conflict. Gespeicherter Originalreceipt abrufbar, keine erneute Wirkung; kein View-Rollback innerhalb derselben Epoche. Älterer Restore nur über neue Epoche/autoritativen Snapshot, siehe CT-72. |
| CT-40 | Direktergebnis NE und Folgeverlust; EffectIds fehlen, sind doppelt oder gehören anderem Empfänger | Nur reale eindeutige Änderungsfakten desselben Schritts referenzieren; kein erfundener direkter X-Treffer, kein Zusatzwurf und keine doppelte Anwendung. |
| CT-41 | Vollständiges viewAfter plus PlayerEvents, danach alter Receipt und ClockSample | Client ersetzt Sicht genau am Schnitt; Ereignisse führen keine zweite Regelberechnung aus. Alte Receipts/ClockSamples setzen Version/Sicht nicht zurück. |
| CT-42 | Entfernte Tags RestoreHealth/HealthRestored/MatchBudget/ExplicitHiddenModel und unbekannte Engineeringjobs; Materialmangel/Werkzeugbedarf; technisches Requestlimit | Alte/unerlaubte Tags vor Wirkung als UnsupportedVariant ablehnen, kein versteckter HP-/Profilfallback. Materialmangel = BudgetExceeded, Werkzeugbedarf = AbilityUnavailable mit RuleRef, kein CargoNotReady. Keine Ressourcen-/RNG-Wirkung. Voller Vorrat allein sperrt Bergung ausdrücklich nicht. |

| CT-43 | Move/Ram mit konkret gewähltem Weg; billigere Alternativroute, Stopp vor dem angefragten Ende, Budget1/Kosten 2 | Weg erhalten oder vollständig ablehnen, nie umleiten/abschneiden; kein Eintritt/Wurf bei Ablehnung. Ram-Ende ist Vorgänger bei kostenpflichtigem Impact. |
| CT-44 | Terrainwurf bei Eintritt, automatische Erholung, fehlgeschlagene Gelände-Erholung; mehrere Einheiten in anderer Speicherreihenfolge erholen | Nur nötige logische Würfe, fällige Erholung nach UnitId in ordinaler UTF-8-Ordnung aus §4/C1-START; automatischer Fall davor ohne Ziehung, Fehlschlag kein zweites D. |
| CT-45 | Gebäude-/Fahrzeugverlust, Ruin-/Wrack-ID, Entfernen und Save/Load | Unterschiedliche Objekte/Herkunft; dieselbe ID entfernt nicht nochmals bergbar, keine Wiederkehr beim Restore. |
| CT-46 | BridgeToRiver mit intaktem Goblin, Disabled-U12 samt Ladung und vorhandenen Resten | Umwelt-Ganzverlust ohne gefälschte Slot-X; U12/Ladung bleiben, Reste sinken ohne Ertrag, kein RNG. |
| CT-47 | Welle blockiert drei Fenster; bedingt später freigegeben, doppelt ActivateWave, Save/Load | attempts und nextAttempt erhalten, kein halber Eintritt/Reset/Zusatzversuch; explizit Entered oder Discarded. |
| CT-48 | Alle drei Ziele; volle Runde am Limit; Ereigniskette entfernt Limit oder löst Einsturz aus | Erst vollständige Wirkungen/Ereignisse, normales Ziel, dann noch aktives Limit; Reserve zählt nicht lebend; einmal terminal. |
| CT-49 | Think-Budget2000 ms,350 ms Rest; Replan, Phasewechsel, Pause/Resume mit37 s Aktivierungsrest | Replan/Restore behält350 ms; Pause keine Suche/Zeit; nächste reguläre Phase neues Budget, mit Uhr min(Restphase,Restaktivierung). |
| CT-50 | Save bei NoClock-Pause oder laufender KI, kurz vor Deadline, Wiederaufnahme anderer Prozess | Konsistenter Runtime-Schnitt, Deadline vor Pause; Restore pausiert mit gleichem Rest und frischer monotoner Bezugszeit erst bei Freigabe. Kein altes Writercommit. |
| CT-51 | UnitDefinition.setupCost für alle 26, U04/U15 S1…3, Wellen/Cargo und fehlender Preis | Ganzzahlige Standardkosten, UnitId genau einmal inklusive aller Reserven; kein fehlender Preis0/1, keine Verlusterstattung oder erfundener Rabatt. |
| CT-52 | U07 angenommener NE auf normales Ziel, zweiter Einzelschuss desselben Ziels, zwei getrennte Tread-Angriffe; Cargo-Transfer nach Restore | Normale Zielbindung bleibt, Tread-Ausnahme getrennt; Waffen-/Trägertransferrechte exakt erhalten, nicht aus fehlendem Viewfeld neu freigeben. |
| CT-53 | Zwei Startfixtures mit identischen Missions-/Einheiten-/Gelände-/Limit-/RNG-Daten; nur GoalDefinition.kind unterscheidet Core von CoreAndDefenders. Tags serialisieren/deserialisieren; dieselbe Befehlsfolge zerstört den markierten Kern, beide Seiten behalten mindestens eine Truppe, kein Limitablauf oder zieländerndes Ereignis. | Roundtrip erhält beide unterschiedlichen Tags trotz identischer Definitionsfelder. Nach vollständigem Schritt: Core meldet Angreifersieg, CoreAndDefenders bleibt Running. Einheitliche Behandlung beider Tags bzw. Zusammenfallen beim Decoder ist ein Fehler; fachlicher Gegenfall zu FT-04, keine neue Zielregel. |
| CT-54 | Fahrzeug und U19/U23/U24 im Disabling-Modell; erstes D, zweites D/X, Gegnerfeuer-Erholung und Snapshot/Save | Gleiche Zustands-/Recoveryform ohne HP, unterschiedliche Kategorie bleibt: Building keine Reparatur/Truppe/Wrack, Disabled blockiert Sicht, beobachtet nicht; alter Vehicle-Modell-Tag abgelehnt. |
| CT-55 | Eigenbeschuss-D in eigener Aktivierung3; Save/Load, Aktivierung4/5, zulässige vorzeitige Fahrzeugreparatur | Sofort Disabled, ohne Reparatur4 aussetzen/Beginn5 erholen, kein weiterer Wurf; Fahrzeugreparatur früher erlaubt ohne Rückgabe verbrauchter Rechte/Readiness, Gebäude unreparierbar. |
| CT-56 | Areas eigener sichtbarer lebender Einheit im Gegnerzug, bei Pause und nach Partieende | Versionsgebundene reine Geometrie erlaubt; kein MatchEnded allein wegen Terminalität, keine Ressourcen-/RNG-/Cursor-/Seq-/Uhrwirkung, keine Zusatz-KI-Planung. Fremde/unsichtbare/tote Einheit ohne neue Informationsrechte ablehnen. |
| CT-57 | Movement-Vorschau fragt Movement/Gev ausdrücklich; gleiches Feld/Typ mit verbrauchtem Recht oder Disabled; U26-Gev, NoMove | Nominales Typ-/Treadbudget und geordnete Kosten-/Stoppvorschau, keine Aktionsfreigabe. Unzulässiges Gev definiert ablehnen, NoMove keine Bewegungsfelder, kein Raten aus Gegnerphase. |
| CT-58 | Zustand wechselt während gecachter Vorschau; viele/übergroße Areas-Abfragen, laufende aktive Uhr/KI | Cache nach Sicht/Version/Inhalt/Stufe binden; aktuell geprüfter Schnitt oder StaleQuery, keine erfundenen Zukunftsdaten. Hostlimits definiert ablehnen, kein stilles Kürzen und kein Uhrstopp/zusätzliches Planbudget. |
| CT-59 | Host pausiert: frischer Submit oder LegalActions/Validate*-Query vs gespeicherter identischer Submit-Retry und Areas | Neue Wirkung/Aktionsquery RequestRefused.MatchPaused ohne Seq-Verbrauch, ursprünglicher Retry liefert exakten Receipt ohne zweite Wirkung; reine Areas weiter erlaubt. Kein Pausezustand in Rules/Regelhash. |

| CT-60 | Axialdistanz/Nachbarn und ausdrücklich odd-r importierte Koordinaten einschließlich row=−1,1,2 sowie I32-Grenzen | Sechs definierte Nachbarn, Distanz symmetrisch; floor bei negativer Zeile. Gültiger Import/Export rundläuft exakt; außerhalb I32 definierter Fehler statt Abschneiden/Wraparound. |
| CT-61 | Sämtliche C1-GEOM-Vektoren jeweils vorwärts/rückwärts; Blocker nur am Start/Ziel bzw. auf genau einem Rand-/Ecknachbarn | Identische Zwischenfeldmenge; beide Randnachbarn zählen, auch reiner Punktschnitt L=U. Endpunkte allein sperren nicht, A=B ohne Zwischenfelder; keine Float-/Zoomabhängigkeit. |
| CT-62 | Rationaler C1-GEOM-Vergleich mit einer unabhängigen exakten Polygon-/Segmentprüfung, gemeinsame gültige I32-Translation und weit auseinanderliegende I32-Endpunkte | Unveränderte Berührungsentscheidung bei Translation; keine gerundeten Bruchgrenzen oder 64-Bit-Kreuzproduktüberläufe. Normale Karte/Zielvorprüfung bleibt erforderlich, keine neue Karte durch die Diagnosefixture. |
| CT-63 | C1-PATH-Gegenfall (0,0)→(−1,2), gleich teure Wege, wechselnde Karten-/Nachbar-Aufzählung; positiver gewichteter Graph mit Stoppfeldern | Vorschlag Kosten 2 mit Indexfolge [1,2], nicht [2,1]; allgemeines Minimum nach (Kosten,Indexfolge). Kein Expandieren eines betretenen Stoppfelds, Start darf heraus. Manueller anderer legaler Weg bleibt unverändert; Budget-/Belegungs-/RNG-Regeln weiterhin CT-43/57. |

| CT-64 | Jedes Seq-Feld gegen C1-ORDER; Sorted-Listen permutieren/doppelte Schlüssel, Ordered-Listen vertauschen; entryCosts.kind/defense.unitTypeId wiederholen | Alle 94 Felder explizit abgedeckt. Sorted-Permutationen gleicher Elemente gleiche kanonische Bytes, doppelte Schlüssel vor Hashen ablehnen. Ordered-Folge erhalten und bei geänderten Elementpositionen verschiedene Bytes; auch Trigger/Wellen/Slots nicht nach ID sortieren. triggerOrder referenziert die Arrayreihenfolgen-Regel, keine zweite Prioritätsquelle. |
| CT-65 | Gültiges HostStateImage mit C1-CANON-Header; nur äußere stateVersion ändern, inneren Header/data/Startdigest ändern, unbekanntes Format oder nichtkanonische Bytes | Äußerer Headerwiderspruch ohne nutzbare Partie abgelehnt; innere Änderung ändert Hashbody, Hash/Start-/Versionsabgleich erforderlich. Exakt domain+LF+canonicalState, keine Selbstreferenz. Kein Ersatz privater Rules-Schemaprüfung durch Digestgleichheit. |
| CT-66 | PCG-Rejection-Vektoren 166426116/54 und 1739563282/54 aus frisch initialisiertem Generator | Erstes Wort 3 bzw. 0 verworfen; W6=2 bzw. 5 nach genau zwei Rohziehungen/einem logischen Wurf. Keine neue Seedinitialisierung oder Partie-Speichergrenze innerhalb eines laufenden W6. |
| CT-67 | C1-CANON-Escape-Skalarfolge, reine UTF-8-Keyordnung, Unionkind an späterer Keyposition; I32/U32-Token 1.0/1e0/-0/+1 | Exakte vorgegebene Encoderbytes, keine Unicode-Normalisierung; Parser erkennt flache Union unabhängig von Keyposition. Nichtganzzahlige/unkanonische Zahlformen ablehnen, kein Cast. Testfixture erzeugt kein neues Freitext-Snapshotfeld. |
| CT-68 | Künstlicher Body {} und drei Domänen; BOM/CRLF/zweites LF/Abschlussumbruch gezielt hinzufügen | Exakte drei C1-CANON-SHA256-Werte nur für definierte Präfixbytes. Abweichende Bytes andere Digests; {} ist weiterhin kein gültiger Start-/State-/View-Datensatz. Neuberechnete Digests sind kein Authentizitätsnachweis. |
| CT-69 | Dieselben Daten mit EntryCost.Cost.value=0 aus Editor-Erstellung, Editor-Import und direktem Content-/Startpfad; außerdem1 und gewählte positive Werte | Content.Load liefert ContentResult.Invalid mit InvalidValue am entryCosts-/cost.value-Pfad; Rules.ValidateStart/CreateMatch ebenfalls InvalidValue und keine nutzbare Partie/RNG-Wirkung. Editor zeigt denselben Grund/Pfad, kein Aufrunden oder Impassable-/Editor-Sonderdefault. Gültige positive Werte bleiben zulässig nach denselben Kosten-/Budget-/Stoppregeln. |
| CT-70 | RuntimeSave und record mit unterschiedlichem matchId/start/rngStart, fehlendem Checkpoint0 oder streamId≥2^63 | Inkonsistente Gesamtdaten vor Veröffentlichung ablehnen; Startdigest bindet RngStart ausdrücklich nicht, verpflichtender Checkpoint0/Startvalidierung bleiben nötig. Großes U64 ist kein erlaubter Stream und wird nicht gekürzt. |

| CT-71 | Submit-Prüfstufen: gespeicherter gleicher/geänderter Request bei Pause/Terminalität, ersetzter Writer, Seq-Lücke, andere Epoche, Pause+InactiveSeat/Finished | Aktueller Writer: alter exakter Receipt bzw. Conflict vor Pause; ersetzter Writer stets WriterReplaced. Unbekannte alte Epoche HistoryChanged, falsche Seq OutOfOrder, frischer korrekter Request bei Pause MatchPaused ohne Seq; ohne Pause MatchEnded fachlich mit Seq. |
| CT-72 | Save Version7/NextSeq8, danach Accepted Seq8/Version8, Hostausfall/Restore des älteren Saves | Neue Epoche/Writer/Stream; Snapshot Version7/NextSeq8 autoritativ, gespeicherte Reste erhalten. Alter verlorener Request unverändert HistoryChanged ohne Wirkung, kein automatisches Umkopieren in neue Epoche. Neue ausdrücklich gebildete Absicht mit aktueller Epoche annehmbar; alte gespeicherte Receipts bleiben exakt. |
| CT-73 | Gültiger Cursor, Verbindung während Pause/Freigabe verloren, null oder mehrere nachzuholende Updates | Replay bis C und immer Synchronized mit RuntimeStatus/optionalem Clock am selben Schnitt; davor Aktionscache unsynchronisiert. Danach Livefolge ohne Lücke. NoClock/Finished clock=None; Abbruch vor Barriere erfordert erneuten Resume. |
| CT-74 | Aktionsquery vor Pause, Antwort verspätet nach Pause/Freigabe bei identischer StateVersion; alte Laufzeitepoche | RuntimeStamp-Bindung: StaleRuntime bei Eingangsmismatch; Success mit Schnittstamp, überholte Antwort verwerfen. Kein Recht durch Areas, keine Zusatz-KI-/Uhr-/RNG-Wirkung; Submit prüft stets aktuell. |
| CT-75 | Host-Pauseanforderung während abgeschlossenen/noch laufenden Regelschritts oder ThinkSlice; Frist beim Wirksamwerden erreicht | Nur sicherer abgeschlossener Schnitt, Zeit bis dahin zählt. Erreichte Deadline vor Pause abarbeiten, keine halbe Attacke. Bei Running Wiederholung im gleichen Zielzustand Unchanged ohne neue Revision/Budget. |
| CT-76 | Jede Create-/Restore-/Capture-/Pause-/Release-Resultvariante, fehlende Berechtigung, ungültiger Save/Engine/Hash, fehlendes Modell, Abbruch | Lokale geschlossene Ergebnisse; keine Teilpartie/Client-Netzsteuerung. Restore erst nach vollständiger Validierung/Admission, kein Ersatzmodell. Capture liefert RuntimeSave am Schnitt; Failed/Cancelled keine erfundene Spielablehnung. |
| CT-77 | Running/Finished und NoClock/PerActivation speichern/restaurieren; Pause/Release bei Finished und bereits erreichtem Pausenziel | activation nur Running Some, Finished None; remaining bei NoClock/Finished None. gespeichertes paused beschreibt alten Schnitt, Restore immer pausiert; Finished-Pause und -Release stets Refused.MatchFinished vor Unchanged, Lesen/Capture erlaubt. |
| CT-78 | Capture bei laufender KI, verbleibende Aktivierungszeit37s und Phasenzeit350ms; Livehost läuft weiter | Sicheren Schnitt und tatsächlich verbrauchte Suchdauer erfassen; derselbe Live-ThinkHandle/Suchfortschritt/BestSoFar bleibt allein durch Capture erhalten, keine implizite Uhrpause. Restore startet separat pausiert und plant mit gespeicherten Resten neu; keine serialisierte Suche oder neue Allowance. |
| CT-79 | Agent.Begin ungültiger Kontext/Modellverlust, Step/Cancel, fehlerhafter Simulationszustand bei Legal | AgentBeginResult.Stopped statt Scheinhandle; fremder/beschädigter lokaler Simulationszustand → technische Ausnahme, keine SimulationLegalResult.Rejected und kein erfundener RuleFailureCode; bestehender Failed-/Fallbackpfad. workUsed pro Step höchstens Slicelimit, Dauer durch Runtime gemessen; kein persistentes Phasen-Workkonto oder Resetgeschenk. Gestoppter Handle bleibt gestoppt. |
| CT-80 | KI-Planbefehl genau an Deadline und nach Pause/Restore, gültiger gleicher Fall für Menschenbefehl | Dieselben seriellen Submit-/Seq-/Receipt-/Epochengrenzen. Alte sourceRuntime nicht direkt übergeben; einfache Pause nur geprüfte neue Plankopie gemäß C1-HOST/CT-87, Restore stets verwerfen. Kein freier Replanrest; RecordedCause.Client bedeutet Sitzbefehl auch für KI. |
| CT-81 | ReadOnly fragt eigene Geometrie/aktuelle Legalität ab und versucht Submit; öffentlicher Writer-Join für KI-Sitz | Autorisierte Lesepfade mit aktuellem Kontext möglich, keine Schreibrechte; Submit/öffentlicher KI-Writer Unauthorized. Interner Runtimecontroller separat autorisiert, keine Human-Übernahme als Nebeneffekt. |
| CT-82 | Pufferüberlauf und alte Abonnementgeneration; Receipt mit historischer Cursor-Epoche nach Restore, verlorener Originalrequest | Genau terminales End(ResyncRequired), danach nichts. Alte Streamgeneration verwerfen; Receipt-Cursor kein Resumeanker neuer Epoche. Keine Zusage einer vollständigen öffentlichen History-API ohne Originalrequest. |

| CT-83 | Create und Restore Version7/NextSeq8 mit altem Sitzcursor Position20; danach erstes neues Update | Frische RuntimeEpochId und je Sitz frische EpochId, Streamposition0. Alter Subscribe-Cursor ergibt Snapshot+Synchronized im neuen Stream, kein HistoryChanged; neues Update Position1 nicht als Duplikat verwerfen. Normaler Resume/Pause/Freigabe behält Stream-Epoche. |
| CT-84 | Denselben älteren Save zweimal restaurieren, dazwischen neuer Commit im ersten Restorezweig | Beide Restores haben untereinander und zum Save verschiedene Runtime-/Sitzstream-Epochen. Jeder beginnt beim gespeicherten Version-/Seq-/Budgetstand; kein Mischen der Zweiglogs. Verlorener Request aus Save-Nachlauf oder erstem Restorezweig HistoryChanged, gespeicherter Originalreceipt exakt. |
| CT-85 | Aktionsquery und frischer Submit mit falschem Stamp/Version bei Pause und zusätzlich Finished/InactiveSeat/WrongPhase; passend gebundene Areas | Query zuerst StaleRuntime, dann StaleQuery, dann MatchPaused vor fachlichen Codes; stets ohne Seq. Submit behält Stufen1…9 (u. a. Pause vor Stale). Passende Areas bei Pause/Finished möglich, keine Aktionsrechte. |
| CT-86 | Capture unmittelbar vor/an/nach Deadline bei ausstehendem Timerdispatch; langsamer Abonnent, Capture-Failed/Cancelled nach Timeoutcommit; NoClock/pausiert/Finished | Vor Frist konsistenter Schnitt; ab Frist erst normaler TimeExpired-Commit einschließlich geordneter Update-Veröffentlichung, dann Save-Schnitt/Captured. Physische Zustellung darf später sein. Scheitert Capture nach Commit, bleiben Version/Record/Updates gültig, kein Captured/Rollback/zweiter Timeout. NoClock/pausiert/Finished ausgenommen. |
| CT-87 | Wiederholtes Capture ohne Regelwechsel, einfache Pause/Freigabe mit BestSoFar; Kopier-/Validierungszeit4ms bei Phasenrest350ms; danach Kontextänderung/Restore | Capture allein behält Live-Suchhandle/Fortschritt; Pause hält Suche an. Kandidat nur kontextgeprüft als neue Plankopie mit aktuellem Stamp; Original unverändert. Tatsächlich gemessene4ms ergeben Rest346ms, keine neue Allowance/Pauschale; Aktivierungsuhr läuft unpausiert weiter. Geänderter Kontext bzw. Restore immer verwerfen. |
| CT-88 | Live-Status/Clock mit kleinerer oder gleicher Revision, fremder Runtimeepoche, alter StateVersion/TurnToken/Abonnementgeneration; Status vor ViewUpdate | In gleicher Runtimeepoche niedrigere Revision verwerfen, bei gleicher Verbindungsreihenfolge und Token-/Versionsbindung. Zukunftsstatus bis ViewUpdate zurückhalten, alten Stand verwerfen. Kein Epochenwechsel durch Live-Item; nur autoritativer Synchronisationsschnitt. |
| CT-89 | SeatReceiptLog mit E0/Seq7 und E1/Seq8 versus zweimal Seq7 aus verschiedenen Epochen; Restore des älteren Zweigs | Verschiedene Ursprungsepochen erlaubt, Seq der gespeicherten Sitzhistorie eindeutig/sortiert. Dopplung: HostRestoreResult.Invalid(issues), ValidationIssue.code=InvalidValue, Field-/Indexpfad zur zweiten doppelten request.clientSeq, kein Teilhost/Refused/Failed. NextSeq fortsetzen, keine Zweigvermischung. |

| CT-90 | Elimination mit leerem tatsächlichem Anfangsbestand eines Sitzes, nur Gebäude oder Reserve auch earliest1; Gegenfall mit getragener Anfangstruppe | Vor erstem Beginn StartRejected/InvalidRoster am mission.initialUnits-Pfad mit betroffenem Sitz; ContentResult.Invalid/Editor gleicher Grund. Keine Start-/RNG-Wirkung oder Teilpartie. Tatsächliche getragene oder M0-Anfangstruppe zählt nach Soll, nicht erst zukünftige Welle. |
| CT-91 | AtActivation mit BeforeActivation/AfterActivation versus altem AfterStep; UnitDestroyed/WaveResolved nach Regelschritt | Begin/End einer benannten eigenen Aktivierung eindeutig abgebildet; AfterStep als ungewählter Enumwert vor Ausführung ablehnen. Zustandsbedingungen und vollständige Once-Kette nach Schritten bleiben erhalten. |
| CT-92 | ByTrigger-Welle frühestens A3, Freigabe durch Beginn-A3; Folgefreigabe einer anderen Welle erst durch WaveResolved in diesem Fenster; Blockierung/Save | Erste Welle gehört noch zum A3-Fenster und verbraucht nur bei tatsächlichem Versuch einen Versuch. Im Fenster neu freigegebene zweite Welle frühestens A4, kein Re-Scan/Zusatzversuch/Reset. Gespeicherte Teilnahmefolgen/attempts/nextAttempt bleiben erhalten. |
| CT-93 | Beginn-A1 mit Startwelle und einmaligem Brückeneinsturz, Verlust/Ladung/Reste, geänderter Eintrittskarte; initial terminaler Ausgang | Beginnkette/Stufe3 vollständig vor Eintritt; danach nur gültige vollständige Welle oder regulärer Fehlversuch. Kein früher Sieger/zweiter Notaussteiger-Treffer. Created.initialEvents und Record.initialEvents exakt, Zustand/Checkpoint0 nach ganzem Beginn, erster Snapshot0 vollständig; bei Finished keine Uhr/KI. |
| CT-94 | Create/Replay bei Version0; initialEvents und Checkpoint0 einzeln/beide manipuliert, gültig geänderte Seed-/Streamkonfiguration bei altem Checkpoint; Deserialize/Restore | Nach Vorvalidierung zuerst Ereignisse: Rejected/InvalidValue; erst bei gleicher Folge Hash: Mismatch0. Standardstart ohne weitere Spielziehung bindet den aus RngStart initialisierten RngState an Checkpoint0, nicht Seed als Rohzustand. Recordfolge nur aus CreateMatch; Deserialize leer und überschreibt sie nie. Kein Start-Seq/Entry/Refire oder projiziertes Anfangs-ViewUpdate; Snapshot0 vollständig, erstes reguläres Update erst0→1, bei initial Finished keines. |
| CT-95 | Core/CAD ohne tatsächliche Angreifer-Anfangstruppe (auch Reserve-only), Verteidiger nur mit gültigem Kern; CAD mit null Verteidigertruppen | Leerer Angreifer vor Beginn StartRejected/InvalidRoster. Verteidiger ohne weitere Truppe zulässig; CAD-Truppen-Teilbedingung bereits erfüllt, Kernauftrag/Angreiferüberleben gelten weiter. Ein durch Beginnfolgen sofort terminaler zulässiger Start ist dagegen Finished0, keine Startvalidierungsablehnung. |

| CT-96 | All[Begin A3, UnitDestroyed(u)]: u vorher/innerhalb derselben Beginnkette versus erst Feuer A3/A4 zerstört; anderer Sitz/Nummer/Grenzart | Zeitbedingung nur während exakt passender Grenzkette wahr. Vorher/innerhalb kann All noch dort auslösen; späterer Verlust löst es nicht nachträglich aus. End analog nur eigene Endkette, niemals im folgenden Begin. |
| CT-97 | Any[Begin A4, UnitDestroyed(u)]: u fällt schon im Feuer A3, später Begin A4; bereits Fired, Query/Save/Load/Restore | Any löst schon über UnitDestroyed aus, bei Begin A4 nicht nochmals. Keine dauerhafte Zeit-Latch, Fired bleibt erhalten. Query/Save/Load/Restore erzeugen/verlängern keinen Grenzkontext; kein zusätzlicher Wellenversuch oder neuer Grenzscan. |

| CT-98 | All[Begin A3, WaveResolved(W1,Entered)] mit W1 bereits in A2 versus erst im A3-Fenster eingetreten; Aktion gibt W2 mit earliest A3 frei, ferner falsches Terminalergebnis/späterer Eintritt | Früherer Abschluss: All in Beginnstufe3 wahr, W2 kann am einzigen A3-Fenster teilnehmen. Abschluss in Stufe5 desselben Beginns: All noch wahr, W2 aber erst A4 teilnahmeberechtigt, kein zusätzlicher A3-Versuch. Discarded erfüllt Entered nicht; erst nach Ende der A3-Grenze eingetretene W1 erfüllt den Zeitteil nicht rückwirkend. Once/Save/Restore bleiben erhalten. |

| CT-99 | U13 auf eigenem Stadtzentrum; Nachbar0 U05 auf Stadt, Nachbar4 zulässige Notausstiegsmehrbelegung U04 S1/S2 mit IDs inf-a/inf-b auf Stadt; alle vier Gruppen benötigen W6, übrige Nachbarn leer | Mit C1-RNG-Seed1453/Stream54 (nach Initialisierung keine vorherige Spielziehung) logische W6-Folge1,2,3,4: Zentrum→1, Index0→2, Index4/inf-a→3, Index4/inf-b→4. Keine (r,q)-Umsortierung (würde Index4 vor0 setzen), keine zusätzlichen Würfe für Leerfelder, kein neuer direkter Treffer auf Folge-Notaussteiger. Einheiten-/Kartenlisten variieren, Zuordnung bleibt. |

| CT-100 | U13 auf eigenem Stadtzentrum; Nachbar0 und Nachbar4 je U05 auf Stadt, Nachbar2 U12 auf Stadt mit zwei geladenen U04 S1/S2 (Kapazität1+2=3); übrige Nachbarn leer. Alle vier Gruppen benötigen W6; Ladungs-IDs stehen ordinal vor den Träger-/Einzelgruppen-IDs. | C1-RNG-Seed1453/Stream54 ohne vorherige Spielziehung: Zentrum→1, Index0→2, Index2/U12 samt beiden Mitfahrern gemeinsam→3, Index4→4. Genau vier logische W6/Rohziehungen (hier keine Rejection); direkte U12- und beide Ladungsauswertungen verwenden denselben dritten W6, trotz unterschiedlicher effektiver D (Stadt: U12 D4, U04 S1 D2/S2 D4). Ladung weder zusätzlich sortieren noch würfeln; Folgeziehungen dürfen sich nicht verschieben. Vollständige direkte Auswertung vor etwaigen Transportfolgen, keine Folgeziehung/zweite Explosion. Karten-/Einheiten-/Ladungslisten variieren, Zuordnung bleibt; keine illegalen Start-Mehrbelegungen. |

**C1-CODE-Fixturekonvention für CT-101…112:** Gewähltes offenes Vollprofil, reguläre Standardstarts und
nur erreichbare Zwischenstände; A/B sind Sitze, nicht Mensch/KI. Soweit nicht abweichend: laufende
Elimination, A am Zug, beide Seiten mit zusätzlicher lebender Truppe außerhalb der Prüfgeometrie,
unverbrauchte Rechte, bekannte Referenzen, keine fällige Uhr. Koordinaten liegen auf einer ausreichend
großen vollständigen Hexkarte, sonst offene unbesetzte Felder ohne Straßen/Reste. Ein fehlendes Objekt ist
eine wohlgeformte Request-ID, keine fehlende Pflichtangabe. Geänderte Defektkombinationen sind getrennte
Fixtures, kein nachträgliches Manipulieren des opaken MatchState. Alle angegebenen Schadens-/Verbrauchs-/
Reparaturzustände durch zulässige Vorgeschichten herleiten. Keine neue Startschaden-/Profilfreigabe.

| ID | Fall | Erwartete technische Abnahme |
|---|---|---|
| CT-101 | Nach legalem Missionsende mit letztem Stempel Movement: B versucht Attack mit leerer Beitragsliste. Gegenfälle vor Ende bei A-Movement, B-Anfrage bzw. A-Attack | Finished immer MatchEnded, keine laufende Phase/aktive Seite aus dem letzten Stempel erfinden. Im laufenden A-Zug B→InactiveSeat vor WrongPhase/InvalidContributionSet; A-Attack in Movement→WrongPhase; A-Fire mit leerem Satz→InvalidContributionSet. Direkte Prüfung/Apply bzw. entsprechende ValidateAttack gleich, äußere Runtime-Stufen separat CT-111. |
| CT-102 | A-Fire, bekannte gegnerische lebende Ziele. Doppelter Beitrag (u,a), auch mit anderem FireMethod, plus weiterer unbekannter Contributor; danach eindeutiger einzelner unbekannter Akteur bei unbekanntem Ziel; danach bekannter Akteur/unbekannte Ability und unbekanntes bzw. bekanntes Ziel | Dopplung→InvalidContributionSet ohne Konsum/Sortierreparatur. Eindeutiger fehlender Akteur→ActorUnavailable, kein erfundener Kombinations-/Distanz-/LoS-Fehler. Bei gültigem Akteur fehlendes Ziel→TargetUnavailable vor AbilityUnavailable; mit gültigem Ziel unbekannte Ability→AbilityUnavailable. Fehlende ID-Form/Pflichtfelder dagegen bereits InvalidFrame, keine fachliche Seq. |
| CT-103 | Ausgehend von zwei an sich kombinierbaren A-U01-Beiträgen: erster außerhalb Reichweite, im zweiten unitId durch unbekannte ID ersetzt; beide Reihenfolgen. Gegenfälle zwei verschiedene bekannte Akteure mit je unbekannter Ability; anschließend bekannte intakte U01-Waffen gegen Treads als verbotene Kombination | Über alle Beiträge ActorUnavailable vor OutOfRange, unabhängig davon, welcher zuerst untersucht wird. Gleicher Code AbilityUnavailable: Details des ersten deklarierten Beitrags; Umstellen der Ordered-Beiträge darf diesen Bezug ändern, keine Dictionaryordnung. Semantisches InvalidContributionSet nur bei vollständig aufgelösten benötigten Definitionen/Ziel, kein Erraten aus fehlender Ability. Bei tatsächlich verbotener Kombination Vorrang vor individuellem verbrauchtem Waffenrecht. |
| CT-104 | A-U01 auf (0,0), B-U01 auf (4,0), freies Sichtblocker-Stadtfeld (2,0), A-Fire, Reichweite3. Gegenfall Ziel (3,0), danach Blocker entfernt | Zunächst OutOfRange vor LineOfSightBlocked; mit Ziel (3,0) allein LineOfSightBlocked; ohne Blocker legale Vorschau, noch keine Ziehung. Vorprüfung/Apply-Annahme identisch; ein abgelehnter Angriff verändert weder RNG noch Feuerrecht. |
| CT-105 | A-U02 auf (0,0), Hauptbudget3, Move über (1,0),(2,0),(3,0),(4,0), eigenes lebendes Objekt am Endfeld. Gegenfälle Endfeld frei; nichtbenachbarter Weg (1,0),(3,0),(4,0),(5,0); leerer Weg; tatsächlicher Move einer aufgestellten U14 | Belegtes bekanntes Ziel und Kosten4→DestinationUnavailable vor BudgetExceeded. Freies zusammenhängendes Ziel→BudgetExceeded (available3/required4). Sprungfolge→PathUnavailable, keine erfundene Budgetsumme; leer→PathUnavailable ohne Zielhexfehler. U14-NoMove→AbilityUnavailable, kein M0-Transferverbot daraus ableiten. Kein Ersatzweg oder Teilweg. |
| CT-106 | A-U12 mit bereits getragenem U04 S1, daneben aktives eigenes U14 zum Laden (Kosten3); Gegenfall daneben U04 S3. Alle Beteiligten/Fristen/Rechte sonst zulässig | U14 würde Infanterie/Drohne mischen und Kapazität4>3 ergeben: CargoTypeUnsupported vor CargoCapacityExceeded. U04 S3 ist typzulässig, aber Gesamt4>3: CargoCapacityExceeded. Vorzustand mit S1 ist legal, kein überladener Start. Aktive eigene Nichtträgereinheit statt U12→AbilityUnavailable, keine erfundene Kapazität0. |
| CT-107 | U04 ist nach legalem Absitzen in derselben A-Aktivierung neben U12; Wiederladen trotz verbrauchter Hauptbewegung. Separat U14 nach legalem Absetzen, in derselben eigenen Feuerphase; ferner Forge-Bucht nach zulässiger Reparatur durch benachbarten U16 intakt, aber From nächste eigene Aktivierung | Wiederladen→CargoTimingBlocked vor BudgetExceeded. U14-Feuer→CargoNotReady vor allgemeinem verbrauchtem Feuerrecht. Noch unbereite intakte Bucht→CargoNotReady, auch bei bereits verbrauchtem Drohnentransferrecht; zerstörte Bucht dagegen AbilityUnavailable, unbekannte Bucht TargetUnavailable, kein Readiness-Default. Unbereites Engineeringwerkzeug→AbilityUnavailable, kein CargoNotReady. |
| CT-108 | A-U16 mit Material0 nach früheren zulässigen Aufträgen, neue unbenutzte Aktivierung; RepairVehicle auf eigenes aktives U01 in Abstand2. Varianten Ziel Disabled, dann benachbart; schließlich fremdes Ziel | Wirkungslosigkeit bei aktivem Ziel→AbilityUnavailable vor OutOfRange und BudgetExceeded. Disabled in Abstand2→OutOfRange vor BudgetExceeded. Disabled benachbart→BudgetExceeded (Material available0/required1). Fremdes Ziel→TargetUnavailable. Voller Vorrat bei legaler Salvage bleibt zulässig, kein Budgetfehler wegen verfallenden Überschusses. |
| CT-109 | U26 auf (0,0): Areas.Movement für Gev im Gegnerzug/bei Pause/nach Partieende; danach unbekannte Akteur-ID. Bekannter CommandKind in isolierter technischer RuleProfile.commandKinds-Fixture ausgeschlossen | Bekannter U26→ProfileActionUnsupported für unzulässige GEV-Stufe, keine MatchEnded/InactiveSeat/WrongPhase. Unbekannter Akteur→ActorUnavailable, da Stufenzulassung nicht bestimmbar. Die ausgeschlossene bekannte CommandKind-Variante ergibt nach passenden Kontextstufen ProfileActionUnsupported; dieser reine Profiltest erteilt keinen neuen produktiven Teilprofilstart. Unbekannter Tag bleibt UnsupportedVariant davor. |
| CT-110 | ApplySystem(TimeExpired) bei PerActivation: Finished mit altem Token; Running mit anderem Sitz oder anderer eigener Nummer; passendes Token in Movement/Fire/Gev. Separat Running/NoClock mit passendem Token | Finished→MatchEnded vor ExpiredTurnToken. Running falscher Sitz/Nummer→ExpiredTurnToken, kein InactiveSeat/WrongPhase. Passender Token schließt jede aktuelle Phase über den normalen gesamten Aktivierungsabschluss ab, keine Phasennummer im Token. NoClock mit passendem Token→ProfileActionUnsupported. Keine Host-/Client-Zeitmessung durch Rules, kein Sitz-Submit von SystemCommand. |
| CT-111 | Passender serieller Schnitt für dieselben konkreten Validate*/Apply-Eingänge; frischer korrekter Submit. Dazu jeweils StaleRuntime/StaleQuery, Pause, alter exakter Rejected-Retry und abgelaufene Deadline gemäß CT-71/85/86 | Fachlicher Primärcode/Rejection gleich; Rules.Validate*→Illegal, Session.Validate*→Success mit Illegal-Payload, Apply→Rejected, frischer Submit→gespeicherter Rejected-Receipt mit genau einem Seq-Verbrauch. Query ohne Seq/Receipt. Äußere Stufen gehen vor: Query Stamp→Version→Pause; Submit Receipt/Conflict und Pause/Stale wie C1-RUNTIME, Deadline kann erst Zustand ändern. Historischer Retry bleibt ursprünglicher Receipt ohne Neuauswahl. |
| CT-112 | Autorisierte Areas eigener lebender Einheit und LegalActions mit/ohne Einheitenfilter; keine passende Grundaktion; Karten-/Definition-/Dictionaryaufzählung ändern, Abbruch/Repeat der reinen Vorprüfung | Areas behält FR-03 einschließlich NoMove-Leermenge, keine Rechte durch Vorschau. LegalActions bei Finished/anderem aktiven Sitz→MatchEnded/InactiveSeat, ungültiger Filter→ActorUnavailable; einzelne illegale Kandidaten nicht als Gesamtfehler, leere legale Angebotsmenge Erfolg. Gleicher Eingang→gleiche Auswahl/Details, keine Nebenwirkungen durch Wiederholung/Abbruch; keine andere RNG-/Material-/Rechte-/Version durch Prüfung. Kein behaupteter realer Abbruchlatenznachweis. |

**C1-VERSION-Fixturekonvention:** CT-113…120 sind technische Vorgaben für die spätere Testimplementierung.
Jeweils genau die genannte Versions-/Kohärenzverletzung bei ansonsten gültigen Daten und erlaubtem Kontext;
ein expliziter technischer Prüfkatalog mit unterstützten Testkennungen ersetzt keinen produktiven Enginebeleg.
Echte Engine-/Modellartefakte werden in positiven Zulassungsfällen nicht durch bloße Kennungsstrings vorgetäuscht.
Mutierte Versions-/Headerwerte mit den sonst nötigen Kopien/Digests konsistent aufbauen; zusätzliche echte
Validierungsfehler begründen keine hier erfundene globale Diagnosepriorität.

| ID | Fall | Erwartete technische Abnahme |
|---|---|---|
| CT-113 | Autorisierter Join mit passender vs anderer wohlgeformter contractVersion; danach gebundener Submit/Query und unbekannter Tag | Unpassender Join→RequestRefused.UnsupportedContractVersion ohne Writerrecht/Seq; erfolgreicher Join echoiert exakt. Folgerequests benutzen Bindung, kein erfundenes contractVersion-Feld im Envelope. Unbekannter Tag bleibt UnsupportedVariant, Framefehler InvalidFrame. |
| CT-114 | Je Mutation ein eigenes Fixture gemäß C1-VERSION-Fixturekonvention oberhalb: ContentRequest.expectedSchema sowie StartSnapshot.versions.contract/content/replay einzeln unbekannt; separater gültiger Datengegenfall mit deklarierter, aber lokal nicht ausführbarer Engine | ContentResult.Invalid/StartResult.StartRejected/ReplayResult.Rejected mit UnsupportedSchemaVersion am jeweiligen Feld, keine Codeerfindung UnsupportedContractVersion unter ValidationCode. Bekannte datenvalide Form darf Loaded ergeben, aber kein Hoststart ohne tatsächliche Engine. ContentResult.Unavailable nur bei nicht lesbarer Quelle. |
| CT-115 | versions.rules unbekannt; bekannte RuleRef.id mit unpassender version; unbekannte Regel-ID; unzulässige Profilrevision | UnsupportedRulesVersion, UnsupportedRulesVersion, UnknownDefinition bzw. UnsupportedProfile mit konkretem Pfad. Keine Teilpartie oder ProfileActionUnsupported für diese ganze Start-/Profilbindung. Neue zulässige Missionsdaten unter gleicher Regel-/Datenform ändern nur Startdigest; kein automatischer Schema-/Regelbump. |
| CT-116 | versions.engine unbekannt, deklarierte bekannte Engine ohne ausführbares Artefakt, tatsächlicher Adapter mit anderer unterstützter Identität; eigener expliziter Fake-Enginegegenfall | Fehlende exakte Engineunterstützung→UnsupportedEngineVersion in StartResult.StartRejected/ReplayResult.Rejected/HostStartResult.Invalid/HostRestoreResult.Invalid; keine andere Engine oder vorgetäuschte Produktversion verwenden. Fake nur im ausgewiesenen Testkontext unter eigener Enginekennung mit eigenem Privatschema; keine identischen Bytes zwischen Engines zugesagt. |
| CT-117 | RngStart.algorithm/initialization/dieMapping einzeln unbekannt; streamId=2^63; RngState.algorithm/Inkrement widersprüchlich; ValidateStart ohne RngStart | Verfahrensfehler UnsupportedRulesVersion, Bereichs-/Fortsetzungswiderspruch InvalidValue. ValidateStart prüft keinen fehlenden RNG-Parameter; CreateMatch/Replay/Host die tatsächlich vorhandenen Daten. Keine Rohziehung/Teilinitialisierung bei Ablehnung und kein Abschneiden hoher Streambits. |
| CT-118 | Je Mutation ein eigenes Fixture gemäß C1-VERSION-Fixturekonvention oberhalb: Record/Start-Versionkopien, äußerer Image-/innerer Headerstand einzeln widersprüchlich; unbekanntes goblin.rules-state-Format, Hash falsch, bekanntes privates Schema verletzt | Bekannte widersprüchliche Werte InvalidValue; Format UnsupportedSchemaVersion; Hash DigestMismatch; verletztes bekanntes Privatschema InvalidValue. Für isolierte Versionswidersprüche explizit bekannte technische Testkennungen verwenden. Deserialize.Created erst nach ganzer Prüfung mit initialEvents leer; Restore.Invalid statt Failed/Refused, keine Teilveröffentlichung. |
| CT-119 | Version-/Unterstützungsfehler vor Replaylauf vs gültiger reproduzierter Lauf mit falschem Checkpoint; Modellartefakt/InputSchema/Format/Ressourcen einzeln unpassend | ReplayResult.Rejected bei ersterem, Mismatch nur für tatsächlich berechneten Hashunterschied; bestehende initialEvents-vor-Checkpoint0-Priorität erhalten. Modellzulassung getrennt: ModelUnavailable/InputSchemaMismatch/ModelFormatUnsupported/ResourcesUnverified in ProfileAdmission.Rejected oder HostStart/Restore.AdmissionFailed, keine neue Validation-/Protokollvariante. Fehlendes KI-Modell sperrt den Hostrestore mit dieser KI, nicht die Verifikation des ansonsten gültigen gespeicherten Befehlsrecords. |
| CT-120 | Kandidatenkennung in anderer Großschreibung oder mit vermeintlich äquivalentem Minor-/Patchsuffix; erlaubter Regelschritt und Restore bei unverändertem VersionSet | Keine Alias-/Semververhandlung: unpassende Kennung definiert ablehnen. Regelschritt ändert StateVersion, Restore Runtime-/Sitzstream-Epoche, nicht ContractVersion/Regel-/Contentversion. Gleiche ContractVersion allein genügt weder für fremde private Statebytes noch für fehlende Engine-/Modellzulassung. |
| CT-121 | Je ein lokaler Success-/Rejected-Fall für QueryAreas und LegalActions, daneben äußere Stale-/Pauseablehnung | AreaQueryResult bzw. LegalActionsQueryResult sind geschlossene lokale Helfer. Success wird ausschließlich als QueryPayload.Areas bzw. LegalActions samt Bindungen des geprüften Schnitts ausgegeben; Rejected als QueryResult.Rejected. Keine zusätzlichen Wiretags/-felder, keine äußeren Sessionfehler als Rules-Helfervarianten. |
| CT-122 | Abonnement nach Subscribe lesen, kooperativ beenden, Lesen abbrechen, wiederholt Dispose; Verbindung vor End verloren, Pufferüberlauf separat | Ein geordneter Leser, kein zweiter Subscribe/Schnitt; regulär genau ein terminales End und danach nichts. Abbruch/Dispose meldet ab; keine Endzustellung nach lokalem Abbruch/Transportverlust garantiert, keine zusätzliche Wirevariante und kein Commitrollback. Neuer Leser verwendet Subscribe/Resync; Partie läuft weiter. |
| CT-123 | OpenInformation-Simulationswurzel für A; EndPhase über Aktivierungsende zu B, legale B-Aktion, terminaler Zweig und Zustand aus anderer Wurzel | Legal/Apply folgen dem hypothetisch aktiven Sitz/Phase/Rechten, Sicht-/Plansitz bleibt A. Gegenzüge nur im Suchzweig, kein automatisches Horizontende bei Sitzwechsel; Finished auf gültigem Zustand → Rejected.MatchEnded; fremde Wurzel → lokaler technischer Aufruffehler, keine fachliche Rejection. PlayerEvents bleiben an A projiziert, echte RNG/State/Cursor/Uhr und Writerrechte unverändert; Planübernahme für A weiterhin vollständig revalidiert. |

## 7. Fachliche Prüffälle nach Auswahl und Spezifikation

Dies sind **erwartete Prüffälle**, keine ausgeführten Regeltests. Gewählte Fälle aus §9 sind Sollvorlagen;
FR-01…03 sind ausdrücklich gewählt; die neuen CT-/FT-Fälle folgen diesem Soll, keine ungewählten Defaults. Quellenzahlen ersetzen keinen tatsächlichen Rules-Test.

| ID | Bezug | Erwarteter Abnahmefall |
|---|---|---|
| FT-01 | DP-08 | Beide Sitze Movement→Fire→Gev, freiwillig mit Restaktionen beenden; volle Runde nach beiden, eigene Aktivierung getrennt. |
| FT-02 | MOV-REST | U02/U12 3+2, U10/U11 4+3; U26 Skimmer2 ohne GEV; eine ganze Bewegung je zulässiger Phase. Zugelassene GEV auch ohne Hauptbewegung, kein Budgetübertrag; übrige Phasen-/Zustandssperren gelten. |
| FT-03 | DP-06 | Gegnerfeuer-D überspringt genau nächste eigene Aktivierung; zweites D zerstört; Gelände-Erholung1/2 bleibt,3…6 aktiv. |
| FT-04 | DP-08/OBJ | Gegenüberstellung CT-53: Kern fällt, beide Seiten behalten Truppe → Core Angreifersieg, CoreAndDefenders läuft weiter. Bei gleichzeitigem eigenem Totalverlust priorisieren beide Kernziele Verteidiger; Elimination beidseitig leer: Draw. |
| FT-05 | DP-02/MOV | Alle Kosten-/D-Zeilen, Straßenoverlay und Wasserzugang; stationäres Landobjekt darf platziert werden trotz NoMove. |
| FT-06 | DP-05/MOV | Gleich teure Wege frei wählen, eigene Einheiten kein Durchzug; M1/Kosten 2 abweisen; erstes Stoppfeld muss Wegende sein. |
| FT-07 | DP-05/12 | Supercover richtungssymmetrisch und Kantenkontakt; Start/Ziel nicht blockierend; Gebäude/Ruine blockiert, Wrack nicht. |
| FT-08 | B-22/DP-04 | A2/D3 klasse1:2;1:1/W6=5 X; effektives D aus gewählter Gelände-/Objektdeckung, kein Alt-Tabellenfehler. |
| FT-09 | DP-08/12 | Explosion/Notausstieg/Einsturz/Missionskette vollständig vor Ziel/Limit; Schützentod unterbricht nicht. |
| FT-10 | DP-09 | Offenes Profil kennt Karte/Ziele/Wellen, trotzdem LoS-Pflicht; keinerlei echte RNG-/Hostsave-Daten im Agent/Query. |
| FT-11 | DP-04/12i | Direkte und indirekte Beiträge desselben Ziels zulässig, ein ungültiger verhindert gesamten Angriff ohne Teilverbrauch. |
| FT-12 | DP-04/RNG | Automatisch≥5X,<1:2NE,positives A/D0X ohne Ziehung; angenommenes NE verbraucht Recht, A0 wird ohne Verbrauch abgelehnt. |
| FT-13 | DP-07 | Carrier+Cargo eigener D, gemeinsamer W6 nur soweit benötigt; direkte NE bleibt bei späterem Folgeverlust erhalten. |
| FT-14 | DP-03 | Zwei A3-Waffen haben getrennte 5/6-Würfe, kein A6-/CRT-Ersatz; natürliche Systemzerstörung prüft T0 + Waffen+Werkzeuge. |
| FT-15 | DP-06 | U04 S3 nach D S2/A2/D2; U16 nach D noch eine Stufe aber A2/D2; kein Fahrzeug-HP/Infanterieheilen. |
| FT-16 | DP-07 | U16/U17/U22 stets2 Transportpunkte, ein Drohnentransfer je Träger/Aktivierung; U14 Beobachtung sofort, Feuer nächste eigene Aktivierung. |
| FT-17 | DP-07 | Infanterie von Disabled-U12 feuert; Notausstieg auf demselben Feld mit begrenzter Mehrbelegung; Wasser nurU15; kein zweiter Flächentreffer. |
| FT-18 | DP-11 | Alle Materialkosten, Kapazitäten, Rechte/Readiness; volle Bergung erlaubt, Überschuss weg; Ruine kostet2 ohne Gewinn. |
| FT-19 | DP-12 | U08/U09 ein Feuerrecht für direkt/indirekt, Beobachter eigene aktive ausgeschiffte Einheit/Gebäude; U14 an Bord nie. |
| FT-20 | DP-12 | U13 leeres/eigenes Zentrum Distanz0 erlaubt; A6/A3 pro Opfer, Eigenbeschuss, feste Komponentenauswahl; Gelände/Brücke unverändert. |
| FT-21 | DP-12 | Nur U01/U20 rammen erlaubte Fahrzeuge, kein Eigenschaden; Ende vor Ziel, Impactkosten; kein neu betretenes Restzwischenfeld. |
| FT-22 | DP-12/MOV | Fußinfanterie Wrack×2/Ruine×3; beste Deckung, Fahrzeugstopp, spätere zulässige GEV; Straße hebt Objektstopp nicht auf. |
| FT-23 | TER-REST | Nichtbrücken-Missionsübergang bei verändertem From überspringt nur Aktion und verbraucht Once; kein spontaner Terrainwurf. |
| FT-24 | TER-REST/PTS/AI | Einsturzüberleben U15/Skimmer/U12-Ladung vs Ganzverlust; Budget26Typen; KI-Phasentopf/Uhrkopplung nach CT-49…51. |
| FT-25 | FR-01 | Gebäude ohne HP: D deaktiviert, weiteres D/X zerstört; normale Feuer-Erholung; Disabled blockiert weiter LoS, kein Beobachter, keine Truppe/Reparatur; Verlust erzeugt Ruine nach Wasser-/Einsturzausnahmen. |
| FT-26 | FR-02 | Eigener U13-Treffer in Aktivierung3: Rest3 gesperrt,4 auslassen, Beginn5 aktiv; vorzeitige Fahrzeugreparatur hebt Disabled auf und erhält andere Sperren; Infanterie/Goblin kein neues Disabled-Modell. |
| FT-27 | FR-03 | Spieler prüft im Gegnerzug/Pause/Endzustand eigene Reichweiten/Kosten/LoS; UI kennzeichnet reine Vorschau, keine vorgemerkte Aktion. Frischer Befehl nutzt aktuelle aktive Legalität und Pausegrenze. |

## 8. Nächster Synchronisationspunkt

### Fachliche Restfragen aus dem Schlussabgleich

Die drei im Schlussabgleich gefundenen Grenzen sind **am 10.12.2026 ausdrücklich entschieden**. Keine erneute
DP-Gesamtabfrage und keine Produktfreigabe durch diesen technischen Entwurf.

| ID | Gewählter Umfang | Beleg |
|---|---|---|
| FR-01 | Gebäude U19/U23/U24 ohne HP, D deaktiviert, weiteres D/X zerstört, normale Combat-Erholung; Disabled blockiert weiter Sicht, beobachtet nicht; keine Fahrzeugreparatur/Truppen-/Wrackrolle, gewählte Ruinenfolge | [Bestätigung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588030430) |
| FR-02 | Eigenbeschuss-U13 gegen eigenes Fahrzeug/Gebäude sofort Disabled, nächste eigene Aktivierung auslassen, Beginn der folgenden automatisch erholen; bestehende vorzeitige Fahrzeugreparatur erlaubt, keine Rechte-/Readiness-Rückgabe; Gebäude unreparierbar | [Bestätigung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588136920) |
| FR-03 | Option B: reine Vorschau eigener sichtbarer lebender Einheiten auch während Gegnerzug/Pause/nach Partieende; getrennt von aktuellen Aktionen, ohne Vormerkung/Ressourcen-/RNG-/Uhrwirkung oder zusätzliche KI-Planungszeit; Abfragen begrenzen/cachen/versionieren | [Bestätigung und Nachführungsauftrag](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588460026) |

Frühere Alternativen und die ursprüngliche Empfehlung „nur im eigenen Zug“ sind historisch
[im integrierten C1-DRAFT-7](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/7681cb39f6bb0a9e3e2fed69b783747772c71a77/docs/contract-baseline.md#fachliche-restfragen-aus-dem-schlussabgleich)
erreichbar. Sie stehen nicht neben dem gewählten Soll als zweite aktuelle Regelmenge.
FR-01/02 wirken auf Rules/Zustand/Recovery/Beobachter/Missionsprüfung/Replay/KI, FR-03 auf Session/Query/UI und
Hostaufwand. Vorhandene Infanterie-/Systemmodelle, Umwelt-Ganzverlust, Rammregeln und Pausenrechte bleiben erhalten.

### C1-OPEN-08 – Gezieltes unabhängiges Review

1. Feld-/Uniongraph, Primitive/Option/Fact/Tags, tatsächliche Operationseingänge und vollständige Ergebnisformen;
   U07-Rechte/Zielbindung, Carrier-/Engineeringverbrauch und Starts/Cargo/Wave-IDs; insbesondere Disabling statt
   Vehicle-Tag, Building-Kategorie und geordnete Combat-Erholung samt Fahrzeug-Reparaturausnahme.
2. Exakter Axial-/Import-/Supercover-Kandidat C1-GEOM und einzige automatische Gleichstandsregel C1-PATH mit
   CT-60…63; Nachbar-/Würfel-/Erholungsordnung, strikt gewählte Wege/Stopps/Ram-Impact;
   keine verdeckte neue Regel durch Gleichstand/Ausführung.
3. Gesamte direkte Wirkung → Ladungs-/Umwelt-/Reste-Folgen → Once-Kette → Ziel → aktives Limit;
   Start und Aktivierungsbeginn inklusive Wellen/Erholung ohne Refire, vorzeitigen Sieg oder Zusatz-Eintritt.
4. PCG-XSH-RR/Seed-/Stream-/W6-Verfahren, Rohziehungen vs logische Würfe, kanonische Bytes/Hashdomänen;
   Initialcheckpoint, Semantik geordneter Slot-/Trigger-/Pfadarrays.
5. Seq/Receipt/Writer-/Cursor-/Versionsgrenzen, Abbruch/Deadline/Pause, konsistente Rules-/Runtime-Saves,
   aktive KI-Phasentöpfe und vor Partie gebundene Allowances; keine Budgetauffüllung/alten Writercommits.
6. Nur autorisierte öffentliche Projektion und eigene Agentenstatusdaten, NoClock-Pause sichtbar;
   Modellpreflight/Fallback ohne echte RNG-Zukunft. Areas-Varianten/Stufenauswahl/nominales Budget von ausführbaren
   Aktionen trennen; Hostpause-Refusal und Receipt-Retry prüfen, keine Zusatz-KI-Suche. Verdecktes/Training nicht über Tags aktivieren.
7. CT-/FT-Erwartungen gegen freigegebenes Soll, keine Implementierungs- oder Leistungszusage aus einer Dokumentenprüfung.

**Technischer Kandidat C1-CODE (#54):** Die bislang offene Primärcodeauswahl ist in §5 als Rangfolge mit
Referenzabhängigkeiten/Resultzuordnung und CT-101…112 ausgearbeitet. Die äußere C1-RUNTIME-Reihenfolge bleibt.
[Claude auf 058a4e4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/55#issuecomment-7622248623)
hat Rangfolge, Referenzabhängigkeiten, Operationsbindung/Resultformen und CT-101…112 ohne P1/P2 geprüft.
Drei redaktionelle P3 sind nachgeführt: CT-64-Zählung 94, DOC-SYNC-Mergestatus und Hinweis direkt an der Rangtabelle.
Das Redaktionsdelta ist keine neue Rang-/Schema-/Fachwahl. Die spätere benannte Baseline-Abnahme steht aus;
keine aktuelle Implementierungsreihenfolge oder neue persönlich bestätigte Fachregel behaupten.
Rules-private Schemas/Nachweise und C1-OPEN-08 insgesamt werden dadurch nicht geschlossen.

### Abnahmevorlage und verbleibende Gates (C1-BASE)

**Vorlage zur Prüfung, keine erteilte Abnahme.** Das Abnahmeblatt wird als datierter GitHub-Kommentar in
[Issue #56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56) am konkreten veröffentlichten Head
ausgefüllt. Ein Git-Commit kann seinen eigenen endgültigen SHA nicht in derselben Datei enthalten;
deshalb steht die exakte SHA-Bindung im verlinkten externen Blatt und wird nicht durch „latest/main“ ersetzt.

| Feld des Abnahmeblatts | Vorbelegter Umfang / noch nötiger Eintrag |
|---|---|
| Objekt | docs/contracts.md und docs/contract-baseline.md samt explizit verlinkten Soll-/Entscheidungsquellen; IF-01…08/IF-11, keine allgemeine KI-/Trainingsplattform. |
| Nachvollziehbare Ausgangsbasis | Die Basis von PR #57, main762c69ef218dfeadcafc5293801a90f2a6b5899a, enthält PR51/53/55 einschließlich SPEC-/Registerstand. Vertragsquelle54f5804 und DOC-SYNC-Commit6ed0126 bleiben historische Belege. |
| Konkreter Reviewkandidat | Vollständige 40-stellige Commit-SHA und PR-Link des neuen Kandidaten im Issue56-Blatt nach Push; nur diese SHA gilt, keine automatische Fortschreibung nach weiteren Pushes. |
| Endgültiger Abnahmestand | Vollständige geprüfte SHA mit zusammengeführten benannten Vertrags-/SPEC-Deltas; bei abweichendem Integrationscommit erneut Gleichheit bzw. notwendiges Delta belegen. Vorher kein „alles integriert“ behaupten. |
| Vertragskennung | goblin.contracts.v1 als Kandidat; die übrigen vorgeschlagenen Kennungen/Annahmebedingungen ausschließlich nach C1-VERSION. Keine heute ausführbare Produktengine behauptet. |
| Regel-/Profilumfang | Alle 26 Typen und gewählten DP-/REST-/FR-/S-Beschlüsse aus §9; offene Profilfamilie goblin.open-complete.v1/r1. Zulässige Missions-/Uhreinstellungen bleiben im vollständigen Snapshot, Preise erste Spieltestwerte. |
| Erhaltene Teilreviews | REV-A/Geometrie, REV-B, REV-C/Start/U13, C1-CODE mit ihren unten verlinkten konkreten Heads und Grenzen; keine neue Vollprüfung historischer Ist-Belege behaupten. |
| Unabhängiges Review | C1-VERSION/C1-BASE auf e8793af ohne P1/P2 geprüft; 14 Informationswurzeln zusätzlich auf Erreichbarkeit geprüft. [C1-REV-D](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/58#issuecomment-7625628071) schließt G-02 auf 180ca85 im benannten Dokumentenumfang ab. |
| Ausgeführte Prüfungen | Tatsächliche statische Prüfungen/CI am neuen Head im Issue/PR; CT-/FT-Spezifikation und fünf Architekturtests sind keine ausgeführten Produkt-Vertragstests. |
| Vorbehalte | Private Engine-Schemata/Implementierung, Serializer-/Spiel-/Replay-/Host-/WASM-/Modell-/Ressourcen-/Wechseltests und Balance nicht nachgewiesen; keine versteckte Funktions-/Betriebszusage. |
| Persönliche Freigabe | Noch nicht erteilt. Auftraggeber, Datum, exakt benannte SHA, ContractVersion und Umfang der Vertragsbaseline sowie bestätigte Vorbehalte müssen ausdrücklich festgehalten werden. |
| Anschließende Arbeit | Nur separat freigegebene Implementierungspakete; kein pauschaler Code-/Mergeauftrag durch Abnahme dieser Dokumentation. |

**Vor einer öffentlichen Baselinefreigabe tatsächlich zu schließen:**

| Gate | Erforderlicher Abschluss |
|---|---|
| G-01 Versions-/Fehlerbindung | Kandidatenkennungen und genaue D/E/N-Grenzen unabhängig geprüft; keine ungeklärte öffentliche Ergebnis-/Versionsform als fertige API ausgeben. |
| G-02 Öffentlicher Endzusammenhang | Abgeschlossenes unabhängiges Review des kombinierten Typ-/Feld-/Operationsgraphen und der Informationswurzeln. Syntaktische Referenzauflösung/Zählungen ergänzen, ersetzen es nicht. Lokale Ergebnisalternativen wie AreaResult oder Rejection dürfen bei C#-Bindung keine ungeprüften neuen Payloads erzeugen. |
| G-03 Integrierter Abnahmestand | Benannte Vertrags-/SPEC-/Registerdeltas in derselben geprüften Grundlage oder exakt belegter Integration. Auf der Basis main762c69e mit PR51/53/55 ist PR #57 als [30227d1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/commit/30227d13488e4b20dee4fa89e6bb2ac92aa26a45) integriert. Die beiden Vertragsdateien waren dabei gegenüber Reviewhead 180ca85 unverändert. PR59 führt als main1837df1 den G-02-Status nach; der neue P3-Nachtrag baut darauf auf und ist noch nicht integriert. Die endgültige Abnahme-SHA extern binden und das Delta zu diesem Stand belegen. |
| G-04 Persönlicher Baselinebeschluss | Ausgefülltes obiges Blatt am konkreten Stand, Auftraggeberentscheidung mit Umfang/Vorbehalten. Weder Review, Merge, CI noch Kandidatenkennung erteilt diesen Beschluss allein. |

**Belegter Reviewstand:** [Claude1 auf e8793af](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/57#issuecomment-7624741847)
bestätigt Versionsbindungen/Resultformen und Abnahmegrenzen ohne P1/P2; zwei redaktionelle P3 sind nachgeführt.
[Claude2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/57#issuecomment-7624776432) ergänzt die
statische Erreichbarkeit von 14 Informationswurzeln und Links/Anker. G-01 ist im benannten Dokumentenumfang
geprüft. **G-02 ist im benannten Dokumentenumfang abgeschlossen.** [C1-REV-D auf 180ca85](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/58#issuecomment-7625628071)
belegt zwölf Operationsketten ohne P1/P2. Die fünf nicht blockierenden P3 (A–E) sind im beauftragten
Nachtrag unten konkretisiert und [auf9053ad3 von Claude ohne P1/P2 bestätigt](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/60#issuecomment-7626629252).
PR60 ist als main79eef1d integriert. Der einzige neue redaktionelle Hinweis P3-F ist oben und in CT79/123
nachgeführt: lokaler technischer Aufruffehler statt nicht darstellbarer fachlicher Rejection. Vorhandene
G-02-/A…E-Reviews gelten weiter; nur diese begrenzte Fehlerpfadklarstellung bleibt nachzuprüfen.
Der persönliche Baselinebeschluss G-04 und die späteren Implementierungs- und Konformitätsnachweise stehen aus.

**P3-Nachtrag und gezielte Abnahmevorbereitung:**

| Befund aus C1-REV-D | Nachgeführte Stelle / begrenzter Nachweis |
|---|---|
| P3-A Startprojektion | C1-START: initialEvents nur Host/Record, kein Projector.Filter/Anfangs-ViewUpdate; Snapshot0, danach regulär0→1. CT-94 ergänzt. |
| P3-B Lokale Ergebnisalternativen | contracts.md §12: AreaQueryResult/LegalActionsQueryResult mit je Success/Rejected und exakter Sessionabbildung. Lokale Helfer, unveränderter serialisierter Katalog. CT-121 spezifiziert. |
| P3-C Streamlesen/Abbruch | Operationsblock plus C1-HOST: ReadAllAsync/DisposeAsync lokal, vorhandene StreamItem/End-Gründe, Abmeldung; keine Endzustellung nach bereits beendetem Lesen/Transportverlust versprochen. CT-122 spezifiziert. |
| P3-D Simulation | C1-HOST: ursprünglicher Sicht-/Plansitz gegen simulierten aktiven Sitz getrennt, Fortsetzung über Gegenzüge bis Finished möglich. Keine echte Uhr/Writerrechte; eigene Suche und aktuelle Planrevalidierung. Technische Kontext-/Horizontpräzisierung im neuen Delta, kein früher persönlich gewählter Horizont behauptet. CT-123 spezifiziert. |
| P3-E Release/Lebensdauer | Operationsblock plus C1-HOST: Release = Pause aufheben; Hostabbau beim lokalen Besitzer. Keine neue Wireoperation oder Save-/Forfeitzusage. |

Vor endgültiger Abnahme das veröffentlichte P3-Delta durch Claude prüfen lassen, insbesondere C/D und die
lokalen Ergebnishelfer. Im externen Issue56-Blatt vollständige neue SHA, Reviewantwort und tatsächliche
Prüfresultate binden; vor dem Freeze keine offene konkrete Vertragslücke als erledigt behandeln. G-03 führt
den neuen Nachtrag bis zu seiner Integration bzw. deren belegter Gleichheit ausdrücklich mit. Erst danach
persönlichen G-04-Beschluss am konkret benannten Stand einholen. Ein bloßes „ja“ zu einem wechselnden
Branch oder ein grüner CI-Lauf ist keine gebundene Baselinefreigabe.

**Nach Vertragsfreigabe, vor tatsächlicher Engine-/Produktzulassung:** Die jeweilige akzeptierte Engine liefert
ihr geschlossenes privates data-Schema einschließlich sämtlicher regelwirksamer Zustände/Arrayordnungen,
RNG-/Rechte-/Once-/Wellen-/Readinessdaten und Prüfung vor Deserialize.Created. Das bleibt Pflicht, kein optionaler
Rest. Es muss dafür keine zweite interne Zustandsrepräsentation im gemeinsamen Vertrag eingeführt werden.
Ein TEST-1-Fake bekommt einen eigenen klar begrenzten Testkontext; seine privaten Bytes beweisen keine
Produktkonformität. Echte CT/FT, Serializer/Replay/Restore, Browser/WASM/Ressourcen, Abbruch und Maschinenwechsel
gehören in die dafür freigegebenen nachfolgenden Pakete. Keine zirkuläre Forderung nach einer schon fertigen
Produktimplementierung vor Freigabe ihrer öffentlichen Vertragsbeschreibung.

**Gezielter abschließender Reviewumfang:** Session-Eingänge JoinRequest/CommandEnvelope/QueryEnvelope/Cursor,
Ausgänge JoinResult/SubmitResult/QueryResult/StreamItem und ihre PlayerView-/PlayerEvent-/Snapshot-/Updatepfade;
Agenten-/Simulationsgrenzen DecisionContext, AgentPlan, ThinkSlice/ThinkStatus und SimulationRequest.
MatchState, RngStart/RngState, HostStateImage, RuntimeSave, MatchRecord und rohe GameEvent-Daten sind keine erlaubten Session- oder
Agentenpayloads. Erlaubter eigener SearchSeed ist keine echte Partiezufallsfolge; viewHash kein StateHash.
Deklarierte lokale opake Simulator-/Thinkhandles sind getrennt von serialisierten Payloads zu prüfen.
Vorhandene Teilreviews gelten weiter; nur neue Versionsbindung, endgültige Querverbindungen und echte
Abweichungen nachprüfen, keine komplette PCG-/Geometrie-/historische SPEC-Neurunde.

#### Vorbereitete erste Implementierungspakete

Diese Pakete sind **Entwürfe für spätere konkrete Issues, nicht beauftragt**. Im Repo gibt es bisher das
Contracts-Projektgerüst, aber keine fachlichen C#-Typen. TEST-1/RULES-1 dürfen daher nicht gegen zwei eigene
Typkopien oder einen nur behaupteten Fake beginnen.

| Paket / Bearbeiter | Konkrete spätere Schreibgrenze | Voraussetzung und enges Ergebnis |
|---|---|---|
| TYPES-0, Codex; Claude reviewt | src/Goblin.Contracts/**, tests/Goblin.Contracts.Tests/** einschließlich eigener Lockdatei, Goblin.slnx; vorhandene zentrale Paketstände beibehalten, zusätzliche Paket-/Rootänderung nur gesondert | Persönlich freigegebene Baseline. Typisierte Daten/geschlossene Varianten/Operationssignaturen und die gemeinsame notwendige Serialisierungsbindung aus genau diesem Katalog. CT-17/18/19/38/64: große Zahlen, unbekannte Varianten, Unveränderlichkeit, geschlossene Referenzen/Ordnungen. Keine Ruleslogik. Nötige öffentliche C#-Hilfs-/Resulttypen vor Übernahme in die gemeinsame Bindung reviewen; keine neue Wireform nebenbei. |
| TEST-1, Claude; Codex reviewt | src/Goblin.Testing/**, tests/Goblin.Testing.Tests/** | Dieselbe freigegebene SHA/ContractVersion und integriertes TYPES-0. ScriptedRules/ScriptedAgent/FakeClock/InMemorySession soweit konkret beauftragt, keine zweite Regellogik. Zuerst CT-02/07…10/14/19/33/59 als wenige geskriptete Vertragsgrenzen; keine komplette Runtime-/Server-/KI-Implementierung oder Spielkonformität daraus ableiten. |
| RULES-1, Codex; Claude reviewt | src/Goblin.Rules/**, tests/Goblin.Rules.Tests/** | Dieselbe Baseline/TYPES-0. Erste abgegrenzte interne Rules-Komponenten und echte Tests, zunächst C1-RNG/CT-31/34/66; weitere gewählte Wirkungsfälle in ausdrücklich benannten Tranchen. Keine registrierte voll unterstützte Produktengine, solange der zugelassene Umfang/Privatschema-/Konformitätsnachweis fehlt. Keine ProfileActionUnsupported-Antwort nur wegen noch nicht implementierter gewählter Features. |

TEST-1 und RULES-1 können **nach** TYPES-0 in disjunkten Dateien parallel arbeiten. Gemeinsame Contracts sowie
Solution-/Paket-/Integrationsdateien integriert Codex nur im ausdrücklich benannten Auftrag; kein paralleles
Schreiben in Rootdateien. Ein späterer Testadapter für echte Rules wird konkret zugewiesen, nicht von beiden
Paketen gleichzeitig angelegt. Umfang/Schreibpfade/Folgen und konkrete Nutzerfreigabe sind pro Implementierungsissue
vor Beginn festzuhalten; dieses Dokument erteilt sie nicht.

### Arbeitsteilung und Freigabegrenze

Codex konsolidiert den beauftragten Vertragsentwurf; dieser Nachtrag ändert nur contracts.md und contract-baseline.md.
SPEC-H / Issue #37 ist mit PR #38…40 integriert und nachgeprüft. [Claude-Review zu PR #41](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/41#issuecomment-7589182154)
bestätigt FR-01…03 fachlich ohne Blocker, ausdrücklich keine technische Gesamtabnahme.
[Teilreview C1-REV-A / Issue #42](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/42#issuecomment-7591648614)
ist auf Basis 4c1a92a durchgeführt: PCG/W6 bestätigt, B1/B2 (Arrayordnung/Schlüssel) und H1 (Hashbody/Versionsbindung)
als technische Lücken hier nachgeführt; ergänzende P3 zu Bytes/Vektoren/Stream-/Savegrenzen übernommen.
Claudes [Geometrie-/Pfadreview auf f1e1ff1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/43#issuecomment-7591649224)
hat keinen Blocker; Cost.value=0 explizit abgelehnt. Auch die [Delta-Prüfung auf82670b9](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/43#issuecomment-7592150322)
bestätigt die P2-Korrekturen. Die drei P3 sind hier präzisiert; CT-69 enthielt Cost0 bereits, jetzt zusätzlich den Editorpfad.
[Nächstes Teilreview C1-REV-B / #44](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/44) ist für Claude
lesend auf Basisec2502f durchgeführt: [Befunde](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/44#issuecomment-7593022411).
R1/S1/S2/S3 und verbundene P3 sind in C1-RUNTIME/HOST samt neuen Feldern/Operationsformen konkretisiert.
[Claude auf d6561f7 / PR #46](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/46#issuecomment-7615993287)
bestätigt diese Befunde als inhaltlich geschlossen. Sein neuer P2-1 und die P3 sind hier durch ausdrückliche
Stream-Epochenvergabe, Query-/Liveordnung, Hostbindung, Finished- und Capture-/BestSoFar-Grenzen samt CT-83…89
nachgeführt. Die bewusst fehlende verteilte Host-Lease bleibt außerhalb; keine neue verteilte Autorität zugesagt.
[Claudes Delta-Prüfung auf aa1b146](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/46#issuecomment-7616772310)
bestätigt P2-1 und P3-1…9 als geschlossen, ohne neue P1/P2. Vier nicht blockierende P3 sind hier durch den
offenen Codeprioritätspunkt, Capture-Commit-/Abbruchgrenze, gemessene Plankopierzeit und den expliziten
HostRestoreResult.Invalid-Pfad nachgeführt. [Claude auf7217c31](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/46#issuecomment-7617027815)
bestätigt auch dieses Delta ohne Befund; PR #46 ist auf main6e06d59 integriert, C1-REV-B im geprüften Umfang abgeschlossen.
[C1-REV-C / #47](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/47#issuecomment-7617300930)
ist ausdrücklich ein Teilreview: TRN/OBJ, Vertrags-/Entscheidungs-/CT-Zeilen gelesen; die übrigen neun genannten
SPEC-Volltexte nicht vollständig geprüft. Gesamtauftrag bleibt offen. P2-A bestätigt die fehlende vollständige
Beginnordnung; Erholungswürfe nach UnitId standen bereits in §4, kein neuer offener Reihenfolgeentscheid.
P2-B betrifft explizite Start-/Ereignis-/Version-/Checkpointgrenze, nicht die grundsätzliche Ausdrucksfähigkeit
von Finished im opaken Zustand. C1-START konkretisiert diese technische Form; S-01/S-02 sind separat bestätigt.
AfterStep entfällt als unbelegtes Aktivierungs-Zeitfenster; Begin/End werden ausdrücklich zugeordnet.
[Claude auf9f9adc7 / PR49](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/49#issuecomment-7618338046)
bestätigt S-01/S-02 und C1-START als schlüssig. Vier P3 sind durch Readiness-Vergleich, Replay-Fehlerrang,
Create-/Deserialize-Ursprung und derzeitigen Start ohne Spielziehung präzisiert. S-03 beantwortet separat die
neu benannte zeitliche All-/Any-Grenze. [Claude auf9d336df](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/49#issuecomment-7619836849)
bestätigt alle fünf Nachführungen ohne P1/P2; PR #49 ist auf main87ff040 integriert. Zwei P3 werden durch die
eigene Vergleichsnummer außerhalb des Zuges und CT-98 für WaveResolved nachgeführt; dieser getrennte kleine
Nachtrag auf integriertem main bleibt gesondert prüfbar.
[Ergänztes SPEC-Teilreview](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/47#issuecomment-7618338409)
bestätigt die gelesenen Soll-Zeilen von dmg/fir/trp/eng und trp-Randfälle ohne Abweichung, keinen Volltext-/
Laufzeitnachweis. [Codex' ergänzender Soll-Abgleich auf9d336df](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/47#issuecomment-7619947539)
liest zusätzlich die gewählten Soll-/Abweichungs-/Offen-Zeilen und Randfalltabellen von mov/ter/unt/wpn/los,
ohne neuen Soll-Widerspruch. Das ist eigener Vertragsabgleich, keine zusätzliche unabhängige Claude-Abnahme
oder Vollprüfung historischer Ist-Belege. [Die danach eingetroffene unabhängige Claude-Ergänzung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/47#issuecomment-7619984154)
vergleicht ebenfalls die gewählten/bestätigten Soll-Zeilen von mov/ter/unt/wpn/los: der Soll-Abgleich ist damit
im benannten Umfang vollständig, keine Vollprüfung historischer Ist-Belege. Sein replayrelevanter P2 zur
U13-Nachbarfolge wird in C1-U13/CT-99 technisch konkretisiert, GEV ohne Hauptbewegung in FT-02 ausdrücklich
gespiegelt. [Claude auf 21d2a1f](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/51#issuecomment-7620921154)
bestätigt den Nachtrag ohne P1/P2 und schließt die bisherigen Befunde; CT-99-Würfelvektor unabhängig nachgerechnet.
Sein nicht blockierender P3 zur gemeinsamen Träger-/Ladungsgruppe ist als CT-100 ergänzt;
[Claude auf 33bc17e](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/51#issuecomment-7621431237)
bestätigt auch dieses Delta ohne P1/P2 und schließt den P3. Keine erneute Gesamtrunde zu bereits geprüften
Algorithmen. C1-CODE aus #54 ist auf 058a4e4 von Claude ohne P1/P2 geprüft (siehe oben); keine technische Gesamtfreigabe.
[DOC-SYNC #52](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/52) ist vom Auftraggeber freigegeben;
Claudes Vier-Dateien-Stand in PR53 auf d3130f9 ist [von Codex ohne P1/P2 geprüft](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/53#issuecomment-7621215623),
[PR53 ist als main6ed0126 integriert](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/commit/6ed012673b7ac3dae7d73c51250dc3c0620633aa),
#52 geschlossen. Historische Ist-Belege unverändert, Fachbeschlüsse und technische Kandidaten getrennt.
Technische Restpunkte bleiben offen.
Keine gemeinsame Dateibearbeitung. Für C1-OPEN-08 gilt der konkrete Teilreview-/P3-Status aus C1-BASE;
Rules-private Schemas und produktive Nachweise bleiben spätere Implementierungspflichten.
Keine parallelen Änderungen im fremden Schreibbereich, keine neue Feature-/Implementierungsfreigabe.

FR-01…03 sind entschieden, der benannte SPEC-Soll-Abgleich ist vollständig. Nach dem gezielten
P3-Delta-Review und der Bindung des integrierten Stands Commit/Umfang/ContractVersion als Baseline
ausdrücklich freigeben; vorhandene Teilreviews nicht pauschal wieder öffnen.
Erst dann TEST-1/RULES-1 oder andere konkret freigegebene Konsumenten starten.
Preise erste Spieltestwerte; Spielbarkeit/Balance, Browser/WASM/Modell-/Abbruch-/Speicher- und Maschinenwechseltests
bleiben spätere Nachweise. Die fünf bestehenden Architekturtests ersetzen keinen davon.

## 9. Entscheidungsunterlagen zur vollständigen Baseline

### Status und Belege

DP-01…12 und die nachfolgenden Restpakete sind im folgenden Umfang **fachlich gewählt**. Die Entwürfe der
technischen Datenformen bleiben C1-OPEN-08; es gibt noch keine freigegebene ContractVersion oder Implementierung.
Maßgeblich sind die Einzelbelege, nicht die bloße Zahl der Zustimmungen. Spätere Ergänzungen ersetzen frühere
Vorlagen ausdrücklich: Fahrzeug-HP, Gesamtzeitkonto, wirkungslose Wracks, keine Gebäuderuinen und Ramm-Ende auf
dem Zielfeld sind nicht gewählt. Die historischen Vorlagen stehen in [C1-DRAFT-6](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/7c8460cd58982bcb56f1437a8d18b394c9b4d964/docs/contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline).

| Paket | Bestätigter Umfang | Belege in #17 |
|---|---|---|
| DP-01 | 26 Typen und acht Wertänderungen | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7552865132) |
| DP-02 | Grundgelände, Straßen, effektives D | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7552941094), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553036839) |
| DP-03 | Treads, Systemwerte und Zerstörung | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553112979), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554134562) |
| DP-04 | Feuerrechte, Kombinationen, U07-Ausnahme | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554343898), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555225049) |
| DP-05 | Supercover, Belegung und gewählter Weg | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555775348), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555891775) |
| DP-06 | Infanterie, Fahrzeuge ohne HP, Erholung | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556015362), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238) |
| DP-07 | Transport, Feuer, gemeinsame Würfe, Notausstieg | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556258131), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556356780), [3](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556515543), [4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557081504), [5](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557236850) |
| DP-08 | Kernziel, Zählung, Wellen, Once, Budgetmechanik | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557338591), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558636086), [3](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7558828121), [4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559480984), [5](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559581798) |
| DP-09 | Offene Information, Simulation, Browser | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559715937) |
| DP-10 | Aktivierungsuhr, Pause, Save, KI-Fallback | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579677128), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579992731) |
| DP-11 | Engineering, Reparatur und Bergung | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580041113), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580145309), [3](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7580203868), [4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581357667) |
| DP-12 | Indirektfeuer, Kombination, Fläche, Rammen, Reste | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581460986), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581615303), [3](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581750255), [4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581896758), [5](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581985567), [6](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584213694), [7](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584289747), [8](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584622358), [9](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584702318), [10](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584777008), [11](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584904596) |
| MOV-REST | Kosten, Aktionen, Straßen, Gefahr | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585434292), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585531656) |
| OBJ-REST | Drei Ziele, Reserven und Limitpriorität | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585611259), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708) |
| TER-REST | Missionsübergänge, Sprengung, Einsturz | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585909658), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586150109) |
| PTS-01…03 | Alle 26 ersten Spieltestpreise | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586269239), [2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586416961), [3](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586566705) |
| AI-01 | Phasenbudgets und Uhrkopplung | [1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586828294) |

### DP-01 – Einheiten und ausgewählte Werte

Die 26 Typen mit ihren Target-Zahlen bilden den gewählten Umfang. Die acht gegenüber Legacy benannten Änderungen
sind U03 A3/D2/M2, U08 A6/R8/D1/M0, U09 A6/R6/D2/M1, U10/U11 M4+3, U14 R8/D1/M0,
U17 A1/R1/D1/M2 und U19 D2. **Keine Übernahme der alten hp-, forceBudgetWeight- oder stealth-Felder.**
U21 bleibt im offenen Profil sichtbar. U07 ist ein gewöhnliches Fahrzeug mit mehreren Waffen, kein Tread-System.

| Typ | Bezeichnung | A / R / D | Bewegung | Aufstellungspunkte |
|---|---|---|---|---:|
| U01 | Goblin Siegebreaker | System, siehe unten | 3/2/1/0 nach Treads | 90 |
| U02 | Skimmer Scout | 1 / 3 / 3 | 3+2 | 6 |
| U03 | Rocket Artillery | 3 / 4 / 2 | 2 | 6 |
| U04 | Infanterie | S / 1 / S | 2 | 2 je anfänglichem S |
| U05 | Assault Tank | 4 / 2 / 3 | 3 | 6 |
| U06 | Recon Tank | 2 / 2 / 2 | 3 | 3 |
| U07 | Siege Tank | 6 / 3 / 5 | 3 | 18 |
| U08 | Long Range Battery | 6 / 8 / 1 | 0 | 12 |
| U09 | Mobile Siege Gun | 6 / 6 / 2 | 1 | 12 |
| U10 | Combat Skimmer | 2 / 2 / 2 | 4+3 | 6 |
| U11 | Light Skimmer | 1 / 2 / 1 | 4+3 | 3 |
| U12 | Skimmer Carrier | 1 / 2 / 2 | 3+2 | 6 |
| U13 | Strategic Missile Carrier | 6 / 8 / 2 | 1 | 18 |
| U14 | Artilleriedrohne | 2 / 8 / 1 | 0 | 6 |
| U15 | Amphibische Infanterie | S / 1 / S | 2 | 3 je anfänglichem S |
| U16 | Feldpioniere | 2 / 1 / 2 | 2 | 9 |
| U17 | Local Defense | 1 / 1 / 1 | 2 | 3 |
| U18 | Forge | System, siehe unten | 3/2/1/0 nach Treads | 36 |
| U19 | Command Hub | 0 / 0 / 2 | 0 | 3 |
| U20 | Goblin Dreadnaught | System, siehe unten | 3/2/1/0 nach Treads | 150 |
| U21 | Phantom | System, siehe unten | 3/2/1/0 nach Treads | 48 |
| U22 | Infantry Platoon | 1 / 1 / 2 | 2 | 4 |
| U23 | Command Core | 0 / 0 / 5 | 0 | 6 |
| U24 | Relay Node | 0 / 0 / 4 | 0 | 4 |
| U25 | Guard Tank | 1 / 2 / 3 | 1 | 3 |
| U26 | Raider Skimmer | 1 / 2 / 2 | 2 | 3 |

Die Preise PTS-01…03 sind versionierte **erste Spieltestpreise**, weder Buchpreise noch als ausgewogen getestet.
U04 kostet bei S1/S2/S3 2/4/6, U15 3/6/9. U16/U17/U22 werden pro Counter bezahlt, nicht pro Verluststufe.
U12 ist leer; U18 enthält Material 6 und leere Buchten; Drohnen zählen zusätzlich (Forge mit zwei Drohnen: 48).
U13 enthält genau eine Rakete, U16 Material 3. Für abweichende Anfangsschäden, Sondermunition oder abgesenktes
Anfangsmaterial wurde **kein Rabatt-/Initialisierungsmodell gewählt**. Der Startvertrag nimmt hier nur Standardzustände,
S1…3 und explizite Ladung auf; weitere Varianten brauchen einen Auftrag statt eines erfundenen Preisdefaults.

### DP-02 – Verteidigung, Grundgelände und Straße

| Grundgelände | Infanterie zu Fuß | Fahrzeuge, Gebäude und Systemkomponenten |
|---|---:|---:|
| Offen, Wasser, Fluss, Brücke | Grund-D | Grund-D |
| Wald, Trümmer, Sumpf | ×2 | Grund-D |
| Stadt | ×3 | ×2 |
| Berg, Höhenrücken, Krater, Feldstellung | ×2 | Grund-D |

D0 wird nur bei wirksamer Stadt-/Ruinendeckung D1, sonst D0. Treads haben niemals D.
Fehlendes Grund-D/ungültige Referenz ist ein Importfehler; ein fehlender Modifikator lässt gültiges Grund-D unverändert.
Straße ist ein Overlay: Untergrunddeckung und -sicht bleiben. Reste wirken nach DP-12; stets die bessere Deckung,
keine Multiplikation von Gelände-, Wrack- und Ruinendeckung.

### DP-03 – Systeme, Waffen, Treads und Lebensstatus

| Plattform | Treads | Haupt / Seite / Raketen / AP | Sonstige Komponenten |
|---|---:|---|---|
| U01 | 45 | 1 / 4 / 2 / 8 | – |
| U20 | 60 | 2 / 6 / 6 / 12 | – |
| U21 | 30 | 1 / 2 / 0 / 4 | – |
| U18 | 45 | 0 / 0 / 0 / 2 | 2 Werkzeuge D3, 2 Drohnenbuchten D2 |

Hauptwaffe A4/R3/D4, Seite A3/R2/D3, Rakete A6/R5/D3 (je Slot einmal im Match),
AP A1/R1/D1 nur gegen Infanterie. Intakte/bereite Waffen je einmal pro eigener Aktivierung.
D gegen Komponenten ohne Wirkung, X zerstört die gewählte Komponente. Verbrauchte Raketen bleiben verbraucht.

| Anfangs-Treads | M3 | M2 | M1 | M0 |
|---:|---|---|---|---|
| 45 | 31…45 | 16…30 | 1…15 | 0 |
| 60 | 41…60 | 21…40 | 1…20 | 0 |
| 30 | 21…30 | 11…20 | 1…10 | 0 |

Jede zulässige Waffe gegen positive Treads hat **einen eigenen W6**: 5/6 trifft mit Verlust A, begrenzt auf aktuelle
Treads; 1…4 kein Verlust. Kein summierter Angriff, kein CRT-D/Quotenband und keine Hochquotenautomatik.
Die technische Command-Ausgestaltung steht in §4; keine ungewählten Dummywürfe auf bereits erschöpfte Treads.

Natürliche Plattformzerstörung genau bei Treads 0 **und** allen Waffen dauerhaft zerstört/verbraucht **und**
allen Werkzeugen zerstört. Buchten halten sie nicht am Leben; eine lediglich abgefeuerte/unbereite wiederverwendbare
Waffe zählt weiterhin als vorhanden. Brückeneinsturz ist die ausdrücklich gewählte Ganzverlustausnahme (TER-REST).

### DP-04 – Feuerrechte und Kombinationen

Einzelfeuer setzt einen vollständigen Waffenbeitrag ein. Infanterie feuert einmal mit ihrer ganzen aktuellen
Stärke bzw. dem festen A; kein Aufteilen in Teilschüsse. Angenommene NE verbrauchen Rechte/Munition, auch
automatische NE; abgelehnte Angriffe verbrauchen nichts. Jeder Beitrag muss positives A haben; A0 auch gegen D0
unzulässig, ein unbewaffneter Typ bleibt zulässig.

Direkt- und indirekt zulässige Beiträge auf **dasselbe konkrete Ziel** dürfen A gemeinsam in einem CRT-Angriff
mit einem gemeinsamen Wurf/Automatik zusammenfassen. Jeder Beitrag erfüllt eigene Reichweite, Sicht/Beobachter,
Bereitschaft und Rechte; gesamte Zusammenstellung vor Annahme prüfen, kein Teilfeuern oder stilles Weglassen.
Einzelangriff bleibt der normale Bedienablauf. Optional Ziel/Beiträge auswählen und A/D/Quote vorsehen, danach explizit
gemeinsam feuern. Vor Commit kostenfrei abbrechbar; die Spieluhr läuft. Keine nachträgliche Addition bereits
aufgelöster Schüsse. Treads werden pro Waffe gewürfelt; Flächenraketen sind nicht kombinierbar.

U07: zwei Hauptwaffen A3/R3, zusammen A6 oder getrennt auf verschiedene gewöhnliche Ziele; angenommene NE binden
das Ziel ebenfalls. Zwei AP A1/R1 nur gegen Infanterie. **Ausnahme:** beide Hauptwaffen dürfen dieselben Treads
angreifen, mit getrennten A3-Würfen. Kein universeller Goblin-Slot-/Treadzustand für U07.

### DP-05 – Sichtlinie, Belegung und Weg

Strikter symmetrischer Supercover über Hexmittelpunkte: alle berührten Zwischenfelder, bei Kantenberührung beide
Nachbarn. Start-/Zielfeld nicht als Zwischenblocker behandeln. Wald, Trümmer, Berg, Höhenrücken, Stadt sowie
**intakte Gebäude und Ruinen** blockieren. Fahrzeugwracks und lebende Truppen nicht; die Gebäuderegel ergänzt die
frühere pauschale Aussage zu lebenden Einheiten. Straßen heben Blocker nicht auf. Beobachtung nutzt dieselbe Linie.

Normal höchstens eine lebende ausgeschiffte Einheit je Feld; eigene, feindliche und deaktivierte Einheiten blockieren
Durchfahrt und Ziel. Kein Durchziehen durch eigene Einheiten, kein automatisches Laden/Rammen. Ausnahmen nur
tatsächlich gerettete Infanterie nach Trägerverlust sowie deklarierter Ramm-Impact.
Freie Wahl eines legalen angrenzenden Wegs mit automatischem günstigstem Vorschlag und Vorschau.
Eintrittskosten ohne Startfeld summieren, kein stilles Umleiten bei Ausführung oder Replay.
Die eigene Startbelegung blockiert die Einheit nicht. Technische Gleichstandsordnung bleibt §4/C1-OPEN-08.

### DP-06 – Schaden und Erholung

U04/U15: S1…3, A=D=S, D vermindert um1, X zerstört Counter, bei0 zerstört.
U16 hat zwei Verluststufen mit A2/D2; U17 zwei mit A1/D1; U22 zwei mit A1/D2.
D vermindert eine Stufe; Werte bleiben bis Stufe0 fest. Kein gewöhnliches Disabled, Heilen, Aufteilen oder Vereinigen.

Fahrzeuge einschließlich Skimmer/U07 ohne HP: Active/Disabled/Destroyed. D deaktiviert, nächstes D während Disabled
zerstört; X zerstört. Disabled darf keine eigene Aktion, bleibt lebend, blockiert und behält D.
Feuer-D: genau nächste eigene Aktivierung auslassen, automatisch am Beginn der darauf folgenden erholen.
Eigenes Ramm-D, soweit ein künftiger zugelassener Rammertyp es hätte: automatisch am nächsten eigenen Beginn;
die gewählten U01/U20 erhalten keinen Eigenschaden.
Gelände-D: ab nächstem eigenen Beginn je ein W6, 1–2 weiterhin Disabled, 3–6 erholt.
Misslungene Erholung ist kein zweites D. Automatische Erholung zieht nicht.
Kein allgemeines System-Disabled/HP-Modell; Gebäude werden nicht als Infanterie oder Truppen gezählt.

### DP-07 – Transport und Verluste

U12: drei Transportpunkte, entweder Infanterie oder genau eine U14 für3; keine Mischung.
U18: zwei einzelne U14-Buchten, keine Infanterie/zusätzlich frei erzeugten Drohnen.
U04/U15 kosten aktuelle S, U16/U17/U22 konstant2 auch angeschlagen.

Transfer nur eigene lebende aktive Beteiligte, Hauptbewegungsphase, Abstand 1; Forge-Bucht intakt/bereit.
Infanterieausstieg auf freies passierbares Nachbarfeld, U14 auf Land/Brücke, nicht Wasser/Fluss.
Kein Ein- und Aussteigen bzw. erneutes Laden in derselben Aktivierung. Transfer ist ausdrücklich, keine Bewegung.
Infanterie verbraucht eigene Hauptbewegung, ihr Feuer und der Träger bleiben unberührt.
Drohnentransfer verbraucht eigene Bewegung/Feuer und die Hauptbewegung des Trägers; dessen Feuer unverändert,
zulässige spätere GEV bleibt. **Ein Drohnentransfer je Träger/Aktivierung**, nicht pro Bucht.
Drohne kann trotz M0 behandelt werden, feuert ausgepackt erst ab nächster eigener Aktivierung; Beobachtung sofort.

Infanterie an Bord U12 darf von dessen Feld mit eigenem A/Recht/Reichweite/LoS feuern und kombinieren,
auch bei lebendem deaktiviertem Träger. Ein-/Aussteigen setzt Feuer nicht zurück und verhindert es nicht.
Drohnen an Bord feuern/beobachten nicht. Mitfahrer sind keine direkt einzeln wählbaren Ziele.
Carrier-Angriff prüft Träger und alle Mitfahrer mit vollem A gegen ihr jeweiliges D, **gemeinsamer W6** soweit
mindestens ein Empfänger einen braucht. Automatische Empfänger bleiben automatisch, alle automatisch: keine Ziehung.
Beim Forge wird eine Komponente/Treads gewählt, alle geladenen Drohnen werden mitbetroffen.
Mitfahrer erhalten Fahrzeug-Geländedeckung (im Wald kein Infanteriebonus, in Stadt ×2, D0 dort1).
AP kann getragenes Infanterieziel nicht über einen unzulässigen Träger als Primärziel erreichen.

Direkte Ergebnisse aus dem Vorzustand zuerst, danach Folgen: U12-D allein kein Notausstieg; bei Tod mechanische
Ladung verloren, überlebende Infanterie notausgestiegen. Bucht-X tötet ihre Drohne; Plattformverlust alle geladenen.
Kein Zusatzwurf und keine doppelte Zerstörung.
Notausstieg **auf Trägerfeld**, Wasser/Fluss nur U15 überlebt; keine Nachbarrettung.
Mehrere so gerettete Infanteriecounter dürfen dort einzeln bleiben, andere Einheiten nicht dazukommen.
Sie dürfen herausgehen, kein Zwang zum Aufteilen am Phasenende; Ursprungswrack blockiert Rettung/Ausstieg nicht.
Bei eigenem laufenden Zug verbleibende Bewegung verbraucht und kein erneutes Laden, Feuer unverändert;
nach feindlichem Feuer nächste eigene Aktivierung normale Rechte. Spätere Angriffe nutzen Fußdeckung.
Keine zweite direkte Auswertung derjenigen Attacke/Explosion, die den Ausstieg ausgelöst hat.

### DP-08 – Mission, Zählung, Wellen und Budget

Genau zwei Sitze und **genau eine** der folgenden drei Zielarten; Rollen/Startseite explizit:

| Ziel | Normales Ergebnis nach vollständigem Schritt | Wenn N volle Runden abgelaufen und noch laufend |
|---|---|---|
| Core | genau ein markierter Verteidigerkern zerstört und Angreifer hat Truppe: Angreifer gewinnt; Angreifer ohne Truppe: Verteidiger gewinnt, auch bei gleichzeitigem Kerntod | Verteidiger gewinnt |
| CoreAndDefenders | zusätzlich alle Verteidigertruppen verloren; Angreifer muss eigene Truppe haben; eigener Totalverlust hat Vorrang zugunsten Verteidiger | Verteidiger gewinnt |
| Elimination | eine Seite ohne Truppe: andere gewinnt bei eigener Truppe; beide im selben vollständigen Schritt ohne Truppe: Unentschieden | Unentschieden |

Truppen sind lebende Fahrzeuge, Infanterie, Drohnen, Systeme, einschließlich Disabled/getragen/immobil/ohne Munition.
Gebäude allein, Wracks, Ruinen und noch nicht eingetretene Wellen sind keine Truppen.
Vernichtung muss mit tatsächlich mindestens einer Truppe je Seite starten, keine Reserve-allein-Startseite.
Kernrollen/ein markierter Anfangskern gültig, keine beliebige Kernmehrzahl als implizites anderes Missionsziel.

Eigene Aktivierung beginnt je Sitz bei1, Phasen Bewegung → Feuer → GEV, freiwilliges Ende erlaubt.
Eine Runde ist nach beiden Aktivierungen vollständig, auch bei freiwilligem/zeitbedingtem Ende.
Limit None oder positives N voller Runden. Vollständiger Regelschritt einschließlich aller direkten/Folgewirkungen,
Erholung/Eintritte und Missionsereigniskette → normales Ziel → noch aktives Limit; vor N+1 abschließen.
Explizites Once-Ereignis darf Limit entfernen, Kerntod tut das nicht automatisch.
Nach terminalem Ergebnis kein weiterer Schritt, keine spätere Welle öffnet Partie neu.

Wellen haben Seite, eindeutige eigene Einheiten, früheste eigene Aktivierung, optionales Freigabetor und geordnete
Eintrittsfeldkandidaten. Vor Bewegung ganz eintreten oder warten; keine halbe Welle, Verdrängung, Zufallsfelder
oder Wiederholung mitten im Zug. Feste Wellen-/Feldpriorität, früher eingetretene Wellen reservieren ihre Felder.
Drei tatsächliche Versuche in aufeinanderfolgenden eigenen Aktivierungen, danach Discarded (z. B. N,N+1,N+2).
Bedingtes Tor startet erst bei tatsächlicher Freigabe/Eintrittsfenster die Versuchszählung; doppelte Aktivierung
setzt nichts zurück. Eingetretene Einheiten normale Rechte, bodenaufgestellte Drohne sofort feuerbereit.
Pending (auch freigegeben/blockiert) zählt nicht zum Überleben, verzögert weder Sieg noch Limit und erstattet nichts.
Im offenen Profil sind beide Seiten über vollständige Wellenplanung/-zustand informiert.

Missionstrigger: explizit All/Any, eigene Aktivierung Begin/End, konkrete zerstörte UnitId oder
WaveResolved mit ausdrücklich Entered/Discarded. Ein noch nicht erschienenes Objekt ist nicht zerstört.
Alle Trigger Once, feste Missionsreihenfolge, Verkettung vor Zielprüfung. Save/Resume feuert nicht nochmals.
Aktionen: ActivateWave, RemoveTurnLimit und die gezielten Geländeübergänge unter TER-REST.
Freigabe einer Welle erfolgt höchstens einmal und nicht als zusätzlicher Eintritt außerhalb des regulären Fensters.

Kräftebudget vor Partie: None oder konkrete Obergrenze je Sitz, asymmetrisch möglich.
Initialaufstellung **plus sämtliche geplanten, auch bedingten Wellen und Mitfahrer**, jede UnitId einmal.
Kein Spielgeld, keine Rückerstattung bei Verlust/Discarded. Fehlender Preis ist Fehler, kein 0/1.
Die gewählten Standardpreise stehen in DP-01; Budgetprüfung in Editor und Rules-Start gleich.

### DP-09 – Informations- und Simulationsgrenze

Offenes Profil: beide Sitze kennen Karte, Einheiten/Zustände, Ziele, Wellen und Missionsereignisse.
Mensch/KI gleiche erlaubte Information. Keine echten RNG-Daten, Zukunftswürfe, Host-Replay-/Savebytes oder StateHash
für Session/Agent. Simulation nutzt eigene Zustände und Suchzufallsquelle, verändert echte Rechte/Zustände/RNG nicht.
Übernommene Planbefehle erneut prüfen. Verdeckte Profile, Gedächtnis-/Markerregeln und HiddenModel vorerst zurückgestellt;
U21 erhält keinen heimlich aktiven Tarnungseffekt.
Browser: Spiel+Editor, Human–AI/AI–AI, regelbasiert höchstens Mittel, Trainiert nur nach Ressourcenbeleg, kein Training.

### DP-10 – Aktivierungsuhr, Pause und Wiederaufnahme

Standalone standardmäßig NoClock. Optional für alle Sitzarten ein gemeinsames Zeitbudget über alle drei Phasen
der eigenen Aktivierung, Voreinstellung120 s, vor Partie einstellbar und für beide Sitze gleich.
Kein Gesamtzeitkonto, Übertrag oder Phasenreset. Start bei Host-Eingabefreigabe.
Timeout beendet **gesamte Aktivierung** über normale Abschluss-/Missions-/Limitpfade, keine erzwungenen Schüsse
und kein sofortiges Forfeit. Disconnect läuft weiter. Veraltetes Aktivierungstoken wirkt nicht auf neuen Zug.

Monotone Hostzeit, serielle Annahme: vor Deadline angenommener Befehl läuft vollständig;
bei now≥deadline zuerst Timeout, kein Clientzeitstempel und kein halber Rollback.
Standalone explizite Pause nur zwischen abgeschlossenen Schritten; stoppt Uhr und KI.
Multiplayer kein Spielerpauserecht. Hostausfall: letzter vollständig gespeicherter Hoststand pausiert wiederaufnehmen,
Ausfallzeit nicht bezahlen, Host gibt frei; nicht gespeicherte Aktionen sind nicht als wiederherstellbar zugesagt.
Save allein pausiert nicht. Konsistenter Save mit Spiel/RNG/Rechten, Receipts, restlicher Uhr und KI-Phasentopf;
37 s bleiben37 s. Kein freies Budget durch Laden. Abgelaufene Deadline vor Pause abarbeiten.
Hostzustand nicht durch beliebige Clientdatei austauschbar.

KI: aktuellen gültigen BestSoFar revalidieren; sonst legale aktuelle Phase mit Diagnose beenden.
Veraltete Pläne verwerfen, kein neues Aktivierungszeitbudget; unerwartet illegales EndPhase ist Technikfehler,
keine erfundene Bewegung/Niederlage. Rechenbudgetende ist kein Uhrtimeout.
Fehlende/inkompatible Modelle vor Partie ablehnen, kein stiller KI-Ersatz.
Neuplanung nach Resume vom wiederhergestellten Zustand, keine Suche während Pause.

### DP-11 – Engineering und Material

Nur U16 (3/3 Material) und U18 (6/6, mindestens ein intaktes bereites Werkzeug).
Lebend/aktiv/ausgeschifft, Hauptbewegungsphase, vor eigener Bewegung, nicht nach Ausstieg.
Maximal ein Auftrag pro eigener Aktivierung; verbraucht gesamte restliche Hauptbewegung und Feuer,
vernichtet keine ungeschossene Munition. Kein eigener Standort als Terrainziel, keine Selbstreparatur.
Material ganzzahlig, kein passiver Zuwachs, Kosten vorab, ungültig ohne Verbrauch/RNG.

| Auftrag (Abstand 1) | Kosten / Ertrag | Grenzen |
|---|---|---|
| Trümmer oder Krater → Offen | 1 / 0 | Zielfeld frei von lebenden Einheiten und sämtlichen Wracks/Ruinen |
| Wald → Offen | 2 / 0 | wie oben; Holz ist kein Materialertrag |
| Offen → Feldstellung | 1 / 0 | Grundgelände Offen, Straße darf bleiben |
| Fluss → Brücke | 2 / 0 | ein Feld; an mindestens einer der drei Achsen zwei gegenüberliegende Karten-Bankfelder: Land, kettenpassierbar, weder Wasser/Fluss/Brücke; Bankbelegung erlaubt, Baufeld frei |
| Brücke → Fluss sprengen | 1 / 0 | darf besetzt sein; Einsturzfolgen TER-REST |
| Fahrzeug wieder aktivieren | 1 / 0 | eigenes lebendes ausgeschifftes benachbartes Disabled-Fahrzeug, keine Gebäude/Infanterie/System-HP |
| Treads reparieren | 1 / 0 | +3 begrenzt auf Anfangsmaximum; Bewegungsband sofort, keine verbrauchten Rechte zurück |
| Wiederverwendbare Komponente reparieren | 2 / 0 | genau ein zerstörter Waffen-/Werkzeug-/Buchtslot; ab nächster eigener Aktivierung bereit |
| Wrack bergen | 0 / +1 | ein vorhandenes angrenzendes Wrack; voller Vorrat erlaubt, Überschuss verfällt |
| Ruine räumen | 2 / 0 | eine vorhandene angrenzende Ruine, kein Materialgewinn |

Reparaturziel eigenes, lebendes, nicht getragenes Nachbarobjekt, nicht selbst; keine Wiederbelebung/Infanterieheilung.
Reaktivierung unmittelbar nutzbar nur soweit sonstige Rechte/Sperren es erlauben. Keine Reparatur verbrauchbarer
Raketen (auch ungeschossen zerstörter), keine neue Ladung in reparierter leerer Bucht.
Wirkungslose Reparatur ablehnen. Bergung/Ruinräumung auf Feld mit lebender ausgeschiffter Einheit beider Seiten
gesperrt. Mehrere Reste getrennt wählen; andere Terrainarbeiten erst nach vollständiger Entfernung.
Straße/Untergrund bleiben bei Restentfernung unverändert. Kein Geländegewinn als versteckter Bergungsertrag.

### DP-12 – Artillerie, Fläche, Rammen und Reste

**Artillerie:** U08/U09 einmal direkt ODER indirekt pro eigener Aktivierung. Direkt eigene LoS, indirekt
expliziter eigener lebender aktiver ausgeschiffter Beobachter mit LoS zum konkreten Feindziel, nicht Geschütz selbst.
Auch unbewaffnete Einheiten/Gebäude, bereits abgefeuert und ausgepackte U14 zulässig; keine Zusatzreichweite,
kein Aktionsverbrauch, mehrere Geschütze pro Beobachter. Reichweite vom Geschütz, min1, U09 nach Bewegung kein Aufbauzug.
Keine Blindfelder/Flächen über Beobachter. Eigene Sicht nicht zusätzlich erforderlich beim indirekten Feuer.

**Flächenrakete U13:** einmal pro Einheit/Match, R8, Zentrum A6, sechs Nachbarn je Opfer A3.
Beliebiges Kartenfeld einschließlich leer/eigen und Distanz0, eigene LoS, kein Beobachterersatz.
Eigenbeschuss einschließlich Schütze; Rand abschneiden, Blocker schirmen Nachbarfelder nicht ab.
Munition auch bei leerem Einschlag verbraucht, ohne Opfer keine Ziehung. Grundgelände einschließlich Brücken unverändert.
Nicht mit anderen Waffen kombinierbar.

Je betroffener Systemplattform ein Ziel nach Rakete ungebraucht → Haupt → Seite → positive Treads → AP → Werkzeug →
Bucht; zerstörte/verbrauchte überspringen, intakte unbereite nicht, innerhalb Klasse Definitionsreihenfolge.
Das ist Flächenzielregel, keine allgemeine KI-Priorität.
Vorher Opfer/Ladung/Komponenten festlegen; Zentrum, feste Nachbarordnung (technisch C1-U13: C1-GEOM-Indizes0…5),
stabile UnitId; je unabhängiger Einheit eigener
W6 soweit benötigt, Träger+Ladung ein geteilter W6; automatische Ergebnisse bleiben automatisch.
Treads verwenden 5/6 mit A6/A3, kein D/CRT. Direkte Ergebnisse zuerst, dann DP-07-Folgen, keine zweite Explosion
für Notaussteiger. Auch bei Tod des Schützen vollständiger Angriff, dann Missionskette/Ziel.

**Rammen:** nur U01/U20 lebend/aktiv mit M>0, Hauptbewegungsphase, noch nicht bewegt, maximal einmal.
Verbraucht ganze übrige Hauptbewegung, Feuer unverändert. Nur feindliche lebende ausgeschiffte gewöhnliche Fahrzeuge,
auch Disabled/U07/Skimmer/feste Artillerie/abgesetzte Drohne; keine Infanterie, Gebäude oder Systemplattform.
Gewählter legaler budgetgedeckter Weg, keine belegten Zwischenfelder; ausschließlich deklariertes Zielfeld als
Belegungsausnahme, Gelände grundsätzlich passierbar. Nach Start neu betretene Wrack-/Ruinenfelder dürfen nicht
vor dem Ziel liegen. Start in Resten darf verlassen werden; Ziel auf Resten ist zulässig.

Automatisch Ziel-X, unabhängig D/Deckung; kein eigener Verlust/Disabled/RNG.
Endposition **unmittelbar vor Zielfeld**, bei Nachbarschaft Startfeld; der Impactschritt zählt trotz Nichtbetreten
zum Budget, ganze Bewegung verbraucht. Überlebende Infanterie und Zielwrack im Zielfeld, keine gegnerische Mitbelegung.
Geladene Drohne verloren, Infanterie kein separater direkter Rammschaden, Notausstieg DP-07.
Weg ungültig: ganz ablehnen, keine verkürzte Ersatzbewegung.

**Wracks/Ruinen:** Fahrzeuggruppe einschließlich U07, Skimmer, fester Artillerie, bodenständiger Drohne und kompletter
Systemplattform erzeugt ein Wrack je Quelle am Verlustfeld. Keine Infanterie, Gebäude, verlorene Ladung oder
einzelnen Slots/Treads. Gebäude stattdessen eine Ruine; nicht bergbar, stärker deckend.
Wasser/Fluss keine neuen Reste, intakte Brücke erlaubt; mehrere Reste desselben Felds getrennte IDs, keine Zeitverfallsregel.

| Objekt | Deckung | Bewegung | Sicht / Entfernung |
|---|---|---|---|
| Wrack | Fußinfanterie ×2, andere kein Bonus | Fahrzeuge/Skimmer/Systeme enden beim Betreten; Infanterie normal | kein LoS-Blocker; Bergen0, +1 Material |
| Ruine | Fußinfanterie ×3; Fahrzeuge/Komponenten und getragene Infanterie ×2; D0→1 | derselbe Fahrzeugstopp, Infanterie normal | Zwischenfeld blockiert; Räumen2, kein Ertrag |

Maximal bessere Deckung, nie stapeln. Normale Eintrittskosten bezahlen, kein zusätzliches +1, kein Feuerverbrauch;
zulässige spätere GEV bleibt. Start in Resten darf verlassen werden, auch auf Straßen Objektstopp.
Reste ändern nicht den Untergrund: nach Räumen auf Stadt bleibt Stadt wirksam.
Kein Entfernen durch Durchfahren, Beschuss, Rammen oder Zeit; **Ausnahme Versinken bei Brückeneinsturz**.

### Ergänzung MOV-REST – Kosten, Aktionen und Geländegefahr

| Grundgelände | Ketten/Systeme | Infanterie | Amphibische Infanterie | Skimmer |
|---|---:|---:|---:|---:|
| Offen / Brücke / Feldstellung | 1 | 1 | 1 | 1 |
| Wald / Trümmer / Berg / Höhenrücken / Stadt | 2 | 2 | 2 | 2 |
| Sumpf / Krater | 2 | 2 | 2 | 1 |
| Wasser / Fluss | gesperrt | gesperrt | 1 | 1 |

Straße Eintritt1 nur auf grundsätzlich passierbarem Untergrund, keine Ersatzbrücke.
Stationär keine normale Bewegung; Stand-/Transferzulassung getrennt vom Bewegungsbudget.
Eine ganze gewählte Bewegung je Hauptphase und eine je GEV-zugelassener Einheit auch bei ausgelassener
Hauptbewegung; keine Mikrobewegungen, kein Budgetübertrag. Sonstige Phasen-/Zustandssperren bleiben. U02/U12 3+2, U10/U11 4+3; U26 Kostenmodus Skimmer, Budget2 **ohne GEV**.
Strikt: M1 kann Kosten2 nicht betreten, keine garantierte Mindestbewegung.

Kettenfahrzeuge einschließlich U07 in Sumpf/Trümmern: Ende plus W6. Skimmer einschließlich U26 in
Wald/Sumpf/Trümmern: Ende plus W6; Stadt: Ende ohne Wurf. Infanterie/Systemplattformen keine Zusatzgefahr.
1–2 Disabled, 3–6 aktiv, Bewegung endet in beiden Fällen. Ab nächstem eigenen Beginn ursachenbezogene Erholung.
Bei tatsächlichem Eintritt auch GEV, nicht bei Stehen/Verlassen oder Aufstellung/Welle/Absetzen.
Straße hebt **Untergrundgefahr und Untergrundstopp** auf, nicht Wrack-/Ruinenstopp.
Pfad endet am ersten erzwungenen Stopp; Vorschau ohne RNG, Apply würfelt. Gelände-D des Trägers trifft nicht Ladung.

### Ergänzung TER-REST – Gezielte Änderungen und Brückeneinsturz

Missionstrigger nur die fünf Übergänge Wald→Offen, Trümmer→Offen, Krater→Offen, Offen→Trümmer, Brücke→Fluss.
Zelle und erwartetes Ausgangsgelände sind durch Transition gebunden; stimmt es nicht mehr, diese Aktion mit Grund
überspringen, Once-Ereignis verbraucht, übrige Aktionen weiter. Keine freie SetTerrain-/Script-Payload.
Nichtbrückenwechsel auch unter Einheiten, keine direkte Schadens-/Gefahrenziehung, vorhandene Reste bleiben.
Kein Akteur/Materialverbrauch bei Missionsaktion.

Brücke→Fluss durch Ereignis oder Pioniersprengung: Skimmer auch Disabled und U15 ausgeschifft bleiben unverändert,
alle anderen ausgeschifften Einheiten gehen verloren, einschließlich intakter Goblins, Boden-Drohnen und Gebäuden.
**Ganzverlust durch Umwelt** auch mit intakten Systemwaffen/Treads; natürliche Systemzerstörung nicht umdefinieren.
Keine Bankrettung oder zusätzliches D. Lebender U12 behält sämtliche Ladung, auch nicht amphibische Infanterie/Drohne;
verlorener Forge verliert seine geladenen Drohnen.
Kein Wurf, keine neuen Wasserreste. Vorhandene Wracks/Ruinen sinken ohne Materialertrag endgültig.
Rechte bleiben soweit ungenutzt, keine Rückerstattung. Alle Einsturzfolgen und weitere Missionsereignisse vor
Zielprüfung. Wiederaufbau kostet2, nur nach gewählter Feld-/Bankprüfung; versunkene Reste kehren nicht zurück.

### Ergänzung AI-01 – Phasenbudget und Uhrkopplung

| KI | Weiches Planungsbudget je Phase | Browser |
|---|---:|---|
| Gering | 250 ms | ja |
| Mittel | 2000 ms | ja |
| Stark | 10000 ms | nein |
| Trainiert | 2000 ms | nur nach Ressourcen-/Kompatibilitätsnachweis |

Gemeinsamer Resttopf für alle Planungen, Einzelbefehle und Neuplanungen einer Phase; nicht pro Einheit/Schuss.
Neue reguläre Phase neues Budget, kein Übertrag/Reset durch Neuplanung. Früher fertig sofort handeln.
Auch NoClock hat KI-Budget; mit Uhr maximal verbleibende Aktivierungszeit.
Pause stoppt Suche, Save/Resume bewahrt Resttopf; Modellladen/-zulassung vor Partie.
BestSoFar/Fallback und Timeout gemäß DP-10, kein neues Spieluhrbudget.
Dies sind weiche Startwerte **ohne Messnachweis/hartes Echtzeitversprechen**. Schnellere Rechner können mehr suchen,
KI-Züge/Stärke nicht plattformidentisch zugesagt. Replay protokolliert tatsächliche Commands.
Arbeitszähler, ThinkSlice und Planlängen werden technisch abgeleitet/reviewt; keine willkürliche Zahl als Nutzerbeschluss.

### Ergänzung FR-01…03 – gewählte Grenzen und technische Ableitung

FR-01: DamageDefinition.Disabling/UnitCondition.Disabling modellieren Active/Disabled/Destroyed ohne HP für
Fahrzeuge und Gebäude. UnitCategory bleibt getrennt: Building weder Truppe noch Fahrzeug-Reparaturziel,
bei Verlust Ruine statt bergbarem Wrack. Disabled-Gebäude bleibt LoS-Blocker, darf aber nicht beobachten.
Normale Feuer-Erholung: nächste eigene Aktivierung auslassen, Beginn der folgenden automatisch erholen.

FR-02: Bei eigenem U13-Feuer in eigener Aktivierung n sofort Disabled, n+1 auslassen, Beginn n+2 automatisch erholen;
ohne weiteren Wurf. Zulässige vorzeitige Fahrzeugreparatur aus DP-11c bleibt erlaubt, ohne verbrauchte Rechte oder
andere Readiness-Sperren zurückzusetzen. Gebäude unreparierbar, Infanterie-/Systemmodelle unverändert.
Vollständige Flächen-/Ladungs-/Umwelt-/Missionsfolgen weiterhin vor terminalem Ergebnis.

FR-03: Query.Areas ist reine Geometrie, nie LegalActions oder Command-Vormerkung.
Geschlossene AreaRequest/AreaResult-Varianten Movement/WeaponRange/LineOfSight, bei Movement ausdrückliche
MovementStage und projiziertes nominalBudget statt erratener aktueller Gegnerphase oder bereits verbrauchter Rechte.
MovementPreviewCell/PathPreview zeigt Kosten/Stopps/Risiken, keinen garantierten späteren Move.
Temporäre Deaktivierung/Feuerbereitschaft erzeugt durch die Vorschau keine Rechte; keine hypothetische
Wiederbelebung/Absetzung. Requests bleiben sitz-/sicht-/versionsgebunden, eigene sichtbare lebende Einheiten,
bekannte Fähigkeiten und anwendbare Ursprünge; der konkrete Feldzuschnitt ist technischer Reviewentwurf.

Aktuelle LegalActions/Validate*-Abfragen und frische Submits sind bei Hostpause als RequestRefused.MatchPaused
gesperrt; Rules misst/kennt selbst keine Pause. Gespeicherte identische Submit-Retries liefern ihren bisherigen
Receipt auch bei Pause, ohne neue Wirkung. Areas darf am aktuellen Stand auch im Gegnerzug, bei Pause und im
Endzustand gelesen werden; Terminalität allein ist für Areas kein MatchEnded-Fehler.
Keine Uhr-/RNG-/Ressourcen-/Cursor-/Regelversionswirkung, keine Zusatz-KI-Planung; Aufwand/Größe begrenzen,
Cache nach Sitz/Version/Anfrage/Stufe binden, veraltete Antworten verwerfen. Vor Ausführung aktuelle Zulässigkeit
erneut prüfen. Keine Commit-Vormerkung, kein neues Spielerpauserecht und keine künftige Gegnerposition daraus ableiten.

Diese Ableitung ist vollständig im aktuellen Katalog migriert: alte Vehicle-Modell-Tags, AreaKind/AreaCell und
optionale AbilityId in AreaRequest entfallen. Kein produktiver Versions-/Kompatibilitäts- oder Laufzeitnachweis.

### S-01/S-02 – Beginnfenster und Mindeststart (11.12.2026)

[Bestätigung des Auftraggebers in Issue #48](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390):
Beginn-Ereignisse vor dem einzigen Wellenfenster. Beim Öffnen freigegebene fällige Wellen dürfen noch im selben
eigenen Zug eintreten; erst während dieses Fensters freigegebene Wellen frühestens im nächsten eigenen Zug.
Kein zusätzlicher Scan/Versuch und keine gezählten Versuche allein beim Warten auf Freigabe.

Core/CoreAndDefenders benötigen eine tatsächlich vorhandene Angreifer-Anfangstruppe; Reserve oder Gebäude allein
reichen nicht, getragene Truppe zählt. Andernfalls Startablehnung. Verteidiger benötigt den gültigen Kern,
aber keine zusätzliche Truppe. CAD ohne Verteidigertruppe hat diese Teilbedingung bereits erfüllt, nicht den
Kernauftrag. Elimination benötigt weiterhin beidseitige tatsächliche Anfangstruppe vor erstem Beginn.

Technische Darstellung initialEvents/Version0/Checkpoint0 sowie konkreter InvalidRoster-Pfad sind C1-START-
Kandidaten, keine persönlich gewählten Wiretypen. Die fachliche Bestätigung erzeugt keinen produktiven Freeze
oder Produktimplementierungsauftrag. SPEC-/Register-Synchronisation außerhalb dieses Schreibbereichs in #47 beantragt.

### S-03 – Zeitbedingungen als Grenzereignis (11.12.2026)

[Auftraggeberbestätigung in Issue #50](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/50#issuecomment-7619598212):
AtActivation gilt nur im vollständigen passenden Begin-/End-Kontext des konkreten Sitzes und der exakten
eigenen Aktivierungsnummer, danach wieder falsch. Innerhalb derselben Kette dürfen später eintretende andere
Bedingungen noch All erfüllen. Ein späterer Abschuss außerhalb dieser Kette erfüllt den Zeitteil nicht
nachträglich. Any kann über einen anderen passenden Zweig auslösen, sofern das Once-Ereignis noch nicht Fired ist.
Kein persistiertes „hat begonnen/geendet“ und kein neuer „ab Zug“-Tag. End und folgender Begin sind getrennt;
Query/Save/Load/Restore erzeugen keinen Zeitpunkt. S-01/S-02 und die vorhandenen Zustands-/Abschlussbedingungen
bleiben bestehen. Keine Implementierungs- oder Freeze-Freigabe; SPEC-/Register-Synchronisation in #47 beantragt.
