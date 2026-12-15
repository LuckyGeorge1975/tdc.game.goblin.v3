using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Goblin.Rules.Validation;

namespace Goblin.Rules.State;

// All members are immutable contract values or defensive Seq copies; no client view is stored as truth.
internal sealed class RulesState(StartRulesBinding binding, StartSnapshot start, ulong version, StateData data) : MatchState
{
    internal StartRulesBinding Binding { get; } = binding;
    internal StartSnapshot Start { get; } = start;
    internal ulong Version { get; } = version;
    internal StateData Data { get; } = data with
    {
        Activations = new(data.Activations.OrderBy(a => a.SeatId.Value, StringComparer.Ordinal)),
        Cells = new(data.Cells.OrderBy(c => c.Hex.R).ThenBy(c => c.Hex.Q)),
        Units = new(data.Units.OrderBy(u => u.Id.Value, StringComparer.Ordinal).Select(u => u with
        {
            WeaponUse = new(u.WeaponUse.OrderBy(w => w.AbilityId.Value, StringComparer.Ordinal)),
            MovementUse = new(u.MovementUse.OrderBy(m => m.Stage.ToString(), StringComparer.Ordinal)),
            Condition = u.Condition is UnitCondition.SystemCase system ? system with { Modules = new(system.Modules.OrderBy(m => StateProjection.Id(m).Value, StringComparer.Ordinal)) } : u.Condition
        })),
        Wrecks = new(data.Wrecks.OrderBy(w => w.Id.Value, StringComparer.Ordinal)),
        Ruins = new(data.Ruins.OrderBy(w => w.Id.Value, StringComparer.Ordinal)),
        EmergencyStacks = new(data.EmergencyStacks.OrderBy(s => s.Hex.R).ThenBy(s => s.Hex.Q).Select(s => s with { Members = new(s.Members.OrderBy(i => i.Value, StringComparer.Ordinal)) }))
    };
    internal RulesState With(StateData data, ulong? version = null) => new(Binding, Start, version ?? Version, data);
    internal ulong Activation(SeatId seat) => Data.Activations.Single(a => a.SeatId == seat).Number;
    internal bool Ready(SeatId owner, Readiness readiness) => readiness is Readiness.ReadyCase || readiness is Readiness.FromCase f && f.Activation.SeatId == owner && f.Activation.Number <= Activation(owner);
    internal TurnStamp Stamp => Data.Turn switch { TurnState.RunningCase r => r.Stamp, TurnState.FinishedCase f => f.LastStamp, _ => throw new InvalidOperationException() };
    internal UnitDefinition Definition(RuleUnit unit) => Start.UnitDefinitions.Single(d => d.Id == unit.TypeId);
    internal UnitActivity Activity(RuleUnit unit) => unit.Condition switch
    {
        UnitCondition.SquadsCase s => s.Current == 0 ? UnitActivity.Destroyed : UnitActivity.Active,
        UnitCondition.FixedInfantryCase s => s.Stages == 0 ? UnitActivity.Destroyed : UnitActivity.Active,
        UnitCondition.DisablingCase s => s.Status,
        UnitCondition.SystemCase s => s.EnvironmentLoss is Option<EnvironmentLoss>.SomeCase || s.Treads == 0 &&
            s.Modules.All(m => m switch { ComponentState.WeaponCase w => w.Life != ModuleLife.Intact, ComponentState.ToolCase t => t.Destroyed, ComponentState.BayCase => true, _ => false })
                ? UnitActivity.Destroyed : UnitActivity.Active,
        _ => throw new InvalidOperationException()
    };
}

internal sealed record SeatActivation(SeatId SeatId, ulong Number);
internal sealed record RuleUnit(UnitId Id, UnitTypeId TypeId, SeatId Owner, UnitLocation Location, UnitCondition Condition,
    Seq<WeaponUse> WeaponUse, TransportTiming TransportTiming, uint Material, Seq<MovementUse> MovementUse,
    EngineeringUse EngineeringUse, CarrierUse CarrierUse);
internal sealed record RuleWave(WaveId Id, WaveStatus Status, bool Released, uint Attempts, Option<ActivationRef> NextAttempt);
internal sealed record TriggerMark(TriggerId Id, bool Fired);
internal sealed record RuleWreck(WreckId Id, Hex Hex, UnitId SourceUnitId, UnitTypeId SourceType);
internal sealed record RuleRuin(RuinId Id, Hex Hex, UnitId SourceUnitId, UnitTypeId SourceType);
internal sealed record EmergencyStack(Hex Hex, UnitId CarrierId, Seq<UnitId> Members);
internal sealed record StateCounters(ulong Attack, ulong Effect, ulong Wreck, ulong Ruin, ulong RawDraws, ulong LogicalRolls);
internal sealed record StateData(TurnState Turn, Seq<SeatActivation> Activations, Seq<TerrainCell> Cells, Seq<RuleUnit> Units,
    Seq<RuleWave> Waves, Seq<TriggerMark> Triggers, Option<MissionTurnLimit> Limit, ulong CompletedRounds,
    Seq<RuleWreck> Wrecks, Seq<RuleRuin> Ruins, Seq<EmergencyStack> EmergencyStacks,
    RngState Rng, ulong StreamId, StateCounters Counters, bool BoundaryComplete);

