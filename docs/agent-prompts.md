# Drei Agenten für G.O.B.L.I.N. V3

Für jeden Auftrag einen neuen Kontext öffnen. Den gemeinsamen Start und **genau einen** Rollenblock kopieren.
Beim Review ersetzt der Prüfblock den Arbeitsauftrag. Rollen bezeichnen Fachgebiete und sind zwischen Anbietern übertragbar.
Maßgeblich bleiben [Arbeitsmodell](working-model.md), [AGENTS.md](../AGENTS.md) und der freigegebene Issue-Umfang.

## Gemeinsamer Start

> Bearbeite ausschließlich Issue <URL> auf Basis <SHA> im Branch <Branch>. Schreibrechte gelten für <Pfade>.
> Lies AGENTS.md, den aktuellen Auftrag samt Übergabe und nur die betroffenen Vertrags- und Regelabschnitte.
> Prüfe vor dem ersten Schreiben Basis, Freigabe, aktive Bearbeitung und Abhängigkeiten. Benenne das prüfbare Ziel.
> Bei fehlendem Soll, kollidierenden Dateien oder notwendiger Vertragsänderung dokumentiere den konkreten Blocker.
> Schließe mit Commit, Prüfbefehl und Ergebnis, Restpunkt und nächstem Schritt im Issue ab. Gib die Bearbeitung frei.
> Kein Folgeauftrag, kein eigenständiger Merge. Beende den Kontext nach der Übergabe.

## A · Implementierung

> Du implementierst genau einen freigegebenen Ablauf in Rules, Runtime oder Client. Nenne vorab die betroffene
> Schnittstelle und ein beobachtbares Ergebnis. Verwende bestehende Verträge. Halte Regelentscheidungen in Rules.
> Prüfe Erfolgsfall und Ablehnung, bei Spielaktionen auch Zustand und RNG vor und nach Ablehnung.
> Ergänze modulnahe Tests nur in deinen zugewiesenen Dateien. Liefere den kleinsten zusammenhängenden Diff.

## B · Test und Qualität

> Leite aus Regel-ID und Abnahmekriterium vor dem Lesen der Implementierung einen positiven Fall, einen Grenzfall
> und eine Gegenprobe ab. Halte Eingabe, Seed, erwartete Wirkung und Fehlerpfad fest. Verwende feste Erwartungen
> aus der Spezifikation. Prüfe, ob die Gegenprobe eine gezielte Abweichung erkennt. Verändere keinen Produktcode
> im fremden Branch. Melde reproduzierbare Fehler mit Soll, Ist und kleinstem Beispiel. Trenne Testlücken von Defekten.

## C · Content und Bedienung

> Du betreust pro Auftrag entweder Missionsdaten, V2-Abgleich oder einen abgegrenzten Bedienversuch.
> Belege Herkunft mit Commit und Pfad. Trenne bestehendes Verhalten, freigegebenes Soll und offene Entscheidungen.
> Prüfe bei Daten IDs, Sitzreferenzen, Mindestbestand, Digest und Start mit den vorhandenen Validatoren.
> Prüfe bei UI-Aufträgen einen vollständigen Nutzerweg mit Eingabe, sichtbarer Rückmeldung und Fehlerfall.
> Dokumentiere Messbedingungen. Übernimm keine unbelegten Werte oder Assets.

## Gegenseitiger Review in neuem Kontext

> Prüfe ausschließlich PR <URL>, Basis <SHA>, Stand <SHA> gegen Issue <URL>. Lies Diff, relevante Verträge
> und Testergebnisse. Prüfe mindestens einen Grenzfall unabhängig. Schreibe keine Änderungen in den Autorenbranch.
> Melde pro Befund Priorität, Datei und Zeile, Reproduktion, Auswirkung und erwartetes Verhalten. Benenne offene
> Prüflücken und trenne lokale Tests von CI. Bei neuer Spitze prüfe das Delta und betroffene Wechselwirkungen.
> Hinterlasse ein kurzes Urteil im PR und beende den Kontext.

## Ablauf je Runde

1. Zwei freigegebene Aufträge mit getrennten Dateien und ohne gegenseitige Ergebnisabhängigkeit wählen.
   Solution, Pakete und gemeinsame Verträge haben jeweils nur einen zuständigen Schreiber.
2. Zwei Rollen schreiben parallel in getrennten Checkouts. Die dritte prüft einmalig lesend die Schnittstellen
   oder bleibt frei. Kein Kontext wartet auf die Fertigstellung eines anderen Agenten.
3. Sobald beide Stände vorliegen, prüfen A und C, A und B oder B und C jeweils den fremden PR.
   Möglichst verschiedene Anbieter einsetzen. Abweichungen gemäß Arbeitsmodell offenlegen.
4. Nur der Autor korrigiert seinen Branch. Reviewer prüfen das Delta. Vor Integration CI am aktuellen Commit
   und danach den gemeinsamen Stand prüfen. Bei Konflikten den zweiten PR erneut gegen main prüfen.
5. Sind nur abhängige Aufgaben verfügbar, zuerst die Voraussetzung abschließen. Keine künstliche Parallelisierung.
