# First Contact starten

Windows und Browser verwenden dieselbe Avalonia-Oberfläche mit AXAML und
dieselbe lokale Hotseat-Session. Die Karte zeichnet Gelände und dynamische
Markierungen getrennt. Vorschau und Befehle laufen über die Session.

## Windows

```powershell
dotnet restore Goblin.slnx --locked-mode
dotnet run --project src/Goblin.Client.Desktop -c Release --no-restore
```

## Browser

Mit dem zum gepinnten .NET-SDK passenden Workload `wasm-tools` veröffentlichen.

```powershell
dotnet restore src/Goblin.Client.Browser --locked-mode
dotnet publish src/Goblin.Client.Browser -c Release --no-restore
```

Den Inhalt von `src/Goblin.Client.Browser/bin/Release/net10.0/publish/wwwroot`
statisch ausliefern und den Auslieferungspfad mit abschließendem Schrägstrich
öffnen. Auch ein Unterpfad funktioniert. Das Browserprojekt wird separat
gebaut, damit der normale Solution-Build keinen WASM-Workload benötigt.
Trimming ist deaktiviert, damit die JSON-Deserialisierung der eingebetteten
Mission und des Katalogs ihre Metadaten behält.

## Spieltestumfang

Eigene Einheit wählen, markiertes Feld für die Bewegung wählen und bestätigen.
In der Feuerphase auf ein gegnerisches Fahrzeug klicken, Vorschau lesen und
den Einzelschuss bestätigen. Beim Sitzwechsel an die nächste Person übergeben.
Ergebnisse stehen im Protokoll. Eine Partie kann neu gestartet werden.

Der erste Client bietet kanonische Wege aus der Session an. Manuelle Routen
und getrennte Sichtflächen sind noch offen. Das Protokoll zeigt das
Schussergebnis. Den Wurfwert liefert die aktuelle Spielersicht nicht.
