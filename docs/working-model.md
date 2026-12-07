# Arbeitsmodell (Agenten, Rechner, Übergabe)

Stand: 2026-12-07 (zur Freigabe). Unsicherheiten ⚠U-n: `decisions.md`. Normative Kurzfassung für Agenten: `../AGENTS.md`.

## Prinzipien

- **Git plus GitHub (Issues/PRs) sind die einzige Quelle der Wahrheit.** Kein Zustand in Chats, Agentenspeichern oder lokalen
  Notizen. Beschlüsse stehen mit Beleg in `decisions.md`.
- Kopplung über Verträge und `Goblin.Testing`-Fakes, nicht über Absprachen. Schreibbereiche sind disjunkt.
- Jede Umsetzung ab Feature-Stufe beginnt mit einer freigegebenen Folgenabschätzung. Alles wird kritisch geprüft, der
  Aufwand skaliert mit der Tragweite (V-23).

## Stufen

| Stufe | Beispiele | Prüfung | Freigabe durch Auftraggeber |
|---|---|---|---|
| Kleinfix | Tippfehler, Fehler gegen freigegebenes Soll, interne Umbauten ohne Verhaltens-/API-Änderung | Review (anderer Anbieter) | nein |
| Feature | neues Verhalten, neue Einheit, neue UI-Funktion | Folgenabschätzung + Review | **ja** |
| Vertrag/Regel/Architektur | Änderung an `Contracts`, Spezifikation, Modulstruktur, Arbeitsmodell | Folgenabschätzung + Challenger-Review | **ja** |

„Falsches“ Altverhalten ohne bestätigtes Soll ist kein Kleinfix (Soll gehört in die Spezifikation).

## Folgenabschätzung (Pflicht ab Feature)

Kurzer Abschnitt im Issue: Ziel in eigenen Worten; Annahmen und offene Fragen; betroffene Module, Verträge, Regeln, Replays,
Content, KI, UI, Browser/WASM; Alternativen inklusive „nicht tun“; Kosten und Risiko; Empfehlung. Der Challenger
(anderer Anbieter als der Entwickler) darf sie angreifen, bevor der Auftraggeber freigibt. Übersteuerungen durch den
Auftraggeber sind erlaubt und stehen in `decisions.md`.

## Rollen (Start, ca. 8) und Schreibbereiche

Rollen sind keine festen Agenten. Anfangs können eine Person oder ein Agent mehrere Rollen nacheinander ausfüllen. Aufgeteilt wird
erst, wenn eine Rolle real blockiert. Gleichzeitig schreibend: 2–4 Agenten ⚠U-3.

| Rolle | Schreibt | Hinweis |
|---|---|---|
| Architect | `src/Goblin.Contracts/**`, `tests/Goblin.Architecture.Tests/**`, `docs/architecture.md`, `docs/contracts.md`, Build-Konfiguration, `.github/**`, `tools/**` | einziger Schreiber der Verträge; anfangs auch Infrastruktur |
| Rules | `src/Goblin.Rules/**`, `tests/Goblin.Rules.Tests/**`, `content/rules/**`, `docs/spec/**` (Entwürfe) | Spezifikation vom Auftraggeber freigegeben |
| Runtime | `src/Goblin.Runtime/**`, `src/Goblin.Host.*/**`, zugehörige Tests | Sessions, Uhr, Replay |
| AI | `src/Goblin.Ai/**`, `content/ai/**`, später `tools/Training/**` | nur gegen Contracts |
| Client | `src/Goblin.Client.*/**`, `content/presentation/**`, zugehörige Tests | UI-Theme später abspaltbar |
| Content | `src/Goblin.Content/**`, `content/levels/**`, `content/l10n/**`, `content/schemas/**` | |
| QA | `src/Goblin.Testing/**`, `tests/Goblin.Integration.Tests/**` | Fakes + Vertragstests |
| Reviewer/Challenger | kein Schreibzugriff, nur Review und Einwände | anderer Anbieter als der Entwickler |

Lesen darf jeder alles. Änderungen außerhalb des eigenen Bereichs werden als Issue beantragt, nicht eigenmächtig gemacht.
Gemeinsame Hotspots (`Goblin.slnx`, `Directory.Packages.props`) bleiben klein und zeilenweise geführt.

## Arbeitsauftrag (GitHub Issue, Pflichtfelder)

