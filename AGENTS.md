# AGENTS.md

Gemeinsame Projektregeln für Claude, Codex, Copilot und Menschen.
Stand: 2026-12-08. **Regelspezifikation läuft; BOOT-0-Baugerüst vorhanden, fachliche Verträge sind Entwurf.**
PLAN-C2 und SPEC-A sind als Dokumentationsstände integriert. Das gibt keine fachliche Vertragsbaseline oder Implementierung frei.

## Einstieg und Quellen

1. Zugewiesenes GitHub Issue einschließlich aktueller Kommentare, Basiscommit und Freigabe lesen.
2. [Entscheidungen](docs/decisions.md): bestätigte Anweisungen, überlieferte Aussagen und Vorschläge unterscheiden.
3. [Architektur](docs/architecture.md), [Verträge](docs/contracts.md), [Regelspezifikation](docs/spec/README.md).
4. [Arbeitsmodell](docs/working-model.md), [Reihenfolge](docs/plan.md), [Arbeitspakete](docs/work-packages.md).

Git plus verlinkte GitHub Issues/PRs sind das Projektgedächtnis. Neue Nutzeranweisungen gelten auch dann, wenn sie noch
nicht übertragen wurden; relevante Entscheidungen und Aufträge vor einer Übergabe nach GitHub übertragen.
`planning/` ist historische Diskussion und erteilt keine aktuellen Schreibrechte. Agentenadapter dürfen diese Regeln
nicht abweichend duplizieren. Welche Oberfläche welche Dateien lädt, ist durch den Wechseltest nachzuweisen.

## Projekt und Zuständigkeit

