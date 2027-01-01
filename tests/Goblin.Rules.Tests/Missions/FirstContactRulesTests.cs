using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Goblin.Rules.Tests.Validation;
using Xunit;
using static Goblin.Rules.Tests.Movement.MovementFixture;

namespace Goblin.Rules.Tests.Missions;

public class FirstContactRulesTests
{
    private static readonly UnitId Defender = new("defender");
    private static readonly AbilityId Fire = new("fire");
    private static readonly Command EndPhase = new Command.EndPhaseCase();
    private static readonly Option<UnitId> AllUnits = Option<UnitId>.None;

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Vehicle_actions_replay_to_elimination_for_either_seat(bool aWins)
    {
        var winner = aWins ? StartFixture.A : StartFixture.B;
        var loser = aWins ? StartFixture.B : StartFixture.A;
        var start = Start();
        start = StartFixture.Mission(start, start.Mission with
        {
            Goal = new GoalDefinition.EliminationCase(new("goal"), StartFixture.S(StartFixture.A, StartFixture.B)),
            InitialUnits = StartFixture.S(StartFixture.Unit(Mover.Value, 5, winner, 0), StartFixture.Unit(Defender.Value, 6, loser, 3))
        });
        IRulesEngine engine = new FirstContactRules(new(start, coreType: null, droneType: null));
        var rng = new RngStart(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, 42, 54);
        var state = Assert.IsType<StartResult.CreatedCase>(engine.CreateMatch(start, rng)).State;
        var log = new List<(SeatId Seat, Command Command, Seq<GameEvent> Events, HostStateImage Image, ulong LogicalRolls, ulong RawDraws)>();

        void Play(SeatId seat, Command command)
        {
            var legal = Assert.IsType<LegalActionsQueryResult.Success>(engine.LegalActions(state, seat, AllUnits));
            Assert.Contains(command, legal.Result.Actions);
            var step = Applied(engine.Apply(state, seat, command));
            state = step.Next;
            var counters = Next(step).Data.Counters;
            log.Add((seat, command, step.Events, engine.Serialize(state), counters.LogicalRolls, counters.RawDraws));
        }

        if (!aWins)
            for (var phase = 0; phase < 3; phase++)
                Play(loser, EndPhase);

        var before = engine.Serialize(state);
        var moves = Assert.IsType<LegalActionsQueryResult.Success>(engine.LegalActions(state, winner, Option<UnitId>.Some(Mover))).Result;
        Assert.Equal(ActionCoverage.AtomicAndValidateCombinations, moves.Coverage);
        var movement = Assert.IsType<AreaResult.MovementCase>(Assert.IsType<AreaQueryResult.Success>(
            engine.QueryAreas(state, winner, new AreaRequest.MovementCase(Mover, MovementStage.Movement))).Result);
        var path = movement.Cells.Single(cell => cell.Hex == Target).Preview.Path;
        var move = Assert.Single(moves.Actions.OfType<Command.MoveCase>(), action => action.Path.Equals(path));
        var preview = Assert.IsType<MovementLegality.LegalCase>(engine.ValidateMove(state, winner, Mover, path)).Preview;
        Assert.Equal(Target, preview.End);
        Assert.Equal(before, engine.Serialize(state));
        Play(winner, move);
        Assert.Equal(preview.End, Assert.IsType<GameEvent.UnitMovedCase>(Assert.Single(log[^1].Events)).To);
        var spentMove = Assert.IsType<MovementLegality.IllegalCase>(engine.ValidateMove(state, winner, Mover, StartFixture.S(Origin)));
        Assert.Equal(RuleFailureCode.BudgetExceeded, spentMove.Rejection.Code);
        Assert.Equal(spentMove.Rejection, Assert.IsType<ApplyResult.RejectedCase>(
            engine.Apply(state, winner, new Command.MoveCase(Mover, StartFixture.S(Origin)))).Rejection);
        Assert.Empty(Assert.IsType<LegalActionsQueryResult.Success>(
            engine.LegalActions(state, winner, Option<UnitId>.Some(Mover))).Result.Actions);

        Play(winner, EndPhase);
        before = engine.Serialize(state);
        var shot = Assert.Single(Assert.IsType<LegalActionsQueryResult.Success>(
            engine.LegalActions(state, winner, Option<UnitId>.Some(Mover))).Result.Actions.OfType<Command.AttackCase>());
        var attack = Assert.IsType<AttackLegality.LegalCase>(engine.ValidateAttack(state, winner, shot.Contributions, shot.Target));
        var evaluation = Assert.IsType<PreviewEvaluation.CrtCase>(
            Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(Assert.Single(attack.Preview.Targets).Evaluation).Value);
        Assert.Equal(Option<OddsBand>.Some(OddsBand.TwoToOne), evaluation.Band);
        Assert.Equal(before, engine.Serialize(state));
        Play(winner, shot);
        Assert.Equal(winner, Assert.IsType<MatchOutcome.WinnerCase>(
            Assert.IsType<TurnState.FinishedCase>(engine.Summarize(state).Turn).Outcome).SeatId);
        Assert.Contains(log[^1].Events, e => e is GameEvent.MatchEndedCase);
        Assert.Equal(1UL, log[^1].LogicalRolls);
        Assert.Equal(1UL, log[^1].RawDraws);

        before = engine.Serialize(state);
        foreach (var command in new Command[] { move, shot, EndPhase })
            Assert.Equal(RuleFailureCode.MatchEnded, Assert.IsType<ApplyResult.RejectedCase>(engine.Apply(state, loser, command)).Rejection.Code);
        Assert.Equal(RuleFailureCode.MatchEnded, Assert.IsType<LegalActionsQueryResult.Rejected>(
            engine.LegalActions(state, winner, AllUnits)).Rejection.Code);
        var range = Assert.IsType<AreaResult.WeaponRangeCase>(Assert.IsType<AreaQueryResult.Success>(
            engine.QueryAreas(state, winner, new AreaRequest.WeaponRangeCase(Mover, Fire))).Result);
        Assert.Equal(Target, range.Origin);
        Assert.Contains(new Hex(3, 0), range.Cells);
        Assert.DoesNotContain(new Hex(4, 0), range.Cells);
        Assert.Equal(before, engine.Serialize(state));

        for (var run = 0; run < 2; run++)
        {
            var replay = Assert.IsType<StartResult.CreatedCase>(engine.CreateMatch(start, rng)).State;
            foreach (var entry in log)
            {
                var step = Applied(engine.Apply(replay, entry.Seat, entry.Command));
                Assert.Equal(entry.Events, step.Events);
                replay = step.Next;
                Assert.Equal(entry.Image, engine.Serialize(replay));
                Assert.Equal(entry.LogicalRolls, Next(step).Data.Counters.LogicalRolls);
                Assert.Equal(entry.RawDraws, Next(step).Data.Counters.RawDraws);
            }
        }
    }

