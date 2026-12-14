using Goblin.Contracts;
using Goblin.Rules.Validation;
using Xunit;
using static Goblin.Rules.Tests.Validation.StartFixture;

namespace Goblin.Rules.Tests.Validation;

public sealed class StartMissionTests
{
    private readonly StartSnapshot _reference = Create();
    private Seq<ValidationIssue> Check(MissionDefinition mission) => new StartSnapshotValidator(Bind(_reference)).Validate(Mission(_reference, mission));
    private void Error(MissionDefinition mission, ValidationCode code, string path, string? inputId = null) => Assert.Contains(Check(mission), i =>
        i.Code == code && StartSnapshotTests.PathOf(i) == path && (inputId is null || i.InputId is Option<IdText>.SomeCase id && id.Value.Value == inputId));
    private MissionDefinition With(params InitialUnit[] units) => _reference.Mission with { InitialUnits = new(units) };
    private InitialUnit Core => Unit("core", 23, B, 4);

    [Fact]
    public void Core_goals_require_attacker_initial_troops_but_no_extra_defender()
    {
        var m = With(Core, Unit("attacker", 5, A, 0)); Assert.Empty(Check(m));
        Assert.Empty(Check(m with { Goal = new GoalDefinition.CoreAndDefendersCase(new GoalId("g"), A, B, Core.Id) }));
        Error(With(Core), ValidationCode.InvalidRoster, "mission/initialUnits", "A");
        Error(With(Core, Unit("building", 19, A, 0)), ValidationCode.InvalidRoster, "mission/initialUnits", "A");
        Error(With(Core) with { Waves = S(Wave()) }, ValidationCode.InvalidRoster, "mission/initialUnits", "A");
        // Legal carried troops count too. In the chosen catalogue their carrier is already a troop;
        // this positive start cannot isolate the passenger-only contribution (review77 P3).
        Assert.Empty(Check(With(Core, Unit("carrier", 12, A, 0), Carried("inf", 4, "carrier", 3))));
    }

    [Fact]
    public void Elimination_requires_actual_initial_troops_for_both_seats()
    {
        var m = With(Core, Unit("attacker", 5, A, 0)) with { Goal = new GoalDefinition.EliminationCase(new GoalId("g"), S(A, B)) };
        Error(m, ValidationCode.InvalidRoster, "mission/initialUnits", "B");
        Assert.Empty(Check(m with { InitialUnits = new(m.InitialUnits.Append(Unit("defender", 5, B, 2))) }));
        Error(m with { Goal = new GoalDefinition.EliminationCase(new GoalId("g"), S(A, new SeatId("missing"))) }, ValidationCode.InvalidObjective, "mission/goal/seats");
    }

    [Fact]
    public void Core_target_must_be_initial_map_placed_defender_owned_core_type()
    {
        Error(With(Core with { Owner = A }, Unit("attacker", 5, A, 0)), ValidationCode.InvalidObjective, "mission/goal/coreId");
        Error(With(Core with { TypeId = Type(19) }, Unit("attacker", 5, A, 0)), ValidationCode.InvalidObjective, "mission/goal/coreId");
        Error(With(Core, Unit("attacker", 5, A, 0)) with { Goal = new GoalDefinition.CoreCase(new GoalId("g"), A, B, new UnitId("missing")) }, ValidationCode.InvalidObjective, "mission/goal/coreId");
        Error(_reference.Mission with { Seats = S(new SeatDefinition(A, new RoleId("same")), new SeatDefinition(B, new RoleId("same"))) }, ValidationCode.InvalidObjective, "mission/seats");
    }

    [Theory]
    [InlineData(1u)]
    [InlineData(2u)]
    [InlineData(3u)]
    public void Initial_squad_strength_is_explicit_and_all_selected_values_work(uint strength) =>
        Assert.Empty(Check(With(Core, Unit("inf", 4, A, 0, squads: strength), Unit("amph", 15, A, 1, squads: strength))));

    [Fact]
    public void Missing_zero_excess_and_inapplicable_squad_values_are_rejected()
    {
        foreach (uint? n in new uint?[] { null, 0, 4 }) Error(With(Core, Unit("inf", 4, A, 0, squads: n)), ValidationCode.InvalidValue, "mission/initialUnits/1/squads");
        Error(With(Core, Unit("tank", 5, A, 0, squads: 1)), ValidationCode.InvalidValue, "mission/initialUnits/1/squads");
        Assert.Empty(Check(With(Core, Unit("engineer", 16, A, 0))));
    }

