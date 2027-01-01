# First-Contact-Regelkatalog

Der eingebettete Katalog für [#121](https://github.com/LuckyGeorge1975/tdc.game.goblin.v3/issues/121)
enthält die Fahrzeuge U03, U05, U06, U10 und U11. Die Werte und Preise entsprechen
[First Contact](../../docs/first-contact.md), die Geländewerte und Eintrittseffekte
DP-02 und MOV-REST in der [Vertragsbaseline](../../docs/contract-baseline.md).
Die Geländekosten decken alle vertraglichen Bewegungsarten ab. Die Verteidigungseinträge gelten für die fünf Katalogtypen.

- Profil-ID und Revision sind `goblin.first-contact.v1` und `r1`. Diese Kennung bezeichnet den vom Auftraggeber freigegebenen Spieltestumfang.
  Das Profil verwendet offene Sicht, Movement/Fire/GEV und Move/Attack/EndPhase.
  Die Mission hat ein Eliminationsziel und verwendet NoClock.
- Gelände-IDs setzen sich aus `first-contact-` und dem englischen Grundtyp in
  Kleinbuchstaben zusammen. Waffen-IDs folgen `first-contact-<Einheitentyp>-direct`.
  Die einzige Waffenfähigkeit je Einheit heißt `fire`.
- `first-contact-vehicle` füllt das Pflichtfeld für die Reparaturklasse.
  `triggers.once` füllt die erforderliche Triggerreferenz im Profil. Die Mission
  enthält keine Trigger. `fire.combine` erhält die Kombinationsregel aus DP-04.
  Im aktuellen Spieltest nimmt die Engine einzelne direkte Beiträge an.
- Die übrigen Regelreferenzen mit Version `r1` bezeichnen die vorhandenen
  Regeln für offene Sicht, strikte Sichtlinien, Pfadwahl, Siegprüfung,
  Deaktivierung und Erholung, Direktfeuerziele, Rundung und Geländeeffekte.
  Die technischen Kennungen führen keine Regelwirkung ein.

Die Komposition bindet die eingebettete `FirstContactCatalog.Reference` als
vertrauenswürdigen Stand ohne Core- und Drohnentyp. Startdaten werden mit
`FirstContactMission.CreateSnapshot` erstellt, über `ContentLoader` eingelesen
und gegen die separat gebundene Referenz geprüft.
