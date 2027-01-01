# Architektur

Die freigegebene Baseline `goblin.contracts.v1` ist in [#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56) am Stand `8ac297cb` belegt. [#62](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/62) liefert die C#-Verträge.

Schnittstellendetails: [contracts.md](contracts.md). Reihenfolge: [plan.md](plan.md).

## Leitprinzipien

1. Modularer Monolith: getrennt testbare Regeln, KI, Content, Runtime und Client; fachliche Kopplung über Contracts.
2. Der Regelkern ist die einzige Implementierung der Spielregeln. KI, Editor und UI implementieren sie nicht erneut.
3. Ein autoritativer Host führt die Partie, auch lokal im Browser. Der Client kennt die logische Session-Schnittstelle.
4. Client und KI erhalten nur die erlaubte Spielersicht. Sichtbasierte Simulation bekommt keinen autoritativen Zustand.
5. Gleiche vollständige Startdaten, Regelversion, Seed und Befehle sollen dieselbe Partie ergeben. Zeitmessung und
   äußere Effekte gehören in die Runtime, nicht in den Regelkern.
6. Logik (C#), UI/UI-Templates (vorzugsweise XAML), Game-Templates/Content (Daten), Assets und Lokalisierung bleiben getrennt.
7. Browserfähigkeit gilt für den vereinbarten Browserumfang, nicht für jedes Entwicklungswerkzeug oder jede KI-Stärkestufe.
   Stack- und Performance-Nachweise fehlen; Avalonia und .NET-10-Ausgestaltung bleiben V-2/BOOT-0/STACK-1.

## Modulgrenzen und Komposition

`Goblin.Contracts` fasst zunächst Vokabular und Schnittstellen zusammen. Eine zusätzliche Domain-Assembly wird aktuell
nicht benötigt. Der Vorschlag eines opaken Zustands schützt den regulären API-Zugang; er ist keine Sicherheitsgrenze
gegen beliebigen Code im selben Prozess. Repräsentation und Fakebarkeit stehen in `contracts.md`.

```text
Contracts <- Rules / Ai / Content / Runtime / Testing / Client.Core
Client.Core <- Client.App
Host.Standalone -> Runtime + Rules + Ai + Content
Client.Desktop / Client.Browser -> Client.App + Host.Standalone
später: Host.Server -> Runtime + Rules + Ai + Content
        Transport -> Contracts (RemoteSession)
```

Die genaue Tabelle direkter Projektreferenzen steht ausschließlich in `contracts.md`, Abschnitt 1. Composition Roots
dürfen konkrete Implementierungen verdrahten; ViewModels und Runtime arbeiten über Interfaces. Kein Infrastructure-Sammelmodul.
Jedes Projekt entsteht erst mit seinem ersten freigegebenen Auftrag. Die Architekturtests prüfen zulässige Projektreferenzen anhand der Vertragstabelle.

## Produktumfang nach Betrieb

| Betrieb | Host / Session | Umfang und Grenze |
|---|---|---|
| Browser-Standalone | eingebetteter Host / lokale Session | Mensch–KI und KI–KI; regelbasiert bis Mittel; Trainiert nur bei nachgewiesenen Ressourcen; Level-Editor; kein Training |
| Desktop-Standalone | derselbe Host / lokale Session | dieselbe Regellogik; keine aus der Browsergrenze abgeleitete Mittel-Beschränkung; konkrete Profile und Erweiterungen gesondert freigeben |
| Editor | Client plus Content-Validierung | bearbeitet Missionsdefinitionen, keinen laufenden Partiezustand; dieselben Schemas/Validatoren wie das Spiel |
| Live-Multiplayer später | Server / RemoteSession | rundenbasiert in laufender Sitzung; autoritative Uhr; Betrieb, Authentifizierung und Persistenz nicht Teil des ersten Kerns |
| Training / Massensimulation | separate Offline-Werkzeuge | nicht im Browserprodukt; erst nach gesonderter Bewertung und Freigabe |

Lokaler und entfernter Pfad sollen dieselbe Session-Semantik erfüllen. Ein späterer Loopback-/Serialisierungstest belegt
das für eine konkrete Baseline; die bloße Existenz eines Interfaces ist kein Nachweis. Pages/itch.io müssen den
Standaloneumfang ohne dauerhaften Server tragen. Ein Multiplayer-Server ist ein separater Betriebsbedarf.

## Gemeinsame Verträge vor paralleler Umsetzung

Regelspezifikationskern -> fachliche Prüfung -> Vertragsentwurf -> Review und Nutzerfreigabe der Baseline ->
Fakes/Vertragstests und ausdrücklich zugewiesene Implementierungen. Fakes implementieren eine freigegebene Baseline und
geben sie nicht selbst frei. Details und Zustände der Baseline: `contracts.md`, Abschnitt 0.

Für IDs, Koordinaten und Hostprotokolle gilt der in #56 freigegebene Umfang. Definitionen, Befehle, Ereignisse, Sicht,
Simulationsannahmen und regelwirksame Policies werden nicht als spezifikationsunabhängig eingefroren.

## KI und spätere Wiederverwendbarkeit

Im ersten Kern steht `Goblin.Ai` mit einer kooperativen regelbasierten Baseline hinter dem vereinbarten Agenten- und
Simulatorvertrag. Das legt keinen konkreten Suchalgorithmus fest. Profile sind Zusammensetzungen aus Strategien in Daten.
Ein regelbasierter Teacher ist nicht ohne Evaluation als Trainingsgrundlage geeignet.

Die allgemeine Plattform `Tdc.Ai.*`, MCTS, eigene Experience-/Modellformate und eigene Netzinferenz aus
[ai-platform.md](ai-platform.md) sind **gesonderte Vorschläge**, keine Abhängigkeiten des ersten Kerns.
Empfehlung aus Issue #4: nach der vollst?ndigen Integration in M5 (WALK-1, #102) erneut bewerten. Eine frühere Priorisierung braucht einen gesonderten Auftrag;
Wiederverwendbarkeit wird damit nicht als Produktziel verworfen.

## Zielstruktur und Dokumentation

Zukünftige Produktbereiche: `src/`, zugehörige `tests/`, Daten unter `content/{schemas,rules,levels,ai,presentation,l10n}`,
Offline-Werkzeuge unter `tools/`. Keine leeren Projekte/Serverordner vorab. Ausgaben später nach `artifacts/` (gitignored).

`content/rules` enthält regelwirksame Werte und IDs, keine Grafiken oder lokalen Pfade. Präsentation/Lokalisierung
verweisen per ID auf diese Daten. Einheiten mit vorhandenen Fähigkeiten und Missionen sollen ohne C#-Änderung entstehen.
Offene Asset-/Formatfragen werden vor dem zugehörigen Content-Auftrag geklärt, nicht durch PLAN-C2 entschieden.

Aktuelle Spezifikation, Architektur und Begründungen bleiben im Repo; Aufgabenstatus und Prüfresultate im Issue/PR.
Generierbare Tabellen/API-Referenzen/Abhängigkeitsgraphen später aus ihren Quellen erzeugen. Berichte, Screenshots,
Trainingsläufe und Buildausgaben gehören nicht dauerhaft ins Repo. Kleine freigegebene Testfixtures sind zulässig.
`planning/` bleibt historische Quelle; keine Löschung oder Historienumschreibung in diesem Auftrag.
