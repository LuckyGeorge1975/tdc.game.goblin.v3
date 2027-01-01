# First Contact

Entwurf für [#121](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/121) auf Basis von `1c2a0c9`.
Die Mission erprobt den Grundkampf aus #120 mit regulären Fahrzeugen. Sie verwendet die bestehenden
Regeln aus [DP-01 bis DP-08 und MOV-REST](contract-baseline.md) und [R-DMG-001](spec/dmg.md).
Aufstellung und Testablauf sind Vorschläge. Der validierte Produktstart und der Spieltest stehen aus.

## Aufbau

Die Mission `first-contact` verwendet das Eliminationsziel `eliminate-opponent` für A und B.
A beginnt. Die Rollen `attacker` für A und `defender` für B haben hier keine Sonderwirkung.
Beide Seiten erhalten je 33 Punkte. Es gibt keine Wellen, Trigger, Uhr oder Rundenbegrenzung.
Damit können Spieler einer Entscheidung ausweichen. Ein Zeitlimit wäre gesondert zu entscheiden.

Für den Referenzlauf gelten Seed 42 und Stream 54. Die ersten sechs W6-Ergebnisse sind
4, 4, 3, 2, 2 und 5. Auch Geländewürfe nutzen diesen Strom.

Die Karte umfasst 320 Felder ohne Straßen. Alle Tabellen und Sichtfälle verwenden odd-r mit
Spalte c von 0 bis 19 und Zeile r von 0 bis 15. Die axiale Adresse lautet
`(q,r) = (c−⌊r/2⌋,r)`. Die Drehung um 180° bildet `(c,r)` auf `(19−c,15−r)` ab.
Für B wird das Präfix `a-` durch `b-` ersetzt.

| A-ID | Typ | A/R/D/M | Kosten | A | B |
|---|---|---|---:|---|---|
| a-assault-1 | U05 | 4/2/3/3 | 6 | 3,6 | 16,9 |
| a-assault-2 | U05 | 4/2/3/3 | 6 | 3,9 | 16,6 |
| a-combat-skimmer-1 | U10 | 2/2/2/4+3 | 6 | 2,12 | 17,3 |
| a-light-skimmer-1 | U11 | 1/2/1/4+3 | 3 | 2,2 | 17,13 |
| a-recon-1 | U06 | 2/2/2/3 | 3 | 4,4 | 15,11 |
| a-recon-2 | U06 | 2/2/2/3 | 3 | 4,11 | 15,4 |
| a-rocket-1 | U03 | 3/4/2/2 | 6 | 1,7 | 18,8 |

Jede Geländeangabe gilt auch für das um 180° gedrehte Feld. Die übrigen 276 Felder sind offen.
- **Wald:** 5,1; 6,1; 5,2; 8,5; 9,5; 4,6; 4,7; 14,3; 15,3
- **Höhenrücken:** 9,7; 10,7; 10,6; 11,3; 11,2
- **Stadt:** 7,3; 8,3; 7,4
- **Sumpf:** 13,6; 14,6; 13,7; 2,3; 3,3

Alle 14 Einheiten starten auf Offen, der kleinste Gegnerabstand ist 11.

## Sichtfälle

| Linie | Erwartung |
|---|---|
| 8,8→11,8 | blockiert (Höhenrücken) |
| 6,3→9,3 | blockiert (Stadt) |
| 7,5→10,5 | blockiert (Wald) |
| 3,12→4,11 | blockiert (nur Randkontakt mit Wald 4,12) |
| 12,7→14,7 | frei über Sumpf |
| 7,8→9,8 | frei, Zielfeld blockiert nicht |

Jeweils auch rückwärts und um 180° gedreht prüfen.

## Abnahme

1. Der Start ist gültig. Gegenproben: Budget 32, doppelte ID, doppelt belegtes Feld.
2. U05 gegen U06 auf Offen: 2:1. In der Stadt (D4): 1:1.
3. U11 gegen U05: automatisch NE, Feuerrecht verbraucht, kein Wurf.
4. D deaktiviert für die nächste eigene Aktivierung. Ein weiteres D zerstört das noch deaktivierte Fahrzeug. Nach der Erholung deaktiviert D erneut.
5. Ein abgelehnter Schuss (Sicht, Reichweite, Phase, verbrauchtes Recht) ändert weder Zustand noch RNG.
6. U10 bewegt sich auch in der GEV-Phase. Wald (Skimmer) und Sumpf (Ketten) stoppen und würfeln.
7. Wracks stoppen Fahrzeuge, blockieren aber keine Sicht.
8. Die letzte gegnerische Truppe fällt: sofort Sieg, weitere Befehle `MatchEnded`.

Ein Einzelschuss erreicht höchstens 4:1. Kombiniertes Feuer kann automatisch X ergeben, etwa U05 und U06 gegen U11 auf offenem Gelände mit 6:1.

## Reproduzierbares Ende
Für das Testskript die aktiven Einheiten je Phase nach ID in ordinaler Reihenfolge durchlaufen.
Nur legale Aktionen berücksichtigen. Fehlen Kandidaten, die Einheit überspringen.
Das Skript dient allein der Reproduktion und verwendet ausschließlich direkte Einzelschüsse.

- **Bewegung:** Stehen bleiben, wenn ein Ziel mit mindestens 1:2 beschießbar ist. Sonst das Feld mit kleinstem Gegnerabstand wählen, dann geringste Kosten, r und q aufsteigend. Pfade mit Gefahr oder erzwungenem Stopp ausschließen. Bei Gleichstand den lexikografisch kleinsten Pfad nach (r,q) wählen.
- **Feuer** entfällt unter 1:2. Ansonsten entscheidet die höchste Quotenklasse, dann die kleinste Ziel-ID.
- **GEV:** auslassen.

Beim ersten Enginelauf alle Befehle einschließlich Phasenwechsel aufzeichnen. Unabhängig prüfen
und zweimal vom versiegelten Start wiedergeben. Ereignisse, Wurfzähler und StateHash nach jedem
Befehl sowie Sieger und Endrunde müssen übereinstimmen. Endet der Lauf nicht, den Ablauf als
fehlgeschlagen dokumentieren und keine zusätzliche Siegbedingung in die Mission aufnehmen.

## Ergebnis des Referenzlaufs

Mit dem freigegebenen Spieltestkatalog gewinnt B durch Elimination in Runde 14.
Der Lauf umfasst 170 Befehle, 221 Ereignisse und 39 W6-Würfe aus 39 Rohziehungen.
Der Test erzeugt die Befehlsfolge zweimal und spielt sie zusätzlich zweimal vom
versiegelten Start ab. Ereignisse, Zähler und Zustandshashes stimmen je Befehl überein.

Für jedes Zielfeld liefert die Engine einen kanonischen Weg. Das Testskript
verwendet diesen Weg bei der Auswahl. Die Rundenschranke von 64 dient nur dem
Testabbruch. Die Spielzeit und die Seitenbalance werden im Spieltest geprüft.

## Noch zu prüfen

- Startvorteil durch Partien mit getauschten Seiten untersuchen.
- Zielspielzeit von 10 bis 15 Minuten im Spieltest messen.
