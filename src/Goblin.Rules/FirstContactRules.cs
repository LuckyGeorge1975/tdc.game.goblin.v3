using Goblin.Contracts;
using Goblin.Rules.Combat;
using Goblin.Rules.Geometry;
using Goblin.Rules.Missions;
using Goblin.Rules.Movement;
using Goblin.Rules.State;
using Goblin.Rules.Validation;

namespace Goblin.Rules;

/// <summary>Rules operations for the regular-vehicle First Contact slice.</summary>
internal sealed class FirstContactRules(StartRulesBinding binding) : IRulesEngine
{
    private readonly MatchFactory factory = new(binding);
    private readonly StateCodec codec = new(binding);
    private readonly StartSnapshotValidator validator = new(binding);

    public StartResult CreateMatch(StartSnapshot snapshot, RngStart rngStart) => factory.CreateMatch(snapshot, rngStart);
    public Seq<ValidationIssue> ValidateStart(StartSnapshot snapshot) => validator.Validate(snapshot);
    public HostStateImage Serialize(MatchState state) => codec.Serialize(State(state));
    public StartResult Deserialize(HostStateImage image, StartSnapshot snapshot) => factory.Deserialize(image, snapshot);

    public MatchSummary Summarize(MatchState state)
    {
        var current = State(state);
        return new(current.Version, current.Data.Turn);
    }

    public ApplyResult Apply(MatchState state, SeatId seat, Command command)
    {
        var current = State(state);
        return command switch
        {
            Command.MoveCase move => MoveRules.Apply(current, seat, move.UnitId, move.Path),
            Command.EndPhaseCase => TurnFlow.EndPhase(current, seat),
            Command.AttackCase attack => ApplyAttack(current, seat, attack),
            _ => new ApplyResult.RejectedCase(ActionGate(current, seat) ?? Failure(RuleFailureCode.ProfileActionUnsupported))
        };
    }

    public ApplyResult ApplySystem(MatchState state, SystemCommand command) =>
        TurnFlow.TimeExpired(State(state), ((SystemCommand.TimeExpiredCase)command).Token);

    public MovementLegality ValidateMove(MatchState state, SeatId seat, UnitId unitId, Seq<Hex> path) =>
        MoveRules.Validate(State(state), seat, unitId, path);

    public MovementLegality ValidateRam(MatchState state, SeatId seat, UnitId unitId, UnitId targetId, Seq<Hex> path) =>
        new MovementLegality.IllegalCase(ActionGate(State(state), seat) ?? Failure(RuleFailureCode.ProfileActionUnsupported));

    public AttackLegality ValidateAttack(MatchState state, SeatId seat, Seq<Contribution> contributions, TargetRef target)
    {
        var current = State(state);
        if (ActionGate(current, seat) is { } denied) return new AttackLegality.IllegalCase(denied);
        if (current.Stamp.Phase != Phase.Fire) return new AttackLegality.IllegalCase(Failure(RuleFailureCode.WrongPhase));
        if (!Supports(current, CommandKind.Attack)) return new AttackLegality.IllegalCase(Failure(RuleFailureCode.ProfileActionUnsupported));
        if (contributions.Count == 0 || contributions.Select(c => (c.UnitId, c.AbilityId)).Distinct().Count() != contributions.Count)
            return new AttackLegality.IllegalCase(Failure(RuleFailureCode.InvalidContributionSet));
        if (target is TargetRef.HexCase)
            return new AttackLegality.IllegalCase(Failure(RuleFailureCode.ProfileActionUnsupported));

        return DirectFire.Validate(current, seat, contributions, target);
    }

    private ApplyResult ApplyAttack(RulesState state, SeatId seat, Command.AttackCase attack)
    {
        var check = ValidateAttack(state, seat, attack.Contributions, attack.Target);
        if (check is AttackLegality.IllegalCase denied) return new ApplyResult.RejectedCase(denied.Rejection);
        return DirectFire.Resolve(state, attack.Contributions, attack.Target,
            ((AttackLegality.LegalCase)check).Preview);
    }

    public AreaQueryResult QueryAreas(MatchState state, SeatId seat, AreaRequest request)
    {
        var current = State(state);
        return request switch
        {
            AreaRequest.MovementCase movement => MoveRules.Areas(current, seat, movement.UnitId, movement.Stage),
            AreaRequest.LineOfSightCase sight => SightRules.Areas(current, seat, sight.UnitId),
            AreaRequest.WeaponRangeCase range => WeaponRange(current, seat, range),
            _ => throw new ArgumentOutOfRangeException(nameof(request))
        };
    }

    private static AreaQueryResult WeaponRange(RulesState state, SeatId seat, AreaRequest.WeaponRangeCase request)
    {
        MoveRules.Stable(state);
        var unit = state.Data.Units.SingleOrDefault(u => u.Id == request.UnitId && u.Owner == seat);
        if (unit is null || state.Activity(unit) == UnitActivity.Destroyed || unit.Location is not UnitLocation.MapCellCase origin)
            return new AreaQueryResult.Rejected(Failure(RuleFailureCode.ActorUnavailable, new FailureDetails.ActorCase(request.UnitId)));
        var ability = state.Definition(unit).Weapons.SingleOrDefault(w => w.Id == request.AbilityId);
        if (ability is null)
            return new AreaQueryResult.Rejected(Failure(RuleFailureCode.AbilityUnavailable, new FailureDetails.AbilityCase(unit.Id, request.AbilityId)));
        var radius = state.Binding.Weapons[ability.WeaponTypeId].Range;
        var cells = state.Data.Cells.Where(c => HexCoordinates.Distance(origin.Hex, c.Hex) <= radius).Select(c => c.Hex);
        return new AreaQueryResult.Success(new AreaResult.WeaponRangeCase(unit.Id, ability.Id, origin.Hex, new(cells)));
    }

