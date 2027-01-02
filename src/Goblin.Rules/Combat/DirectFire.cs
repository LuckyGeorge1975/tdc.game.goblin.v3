using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.Missions;
using Goblin.Rules.Movement;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;

namespace Goblin.Rules.Combat;

/// <summary>Direct and observed weapon contributions against one declared target.</summary>
internal static class DirectFire
{
    internal static AttackLegality Validate(RulesState state, SeatId seat, UnitId shooter, AbilityId ability, UnitId target,
        FireMethod? method = null) => Validate(state, seat, shooter, ability, new TargetRef.UnitCase(target), method);

    private static AttackLegality Validate(RulesState state, SeatId seat, UnitId shooter, AbilityId ability, TargetRef recipient,
        FireMethod? method, bool combined = false)
    {
        MoveRules.Stable(state);
        var target = TargetUnit(recipient);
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
        if (weapon.Delivery is not (WeaponDelivery.DirectFireCase or WeaponDelivery.SpotterFireCase) ||
            Value(weapon.Attack, actor.Condition) is not { } power ||
            destination.Category != UnitCategory.System && LiveCargo(state, target).Any())
            return No(RuleFailureCode.ProfileActionUnsupported);

        var treads = recipient is TargetRef.TreadsCase;
        uint baseDefense = 0;
        switch (recipient)
        {
            case TargetRef.UnitCase when destination.Defense is DefenseModel.ScalarCase armor
                && Value(armor.Value, victim.Condition) is { } scalar:
                baseDefense = scalar;
                break;
            case TargetRef.TreadsCase when victim.Condition is UnitCondition.SystemCase { Treads: > 0 }:
                if (state.Binding.TreadFire is null) return No(RuleFailureCode.ProfileActionUnsupported);
                break;
            case TargetRef.ComponentCase component when victim.Condition is UnitCondition.SystemCase system:
                var module = system.Modules.SingleOrDefault(m => StateProjection.Id(m) == component.ComponentId);
                var definition = state.Binding.Systems[((DamageDefinition.SystemCase)destination.Damage).SystemTypeId];
                switch (module)
                {
                    case ComponentState.WeaponCase { Life: ModuleLife.Intact }:
                        var weaponSlot = definition.Components.OfType<ComponentDefinition.WeaponCase>()
                            .Single(c => c.Slot.Id == component.ComponentId).Slot;
                        baseDefense = ((Option<uint>.SomeCase)state.Binding.Weapons[weaponSlot.WeaponTypeId].ComponentDefense).Value;
                        break;
                    case ComponentState.BayCase { Destroyed: false }:
                        baseDefense = definition.Components.OfType<ComponentDefinition.BayCase>()
                            .Single(c => c.Slot.Id == component.ComponentId).Slot.Defense;
                        break;
                    case ComponentState.ToolCase { Destroyed: false }:
                        baseDefense = definition.Components.OfType<ComponentDefinition.ToolCase>()
                            .Single(c => c.Slot.Id == component.ComponentId).Slot.Defense;
                        break;
                    default:
                        return No(RuleFailureCode.TargetUnavailable, new FailureDetails.TargetCase(recipient));
                }
                break;
            default:
                return No(RuleFailureCode.TargetUnavailable, new FailureDetails.TargetCase(recipient));
        }

        if (weapon.TargetPolicy.Id.Value == "fire.ap-target" && destination.Category != UnitCategory.Infantry)
            return No(RuleFailureCode.TargetUnavailable, new FailureDetails.TargetCase(recipient));
        if (combined && weapon.CombinationPolicy.Id.Value == "fire.no-combine")
            return No(RuleFailureCode.InvalidContributionSet);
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

        var use = actor.WeaponUse.Single(w => w.AbilityId == ability);
        if (power == 0 || use.UsesConsumed >= weapon.UsesPerActivation ||
            use.Ammunition is AmmunitionState.MissionRemainingCase { Count: 0 } ||
            actor.Condition is UnitCondition.SystemCase actorSystem &&
            !actorSystem.Modules.OfType<ComponentState.WeaponCase>().Any(w =>
                SystemSlot(state, actor, ability) == w.Id && w.Life == ModuleLife.Intact && state.Ready(actor.Owner, w.Readiness)))
            return No(RuleFailureCode.AbilityUnavailable, unavailable);
        // U07's two main guns may combine, but cannot attack the same normal target in successive commands.
        if (!treads && source.Id.Value == "U07" && weapon.TargetPolicy.Id.Value != "fire.ap-target"
            && actor.WeaponUse.Any(previous => previous.LastTarget is Option<TargetRef>.SomeCase last
            && last.Value == recipient && source.Weapons.Any(w => w.Id == previous.AbilityId && w.WeaponTypeId == slot.WeaponTypeId)))
            return No(RuleFailureCode.AbilityUnavailable, unavailable);
        var distance = HexCoordinates.Distance(from.Hex, to.Hex);
        if (distance > weapon.Range || (distance == 0 && weapon.Delivery is WeaponDelivery.SpotterFireCase))
            return No(RuleFailureCode.OutOfRange, new FailureDetails.TargetCase(recipient));

        if (!SightRules.IsClear(state, sightOrigin, to.Hex))
            return No(RuleFailureCode.LineOfSightBlocked, new FailureDetails.TargetCase(recipient));
        if (treads) return Legal(recipient, new PreviewEvaluation.TreadsCase(power, state.Binding.TreadFire!));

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
        return Legal(recipient, CombatTable.Preview(power, defense));
    }

