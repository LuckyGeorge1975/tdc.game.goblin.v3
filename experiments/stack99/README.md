# Browserpilot für #99

Isolierter Versuch auf Branch codex/99-stack. Kein Produktprojekt und kein Merge in main.
Die Parameter size=20,50,100 und mode=ava,skia wählen die Karte und den Zeichenpfad.
Beide verwenden Avalonia. Der zweite Pfad zeichnet über eine direkte Skia-Lease.
Die Szene zeichnet bei Eingaben alle Felder neu. Der Versuch misst keine optimierte Kartenkomponente.

## Reproduktion

.NET SDK 10.0.404 mit wasm-tools, Node 24, playwright-core 1.64.1 und zugehöriges Chromium bereitstellen.
playwright-core muss für Node auflösbar sein, etwa per NODE_PATH in einer separaten Testumgebung.
Im Verzeichnis experiments/stack99 ausführen.

    dotnet restore --locked-mode
    dotnet publish -c Release --no-restore
    node pilot.cjs

Der lokale Server liefert die statischen Dateien unter /probe/ mit Brotli aus und endet mit dem Test.
Jede Kombination verwendet einen neuen Browserkontext und danach einen Reload.
cold enthält Millisekunden bis zum ersten Zeichenaufruf und die Summe der kodierten Antwortgrößen.
warm misst den Reload mit Browsercache. Beide Werte sind Einzelproben.
frame ist das p95 der requestAnimationFrame-Abstände. input misst vom Start der Testaktion bis zum
beobachteten Zeichenzählerwechsel inklusive Automatisierung. Beide sind Näherungen und messen keine
physische Bildausgabe. ai ist die Dauer der synthetischen 4-ms-Last pro Frame.
24 Eingaben mischen Mausbewegung, Zoom und emulierte Touch-Taps.
Die endgültige Messreihe mit Netzprofil, realem Touchgerät und echter KI steht aus.
