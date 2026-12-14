using System.Numerics;
using Goblin.Contracts;

namespace Goblin.Rules.Validation;

internal sealed partial class StartSnapshotValidator
{
    private sealed partial class Validation
    {
        private sealed record Entry(InitialUnit Unit, object[] Path, int Group, Seq<Hex> Candidates);

        internal void Mission()
        {
            var mission = start.Mission;
            Require(mission.Seats.Count == 2, ValidationCode.InvalidRoster, ["mission", "seats"]);
            Require(_seats.Contains(mission.StartingSeat), ValidationCode.UnknownDefinition, ["mission", "startingSeat"], mission.StartingSeat.Value);
            Require(mission.Cells.Count > 0, ValidationCode.InvalidMap, ["mission", "cells"]);
            for (var i = 0; i < mission.Cells.Count; i++)
                Require(_terrain.ContainsKey(mission.Cells[i].TerrainId), ValidationCode.UnknownDefinition, ["mission", "cells", i, "terrainId"], mission.Cells[i].TerrainId.Value);
            if (mission.TurnLimit is Option<MissionTurnLimit>.SomeCase limit)
                Require(limit.Value.MaximumRounds > 0, ValidationCode.InvalidValue, ["mission", "turnLimit", "value", "maximumRounds"]);

            var entries = new List<Entry>();
            for (var i = 0; i < mission.InitialUnits.Count; i++) entries.Add(new(mission.InitialUnits[i], ["mission", "initialUnits", i], 0, Seq<Hex>.Empty));
            for (var i = 0; i < mission.Waves.Count; i++)
            {
                var wave = mission.Waves[i]; object[] p = ["mission", "waves", i];
                Require(_seats.Contains(wave.Owner), ValidationCode.UnknownDefinition, At(p, "owner"), wave.Owner.Value);
                Require(wave.Earliest.SeatId == wave.Owner && wave.Earliest.Number > 0, ValidationCode.InvalidValue, At(p, "earliest"));
                Require(wave.Units.Count > 0, ValidationCode.InvalidRoster, At(p, "units"), wave.Id.Value);
                for (var j = 0; j < wave.Units.Count; j++)
                {
                    var planned = wave.Units[j]; object[] wp = At(p, "units", j);
                    Require(planned.Unit.Owner == wave.Owner, ValidationCode.InvalidRoster, At(wp, "unit", "owner"), planned.Unit.Id.Value);
                    entries.Add(new(planned.Unit, At(wp, "unit"), i + 1, planned.EntryCandidates));
                }
            }
            var byId = new Dictionary<UnitId, Entry>();
            var occupied = new HashSet<Hex>();
            foreach (var e in entries)
            {
                var u = e.Unit; var p = e.Path;
                if (!byId.TryAdd(u.Id, e)) Add(ValidationCode.DuplicateId, At(p, "id"), u.Id.Value);
                Require(_seats.Contains(u.Owner), ValidationCode.UnknownDefinition, At(p, "owner"), u.Owner.Value);
                if (!_units.TryGetValue(u.TypeId, out var type)) { Add(ValidationCode.UnknownDefinition, At(p, "typeId"), u.TypeId.Value); continue; }
                if (type.Damage is DamageDefinition.SquadsCase squads)
                    Require(u.Squads is Option<uint>.SomeCase count && count.Value >= 1 && count.Value <= squads.Maximum,
                        ValidationCode.InvalidValue, At(p, "squads"), u.Id.Value);
                else Require(u.Squads is Option<uint>.NoneCase, ValidationCode.InvalidValue, At(p, "squads"), u.Id.Value);

                switch (u.Placement)
                {
                    case InitialPlacement.MapCellCase placed:
                        Require(e.Group == 0, ValidationCode.InvalidRoster, At(p, "placement"), u.Id.Value);
                        Require(CanStand(type, placed.Hex), ValidationCode.InvalidMap, At(p, "placement", "hex"), u.Id.Value);
                        if (e.Group == 0) Require(occupied.Add(placed.Hex), ValidationCode.InvalidRoster, At(p, "placement", "hex"), u.Id.Value);
                        break;
                    case InitialPlacement.WaveEntryCase:
                        Require(e.Group != 0, ValidationCode.InvalidRoster, At(p, "placement"), u.Id.Value);
                        Require(e.Candidates.Count > 0, ValidationCode.InvalidRoster, WaveCandidatesPath(e), u.Id.Value);
                        for (var i = 0; i < e.Candidates.Count; i++)
                            Require(CanStand(type, e.Candidates[i]), ValidationCode.InvalidMap, At(WaveCandidatesPath(e), i), u.Id.Value);
                        break;
                    case InitialPlacement.CarriedByCase:
                        Require(e.Candidates.Count == 0, ValidationCode.InvalidRoster, WaveCandidatesPath(e), u.Id.Value);
                        break;
                }
            }
            Cargo(entries, byId);
            Objective(entries);
            Budgets(byId.Values);
            Triggers(byId.Keys.ToHashSet());
        }