    private static ComponentId SystemSlot(RulesState state, RuleUnit actor, AbilityId ability) =>
        state.Binding.Systems[((DamageDefinition.SystemCase)state.Definition(actor).Damage).SystemTypeId].Components
            .OfType<ComponentDefinition.WeaponCase>().Single(c => c.Slot.AbilityId == ability).Slot.Id;

    private static UnitId TargetUnit(TargetRef target) => target switch
    {
        TargetRef.UnitCase unit => unit.UnitId,
        TargetRef.ComponentCase component => component.UnitId,
        TargetRef.TreadsCase treads => treads.UnitId,
        _ => throw new ArgumentOutOfRangeException(nameof(target)),
    };

    private static AttackLegality Legal(TargetRef target, PreviewEvaluation preview) => new AttackLegality.LegalCase(
        new(new([new(new Fact<TargetRef>.KnownCase(target), new Fact<PreviewEvaluation>.KnownCase(preview))])));

    private static uint? Value(Magnitude magnitude, UnitCondition condition) => magnitude switch
    {
        Magnitude.ConstantCase constant => constant.Value,
        Magnitude.CurrentSquadsCase when condition is UnitCondition.SquadsCase squads => squads.Current,
        _ => null,
    };

    private static TerrainDefinition Terrain(RulesState state, Hex hex) =>
        state.Binding.Terrain[state.Data.Cells.Single(c => c.Hex == hex).TerrainId];

    private static IEnumerable<RuleUnit> LiveCargo(RulesState state, UnitId carrier) =>
        state.Data.Units.Where(u => u.Location is UnitLocation.CarriedByCase cargo &&
            cargo.CarrierId == carrier && state.Activity(u) != UnitActivity.Destroyed);

    private static AttackPreview WithForgeCargo(RulesState state, TargetRef target, AttackPreview preview, ulong attack)
    {
        if (target is TargetRef.UnitCase) return preview;
        var cargo = LiveCargo(state, TargetUnit(target)).ToArray();
        if (cargo.Length == 0) return preview;
        var carrier = state.Data.Units.Single(u => u.Id == TargetUnit(target));
        var hex = ((UnitLocation.MapCellCase)carrier.Location).Hex;
        var terrain = Terrain(state, hex);
        var covered = terrain.Ground == GroundKind.Urban || state.Data.Ruins.Any(r => r.Hex == hex);
        var passengers = cargo.Select(drone =>
        {
            var armor = ((DefenseModel.ScalarCase)state.Definition(drone).Defense).Value;
            var defense = Value(armor, drone.Condition)!.Value;
            if (covered) defense = Math.Max(1u, checked(defense * 2));
            return new AttackPreviewTarget(new Fact<TargetRef>.KnownCase(new TargetRef.UnitCase(drone.Id)),
                new Fact<PreviewEvaluation>.KnownCase(CombatTable.Preview(attack, defense)));
        });
        return preview with { Targets = new(preview.Targets.Concat(passengers)) };
    }