internal static class StateInitializer
{
    /// <summary>Internal standard setup after activation-1 rights allocation; #86 must finish C1-START before publishing Created/Snapshot0.</summary>
    internal static RulesState Prepare(StartRulesBinding binding, StartSnapshot start, Pcg32 rng, ulong streamId)
    {
        if (new StartSnapshotValidator(binding).Validate(start).Count != 0) throw new ArgumentException("Start must pass independent data validation.", nameof(start));
        if (Pcg32.Restore(rng.Capture(), streamId) is not RngCreation.Ready) throw new ArgumentException("RNG/stream mismatch.", nameof(rng));
        var units = start.Mission.InitialUnits.Select(u => PrepareUnit(start, u, 1));
        var seat = start.Mission.StartingSeat;
        var data = new StateData(new TurnState.RunningCase(new TurnStamp(seat, Phase.Movement, 1, 1)),
            new(start.Mission.Seats.Select(s => new SeatActivation(s.Id, s.Id == seat ? 1UL : 0UL))), start.Mission.Cells, new(units),
            new(start.Mission.Waves.Select(w => new RuleWave(w.Id, WaveStatus.Pending, w.Release is WaveRelease.AutomaticCase, 0,
                w.Release is WaveRelease.AutomaticCase ? Option<ActivationRef>.Some(w.Earliest) : Option<ActivationRef>.None))),
            new(start.Mission.Triggers.Select(t => new TriggerMark(t.Id, false))), start.Mission.TurnLimit, 0,
            Seq<RuleWreck>.Empty, Seq<RuleRuin>.Empty, Seq<EmergencyStack>.Empty, rng.Capture(), streamId, new(0, 0, 0, 0, 0, 0), false);
        var state = new RulesState(binding, start, 0, data); StateIntegrity.Ensure(state, allowUnsettled: true); return state;
    }

    internal static RuleUnit PrepareUnit(StartSnapshot start, InitialUnit unit, ulong activation)
    {
        var type = start.UnitDefinitions.Single(d => d.Id == unit.TypeId);
        var reference = new ActivationRef(unit.Owner, activation);
        UnitCondition condition = type.Damage switch
        {
            DamageDefinition.SquadsCase => new UnitCondition.SquadsCase(((Option<uint>.SomeCase)unit.Squads).Value),
            DamageDefinition.FixedInfantryCase f => new UnitCondition.FixedInfantryCase(f.InitialStages),
            DamageDefinition.DisablingCase => new UnitCondition.DisablingCase(UnitActivity.Active, Option<RecoveryState>.None),
            DamageDefinition.SystemCase s => System(start.Systems.Single(d => d.Id == s.SystemTypeId)),
            _ => throw new InvalidOperationException()
        };
        var weapons = type.Weapons.Select(a =>
        {
            var w = start.Weapons.Single(d => d.Id == a.WeaponTypeId);
            AmmunitionState ammo = w.Supply is FireSupply.MissionLimitedCase l ? new AmmunitionState.MissionRemainingCase(l.Initial) : new AmmunitionState.MissionUnlimitedCase();
            return new WeaponUse(a.Id, reference, 0, ammo, Option<TargetRef>.None);
        });
        Seq<MovementUse> movement = new(type.GevEligible ? new[] { new MovementUse(MovementStage.Movement, reference, 0, 0), new MovementUse(MovementStage.Gev, reference, 0, 0) } : [new MovementUse(MovementStage.Movement, reference, 0, 0)]);
        var location = unit.Placement switch
        {
            InitialPlacement.MapCellCase m => (UnitLocation)new UnitLocation.MapCellCase(m.Hex),
            InitialPlacement.CarriedByCase c => new UnitLocation.CarriedByCase(c.CarrierId, c.Mount),
            _ => throw new ArgumentException("Pending units are not live state.")
        };
        return new(unit.Id, unit.TypeId, unit.Owner, location, condition, new(weapons), new(new PastActivation.NeverCase(), new PastActivation.NeverCase(), new Readiness.ReadyCase()),
            type.Engineering is Option<EngineeringDefinition>.SomeCase e ? e.Value.Material.Initial : 0, movement, new(new PastActivation.NeverCase()), new(reference, 0));
    }
    private static UnitCondition System(SystemDefinition definition) => new UnitCondition.SystemCase(definition.InitialTreads,
        new(definition.Components.Select(c => c switch
        {
            ComponentDefinition.WeaponCase w => (ComponentState)new ComponentState.WeaponCase(w.Slot.Id, ModuleLife.Intact, new Readiness.ReadyCase()),
            ComponentDefinition.ToolCase t => new ComponentState.ToolCase(t.Slot.Id, false, new Readiness.ReadyCase()),
            ComponentDefinition.BayCase b => new ComponentState.BayCase(b.Slot.Id, false, new Readiness.ReadyCase()),
            _ => throw new InvalidOperationException()
        })), Option<EnvironmentLoss>.None);
}
