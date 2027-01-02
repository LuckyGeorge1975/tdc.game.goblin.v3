# Goblin.Contracts

TYPES-0 / [Issue #62](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/62).
Grundlage ist die persönlich freigegebene Baseline `goblin.contracts.v1` auf
`8ac297cbafa8f4b54207af90b9360183dfa60585` ([Freigabe](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56#issuecomment-7651629109)).

## Bindung und Verwendung

Der Katalog ist als getrennte Werttypen, unveränderliche Records, geschlossene Varianten und lokale abstrakte
Handles gebunden. Varianten heißen in C# beispielsweise `Command.MoveCase`; der JSON-Tag bleibt exakt `Move`.
`Seq<T>` und `Bytes` kopieren Eingaben und geben keine veränderbaren internen Arrays heraus. `Option<T>` und
`Fact<T>` behalten ihre ausdrücklich getrennten Varianten. Interfaceaufrufe enthalten keine Regelimplementierung.
Die lokale C#-Bindung verwendet bei Session/Host und dem I/O-nahen `IContentLoader.LoadAsync` ValueTask und
CancellationToken; damit erzwingt die Https-Quelle keinen synchron blockierenden Browseraufruf. Das ändert keine
Wirefelder/Ergebnisvarianten und verspricht kein hartes Unterbrechungslimit. Reine Rules-Operationen bleiben synchron.

`ContractJson.SerializePublic<T>`/`DeserializePublic<T>` akzeptieren nur die benannten öffentlichen Wurzeln.
Host-/Replay-/RNG-Daten werden dort abgewiesen. `SerializeHost<T>`/`DeserializeHost<T>` sind ausschließlich
für vertrauenswürdige Host-/Contentkomposition; sie erteilen keine Berechtigung und gehören nicht in einen
öffentlichen Transportadapter. Lokale Handles/Zustände sowie die lokalen Ergebnishelfer sind keine Wirepayloads.
Bei polymorphen Werten den Katalogtyp angeben, beispielsweise `SerializeHost<Command>(command)`.

Die Bindung verwendet statisch generierte Lese-/Schreibpfade statt Laufzeit-Reflection. Unbekannte oder fehlende
Felder, Tags/Enumwerte, doppelte Objektkeys, ungültige Zahlen-/Unicode-/ID-Formen und JSON-null werden abgelehnt.
64-Bit-Werte bleiben Dezimalstrings. Ausgabe ist strukturell kanonisches UTF-8 gemäß C1-CANON; alle94 Listenfelder
haben ihre explizite C1-ORDER-Bindung. Sorted-Felder werden normalisiert, Ordered-Folgen bleiben erhalten.
Doppelte erklärte Schlüssel erzeugen `ContractValidationException` mit feld-/elementbezogener `ValidationIssue`;
die fachliche Ergebnis-/Prioritätszuordnung übernimmt der zuständige Adapter.

Diese Bibliothek ersetzt weder Content-/Regel-/Referenzvalidierung noch Versions-/Modell-/Enginezulassung.
Ein unbekannter wohlgeformter VersionId bleibt zur späteren definierten Ablehnung erhalten. Vor Hashing oder
Spielstart müssen die jeweiligen Konsumenten insbesondere Definitionen/IDs, Slot-/Ability-Bindungen und
regelwirksame Werte vollständig prüfen. Eine strukturvalide Nachricht ist kein angenommener Spielzug.
Keine Rules-private Stateform, echte RNG, Runtime, Transport-, Fake- oder KI-Implementierung ist enthalten.
Browser-/WASM-/Leistungs- und produktive Replaynachweise gehören in spätere Pakete.

## Generierung und Prüfungen

Die Dateien in `Generated/` verwenden die fünf Katalogblöcke und C1-ORDER aus dem **gepinnten** Git-Commit.
Der Generator liest zusätzlich den ausdrücklich freigegebenen Block `C1-EXTENSION: TOOL-DESTROYED` aus
`docs/contracts.md`. Der Quellcommit muss lokal erreichbar sein.
Optional zur Entwicklung mit Python3 (kein Build-/Laufzeitbedarf):

```sh
python src/Goblin.Contracts/Generation/generate.py
python src/Goblin.Contracts/Generation/generate.py --check
```

Generierte Dateien nicht von Hand ändern. Die normalen Repo-Befehle bleiben Restore im Locked Mode,
Release-Build und Tests. Das neue Testprojekt prüft tatsächlich ausgeführte Teilfälle aus CT17/18/19/38/64,
die eingefrorenen16 Nachrichtenvorlagen sowie ausgewählte kanonische Encodergrenzen; es behauptet keine
gesamte CT-/FT-/Rules-Konformität. Der Generator erzeugt keine neue Vertragsversion oder Enginezulassung.
