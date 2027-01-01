# Roadmap bis zur Veröffentlichung

Planungsauftrag [#116](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/116) vom 01.01.2027. [#4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4) und das [Projekt](https://github.com/users/LuckyGeorge1975/projects/4)
führen Status, Reviews und Freigaben. Die Nummern beschreiben Abnahmeziele. Unabhängige Vorarbeiten können
nach Freigabe früher beginnen. Eine neue Reihenfolge ändert weder das offene Regelprofil noch die 26 Typen.

| Ziel | Abnahme |
|---|---|
| M0 · [#78](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/78) | Reproduzierbarer Build, Vertragsbaseline und C#-Typen. |
| M1 · [#79](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/79) | Echter Partiestart, Beginnkette, Aktivierungen und Phasen. |
| M2 · [#113](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/113) | Bewegung, Content und Grundkampf geprüft. Browserentscheidung, Messbasis, V2-Abgleich und Bedienkonzept liegen vor. |
| M3 · [#114](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/114) | First Contact auf Windows und im statisch ausgelieferten Browser vom Start bis zum Ergebnis und Neustart. |
| M4 · [#80](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/80) | Alle 26 Typen im gewählten Profil mit Spezialfällen, Vorschauen, Simulator und bedienbaren Szenarien. |
| M5 · [#81](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/81) und [#82](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/82) | Einzelspieler mit Save/Replay, KI und vollständiger Bedienung. Mensch–KI und KI–KI laufen ohne Server. |
| M6 · [#83](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/83) | Editor mit gemeinsamer Validierung, Teststart und verlustfreiem Austausch. Entscheidung zu V2-Importen liegt vor. |
| M7 · [#115](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/115) | Tutorial, Kampagnen, Balance, Sprachen, Herkunft und Plattformtests gemäß freigegebenem Umfang. Releasekandidat geprüft. |
| M8 · [#84](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/84) | Separat beauftragter Onlinebetrieb mit autoritativem Server, Sitzrechten, Uhr und Wiederverbindung. |

## Früh messen

[#99](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/99) kann nach M0 unabhängig vom vollständigen Regelkern starten. Auf derselben Hardware und Verbindung
Avalonia mit eigener Kartenzeichnung und mit separatem Renderer vergleichen. Karte, Zoom, Touch, Vorschauen
und KI-Last gemeinsam prüfen. Kleine, mittlere und große Testlast sowie vorläufige Zielwerte stehen in [#99](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/99).
Geräte und Grenzwerte vor dem Versuch festhalten. Bei unzureichendem Ergebnis die Alternative vor Clientfreigabe prüfen.
[#118](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/118) ergänzt reproduzierbare Messungen von Laufzeit und Speicher. Mit echter KI erneut messen.

## Erste Partie

[#121](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/121) schlägt 20 × 16 Felder, 12–16 Einheiten, fünf Geländearten und ein Ziel für 10–15 Minuten vor.
Auswahl und Werte vor Umsetzung aus dem freigegebenen Profil ableiten. Die Mission bleibt als Testfall erhalten.
Keine zweite Engine, keine vereinfachten Schadensregeln. Hotseat dient zunächst der lokalen Abnahme.
Die KI darf unabhängig davon entstehen.

[#126](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/126) prüft pro Plattform Hotseat und Mensch–KI. In jeder Kombination Einheit auswählen, Reichweite prüfen,
bewegen, feuern, Schaden erklären, Phase wechseln, Ziel erreichen und neu starten. Sieg und Niederlage über
die Fälle abdecken. Seed, Befehle, Laufzeit und Bedienprobleme im Issue festhalten. Ein Mensch soll eine Partie
ohne Entwicklerhilfe abschließen können.

## Ausbau und Freigabe

Pro Regelwelle Daten, echte Tests, Bedienung und sichtbare Folgen gemeinsam prüfen. Client und Katalog dürfen
dafür schrittweise wachsen. In M5 ergänzen taktische Vergleiche mit vertauschten Seiten und festen Seeds die
Vertragstests. Browserziel bleibt Gering/Mittel ohne Training. Stärkere oder trainierte Profile separat bewerten.
Vor Veröffentlichung jede V2-Funktion ausdrücklich einordnen und offene Abweichungen dokumentieren.
Veröffentlichung und Serverbetrieb benötigen eigene Entscheidungen.
