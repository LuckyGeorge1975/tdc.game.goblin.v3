# Planungsraum (temporär)

> **Historische Diskussion, kein aktueller Auftrag (Stand 2026-12-08).** Einstieg: [AGENTS.md](../AGENTS.md),
> [docs/decisions.md](../docs/decisions.md) und
> [Issue #4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4).
> Planung und Spezifikation laufen noch; Architektur/Verträge sind Entwürfe. Die folgenden alten Rollen-, Branch-,
> Freigabe- und Löschregeln sind historische Aussagen, keine heutigen Schreibrechte oder Aufräumaufträge.
> PLAN-C2 erhält diesen Ordner samt Historie. Aktuelle Claude-Arbeit: Issue #5, nur TRN/OBJ-Dateien unter docs/spec/.

Status: Abstimmungsphase. **Kein Code, keine Implementierung.** Dieser Ordner ist ein Arbeitsraum,
kein Dauerbestand. Nach Abschluss der Planung wird das Ergebnis in `AGENTS.md`, `docs/` und
`docs/decisions.md` verdichtet, danach werden `planning/` und die Planungsbranches gelöscht.

Sprache: Deutsch. Dateien: UTF-8, LF, relative Links, keine absoluten Pfade (Arbeit auf mehreren Rechnern).

## Beteiligte

| Rolle | Wer | Befugnis |
|---|---|---|
| Auftraggeber | Projekteigner | entscheidet allein; gibt Folgenabschätzungen frei |
| Agenten | Claude, Codex, (später) Copilot | analysieren, widersprechen, schlagen vor – entscheiden nicht |

## Lesereihenfolge

1. `context.md` – Ziel, Randbedingungen, Befund zum Altrepo
2. `decisions.md` – was beschlossen, vorgeschlagen, offen oder verworfen ist
3. `contracts-draft-v0.md` – Vertragsentwurf (Entwurf, nicht final)
4. `positions/*.md` – Einschätzungen der einzelnen Agenten

## Zusammenarbeitsregeln (damit sich niemand blockiert)

1. **Jeder Agent schreibt nur in seine eigene Datei** `positions/<agent>.md` (`claude`, `codex`, `copilot`).
   Fremde Dateien werden nicht geändert. Einwände gegen fremde Texte stehen in der eigenen Datei.
2. **Gemeinsame Dateien** (`context.md`, `decisions.md`, `contracts-draft-v0.md`) pflegt nur der Pfleger.
   Aktuell: Claude, auf Anweisung des Auftraggebers. Andere Agenten schlagen Änderungen in ihrer
   Positionsdatei vor.
3. **Branches:** Claude arbeitet auf `claude/planning`, Codex auf `codex/planning`, Copilot auf
   `copilot/planning`. Zusammengeführt wird nur durch den Auftraggeber (oder auf seine Anweisung).
   Fremde Stände lesen:
   ```bash
   git fetch --all
   git show origin/codex/planning:planning/positions/codex.md
   ```
4. **Nur Markdown unter `planning/`.** Keine Code-, Projekt- oder Konfigurationsdateien. Das
   Wurzel-`README.md` bleibt unverändert.
5. **Entscheidungen trifft nur der Auftraggeber.** Status in `decisions.md`: `beschlossen`,
   `vorgeschlagen`, `offen`, `verworfen`. Agentenmeinungen sind immer `vorgeschlagen`.
6. **Nichts gilt als erledigt, was nur im Chat steht.** Erkenntnisse gehören in die eigene Positionsdatei
   und werden gepusht. Der Repo-Stand ist die Übergabe.

## Einwandformat (Pflicht für jede Kritik und jeden Vorschlag)

Jeder Vorschlag und jeder Feature-Wunsch wird vor einer Umsetzung bewertet. Auch Wünsche des Auftraggebers.

```
### <Kurztitel>
- Gegenstand: worauf bezieht sich der Punkt (Datei/Abschnitt/Entscheidung)
- Einwand oder Vorschlag:
- Auswirkung: betroffene Module, Verträge, Regeln, Replays, Content, KI, UI, Browser/WASM, Kosten
- Risiko, wenn wir es nicht tun:
- Alternativen (inkl. „nicht tun“):
- Empfehlung:
- Offene Fragen an den Auftraggeber:
```

Widersprechen ist ausdrücklich gewollt. Zustimmung ohne Prüfung ist kein Beitrag.

## Einstieg für einen neuen Agenten (Codex, Copilot)

1. Branch `<agent>/planning` von `claude/planning` abzweigen (`git fetch --all`, dann
   `git checkout -b <agent>/planning origin/claude/planning`).
2. Dateien in der Lesereihenfolge lesen. Das Altrepo ist **nur lesend** zu verwenden:
   <https://github.com/LuckyGeorge1975/tdc.game.goblin> (Version 0.1.33).
3. `positions/<agent>.md` anlegen: unabhängige Bewertung von Architektur, Verträgen, Rollen- und
   Arbeitsmodell, Spezifikationsplan, im Einwandformat. Nicht nur Claudes Position bestätigen.
4. Committen und auf `<agent>/planning` pushen.

## Aktueller Stand

- Beschlossen und offen: siehe `decisions.md`.
- Nächster Planungsschritt laut Auftraggeber (D5): **Regelspezifikation** (Struktur, ID-Schema,
  Herkunftskennzeichnung, Prüfablauf gegen die OGRE-Regelwerke), danach Finalisierung der Verträge.
