# Entscheidungsregister

Die freigegebene Baseline `goblin.contracts.v1` ist in [#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56) am Stand `8ac297cb` belegt. [#62](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/62) liefert die C#-Verträge.

Am 01.01.2027 hat der Auftraggeber die Umplanung mit früher spielbarer Mission, Aktualisierung der Dokumentation und GitHub-Issues sowie Bereinigung überholter Artefakte beauftragt ([#116](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/116)). Die [Roadmap](plan.md) hält die Reihenfolge fest. Produktänderungen bleiben gesondert freizugeben.

## Quellen und Status

- **Nutzeranweisung:** im übergebenen Nutzerkontext ausdrücklich vorhanden; zur Fortsetzung hier/GitHub dokumentiert.
- **Überliefert:** Claude hat eine Aussage aus einem anderen Chat erinnert/übertragen; noch kein unabhängig bestätigter Beleg.
- **Vorschlag:** fachlich/technisch zu prüfen; Zustimmung zu einer Richtung ist kein bestandener Implementierungsnachweis.
- **Nachweis:** konkrete ausgeführte Prüfung mit Ergebnis und Stand im Issue/PR; nicht durch bloße Formulierung ersetzen.

Die frühere Fassung bezeichnete erinnerte Claude-Chat-Aussagen als wörtliche Belege. Das bleibt für B-4/B-5 ein offener
Bestätigungspunkt (U-15). Kein vollständiges privates Chatarchiv nötig; eine knappe nachvollziehbare Freigabe genügt.
Der Stand unter `planning/` und frühere Fassungen dieses Registers bleiben erreichbar. PLAN-C2 löscht keine Historie.

## 1. Im übergebenen Nutzerkontext belegte Festlegungen

| ID | Festlegung | Quelle / Umfang |
|---|---|---|
| B-1 | Neuaufbau auf .NET, XAML möglichst; eigenständige KI/Regeln/Client, optionaler Server; Trennung von Logik/UI/Templates/Content, aktuelle Doku und saubere Struktur | Nutzeranforderungen der Architekturplanung; „idealerweise XAML“ ist keine bereits gewählte UI-Bibliothek |
| B-2 | Browser-Standalone auf Pages/itch.io; Mensch–KI, KI–KI, Editor; regelbasiert höchstens Mittel, Trainiert bei ausreichenden Ressourcen; kein Training | konkrete Nutzerantwort zum Browserumfang, in Review #2 festgehalten |
| B-3 | Grundsätzlich Client/Server; Multiplayer später rundenbasiert in laufender Sitzung mit begrenzter Zugzeit | Nutzer: „Asynchron aber Live … maximale Zugzeit … Schachuhrprinzip“; konkrete Zeitpolicy siehe B-4/O-4 |
| B-6 | Jeden Vorschlag kritisch prüfen und Auswirkungen vor Implementierung bewerten; persönliche Freigabe ab Feature-Stufe | Nutzerforderung und Antwort „Ab feature Stufe“ |
| B-7 | Claude, ChatGPT/Codex und Copilot; Fortsetzung auf unterschiedlichen Rechnern und Anbieterwechsel mit wenig Aufwand | ausdrückliche Nutzeranforderung, Review #1 |
| B-9 | Originalrepo ausschließlich lesend; tdc.game.goblin.v3 ist das neue Repository | ausdrückliche Nutzeranweisung |
| B-10 | Regelmatrix soll alle Regeln enthalten; Prüfung gegen OGRE/Erweiterungen sinnvoll; GOBLIN-Erweiterungen wie Wracks sind eigene Regeln | Nutzerantwort zur Regelquelle; Alt-Ist wird nicht automatisch normatives Soll |
| B-11 | Verträge vor Technologie-PoC | Nutzer: „Erst Verträge. Den grundsätzlichen PoC haben wir ja schon.“; Altspiel belegt nicht automatisch Avalonia/WASM |
| B-12 | Codex beginnt/koordiniert hier; Claude erhält einzelne, abgegrenzte Aufgaben | Nutzeranweisung 08.12.2026, in #4 dokumentiert |
| B-13 | Kein Beads | ausdrückliche Nutzerkorrektur 08.12.2026: „Wir verwenden nicht beads!“, in #4 dokumentiert |
| B-14 | PLAN-C2 jetzt ausführen; Architektur, Verträge und Arbeitsmodell konsolidieren; Issue #5 wird an Claude übergeben | aktueller Nutzerauftrag 08.12.2026; autorisiert Dokumentenkonsolidierung als PR, keine allgemeine Implementierungs-/Mergefreigabe |
| B-15 | GitHub-Aufgaben ausschließlich über API, CLI oder MCP; Browserintegration nur für App-Tests | ausdrückliche Nutzeranweisung während PLAN-C2 am 08.12.2026; gilt ab dieser Anweisung |
| B-16 | CONTRACT-1 jetzt ausarbeiten | Nutzer am 08.12.2026: „setze CONTRACT-1 um.“; Auftrag/Abhängigkeiten in Issue #17. Keine zusätzliche Erlaubnis für den beauftragten Entwurf nötig; offene Fachfragen und finaler Baseline-Freeze separat ausweisen. |
| B-17 | Codex darf Copilot-Kommentare in PRs selbst resolven, wenn keine kritischen Anmerkungen vorliegen | Nutzeranweisung am 08.12.2026 während CONTRACT-1. Fachlich prüfen; erledigte/gegenstandslose Threads schließen, ungeklärte oder kritische Befunde offen lassen. Threadstatus ist keine fachliche Baseline-Freigabe. |
| B-18 | Erstes ausführbares Vertrags-/Regelprofil ist offen: beide Seiten kennen Karte und Einheiten vollständig; Sicht/Tarnung folgen als eigenes Profil | Nutzerwahl während CONTRACT-1 am 08.12.2026, Issue #17; C1-VIS. Keine Veröffentlichung der echten RNG-Zukunft oder interner Diagnosen. |
| B-19 | Erstes Missionsziel: Kern zerstören bei eigenem Überleben | Nutzerwahl während CONTRACT-1 am 08.12.2026, Issue #17; C1-OBJ-Zielauswahl. Kein pauschales Mitbestätigen von Mehrkern-/Gleichzeitigkeits-/Rollenregeln. |
| B-20 | Beide Seiten durchlaufen Bewegung → Feuer → GEV; eine Phase darf trotz verbliebener Aktionen beendet werden | Nutzerwahl während CONTRACT-1 am 08.12.2026, Issue #17; C1-TRN/C1-END. Konkrete Budgets und Einheitenzulassung sind getrennt. |
| B-21 | Copilot-Reviews nur manuell; doppelte CI-Läufe entfernen und Checks auf relevante Änderungen begrenzen; nötige Projektvorgaben anpassen | Nutzerfreigabe vom 08.12.2026, [CI-1 / Issue #26](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/26). PRs, Push nur auf main, manueller Start; internes Gate, Windows/Linux nach Diff, Infrastruktur-Negativproben bedingt. Unabhängiges Review bleibt erhalten; keine Produkt-/Vertragsfreigabe. |
| B-22 | FIR-D1…D5 / DMG-D1…D6 als fachliche Soll-Aussagen bestätigt; Einzelumfang in §1b | Auftraggeber-Wortlaut vom 08.12.2026, [Bestätigungsübertragung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/20#issuecomment-7524136156) und [Codex-Abgleich](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/20#issuecomment-7525078901); Nachführung ausdrücklich in [CONTRACT-1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525978671) beauftragt. Keine pauschale K1…K10-, Wert- oder API-Freigabe. |
| B-23 | PCG32 mit festgelegtem Seed-/Stream-Verfahren als erste Produktzufallsquelle gewählt | [Nutzerwahl 08.12.2026 in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603). Konkrete XSH-RR-/Initialisierungs-/W6-/Wireform in C1-DRAFT-6 ist technischer Reviewentwurf; kein Nachweis einer C#-Implementierung. |
| B-24 | ≥5:1-X, unter-1:2-NE und positiver Angriff gegen effektives D0-X ohne Zufallsziehung | [Nutzerwahl in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603); kein Dummywurf/Rohschritt. A0 inzwischen durch DP-04 als unzulässiger Beitrag beantwortet, weitere Zufallsursachen nach ausgewählter Regel. |
| B-25 | Direktes Feuer benötigt freie Sichtlinie auch im offenen Informationsprofil | [Nutzerwahl in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603). Supercover/Blocker und spätere Gebäuderegel in DP-05/12 bestätigt; keine pauschale OGRE-Übernahme. |
| B-26 | CONTRACT-1 mit vollständigen Feldern/Varianten und konkreten Entscheidungsvorlagen fortführen; disjunkte Claude-Parallelarbeit prüfen | Nutzerauftrag vom 09.12.2026, [Beleg in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7550168580). Autorisiert den Dokumentationsentwurf und Paketplanung, keine pauschale Regel-/C#-/Baselinefreigabe. |
| B-27 | Alle 26 Target-Typwerte mit den in DP-01 benannten acht Änderungen; keine pauschale Übernahme von HP/Alt-Budget/Tarnung | [DP-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7552865132); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-28 | Gelände-D, Straße als Overlay, D0-Stadt1, Treads ohne D; Objektdeckung später ergänzt | [DP-02](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7553036839); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-29 | Treads getrennte 5/6-Würfe je Waffe, Systemwerte/Bewegungsbänder und natürliche Zerstörung T0 + Waffen+Werkzeuge | [DP-03](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7554134562); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-30 | Positive Waffenbeiträge, NE verbraucht, A0 unzulässig; CRT-Kombinationen und U07-Tread-Ausnahme | [DP-04](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555225049); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-31 | Strikter Supercover; kein Durchziehen durch eigene Einheiten; freier gewählter Weg mit automatischem Vorschlag | [DP-05](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7555891775); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-32 | Beide Infanteriemodelle, Fahrzeuge ohne HP, ursachenspezifische Erholung | [DP-06](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7556112238); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-33 | U12/Forge-Kapazität, feste Infanteriekosten, Transfer/Feuerbereitschaft, geteilter Transportwurf und Notausstieg | [DP-07](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7557236850); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-34 | Kernmission/Überlebensmenge/Ergebnispriorität, eigene Aktivierungen/volle Runden, ganze Wellen/max. 3 Versuche, Once-Trigger und Budgetzählmenge | [DP-08](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559581798); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-35 | Offene Information für Mensch/KI, eigene Simulation/RNG; verdeckte Profile zurückgestellt; Browser≤Mittel | [DP-09](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7559715937); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-36 | NoClock-Standard oder PerActivation über 3 Phasen,120 s einstellbar, EndActivation-Timeout/Deadline; Pause/Save/Restore/Fallback | [DP-10](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579992731); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-37 | U16/U18-Material/Engineering, kein Terrainertrag, konkrete Reparatur; Bergung bei vollem Vorrat mit verfallendem Überschuss | [DP-11](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7581357667); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-38 | Artilleriebeobachtung, optionale CRT-Kombinationsbedienung inkl indirekt, U13-Fläche/Eigenbeschuss/Komponenten-/Wurfgruppen, Rammen mit Ende vor Zielfeld | [DP-12](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584904596); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-39 | Fahrzeugwracks und Gebäuderuinen getrennt; Deckung best-of×2/×3, Fahrzeugstopp, Gebäude/Ruine Sichtblocker, Räumen2 ohne Ertrag | [DP-12h](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7584777008); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-40 | Geländekosten/strikte Budgets, je eine Bewegung pro zulässiger Phase, U26 ohneGEV; Gefahrenmatrix und Straßenausnahmen | [MOV-REST](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585531656); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-41 | Genau eine Zielart Core/CoreAndDefenders/Elimination, Reserven nicht lebend; volle Rundenlimits und Prioritäten | [OBJ-REST](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7585778708); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-42 | Fünf gezielte Once-Geländeübergänge, Sprengung1; Brückeneinsturz mit explizitem System-Ganzverlust, Ladungsüberleben beim U12 und Versinken aller Reste | [TER-REST](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586150109); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-43 | Alle 26 ganzzahligen Standard-Aufstellungspreise, U04/U15 je anfänglichemS; erste versionierte Spieltestpreise ohne Balance-/Rabattnachweis | [PTS-01…03](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586566705); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-44 | Weicher gemeinsamer KI-Phasentopf Gering 250/Mittel 2000/Stark 10000/Trainiert 2000 ms; min(Uhrrest), kein Replan-/Resume-Reset, Pause stoppt Suche | [AI-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7586828294); alle Teilbelege und genauer Umfang in [Baseline §9](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline). |
| B-45 | Keine geplanten PR-Prüftasks; Nutzer wünscht ereignisbasierte Hooks | [Nutzeranweisung in #4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4#issuecomment-7554422895). Kein funktionierender Hook nachgewiesen; keine Überwachung behaupten. |
| B-46 | FR-01: U19/U23/U24 ohne HP, D deaktiviert, weiteres D/X zerstört, normale Combat-Erholung; Disabled blockiert weiter Sicht, beobachtet nicht. Keine Fahrzeugreparatur/Truppen-/Wrackrolle, gewählte Ruinenfolge | [Auftraggeberbestätigung 10.12.2026](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588030430). Fahrzeug-/Gebäudekategorie bleibt getrennt; keine Implementierungs-/Baselinefreigabe. |
| B-47 | FR-02: Eigenbeschuss-U13 gegen eigenes Fahrzeug/Gebäude sofort Disabled, nächste eigene Aktivierung auslassen, Beginn der folgenden automatisch erholen; bestehende vorzeitige Fahrzeugreparatur erlaubt, keine Rechte-/Readiness-Rückgabe, Gebäude unreparierbar | [Auftraggeberbestätigung 10.12.2026](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588136920). Kein zusätzlicher Erholungswurf; Infanterie-/Systemmodelle unverändert. |
| B-48 | FR-03 Option B: reine Vorschau eigener sichtbarer lebender Einheiten auch während Gegnerzug/Pause/nach Partieende; getrennt von aktuellen Aktionen, ohne Vormerkung/Ressourcen-/RNG-/Uhrwirkung oder zusätzliche KI-Planungszeit; Abfragen begrenzen/cachen/versionieren | [Bestätigung und ausdrücklicher Nachführungsauftrag 10.12.2026](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7588460026). Technische Feld-/Query-/UI-Ableitung bleibt Reviewentwurf, keine zusätzlichen Informations-/Pausenrechte oder Implementierungsfreigabe. |
| B-49 | S-01: Beginn-Ereignisse laufen vor dem einzigen Wellenfenster eines eigenen Beginns. Beim Öffnen freigegebene fällige Wellen dürfen noch im selben eigenen Zug eintreten; erst im Fenster freigegebene Wellen frühestens im nächsten eigenen Zug. Teilnehmer beim Öffnen fest, kein zusätzlicher Scan/Versuch, Warten auf Freigabe verbraucht keinen Versuch | [Auftraggeberantwort 11.12.2026 in #48, S-01 Empfehlung A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390). Fachliche Wahl; die technische Stufenfolge C1-START ist ein Kandidat (siehe 1d), keine persönlich gewählte Wireform. |
| B-50 | S-02: Mindeststart vor dem ersten Beginn. Core/CoreAndDefenders brauchen eine tatsächlich vorhandene Angreifer-Anfangstruppe (leerer Angreifer wird abgelehnt); der Verteidiger braucht den gültigen Kern, aber keine zusätzliche Truppe. Elimination bleibt beidseitig. Getragene Truppe zählt, Reserve und Gebäude allein nicht | [Auftraggeberantwort 11.12.2026 in #48, S-02 Empfehlung A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/48#issuecomment-7617834390). CAD ohne Verteidigertruppe erfüllt diese Teilbedingung bereits, der Kernauftrag bleibt. Fehlerpfad/Codes sind technischer Kandidat (1d). |
| B-51 | S-03: Zeitbedingungen in All/Any sind Grenzereignisse. AtActivation ist nur im passenden vollständigen Begin-/End-Kontext des konkreten Sitzes und der exakten eigenen Aktivierungsnummer wahr, danach wieder falsch; keine gespeicherte „war einmal wahr“-Bedingung. Innerhalb derselben Kette dürfen später eintretende andere Bedingungen All noch erfüllen; Any kann außerhalb über seinen anderen Zweig auslösen, sofern das Once-Ereignis nicht erledigt ist | [Auftraggeberantwort 11.12.2026 in #50, S-03 Empfehlung A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/50#issuecomment-7619598212). Kein „ab Zug“-Tag, keine zusätzliche Wireform; Query/Save/Load/Restore erzeugen keinen Zeitpunkt. |

### 1a. Überlieferte Aussagen und heutiger Bestätigungsstatus

| ID | Überlieferte Festlegung | Status / Auswirkung |
|---|---|---|
| B-4 | Zeit pro Spielerrunde, kein absolutes Zeitkonto; ursprünglich überliefert | Durch [DP-10a](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7579677128) jetzt ausdrücklich konkret bestätigt: Zeit pro eigener Aktivierung über alle Phasen, NoClock/PerActivation,120 s einstellbar, kein MatchBudget. B-5 bleibt getrennt. |
| B-5 | Zuerst Regelspezifikation, danach Verträge finalisieren | Claude überliefert „D5 Zuerst Spec“; U-15 offen, nicht durch PLAN-C2 als zusätzlich bestätigt ausgeben |
| B-8 | Tracking soll von mehreren Rechnern/Agenten zugreifbar sein | ursprüngliche Formulierung von Claude überliefert; Ziel durch B-7 gedeckt, konkrete Nutzung von GitHub in #4 dokumentiert |

**Empfohlene kombinierte Reihenfolge:** Spezifikationskern und fachliche Prüfung -> Vertragsbaseline -> Stackvalidierung
vor produktiver Clientarbeit. Sie verbindet B-11 mit B-5, bleibt hinsichtlich der nur überlieferten Ergänzung U-16.
Dokumentationsentwürfe und beauftragte Reviews dürfen vorher entstehen; kein neuer Grundsatz-PoC des Spiels nötig.

### 1b. Bestätigtes FIR-/DMG-Soll und seine Grenzen (B-22)

Quelle/Bestätigung: die in B-22 verlinkten GitHub-Belege. Fachliche Zustimmung ist von geprüfter Spezifikation,
technischem Entwurf und produktivem Baseline-Freeze getrennt. Historische Statusköpfe in #20 sind insoweit überholt;
keine neue Einzelbestätigung bereits beantworteter Aussagen erforderlich.

| ID | Bestätigter Umfang | Weiter konkret / offen |
|---|---|---|
| FIR-D1 | Stabile maschinenlesbare Fehlercodes; interne Prüf-/Rückgabereihenfolge kein Vertrag; getrennte Query, erneute Prüfung bei Ausführung | Konkreter Codekatalog/Mehrfachgrund-Policy. Query bleibt für denselben Sitz/Zustand korrekt, reserviert keine spätere Annahme. |
| FIR-D2 | Reichweite in Hexschritten, keine zusätzliche Mindestreichweite | Reichweite 0 ohne Gegner im selben Feld ist eine Belegungsannahme, keine unabhängige Feuerregel; Rammen/Absitzen/Stacking und konkrete Geometrie gesondert. LOS-Pflicht inzwischen B-25. |
| FIR-D3 | Feuer nach Bewegung bei Zulässigkeit; mehrere Feuerbefehle und Waffen; Zusammenfassen zulässiger Beiträge | Berechtigte Einheiten/Waffen, Zielarten, Budgets, Munition und Teilangriffe aus UNT/WPN/Profil. Keine Bestätigung beliebiger Kombinationen oder Einmal-Grenzen. |
| FIR-D4 | Deaktivierte Gegner beschießbar, eigene Einheiten keine direkten Ziele; Kollateral nach Wirkungsregeln, Transport nicht pauschal immun | Konkrete Transport-/Flächenregeln in eigenem Umfang; kein pauschaler Katalogzwang für die erste Baseline. |
| FIR-D5 | Rules bestimmt zulässige Ziele, KI wählt ihre Ziele | Keine Grundregel „immer nächstes Ziel“ und keine bereits gewählte KI-Strategie. |
| DMG-D1 | Verteidigerfreundliche Klassen 1:2, 1:1, 2:1, 3:1, 4:1; unter 1:2 NE; ab 5:1 X ohne Wurf; OGRE-Tabellenmodell | K1 ist belegte Alt-Abweichung: 1:1 bei physischem W6=5 ergibt im gewählten Modell X. Keine zusätzliche Zellfreigabe, gewünschte GOBLIN-Ausnahmen ausdrücklich benennen. |
| DMG-D2 | Effektives D nach Typ/Feld; fehlendes effektives D Importfehler, fehlender Modifikator lässt gültiges Grund-D unverändert; positives A gegen bewusstes D0 automatisch X ohne abweichende Sonderregel | Typ-/Terrainwerte durch DP-01/02 und Objektdeckung durch DP-12 gewählt; unbekannte IDs/fehlendes Grund-D sind kein Modifikator-Fallback. A0-Beiträge durch DP-04 unzulässig; Ziehverbrauch B-24. |
| DMG-D3 | Versionsgebundene Reproduzierbarkeit aus geschlossenem Start, Seed und vollständigem aktuellem RNG-Stand; keine alte JS-Replaykompatibilität, keine jetzige versionsübergreifende Zusage | Generator inzwischen B-23; technische Verfahren/Checkpoint-/Wireform reviewen. Migration später konkretisieren. |
| DMG-D4 | Gewöhnliches D deaktiviert, weiteres D zerstört; Infanterie verliert Trupps; Erholung nach Ursache/Zugfolge einschließlich Gelände-Erholungswurf; Goblin-Komponenten statt universeller Gesamt-HP-/Deaktivierungsregel | Genaue Aktivierungs-/Phasengrenzen und Werte aus #22/#23. X zerstört angegriffene Einheit/Komponente; Alt-Ist dokumentiert Tread-Regel/Werte/Zerstörungskriterien in WPN R-WPN-003 und UNT R-UNT-005 (#31); deren ausgewählte v3-Werte/Tread-Sonderregel/Zerstörungskriterium stehen in DP-03, Erholung in DP-06; FR-01/02 inzwischen ausdrücklich bestätigt (B-46/B-47), ohne Fahrzeug-/Gebäude-/Infanterie-/Systemmodelle gleichzusetzen. |
| DMG-D5 | Auftrag, ein zusammenfassendes Ereignis pro Angriff und geordnete Änderungsereignisse mit Beteiligten, Waffen, Quoten/Wurf oder Automatikgrund und Folgen vorzuschlagen | Name/Felder, Autorität, Projektion, Replay-/Savegame-Rolle sind technische Entwürfe. B-22 entscheidet sie nicht. |
| DMG-D6 | Eigenständiger Transportkatalog; Grundvertrag soll Träger, Passagiere und Angriffsfolgen identifizieren können | Transport-Ist in [trp.md](spec/trp.md), R-TRP-001…007 aus gemergtem #32 integriert; konkrete v3-Übernahme durch DP-07 erfolgt. Kapazitäten/Feuer/Deckung/Folgen im Kandidaten §9, kein pauschal transportfreier Pflichtumfang. |

SPEC-C2 einschließlich [PR #28](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/28) @
`349a7d51a619ad71e6522b41cca86de58385f856` ist als Dokumentationsstand integriert.
[Gezieltes Review](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/28#issuecomment-7525827252) erledigt den
P2-Befund zum dokumentierten UI-v2-Standardpfad. Kein Gesamtnachweis aller Altpfade, kein Test-/Browserlauf und kein
normativer Regel-/API-Freeze. Vertragsableitung und offene Auswahl: [contract-baseline.md](contract-baseline.md).

### 1c. Konsolidierung vom 10.12.2026

B-27…44 übernehmen die ausdrücklich bestätigten Einzelpakete, nicht jede frühere Empfehlung.
[Ausgewählte Regeln und sämtliche Teilbelege](contract-baseline.md#9-entscheidungsunterlagen-zur-vollständigen-baseline).
Spätere Korrekturen: getrennte Tread-Würfe; Fahrzeuge ohne HP; kein Durchziehen durch eigene Einheiten;
Ramm-Ende vor Ziel; Wrackdeckung/Bewegungsstopp; Gebäuderuinen und Gebäude-Sichtblockade;
Bergen bei vollem Vorrat; Ganzverlust/Versinken beim Brückeneinsturz. Frühere Vorlagen dafür sind überholt.
C1-DRAFT-7 und die anschließende FR-Nachführung C1-DRAFT-8 migrieren statt paralleler Alt-/Neuverträge.

**Keine Freigabe von Code/Implementierung/ContractVersion/Freeze.** Technische Formen bleiben unabhängig zu prüfen.
Die im Schlussabgleich gefundenen [FR-01…03](contract-baseline.md#fachliche-restfragen-aus-dem-schlussabgleich)
sind durch B-46…B-48 ausdrücklich beantwortet. C1-DRAFT-8 migriert das gemeinsame Disabling-Modell für
Fahrzeuge/Gebäude, die Eigenbeschuss-Erholung mit Reparaturausnahme und getrennte reine Areas-Vorschauen.
Keine offene Fachfrage daraus durch technische Defaults ersetzen oder erneut pauschal zur Freigabe stellen.
Technische Tags/Felder/Hostpause-/Querygrenzen benötigen weiterhin unabhängiges C1-OPEN-08-Review.
Preise sind erste Spieltestwerte; KI-Budgets weiche Startwerte. Weder Balance noch Browserlaufzeit sind nachgewiesen.
SPEC-Sollnachführung in Claudes Bereich und unabhängiges C1-OPEN-08 getrennt von diesem Codex-Selbstabgleich.

### 1d. Nachführung vom 11.12.2026 (DOC-SYNC #52)

**Fachlich bestätigt (Auftraggeber, 11.12.2026):** B-49 (S-01), B-50 (S-02), B-51 (S-03), jeweils mit Primärbeleg
in #48 bzw. #50. Sie ergänzen DP-08 und ersetzen keine frühere Wahl. SPEC-Nachführung in `trn.md`, `obj.md`, `wpn.md` (#52).

**Technische Kandidaten, keine persönlich bestätigte Wireform:**
- **C1-START** (Version 0, `initialEvents`, Checkpoint0, Beginnstufen 1…6, Mindeststart-Prüfung, `Boundary` ohne `AfterStep`):
  in [PR #49](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/49) integriert (main `87ff040`); [unabhängiges Delta-Review](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/49#issuecomment-7619836849) ohne P1/P2. Das ist
  ein Dokumentationskandidat im Vertragsentwurf, kein Freeze, keine ContractVersion, keine Implementierung.
- **C1-U13** (Ziehungsfolge der Flächenrakete: Zentrum, dann C1-GEOM-Nachbarindizes 0…5, je Feld UnitId; Readiness-Vergleichswert 0;
  GEV auch ohne Hauptbewegung im Vertragstext): [PR #51](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/51), beim Nachführen (11.12.) Draft auf Head `21d2a1f`, inzwischen mit Head `33bc17e` als `e7d01e2` integriert (siehe §1e);
  [unabhängiges Review](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/51#issuecomment-7620921154) ohne P1/P2. Behandlung wie oben: technischer Kandidat, keine Fachwahl.
- Der [unabhängige SPEC-Soll-Abgleich](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/47#issuecomment-7619984154) (gewählte/bestätigte Soll-Zeilen, keine Vollprüfung historischer Ist-Belege) ist geschlossen im benannten Umfang.

**Weiter offen (nicht schließen):** C1-OPEN-08 insgesamt, die Primärcode-Reihenfolge mehrerer innerer fachlicher Ablehnungsgründe,
Rules-private Schemas, Laufzeit-/Konformitäts-/Leistungsnachweise und ein benannter Baseline-Freeze.

### 1e. Nachführung vom 12.12.2026 (DOC-SYNC-2)

Keine neuen B-/O-Kennungen; B-49…51 und alle früheren Einträge sind unverändert.
Stand main `79eef1d` (nur Dokumentation, keine Implementierung):

- Integriert: PR #51 (`e7d01e2`, C1-U13/CT-100), #53 (`6ed0126`, DOC-SYNC #52), #55 (`762c69e`, C1-CODE), #57 (`30227d1`, C1-VERSION/C1-BASE),
  #59 (`1837df1`, G-02-Status) und #60 (`79eef1d`, G-02-P3-Nachtrag A…E). Alle technischen Formen bleiben **Kandidaten**; keine persönlich gewählte Wireform.
- Unabhängige Reviews im jeweils benannten Umfang: [C1-U13/CT-100](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/51#issuecomment-7621431237), [C1-CODE](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/55#issuecomment-7622248623),
  [C1-VERSION/G-01](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/57#issuecomment-7624741847), [G-02/C1-REV-D](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/58#issuecomment-7625628071), [P3-Nachtrag](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/60#issuecomment-7626629252).
- Die „Weiter offen“-Liste aus §1d ist damit überholt für: Primärcode-Reihenfolge mehrerer Ablehnungsgründe (Kandidat C1-CODE) und Typ-/Operations-/Informationszusammenhang (G-02). Noch offen: der persönliche Baselinebeschluss
  G-04 am konkreten Stand ([#56](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/56)), ein redaktioneller P3 zum Ablehnungscode bei fremdem Simulationszustand (P3-F), Rules-private Schemas und alle Implementierungs-/Konformitätsnachweise.
- Die SPEC-Dateien tragen dazu je einen Stand-Absatz und gezielte „Nachführung 12.12.2026“-Zusätze an den betroffenen `Offen (Soll)`-Zeilen. Ältere Offen-Zeilen können historisch sein und sind nach Beschluss bzw. Profilumfang auszuwerten. Beantwortet bzw. technisch ausgearbeitet sind insbesondere GEV-Phase (DP-08b/B-20; MOV-REST/FT02 regeln die Bewegungsberechtigung getrennt) und der Fehlercode-Satz (C1-CODE, Kandidat bis G-04); K9 entfällt für gewähltes Rammen, Überrennen und gemischte Gegnerbelegung sind zurückgestellt (außerhalb des Umfangs). Spezialinfanterie, VIS/Tarnung und die historisch fehlende Einzelbestätigung jeder CRT-Zelle sind Belegvorbehalte bzw. Erweiterungsumfang, keine Blocker der Baseline; ein konkreter Gegenfall ist gesondert zu benennen.

## 2. Architektur- und Arbeitsvorschläge

Kein Eintrag dieser Tabelle ist durch seine Aufnahme automatisch freigegeben.
Eine spätere Freigabe verweist auf Umfang und Commit und kann einzelne Vorschläge ausnehmen.

| ID | Vorschlag / Empfehlung | Prüfstand |
|---|---|---|
| V-1 | GitHub Issues/PRs als Tracking, wenige Pflichtfelder, Unter-Issues optional | in #1 empfohlen, in #4 als aktueller Arbeitsweg dokumentiert; kein Beads gemäß B-13 |
| V-2 | .NET 10 und Avalonia; alternative UI-Technologie nach Stacknachweis bewerten | .NET SDK 10.0.404 durch BOOT-0 #10 freigegeben und Windows/Linux-geprüft; Avalonia/UI-Wahl weiterhin offen, U-1/U-13 |
| V-3 | Eine Contracts-Assembly statt separater Domain; Rules besitzt konkreten Zustand, Contracts nur opake Abstraktion | Entwurf; Fakebarkeit/Mutabilität in CONTRACT-1 prüfen |
| V-4 | KI nur PlayerView plus sichtbasierter Simulator | Informationsgrenze DP-09 bestätigt; technische Simulatorformen/Chance-Granularität C1-OPEN-08, verdeckte Annahmen später. |
| V-5 | Eingebetteter autoritativer Host; gleiche logische Session lokal/remote | Entwurf; Loopback-Test geplant |
| V-6 | Uhr/serieller Ablauf in Runtime, Timeout als Systembefehl, hostbestimmte Pause | DP-10 fachlich gewählt; Implementierung/Grenzordnung/Restore C1-OPEN-08, keine Uhrmessung in Rules. |
| V-7 | Selbsttragender Replay-Startsnapshot mit Mission und effektiven Definitionen | Review #3; Format/Größe/Kanonisierung noch zu prüfen |
| V-8 | Stabile Regel-IDs, Profil/Soll/Herkunft/Prüfstatus/Freigabe | DP-01…12 und Restpakete gewählt, nachvollziehbare Sollnachführung der Ist-SPEC noch abzugleichen; technische Baseline nicht eingefroren. |
| V-9 | Rollen bei Bedarf, zunächst höchstens zwei schreibende Aufgaben | ersetzt frühe Schätzung von 2–4 Schreibern; konkrete Dateien je Auftrag |
| V-10 | Entwickler und unabhängiger Reviewer verschiedener Anbieter | Prozessnachweis; keine Identitätsgarantie bei gleichem Konto |
| V-11 | Freigabe mit Person/Datum/Umfang/Stand; später CI-Diffprüfung und Owner-Review | manuell, solange technische Durchsetzung nicht nachgewiesen; Label allein reicht nicht |
| V-12 | Abschließendes CI-Gate mit intern nach Änderungsumfang ausgewählten Checks | BOOT-0 Windows/Linux positiv/negativ geprüft; B-21 / CI-1 begrenzt Auslöser und Prüfungen, Copilot nur manuell. Tatsächliche Nachweise in #26; vertrauenswürdige Scope-/Ownershipsperre damit nicht nachgewiesen |
| V-13 | AGENTS als gemeinsame Regeln, CLAUDE importiert; weitere Adapter nur nach Bedarf/Nachweis | Loader-/Wechseltest O-7 offen; keine projektspezifische lokale Sondervoraussetzung |
| V-14 | Zunächst Standard-dotnet-Befehle, kein eigenes doctor/verify-Buildwerkzeug | Solution und Restore-/Build-/Testbefehle durch BOOT-0 vorhanden, README; keine Spiel-/Vertragstests daraus ableiten |
| V-15 | SDK/Roll-forward, Paketauflösung/Lockdateien und passende Windows/Linux-Prüfungen versionieren | BOOT-0-Nachweis in #10/#14; WASM/Stack und tatsächlicher Agentenwechsel weiterhin offen; Devcontainer optional |
| V-16 | Wechseltest mit frischem Clone, anderem Rechner/Agenten, Repo plus verlinkten Issues/PRs | nicht durchgeführt |
| V-17 | Daten-/API-/Abhängigkeitsdoku aus Quellen generieren, Semantik/Begründungen handschreiben | noch keine Generierung vorhanden |
| V-18 | Vertragsmigration zusammenhängend über betroffene Konsumenten, kein ungeplanter Parallelbetrieb | Versionierung/Kompatibilitätsmatrix vor Baseline festlegen |
| V-19 | Deklarative Missionstrigger, getrennte UI-/Game-Templates, KI-Profile als Daten | Vokabular aus freigegebener Spezifikation ableiten |
| V-20 | Browser-KI kooperativ in begrenzten Schritten, keine Echtzeit-Hardlimit-Zusage | Performance/Abbruch noch nachzuweisen; gilt auch für Simulator/Inferenz |
| V-21 | Atomarer Snapshot/Stream, lückenlose Wiederaufnahme, definierte Idempotenz | PLAN-C2 präzisiert Cursor vs. StateVersion als Entwurf, noch kein Protokollfreeze |
| V-22 | Desktop-/Browserköpfe komponieren Clientbibliothek und lokalen Host | geplante Referenztabelle in contracts.md; Server später eigener Composition Root |
| V-23 | Kritische Prüfung aller Änderungen, Aufwand skalieren; persönliche Freigabe gemäß B-6 | Kleinfix gegen bestätigtes Soll, kein heimliches Regeldesign |
| V-24 | Bezeichner Englisch, Dokumentation Deutsch | Stilempfehlung, Nutzerbestätigung offen |
| V-25 | Planungsübernahme mit erreichbarer Historie; Einstieg auf Standardbranch | PLAN-C2/SPEC-A/B/BOOT-0 integriert; abgeschlossene vollständig integrierte Branches geprüft bereinigt, Historie erhalten; Nachweise #4 |
| V-26 | Allgemeine KI-/Trainingsbibliotheken im Monorepo | separater unfreigegebener Vorschlag in ai-platform.md; Empfehlung: nach der vollst?ndigen Integration in M5 (WALK-1, #102) neu bewerten |
| V-27 | Codex führt, Claude erhält gezielte Pakete und Reviews | Führung durch B-12 beauftragt; konkrete spätere Modulzuweisungen bleiben Vorschläge |
| V-28 | Baseline erst nach Spezifikationsprüfung, Review und Nutzerfreigabe; danach Fakes/Tests und konkrete Konsumentenaufträge | ersetzt zirkulären Freeze aus Claudes Arbeitspaketentwurf; keine Freigabe durch bloße Fake-Verfügbarkeit |
| V-29 | Veraltete Beanspruchung aktiv klären und Übernahme dokumentieren | kein automatischer 24-Stunden-Verfall |
| V-30 | CONTRACT-1 C1-DRAFT-8: migrierter Feld-/Variantenkatalog, gewählte DP/Restpakete und FR-01…03, CT-01…59/FT-01…27 | [Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17), [Kandidat](contract-baseline.md). Fachentscheidungen B-27…44/B-46…48; unabhängiges C1-OPEN-08/benannte ContractVersion fehlen. Keine produktive API-Baseline. |
| V-31 | Historische Erstprofil-A-Vorlage mit fünf Typen | Nicht als Pflichtumfang gewählt. [Archivstand](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/7c8460cd58982bcb56f1437a8d18b394c9b4d964/docs/contract-baseline.md#konkrete-auswahlvorlage-erstprofil-a); gewählte Vollausarbeitung B-26…44 ersetzt heutige Fünf-Typen-Grenze. |

## 3. Offene Entscheidungen

| ID | Frage | Zeitpunkt / Empfehlung |
|---|---|---|
| O-1 | UI-Stack, insbesondere Avalonia? | nach STACK-1, vor produktiver Clientarbeit |
| O-2 | Persistentes zuletzt-gesehen-Wissen/Marker für Mensch/KI | DP-09: verdeckte Profile/Marker zurückgestellt; keine Blockade des offenen Profils, vor verdeckter Baseline wieder aufzunehmen. |
| O-3 | Annahmen bei verborgenen Gegnern/Zufall/Simulation | DP-09 offene Informations-/eigene Such-RNG-Grenze gewählt; HiddenModel zurückgestellt, technische Granularität C1-OPEN-08. |
| O-4 | Zeit/Timeout/Pause/Disconnect/Sitztypen/Grenzreihenfolge | Durch DP-10 und AI-01 fachlich beantwortet; technische Umsetzung und Tests ausstehend, nicht erneut pauschal fragen. |
| O-5 | Content-/Assetquelle, Übernahmen, Größe und ggf. LFS? | konkreter Contentauftrag |
| O-6 | Welche Alt-Fixtures sind bestätigte Soll-Orakel? | je Regel bewusst übernehmen/korrigieren/ändern |
| O-7 | Welche Claude-/Codex-/Copilot-Oberflächen und Versionen werden unterstützt? | vor Wechseltest; tatsächliche Loader nachweisen |
| O-8 | Ganzzahlige axiale Koordinaten und Contentumrechnung? | Entwurf, vor IF-01-Baseline bestätigen |
| O-9 | Interne Zustandsrepräsentation/Copy-on-Write? | funktional nach außen vorgeschlagen, Performance messen |
| O-10 | Falls Training beauftragt: Trainer-/Modellformate und Toolchain? | nicht Voraussetzung des ersten Kerns |
| O-11 | Falls allgemeine KI-Plattform beauftragt: Namensraum Tdc.* und Umfang? | gesonderte Priorisierung/Folgenabschätzung |

Die folgenden historischen Erstprofilfragen sind im ausgewählten Umfang beantwortet. Auch FR-01…03 sind
inzwischen ausdrücklich gewählt; C1-OPEN-08 bleibt technisches Review. Keine erneute Frage nach bestätigtem Soll.

| ID | Frage | Zeitpunkt / Empfehlung |
|---|---|---|
| O-12 | Erstumfang Einheiten/Waffen/Gelände/Sonderregeln | DP-01…12/MOV/TER/OBJ-REST gewählt (§9), Profil A keine Pflicht. FR-01…03 durch B-46…48 gewählt, technische Ableitung/Profilmanifest reviewen; keine neue pauschale Alt-Ist-Abnahme. |
| O-13 | Schaden/Erholung/effektive Werte | DP-02/03/06/07/11 und MOV-REST gewählt; FR-01 Gebäude-D und FR-02 Eigenbeschuss-Erholung durch B-46/B-47 gewählt, keine HP-Rückkehr; technische Zustands-/Recoveryform reviewen. |
| O-14 | Kernzahl/Rollen/Gleichzeitigkeit/Start/Zielprüfpunkt | DP-08/OBJ-REST: genau ein markierter Kern bei Kernzielen, drei geschlossene Zielarten, vollständiger Schritt/Missionskette vor Ziel/Limit. Start/Aktivierungsbeginn durch B-49…51 (S-01…03) fachlich beantwortet; technische Form C1-START ist Kandidat (1d), C1-OPEN-08 bleibt für das Gesamtreview offen. |
| O-15 | A0 insbesondere gegen D0 | DP-04: jeder A0-Beitrag unzulässig, auch gegen D0, ohne Verbrauch/RNG. Positives A/D0-X unverändert bestätigt. |
| O-16 | LoS/Blocker/Belegung/Pfad | DP-05/12/MOV-REST bestätigt, Gebäude-/Ruinenergänzung beachten. Koordinaten-/exakte Supercover-Implementierung C1-OPEN-08/O-8. |

## 4. Bisher verworfene oder nicht gewählte Ansätze

Die folgende Historie bewahrt Gründe. Sie ersetzt keine fehlende Nutzerfreigabe.
Neue Bewertung ist bei neuen Anforderungen möglich; sie wird als solche dokumentiert.

| ID | Ansatz | Grund / Status |
|---|---|---|
| X-1 | Zwölf feste Agentenrollen von Anfang an | unnötige Pflege; kleine auftragsbezogene Aufteilung |
| X-2 | Eigene Workflow-Engine/zusätzlicher Tracker | Issues/PRs genügen; Beads durch B-13 ausdrücklich ausgeschlossen |
| X-3 | Technologie-PoC vor Verträgen | widerspricht B-11; Stackvalidierung vor produktiver Clientarbeit bleibt vorgesehen |
| X-4 | Eigene ADR-/Berichtsdatei für jeden Zwischenstand | kompaktes Register und erreichbare Git-Historie bevorzugt; keine Geschichtslöschung |
| X-5 | Altrepo als gekoppelte Laufzeitabhängigkeit/Submodul | nur Referenz; kuratierte Daten/Fixtures mit Herkunft kopieren; Quellenlinks sind erlaubt |
| X-6 | Vorsorgliche Leerprojekte/Obsolete- und Parallelpfade | erst bei Bedarf; Migration mit Konsumenten |
| X-7 | Subjektive Zahlenbewertung der Entwürfe | kein belastbarer Entscheidungsmaßstab |
| X-8 | Separate Domain-Assembly sofort | V-3 als schlankere Alternative vorgeschlagen, nicht irreversibel verboten |
| X-9 | Dauerhafte Branches pro Anbieter statt pro Auftrag | kollidiert mit wechselnden Rollen; aktuelle Aufgabenbranches |

## 5. Unsicherheiten und Nachweise

| ID | Offener Nachweis / Wirkung |
|---|---|
| U-1 | UI-Stack/Browserrendering, Größe, Startzeit, Eingabe; keine Stackmessung vorhanden |
| U-2 | Kooperative KI-/Simulator-/Inferenzschritte im Browser ausreichend kurz? |
| U-3 | Praktische Kapazität für parallele Arbeit; keine festen Kontingente angenommen |
| U-4 | Tatsächlicher Instruktionsstand je Oberfläche und Wechseltest |
| U-5 | Vertrauenswürdige Freigabe-/Scopequelle weiterhin nicht technisch durchgesetzt. CI-1 / #26 entfernt ausdrücklich autorisiert nur die automatische Copilot-Regel; vorhandene PR-Pflicht und Force-Push-Schutz bleiben erhalten. Persönliche Copilot-Automatiken separat prüfen. |
| U-6 | Aufwand/Umfang des fachlichen Spezifikationskerns und Buchprüfung |
| U-7 | Übernahmefreigaben für Namen/Assets vor Veröffentlichung/Verwendung; keine Rechtsbewertung durch PLAN-C2 |
| U-8 | Replayformat/-größe, Kanonisierung und dauerhafte Interpretierbarkeit |
| U-9 | Gedächtnis-/Markerregeln für verdeckte Profile zurückgestellt; DP-09 bestätigt gleiche offene Information für Mensch/KI. |
| U-10 | DP-10/AI-01-Uhr-/Budgetpolicy gewählt; Spielbarkeit großer Aktivierungen und Einhaltung weicher Budgets/Abbruchlatenz nicht gemessen. |
| U-11 | Offener Simulator getrennt von echter RNG bestätigt; technische Informations-/Chance-Grenzen unabhängig prüfen, verdeckte Modelle später. |
| U-12 | Zustands-/Suchkosten und unveränderte Vorzustände |
| U-13 | SDK-/Paket-/Windows-/Linux-Buildnachweise durch BOOT-0 #10 vorhanden; WASM-/Stack- und tatsächlicher Rechner-/Agentenwechsel weiterhin nachzuweisen |
| U-14 | Umfang/Größe/Quelle zu übernehmender Assets und Modelle |
| U-15 | B-4 durch DP-10 konkret bestätigt, nur überlieferter B-5-Status bleibt offen; keine pauschale historische Bestätigung. |
| U-16 | Kombinierte Reihenfolge aus B-5/B-11 vor Produktarbeit bestätigen |
| U-17 | Sichere explizite Übernahme bei inaktiven Bearbeitern; keine automatische 24h-Freigabe |
| U-18 | BOOT-0 pinnt SDK 10.0.404 ohne Roll-forward; spätere Updates bewusst prüfen, keine Herabstufung aus einem lokalen Installationsstand ableiten |
| U-19 | Optionale Modellinferenz im Browser, Laufzeit/Format/Größe; nicht nachgewiesen |
| U-20 | Quellzugriff/Commitbindung je Extraktionsauftrag; #5 verlangt den konkreten Originalcommit |
| U-21 | C1-DRAFT-8 konsolidiert DP-01…12/MOV/OBJ/TER/PTS/AI und gewählte FR-01…03. Unabhängiges C1-OPEN-08 sowie SPEC-Sollabgleich fehlen. CT/FT nur spezifiziert, nicht bestanden; keine Produktbaseline. |

## 6. Reviewnachverfolgung

Issues [#1](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/1),
[#2](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/2),
[#3](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/3) und
[#4](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/4) dokumentieren Befunde und Prüfaufträge.
Ihre Aufnahme in einen Entwurf bedeutet „dokumentarisch adressiert“, nicht „technisch bestanden“.
Schließen erst nach tatsächlichem Review und verbleibendem Abnahmeumfang; PLAN-C2 schließt sie nicht automatisch.

Dokumentarisch präzisiert: Übergabe/Instruktionsstand, explizite Übernahme, Freigabegrenzen, Fake-/Baseline-Reihenfolge,
Replay-Startdaten, Sessionwiederaufnahme, kooperative KI und Composition Roots. Offen bleiben die oben genannten
Nutzerentscheidungen und Spiel-/Laufzeitnachweise. BOOT-0s Infrastruktur-/Architekturnachweise in #10/#14 sind davon
getrennt; [CONTRACT-1](contract-baseline.md) führt neue erwartete Prüffälle auf, ohne sie als ausgeführt auszugeben.