    [Fact]
    public void Hazard_preview_is_pure_and_a_skimmer_can_move_again_in_gev()
    {
        var start = Start(10, GroundKind.Forest);
        IRulesEngine engine = new FirstContactRules(StartFixture.Bind(start));
        var rng = new RngStart(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, 42, 54);
        var state = Assert.IsType<StartResult.CreatedCase>(engine.CreateMatch(start, rng)).State;
        var before = engine.Serialize(state);
        var path = StartFixture.S(Target);
        var preview = Assert.IsType<MovementLegality.LegalCase>(engine.ValidateMove(state, StartFixture.A, Mover, path)).Preview;
        Assert.Single(preview.Risks);
        Assert.Equal(before, engine.Serialize(state));

        var step = Applied(engine.Apply(state, StartFixture.A, new Command.MoveCase(Mover, path)));
        Assert.Contains(step.Events, e => e is GameEvent.TerrainHazardCheckedCase);
        Assert.Equal(1UL, Next(step).Data.Counters.LogicalRolls);
        state = Applied(engine.Apply(step.Next, StartFixture.A, EndPhase)).Next;
        state = Applied(engine.Apply(state, StartFixture.A, EndPhase)).Next;
        var offered = Assert.IsType<LegalActionsQueryResult.Success>(
            engine.LegalActions(state, StartFixture.A, Option<UnitId>.Some(Mover))).Result.Actions;
        var move = Assert.Single(offered.OfType<Command.MoveCase>(), action => action.Path.Equals(StartFixture.S(Origin)));
        step = Applied(engine.Apply(state, StartFixture.A, move));
        Assert.Equal(Origin, Assert.IsType<GameEvent.UnitMovedCase>(Assert.Single(step.Events)).To);
        Assert.Equal(1UL, Next(step).Data.Counters.LogicalRolls);
    }

    [Fact]
    public void Attack_validation_and_apply_share_the_same_rejection()
    {
        var start = Start();
        IRulesEngine engine = new FirstContactRules(StartFixture.Bind(start));
        var rng = new RngStart(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, 42, 54);
        var state = Assert.IsType<StartResult.CreatedCase>(engine.CreateMatch(start, rng)).State;
        var shot = new Command.AttackCase(StartFixture.S(new Contribution(Mover, Fire, new FireMethod.DirectCase())), new TargetRef.UnitCase(Defender));

        void Reject(SeatId seat, RuleFailureCode code, Command.AttackCase attempt)
        {
            var before = engine.Serialize(state);
            var denied = Assert.IsType<AttackLegality.IllegalCase>(engine.ValidateAttack(state, seat, attempt.Contributions, attempt.Target));
            Assert.Equal(code, denied.Rejection.Code);
            Assert.Equal(denied.Rejection, Assert.IsType<ApplyResult.RejectedCase>(engine.Apply(state, seat, attempt)).Rejection);
            Assert.Equal(before, engine.Serialize(state));
        }

        Reject(StartFixture.B, RuleFailureCode.InactiveSeat, shot);
        Reject(StartFixture.A, RuleFailureCode.WrongPhase, shot);
        state = Applied(engine.Apply(state, StartFixture.A, EndPhase)).Next;
        Reject(StartFixture.A, RuleFailureCode.InvalidContributionSet, shot with { Contributions = Seq<Contribution>.Empty });
        Reject(StartFixture.A, RuleFailureCode.OutOfRange, shot);
        var special = shot with { Target = new TargetRef.HexCase(Target) };
        Reject(StartFixture.A, RuleFailureCode.ProfileActionUnsupported, special);
    }
}
