using System.Diagnostics;
using Avalonia.Controls;
using Goblin.Client.Core;
using Goblin.Contracts;
using Xunit;

namespace Goblin.Client.App.Tests;

/// <summary>Opt-in hotseat match to the victory display, played through map and button input only.</summary>
public sealed partial class FirstContactAppTests
{
    private const int RoundLimit = 64;

    public static bool FullPlaytestEnabled => Environment.GetEnvironmentVariable("GOBLIN_FULL_PLAYTEST") == "1";

    private sealed class Tally
    {
        public int Moves, Shots, PhaseEnds, Handovers, ShotPreviews, RefusedPreviews;
        public HashSet<SeatId> FiredLastTurn { get; } = [];
    }

    [Fact(Skip = "Set GOBLIN_FULL_PLAYTEST=1 to play a full match.", SkipUnless = nameof(FullPlaytestEnabled))]
    public Task Hotseat_match_reaches_visible_victory_and_restarts() => Headless(PlayToVictory, TimeSpan.FromMinutes(5));

    private async Task PlayToVictory()
    {
        var clock = Stopwatch.StartNew();
        var output = TestContext.Current.TestOutputHelper!;
        using var controller = new MatchController(HeadlessEntry.StartMatch());
        await Open(controller);
        var start = Positions();
        var startVersion = View.StateVersion;
        var tally = new Tally();
        var handedOverTo = new HashSet<SeatId>();

        while (View.Turn is TurnState.RunningCase { Stamp: var stamp })
        {
            _cancellation.ThrowIfCancellationRequested();
            Assert.True(stamp.Round <= RoundLimit, $"no winner within {RoundLimit} rounds");
            if (Controller.HandoverTo is { } next)
            {
                Assert.Equal($"An Seite {next.Value} übergeben", Button("PrimaryButton").Content);
                Click(Button("PrimaryButton"));
                await Until(() => Controller.ActiveViewSeat == next && Controller.Flow.CanAct, "handover");
                Assert.Contains($"Ansicht Seite {next.Value}", Text("Header"));
                handedOverTo.Add(next);
                tally.Handovers++;
                continue;
            }

            var seat = stamp.ActiveSeat;
            var own = View.Units.Where(u => Owner(u) == seat).Select(u => u.Id)
                .OrderBy(id => id.Value, StringComparer.Ordinal).ToArray();
            if (stamp.Phase == Phase.Movement)
            {
                foreach (var id in own)
                    if (Active(id)) await MoveTowardEnemy(id, seat, tally);
            }
            else if (stamp.Phase == Phase.Fire)
            {
                tally.FiredLastTurn.Remove(seat);
                foreach (var id in own)
                    if (View.Turn is TurnState.RunningCase && Active(id)) await FireBestShot(id, seat, tally);
            }

            if (View.Turn is not TurnState.RunningCase) break;
            await EndPhase();
            tally.PhaseEnds++;
        }

        Assert.Contains(MatchController.SeatA, handedOverTo);
        Assert.Contains(MatchController.SeatB, handedOverTo);
        var finished = Assert.IsType<TurnState.FinishedCase>(View.Turn);
        var winner = Assert.IsType<MatchOutcome.WinnerCase>(finished.Outcome).SeatId;
        var victory = $"Seite {winner.Value} gewinnt";
        await Until(() => Controller.Log.Contains(victory), "victory in log");
        _window.UpdateLayout();
        var header = _view.FindControl<TextBlock>("Header")!;
        Assert.Equal($"Spielende: {victory}", header.Text);
        Assert.True(header.IsEffectivelyVisible && header.Bounds.Width > 0 && header.Bounds.Height > 0);
        Assert.Equal("Neu starten", Button("PrimaryButton").Content);
        Assert.False(Button("EndPhaseButton").IsVisible);
        Assert.DoesNotContain(View.Units, u => Owner(u) != winner && !Destroyed(u));

        var commands = tally.Moves + tally.Shots + tally.PhaseEnds;
        Assert.Equal((ulong)commands, View.StateVersion - startVersion);
        output.WriteLine($"Runde {finished.LastStamp.Round}, Sieger {winner.Value}, Version {View.StateVersion}, "
            + $"{commands} Befehle ({tally.Moves} Züge, {tally.Shots} Schüsse, {tally.PhaseEnds} Phasenenden), "
            + $"{tally.Handovers} Übergaben, {tally.ShotPreviews} Schussvorschauen ({tally.RefusedPreviews} abgelehnt), "
            + $"{View.Units.Count(u => Owner(u) == winner && !Destroyed(u))} Sieger-Einheiten übrig, "
            + $"{clock.Elapsed.TotalSeconds:F1} s");

        Click(Button("PrimaryButton"));
        await Until(() => Controller.Flow.CanAct && Controller.Log.Count == 0 && View.StateVersion == startVersion
            && View.Turn is TurnState.RunningCase { Stamp: { Round: 1, Phase: Phase.Movement } }, "restart");
        Assert.Equal(MatchController.SeatA, Controller.ActiveViewSeat);
        Assert.Equal(MatchController.SeatA, Turn.ActiveSeat);
        Assert.Null(Controller.Flow.SelectedUnit);
        Assert.Null(Controller.Flow.Preview);
        Assert.True(Button("EndPhaseButton").IsVisible);
        Assert.Equal(start, Positions());
        Assert.True(await Advance() > 0, "no move after restart");
    }

