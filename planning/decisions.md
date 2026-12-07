# Entscheidungsregister

Stand: 2026-12-07. Pfleger: Claude. Nur der Auftraggeber setzt Status `beschlossen`.
Verworfene Alternativen bleiben beim jeweiligen Eintrag, damit nichts erneut diskutiert werden muss.
Nach der Planung wird dieses Register zu `docs/decisions.md` verdichtet (nur gültige Entscheidungen).

## 1. Beschlossen (vom Auftraggeber)

| ID | Entscheidung | Verworfen / Hinweis |
|---|---|---|
| B-1 | Neuaufbau auf .NET, XAML als UI-Sprache, Anforderungen A1–A7 aus `context.md` | reiner 1:1-Port der JS-Implementierung |
| B-2 | Standalone-Browser bleibt (A8, A9): KI bis „Mittel“, Trainiert nur bei ausreichenden Ressourcen, Editor ja, Training nein, KI–KI und Mensch–KI | |
| B-3 | Client/Server-Architektur beibehalten; Multiplayer später (A10) | Server jetzt entwickeln: nein, nur vorbereiten |
| B-4 | D1: Zeit pro Spielerrunde, kein absolutes Zeitkonto; Details später | Schachuhr mit Zeitkonto |
| B-5 | D5: zuerst Regelspezifikation, danach Verträge finalisieren | Befehlsliste direkt aus dem Altsystem übernehmen |
| B-6 | Folgenabschätzung vor jeder Umsetzung ab Feature-Stufe, Freigabe durch den Auftraggeber (A11) | |
| B-7 | Entwickelnde Agenten: Claude (Pro), Codex (ChatGPT Pro), GitHub Copilot; Wechsel mit wenig Aufwand (A12, A13) | |
| B-8 | D6 (Auslegung): Issue-Tracking muss rechner- und agentenübergreifend zugreifbar sein | |
| B-9 | Altrepo nur lesend, dieses Repo ist das neue (A15) | |
| B-10 | Regelquelle: Regelmatrix des Altrepos + OGRE-Regelwerke; Prüfung durch den Auftraggeber (A16) | |

## 2. Vorgeschlagen (Claude; zur Prüfung durch Codex/Copilot und Freigabe durch den Auftraggeber)

| ID | Vorschlag | Begründung / Auswirkung | Quelle |
|---|---|---|---|
| V-1 | Tracking der Aufgaben über **GitHub Issues** (Label pro Modul, Issue-Vorlage für Folgenabschätzung, Feature-Issue mit modulbezogenen Arbeitsaufträgen) | von allen drei Agenten und jedem Rechner nutzbar; kein eigener Workflow-Code. Beads nur, wenn es nachweislich auch für Codex/Copilot im Repo funktioniert | Claude |
| V-2 | Technologie: .NET 10 LTS, **Avalonia** (XAML, WASM, Headless-Tests auf Linux) | Alternativen: Uno Platform (ernsthaft), Blazor (Razor), WinUI 3 (nur Windows), MAUI (kein Browser). **Nicht vom Auftraggeber bestätigt** | Claude, ChatGPT |
| V-3 | Modulstruktur: `Domain`, `Contracts`, `Rules`, `Ai`, `Content`, `Runtime`, `Testing`, `Client.Core`, `Client.App`, `Host.Standalone`, später `Host.Server`; Abhängigkeitsregeln per Architekturtest (Details `contracts-draft-v0.md`, Abschnitt 1) | Ordner/Projekte werden erst angelegt, wenn sie gebraucht werden | Claude, ChatGPT |
| V-4 | KI bekommt nie die autoritative Engine, nur `PlayerView` und einen Simulator auf dieser Sicht | verhindert Informationslecks bei Tarnung und Sensoren | ChatGPT-Kritik, Claude |
| V-5 | Standalone = eingebetteter autoritativer Host; Client spricht nur `IGameSession`; Loopback-Serialisierungstest | gleiche Logik lokal und später im Netz | Claude, ChatGPT |
| V-6 | Uhr gehört der Runtime, nie den Rules; Timeout ist ein protokollierter Systembefehl | Replays bleiben deterministisch | Claude |
| V-7 | Replay = Mission, Regelversion, Content-Digest, RNG-Algorithmus, Seed, geordnete Befehle, State-Hash-Prüfpunkte | | ChatGPT-Kritik |
| V-8 | Regeln mit stabiler ID und Herkunft (`OGRE-Basis`, `OGRE-Erweiterung`, `GOBLIN-Erweiterung`); Spezifikation in eigenen Worten, mit Verweis auf Buchabschnitte | Datentabellen werden aus Content generiert; Semantik handgeschrieben | Claude |
| V-9 | Rollen zunächst ca. 8: Architect (anfangs inkl. Infrastruktur), Rules, Runtime, AI, Client, Content, QA, unabhängiger Reviewer/Challenger. Weiter aufteilen erst bei realer Blockade | ChatGPT schlug 12 Rollen vor | Claude |
| V-10 | Reviewer/Challenger kommt von einem anderen Anbieter als der Entwickler | gegen „Agent prüft seine eigene Annahme“ | ChatGPT-Kritik |
| V-11 | Schreibbereiche pro Rolle; Ownership-Prüfung in CI gegen vertrauenswürdigen Arbeitsauftrag; `.github/`, `AGENTS.md`, Ownership-Konfiguration nur mit menschlicher Freigabe (CODEOWNERS) | Branchname allein ist keine Berechtigung | ChatGPT-Kritik |
| V-12 | CI: ein immer laufender Gate-Job, der Modulprüfungen intern nach Pfaden startet | pfadgefilterte Pflicht-Checks bleiben bei GitHub sonst „Pending“ | ChatGPT-Kritik |
| V-13 | Anbieterneutral: `AGENTS.md` als Quelle, `CLAUDE.md` importiert sie, kurze Copilot-Verweisdatei; Rollen als Markdown in `.agents/roles/`. Adapter nur für tatsächlich genutzte Tools | Regeln erzwingt die CI, nicht Agenten-Hooks | ChatGPT, Claude |
| V-14 | Plattformneutrales .NET-Build-Werkzeug (`restore`, `build`, `test`, `verify`, `doctor`) statt PowerShell- und Shell-Skripten | gleiche Befehle auf Windows, Linux, in jeder Agentenumgebung | Claude |
| V-15 | Reproduzierbare Umgebung: `global.json`, Devcontainer, `.gitattributes` (LF), keine absoluten Pfade | Arbeit von mehreren Rechnern (A12) | Claude |
| V-16 | „Wechseltest“ als Abnahme des Arbeitsmodells: ein Auftrag mit Claude beginnen, mit Codex auf einem anderen Rechner fortsetzen, mit Copilot abschließen, nur mit Repo-Inhalt | | Claude |
| V-17 | Dokumentation: Tabellen (Einheiten, Waffen, Gelände), API-Referenz und Abhängigkeitsgraph generieren; Modul-READMEs; README-Gate nur bei tatsächlich betroffener öffentlicher API mit Vermerk „keine Doku-Auswirkung“ | | beide |
| V-18 | Keine `[Obsolete]`-Zyklen, kein Parallelbetrieb alt/neu; brechende Vertragsänderungen als einziger Migrations-PR an Synchronisationspunkten | Greenfield, keine externen Konsumenten | ChatGPT-Kritik |
| V-19 | Max. 2–4 gleichzeitig schreibende Agenten, wegen Pro-Kontingenten und Stabilität der Verträge | | beide |
| V-20 | Deklarative Missionsereignisse (geschlossenes Vokabular), UI-Templates getrennt von Game-Templates, KI-Profile als zusammengesetzte Daten | | ChatGPT |

