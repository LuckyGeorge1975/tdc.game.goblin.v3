# Architektur

Stand: 2026-12-07 (finale Planung, zur Freigabe). Unsicherheiten ⚠U-n: `decisions.md`. Schnittstellen: `contracts.md`.

## Leitprinzipien

1. **Modularer Monolith, Contract-first.** Eigenständig baubare und testbare Module; Kopplung nur über `Goblin.Contracts`.
2. **Regelkern ist die einzige Instanz der Spielregeln.** Weder KI noch UI implementieren Regeln nach.
3. **Autoritativer Host, auch lokal.** Der Client kennt nur `IGameSession`. Standalone ist ein eingebetteter Host, der
   spätere Server derselbe Runtime hinter dem Netzwerk.
4. **Informationsgrenze:** KI und Clients sehen nur die `PlayerView` ihres Sitzes.
5. **Determinismus:** gleiche Startdaten, Seed und Befehle ergeben dieselbe Partie; Zeit und Zufall von außen kommen nie in
   den Regelkern.
6. **Trennung:** Logik (C#), UI (XAML), UI-Templates (XAML), Game-Templates und Content (JSON), Assets, Lokalisierung. Eine
   neue Mission oder Einheit (mit vorhandenen Fähigkeiten) entsteht ohne C#-Änderung.
7. **Browser-Tauglichkeit als Randbedingung:** Alles außer Training und Server muss im Browser laufen können (B-2).
   ⚠U-1, ⚠U-2

## Modulabhängigkeiten

```
Contracts ◄── Rules
    ▲ ◄────── Ai        (nie Rules)
    ▲ ◄────── Content
    ▲ ◄────── Runtime   (Rules nur als Interface)
    ▲ ◄────── Testing
    ▲ ◄────── Client.Core ◄── Client.App ◄── Client.Desktop / Client.Browser (Köpfe)
                                                 ▲
Host.Standalone (Runtime+Rules+Ai+Content) ──────┘
später: Host.Server, Transport (RemoteSession)
```

Die verbindliche Referenztabelle und ihre Architekturtests stehen in `contracts.md`, Abschnitt 1.

## Standalone, Server, Multiplayer

| Betrieb | Host | Session | Bemerkung |
|---|---|---|---|
| Browser/Desktop Mensch–KI, KI–KI | `Host.Standalone` im selben Prozess | `LocalSession` | KI bis „Mittel“, Trainiert nur bei Freigabe |
| Editor | im Client, nutzt `Content`-Validatoren | – | Level gelten als nicht vertrauenswürdig |
| Live-Multiplayer (später) | `Host.Server` | `RemoteSession` (SignalR o. Ä.) | Zeit pro Spielerrunde, serverautoritative Uhr; braucht dauerhaft laufenden Server (Betrieb, Sicherheit, Kosten offen) |

Der Server wird **nur vorbereitet, nicht entwickelt** (B-3). Ein Loopback-Test sichert, dass lokaler und entfernter Pfad dieselbe
Semantik haben.

## Zielstruktur des Repositories

Ordner und Projekte werden erst angelegt, wenn ihr erster freigegebener Auftrag sie braucht. Die Regeln stehen jedoch von
Anfang an in den Architekturtests.

```
/
├─ AGENTS.md                  normative Projektregeln für alle Agenten
├─ CLAUDE.md                  importiert AGENTS.md
├─ Goblin.slnx  global.json  Directory.Build.props  Directory.Packages.props  .editorconfig  .gitattributes  .gitignore
├─ src/
│  ├─ Goblin.Contracts/       Goblin.Rules/    Goblin.Ai/    Goblin.Content/
│  ├─ Goblin.Runtime/         Goblin.Testing/
│  ├─ Goblin.Host.Standalone/ (später Goblin.Host.Server/, Goblin.Transport/)
│  └─ Goblin.Client.Core/  Goblin.Client.App/  Goblin.Client.Desktop/  Goblin.Client.Browser/
├─ tests/                     spiegelt src/ 1:1, plus Goblin.Architecture.Tests, Goblin.Integration.Tests
├─ tools/                     erst bei Bedarf: ContentBuild, Training, ggf. Aufgabenläufer (nicht ausgeliefert)
├─ content/                   nur Daten, kein Code
│  ├─ schemas/  rules/  levels/  ai/  presentation/  l10n/
├─ docs/                      architecture.md, contracts.md, decisions.md, working-model.md, plan.md, spec/
└─ artifacts/                 gitignored: Build, Testberichte, Screenshots
```

**Content-Trennung:** `content/rules` kennt keine Grafiken, Texte oder Pfade. `presentation` und `l10n` verweisen per Id auf
Regeldaten. Texte stehen nur in `l10n` (keine hartcodierten Nutzertexte im Code; technische Strings sind erlaubt).
Lokalisierung zunächst JSON (de, en, es, fr wie im Altrepo). ⚠U-14 zu Assets/LFS.

## Dokumentation und Artefakte

- Docs beschreiben nur den aktuellen Zustand. Verworfenes steht in `decisions.md`, Historie im Git-Verlauf.
- Generiert werden: Einheiten-/Waffen-/Geländetabellen (aus `content/rules`), API-Referenz, Abhängigkeitsgraph.
  Handgeschrieben bleiben Regelsemantik (`spec/`), Architekturbegründungen und Modul-READMEs (Zweck, öffentliche API,
  Invarianten, Teststart).
- **Nicht ins Repo:** Berichte, Screenshots, Handoff-Dateien, Build- und Testausgaben, Trainingsläufe. Belege stehen im
  Issue/PR; Testberichte sind CI-Artefakte mit kurzer Aufbewahrung. Ausnahme: kleine, freigegebene UI-Snapshot-Baselines.
- Kein Changelog von Hand: Release-Notizen entstehen aus PR-Titeln.
