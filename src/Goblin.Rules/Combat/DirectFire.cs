using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.Missions;
using Goblin.Rules.Movement;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;

namespace Goblin.Rules.Combat;

/// <summary>One direct, reusable weapon against a single vehicle. Not a general Attack dispatcher.</summary>
internal static class DirectFire
{
    internal static AttackLegality Validate(RulesState state, SeatId seat, UnitId shooter, AbilityId ability, UnitId target)
    {
        MoveRules.Stable(state);
        var recipient = new TargetRef.UnitCase(target);
        AttackLegality No(RuleFailureCode code, FailureDetails? details = null) =>
            new AttackLegality.IllegalCase(new(code, Option<RuleRef>.None, details ?? new FailureDetails.NoneCase()));

        if (state.Data.Turn is TurnState.FinishedCase) return No(RuleFailureCode.MatchEnded);
        if (state.Stamp.ActiveSeat != seat) return No(RuleFailureCode.InactiveSeat);
        if (state.Stamp.Phase != Phase.Fire) return No(RuleFailureCode.WrongPhase);
        if (!state.Start.Profile.CommandKinds.Contains(CommandKind.Attack)) return No(RuleFailureCode.ProfileActionUnsupported);

        var actor = state.Data.Units.SingleOrDefault(u => u.Id == shooter);
        if (actor is null || actor.Owner != seat || state.Activity(actor) != UnitActivity.Active ||
            actor.Location is not UnitLocation.MapCellCase from)
            return No(RuleFailureCode.ActorUnavailable, new FailureDetails.ActorCase(shooter));
        var victim = state.Data.Units.SingleOrDefault(u => u.Id == target);
        if (victim is null || victim.Owner == seat || state.Activity(victim) == UnitActivity.Destroyed ||
            victim.Location is not UnitLocation.MapCellCase to)
            return No(RuleFailureCode.TargetUnavailable, new FailureDetails.TargetCase(recipient));

        var source = state.Definition(actor);
        var destination = state.Definition(victim);
        var slot = source.Weapons.SingleOrDefault(w => w.Id == ability);
        var unavailable = new FailureDetails.AbilityCase(shooter, ability);
        if (slot is null) return No(RuleFailureCode.AbilityUnavailable, unavailable);
        var weapon = state.Binding.Weapons[slot.WeaponTypeId];
        // Dispatch special models separately in #89/#90. Never simulate them as ordinary vehicles.
        if (source.Category != UnitCategory.Vehicle || source.Weapons.Count != 1 ||
            weapon.Delivery is not WeaponDelivery.DirectFireCase || weapon.Supply is not FireSupply.MissionUnlimitedCase ||
            weapon.Attack is not Magnitude.ConstantCase power || destination.Category != UnitCategory.Vehicle ||
            destination.Defense is not DefenseModel.ScalarCase { Value: Magnitude.ConstantCase armor } ||
            state.Data.Units.Any(u => u.Location is UnitLocation.CarriedByCase cargo && cargo.CarrierId == target))
            return No(RuleFailureCode.ProfileActionUnsupported);

        var use = actor.WeaponUse.Single(w => w.AbilityId == ability);
        if (power.Value == 0 || use.UsesConsumed >= weapon.UsesPerActivation)
            return No(RuleFailureCode.AbilityUnavailable, unavailable);
        if (HexCoordinates.Distance(from.Hex, to.Hex) > weapon.Range)
            return No(RuleFailureCode.OutOfRange, new FailureDetails.TargetCase(recipient));
        if (!SightRules.IsClear(state, from.Hex, to.Hex))
            return No(RuleFailureCode.LineOfSightBlocked, new FailureDetails.TargetCase(recipient));

        var adjustment = Terrain(state, to.Hex).Defense.Single(d => d.UnitTypeId == victim.TypeId).Adjustment;
        var defense = adjustment switch
        {
            DefenseAdjustment.UnchangedCase => armor.Value,
            DefenseAdjustment.MultiplyCase { Factor: { Numerator: 2, Denominator: 1 } } => Covered(armor.Value),
            _ => throw new NotSupportedException("Outside the direct vehicle defense model.")
        };
        if (state.Data.Ruins.Any(r => r.Hex == to.Hex)) defense = Math.Max(defense, Covered(armor.Value));
        var preview = CombatTable.Preview(power.Value, defense);
        var entry = new AttackPreviewTarget(new Fact<TargetRef>.KnownCase(recipient), new Fact<PreviewEvaluation>.KnownCase(preview));
        return new AttackLegality.LegalCase(new(new([entry])));
    }

    private static uint Covered(uint armor) => Math.Max(1u, checked(armor * 2));

    private static TerrainDefinition Terrain(RulesState state, Hex hex) =>
        state.Binding.Terrain[state.Data.Cells.Single(c => c.Hex == hex).TerrainId];