G.O.B.L.I.N. ist ein Taktikspiel auf Hexkarte. Neuaufbau auf .NET, XAML möglichst als UI-Sprache.
Das Original [LuckyGeorge1975/tdc.game.goblin](https://github.com/LuckyGeorge1975/tdc.game.goblin) ist **nur lesende Referenz**;
Quellbelege an einen Commit binden. Altcode, Tests und Regelmatrix beschreiben Ist-Kandidaten, kein automatisch freigegebenes Soll.

Codex koordiniert Architektur, Verträge und Integration. Claude erhält einzelne, abgegrenzte Aufträge.
Aktuelle Koordination: [Issue #4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4).
Konkrete Schreibbereiche und aktive Bearbeiter stehen im jeweiligen Issue; keine veraltete Zuweisung aus diesem Einstieg ableiten.
[SPEC-A / Issue #5](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/5) enthält TRN/OBJ-Ist-Kandidaten.
Claudes Spezifikationsaufträge: [SPEC-B / Issue #9](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/9)
für MOV/TER/LOS, danach [SPEC-C / Issue #15](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/15) nur FIR/DMG;
konkreten aktiven Auftrag/Stand im Issue prüfen. Codex schreibt diese Dateien nicht parallel.
[BOOT-0 / Issue #10](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/10) ist integriert.
Codex arbeitet an [CONTRACT-1 / Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17):
gemeinsamer Vertragsentwurf und [Baseline-Kandidat](docs/contract-baseline.md), ohne fehlende Fachentscheidungen als
freigegeben auszugeben. Laufender Status und Prüfresultate stehen im Issue, keine automatische Konsumentenfreigabe.
Dokumentation Deutsch, Quelltext-Bezeichner Englisch bleibt eine Stil-Empfehlung (V-24).

## Arbeitsregeln

1. **Kein Beads.** Aufgaben, Abhängigkeiten, Freigaben, Prüfresultate und Übergaben über GitHub Issues/PRs.
   Keine zusätzliche Koordinationsplattform und keine lokale Aufgaben-Datenbank einführen.
   GitHub-Aufgaben ausschließlich über API, CLI oder MCP erledigen; Browserintegration nur für App-Tests verwenden.
2. Jeder Vorschlag wird kritisch geprüft. Ab Feature-, Regelverhaltens-, Vertrags- oder Architekturänderung braucht die
   Umsetzung eine Folgenabschätzung und Nutzerfreigabe. Ein zur Prüfung angefertigter Entwurf ist keine Produktfreigabe.
   Kleinfixes gegen bestätigtes Soll erhalten angemessenes unabhängiges Review.
3. Freigabe nennt Person, Datum und konkreten Umfang. Ein Agent verleiht sie sich nicht selbst durch ein `approved`-Label.
   Bereits erteilte Nutzerautorisierung gilt; fehlende Labels lösen keine erneute Freigabeschleife aus.
   Copilot-Threads darf Codex nach fachlicher Prüfung selbst resolven, wenn erledigt/gegenstandslos und unkritisch;
   kritische oder ungeklärte Befunde bleiben offen. Threadauflösung ersetzt keinen Baseline-Freeze (B-17).
4. Pro Auftrag ein Aufgabenbranch, konkrete Schreibpfade und ein verantwortlicher Schreiber. Keine Änderungen außerhalb
   dieses Umfangs; erforderliche Anpassungen als Einwand melden. Gemeinsame Schnittstellen integriert Codex.
   Dokumentationsintegration durch Codex umfasst keine direkte Änderung an `main`.
5. Zunächst höchstens zwei schreibende Aufgaben, je eine pro Agent. Nicht gleichzeitig dieselben Dateien ändern.
   Ein Fake ersetzt keine Vertragsfreigabe. Vor Konsumentenarbeit gilt das Baseline-Verfahren in `docs/contracts.md`.
6. Keine Regeln erfinden oder Buchwissen als geprüft ausgeben. Fachliche Soll-Freigabe durch den Auftraggeber;
   Erweiterungen wie Wracks sind keine automatisch zu entfernenden OGRE-Abweichungen.
7. Kein Produktcode, Setup-Installation, CI-/Repository-Einstellungswechsel oder Merge als Nebenwirkung eines
   Dokumentationsauftrags. Offene Produktentscheidungen bleiben offen. Allgemeine KI-/Trainingsplattform bleibt Vorschlag.
8. Doku im selben PR aktuell halten. Keine dauerhaften Berichte, Screenshots, Handoff-Dateien, Build-/Testausgaben oder
   Trainingsläufe im Repo. Ergebnisse ins Issue/PR; temporäre Ausgaben später nach `artifacts/` (gitignored).
   Kleine freigegebene Testfixtures/Baselines sind Produkt-Testdaten, keine beliebigen Berichtsartefakte.
9. Keine Geheimnisse oder unnötigen lokalen Rechnerdaten ins öffentliche Repo. Keine absoluten Entwicklerpfade in Projektdateien.
10. Fehlende Abhängigkeiten im Issue melden. Nur an einem anderen ausdrücklich zugewiesenen unabhängigen Auftrag
    weiterarbeiten; die eigene Zuständigkeit nicht erweitern.

## Übergabe und Review

Remote-Stand sichern; im Issue Branch, letzten gepushten Commit, tatsächlich ausgeführte Prüfungen, Blocker und nächsten
Schritt festhalten. Aktiven Agenten mit Zeitstempel nennen, zur Übergabe freigeben. Ein veralteter Zeitstempel erlaubt
keine stille Doppelübernahme. Bei fehlendem Schreibzugriff vollständigen Ergebnistext im Issue oder zur Übertragung liefern.
Ein frischer Clone plus Issue/PR muss zur Fortsetzung reichen; lokales Setup oder alter Chat sind keine alleinigen Quellen.

Copilot-Reviews ausschließlich manuell anfordern (B-21 / Issue #26), gezielt für einen prüfbereiten Stand; keine automatische
Anforderung beim Öffnen, bei neuen Pushes oder für Drafts. Korrekturen bündeln und Wiederholungsreviews nach Risiko wählen.
Unabhängiges Review bleibt erforderlich; ein zusätzliches Copilot-Review ist kein Pflichtschritt. Persönliche
Copilot-Automatiken dürfen die Repository-Vorgabe nicht umgehen.

## Befehle und PRs

Im Repo-Root mit dem SDK aus `global.json`:

```sh
dotnet restore Goblin.slnx --locked-mode
dotnet build Goblin.slnx --no-restore --configuration Release
dotnet test Goblin.slnx --no-build --no-restore --configuration Release
```

Voraussetzungen und Grenzen: [README.md](README.md). Änderungen an Paketen benötigen bewusst aktualisierte Lockdateien.
Verify startet für Pull Requests, Pushes auf `main` und manuell; Aufgabenbranch-Pushes starten keinen zweiten Lauf.
Das abschließende Gate läuft immer; Windows/Linux nur bei prüfrelevanten Änderungen, Negativproben bei Infrastrukturänderungen
oder manuellem Start. `docs/contracts.md` bleibt als Testeingabe relevant; reine bekannte Markdown-Dokumentation benötigt
keinen .NET-Lauf. Details: README. Tatsächliche Resultate ins Issue/PR.
Das sind Infrastruktur-/Architekturtests, keine Spieltests. Kein eigenes `doctor`/`verify`-Werkzeug voraussetzen.

PRs nennen Issue, Basis, Umfang, Prüfresultate, offene Entscheidungen und Doku-Auswirkung. Planungshistorie erreichbar
erhalten. Erledigte Aufgabenbranches erst nach Prüfung auf vollständige Integration und laufende Aufträge bereinigen;
bei zwischenzeitlich veränderter Spitze erneut prüfen. `planning/` bleibt erhalten. Kein direkter Push oder Merge nach `main`.
