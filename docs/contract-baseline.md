# CONTRACT-1 · Baseline-Kandidat und fachliche Entscheidungen

Stand: 2026-12-09. Auftrag: [Issue #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17).
**Ausarbeitungsstand C1-DRAFT-6; keine produktive Vertragsbaseline.**
Die Ausarbeitung ist beauftragt. Fachliche Zustimmung, unabhängiges Review und Konformitätsnachweise haben eigene Status.
Dieser Kandidat enthält konkrete Vorschläge und die unten ausdrücklich bestätigte fachliche Teilwahl;
er erhebt weiteres Alt-Ist nicht durch Aufnahme zum Soll.

## 1. Grundlage und Abnahmegrenze

- Integrationsbasis nach Synchronisierung: `3fee591cc5c5b0f9a19e513bb255aa92bd87fa37`, einschließlich BOOT-0, SPEC-B-Korrektur,
  CONTRACT-1-Entwürfe #19/#29, SPEC-C2 #25/#28, CI-1 #27 sowie SPEC-D #30, SPEC-E #31 und SPEC-F #32.
  Der Vertragsnachtrag ändert die beiden Vertragsdokumente und `decisions.md`; integrierte SPEC-Dateien bleiben unberührt.
  Auftrag/Umfang: [Fortsetzung in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525978671).
- TRN/OBJ: [SPEC-A](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/5), Ist-Kandidaten.
- MOV/TER/LOS: [SPEC-B](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/9); Korrektur-PR
  [#16](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/16) integriert, die drei beanstandeten Stellen im Diff nachgeprüft.
- FIR/DMG: [SPEC-C2-Nacharbeit / PR #28](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/28) integriert,
  geprüfter Quellstand `349a7d51a619ad71e6522b41cca86de58385f856`:
  [FIR](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/349a7d51a619ad71e6522b41cca86de58385f856/docs/spec/fir.md),
  [DMG](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/349a7d51a619ad71e6522b41cca86de58385f856/docs/spec/dmg.md).
  Bestätigte Soll-Aussagen aus [#20](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/20) bleiben vom Alt-Ist getrennt.
  [Gezielte Nachprüfung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/28#issuecomment-7525827252):
  P2 zur dokumentierten UI-v2-Standardkette erledigt; nativer Klickfallback ist abgegrenzt.
  Keine neue Browser-/Testausführung und kein Gesamtnachweis aller klassischen, Tastatur-, Vollkatalog- oder Spezialwaffenpfade.
  Kein pauschaler Spezifikations-Freeze. Vorherige Quelle #25 bleibt über die Historie erreichbar.
- Gelände/Erholung: [SPEC-D / PR #30](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/30) integriert,
  geprüfter Head `4dd77bb68be7aba74ab0278713f11a956ea6a2a8`; [gezielte Nachprüfung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/30#issuecomment-7526719466)
  erledigt den P2-Befund zur Erholungsdauer. Die enthaltenen TER/TRN-Aussagen bleiben nach ihrem jeweiligen Soll-/Ist-Status zu verwenden.
- Einheiten/Waffen: [SPEC-E / PR #31](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/31) integriert,
  geprüfter Head `a66f092350bff4c9d365fa421247433f3716caf5`:
  [UNT](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/a66f092350bff4c9d365fa421247433f3716caf5/docs/spec/unt.md),
  [WPN](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/a66f092350bff4c9d365fa421247433f3716caf5/docs/spec/wpn.md).
  Die [P2-Nachprüfung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/31#issuecomment-7526720005) und
  [redaktionelle Abschlussprüfung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/31#issuecomment-7527105188) sind erledigt.
  26 Einheitenzeilen, getrennte Wertesätze, Komponenten- und Transportbezüge sind Ist-Kandidaten; ihre Aufnahme ist keine v3-Wertfreigabe.
- Transport: [SPEC-F / PR #32](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/32) integriert,
  geprüfter Head `d5aed41ad604c66840495f7a7c3a8a23c9fe5b4d`:
  [TRP](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/blob/d5aed41ad604c66840495f7a7c3a8a23c9fe5b4d/docs/spec/trp.md).
  [Nachprüfung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/32#issuecomment-7544867389) erledigt beide P2-Befunde;
  R-TRP-001…007 sind Ist-Kandidaten, konkrete Transport-/Erstprofilwahl bleibt offen.
- Konkrete Erstprofil-Vorlage PA-01…PA-07 unten auf [Nutzerauftrag vom 09.12.2026](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7545138730);
  keine pauschale Bestätigung der vorgeschlagenen Zahlen, Regeln oder Profilgrenzen.
- Aus den vorhandenen UNT/WPN-Ist-Kandidaten fehlen noch die konkrete Auswahl/Bestätigung für v3 und die verbindliche
  Profilzusammensetzung. VIS/Erinnerung betrifft spätere verdeckte Profile; die erste Baseline ist ausdrücklich offen.
  Uhrpolicies, gewählte Werte und Komponenten-/Tread-Sonderregeln bleiben separat offen.
- Neue [fachliche Auswahl in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7525318603): PCG32, keine Ziehung für die benannten
  automatischen Kampfergebnisse und freie Sichtlinie für direktes Feuer. Diese Antworten sind bestätigt, nicht Vorschläge.
- Originalquellen: ausschließlich lesend bei `ce3f599fe294bd865315a2cfc7d3529e8e597b8c`.

Ein Merge dieses Dokuments akzeptiert den dokumentierten Entwurf, solange keine ausdrückliche fachliche Freigabe mit
Umfang/Commit hinzukommt. `Goblin.Contracts` bleibt bis zur fachlichen Ableitung typfrei. TEST-1/RULES-1 starten nicht
allein wegen dieses Kandidaten oder einer verfügbaren Fake-Implementierung.

Für eine produktive Baseline muss eine Freigabe benennen: Commit, ContractVersion, Profil und Regelrevisionen, gewählte
Alternativen der folgenden Tabelle, tatsächlich enthaltene APIs und Prüffälle sowie verbleibende ausdrücklich ausgeschlossene
Funktionen. Ein unaufgelöster Einwand im enthaltenen Umfang verhindert den Freeze; ein späteres Feature außerhalb dieses
Umfangs nicht. Keine pauschale Pflicht, vor dem ersten Kern das gesamte Katalogregelwerk zu spezifizieren.

## 2. Erster Kern: Empfehlungen zur fachlichen Auswahl

**Fachliche Teilwahl vom Auftraggeber am 08.12.2026 bestätigt:** offenes Anfangsprofil (C1-VIS), zuerst Kernzerstörung
bei eigenem Überleben (Zielauswahl C1-OBJ), drei Phasen für beide Seiten (Phasenfolge C1-TRN) und freiwilliges Phasenende
trotz Restaktionen (C1-END). Quelle: Antworten während CONTRACT-1, in Issue #17 dokumentiert (B-18 bis B-20).

Weitere Details der betreffenden Zeilen und die übrigen Empfehlungen sind **noch Vorschläge**, soweit nicht ausdrücklich
bestätigt. Auswahl je ID im Issue genügt; Abweichungen werden begründet aufgenommen. Für die beauftragte Ausarbeitung
ist kein neuer Auftrag nötig; die Teilwahl beantwortet aber nicht automatisch alle übrigen Spielentscheidungen.

| ID | Empfehlung für den ersten Kern | Alternative und Auswirkung | Fachliche Grundlage / API-Folge |
|---|---|---|---|
| C1-TRN | **Phasenfolge bestätigt:** beide Seiten Bewegung → Feuer → GEV. Vorschlag für weitere Details: zwei Sitze, Startseite explizit in den Startdaten, angezeigte Runde pro Seitenpaar und eigene Aktivierungsnummer je Seitenzug. | Klassischer Feindblock nicht für die bestätigte erste Phasenfolge gewählt; anderes Profil später möglich. | B-20; R-TRN-001, R-TRN-002, R-TRN-005, R-TRN-009; Phase, aktive Seite, Aktivierung und Runde getrennt. |
| C1-END | **Bestätigt:** `EndPhase` darf verbliebene Aktionen auslassen. Technische Ableitung: automatisches Weiterschalten nutzt denselben Befehl. | Verpflichtende Restaktionen wurden für den ersten Kern nicht gewählt. | B-20; R-TRN-006, R-TRN-007; Rechtslage aus Rules, kein UI-Nachbau. |
| C1-GEV | Zulassung und Erst-/Zweitbudget ausdrücklich in der Einheitendefinition bzw. im Profil; dieselben Regeln für beide Sitze. Kein Ableiten aus ID oder Grafik. | Festes Zusatzbudget 2 für ein bewusst gewähltes Profil; ebenso möglich, aber nicht mit Katalogwerten vermischen. | R-MOV-007, R-MOV-008, offenes UNT/WPN; `gev`-Kostenmodus verleiht keine Zweitbewegung. Zahlen erst nach Fachprüfung übernehmen. |
| C1-DISABLED | **Bestätigtes Muster aus #20:** gewöhnliches D deaktiviert, weiteres D zerstört; Infanterie verliert Trupps; Erholung nach Ursache/Zugfolge. | Keine Übernahme eines universellen `+1/+2`-Offsets oder eines Gesamt-HP-Modells für Goblin-Komponenten. | R-TRN-003, R-DMG-006/007/008/012; genaue Ursachen-/Grenzordnung und Daten aus #22/#23. |
| C1-OBJ | **Zielauswahl bestätigt:** zuerst Kern zerstören bei eigenem Überleben. Vorschläge für Details: genau ein markierter Zielkern, Niederlage bei eigener Auslöschung mit Vorrang bei Gleichzeitigkeit, dazu passendes Ziel der Gegenseite. | Vernichtung/Unentschieden nicht als erstes Ziel gewählt; weitere Ziele bleiben separate spätere Auswahl. | B-19; R-OBJ-001, R-OBJ-003, R-OBJ-005, R-OBJ-006; Rollen, Kernzahl/Startaufstellung und Gleichzeitigkeit noch konkret abnehmen. |
| C1-TER | Im ersten Profil bewusst gewählte statische Typen und explizite Daten; effektives D aus Einheit/Feld. Fehlendes Grund-/effektives D und unbekannte Typ-IDs sind Fehler; fehlender Modifikator verändert gültiges Grund-D nicht. | Dynamisches Gelände und konkrete additive/multiplikative Werte brauchen eigene Spezifikation. | #20 DMG-D2, #22; R-TER-001/002/003/005/006. Ein deklarierter Grundgeländetyp ist kein stiller Fehler-Fallback. |
| C1-LOS | **Bestätigt in #17:** direktes Feuer braucht freie Sichtlinie, auch bei offener Information. Technischer Vorschlag: strenges Supercover, nur Zwischenfelder als Gelände-Sichtblocker. | Bestätigte LoS-Pflicht ist nicht gleich bestätigter Pixel-/Supercover-Algorithmus; Algorithmenentscheidung noch benennen. | R-LOS-001/002/003; bewusste GOBLIN-Erweiterung, kein Ableiten der Feuerlinie aus Kartenkenntnis. |
| C1-COORD | Ganzzahlige axiale Koordinaten für Contracts. Offsetdaten nur beim Import/Export umrechnen; Form/Menge gültiger Kartenfelder explizit. | Offset auch öffentlich spart Umrechnung, bindet APIs aber an dessen Paritätskonvention. | MOV-D1/O-8; int32-Koordinaten, keine implizite Rechteckannahme im axialen Raum. |
| C1-PATH | `Move(unit, destination)`; Rules bestimmt einen billigsten Pfad, Ausgabe enthält den tatsächlich genommenen Pfad. Lebende nicht eingeschiffte Einheiten blockieren Zwischen- und Zielfeld; Rammen/Transport bleiben eigene Regeln. | Pfad als Absicht oder Durchziehen eigener Einheiten ist möglich, benötigt aber zusätzliche Legalitäts-/Belegungsregeln. | R-MOV-004, R-MOV-005; deterministische Auswahl unten, spätere Kollisions-/Triggerregeln dürfen den Pfad nicht aus bloßer Zieldistanz erraten. |
| C1-FIRE | **Bestätigt aus #20:** Feuer nach Bewegung bei Zulässigkeit, mehrere Feuerbefehle/Waffen, Zusammenfassen zulässiger Beiträge; OGRE-CRT/Rundung, D0 bei positivem Angriff automatisch X. Vorschlag `Attack(contributions,target)` ersetzt die enge Fire-Skizze. | Ein einfacher Ein-Beitrags-Grundangriff kann Teilumfang sein. Konkrete Teilnehmer, Budgets, Komponenten und Transportregeln sind nicht pauschal mitbestätigt. | FIR/DMG-Soll aus #20, R-FIR-003/004/010, R-DMG-001/002/004; CRT-Zelle 1:1/W6=5 folgt dem gewählten Modell. UNT/WPN-Ist liegt vor; die v3-Auswahl und Profilfestlegung fehlen. |
| C1-GOAL-CHECK | Nach jedem akzeptierten atomaren Regelschritt dessen gesamte Regelwirkung auflösen, danach Ziele einmal auf dem entstandenen Zustand prüfen. Ereignisse in genau dieser Reihenfolge ausgeben. | Verzögerung bis Zugende ändert Spielverhalten und muss als solche freigegeben werden. | R-OBJ-002, R-OBJ-004, R-OBJ-010; gilt auch für künftig beauftragte Schadenswege, ohne sie jetzt zu implementieren. |
| C1-VIS | **Bestätigt:** erste ausführbare Regel-/Vertragsbaseline mit offenem Informationsprofil; beide Sitze kennen ganze Karte und alle Einheiten. Echte RNG-Zukunft und host-interne Diagnosen werden dadurch nicht öffentlich. | Sicht/Tarnung nicht für die erste Baseline gewählt; später eigenes Profil mit VIS/Erinnerung/Abfrage-/Simulationsregeln. | B-18; O-2/O-3 und R-LOS-005, R-LOS-007 bleiben für verdeckte Profile offen. Ein unbestätigtes Erinnerungsmodell blockiert den ausdrücklich offenen Anfangsumfang nicht. |
| C1-CLOCK | Erste Standalonebaseline ohne Spieluhr; KI-Rechenbudget getrennt. Zeitgesteuerter Multiplayer bleibt vorbereitet, aber kein automatisch zulässiger Timeout-Zug. | Uhr sofort: B-4/O-4 einschließlich Zeitkonto, Phasen, Timeout-Folge und Disconnect verbindlich festlegen. | B-3/B-4/O-4; Uhrpolicy im Startsnapshot, nicht im Client verstecken. |
| C1-RNG | **Bestätigt in #17:** PCG32 mit festgelegtem Seed-/Stream-Verfahren; ≥5:1-X, unter-1:2-NE und positives A gegen D0-X ohne Zufallsziehung. Technische Konkretisierung unten. | Alt-LCG/xoshiro sind nicht die gewählte Produktquelle. Initialisierungs-/W6-Verfahrensdetails müssen unabhängig geprüft werden. | #20 DMG-D1/D3 und neue #17-Auswahl; echte Partiezufallsquelle getrennt von KI-/Simulationsseed. A=0 gegen D0 bleibt offen. |

Das Anfangsprofil ist damit eine **bewusste, teilweise bestätigte Teilmenge**, kein Ersatz des Produktumfangs.
Browser-Editor, Mensch–KI, KI–KI, spätere Sicht-/Katalogerweiterungen und späterer Server bleiben Projektziele.
Assets, Namen und alte Spielregeltexte werden durch diese Auswahl nicht zur Übernahme freigegeben.

### Bestätigter Umfang und noch konkrete Ableitung

Die Quelle [#20](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/20) mit bestätigtem FIR-D1…D5/DMG-D1…D6
und die Auswahl in #17 sind Projektbelege; sie sind in [decisions.md](decisions.md) als B-22…B-25 nachgeführt.
Die bestätigten Antworten benötigen keine zweite fachliche Erlaubnis. Nicht daraus ableiten: beliebige Mitangreifer,
volle Katalogwerte, einen konkreten Ereignisnamen oder sämtliche Befehls-/Wireformen.

| Bereits bestätigt | Im Kandidaten konkretisiert / weiterhin erforderlich |
|---|---|
| Stabile Fehlercodes, interne Prüfreihenfolge kein Vertrag, erneuter Fire-Check | Codekatalog/Mehrfachgrund-Policy; Query für dieselbe Version/Sitz konsistent, keine Reservierung künftiger Annahme |
| Hexreichweite, keine Mindestreichweite; LoS-Pflicht zusätzlich in #17 | Belegung/Distanz-0-Zulässigkeit und konkreter LOS-Algorithmus; keine Alt-Query-Lücke als Soll ausgeben |
| Zulässige Waffen können kombiniert werden; keine feste KI-Zielwahlregel | Typisierte Beiträge, Ziele, Ressourcen und atomarer Angriff; konkrete Zulassung über UNT/WPN/Profil |
| Verteidigerfreundliche Klassen und OGRE-CRT; kein Effekt unter 1:2; ab 5:1 X | Für gültiges V>0: 1/2≤A/V<1 → 1:2, danach untere ganzzahlige Klasse bis 4:1; bei 1:1/W6=5 X. Keine zusätzliche Zellfreigabe nötig |
| Typ/Feld-Verteidigung, D0 bei positivem A automatisch X; gewöhnliches D/Infanterie/Komponenten-Muster | Konkrete Werte, Schadens-/Erholungsursachen, A=0 gegen D0 und Goblin-Sonderregel nicht erfinden |
| PCG32; die drei benannten automatischen Ergebnisse ohne Ziehung | Exakte technische PCG-Form unten; übrige spätere Zufallsursachen/Verbrauchsordnung pro Profil |
| Ein zusammenfassendes Ereignis pro Angriff und geordnete Änderungsereignisse; Transport identifizierbar | Namen/Felder/Autorität sind Vorschläge. Kein Transportkatalog-Zwang vor bewusst begrenzter Grundbaseline |

### Verbleibende Entscheidungen für die erste Baseline

Diese Liste ersetzt keine bereits bestätigte Auswahl. **Offen** bedeutet persönliche fachliche Auswahl bzw. fehlende
Quelldaten; **Review** bedeutet Prüfung des technischen Entwurfs, keine erneute Grundsatzfrage an den Auftraggeber.
Die Kennungen werden in der [Entscheidungsliste in #17](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7526109530) mit Optionen und
Abnahmekriterien fortgeführt. Nur für den tatsächlich gewählten Umfang müssen die entsprechenden Daten vollständig sein.

| ID / Status | Konkreter Vorschlag und benötigte Angabe | Alternative / Folge |
|---|---|---|
| C1-OPEN-01 · offen, Profilmenge | Zunächst begrenztes Direktfeuerprofil mit normalen Einheiten und markiertem Zielkern; konkrete Typ-IDs nennen. Goblin-Komponenten, Transport, Rammen/Überrennen, Flächen-/Spezialwaffen und dynamische Wrackwirkung nur nach ausdrücklicher Aufnahme. | Goblin schon im ersten Profil: Komponenten, Treads, Werte und Zerstörungskriterium aus #23/#31 davor für v3 auswählen/bestätigen. Ein Ausschluss ist noch nicht beschlossen und kürzt nicht das Produktziel. |
| C1-OPEN-02 · offen, UNT/WPN | Je enthaltenem Typ: Grund-D, Schadensklasse/Ausgangszustand, Erstbewegung, GEV-Zulassung/-Budget; je Waffe/Fähigkeit: Angriff, Reichweite, zulässige Ziele, Munition und erneute Nutzung. Vorschlag: jeder Einsatz nutzt die volle Waffenstärke; jede Waffe höchstens einmal je eigener Aktivierung, Kombination nur mit ausdrücklich zugelassenen Beiträgen auf dasselbe Ziel. | Andere Einsatzbudgets, Teilangriffe und Tread-Ausnahmen ändern Command-/Stateformen und Prüffälle. Kein globales Einmal-Feuern je Einheit, das bestätigte Mehrfachwaffen verhindert. #23/#31 enthält belegte Ist-Kandidaten; ihre v3-Auswahl steht aus, Zahlen nicht erfinden. |
| C1-OPEN-03 · offen, Gelände/Erholung | Statische Terrain-IDs und je enthaltenem Einheitentyp Kosten, wirksames D, LOS-Blocker und ggf. Deaktivierungsursachen nennen. Für jede enthaltene Schadensklasse Erholungszeitpunkt/-wurf und Reset-Reihenfolge an konkreten eigenen Aktivierungen bestimmen. #22/PR #30 ist integriert und nachgeprüft; Soll-Übernahme und konkrete Werte/Ursachen bleiben auszuwählen. | Ein erstes Profil ohne Gelände-Deaktivierung kann diese Ursache ausdrücklich ausnehmen; Erholung durch Beschuss bleibt bei enthaltenen gewöhnlichen Einheiten nötig. Fehlender Modifikator bleibt unverändertes gültiges Grund-D, keine Erlaubnis für fehlende Grundwerte. |
| C1-OPEN-04 · offen, Geometrie/Belegung | Axiale int32-Koordinaten, strenges symmetrisches Supercover mit ausschließlich Terrain-Zwischenfeldblockern; normale lebende Einheiten sperren Zwischen-/Zielfelder, keine gemischte Belegung. Bewegung wählt deterministisch einen billigsten Pfad wie unten vorgeschlagen. | Offset-Vertragskoordinaten, anderes LOS-Verfahren, Durchziehen/Stacking oder Rammen ändern Legalität, Replays und KI-Suche. Die LOS-Pflicht selbst ist bereits bestätigt. |
| C1-OPEN-05 · offen, Mission/Ende | Genau ein markierter feindlicher Zielkern; Startseite und Angreifer-/Verteidigerrolle explizit. Vorschlag: Angreifer gewinnt nur bei Kernzerstörung und eigener lebender Einheit, sonst bei eigener Auslöschung Verteidigersieg, auch gleichzeitig. Ziele nach vollständigem atomarem Schritt prüfen; ungültig/terminal aufgestellte Starts zurückweisen. | Mehrere Kerne, andere Rollen, Unentschieden oder Prüfung erst am Zugende brauchen andere ausdrückliche Ziel-/Prioritätsregeln. B-19 bestätigt bereits die Zielart, nicht diese Einzelheiten. |
| C1-OPEN-06 · offen, Angriffsstärke null | Vorschlag: Gesamtangriff A=0 als unzulässigen Angriff abweisen, auch gegen D0; keine Ziehung und kein Aktionsverbrauch. Eine Waffe mit A=0 ist dadurch nicht automatisch ein verbotener Contentwert. | Einen A=0-Angriff als zulässiges NE mit Ressourcenverbrauch behandeln: Gegen D0 ist eine neue ausdrückliche Regel nötig. Positives A gegen D0-X ist bereits bestätigt; A=0 gegen positives D liegt rechnerisch unter 1:2, sofern der Angriff überhaupt zulässig ist. |
| C1-OPEN-07 · offen, Zugrahmen/Uhr | Zwei Sitze, Startseite aus der Mission, Aktivierungszähler je Seitenzug und Runde je Seitenpaar; erste Standalonebaseline ohne Spieluhr. Bestätigte drei Phasen/freiwilliges Ende bleiben bestehen. | Uhr sofort benötigt Zeitkonto, Timeout-, Pause-/Disconnect- und Grenzpolicy aus O-4. Späterer zeitbegrenzter Multiplayer bleibt Produktziel. |
| C1-OPEN-08 · technisches Review | Attack/AttackResolved/ValidateAttack, PCG-Initialisierung/W6/Wireform und Session-/Replayformen unabhängig prüfen. Vorschlag bei mehreren Ablehnungsgründen: ein tatsächlich zutreffender stabiler Code, keine öffentliche Priorität; reine Vorschau von Legalität trennen; abgelehnte Requests nur als Receipt/Diagnose, nicht spielwirksam replayen. | Vollständige Fehlerlisten oder öffentlich festgelegte Priorität binden zusätzliche Validierungs-/Wiresemantik; eventbasiertes Replay wäre eine andere Autoritätsform. Codekatalog, Queryverfügbarkeit und geschlossene Typen im Codebaseline-PR exakt benennen. |

Für C1-OPEN-02/03 genügt kein pauschales „Altwerte übernehmen“: die ausgewählten Zeilen und ihr Quellen-/Sollstatus
müssen benannt sein. Die Konformitätsfälle FT-01…13 sind an diese Auswahl zu binden, nicht vorab als bestanden zu werten.

### Konkrete Auswahlvorlage: Erstprofil A

**C1-PROFILE-A / Vorschlag, noch nicht ausgewählt oder als Soll freigegeben.** Arbeitskennung
`goblin.direct-fire.open.a1` ist kein bereits registriertes Profil und keine ContractVersion.
Die folgenden sieben Pakete konkretisieren C1-OPEN-01…07; Zustimmung oder Abweichung kann je **PA-01…PA-07**
in Issue #17 benannt werden. Bereits bestätigte B-18…B-20/B-22…B-25 gelten weiter und werden nicht erneut gefragt.
C1-OPEN-08 bleibt technisches Review des tatsächlichen API-/Codebaseline-Stands.

Die Empfehlung priorisiert eine überprüfbare erste Vertrags-/Regelbaseline. Sie ist noch keine vollständige
GOBLIN-Spielversion: insbesondere das Spielgefühl eines Goblin mit Komponenten wird damit nicht nachgewiesen.

#### PA-01 · Umfang und tatsächliche Einheitentypen

Empfehlung: fünf Typen aus dem **target**-Wertesatz von R-UNT-001, Instanzen für beide Sitze mit denselben Regeln.
Der Zielkern gehört ausschließlich zur Verteidigerrolle. Katalogkennungen/Asset-Slugs sind Quellenidentität;
v3-Typ- und Waffenkennungen müssen im Codebaseline-Schema eindeutig gebunden werden.

| Quellen-ID / Asset-Slug | A | R (Hex) | Grund-D | Erstbewegung | GEV-Zweitbewegung | Schadensklasse / Start |
|---|---|---|---|---|---|---|
| U05 / `assault-tank` | 4 | 2 | 3 | 3 | nicht zugelassen | Fahrzeug-CRT, lebend/aktiv |
| U06 / `recon-tank` | 2 | 2 | 2 | 3 | nicht zugelassen | Fahrzeug-CRT, lebend/aktiv |
| U10 / `combat-skimmer` | 2 | 2 | 2 | 4 | zugelassen, Budget 3 | Fahrzeug-CRT, lebend/aktiv |
| U04 / `infantry-squad` | S | 1 | S | 2 | nicht zugelassen | Truppstärke S=1…3; Szenario nennt den Startwert |
| U23 / `command-core` | keine Feuerfähigkeit (Quellenwert 0) | 0 | 5 | 0 | nicht zugelassen | Struktur mit Fahrzeug-CRT, lebend/aktiv; Zielmarker |

**Beleg der Zahlen:** [R-UNT-001](spec/unt.md), Datensatz `catalog-approved-data-v1` @ Original `ce3f599`,
jeweils `units[<Asset-Slug>].target`. Kein Ablesen aus der alten Matrix anstelle dieses benannten Wertesatzes.
U10 übernimmt bewusst den target-Wert 4/3; der Legacy-Erstwert 3 ist eine dokumentierte Alternative, kein heimlicher Fallback.

Fahrzeug-/Struktur-HP aus dem Altdatensatz (3/2/2/5) sind **keine abzutragende Schadensskala** dieses Vorschlags:
D ändert den Status, weiteres D/X zerstört. V3 soll hierfür lebend/deaktiviert/zerstört ausdrücken;
Infanterie hat dagegen die regelwirksame Truppzahl. Keine universelle HP-Regel für spätere Goblin-Komponenten.

Vorerst nicht enthalten: Systemeinheiten/Goblin, Artillerie/Beobachter, Transport/Buchten, Rammen/Überrennen,
Flächen-/Spilloverfeuer, Tarnung, Engineering, dynamische Geländeänderung und regelwirksame Wracks.
Diese Profilgrenze ist eine **zu bestätigende Auswahl**, keine Rücknahme der Produktziele oder bestätigten Grundmuster.
Eine zerstörte Einheit sperrt in A kein Feld und blockiert keine LOS; ein späteres WRK-Profil entscheidet eigene Wirkung.

**Alternativen mit Zusatzumfang:**
- **A + U07 `siege-tank`:** Grund-D 5, Bewegung 3/keine GEV, Fahrzeug-CRT; zwei Hauptslots A3/R3,
  zwei AP-Slots A1/R1 nur gegen Infanterie; beide Hauptslots zusammen A6 mit einem Wurf oder getrennt auf
  verschiedene Hauptziele. R-WPN-005 liefert das Ist. Zusätzlich nötig: konkrete Slotrechte,
  Zielbindung und zugehörige Zustands-/Query-/Ereignisfälle; kein Gesamtangriff 6 plus nochmals zwei Hauptschüsse.
- **Goblin sofort:** U01/mkIII ist als Ist dokumentiert (45 Treads, Bewegungsbänder 3/2/1/0,
  Waffenzahlen 1/4/2/8). Vor Aufnahme müssen WPN-D2 und die tatsächlichen Komponenten-/Tread-/Zerstörungsregeln
  sowie Kombinationen gegen Komponenten ausgewählt sein. Ein Ersatz durch Gesamt-HP wäre falsch.
- **Noch kleiner ohne Infanterie oder GEV:** weniger Schadens-/Bewegungsformen, aber ihre Vertragsfälle bleiben
  dann unbewiesen. Deshalb sind beide in der Empfehlung enthalten.

#### PA-02 · Waffen, Budgets und kombinierte Angriffe

Jede der vier Kampfeinheiten hat in A **eine** Direktfeuerfähigkeit, nicht eine global auf alle späteren Typen
begrenzte Fire-API. Einheiten mit mehreren Waffen bleiben durch die vorgeschlagene Beitragsliste darstellbar.

| Ressource | Vorschlag für A | Herkunft / Abgrenzung |
|---|---|---|
| Einzelfeuer | pro Kampfeinheit ein Waffenrecht je eigener Aktivierung; Angriff/Reichweite aus PA-01 | `single-fire-v1`, R-UNT-001; Infanterie R-UNT-003 |
| Infanteriestärke | voller aktueller Wert S; kein Teilen eines Zählers in mehrere Angriffsbeiträge, kein Split/Merge | R-UNT-003 / `infantry-strength-v1` |
| Kern | keine Waffe, kein Angriffsbefehl; auch keine A=0-Beiträge | `no-fire-v1` bei U23 |
| Munition | bei den vier gewählten Fähigkeiten kein gesonderter Missionsvorrat | kein Erfinden von Raketen-/Nachladebudgets |
| Bewegung | ein Move-Recht je Einheit/zugelassener Phase; ein akzeptierter Move verbraucht es auch bei kurzem Pfad | R-MOV-003; pro Move das gesamte Phasenbudget prüfen |
| Rücksetzen | eigene Rechte am Beginn der eigenen Aktivierung, nach Erholung; keine Rücksetzung durch Schadens-/Truppänderung | konkrete Ablaufwahl PA-04 |

**Kombinationsvorschlag zur Auswahl:** Jede nichtleere Menge bereiter eigener Fähigkeiten darf auf
**eine gegnerische lebende Einheit** zusammenwirken, wenn jeder Beitrag einzeln Reichweite, freie LOS,
Status und Feuerphase erfüllt. Angriff = Summe der vollen aktuellen Stärken; keine frei vom Client gewählte Angriffszahl.
Deaktivierte Gegner bleiben Ziele, eigene direkte Ziele sind ausgeschlossen.

Jedes Ressourcenrecht höchstens einmal in derselben Zusammenstellung und Aktivierung verwenden.
Ungültiger/verbrauchter Beitrag verwirft den ganzen Angriff, bevor Rechte oder RNG verändert werden.
Ein akzeptierter Angriff mit NE verbraucht alle eingesetzten Waffenrechte. Das gilt auch für automatisches NE
unter 1:2; nur der Zufallsverbrauch entfällt bereits bestätigt. Ein Einzelbeitrag nutzt denselben Attack-Befehl.

Damit sind mehrere Angriffe je Feuerphase und zulässige Kombinationen konkret möglich.
Eine pauschale Einmalregel pro Einheit darf später nicht die zusätzlichen U07-/Goblin-Waffen verbieten.
Welche Einheiten gemeinsam teilnehmen dürfen, wird durch diese Auswahl erstmals für A konkret vorgeschlagen;
FIR-D3 allein bestätigte noch keine beliebige Kombinierbarkeit.

#### PA-03 · Terrain, Verteidigung und LOS

Empfehlung für A: ausschließlich `open-ground` und `forest`, statisch; Wald dient als
Bewegungskosten-/LOS-Hindernis. **Für die zehn gewählten Typ×Feld-Paare wird vorerst kein D-Modifikator gewählt.**
Das ist eine ausdrückliche Auswahl zur Bestätigung, kein Rückfall bei unbekanntem Typ oder fehlendem Grund-D.
DMG-D2 erlaubt unverändertes gültiges Grund-D bei nicht definiertem Modifikator. Das alte pauschale +1 wird nicht übernommen.

| Typ | D auf open-ground | D auf forest |
|---|---|---|
| U05 | 3 | 3 |
| U06 | 2 | 2 |
| U10 | 2 | 2 |
| U04 | aktuelles S | aktuelles S |
| U23 | 5 | 5 |

| Bewegungsart | Eintritt open-ground | Eintritt forest | GEV-Berechtigung |
|---|---|---|---|
| tracked (U05/U06) | 1 | 2 | nein |
| gev (U10) | 1 | 2 | ausdrücklich aus PA-01, nicht aus Kostenmodus ableiten |
| infantry (U04) | 1 | 2 | nein |
| fixed (U23) | unpassierbar | unpassierbar | nein |

Bewegungskosten und Terrain-LOS-Blocker stammen aus R-TER-002/004; D-Werte sind die ausgewählte Ableitung
aus gültigem Grund-D **ohne** Zusatzmodifikator. Unbekannte Terrain-/Typkennungen sind Importfehler.
Keine Gelände-Deaktivierung, Stuck-, Erholungswürfe oder zusätzliche Wald-Stoppregel in A:
diese bewusste Teilmenge muss mit PA-03 bestätigt werden; das bestätigte ursachenbezogene Grundmuster bleibt für
entsprechend erweiterte Profile erhalten.

Nachteil der Empfehlung: Infanterie erhält zunächst keinen besonderen Waldschutz; ein typabhängiges
Deckungsprofil ist damit noch nicht nachgewiesen. **Alternative:** Deckung/Gelände-Deaktivierung bereits in A aufnehmen.
Dann benötigt jede betroffene Kombination explizite Sollwerte bzw. Eintritts-/Erholungsregeln aus #22;
keine Zahlen aus dem OGRE-Vorbild oder +1 aus dem Altcode automatisch eintragen.

Vorgeschlagene Geometrie: axiale int32-Koordinaten und explizite endliche Feldmenge; hexagonale Distanz.
Strenges symmetrisches Supercover, ausschließlich Terrain-Zwischenfelder blockieren; Start-/Zielfeld nicht.
Bei Hexgrenzkontakt sperrt jeder berührte Wald-Zwischenblocker. Lebende Einheiten sperren Bewegungs-Zwischen-/Zielfelder,
aber nicht die LOS. Keine gemischte Belegung, kein Durchziehen eigener Einheiten, Rammen oder Transport.
Billigster nichtleerer Pfad zu einem anderen Zielfeld mit der bereits in Abschnitt 5 vorgeschlagenen deterministischen Dijkstra-Reihenfolge.
Unpassierbar für fixed bedeutet hier ein Verbot eigener Bewegung, nicht ein Verbot gültiger Startstellungen des Kerns.

#### PA-04 · Schaden und genaue Erholung für die enthaltene Ursache

- Fahrzeug/Struktur: erstes D deaktiviert, ein weiteres D während der Deaktivierung zerstört, X zerstört.
  Ein deaktivierter Kern lebt weiter und erfüllt das Zerstörungsziel noch nicht.
- Infanterie: D senkt S um 1, damit auch A und Grund-D; bei S=0 zerstört. X zerstört den gesamten Zähler,
  kein Deaktivierungsstatus. Kein Reset eines bereits verbrauchten Waffenrechts durch Truppverlust.
- Enthaltene Deaktivierungsursache: **direktes gegnerisches Feuer außerhalb der eigenen Aktivierung**.
  Die erste eigene Aktivierung nach dem Treffer entfällt; Erholung am Beginn der darauffolgenden.
  Gelände-/Ramm-/Eigenfeuer-Ursachen sind nicht durch diese Frist pauschal entschieden.
- Präziser Vorschlag mit pro Sitz gezählten Aktivierungen: Beim Treffer sei N die zuletzt begonnene eigene
  Aktivierung des Ziels (vor dessen erstem Zug N=0). Setze Erholung auf N+2.
  Am eigenen Zugbeginn erst Aktivierung erhöhen, dann fällige Einheiten erholen, danach eigene Aktionsrechte
  zurücksetzen und in Bewegung eintreten. Keine Zufallsziehung dabei. Auch weiterhin deaktivierte Einheiten
  erhalten frische Rechte, dürfen sie wegen ihres Status aber nicht einsetzen.

Quellenmuster: R-TRN-003 und DMG-D4, auf den enthaltenen gegnerischen Beschuss begrenzt.
Beispiele: Angriff auf den noch nicht aktivierten Verteidiger (N=0) → dessen Aktivierung 1 entfällt, Erholung bei 2.
Gegenschuss auf den bereits einmal aktivierten Angreifer (N=1) → dessen Aktivierung 2 entfällt, Erholung bei 3.

#### PA-05 · Sitze, Ziel, Uhr und Nullangriffe

Zwei Sitze mit expliziten Rollen Angreifer/Verteidiger; Startseite in der Mission.
Beide durchlaufen die bereits bestätigte Folge Bewegung → Feuer → GEV mit freiwilligem Phasenende.
Aktivierungszähler beginnen je Sitz bei 0 und steigen beim eigenen Zugbeginn auf 1, 2 usw.
Runde 1 beginnt mit der Startseite; die Rundennummer steigt bei deren Rückkehr nach den beiden Seitenaktivierungen.
Erste Standalonebaseline ohne Spieluhr;
kein Timeout-Systembefehl in diesem Profil, KI-Rechenbudgets davon getrennt.

Genau ein als Ziel markierter U23-Kern des Verteidigers. Angreifersieg nur bei zerstörtem Kern und
mindestens einer lebenden eigenen Kampfeinheit; deaktiviert zählt als lebend.
Keine lebende Angreifereinheit → Verteidigersieg, auch bei gleichzeitig zerstörtem Kern.
Alle Wirkungen eines akzeptierten atomaren Schritts vor der einmaligen Zielprüfung; nach Matchende keine Aktion.
Ohne Eigen-/Flächenschaden erzeugt A keinen gleichzeitigen Verlust beider Ziele; die Rangfolge beschreibt die
Abschlussfunktion und ist kein behaupteter Nachweis eines solchen Spielpfads.
Ein verlorener letzter Kampfverband des Verteidigers bei lebendem Kern allein beendet das Spiel nicht.

Startvalidierung: Kernzahl/Rollen und Startseite prüfen, beide Sitze zuordnen, mindestens eine lebende
Kampfeinheit des Angreifers, Kern lebend, nur die gewählten Definitionen/Regelrevisionen,
gültige eindeutige Einheiten/Positionen und zulässige Anfangsstärken; keine schon terminale Aufstellung akzeptieren.

A hat keine angreifende A=0-Fähigkeit und keine D0-Definition. Der unbewaffnete Kern kann keinen Angriff einreichen.
Damit muss A=0 gegen D0 **für dieses Profil nicht erfunden werden**; die allgemeine Frage bleibt offen.
Positiver Angriff gegen bewusstes D0-X bleibt bereits bestätigtes Soll, ist aber kein in A vorkommender Spielpfad.
Eine spätere D0-Erweiterung braucht benannte Definitions-/Prüffälle, keine erneute Grundsatzfrage zur bestätigten Automatik.

#### PA-06 · Konkrete Beispielmission zur Plausibilitätsprüfung

Vorschlag `example-profile-a`, kein vorhandenes Content-/Levelartefakt und kein nachgewiesenes Balancing:
Feldmenge `0 <= q <= 8, 0 <= r <= 6` in axialen Koordinaten, also ein ausdrücklich beschriebenes Parallelogramm
mit 63 Feldern. Wald auf (4,2) und (4,3), alle übrigen Felder ausdrücklich open-ground.
Angreifer startet; die missionseigenen Mengen/Positionen sind ein Beispiel, keine Pflichtaufstellung aller Missionen.

| Instanz | Sitz / Typ | Position (q,r) | Start |
|---|---|---|---|
| a-tank | Angreifer / U05 | (0,2) | aktiv |
| a-recon | Angreifer / U06 | (0,3) | aktiv |
| a-skimmer | Angreifer / U10 | (0,4) | aktiv |
| a-inf | Angreifer / U04 | (1,3) | S=2 |
| d-tank | Verteidiger / U05 | (6,2) | aktiv |
| d-recon | Verteidiger / U06 | (6,4) | aktiv |
| d-inf | Verteidiger / U04 | (7,3) | S=3 |
| d-core | Verteidiger / U23 | (8,3) | aktiv, einziger Zielkern |

Werte, Typen und Instanzen müssen im selbsttragenden Startsnapshot gebunden sein; Seed/Stream und Verfahren gemäß
C1-RNG. Ein Match darf nicht im Nachhinein die aktuelle Katalogdatei als fehlende Regelquelle nachladen.
Keine Aussage, dass diese Mission bereits gespielt, getestet oder für Mensch–KI ausbalanciert ist.

#### PA-07 · Zugehörige Abnahmefälle und Vertragsgrenze

Die folgenden Erwartungsfälle konkretisieren die Vorlage; **nicht implementiert oder ausgeführt**.

| ID | Eingabe / Zustand im ausgewählten Profil A | Erwartung nach diesem Vorschlag |
|---|---|---|
| PA-T01 | U05 A4 + U06 A2 gegen U23 D5, alle Beiträge legal; W6=5 vorgegeben | A=6, Klasse 1:1, X; ein AttackResolved und geordnete tatsächliche Änderungen; danach Angreifersieg bei eigener lebender Einheit |
| PA-T02 | U06 A2 gegen U23 D5, sonst legal | unter 1:2: automatisch NE ohne RNG; Waffenrecht verbraucht, erneuter Einsatz abgelehnt |
| PA-T03 | Mindestens zwei legale Beiträge mit Summe A>=5 gegen U04 mit S=1 | automatisch X ohne W6/Rohziehung; Infanteriezähler zerstört |
| PA-T04 | Eine Zusammenstellung enthält ein verbrauchtes bzw. doppelt benanntes Ressourcenrecht | gesamter Angriff abgelehnt, keine Teilwirkung/kein Teilverbrauch und kein RNG-Schritt |
| PA-T05 | U04 S=2 erhält D bzw. X in getrennten Fällen | D → S=1, A/D=1; X → Zähler zerstört. Kein gewöhnlicher Deaktivierungsstatus |
| PA-T06 | U10 wählt Pfadkosten 4 in Bewegung und 3 in GEV; U05 versucht GEV | U10 je Phase ein Move; U05 keine GEV-Aktion. Vorzeitiges EndPhase bleibt legal |
| PA-T07 | Mittelpunktlinie (0,0)↔(2,0), Wald auf (1,0); Vergleich mit Wald nur am Endpunkt | Zwischenwald blockiert in beiden Richtungen; alleiniger Endpunktwald blockiert nicht. Geometrievorschau von Legalität getrennt |
| PA-T08 | D trifft Verteidiger bei N=0 bzw. Angreifer bei N=1 | nächste eigene Aktivierung entfällt; Erholung genau bei 2 bzw. 3, vor Reset; kein Erholungswurf in A |

Die Beispiele setzen passende sonstige Start-/Versions-/Phasenbedingungen voraus und sind unabhängig voneinander.
Bei PA-T01 müssen die Angreifer durch Mission/Positionen tatsächlich beide Reichweite/LOS zum Kern besitzen;
das ist kein Behaupten eines sofortigen Schusses aus der Beispiel-Startaufstellung.

FT-01…12 gelten jeweils für den enthaltenen Umfang. Insbesondere deckt A keinen D0-Spielpfad und keine
typenabhängige Deckungswirkung ab; diese Teilfälle sind nicht als bestanden zu melden. FT-11 ist durch die
vorgeschlagene Kombination eigener Einheiten konkretisiert. FT-13 (Transport) und Komponenten-/Spezialregeln bleiben
außerhalb dieses Profilumfangs, nicht außerhalb des langfristigen Vertragsentwurfs.

Geschlossene Eingaben für A: Move, Attack mit Einheitenziel und nichtleeren Fähigkeitenbeiträgen, EndPhase.
Komponenten-/Transport-/Timeoutvarianten sind in A nicht zulässig. Keine catch-all Payload, kein stilles Aktivieren
weiterer Varianten durch importierte Daten. Spielerabfragen sehen ganze Karte/Einheiten, aber nie echte RNG-Zukunft.

Technischer Vorschlag zu C1-OPEN-08: konkrete ValidateAttack-Prüfung und legale Angebote nur nach aktueller
Sitz-/Versions-/Phasenlage; außerhalb eigener Aktivierung oder nach Matchende keine legalen Aktionen.
Reine Geometrievorschauen eigener lebender Einheiten sind als solche auch außerhalb des eigenen Zuges und nach Matchende möglich.
Stale-Antworten, atomare Annahme, ein tatsächlich zutreffender stabiler Fehlercode und Receipt-/Replaygrenzen
bleiben gemäß Abschnitt 5 zu reviewen. Aus der Auswahl von PA-01…07 folgt kein pauschaler Wire-/Versionsfreeze.

#### Folgenabschätzung und Entscheidung

A benötigt normale Status-/Truppzustände, individuelle Bewegungs-/Feuerrechte, geordnete kombinierte Angriffe,
explizite Terrain-/LOS-/Zielpolicies und reproduzierbare Start-/Replaydaten. KI bekommt einen begrenzten,
aber nicht fest vorgegebenen Aktionsraum; UI braucht Mehrfachauswahl für Beiträge, GEV- und Infanteriezustände.
Browser erhält keine neue Bibliothek, kein Training und keine Hintergrundthread-Pflicht; Leistungswerte sind nicht gemessen.

Die Kosten werden durch fünf Typen, zwei statische Geländearten und einen Zieltyp begrenzt.
Nicht tun/weiter nur abstrakt diskutieren ließe die fachliche Ableitung von Contracts offen.
Mehr Typen/Deckung/Goblin sofort erweitern Daten-, Zustands-, Query- und Prüfumfang wie oben benannt.
Empfehlung ist **A als erster abgegrenzter Stand**, unter ausdrücklicher Bestätigung seiner Einschränkungen;
danach gezielte Erweiterungen und deren Tests, nicht parallele konkurrierende Fire-/HP-Modelle.

**Zur Entscheidung:** PA-01…PA-07 jeweils bestätigen oder mit konkreter Abweichung versehen.
Der gesamte Abschnitt bleibt Vorschlag, bis die Auswahl mit Beleg in Issue #17 dokumentiert ist.

## 3. Abhängigkeit der Vertragsfamilien

| Familie | Jetzt konkretisierbar | Vor fachlichem/API-Freeze erforderlich |
|---|---|---|
| IF-01 IDs/Startdaten | Identität, Versionen, Eigentum an Daten, geschlossener Snapshot | C1-COORD/TER/GEV, minimale UNT/WPN und Profilzusammensetzung; typisierte Definitionen/Trigger nicht erraten |
| IF-02 Befehle/Events/Sicht | Getrennte Client-/Systembefehle und öffentliche/autoritative Daten | C1-TRN/END/OBJ/FIRE/GOAL-CHECK/VIS, geprüfte SPEC-C-Felder; geschlossene Varianten ohne `object`-Payload |
| IF-03 Rules/Projektion | Unveränderter Vorzustand, atomarer Schritt, Ablehnung ohne RNG-Verbrauch | Freigegebene Regeln, zulässige Projektionsfelder und deterministische Reihenfolgen |
| IF-04 Session/Query | Nachfolgende Version-/Cursor-/Retry-/Abbruchsemantik | Konkrete Wire-Varianten und C1-VIS; Limits aus expliziter Hostkonfiguration |
| IF-05 Agent | Kooperative Schritte, Planbindung, Prüfung jedes übernommenen Befehls | C1-END und freigegebene Fallbacks/Budgets; kein erfundener legaler Zug |
| IF-06 Simulation | Eigenes sichtbasiertes Modell, eigener Suchseed | C1-VIS/O-3, Zufallsübergänge und zulässige Annahmen; keine echte RNG-Zukunft |
| IF-07 Content/Replay | Versions-/Digestprüfung und geschlossene Eingaben | Effektive Definitionen, Mission/Profil, Kanonisierungs- und Orakelabnahme |
| IF-08 Uhr | Hostzuständigkeit, monotone Zeit, serielle Annahme | Bei Uhrbetrieb C1-CLOCK/O-4; ohne Uhr kein Timeout-Soll erfinden |
| IF-11 Hostfähigkeiten | Plattform-/Ressourcenmerkmale zur Profilzulassung, keine Threadpflicht | konkreter Fähigkeitssatz, Modell-/Profilkompatibilität und begründete Ablehnung; Messnachweise folgen STACK/AI |

### Vollständigkeitsziel und Verhältnis zum ersten Spielprofil

Die Nutzer-Rückfrage vom 09.12.2026 zur vollständigen Vertragsbaseline ist in
[Issue #17 dokumentiert](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/17#issuecomment-7546590422).
Sie wählt **nicht** PA-01…PA-07. Profil A bleibt ein optionaler ausführbarer Prüf-/Implementierungsumfang; seine
Auswahl ist keine Voraussetzung dafür, den gemeinsamen Vertragsentwurf vollständig auszuarbeiten. Eine kleine
Aufstellung darf insbesondere nicht zum generischen HP-Modell oder zum globalen Einmalfeuern für alle Einheiten führen.

**Vollständig** bedeutet einen benannten Zielumfang über alle benötigten Vertragsfamilien, mit geschlossenen Datenformen,
belegter Semantik, Regeln für nicht unterstützte Varianten und zugeordneten Prüffällen. Es bedeutet weder „alle 26
Alt-Typen ungeprüft übernehmen“ noch „jede denkbare künftige Erweiterung vorweg implementieren“. Der folgende
Abdeckungsplan ist ein **Entwurf**, keine Aufnahme aller offenen Fähigkeiten in ein freigegebenes Spielprofil.

| Bereich | Im vollständigen Entwurf zu schließen | Konkreter Rest vor Freeze dieses Bereichs |
|---|---|---|
| Typen, Instanzen, Fähigkeiten (IF-01/02) | getrennte Definition/Instanz; ID je nutzbarer Waffeninstanz, aktueller Truppzustand, Komponenten-/Treadzustand statt universeller HP | UNT-D1…D4, WPN-D1…D4: ausgewählte Werte/Modelle, Kombinationszulassung und Komponentenzerstörung |
| Bewegung, Terrain, Belegung (IF-01/02/03) | explizite Budgets je Phase, GEV-Zulassung, Pfad, Kostenmodus, Feldmenge, wirksames D und Blocker | MOV-/TER-/LOS-Auswahl einschließlich Durchziehen/Stacking und ursachenbezogener Geländeeffekte; Profil A ist nur eine konkrete Option |
| Direkter Angriff, Ressourcen, Schaden (IF-02/03) | Attack mit Beiträgen und benanntem Ziel; gemeinsam aufgelöster Angriff, Wurfgruppen, automatische Ergebnisse und reale Änderungsfakten | konkrete Waffenrechte, Verbrauch, erlaubte Zusammenfassung, Tread-Sonderregel/WPN-D2 und Erholung je enthaltener Ursache |
| Transport (IF-01/02/03) | Träger-/Passagier-/Buchtbezug, Transfer-/Bereitschaftszeitpunkte, typisierte Ein-/Aussteigeabsicht, direkte Auswertung und ursachenbezogene endgültige Folgen je betroffenem Teil | TRP-D1…D6: Kapazitäten/Kosten, Positionen, Aktionsverbrauch, Feuer, Deckung und Überlebens-/Verlustfolgen; klassisch/Katalog/Forge nicht verschmelzen |
| Weitere regelwirksame Fähigkeiten (IF-01/02/03) | je aufgenommenem Verhalten eigene Definition, Command-/Query-/Eventvarianten und stabile Nichtunterstützungsantwort | Artillerie/Spotter, Hexrakete/Fläche, Rammen/Überrennen, Engineering einschließlich Reparatur/repairClass und Wracks benötigen abgegrenzte Soll-Spezifikation; bestehende capabilities sind keine Freigabe |
| Mission, Ziel, deklarative Ereignisse (IF-01/02/07) | normalisierter Start, Zielzustand/Abschluss, Szenario-Zuglimit, Verstärkungswellen/WaveId und begrenzte typisierte Bedingungen/Aktionen statt Skripttext | Rollen/Kernzahl/Gleichzeitigkeit, TRN-D5/OBJ-D6-Limitzählung/-folge, OBJ-D5-Wellen und Zielprüf-/Triggerreihenfolge; keine beliebige JSON-/Skriptlücke |
| Sicht und Projektion (IF-02/03/06) | öffentliche Sicht von Autorität/RNG trennen; erlaubte Fakten, Ereignisse und Fehler für einen gebundenen Sitz | offenes Anfangsprofil ist bestätigt; verdeckte Profile, Erinnerungswissen und indirekte Versions-/Querylecks bleiben O-2/O-3 |
| Session, Queries, Wire (IF-04) | atomarer Snapshot/Stream, Retry-/Sequenz-/Writerwechsel, geschlossene Ergebnisse, konkrete Angriffsprüfung getrennt von Vorschau | unabhängiges C1-OPEN-08-Review, genaue Feld-/Diskriminatorformen und Serialisierung; Grenzwerte explizite Hostkonfiguration |
| Agent und Simulation (IF-05/06) | kooperative Schritte, Planbindung, sichtbasierter Simulator mit eigenem Suchseed, Strategiereferenzen als Daten | Fallback, Simulationsannahmen/Diagnosen und Budgetformen; keine Wahl einer KI-Bibliothek oder Trainingsplattform als Nebenwirkung |
| Content, Editor, Save/Replay (IF-07) | gemeinsame Validatoren für Loader und Rules-Start, geschlossener Snapshot, vollständiger aktueller RNG-Stand, kanonische Bytes/Versionen/Checkpoints | gewählte Definitionen/Trigger, Kräftebudget/forceBudgetWeight samt Zählmenge, konkrete Import-/Startfehler und Referenzorakel; Assets/UI-Templates sind keine Regelwerte |
| Hostuhr und Zeitspiel (IF-08) | hostinterne Zeitursache, monotone Zeitquelle, TurnToken, serielle Grenzordnung; lokale und entfernte Session mit gleicher Semantik | Zeitkonto/Timeout-/Pause-/Disconnect-Policy aus O-4; Uhr vorsehen heißt nicht ungeklärte Timeoutwirkung einfrieren |
| Hostfähigkeiten / Browser (IF-11) | Fähigkeitssatz zur Profilzulassung, Ressourcen-/Modellkompatibilität, keine Threadpflicht im gemeinsamen Vertrag | konkrete Fähigkeits-/Fehlerformen und späterer Messnachweis; Browser bis Mittel/optional Trainiert, Editor, Mensch–KI und KI–KI bleiben erhalten |

IF-11 war im Katalog der Arbeitspakete bereits enthalten und wird hier als fehlende Matrixzeile nachgeführt, nicht neu
erfunden. IF-09/10 bleiben für den gesonderten allgemeinen KI-/Trainingsvorschlag reserviert. UI-Controls, UI-Templates,
Trainingsformate und eine Netzwerkauthentifizierungsimplementierung sind keine zusätzlichen Pflicht-APIs von CONTRACT-1.

Für einen **vollständigen Freeze** muss jede enthaltene Zeile fachlich und technisch geschlossen sein. Solange das nicht
der Fall ist, heißt das Ergebnis vollständiger **Entwurf mit benannten Lücken**, nicht fertige Vertragsbaseline. Eine
spätere Teilfreigabe muss ihre Grenzen ausdrücklich benennen; sie ist weder Pflicht noch Ersatz für das Gesamtziel.
Technische Details dürfen parallel konkretisiert werden, ohne erst eine kleine Typmenge auszuwählen.

Die technischen Festlegungen unten gehören zum ausgearbeiteten **Entwurf**, nicht zu einem selbst erteilten Release.
Eine Freigabe eines Teilumfangs darf ausschließlich die tatsächlich erfüllten Abhängigkeiten einschließen.

## 4. Vorgeschlagene Daten- und Ereignisformen

Die folgenden Tabellen benennen die logischen Formen. Die **vollständigen exakten Felder/Tags** von C1-DRAFT-6
stehen einmalig in [contracts.md §12](contracts.md#12-vollständiger-feld--und-variantenkatalog-c1-draft-6).
UnitTarget/ComponentTarget/TreadsTarget bezeichnen dort TargetRef.Unit/Component/Treads; Hex ist eine explizite
zusätzliche, fachlich noch nicht geschlossene Variante. Es gibt keinen zweiten Fire-Einzelbeitragsbefehl.
AttackOutcome.finalEffects/Consequence.effectIds referenzieren tatsächliche EffectIds; keine doppelt angewandten
eingebetteten Schadenspayloads. Nicht jeder durch den Feldkatalog ausdrückbare Profilfall ist freigegeben.


Diese Tabelle konkretisiert die spätere C#-Ableitung. Sie ist **kein bereits kompilierter oder freigegebener Typensatz**.
Fachlich offene Felder sind benannt statt durch beliebiges JSON, Vererbung mit unbekannten Payloads oder eine zweite
Regelimplementierung in einem Fake ersetzt. Ein Codebaseline-PR muss die gewählten Formen exakt und serialisierbar abbilden.

| Form | Inhalt des Kandidaten | Noch benötigte fachliche Ableitung |
|---|---|---|
| `UnitDefinition` | Typ-ID, expliziter Kostenmodus, Bewegungsbudgets/Zulassung, Waffen-/Fähigkeitsreferenzen, Grund-D, Ausgangszustand und Schadensklasse | minimale UNT; keine Infanterie-/Komponentenwirkung aus Grafik oder Instanz-ID ableiten |
| `WeaponDefinition` | Fähigkeit-/Waffen-ID, Angriff, Reichweite, ausdrückliche Einsatzbudgets und zugelassene Zielarten | WPN/FIR; erste Profilmenge benennen, keine erfundenen Mehrfachwaffen-/Munitionswerte |
| `TerrainDefinition` | Terrain-ID, Kosten je Bewegungsart, typabhängige Verteidigungswirkung, LOS-Blocker; Unpassierbarkeit explizit | freigegebene TER-/UNT-Werte, keine Float-Infinity im Wireformat |
| `RuleProfile` | Profil-ID/Revision, enthaltene freigegebene Regel-IDs, Phasenfolge, Ziel-/LOS-/Bewegungs-/RNG-/Uhrpolicies | Auswahl aus Abschnitt 2; unbekannte Kombinationen vor Matchbeginn abweisen |
| `MissionDefinition` | gültige Hexfelder/Terrainbelegung, Sitze/Startseite, Anfangseinheiten mit eindeutigen IDs/Positionen, sitzbezogene Ziele | C1-COORD/OBJ/TER, zulässige Aufstellungen/Kernzahl; kein beliebiger Skripttext |
| `StartSnapshot` | normalisierte Mission plus effektive Definitionen/Profil, Schema-/Rulesversion und Digest; Hash-Eingabe ohne eigenes oberstes `digest`-Feld; Seed/RNG-Kennung im MatchRecord gebunden | geschlossenes Schema nach UNT/WPN/Profil; kein aktueller Katalog als zusätzliche Pflichtquelle |
| `UnitState` | host-interne Instanz-ID/Typreferenz, Besitzer, Position, typabhängiger Schadens-/Komponentenzustand, Erholungsursache und verbrauchte Aktionen | gewöhnliche HP/Deaktivierung nicht pauschal auf Goblin-Komponenten übertragen; konkrete UNT-/WPN-/TRN-Formen fehlen |
| `PlayerView` | Match/Sitz, öffentliche Version/Phase/aktive Seite/Runde/Aktivierung/Status, erlaubte Karten-/Einheiten-/Zielfakten | C1-VIS; auch Metadaten und ausgelassene Felder auf Lecks prüfen; keine Gleichsetzung unbekannt mit 0 |
| `Command` | vorgeschlagene Varianten `Move(UnitId, Destination)`, `Attack(Contributions, TargetRef)`, `EndPhase` | technische Form noch Entwurf; Beiträge/Ziele/Budgets aus UNT/WPN/Profil. Keine zweite Fire-Variante nur für einen Einzelbeitrag |
| `SystemCommand` | eigene host-interne Variantenfamilie; bei freigegebenem Uhrprofil z. B. `TimeExpired(SeatId, TurnToken)` | C1-CLOCK/O-4; im uhrlosen Profil keine Timeoutwirkung; nicht im Client-Commanddecoder akzeptieren |
| `GameEvent` | geordnete geschlossene Varianten für UnitMoved, AttackResolved, freigegebene Änderungsfakten, UnitRecovered, PhaseChanged, MatchEnded | siehe folgende Tabellen; keine automatische Übertragung aller Hostfakten an Spieler |
| `PlayerEvent` | ausschließlich die erlaubte, typisierte Projektion der für den Sitz freigegebenen GameEvent-Fakten | C1-VIS/O-2; gleicher Typname allein garantiert keinen Sichtfilter |
| `Rejection` | stabiler Code, optionale freigegebene RuleRef, ausschließlich typisierte zulässige Details | ein zutreffender stabiler Code, keine öffentliche Prüfpriorität; interne Diagnose ist keine beliebige öffentliche Datenlast |
| `CommandEnvelope` | MatchId, gebundener SeatId, ClientSeq, ExpectedStateVersion, Command | Serialisierung/Versionen/Idempotenz gemäß Abschnitt 5 |
| `SubmitReceipt` | Seq/Requestbindung, Accepted oder fachliche Ablehnung/Stale, zugehörige Version/Cursor und erlaubter Code | keine neue PlayerView; Conflict/OutOfOrder getrennt, kein Zurücksetzen durch alten Retry |
| `JoinResult/WriterResumeInfo` | autorisierter Sitz/Modus, neue Writerbindung bei Wiederaufnahme, NextClientSeq und letzter Receipt; atomarer Kontrollstand | Nicht aus StateVersion/Cursor rekonstruieren; alte Writerbindung einzäunen, bekannte unklare Requests unverändert klären |
| `QueryEnvelope/Result` | Match/Sitz/StateVersion und geschlossene Query; Ergebnis mit Bezugsstand/ViewHash oder StaleQuery/Rejected | Areas, LegalActions und konkrete ValidateAttack-Prüfung getrennt; Kombinationen nicht pauschal exponentiell aufzählen |
| `Subscription` | atomarer Anfangssnapshot oder Wiederholung ab Cursor, danach geordneter Strom; explizites Ende/Resync und Dispose | endliche Hostlimits, keine stille Drop-/Disconnect-Regel |

| Ereignis | Vorgeschlagener Mindestinhalt | Abgrenzung |
|---|---|---|
| UnitMoved | Einheit, vorheriges/tatsächliches Zielfeld, tatsächlich genommener Pfad, Phase | Verdeckte Zwischeninformationen nur nach erlaubter PlayerEvent-Projektion ausgeben. |
| AttackResolved | AttackId, eingesetzte Beiträge, deklarierter Zielbezug, Wurfgruppen und Ergebnisse je betroffenem Empfänger | Ein zusammenfassendes Ereignis je Angriff; Automatikgrund statt erfundenem Würfelindex, keine echte RNG-Zukunft. |
| UnitRecovered | Einheit und wirksame Aktivierung | Kein unklarer `+1/+2`-Zugoffset als öffentliche Erholungsregel. |
| PhaseChanged | vorherige/nächste Phase, aktive Seite, Runde, Aktivierung | Eine Phasenautomatik erzeugt keine zweite unabhängige Regelimplementierung. |
| MatchEnded | eindeutiges terminales Ergebnis und freigegebener Ziel-/Grundbezug | Kein `false`/`null`, das je nach Empfänger verschiedene Ergebnisse bedeutet. |

Vorgeschlagene Angriffsformen im Detail (keine bereits freigegebene C#-API):

| Form | Geschlossener Inhalt / technische Semantik |
|---|---|
| Contribution | unitId, abilityId und method=Direct oder Spotted(spotterId); doppelte Verwendung desselben unteilbaren Ressourcenrechts ablehnen; Spotted braucht eigene fachliche Zulassung |
| TargetRef | Unit(unitId), Component(unitId,componentId), Treads(unitId) oder Hex(hex); Profilzulassung explizit, Hex-/Flächenwirkung fachlich noch zu schließen |
| ResolutionGroup | Gruppen-ID plus Rolled(id,die=1…6) oder Automatic(id,reason=HighOdds / BelowMinimumOdds / ZeroDefense); weitere Fälle nur durch benannte Regeln |
| AttackOutcome | recipient, role, direct=Some(DirectEvaluation) oder None, consequences mit effectIds und finalEffects als EffectId-Liste; keine zweite Kopie des Schadens |
| RngStart / RngState | benannte Algorithmus-/Initialisierungs-/W6-Verfahren, Seed-/Streamparameter bzw. vollständiger aktueller Zustand; nur host-intern/autorisiert persistieren |

Die Wirkung eines Angriffs kann mehrere Empfänger betreffen; ein gemeinsamer Wurfbezug lässt getrennte Quoten/
Ergebnisse etwa für Träger und Passagiere zu, ohne deren Schadensregel vorwegzunehmen. Keine künstliche 5:1-Klasse
für D0 oder kein-Effekt-Automatik. Reihenfolge von Beiträgen/Wurfgruppen/Empfängern muss im gewählten Profil bestimmt sein.

Vorschlag für atomare Verarbeitung: alle Beiträge/Ziele prüfen, dann Ressourcen und Zufall gemäß Regel gemeinsam
auflösen; ein unzulässiger Beitrag verwirft den ganzen Angriff ohne Teilverbrauch. AttackResolved berichtet die
Auflösung, die Folgeereignisse UnitDisabled/InfantryReduced/WeaponDestroyed/TreadsLost/UnitDestroyed berichten reale
Änderungen. Zustand und PlayerUpdate berücksichtigen jede Änderung genau einmal. Alle Fakten desselben Regelschritts
teilen eine StateVersion; anschließend Zielprüfung nach dem noch zu bestätigenden C1-GOAL-CHECK.
Name, Autorität, Feldformen und erlaubte Varianten gehören ins unabhängige Baseline-Review.

Contentvalidierung liefert vor Matchbeginn benannte Fehler für ungültige Starts/IDs/Versionen; unerwartete technische
Fehler sind davon getrennt. `CreateMatch` muss ungültige Starts ebenfalls definiert ablehnen, auch wenn ein Aufrufer den
Loader umgeht. Die endgültige Ergebnis-/Fehlerunion gehört zum selben Baseline-Review wie die oben genannten Formen.

### Feldzuschnitt für Komponenten und Transport

Die folgenden geschlossenen Formen sind der **weitere Vertragsentwurf**, keine Übernahme aller Altregeln. Sie
verhindern, dass ein erstes Profil mit normalen Einheiten die später benötigten Daten prinzipiell nicht ausdrücken kann.
Konkrete Mengen, Zulässigkeiten und Wirkungen bleiben an die benannten UNT-/WPN-/TRP-Entscheidungen gebunden.

| Form | Vorgeschlagene Felder / Varianten | Noch zu schließen |
|---|---|---|
| ComponentRef | UnitId + stabile ComponentId; Treads haben einen eigenen TreadsTarget(UnitId), keine erfundene Waffenverteidigung | WPN-D1/-D2: erlaubte Komponentenarten und Tread-Sonderregel |
| SystemLayout | SystemDefinitionId, anfängliche Treads, geordnete Weapon-/Tool-/Bay-Slotdefinitionen, Bewegungsband-/Zerstörungsregelreferenzen | konkrete Zahlen/Schwellen und nutzbare Module nach UNT-D3; keine pauschale Gleichsetzung Legacy/FULL |
| SystemState | aktuelle Treads; je Slot stabile ID und WeaponState(Intact/Destroyed/Spent), ToolState(Intact/Destroyed) oder BayState(Intact mit Readiness oder Destroyed); Readiness = Ready oder From(ActivationRef), Aktionsverbrauch getrennt | abgeleitete Plattformzerstörung nach gewählter Regel, nicht aus Gesamt-HP oder allein intakten Buchten |
| TransportTiming | LastEmbark/LastDisembark: Never oder At(ActivationRef); PassengerFireReadiness: Ready oder From(ActivationRef); je transportfähiger Einheit auch nach dem Aussteigen | Transportfristen TRP-D2/-D3 wählen, keine Übernahme eines bloßen turn+1-Offsets |
| WeaponUse | AbilityInstanceId, Bezugsaktivierung, verbrauchte Einsätze; Munitionszustand ausdrücklich MissionUnlimited oder MissionRemaining(count) | Budget/Reset und zulässige Kombination je Waffe; keine mehrfach nutzbare Waffeninstanz durch Klassenaggregation |
| CombatEvaluation | direkte CrtEvaluation(wirksames A/D, Quotenband bzw. Automatikgrund, NE/D/X) oder TreadEvaluation(Regelreferenz, Angriff, Erfolg/Verlust) mit Wurfgruppenbezug; getrennte Consequences und FinalEffects im AttackOutcome | Tread-Wirkung und Ziehreihenfolge WPN-D2; keine künstliche D0-/5:1- oder CRT-X-Kodierung des Tread-Verlusts |
| UnitLocation | MapCell(Hex) oder CarriedBy(CarrierId, MountRef); MountRef = OpenDeck oder DroneBay(ComponentId) | räumliche Lade-/Absitz-/Notausstiegsregel TRP-D2/-D5; kein zweites unabhängig veränderbares Passagier-Hexfeld |
| CargoPolicy | zugelassene Passagiertypen, Kapazitäts-/Kostenregel, zulässige MountRefs, Lade-/Absitz-/Feuer-/Verlustregelreferenzen | getrennte Auswahl klassisch/Katalog/Forge; keine Kapazität 3 oder Drohnenkosten als versteckter Default |
| TransportCommand | Embark(CargoId, CarrierId, MountRef) oder Disembark(CargoId, Destination); nur für ausdrücklich enthaltene Transportprofile | Phasen, Reichweite, Belegung, Aktionsverbrauch und Buchtwahl TRP-D2/-D6; keine Aktivierung allein durch vorhandenes cargoRef |
| Transportänderungen | CargoEmbarked(CargoId, CarrierId, MountRef, FromHex), CargoDisembarked(CargoId, CarrierId, MountRef, ToHex, Cause) | Cause und Reihenfolge für freiwilligen Vorgang bzw. Trägerverlust konkret bestätigen; Ramm-/sonstige Varianten erst mit ihrer Regel |
| Verlustfakten | WeaponDestroyed, TreadsLost, BayDestroyed und UnitDestroyed mit betroffenen IDs und benanntem Ursachenbezug | Buchtverlust und Plattformverlust getrennt; kein zusätzliches CargoDestroyed, das denselben Tod ein zweites Mal anwendet |

TargetRef im vollständigen Kandidaten unterscheidet damit UnitTarget, ComponentTarget und TreadsTarget. Ein
Flächen-/Hexziel benötigt seine eigene spätere Variante; ein Profil mit ausschließlich UnitTarget lehnt die anderen
bekannten Aktionen definiert ab, statt sie als normales Einheitenfeuer auszuführen. Die vorhandene AttackOutcome-Skizze
wird für den vollständigen Umfang als Empfänger-/Rollenbezug mit direkter Auswertung, Konsequenzen und endgültigen Effekten konkretisiert:
A/D und NE/D/X sind Felder der CRT-Variante, kein universeller Tread-Schadensvertrag.

Transportierte Einheiten behalten Identität, eigenen Schadenszustand und eigene Ressourcen. Die aktuelle Kartenposition
folgt für CarriedBy der Trägerposition; Träger-/Passagierlisten sind daraus konsistent abzuleiten. Regeln für zulässige
Trägerketten, Stapelung und frei werdende Plätze gehören zur Transportvalidierung, nicht zum Zufallsverhalten eines
Serialisierers. AttackResolved kann den getroffenen Träger und jeden betroffenen Passagier getrennt referenzieren;
die Datenform entscheidet weder über Immunität noch darüber, wer bei einem konkreten Ergebnis überlebt.

#### Transportzeitbezug und Bereitschaft

Technischer Vorschlag nach dem Review: `ActivationRef = SeatId + OwnActivationNumber`, getrennt von Runde,
StateVersion und Hostuhr. `TransportTiming` gehört zur transportfähigen Einheit, auch außerhalb eines Trägers, und enthält LastEmbark/LastDisembark
(je Never oder At(ActivationRef)) sowie PassengerFireReadiness (Ready oder From(ActivationRef)).
Die Bereitschaft eines intakten Buchtslots ist ebenfalls Ready oder From(ActivationRef); zerstört ist ein eigener
Slotzustand, kein unendlich weit in die Zukunft gesetzter Zeitpunkt. Kein fehlender Wert wird als sofort bereit gedeutet.

Damit lassen sich die Ist-Fakten `embarkedThisTurn`, `disembarkedThisTurn`, `droneReadyTurn` und
`readyFromTurn` ohne flüchtige UI-Flags ausdrücken. Letztere sind in R-TRP-002…004 und im gepinnten
`catalog-specialists-runtime.js:132–146` belegt. Die v3-Auswahl muss noch festlegen, welche Vorgänge sich innerhalb
welcher Aktivierung sperren, welche Grenze eine Drohne/Bucht freigibt und wann verbrauchte Aktionen zurückgesetzt werden.
Insbesondere wird das alte `turn + 1` nicht ungeprüft als neue Frist übernommen.

Soweit die gewählte Regel diese Daten benötigt, sind sie regelwirksamer Zustand in Snapshot/Savegame, Hash und
Checkpoint; Load/Resume setzt sie nicht zurück. Öffentliche Sichten erhalten nur die für ihren Sitz erlaubten Angaben.
Eine konkrete ValidateAttack-/Transportabfrage und die Ausführung prüfen dieselbe Bereitschaft am angegebenen Stand.
Eine Query schaltet keine Bucht oder Drohne frei und ändert keinen Transferzeitpunkt.
Der Wechsel von CarriedBy nach MapCell entfernt TransportTiming nicht: LastDisembark hält den
Aussteigevorgang fest; LastEmbark und PassengerFireReadiness bleiben an derselben Einheit erhalten.
Insbesondere gilt eine gewählte Drohnen-Bereitschaftsgrenze auch nach dem Aufstellen weiter
(Ist: droneReadyTurn wird beim Aufstellen gesetzt, nicht beim Verlust des Passagierstatus gelöscht).
Der Feldname bezeichnet den Transportbezug, keine Beschränkung auf aktuell eingeschiffte Einheiten;
wann Bereitschaft erreicht ist, bestimmt weiterhin die ausgewählte Regel.

#### Direkter Treffer und ursachenbezogener Folgeverlust

CombatEvaluation beschreibt weiter die **direkte** CRT-/Tread-Auswertung. Der Empfängerbericht AttackOutcome trägt
zusätzlich DirectEvaluation (NotDirectlyEvaluated oder Evaluated mit Auswertung/Wurfgruppenbezug),
Consequences[] und die endgültigen typisierten FinalEffects. Eine Konsequenz referenziert die tatsächlichen EffectIds, RuleRef und den
ursächlichen Verlust als CarrierLost(CarrierId) oder BayLost(CarrierId, BayId), bei einem Angriff mit Bezug auf dessen
Auflösung. Ein direkt betroffenes Ziel und ein nur durch Folgeverlust betroffenes Frachtstück sind unterscheidbar.
Andere Ursachen brauchen mit ihrer Regel eigene Varianten, keine frei formulierte Payload.

Belegter Ist-Fall, **keine automatische v3-Regelwahl**: `catalog-base-runtime.js:103–106` bewahrt für die Drohne
`directResult` (z. B. NE) und setzt das endgültige Ergebnis bei zerstörtem Träger auf X mit
`cause mechanical-carrier-loss`. Im Kandidaten bleibt daher DirectEvaluation=CrtEvaluation(NE) erhalten; eine
CarrierLost-Konsequenz trägt FinalEffect=DestroyUnit. Das ist kein zweiter direkter X-Treffer und erhält keinen
zusätzlichen Würfelwurf. Buchtverlust und Plattformverlust erhalten unterschiedliche Ursachenreferenzen.

FinalEffects referenzieren dieselben Änderungsfakten, die im atomaren Schritt ausgegeben werden. Zusammenfassung,
Konsequenz und UnitDestroyed beschreiben einen Verlust, wenden ihn nicht dreimal an. Ohne direkte Auswertung gibt es
keinen erfundenen A/D-/Quoten-/Würfelwert. Ob und welche Passagiere durch Träger-/Buchtverlust sterben oder aussteigen,
bleibt TRP-D5; dieses Datenmodell nimmt die Auswahl nicht vorweg.

Diese Formen benötigen unabhängiges Review und zugeordnete Konformitätsfälle zusätzlich zur bisherigen kleinen
Beispielmission. Die vorhandenen PA-T-Fälle belegen weder Komponenten- noch Transportkonformität. Ein
vollständiges Feldschema für alle übrigen Fähigkeiten wird durch diese Tabelle nicht als erledigt ausgegeben.

#### Missionslimit, Wellen, Kräftebudget und Reparatur

Die Abdeckung enthält ausdrücklich Szenario-Zuglimit (TRN-D5/OBJ-D6), Verstärkungswellen (OBJ-D5) und Kräftebudget
in Startvalidierung/Editor. Ein Szenario-Zuglimit zählt Regelübergänge; es ist **keine** Multiplayer-Spieluhr und keine
Anweisung, nach einer Host-Wartezeit zu verlieren. Zu schließen sind begonnen/abgeschlossen, Seite/Runde, Prüfpunkt,
Limitfolge sowie die Priorität gegenüber Zielerfüllung und Deadline-Entfernung (R-OBJ-008).
`NoTurnLimit` und ein konkret parametriertes Limit müssen im Missionsschema verschieden sein.

Eine ReinforcementWave hat eine stabile WaveId, Besitzer, explizite Anfangseinheiten und eine typisierte
Aktivierungs-/Triggerreferenz. Im Zustands-/Replaymodell ist mindestens Pending gegenüber tatsächlich eingetretenen
oder durch eine bestätigte Regel verworfenen Wellen zu unterscheiden. Ob Pending zum feindlichen Überleben bzw.
Missionsziel zählt, wie belegte Eintrittsfelder behandelt werden und was am Limit/Spielende geschieht, ist OBJ-D5;
weder sofortiges Spawnen noch eine automatische Zielverlängerung wird als Default eingeführt.

`forceBudgetWeight` ist ein Ist-Datenfeld aus R-UNT-002, kein Beleg einer bereits geltenden v3-Budgetregel.
Der belegte U06-Wert 0,5 ist im Vertragsvorschlag als exakter Bruch 1/2 darstellbar, ohne binäre Floatrechnung.
Wenn ein Kräftebudgetprofil gewählt wird, braucht es explizite Gewichte, Budgeteinheit/-grenze, Zählmenge
(Starttruppen/Wellen/Passagiere) und Überbudgetfehler. Ein fehlendes Gewicht wird nicht durch 1 oder 0 ersetzt.
Editor und Rules-Start müssen dieselbe gewählte Rechnung prüfen; ohne ausgewählte Budgetregel wird sie nicht
durch die bloße Existenz eines Katalogfelds eingeschaltet.

Reparatur gehört zur Engineering-Abdeckung. `repairClass` dient als explizite Daten-/Regelreferenz zur zulässigen
Zielklasse, nicht als Heilbefehl oder allgemeine HP-Regel. Werkzeugzustand, Materialkosten, Reichweite, Phase,
Zielzustand und tatsächliche Reparaturwirkung benötigen ihre abgegrenzte Engineering-Spezifikation. Der
Vertragsnachtrag leitet daraus weder universelle Heilung noch eine neue Wiederbelebungs-/Tread-Regel ab.

Bewusst noch nicht vorgezogen: konkrete Trigger-DSL, sämtliche konkreten Waffenslot-Werte/Systemregeln, Trainingsformate, Transport-
Authentifizierung, UI-Typen und Fakes. Ein erstmalig nicht benötigtes Modul bekommt dadurch kein Leerprojekt.

## 5. Technische Festlegungen des Kandidaten

### Identität, Versionen und Datenbesitz

- IDs sind getrennte Werttypen, keine austauschbaren Strings. Für Regel-/Content-IDs gilt
  `[A-Za-z0-9][A-Za-z0-9._:-]{0,95}`, Vergleich ordinal und groß-/kleinschreibungsabhängig.
  Match-/Strom-Epochen sind nichtleere UUIDs. Keine lokalen Pfade oder lokalisierten Anzeigenamen als Identität.
- Zustandsversion, ClientSeq, Cursorposition und Aktivierungsnummer sind getrennte nichtnegative uint64-Werte.
  Auf JSON/Wire als Dezimalstrings ohne führende Nullen, damit JavaScript sie nicht oberhalb 2^53 rundet.
  Erster ClientSeq-Wert ist 1; Zustandsversion und Cursorposition beginnen bei 0. Überlauf ist ein technischer Fehler,
  keine Rücksetzung auf 0 und keine neue Partie durch Zufall.
- Öffentlicher Cursor: `StreamEpoch + Position`, an Match und berechtigten Sitz gebunden. Er ist keine Regelversion.
  Andere Epoche, fremder Sitz, zukünftige Position oder zu alter Cursor führen zu ausdrücklichem Resync.
- `MatchState` bleibt abstrakt und host-intern; Rules besitzt die Repräsentation einschließlich RNG.
  Die gemeinsame Zusammenfassung enthält Version/Status/aktive Seite/Phase, keine auslesbare generische Datenlast.
  Ein Fake darf eine andere interne Form haben. Frühere Zustände und zurückgegebene Snapshots bleiben unverändert.
- Öffentliche Records und Sammlungen besitzen unveränderliche Werte bzw. eigene Kopien. `IReadOnlyList` über einer
  nachträglich veränderten Fremdliste und `ReadOnlyMemory` über fremd beschreibbaren Bytes reichen nicht als Garantie.
- Ergebnisse unterscheiden laufend, Sieg/Niederlage und Unentschieden ausdrücklich. Ein leeres Gewinnerfeld wird nicht
  abhängig vom Aufrufer als laufend oder als Unentschieden interpretiert. Ziele/Ergebnispriorität bleiben C1-OBJ.

### Geschlossene Ergebnisse und Fehlerkatalog zur Prüfung

Diese Formen konkretisieren C1-OPEN-08 **als technischen Vorschlag**, unabhängig von einer Auswahl von Profil A.
Ein fehlender Erfolgswert ist kein Fehlercode; ein Protokollfehler ist kein fachlich abgelehnter Spielzug.

| Vorgang | Vorgeschlagene geschlossene Ergebnisse |
|---|---|
| CreateMatch / Startvalidierung | Created(MatchState) oder StartRejected(ValidationIssue[]); keine nutzbare Teilpartie bei Fehlern |
| Join | Joined mit erlaubter Sicht-/Writerinformation, RequestRefused oder MatchUnavailable |
| Submit | Accepted(Receipt), Rejected(Receipt), Stale(Receipt), Conflict, OutOfOrder, RequestRefused oder MatchUnavailable |
| Query | QueryResult, StaleQuery, Rejected mit öffentlicher Rejection, RequestRefused oder MatchUnavailable |
| Subscribe-Start | Subscribed(Subscription) oder RequestRefused/MatchUnavailable; danach geordneter Strom mit ausdrücklichem ResyncRequired/Ende |

Accepted/Rejected/Stale sind die gespeicherten **Receipt-Varianten**; nur sie verbrauchen gemäß der beschriebenen
Sequenzpolicy eine erstmalige ClientSeq. Conflict und OutOfOrder sind Submit-Antworten, keine neuen gespeicherten
Receipts. RequestRefused bezeichnet einen ungültigen/unberechtigten Protokollrequest, MatchUnavailable ein nicht
verfügbares Match. Beide sind ohne Regel-/RNG-Wirkung und ohne Verbrauch einer autorisierten Sequenz.
Eine technische Ausnahme bzw. ein Transportabbruch bleibt davon getrennt; nach möglicherweise erfolgtem Commit gilt
die Retryregel. Es wird keine technische Störung als fachliches NE oder Rejected gespeichert.

Vorgeschlagene RequestRefused-Codes: InvalidFrame, UnsupportedContractVersion, UnsupportedVariant, Unauthorized,
WriterReplaced und RequestLimitExceeded (explizite technische Frame-/Sammlungsgrenze). Unbekannte Felder/falsche Zahlform sind InvalidFrame; ein unbekannter Diskriminator ist UnsupportedVariant.
Fremde/ungültige Bindungen erhalten keine fremden Sequenz-, Versions- oder Matchinformationen. Nur eine berechtigte
Bindung darf erwartete Sequenzen bzw. aktuelle Versionen in OutOfOrder/Stale/StaleQuery erhalten. Die konkrete
Authentifizierung bleibt Transportaufgabe, die Berechtigungsprüfung gilt auch für Standalone.

| Vorgeschlagener fachlicher Code | Nachzuweisender Grund; Details nur soweit dem Sitz erlaubt |
|---|---|
| MatchEnded | Partie ist terminal |
| InactiveSeat | berechtigter Sitz ist für die angefragte Aktion nicht am Zug |
| WrongPhase | konkrete Aktion ist in der aktuellen Phase unzulässig |
| ActorUnavailable | Akteur fehlt, ist nicht verfügbar oder darf von diesem Sitz nicht benutzt werden |
| AbilityUnavailable | gewählte Fähigkeit/Instanz ist nicht vorhanden oder aktuell nicht einsetzbar |
| TargetUnavailable | Ziel ist unbekannt, nicht verfügbar oder kein zulässiges Ziel; keine unterschiedlichen Codes zur Offenlegung verborgener Einheiten |
| OutOfRange | konkrete Aktion verletzt die gültige Reichweiten-/Abstandsregel |
| LineOfSightBlocked | benötigte freie Sichtlinie fehlt |
| DestinationUnavailable | Zielzelle ist für die konkrete Bewegung, Aufstellung oder Terrainaktion nicht zulässig |
| PathUnavailable | es gibt keinen nach Profil zulässigen Weg |
| BudgetExceeded | die konkrete Aktion überschreitet ihr verfügbares Einsatzbudget |
| InvalidContributionSet | Beiträge sind leer, doppelt oder als Zusammenstellung unzulässig |
| ProfileActionUnsupported | bekannte Vertragsaktion ist im gewählten Profil nicht enthalten |
| CargoCapacityExceeded | gewählte Ladung überschreitet die ausdrücklich festgelegte Kapazität |
| CargoTypeUnsupported | Fracht-/Mischtyp ist für diesen Träger oder diese Bucht nicht zugelassen |
| CargoTimingBlocked | Transferfolge verletzt eine ausgewählte Aktivierungs-/Zugfristenregel |
| CargoNotReady | Passagier oder intakte Bucht hat die ausgewählte Bereitschaftsgrenze noch nicht erreicht |
| ExpiredTurnToken | hostseitige Zeitursache gehört nicht zur aktuellen Aktivierung; keine Wirkung auf neue Seite/Phase |

Diese Liste definiert keine neue Reichweiten-, Ressourcen-, Transport- oder Phasenregel. Jeder ausgegebene Code muss
aus der für den konkreten Request tatsächlich verletzten freigegebenen Regel folgen. Bei mehreren Gründen genügt ein
zutreffender öffentlicher Code; **keine öffentliche Priorität** und keine Garantie vollständiger Fehlerlisten. Eine
optionale RuleRef verweist auf die maßgebliche freigegebene Regelversion, nicht auf eine dynamisch geänderte Dokuzeile.
Weitere aufgenommene Fähigkeiten benötigen ihre konkret benannten Codes im selben Baseline-Review.

#### Zuordnung der Transportablehnungen

Der folgende Zuordnungsvorschlag konkretisiert den Katalog für ausdrücklich aufgenommene Transportregeln.
Die Alt-Codes sind Belege für Prüfstellen, keine übernommenen öffentlichen v3-Codes oder neue Spielregeln.
Altprüfungen fassen teilweise verschiedene Ursachen zusammen; dann ist die tatsächlich verletzte v3-Regel maßgeblich.

| Belegter Altfall / Prüfcode | Vorgeschlagener öffentlicher Code | Abgrenzung |
|---|---|---|
| Kapazität überschritten; CARGO_CAPACITY | CargoCapacityExceeded | Zulässige Kapazität/Kosten aus gewählter CargoPolicy; keine feste 3 als Vertragsdefault |
| nicht zulässiger Fracht-/Mischtyp; UNSUPPORTED_CARGO bzw. CARGO_CAPACITY bei Mischung | CargoTypeUnsupported | Typ-/Mischregel konkret, nicht als fehlender Bewegungspunkt melden |
| Transfer im selben gesperrten Zug; CARGO_TURN oder entsprechender CARGO_SPENT-Teilgrund | CargoTimingBlocked | Bezug auf TransportTiming und ausgewählte Aktivierungsregel |
| Drohnenfeuer zu früh; DRONE_NOT_READY | CargoNotReady | FireReadiness am geprüften Bezugsstand, kein Wurf/Reset durch die Query |
| intakte Bucht noch nicht bereit; BAY_UNAVAILABLE-Teilgrund | CargoNotReady | zerstörte Bucht dagegen AbilityUnavailable, unbekannte/unzulässige Referenz TargetUnavailable |
| verbrauchtes Lade-/Aufstellbudget; DRONE_LOAD_BUDGET, DRONE_DEPLOY_BUDGET oder CARGO_SPENT-Teilgrund | BudgetExceeded oder AbilityUnavailable bei verbrauchter Fähigkeit | tatsächlich verletztes Einsatzrecht benennen; die alte Sammelprüfung bestimmt keine neue Fehlerpriorität |
| unzulässiges Aufstellfeld oder Terrain; DEPLOY_CELL, DRONE_LAND, DEPLOY_TERRAIN | DestinationUnavailable | Karten-/Abstands-/Belegungs-/Terrainregel des konkreten Vorgangs |
| verbotener Schuss an Bord; ABOARD_FIRE | AbilityUnavailable | FireAboard-Policy des konkreten Passagier-/Trägertyps |
| falsche Phase/Seite bzw. Ladeentfernung | WrongPhase / InactiveSeat / OutOfRange, nach tatsächlicher Ursache | alte Sammelcodes nicht als vollständige Aussage über den Ablehnungsgrund lesen |

#### Zuordnung der Engineering-Ablehnungen

Technischer Vorschlag zu R-ENG-009, Quelle `catalog-specialists-runtime.js:96–129` @ ce3f599;
die 19 dortigen Ist-Codes sind keine öffentlichen v3-Codes. Die geschlossenen v3-Jobs ersetzen die alten
job/target/option-Kombinationen. Decoderfehler bleiben von einer fachlich abgelehnten, wohlgeformten Aktion getrennt.
Keine dieser Zuordnungen aktiviert Engineering oder legt Material-/Bereitschafts-/Reparaturregeln fest.

| Belegter Altcode | Vorgeschlagene v3-Antwort | Abgrenzung nach tatsächlichem Grund |
|---|---|---|
| INVALID_ENGINEER_COMMAND | RequestRefused.InvalidFrame; bei unbekanntem Tag UnsupportedVariant | fehlende/falsche/zusätzliche Felder gehören zum Decoder, nicht zum gespeicherten Regel-Rejected |
| ENGINEER_UNAVAILABLE | ActorUnavailable / InactiveSeat / WrongPhase / BudgetExceeded / AbilityUnavailable | Akteur fehlt/unzulässig/deaktiviert/eingeschifft; falscher Sitz; falsche Phase; verbrauchtes Bewegungs-/Engineeringrecht; Engineering nach Ausstieg durch gewählte Regel gesperrt (AbilityUnavailable mit RuleRef); keine feste Fehlerpriorität |
| READY_TOOL_REQUIRED | AbilityUnavailable | fehlendes, zerstörtes oder noch unbereites erforderliches Werkzeug; RuleRef der gewählten Werkzeug-Zulässigkeitsregel mitgeben, erlaubte Details.Actor; keine erfundene AbilityId für ein Werkzeug und kein CargoNotReady |
| INVALID_ENGINEER_CELL | InvalidFrame bei falscher Form, sonst DestinationUnavailable / OutOfRange | keine vorhandene Kartenzelle bzw. verletzte Entfernung; Abstandsfehler nicht als unbekannte Variante melden |
| ENGINEER_CELL_OCCUPIED | DestinationUnavailable | belegtes Terrain-Zielfeld nach gewählter Belegungsregel; eigenes Feld bleibt ENG-D10 |
| INVALID_ENGINEER_TERRAIN | DestinationUnavailable | Terrainübergang/Brückenumgebung für den gewählten Job unzulässig |
| INVALID_WRECK_TARGET | InvalidFrame bei falscher Form | WreckId ist in Salvage bereits strukturell vorgeschrieben; wohlgeformte unbekannte Referenz fällt unter TargetUnavailable |
| SALVAGE_UNAVAILABLE | TargetUnavailable / OutOfRange / AbilityUnavailable | kein zulässiges verfügbares Wrack; Entfernung; keine freie Materialkapazität; letzteres mit RuleRef der Kapazitätsregel, nicht einem angeblich fehlenden Materialpreis |
| INVALID_REPAIR_TARGET | InvalidFrame bei falscher Form | geschlossener Job bestimmt UnitId/ComponentId; keine optionale freie target-Payload |
| REPAIR_UNAVAILABLE | TargetUnavailable / OutOfRange | totes/fremdes/eingeschifftes Ziel oder Selbstreparatur unzulässig; Entfernung getrennt |
| INVALID_VEHICLE_REPAIR | TargetUnavailable | Zielklasse/repairClass passt nicht zur Fahrzeugreparatur; keine Freigabe einer konkreten Zielklasse |
| REPAIR_EFFECT_UNAVAILABLE | AbilityUnavailable; ProfileActionUnsupported bei nicht aufgenommenem bekannten Modus | gewählter Effekt ist im gewählten Modell nicht anwendbar (z. B. nicht deaktiviert/bereits voller Wert); RestoreHealth bleibt ohne HP-Modell gesperrt; ungültiger Enumwert wird vorher als UnsupportedVariant abgelehnt |
| INVALID_SYSTEM_REPAIR | TargetUnavailable; InvalidFrame für alte option-Payload | Ziel ist kein zulässiges System; v3-RepairTreads/RepairComponent besitzt kein freies option-Feld |
| TREADS_FULL | AbilityUnavailable | kein nach gewählter Regel wiederherstellbarer Tread-Verlust; RuleRef der Reparaturregel |
| COMPONENT_REQUIRED | InvalidFrame | fehlende/leere/ungültige ComponentId ist bereits Form-/ID-Validierung |
| UNKNOWN_REPAIR_COMPONENT | TargetUnavailable | gültige Kennung bezeichnet keine zulässige Zielkomponente; keine Offenlegung verborgener Komponenten |
| NONREPAIRABLE_COMPONENT | AbilityUnavailable | Komponente vorhanden, aber intakt/verbraucht/verbrauchbar oder nach gewählter Regel nicht reparierbar; RuleRef der Reparaturregel |
| UNKNOWN_ENGINEER_JOB | RequestRefused.UnsupportedVariant | unbekannter EngineeringJob-Tag; bekannter, im Profil nicht aufgenommener Job dagegen ProfileActionUnsupported |
| INSUFFICIENT_MATERIAL | BudgetExceeded | erlaubte Details.Budget mit Akteur, available/required und RuleRef der Materialkostenregel; kein RNG-/Zustandsverbrauch |

AbilityUnavailable ist bewusst der gemeinsame fachliche Code für eine vorhandene, aber nicht einsetzbare
Engineeringfähigkeit. Die konkrete ausgewählte Werkzeug-/Reparatur-/Kapazitätsregel steht in RuleRef; Actor- oder
Target-Details nur soweit sichtbar, sonst None. Er bezeichnet keine Transportbereitschaft und benötigt keine neue
öffentliche Kopie aller Altfehler. BudgetExceeded umfasst Material und Aktionsbudgets; RuleRef bestimmt die Ressource,
available/required sind deren ganzzahlige Einheiten, kein Kräftebudgetgewicht. Die konkrete Regelkennung wird mit der
ausgewählten Regelversion festgelegt, nicht aus R-ENG-Dokumentnummern geraten. Queries und Apply müssen denselben
versionierten Ablehnungsgrund liefern; abgelehnte Aktionen verändern weder Material/Verbrauch/Gelände noch RNG.

Damit umfasst der vorgeschlagene fachliche Katalog in C1-DRAFT-6 weiterhin 18 Codes einschließlich ExpiredTurnToken. Öffentliche Details dürfen nur typisierte, erlaubte
Akteurs-/Träger-/Fähigkeits-/Zielreferenzen und zulässige Grenzangaben enthalten; interne Altcode-Texte werden nicht als
Datenlast weitergereicht. Mehrere gleichzeitig zutreffende Gründe erzeugen weiterhin keine öffentliche Prüfpriorität.
Diese Zuordnung legt weder Lade-/Absitz-/Feuerfristen noch Kapazitäten oder Feuer an Bord als v3-Soll fest.

StartRejected enthält mindestens einen typisierten ValidationIssue aus dem konkret gewählten Schema. Vorgeschlagene
Codes: UnsupportedRulesVersion, UnsupportedProfile, UnknownDefinition, DuplicateId, InvalidValue, InvalidMap,
InvalidRoster, InvalidObjective, DigestMismatch, HostLimitExceeded und UnsupportedSchemaVersion; dazu ein typisierter Eingabepfad und ggf. erlaubte Eingabe-IDs,
kein Exceptions-Stacktrace. Jeder Fehler ist einzeln wahr; eine vollständige Fehlerliste wird nicht versprochen.
Loader und Rules-Start dürfen denselben ungültigen Eingang nicht unterschiedlich als gültig behandeln. Das legt keine
der noch offenen konkreten Roster-/Zielwerte fest. Parser-/Vertragsformatfehler bleiben von Regelvalidierung getrennt.

Die vorhandenen CT-09…13/CT-18 und der ergänzte CT-35 spezifizieren diese Grenzen für die spätere Testimplementierung: alle Ergebnisvarianten
abbilden, gültige Codes erhalten, unzulässige Felder/Varianten vor Ausführung ablehnen, Sequenzverbrauch richtig
unterscheiden und Clientzustandsverlust klären. Der Katalog ist noch kein durch C# oder Wire-Loopback bestandener Nachweis.

### Session, Wiederaufnahme und Idempotenz

`IGameSession` gehört zu einem vom Host gebundenen Sitz und dessen Berechtigung. `Join` prüft die ContractVersion und
liefert die Bindung; ein mitgeschicktes SeatId allein autorisiert weder Submit noch Query. Ein lesender Beobachter kann
eine erlaubte Sicht erhalten, besitzt damit aber kein Befehlsrecht. Netzwerk-Authentifizierung bleibt Transportaufgabe.

**Wiederaufnahme nach Clientzustandsverlust:** Ein autorisierter Writer-Join wird am selben seriellen Annahmepunkt wie
Befehlscommits bearbeitet. Er erzeugt eine neue Writerbindung für den Sitz; vorherige Writerbindungen dürfen danach
keine neuen Requests mehr committen. Auch bereits wartende Requests müssen ihre Bindung vor dem Commit erneut prüfen.
Ein davor abgeschlossener Request bleibt im Receipt-/Sequenzstand enthalten. Ein reiner ReadOnly-Join verdrängt keinen
Writer. Die Writerbindung ist Host-/Transportkontext und kein Teil des kanonischen Idempotenzrequests.

JoinResult und Writer-Snapshot/Resync liefern explizites `WriterResumeInfo`: Bindung, `NextClientSeq`, letzter verarbeiteter
Receipt (wenn vorhanden), jeweils vom atomaren Kontrollstand. Sequenzstand ist nicht aus Cursor oder StateVersion
ableitbar, da auch Stale/Rejected Sequenzen verbrauchen. Ein gewöhnlicher Resync aktualisiert diesen Stand, ohne selbst
die Writerbindung zu ersetzen. Der Verlust lokaler Seq-/Pending-Daten erfordert den oben beschriebenen neuen Writer-Join.

Ein Client mit gespeicherter unklarer Anfrage wiederholt **denselben** kanonischen Request/dieselbe Seq auf der neuen
Bindung, bevor er frische Absichten sendet: Receipt vorhanden -> ursprüngliches Ergebnis, nicht committed -> normale
Prüfung ohne doppelte Wirkung. Hat er die Anfrage verloren, rekonstruiert er keine vermutete Absicht unter einer neuen
Seq, sondern synchronisiert die Sicht und beginnt erst mit einer ausdrücklich neuen Absicht bei `NextClientSeq`.
Ein Writer hält höchstens einen unklaren Originalrequest offen (identische Retries ausgenommen). NextClientSeq ist ein
Kontrollstand, kein reservierter Spielzug. Unautorisierte/lesende Bindungen erhalten dadurch keine Schreibberechtigung.

1. `Subscribe` ohne brauchbaren Cursor erzeugt atomar einen sitzgefilterten Snapshot mit Cursor C und meldet anschließend
   alle Updates nach C. Aufnahme/Pufferung und Snapshot besitzen denselben Schnitt. Ein dazwischen akzeptierter Befehl
   darf weder fehlen noch doppelt wirksam werden. Mit gültigem Cursor wird nach ihm wiederholt.
2. Der Host hat explizite endliche Grenzen für Wiederholungsfenster und Abonnentenpuffer; keine ungemessene Zahl wird als
   Spielregel festgelegt. Bei zu altem Cursor/neuer Epoche gibt es Snapshot-Resync. Bei Pufferüberlauf endet das Abonnement
   ausdrücklich mit Resync-Bedarf, statt unbemerkt Updates wegzulassen. Abbruch/Dispose entfernt die Anmeldung.
3. Ein akzeptierter atomarer Regelschritt erhöht StateVersion genau um 1, auch wenn er mehrere Ereignisse enthält.
   Ablehnungen/Abfragen ändern StateVersion und RNG nicht. Dauerhafte Sitz-/Statusmeldungen können den Cursor erhöhen,
   ohne die Regelversion zu ändern. Flüchtige Uhrsamples verändern weder Cursor noch Regelversion.
4. Der Kandidat kann im offenen Informationsprofil den Versionsfortschritt öffentlich ausgeben. Bei verdeckten Regeln
   ist noch zu prüfen, ob schon Update-Anzahl oder Versionszähler unzulässige Information liefern. Leere Eventlisten
   allein lösen dieses Problem nicht. Eine solche VIS-Baseline ist mit diesem Entwurf nicht freigegeben.
5. Idempotenzschlüssel ist `(MatchId, SeatId, ClientSeq)`. Derselbe Schlüssel und derselbe kanonische Request einschließlich
   ExpectedStateVersion liefern das ursprüngliche Ergebnis; diese Prüfung erfolgt **vor** einer neuen Stale-Prüfung.
   Anderer Request bei demselben Schlüssel liefert Conflict, keine zweite Wirkung.
6. Für erstmalige autorisierte, syntaktisch gültige Requests gilt die nächste Sequenznummer. Größere Lücken werden
   als OutOfOrder mit erlaubter Fortsetzungsinformation abgelehnt. Accepted/Rejected/Stale werden als Receipt gespeichert
   und verbrauchen jeweils eine Sequenznummer; Conflict, OutOfOrder und ungültige/unautorisierte Frames nicht.
   Nach Stale benötigt ein korrigierter Request eine neue Seq; ein Retry verändert seinen alten Request nicht.
7. Receipts bleiben für die Lebensdauer der gespeicherten Partie einschließlich Wiederverbindungen erhalten. Ein Host
   darf ältere Receipts auslagern, aber dieselbe Seq nicht erneut ausführen. Nach dokumentiertem Verlust/Ablauf eines
   gespeicherten Matchs gibt es MatchUnavailable; keine neue Partie unter derselben Identität. Persistenzimplementierung
   ist RUNTIME-/Serverarbeit. Ein lokaler Prozessneustart ist ohne beauftragte Persistenz kein stilles Resume-Versprechen.
8. Atomarer Commit umfasst Zustand, geordnete dauerhafte Updates und Receipt. Erst danach wird Accepted bestätigt.
   Verlorene Antwort erzeugt beim unveränderten Retry keine neue Wirkung. Abbruch vor Commit kann ohne Wirkung enden;
   Abbruch/Verbindungsverlust nach Commit rollt nichts zurück. Bei unklarer Antwort mit derselben Seq wiederholen.

Ein Submit-Receipt bestätigt ein bestimmtes Ergebnis samt zugehöriger Version, ist aber keine neue PlayerView.
Insbesondere darf der Receipt eines alten erfolgreichen Retries eine inzwischen neuere Sicht nicht zurücksetzen.
Die Sicht wird über Snapshot und geordneten Update-Strom fortgeschrieben; doppelt empfangene Updates werden anhand
ihres sitzgebundenen Cursors nicht noch einmal angewandt. Queryantworten gelten nur für ihren angegebenen Bezugsstand.

### Abfragen, Projektion und Fehler

- `QueryAsync` bleibt der Clientpfad für Areas/LegalActions. Query und Antwort sind an StateVersion gebunden.
  Nach zwischenzeitlichem Fortschritt gibt es StaleQuery, keine als aktuell bezeichnete Antwort auf alte Daten.
  Clientcache höchstens für denselben Sitz, dieselbe Sicht, dieselbe Version und denselben Queryinhalt verwenden.
- Abfragen verändern weder Zustand, RNG, Cursor, ClientSeq noch Receipts. Keine Eintragung als Spielbefehl ins Replay.
  Abfragen während/nach der Partie oder außerhalb eigener Aktivierung werden ausdrücklich nach Profil beantwortet.
- Legale Aktionsangebote sind von Bereichs-/Treffer-Vorschauen getrennte Varianten. Ein Vorschauwert ist keine Zusage,
  dass ein Befehl legal ist. Nur sichtbare eigene Einheiten dürfen über ihren Sitz abgefragt werden. Die Zulässigkeit
  von Vorschauen außerhalb eigener Aktivierung bleibt eine fachliche Auswahl; kein Frameworkdefault entscheidet sie.
- Autoritative GameEvents werden mit Vorher-/Nachher-Kontext in PlayerEvents übersetzt. PlayerView/PlayerEvents,
  Queryantworten, Agenteneingaben und öffentliche Fehler enthalten weder MatchState, echten RNG-Zustand noch StateHash.
  Sichtfilterung erfasst auch indirekte Lecks durch erreichbare Felder/LegalActions. C1-VIS/O-2 sind deshalb echte Grenzen.
- Die Query reserviert keine spätere Annahme. Bei gleicher maßgeblicher Version/Sitz und gültigen Eingaben dürfen
  Legalitätsangebot und konkrete Prüfung nicht ohne benannte fachliche Ursache widersprechen. Geometrische Vorschau
  ist kein Legalitätsangebot; ValidateAttack prüft die konkret gewählte Zusammenstellung ohne Zustand/RNG-Wirkung.
- Fachliche Ablehnung ist ein stabiler Code mit zulässiger RuleRef; unbekannte/unsichtbare fremde Ziele dürfen nicht
  allein durch verschiedene öffentliche Fehler aufgedeckt werden. Interne Diagnosen bleiben host-intern.
  Technische Fehler sind keine alternative Schadens-/Zugregel und werden nicht als fachlich abgelehnter Zug umetikettiert.
- Initial exakt passende ContractVersion; kein stilles Minor-/Patch-Downgrade. Unbekannte Wire-Varianten/-Felder,
  nicht unterstützte Profile oder Versionen werden definiert vor Ausführung abgelehnt. Zulässige Erweiterungen brauchen
  eine explizite Kompatibilitätsmatrix. Start-/Replayversion, RuleVersion und ContractVersion sind getrennt.

### Replay, Kanonisierung und Zufall

- Ein Replay besitzt normalisierte Mission, Aufstellung, effektive Definitionen/Profil, Engine-/Regeln-/Formatversion,
  RngStart mit Seed-/Stream-/Verfahrenskennungen sowie geordnete akzeptierte Client-/Systembefehle. MissionId oder Hash allein ersetzen diese Daten nicht.
  Nicht spielwirksame Anzeigen/Assets sind nicht stillschweigend RNG-/Regelinput. Kein Zugriff auf den aktuellen Katalog
  als fehlender Teil der alten Startdaten und kein automatisches Wiederbeleben historischer Engines.
- Hostzeit ist Diagnose, kein Replayeingang. Timeouts werden nur als freigegebene Systemursache aufgezeichnet. Export
  von Host-Replaydaten ist nicht die Spielersicht; bei verdeckter Information braucht die Herausgabe eigene Berechtigung.
- Kanonische Bytes: UTF-8 ohne BOM/Abschlusszeile; feste Schemafelder, Objektkeys ordinal sortiert, keine Whitespace-
  Dekoration, Ganzzahlen dezimal ohne Exponent/Minusnull. Strings enthalten gültige Unicode-Skalarwerte; keine stille
  Normalisierung. Anführungszeichen U+0022 werden als Backslash plus Anführungszeichen geschrieben, Backslash U+005C
  als zwei Backslashes; Kontrollzeichen U+0000–U+001F als Backslash, `u00` und zwei kleine Hexziffern. Andere Zeichen als UTF-8.
  Ungeordnete Definitionen nach ID, Kartenfelder nach `(r,q)` sortieren; Befehls-/Ereignis-/Pfadarrays behalten ihre Ordnung.
  Doppelte IDs/Felder und nicht eindeutige Eingaben werden verworfen statt durch letzte Werte ersetzt.
- Digest: SHA-256 über Domäne plus kanonische Daten. Getrennte Domänen `goblin.start.v1`, `goblin.state.v1`,
  `goblin.view.v1`; jeweils genau ein LF nach dem Domänennamen. StateHash enthält alle regelwirksamen internen Daten,
  ViewHash ausschließlich die erlaubte Projektion ohne flüchtige Uhr-/UI-Werte. Start-/Rulesversion bestimmen das Schema.
- Für `goblin.start.v1` ist der Body exakt der vollständige StartSnapshot **ohne das oberste Wire-Feld `digest`**.
  Das Feld wird entfernt, nicht durch null oder einen Leerstring ersetzt. Alle anderen gültigen Schemafelder bleiben
  enthalten; etwaige gleichnamige Felder in untergeordneten Definitionen werden nicht pauschal entfernt. Der aus
  Domäne, einem LF und diesem Body berechnete Digest wird danach als `digest` eingetragen. Beim Lesen wird derselbe
  Body berechnet und der behauptete Digest damit verglichen. Reine Änderung des behaupteten Digest bleibt somit erkennbar.
  StateHash-/ViewHash-Cachefelder sind ebenso keine eigenen Hash-Eingaben; ihre Quellen sind die definierten
  regelwirksamen Zustandsdaten bzw. die erlaubte PlayerView, nicht ein selbstreferenzieller Snapshot-Umschlag.
  Digestwerte werden als genau 64 kleine Hexziffern ausgegeben und strikt geprüft.
- Checkpoints bei Version 0, nach jedem akzeptierten Regelschritt und am terminalen Stand. Größe später messen/optimieren;
  das allein ist keine Erlaubnis, Nachweisstellen wegzulassen. Deserialisierung verlangt passende Version/Digests,
  keine fehlenden Regeln oder Platzhalterdaten. Replays werden gegen die Checkpoints geprüft.
- Ganzzahlige Regelrechnung mit expliziten Grenzen und Überlaufprüfung; RNG-Modulo ist die ausdrücklich benannte Ausnahme.
  Kein Float-/Dictionary-Iterationsverhalten als unausgesprochene Regel. Grenzen und konkrete Fachdaten erst mit UNT/WPN
  und den Regeln abschließen; unerwarteter Rechenüberlauf bleibt technischer Fehler.
- C1-PATH konkretisiert die Auswahl: Dijkstra-Warteschlange nach `(Kosten,r,q)`, Nachbarn nach `(r,q)` untersuchen;
  einen bereits gefundenen gleich teuren Pfad behalten. Startkosten 0, Eintrittskosten der Folgezellen addieren.
  Das ist eine deterministische Empfehlung, keine behauptete Gleichheit mit jeder Legacy-Pfadauswahl.

### Gewählte Zufallsquelle und technische PCG-Konkretisierung

**Fachliche Auswahl bestätigt in #17:** PCG32 mit festgelegtem Seed-/Stream-Verfahren. Folgende genaue technische Form
ist die Ausarbeitung dazu und benötigt unabhängige Prüfung, keine erneute Auswahl eines anderen Generators:
`pcg32-xsh-rr-setseq-v1`, Referenz [pcg-c-basic @ bc39cd7](https://github.com/imneme/pcg-c-basic/blob/bc39cd76ac3d541e618606bcc6e1e5ba5e5e6aa3/pcg_basic.c).
Keine Paket-/Implementierungsübernahme durch diesen Dokumentations-PR.

- RngStart: Algorithmus-ID, Initialisierungs-ID `pcg32-seed-stream-v1`, W6-ID `u32-reject4-mod6-plus1-v1`,
  `Seed` im Bereich 0…2^64−1 und `StreamId` im Bereich 0…2^63−1. Keine still verworfenen hohen Streambits;
  Werte auf Wire als verlustfreie uint64-Dezimalstrings. Für jede Partie Parameter explizit setzen, kein Zeit-/Threaddefault.
- RngState: aktuelles uint64-Statewort und konstantes ungerades uint64-Inkrement `inc = 2*StreamId+1`.
  Seed 0 ist zulässig; gerades/abweichendes Inkrement und unbekannte Verfahrenskennung sind ungültig. Seed/Stream
  reproduzieren den Anfang; ein Savegame übernimmt den vollständigen aktuellen Zustand, initialisiert ihn nicht erneut.
- Initialisierung gemäß Referenz: State=0, Inkrement setzen, ein Rohschritt ohne Ausgabe; Seed modulo 2^64 addieren;
  ein zweiter Rohschritt ohne Ausgabe. Erst danach beginnt die Partiefolge. Diese beiden Initialisierungsschritte sind
  keine Kampfwürfe; ein optionaler Rohziehungszähler der Partie beginnt anschließend bei 0.
- Rohschritt: altes Statewort `s` merken; neues Statewort ist `(s*6364136223846793005+inc) mod 2^64`.
  Ausgabe aus dem alten Wort: `x = uint32(((s >> 18) XOR s) >> 27)`, Rotation `r = s >> 59`, Ausgabe
  `RotateRight32(x,r)`. Alle Shifts logisch, uint32-Kürzung vor Rotation; Wraparound ist hier beabsichtigt.
- Ein W6-Wurf: Rohwörter ziehen, solange Wert <4; erstes Wort ≥4 ergibt `1 + (Wort mod 6)`.
  Damit ist die akzeptierte Ergebnismenge durch 6 teilbar. Ein logischer Wurf kann mehrere Rohschritte benötigen.
  Vorschau, Ablehnung, KI-Suche und Darstellung ziehen nicht aus dem Partiegenerator.
- **Bestätigt ohne Zufallsziehung:** automatisches X ab 5:1; automatisch kein Effekt unter 1:2; X bei positivem A
  gegen effektives D0. Kein Dummywurf und kein Rohschritt. A=0 gegen D0 bleibt offen. Ein Angriff mit mehreren
  Empfängern kann nur für die nichtautomatischen Wurfgruppen ziehen; keine neue Ziehung je Empfänger einer geteilten Gruppe.
- Speicher-/Replaystand bindet Engine-/Rules-/RNG-/Initialisierungs-/W6-Verfahrensversionen. Checkpoints enthalten
  State und Streamparameter, nicht nur den Seed. Reale RNG-Daten bleiben aus PlayerView/PlayerEvents heraus.
  Zusätzliche spätere Ursachen wie Gelände-Erholung benötigen ihre explizite profilgebundene Ziehreihenfolge.

Mathematisch mit unabhängiger BigInt-Modulorechnung ermittelte Vergleichswerte; Hexfelder sind feste Diagnosewerte,
kein abweichendes Wireformat. Die ersten sechs Rohwerte für Seed 42/Stream 54 entsprechen der veröffentlichten
[Minimalreferenz-Demonstration](https://www.pcg-random.org/using-pcg-c-basic.html):
`a15c02b7 7b47f409 ba1d3330 83d2f293 bfa4784b cbed606e`. Das ist noch kein Test einer C#-Implementierung.

| Seed / StreamId (dezimal) | State nach Initialisierung (Hex) | Rohwerte 1…3 (Hex) | States nach Rohschritt 1…3 (Hex) |
|---|---|---|---|
| 0 / 0 | 5851f42d4c957f2e | e4c14788, 379c6516, 5c4ab3bb | c0b18ccf4e252d17, cbb5f646404a560c, c7033129d2bd141d |
| 42 / 54 | 185706b82c2e03f8 | a15c02b7, 7b47f409, ba1d3330 | 2b47fed88766bb05, 8b33296d19bf5b4e, f7079824c154bf23 |
| 18446744073709551615 / 9223372036854775807 | 4f5c17a566d501a5 | 2675c047, 7779a837, a145aa13 | d6eeda8eb04b2500, 2945a042cd9080ff, 3daf93f29ad02dd2 |

W6-Vergleich aus jeweils frisch initialisiertem Zustand: Seed 42/Stream 54 → 4,4,3,2,2,5 bei sechs Rohziehungen.
Gesonderte Abbildungsfixture mit vorgegebenen Rohwörtern 0,3,4 → ein W6-Ergebnis 5 nach drei Rohziehungen;
Wort 4294967295 → W6=4. Diese Fixture prüft die Abbildung, keine behauptete PCG-Zufallsfolge.
Save/Load nach Rohschritt 3 muss mit Rohwert 4 (`83d2f293`) und danach derselben Folge fortsetzen.

Der alte LCG mit alternierender Würfelparität ist damit nur Alt-Ist, nicht die Produktquelle. Seine früheren Vektoren
werden nicht als Konformitätsnachweis für PCG32 weitergeführt. Die konkreten Zahlen oben bestimmen keine Waffenwerte,
keine unbestätigten Sonderregeln und keinen Leistungsnachweis für Browser/WASM.

### Agenten, Simulation und Uhr

- Ein Agent beginnt mit PlayerView, sichtbasiertem Simulator, eigenem Suchseed, Profil und Budget. Er bekommt keinen
  host-internen Zustand. Auch die Simulation startet nicht mit der echten RNG-Zukunft. Gleiche freigegebene Sicht und
  gleiche Simulationsannahmen müssen unabhängig von unterschiedlichen realen verborgenen Gegnerdaten funktionieren.
- Simulation liefert legale Aktionen, Folgezustand und geordnete Ereignisse in ihrem Modell. Zufallsübergänge werden
  ausdrücklich mit dem Simulationsseed erzeugt; einzelne Stichproben sind keine vollständige Chance-Verteilung.
  Annahmen für unbekannte Einheiten/Erinnerung benötigen O-2/O-3. Das offene Anfangsprofil vereinfacht diesen Teil bewusst.
- Runtime treibt begrenzte kooperative Think-Schritte, gibt zwischen ihnen UI-Ausführungszeit frei und prüft jeden
  übernommenen Planbefehl neu. Eine BestSoFar-Entscheidung ist an ihre Ausgangssicht/-version gebunden. Kein garantiertes
  hartes Echtzeitlimit für beliebige synchrone Aufrufe; einzelne Rules-/Simulationsoperationen müssen zum Budget passen.
- Empfehlung bei fehlendem/ungültigem Ergebnis: nur dann auf legales EndPhase zurückfallen, wenn C1-END und dieser
  Fallback freigegeben sind. Sonst kontrollierte Hostdiagnose; kein erfundener Befehl. KI-Rechenbudget ist keine Spieluhr.
- Bei Uhrbetrieb: monotone injizierbare Hostuhr, hostbestimmte Eingabefreigabe/Pausen, keine clientbestimmte Dauerpause.
  Vorschlag zur Grenzordnung: am seriellen Annahmepunkt `now >= deadline` zuerst den zuständigen Timeout verarbeiten;
  davor angenommene Befehle nach Hostreihenfolge. TurnToken verhindert Timeout der alten Aktivierung in der neuen.
  Folge des Timeouts, Umfang des Zeitkontos und Disconnect bleiben O-4; im uhrlosen Profil keine TimeExpired-Aktion.

## 6. Spezifikation der technischen Vertragstests

Dies sind **erwartete Prüffälle für TEST-1**, keine bereits implementierten oder bestandenen Vertragstests.
Fakes und spätere echte Implementierungen müssen dieselbe freigegebene Semantik erfüllen. Ein Beispiel-Fenster von
zwei Updates ist Testkonfiguration, kein Produktionsdefault. Live-Transport/Persistenz brauchen zusätzliche Integration.

| ID | Vorbedingung / Aktion | Erwartetes Ergebnis |
|---|---|---|
| CT-01 | Schritt genau während Snapshot/Subscribe-Start | Entweder im Snapshot oder genau einmal danach; kein Loch, keine doppelte Wirkung. |
| CT-02 | Cursor zwei Updates zurück, Fenster reicht | Beide Updates in Reihenfolge, Versionskette passt. |
| CT-03 | Cursor zu alt, fremder Sitz/Epoche oder voraus | Expliziter Snapshot-Resync; kein Warten auf erfundene Zukunft. |
| CT-04 | Langsamer Abonnent überschreitet Puffer | Resync-Bedarf und Ende; kein unbemerkter Drop. Dispose entfernt Anmeldung. |
| CT-05 | Ein akzeptierter Schritt erzeugt drei Ereignisse | Eine neue StateVersion, geordnete Ereignisse; keine drei Regelschritte. |
| CT-06 | Sitzstatus oder flüchtiges Uhrsample | Dauerhafter Status: Cursor darf steigen; Uhrsample: kein Cursor-/StateVersion-Fortschritt. |
| CT-07 | Gleicher Request/Seq nach verlorener Accepted-Antwort | Ursprünglicher Receipt trotz heute anderer Version; keine neue Regel-/RNG-Wirkung und kein Zurücksetzen einer neueren PlayerView. |
| CT-08 | Gleiche Seq mit geändertem Befehl oder ExpectedVersion | Conflict; ursprünglicher Receipt unverändert. |
| CT-09 | Erwartet Seq 3, Request mit Seq 4 | OutOfOrder ohne Wirkung; Seq 3 bleibt möglich. |
| CT-10 | Erstmaliger syntaktisch gültiger Request ist Stale/Rejected | Ergebnis wird Receipt, Seq verbraucht; unveränderter Retry liefert es wieder. |
| CT-11 | Fremder Sitz oder ungültiger Frame | Keine autorisierte SeatSeq verbraucht; keine fremden Informationen. |
| CT-12 | Abbruch vor/nach Commit, Antwort verloren | Vor Commit keine zugesicherte Wirkung; nach Commit kein Rollback. Identischer Retry klärt denselben Receipt. |
| CT-13 | Browser-Neuladen verliert lokale Seq/Pending-Daten, zuletzt auch Stale/Rejected; alter Writer hat noch einen Request in der Warteschlange | Writer-Join liefert explizit NextClientSeq/letzten Receipt; alte Bindung kann danach nicht committen. Bekannter unklarer Request wird unverändert geklärt; verlorene Absicht nicht automatisch neu gesendet. Kein Reset auf 1. Verlorenes gespeichertes Match: MatchUnavailable. |
| CT-14 | Query passend zur aktuellen Version | Daten tragen Version/Sichthash; Zustand/RNG/Cursor/Seq/Receipts unverändert. |
| CT-15 | Zustand läuft zwischen Request und Queryantwort weiter | StaleQuery; keine falsch als aktuell bezeichneten Bereiche. |
| CT-16 | Bereichsvorschau, LegalActions, fremde Einheit | Varianten getrennt, Sitzberechtigung/Profile geprüft; keine verborgenen Ziele/Blocker verraten. VIS-Variante benötigt O-2. |
| CT-17 | Serialisierung von Seq 9007199254740993 und uint64-Maximum | Verlustfreier Loopback als Dezimalstrings; Überlauf/ungültige Schreibweise abgelehnt. |
| CT-18 | Unbekannte Vertrags-/Replay-/Rulesversion oder Wirevariante | Stabile Versions-/Formatablehnung vor Ausführung; kein stiller Default. |
| CT-19 | Eingabe-Listen/Bytes nach Snapshot/Schritt verändern | Bereits ausgegebener Vorzustand und Snapshot bleiben gleich. |
| CT-20 | Gleichwertige Definitionsmengen anders anordnen; oberstes `digest` ändern/entfernen | Identische Hash-Body-Bytes ohne oberstes digest, kein null-/Leerwert-Platzhalter; andere Felder bleiben gebunden. Pfad-/Eventreihenfolge wird nicht weg-sortiert. |
| CT-21 | Editor-Mission aufnehmen, Quelldateien/Katalog ändern oder entfernen | Replay nur aus geschlossenem Startsnapshot identisch; passende Engineversion vorausgesetzt. |
| CT-22 | Snapshot/Digest oder Checkpoint manipuliert | Ablehnung bzw. klar benannte Abweichung an der betroffenen Version; kein behaupteter erfolgreicher Replaylauf. |
| CT-23 | Gewählte PCG32-Form mit den drei Seed-/Streampaaren oben | Initialzustand, Rohwerte und Folgezustände stimmen; Initialisierung/W6-Abbildung eindeutig. Kein Nachweis durch alte LCG-Vektoren. |
| CT-24 | Autoritäts- und Sichtdaten serialisieren | Session/Agent/Query enthalten weder echten RNG noch StateHash/MatchState; Host-Replayexport separat berechtigt. |
| CT-25 | Gleiche erlaubte Sicht, andere versteckte echte Daten | Agent/Simulationsroot unverändert bei gleichem Suchseed/Annahmen. Vor verdeckter Baseline zusätzlich VIS-Regeln prüfen. |
| CT-26 | Agent bricht ab, überschreitet Budget, liefert ungültigen Plan | Definierte Diagnose/Fallback gemäß freigegebener Policy; jeder tatsächlich übernommene Befehl erneut geprüft. |
| CT-27 | Nach Planberechnung ändert sich die Ausgangsversion | Veraltete Entscheidung nicht ungeprüft übernehmen; neu planen bzw. passend ablehnen. |
| CT-28 | Uhr aktiviert, Befehl vor/genau/nach Deadline | Vorher annehmbar; Gleichstand/nachher Timeout zuerst gemäß bestätigter Policy. Ohne Uhr kein Timeout. |
| CT-29 | Verspäteter Timeout der vorigen Aktivierung | TurnToken passt nicht: keine Wirkung auf neue Seite/Phase. |
| CT-30 | Client hält Animationsbestätigung zurück | Keine unbegrenzte Hostuhrpause oder unautorisierte Eingabefreigabe. |
| CT-31 | PCG-Save/Load nach Rohschritt 3; Seed/Stream-Grenzen, gerades Inkrement | Exakte Fortsetzung statt Reinitialisierung; ungültige Parameter definiert abgelehnt. |
| CT-32 | Angriff mit zwei Beiträgen und mehreren Outcomereferenzen serialisieren | Geschlossene Ziel-/Beitrags-/Wurfvarianten, IDs und Reihenfolge erhalten; ein Regelschritt/eine Zusammenfassung, keine doppelte Schadensanwendung. |
| CT-33 | ValidateAttack bei derselben bzw. veralteter Sichtversion | Konsistente konkrete Prüfung oder StaleQuery; keine Reservierung, keine Ressourcen-/RNG-/Seq-Wirkung. |
| CT-34 | W6-Abbildung erhält Rohfolge 0,3,4 sowie uint32-Maximum | Verwerfungen gezählt; Ergebnis 5 nach drei Rohziehungen bzw. Ergebnis 4. Logische Würfe und Rohschritte getrennt. |
| CT-35 | Jede geschlossene Start-/Join-/Submit-/Query-Antwort und der vorgeschlagene Codekatalog; mehrere zutreffende Gründe | Jede Antwort eindeutig abbildbar; kein unbekannter Variantenfallback. Nur erstmaliges Accepted/Rejected/Stale verbraucht eine autorisierte Seq; nur Accepted wirkt als Regelschritt. Ein tatsächlich zutreffender öffentlicher Code genügt, keine zugesicherte Priorität/Fehlervollständigkeit. StartRejected liefert keine Teilpartie; fremde Bindungen erhalten keine fremden Kontrollstände. |
| CT-36 | TransportTiming und Buchtbereitschaft an einer gewählten Aktivierungsgrenze, Snapshot/Save/Load/Query | Transferhistorie und Ready/From/Destroyed unterscheidbar und verlustfrei erhalten; Load/Query setzt nichts zurück. Nur die ausdrücklich gewählte Regel bestimmt Gleichzug-/Feuerzulässigkeit und passende Cargo-Codes. |
| CT-37 | Fixture eines ausdrücklich gewählten Träger-/Buchtverlustprofils: direkte Passagierauswertung NE, anschließender Folgeverlust | Direkte Auswertung bleibt erhalten; ursächlicher Träger/Buchtverlust und endgültiges DestroyUnit sind getrennt referenziert. Keine neue Wurfgruppe/RNG-Ziehung für den Folgeverlust und nur eine tatsächliche Zerstörung pro Empfänger. NotDirectlyEvaluated braucht keine erfundenen CRT-Werte. |
| CT-38 | Vollständigen Feldkatalog/Beispielnachrichten lesen; unbekannte Tags/Felder, gebrochene Typ-/ID-Referenzen und große U64 | Alle Referenzen/Unionfälle geschlossen, Zahl-/Option-/Fact-Form eindeutig; verlustfrei oder definierte Ablehnung, kein catch-all. |
| CT-39 | Runtime erfasst RuntimeSave am selben seriellen Schnitt von Rules-Zustand, Record, Receipts und Uhr; ursprünglicher Request mit Stale-/Rejected-Receipt; Wiederaufnahme mit neuer Writerbindung/Epoche | Inkonsistente Save-/Record-/Receiptversionen vor Veröffentlichung ablehnen; internen RNG-Stand über Rules.Deserialize restaurieren. Exakter Requestvergleich bleibt möglich; gleiche Seq/anderer Inhalt ist Conflict. Originalreceipt bleibt abrufbar, keine erneute Wirkung und kein View-Rollback. |
| CT-40 | Direktergebnis NE und Folgeverlust; EffectIds fehlen, sind doppelt oder gehören anderem Empfänger | Nur reale eindeutige Änderungsfakten desselben Schritts referenzieren; kein erfundener direkter X-Treffer, kein Zusatzwurf und keine doppelte Anwendung. |
| CT-41 | Vollständiges viewAfter plus PlayerEvents, danach alter Receipt und ClockSample | Client ersetzt Sicht genau am Schnitt; Ereignisse führen keine zweite Regelberechnung aus. Alte Receipts/ClockSamples setzen Version/Sicht nicht zurück. |
| CT-42 | Bekannter aber nicht zugelassener Engineer-/Hex-/HiddenModel-Fall, RestoreHealth ohne Fahrzeug-HP-Modell, sämtliche 19 Engineering-Ist-Ablehnungsursachen gemäß §5; technische Requestgrenze | Keine stille Profilaktivierung oder HealthRestored ohne Zielmodell; Formfehler nicht als Regel-Rejected speichern. Materialmangel = BudgetExceeded, Werkzeugbedarf = AbilityUnavailable mit RuleRef; kein CargoNotReady. Query/Apply gleich versioniert, keine Material-/Verbrauchs-/Gelände-/RNG-Wirkung; technische Limitablehnung getrennt. |

## 7. Fachliche Prüffälle nach Auswahl und Spezifikation

Die erwarteten Ergebnisse dieser Fälle sind **Vorschläge**, bis die zugehörigen Regeln bestätigt sind. Ihre bloße
Formulierung ist kein Orakel und keine Berechtigung zur Rules-Implementierung.

| ID | Bezug | Vorgeschlagener Abnahmefall |
|---|---|---|
| FT-01 | C1-TRN/END | Beide Sitze durchlaufen drei Phasen; EndPhase mit Restaktionen möglich; Runde und Aktivierung korrekt verschieden zählen. |
| FT-02 | C1-GEV | Zwei Einheiten mit gleichem Kostenmodus, aber unterschiedlicher Zulassung/Budget; keine Zweitbewegung nur aufgrund der Grafik/ID. |
| FT-03 | C1-DISABLED | D aus beiden Seitenpositionen lässt genau nächste eigene Aktivierung aus; erneutes D und Infanterie gemäß SPEC-C getrennt. |
| FT-04 | C1-OBJ | Kern fällt bei lebender eigener Streitmacht; eigene Auslöschung; beides gleichzeitig; mehrere/kein Kern gemäß Missionsvalidierung. |
| FT-05 | C1-TER/COORD | Import/Export beider Zeilenparitäten, Kartenrand, Grundgelände vs. unbekannter Typ, nicht passierbares Gelände. |
| FT-06 | C1-PATH | Gleich teure Alternativen, besetzte Zwischen-/Zielfelder, exakt aufgebrauchtes Budget; Pfad und Ergebnis reproduzierbar. |
| FT-07 | C1-LOS | Blocker auf Start/Ziel/Zwischenfeld und beiden Seiten einer Hexgrenze; Richtungssymmetrie bei Supercover. |
| FT-08 | C1-FIRE/RNG | Bei gültigem V>0: 2 gegen 3 ergibt 1:2, bei 1:1/W6=5 X; effektives D aus bestätigten Daten. Automatische Ergebnisse nach bestätigter Verbrauchsregel, übrige CRT-Fälle mit W6. |
| FT-09 | C1-GOAL-CHECK | Gesamte Wirkung eines akzeptierten Schritts vor Zielprüfung; nach terminalem Ergebnis keine zweite Aktion. |
| FT-10 | C1-VIS/LOS | Offenes Profil: freigegebene Fakten bekannt; Sichtblocker verhindert trotzdem direktes Feuer. Verdeckte Profile nicht versehentlich zulassen. |
| FT-11 | C1-FIRE | Zulässige kombinierte Beiträge gemeinsam auflösen; ein unzulässiger Beitrag führt nach vorgeschlagener atomarer Policy zu keinem Teilverbrauch. Konkrete Budgets brauchen UNT/WPN. |
| FT-12 | C1-RNG/FIRE | ≥5:1-X, unter-1:2-NE und positives A gegen D0-X lassen PCG-State unverändert; abgelehnte/lesende Vorgänge ebenso. A=0 gegen D0 nicht still als entschieden behandeln. |
| FT-13 | C1-FIRE/DMG-D6 | Profilbedingt mehrere Empfänger mit eigenem D/Quotenband und geteiltem Wurfbezug; eine Zusammenfassung, geordnete Änderungsfakten und genau eine Anwendung. Keine erfundenen Transportwerte. |

## 8. Nächster Synchronisationspunkt

C1-DRAFT-5 ist mit PR #29 integriert. Claudes Reviews auf c79b994, 7bd6642 und
[484d7ab](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/29#issuecomment-7549950338)
sind ohne verbleibenden fachlichen Einwand abgeschlossen. Der neue C1-DRAFT-6-Feldkatalog und DP-01…12 sind
noch nicht durch diese Reviews abgedeckt; kein pauschales Wiederholen derselben D5-Prüfung.

1. Vollständigen Katalog in contracts.md §12 gezielt prüfen: Referenzen, geschlossene Varianten, Request-/Receipt-,
   Viewupdate-/Query-/Save-/Simulatorgrenzen. Technische Formwahl ist von Fachwahl getrennt.
2. Entscheidungsvorlagen DP-01…12 mit konkreter Auswahl/Abweichung schließen, soweit die enthaltenen Wirkungen
   freigegeben werden sollen. Profil A bleibt optional; bestätigte Grundentscheidungen nicht erneut fragen.
3. Claude bearbeitet disjunkt SPEC-G #33; Ergebnis PR #34 ist auf 2e189cf ohne weiteren Quellen-Einwand nachgeprüft. Status/Übergabe im Issue,
   nur docs/spec/eng.md. Keine parallelen Änderungen an Contracts/Entscheidungsregister.
4. Daraus tatsächliche C#-/Wirebaseline und ContractVersion ableiten und nach unabhängigem Review den benannten
   Umfang/Commit zur Freigabe vorlegen. TEST-1/RULES-1 starten durch diesen Dokumentnachtrag nicht.

Der Auftrag zu CONTRACT-1 läuft weiter. Offene Quellen/Fachparameter und noch nicht ausgeführte Code-/Wireprüfungen
werden durch einen vollständigen Typenkatalog nicht als erledigt markiert.

## 9. Entscheidungsunterlagen zur vollständigen Baseline

**DP-01…DP-12 sind konkrete Vorschläge zur Entscheidung, keine neuen Beschlüsse.**
Sie ersetzen keine bestätigten B-18…B-25 und machen die Profil-A-Auswahl nicht zur Voraussetzung aller Vertragsarbeit.
[Der vollständige Feldkatalog](contracts.md#12-vollständiger-feld--und-variantenkatalog-c1-draft-6)
zeigt, welche Daten jede Variante benötigt. Technische Formwahl wird unabhängig reviewt; echte Spiel-/Produktwahl
entscheidet der Auftraggeber. Nicht alle folgenden Pakete blockieren ein ausdrücklich begrenztes Ausführungsprofil,
aber jede aufgenommene Wirkung muss vor ihrem Freeze geschlossen sein.

### DP-01 · Wertequelle und Typ-/Fähigkeitsmenge (UNT-D1…D4)

**Empfehlung:** den gepinnten Target-Katalog als ausdrücklich zu bestätigende Datenbasis der vorgesehenen Typen
verwenden, Sonderfähigkeiten je Profil getrennt zulassen. Das ist keine Behauptung, alle 26 seien bereits regelgeschlossen.
Alternative: Legacy-Werte für die numerisch vergleichbaren Typen oder eine genaue Liste individueller Abweichungen.
Ein pauschales „18 unveränderte“ ist wegen der sechs Modellwechsel unzulässig.

| Typ | Tatsächliche numerische Abweichung Legacy → Target |
|---|---|
| U03 | A 2→3, D 3→2, erste Bewegung 1→2 |
| U08 | A 3→6, R 6→8, D 2→1 |
| U09 | A 3→6, R 4→6, D 3→2 |
| U10 / U11 | erste Bewegung 3→4; Target enthält jeweils 4/3 und eigene GEV-Zulassung |
| U14 | R 4→8, D 2→1, Bewegung 2→0 |
| U17 | A 2→1, R 2→1, D 2→1, Bewegung 0→2 |
| U19 | D 5→2 |

Zwölf Zeilen sind in HP/D/R/Erstbewegung/A numerisch gleich. U01/U18/U20/U21 (Komponenten) und U04/U15 (Truppstärke)
sind nicht unmittelbar vergleichbar. Quelle: R-UNT-001…005 und Original-JSON @ ce3f599; keine neuen Zahlen erfunden.
**Antwortbedarf:** Target für die benannte Typmenge bestätigen oder `Typ/Feld/gewünschter Wert` nennen;
zusätzlich das Modell aus DP-04/06 wählen. Wirkung: Definitionen, Replaystart, Kräfteaufstellung, KI und UI-Werte.
Selbst gleiche Zahlen sind keine automatische Freigabe von Transport/Fläche/Engineering.

### DP-02 · Terrain und wirksame Verteidigung (TER-D3)

Es fehlt eine bestätigte konkrete Typ×Feld-Matrix. Die Datenform kann Grund-D, BasePlus und BaseTimes ausdrücken;
sie entscheidet nicht zwischen ihnen. **Belegte Ausgangsoption:** bestehende Deckung additiv übernehmen und für jede
aufgenommene Typ-/Komponentenklasse explizit ausweisen; z. B. das gelesene Wald-`+1` des Altbestands.
**Alternative:** zunächst keine D-Modifikation oder eine vom Auftraggeber gewählte klassenspezifische Tabelle.
Ein besonderer Infanterieschutz ist nicht aus fehlenden Zahlen zu erraten.

| Beispiel für eine ausdrückliche Auswahl | open-ground | forest |
|---|---|---|
| A · keine Deckung | Grund-D | Grund-D |
| B · belegtes additives Muster | Grund-D | Grund-D + 1 |
| C · eigener Typenschutz | Grund-D | pro Typ-/Schadens-/Komponentenklasse konkret angeben |

**Empfehlung für die Entscheidungsvorlage:** B als belegten Startpunkt prüfen, bei gewünschtem Infanterie-Sonderschutz C
mit Zahlen schließen. Das ersetzt die frühere Profil-A-Empfehlung A **nicht** durch einen neuen Default.
Bei S-basierter Infanterie bedeutet B S+1, nicht konstantes D=3; bei Waffenzielen ihre eigene Waffenverteidigung+1,
kein Gesamt-D eines Goblin. Fehlender zulässiger Modifikator lässt gültiges Grund-D unverändert; unbekannter Typ oder
fehlendes anwendbares Grund-D bleibt Fehler. Kosten/Passierbarkeit/Blocker aller gewählten Felder aus TER/MOV benennen,
nicht von Deckung ableiten. Wirkung: Kampftabelle, Zielwahl, Queryvorschau, Terrain-/Save-Content und Tests.

### DP-03 · Goblin-/Systemschaden und Treads (WPN-D1/-D2, UNT-D3)

**Konkreter belegter Kandidat:** Tread-Angriff fest 1:1, Erfolg auf W6 5/6, Verlust = Angriff bis zu vorhandenen Treads.
Waffenziel: eigene Komponentenverteidigung/CRT, D ohne Wirkung, X zerstört den Slot. Die bereits bestätigte ≥5:1-X-Automatik
zieht nicht; daraus folgt keine Automatik für Tread-Ziele. Anzahl/Werte/Bewegungsbänder explizit aus gewählten
SystemDefinition-Zeilen bestätigen. Keine aus Erinnerung übernommenen Stadt-/Rammsonderfälle.

**Empfehlung:** diesen Tread-Kandidaten ausdrücklich bestätigen oder eine abweichende Erfolgs-/Verlustregel nennen.
Für kombinierte Tread-Beiträge zusätzlich ein gemeinsames Ziel/eine gemeinsame Wurfgruppe mit summiertem legalem Angriff
als Vorschlag prüfen; Klassen-/Zielverbote gelten weiter. Legacy-„alle Waffen und Treads weg“ ist nicht pauschal FULL:
Werkzeuge können die Plattform erhalten, Buchten allein nicht. Alternative: ein anderes ausdrücklich genanntes
Plattform-Zerstörungskriterium. Wirkung: TargetRef, CombatEvaluation, Slots, Lebensstatus, GEV-/Bewegungsbudgets,
Folgeverluste, KI-Zielwahl und Replay. Keine Universal-HP-Ausnahme.

### DP-04 · Rechte, Kombination und A=0 (WPN/FIR, C1-OPEN-02/-06)

| Waffen-/Einheitengruppe | Auswählbarer belegter bzw. konkretisierter Kandidat |
|---|---|
| single-fire / Truppzähler | ein Feuerrecht je eigener Aktivierung; volle aktuelle Stärke, kein Aufteilen des Zählers |
| Systemwaffen | je intaktem wiederverwendbarem Slot ein Einsatz; verbrauchbare Rakete zusätzlich nur aus ihrem Missionsvorrat |
| U07 | zwei Hauptslots A3/R3, zwei AP-Slots A1/R1 nur zulässige Infanterie; beide Hauptslots zusammen A6/ein Wurf oder getrennt auf verschiedene Hauptziele |
| kombinierter Angriff | ein Ziel, jeder Beitrag einzeln bereit/zulässig, dann atomare Annahme; ungültiger Beitrag verbraucht keinen Teil |
| akzeptiertes NE | vorgeschlagen: alle angenommenen Einsatzrechte verbraucht, auch automatisches unter-1:2-NE; keine RNG-Ziehung für den bestätigten automatischen Fall |

**Empfehlung:** diese instanzbezogene Form; Alternative nur mit konkreter Wiederverwendungs-/Teilstärke-/Kombinationstabelle.
Ein globaler Angriff je Einheit und Phase ist für enthaltene Mehrfachwaffen keine FIR-D3-konforme Abkürzung.
**A=0-Vorschlag:** Angriff ohne Wirkung/Verbrauch als unzulässig abweisen, auch gegen D0.
Alternative: zulässiges NE mit Verbrauch; der Fall A0/D0 benötigt dann eine ausdrückliche Regel, keine Division durch 0.
Eine A0-Definition kann unbewaffnet sein, ohne automatisch einen Angriff anzubieten.
Positives A gegen D0-X ist bereits bestätigt und wird nicht erneut gefragt.
Wirkung: Ressourcen, Receipt-/Rejectionsemantik, Query, Kombinationen und Orakelfälle.

### DP-05 · Geometrie, Belegung und Pfad (C1-OPEN-04)

**Empfehlung:** axiale I32-Koordinaten, endliche explizite Feldmenge, symmetrisches strenges Supercover;
beide Zwischenfelder bei berührter Hexgrenze können blockieren, Start-/Zielfeld nicht als Zwischenblocker.
Gewählte Terrainblocker wirken auch bei offener Information. Alternative: genau benanntes anderes
symmetrisches Grenzverfahren; die LoS-Pflicht selbst bleibt bestätigt.

Lebende nicht eingeschiffte Einheiten sperren normale Zwischen-/Zielfelder; CarriedBy erzeugt keinen zweiten Kartenplatz.
Durchziehen/Stacking und Wrackbelegung benötigen ihre eigene Auswahl; kein stilles Rammen beim Zug auf einen Feind.
Dijkstra-Pfadempfehlung bleibt (Kosten,r,q), Nachbarn nach (r,q), zuerst gefundener Gleichstand bleibt.
Alternative mit abweichender Belegung oder Gleichstandregel ändert Legalität/Replay und ist ausdrücklich zu benennen.
Die Target-Bewegungsbudgets/GEV-Zulassung aus DP-01 werden nicht aus Grafik, Modus oder Kostenklasse abgeleitet.
Wirkung: Editorumrechnung, Path/AreaQuery, Direktfeuer, KI und deterministische Grenzfälle.

### DP-06 · Infanteriemodelle, Fahrzeuge und Erholung (DMG-D4, UNT-D4)

Bestätigt: gewöhnliches D deaktiviert, weiteres D während Deaktivierung zerstört, X zerstört das angegriffene Ziel;
Infanterie verliert Trupps, Goblin-Komponenten haben keinen generischen Deaktivierungsstatus.
**Noch konkret zu wählen:** Target führt U04/U15 mit A=D=aktueller Truppstärke, U16/U17/U22 daneben mit festen A/D
und eigenem HP-Verlustmodell. Eine blinde Gleichsetzung würde Verhalten ändern.

Option A: die zwei Datenmodelle ausdrücklich beibehalten, dabei die Bedeutung der festen Infanterie-HP gegenüber
„Truppverlust“ bestätigen. Option B: alle betroffenen Infanterietypen in ein echtes Truppmodell überführen und die
dann veränderlichen A-/D-/Startstärken pro Typ angeben. **Empfehlung:** A nur nach dieser bewussten Bestätigung;
keine automatisch bestätigte Umdeutung des Solls. Der Katalog kann beide Formen ausdrücken, das Profil wählt.

Für enthaltenes gegnerisches Direktfeuer außerhalb eigener Aktivierung bleibt der konkretisierte Erholungsvorschlag:
erste nächste eigene Aktivierung auslassen, Erholung am Beginn der darauffolgenden, dann Rechte zurücksetzen.
Andere Ursachen bekommen eigene Frist/Wurf-/Resetregeln. Keine universelle +1/+2-Formel.
Vehicle-CRT benötigt keinen abtragenden Gesamt-HP-Zähler. VehicleRepairMode.RestoreHealth und
RepairChange.HealthRestored sind ohne entsprechendes bestätigtes Gesundheitsmodell ausdrücklich gesperrt
(ENG-D4, DP-11). UnitCondition.Vehicle enthält kein health; FixedInfantry ist kein Ersatzempfänger.
Bei Wahl einer zusätzlichen Fahrzeug-HP-Skala müssen Definition (einschließlich Maximum), Zustand, projizierte
Sicht, Start-/Savevalidierung und Änderungsereignisse zuerst vollständig ergänzt und unabhängig reviewt werden.
Bei Wahl ausschließlich lebend/deaktiviert/zerstört entfällt HP-Reparatur; Deaktivierung lösen ist separat auszuwählen.
Das SPEC-G-Quellenreview entscheidet diese Alternative nicht.
Wirkung: UnitCondition, Schadens-/Erholungsfakten, Feuerwerte, Reparatur und Startvalidierung.

### DP-07 · Transportprofil (TRP-D1…D6)

**Konkrete Auswahloption für den vollständigen Entwurf:** Katalogbasis mit eigener Forge-Buchtpolicy;
klassische Varianten nicht unbemerkt hineinmischen. Folgende Angaben sind Kandidaten aus R-TRP-001…007, kein Soll:

- Skimmer Carrier Kapazität 3; Infanteriekosten aktuelle Trupps; eine Drohne Kosten 3, keine Mischung.
  Forge hat zwei einzelne Drohnenbuchten und keine Infanterieaufnahme.
- Hauptbewegungsphase; eigene aktive benachbarte Ladung; keine gleichzeitige Ein-/Aussteigefolge derselben
  eigenen Aktivierung. Infanterieeinsteigen verbraucht ihre Bewegung, Träger kann weiterbewegen.
  Aussteigen auf freies passierbares Nachbarfeld, Passagier bewegt danach nicht erneut.
- Drohnenladen/-aufstellen verbraucht zusätzlich die belegten eigenen Feuer-/Trägerbewegungsrechte;
  vorgeschlagene Freigabe ab nächster eigener Aktivierung, mit eigenem ActivationRef. Reparierte Bucht-/Werkzeugbereitschaft
  aus SPEC-G getrennt abgleichen, kein numerisches `turn+1` als Default.
- Infanterie feuert an Bord, Drohne nicht; Reichweite/LoS aus Trägerfeld. Kombination mit Träger gegen eigenes D
  und gegebenenfalls Fahrzeug-Terrainbonus gemäß ausgewählter Deckungsregel; kein pauschaler Infanteriebonus.
- Gewöhnlicher Trägerverlust umfasst X und zweites D. Überlebende Infanterie bleibt im Trägerfeld mit festzulegenden
  Bewegungs-/Stapelungsfolgen. Mechanische Ladung geht im Kandidaten mit dem Träger verloren.
  Forge: Buchtverlust nur deren Drohne, Plattformverlust alle verbleibenden; eigenes Direktergebnis bleibt erhalten.

**Empfehlung:** diese Angaben als zusammenhängende Tabelle überprüfen/bestätigen oder abweichende Träger-/Passagierzeilen
nennen. Alternativen: nur klassischer Infanterietransport oder vorläufig kein ausführbares Transportprofil.
Die volle Daten-/Eventform bleibt dennoch Teil des Vertragsentwurfs. Wirkung: Material-/Slot-/Trägerbezüge,
LegalActions, gemeinsame Wurfgruppen, Cause-/Effect-Referenzen, Save/Replay, KI und UI.
Keine Feldwahl entscheidet automatisch über Überleben, Immunität oder Notausstiegsposition.

### DP-08 · Mission, Zählung, Limit, Wellen und Trigger (OBJ/TRN)

**Empfehlung für Kernziel:** zwei explizite Rollen/Startseite, ein markierter Verteidigerkern; Angreifersieg nur bei
Kernverlust und eigener lebender Kampfeinheit. Bei eigener Auslöschung Verteidigersieg, auch gleichzeitig;
deaktiviert heißt lebend. Ziele erst nach sämtlichen Wirkungen eines atomaren Schritts prüfen.
Alternative: mehrere Kerne, andere Rollen/Gleichzeitigkeitspriorität oder späterer Prüfpunkt.
B-19 bestätigt bereits die Zielart, B-20 die drei Phasen/freiwilliges Ende; beides nicht erneut auswählen.

Zählvorschlag: eigene Aktivierung beginnt bei 1, Runde steigt bei Rückkehr zur expliziten Startseite nach beiden Seiten.
Szenario-Zuglimit entweder NoLimit oder mit Zählbasis, begonnen/abgeschlossen, Prüfgrenze, Limitfolge und
Deadline-Entfernungspriorität. Es ist nicht die Spieluhr. Wellen haben stabile WaveId und Pending-/eingetretenen Zustand;
ob Pending das Ziel verlängert, wo Eintritt bei Belegung erfolgt und welche Truppen zum Kräftebudget zählen,
muss die Mission-/Zielpolicy ausdrücklich festlegen. Budgetgewichte als exakte Brüche, kein fehlender Wert =1/0.

Der vorgeschlagene begrenzte Triggerkatalog enthält AtActivation/UnitDestroyed/WaveResolved und
ActivateWave/RemoveTurnLimit/ChangeTerrain; Wiederholung Once/EveryMatchingBoundary und Ausführungsreihenfolge
sind auszuwählen. **Keine Freigabe eines Skriptsystems**; unbekannte Kombinationen ablehnen.
Wirkung: MissionDefinition, Trigger-/Wellenzustand im Checkpoint, Goal-/Wave-/Terrainfakten, Editor und Replay.
Die vollständige Policy-Abnahme benötigt konkrete Mission-/Grenzfälle, nicht nur einen Default-Level.

### DP-09 · Sicht, Simulation und Browser-KI (O-2/O-3)

Offenes Anfangsprofil ist bereits bestätigt. Die verbleibende Entscheidung betrifft spätere verdeckte Profile:
nur aktuelle Sicht oder persistentes Erinnerungswissen/Marker, erlaubte Annahmen und Gleichbehandlung Mensch/KI.
**Empfehlung:** offene Baseline ausarbeiten und HiddenModel erst mit freigegebenem VIS-/Wissensprofil zulassen.
Alternative: dieses Profil jetzt mit konkreten Speicher-/Projektions-/Simulationsregeln ausarbeiten.
Fact.Unknown und opaker Simulator sind keine versteckte Regelentscheidung dafür.

Der Simulator bekommt eigene Zufallsannahmen/Suchseed, nie echte RNG-Zukunft. Agentenprofil ist Planner/Mover/Shooter
mit regelbasierter Klasse oder explizitem Modell. Browsergrenze bis Mittel ist bestätigt; Trainiert braucht den
Format-/Schema-/Digest- und Ressourcennachweis. Bibliothek/Trainingsplattform bleibt außerhalb dieses Vertragsauftrags.
Wirkung: Projektion, Query-/Fehlerlecks, Modellinputs, Wiederverbindung und Fairness.

### DP-10 · Uhr, Grenzannahme und Agenten-Fallback (O-4)

**Konkrete Empfehlung zur Auswahl:** erste ausführbare Standalone-Konfiguration NoClock; die vollständigen Verträge
enthalten Zeitspiel als nicht automatisch aktivierte Variante. Bei Zeitspiel: explizite Zeit je eigener Aktivierung
über alle drei Phasen (z. B. parametrierbare 120000 ms), am Grenzpunkt `now >= deadline` Timeout zuerst,
TurnToken bindet die Ursache an die betroffene Aktivierung, Disconnect lässt Uhr weiterlaufen.
Vorgeschlagene Timeoutfolge EndActivation; Alternativen Forfeit oder EndPhase verändern Spielverhalten.
Alternative Zeitkonto MatchBudget braucht eigene Gesamtzeit-/Pausen-/Wiederaufnahmeparameter.
Die frühere „Schachuhr“-Bezeichnung bestätigt diese Details und die Zahl 120000 nicht nachträglich.

Agentenbudget ist davon unabhängig. **Fallbackvorschlag:** bei fehlendem/ungültigem Ergebnis nur ein aktuell legales
EndPhase, sonst kontrollierte Diagnose; Alternative kein automatischer Ersatz und erneute Planung/Hostentscheidung.
Eine verspätete BestSoFar-Version wird nicht ungeprüft abgespielt. Wirkung: Runtime, SystemCommand, ClockSave,
Replayursachen, KI–KI, Disconnect- und Deadline-Grenzfälle. Kein clientbestimmtes endloses Pausieren.

### DP-11 · Engineering/Reparatur (SPEC-G geprüft, v3-Auswahl offen)

[Issue #33](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/33) wurde von Claude parallel übernommen;
[PR #34 @ 2e189cf](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/34) liefert R-ENG-001…009 und
ENG-D1…D10 als Ist-Kandidaten. Das Quellenreview einschließlich
[gezielter Nachprüfung](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/pull/34#issuecomment-7551062518)
ist ohne verbleibenden Einwand abgeschlossen: eigenständige Spezialisten-/FULL-Aktivierung, HP-Sollabgrenzung und
matchbezogener Wracknamensraum sind getrennt. Das ist keine fachliche Übernahme der Engineering-Regeln;
Codex ändert eng.md nicht parallel. Maßgeblicher SPEC-Head: 2e189cf62acb706c9c0dacad908fcc216cf1327e.

| Gelesener Kandidat @ ce3f599 | Konkreter Parameter / offene Übernahme |
|---|---|
| U16 / U18 | Material initial/maximal 3/3 bzw. 6/6; Forge benötigt ein intaktes bereites Werkzeug |
| Aktionsrahmen | Hauptbewegung, Entfernung 1, Bewegung/Feuer verbraucht, eine Aktion je relevantem Zählabschnitt; kein zusätzlicher RNG-Aufruf |
| Räumen / Stellung / Brücke | Trümmer/Krater Kosten 1, Wald 2; Stellung 1, Brücke 2; eigenes belegtes Feld im Code gesperrt |
| Fahrzeugreparatur | Kosten 1, entweder Deaktivierung lösen oder ein HP bis maxHp; Zielklassen/HP-Modell bewusst wählen |
| Systemreparatur | Treads +3 für 1 Material; eine zerstörte nicht verbrauchte/verbrauchbare Komponente für 2; repariertes Modul zeitlich gesperrt |
| Bergen | Materialgewinn 1, freie Kapazität erforderlich, Wrack einmal entfernen; kein positiver Materialpreis im gelesenen Salvage-Zweig |

Noch zu schließen: tatsächlich gewünschte Jobs/Zielklassen/repairClass, Werkzeug-/Buchtbereitschaft, Materialkosten,
Verbrauch/Reset und Reparaturgrenzen. Rundenzähler und nächste eigene Aktivierung sind bei einer Aktivierung je Runde
nicht automatisch verschiedene Wartewirkungen; Zuordnung an beidseitigen Grenzen belegen, kein universeller +1-Offset.
Eine Match-/Partiekennung im Wracknamensraum allein beweist keine Instabilität bei Wiederaufnahme oder Replay.

Die technische Zuordnung aller 19 Ist-Ablehnungen steht in §5 unter „Zuordnung der Engineering-Ablehnungen“:
Decoder vs. fachliche Ablehnung, Material/Budget, Werkzeug-/Reparaturzulässigkeit und fehlende Profilaufnahme sind
getrennt. Kein zusätzlicher Code oder neue Regel nötig; konkrete RuleRefs folgen der ausgewählten Regelversion.
CT-42 prüft diese Zuordnung sowie den ausdrücklich gesperrten HP-Modus. ENG-D4 (HP), ENG-D6 (Zeitgrenze) und
die übrigen ENG-Dn bleiben fachliche Wahl; die Fehlertabelle ersetzt sie nicht.

Der Katalog benennt Engineer mit geschlossenen Jobs, MaterialChanged/UnitRepaired/WreckRemoved und projizierten
Engineering-Verbrauch. Er aktiviert keine Heilung/Wiederbelebung. **Keine pauschale Wahl „Ist übernehmen“ durch das
Quellenreview.** ENG-Dn bleiben mit konkreten Parametern fachlich zu entscheiden. Fehlende Gesundheits-/Wrackregeln nicht erfinden;
der übrige gemeinsame Feldkatalog kann unabhängig geprüft werden.

### DP-12 · Bereichsfeuer, Rammen und Wracks

Der vollständige Katalog kann HexTarget/Spotted-Contribution und Referenzen auf Flächenringe, Reparatur/Salvage/Wracks
ausdrücken. Deren Vorhandensein ist keine Freigabe einer Regel. Artillerie-/Spotter-Zulassung, Fläche/Spillover,
Wurfgruppen-/Automatikreihenfolge, Ramm-Selbstfolgen und regelwirksame Wrackbelegung benötigen noch ihre abgegrenzten
Soll-/Quellpakete. WPN/TRN/UNT liefern nur die jeweils gekennzeichneten Ist-Kandidaten.
**Empfehlung:** keine generischen Ersatzbefehle und keine Kollisions-/Flächenwirkung aus einem normalen Move/Attack
ableiten. Aufgenommene Varianten konkret schließen; andere ausdrücklich ProfileActionUnsupported.
Ein nicht aufgenommenes ausführbares Profil ist keine produktweite Verwerfung dieser GOBLIN-Erweiterungen.

### Technische Reviewpunkte statt weiterer pauschaler Nutzerfragen

C1-OPEN-08 schließt jetzt konkret: geschlossene Tags/Records und Zahlenformen, Field-/ID-/Effect-Referenzen,
Request-/Receipt-Wiederaufnahme, vollständige Viewupdates versus spätere Deltas, LegalActions-Abdeckung,
reine ValidateAttack-Vorschau, Versions-/Limitfehler, Hostsave/RNG und sichtbasierte Simulatoranbindung.
Die Vorgaben B-18…B-25 gelten weiter; Namen, Serializer und jede Obergrenze werden nicht persönlich als neue
Spielregel abgefragt. Der Katalog ist prüfbar, aber noch keine kompilierte C#-/Wirebaseline oder produktiver Freeze.

**Antwortform für echte Entscheidungen:** `DP-n: Option/Kandidat bestätigt` oder konkrete abweichende Zeilen/Werte.
DP-11/12 erst nach den zugehörigen Quellen/Parametern schließen; keine Aufforderung, fehlende Regeln zu erraten.
Ergebnis/Beleg ins Register, dann tatsächliche Code-/Wirebaseline mit ContractVersion und benanntem Umfang zur Abnahme.