    internal static ApplyResult Apply(RulesState state, SeatId seat, UnitId shooter, AbilityId ability, UnitId target)
    {
        var check = Validate(state, seat, shooter, ability, target);
        if (check is AttackLegality.IllegalCase denied) return new ApplyResult.RejectedCase(denied.Rejection);
        return Resolve(state, new([new(shooter, ability, new FireMethod.DirectCase())]), new TargetRef.UnitCase(target),
            ((AttackLegality.LegalCase)check).Preview);
    }

    internal static AttackLegality Validate(RulesState state, SeatId seat, Seq<Contribution> contributions, TargetRef target)
    {
        if (target is TargetRef.TreadsCase treads && contributions.Count > 1)
            return RejectCombinedTreads(state, seat, contributions, treads);

        ulong attack = 0;
        uint defense = 0;
        Rejection? failure = null;
        foreach (var contribution in contributions)
        {
            var check = Validate(state, seat, contribution.UnitId, contribution.AbilityId, target, contribution.Method,
                combined: contributions.Count > 1);
            if (check is AttackLegality.IllegalCase denied)
            {
                if (failure is null || Priority(denied.Rejection.Code) < Priority(failure.Code))
                    failure = denied.Rejection;
                continue;
            }
            var preview = Evaluation(((AttackLegality.LegalCase)check).Preview);
            if (preview is PreviewEvaluation.TreadsCase tread)
                return new AttackLegality.LegalCase(WithForgeCargo(state, target,
                    ((AttackLegality.LegalCase)check).Preview, tread.Attack));
            var crt = (PreviewEvaluation.CrtCase)preview;
            attack = checked(attack + crt.Attack);
            defense = crt.Defense;
        }

        if (failure is not null) return new AttackLegality.IllegalCase(failure);
        var legal = (AttackLegality.LegalCase)Legal(target, CombatTable.Preview(attack, defense));
        return new AttackLegality.LegalCase(WithForgeCargo(state, target, legal.Preview, attack));
    }

    private static AttackLegality RejectCombinedTreads(RulesState state, SeatId seat, Seq<Contribution> contributions,
        TargetRef.TreadsCase target)
    {
        AttackLegality No(RuleFailureCode code, FailureDetails details) =>
            new AttackLegality.IllegalCase(new(code, Option<RuleRef>.None, details));
        var actors = contributions.Select(shot => (Shot: shot, Unit: state.Data.Units.SingleOrDefault(u => u.Id == shot.UnitId))).ToArray();
        foreach (var (shot, actor) in actors)
            if (actor is null || actor.Owner != seat || state.Activity(actor) != UnitActivity.Active ||
                actor.Location is not UnitLocation.MapCellCase)
                return No(RuleFailureCode.ActorUnavailable, new FailureDetails.ActorCase(shot.UnitId));

        var victim = state.Data.Units.SingleOrDefault(u => u.Id == target.UnitId);
        if (victim is null || victim.Owner == seat || victim.Condition is not UnitCondition.SystemCase { Treads: > 0 } ||
            state.Activity(victim) == UnitActivity.Destroyed || victim.Location is not UnitLocation.MapCellCase)
            return No(RuleFailureCode.TargetUnavailable, new FailureDetails.TargetCase(target));

        foreach (var (shot, actor) in actors)
            if (!state.Definition(actor!).Weapons.Any(w => w.Id == shot.AbilityId))
                return No(RuleFailureCode.AbilityUnavailable, new FailureDetails.AbilityCase(shot.UnitId, shot.AbilityId));

        return No(RuleFailureCode.InvalidContributionSet, new FailureDetails.NoneCase());
    }

    private static int Priority(RuleFailureCode code) => code switch
    {
        RuleFailureCode.MatchEnded => 1,
        RuleFailureCode.InactiveSeat => 3,
        RuleFailureCode.WrongPhase => 4,
        RuleFailureCode.ProfileActionUnsupported => 5,
        RuleFailureCode.InvalidContributionSet => 6,
        RuleFailureCode.ActorUnavailable => 7,
        RuleFailureCode.TargetUnavailable => 8,
        RuleFailureCode.AbilityUnavailable => 12,
        RuleFailureCode.OutOfRange => 16,
        RuleFailureCode.LineOfSightBlocked => 17,
        _ => throw new ArgumentOutOfRangeException(nameof(code)),
    };

