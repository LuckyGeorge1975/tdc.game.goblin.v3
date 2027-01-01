using Goblin.Contracts;

namespace Goblin.Rules.Combat;

internal static class CombatTable
{
    // DP-04, R-DMG: compare ratios before rounding. A zero contribution is never a shot.
    internal static PreviewEvaluation.CrtCase Preview(ulong attack, uint defense)
    {
        if (attack == 0) throw new ArgumentOutOfRangeException(nameof(attack));
        AutomaticReason? reason = defense == 0 ? AutomaticReason.ZeroDefense :
            attack >= 5UL * defense ? AutomaticReason.HighOdds :
            attack < (defense + 1UL) / 2 ? AutomaticReason.BelowMinimumOdds : null;
        if (reason.HasValue)
            return new(attack, defense, Option<OddsBand>.None, Option<AutomaticReason>.Some(reason.Value));

        var band = (attack / defense) switch
        {
            0 => OddsBand.OneToTwo,
            1 => OddsBand.OneToOne,
            2 => OddsBand.TwoToOne,
            3 => OddsBand.ThreeToOne,
            4 => OddsBand.FourToOne,
            _ => throw new InvalidOperationException()
        };
        return new(attack, defense, Option<OddsBand>.Some(band), Option<AutomaticReason>.None);
    }

    internal static CrtResult Roll(OddsBand band, uint die)
    {
        if (die is < 1 or > 6) throw new ArgumentOutOfRangeException(nameof(die));
        var (firstD, firstX) = band switch
        {
            OddsBand.OneToTwo => (5, 6),
            OddsBand.OneToOne => (3, 5),
            OddsBand.TwoToOne => (2, 4),
            OddsBand.ThreeToOne => (1, 3),
            OddsBand.FourToOne => (1, 2),
            _ => throw new ArgumentOutOfRangeException(nameof(band))
        };
        return die >= firstX ? CrtResult.X : die >= firstD ? CrtResult.D : CrtResult.NE;
    }
}