    // A unit with an enemy in weapon reach stays, unless its seat fired no shot last turn.
    private async Task MoveTowardEnemy(UnitId id, SeatId seat, Tally tally)
    {
        var from = At(id);
        var enemies = View.Units.Where(u => Owner(u) != seat && !Destroyed(u)).Select(u => At(u.Id)).ToArray();
        if (tally.FiredLastTurn.Contains(seat) && enemies.Any(e => Distance(from, e) <= Reach(id))) return;

        ClickHex(from);
        Assert.Equal(id, Controller.Flow.SelectedUnit);
        await Until(() => Controller.Overlay is AreaResult.MovementCase area && area.UnitId == id, "movement area");
        // Stacks are avoided: a map click only ever selects the first own unit of a cell.
        var occupied = View.Units.Where(u => !Destroyed(u)).Select(u => At(u.Id)).ToHashSet();
        var target = ((AreaResult.MovementCase)Controller.Overlay!).Cells
            .Where(c => !occupied.Contains(c.Hex) && c.Preview.Risks.Count == 0
                && c.Preview.Stop is MovementStop.ChosenEndCase)
            .OrderBy(c => enemies.Min(e => Distance(c.Hex, e)))
            .ThenBy(c => c.Preview.EntryCost).ThenBy(c => c.Hex.R).ThenBy(c => c.Hex.Q)
            .Select(c => c.Hex).FirstOrDefault();
        if (target is null) return;

        ClickHex(target);
        await Until(() => Controller.Flow.Preview is ActionPreview.Move, "move preview");
        Assert.True(Controller.Flow.Preview!.IsLegal);
        Assert.Equal("Bewegen", Button("PrimaryButton").Content);
        var version = View.StateVersion;
        Click(Button("PrimaryButton"));
        await Until(() => View.StateVersion > version && Controller.Flow.CanAct, "move confirm");
        Assert.Equal(target, At(id));
        tally.Moves++;
    }

    private async Task FireBestShot(UnitId id, SeatId seat, Tally tally)
    {
        ClickHex(At(id));
        Assert.Equal(id, Controller.Flow.SelectedUnit);
        await Until(() => Controller.Overlay is AreaResult.WeaponRangeCase area && area.UnitId == id, "weapon range");
        var cells = ((AreaResult.WeaponRangeCase)Controller.Overlay!).Cells.ToHashSet();
        // A click on a stack aims at its first unit.
        var targets = View.Units.Where(u => !Destroyed(u)).GroupBy(u => At(u.Id)).Select(g => g.First())
            .Where(u => Owner(u) != seat && cells.Contains(At(u.Id)))
            .Select(u => u.Id).OrderBy(u => u.Value, StringComparer.Ordinal).ToArray();

        UnitId? best = null;
        OddsBand? bestBand = null;
        foreach (var target in targets)
        {
            var preview = await PreviewShot(target);
            tally.ShotPreviews++;
            if (preview?.Legality is not AttackLegality.LegalCase legal)
            {
                tally.RefusedPreviews++;
                continue;
            }
            var known = Assert.IsType<Fact<PreviewEvaluation>.KnownCase>(Assert.Single(legal.Preview.Targets).Evaluation);
            if (Assert.IsType<PreviewEvaluation.CrtCase>(known.Value).Band is Option<OddsBand>.SomeCase band
                && (bestBand is null || band.Value > bestBand))
                (best, bestBand) = (target, band.Value);
        }
        if (best is null) return;

        Assert.NotNull(await PreviewShot(best.Value));
        Assert.Equal("Feuern", Button("PrimaryButton").Content);
        var version = View.StateVersion;
        Click(Button("PrimaryButton"));
        await Until(() => View.StateVersion > version
            && (Controller.Flow.CanAct || View.Turn is TurnState.FinishedCase), "shot confirm");
        tally.Shots++;
        tally.FiredLastTurn.Add(seat);
    }

    // Null when the session answers with a notice instead of a preview.
    private async Task<ActionPreview.Attack?> PreviewShot(UnitId target)
    {
        bool Aimed() => Controller.Flow.Preview is ActionPreview.Attack
        {
            Command: Command.AttackCase { Target: TargetRef.UnitCase unit }
        } && unit.UnitId == target;

        ClickHex(At(target));
        await Until(() => Controller.Flow.CanAct && (Aimed() || Controller.Flow.Notice is not null), "shot preview");
        return Aimed() ? (ActionPreview.Attack)Controller.Flow.Preview! : null;
    }

    private int Reach(UnitId id) => View.Units.Single(u => u.Id == id).Stats is Fact<UnitStatsView>.KnownCase stats
        && stats.Value.Abilities.FirstOrDefault()?.Range is Fact<uint>.KnownCase range ? (int)range.Value : 0;

    private bool Active(UnitId id) => View.Units.SingleOrDefault(u => u.Id == id)
        is { Activity: Fact<UnitActivity>.KnownCase { Value: UnitActivity.Active } };

    private static bool Destroyed(UnitView unit) =>
        unit.Activity is Fact<UnitActivity>.KnownCase { Value: UnitActivity.Destroyed };
}
