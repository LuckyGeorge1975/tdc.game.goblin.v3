# Arbeitspakete und Abhängigkeiten

Stand: 2026-12-08. PLAN-C2. **Paketplan zur Prüfung; keine pauschale Featurefreigabe.**
Laufende Statusmeldungen/Commits/Freigaben stehen ausschließlich in den zugehörigen GitHub Issues/PRs.
Die folgenden Rollen-/Wellenzuordnungen sind die vorgeschlagene Aufteilung; aktuelle Nutzeraufträge bleiben maßgeblich.
Koordination: [Issue #4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4).

## Start und Arbeitsgrenzen

Codex führt Architektur, Contracts und Integration. Claude bearbeitet direkt übergebene, kleine Pakete.
Zunächst höchstens zwei schreibende Aufgaben, je eine pro Agent; disjunkte Dateien, kein automatisches Besetzen aller Rollen.
Andere-Anbieter-Review ist der Regelfall. Rollen dürfen später mit dokumentierter Übergabe getauscht werden.

Die jeweilige Parallelwelle wird in den Issues beauftragt; die abgeschlossene PLAN-C2-/SPEC-A-Aufteilung erteilt keine neuen Schreibrechte.
Ein Fake allein erteilt keine Startberechtigung. Entwurf -> freigegebene Baseline -> Testimplementierung/Konsumenten
gemäß [contracts.md](contracts.md), Abschnitt 0. Vorab-Typen ohne geklärte Fachabhängigkeiten nicht produktiv einfrieren.

## Pakete

| ID | Bearbeitung / Review | Schreibbereich und Ergebnis | Braucht / Abnahme |
|---|---|---|---|
| PLAN-C2 | Codex / Claude | AGENTS.md, README.md, docs/architecture.md, contracts.md, working-model.md, decisions.md, plan.md, work-packages.md; Statushinweis in ai-platform.md und historischem planning/README.md | aktueller Dokumentationsauftrag; konsistenter PR, Links/Diff geprüft, keine Produkt-/SPEC-A-Änderung |
| SPEC-A | Claude / Codex | **nur docs/spec/trn.md und docs/spec/obj.md**: belegte Ist-Kandidaten, Profile, offene Sollfragen | [Issue #5](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/5); keine Buch-/Sollfreigabe behaupten |
| SPEC-B | Claude / Codex | zunächst docs/spec/mov.md, ter.md, los.md; weitere FIR/DMG/UNT/WPN/Profile in getrennten Folgeaufträgen | Review von SPEC-A; pro Folgeauftrag genaue Dateien und eigener ID-Bereich; Auftraggeber prüft/freigibt Soll |
| BOOT-0 | Codex / Claude oder Copilot (Abweichung vom Regelfall im Review ausweisen) | Root-/Build-/CI-Dateien und genau zwei Projekte gemäß [Issue #10](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/10); Standardbefehle in README | Nutzerfreigabe vom 08.12.2026 im Issue; keine fachlichen Typen vorziehen; Windows/Linux- und Negativnachweise; parallel zu SPEC-B / Issue #9 |
| CONTRACT-1 | Codex / Claude oder Copilot | docs/contracts.md und contract-baseline.md samt in [Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17) benanntem Einstieg/Register; src/Goblin.Contracts/** nach fachlicher Ableitung | Ausarbeitung jetzt beauftragt (B-16); Code-/Baseline-Freeze benötigt geprüfte SPEC-C-/UNT-/WPN-/Profilgrundlage, fachliche Auswahl, unabhängiges Review und benannten Umfang/Commit |
| TEST-1 | Claude / Codex | src/Goblin.Testing/**, tests/Goblin.Testing.Tests/**; Integrationsdateien nur einzeln zugewiesen | freigegebene Baseline CONTRACT-1; skriptgesteuerte Fakes + abstrakte Tests, keine zweite Regellogik |
| RULES-1 | Codex / Claude | src/Goblin.Rules/**, tests/Goblin.Rules.Tests/** | dieselbe Baseline und freigegebene Kernregeln; echte Regel-/RNG-/Projektions-/Simulationstests; mit TEST-1 integrieren |
| CONTENT-1 | Claude / Codex | src/Goblin.Content/**, tests/Goblin.Content.Tests/**, content/schemas/**, konkret benannte Level-/Regeldaten | erforderliche Testbaseline; Validierung von IDs/Versionen/Limits und Startsnapshot |
| RUNTIME-1 | Codex / Claude | src/Goblin.Runtime/**, tests/Goblin.Runtime.Tests/**, src/Goblin.Host.Standalone/** plus zugehörige Tests | erforderliche Testbaseline; Session/Cursor/Idempotenz/Replay; Uhr-/Fallbackpolicies vorher klären |
| STACK-1 | Codex / Claude | isolierter, zeitbegrenzter Versuchsbranch; keine permanente zweite Produktimplementierung | Vertragsbaseline, freigegebener Messauftrag; Browserstart/Größe/Rendering/Bedienbarkeit/Deployment prüfen; Werte ins Issue |
| AI-1 | Claude / Codex | src/Goblin.Ai/**, tests/Goblin.Ai.Tests/**, content/ai/** | freigegebene Regeln, Simulator- und Agentenbaseline; kooperative regelbasierte KI, Profile/Fallback/Budgets prüfen |
| CLIENT-1 | Codex / Claude | konkret benannte Client.Core/App/Plattformköpfe samt Tests, content/presentation/** | positive Stackentscheidung und zugehörige Featurefreigabe; ViewModels nur gegen Session |
| WALK-1 | Codex integriert / Claude prüft | einzeln zugewiesene Integrations-/End-to-End-Testdateien | Mensch–KI und KI–KI, identische Regeln lokal, Replay und Wechseltest; verbleibende Grenzen dokumentiert |
| AI-PLATFORM / TRAINING | noch nicht zugewiesen | gesondert festzulegender Bereich | Empfehlung: nach WALK-1 neu bewerten; keine Voraussetzung von BOOT-0/CONTRACT-1/AI-1 |

`content/rules/**` gehört im ersten Kern zum konkret benannten CONTENT-Auftrag; Rules liefert fachliche Anforderungen
und Tests, schreibt diese Daten in der Parallelwelle nicht zugleich. Ausnahme nur als ausdrücklich disjunkt benannte
Dateien. Solution/Paketversionen/Contracts integriert Codex. `tools/**` ist ohne konkreten Auftrag niemandes Schreibbereich.

## Sinnvolle Parallelwellen

1. **PLAN-C2 + SPEC-A:** Dokumentenkonsolidierung versus TRN/OBJ-Extraktion. Keine gemeinsame Datei.
2. **BOOT-0 + SPEC-B:** nach gesonderter BOOT-Freigabe; Infrastruktur versus weitere Fachentwürfe.
3. **CONTRACT-1:** Codex konkretisiert Entwurf/Entscheidungsvorlage parallel zu Claudes disjunkten SPEC-Dateien;
   fachlicher Synchronisationspunkt vor produktiver API-Baseline. Claude/Copilot reviewt. Keine parallelen Fachtyp-Forks.
4. **TEST-1 + RULES-1:** nach Baselinefreigabe; Fakes/abstrakte Vertragstests versus echter Kern mit eigenen Tests.
   Gemeinsame Testintegration danach; weitere Konsumenten erst mit ihrer benötigten Testbaseline.
5. **CONTENT-1 + RUNTIME-1:** nach Konsolidierung der vorigen Welle; konkrete Daten-/Codegrenzen wie oben.
6. **STACK-1 + AI-1:** wenn benötigte Baselines/Simulator verfügbar; Messbranch versus regelbasierte KI.
7. **CLIENT-1 / WALK-1:** Codex integriert, Claude prüft vereinbarte Fälle; keine konkurrierenden Änderungen gleicher Tests.

In jeder Welle darf genau der explizite Auftrag starten, dessen Voraussetzungen erfüllt/freigegeben sind.
„Ein anderer Agent ist beschäftigt“ ist weder Freigabe noch Grund, einen unbekannten Scope zu übernehmen.

## Schnittstellenkatalog

Hier stehen Zuständigkeiten und Abhängigkeiten; die Semantik steht ausschließlich in `contracts.md`.
Alle Einträge sind aktuell Entwurf. Keine bereits bestandenen Tests oder Freeze-Zustände behaupten.

| ID | Inhalt | Schreiber / Implementierung | Konsumenten |
|---|---|---|---|
| IF-01 | IDs, Koordinaten, Definitionen, Profile, Startdaten | Codex / Contracts; fachlicher Inhalt aus SPEC | alle; keine vorgezogene fachliche Baseline |
| IF-02 | Command, Ereignisse, PlayerView/PlayerEvent, Rejection | Codex / Contracts | Rules, Runtime, Ai, Client |
| IF-03 | Rules, opaker MatchState, Projektion, Hostserialisierung | Codex / Rules; Fake in Testing | Runtime/Host und Tests |
| IF-04 | Session, Request, Cursor, Snapshot, Updates | Codex / Runtime; später Transport | Client, Host, Tests |
| IF-05 | Agent, kooperativer Think-Prozess, Budget/Profile | Codex / Ai; Fake in Testing | Runtime |
| IF-06 | Simulator und vorgeschlagene SimulatorFactory | Codex / Rules, Hostverdrahtung | Ai ohne Rules-Referenz |
| IF-07 | Contentquelle, Validierung, normalisierte Startdaten | Codex / Content | Host, Editor |
| IF-08 | injizierbare Uhr und freizugebende Hostpolicies | Codex / Runtime, FakeClock in Testing | Host, Tests |
| IF-11 | Hostfähigkeiten / Profilfreigabe | Codex / Host | Ai, Runtime |

IF-09/IF-10 des Claude-Vorschlags betreffen allgemeine KI-/Trainingsabstraktionen. Sie werden nicht in den Kernkatalog
übernommen, aber auch nicht neu vergeben; `ai-platform.md` bleibt ihr ausdrücklich nicht freigegebener Vorschlag.

## Abgleich zu früheren WP-Nummern

Die alten Namen bleiben in der Git-Historie nachvollziehbar; sie erteilen keine zusätzlichen Startrechte.
WP-00 -> BOOT-0; WP-10a (TRN/OBJ) -> SPEC-A; übrige WP-10x -> genaue SPEC-B-Folgeaufträge.
WP-20a/b/c -> CONTRACT-1 (keine drei konkurrierenden Contracts-Schreiber).
WP-30 -> TEST-1; WP-40x -> RULES-1; WP-50x -> RUNTIME-1; WP-60 -> CONTENT-1.
WP-71 -> AI-1 ohne Abhängigkeit von allgemeinem WP-70; WP-80/82 -> CLIENT-1;
WP-81 -> STACK-1; WP-90 -> WALK-1. WP-70/72 -> gesonderter AI-PLATFORM-/TRAINING-Vorschlag.
Kleinere Teilpakete erst aufteilen, wenn sie reale Blockaden lösen und ihre Schreibdateien benannt sind.

## Rückgabe und Entscheidungen

Je Auftrag: Basis, Ergebnis-/PR-Link oder vollständige Dateien im Issue, letzter gepushter Commit, tatsächlich
durchgeführte Prüfungen, Blocker, nächster Schritt und aktiver Agent. Kein lokaler Setupzwang für reine Textaufträge.
Keine automatische Übernahme nach 24 Stunden. Nutzerfreigabe ab Feature-/Vertrags-/Regelverhaltensänderung bleibt nötig.

Offen bleiben insbesondere Fach-/Profilkern, O-2/O-3/O-4, konkrete Vertragsbaseline, Stackentscheidung und
Priorität einer allgemeinen KI-/Trainingsplattform. Das Erstellen dieses Plans entscheidet sie nicht.