        private static object[] WaveCandidatesPath(Entry entry) => entry.Group == 0
            ? At(entry.Path, "placement") : [.. entry.Path.Take(entry.Path.Length - 1), "entryCandidates"];

        private bool CanStand(UnitDefinition type, Hex hex)
        {
            if (!_cells.TryGetValue(hex, out var cell) || !_terrain.TryGetValue(cell.TerrainId, out var terrain)) return false;
            // NoMove is deliberately NOT a placement prohibition. Roads do not turn water into a bridge.
            return terrain.Ground is not (GroundKind.Water or GroundKind.River) || type.TerrainAccess is TerrainAccess.Amphibious or TerrainAccess.Skimmer;
        }

        private void Cargo(IEnumerable<Entry> entries, Dictionary<UnitId, Entry> byId)
        {
            var loads = new Dictionary<UnitId, List<Entry>>();
            foreach (var entry in entries)
            {
                if (entry.Unit.Placement is not InitialPlacement.CarriedByCase carried) continue;
                var id = entry.Unit.Id.Value; var p = At(entry.Path, "placement");
                if (!byId.TryGetValue(carried.CarrierId, out var parent)) { Add(ValidationCode.UnknownDefinition, At(p, "carrierId"), carried.CarrierId.Value); continue; }
                Require(parent.Group == entry.Group && parent.Unit.Owner == entry.Unit.Owner && parent.Unit.Id != entry.Unit.Id,
                    ValidationCode.InvalidRoster, At(p, "carrierId"), id);
                Require(parent.Unit.Placement is not InitialPlacement.CarriedByCase, ValidationCode.InvalidRoster, At(p, "carrierId"), id);
                if (!_units.TryGetValue(entry.Unit.TypeId, out var childType) || !_units.TryGetValue(parent.Unit.TypeId, out var carrierType)) continue;
                if (carrierType.CargoPolicy is not Option<CargoDefinition>.SomeCase policy)
                { Add(ValidationCode.InvalidRoster, At(p, "carrierId"), id); continue; }
                Require(policy.Value.AllowedTypes.Contains(entry.Unit.TypeId), ValidationCode.InvalidRoster, At(p, "carrierId"), id);
                if (!loads.TryGetValue(carried.CarrierId, out var load)) loads[carried.CarrierId] = load = [];
                load.Add(entry);
                if (carrierType.Category == UnitCategory.System)
                {
                    var bay = carried.Mount as MountRef.DroneBayCase;
                    var valid = bay is not null && entry.Unit.TypeId == known.DroneType &&
                        carrierType.Damage is DamageDefinition.SystemCase sd && _systems.TryGetValue(sd.SystemTypeId, out var system) &&
                        system.Components.OfType<ComponentDefinition.BayCase>().Any(b => b.Slot.Id == bay.ComponentId && b.Slot.CargoPolicyId == policy.Value.Id);
                    Require(valid, ValidationCode.InvalidRoster, At(p, "mount"), id);
                    if (bay is not null)
                        Require(load.Count(e => e.Unit.Placement is InitialPlacement.CarriedByCase { Mount: MountRef.DroneBayCase b } && b.ComponentId == bay.ComponentId) == 1,
                            ValidationCode.InvalidRoster, At(p, "mount", "componentId"), id);
                }
                else
                {
                    Require(carried.Mount is MountRef.OpenDeckCase && (childType.Category == UnitCategory.Infantry || entry.Unit.TypeId == known.DroneType),
                        ValidationCode.InvalidRoster, At(p, "mount"), id);
                }
            }
            foreach (var pair in loads)
            {
                var carrier = byId[pair.Key];
                if (!_units.TryGetValue(carrier.Unit.TypeId, out var carrierType) || carrierType.CargoPolicy is not Option<CargoDefinition>.SomeCase policy) continue;
                var load = pair.Value;
                if (carrierType.Category == UnitCategory.System)
                    Require((uint)load.Count <= policy.Value.Capacity, ValidationCode.InvalidRoster, At(carrier.Path, "placement"), carrier.Unit.Id.Value);
                else
                {
                    var points = BigInteger.Zero;
                    var drones = 0;
                    foreach (var passenger in load)
                    {
                        // DP-07: one U14 consumes exactly three U12 deck points; the exclusive-mix rule is independent.
                        if (passenger.Unit.TypeId == known.DroneType) { points += 3; drones++; }
                        else if (_units.TryGetValue(passenger.Unit.TypeId, out var type) && type.Damage is DamageDefinition.SquadsCase)
                        { if (passenger.Unit.Squads is Option<uint>.SomeCase squads) points += squads.Value; }
                        else points += 2; // selected fixed-strength infantry always consumes two points
                    }
                    Require(points <= policy.Value.Capacity && (drones == 0 || drones == 1 && load.Count == 1),
                        ValidationCode.InvalidRoster, At(carrier.Path, "placement"), carrier.Unit.Id.Value);
                }
            }
        }

