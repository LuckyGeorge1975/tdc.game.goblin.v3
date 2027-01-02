using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.Missions;
using Goblin.Rules.Movement;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;

namespace Goblin.Rules.Combat;

/// <summary>Direct and observed weapon contributions against one scalar-defense unit.</summary>
internal static class DirectFire
{
    internal static AttackLegality Validate(RulesState state, SeatId seat, UnitId shooter, AbilityId ability, UnitId target,
        FireMethod? method = null)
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
        if (source.Category == UnitCategory.System ||
            weapon.Delivery is not (WeaponDelivery.DirectFireCase or WeaponDelivery.SpotterFireCase) ||
            weapon.Supply is not FireSupply.MissionUnlimitedCase ||
            destination.Defense is not DefenseModel.ScalarCase armor ||
            Value(weapon.Attack, actor.Condition) is not { } power ||
            Value(armor.Value, victim.Condition) is not { } baseDefense ||
            state.Data.Units.Any(u => u.Location is UnitLocation.CarriedByCase cargo && cargo.CarrierId == target))
            return No(RuleFailureCode.ProfileActionUnsupported);

        if (weapon.TargetPolicy.Id.Value == "fire.ap-target" && destination.Category != UnitCategory.Infantry)
            return No(RuleFailureCode.TargetUnavailable, new FailureDetails.TargetCase(recipient));
        var use = actor.WeaponUse.Single(w => w.AbilityId == ability);
        if (power == 0 || use.UsesConsumed >= weapon.UsesPerActivation)
            return No(RuleFailureCode.AbilityUnavailable, unavailable);
        // U07's two main guns may combine, but cannot attack the same normal target in successive commands.
        if (source.Id.Value == "U07" && actor.WeaponUse.Any(previous => previous.LastTarget is Option<TargetRef>.SomeCase last
            && last.Value == recipient && source.Weapons.Any(w => w.Id == previous.AbilityId && w.WeaponTypeId == slot.WeaponTypeId)))
            return No(RuleFailureCode.InvalidContributionSet, unavailable);
        var distance = HexCoordinates.Distance(from.Hex, to.Hex);
        if (distance > weapon.Range || (distance == 0 && weapon.Delivery is WeaponDelivery.SpotterFireCase))
            return No(RuleFailureCode.OutOfRange, new FailureDetails.TargetCase(recipient));

        var sightOrigin = from.Hex;
        if (method is FireMethod.SpottedCase observed)
        {
            if (weapon.Delivery is not WeaponDelivery.SpotterFireCase)
                return No(RuleFailureCode.AbilityUnavailable, unavailable);
            var spotter = state.Data.Units.SingleOrDefault(u => u.Id == observed.SpotterId);
            if (spotter is null || spotter.Id == actor.Id || spotter.Owner != seat || state.Activity(spotter) != UnitActivity.Active
                || spotter.Location is not UnitLocation.MapCellCase observation)
                return No(RuleFailureCode.ActorUnavailable, new FailureDetails.ActorCase(observed.SpotterId));
            sightOrigin = observation.Hex;
        }
        if (!SightRules.IsClear(state, sightOrigin, to.Hex))
            return No(RuleFailureCode.LineOfSightBlocked, new FailureDetails.TargetCase(recipient));

