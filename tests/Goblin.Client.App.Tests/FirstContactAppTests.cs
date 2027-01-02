using System.Diagnostics;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Goblin.Client.Core;
using Goblin.Contracts;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(Goblin.Client.App.Tests.HeadlessEntry))]

namespace Goblin.Client.App.Tests;

public static class HeadlessEntry
{
    // The Desktop head's internal adapter, so the test runs the shipped host composition.
    public static ILocalMatch StartMatch() => (ILocalMatch)Assembly.Load("Goblin.Client.Desktop")
        .GetType("Goblin.Client.FirstContactLocalMatch", throwOnError: true)!
        .GetMethod("Start", BindingFlags.Public | BindingFlags.Static)!
        .Invoke(null, null)!;

    public static AppBuilder BuildAvaloniaApp() => AppBuilder
        .Configure(() => new global::Goblin.Client.App.App(StartMatch))
        .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}

public sealed partial class FirstContactAppTests
{
    private Window _window = null!;
    private MainView _view = null!;
    private CancellationToken _cancellation;
    private MatchController Controller => _view.Controller;
    private PlayerView View => Controller.Flow.View!;
    private TurnStamp Turn => Assert.IsType<TurnState.RunningCase>(View.Turn).Stamp;

    [Fact]
    public Task Map_input_moves_previews_hands_over_shoots_and_restarts() => Headless(Play, TimeSpan.FromSeconds(90));

    private async Task Headless(Func<Task> scenario, TimeSpan limit)
    {
        // Process-wide session: disposing a private one did not return after the scenario.
        var session = HeadlessUnitTestSession.GetOrStartForAssembly(typeof(FirstContactAppTests).Assembly);
        using var timeout = new CancellationTokenSource(limit);
        _cancellation = timeout.Token;
        // The scenario cancels cooperatively. Cancelling Dispatch can stop the UI pump before cleanup runs.
        await session.Dispatch(async () =>
        {
            try { await scenario(); return true; }
            finally { _window?.Close(); }
        }, CancellationToken.None);
    }

    private async Task Open(MatchController controller)
    {
        _view = new MainView(controller);
        _window = new Window { Width = 1280, Height = 720, Content = _view };
        _window.Show();
        await Until(() => Controller.Flow.CanAct, "join");
    }

    private async Task Play()
    {
        using var controller = new MatchController(HeadlessEntry.StartMatch());
        await Open(controller);

        var start = Positions();
        Assert.Equal(14, start.Count);
        Assert.Equal(MatchController.SeatA, Turn.ActiveSeat);

        var moves = 0;
        var handovers = 0;
        var shot = false;
        for (var step = 0; step < 60 && !shot; step++)
        {
            _cancellation.ThrowIfCancellationRequested();
            if (Controller.HandoverTo is { } next)
            {
                Assert.Equal($"An Seite {next.Value} übergeben", Button("PrimaryButton").Content);
                Click(Button("PrimaryButton"));
                await Until(() => Controller.ActiveViewSeat == next && Controller.Flow.CanAct, "handover");
                Assert.Contains($"Ansicht Seite {next.Value}", Text("Header"));
                Assert.Null(Controller.Flow.SelectedUnit);
                handovers++;
                continue;
            }
            if (Turn.ActiveSeat == MatchController.SeatA)
            {
                if (Turn.Phase == Phase.Fire) shot = handovers >= 2 && await TryShoot();
                else moves += await Advance();
                if (shot) break;
            }
            await EndPhase();
        }

        Assert.True(moves > 0, "no confirmed move");
        Assert.True(handovers >= 2, "no round trip between the seats");
        Assert.True(shot, "no legal shot reached");

        Click(Button("RestartButton"));
        await Until(() => Controller.Flow.CanAct && Controller.Log.Count == 0 && Turn.Round == 1
            && Turn.Phase == Phase.Movement, "restart");
        Assert.Equal(MatchController.SeatA, Controller.ActiveViewSeat);
        Assert.Equal(MatchController.SeatA, Turn.ActiveSeat);
        Assert.Null(Controller.Flow.SelectedUnit);
        Assert.Null(Controller.Flow.Preview);
        Assert.Equal(start, Positions());

        // The fresh match accepts input again.
        Assert.True(await Advance() > 0, "no move after restart");
    }

