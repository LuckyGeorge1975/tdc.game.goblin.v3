# AGENTS.md

Normative Projektregeln für **alle** Agenten (Claude, Codex, Copilot) und Menschen. Einzige normative Quelle für das Vorgehen.
Stand: 2026-12-07. Status des Projekts: Planung abgeschlossen, **zur Freigabe durch den Auftraggeber**; Implementierung hat noch nicht begonnen.

## Projekt

G.O.B.L.I.N.: rundenbasiertes Taktikspiel auf Hexkarte, basierend auf OGRE (+ Erweiterungen) mit eigenen Erweiterungen.
Neuaufbau auf .NET (C#, XAML). Altes Repo `LuckyGeorge1975/tdc.game.goblin` (Version 0.1.33, JavaScript) ist **nur lesend**
Referenz. Dokumentation Deutsch, Quelltext-Bezeichner Englisch (V-24, zu bestätigen).

## Wo steht was (Reihenfolge der Verbindlichkeit)

1. `docs/decisions.md` – Beschlüsse mit Beleg, Vorschläge, Offenes, Verworfenes, Unsicherheiten (⚠U-n)
2. `docs/architecture.md`, `docs/contracts.md`, `docs/spec/` – Architektur, Schnittstellen, Regelspezifikation
3. `docs/working-model.md` – Rollen, Schreibbereiche, Übergabe, Setup
4. `docs/plan.md` – Phasen und erster Arbeitsauftrag
5. Code und Tests. **Chats sind keine Quelle.** Was nicht im Repo oder in verlinkten Issues/PRs steht, gilt nicht.

## Grundregeln

1. **Nichts ab Feature-Stufe ohne freigegebenen Auftrag.** Ein Auftrag ist ein GitHub Issue mit Label `approved`, Schreibbereichen
   und Folgenabschätzung. Stufen und Pflichtfelder: `docs/working-model.md`.
2. **Kritisch prüfen, widersprechen.** Jeder Vorschlag und jeder Wunsch, auch vom Auftraggeber, wird auf Auswirkungen bewertet
   (Module, Verträge, Regeln, Replays, Content, KI, UI, Browser/WASM, Kosten), bevor umgesetzt wird. Zustimmung ohne Prüfung ist
   kein Beitrag. Bei unklarem Soll fragen, nicht raten.
3. **Eigene Schreibbereiche einhalten.** Lesen darf jeder alles. Änderungen außerhalb des eigenen Bereichs werden als Issue
   beantragt. Du änderst nie Regeln der Zusammenarbeit (`AGENTS.md`, `.github/**`, `docs/decisions.md`, Ownership), außer ein
   freigegebener Auftrag verlangt es.
4. **Keine Architekturentscheidungen im Alleingang.** Vorschläge als Issue. Beschlossen ist nur, was in `docs/decisions.md` mit
   Beleg steht.
5. **Keine Regelerfindung.** Regeln stammen aus `docs/spec/` (freigegeben). Altcode und Altrepo-Tests sind nur Ist-Kandidaten.
   Regelbuchtext wird nicht kopiert und nicht aus dem Gedächtnis als belegt ausgegeben.
6. **Keine dauerhaften Artefakte:** keine Berichte, Screenshots, Handoff-Dateien, Build-/Testausgaben, Trainingsläufe im Repo.
   Ergebnisse stehen im Issue/PR. Ausgaben nach `artifacts/` (gitignored).
7. **Dokumentation im selben PR aktuell halten**, soweit betroffen. Generierbares wird nicht von Hand gepflegt.
8. **Kein Parallelbetrieb alt/neu, keine `[Obsolete]`-Zyklen.** Bei Schnittstellenänderung wird migriert.
9. **Keine Geheimnisse ins Repo.** Das Repo ist öffentlich (⚠U-5).
10. Nicht blockieren: Fehlt dir eine Schnittstelle, melde die Abhängigkeit im Issue und arbeite an einem unabhängigen Auftrag
    weiter. Erweitere nicht eigenmächtig deine Zuständigkeit.

## Übergabe (wenn du aufhörst oder ein anderer Agent/Rechner übernimmt)

Auf den Aufgabenbranch pushen und im Issue aktualisieren: letzter Commit, Prüfresultate, Blocker, nächster Schritt, „aktiver
Agent: frei“. Wer übernimmt, beginnt mit frischem Clone: diese Datei, Issue, PR lesen, dann prüfen. Details: `docs/working-model.md`.

## Befehle

Noch kein Code. Voraussetzung ab P0: .NET SDK gemäß `global.json`. Zunächst gelten nur `dotnet restore --locked-mode`,
`dotnet build`, `dotnet test`. Bis P0 abgeschlossen ist, stehen hier keine weiteren Befehle.

## Branches und PRs

Aufgabenbranch je Auftrag (`<agent>/<issue>-<kurztitel>`), kleine PRs, Merge-Commit für Planung, sonst nach Absprache.
PR-Beschreibung nennt Issue, Umfang, Prüfresultate und Doku-Auswirkung.
