# M1 – Prüfmatrix für Start und Beginnkette (#85, #86)

Stand: 2026-12-14. Status: **Prüfhilfe, keine Regel.** Dieses Dokument führt keine neue Soll-Regel ein. Es ordnet
den Abnahmepunkten von [#85](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/85) und
[#86](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/86) die bereits vorhandenen Prüffälle der
[Baseline](../contract-baseline.md) zu, damit das unabhängige Review am konkreten Head nachvollziehbar ist. Maßgeblich bleiben
Baseline und [contracts.md](../contracts.md); bei Widerspruch gelten diese. Den aktuellen Freigabe- und
Bearbeitungsstand führen ausschließlich die Issues selbst; dieses Dokument dupliziert ihn nicht.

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
| Kein Anfangs-ViewUpdate | CT-94, P3-A | Snapshot0 ist vollständig projiziert (die normale Projektion des fertigen Zustands ist erlaubt); verboten sind `Projector.Filter` für die Anfangsereignisse und ein ViewUpdate bei Version0; erstes Update erst 0→1; bei initial Finished keines |
| Deserialize | C1-START | `initialEvents` immer leer, kein Beginn, keine Ziehung |
| RNG-Verbrauch | CT-100 | Ein logischer W6 je Gruppe; keine zusätzliche Sortierung/Würfe, Folgeziehungen verschieben sich nicht |

## 2a. Zustand, privates Schema, Hash und Projektion (#85)

Testzuordnung zum vorhandenen Soll, keine neue Regel.

| Prüfpunkt | Quelle | Erwartung / Prüfidee |
|---|---|---|
| Unveränderlichkeit, Ownership | CT-19 | Nach Snapshot/Schritt veränderte Eingabelisten oder Bytes ändern Vorzustand und ausgegebenen Snapshot nicht |
| Kein RNG/StateHash/MatchState nach außen | CT-24 | PlayerView, Session, Agent und Query enthalten weder echten RNG noch StateHash noch MatchState; Replayexport ist separat berechtigt |
| RNG-Fortsetzung | CT-31, CT-94 | Exakte Fortsetzung nach gespeichertem Rohschritt statt Reinitialisierung; `RngState` aus `RngStart` initialisiert, nicht der Seed als Rohzustand; ungültige Parameter definiert abgelehnt |
| Kanonische Bytes, Hashbody | CT-65, CT-68, C1-CANON | Exakt Domain + LF + kanonischer Zustand, keine Selbstreferenz; abweichende Bytes (BOM/CRLF/zweites LF) ergeben andere Digests |
| Äußere/innere Kopien | CT-65, CT-118 | Äußerer Header, innerer Header, Versions- und Startdigestkopien je einzeln widersprüchlich: bekannte Widersprüche `InvalidValue`; Digestgleichheit ersetzt keine private Schemaprüfung |
| Format, Hash, Schema | CT-118 | Unbekanntes `goblin.rules-state`-Format `UnsupportedSchemaVersion`; falscher Hash `DigestMismatch`; verletztes bekanntes Privatschema `InvalidValue` |
| Alle privaten Felder, fehlende/unbekannte Felder | CT-118, C1-CANON | Jedes Feld des privaten Zustands im Rundlauf erhalten; fehlendes oder unbekanntes Feld abgelehnt statt stillschweigend ergänzt |
| Deserialize | CT-94, CT-118 | `Created` erst nach ganzer Prüfung, `initialEvents` leer; keine Teilveröffentlichung |

## 3. Unabhängige Zusatzprüfungen des Reviews

Diese Prüfungen sind Reviewmittel, keine Regeln:

1. **Ablehnung ohne Wirkung:** `CreateMatch` erhält nur `RngStart`, keinen fremden Generator und keinen öffentlichen Zähler. Gemessen wird deshalb am tatsächlichen internen Baustein bzw. Testkontext (z. B. ob der interne Generator bei Ablehnung gar nicht erzeugt oder gezogen wurde); dafür entsteht kein zusätzlicher öffentlicher Vertragsparameter und kein globaler Zähler.
2. **Reproduzierbarkeit:** Dasselbe `(StartSnapshot, RngStart)` zweimal erzeugen; `initialEvents` und StateHash sind byteidentisch.
3. **Mutationsproben:** Je eine Änderung an Stufenreihenfolge, Teilnehmerzahl des Wellenfensters, Latch bei `AtActivation`, Sitzreihenfolge der Erholung, Checkpoint0-Zeitpunkt; mindestens ein Test muss rot werden.
4. **Zufallsbezug:** Zufallsabnahme je Gruppe gegen die Rohziehungszahl der Quelle prüfen (Rejection zählt, Warmups nicht).
5. **Grenzen:** initial terminaler Start (Finished0), Limit nach voller Runde, Startseite ≠ erster Sitz der Missionsliste.

## 4. Nicht Teil dieser Matrix

Keine Engine-/WASM-Gesamtabnahme, keine neuen Regeln, keine Contracts-Änderung. Bewegung, Feuer und Zielketten
nach Aktionen gehören zu M2.