    private async Task<int> Advance()
    {
        var moved = 0;
        var own = View.Units.Where(u => Owner(u) == MatchController.SeatA).Select(u => u.Id).ToArray();
        foreach (var id in own)
        {
            if (View.Units.All(u => u.Id != id) || !await Select(id)) continue;
            if (Controller.Overlay is not AreaResult.MovementCase area) continue;
            var from = At(id);
            var enemies = View.Units.Where(u => Owner(u) == MatchController.SeatB).Select(u => At(u.Id)).ToArray();
            var occupied = View.Units.Select(u => At(u.Id)).ToHashSet();
            int Gap(Hex h) => enemies.Min(e => Distance(h, e));
            var targets = area.Cells.Select(c => c.Hex).Where(h => !occupied.Contains(h) && Gap(h) < Gap(from))
                .OrderBy(Gap).ToArray();
            if (targets.Length == 0) continue;

            ClickHex(targets[0]);
            await Until(() => Controller.Flow.Preview is ActionPreview.Move, "move preview");
            if (!Controller.Flow.Preview!.IsLegal) continue;
            Assert.StartsWith("Weg:", Text("PreviewInfo"));
            Assert.Equal("Bewegen", Button("PrimaryButton").Content);
            Assert.Equal(from, At(id)); // a preview alone does not move
            var version = View.StateVersion;
            Click(Button("PrimaryButton"));
            await Until(() => View.StateVersion > version && Controller.Flow.CanAct, "move confirm");
            Assert.Equal(targets[0], At(id));
            moved++;
        }
        return moved;
    }

    private async Task<bool> TryShoot()
    {
        var own = View.Units.Where(u => Owner(u) == MatchController.SeatA).Select(u => u.Id).ToArray();
        foreach (var id in own)
        {
            if (!await Select(id) || Controller.Overlay is not AreaResult.WeaponRangeCase range) continue;
            var targets = View.Units.Where(u => Owner(u) == MatchController.SeatB && range.Cells.Contains(At(u.Id)))
                .Select(u => At(u.Id)).ToArray();
            foreach (var target in targets)
            {
                ClickHex(target);
                await Until(() => Controller.Flow.Preview is ActionPreview.Attack || Controller.Flow.Notice is not null,
                    "shot preview");
                if (Controller.Flow.Preview is not ActionPreview.Attack { IsLegal: true }) continue;
                Assert.StartsWith("Schuss möglich.", Text("PreviewInfo"));
                Assert.Equal("Feuern", Button("PrimaryButton").Content);
                var version = View.StateVersion;
                Click(Button("PrimaryButton"));
                await Until(() => View.StateVersion > version
                    && Controller.Log.Any(l => l.StartsWith("Angriff auf", StringComparison.Ordinal)), "shot confirm");
                TestContext.Current.TestOutputHelper?.WriteLine(
                    $"Round {Turn.Round}: {id.Value} -> {Controller.Log.Last(l => l.StartsWith("Angriff", StringComparison.Ordinal))}");
                return true;
            }
        }
        return false;
    }

    // Clicks the unit's cell; false when another unit of a stack is picked instead.
    private async Task<bool> Select(UnitId id)
    {
        ClickHex(At(id));
        await Until(() => Controller.Flow.SelectedUnit is not null && Controller.Flow.CanAct, "select");
        if (Controller.Flow.SelectedUnit != id) return false;
        // The area answer follows the selection; a unit without one keeps the overlay empty.
        await Task.Delay(30, _cancellation);
        Dispatcher.UIThread.RunJobs();
        return true;
    }

    private async Task EndPhase()
    {
        await Until(() => Button("EndPhaseButton").IsEffectivelyEnabled, "end phase enabled");
        var version = View.StateVersion;
        Click(Button("EndPhaseButton"));
        await Until(() => View.StateVersion > version
            && (Controller.HandoverTo is not null || Controller.Flow.CanAct), "end phase");
    }

    private Button Button(string name) => _view.FindControl<Button>(name)!;

    private string Text(string name) => _view.FindControl<TextBlock>(name)!.Text ?? "";

    private void ClickHex(Hex hex)
    {
        var map = _view.FindControl<HexMap>("Map")!;
        ClickAt(map, map.CenterOf(hex));
    }

    private void Click(Button button)
    {
        Dispatcher.UIThread.RunJobs();
        Assert.True(button.IsEffectivelyEnabled, $"{button.Name} disabled");
        ClickAt(button, new Point(button.Bounds.Width / 2, button.Bounds.Height / 2));
    }

    private void ClickAt(Control control, Point local)
    {
        _window.UpdateLayout();
        var point = control.TranslatePoint(local, _window)!.Value;
        _window.MouseDown(point, MouseButton.Left);
        _window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    private async Task Until(Func<bool> done, string what)
    {
        var clock = Stopwatch.StartNew();
        while (!done())
        {
            Assert.True(clock.Elapsed < TimeSpan.FromSeconds(10), $"timeout: {what}");
            await Task.Delay(10, _cancellation);
            Dispatcher.UIThread.RunJobs();
        }
    }

    private Dictionary<UnitId, Hex> Positions() => View.Units.ToDictionary(u => u.Id, u => At(u.Id));

    private Hex At(UnitId id) => Assert.IsType<UnitLocation.MapCellCase>(
        Assert.IsType<Fact<UnitLocation>.KnownCase>(View.Units.Single(u => u.Id == id).Location).Value).Hex;

    private static SeatId? Owner(UnitView unit) => unit.Owner is Fact<SeatId>.KnownCase owner ? owner.Value : null;

    private static int Distance(Hex a, Hex b) =>
        (Math.Abs(a.Q - b.Q) + Math.Abs(a.R - b.R) + Math.Abs(a.Q + a.R - b.Q - b.R)) / 2;
}
