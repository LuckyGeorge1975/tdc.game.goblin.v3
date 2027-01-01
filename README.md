# G.O.B.L.I.N. – Taktik auf Hexfeldern

Der .NET-Neuaufbau hat M0 und M1 erreicht. Der Regelkern kann eine Partie anlegen und Aktivierungen und Phasen wechseln.
Für die erste spielbare Partie fehlen noch Teile der Regeln, die lokale Session und der Client.

- [Roadmap](docs/plan.md), [Arbeitspakete](docs/work-packages.md) und [Agentenprompts](docs/agent-prompts.md) beschreiben die Abnahmen.
- [#4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4) und das [Projektboard](https://github.com/users/LuckyGeorge1975/projects/4) zeigen Stand, Abhängigkeiten und Zuständigkeiten.
- M2 ([#113](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/113)) prüft früh den Browser und den Grundkampf. M3 ([#114](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/114)) verbindet echte Regeln und Oberfläche in einer Mission.
- [Entscheidungen](docs/decisions.md), [Regelspezifikation](docs/spec/README.md), [Architektur](docs/architecture.md) und [Verträge](docs/contracts.md) begründen das Verhalten.
- Vor Änderungen [AGENTS.md](AGENTS.md) und den konkreten Auftrag lesen. Das [Original](https://github.com/LuckyGeorge1975/tdc.game.goblin) dient als lesende Referenz.

Die freigegebene Baseline `goblin.contracts.v1` ist in [#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56) am Stand `8ac297cb` belegt. [#62](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/62) liefert die C#-Verträge.

## Build und Tests

Voraussetzung ist das in [global.json](global.json) exakt gepinnte **.NET SDK 10.0.404** mit dem zugehörigen Runtime-Paket.
Andere installierte SDKs werden nicht automatisch gewählt (`rollForward: disable`, keine Vorabversionen).
SDK und NuGet-Pakete brauchen beim ersten Einrichten Netzwerkzugriff; danach dürfen lokale Caches verwendet werden.

Das SDK über die [offiziellen .NET-Downloads](https://dotnet.microsoft.com/download/dotnet/10.0) installieren oder ein
offizielles SDK-Archiv in ein eigenes Arbeitsverzeichnis entpacken. Beim Archiv die SHA-512-Prüfsumme gegen die
[Release-Metadaten](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json) prüfen und nur für die
aktuelle Shell `DOTNET_ROOT` sowie `PATH` auf dieses Verzeichnis setzen. Keine persönlichen Pfade ins Repo übernehmen.
Vor dem ersten SDK-Start kann `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` die für dieses Gerüst unnötige
ASP.NET-Entwicklungszertifikat-Erzeugung verhindern. `dotnet --version` muss im Repo-Root `10.0.404` liefern.

Unter Windows (PowerShell) und Linux (Shell) im Repo-Root dieselben Befehle ausführen:

```sh
dotnet restore Goblin.slnx --locked-mode
dotnet build Goblin.slnx --no-restore --configuration Release
dotnet test Goblin.slnx --no-build --no-restore --configuration Release
```

[NuGet.Config](NuGet.Config) beschränkt die Paketquelle auf nuget.org. Direkte Versionen stehen zentral in
[Directory.Packages.props](Directory.Packages.props); die versionierten Lockdateien binden auch transitive Pakete.
Eine beabsichtigte Paketänderung erfordert Review, aktualisierte Lockdateien (`dotnet restore Goblin.slnx --force-evaluate`)
und anschließend wieder Locked-Restore, Build und Tests. Lockdateien nicht zur Umgehung eines Restorefehlers entfernen.

Die Solution umfasst Contracts, Content, Rules und Testing sowie zugehörige Tests. Die Architekturtests lesen die
Referenztabelle aus `docs/contracts.md` und prüfen die ausgewerteten Projektverweise. Regeltests prüfen unter
anderem Zufallsfolgen, Geometrie, Startvalidierung und Phasenwechsel.

[Verify](.github/workflows/verify.yml) startet für Pull Requests, Pushes auf `main` und manuell. Pushes auf Aufgabenbranches
starten keinen zusätzlichen Lauf; neue PR-Stände ersetzen noch laufende ältere PR-Prüfungen. Ein günstiger Job ermittelt
den Prüfumfang aus dem Git-Diff; das abschließende Gate `Verify` bestätigt alle ausgewählten Prüfungen.

- Nur Markdown unter `docs/` und `planning/` sowie `AGENTS.md`, `CLAUDE.md` und `README.md`: kein .NET-Lauf.
  **Ausnahme:** `docs/contracts.md` bleibt als Quelle der Architekturtests prüfrelevant.
- Alle übrigen, auch neue/unbekannte Pfade: Locked-Restore, Build und Tests auf Windows und Linux ohne wiederverwendeten
  Paketcache. CI verlangt tatsächlich ausgeführte Tests. Gelöschte Dateien und beide Seiten einer Umbenennung zählen mit.
- Infrastrukturänderungen (CI, Architekturtests, SDK/NuGet-Konfiguration, Projekt-/Solution-/MSBuild-/Lockdateien,
  Buildskripte/-verzeichnisse und `docs/contracts.md`) sowie jeder manuelle Start: zusätzlich isolierte Negativproben
  gegen verbotene Projektreferenzen und manipulierte Lockdaten. Danach müssen Restore und Tests wieder grün sein.

Copilot-Reviews werden ausschließlich manuell für einen prüfbereiten Stand angefordert; Korrekturen bündeln und erneute
Reviews nach Risiko wählen. Unabhängiges Review bleibt erforderlich, Copilot ist ein optionaler zusätzlicher Reviewer.
Automatische Copilot-Anforderungen in Rulesets und persönlichen Copilot-Einstellungen bleiben ausgeschaltet.
Auftrag und Einstellungsnachweis: [CI-1 / Issue #26](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/26).
Ergebnisse/Nachweise und unabhängiges Review stehen in [Issue #10](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/10)
und dessen PR; die Existenz der Workflowdatei allein ist kein bestandener Nachweis.

`bin/`, `obj/`, Testergebnisse und `artifacts/` sind ignorierte Ausgaben. Ein grüner Build ersetzt weder fachliche
Soll-/Vertragsfreigabe noch einen tatsächlichen Rechner-/Agentenwechseltest. UI/WASM-Workloads folgen erst im Stackauftrag.
Änderungen werden als PR geprüft; keine direkte Änderung an `main` und keine Repo-Einstellungsänderung durch BOOT-0.