    [Fact]
    public void Placement_requires_existing_unoccupied_map_cells_and_resolves_terrain()
    {
        Error(With(Core, Unit("tank", 5, A, 99)), ValidationCode.InvalidMap, "mission/initialUnits/1/placement/hex");
        Error(With(Core, Unit("tank", 5, A, 4)), ValidationCode.InvalidRoster, "mission/initialUnits/1/placement/hex");
        Error(_reference.Mission with { Cells = new(_reference.Mission.Cells.Select((c, i) => i == 0 ? c with { TerrainId = new TerrainId("missing") } : c)) }, ValidationCode.UnknownDefinition, "mission/cells/0/terrainId");
        Error(_reference.Mission with { StartingSeat = new SeatId("missing") }, ValidationCode.UnknownDefinition, "mission/startingSeat");
    }

    [Theory]
    [InlineData(5, false)]
    [InlineData(14, false)]
    [InlineData(4, false)]
    [InlineData(15, true)]
    [InlineData(26, true)]
    [InlineData(12, true)]
    public void Roads_do_not_replace_water_access_and_no_move_does_not_forbid_land_placement(int type, bool waterAllowed)
    {
        var m = With(Core, Unit("actor", type, A, 0, squads: type is 4 or 15 ? 1u : null)); Assert.Empty(Check(m));
        m = m with { Cells = new(m.Cells.Select(c => c.Hex == new Hex(0, 0) ? c with { TerrainId = new TerrainId("Water"), Road = true } : c)) };
        if (waterAllowed) Assert.Empty(Check(m)); else Error(m, ValidationCode.InvalidMap, "mission/initialUnits/1/placement/hex");
    }

    [Theory]
    [InlineData(4, 3u)]
    [InlineData(15, 3u)]
    [InlineData(16, null)]
    [InlineData(17, null)]
    [InlineData(22, null)]
    [InlineData(14, null)]
    public void All_selected_carrier_passenger_types_are_accepted(int type, uint? squads) =>
        Assert.Empty(Check(With(Core, Unit("carrier", 12, A, 0), Carried("cargo", type, "carrier", squads))));

    [Fact]
    public void Cargo_capacity_is_squads_or_fixed_two_points_and_drone_cannot_mix()
    {
        var carrier = Unit("carrier", 12, A, 0);
        Assert.Empty(Check(With(Core, carrier, Carried("engineer", 16, "carrier"), Carried("inf", 4, "carrier", 1))));
        Error(With(Core, carrier, Carried("engineer", 16, "carrier"), Carried("platoon", 22, "carrier")), ValidationCode.InvalidRoster, "mission/initialUnits/1/placement");
        Error(With(Core, carrier, Carried("inf", 4, "carrier", 3), Carried("more", 15, "carrier", 1)), ValidationCode.InvalidRoster, "mission/initialUnits/1/placement");
        Error(With(Core, carrier, Carried("drone", 14, "carrier"), Carried("inf", 4, "carrier", 1)), ValidationCode.InvalidRoster, "mission/initialUnits/1/placement");
        Error(With(Core, carrier, Carried("tank", 5, "carrier")), ValidationCode.InvalidRoster, "mission/initialUnits/2/placement/carrierId");
    }

    [Fact]
    public void Forge_accepts_one_drone_per_real_bay_only()
    {
        var forge = Unit("forge", 18, A, 0); var d0 = Carried("d0", 14, "forge", bay: "bay-0"); var d1 = Carried("d1", 14, "forge", bay: "bay-1");
        Assert.Empty(Check(With(Core, forge, d0, d1)));
        Error(With(Core, forge, d0, d1 with { Placement = d0.Placement }), ValidationCode.InvalidRoster, "mission/initialUnits/3/placement/mount/componentId");
        Error(With(Core, forge, Carried("d", 14, "forge", bay: "unknown")), ValidationCode.InvalidRoster, "mission/initialUnits/2/placement/mount");
        Error(With(Core, forge, Carried("d", 14, "forge")), ValidationCode.InvalidRoster, "mission/initialUnits/2/placement/mount");
        Error(With(Core, forge, Carried("inf", 4, "forge", 1, "bay-0")), ValidationCode.InvalidRoster, "mission/initialUnits/2/placement/carrierId");
    }

