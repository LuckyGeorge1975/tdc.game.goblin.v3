# G.O.B.L.I.N. – Neuaufbau

Planung für ein Taktikspiel auf Hexkarte mit eigenständigem Regelkern, KI, Client und späterem Server.
Browser-Standalone mit Mensch–KI, KI–KI und Level-Editor bleibt Ziel; Training gehört nicht in den Browser.

**Stand: Regelspezifikation und BOOT-0-Baugerüst. Architektur und Verträge sind Entwürfe; noch keine spielbare .NET-Implementierung.**

- Einstieg für Agenten: [AGENTS.md](AGENTS.md).
- [Entscheidungen](docs/decisions.md), [Architektur](docs/architecture.md), [Verträge](docs/contracts.md).
- [CONTRACT-1: Baseline-Kandidat und fachliche Auswahl](docs/contract-baseline.md) mit konkreten erwarteten Prüffällen;
  keine bereits freigegebene API-/Regelbaseline.
- [Arbeitsmodell](docs/working-model.md), [Reihenfolge](docs/plan.md), [Arbeitspakete](docs/work-packages.md).
- [Regelspezifikation und Prüfverfahren](docs/spec/README.md).
- Vorliegende Ist-Kandidaten: [Züge/Phasen](docs/spec/trn.md), [Ziele/Sieg](docs/spec/obj.md); keine Soll-Freigabe.
- [Koordination / PLAN-C2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4),
  [SPEC-A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/5),
  [Claude-Auftrag SPEC-B](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/9),
  [Claude-Auftrag SPEC-C](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/15),
  [BOOT-0](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/10),
  [Codex-Auftrag CONTRACT-1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17).

Aufgaben und Übergaben werden in GitHub Issues/PRs geführt. **Kein Beads.**
Das [Originalrepository](https://github.com/LuckyGeorge1975/tdc.game.goblin) bleibt ausschließlich lesende Referenz.
Historische Diskussion unter `planning/` bleibt erhalten; maßgeblich sind der aktuelle Auftrag und die oben verlinkten Dokumente.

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
[Directory.Packages.props](Directory.Packages.props); die beiden versionierten Lockdateien binden auch transitive Pakete.
Eine beabsichtigte Paketänderung erfordert Review, aktualisierte Lockdateien (`dotnet restore Goblin.slnx --force-evaluate`)
und anschließend wieder Locked-Restore, Build und Tests. Lockdateien nicht zur Umgehung eines Restorefehlers entfernen.

Die Solution enthält genau zwei Projekte: eine noch typfreie `Goblin.Contracts`-Assembly und Architekturtests mit xUnit
über VSTest. Die Tests lesen die Referenztabelle aus `docs/contracts.md`, prüfen vorhandene Produktprojekte sowie ihre
von MSBuild ausgewerteten direkten Projektreferenzen für Debug/Release und lehnen unbekannte Projekte ab. Erlaubte und
verbotene XML-Fixtures prüfen dieselbe Policy. Das prüft keine Spielregeln, Paketgrenzen, äußeren Effekte oder Laufzeit-APIs.

[Verify](.github/workflows/verify.yml) läuft bei jedem Push/PR auf Windows und Linux ohne wiederverwendeten Paketcache.
Zusätzlich zum normalen Testlauf verlangt CI ausgeführte Tests und prüft in einer isolierten Kopie absichtlich verbotene
Projektreferenzen sowie manipulierte Lockdaten. Nach Entfernen der Manipulationen müssen Restore und Tests wieder grün sein.
Ergebnisse/Nachweise und unabhängiges Review stehen in [Issue #10](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/10)
und dessen PR; die Existenz der Workflowdatei allein ist kein bestandener Nachweis.

`bin/`, `obj/`, Testergebnisse und `artifacts/` sind ignorierte Ausgaben. Ein grüner Build ersetzt weder fachliche
Soll-/Vertragsfreigabe noch einen tatsächlichen Rechner-/Agentenwechseltest. UI/WASM-Workloads folgen erst im Stackauftrag.
Änderungen werden als PR geprüft; keine direkte Änderung an `main` und keine Repo-Einstellungsänderung durch BOOT-0.
