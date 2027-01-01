# Goblin.Content (CONTENT-1, #94)

`ContentLoader : IContentLoader` lädt einen normalisierten `StartSnapshot` aus einer registrierten Quelle.
Referenz: goblin.contracts.v1 @8ac297cbafa8f4b54207af90b9360183dfa60585, Direktreferenz nur `Goblin.Contracts`.
Keine Rules-Abhängigkeit, kein Regelkatalog, keine Engine-Zulassung. Die fachliche Startlegalität bleibt bei `Rules.ValidateStart`.

## Ablauf eines Ladevorgangs

1. `ExpectedSchema` ≠ `goblin.content.v1` → `Invalid`, `UnsupportedSchemaVersion` am Pfad `expectedSchema`; die Quelle wird nicht gelesen.
2. Quelle lesen (höchstens `MaximumFrameBytes` + 1 Byte). Nicht lesbar, fehlend, Verzeichnis oder nicht unterstützte Art (HTTPS ist „später“)
   → `Unavailable(source)`. Ein Pfad, der kein schlichter relativer Pfad ist (`..`, absolut, `\`, leere/Punktsegmente, Link/Reparse-Point), ist
   kein Leseproblem, sondern eine ungültige Anfrage: `Invalid`, `InvalidValue` am Pfad `source/path`. Zu groß → `HostLimitExceeded` am Wurzelpfad.
3. Strikte Strukturdekodierung über `ContractJson.DeserializeHost`. Formfehler (kein JSON, fehlendes/unbekanntes/doppeltes Feld, falsche
   Zahlenform, abgeschnitten, leer) → `Invalid`, `InvalidValue` am Wurzelpfad. Doppelte Sortierschlüssel kommen als `DuplicateId` vom Codec.
4. Limits auf dem normalisierten Baum (gleiche Pfade wie Referenzfehler): `MaximumCollectionItems` je Array, `MaximumTextBytes` je String
   (UTF-8-Bytes), `HostLimitExceeded` am exakten Pfad, nie Kürzung. Bei Limitfehlern folgen keine weiteren Prüfungen.
5. Deklarierte Versionen: `versions.contract/content/replay` → `UnsupportedSchemaVersion`, `rules` → `UnsupportedRulesVersion`,
   `engine` → `UnsupportedEngineVersion`, je am eigenen Feldpfad (CT-114). Das prüft nur die deklarierte Kennung, nicht, ob eine Engine ausführbar ist.
6. Referenzen und IDs im Snapshot (`UnknownDefinition`, `DuplicateId` über Startaufstellung und Wellen, `InvalidMap` für Hexe außerhalb der
   Karte; alle Sitzkanten einschließlich `waves[i].earliest.seatId`) sowie die drei ausdrücklich auch dem Content-Eingang zugewiesenen
   Datenminima, mit demselben Soll wie `Rules.ValidateStart`:
   - `EntryCost.value ≥ 1` (CT-69, `InvalidValue`, kein Aufrunden);
   - Mindestbestand (C1-START, CT-90): Elimination braucht für jeden Missionssitz, Core/CoreAndDefenders für den Angreifer mindestens eine
     tatsächliche Anfangstruppe in `mission.initialUnits` (getragen zählt, Gebäude und Wellen/Reserve nicht). Verletzung: `InvalidRoster` am Pfad
     `mission/initialUnits`, `inputId` = betroffener Sitz;
   - WeaponSlot↔AbilityId-Bindung je Einheit mit Systemreferenz (CT-38/52): jede Fähigkeit der Einheit wird von genau einem Slot mit gleicher
     AbilityId und gleichem WeaponType gebunden und umgekehrt. Verletzung: `InvalidValue` am Pfad `unitDefinitions/i/weapons` bzw.
     `unitDefinitions/i/damage`, `inputId` = AbilityId.
   Folgebefunde bereits gemeldeter unaufgelöster Referenzen (unbekannter Typ, Sitz oder Waffe) werden nicht doppelt ausgegeben.
7. Digest `goblin.start.v1` nur, wenn alles andere sauber ist: behauptet ≠ berechnet → `DigestMismatch` am Pfad `digest`; `ExpectedDigest`
   ≠ berechnet → `DigestMismatch` am Pfad `expectedDigest`.

Mehr als `MaximumValidationIssues` Befunde: die ersten N−1 in Diagnosereihenfolge plus ein abschließendes `HostLimitExceeded` am Wurzelpfad
(mindestens ein Eintrag). Die Reihenfolge ist deterministisch.

Abbruch: ein abgebrochenes `CancellationToken` wirft `OperationCanceledException` (`ContentResult` kennt keinen Abbruchfall). Der Loader hält
keinen veränderlichen Zustand; Eingaben (Request, Limits, registrierte Bytes) bleiben unverändert.

## Bewusst nicht im Loader

Platzierungs-, Cargo-, Budget- und Zielbedingungen (außer den oben genannten Datenminima), Regel-IDs gegen einen Katalog, Profilzulassung,
Engine-Admission, Hex-/Pfadregeln. Das gehört in Rules. Die drei Datenminima gelten nach der Baseline für beide Eingänge und sind hier nach dem Vertragstext umgesetzt, weil Content nicht auf Rules
verweisen darf; Gleichlauf mit Rules ist per Differentialprobe belegt (siehe PR), eine dauerhafte gemeinsame Anbindung ist mit Codex abzustimmen.
Die Digestformel ist die kurze Vertragsformel aus C1-CANON (Domäne + LF + kanonischer Body ohne `digest`) und wird hier
eigenständig umgesetzt, weil Rules sie nur `internal` hält und Content nicht auf Rules verweisen darf. Die Tests prüfen sie gegen eine
unabhängige Text-Referenz.

## Missionsdaten first-contact (#121, Entwurf)

`FirstContact/FirstContactMission.cs` lädt die Missionsdaten aus [first-contact.json](../../content/levels/first-contact.json) als eingebettete Ressource: Einheiten beider Seiten
(Seite B per 180°-Drehung und Präfix-Regel), Gelände und Budget. Kein `goblin.content.v1`-Snapshot: Schadensmodelle, Waffen und das
Regelprofil stammen aus einem separat bereitgestellten Referenzkatalog. `FirstContactMission.CreateSnapshot` verbindet diesen Katalog mit der Aufstellung und berechnet den Digest. Der Integrationstest lädt den Snapshot über `ContentLoader` und prüft ihn mit Rules gegen einen Testkatalog. Die Bindung an das freigegebene Produktprofil steht aus.
Budget, Koordinaten und Abstand prüft `tests/Goblin.Content.Tests/FirstContactMissionTests.cs`. Sicht, Bewegung und Engine-Replay fehlen hier bewusst.