    [Fact]
    public void Cargo_must_be_own_same_formation_acyclic_and_have_a_carrier()
    {
        var carrier = Unit("carrier", 12, A, 0); var inf = Carried("inf", 4, "carrier", 1);
        Error(With(Core, carrier, inf with { Owner = B }), ValidationCode.InvalidRoster, "mission/initialUnits/2/placement/carrierId");
        Error(With(Core, Carried("inf", 4, "missing", 1)), ValidationCode.UnknownDefinition, "mission/initialUnits/1/placement/carrierId");
        Error(With(Core, carrier with { Placement = new InitialPlacement.CarriedByCase(carrier.Id, new MountRef.OpenDeckCase()) }), ValidationCode.InvalidRoster, "mission/initialUnits/1/placement/carrierId");
        Error(With(Core, carrier, Carried("other", 12, "carrier"), Carried("inf", 4, "other", 1)), ValidationCode.InvalidRoster, "mission/initialUnits/3/placement/carrierId");
        var wave = Wave() with { Units = S(new WaveUnit(inf, Seq<Hex>.Empty)) };
        Error(With(Core, carrier) with { Waves = S(wave) }, ValidationCode.InvalidRoster, "mission/waves/0/units/0/unit/placement/carrierId");
    }

    [Fact]
    public void Budget_counts_initial_cargo_and_conditional_reserve_without_default_prices()
    {
        var m = With(Core, Unit("carrier", 12, A, 0), Carried("inf", 4, "carrier", 3)) with { Waves = S(Wave()), ForceBudgets = S(new ForceBudget(A, 18)) };
        Assert.Empty(Check(m)); // 6 carrier + 2*3 infantry + 6 conditional reserve
        Error(m with { ForceBudgets = S(new ForceBudget(A, 17)) }, ValidationCode.InvalidRoster, "mission/forceBudgets/0/maximum", "A");
        var forge = With(Core, Unit("forge", 18, A, 0), Carried("d0", 14, "forge", bay: "bay-0"), Carried("d1", 14, "forge", bay: "bay-1")) with { ForceBudgets = S(new ForceBudget(A, 48)) };
        Assert.Empty(Check(forge)); Error(forge with { ForceBudgets = S(new ForceBudget(A, 47)) }, ValidationCode.InvalidRoster, "mission/forceBudgets/0/maximum", "A");
        Error(m with { ForceBudgets = S(new ForceBudget(new SeatId("missing"), 18)) }, ValidationCode.UnknownDefinition, "mission/forceBudgets/0/seatId");
    }

    [Fact]
    public void Wave_ids_are_global_and_entry_candidates_are_required_and_checked_even_if_later()
    {
        var m = _reference.Mission with { Waves = S(Wave()) }; Assert.Empty(Check(m));
        Error(m with { Waves = S(Wave(unit: "attacker")) }, ValidationCode.DuplicateId, "mission/waves/0/units/0/unit/id");
        var w = Wave(); var planned = w.Units[0];
        Error(m with { Waves = S(w with { Units = S(planned with { EntryCandidates = Seq<Hex>.Empty }) }) }, ValidationCode.InvalidRoster, "mission/waves/0/units/0/entryCandidates");
        Error(m with { Waves = S(w with { Units = S(planned with { EntryCandidates = S(new Hex(6, 0), new Hex(99, 0)) }) }) }, ValidationCode.InvalidMap, "mission/waves/0/units/0/entryCandidates/1");
        Error(m with { Waves = S(w with { Earliest = new ActivationRef(B, 0) }) }, ValidationCode.InvalidValue, "mission/waves/0/earliest");
        Error(m with { Waves = S(w with { Units = S(planned with { Unit = planned.Unit with { Placement = new InitialPlacement.MapCellCase(new Hex(6, 0)) } }) }) }, ValidationCode.InvalidRoster, "mission/waves/0/units/0/unit/placement");
        Error(With(Core, Unit("a", 5, A, 0) with { Placement = new InitialPlacement.WaveEntryCase() }), ValidationCode.InvalidRoster, "mission/initialUnits/1/placement");
    }

    [Fact]
    public void Entire_wave_cargo_formation_can_be_validated_before_release()
    {
        var carrier = Unit("wc", 12, A, 0) with { Placement = new InitialPlacement.WaveEntryCase() };
        var wave = Wave() with { Units = S(new WaveUnit(carrier, S(new Hex(6, 0))), new WaveUnit(Carried("wi", 4, "wc", 3), Seq<Hex>.Empty)) };
        Assert.Empty(Check(_reference.Mission with { Waves = S(wave) }));
        wave = wave with { Units = S(wave.Units[0], wave.Units[1] with { EntryCandidates = S(new Hex(7, 0)) }) };
        Error(_reference.Mission with { Waves = S(wave) }, ValidationCode.InvalidRoster, "mission/waves/0/units/1/entryCandidates");
    }

