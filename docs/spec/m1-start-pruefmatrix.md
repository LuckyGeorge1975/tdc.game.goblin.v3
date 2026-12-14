# M1 – Prüfmatrix für Start und Beginnkette (#85, #86)

Stand: 2026-12-14. Status: **Prüfhilfe, keine Regel.** Dieses Dokument führt keine neue Soll-Regel ein. Es ordnet
den Abnahmepunkten von [#85](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/85) und
[#86](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/86) die bereits vorhandenen Prüffälle der
[Baseline](../contract-baseline.md) zu, damit das unabhängige Review am konkreten Head nachvollziehbar ist. Maßgeblich bleiben
Baseline und [contracts.md](../contracts.md); bei Widerspruch gelten diese. Die Issues sind
noch nicht zur Implementierung freigegeben; die Matrix ersetzt keine Freigabe.

## 1. Vorgelagert: StartSnapshot-Validierung (#75, PR #77)

| Prüfpunkt | Quelle | Erwartung |
|---|---|---|
| Mindestbestand Elimination, Core, CoreAndDefenders | S-02, CT-90, CT-95 | `InvalidRoster`, Pfad `mission/initialUnits`, `inputId` = Sitz; Gebäude/Reserve zählen nicht, getragene Truppe zählt |
| Entry-Cost 0 | CT-69 | `InvalidValue` am Pfad `…/entryCosts/j/cost/value` |
| Version/Profil | CT-114…116 | `UnsupportedRulesVersion`, `UnknownDefinition`, `UnsupportedProfile`, `UnsupportedEngineVersion` mit konkretem Pfad |
| RNG-Parameter | CT-117 | `ValidateStart` prüft keinen RNG-Parameter; `CreateMatch` prüft den tatsächlich übergebenen `RngStart` |
| Kein Teilzustand | C1-START | Bei Ablehnung keine nutzbare Partie, keine Ziehung |

## 2. Version0 und Beginnkette (#86)

| Prüfpunkt | Quelle | Erwartung / Prüfidee |
|---|---|---|
| Reihenfolge Beginn Stufe 1–6 | C1-START-Tabelle | Zuerst Aktivierungsnummer und Rechtereset, dann Erholung, Begin-Ereignisse, ein Wellenfenster, Versuche, Restfolgen und Zielprüfung; keine Zwischen-Siegprüfung |
| Erholung | CT-44 | Automatische Erholung ohne Ziehung; Gelände-Erholung nach `UnitId` in ordinaler UTF-8-Ordnung |
| Aktivierung1 der Startseite | CT-36 | Vergleichswert 0 vor erstem Beginn; keine Aktivierung 0, keine Zusatzschritte |
| Begin-Bedingungen | CT-96, CT-98 | `AtActivation` nur in der exakt passenden Grenzkette wahr; kein Latch; `Discarded` erfüllt `Entered` nicht |
| Wellenfenster | CT-92 | In Stufe 5 neu freigegebene Welle frühestens im nächsten eigenen Fenster; Warten verbraucht keinen Versuch |
| Brückeneinsturz im Begin | CT-93 | Stufe 3 vollständig vor Eintritt; kein zweiter Notaussteiger-Treffer; Ausgang bei Finished ohne Uhr/KI |
| Zieltags | CT-53 | Core und CoreAndDefenders bleiben unterscheidbar; gleiche Daten, unterschiedlicher Ausgang |
| initialEvents/Checkpoint0 | CT-94 | `Created.initialEvents` und Record exakt gleich; Checkpoint0 bindet den Zustand **nach** der Folge; `RngState` aus `RngStart`, nicht der Seed als Rohzustand |
| Priorität im Replay | CT-94, CT-119 | Zuerst Ereignisfolge (`InvalidValue`), erst danach Hash (`Mismatch` Version0) |
| Keine Projektion bei Start | CT-94, P3-A | Snapshot0 vollständig; kein `Projector.Filter`, kein ViewUpdate 0; erstes Update erst 0→1; bei initial Finished keines |
| Deserialize | C1-START | `initialEvents` immer leer, kein Beginn, keine Ziehung |
| RNG-Verbrauch | CT-100 | Ein logischer W6 je Gruppe; keine zusätzliche Sortierung/Würfe, Folgeziehungen verschieben sich nicht |

## 3. Unabhängige Zusatzprüfungen des Reviews

Diese Prüfungen sind Reviewmittel, keine Regeln:

1. **Ablehnung ohne Wirkung:** Je abgelehnter Startvariante den RNG-Zähler vor und nach dem Aufruf vergleichen (unverändert).
2. **Reproduzierbarkeit:** Dasselbe `(StartSnapshot, RngStart)` zweimal erzeugen; `initialEvents` und StateHash sind byteidentisch.
3. **Mutationsproben:** Je eine Änderung an Stufenreihenfolge, Teilnehmerzahl des Wellenfensters, Latch bei `AtActivation`, Sitzreihenfolge der Erholung, Checkpoint0-Zeitpunkt; mindestens ein Test muss rot werden.
4. **Zufallsbezug:** Zufallsabnahme je Gruppe gegen die Rohziehungszahl der Quelle prüfen (Rejection zählt, Warmups nicht).
5. **Grenzen:** initial terminaler Start (Finished0), Limit nach voller Runde, Startseite ≠ erster Sitz der Missionsliste.

## 4. Nicht Teil dieser Matrix

Keine Engine-/WASM-Gesamtabnahme, keine neuen Regeln, keine Contracts-Änderung. Bewegung, Feuer und Zielketten
nach Aktionen gehören zu M2.
