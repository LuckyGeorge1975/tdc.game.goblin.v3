using Goblin.Contracts;
using Goblin.Rules.Randomness;

namespace Goblin.Rules.State;

internal sealed class InvalidStateException(string path) : Exception(path);

/// <summary>Closed structural and domain consistency checks, not a reconstruction of past legal actions.</summary>
internal static class StateIntegrity
{
    private static void Need(bool condition, string path) { if (!condition) throw new InvalidStateException(path); }
    internal static void Ensure(RulesState state, bool allowUnsettled = false)
    {
        Need(allowUnsettled || state.Data.BoundaryComplete, "boundaryComplete");
        var d = state.Data; var start = state.Start; var mission = start.Mission; var stamp = state.Stamp;
        var definitions = start.UnitDefinitions.ToDictionary(t => t.Id); var terrain = start.Terrain.ToDictionary(t => t.Id);
        var units = d.Units.ToDictionary(u => u.Id); var cells = d.Cells.ToDictionary(c => c.Hex); var activations = d.Activations.ToDictionary(a => a.SeatId);
        Need(d.Activations.Count == 2 && activations.Keys.ToHashSet().SetEquals(mission.Seats.Select(s => s.Id)), "activations");
        Need(activations.ContainsKey(stamp.ActiveSeat) && stamp.Round > 0 && stamp.Activation > 0 && activations[stamp.ActiveSeat].Number == stamp.Activation, "turn");
        foreach (var a in d.Activations) Need(a.Number <= stamp.Round, "activations.number");
        var first = mission.StartingSeat; var second = mission.Seats.Single(s => s.Id != first).Id;
        Need(activations[first].Number == stamp.Round && activations[second].Number == (stamp.ActiveSeat == first ? stamp.Round - 1 : stamp.Round), "activations.order");
        Need(d.CompletedRounds == stamp.Round - 1 || d.Turn is TurnState.FinishedCase && stamp.ActiveSeat == second && d.CompletedRounds == stamp.Round, "completedRounds");
        if (d.Turn is TurnState.FinishedCase finished)
        {
            var reason = finished.Outcome switch { MatchOutcome.WinnerCase w => w.Reason, MatchOutcome.DrawCase draw => draw.Reason, _ => throw new InvalidStateException("turn.outcome") };
            Need(state.Binding.Rules.TryGetValue(reason.Id, out var known) && reason == known, "turn.outcome.reason");
            if (finished.Outcome is MatchOutcome.WinnerCase winner)
            {
                Need(activations.ContainsKey(winner.SeatId), "turn.outcome.seatId");
                var goalId = mission.Goal switch { GoalDefinition.CoreCase c => c.Id, GoalDefinition.CoreAndDefendersCase c => c.Id, GoalDefinition.EliminationCase c => c.Id, _ => throw new InvalidStateException("goal") };
                Need(winner.GoalId is Option<GoalId>.NoneCase || winner.GoalId is Option<GoalId>.SomeCase g && g.Value == goalId, "turn.outcome.goalId");
            }
        }
        Need(cells.Count == mission.Cells.Count && cells.Keys.ToHashSet().SetEquals(mission.Cells.Select(c => c.Hex)), "cells");
        foreach (var c in d.Cells) Need(terrain.ContainsKey(c.TerrainId) && c.Road == mission.Cells.Single(m => m.Hex == c.Hex).Road, "cells.terrainId");
        Need(d.Limit is Option<MissionTurnLimit>.NoneCase || d.Limit == mission.TurnLimit, "limit");
        if (d.Limit is Option<MissionTurnLimit>.SomeCase limit) Need(limit.Value.MaximumRounds > 0 && d.CompletedRounds <= limit.Value.MaximumRounds && (d.Turn is TurnState.FinishedCase || d.CompletedRounds < limit.Value.MaximumRounds), "limit");
        Need(Pcg32.Restore(d.Rng, d.StreamId) is RngCreation.Ready, "rng");
        Need(d.Counters.LogicalRolls <= d.Counters.RawDraws, "counters");
        Need(d.Triggers.Select(t => t.Id).SequenceEqual(mission.Triggers.Select(t => t.Id)), "triggers");
        Need(d.Waves.Select(w => w.Id).SequenceEqual(mission.Waves.Select(w => w.Id)), "waves");
        var planned = mission.InitialUnits.Concat(mission.Waves.SelectMany(w => w.Units.Select(u => u.Unit))).ToDictionary(u => u.Id);
        var expected = mission.InitialUnits.Select(u => u.Id).ToHashSet();
        foreach (var w in d.Waves)
        {
            var definition = mission.Waves.Single(x => x.Id == w.Id);
            Need(w.Attempts <= 3 && w.Attempts <= state.Activation(definition.Owner) && (definition.Release is not WaveRelease.AutomaticCase || w.Released), "waves");
            if (w.Status == WaveStatus.Pending)
            {
                Need(w.Attempts < 3, "waves.attempts");
                if (!w.Released) Need(w.Attempts == 0 && w.NextAttempt is Option<ActivationRef>.NoneCase, "waves.release");
                else Need(w.NextAttempt is Option<ActivationRef>.SomeCase next && next.Value.SeatId == definition.Owner && next.Value.Number >= definition.Earliest.Number && (!d.BoundaryComplete && w.Attempts == 0 || next.Value.Number > state.Activation(definition.Owner)), "waves.nextAttempt");
            }
            else
            {
                Need(w.Released && w.Attempts >= 1 && w.NextAttempt is Option<ActivationRef>.NoneCase, "waves.terminal");
                Need(w.Status != WaveStatus.Discarded || w.Attempts == 3, "waves.discarded");
                if (w.Status == WaveStatus.Entered) expected.UnionWith(definition.Units.Select(u => u.Unit.Id));
            }
        }
        Need(units.Keys.ToHashSet().SetEquals(expected), "units.membership");
        foreach (var u in d.Units)
        {
            Need(planned.TryGetValue(u.Id, out var initial) && u.TypeId == initial.TypeId && u.Owner == initial.Owner, "units.identity");
            var type = definitions[u.TypeId]; var epoch = Math.Max(1, state.Activation(u.Owner));
            void Activation(ActivationRef a, bool future = false) => Need(a.SeatId == u.Owner && a.Number > 0 && (future || a.Number == epoch), "units.activation");
            void Past(PastActivation past) { if (past is PastActivation.AtCase a) Need(a.Activation.SeatId == u.Owner && a.Activation.Number > 0 && a.Activation.Number <= state.Activation(u.Owner), "units.pastActivation"); }
            void Ready(Readiness readiness) { if (readiness is Readiness.FromCase from) Activation(from.Activation, true); }
            Need(u.Material <= (type.Engineering is Option<EngineeringDefinition>.SomeCase e ? e.Value.Material.Maximum : 0), "units.material");
            Past(u.EngineeringUse.LastAction); Past(u.TransportTiming.LastEmbark); Past(u.TransportTiming.LastDisembark); Ready(u.TransportTiming.PassengerFireReadiness);
            Activation(u.CarrierUse.Activation); Need((state.Activation(u.Owner) > 0 || u.CarrierUse.DroneTransfersConsumed == 0) && u.CarrierUse.DroneTransfersConsumed <= 1 && (type.CargoPolicy is Option<CargoDefinition>.SomeCase || u.CarrierUse.DroneTransfersConsumed == 0), "units.carrierUse");
            if (u.Location is UnitLocation.MapCellCase map) Need(cells.ContainsKey(map.Hex), "units.location");
            switch (type.Damage, u.Condition)
            {
                case (DamageDefinition.SquadsCase, UnitCondition.SquadsCase c): Need(c.Current <= ((Option<uint>.SomeCase)initial!.Squads).Value, "units.squads"); break;
                case (DamageDefinition.FixedInfantryCase def, UnitCondition.FixedInfantryCase c): Need(c.Stages <= def.InitialStages, "units.stages"); break;
                case (DamageDefinition.DisablingCase, UnitCondition.DisablingCase c):
                    Need((c.Status == UnitActivity.Disabled) == (c.Recovery is Option<RecoveryState>.SomeCase), "units.recovery");
                    if (c.Recovery is Option<RecoveryState>.SomeCase recovery)
                    {
                        var due = recovery.Value switch { RecoveryState.CombatCase x => x.ReadyFrom, RecoveryState.OwnRamCase x => x.ReadyFrom, RecoveryState.TerrainCase x => x.NextCheck, _ => throw new InvalidStateException("units.recovery") };
                        Activation(due, true); Need(due.Number > state.Activation(u.Owner), "units.recovery.due");
                    }
                    break;
                case (DamageDefinition.SystemCase def, UnitCondition.SystemCase c):
                    var sys = start.Systems.Single(s => s.Id == def.SystemTypeId); Need(c.Treads <= sys.InitialTreads, "units.treads");
                    var modules = c.Modules.ToDictionary(StateProjection.Id); Need(modules.Keys.ToHashSet().SetEquals(sys.Components.Select(ComponentId)), "units.modules");
                    foreach (var component in sys.Components)
                    {
                        var module = modules[ComponentId(component)];
                        switch (component, module)
                        {
                            case (ComponentDefinition.WeaponCase w, ComponentState.WeaponCase m):
                                Ready(m.Readiness); var weapon = start.Weapons.Single(x => x.Id == w.Slot.WeaponTypeId);
                                Need(m.Life != ModuleLife.Spent || weapon.Supply is FireSupply.MissionLimitedCase, "units.modules.life"); break;
                            case (ComponentDefinition.ToolCase, ComponentState.ToolCase m): Ready(m.Readiness); break;
                            case (ComponentDefinition.BayCase, ComponentState.BayCase m): Ready(m.Readiness); break;
                            default: throw new InvalidStateException("units.modules.kind");
                        }
                    }
                    if (c.EnvironmentLoss is Option<EnvironmentLoss>.SomeCase { Value: EnvironmentLoss.BridgeCollapseCase loss }) Need(cells.ContainsKey(loss.Hex), "units.environmentLoss");
                    break;
                default: throw new InvalidStateException("units.condition");
            }
            var weapons = u.WeaponUse.ToDictionary(w => w.AbilityId); Need(weapons.Count == type.Weapons.Count && weapons.Keys.ToHashSet().SetEquals(type.Weapons.Select(a => a.Id)), "units.weaponUse");
            foreach (var a in type.Weapons)
            {
                var w = start.Weapons.Single(x => x.Id == a.WeaponTypeId); var use = weapons[a.Id]; Activation(use.Activation);
                Need(use.UsesConsumed <= w.UsesPerActivation && (state.Activation(u.Owner) > 0 || use.UsesConsumed == 0), "units.usesConsumed");
                Need((w.Supply, use.Ammunition) switch { (FireSupply.MissionUnlimitedCase, AmmunitionState.MissionUnlimitedCase) => true, (FireSupply.MissionLimitedCase cap, AmmunitionState.MissionRemainingCase ammo) => ammo.Count <= cap.Initial, _ => false }, "units.ammunition");
                if (u.Condition is UnitCondition.SystemCase sc && type.Damage is DamageDefinition.SystemCase sd)
                {
                    var slot = start.Systems.Single(s => s.Id == sd.SystemTypeId).Components.OfType<ComponentDefinition.WeaponCase>().Single(c => c.Slot.AbilityId == a.Id).Slot;
                    var module = (ComponentState.WeaponCase)sc.Modules.Single(m => StateProjection.Id(m) == slot.Id);
                    if (module.Life == ModuleLife.Spent) Need(use.Ammunition is AmmunitionState.MissionRemainingCase { Count: 0 }, "units.spent");
                    if (module.Life == ModuleLife.Intact) Need(use.Ammunition is not AmmunitionState.MissionRemainingCase { Count: 0 }, "units.intactAmmo");
                }
                if (use.LastTarget is Option<TargetRef>.SomeCase target) Target(target.Value, units, start, cells);
            }
            var moves = u.MovementUse.ToDictionary(m => m.Stage); Need(moves.Keys.ToHashSet().SetEquals(type.GevEligible ? new[] { MovementStage.Movement, MovementStage.Gev } : [MovementStage.Movement]), "units.movementUse");
            foreach (var move in u.MovementUse)
            {
                Activation(move.Activation); var max = move.Stage == MovementStage.Gev ? ((MovementBudget.TwoPhasesCase)type.Movement).Gev : type.Movement switch
                {
                    MovementBudget.NoMoveCase => 0,
                    MovementBudget.OnePhaseCase o => o.Movement,
                    MovementBudget.TwoPhasesCase t => t.Movement,
                    MovementBudget.ByTreadsCase t => t.Bands.Max(b => b.Movement),
                    _ => 0u
                };
                Need((state.Activation(u.Owner) > 0 || move.ActionsConsumed == 0) && move.ActionsConsumed <= 1 && move.CostSpent <= max && (move.CostSpent == 0 || move.ActionsConsumed == 1), "units.movementUse.cost");
            }
        }
        CargoAndOccupancy(state, units, cells, terrain);
        var sources = new HashSet<UnitId>();
        foreach (var w in d.Wrecks) { Need(sources.Add(w.SourceUnitId), "wrecks.source"); Remnant(w.Hex, w.SourceUnitId, w.SourceType, UnitCategory.Vehicle, state, units, cells, terrain); }
        foreach (var ruin in d.Ruins) { Need(sources.Add(ruin.SourceUnitId), "ruins.source"); Remnant(ruin.Hex, ruin.SourceUnitId, ruin.SourceType, UnitCategory.Building, state, units, cells, terrain); }
        Need(d.Wrecks.Select(w => w.Id).Distinct().Count() == d.Wrecks.Count && d.Ruins.Select(w => w.Id).Distinct().Count() == d.Ruins.Count, "remnants.id");
    }
    private static ComponentId ComponentId(ComponentDefinition c) => c switch { ComponentDefinition.WeaponCase w => w.Slot.Id, ComponentDefinition.ToolCase t => t.Slot.Id, ComponentDefinition.BayCase b => b.Slot.Id, _ => throw new InvalidStateException("modules") };
    private static void Target(TargetRef target, Dictionary<UnitId, RuleUnit> units, StartSnapshot start, Dictionary<Hex, TerrainCell> cells)
    {
        if (target is TargetRef.HexCase hex) { Need(cells.ContainsKey(hex.Hex), "lastTarget.hex"); return; }
        var id = target switch { TargetRef.UnitCase u => u.UnitId, TargetRef.ComponentCase c => c.UnitId, TargetRef.TreadsCase t => t.UnitId, _ => throw new InvalidStateException("lastTarget") };
        Need(units.TryGetValue(id, out var unit), "lastTarget.unit");
        if (target is TargetRef.ComponentCase or TargetRef.TreadsCase)
        {
            Need(start.UnitDefinitions.Single(t => t.Id == unit!.TypeId).Damage is DamageDefinition.SystemCase, "lastTarget.system");
            if (target is TargetRef.ComponentCase component) Need(unit!.Condition is UnitCondition.SystemCase s && s.Modules.Any(m => StateProjection.Id(m) == component.ComponentId), "lastTarget.component");
        }
    }
    private static void Remnant(Hex hex, UnitId id, UnitTypeId type, UnitCategory category, RulesState state, Dictionary<UnitId, RuleUnit> units, Dictionary<Hex, TerrainCell> cells, Dictionary<TerrainId, TerrainDefinition> terrain)
    {
        Need(cells.TryGetValue(hex, out var cell) && terrain[cell.TerrainId].Ground is not (GroundKind.Water or GroundKind.River), "remnant.hex");
        Need(units.TryGetValue(id, out var source) && source.TypeId == type && (category == UnitCategory.Vehicle ? state.Definition(source).Category is UnitCategory.Vehicle or UnitCategory.System : state.Definition(source).Category == category) && state.Activity(source) == UnitActivity.Destroyed && source.Location is UnitLocation.MapCellCase m && m.Hex == hex, "remnant.source");
    }
    private static void CargoAndOccupancy(RulesState state, Dictionary<UnitId, RuleUnit> units, Dictionary<Hex, TerrainCell> cells, Dictionary<TerrainId, TerrainDefinition> terrain)
    {
        foreach (var passenger in state.Data.Units.Where(u => u.Location is UnitLocation.CarriedByCase))
        {
            var carried = (UnitLocation.CarriedByCase)passenger.Location;
            Need(units.TryGetValue(carried.CarrierId, out var carrier) && carrier.Owner == passenger.Owner && carrier.Location is UnitLocation.MapCellCase, "cargo.carrier");
            var type = state.Definition(carrier!); Need(type.CargoPolicy is Option<CargoDefinition>.SomeCase, "cargo.policy"); var policy = ((Option<CargoDefinition>.SomeCase)type.CargoPolicy).Value;
            Need(policy.AllowedTypes.Contains(passenger.TypeId), "cargo.type");
            Need(state.Activity(passenger) == UnitActivity.Destroyed || state.Activity(carrier!) != UnitActivity.Destroyed, "cargo.liveCarrier");
            if (type.Category == UnitCategory.System)
            {
                Need(carried.Mount is MountRef.DroneBayCase && passenger.TypeId == state.Binding.DroneType, "cargo.mount");
                var bay = ((MountRef.DroneBayCase)carried.Mount).ComponentId;
                Need(carrier!.Condition is UnitCondition.SystemCase sc && sc.Modules.Any(m => m is ComponentState.BayCase b && b.Id == bay && (!b.Destroyed || state.Activity(passenger) == UnitActivity.Destroyed)), "cargo.bay");
            }
            else Need(carried.Mount is MountRef.OpenDeckCase, "cargo.mount");
        }
        foreach (var group in state.Data.Units.Where(u => u.Location is UnitLocation.CarriedByCase && state.Activity(u) != UnitActivity.Destroyed).GroupBy(u => ((UnitLocation.CarriedByCase)u.Location).CarrierId))
        {
            var carrier = units[group.Key]; var type = state.Definition(carrier); var policy = ((Option<CargoDefinition>.SomeCase)type.CargoPolicy).Value;
            if (type.Category == UnitCategory.System) Need(group.Count() <= policy.Capacity && group.Select(u => ((MountRef.DroneBayCase)((UnitLocation.CarriedByCase)u.Location).Mount).ComponentId).Distinct().Count() == group.Count(), "cargo.capacity");
            else
            {
                var drones = group.Count(u => u.TypeId == state.Binding.DroneType); var cost = group.Sum(u => u.TypeId == state.Binding.DroneType ? 3L : u.Condition is UnitCondition.SquadsCase s ? s.Current : 2L);
                Need(cost <= policy.Capacity && (drones == 0 || drones == 1 && group.Count() == 1), "cargo.capacity");
            }
        }
        var stacks = state.Data.EmergencyStacks.ToDictionary(s => s.Hex);
        foreach (var stack in stacks.Values)
        {
            Need(stack.Members.Count > 0 && stack.Members.Distinct().Count() == stack.Members.Count && units.TryGetValue(stack.CarrierId, out var carrier) && state.Activity(carrier) == UnitActivity.Destroyed && state.Definition(carrier).CargoPolicy is Option<CargoDefinition>.SomeCase && carrier.Location is UnitLocation.MapCellCase origin && origin.Hex == stack.Hex, "emergencyStack");
            var owner = units[stack.CarrierId].Owner;
            foreach (var id in stack.Members) Need(units.TryGetValue(id, out var survivor) && ((Option<CargoDefinition>.SomeCase)state.Definition(units[stack.CarrierId]).CargoPolicy).Value.AllowedTypes.Contains(survivor.TypeId) && survivor.Owner == owner && state.Definition(survivor).Category == UnitCategory.Infantry && state.Activity(survivor) != UnitActivity.Destroyed && survivor.Location is UnitLocation.MapCellCase m && m.Hex == stack.Hex, "emergencyStack.member");
        }
        var occupants = state.Data.Units.Where(u => u.Location is UnitLocation.MapCellCase && state.Activity(u) != UnitActivity.Destroyed);
        foreach (var unit in occupants)
        {
            var hex = ((UnitLocation.MapCellCase)unit.Location).Hex; var type = state.Definition(unit);
            Need(terrain[cells[hex].TerrainId].Ground is not (GroundKind.Water or GroundKind.River) || type.TerrainAccess is TerrainAccess.Amphibious or TerrainAccess.Skimmer, "units.water");
        }
        foreach (var group in occupants.GroupBy(u => ((UnitLocation.MapCellCase)u.Location).Hex))
            Need(group.Count() == 1 || stacks.TryGetValue(group.Key, out var stack) && stack.Members.ToHashSet().SetEquals(group.Select(u => u.Id)), "units.occupancy");
    }
}