    private static PreviewEvaluation Evaluation(AttackPreview preview) =>
        ((Fact<PreviewEvaluation>.KnownCase)preview.Targets[0].Evaluation).Value;

    internal static ApplyResult Resolve(RulesState state, Seq<Contribution> contributions, TargetRef recipient, AttackPreview attackPreview)
    {
        var preview = Evaluation(attackPreview);
        var target = TargetUnit(recipient);
        var data = state.Data;
        var counters = data.Counters with { Attack = checked(data.Counters.Attack + 1) };
        var attackId = new AttackId(FormattableString.Invariant($"attack:{counters.Attack}"));
        var groupId = new IdText("direct");
        var groups = new List<ResolutionGroup>();
        var cargoPreviews = attackPreview.Targets.Skip(1).ToArray();
        uint face = 0;
        IdText rolled = groupId;
        if (preview is PreviewEvaluation.CrtCase { Automatic: Option<AutomaticReason>.SomeCase reason })
        {
            groups.Add(new ResolutionGroup.AutomaticCase(groupId, reason.Value));
            rolled = new IdText("cargo-roll");
        }
        if (groups.Count == 0 || cargoPreviews.Any(entry =>
            ((Fact<PreviewEvaluation>.KnownCase)entry.Evaluation).Value is PreviewEvaluation.CrtCase { Automatic: Option<AutomaticReason>.NoneCase }))
        {
            var rng = ((RngCreation.Ready)Pcg32.Restore(data.Rng, data.StreamId)).Generator;
            var draw = DieRoller.Roll(rng);
            data = data with { Rng = draw.Next.Capture() };
            counters = counters with { LogicalRolls = checked(counters.LogicalRolls + 1),
                RawDraws = checked(counters.RawDraws + draw.RawDraws) };
            groups.Add(new ResolutionGroup.RolledCase(rolled, draw.Face));
            face = draw.Face;
        }

        var victim = data.Units.Single(u => u.Id == target);
        var weaponsByActor = contributions.ToLookup(c => c.UnitId, c => c.AbilityId);
        var effects = new List<EffectId>();
        var changes = new List<GameEvent>();
        EffectId Effect(List<EffectId>? destination = null)
        {
            counters = counters with { Effect = checked(counters.Effect + 1) };
            var id = new EffectId(FormattableString.Invariant($"effect:{counters.Effect}"));
            (destination ?? effects).Add(id);
            return id;
        }

        var cause = new EffectCause.DirectAttackCase(attackId);
        CombatEvaluation evaluation;
        if (preview is PreviewEvaluation.TreadsCase tread)
        {
            var system = (UnitCondition.SystemCase)victim.Condition;
            var loss = face >= 5 ? (uint)Math.Min(tread.Attack, system.Treads) : 0;
            victim = victim with { Condition = system with { Treads = system.Treads - loss } };
            if (loss > 0) changes.Add(new GameEvent.TreadsLostCase(Effect(), target, system.Treads, system.Treads - loss, cause));
            evaluation = new CombatEvaluation.TreadsCase(tread.Rule, tread.Attack, face >= 5, loss);
        }
        else
        {
            var crt = (PreviewEvaluation.CrtCase)preview;
            var result = Result(crt, face);
            evaluation = new CombatEvaluation.CrtCase(crt.Attack, crt.Defense, crt.Band, result);
            if (recipient is TargetRef.ComponentCase component)
            {
                if (result == CrtResult.X)
                {
                    var system = (UnitCondition.SystemCase)victim.Condition;
                    var destroyed = Effect();
                    var modules = system.Modules.Select(m =>
                    {
                        if (StateProjection.Id(m) != component.ComponentId) return m;
                        if (m is ComponentState.WeaponCase weapon)
                        {
                            changes.Add(new GameEvent.WeaponDestroyedCase(destroyed, target, component.ComponentId, cause));
                            return weapon with { Life = ModuleLife.Destroyed };
                        }
                        if (m is ComponentState.ToolCase tool)
                        {
                            changes.Add(new GameEvent.ToolDestroyedCase(destroyed, target, component.ComponentId, cause));
                            return tool with { Destroyed = true };
                        }
                        changes.Add(new GameEvent.BayDestroyedCase(destroyed, target, component.ComponentId, cause));
                        return ((ComponentState.BayCase)m) with { Destroyed = true };
                    });
                    victim = victim with { Condition = system with { Modules = new(modules) } };
                }
            }
            else if (result != CrtResult.NE)
            {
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
        }
        var cargoStates = new Dictionary<UnitId, RuleUnit>();
        var cargoOutcomes = new List<AttackOutcome>();
        foreach (var entry in cargoPreviews)
        {
            var passengerTarget = ((Fact<TargetRef>.KnownCase)entry.Target).Value;
            var passenger = data.Units.Single(u => u.Id == TargetUnit(passengerTarget));
            var crt = (PreviewEvaluation.CrtCase)((Fact<PreviewEvaluation>.KnownCase)entry.Evaluation).Value;
            var result = Result(crt, face);
            var passengerGroup = rolled;
            if (crt.Automatic is Option<AutomaticReason>.SomeCase automatic)
            {
                var existing = groups.OfType<ResolutionGroup.AutomaticCase>().FirstOrDefault(g => g.Reason == automatic.Value);
                passengerGroup = existing?.Id ?? new IdText(FormattableString.Invariant($"cargo-auto:{groups.Count}"));
                if (existing is null) groups.Add(new ResolutionGroup.AutomaticCase(passengerGroup, automatic.Value));
            }
            var passengerEffects = new List<EffectId>();
            if (result == CrtResult.X || result == CrtResult.D && state.Activity(passenger) == UnitActivity.Disabled)
            {
                passenger = DestroyDrone(passenger);
                changes.Add(new GameEvent.UnitDestroyedCase(Effect(passengerEffects), passenger.Id, cause));
            }
            else if (result == CrtResult.D)
            {
                var recovery = new RecoveryState.CombatCase(new(passenger.Owner, checked(state.Activation(passenger.Owner) + 2)));
                passenger = passenger with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(recovery)) };
                changes.Add(new GameEvent.UnitDisabledCase(Effect(passengerEffects), passenger.Id, recovery, cause));
            }
            cargoStates.Add(passenger.Id, passenger);
            var passengerResult = new CombatEvaluation.CrtCase(crt.Attack, crt.Defense, crt.Band, result);
            cargoOutcomes.Add(new(passengerTarget, RecipientRole.Passenger, Option<DirectEvaluation>.Some(new(passengerGroup, passengerResult)),
                Seq<Consequence>.Empty, new(passengerEffects)));
        }

