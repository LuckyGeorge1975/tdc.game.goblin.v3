# Entscheidungen

Stand: 2026-12-07 (finale Planung, Stufe „zur Freigabe“). Pfleger: Claude (übertragbar, siehe `working-model.md`).
Nur der Auftraggeber setzt Status `beschlossen`. Alles andere ist `vorgeschlagen` oder `offen`.
Unsicherheiten sind mit `⚠U-n` markiert und stehen gesammelt in Abschnitt 5.
Verworfene Alternativen bleiben hier, damit niemand sie erneut aufrollen muss. Historie liegt im Git-Verlauf
(`planning/` wird per Merge, nicht per Löschen des Branches, in den Standardbranch überführt).

## 1. Beschlossen (mit Beleg)

Beleg = wörtliche Aussage des Auftraggebers im Chat mit Claude am 2026-12-07 (Session
<https://claude.ai/code/session_017U5gFh3fGNjLmPzzmpXoJq>). ⚠U-15: Die Belege sind aus dem Gedächtnis des
Chats übernommen; der Auftraggeber bestätigt sie einmalig durch Freigabe dieses Dokuments.

| ID | Entscheidung | Beleg (wörtlich) |
|---|---|---|
| B-1 | Neuaufbau auf .NET, XAML als UI-Sprache, Kapselung (KI, Regeln, Client, optionaler Server), Trennung Logik/UI/Templates/Content, saubere Ordnerstruktur, aktuelle Doku, keine ständigen Artefakte, Agenten blockieren sich nicht | „Umstellung auf .NET, idealerweise XAML als UI Sprache … Saubere Ordnerstruktur … Jeweils aktuelle Dokumentation … keine ständigen Artefakte … Agenten blockieren sich nicht gegenseitig“ |
| B-2 | Standalone im Browser (Pages, itch.io) bleibt, ggf. abgespeckt. Browser: Spiel mit regelbasierter KI (max. Mittel) oder trainierter KI, wenn Ressourcen reichen, sonst nur Level-Editor. Kein Training. Mensch–KI und KI–KI möglich | „Browser ist nur Spiel mit Regelbasierter KI (max mittel …) oder trainierter KI wenn die Resourcen es zulassen. Sonst gibt es neben dem Spiel nur den Level Editor. Kein Training oder ähnliches! Aber das Spiel KI - KI als auch Human - KI muss möglich sein.“ |
| B-3 | Grundsätzlich Client/Server-Architektur; Multiplayer später: rundenbasiert, aber live | „Dennoch halten wir grundsätzlich an der Client / Server Architektur fest. Diese benötigen wir später für echtes Multiplayer.“ / „Asynchron aber Live, d.h. jeder Spieler bekommt eine maximale Zugzeit (z.B. 2 Minuten). Schachuhrprinzip.“ |
| B-4 | Zeit pro Spielerrunde, kein absolutes Zeitkonto; Details später (ersetzt die Schachuhr-Formulierung aus B-3) | „D1: Erstmal Zeit pro Spielerrunde (wird später detailiert), kein absolutes Zeitkonto.“ |
| B-5 | Zuerst Regelspezifikation, danach Verträge finalisieren; Befehlsliste aus der Spezifikation | „D5 Zuerst Spec.“ |
| B-6 | Kritische Prüfung jedes Vorschlags und Features; Folgenabschätzung vor jeder Implementierung; persönliche Freigabe ab Feature-Stufe | „Jeder meiner Vorschläge und Features muss hinterfragt werden und der Impact auf das Projekt bewertet werden bevor eine Implementierung beginnt!“ / „Ab feature Stufe“ |
| B-7 | Entwickelnde Agenten: Claude (Pro), ChatGPT/Codex (Pro), GitHub Copilot; Wechsel mit wenig Aufwand, Fortsetzung von verschiedenen Rechnern | „Claude (Pro), ChatGPT (Pro), Gihub Copilot“ / „Das Projekt muss jederzeit von unterschiedlichen rechner aus weitergeführt werden können. Auch der Wechsel zwischen Claude, Codex und CoPilot muss mit wenig Aufwand möglich sein.“ |
| B-8 | Issues so tracken, dass mehrere Rechner und Agenten problemlos zugreifen | „Damit ist nur gemeint, daß die Issues so getrackt werden das eine Zugriff von mehreren rechnern / Agenten Problemlos möglich ist.“ |
| B-9 | Altrepo nur lesend; dieses Repo (`tdc.game.goblin.v3`) ist das neue | „Wir benutzen das vorhandene Repo nur noch lesend.“ |
| B-10 | Regelquelle: Regelmatrix des Altrepos (soll das gesamte Regelwerk enthalten) plus Prüfung gegen OGRE und Erweiterungen; GOBLIN-Erweiterungen (z. B. Wracks) sind eigene Regeln | „Rule_matrix sollte schon das ganze Regelwerk beinhalten. Da Goblin aber auf dem Spiel O.G.R.E und dessen Erweiterungen basiert ist eine zusätzliche Prüfung sinnvoll. Einige Regeln (wie z.B. die Behandlung von Wracks erweitern die bisherigen O.G.R.E Regeln bereits)“ |
| B-11 | Verträge vor Technologie-Test; das Altspiel 0.1.33 belegt, dass das Spiel grundsätzlich funktioniert | „Erst Verträge. Den grundsätzlichen PoC haben wir ja schon.“ / „…die bereits existierende Version 0.134. Wir müssen nicht mehr testen ob das Spiel grundsätzliche funktioniert.“ |

**Reihenfolge nach B-5 und B-11** (Auflösung des Widerspruchs, den Codex in Issue 2 zu Recht benannt hat):
Regelspezifikation (Kern) → Verträge v1 → Stack-Validierung (nur vor *produktiver Client-Implementierung*, nicht vor
den Verträgen). Messergebnisse können Vertragsänderungen auslösen. ⚠U-16: Auftraggeber bestätigt diese Reihenfolge.

## 2. Zur Freigabe vorgeschlagen (Claude; durch Codex geprüft, soweit vermerkt)

| ID | Vorschlag | Status / Hinweis |
|---|---|---|
| V-1 | **GitHub Issues** als Tracking, Pflichtfelder für Übergabe (`working-model.md`), keine eigene Workflow-Engine. Sub-Issues keine Voraussetzung | Codex stimmt zu (Issue 1) |
| V-2 | .NET 10 LTS + **Avalonia**. Alternativen: Uno, Blazor, WinUI 3, MAUI. Phase 0 (Projektstruktur) ist davon unabhängig | ⚠U-1, nicht bestätigt |
| V-3 | **Eine** Assembly `Goblin.Contracts` (Vokabular + Schnittstellen + opaker Zustandshandle), **kein** separates `Domain`. Die Struktur des autoritativen Zustands gehört `Goblin.Rules`, nach außen sichtbar nur als undurchsichtiges `MatchState`. Aufspaltung später, falls ein Konsument nur das Vokabular braucht | **Revision** gegenüber ChatGPT-Vorschlag und Claudes Entwurf v0, nach Codex' Hinweis „Assemblyzahl ist kein Qualitätsnachweis“. Grund: weniger Struktur, und die KI kann den vollständigen Zustand per Assemblygrenze nicht referenzieren, weil er in `Rules` liegt |
| V-4 | KI erhält nur `PlayerView` und einen Simulator auf dieser Sicht, nie die autoritative Engine | Codex: tragfähig |
| V-5 | Standalone = eingebetteter autoritativer Host; Clients sprechen nur `IGameSession`; Loopback-Serialisierungstest | Codex: tragfähig |
| V-6 | Uhr nur in der Runtime; Timeouts als protokollierte Systembefehle; Pausen hostbestimmt | |
| V-7 | Replay ist **in sich geschlossen**: normalisierter Startsnapshot (Mission + regelwirksame Definitionen) statt nur Mission-Id | Änderung nach Issue 3. ⚠U-8 |
| V-8 | Regeln: stabile ID, Geltungsbereich, normatives Soll, Herkunft (Buch/Commit), Prüfstatus, Freigabe; Spezifikation in eigenen Worten (`spec/README.md`) | Änderung nach Issue 2 |
| V-9 | Start mit ca. 8 Rollen (`working-model.md`), nur 2–4 gleichzeitig schreibend ⚠U-3 | |
| V-10 | Reviewer von anderem Anbieter als der Entwickler; als Prozessnachweis, nicht als Sicherheitsgarantie behandeln ⚠U-5 | Codex Issue 1 |
| V-11 | Freigabe/Ownership: Auftraggeber gibt Umfang im Issue frei (Label `approved`); CI vergleicht PR-Diff mit dem freigegebenen Umfang; Freigabe verfällt bei späterer Änderung des Umfangs; geschützte Pfade nur mit Owner-Review | ⚠U-5 (Durchsetzbarkeit hängt von GitHub-Tarif/Einstellungen ab) |
| V-12 | CI: ein immer laufender Gate-Job, der Modulprüfungen intern nach Pfaden startet | |
| V-13 | `AGENTS.md` ist die einzige normative Quelle; `CLAUDE.md` importiert sie (`@AGENTS.md`); weitere Adapter nur nach Benennung der tatsächlich genutzten Oberflächen und Nachweis, dass sie geladen werden | Codex Issue 1; ⚠U-4 |
| V-14 | Zunächst **nur plattformneutrale `dotnet`-Befehle** (`global.json` lässt fehlende SDKs klar scheitern) und ein CI-Job `verify`. Ein eigenes .NET-Werkzeug (`doctor`/`verify`) erst bei nachgewiesenem Bedarf. Keine PowerShell-/Shell-Skripte doppelt pflegen | **Revision** der ersten Fassung („eigenes Werkzeug“): unnötiger Wartungsaufwand in Phase 0 |
| V-15 | Reproduzierbarkeit: `global.json`, NuGet-Lockdateien + Restore im Locked Mode, Devcontainer als Hilfe (nicht als Nachweis für den Desktop), Verifikation auf Windows (Desktop) und Linux (Headless/Browser) | Codex Issue 1; ⚠U-13 |
| V-16 | **Wechseltest** als Abnahme: angefangene Aufgabe von frischem Clone auf zweitem Rechner mit anderem Agenten fortsetzen, nur mit Repo + verlinkten Issues/PRs | Codex-Formulierung übernommen |
| V-17 | Doku: Datentabellen aus Content generieren; API-Referenz und Abhängigkeitsgraph generieren; README-Gate nur bei betroffener öffentlicher API | |
| V-18 | Keine `[Obsolete]`-Zyklen, kein Parallelbetrieb alt/neu; brechende Vertragsänderungen als einzelner Migrations-PR an Synchronisationspunkten | |
| V-19 | Deklarative Missionsereignisse (geschlossenes Vokabular), UI-Templates getrennt von Game-Templates, KI-Profile als Daten | |
| V-20 | Browser-KI läuft **kooperativ in Schritten** (Runtime ruft `Step` zwischen UI-Frames), kein Versprechen von Echtzeit-Hardlimits; Worker-Isolation später getrennt bewerten | Änderung nach Issue 3. ⚠U-2 |
| V-21 | Snapshot und Update-Strom lückenlos: atomares `SubscribeAsync(afterVersion)`, jedes Update trägt `ToVersion`, Idempotenz je (Match, Sitz, ClientSeq) mit Inhaltshash | Änderung nach Issue 3 |
| V-22 | Composition Roots sind die ausführbaren Köpfe `Client.Desktop` und `Client.Browser` (Avalonia trennt Köpfe ohnehin). `Client.App` (Views) und `Host.Standalone` bleiben Bibliotheken | Änderung nach Issue 3 |
| V-23 | Alle Änderungen werden kritisch geprüft, der Aufwand skaliert mit der Tragweite. Persönliche Freigabe nur für Feature-, Regelverhaltens- und Architekturänderungen. „Falsches“ Altverhalten ohne bestätigtes Soll ist kein automatisch freigegebener Bugfix | Änderung nach Issue 2 |
| V-24 | Quelltext-Bezeichner Englisch, Dokumentation Deutsch | neu, Stilfrage, bitte bestätigen |
| V-25 | Planung wird per Merge (nicht Squash, kein Branch-Löschen ohne Merge) in den Standardbranch überführt; danach wird `planning/` entfernt. Eine Einstiegsdatei auf dem Standardbranch verweist auf `AGENTS.md` | Änderung nach Issue 1/2 |

## 3. Offen (fachlich oder vom Auftraggeber zu entscheiden)

| ID | Frage | Empfehlung |
|---|---|---|
| O-1 | Ist Avalonia bestätigt? Nötig erst vor der ersten Client-Arbeit, nicht für die Projektstruktur | ja, nach Stack-Check (U-1) |
| O-2 | Gibt es persistentes „Zuletzt gesehen“-Wissen als **Spielregel**? Davon hängen `PlayerView`, Snapshot und KI-Eingang ab (Issue 3) | zunächst nein; Clients dürfen lokale Marker zeigen, nicht regelrelevant. ⚠U-9 |
| O-3 | Unbekannte Gegner in der KI-Simulation | nur sichtbare + einfache Annahme. ⚠U-11 |
| O-4 | Uhr-Details: Runde = alle Phasen? Timeout-Aktion? Verbindungsverlust? Machbarkeit bei vielen Einheiten | nach Spieltest. ⚠U-10 |
| O-5 | Content-Quelle, Git LFS, welche Assets werden übernommen? Das Altrepo erwähnt ein privates Content-Repo | ⚠U-14 |
| O-6 | Welche Fixtures/Replays des Altrepos werden Orakel? | je Regel: übernehmen / korrigieren / bewusst ändern |
| O-7 | Welche konkreten Oberflächen (Claude Code CLI/Desktop/Web, Codex CLI/IDE/Cloud, Copilot IDE/Cloud/Review) gehören zur ersten unterstützten Kombination? | Auftraggeber benennt |
| O-8 | Koordinaten: axial ganzzahlig, Umrechnung nur im Content | übernommen als Standard |
| O-9 | Zustandsrepräsentation: Schnittstelle funktional, Implementierung frei | nach WASM-Messung ⚠U-12 |

## 4. Verworfen

| ID | Verworfen | Grund |
|---|---|---|
| X-1 | 12 Rollen von Anfang an | Pflegeaufwand; Start mit ca. 8 |
| X-2 | Eigene Workflow-Engine / Task-Schema-Tooling | Issue-Formulare + CI-Prüfung reichen (Codex stimmt zu) |
| X-3 | Technologie-PoC *vor* den Verträgen | widerspricht B-11; Stack-Check kommt vor der Client-Implementierung |
| X-4 | ADRs mit Status „Superseded“ dauerhaft | dauerhafte Artefakte; dieses Register + Git-Verlauf |
| X-5 | Altrepo als Submodul oder Link | Kopplung; stattdessen kuratierte Kopie mit Herkunft |
| X-6 | `[Obsolete]`-Zyklen, append-only Packages, Leerprojekte für den Server | Altlasten |
| X-7 | Zahlenbewertung der Entwürfe | subjektiv |
| X-8 | Separate `Domain`-Assembly von Anfang an | siehe V-3 |
| X-9 | Eigene Branches/Verzweigungen pro Anbieter auf Dauer | nur für die Planungsabstimmung; danach Aufgabenbranches |

## 5. Unsicherheiten (⚠)

| Nr | Unsicherheit | Wirkung | Klärung / wer |
|---|---|---|---|
| U-1 | Eignung von Avalonia im Browser: Hexkarten-Rendering, Startzeit/Download-Größe, UI-Blockade bei KI, Touch. Versionen nicht verifiziert (.NET 10 LTS, Avalonia-Stand) | könnte Client-Technologie ändern; Rules/Ai/Runtime blieben unberührt | kurzer, zeitlich begrenzter Test (Wegwerfcode) vor erster Client-Arbeit; Auftraggeber gibt frei |
| U-2 | Kooperatives Schrittverfahren reicht für „Mittel“-KI ohne Ruckeln? WASM-Multithreading braucht Header, die GitHub Pages nach meinem Kenntnisstand nicht setzen lässt (nicht verifiziert) | Browser-KI-Stärke | Messung im Stack-Check |
| U-3 | Pro-Kontingente von Claude/ChatGPT/Copilot begrenzen parallele Agenten; tatsächliche Limits unbekannt | Parallelität 2–4 ist Schätzung | Praxis messen |
| U-4 | Welche Oberfläche lädt `AGENTS.md`/Adapter tatsächlich? Support unterscheidet sich je Tool (Codex: eigene Such-/Override-Regeln; Copilot: je Oberfläche verschieden; Claude: `@`-Import) | Wechseltest könnte fehlschlagen | O-7 klären, Wechseltest durchführen |
| U-5 | Durchsetzbarkeit von Ownership/Branch-Regeln: abhängig von GitHub-Tarif (Rulesets/Branch-Protection bei privaten Repos), alle Agenten committen ggf. unter demselben GitHub-Konto. **Das Repo ist derzeit öffentlich** | CI-Gate evtl. nur Hinweis statt Sperre | Repo-Einstellungen prüfen (Auftraggeber) |
| U-6 | Aufwand der Regelspezifikation (Vollkatalog groß; Buchprüfung nur durch Auftraggeber möglich) | Zeitplan | Aufteilung nach Bereichen, Kern zuerst (`spec/README.md`) |
| U-7 | Rechtliche Lage OGRE-naher Namen/Grafiken; Altrepo: „Not reviewed“. Neues Repo ist öffentlich | Veröffentlichung, Asset-Übernahme | außerhalb der Agentenkompetenz; Auftraggeber klärt vor Übernahme von Assets/Namen |
| U-8 | Größe und Versionierung des Replay-Startsnapshots (Mission + Definitionen eingebettet) | Replay-Dateigröße, Formatpflege | im Vertragsreview messen |
| U-9 | Fachliche Erinnerungsregel (O-2) | `PlayerView`, KI-Eingang | Auftraggeber |
| U-10 | Zeit pro Spielerrunde bei vielen Einheiten und mehreren Phasen; Pausensemantik | Spielbarkeit Multiplayer | Spieltest, später |
| U-11 | Umgang der KI-Simulation mit verdeckten Gegnern | KI-Stärke, Informationsgrenze | Vertragsreview mit KI-Rolle |
| U-12 | Performance unveränderlicher Zustände in WASM/KI-Suche | Architektur der Engine-Interna | Messung im Stack-Check |
| U-13 | Reproduzierbarkeit: SDK-Roll-forward, WASM-Workload-Version, Lockdateien, Windows-Desktop vs. Linux-Headless; **in der Cloud-Umgebung ist derzeit kein .NET-SDK installiert**, nur NuGet ist erreichbar | Build/Test in der Cloud erst nach Setup | Setup-Skript der Umgebung (Auftraggeber genehmigt) |
| U-14 | Umfang/Größe der zu übernehmenden Assets (Altrepo ca. 118 MB), LFS ja/nein | Repo-Größe | beim Content-Auftrag |
| U-15 | Belege in Abschnitt 1 sind aus dem Chat übernommen | Nachvollziehbarkeit | Freigabe dieses Dokuments |
| U-16 | Reihenfolge Spezifikation → Verträge v1 → Stack-Check | Plan | Auftraggeber bestätigt |
| U-17 | Heartbeat-Regel für „aktiver Agent“ (Vorschlag: Beanspruchung verfällt nach 24 h ohne Update) | Doppelarbeit | Praxis |

## 6. Behandlung der Codex-Reviews (Issues 1–3)

| Issue | Punkt | Ergebnis |
|---|---|---|
| 1 | P1 Aufgabenübergabe | übernommen: Pflichtfelder (`working-model.md`), V-16 testet Repo + Issues/PRs |
| 1 | P2 Pfleger-Übergabe, Auffindbarkeit | übernommen: Pfleger übertragbar; V-25 |
| 1 | P1 V-13 Instruktionsstand | übernommen: V-13, O-7, U-4 |
| 1 | P1 Ownership-Quelle | übernommen: V-11; Grenze U-5 |
| 1 | P2 V-15 Reproduzierbarkeit | übernommen: V-15, U-13 |
| 2 | P1 Belege für Beschlüsse | übernommen: Abschnitt 1; U-15 |
| 2 | P1 Verträge zuerst | übernommen: Reihenfolge Abschnitt 1, X-3 |
| 2 | P1 Projektgedächtnis | übernommen: V-25, Verworfenes bleibt hier |
| 2 | P2 Prüf- vs. Freigabeschwelle | übernommen: V-23 |
| 2 | P2 Regelstatus | übernommen: V-8 |
| 3 | P1 Replay bindet Mission | übernommen: V-7 |
| 3 | P1 Snapshot/Strom lückenlos | übernommen: V-21 |
| 3 | P1 Browser-KI bedienbar | übernommen: V-20; Messung U-2 |
| 3 | P2 Erinnerungswissen | als fachliche Frage O-2; Filter bekommt Vorher-/Nachher-Zustand |
| 3 | P2 Composition Root | übernommen: V-22 |
| 3 | Uhr-Pausen | übernommen: `contracts.md` Abschnitt 6 |
