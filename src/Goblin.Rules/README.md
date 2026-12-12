# Goblin.Rules – interne Bausteine

## Zufallsquelle (erste Tranche)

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


## Hexgeometrie und Pfadvorschläge (zweite Tranche)

[Auftrag #70](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/70) implementiert C1-GEOM/C1-PATH
aus derselben freigegebenen Baseline. Alle Bausteine sind intern; kein neuer Wiretyp und keine Engineversion.

- `HexCoordinates`: sechs fest indizierte Nachbarn, verbreiterte symmetrische Distanz, ausdrücklich odd-r
  deklarierter Import/Export mit floor bei negativen Zeilen. `Try*` liefert bei I32-Bereichsüberschreitung false
  statt Wraparound; ein nicht darstellbarer Nachbar wird nicht als Kartenfeld erfunden. Falsche Nachbarindizes
  sind ein Programmierfehler. Distanz ist kein Bewegungspreis.
- `Supercover`: exakter Schnitt des Mittelpunktsegments mit geschlossenen Hexpolygonen. Rationale Grenzen
  werden mit Int128-Kreuzprodukten verglichen, einschließlich reiner Eckberührung. Ausgangskoordinaten,
  Differenzen und Halbraumwerte aus I32-Eingaben passen in Int64; Produkte benötigen mehr als64 Bit.
  `IntermediateHexes` prüft ausschließlich endlich vorgegebene Kartenfelder, entfernt Endpunkte und sortiert
  eindeutig nach (r,q). `IsClear` prüft nur übergebene Blocker; ihre fachliche Auswahl sowie gültige Karte,
  Zielreferenzen, Reichweite und tatsächliche Feuer-/Beobachtungsrechte bleiben beim späteren Regelkontext.
- `PathFinder.Suggest`: Dijkstra mit Schlüssel (Gesamtkosten, vollständige Nachbarindexfolge). `PathCell`
  enthält bereits vom aufrufenden Kontext abgeleitete positive Eintrittskosten, Blockierung und Stoppwirkung;
  Auch die Startzelle muss positive Eintrittskosten tragen, obwohl ihr Eintritt nicht berechnet wird.
  Es ist keine zweite Gelände-/Einheitenmatrix. Gleiche Kosten werden lexikographisch entschieden, veraltete
  Queueeinträge ignoriert. Eintritt ins Stoppfeld darf Ziel sein, es wird danach nicht expandiert. Eigene
  Startbelegung bzw. Startstopp hindern das Verlassen nicht; andere blockierte Felder bleiben gesperrt.
  Summen/Budget sind verbreitert; vor Addition wird gegen das Restbudget geprüft. Zero-Cost-/Doppelzellen
  sind Programmierfehler. Fehlende/unerreichbare Ziele ergeben lokal null, kein neuer öffentlicher Fehlercode.
  Ein Vorschlag enthält nur betretende Felder ohne Start; Start=Ziel liefert leeren Weg/Kosten0, noch keine
  Zusage eines legalen Move-Befehls. Eine bestätigte manuelle Route wird hier weder geprüft noch umgeleitet.

Der Aufrufer bindet die Eingaben an den richtigen Zustand/Akteur und das nominale bzw. aktuelle Budget und
prüft Ressourcenlimits vor der Ausführung. Alle Karten-/Blockerfolgen müssen endlich und während des Aufrufs
stabil sein. Keine universelle Karte aus weit auseinanderliegenden I32-Endpunkten erzeugen. Das ist noch kein
WASM-Laufzeit-/Ressourcennachweis; eine optimierte Kandidatenerzeugung wäre später gegen dieselben Tests zu prüfen.
Keine RNG-Ziehung, Zustandsänderung, Gefahrenauswertung oder Außenwirkung in diesen Hilfsfunktionen.

CT60–63 werden mit allen freigegebenen Vektoren, Umkehrung/Translation/I32-Grenzen, unabhängiger BigInteger-
Polygon-/Segmentreferenz (statt derselben Halbraumrechnung) und vollständiger einfacher Pfadsuche auf kleinen
gewichteten Testgraphen geprüft. Aktuelle Bewegungsrechte, Belegung durch eigene und fremde Einheiten, Gelände-/Straßenregeln,
Gefahren und Phasenintegration müssen spätere echte Movement-/Areas-Operationen mit diesen Bausteinen verbinden.
