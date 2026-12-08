# Umsetzungsplan

Stand: 2026-12-07 (zur Freigabe). Gilt nur bis die Phasen als GitHub-Issues/Milestones geführt werden; dann wird diese Datei
durch den Tracker ersetzt (keine zweite Wahrheit). Unsicherheiten ⚠U-n: `decisions.md`.

## Phasen

| Phase | Inhalt | Ausstieg | Abhängigkeit |
|---|---|---|---|
| P0 Projektstruktur | Repo-Grundgerüst, `Goblin.Contracts` (leer), Architekturtests, CI-Gate, Issue-Vorlage, Setup | `dotnet build` und `dotnet test` grün auf Windows und Linux; Architekturtests erkennen eine absichtlich verbotene Referenz | Freigabe, .NET-SDK (⚠U-13) |
| P1 Spezifikationskern | Regelbereiche `TRN`, `MOV`, `TER`, `LOS`, `FIR`, `DMG`, `OBJ` + Mindestmenge `UNT`/`WPN` (`spec/README.md`) | Kern vom Auftraggeber gegen die Bücher geprüft und freigegeben | läuft parallel zu P0 (nur Dokumente) |
| P2 Verträge v1 | `contracts.md` aus dem Spezifikationskern finalisieren (Befehle, Events, Sichtbarkeit, Uhr-Details soweit nötig); Review durch Challenger | Vertrag freigegeben | P1 |
| P3 Stack-Check | zeitlich begrenzter Test von Avalonia im Browser (Hexkarte, Startzeit/Größe, KI-Schritte ohne UI-Blockade, Deployment auf Pages); Wegwerfcode, nicht gemerged | Entscheidung O-1 (Avalonia/Alternative); Zahlen zu ⚠U-1, ⚠U-2, ⚠U-12 | P2; nur nötig vor P4-Client |
| P4 Walking Skeleton | kleinste spielbare Partie: Rules-Kern, Runtime/`Host.Standalone`, Content-Loader, KI-Baseline, Client-Shell, `Goblin.Testing`-Fakes + Vertragstests | Mensch–KI-Partie läuft lokal; Replay-Checkpoints reproduzierbar; **Wechseltest** bestanden | P2, P3 |
| P5 Parität in Wellen | Vollkatalog, Kampagnen, Editor, Lokalisierung, trainierte KI, Browser-Deployment | Featureliste aus der freigegebenen Spezifikation | P4 |
| P6 Server (optional) | `Host.Server`, `Transport`, `RemoteSession`, Uhr | Zwei Clients spielen live | P5, B-3 |

Einzeln vergebbare Arbeitspakete mit Schnittstellen: `work-packages.md` (Vorschlag); wiederverwendbare KI-/Trainingsschicht: `ai-platform.md` (Vorschlag).

Parallelität: Nach P2 können Rules, Runtime, Content, KI und Client gleichzeitig gegen die Verträge und Fakes arbeiten (V-9, ⚠U-3).

## Erster Arbeitsauftrag: WO-0 Projektstruktur

**Stufe:** Vertrag/Regel/Architektur (Modulstruktur) → Freigabe des Auftraggebers erforderlich.

**Ziel:** Ein baubares, leeres Gerüst, das die Regeln aus `architecture.md` und `contracts.md` (Abschnitt 1) technisch erzwingt.

**Umfang (Schreibbereiche: Architect):**
- Wurzel: `Goblin.slnx`, `global.json` (SDK gepinnt), `Directory.Build.props`, `Directory.Packages.props` (zentrale Pakete),
  `.editorconfig`, `.gitattributes` (LF), `.gitignore` (inkl. `artifacts/`), `README.md` auf UTF-8 normalisiert (kurz, verweist
  auf `AGENTS.md`).
- `src/Goblin.Contracts/` (leer bis auf Projektdatei und Versionskonstante), `tests/Goblin.Architecture.Tests/` mit
  Abhängigkeitstabelle und Verboten (kein `System.IO`/`DateTime`/`Random` in Contracts; `Client.Core` ohne UI-Toolkit; `Ai` ohne
  `Rules`). Tests für noch nicht existierende Projekte sind vorbereitet und werden aktiv, sobald das Projekt existiert.
- `.github/workflows/ci.yml` (immer laufender Gate-Job, Matrix Windows + Linux, Locked-Mode-Restore), `.github/ISSUE_TEMPLATE/`
  (Arbeitsauftrag mit Pflichtfeldern aus `working-model.md`), `.github/CODEOWNERS`. **Keine** Änderung an Repo-Einstellungen.
- `NuGet`-Lockdateien aktivieren.

**Nicht im Umfang:** Avalonia/UI-Projekte, Rules, Runtime, Ai, Content, Testing, Tools, Server (jeweils erst mit ihrem ersten
Auftrag). Kein eigenes Build-Werkzeug (V-14).

**Folgenabschätzung:**
- *Betroffen:* Wurzelkonfiguration, CI, Architekturtests. Keine Regeln, Verträge oder Inhalte. Unabhängig von V-2 (UI-Toolkit).
- *Alternativen:* (a) alle Projekte jetzt leer anlegen: verworfen (Leerprojekte sind Artefakte, driftanfällig); (b) nur Konfiguration,
  Architekturtests später: verworfen (Regeln müssen vor dem ersten Code erzwungen werden); (c) eigenes Build-Werkzeug sofort:
  verworfen (V-14).
- *Risiken:* Fehlendes SDK in der Cloud-Umgebung (⚠U-13): ohne Installation lässt sich nichts bauen oder testen; Pin auf eine
  SDK-/Roll-forward-Version, die auf allen Rechnern verfügbar ist; Wirksamkeit der CI-Gates hängt von Repo-Einstellungen ab (⚠U-5).
- *Kosten:* klein.

**Akzeptanzkriterien:**
1. `dotnet restore --locked-mode`, `dotnet build`, `dotnet test` laufen grün auf Windows und Linux (CI-Matrix).
2. Ein absichtlich verbotener Verweis (z. B. `Contracts` → `System.IO`) lässt den Architekturtest fehlschlagen (Nachweis per
   Negativtest, nicht eingecheckt).
3. Issue-Vorlage und CI sind vorhanden; kein Skript doppelt für Windows und Linux.
4. `AGENTS.md` und `docs/` sind auf dem Standardbranch auffindbar (nach Merge).

**Voraussetzungen vor Start (Auftraggeber):**
- Freigabe dieses Plans (`decisions.md` Abschnitt 1 und 2).
- Entscheidung, wo gebaut wird: **lokal** (Windows, Claude/Codex) oder **Cloud**. Für die Cloud muss das .NET-SDK über das
  Environment bereitgestellt werden (Setup-Skript, Netzfreigabe für die SDK-Quelle). Das ist eine Änderung der Umgebung und wird
  nicht ohne deine Genehmigung vorgenommen.
- Merge von `claude/planning` in den Standardbranch per Merge-Commit (V-25), damit die Planung auffindbar bleibt.