    [Fact]
    public void Triggers_resolve_future_units_waves_seats_and_cells_without_executing_actions()
    {
        var trigger = Trigger() with
        {
            Conditions = S<TriggerCondition>(new TriggerCondition.UnitDestroyedCase(new UnitId("reserve")),
            new TriggerCondition.WaveResolvedCase(new WaveId("wave"), WaveTerminalStatus.Entered)),
            Actions = S<TriggerAction>(new TriggerAction.ActivateWaveCase(new WaveId("wave")), new TriggerAction.ChangeTerrainCase(new Hex(0, 0), MissionTerrainTransition.ForestToOpen))
        };
        var m = _reference.Mission with { Waves = S(Wave()), Triggers = S(trigger) }; Assert.Empty(Check(m)); // From mismatch is a runtime skip, not an invalid start.
        Error(m with { Triggers = S(trigger with { Conditions = S<TriggerCondition>(new TriggerCondition.UnitDestroyedCase(new UnitId("missing"))) }) }, ValidationCode.UnknownDefinition, "mission/triggers/0/conditions/0/unitId");
        Error(m with { Triggers = S(trigger with { Actions = S<TriggerAction>(new TriggerAction.ActivateWaveCase(new WaveId("missing"))) }) }, ValidationCode.UnknownDefinition, "mission/triggers/0/actions/0/waveId");
        Error(m with { Triggers = S(trigger with { Actions = S<TriggerAction>(new TriggerAction.ChangeTerrainCase(new Hex(99, 0), MissionTerrainTransition.OpenToRubble)) }) }, ValidationCode.InvalidMap, "mission/triggers/0/actions/0/hex");
        Error(m with { Triggers = S(trigger with { Conditions = Seq<TriggerCondition>.Empty }) }, ValidationCode.InvalidValue, "mission/triggers/0/conditions");
        Error(m with { Triggers = S(trigger with { Actions = Seq<TriggerAction>.Empty }) }, ValidationCode.InvalidValue, "mission/triggers/0/actions");
        Error(m with { Triggers = S(trigger with { Conditions = S<TriggerCondition>(new TriggerCondition.AtActivationCase(new ActivationRef(new SeatId("missing"), 0), Boundary.BeforeActivation)) }) }, ValidationCode.UnknownDefinition, "mission/triggers/0/conditions/0/activation/seatId");
        Error(m with { Triggers = S(trigger with { Conditions = S<TriggerCondition>(new TriggerCondition.AtActivationCase(new ActivationRef(A, 0), Boundary.BeforeActivation)) }) }, ValidationCode.InvalidValue, "mission/triggers/0/conditions/0/activation/number");
        Error(m with { TurnLimit = Option<MissionTurnLimit>.Some(new(0)) }, ValidationCode.InvalidValue, "mission/turnLimit/value/maximumRounds");
    }

    [Fact]
    public void Unknown_unit_owner_type_and_wave_owner_are_rejected_at_the_input_field()
    {
        Error(With(Core, Unit("a", 5, A, 0) with { TypeId = new UnitTypeId("missing") }), ValidationCode.UnknownDefinition, "mission/initialUnits/1/typeId", "missing");
        Error(With(Core, Unit("a", 5, A, 0) with { Owner = new SeatId("missing") }), ValidationCode.UnknownDefinition, "mission/initialUnits/1/owner", "missing");
        Error(_reference.Mission with { Waves = S(Wave() with { Owner = new SeatId("missing") }) }, ValidationCode.UnknownDefinition, "mission/waves/0/owner", "missing");
    }

    [Fact]
    public void Cargo_cycles_and_carrying_a_core_are_invalid_without_recursion()
    {
        var left = Carried("left", 12, "right"); var right = Carried("right", 12, "left");
        Error(With(Core, left, right), ValidationCode.InvalidRoster, "mission/initialUnits/1/placement/carrierId");
        Error(With(Core with { Placement = new InitialPlacement.CarriedByCase(new UnitId("carrier"), new MountRef.OpenDeckCase()) },
            Unit("carrier", 12, B, 1), Unit("attacker", 5, A, 0)), ValidationCode.InvalidObjective, "mission/goal/coreId");
    }

    [Fact]
    public void A_reserve_core_cannot_replace_the_required_initial_core()
    {
        var wave = new ReinforcementWave(new WaveId("core-wave"), B, new ActivationRef(B, 1), new WaveRelease.AutomaticCase(),
            S(new WaveUnit(Core with { Placement = new InitialPlacement.WaveEntryCase() }, S(new Hex(4, 0)))));
        Error(With(Unit("attacker", 5, A, 0)) with { Waves = S(wave) }, ValidationCode.InvalidObjective, "mission/goal/coreId");
    }

}
