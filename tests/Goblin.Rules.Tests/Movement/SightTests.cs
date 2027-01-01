using Goblin.Contracts;
using Goblin.Rules.Movement;
using Goblin.Rules.State;
using Goblin.Rules.Tests.Validation;
using Xunit;
using static Goblin.Rules.Tests.Movement.MovementFixture;

namespace Goblin.Rules.Tests.Movement;

public sealed class SightTests
{
    [Theory]
    [InlineData(GroundKind.Open, true)] [InlineData(GroundKind.Forest, false)] [InlineData(GroundKind.Rubble, false)]
    [InlineData(GroundKind.Mountain, false)] [InlineData(GroundKind.Ridge, false)] [InlineData(GroundKind.Urban, false)]
    [InlineData(GroundKind.Marsh, true)] [InlineData(GroundKind.Crater, true)] [InlineData(GroundKind.Water, true)]
    [InlineData(GroundKind.River, true)] [InlineData(GroundKind.Bridge, true)] [InlineData(GroundKind.FieldPosition, true)]
    public void Ground_blockers_use_the_current_ground_and_roads_do_not_cancel_them(GroundKind ground, bool clear)
    {
        foreach (var road in new[] { false, true })
        {
            var state = Create(ground: ground, road: road); var image = Image(state); var beyond = new Hex(2, 0);
            Assert.Equal(clear, SightRules.IsClear(state, Origin, beyond)); Assert.Equal(clear, SightRules.IsClear(state, beyond, Origin));
            var area = Assert.IsType<AreaResult.LineOfSightCase>(Assert.IsType<AreaQueryResult.Success>(SightRules.Areas(state, StartFixture.A, Mover)).Result);
            Assert.Equal(clear, area.Cells.Contains(beyond)); Assert.Contains(Origin, area.Cells); Assert.Contains(Target, area.Cells);
            Assert.True(SightRules.IsClear(state, Target, beyond)); Assert.Equal(image, Image(state));
            Assert.Equal(area.Cells.OrderBy(h => h.R).ThenBy(h => h.Q), area.Cells);
            var changed = state.With(state.Data with { Cells = new(state.Data.Cells.Select(c => c.Hex == Target ? c with { TerrainId = new("Open") } : c)) });
            Assert.True(SightRules.IsClear(changed, Origin, beyond));
        }
    }

    [Theory]
    [InlineData(5, false, false, true)] [InlineData(5, true, false, true)] [InlineData(5, false, true, true)]
    [InlineData(19, false, false, false)] [InlineData(19, true, false, false)] [InlineData(19, false, true, true)]
    [InlineData(23, false, false, false)] [InlineData(24, false, false, false)]
    public void Living_buildings_also_disabled_block_but_mobile_units_and_dead_sources_do_not(int type, bool disabled, bool destroyed, bool clear)
    {
        var s = Start(); s = StartFixture.Mission(s, s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Append(StartFixture.Unit("obstacle", type, StartFixture.B, 1))) });
        var state = Create(s);
        if (disabled || destroyed) state = state.With(state.Data with { Units = new(state.Data.Units.Select(u => u.Id.Value == "obstacle" ? u with
            { Condition = new UnitCondition.DisablingCase(destroyed ? UnitActivity.Destroyed : UnitActivity.Disabled, disabled ? Option<RecoveryState>.Some(new RecoveryState.CombatCase(new(StartFixture.B,2))) : Option<RecoveryState>.None) } : u)) });
        var image = Image(state); Assert.Equal(clear, SightRules.IsClear(state, Origin, new(2,0))); Assert.True(SightRules.IsClear(state, Origin, Target));
        if (type is 19 or 23 or 24 && destroyed)
        {
            var ruins = state.With(state.Data with { Ruins = StartFixture.S(new RuleRuin(new("ruin:1"),Target,new("obstacle"),StartFixture.Type(type))) });
            Assert.False(SightRules.IsClear(ruins,Origin,new(2,0)));
        }
        else if (type == 5 && destroyed)
        {
            var wreck = state.With(state.Data with { Wrecks = StartFixture.S(new RuleWreck(new("wreck:1"),Target,new("obstacle"),StartFixture.Type(type))) });
            Assert.True(SightRules.IsClear(wreck,Origin,new(2,0)));
        }
        Assert.Equal(image,Image(state));
    }

    [Fact]
    public void Exact_edge_contacts_use_both_intermediate_hexes_and_existing_endpoint_map_only()
    {
        var s = Create(); var end = new Hex(1,1);
        foreach(var blocker in new Hex[] { new(1,0), new(0,1) })
        {
            var state = s.With(s.Data with { Cells = new(s.Data.Cells.Select(c => c.Hex == blocker ? c with { TerrainId = new("Forest") } : c)) });
            Assert.False(SightRules.IsClear(state,Origin,end)); Assert.False(SightRules.IsClear(state,end,Origin));
        }
        Assert.True(SightRules.IsClear(s,Origin,Origin));
        Assert.Throws<ArgumentException>(()=>SightRules.IsClear(s,Origin,new(-1,0)));
    }

    [Fact]
    public void Carried_infantry_uses_living_carriers_hex_even_when_disabled_but_carried_drones_have_no_origin()
    {
        foreach(var drone in new[] { false,true })
        {
            var s=Start(12); s=StartFixture.Mission(s,s.Mission with { InitialUnits = new(s.Mission.InitialUnits.Append(StartFixture.Carried("cargo",drone?14:4,"mover",drone?null:1))) });
            var state=Change(Create(s),u=>u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled,Option<RecoveryState>.Some(new RecoveryState.TerrainCase(new(StartFixture.A,2)))) });
            var image=Image(state); var query=SightRules.Areas(state,StartFixture.A,new("cargo"));
            if(drone) Assert.Equal(RuleFailureCode.ActorUnavailable,Assert.IsType<AreaQueryResult.Rejected>(query).Rejection.Code);
            else Assert.Equal(Origin,Assert.IsType<AreaResult.LineOfSightCase>(Assert.IsType<AreaQueryResult.Success>(query).Result).Origin);
            Assert.Equal(image,Image(state));
        }
        var enemy=Create(); Assert.Equal(RuleFailureCode.ActorUnavailable,Assert.IsType<AreaQueryResult.Rejected>(SightRules.Areas(enemy,StartFixture.B,Mover)).Rejection.Code);
    }

    [Fact]
    public void Pure_sight_areas_ignore_activity_phase_and_match_end_without_granting_observation_or_fire()
    {
        var state=Create(); var expected=SightRules.Areas(state,StartFixture.A,Mover); var image=Image(state);
        Assert.Equal(expected,SightRules.Areas(End(End(End(state))),StartFixture.A,Mover));
        var disabled=Change(state,u=>u with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled,Option<RecoveryState>.Some(new RecoveryState.TerrainCase(new(StartFixture.A,2)))) });
        Assert.Equal(expected,SightRules.Areas(disabled,StartFixture.A,Mover));
        var finished=state.With(state.Data with { Turn=new TurnState.FinishedCase(state.Stamp,new MatchOutcome.WinnerCase(StartFixture.B,state.Start.Profile.GoalCheck,Option<GoalId>.None)) });
        Assert.Equal(expected,SightRules.Areas(finished,StartFixture.A,Mover)); Assert.Equal(image,Image(state));
    }
}