        var terrain = Terrain(state, to.Hex);
        var adjustment = terrain.Defense.Single(d => d.UnitTypeId == victim.TypeId).Adjustment;
        if (adjustment is not (DefenseAdjustment.UnchangedCase or DefenseAdjustment.MultiplyCase
            { Factor: { Numerator: 2 or 3, Denominator: 1 } }))
            return No(RuleFailureCode.ProfileActionUnsupported);
        var infantry = destination.Category == UnitCategory.Infantry;
        var factor = adjustment is DefenseAdjustment.MultiplyCase multiply ? (uint)multiply.Factor.Numerator : 1u;
        var ruin = state.Data.Ruins.Any(r => r.Hex == to.Hex);
        if (ruin) factor = Math.Max(factor, infantry ? 3u : 2u);
        if (infantry && state.Data.Wrecks.Any(w => w.Hex == to.Hex)) factor = Math.Max(factor, 2u);
        var defense = checked(baseDefense * factor);
        if (ruin || terrain.Ground == GroundKind.Urban) defense = Math.Max(1u, defense);
        var preview = CombatTable.Preview(power, defense);
        var entry = new AttackPreviewTarget(new Fact<TargetRef>.KnownCase(recipient), new Fact<PreviewEvaluation>.KnownCase(preview));
        return new AttackLegality.LegalCase(new(new([entry])));
    }

    private static uint? Value(Magnitude magnitude, UnitCondition condition) => magnitude switch
    {
        Magnitude.ConstantCase constant => constant.Value,
        Magnitude.CurrentSquadsCase when condition is UnitCondition.SquadsCase squads => squads.Current,
        _ => null,
    };

    private static TerrainDefinition Terrain(RulesState state, Hex hex) =>
        state.Binding.Terrain[state.Data.Cells.Single(c => c.Hex == hex).TerrainId];

    internal static ApplyResult Apply(RulesState state, SeatId seat, UnitId shooter, AbilityId ability, UnitId target)
    {
        var check = Validate(state, seat, shooter, ability, target);
        if (check is AttackLegality.IllegalCase denied) return new ApplyResult.RejectedCase(denied.Rejection);
        return Resolve(state, new([new(shooter, ability, new FireMethod.DirectCase())]), target,
            ((AttackLegality.LegalCase)check).Preview);
    }

    internal static AttackLegality Validate(RulesState state, SeatId seat, Seq<Contribution> contributions, UnitId target)
    {
        ulong attack = 0;
        uint defense = 0;
        foreach (var contribution in contributions)
        {
            var check = Validate(state, seat, contribution.UnitId, contribution.AbilityId, target, contribution.Method);
            if (check is AttackLegality.IllegalCase denied) return denied;
            var preview = Evaluation(((AttackLegality.LegalCase)check).Preview);
            attack = checked(attack + preview.Attack);
            defense = preview.Defense;
        }

        var entry = new AttackPreviewTarget(new Fact<TargetRef>.KnownCase(new TargetRef.UnitCase(target)),
            new Fact<PreviewEvaluation>.KnownCase(CombatTable.Preview(attack, defense)));
        return new AttackLegality.LegalCase(new(new([entry])));
    }

    private static PreviewEvaluation.CrtCase Evaluation(AttackPreview preview) =>
        (PreviewEvaluation.CrtCase)((Fact<PreviewEvaluation>.KnownCase)preview.Targets.Single().Evaluation).Value;

    internal static ApplyResult Resolve(RulesState state, Seq<Contribution> contributions, UnitId target, AttackPreview attackPreview)
    {
        var preview = Evaluation(attackPreview);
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

        var victim = data.Units.Single(u => u.Id == target);
        var weaponsByActor = contributions.ToLookup(c => c.UnitId, c => c.AbilityId);
        var effects = new List<EffectId>();
        var changes = new List<GameEvent>();
        EffectId Effect()
        {
            counters = counters with { Effect = checked(counters.Effect + 1) };
            var id = new EffectId(FormattableString.Invariant($"effect:{counters.Effect}"));
            effects.Add(id);
            return id;
        }

        if (result != CrtResult.NE)
        {
            var cause = new EffectCause.DirectAttackCase(attackId);
            if (victim.Condition is UnitCondition.SquadsCase or UnitCondition.FixedInfantryCase)
            {
                var before = victim.Condition is UnitCondition.SquadsCase squads
                    ? squads.Current : ((UnitCondition.FixedInfantryCase)victim.Condition).Stages;
                var after = result == CrtResult.D ? before - 1 : 0;
                victim = victim with { Condition = victim.Condition is UnitCondition.SquadsCase
                    ? new UnitCondition.SquadsCase(after) : new UnitCondition.FixedInfantryCase(after) };
                changes.Add(new GameEvent.InfantryReducedCase(Effect(), target, before, after, cause));
                if (after == 0) changes.Add(new GameEvent.UnitDestroyedCase(Effect(), target, cause));
            }
            else if (result == CrtResult.D && state.Activity(victim) == UnitActivity.Active)
            {
                var ready = new RecoveryState.CombatCase(new(victim.Owner, checked(state.Activation(victim.Owner) + 2)));
                victim = victim with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(ready)) };
                changes.Add(new GameEvent.UnitDisabledCase(Effect(), target, ready, cause));
            }
            else
            {
                victim = victim with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) };
                var destroyed = Effect();
                changes.Add(new GameEvent.UnitDestroyedCase(destroyed, target, cause));
                var hex = ((UnitLocation.MapCellCase)victim.Location).Hex;
                if (Terrain(state, hex).Ground is not (GroundKind.Water or GroundKind.River))
                {
                    var type = new Fact<UnitTypeId>.KnownCase(victim.TypeId);
                    if (state.Definition(victim).Category == UnitCategory.Building)
                    {
                        var ruin = new RuleRuin(new($"ruin:{destroyed.Value}"), hex, target, victim.TypeId);
                        data = data with { Ruins = new(data.Ruins.Append(ruin)) };
                        changes.Add(new GameEvent.RuinCreatedCase(new(ruin.Id, hex, target, type)));
                    }
                    else
                    {
                        counters = counters with { Wreck = checked(counters.Wreck + 1) };
                        var wreck = new RuleWreck(new(FormattableString.Invariant($"wreck:{counters.Wreck}")), hex, target, victim.TypeId);
                        data = data with { Wrecks = new(data.Wrecks.Append(wreck)) };
                        changes.Add(new GameEvent.WreckCreatedCase(new(wreck.Id, hex, target, type)));
                    }
                }
            }
        }
        var evaluation = new CombatEvaluation.CrtCase(preview.Attack, preview.Defense, preview.Band, result);
        var outcome = new AttackOutcome(recipient, RecipientRole.DeclaredTarget, Option<DirectEvaluation>.Some(new(groupId, evaluation)),
            Seq<Consequence>.Empty, new(effects));
        var units = data.Units.Select(unit =>
        {
            if (unit.Id == target) return victim;
            if (!weaponsByActor.Contains(unit.Id)) return unit;
            return unit with { WeaponUse = new(unit.WeaponUse.Select(use =>
                weaponsByActor[unit.Id].Contains(use.AbilityId)
                    ? use with { UsesConsumed = checked(use.UsesConsumed + 1), LastTarget = Option<TargetRef>.Some(recipient) }
                    : use)) };
        });
        var work = new BoundaryWork(state, boundary: null);
        work.Set(data with { BoundaryComplete = false, Counters = counters,
            Units = new(units) });
        work.Events.Add(new GameEvent.AttackResolvedCase(new(attackId, contributions, recipient, new([group]), new([outcome]))));
        work.Events.AddRange(changes);
        work.Triggers();
        work.Goal();
        var next = work.State.With(work.State.Data with { BoundaryComplete = true }, checked(state.Version + 1));
        StateIntegrity.Ensure(next);
        return new ApplyResult.AppliedCase(new(next, new(work.Events)));
    }
}