    public LegalActionsQueryResult LegalActions(MatchState state, SeatId seat, Option<UnitId> unitId)
    {
        var current = State(state);
        if (ActionGate(current, seat) is { } denied) return new LegalActionsQueryResult.Rejected(denied);
        var units = current.Data.Units.Where(u => u.Owner == seat && current.Activity(u) == UnitActivity.Active &&
            u.Location is UnitLocation.MapCellCase);
        var actions = new List<Command>();
        if (unitId is Option<UnitId>.SomeCase selected)
        {
            var unit = current.Data.Units.SingleOrDefault(u => u.Id == selected.Value && u.Owner == seat);
            if (unit is null || current.Activity(unit) == UnitActivity.Destroyed)
                return new LegalActionsQueryResult.Rejected(Failure(RuleFailureCode.ActorUnavailable, new FailureDetails.ActorCase(selected.Value)));
            units = units.Where(u => u.Id == selected.Value);
        }
        else if (Supports(current, CommandKind.EndPhase))
        {
            actions.Add(new Command.EndPhaseCase());
        }

        if (current.Stamp.Phase == Phase.Fire)
        {
            if (Supports(current, CommandKind.Attack))
                foreach (var actor in units)
                foreach (var ability in current.Definition(actor).Weapons)
                foreach (var target in AtomicTargets(current, seat))
                foreach (var method in AtomicFireMethods(current, actor, ability))
                {
                    var shot = new Command.AttackCase(new([new(actor.Id, ability.Id, method)]), target);
                    if (ValidateAttack(current, seat, shot.Contributions, shot.Target) is AttackLegality.LegalCase)
                        actions.Add(shot);
                }
        }
        else if (Supports(current, CommandKind.Move))
        {
            var stage = current.Stamp.Phase == Phase.Gev ? MovementStage.Gev : MovementStage.Movement;
            foreach (var actor in units)
            {
                if (MoveRules.Areas(current, seat, actor.Id, stage) is not AreaQueryResult.Success { Result: AreaResult.MovementCase area })
                    continue;
                foreach (var cell in area.Cells)
                    if (ValidateMove(current, seat, actor.Id, cell.Preview.Path) is MovementLegality.LegalCase)
                        actions.Add(new Command.MoveCase(actor.Id, cell.Preview.Path));
            }
        }

        return new LegalActionsQueryResult.Success(new(new(actions), ActionCoverage.AtomicAndValidateCombinations));
    }

    private static IEnumerable<TargetRef> AtomicTargets(RulesState state, SeatId seat)
    {
        foreach (var enemy in state.Data.Units.Where(u => u.Owner != seat && state.Activity(u) != UnitActivity.Destroyed &&
            u.Location is UnitLocation.MapCellCase))
        {
            if (enemy.Condition is not UnitCondition.SystemCase system)
            {
                yield return new TargetRef.UnitCase(enemy.Id);
                continue;
            }

            if (system.Treads > 0 && state.Binding.TreadFire is not null)
                yield return new TargetRef.TreadsCase(enemy.Id);
            foreach (var component in system.Modules)
                yield return new TargetRef.ComponentCase(enemy.Id, StateProjection.Id(component));
        }
    }

    private static IEnumerable<FireMethod> AtomicFireMethods(RulesState state, RuleUnit actor, AbilityDefinition ability)
    {
        yield return new FireMethod.DirectCase();
        if (state.Binding.Weapons[ability.WeaponTypeId].Delivery is not WeaponDelivery.SpotterFireCase) yield break;
        foreach (var spotter in state.Data.Units.Where(u => u.Id != actor.Id && u.Owner == actor.Owner &&
            state.Activity(u) == UnitActivity.Active && u.Location is UnitLocation.MapCellCase))
            yield return new FireMethod.SpottedCase(spotter.Id);
    }

    private RulesState State(MatchState state) =>
        state is RulesState rules && ReferenceEquals(rules.Binding, binding)
            ? rules : throw new ArgumentException("Expected a state from the bound rules package.", nameof(state));

    private static bool Supports(RulesState state, CommandKind kind) => state.Start.Profile.CommandKinds.Contains(kind);

    private static Rejection? ActionGate(RulesState state, SeatId seat)
    {
        MoveRules.Stable(state);
        if (state.Data.Turn is TurnState.FinishedCase) return Failure(RuleFailureCode.MatchEnded);
        return state.Stamp.ActiveSeat == seat ? null : Failure(RuleFailureCode.InactiveSeat);
    }

    private static Rejection Failure(RuleFailureCode code, FailureDetails? details = null) =>
        new(code, Option<RuleRef>.None, details ?? new FailureDetails.NoneCase());
}
