# Browser-Smoke-Test für First Contact

Vom Repository-Root aus mit .NET SDK 10.0.404 und installiertem Workload
`wasm-tools` sowie Node.js ab Version 20 ausführen.

```powershell
dotnet publish src/Goblin.Client.Browser -c Release -p:BrowserSmokeTest=true -p:RestoreLockedMode=true -o artifacts/browser-smoke
npm --prefix tests/Goblin.Client.Browser.Tests ci
npm --prefix tests/Goblin.Client.Browser.Tests exec -- playwright install chromium
npm --prefix tests/Goblin.Client.Browser.Tests test
```

Für ein bereits installiertes Chromium kann `GOBLIN_CHROMIUM` auf dessen
ausführbare Datei zeigen. In diesem Fall entfällt die Playwright-Installation
von Chromium. `GOBLIN_BROWSER_SITE` kann auf das `wwwroot` eines anderen
Browser-Publish-Verzeichnisses zeigen.

Playwright startet einen lokalen HTTP-Server mit freiem Port und liefert das
veröffentlichte Avalonia-WASM unter `/goblin/first-contact/` statisch aus.
Der Test startet die Partie, bewegt den Leichtgleiter in fünf Etappen,
wechselt zwischen beiden Hotseat-Ansichten und prüft Vorschau, Protokoll und
verbleibende Schüsse nach genau einem Angriff. Alle Eingaben erfolgen über
die Browsermaus.

Der Schalter `BrowserSmokeTest=true` kompiliert einen lesenden WASM-Export
für Texte und Koordinaten der Avalonia-Oberfläche ein. Das Canvas stellt
diese Bedienelemente in Chromium nicht über DOM oder Accessibility-Baum
bereit. Reguläre Publikationen enthalten den Export nicht.
