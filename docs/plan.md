# Reihenfolge bis zum ersten spielbaren Kern

Stand: 2026-12-08. **Konsolidierter Plan zur Prüfung, keine pauschale Implementierungsfreigabe.**
Koordination und laufender Status: [Issue #4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4).
[work-packages.md](work-packages.md) definiert Abhängigkeiten/Schreibbereiche, nicht einen zweiten Aufgabentracker.

## Reihenfolge und Ausstiegskriterien

| Abschnitt | Inhalt | Ausstieg / Voraussetzung |
|---|---|---|
| PLAN-C2 | Architektur, Verträge und Arbeitsmodell konsolidieren | Dokumentations-PR; offene Nutzerentscheidungen und Entwurfsstatus sichtbar; keine SPEC-A-Dateien verändert |
| SPEC-A/B | Ist-Kandidaten für Kernregeln extrahieren, Profile unterscheiden, fachlich prüfen | Auftraggeber gibt den konkret gewählten Soll-Kern frei; TRN/OBJ zuerst, weitere Bereiche in kleinen Paketen |
| BOOT-0 | minimales Projekt-/Build-/CI-Gerüst, unabhängig vom UI-Toolkit | gesonderter Auftrag; versioniertes SDK/Pakete, Build und Tests auf Windows/Linux; wirksame Architektur-Negativprüfung |
| CONTRACT-1 | konkreter Baseline-Kandidat und Prüffälle jetzt; fachliche Codebaseline nach Ableitung des Soll-Kerns | [Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17); unabhängiges Review, fehlende SPEC-/Profilgrundlage und Auswahl aus contract-baseline.md klären; benannten Umfang/Commit freigeben |
| TEST-1 + RULES-1 | Fakes/Vertragstests und minimaler echter Regelkern | Konformität gegen dieselbe Baseline; Rules-Tests aus freigegebenem Soll, kein selbstbestätigender Fake |
| CONTENT-1 + RUNTIME-1 | Contentvalidierung und Session/Replay/lokaler Host | jeweilige Vertragstests; gefilterte Sicht und reproduzierbarer Start/Replay |
| STACK-1 + AI-1 | begrenzter Browsernachweis und kooperative regelbasierte KI | Technologieentscheidung vor produktiver Clientarbeit; UI bleibt bedienbar; Budgets/Abbruch/Informationsgrenze geprüft |
| CLIENT-1 / WALK-1 | minimaler Client und Integration | Mensch–KI und KI–KI, Replay, lokaler Standalonepfad und dokumentierter Wechseltest |
| Weitere Wellen | vereinbarter Browser-Editor, Katalog/Erweiterungen, Lokalisierung, ggf. trainierte KI | konkrete Featurefreigaben; Browser ohne Training und ohne Serverzwang |
| Server / allgemeine KI-Plattform | getrennte spätere Vorhaben | eigene Folgenabschätzung/Freigabe; keine Voraussetzung des ersten Kerns |

BOOT-0 kann nach eigener Freigabe parallel zur weiteren Spezifikation laufen. Es finalisiert keine fachlichen Typen.
CONTRACT-1 folgt fachlicher Prüfung; STACK-1 folgt der Vertragsbaseline und geht produktiver Clientarbeit voraus.
B-5 (Spec zuerst) ist bislang nur überliefert; B-11 (Verträge vor Technologie-PoC) ist belegt. Die kombinierte Reihenfolge
ist eine begründete Empfehlung, nicht durch Dokumentenkonsolidierung neu als Nutzerbeschluss bestätigt.

## Minimaler Soll-Kern vor CONTRACT-1

TRN, OBJ, MOV, grundlegendes TER/LOS, FIR/DMG, minimale UNT/WPN und expliziter Profilumfang.
VIS/Erinnerung und Simulationsannahmen müssen soweit geklärt sein, wie sie Command/Event/PlayerView betreffen.
Erweiterte Sichtregeln dürfen später folgen, aber eine versteckte Informationsannahme darf keine Vertragsbaseline tragen.
Ein für den ersten Kern vereinfachtes Profil braucht fachliche Freigabe; keine stillschweigende Kürzung des Altregelwerks.

Der [CONTRACT-1-Kandidat](contract-baseline.md) macht die Auswahl konkret: Empfehlungen zum ersten Kern, getrennte
technische Festlegungen und CT-/FT-Prüffälle. Die Ausarbeitung ist durch B-16 beauftragt. Der aktuelle Stand enthält noch
keine freigegebenen FIR/DMG-/UNT-/WPN-/Profilmodelle; produktive C#-Verträge oder Fake-Konsumenten dürfen diese Lücken
nicht durch spekulative Typen/JSON-Payloads verdecken. Source-/Baselinestatus im zugehörigen Issue festhalten.

## BOOT-0: begrenztes Build-/Testgerüst

Konkreter Umfang, Toolchain-Vorschlag, Prüfungen und Freigabe:
[Issue #10](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/10).
Claude bearbeitet parallel [SPEC-B / Issue #9](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/9).
Die konkrete BOOT-0-Freigabe vom 08.12.2026 ist dort protokolliert. Standardbefehle und Voraussetzungen stehen
in der [README](../README.md#build-und-tests); Prüfresultate und Review bleiben im Issue/PR.

Ziel: kleines baubares Gerüst, kein Produktspiel. Wurzelkonfiguration (Solution, SDK-Pin/Roll-forward, Build-/Paketdateien,
Editor-/Zeilenenden-/Ignore-Regeln), minimale Contracts-Projektdatei, Architekturprüfungen und CI. Keine vorgezogenen
Command/Event-/Definitionsmodelle, kein Avalonia-Projekt, kein Tdc.Ai.*, kein Server und kein eigenes Build-Framework.

Abnahmekriterien (Details im Issue):

- Nutzerfreigabe von Umfang/Schreibpfaden, unabhängiger Reviewer und vertrauenswürdige Quelle der CI-Umfangsprüfung.
- Reproduzierbares SDK-/Paketsetup; Lockdateien erzeugen und versionieren, anschließend Locked Mode prüfen.
- Ausführbare Standardbefehle für Restore, Build und Tests; keine fiktiven Hilfswerkzeuge.
- Windows- und Linux-Prüfungen; Browser-/WASM-Workloads erst im passenden Stackauftrag.
- Genaues Verfahren für noch nicht vorhandene Module: Regeln als Tabelle erfassen, vorhandene Projekte prüfen;
  fehlende Produktprojekte nicht bloß zum Testen als Leerprojekte erzeugen.
- Aussagekräftiger Negativnachweis: absichtlich verbotene Abhängigkeit löst den Check aus; absichtliche Verletzung
  nicht in den Zielbranch übernehmen.
- GitHub-Vorlagen/Workflow/CODEOWNERS sind Dateien; Branchschutz und Repository-Einstellungen bleiben eigener Auftrag.

Eine globale Freigabe der bisherigen Planung oder sofortiger Merge nach main ist keine künstliche Voraussetzung für
Dokumentationsarbeit. Vor Produktimplementierung müssen die tatsächlich benötigten fachlichen/architektonischen
Entscheidungen und der konkrete Auftrag freigegeben sein.

## Wirkung und Alternativen

Dieser Ablauf reduziert gleichzeitig offene Schnittstellen und gemeinsame Schreibdateien. Er nimmt gegenüber Claudes
Welle 0 die frühe allgemeine KI-/Trainingsplattform aus dem kritischen Pfad. Das ist eine Empfehlung zur Priorisierung,
keine Verwerfung späterer Wiederverwendbarkeit. Alternative: viele Module/Frameworkteile sofort entwickeln; höheres
Migrations-/Integrationsrisiko vor dem ersten Spiel. Klein anfangen bedeutet zunächst weniger gleichzeitige Arbeit.

Prüfnachweise liegen im jeweiligen Issue/PR. PLAN-C2 liefert Dokumentationsprüfung, keine vorweggenommenen Build-,
Browser-, KI- oder Spieltests.
