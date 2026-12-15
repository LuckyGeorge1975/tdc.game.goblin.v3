using Goblin.Content;
using Goblin.Contracts;
using Xunit;
using static Goblin.Content.Tests.ContentFixture;

namespace Goblin.Content.Tests;

public sealed class ReferenceTests
{
    private static async Task Expect(StartSnapshot snapshot, params string[] expected) => Assert.Equal(expected, Issues(await Load(Seal(snapshot))));

    private static InitialUnit Placed(string id, string type, SeatId owner, int q, int r = 1) =>
        new(new UnitId(id), new UnitTypeId(type), owner, new InitialPlacement.MapCellCase(new Hex(q, r)), Option<uint>.None);

    [Fact] public async Task Weapon_slot_of_a_system_must_name_a_weapon()
    {
        var s = Valid(); var system = s.Systems[0];
        var slots = system.Components.Select(c => c is ComponentDefinition.WeaponCase w ? new ComponentDefinition.WeaponCase(w.Slot with { WeaponTypeId = new WeaponTypeId("ghost") }) : c);
        await Expect(s with { Systems = S(system with { Components = new(slots) }) }, "UnknownDefinition@/systems/0/components/0/slot/weaponTypeId#ghost");
    }
    [Fact] public async Task Bay_slot_must_name_an_existing_cargo_policy()
    {
        var s = Valid(); var system = s.Systems[0];
        var slots = system.Components.Select(c => c is ComponentDefinition.BayCase b ? new ComponentDefinition.BayCase(b.Slot with { CargoPolicyId = new CargoPolicyId("ghost") }) : c);
        await Expect(s with { Systems = S(system with { Components = new(slots) }) }, "UnknownDefinition@/systems/0/components/2/slot/cargoPolicyId#ghost");
    }
    [Fact] public async Task Unit_ability_must_name_a_weapon_and_system_damage_a_system()
    {
        var s = Valid(); // sorted: core, engineer, soldier, truck
        var units = s.UnitDefinitions.Select(u => u.Id.Value switch
        {
            "soldier" => u with { Weapons = S(new AbilityDefinition(new AbilityId("fire"), new WeaponTypeId("ghost"))) },
            "engineer" => u with { Damage = new DamageDefinition.SystemCase(new SystemTypeId("ghost")) },
            _ => u
        });
        await Expect(s with { UnitDefinitions = new(units) },
            "UnknownDefinition@/unitDefinitions/1/damage/systemTypeId#ghost", "UnknownDefinition@/unitDefinitions/2/weapons/0/weaponTypeId#ghost");
    }
    [Fact] public async Task Cargo_policy_allowed_types_must_exist()
    {
        var s = Valid();
        var units = s.UnitDefinitions.Select(u => u.CargoPolicy is Option<CargoDefinition>.SomeCase c ? u with { CargoPolicy = Option<CargoDefinition>.Some(c.Value with { AllowedTypes = S(new UnitTypeId("ghost")) }) } : u);
        await Expect(s with { UnitDefinitions = new(units) }, "UnknownDefinition@/unitDefinitions/3/cargoPolicy/value/allowedTypes/0#ghost");
    }
    [Fact] public async Task Engineering_tool_slots_must_exist_on_the_units_system()
    {
        var s = Valid();
        var units = s.UnitDefinitions.Select(u => u.Engineering is Option<EngineeringDefinition>.SomeCase e
            ? u with { Engineering = Option<EngineeringDefinition>.Some(e.Value with { Tools = new ToolRequirement.AtLeastCase(1, S(new ComponentId("ghost-tool"))) }) } : u);
        await Expect(s with { UnitDefinitions = new(units) }, "UnknownDefinition@/unitDefinitions/1/engineering/value/tools/eligible/0#ghost-tool");
    }
    [Fact] public async Task Terrain_defense_must_name_a_unit_type()
    {
        var s = Valid();
        var terrain = s.Terrain.Select(t => t.Id.Value == "Open" ? t with { Defense = S(new DefenseEntry(new UnitTypeId("ghost"), new DefenseAdjustment.UnchangedCase())) } : t);
        await Expect(s with { Terrain = new(terrain) }, "UnknownDefinition@/terrain/0/defense/0/unitTypeId#ghost"); // sorted: Open before River
    }

    [Theory]
    [InlineData(0u, true)]
    [InlineData(1u, false)]
    [InlineData(7u, false)]
    public async Task Entry_cost_must_be_at_least_one_and_is_never_normalized(uint cost, bool invalid)
    {
        var s = Valid(); var terrain = s.Terrain.Select(t => t.Id.Value == "Open" ? t with { EntryCosts = S(new MovementCostEntry(MovementKind.Infantry, new EntryCost.CostCase(cost))) } : t);
        var result = await Load(Seal(s with { Terrain = new(terrain) }));
        if (invalid) Assert.Equal(["InvalidValue@/terrain/0/entryCosts/0/cost/value#Open"], Issues(result));
        else Assert.Equal(cost, ((EntryCost.CostCase)Assert.IsType<ContentResult.LoadedCase>(result).Snapshot.Terrain.Single(t => t.Id.Value == "Open").EntryCosts[0].Cost).Value);
    }
    [Fact] public async Task Impassable_entry_is_a_valid_choice_distinct_from_cost_zero()
    {
        Assert.IsType<ContentResult.LoadedCase>(await Load(Valid())); // River is Impassable in the fixture
    }