        private void Objective(List<Entry> entries)
        {
            var mission = start.Mission;
            SeatId[] requireTroops;
            if (mission.Goal is GoalDefinition.EliminationCase elimination)
            {
                Require(elimination.Seats.Count == 2 && elimination.Seats.ToHashSet().SetEquals(_seats), ValidationCode.InvalidObjective, ["mission", "goal", "seats"]);
                requireTroops = mission.Seats.Select(s => s.Id).ToArray();
            }
            else
            {
                var (attacker, defender, coreId) = mission.Goal switch
                {
                    GoalDefinition.CoreCase core => (core.Attacker, core.Defender, core.CoreId),
                    GoalDefinition.CoreAndDefendersCase core => (core.Attacker, core.Defender, core.CoreId),
                    _ => throw new InvalidOperationException("The closed goal was structurally validated.")
                };
                Require(_seats.Contains(attacker) && _seats.Contains(defender) && attacker != defender, ValidationCode.InvalidObjective, ["mission", "goal"]);
                var attackerSeat = mission.Seats.FirstOrDefault(s => s.Id == attacker);
                var defenderSeat = mission.Seats.FirstOrDefault(s => s.Id == defender);
                if (attackerSeat is not null && defenderSeat is not null)
                    Require(attackerSeat.Role != defenderSeat.Role, ValidationCode.InvalidObjective, ["mission", "seats"]);
                var coreUnit = entries.FirstOrDefault(e => e.Unit.Id == coreId);
                Require(coreUnit is not null && coreUnit.Group == 0 && coreUnit.Unit.Owner == defender && coreUnit.Unit.TypeId == known.CoreType &&
                    coreUnit.Unit.Placement is InitialPlacement.MapCellCase, ValidationCode.InvalidObjective, ["mission", "goal", "coreId"], coreId.Value);
                requireTroops = [attacker];
            }
            foreach (var seat in requireTroops)
                Require(entries.Any(e => e.Group == 0 && e.Unit.Owner == seat && _units.TryGetValue(e.Unit.TypeId, out var type) && type.Category != UnitCategory.Building),
                    ValidationCode.InvalidRoster, ["mission", "initialUnits"], seat.Value);
        }

