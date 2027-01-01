# First Contact spielen

Bedienvorschlag für [#119](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/119).
Die Belegung und die Beispiele sind noch im Client zu prüfen. Aus dem
[V2-Entwurf](https://github.com/LuckyGeorge1975/tdc.game.goblin/blob/ce3f599fe294bd865315a2cfc7d3529e8e597b8c/docs/UI_UX_LAYOUT_SYSTEM.md#L5-L11)
übernehmen wir als Vorschlag die sichtbare Karte, eine Hauptaktion pro Schritt und gleiche Informationen
auf allen Geräten. Rücknahme bleibt offen. Verbindlich für die Vorschauen sind die
[Session-Abfragen](contracts.md) und die [Vertragsbaseline](contract-baseline.md).

## Karte und Eingabe

Oben bleiben Missionsziel, Seite und Phase sichtbar. Die ausgewählte Einheit, ihre verfügbaren Aktionen
und die aktuelle Vorschau stehen rechts neben der Karte, im Hochformat unter ihr. Das gewählte Feld bleibt
beim Öffnen der Details sichtbar. Eine Schaltfläche zeigt die nächste konkrete Aktion, etwa „Feuerphase beginnen“.
Das Protokoll lässt sich aus jeder Phase öffnen. Keine Information erfordert Hover.

| Aktion | Maus | Touch | Tastatur bei Kartenfokus |
|---|---|---|---|
| Feld oder Ziel wählen | Klick | Tippen | Pfeile versetzen den Fokus, Enter wählt |
| Details | Rechtsklick oder Info | Info | I |
| Karte verschieben | Ziehen | Mit einem Finger ziehen | Karte folgt dem Fokus |
| Zoom | Rad am Zeiger | Zwei Finger spreizen oder zusammenführen | + und − am Fokus, 0 passt ein |
| Bestätigen | Hauptaktion klicken | Hauptaktion antippen | Tab zur Schaltfläche, Enter |
| Einen Schritt zurück | Abbrechen | Abbrechen | Esc |

Der Fokus startet auf der ersten eigenen Einheit. Links und rechts wechseln die Spalte, oben und unten die
Zeile bei gleicher Offset-Spalte. Alle Felder bleiben so erreichbar. Tab verlässt die Karte.
Ziehen und Mehrfingergesten lösen beim Loslassen keine Auswahl aus. Außerhalb der Karte entsteht kein Ziel.
Für kleine Felder vor der Bestätigung vergrößern. Fokus, Auswahl und Ziel erhalten unterscheidbare Umrisse und Text.

## Vom ersten Zug zum Ergebnis

1. **Auswählen.** Eigene Einheit wählen. Ausrüstung und Status zeigen. Die Flächen aus `Areas` kennzeichnen
   die nominelle Reichweite. `LegalActions` liefert bei `AtomicAndValidateCombinations` nur die legalen Grundbefehle. Konkrete Wege und Kombinationen vor der Bestätigung über `ValidateMove` bzw. `ValidateAttack` prüfen.
2. **Bewegen.** Ziel wählen. Weg, Kosten, Budget, erzwungenen Stopp und bekannte Gefahren aus der Vorschau zeigen.
   Bei manueller Route jeden geänderten Weg erneut mit `ValidateMove` prüfen. Erst „Bewegen“ sendet den Befehl.
   Bei zu hohen Kosten bleibt der Weg sichtbar, damit der Spieler das letzte Feld entfernen kann.
3. **Phase wechseln.** Die nächste Phase ausdrücklich benennen. Beim Wechsel die frühere Vorschau verwerfen.
4. **Feuern.** Waffe und Ziel wählen. Sichtlinie und Reichweite getrennt zeigen. Für normale Angriffe liefert
   `ValidateAttack` Angriff, Verteidigung, Verhältnis oder Automatik. Nur bekannte Werte anzeigen.
   Bei Kettenzielen die spezielle Auswertung verwenden. „Feuern“ sendet genau einen Befehl.
5. **Gemeinsam angreifen**, sobald das Profil diese Aktion anbietet. Weitere Beiträge an- oder abwählen.
   Die Vorschau nach jeder Änderung erneut abfragen. Nur einen eindeutig zugeordneten Fehler am Beitrag markieren. Bei `InvalidContributionSet` oder unklarer Zuordnung den Grund an der Gesamtauswahl zeigen. Die
   Bestätigung sperren, bis die Kombination gültig ist. „Gemeinsam feuern“ bestätigt alle Beiträge zusammen.
6. **Ergebnis lesen.** Nach dem bestätigten Ereignis Wurf oder „automatisch“, Ergebnis und konkrete Folge
   mit Symbol und Text ausgeben, etwa „D – deaktiviert“. Truppverluste und Komponentenschäden am Ziel und im
   Protokoll zeigen. Bei Spielende erscheinen Ausgang, erfülltes Ziel und „Neu starten“.

Bei Ablehnung den Grund am betroffenen Objekt anzeigen und die weiterhin gültige Auswahl erhalten.
Bei veralteter Version die Sicht aktualisieren und die Vorschau neu anfordern. Erneute Bestätigung verlangen.
Bei `StaleRuntime`, `MatchPaused` oder geändertem `RuntimeStamp` aktuelle Aktionsangebote und Vorschauen verwerfen. Nach Freigabe mit frischem Stamp erneut prüfen, auch bei gleicher `StateVersion`. Reine Bereichsanzeigen bleiben von Aktionsangeboten getrennt.
Während einer Anfrage die Ausführung sperren. Abbrechen verwirft nur eine unbestätigte Auswahl.

## Prüffälle für die spätere Abnahme

| Fall | Beobachtbares Ergebnis |
|---|---|
| Je Eingabeart vom Start bis zum ersten Schaden | Alle Aktionen erreichbar, einschließlich Abbruch und Protokoll |
| Ziehen und Zweifingerzoom über einer Einheit | Keine neue Auswahl, kein Befehl |
| 1280 × 720 und 390 × 844, eingepasst und vierfach vergrößert | Alle Randfelder durch Verschieben erreichbar, Zeigeranker bleibt bis zur Pan-Grenze stabil |
| Vorschau ändern und abbrechen | Zustand, Aktionsrechte und RNG bleiben gleich |
| Zwei zulässige Beiträge mit je A3 gegen effektive D2 im normalen CRT-Fall | 3:1, genau ein Wurf nach Bestätigung |
| Normaler CRT-Fall unter 1:2 bzw. ab 5:1 | Automatische Auswertung ohne Wurf |
| Sicht blockiert, Reichweite oder Budget überschritten | Eigene verständliche Meldung je Fall, keine Zustandsänderung |
| Pause und Freigabe bei gleicher Spielversion | Frühere Aktionsvorschau bleibt gesperrt, neue Abfrage mit aktuellem Stamp erforderlich |
| Zweimal bestätigen oder veraltete Vorschau | Höchstens eine Wirkung, bei veralteter Vorschau keine automatische Wiederholung |

Die konkrete Besetzung hängt von der [Mission #121](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/121) ab.
Fehlende Spezialfälle in separaten Teststellungen prüfen. Zielgrößen auf echten Touchgeräten, Sprachumfang und
Assetauswahl vor der [Clientabnahme #124](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/124) klären.
