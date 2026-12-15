using System.Security.Cryptography;
using Goblin.Contracts;

namespace Goblin.Rules.State;

/// <summary>Open-profile projection only. Does not execute a step, refire triggers or project initialEvents.</summary>
internal static class StateProjection
{
    private static Fact<T> Known<T>(T value) => new Fact<T>.KnownCase(value);
    private static Fact<T> Na<T>() => new Fact<T>.NotApplicableCase();
    internal static PlayerView Project(RulesState state, MatchId match, SeatId seat)
    {
        if (!state.Data.BoundaryComplete) throw new InvalidStateException("boundaryComplete");
        if (!state.Start.Mission.Seats.Any(s => s.Id == seat)) throw new ArgumentException("Unknown seat.", nameof(seat));
        var d = state.Data;
        var waves = d.Waves.OrderBy(w => w.Id.Value, StringComparer.Ordinal).Select(w => { var definition = state.Start.Mission.Waves.Single(m => m.Id == w.Id); return new WaveView(w.Id, Known(definition.Owner), Known(w.Status), Known(definition.Earliest), Known(w.Released), Known(w.Attempts), Known(w.NextAttempt), Known(definition.Units)); });
        var limit = d.Limit is Option<MissionTurnLimit>.SomeCase l ? Option<TurnLimitView>.Some(new(l.Value.MaximumRounds, d.CompletedRounds, l.Value.MaximumRounds - d.CompletedRounds)) : Option<TurnLimitView>.None;
        return new(match, seat, state.Version, state.Start.Profile.Id, d.Turn, d.Cells, new(d.Units.Select(u => Unit(state, u))),
            new(d.Wrecks.Select(w => new WreckView(w.Id, w.Hex, w.SourceUnitId, Known(w.SourceType)))), new(waves), Known(limit),
            Goal(state),
            new(d.Ruins.Select(r => new RuinView(r.Id, r.Hex, r.SourceUnitId, Known(r.SourceType)))));
    }
    internal static GoalView Goal(RulesState state)
    {
        var d = state.Data;
        var coreId = state.Start.Mission.Goal switch { GoalDefinition.CoreCase c => Option<UnitId>.Some(c.CoreId), GoalDefinition.CoreAndDefendersCase c => Option<UnitId>.Some(c.CoreId), _ => Option<UnitId>.None };
        var coreAlive = coreId is Option<UnitId>.SomeCase id ? Option<bool>.Some(d.Units.Any(u => u.Id == id.Value && state.Activity(u) != UnitActivity.Destroyed)) : Option<bool>.None;
        var troops = state.Start.Mission.Seats.OrderBy(s => s.Id.Value, StringComparer.Ordinal).Select(s => new SeatTroopCount(s.Id, checked((uint)d.Units.Count(u => u.Owner == s.Id && state.Activity(u) != UnitActivity.Destroyed && state.Definition(u).Category != UnitCategory.Building))));
        var outcome = d.Turn is TurnState.FinishedCase finished ? Option<MatchOutcome>.Some(finished.Outcome) : Option<MatchOutcome>.None;
        return new(Known(ContractJson.DeserializeHost<GoalDefinition>(ContractJson.SerializeHost(state.Start.Mission.Goal))), Known(new GoalProgress(coreAlive, new(troops), outcome)));
    }
    internal static Digest Hash(PlayerView view)
    {
        var bytes = ContractJson.SerializePublic(view); var prefix = "goblin.view.v1\n"u8;
        var input = new byte[prefix.Length + bytes.Length]; prefix.CopyTo(input); bytes.CopyTo(input, prefix.Length);
        return new(Convert.ToHexStringLower(SHA256.HashData(input)));
    }
    private static UnitView Unit(RulesState state, RuleUnit u)
    {
        var type = state.Definition(u); var system = type.Damage is DamageDefinition.SystemCase sd ? state.Start.Systems.Single(s => s.Id == sd.SystemTypeId) : null;
        var abilities = type.Weapons.Select(a =>
        {
            var w = state.Start.Weapons.Single(w => w.Id == a.WeaponTypeId); var use = u.WeaponUse.Single(w => w.AbilityId == a.Id);
            var remaining = w.UsesPerActivation - use.UsesConsumed;
            if (use.Ammunition is AmmunitionState.MissionRemainingCase ammo) remaining = Math.Min(remaining, ammo.Count);
            if (u.Condition is UnitCondition.SystemCase sc && system is not null)
            {
                var slot = system.Components.OfType<ComponentDefinition.WeaponCase>().Single(c => c.Slot.AbilityId == a.Id).Slot;
                if (((ComponentState.WeaponCase)sc.Modules.Single(m => Id(m) == slot.Id)).Life != ModuleLife.Intact) remaining = 0;
            }
            return new AbilityView(a.Id, Known((ulong)Magnitude(w.Attack, u.Condition)), Known(w.Range), Known(remaining), Known(use.Ammunition));
        });
        var components = system is null ? Seq<ComponentDefenseView>.Empty : new Seq<ComponentDefenseView>(system.Components.Select(c => c switch
        {
            ComponentDefinition.WeaponCase w => new ComponentDefenseView(w.Slot.Id, Known(((Option<uint>.SomeCase)state.Start.Weapons.Single(d => d.Id == w.Slot.WeaponTypeId).ComponentDefense).Value)),
            ComponentDefinition.ToolCase t => new(t.Slot.Id, Known(t.Slot.Defense)),
            ComponentDefinition.BayCase b => new(b.Slot.Id, Known(b.Slot.Defense)),
            _ => throw new InvalidOperationException()
        }));
        var stats = new UnitStatsView(type.Defense is DefenseModel.ScalarCase defense ? Known(Magnitude(defense.Value, u.Condition)) : Na<uint>(),
            Known(Budget(type.Movement, u.Condition, false)), type.GevEligible ? Known(Budget(type.Movement, u.Condition, true)) : Na<uint>(), new(abilities), components);
        var passenger = state.Start.UnitDefinitions.Any(d => d.CargoPolicy is Option<CargoDefinition>.SomeCase c && c.Value.AllowedTypes.Contains(u.TypeId));
        return new(u.Id, Known(u.TypeId), Known(u.Owner), Known(u.Location), Known(u.Condition), Known(u.WeaponUse), passenger ? Known(u.TransportTiming) : Na<TransportTiming>(),
            type.Engineering is Option<EngineeringDefinition>.SomeCase ? Known(u.Material) : Na<uint>(), Known(state.Activity(u)), Known(u.MovementUse),
            type.Engineering is Option<EngineeringDefinition>.SomeCase ? Known(u.EngineeringUse) : Na<EngineeringUse>(), Known(stats),
            type.CargoPolicy is Option<CargoDefinition>.SomeCase ? Known(u.CarrierUse) : Na<CarrierUse>());
    }
    internal static ComponentId Id(ComponentState c) => c switch { ComponentState.WeaponCase w => w.Id, ComponentState.ToolCase t => t.Id, ComponentState.BayCase b => b.Id, _ => throw new InvalidOperationException() };
    internal static uint Magnitude(Magnitude m, UnitCondition condition) => m switch { Contracts.Magnitude.ConstantCase c => c.Value, Contracts.Magnitude.CurrentSquadsCase when condition is UnitCondition.SquadsCase s => s.Current, _ => throw new InvalidOperationException() };
    internal static uint Budget(MovementBudget m, UnitCondition condition, bool gev) => m switch
    {
        MovementBudget.NoMoveCase => 0,
        MovementBudget.OnePhaseCase o when !gev => o.Movement,
        MovementBudget.TwoPhasesCase t => gev ? t.Gev : t.Movement,
        MovementBudget.ByTreadsCase t when condition is UnitCondition.SystemCase s && !gev => t.Bands.Single(b => s.Treads >= b.Minimum && s.Treads <= b.Maximum).Movement,
        _ => throw new InvalidOperationException()
    };
}