## 3. Offen

| ID | Frage | Optionen / Empfehlung |
|---|---|---|
| O-1 | Ist Avalonia bestätigt? | Auftraggeber entscheidet; Empfehlung Avalonia |
| O-2 | Kurzer Test von Avalonia im Browser (Hexkarte, Startzeit/Größe, UI-Blockade bei KI-Rechnen) vor dem ersten Client-Auftrag? Version 0.1.33 des Altspiels belegt die Spielbarkeit, nicht die Eignung des neuen Stacks | Empfehlung: ja, zeitlich begrenzt, Wegwerfcode (nicht mergen) |
| O-3 | Unbekannte Gegner in der KI-Simulation (D3) | nur sichtbare + einfache Annahme; im Vertragsreview klären |
| O-4 | Zustandsrepräsentation (D4): unveränderliche Records oder intern Copy-on-Write | Schnittstelle funktional; Entscheidung nach WASM-Messung |
| O-5 | Koordinaten (D2) | axial ganzzahlig; Umrechnung nur im Content |
| O-6 | Uhr-Details: Runde = alle Phasen des Spielers? Timeout-Aktion? Verbindungsverlust? | später (B-4), nach Spieltest |
| O-7 | Rechtliche Klärung OGRE-naher Namen/Grafiken vor öffentlicher Veröffentlichung (Pages, itch.io) | außerhalb der Agentenkompetenz; Auftraggeber klärt |
| O-8 | Content-Quelle: das Altrepo erwähnt ein privates Content-Repository. Soll `content/` nur abgeleitete Assets enthalten? Große Binärdateien über Git LFS? | Auftraggeber; LFS nach Größe/Nutzung entscheiden |
| O-9 | Welche Fixtures/Replays des Altrepos werden Orakel? | pro Regel: übernehmen / korrigieren / bewusst ändern; Auftraggeber entscheidet |
| O-10 | Ablauf der Regelspezifikation (D5): Struktur, ID-Schema, Herkunftskennzeichnung, wer entwirft, wie prüft der Auftraggeber gegen die OGRE-Bücher | nächster Planungsschritt |
| O-11 | Umgang mit der Aufteilung Spezifikation ↔ Altrepo: Entwurf aus `RULE_MATRIX` und Tests extrahieren, dann Prüfung gegen Bücher | Empfehlung |

## 4. Verworfen (Stand heute)

| ID | Verworfen | Grund |
|---|---|---|
| X-1 | 12 Rollen von Anfang an | zu viel Pflegeaufwand; zuerst ca. 8 |
| X-2 | Eigenes Task-Schema mit Workflow-Engine | GitHub Issues + Formulare + CI-Prüfung reichen |
| X-3 | Sieben sequenzielle Planungsphasen mit Vertragsdesign vor Technologieprüfung | Verträge hängen auch von Browser-Randbedingungen ab; zu viel Papier ohne Validierung |
| X-4 | ADRs mit Status „Superseded“ dauerhaft behalten | dauerhafte Artefakte; stattdessen ein Register mit verworfenen Alternativen, Historie in Git |
| X-5 | Verlinkung/Submodul des Altrepos | Kopplung; stattdessen kuratierte Kopie mit Herkunft |
| X-6 | `[Obsolete]`-Zyklen, append-only Packages, Leerordner für Server vorab | Altlasten vermeiden |
| X-7 | Zahlenbewertung der Entwürfe (8,3 vs. 8,3) | subjektiv, keine Entscheidungsgrundlage |

## 5. Repo-Hygiene (bei Aufsetzen)

| ID | Punkt |
|---|---|
| R-6 | `README.md` ist UTF-16 → UTF-8 (ohne BOM), LF; `.gitattributes` setzen |
