using Goblin.Contracts;
using Xunit;
using static Goblin.Testing.Tests.SessionFixture;

namespace Goblin.Testing.Tests;

/// <summary>Subscriber buffer overflow (CT-04, CT-82, CT-122) and the volatile clock sample / barrier clock (CT-06, CT-73, CT-77 clock part).</summary>
public class StreamAndClockTests
{
    private static TurnToken Token() => new(Seat, 1);

    private static async Task<SubscriptionHandle> Subscribe(InMemorySession host, Option<Cursor>? after = null) =>
        Assert.IsType<SubscribeResult.SubscribedCase>(await host.SubscribeAsync(after ?? Option<Cursor>.None, TestContext.Current.CancellationToken)).Handle;

    private static async Task<List<StreamItem>> ReadAll(SubscriptionHandle handle)
    {
        var items = new List<StreamItem>();
        using var guard = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        guard.CancelAfter(TimeSpan.FromSeconds(5)); // a missing terminal End must fail, not hang
        await foreach (var item in handle.ReadAllAsync(guard.Token)) items.Add(item);
        return items;
    }

    private static async Task<StreamItem> Next(IAsyncEnumerator<StreamItem> reader)
    {
        Assert.True(await reader.MoveNextAsync());
        return reader.Current;
    }

    private static async Task Accept(InMemorySession host, ulong seq, ulong expected) =>
        Assert.IsType<SubmitReceipt.AcceptedCase>(Assert.IsType<SubmitResult.ReceiptCase>(await host.SubmitAsync(Command(seq, expected), TestContext.Current.CancellationToken)).Receipt);

    // ---- buffer overflow ----

    [Fact] // CT-04/82: exactly one terminal End(ResyncRequired), nothing after it, no commit rollback, no silent drop
    public async Task SlowSubscriberOverflowEndsWithExactlyOneResyncRequiredAndNothingAfter()
    {
        var f = new SessionFixture();
        var host = f.Session;
        host.SubscriberCapacity = 3; // snapshot + barrier already fill two slots
        var handle = await Subscribe(host);
        await Accept(host, 8, 7); // third unread item still fits
        await Accept(host, 9, 8); // fourth: overflow
        await Accept(host, 10, 9); // later commits are not delivered to the forgotten subscription
        Assert.Equal(10UL, host.StateVersion); // the match went on, no rollback
        Assert.Equal(0, host.LiveSubscriptions);

        var items = await ReadAll(handle);
        Assert.Collection(items,
            i => Assert.IsType<StreamItem.SnapshotCase>(i),
            i => Assert.IsType<StreamItem.SynchronizedCase>(i),
            i => Assert.Equal(8UL, Assert.IsType<StreamItem.UpdateCase>(i).Update.ToVersion),
            i => Assert.Equal(StreamEndReason.ResyncRequired, Assert.IsType<StreamItem.EndCase>(i).Reason));
        await handle.DisposeAsync();
        await handle.DisposeAsync(); // repeated dispose: no new End, no new subscription
        Assert.Equal(0, host.LiveSubscriptions);
    }

    [Fact] // CT-122: after the overflow a new reader resyncs via Subscribe; the match keeps running
    public async Task AfterOverflowANewSubscribeResyncsWithSnapshotAndBarrier()
    {
        var f = new SessionFixture();
        var host = f.Session;
        host.SubscriberCapacity = 2;
        var slow = await Subscribe(host);
        await Accept(host, 8, 7); // overflow immediately (two cut items are unread)
        host.SubscriberCapacity = null;
        var fresh = await Subscribe(host, Option<Cursor>.Some(new Cursor(StreamEpoch, 0))); // stale cursor of the old reader
        await using var reader = fresh.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.Equal(8UL, Assert.IsType<StreamItem.UpdateCase>(await Next(reader)).Update.ToVersion); // replay from the cursor
        Assert.IsType<StreamItem.SynchronizedCase>(await Next(reader));
        Assert.Equal(StreamEndReason.ResyncRequired, Assert.IsType<StreamItem.EndCase>((await ReadAll(slow))[^1]).Reason);
        await fresh.DisposeAsync();
    }

