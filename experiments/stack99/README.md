# Browserpilot für #99

Isolierter Versuch auf Branch codex/99-stack. Kein Produktprojekt und kein Merge in main.
Die Parameter size=20,50,100 und mode=ava,skia wählen die Karte und den Zeichenpfad.
Beide verwenden Avalonia. ava erzeugt die statische Karte mit RenderTargetBitmap, skia mit
einer Skia-Oberfläche und einmaliger PNG-Konvertierung. Die unbeweglichen Mustereinheiten
gehören zur Karte. Der Cache entsteht beim Start und bei Größenänderungen. Die Auswahl wird
separat gezeichnet. Beide Pfade vergrößern dasselbe Rasterbildprinzip, bei hohem Zoom leidet
die Schärfe. Die Laufzeit nach dem Aufbau vergleicht vor allem die gemeinsame Bildausgabe.

## Reproduktion

.NET SDK 10.0.404 mit wasm-tools, Node 24, playwright-core 1.64.1 und zugehöriges Chromium bereitstellen.
playwright-core muss für Node auflösbar sein, etwa per NODE_PATH in einer separaten Testumgebung.
Im Verzeichnis experiments/stack99 ausführen.

    dotnet restore --locked-mode
    dotnet publish -c Release --no-restore
    node pilot.cjs

PILOT_REPEATS setzt die Zahl vollständiger Durchläufe. Der lokale Server liefert die statischen Dateien
unter /probe/ mit Brotli aus und endet mit dem Test. Jede Kombination verwendet einen neuen Kontext
und danach einen Reload. cold enthält Millisekunden bis zum ersten Zeichenmarker plus rAF und die Summe
der kodierten Antwortgrößen. warm misst den Reload mit Browsercache. Cachetreffer sind nicht separat belegt.

## Gegenproben und Messgrenzen

Ein blockiertes Radereignis mit zusätzlicher Mausbewegung muss trotz Neuzeichnung in den Timeout laufen.
Erst ein neuer Eingabezähler, die passende Aktionsart, ein neuer Zeichenmarker und der erwartete Zustand
bestätigen die Aktion. Der gemeinsame Marker meldet nach dem Zeichnen im nächsten rAF. Das prüft den
Zustand der Anwendung, keine physische Bildausgabe. Der Test sendet jeweils nur eine Messaktion gleichzeitig.

24 Aktionen je Kombination prüfen Feldmitten, Randfelder, Außenbereich, Radzoom und Verschieben.
input ist p95 vom Start der Automatisierungsaktion bis zur bestätigten Zustandsänderung einschließlich
Playwright-Laufzeit. frame erfasst p95 der rAF-Abstände ab dem zweiten Callback. mapFrames zählt die
Differenz der Rendernummern. ai misst die synthetische 4-ms-Last je Callback.
Danach prüft ein separater Hochformatlauf (390 × 844) beide Eckfelder, Pinch und horizontales Ziehen mit
emulierten Touchpunkten. Die vollständige Messreihe unter Netzprofil, auf realer Hardware mit Touch und
mit echter KI bleibt offen. Der alte Pilot verwendete andere Eingaben und Messendpunkte.
Der Cache nutzt einen Bildpunkt je logischer Einheit. Hohe Gerätepixeldichten sind damit noch nicht optimiert.
