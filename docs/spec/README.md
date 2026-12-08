# Regelspezifikation: Aufbau und Prüfablauf

Stand: 2026-12-08. Status: **Verfahren zur Freigabe**. [TRN](trn.md) und [OBJ](obj.md) enthalten belegte
Ist-Kandidaten aus SPEC-A / Issue #5, noch keine fachlich freigegebenen Soll-Regeln. Weitere Bereiche folgen gemäß
dem jeweiligen Auftrag; SPEC-B / Issue #9 umfasst MOV/TER/LOS.
Reihenfolge und Bestätigungsstatus von B-5: [Plan](../plan.md), [Entscheidungen](../decisions.md).

## Zweck

Die Spezifikation ist die fachliche Soll-Quelle. Implementierung, Altcode und Tests sind nie ihre eigene Quelle.
Altrepo-Regelmatrix, Tests und Replays liefern **Ist-Kandidaten**, keine unabhängige Prüfung (Codex, Issue 2).

## Regelformat

Pro Regel ein Abschnitt in `docs/spec/<bereich>.md`:

```
## R-MOV-012 – Kurztitel
- Geltungsbereich/Profil: OGRE-pur | FULL_CATALOG | …
- Normatives Soll: in eigenen Worten, präzise, testbar
- Herkunft: OGRE-Basis (<Edition, Abschnitt>) | OGRE-Erweiterung (<Titel, Abschnitt>) | GOBLIN-Erweiterung (<Issue/Freigabe>) | Altrepo-Ist (<Commit, Datei>)
- Prüfstatus: Entwurf | Ist-Kandidat | gegen Buch geprüft | freigegeben | entfallen
- Freigabe: <Datum, Person, Issue/Kommentar>
- Tests/Replays: <Testnamen, Replay-IDs>
- Abweichungen/Hinweise:
```

- IDs sind stabil und werden nie wiederverwendet; Gestrichenes bekommt Status `entfallen`.
- Bereiche: `TRN` Züge/Phasen, `MOV` Bewegung, `TER` Gelände, `LOS` Sichtlinie, `VIS` Sichtbarkeit/Tarnung/Sensoren,
  `FIR` Feuer, `DMG` Schaden, `UNT` Einheiten, `WPN` Waffen, `WRK` Wracks, `OBJ` Ziele/Sieg, `SCN` Szenarien/Profile.
- Neben den Bereichsdateien: `profiles.md` (welche Regeln in welchem Profil gelten).
- **Keine Übernahme von Regelbuchtext.** Formulierungen in eigenen Worten mit Abschnittsverweis. Die Bücher kennt nur der
  Auftraggeber; er prüft gegen sie. Agenten dürfen Buchinhalte weder erfinden noch aus dem Gedächtnis als belegt ausgeben.

## Ablauf

1. **Entwurf je Bereich** aus der Altrepo-Regelmatrix und den Tests extrahieren (Status `Ist-Kandidat`, Herkunft mit Commit).
   Widersprüche und mehrere Profile werden als solche markiert, nicht geglättet.
2. **Prüfung durch den Auftraggeber** gegen OGRE und Erweiterungen: je Regel `gegen Buch geprüft`, korrigiert oder als
   `GOBLIN-Erweiterung` bewusst freigegeben. GOBLIN-Erweiterungen (z. B. Wracks) werden nicht wegen OGRE-Abweichung gestrichen.
3. **Orakel:** Je Regel entscheidet der Auftraggeber, welche Replays/Fixtures des Altrepos übernommen, korrigiert oder
   bewusst geändert werden. Übernommene Fixtures werden kuratiert kopiert, mit Herkunft (Commit-Hash).
4. **Verknüpfung:** Tests und Replays referenzieren die Regel-IDs.
5. **Freigabe** je Bereich im zugehörigen Issue. Erst freigegebene Bereiche werden implementiert.

## Reihenfolge und Umfang

⚠U-6: Der Vollkatalog ist groß. Vorgeschlagen wird, mit dem **Kern** zu beginnen, den ein erster spielbarer Ablauf braucht:
`TRN`, `MOV`, `TER` (Basis), `LOS`, `FIR`, `DMG`, `OBJ` und eine Mindestmenge `UNT`/`WPN`. `VIS`, `WRK`, Katalogerweiterungen
und Spezialisten folgen in Wellen. Die endgültige Befehlsliste für `docs/contracts.md` wird aus dem Kern abgeleitet.

## Generiertes

Einheiten-, Waffen- und Geländetabellen werden aus `content/rules` generiert und nicht von Hand gepflegt. Die Semantik
(wie wird berechnet, wann gilt was) bleibt handgeschrieben.
