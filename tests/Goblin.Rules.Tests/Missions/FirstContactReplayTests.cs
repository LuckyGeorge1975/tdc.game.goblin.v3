using System.Diagnostics;
using Goblin.Content.FirstContact;
using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Xunit;

namespace Goblin.Rules.Tests.Missions;

public sealed class FirstContactReplayTests(ITestOutputHelper output)
{
    private const int RoundLimit = 64;
    private static readonly Command EndPhase = new Command.EndPhaseCase();

    [Fact]
    public void CatalogMissionRepeatsFromTheSealedStart()
    {
        var clock = Stopwatch.StartNew();
        var reference = FirstContactCatalog.Reference;
        var start = FirstContactMission.CreateSnapshot(reference);
        IRulesEngine engine = new FirstContactRules(new(reference, coreType: null, droneType: null));
        var rng = new RngStart(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, 42, 54);
        Assert.Empty(engine.ValidateStart(start));

        RulesState Create() => (RulesState)Assert.IsType<StartResult.CreatedCase>(engine.CreateMatch(start, rng)).State;

        var initial = Create();
        var (expected, end) = Play(engine, initial);
        var (actual, repeatedEnd) = Play(engine, Create());
        Assert.Equal(expected, actual);
        Assert.Equal(end.Data.Turn, repeatedEnd.Data.Turn);

        // Independently validate the recorded commands on two fresh starts without the selection policy.
        for (var run = 0; run < 2; run++)
        {
            var replay = Create();
            Assert.Equal(engine.Serialize(initial).StateHash, engine.Serialize(replay).StateHash);
            foreach (var entry in expected)
            {
                Assert.Equal(replay.Stamp.ActiveSeat, entry.Seat);
                Assert.Contains(entry.Command, Actions(engine, replay, entry.Seat, Option<UnitId>.None));
                (replay, var step) = Apply(engine, replay, entry.Seat, entry.Command);
                Assert.Equal(entry, step);
            }
            Assert.Equal(end.Data.Turn, replay.Data.Turn);
        }

        output.WriteLine($"{expected.Count} Befehle, {expected.Sum(step => step.Events.Count)} Ereignisse, "
            + $"{end.Data.Counters.LogicalRolls} Würfe, {end.Data.Counters.RawDraws} Rohziehungen, "
            + $"Runde {end.Stamp.Round}, {end.Data.Turn}, {clock.Elapsed.TotalSeconds:F2} s");
        var finish = Assert.IsType<TurnState.FinishedCase>(end.Data.Turn);
        var winner = Assert.IsType<MatchOutcome.WinnerCase>(finish.Outcome);
        Assert.Equal(Option<GoalId>.Some(new("eliminate-opponent")), winner.GoalId);
        Assert.Equal(new SeatId("B"), winner.SeatId);
        Assert.Equal(14UL, finish.LastStamp.Round);
        Assert.Equal(170, expected.Count);
        Assert.Equal(221, expected.Sum(step => step.Events.Count));
        Assert.Equal(39UL, end.Data.Counters.LogicalRolls);
        Assert.Equal(39UL, end.Data.Counters.RawDraws);
        Assert.Contains(expected[^1].Events, e => e is GameEvent.MatchEndedCase);
    }

    private static (List<Step> Log, RulesState End) Play(IRulesEngine engine, RulesState state)
    {
        var log = new List<Step>();
        void Record(SeatId seat, Command command)
        {
            (state, var step) = Apply(engine, state, seat, command);
            log.Add(step);
        }

        while (state.Data.Turn is TurnState.RunningCase { Stamp: var stamp } && stamp.Round <= RoundLimit)
        {
            var seat = stamp.ActiveSeat;
            var actors = state.Data.Units
                .Where(unit => unit.Owner == seat && state.Activity(unit) == UnitActivity.Active)
                .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal).ToArray();

            foreach (var actor in actors)
            {
                Command? command = stamp.Phase switch
                {
                    Phase.Movement => ChooseMove(engine, state, seat, actor.Id),
                    Phase.Fire => ChooseShot(engine, state, seat, actor.Id),
                    _ => null
                };
                if (command is not null)
                    Record(seat, command);

                if (state.Data.Turn is TurnState.FinishedCase)
                    break;
            }

            if (state.Data.Turn is TurnState.RunningCase)
            {
                Assert.Contains(EndPhase, Actions(engine, state, seat, Option<UnitId>.None));
                Record(seat, EndPhase);
            }
        }

