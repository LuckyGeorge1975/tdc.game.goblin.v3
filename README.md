# G.O.B.L.I.N. – Neuaufbau

Planung für ein Taktikspiel auf Hexkarte mit eigenständigem Regelkern, KI, Client und späterem Server.
Browser-Standalone mit Mensch–KI, KI–KI und Level-Editor bleibt Ziel; Training gehört nicht in den Browser.

**Stand: Planung / Regelspezifikation. Architektur und Verträge sind Entwürfe; noch keine spielbare .NET-Implementierung.**

- Einstieg für Agenten: [AGENTS.md](AGENTS.md).
- [Entscheidungen](docs/decisions.md), [Architektur](docs/architecture.md), [Verträge](docs/contracts.md).
- [Arbeitsmodell](docs/working-model.md), [Reihenfolge](docs/plan.md), [Arbeitspakete](docs/work-packages.md).
- [Regelspezifikation und Prüfverfahren](docs/spec/README.md).
- Vorliegende Ist-Kandidaten: [Züge/Phasen](docs/spec/trn.md), [Ziele/Sieg](docs/spec/obj.md); keine Soll-Freigabe.
- [Koordination / PLAN-C2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4),
  [SPEC-A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/5),
  [Claude-Auftrag SPEC-B](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/9),
  [Codex-Auftrag BOOT-0](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/10).

Aufgaben und Übergaben werden in GitHub Issues/PRs geführt. **Kein Beads.**
Das [Originalrepository](https://github.com/LuckyGeorge1975/tdc.game.goblin) bleibt ausschließlich lesende Referenz.
Historische Diskussion unter `planning/` bleibt erhalten; maßgeblich sind der aktuelle Auftrag und die oben verlinkten Dokumente.

Build-Anleitung folgt mit dem gesondert freizugebenden Paket BOOT-0. Dieser Planungsstand setzt keine lokale
Build-Umgebung voraus. Änderungen werden als PR geprüft; diese README ist keine Implementierungsfreigabe.