Titel · Stufe · Ziel · Link auf Folgenabschätzung · Rolle · **Schreibbereiche (Pfade)** · Abhängigkeiten/blockiert durch ·
Akzeptanzkriterien · Prüfbefehl · Branch · **letzter gepushter Commit** · Status (offen / freigegeben / in Arbeit / in Review /
blockiert / erledigt) · Prüfresultate · Blocker · nächster Schritt · **aktiver Agent** (Anbieter, Zeitstempel; verfällt nach
24 h ohne Update, ⚠U-17) · Freigabe (Datum, Person).

Labels: `module:<name>`, `stufe:<…>`, `approved`, `blocked`. Eine Feature-Aufgabe darf mehrere modulbezogene Arbeitsaufträge als
Unter-Issues haben. Sub-Issues sind keine Voraussetzung (V-1), eine Checkliste im Eltern-Issue genügt.

## Übergabe und Wechsel (Rechner und Agent)

Vor jedem Wechsel: Stand auf den Aufgabenbranch pushen, Issue aktualisieren (Commit, Prüfresultate, nächster Schritt,
„aktiver Agent: frei“). Wer übernimmt: frischer Clone, `AGENTS.md`, Issue und PR lesen, `doctor`/`verify` ausführen. Es
gibt keine Handoff-Dateien. Lokale Worktrees und persönliche Agentenspeicher sind nie alleinige Quelle.

**Wechseltest (Abnahme, V-16):** Eine angefangene Aufgabe wird auf einem zweiten Rechner von einem frischen Clone mit einem
anderen Agenten fortgesetzt, ohne alten Chat und ohne lokale Notizen. Auftrag, Freigabe, gepushter Stand, Prüfungen und nächster
Schritt müssen auffindbar sein, derselbe `verify`-Aufruf muss aus sauberem Setup laufen. Gilt erst als bestanden, wenn
er mit allen genannten Oberflächen (O-7) durchgeführt wurde ⚠U-4. Bis dahin ist er **nicht nachgewiesen**.

## Freigabe und Durchsetzung ⚠U-5

- Der Auftraggeber bestätigt Umfang und Schreibbereiche im Issue (Label `approved`).
- Eine CI-Prüfung vergleicht den Diff des PR mit dem freigegebenen Umfang. Die Freigabe verfällt, wenn der Umfang danach
  geändert wurde. Der Arbeitsbranch kann Auftrag, Ownership oder Gate nicht selbst ändern.
- **Geschützte Pfade** (`.github/**`, `AGENTS.md`, `CLAUDE.md`, `docs/decisions.md`, Ownership-Konfiguration) brauchen
  Owner-Review (CODEOWNERS) und passende Branch-Regeln. Ob das im Tarif des Repos durchsetzbar ist und alle Agenten
  unter demselben GitHub-Konto committen, ist ungeklärt. Das Review eines anderen Anbieters ist ein **Prozessnachweis**,
  keine Identitätsgarantie.
- Ein immer laufender Gate-Job startet Modulprüfungen intern nach Pfaden (V-12), damit übersprungene Pflicht-Checks keinen
  Merge blockieren.
- Die Planungsphase darf keine Repository-Einstellungen ändern. Das entscheidet der Auftraggeber.

## Setup und Reproduzierbarkeit ⚠U-13

- `global.json` pinnt das SDK; NuGet-Lockdateien und Restore im Locked Mode; WASM-Workload-Version festlegen (Stack-Check).
- Zunächst nur `dotnet restore/build/test` und ein CI-Job `verify` (V-14). Ein eigenes Werkzeug (`doctor`, `verify`) entsteht erst bei
  nachgewiesenem Bedarf. Voraussetzungen (SDK-Version) stehen in `global.json` und `AGENTS.md`.
- Verifikation: Desktop unter Windows, Headless/Browser in sauberer Linux-Umgebung. Ein Devcontainer hilft, belegt aber den
  nativen Desktop nicht.
- Build-Ausgaben bleiben temporär (`artifacts/`).
- Zeilenenden LF, UTF-8, keine absoluten Pfade (`.gitattributes`, `.editorconfig`).

## Agentenoberflächen ⚠U-4

Die erste unterstützte Kombination ist noch zu benennen (O-7). Solange gilt: `AGENTS.md` ist die einzige normative Quelle,
`CLAUDE.md` importiert sie. Weitere Adapter (z. B. für Copilot) werden erst angelegt, wenn die Oberfläche benannt ist und
nachgewiesen wurde, dass sie die Regeln lädt. Persönliche Overrides dürfen keine unbemerkten Projektvoraussetzungen werden.
Agentenspezifische Komfortfunktionen sind optional; die Regeln erzwingt die CI, nicht agentenseitige Hooks.
