using Goblin.Contracts;

namespace Goblin.Content;

/// <summary>
/// Identifier and reference integrity inside one snapshot, plus the data minima the baseline assigns explicitly to
/// Content.Load as well: EntryCost.value >= 1 (CT-69), the minimum initial roster (C1-START, CT-90) and the
/// WeaponSlot/AbilityId binding (CT-38/52). Deliberately not here: placement legality, cargo/budget rules, objective
/// legality, rule catalogue binding and engine admission. Those stay with Rules.ValidateStart.
/// Everything is call-local and works on immutable input.
/// </summary>
internal static class ReferenceChecks
{
    internal static void Run(StartSnapshot s, IssueList issues)
    {
        var units = s.UnitDefinitions.Select(d => d.Id).ToHashSet();
        var weapons = s.Weapons.Select(d => d.Id).ToHashSet();
        var systems = s.Systems.ToDictionary(d => d.Id);
        var terrain = s.Terrain.Select(d => d.Id).ToHashSet();
        var cargoPolicies = s.UnitDefinitions.Select(u => u.CargoPolicy).OfType<Option<CargoDefinition>.SomeCase>().Select(c => c.Value.Id).ToHashSet();
        var seats = s.Mission.Seats.Select(x => x.Id).ToHashSet();
        var cells = s.Mission.Cells.Select(c => c.Hex).ToHashSet();

        Definitions(s, units, weapons, systems, terrain, cargoPolicies, issues);
        Mission(s, units, terrain, seats, cells, issues);
    }

    private static void Unknown(IssueList issues, IEnumerable<object> path, string id) => issues.Add(ValidationCode.UnknownDefinition, path, id);
    private static object[] At(IEnumerable<object> path, params object[] tail) => [.. path, .. tail];

    private static void Definitions(StartSnapshot s, HashSet<UnitTypeId> units, HashSet<WeaponTypeId> weapons,
        Dictionary<SystemTypeId, SystemDefinition> systems, HashSet<TerrainId> terrain, HashSet<CargoPolicyId> cargoPolicies, IssueList issues)
    {
        for (var i = 0; i < s.Systems.Count; i++)
            for (var j = 0; j < s.Systems[i].Components.Count; j++)
            {
                object[] slot = ["systems", i, "components", j, "slot"];
                switch (s.Systems[i].Components[j])
                {
                    case ComponentDefinition.WeaponCase w when !weapons.Contains(w.Slot.WeaponTypeId): Unknown(issues, At(slot, "weaponTypeId"), w.Slot.WeaponTypeId.Value); break;
                    case ComponentDefinition.BayCase b when !cargoPolicies.Contains(b.Slot.CargoPolicyId): Unknown(issues, At(slot, "cargoPolicyId"), b.Slot.CargoPolicyId.Value); break;
                }
            }
        for (var i = 0; i < s.UnitDefinitions.Count; i++)
        {
            var u = s.UnitDefinitions[i]; object[] p = ["unitDefinitions", i];
            for (var j = 0; j < u.Weapons.Count; j++)
                if (!weapons.Contains(u.Weapons[j].WeaponTypeId)) Unknown(issues, At(p, "weapons", j, "weaponTypeId"), u.Weapons[j].WeaponTypeId.Value);
            SystemDefinition? system = null;
            if (u.Damage is DamageDefinition.SystemCase d)
            {
                if (!systems.TryGetValue(d.SystemTypeId, out system)) Unknown(issues, At(p, "damage", "systemTypeId"), d.SystemTypeId.Value);
                else SlotBinding(u, system, weapons, p, issues);
            }
            if (u.CargoPolicy is Option<CargoDefinition>.SomeCase cargo)
                for (var j = 0; j < cargo.Value.AllowedTypes.Count; j++)
                    if (!units.Contains(cargo.Value.AllowedTypes[j])) Unknown(issues, At(p, "cargoPolicy", "value", "allowedTypes", j), cargo.Value.AllowedTypes[j].Value);
            // An unknown system is already reported; do not add a second, derived diagnostic for its tool slots.
            var systemUnresolved = u.Damage is DamageDefinition.SystemCase && system is null;
            if (!systemUnresolved && u.Engineering is Option<EngineeringDefinition>.SomeCase { Value.Tools: ToolRequirement.AtLeastCase tools })
            {
                var slots = system is null ? [] : system.Components.OfType<ComponentDefinition.ToolCase>().Select(t => t.Slot.Id).ToHashSet();
                for (var j = 0; j < tools.Eligible.Count; j++)
                    if (!slots.Contains(tools.Eligible[j])) Unknown(issues, At(p, "engineering", "value", "tools", "eligible", j), tools.Eligible[j].Value);
            }
        }
        for (var i = 0; i < s.Terrain.Count; i++)
        {
            var t = s.Terrain[i]; object[] p = ["terrain", i];
            for (var j = 0; j < t.EntryCosts.Count; j++)
                if (t.EntryCosts[j].Cost is EntryCost.CostCase { Value: 0 }) issues.Add(ValidationCode.InvalidValue, At(p, "entryCosts", j, "cost", "value"), t.Id.Value);
            for (var j = 0; j < t.Defense.Count; j++)
                if (!units.Contains(t.Defense[j].UnitTypeId)) Unknown(issues, At(p, "defense", j, "unitTypeId"), t.Defense[j].UnitTypeId.Value);
        }
    }

