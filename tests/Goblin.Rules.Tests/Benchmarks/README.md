# Rules-Mikrobenchmarks (#118)

Mit dem SDK aus global.json im Repo-Root in einer frischen PowerShell ausführen.
Andere Last möglichst vermeiden. CPU-Modell, Betriebssystem, Build, SDK und Commit
zusammen mit der Ausgabe aller drei Prozesse im Issue festhalten.

```powershell
git rev-parse HEAD
dotnet --version
dotnet restore Goblin.slnx --locked-mode
if ($LASTEXITCODE) { throw "Restore fehlgeschlagen" }
dotnet build Goblin.slnx -c Release --no-restore
if ($LASTEXITCODE) { throw "Build fehlgeschlagen" }
$env:GOBLIN_BENCH = "1"
try {
    foreach ($run in 1..3) {
        dotnet test tests/Goblin.Rules.Tests -c Release --no-build --no-restore --filter FullyQualifiedName~RulesBenchmarks --logger "console;verbosity=detailed"
        if ($LASTEXITCODE) { throw "Messlauf $run verwerfen" }
    }
} finally {
    Remove-Item Env:GOBLIN_BENCH
}
```

Ohne Opt-in oder bei DEBUG überspringt xUnit den Test. Pro Fall und Prozess
100 Aufwärmaufrufe und 1000 synchrone Einzelmessungen in fester Reihenfolge.
Zeit und Allokationen des Aufrufthreads separat sortiert, Rang 500/950 ab 1.
Aufbau, Apply-Vergleich, Ergebnisprüfung und Zustandsvergleich einschließlich RNG
liegen außerhalb der Messintervalle. Nur erfolgreiche Läufe verwenden.
Delegatenaufruf, Timerauflösung, JIT, GC und Hintergrundlast beeinflussen die Werte.
Die Ergebnisse bleiben bis zur Prüfung der Serie im Speicher.

| Fall | Eingabe | Lokale p95-Richtwerte Zeit / Allokation pro Aufruf |
| --- | --- | --- |
| CT-63 Suggest | vier Zellen, Kosten 2, Reihenfolge umgekehrt oder Budget 1 | 1 ms / 64 KiB |
| R-LOS-001 IsClear | (0,0) nach (2,0), offen oder Wald auf (1,0) mit/ohne Straße, zusätzlich Wald als Ziel | 0,5 ms / 16 KiB |
| R-LOS-001 Areas | Sichtfläche desselben Beobachters auf denselben Karten | 5 ms / 512 KiB |
| R-MOV-004 Validate | A, mover Typ 5 nach (1,0), ohne Straße, offen/Wald/Wasser | 0,5 ms / 16 KiB |

Sicht und Vorprüfung verwenden MovementFixture mit vier Einheiten auf 8×6,
PCG32 (42,54) und ausgegebenem Startdigest. Suggest benötigt weder Mission noch RNG.
Die Richtwerte aus #118 sind keine CI-Kriterien. Die kleinen Fälle erlauben keine
Aussage über große Karten, Simulation, Projektion, KI oder die UI.
