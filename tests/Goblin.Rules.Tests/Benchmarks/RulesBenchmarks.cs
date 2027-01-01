using System.Diagnostics;
using System.Runtime;
using System.Runtime.InteropServices;
using Goblin.Contracts;
using Goblin.Rules.Geometry;
using Goblin.Rules.Movement;
using Goblin.Rules.Tests.Validation;
using Xunit;
using static Goblin.Rules.Tests.Movement.MovementFixture;

namespace Goblin.Rules.Tests.Benchmarks;

public sealed class RulesBenchmarks(ITestOutputHelper output)
{
    public static bool Enabled =>
#if DEBUG
        false;
#else
        Environment.GetEnvironmentVariable("GOBLIN_BENCH") == "1";
#endif

    [Fact(Skip = "Opt-in Release benchmark (see Benchmarks/README.md)", SkipUnless = nameof(Enabled))]
    public void MeasureRules()
    {
        output.WriteLine($"pid={Environment.ProcessId} {RuntimeInformation.OSDescription} {RuntimeInformation.ProcessArchitecture} {RuntimeInformation.FrameworkDescription} serverGC={GCSettings.IsServerGC} latency={GCSettings.LatencyMode}");
        output.WriteLine("case | p50/p95 us | p50/p95 B");
        Paths();
        Sight(GroundKind.Open, false);
        Sight(GroundKind.Forest, false);
        Sight(GroundKind.Forest, true);
        Preview(GroundKind.Open, 1);
        Preview(GroundKind.Forest, 2);
        Preview(GroundKind.Water, null);
    }

    private void Paths()
    {
        PathCell[] map = [new(Origin, 1), new(new(0, 1), 1), new(new(-1, 1), 1), new(new(-1, 2), 1)];
        var reversed = map.Reverse().ToArray();
        var end = new Hex(-1, 2);
        var expected = new PathSuggestion(StartFixture.S(new Hex(0, 1), end), 2);
        Measure("Suggest", () => PathFinder.Suggest(map, Origin, end, 2), value => Assert.Equal(expected, value));
        Measure("Suggest reversed", () => PathFinder.Suggest(reversed, Origin, end, 2), value => Assert.Equal(expected, value));
        Measure("Suggest budget 1", () => PathFinder.Suggest(map, Origin, end, 1), value => Assert.Null(value));
    }

    private void Sight(GroundKind ground, bool road)
    {
        var start = Start(ground: ground, road: road);
        var state = Create(start);
        var before = Image(state);
        var beyond = new Hex(2, 0);
        var clear = ground == GroundKind.Open;
        var label = road ? "Forest+road" : ground.ToString();
        output.WriteLine($"{label} {start.Digest}");
        Measure($"IsClear {label}", () => SightRules.IsClear(state, Origin, beyond), value => Assert.Equal(clear, value));
        if (!clear)
            Measure($"IsClear target {label}", () => SightRules.IsClear(state, Origin, Target), value => Assert.True(value));
        // R-LOS-001: the core at (6,5) hides (7,5). A forest at (1,0) covers
        // the q >= r sector including the shared edge, except for the endpoints.
        var visible = from r in Enumerable.Range(0, 6)
                      from q in Enumerable.Range(0, 8)
                      let hex = new Hex(q, r)
                      where hex != new Hex(7, 5) && (clear || q < r || hex == Origin || hex == Target)
                      select hex;
        var expected = new AreaResult.LineOfSightCase(Mover, Origin, new(visible));
        Measure($"Areas {label}", () => SightRules.Areas(state, StartFixture.A, Mover),
            value => Assert.Equal(expected, Assert.IsType<AreaQueryResult.Success>(value).Result));
        Assert.Equal(before, Image(state));
    }

    private void Preview(GroundKind ground, uint? cost)
    {
        var start = Start(ground: ground);
        var state = Create(start);
        var before = Image(state);
        var path = StartFixture.S(Target);
        output.WriteLine($"{ground} {start.Digest}");
        var applied = MoveRules.Apply(state, StartFixture.A, Mover, path);
        Assert.Equal(before, Image(state));
        Measure($"Validate {ground}", () => MoveRules.Validate(state, StartFixture.A, Mover, path), value =>
        {
            if (cost is null)
            {
                var rejection = Assert.IsType<MovementLegality.IllegalCase>(value).Rejection;
                Assert.Equal(RuleFailureCode.DestinationUnavailable, rejection.Code);
                Assert.Equal(Assert.IsType<ApplyResult.RejectedCase>(applied).Rejection, rejection);
                return;
            }
            var preview = Assert.IsType<MovementLegality.LegalCase>(value).Preview;
            var moved = Assert.Single(Applied(applied).Events.OfType<GameEvent.UnitMovedCase>());
            Assert.Equal(cost.Value, preview.EntryCost);
            Assert.Equal(path, preview.Path);
            Assert.Equal(preview.EntryCost, moved.Cost);
            Assert.Equal(preview.Path, moved.Path);
            Assert.Equal(preview.Stop, moved.Stop);
        });
        Assert.Equal(before, Image(state));
    }

    private void Measure<T>(string name, Func<T> query, Action<T> verify)
    {
        const int count = 1000;
        var ticks = new long[count];
        var bytes = new long[count];
        var results = new T[count];
        for (var i = 0; i < 100; i++)
            verify(query());

        for (var i = 0; i < count; i++)
        {
            var allocated = GC.GetAllocatedBytesForCurrentThread();
            var start = Stopwatch.GetTimestamp();
            var result = query();
            ticks[i] = Stopwatch.GetTimestamp() - start;
            bytes[i] = GC.GetAllocatedBytesForCurrentThread() - allocated;
            results[i] = result;
        }

        foreach (var result in results)
            verify(result);
        Array.Sort(ticks);
        Array.Sort(bytes);
        double Us(int rank) => ticks[rank - 1] * 1_000_000d / Stopwatch.Frequency;
        output.WriteLine(FormattableString.Invariant($"{name} | {Us(500):F2}/{Us(950):F2} | {bytes[499]}/{bytes[949]}"));
    }
}