    /// <summary>
    /// Baseline "Verbindungs- und Konsistenzbedingungen": every WeaponSlot names exactly one own AbilityId of the unit using the
    /// system, and every ability of that unit is bound by exactly one slot with the same weapon type. Pure identifier binding.
    /// </summary>
    private static void SlotBinding(UnitDefinition unit, SystemDefinition system, HashSet<WeaponTypeId> weapons, object[] p, IssueList issues)
    {
        var slots = system.Components.OfType<ComponentDefinition.WeaponCase>().Select(c => c.Slot).ToArray();
        if (slots.Any(slot => !weapons.Contains(slot.WeaponTypeId))) return; // already reported as UnknownDefinition; no derived diagnostic
        foreach (var ability in unit.Weapons)
            if (slots.Count(slot => slot.AbilityId == ability.Id && slot.WeaponTypeId == ability.WeaponTypeId) != 1)
                issues.Add(ValidationCode.InvalidValue, At(p, "weapons"), ability.Id.Value);
        foreach (var slot in slots)
            if (unit.Weapons.Count(ability => ability.Id == slot.AbilityId && ability.WeaponTypeId == slot.WeaponTypeId) != 1)
                issues.Add(ValidationCode.InvalidValue, At(p, "damage"), slot.AbilityId.Value);
    }

