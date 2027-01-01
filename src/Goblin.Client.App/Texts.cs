using Goblin.Client.Core;
using Goblin.Contracts;

namespace Goblin.Client.App;

/// <summary>Read helpers over the player view.</summary>
internal static class Units
{
    public static Hex? HexOf(UnitView unit) =>
        unit.Location is Fact<UnitLocation>.KnownCase { Value: UnitLocation.MapCellCase cell } ? cell.Hex : null;

    public static SeatId? OwnerOf(UnitView unit) => unit.Owner is Fact<SeatId>.KnownCase owner ? owner.Value : null;

    public static bool IsDestroyed(UnitView unit) =>
        unit.Activity is Fact<UnitActivity>.KnownCase { Value: UnitActivity.Destroyed };

    public static bool IsDisabled(UnitView unit) =>
        unit.Activity is Fact<UnitActivity>.KnownCase { Value: UnitActivity.Disabled };

    public static AbilityView? AbilityOf(PlayerView view, UnitId id) =>
        view.Units.FirstOrDefault(u => u.Id == id)?.Stats is Fact<UnitStatsView>.KnownCase stats
            ? stats.Value.Abilities.FirstOrDefault() : null;

    public static string TypeOf(UnitView unit) =>
        unit.TypeId is Fact<UnitTypeId>.KnownCase type ? type.Value.Value : "?";
}

internal static class Texts
{
    public static string Name(UnitView unit) => Units.TypeOf(unit) switch
    {
        "U03" => "Raketenwerfer",
        "U05" => "Sturmpanzer",
        "U06" => "Spähpanzer",
        "U10" => "Kampfgleiter",
        "U11" => "Leichtgleiter",
        var other => other,
    };

    public static string Short(UnitView unit) => Units.TypeOf(unit) switch
    {
        "U03" => "RW",
        "U05" => "ST",
        "U06" => "SP",
        "U10" => "KG",
        "U11" => "LG",
        var other => other,
    };

    public static string Phase(Phase phase) => phase switch
    {
        Contracts.Phase.Movement => "Bewegung",
        Contracts.Phase.Fire => "Feuer",
        _ => "Gleiterbewegung",
    };

    public static string Value<T>(Fact<T> fact) => fact is Fact<T>.KnownCase known ? $"{known.Value}" : "?";

    public static string Outcome(MatchOutcome outcome) => outcome switch
    {
        MatchOutcome.WinnerCase winner => $"Seite {winner.SeatId.Value} gewinnt",
        _ => "Unentschieden",
    };

    public static string? Event(PlayerEvent item) => item switch
    {
        PlayerEvent.PhaseShownCase { Turn: TurnState.RunningCase running } =>
            $"Seite {running.Stamp.ActiveSeat.Value}: {Phase(running.Stamp.Phase)} (Runde {running.Stamp.Round})",
        PlayerEvent.MatchShownCase match => Outcome(match.Outcome),
        PlayerEvent.AttackShownCase shown => Attack(shown.Attack),
        _ => null,
    };

    private static string Attack(PublicAttack attack)
    {
        if (attack.Outcomes is not Fact<Seq<AttackOutcome>>.KnownCase outcomes) return "Angriff";
        var results = outcomes.Value.Select(o => o.Direct is Option<DirectEvaluation>.SomeCase
        {
            Value.Evaluation: CombatEvaluation.CrtCase crt
        } ? $"{Target(o.Recipient)}: {Result(crt.Result)}" : Target(o.Recipient));
        return "Angriff auf " + string.Join(", ", results);
    }

    private static string Target(TargetRef target) => target is TargetRef.UnitCase unit ? unit.UnitId.Value : "Ziel";

    private static string Result(CrtResult result) => result switch
    {
        CrtResult.NE => "NE – keine Wirkung",
        CrtResult.D => "D – deaktiviert",
        _ => "X – zerstört",
    };

    public static string Rejection(Rejection rejection) => rejection.Code switch
    {
        RuleFailureCode.MatchEnded => "Die Partie ist beendet.",
        RuleFailureCode.InactiveSeat => "Diese Seite ist nicht am Zug.",
        RuleFailureCode.WrongPhase => "In dieser Phase nicht möglich.",
        RuleFailureCode.ActorUnavailable => "Die Einheit kann nicht handeln.",
        RuleFailureCode.AbilityUnavailable => "Die Waffe hat kein Feuerrecht mehr.",
        RuleFailureCode.TargetUnavailable => "Das Ziel ist nicht verfügbar.",
        RuleFailureCode.OutOfRange => "Außer Reichweite.",
        RuleFailureCode.LineOfSightBlocked => "Keine Sichtlinie.",
        RuleFailureCode.DestinationUnavailable => "Das Zielfeld ist nicht verfügbar.",
        RuleFailureCode.PathUnavailable => "Kein gültiger Weg.",
        RuleFailureCode.BudgetExceeded => "Bewegungsbudget überschritten.",
        var other => other.ToString(),
    };

    public static string Notice(Notice notice) => notice switch
    {
        Core.Notice.Rejected rejected => Rejection(rejected.Rejection),
        Core.Notice.Refused refused => $"Anfrage abgelehnt ({refused.Code}).",
        Core.Notice.Outdated => "Stand veraltet. Bitte Vorschau neu anfordern.",
        Core.Notice.SubmitUnclear => "Antwort unklar. Bitte erneut senden.",
        Core.Notice.IntentLost => "Der Befehl ging beim Neustart des Hosts verloren.",
        Core.Notice.RejoinRequired => "Neu verbinden erforderlich.",
        _ => "Partie nicht verfügbar.",
    };

    public static string Preview(ActionPreview preview) => preview switch
    {
        ActionPreview.Move { Legality: MovementLegality.LegalCase legal } =>
            $"Weg: {legal.Preview.Path.Count} Felder, Kosten {legal.Preview.EntryCost}"
            + (legal.Preview.Stop is MovementStop.ChosenEndCase ? "" : ", erzwungener Stopp")
            + (legal.Preview.Risks.Count == 0 ? "" : ", Geländegefahr am Ziel"),
        ActionPreview.Move { Legality: MovementLegality.IllegalCase illegal } => Rejection(illegal.Rejection),
        ActionPreview.Attack { Legality: AttackLegality.LegalCase legal } =>
            "Schuss möglich. " + string.Join(", ", legal.Preview.Targets.Select(t =>
                t.Evaluation is Fact<PreviewEvaluation>.KnownCase { Value: PreviewEvaluation.CrtCase crt }
                    ? $"Angriff {crt.Attack} gegen Verteidigung {crt.Defense}"
                        + (crt.Band is Option<OddsBand>.SomeCase band ? $", Verhältnis {Odds(band.Value)}" : "")
                        + (crt.Automatic is Option<AutomaticReason>.SomeCase ? ", automatisch" : "")
                    : "")),
        ActionPreview.Attack { Legality: AttackLegality.IllegalCase illegal } => Rejection(illegal.Rejection),
        _ => "",
    };

    private static string Odds(OddsBand band) => band switch
    {
        OddsBand.OneToTwo => "1:2",
        OddsBand.OneToOne => "1:1",
        OddsBand.TwoToOne => "2:1",
        OddsBand.ThreeToOne => "3:1",
        _ => "4:1",
    };
}