    internal static ApplyResult Apply(RulesState state, SeatId seat, UnitId shooter, AbilityId ability, UnitId target)
    {
        var check = Validate(state, seat, shooter, ability, target);
        if (check is AttackLegality.IllegalCase denied) return new ApplyResult.RejectedCase(denied.Rejection);
        return Resolve(state, shooter, ability, target, ((AttackLegality.LegalCase)check).Preview);
    }

    internal static ApplyResult Resolve(RulesState state, UnitId shooter, AbilityId ability, UnitId target, AttackPreview attackPreview)
    {
        var entry = attackPreview.Targets.Single();
        var preview = (PreviewEvaluation.CrtCase)((Fact<PreviewEvaluation>.KnownCase)entry.Evaluation).Value;
        var recipient = new TargetRef.UnitCase(target);
        var data = state.Data;
        var counters = data.Counters with { Attack = checked(data.Counters.Attack + 1) };
        var attackId = new AttackId(FormattableString.Invariant($"attack:{counters.Attack}"));
        var groupId = new IdText("direct");
        ResolutionGroup group;
        CrtResult result;
        if (preview.Automatic is Option<AutomaticReason>.SomeCase reason)
        {
            group = new ResolutionGroup.AutomaticCase(groupId, reason.Value);
            result = reason.Value == AutomaticReason.BelowMinimumOdds ? CrtResult.NE : CrtResult.X;
        }
        else
        {
            var rng = ((RngCreation.Ready)Pcg32.Restore(data.Rng, data.StreamId)).Generator;
            var draw = DieRoller.Roll(rng);
            data = data with { Rng = draw.Next.Capture() };
            counters = counters with { LogicalRolls = checked(counters.LogicalRolls + 1),
                RawDraws = checked(counters.RawDraws + draw.RawDraws) };
            group = new ResolutionGroup.RolledCase(groupId, draw.Face);
            result = CombatTable.Roll(((Option<OddsBand>.SomeCase)preview.Band).Value, draw.Face);
        }

        var actor = data.Units.Single(u => u.Id == shooter);
        var victim = data.Units.Single(u => u.Id == target);
        var use = actor.WeaponUse.Single(w => w.AbilityId == ability);
        actor = actor with { WeaponUse = new([use with { UsesConsumed = checked(use.UsesConsumed + 1),
            LastTarget = Option<TargetRef>.Some(recipient) }]) };
        var effects = new List<EffectId>();
        var changes = new List<GameEvent>();
        if (result != CrtResult.NE)
        {
            counters = counters with { Effect = checked(counters.Effect + 1) };
            var id = new EffectId(FormattableString.Invariant($"effect:{counters.Effect}"));
            effects.Add(id);
            var cause = new EffectCause.DirectAttackCase(attackId);
            if (result == CrtResult.D && state.Activity(victim) == UnitActivity.Active)
            {
                var ready = new RecoveryState.CombatCase(new(victim.Owner, checked(state.Activation(victim.Owner) + 2)));
                victim = victim with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(ready)) };
                changes.Add(new GameEvent.UnitDisabledCase(id, target, ready, cause));
            }
            else
            {
                victim = victim with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) };
                changes.Add(new GameEvent.UnitDestroyedCase(id, target, cause));
                var hex = ((UnitLocation.MapCellCase)victim.Location).Hex;
                if (Terrain(state, hex).Ground is not (GroundKind.Water or GroundKind.River))
                {
                    counters = counters with { Wreck = checked(counters.Wreck + 1) };
                    var wreck = new RuleWreck(new(FormattableString.Invariant($"wreck:{counters.Wreck}")), hex, target, victim.TypeId);
                    data = data with { Wrecks = new(data.Wrecks.Append(wreck)) };
                    changes.Add(new GameEvent.WreckCreatedCase(new(wreck.Id, hex, target, new Fact<UnitTypeId>.KnownCase(victim.TypeId))));
                }
            }
        }
        var evaluation = new CombatEvaluation.CrtCase(preview.Attack, preview.Defense, preview.Band, result);
        var outcome = new AttackOutcome(recipient, RecipientRole.DeclaredTarget, Option<DirectEvaluation>.Some(new(groupId, evaluation)),
            Seq<Consequence>.Empty, new(effects));
        var contribution = new Contribution(shooter, ability, new FireMethod.DirectCase());
        var work = new BoundaryWork(state, boundary: null);
        work.Set(data with { BoundaryComplete = false, Counters = counters,
            Units = new(data.Units.Select(u => u.Id == shooter ? actor : u.Id == target ? victim : u)) });
        work.Events.Add(new GameEvent.AttackResolvedCase(new(attackId, new([contribution]), recipient, new([group]), new([outcome]))));
        work.Events.AddRange(changes);
        work.Triggers();
        work.Goal();
        var next = work.State.With(work.State.Data with { BoundaryComplete = true }, checked(state.Version + 1));
        StateIntegrity.Ensure(next);
        return new ApplyResult.AppliedCase(new(next, new(work.Events)));
    }
}