    private static void Mission(StartSnapshot s, HashSet<UnitTypeId> units, HashSet<TerrainId> terrain, HashSet<SeatId> seats, HashSet<Hex> cells, IssueList issues)
    {
        var mission = s.Mission;
        if (!seats.Contains(mission.StartingSeat)) Unknown(issues, ["mission", "startingSeat"], mission.StartingSeat.Value);
        for (var i = 0; i < mission.Cells.Count; i++)
            if (!terrain.Contains(mission.Cells[i].TerrainId)) Unknown(issues, ["mission", "cells", i, "terrainId"], mission.Cells[i].TerrainId.Value);

        // Unit instances of the start roster and all waves share one identifier space; carrier/trigger/goal references resolve in it.
        var instances = new HashSet<UnitId>();
        void Instance(InitialUnit unit, object[] p, SeatId? owner)
        {
            if (!instances.Add(unit.Id)) issues.Add(ValidationCode.DuplicateId, At(p, "id"), unit.Id.Value);
            if (!seats.Contains(unit.Owner)) Unknown(issues, At(p, "owner"), unit.Owner.Value);
            if (!units.Contains(unit.TypeId)) Unknown(issues, At(p, "typeId"), unit.TypeId.Value);
            if (unit.Placement is InitialPlacement.MapCellCase cell && !cells.Contains(cell.Hex)) issues.Add(ValidationCode.InvalidMap, At(p, "placement", "hex"), unit.Id.Value);
        }
        for (var i = 0; i < mission.InitialUnits.Count; i++) Instance(mission.InitialUnits[i], ["mission", "initialUnits", i], null);
        for (var i = 0; i < mission.Waves.Count; i++)
        {
            var wave = mission.Waves[i]; object[] p = ["mission", "waves", i];
            if (!seats.Contains(wave.Owner)) Unknown(issues, At(p, "owner"), wave.Owner.Value);
            if (!seats.Contains(wave.Earliest.SeatId)) Unknown(issues, At(p, "earliest", "seatId"), wave.Earliest.SeatId.Value);
            for (var j = 0; j < wave.Units.Count; j++)
            {
                object[] wp = At(p, "units", j);
                Instance(wave.Units[j].Unit, At(wp, "unit"), wave.Owner);
                for (var k = 0; k < wave.Units[j].EntryCandidates.Count; k++)
                    if (!cells.Contains(wave.Units[j].EntryCandidates[k])) issues.Add(ValidationCode.InvalidMap, At(wp, "entryCandidates", k), wave.Units[j].Unit.Id.Value);
            }
        }
        void Carrier(InitialUnit unit, object[] p)
        {
            if (unit.Placement is InitialPlacement.CarriedByCase carried && !instances.Contains(carried.CarrierId))
                Unknown(issues, At(p, "placement", "carrierId"), carried.CarrierId.Value);
        }
        for (var i = 0; i < mission.InitialUnits.Count; i++) Carrier(mission.InitialUnits[i], ["mission", "initialUnits", i]);
        for (var i = 0; i < mission.Waves.Count; i++)
            for (var j = 0; j < mission.Waves[i].Units.Count; j++) Carrier(mission.Waves[i].Units[j].Unit, ["mission", "waves", i, "units", j, "unit"]);

        switch (mission.Goal)
        {
            case GoalDefinition.EliminationCase e:
                for (var i = 0; i < e.Seats.Count; i++) if (!seats.Contains(e.Seats[i])) Unknown(issues, ["mission", "goal", "seats", i], e.Seats[i].Value);
                break;
            case GoalDefinition.CoreCase c: Goal(c.Attacker, c.Defender, c.CoreId); break;
            case GoalDefinition.CoreAndDefendersCase c: Goal(c.Attacker, c.Defender, c.CoreId); break;
        }
        void Goal(SeatId attacker, SeatId defender, UnitId core)
        {
            if (!seats.Contains(attacker)) Unknown(issues, ["mission", "goal", "attacker"], attacker.Value);
            if (!seats.Contains(defender)) Unknown(issues, ["mission", "goal", "defender"], defender.Value);
            if (!instances.Contains(core)) Unknown(issues, ["mission", "goal", "coreId"], core.Value);
        }
        for (var i = 0; i < mission.ForceBudgets.Count; i++)
            if (!seats.Contains(mission.ForceBudgets[i].SeatId)) Unknown(issues, ["mission", "forceBudgets", i, "seatId"], mission.ForceBudgets[i].SeatId.Value);

        MinimumRoster(s, units, issues);

        var waves = mission.Waves.Select(w => w.Id).ToHashSet();
        for (var i = 0; i < mission.Triggers.Count; i++)
        {
            var trigger = mission.Triggers[i]; object[] p = ["mission", "triggers", i];
            for (var j = 0; j < trigger.Conditions.Count; j++)
            {
                object[] c = At(p, "conditions", j);
                switch (trigger.Conditions[j])
                {
                    case TriggerCondition.AtActivationCase at when !seats.Contains(at.Activation.SeatId): Unknown(issues, At(c, "activation", "seatId"), at.Activation.SeatId.Value); break;
                    case TriggerCondition.UnitDestroyedCase unit when !instances.Contains(unit.UnitId): Unknown(issues, At(c, "unitId"), unit.UnitId.Value); break;
                    case TriggerCondition.WaveResolvedCase wave when !waves.Contains(wave.WaveId): Unknown(issues, At(c, "waveId"), wave.WaveId.Value); break;
                }
            }
            for (var j = 0; j < trigger.Actions.Count; j++)
            {
                object[] a = At(p, "actions", j);
                switch (trigger.Actions[j])
                {
                    case TriggerAction.ActivateWaveCase wave when !waves.Contains(wave.WaveId): Unknown(issues, At(a, "waveId"), wave.WaveId.Value); break;
                    case TriggerAction.ChangeTerrainCase change when !cells.Contains(change.Hex): issues.Add(ValidationCode.InvalidMap, At(a, "hex")); break;
                }
            }
        }
    }

    /// <summary>
    /// Baseline C1-START "Startvalidierung vor Wirkung": the same minimum roster as Rules.ValidateStart. Elimination needs an
    /// actual initial troop for every mission seat, Core/CoreAndDefenders for the attacker. Carried units count; buildings,
    /// waves and reserve do not. Violation: InvalidRoster at mission.initialUnits with the affected seat as input id.
    /// </summary>
    private static void MinimumRoster(StartSnapshot s, HashSet<UnitTypeId> unitTypes, IssueList issues)
    {
        var mission = s.Mission;
        IEnumerable<SeatId> required = mission.Goal switch
        {
            GoalDefinition.EliminationCase => mission.Seats.Select(x => x.Id),
            GoalDefinition.CoreCase c => [c.Attacker],
            GoalDefinition.CoreAndDefendersCase c => [c.Attacker],
            _ => []
        };
        var category = s.UnitDefinitions.ToDictionary(d => d.Id, d => d.Category);
        var seats = mission.Seats.Select(x => x.Id).ToHashSet();
        foreach (var seat in required.Distinct())
        {
            if (!seats.Contains(seat)) continue; // unresolved seat is already reported
            var owned = mission.InitialUnits.Where(u => u.Owner == seat).ToArray();
            if (owned.Any(u => !unitTypes.Contains(u.TypeId))) continue; // unresolved types are already reported; no derived diagnostic
            if (!owned.Any(u => category[u.TypeId] != UnitCategory.Building)) issues.Add(ValidationCode.InvalidRoster, ["mission", "initialUnits"], seat.Value);
        }
    }
}
