# Arbeitsmodell

Planungsstand 01.01.2027 · [#4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4). Eine Featurefreigabe umfasst die ausdrücklich benannten technischen Teilschritte. Bei Änderungen an Umfang, Regeln, Architektur oder wesentlichen Risiken erneut bewerten und die geänderten Teile freigeben lassen.

Gemeinsame Kurzfassung: [AGENTS.md](../AGENTS.md).

## Projektgedächtnis und Führung

Git plus verlinkte GitHub Issues/PRs sind die gemeinsame Arbeitsgrundlage. **Kein Beads**, keine zusätzliche Aufgaben-
oder Koordinationsplattform. Persönliche Speicher und Worktrees sind Hilfsmittel, keine alleinige Quelle.
Neue Nutzerentscheidungen in das passende Issue/Register übertragen; widersprüchliche oder nur erinnerte Aussagen
kennzeichnen. Kein Agent darf eine direkte Nutzeranweisung wegen eines noch fehlenden Repo-Eintrags ignorieren.

Codex übernimmt Koordination, Architektur, Contracts und Integration. Claude erhält einzelne, klar begrenzte Pakete und
reviewt Codex-Ergebnisse. Codex reviewt Claude-Ergebnisse. Rollen sind übertragbar und nicht an angeblich feste
Modellstärken gebunden. Bei Review durch denselben Anbieter eine Abweichung offen ausweisen statt Unabhängigkeit zu behaupten.
Ein anderes Anbietermodell ist ein Prozessnachweis, keine durch ein gemeinsam genutztes Konto beweisbare Identität.

Gemäß B-21 / [CI-1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/26) werden Copilot-Reviews ausschließlich
manuell für einen prüfbereiten Stand angefordert. Keine automatische Anforderung beim Öffnen, bei neuen Pushes oder bei
Drafts, auch nicht über persönliche Copilot-Einstellungen. Korrekturen bündeln; erneute Reviews bei wesentlichen Änderungen
oder kritischen Befunden gezielt anfordern. Das unabhängige Review bleibt erforderlich; Copilot ist optional.

Gemäß B-17 darf Codex unkritische Copilot-Threads nach tatsächlicher fachlicher Prüfung selbst resolven, wenn die
Anmerkung erledigt oder begründet gegenstandslos ist. Bei bewusster Abweichung die Begründung im Thread festhalten.
Kritische oder noch ungeklärte Befunde bleiben offen. Eine Threadauflösung ist weder formales APPROVED noch eine
fachliche Regel-/Vertragsfreigabe oder Merge-Erlaubnis.

GitHub-Arbeit erfolgt ausschließlich über API, CLI oder MCP. Browserintegration wird nur für App-Tests eingesetzt
(Nutzeranweisung B-15). Fehlende Rechte eines Connectors sind kein Grund, GitHub per Browsersteuerung zu bedienen;
einen zulässigen CLI-/API-Zugang verwenden oder den konkreten Schreibblocker im Issue/bei der Übergabe benennen.

## Prüfung und Freigabe

| Änderung | Prüfung | Persönliche Nutzerfreigabe |
|---|---|---|
| Kleinfix gegen bestätigtes Soll, ohne API-/Verhaltensänderung | angemessenes unabhängiges Review | keine zusätzliche Freigabe nötig |
| Neues/geändertes Verhalten oder Feature | Folgenabschätzung und Review | vor Umsetzung |
| Regelverhalten, Vertrags-/Modulgrenzen, grundlegendes Arbeitsmodell | Folgenabschätzung und Challenger-Review | vor Umsetzung der Änderung |
| Beauftragter Analyse-/Dokumentationsentwurf | Quellen-/Konsistenzprüfung, offene Entscheidungen kennzeichnen | konkreter Auftrag autorisiert den Entwurf; keine implizite Produktfreigabe |

Folgenabschätzung: Ziel, Annahmen/Fragen, Auswirkungen auf Module/Verträge/Regeln/Replays/Content/KI/UI/Browser,
Kosten/Risiken, Alternativen einschließlich Nichtstun, Empfehlung. Aufwand nach Tragweite skalieren.
Unlogisch wirkendes Altverhalten ohne bestätigtes Soll ist kein automatisch freigegebener Bugfix.

Der Auftraggeber bestätigt Umfang, Datum und Freigabe. Bereits erteilte Autorisierung bleibt gültig und wird
nachvollziehbar protokolliert. `approved` ist ein Hilfslabel, keine eigene Freigabeinstanz und kein Grund zur
erneuten Nachfrage bei bereits eindeutig beauftragter Arbeit. Ein Agent vergibt sich dadurch keine Rechte.

## Ein Issue pro ausführbarer Aufgabe

Mindestens: Ziel, Stufe, Basiscommit, verantwortlicher Bearbeiter, Reviewer, **konkrete Schreibpfade**, Voraussetzungen,
Akzeptanzkriterien, tatsächliche Prüfschritte, Branch/letzter gepushter Commit, Ergebnis, Blocker und nächster Schritt.
Freigabebeleg/Umfang getrennt vom Bearbeitungsstatus halten. Status: Entwurf, zugewiesen, in Arbeit, in Review, blockiert,
erledigt. Ein zur Übergabe vorbereiteter Auftrag ist noch keine Bestätigung, dass der andere Agent begonnen hat.

Labels/Unter-Issues sind optional. Verlinkte Checklisten reichen; keine Workflow-Engine oder eigene Task-Schemasoftware.
Die versionierten Dokumente beschreiben Zuständigkeiten und Ablauf, nicht eine zweite Liste laufender Statusmeldungen.

## Drei Rollen und zwei parallele Schreibaufgaben

[Startprompts und Reviewablauf](agent-prompts.md) trennen Implementierung, Test und Content. Die aktive Paarung wechselt nach Aufgabe. Jede Prüfung beginnt in einem frischen Kontext.

Am Anfang maximal zwei, je eine pro Agent. Konkrete Pfade des Issues haben Vorrang vor den folgenden Rollenbereichen.
Globale Wildcards sind kein Auftrag. Dasselbe Projekt darf in zwei Paketen nur mit tatsächlich disjunkten Dateien und
ausdrücklich geklärter Verantwortung geteilt werden; im ersten Kern ist das nicht erforderlich.

| Rolle / Bereich | Standardzuständigkeit | Änderungsgrenze |
|---|---|---|
| Koordination / Architect | Codex | AGENTS, aktuelle Entscheidungs-/Architektur-/Vertrags-/Planungsdokumente; Root-/Build-/CI erst im passenden Auftrag |
| Spezifikation | Claude entwirft, Codex prüft | je Auftrag genannte Bereichsdateien; Soll-Freigabe beim Auftraggeber |
| Rules | erster Kern Codex | `src/Goblin.Rules/**`, zugehörige Tests; keine gemeinsamen Contracts direkt nebenbei ändern |
| Testing | erster Kern Claude | `src/Goblin.Testing/**`, eigene Tests; Integrationstests nur nach konkret zugewiesenen Dateien |
| Runtime / Host | erster Kern Codex | `src/Goblin.Runtime/**`, lokaler Host, zugehörige Tests |
| Content | erster Kern Claude | Loader/Schemas/Leveldaten und eigene Tests; `content/rules/**` nur bei ausdrücklicher Zuweisung |
| AI | Codex | `src/Goblin.Ai/**`, `content/ai/**`, eigene Tests |
| Client / Integration | Claude für Client und Stack, Codex für Integration | Clientprojekte und konkret zugewiesene Integrationsdateien |
| Reviewer | jeweils anderer Bearbeiter/Anbieter | Reviewkommentare; keine konkurrierende Korrektur fremder Schreibdateien |

Gemeinsame Hotspots (Contracts, Solution, Paketversionen, Entscheidungsregister) integriert Codex. Vorschläge dazu
ins Issue/Review, keine ungeplanten Änderungen. `tools/**` und `content/rules/**` sind keine pauschalen Mehrfach-Schreibbereiche.
Konkrete Paketfolge: [work-packages.md](work-packages.md).

Aktive Schreibbereiche aus den Einzelaufträgen in [#4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4) prüfen.

## Contracts, Fakes und Konsumenten

[contracts.md](contracts.md), Abschnitt 0 definiert Entwurf, freigegebene Baseline und Konformitätsnachweis.
Review/Nutzerfreigabe beziehen sich auf einen benannten Commit und Umfang. Fakes entstehen danach und sind keine
Ersatzfreigabe. Vertragsänderungen über Codex mit Folgenabschätzung und gemeinsam migrierten Konsumenten.
Kein Paket beginnt eigenmächtig gegen „irgendeinen verfügbaren Fake“.

Der [CONTRACT-1-Baselinestand](contract-baseline.md) trennt fachliche Auswahl, konkretisierte technische Semantik und
erwartete technische/fachliche Prüffälle. Ausarbeitung und späterer produktiver Freeze sind verschiedene Abnahmeschritte.
Fehlende FIR/DMG-/UNT-/WPN-/Profilgrundlagen werden nicht durch spekulative APIs oder untypisierte Payloads ersetzt.

## Beanspruchung und Übernahme

Bearbeiter meldet im Issue „aktiver Agent“, Datum, Branch und Basis. Am Ende Status/Remote-Commit und „aktiver Agent: frei“.
Ein alter Zeitstempel macht die Zuständigkeit **ungeklärt**, nicht automatisch frei. Vor Übernahme Issue/PR/Remote-Stand
prüfen und bisherigen Bearbeiter bzw. Auftraggeber einbeziehen; Übernahme mit neuem Basiscommit protokollieren.
Kein automatischer 24-Stunden-Verfall und keine stille Doppelarbeit.

Vor Wechsel: relevante Arbeit pushen und Ergebnisse, Prüfungen, Blocker, nächsten Schritt im Issue hinterlassen.
Kein Git-Schreibzugriff: vollständige Inhalte mit Dateinamen und Quellen im Issue oder zur Übertragung bereitstellen.
Reine Spezifikations-/Reviewaufträge brauchen kein funktionierendes lokales .NET-Setup und kein geteiltes Checkout.
Codex prüft übertragene Texte ebenso wie einen Code-Diff.

## Durchsetzung und Grenzen

Geschützte Pfade (AGENTS, CLAUDE, Entscheidungs-/Ownershipdateien und `.github/**`) brauchen einen ausdrücklich
zuständigen Auftrag; der jeweilige Auftrag benennt die betroffenen Dokumente. Branchregeln/Repository-Einstellungen
werden dadurch nicht geändert. CODEOWNERS allein ist kein Schreibverbot.

Geplante CI: Diff gegen den vom Auftraggeber freigegebenen Umfang prüfen; Freigabequelle und Prüflogik dürfen nicht
vom Arbeitsbranch selbst beliebig geändert werden. Quelle des genehmigten Stands, Bindung an einen Commit und Umgang
mit Umfangsänderungen vor Automatisierung konkretisieren. Solange das nicht eingerichtet/nachgewiesen ist, gilt es als manueller
Reviewprozess, nicht als technisch garantierte Sperre. Das abschließende Gate `Verify` läuft bei jedem gestarteten Workflow;
die Umfangsermittlung wählt die intern erforderlichen Prüfungen. Kein vollständiger Workflow-Pfadfilter, der künftig
konfigurierte Pflichtchecks bei Dokumentationsänderungen auf wartend lassen könnte.

## Reproduzierbarkeit und Wechseltest

BOOT-0 versioniert SDK/Roll-forward, Paketauflösung und Standardbefehle; Locked-Mode-Restore und Windows/Linux-
Verifikation sind seine Abnahmekriterien (Resultate im Issue/PR). WASM-Workload/Browsernachweise ab STACK-1. Keine projektrelevanten absoluten Entwicklerpfade,
UTF-8 und LF als Ziel. Devcontainer ist optionale Hilfe, kein alleiniger Nachweis für nativen Desktopbetrieb.
SDK-Bereitstellung erfolgt gemäß BOOT-0; keine zusätzliche Toolchaininstallation als Nebenwirkung anderer Aufträge.

Die Solution und die drei Standard-dotnet-Befehle stehen in der [README](../README.md#build-und-tests).
Für reine Dokumentationsänderungen bleiben Quellen-/Link-/Diffprüfung angemessen; keine Spieltests erfinden.
Verify startet bei PRs, Pushes ausschließlich auf `main` und manuell. Keine doppelten Push-/PR-Läufe auf Aufgabenbranches;
neue PR-Stände ersetzen laufende ältere PR-Prüfungen. Nur bekannte Markdown-Dokumentation überspringt die .NET-Matrix;
`docs/contracts.md` ist als Testeingabe ausgenommen. Alle übrigen und unbekannten Pfade lösen Windows/Linux aus.
Negativproben laufen bei Infrastrukturänderungen oder jedem manuellen Start. Pfadgruppen und Befehle stehen in der README;
der Workflow ist die ausführbare Definition. Eine fehlgeschlagene Umfangsermittlung lässt das Gate scheitern.
Ein CI-Gate darf `verify` heißen, ohne ein lokales Tool zu erfinden. CI erzwingt derzeit keine vertrauenswürdige
Ownership-/Scopefreigabe; diese bleibt ein manueller Review gegen den genehmigten Issue-Umfang.

Wechseltest: angefangene Aufgabe von frischem Clone auf einem zweiten Rechner mit anderem Agenten fortsetzen,
nur mit Repository plus verlinkten Issues/PRs. Freigabe, gepushter Stand, Prüfungen und nächster Schritt müssen
auffindbar sein. Standardprüfungen müssen reproduzierbar laufen. Zu testende Oberflächen/Versionen vorher benennen (O-7).
Bis zur Durchführung kein Nachweis; Build-, API-, Leistungs- und Wechseltests nicht miteinander gleichsetzen.

## Integration

Aufgabenbranches ab vereinbartem Basiscommit, kleine PRs mit Issue, Umfang, Prüfresultaten und offenen Fragen.
Ein Planungsmerge muss relevante Historie erhalten. Nach Abschluss dürfen Aufgabenbranches bereinigt werden, wenn
ihre geprüften Spitzen vollständig im Integrationsbranch enthalten sind und kein aktiver Auftrag sie braucht.
Spitzen vor der Löschung erneut abgleichen; bei einer Änderung stoppen. Aktive Aufgabenbranches und `planning/` erhalten.
Kein direkter Push oder Merge nach `main` ohne beauftragten Integrationsschritt.