    [Fact] // only a bound means overflow; without one nothing is dropped
    public async Task UnboundedSubscriberNeverOverflows()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var handle = await Subscribe(host);
        for (ulong i = 0; i < 50; i++) await Accept(host, 8 + i, 7 + i);
        host.EndSubscriptions(StreamEndReason.Disposed);
        var items = await ReadAll(handle);
        Assert.Equal(2 + 50 + 1, items.Count);
        Assert.Equal(StreamEndReason.Disposed, Assert.IsType<StreamItem.EndCase>(items[^1]).Reason);
    }

    [Fact] // reading frees capacity: a reader that keeps up never overflows
    public async Task AReaderThatKeepsUpStaysWithinTheBound()
    {
        var f = new SessionFixture();
        var host = f.Session;
        host.SubscriberCapacity = 3;
        var handle = await Subscribe(host);
        await using var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.IsType<StreamItem.SnapshotCase>(await Next(reader));
        Assert.IsType<StreamItem.SynchronizedCase>(await Next(reader));
        for (ulong i = 0; i < 10; i++)
        {
            await Accept(host, 8 + i, 7 + i);
            Assert.Equal(8 + i, Assert.IsType<StreamItem.UpdateCase>(await Next(reader)).Update.ToVersion);
        }
        Assert.Equal(1, host.LiveSubscriptions);
        await handle.DisposeAsync();
    }

    [Fact] // overflow while the cut itself is built: the closed handle is never registered
    public async Task OverflowWhileBuildingTheCutLeavesNoLiveRegistration()
    {
        var f = new SessionFixture();
        var host = f.Session;
        host.SubscriberCapacity = 1; // snapshot fits, the barrier overflows
        var handle = await Subscribe(host);
        Assert.Equal(0, host.LiveSubscriptions); // without reader or dispose
        var items = await ReadAll(handle);
        Assert.Collection(items,
            i => Assert.IsType<StreamItem.SnapshotCase>(i),
            i => Assert.Equal(StreamEndReason.ResyncRequired, Assert.IsType<StreamItem.EndCase>(i).Reason));
        Assert.Equal(0, host.LiveSubscriptions);
    }

    [Fact] // same for a replay window larger than the bound
    public async Task ReplayWindowLargerThanTheBoundEndsWithResyncAndIsNotRegistered()
    {
        var f = new SessionFixture();
        var host = f.Session;
        for (ulong i = 0; i < 3; i++) await Accept(host, 8 + i, 7 + i);
        host.SubscriberCapacity = 2;
        var handle = await Subscribe(host, Option<Cursor>.Some(new Cursor(StreamEpoch, 0)));
        Assert.Equal(0, host.LiveSubscriptions);
        var items = await ReadAll(handle);
        Assert.Collection(items,
            i => Assert.Equal(8UL, Assert.IsType<StreamItem.UpdateCase>(i).Update.ToVersion),
            i => Assert.Equal(9UL, Assert.IsType<StreamItem.UpdateCase>(i).Update.ToVersion),
            i => Assert.Equal(StreamEndReason.ResyncRequired, Assert.IsType<StreamItem.EndCase>(i).Reason));
        await Accept(host, 11, 10); // a forgotten subscription gets nothing more
        Assert.Equal(0, host.LiveSubscriptions);
    }

    // ---- clock samples ----

    /// <summary>Monotone clock that advances on every read (a legal IMonotonicClock); exposes reads that a constant clock hides.</summary>
    private sealed class TickingClock(ulong start, ulong step) : IMonotonicClock
    {
        private ulong _now = start;
        public int Reads { get; private set; }
        public DurationMs Now { get { Reads++; var value = _now; _now += step; return new DurationMs(value); } }
    }


    private sealed class Clocked
    {
        public readonly SessionFixture F = new();
        public readonly FakeClock Clock = new(new DurationMs(100));
        public Clocked() { F.Session.UseClock(Clock); F.Session.SetDeadline(new DurationMs(150), Token()); }
        public InMemorySession Host => F.Session;
    }

    private static ClockSample Sample(Option<ClockSample> o) => Assert.IsType<Option<ClockSample>.SomeCase>(o).Value;

    [Fact] // CT-73: the barrier carries status and clock from the same cut; sample.runtime == status.stamp
    public async Task SnapshotAndBarrierCarryTheClockOfTheSameCut()
    {
        var c = new Clocked();
        var handle = await Subscribe(c.Host);
        await using var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        var snapshot = Assert.IsType<StreamItem.SnapshotCase>(await Next(reader)).Snapshot;
        var barrier = Assert.IsType<StreamItem.SynchronizedCase>(await Next(reader));
        var fromBarrier = Sample(barrier.Clock);
        Assert.Equal((Token(), new DurationMs(50UL), true), (fromBarrier.Token, fromBarrier.Remaining, fromBarrier.Running));
        Assert.Equal(barrier.Runtime.Stamp, fromBarrier.Runtime);
        Assert.Equal(fromBarrier, Sample(snapshot.Clock));
        await handle.DisposeAsync();
    }

    [Fact] // NoClock has no samples and no remaining time
    public async Task NoClockAndFinishedHaveNoClockSample()
    {
        var f = new SessionFixture();
        f.Session.SetDeadline(new DurationMs(150), Token());
        Assert.IsType<Option<ClockSample>.NoneCase>(f.Session.ClockSampleNow());
        Assert.False(f.Session.PublishClock());
        var handle = await Subscribe(f.Session);
        await using var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        await Next(reader);
        Assert.IsType<Option<ClockSample>.NoneCase>(Assert.IsType<StreamItem.SynchronizedCase>(await Next(reader)).Clock);
        await handle.DisposeAsync();

        var c = new Clocked();
        Assert.IsType<Option<ClockSample>.SomeCase>(c.Host.ClockSampleNow());
        c.Host.Finished = true; // finished: clock None even though a policy/deadline exists
        Assert.IsType<Option<ClockSample>.NoneCase>(c.Host.ClockSampleNow());
    }

    [Fact] // pause holds the activation clock: remaining stays, running false; release continues with the held remaining
    public async Task PauseHoldsTheClockAndReleaseContinuesWithTheRemainingTime()
    {
        var c = new Clocked();
        var host = c.Host;
        c.Clock.Set(new DurationMs(120)); // 30 left
        host.SetPaused(true);
        c.Clock.Set(new DurationMs(1000));
        var paused = Sample(host.ClockSampleNow());
        Assert.Equal((new DurationMs(30UL), false), (paused.Remaining, paused.Running));
        Assert.Equal(host.Status.Stamp, paused.Runtime);
        host.SetPaused(false);
        var running = Sample(host.ClockSampleNow());
        Assert.Equal((new DurationMs(30UL), true), (running.Remaining, running.Running));
        c.Clock.Set(new DurationMs(1010));
        Assert.Equal(new DurationMs(20UL), Sample(host.ClockSampleNow()).Remaining);
        Assert.False(host.ExpireIfDue());
        c.Clock.Set(new DurationMs(1030));
        Assert.True(host.ExpireIfDue());
        await Task.CompletedTask;
    }

    [Fact] // CT-06: clock samples are volatile: no cursor/state progress, not replayed
    public async Task ClockSamplesAreVolatileLiveItemsWithoutCursorOrVersionProgress()
    {
        var c = new Clocked();
        var host = c.Host;
        var handle = await Subscribe(host);
        await using var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        await Next(reader); await Next(reader);
        var (version, cursor, seq) = (host.StateVersion, host.Cursor, host.NextClientSeq);
        c.Clock.Set(new DurationMs(110));
        Assert.True(host.PublishClock());
        var item = Assert.IsType<StreamItem.ClockCase>(await Next(reader));
        Assert.Equal(new DurationMs(40UL), item.Sample.Remaining);
        Assert.Equal((version, cursor, seq), (host.StateVersion, host.Cursor, host.NextClientSeq));
        await Accept(host, 8, 7);
        Assert.Equal(cursor.Position + 1, Assert.IsType<StreamItem.UpdateCase>(await Next(reader)).Update.Cursor.Position); // no gap from clock items
        // a resume after the update replays only durable updates, never clock items
        var resumed = await Subscribe(host, Option<Cursor>.Some(cursor));
        await using var reader2 = resumed.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.IsType<StreamItem.UpdateCase>(await Next(reader2));
        Assert.IsType<StreamItem.SynchronizedCase>(await Next(reader2));
        await resumed.DisposeAsync(); await handle.DisposeAsync();
    }

    [Fact] // one clock reading per sample: no underflow at the deadline with an advancing clock
    public void RemainingIsComputedFromOneClockReadingAndSaturates()
    {
        var f = new SessionFixture();
        var clock = new TickingClock(99, 2); // reads 99, 101, ...
        f.Session.UseClock(clock);
        f.Session.SetDeadline(new DurationMs(100), Token());
        var first = Sample(f.Session.ClockSampleNow());
        Assert.Equal(new DurationMs(1UL), first.Remaining); // 100 - 99, not 100 - 101 wrapped
        Assert.Equal(1, clock.Reads); // exactly one reading for that sample
        var second = Sample(f.Session.ClockSampleNow()); // reading 101: past the deadline
        Assert.Equal(new DurationMs(0UL), second.Remaining);
    }

    [Fact] // CT-73: snapshot and barrier come from one cut (one status, one sample), also with an advancing clock
    public async Task SnapshotAndBarrierShareOneSampleWithAnAdvancingClock()
    {
        var f = new SessionFixture();
        f.Session.UseClock(new TickingClock(10, 1));
        f.Session.SetDeadline(new DurationMs(1000), Token());
        var handle = await Subscribe(f.Session);
        await using var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        var snapshot = Assert.IsType<StreamItem.SnapshotCase>(await Next(reader)).Snapshot;
        var barrier = Assert.IsType<StreamItem.SynchronizedCase>(await Next(reader));
        Assert.Equal(Sample(snapshot.Clock), Sample(barrier.Clock)); // same remaining, not two readings
        Assert.Equal(snapshot.Runtime, barrier.Runtime);
        await handle.DisposeAsync();
    }

    [Fact] // pause: expire check and freeze share one reading, so a deadline reached in between is neither lost nor doubled
    public void PauseUsesOneSerialClockReadingForExpiryAndFreeze()
    {
        var f = new SessionFixture();
        var clock = new TickingClock(149, 1); // the pause reads 149 once; a second read would see 150
        f.Session.UseClock(clock);
        f.Session.SetDeadline(new DurationMs(150), Token());
        var before = clock.Reads;
        f.Session.SetPaused(true);
        Assert.Equal(1, clock.Reads - before);
        Assert.Empty(f.Session.TimeoutCommits); // 149 < 150 at the one cut
        var held = Sample(f.Session.ClockSampleNow());
        Assert.Equal((new DurationMs(1UL), false), (held.Remaining, held.Running)); // frozen with 1 left, not 0
        f.Session.SetPaused(false);
        Assert.Empty(f.Session.TimeoutCommits);
        Assert.True(Sample(f.Session.ClockSampleNow()).Remaining.Value <= 1);
    }
}