        var platformLost = victim.Condition is UnitCondition.SystemCase && state.Activity(victim) == UnitActivity.Destroyed;
        if (platformLost) AddSystemLoss(victim, Effect());
        for (var index = 0; index < cargoOutcomes.Count; index++)
        {
            var cargoOutcome = cargoOutcomes[index];
            var passenger = cargoStates[TargetUnit(cargoOutcome.Recipient)];
            if (state.Activity(passenger) == UnitActivity.Destroyed) continue;
            var mount = (MountRef.DroneBayCase)((UnitLocation.CarriedByCase)passenger.Location).Mount;
            var system = (UnitCondition.SystemCase)victim.Condition;
            var bayLost = system.Modules.OfType<ComponentState.BayCase>().Single(b => b.Id == mount.ComponentId).Destroyed;
            if (!platformLost && !bayLost) continue;
            var loss = platformLost ? (LossCause)new LossCause.CarrierLostCase(target) : new LossCause.BayLostCase(target, mount.ComponentId);
            var rule = ((Option<CargoDefinition>.SomeCase)state.Definition(victim).CargoPolicy).Value.LossRule;
            var finalEffects = cargoOutcome.FinalEffects.ToList();
            var effect = Effect(finalEffects);
            cargoStates[passenger.Id] = DestroyDrone(passenger);
            changes.Add(new GameEvent.UnitDestroyedCase(effect, passenger.Id, new EffectCause.ConsequentialCase(loss, rule)));
            cargoOutcomes[index] = cargoOutcome with { Consequences = new([new(rule, loss, new([effect]))]), FinalEffects = new(finalEffects) };
        }