        return (log, state);
    }

    private static Command.MoveCase? ChooseMove(IRulesEngine engine, RulesState state, SeatId seat, UnitId actor)
    {
        // Attack validation requires Fire. Advance a disposable immutable branch to test the current position.
        var fire = Assert.IsType<ApplyResult.AppliedCase>(engine.Apply(state, seat, EndPhase)).Step.Next;
        if (ChooseShot(engine, fire, seat, actor) is not null)
            return null;

        var enemies = state.Data.Units
            .Where(unit => unit.Owner != seat && state.Activity(unit) != UnitActivity.Destroyed)
            .Select(unit => Assert.IsType<UnitLocation.MapCellCase>(unit.Location).Hex).ToArray();

        // LegalActions exposes one canonical path per destination (C1-PATH neighbour order).
        // The script's lexicographic path tie-break adds no ordering within this offered set.
        return Actions(engine, state, seat, Option<UnitId>.Some(actor)).OfType<Command.MoveCase>()
            .Select(move => (Move: move, Assert.IsType<MovementLegality.LegalCase>(
                engine.ValidateMove(state, seat, actor, move.Path)).Preview))
            .Where(candidate => candidate.Preview.Risks.Count == 0 && candidate.Preview.Stop is MovementStop.ChosenEndCase)
            .OrderBy(candidate => enemies.Min(enemy => HexCoordinates.Distance(candidate.Preview.End, enemy)))
            .ThenBy(candidate => candidate.Preview.EntryCost)
            .ThenBy(candidate => candidate.Preview.End.R)
            .ThenBy(candidate => candidate.Preview.End.Q)
            .Select(candidate => candidate.Move)
            .FirstOrDefault();
    }

    private static Command.AttackCase? ChooseShot(IRulesEngine engine, MatchState state, SeatId seat, UnitId actor) =>
        Actions(engine, state, seat, Option<UnitId>.Some(actor)).OfType<Command.AttackCase>()
            .Select(shot => (Shot: shot, Rank: ShotRank(engine, state, seat, shot)))
            .Where(candidate => candidate.Rank.HasValue)
            .OrderByDescending(candidate => candidate.Rank)
            .ThenBy(candidate => Assert.IsType<TargetRef.UnitCase>(candidate.Shot.Target).UnitId.Value, StringComparer.Ordinal)
            .Select(candidate => candidate.Shot)
            .FirstOrDefault();

    private static int? ShotRank(IRulesEngine engine, MatchState state, SeatId seat, Command.AttackCase shot)
    {
        Assert.IsType<FireMethod.DirectCase>(Assert.Single(shot.Contributions).Method);
        var legal = Assert.IsType<AttackLegality.LegalCase>(engine.ValidateAttack(state, seat, shot.Contributions, shot.Target));
        var known = Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(Assert.Single(legal.Preview.Targets).Evaluation);
        var crt = Assert.IsType<PreviewEvaluation.CrtCase>(known.Value);
        return crt.Band is Option<OddsBand>.SomeCase band ? (int)band.Value : null;
    }

    private static Seq<Command> Actions(IRulesEngine engine, MatchState state, SeatId seat, Option<UnitId> actor) =>
        Assert.IsType<LegalActionsQueryResult.Success>(engine.LegalActions(state, seat, actor)).Result.Actions;

    private static (RulesState Next, Step Entry) Apply(IRulesEngine engine, RulesState state, SeatId seat, Command command)
    {
        var applied = Assert.IsType<ApplyResult.AppliedCase>(engine.Apply(state, seat, command)).Step;
        var next = (RulesState)applied.Next;
        return (next, new(seat, command, applied.Events, next.Data.Counters, engine.Serialize(next).StateHash));
    }

    private sealed record Step(SeatId Seat, Command Command, Seq<GameEvent> Events, StateCounters Counters, Digest Hash);
}
