# Goblin.Rules – erste RULES-1-Tranche

Interner PCG32-/W6-Baustein gemäß [C1-RNG](../../docs/contract-baseline.md) und
[Auftrag #65](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/65).
Produktreferenz ausschließlich auf `Goblin.Contracts`; keine Drittbibliothek für Zufall.

`Pcg32.Create(RngStart)` prüft die drei Verfahrenskennungen und den Streambereich, führt die beiden
Warmups aus und liefert einen unveränderlichen Generator. `NextUInt32()` liefert Rohwort und Folgezustand;
`Capture()` benutzt den vorhandenen Hosttyp `RngState`. `Restore(snapshot, expectedStreamId)` setzt exakt
am gespeicherten State fort und prüft das Inkrement gegen den mitgespeicherten `RngStart.StreamId`.
Die Startparameter sind beim vollständigen Laden zusätzlich zu validieren; eine komplette Host-/Saveprüfung
oder eine neue Engineversionsregistrierung ist hier nicht enthalten.

Ungültige Parameter ergeben lokale `RngCreation.Invalid` mit bestehenden `ValidationIssue`-Codes:
unbekannte Verfahrenskennung → `UnsupportedRulesVersion`, ungültiger Stream/Inkrement → `InvalidValue`.
Pfade verwenden die Wire-Feldnamen `algorithm`, `initialization`, `dieMapping`, `streamId` und `increment`,
unabhängig von den C#-Eigenschaftsnamen. Sie sind relativ zum geprüften RNG-Objekt; `streamId` beim Restore
bezieht sich auf den übergebenen Startparameter (`RngStart.streamId`). Ein späterer Gesamtvalidator muss sie an seinen Objektpfad anbinden und die globale
Fehlerpriorität umsetzen. Kein nutzbarer Teilgenerator bei Ablehnung; null ist ein Programmierfehler.

`DieRoller.Roll` verwirft Rohwörter kleiner 4 und liefert einen W6-Wert, die Zahl der dafür verbrauchten
Rohziehungen sowie den Folgezustand. Ein Aufruf entspricht genau einem logischen Wurf. Warmups zählen
nicht; Rohziehungen bei Verwerfung zählen. Der interne generische Quellenadapter ermöglicht gezielte
Abbildungsfixtures mit derselben Schleife wie die echte PCG-Quelle. Er ist kein neuer öffentlicher Vertrag.
Alle früheren Zustände bleiben unverändert; der spätere Regelschritt übernimmt den Nachfolger erst beim Commit.

Tests: freigegebene Initial-/Rohwort-/Statevektoren, CT-31 (Grenzen und Host-Codec-Fortsetzung),
CT-34 (0/3/4 und uint32-Maximum), CT-66 (beide echten Verwerfungsseeds), W6-Folge und Versionsablehnungen.
Ausführung im Repo-Root mit gepinntem SDK über die dokumentierten Restore-/Build-/Testbefehle.

Kein vollständiger Regelkern, Kampf, Bewegung, Runtime oder vollständiger Replaynachweis. TEST-1 ist
keine Abhängigkeit; der Baustein benötigt weder Uhr noch I/O noch globale Zufallsquelle. Browser/WASM
wird durch die portablen Ganzzahloperationen berücksichtigt, hier aber noch nicht als Laufzeit getestet.