        void AddSystemLoss(RuleUnit unit, EffectId effect)
        {
            changes.Add(new GameEvent.UnitDestroyedCase(effect, unit.Id, cause));
            var hex = ((UnitLocation.MapCellCase)unit.Location).Hex;
            if (Terrain(state, hex).Ground is not (GroundKind.Water or GroundKind.River))
            {
                counters = counters with { Wreck = checked(counters.Wreck + 1) };
                var wreck = new RuleWreck(new(FormattableString.Invariant($"wreck:{counters.Wreck}")), hex, unit.Id, unit.TypeId);
                data = data with { Wrecks = new(data.Wrecks.Append(wreck)) };
                changes.Add(new GameEvent.WreckCreatedCase(new(wreck.Id, hex, unit.Id, new Fact<UnitTypeId>.KnownCase(unit.TypeId))));
            }
        }
        var outcome = new AttackOutcome(recipient, RecipientRole.DeclaredTarget, Option<DirectEvaluation>.Some(new(groupId, evaluation)),
            Seq<Consequence>.Empty, new(effects));
        var units = new Seq<RuleUnit>(data.Units.Select(unit =>
        {
            if (unit.Id == target) return victim;
            if (cargoStates.TryGetValue(unit.Id, out var passenger)) return passenger;
            if (!weaponsByActor.Contains(unit.Id)) return unit;
            var after = Spend(state, unit, weaponsByActor[unit.Id], recipient);
            if (after.Condition is UnitCondition.SystemCase && state.Activity(after) == UnitActivity.Destroyed)
            {
                counters = counters with { Effect = checked(counters.Effect + 1) };
                AddSystemLoss(after, new EffectId(FormattableString.Invariant($"effect:{counters.Effect}")));
            }
            return after;
        }));
        var work = new BoundaryWork(state, boundary: null);
        work.Set(data with { BoundaryComplete = false, Counters = counters,
            Units = units });
        work.Events.Add(new GameEvent.AttackResolvedCase(new(attackId, contributions, recipient, new(groups), new(cargoOutcomes.Prepend(outcome)))));
        work.Events.AddRange(changes);
        work.Triggers();
        work.Goal();
        var next = work.State.With(work.State.Data with { BoundaryComplete = true }, checked(state.Version + 1));
        StateIntegrity.Ensure(next);
        return new ApplyResult.AppliedCase(new(next, new(work.Events)));
    }

    private static CrtResult Result(PreviewEvaluation.CrtCase preview, uint face) =>
        preview.Automatic is Option<AutomaticReason>.SomeCase automatic
            ? automatic.Value == AutomaticReason.BelowMinimumOdds ? CrtResult.NE : CrtResult.X
            : CombatTable.Roll(((Option<OddsBand>.SomeCase)preview.Band).Value, face);

    private static RuleUnit DestroyDrone(RuleUnit drone) => drone with
    {
        Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None),
    };

    private static RuleUnit Spend(RulesState state, RuleUnit unit, IEnumerable<AbilityId> abilities, TargetRef recipient)
    {
        var spent = new HashSet<ComponentId>();
        var rights = new Seq<WeaponUse>(unit.WeaponUse.Select(use =>
        {
            if (!abilities.Contains(use.AbilityId)) return use;
            var ammunition = use.Ammunition;
            if (ammunition is AmmunitionState.MissionRemainingCase remaining)
            {
                ammunition = remaining with { Count = remaining.Count - 1 };
                if (remaining.Count == 1 && unit.Condition is UnitCondition.SystemCase)
                    spent.Add(SystemSlot(state, unit, use.AbilityId));
            }
            return use with { UsesConsumed = checked(use.UsesConsumed + 1), LastTarget = Option<TargetRef>.Some(recipient),
                Ammunition = ammunition };
        }));
        return unit with { WeaponUse = rights, Condition = unit.Condition is UnitCondition.SystemCase system && spent.Count > 0
            ? system with { Modules = new(system.Modules.Select(m => m is ComponentState.WeaponCase w && spent.Contains(w.Id)
                ? w with { Life = ModuleLife.Spent } : m)) } : unit.Condition };
    }
}