    [Fact] public async Task Mission_references_to_seats_terrain_units_and_waves_are_checked()
    {
        var s = Valid();
        var mission = s.Mission with
        {
            StartingSeat = new SeatId("Z"),
            Cells = new(s.Mission.Cells.Select(c => c.Hex.Equals(new Hex(0, 0)) ? c with { TerrainId = new TerrainId("Ghost") } : c)),
            InitialUnits = new(s.Mission.InitialUnits.Append(Placed("extra", "ghost-type", new SeatId("Y"), 3))),
            ForceBudgets = S(new ForceBudget(new SeatId("X"), 1)),
        };
        await Expect(s with { Mission = mission },
            "UnknownDefinition@/mission/startingSeat#Z", "UnknownDefinition@/mission/cells/0/terrainId#Ghost",
            "UnknownDefinition@/mission/initialUnits/1/owner#Y", "UnknownDefinition@/mission/initialUnits/1/typeId#ghost-type",
            "UnknownDefinition@/mission/forceBudgets/0/seatId#X");
    }
    [Fact] public async Task Unit_instance_ids_share_one_space_across_roster_and_waves()
    {
        var s = Valid(); // sorted initial units: core, guard, scout; wave unit "reserve"
        var clash = Mission(s, m => m with { InitialUnits = new(m.InitialUnits.Append(Placed("reserve", "soldier", A, 3))) });
        Assert.Equal(["DuplicateId@/mission/waves/0/units/0/unit/id#reserve"], Issues(await Load(clash)));
    }
    [Fact] public async Task Carrier_goal_and_trigger_references_resolve_in_the_instance_space()
    {
        var s = Valid();
        var carried = new InitialUnit(new UnitId("cargo"), new UnitTypeId("soldier"), A, new InitialPlacement.CarriedByCase(new UnitId("ghost-carrier"), new MountRef.OpenDeckCase()), Option<uint>.None);
        var trigger = s.Mission.Triggers[0] with
        {
            Conditions = S<TriggerCondition>(new TriggerCondition.UnitDestroyedCase(new UnitId("ghost-unit")), new TriggerCondition.WaveResolvedCase(new WaveId("ghost-wave"), WaveTerminalStatus.Entered), new TriggerCondition.AtActivationCase(new ActivationRef(new SeatId("Q"), 1), Boundary.BeforeActivation)),
            Actions = S<TriggerAction>(new TriggerAction.ActivateWaveCase(new WaveId("ghost-wave")), new TriggerAction.ChangeTerrainCase(new Hex(99, 99), MissionTerrainTransition.OpenToRubble)),
        };
        var mission = s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Append(carried)), Goal = new GoalDefinition.CoreCase(new GoalId("goal"), new SeatId("P"), B, new UnitId("ghost-core")), Triggers = S(trigger) };
        await Expect(s with { Mission = mission },
            "UnknownDefinition@/mission/initialUnits/0/placement/carrierId#ghost-carrier",
            "UnknownDefinition@/mission/goal/attacker#P", "UnknownDefinition@/mission/goal/coreId#ghost-core",
            "UnknownDefinition@/mission/triggers/0/conditions/0/unitId#ghost-unit", "UnknownDefinition@/mission/triggers/0/conditions/1/waveId#ghost-wave",
            "UnknownDefinition@/mission/triggers/0/conditions/2/activation/seatId#Q",
            "UnknownDefinition@/mission/triggers/0/actions/0/waveId#ghost-wave", "InvalidMap@/mission/triggers/0/actions/1/hex");
    }
    [Fact] public async Task Elimination_goal_names_real_seats()
    {
        var s = Valid(); var mission = s.Mission with { Goal = new GoalDefinition.EliminationCase(new GoalId("goal"), S(A, new SeatId("Z"))) };
        await Expect(s with { Mission = mission }, "UnknownDefinition@/mission/goal/seats/1#Z");
    }
    [Fact] public async Task Placement_and_wave_entry_hexes_must_be_cells_of_the_map()
    {
        var s = Valid();
        var wave = s.Mission.Waves[0] with { Units = S(s.Mission.Waves[0].Units[0] with { EntryCandidates = S(new Hex(0, 2), new Hex(40, 40)) }) };
        var mission = s.Mission with { Waves = S(wave), InitialUnits = new(s.Mission.InitialUnits.Append(Placed("off-map", "soldier", A, 40, 40))) };
        await Expect(s with { Mission = mission }, "InvalidMap@/mission/initialUnits/2/placement/hex#off-map", "InvalidMap@/mission/waves/0/units/0/entryCandidates/1#reserve");
    }
    [Fact] public async Task Issue_order_is_deterministic_and_independent_of_repetition()
    {
        var s = Valid(); var broken = Seal(s with { Mission = s.Mission with { StartingSeat = new SeatId("Z"), ForceBudgets = S(new ForceBudget(new SeatId("X"), 1)) } });
        var first = Issues(await Load(broken)); for (var i = 0; i < 5; i++) Assert.Equal(first, Issues(await Load(broken)));
    }
}