        private void Budgets(IEnumerable<Entry> entries)
        {
            var totals = new Dictionary<SeatId, BigInteger>();
            var incomplete = new HashSet<SeatId>();
            foreach (var entry in entries)
            {
                if (!_units.TryGetValue(entry.Unit.TypeId, out var type)) { incomplete.Add(entry.Unit.Owner); continue; }
                BigInteger cost;
                if (type.SetupCost is SetupCost.PerUnitCase unit) cost = unit.Points;
                else if (type.SetupCost is SetupCost.PerInitialSquadCase squad && entry.Unit.Squads is Option<uint>.SomeCase count) cost = (BigInteger)squad.Points * count.Value;
                else { incomplete.Add(entry.Unit.Owner); continue; }
                totals[entry.Unit.Owner] = totals.GetValueOrDefault(entry.Unit.Owner) + cost;
            }
            for (var i = 0; i < start.Mission.ForceBudgets.Count; i++)
            {
                var budget = start.Mission.ForceBudgets[i]; object[] p = ["mission", "forceBudgets", i];
                Require(_seats.Contains(budget.SeatId), ValidationCode.UnknownDefinition, At(p, "seatId"), budget.SeatId.Value);
                if (!incomplete.Contains(budget.SeatId))
                    Require(totals.GetValueOrDefault(budget.SeatId) <= budget.Maximum, ValidationCode.InvalidRoster, At(p, "maximum"), budget.SeatId.Value);
            }
        }

        private void Triggers(HashSet<UnitId> units)
        {
            var waves = start.Mission.Waves.Select(w => w.Id).ToHashSet();
            for (var i = 0; i < start.Mission.Triggers.Count; i++)
            {
                var trigger = start.Mission.Triggers[i]; object[] p = ["mission", "triggers", i];
                Ref(trigger.Rule, At(p, "rule"));
                Require(trigger.Conditions.Count > 0, ValidationCode.InvalidValue, At(p, "conditions"));
                Require(trigger.Actions.Count > 0, ValidationCode.InvalidValue, At(p, "actions"));
                for (var j = 0; j < trigger.Conditions.Count; j++)
                {
                    object[] c = At(p, "conditions", j);
                    switch (trigger.Conditions[j])
                    {
                        case TriggerCondition.AtActivationCase at:
                            Require(_seats.Contains(at.Activation.SeatId), ValidationCode.UnknownDefinition, At(c, "activation", "seatId"), at.Activation.SeatId.Value);
                            Require(at.Activation.Number > 0, ValidationCode.InvalidValue, At(c, "activation", "number")); break;
                        case TriggerCondition.UnitDestroyedCase unit:
                            Require(units.Contains(unit.UnitId), ValidationCode.UnknownDefinition, At(c, "unitId"), unit.UnitId.Value); break;
                        case TriggerCondition.WaveResolvedCase wave:
                            Require(waves.Contains(wave.WaveId), ValidationCode.UnknownDefinition, At(c, "waveId"), wave.WaveId.Value); break;
                    }
                }
                for (var j = 0; j < trigger.Actions.Count; j++)
                {
                    object[] a = At(p, "actions", j);
                    if (trigger.Actions[j] is TriggerAction.ActivateWaveCase wave)
                        Require(waves.Contains(wave.WaveId), ValidationCode.UnknownDefinition, At(a, "waveId"), wave.WaveId.Value);
                    if (trigger.Actions[j] is TriggerAction.ChangeTerrainCase terrain)
                    {
                        Require(_cells.ContainsKey(terrain.Hex), ValidationCode.InvalidMap, At(a, "hex"));
                        var target = terrain.Transition == MissionTerrainTransition.BridgeToRiver ? GroundKind.River :
                            terrain.Transition == MissionTerrainTransition.OpenToRubble ? GroundKind.Rubble : GroundKind.Open;
                        Require(_terrain.Values.Any(t => t.Ground == target), ValidationCode.UnknownDefinition, At(a, "transition"));
                    }
                }
            }
        }
    }
}
