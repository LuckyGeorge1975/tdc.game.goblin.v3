using System.Globalization;
using Goblin.Contracts;
using Goblin.Rules.State;
using Goblin.Rules.Validation;

namespace Goblin.Rules.Missions;

internal sealed partial class BoundaryWork
{
    private void Terrain(MissionTrigger trigger, uint index, TriggerAction.ChangeTerrainCase action)
    {
        var cell = State.Data.Cells.Single(c => c.Hex == action.Hex);
        var from = action.Transition switch
        {
            MissionTerrainTransition.ForestToOpen => GroundKind.Forest,
            MissionTerrainTransition.RubbleToOpen => GroundKind.Rubble,
            MissionTerrainTransition.CraterToOpen => GroundKind.Crater,
            MissionTerrainTransition.OpenToRubble => GroundKind.Open,
            MissionTerrainTransition.BridgeToRiver => GroundKind.Bridge,
            _ => throw new InvalidOperationException()
        };
        if (State.Start.Terrain.Single(t => t.Id == cell.TerrainId).Ground != from)
        { Events.Add(new GameEvent.TriggerActionSkippedCase(trigger.Id, index, action.Hex, TerrainActionSkipReason.GroundChanged)); return; }
        var to = action.Transition == MissionTerrainTransition.BridgeToRiver ? GroundKind.River : action.Transition == MissionTerrainTransition.OpenToRubble ? GroundKind.Rubble : GroundKind.Open;
        // Trusted composition has one definition per ground; start validation checks target availability.
        var target = State.Binding.TerrainByGround[to];
        var changed = cell with { TerrainId = target.Id };
        Change(State.Data with { Cells = new(State.Data.Cells.Select(c => c.Hex == changed.Hex ? changed : c)) });
        Events.Add(new GameEvent.TerrainChangedCase(changed));
        if (action.Transition == MissionTerrainTransition.BridgeToRiver) Collapse(action.Hex, target, new EffectCause.MissionActionCase(trigger.Id, index, trigger.Rule), trigger.Rule);
    }
    private void Collapse(Hex hex, TerrainDefinition river, EffectCause cause, RuleRef rule)
    {
        Events.Add(new GameEvent.BridgeCollapsedCase(hex, cause));
        var roots = State.Data.Units.Where(u => u.Location is UnitLocation.MapCellCase m && m.Hex == hex && State.Activity(u) != UnitActivity.Destroyed && !PlacementRules.CanStand(State.Definition(u), river)).ToArray();
        var environment = new EnvironmentLoss.BridgeCollapseCase(hex);
        foreach (var u in roots) Destroy(u, new EffectCause.EnvironmentCase(environment), environment);
        // Direct environmental losses are complete before cargo consequences; no second hit and no random draw.
        foreach (var carrier in roots)
        {
            var passengers = State.Data.Units.Where(u => u.Location is UnitLocation.CarriedByCase c && c.CarrierId == carrier.Id && State.Activity(u) != UnitActivity.Destroyed).ToArray();
            foreach (var passenger in passengers)
            {
                var cargo = ((Option<CargoDefinition>.SomeCase)State.Definition(carrier).CargoPolicy).Value;
                Destroy(passenger, new EffectCause.ConsequentialCase(new LossCause.CarrierLostCase(carrier.Id), cargo.LossRule), null);
            }
        }
        foreach (var wreck in State.Data.Wrecks.Where(w => w.Hex == hex)) Events.Add(new GameEvent.WreckRemovedCase(wreck.Id, rule, RemnantRemovalReason.BridgeCollapse));
        foreach (var ruin in State.Data.Ruins.Where(r => r.Hex == hex)) Events.Add(new GameEvent.RuinRemovedCase(ruin.Id, RemnantRemovalReason.BridgeCollapse, rule));
        Change(State.Data with
        {
            Wrecks = new(State.Data.Wrecks.Where(w => w.Hex != hex)), Ruins = new(State.Data.Ruins.Where(r => r.Hex != hex)),
            EmergencyStacks = new(State.Data.EmergencyStacks.Select(s => s with { Members = new(s.Members.Where(id => State.Activity(State.Data.Units.Single(u => u.Id == id)) != UnitActivity.Destroyed)) }).Where(s => s.Members.Count > 0))
        });
    }
    private void Destroy(RuleUnit unit, EffectCause cause, EnvironmentLoss? environment)
    {
        UnitCondition condition = unit.Condition switch
        {
            UnitCondition.SquadsCase s => s with { Current = 0 },
            UnitCondition.FixedInfantryCase f => f with { Stages = 0 },
            UnitCondition.DisablingCase => new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None),
            UnitCondition.SystemCase s when environment is not null => s with { EnvironmentLoss = Option<EnvironmentLoss>.Some(environment) },
            _ => throw new InvalidOperationException("Unsupported environmental recipient.")
        };
        Unit(unit with { Condition = condition });
        var counters = State.Data.Counters; var number = checked(counters.Effect + 1);
        Change(State.Data with { Counters = counters with { Effect = number } });
        Events.Add(new GameEvent.UnitDestroyedCase(new EffectId("effect:" + number.ToString(CultureInfo.InvariantCulture)), unit.Id, cause));
        // River losses create no wreck/ruin, and never award material.
    }
}
