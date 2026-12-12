using Goblin.Contracts;
using Xunit;
using static Goblin.Testing.Tests.SessionFixture;

namespace Goblin.Testing.Tests;

/// <summary>Scripted contract-boundary cases against the in-memory fake; they say nothing about product conformance.</summary>
public class SessionBoundaryTests
{
    private static async Task<SubmitReceipt> Receipt(SessionFixture f, CommandEnvelope e) =>
        Assert.IsType<SubmitResult.ReceiptCase>(await f.Session.SubmitAsync(e, TestContext.Current.CancellationToken)).Receipt;

    [Fact] // CT-07
    public async Task LostAcceptedReplayReturnsOriginalReceiptWithoutSecondEffect()
    {
        var f = new SessionFixture();
        var request = Command(8, 7);
        var first = await Receipt(f, request);
        var accepted = Assert.IsType<SubmitReceipt.AcceptedCase>(first);
        Assert.Equal(8UL, accepted.StateVersion);
        f.Session.SetPaused(true); // later pause must not change a historical receipt decision (stage 3 before 6)
        var versionBefore = f.Session.StateVersion; var nextBefore = f.Session.NextClientSeq; var cursorBefore = f.Session.Cursor;
        var replay = Assert.IsType<SubmitResult.ReceiptCase>(await f.Session.SubmitAsync(request, TestContext.Current.CancellationToken));
        Assert.Same(first, replay.Receipt);
        Assert.Single(f.Rules.AppliedCommands);
        Assert.Equal((versionBefore, nextBefore, cursorBefore), (f.Session.StateVersion, f.Session.NextClientSeq, f.Session.Cursor));
    }

    [Theory] // CT-08
    [InlineData(false)]
    [InlineData(true)]
    public async Task SameKeyWithChangedCommandOrExpectedVersionIsConflictAndKeepsOriginal(bool changeVersion)
    {
        var f = new SessionFixture();
        var original = Command(8, 7);
        var receipt = await Receipt(f, original);
        var changed = changeVersion ? Command(8, 8) : Command(8, 7, new Command.MoveCase(new UnitId("u"), new Seq<Hex>([new Hex(0, 0)])));
        var result = await f.Session.SubmitAsync(changed, TestContext.Current.CancellationToken);
        Assert.Equal(8UL, Assert.IsType<SubmitResult.ConflictCase>(result).ClientSeq);
        Assert.Same(receipt, Assert.IsType<SubmitResult.ReceiptCase>(await f.Session.SubmitAsync(original, TestContext.Current.CancellationToken)).Receipt);
        Assert.Single(f.Rules.AppliedCommands);
    }

    [Theory] // CT-09
    [InlineData(4UL)]
    [InlineData(2UL)]
    public async Task WrongSeqIsOutOfOrderWithoutEffectAndExpectedSeqStaysPossible(ulong seq)
    {
        var f = new SessionFixture(version: 7, nextSeq: 3);
        var result = await f.Session.SubmitAsync(Command(seq, 7), TestContext.Current.CancellationToken);
        Assert.Equal(3UL, Assert.IsType<SubmitResult.OutOfOrderCase>(result).NextClientSeq);
        Assert.Empty(f.Rules.AppliedCommands);
        Assert.Equal((7UL, 3UL), (f.Session.StateVersion, f.Session.NextClientSeq));
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f, Command(3, 7)));
    }

    [Fact] // CT-10, stale branch and rules-rejection branch
    public async Task FirstValidRequestThatIsStaleOrRejectedBecomesReceiptAndConsumesSeq()
    {
        var f = new SessionFixture();
        f.Rules.ThenReject(Reject(RuleFailureCode.WrongPhase));
        var stale = Command(8, 6);
        var staleReceipt = Assert.IsType<SubmitReceipt.StaleCase>(await Receipt(f, stale));
        Assert.Equal((6UL, 7UL), (staleReceipt.Expected, staleReceipt.Actual));
        Assert.Empty(f.Rules.AppliedCommands); // no rules effect
        Assert.Equal(9UL, f.Session.NextClientSeq);
        Assert.Same(staleReceipt, await Receipt(f, stale)); // unchanged retry yields it again

        var rejected = Command(9, 7);
        var rejectedReceipt = Assert.IsType<SubmitReceipt.RejectedCase>(await Receipt(f, rejected));
        Assert.Equal(RuleFailureCode.WrongPhase, rejectedReceipt.Rejection.Code);
        Assert.Equal(7UL, f.Session.StateVersion);
        Assert.Equal(10UL, f.Session.NextClientSeq);
        Assert.Same(rejectedReceipt, await Receipt(f, rejected));
        Assert.Single(f.Rules.AppliedCommands);
    }

    [Fact] // CT-59, submit side and queries
    public async Task PauseRefusesFreshWorkAndActionQueriesButNotHistoryOrAreas()
    {
        var f = new SessionFixture();
        var done = Command(8, 7);
        var receipt = await Receipt(f, done);
        f.Session.SetPaused(true);
        var next = Command(9, 8);
        Assert.Equal(RequestRefusalCode.MatchPaused,
            Assert.IsType<SubmitResult.RequestRefusedCase>(await f.Session.SubmitAsync(next, TestContext.Current.CancellationToken)).Code);
        Assert.Equal(9UL, f.Session.NextClientSeq); // no seq consumed
        Assert.Same(receipt, Assert.IsType<SubmitResult.ReceiptCase>(await f.Session.SubmitAsync(done, TestContext.Current.CancellationToken)).Receipt);
        var stamp = f.Session.Stamp;
        Assert.Equal(RequestRefusalCode.MatchPaused, Assert.IsType<QueryResult.RequestRefusedCase>(
            await f.Session.QueryAsync(Query(8, stamp, Legal()), TestContext.Current.CancellationToken)).Code);
        Assert.IsType<QueryResult.SuccessCase>(await f.Session.QueryAsync(Query(8, stamp, Areas()), TestContext.Current.CancellationToken));
        Assert.Single(f.Rules.AppliedCommands);
        Assert.Equal(8UL, f.Session.StateVersion); // pause is a runtime revision, not a rule step
        Assert.Equal(1UL, f.Session.RuntimeRevision);
    }

    [Fact] // stage 4
    public async Task UnknownRequestFromAnotherRuntimeEpochIsHistoryChangedAndNotExecuted()
    {
        var f = new SessionFixture();
        var result = await f.Session.SubmitAsync(Command(8, 7, epoch: OtherRuntime), TestContext.Current.CancellationToken);
        Assert.Equal(RequestRefusalCode.HistoryChanged, Assert.IsType<SubmitResult.RequestRefusedCase>(result).Code);
        Assert.Empty(f.Rules.AppliedCommands);
        Assert.Equal(8UL, f.Session.NextClientSeq);
    }

    [Fact] // CT-14, CT-33 stale part
    public async Task QueryCutChecksRuntimeThenVersionAndNeverChangesState()
    {
        var f = new SessionFixture();
        var ok = Assert.IsType<QueryResult.SuccessCase>(await f.Session.QueryAsync(Query(7, f.Session.Stamp, Legal()), TestContext.Current.CancellationToken));
        Assert.Equal((7UL, f.Session.Stamp), (ok.StateVersion, ok.Runtime));
        Assert.Equal(f.Rules.ViewHash, ok.ViewHash);

        var staleVersion = Assert.IsType<QueryResult.StaleQueryCase>(await f.Session.QueryAsync(Query(6, f.Session.Stamp, Legal()), TestContext.Current.CancellationToken));
        Assert.Equal((6UL, 7UL), (staleVersion.Requested, staleVersion.Actual));

        var old = f.Session.Stamp;
        f.Session.SetPaused(true);
        f.Session.SetPaused(false); // revision moved although the state version did not
        var staleRuntime = Assert.IsType<QueryResult.StaleRuntimeCase>(await f.Session.QueryAsync(Query(7, old, Legal()), TestContext.Current.CancellationToken));
        Assert.Equal((old, f.Session.Stamp), (staleRuntime.Requested, staleRuntime.Actual));
        // runtime mismatch wins over version mismatch
        Assert.IsType<QueryResult.StaleRuntimeCase>(await f.Session.QueryAsync(Query(6, old, Legal()), TestContext.Current.CancellationToken));
        Assert.Equal((7UL, 8UL, 0UL), (f.Session.StateVersion, f.Session.NextClientSeq, f.Session.Cursor.Position));
        Assert.Empty(f.Rules.AppliedCommands);
    }

    [Fact] // CT-02
    public async Task CursorTwoUpdatesBackReplaysBothInOrderThenOneSynchronizedBarrier()
    {
        var f = new SessionFixture(version: 7, nextSeq: 8);
        for (ulong v = 8; v <= 10; v++) Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f, Command(v, v - 1)));
        var cut = f.Session.Cursor;
        Assert.Equal(3UL, cut.Position);
        var items = await Read(f, new Cursor(StreamEpoch, cut.Position - 2));
        var updates = items.OfType<StreamItem.UpdateCase>().Select(i => i.Update).ToArray();
        Assert.Equal([2UL, 3UL], updates.Select(u => u.Cursor.Position));
        Assert.Equal((9UL, 10UL), (updates[0].ToVersion, updates[1].ToVersion));
        Assert.Equal(updates[0].ToVersion, updates[1].FromVersion); // version chain fits
        Assert.Empty(items.OfType<StreamItem.SnapshotCase>());
        var barrier = Assert.IsType<StreamItem.SynchronizedCase>(items[^1]);
        Assert.Single(items.OfType<StreamItem.SynchronizedCase>());
        Assert.Equal(cut, barrier.Cursor);
        Assert.Equal(f.Session.Status, barrier.Runtime);
        Assert.Equal(f.Session.Stamp, barrier.Runtime.Stamp);
        Assert.IsType<Option<ClockSample>.NoneCase>(barrier.Clock);
        Assert.Equal(cut, f.Session.Cursor); // the barrier itself makes no cursor progress
    }

    [Fact] // CT-02 companion, through the interface
    public async Task NoOrForeignOrFutureCursorGetsSnapshotAtTheCutAndBarrier()
    {
        var f = new SessionFixture();
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f, Command(8, 7)));
        IGameSession session = f.Session;
        var foreign = new Cursor(new EpochId(new Guid("00000000-0000-4000-8000-000000002099")), 0);
        var future = new Cursor(StreamEpoch, f.Session.Cursor.Position + 5);
        foreach (var cursor in new[] { Option<Cursor>.None, Option<Cursor>.Some(foreign), Option<Cursor>.Some(future) })
        {
            var (handle, reader, items) = await Open(session, cursor);
            var snapshot = Assert.IsType<StreamItem.SnapshotCase>(items[0]).Snapshot;
            var barrier = Assert.IsType<StreamItem.SynchronizedCase>(Assert.Single(items.Skip(1)));
            Assert.Equal(f.Session.Cursor, snapshot.Cursor);
            Assert.Equal(f.Session.StateVersion, snapshot.View.StateVersion);
            Assert.Equal(f.Session.Status, snapshot.Runtime);
            Assert.Equal((snapshot.Cursor, snapshot.Runtime), (barrier.Cursor, barrier.Runtime));
            await reader.DisposeAsync(); await handle.DisposeAsync();
        }
        var current = await Read(f, f.Session.Cursor); // zero catch-up still gets the barrier
        Assert.IsType<StreamItem.SynchronizedCase>(Assert.Single(current));
    }

    [Fact] // subscription lifetime (C1-RUNTIME): live continuation, one terminal End, unregistration
    public async Task SubscriptionContinuesLiveAfterBarrierEndsOnceAndDisposeUnregisters()
    {
        var f = new SessionFixture();
        var (handle, reader, _) = await Open(f.Session, Option<Cursor>.None);
        Assert.Equal(1, f.Session.LiveSubscriptions);
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f, Command(8, 7)));
        Assert.True(await reader.MoveNextAsync());
        Assert.Equal(8UL, Assert.IsType<StreamItem.UpdateCase>(reader.Current).Update.ToVersion);
        f.Session.SetPaused(true);
        Assert.True(await reader.MoveNextAsync());
        Assert.True(Assert.IsType<StreamItem.RuntimeCase>(reader.Current).Status.Paused);
        f.Session.EndSubscriptions(StreamEndReason.Disposed);
        Assert.True(await reader.MoveNextAsync());
        Assert.Equal(StreamEndReason.Disposed, Assert.IsType<StreamItem.EndCase>(reader.Current).Reason);
        Assert.False(await reader.MoveNextAsync()); // nothing after End
        Assert.Equal(0, f.Session.LiveSubscriptions);
        await reader.DisposeAsync(); await handle.DisposeAsync(); await handle.DisposeAsync(); // repeated dispose is harmless

        var (second, secondReader, _) = await Open(f.Session, Option<Cursor>.None);
        Assert.Equal(1, f.Session.LiveSubscriptions);
        await secondReader.DisposeAsync();
        await second.DisposeAsync();
        Assert.Equal(0, f.Session.LiveSubscriptions); // dispose deregisters; no further items are queued for it
        f.Session.SetPaused(false);
        Assert.IsType<SubmitReceipt.StaleCase>(await Receipt(f, Command(9, 7))); // session itself keeps working
    }

    [Fact]
    public async Task SubscriptionHasExactlyOneReader()
    {
        var f = new SessionFixture();
        var result = await f.Session.SubscribeAsync(Option<Cursor>.None, TestContext.Current.CancellationToken);
        await using var handle = Assert.IsType<SubscribeResult.SubscribedCase>(result).Handle;
        await using var first = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.True(await first.MoveNextAsync());
        await using var second = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<InvalidOperationException>(async () => await second.MoveNextAsync());
    }

    [Fact]
    public async Task EndingTheOneReaderEarlyUnregistersWithoutHandleDispose()
    {
        var f = new SessionFixture();
        // enumerator dispose without cancellation, no handle dispose
        var (_, reader, _) = await Open(f.Session, Option<Cursor>.None);
        Assert.Equal(1, f.Session.LiveSubscriptions);
        await reader.DisposeAsync();
        Assert.Equal(0, f.Session.LiveSubscriptions);
        // await foreach with break, no handle dispose
        var result = await f.Session.SubscribeAsync(Option<Cursor>.None, TestContext.Current.CancellationToken);
        var handle = Assert.IsType<SubscribeResult.SubscribedCase>(result).Handle;
        await foreach (var item in handle.ReadAllAsync(TestContext.Current.CancellationToken)) { if (item is StreamItem.SynchronizedCase) break; }
        Assert.Equal(0, f.Session.LiveSubscriptions);
        // later steps and pauses do not fail or queue for the gone subscriber; repeated dispose stays harmless
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f, Command(8, 7)));
        f.Session.SetPaused(true);
        await handle.DisposeAsync(); await handle.DisposeAsync();
        // a regular End also leaves nothing registered
        var (_, endReader, _) = await Open(f.Session, Option<Cursor>.None);
        f.Session.EndSubscriptions(StreamEndReason.Disposed);
        Assert.IsType<StreamItem.EndCase>((await endReader.MoveNextAsync() ? endReader.Current : null!));
        Assert.False(await endReader.MoveNextAsync());
        Assert.Equal(0, f.Session.LiveSubscriptions);
        await endReader.DisposeAsync();
    }

    [Fact]
    public async Task CancelledReadUnregistersWithoutDeliveringAnEnd()
    {
        var f = new SessionFixture();
        var result = await f.Session.SubscribeAsync(Option<Cursor>.None, TestContext.Current.CancellationToken);
        var handle = Assert.IsType<SubscribeResult.SubscribedCase>(result).Handle;
        using var cts = new CancellationTokenSource();
        await using var reader = handle.ReadAllAsync(cts.Token).GetAsyncEnumerator(cts.Token);
        Assert.True(await reader.MoveNextAsync()); // snapshot
        Assert.True(await reader.MoveNextAsync()); // barrier
        var pending = reader.MoveNextAsync().AsTask();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        Assert.Equal(0, f.Session.LiveSubscriptions);
    }

    [Fact]
    public void FakeClockNeverMovesBackwards()
    {
        var clock = new FakeClock(new DurationMs(5));
        clock.Set(new DurationMs(10)); clock.Set(new DurationMs(10));
        Assert.Equal(10UL, clock.Now.Value);
        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Set(new DurationMs(9)));
        Assert.Equal(10UL, clock.Now.Value);
    }

    [Fact] // combined reasons: the outer order must win, never an unauthorized seq or rules effect
    public async Task SimultaneousReasonsFollowTheOuterStageOrder()
    {
        var f = new SessionFixture();
        var original = Command(8, 7);
        var receipt = await Receipt(f, original); // consumes seq 8, version 8
        f.Session.SetPaused(true);
        var appliedBefore = f.Rules.AppliedCommands.Count;

        // old conflict while paused: stage 3 decides (Conflict), not MatchPaused
        Assert.IsType<SubmitResult.ConflictCase>(await f.Session.SubmitAsync(Command(8, 8), TestContext.Current.CancellationToken));
        // unknown old epoch plus wrong seq plus pause: stage 4 (HistoryChanged)
        Assert.Equal(RequestRefusalCode.HistoryChanged, Assert.IsType<SubmitResult.RequestRefusedCase>(
            await f.Session.SubmitAsync(Command(42, 1, epoch: OtherRuntime), TestContext.Current.CancellationToken)).Code);
        // wrong seq plus pause: stage 5 (OutOfOrder), seq untouched
        Assert.Equal(9UL, Assert.IsType<SubmitResult.OutOfOrderCase>(
            await f.Session.SubmitAsync(Command(10, 8), TestContext.Current.CancellationToken)).NextClientSeq);
        // correct seq, wrong version, pause: stage 6 wins over Stale, nothing stored, no seq consumed
        Assert.Equal(RequestRefusalCode.MatchPaused, Assert.IsType<SubmitResult.RequestRefusedCase>(
            await f.Session.SubmitAsync(Command(9, 1), TestContext.Current.CancellationToken)).Code);
        Assert.Equal((9UL, 8UL, appliedBefore), (f.Session.NextClientSeq, f.Session.StateVersion, f.Rules.AppliedCommands.Count));
        // after release the same fresh request becomes a stale receipt and consumes the seq
        f.Session.SetPaused(false);
        Assert.IsType<SubmitReceipt.StaleCase>(await Receipt(f, Command(9, 1)));
        Assert.Equal(10UL, f.Session.NextClientSeq);
        Assert.Same(receipt, Assert.IsType<SubmitResult.ReceiptCase>(await f.Session.SubmitAsync(original, TestContext.Current.CancellationToken)).Receipt);
    }

    [Fact] // CT-19, fake side
    public async Task ReceiptAndIssuedSnapshotStayEqualAfterCallerMutatesItsInputLists()
    {
        var f = new SessionFixture();
        var path = new List<Hex> { new(0, 0), new(1, 0) };
        var command = new Command.MoveCase(new UnitId("u"), new Seq<Hex>(path));
        var request = Command(8, 7, command);
        var receipt = await Receipt(f, request);
        path.Add(new Hex(9, 9)); path[0] = new Hex(5, 5);
        Assert.Equal(2, command.Path.Count);
        Assert.Equal(new Hex(0, 0), command.Path[0]);
        Assert.Same(receipt, Assert.IsType<SubmitResult.ReceiptCase>(await f.Session.SubmitAsync(request, TestContext.Current.CancellationToken)).Receipt);
        var copy = command.Path.ToArray(); copy[0] = new Hex(7, 7);
        Assert.Equal(new Hex(0, 0), command.Path[0]);

        // a snapshot built from a mutable source list keeps its nested values after source list and array copy change
        var sourceCells = new List<TerrainCell> { new(new Hex(0, 0), new TerrainId("plain"), false), new(new Hex(1, 0), new TerrainId("road"), true) };
        f.Rules.ViewAfterScript = v => View(v) with { Cells = new Seq<TerrainCell>(sourceCells) };
        var (handle, reader, items) = await Open(f.Session, Option<Cursor>.None);
        var snapshot = Assert.IsType<StreamItem.SnapshotCase>(items[0]).Snapshot;
        var cursorBefore = snapshot.Cursor; var versionBefore = snapshot.View.StateVersion; var statusBefore = snapshot.Runtime;
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f, Command(9, 8)));
        f.Session.SetPaused(true);
        var cells = snapshot.View.Cells.ToArray();
        sourceCells.Clear(); sourceCells.Add(new TerrainCell(new Hex(9, 9), new TerrainId("x"), false));
        cells[0] = new TerrainCell(new Hex(7, 7), new TerrainId("y"), true);
        Assert.Equal((cursorBefore, versionBefore, statusBefore), (snapshot.Cursor, snapshot.View.StateVersion, snapshot.Runtime));
        Assert.Equal(2, snapshot.View.Cells.Count);
        Assert.Equal(new TerrainCell(new Hex(0, 0), new TerrainId("plain"), false), snapshot.View.Cells[0]);
        Assert.Equal(new TerrainCell(new Hex(1, 0), new TerrainId("road"), true), snapshot.View.Cells[1]);
        await reader.DisposeAsync(); await handle.DisposeAsync();
    }

    /// <summary>Subscribes through the interface and reads up to and including the Synchronized barrier.</summary>
    private static async Task<(SubscriptionHandle Handle, IAsyncEnumerator<StreamItem> Reader, List<StreamItem> Items)> Open(IGameSession session, Option<Cursor> cursor)
    {
        var result = await session.SubscribeAsync(cursor, TestContext.Current.CancellationToken);
        var handle = Assert.IsType<SubscribeResult.SubscribedCase>(result).Handle;
        var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        var items = new List<StreamItem>();
        while (await reader.MoveNextAsync()) { items.Add(reader.Current); if (reader.Current is StreamItem.SynchronizedCase) break; }
        return (handle, reader, items);
    }

    private static async Task<List<StreamItem>> Read(SessionFixture f, Cursor cursor)
    {
        var (handle, reader, items) = await Open(f.Session, Option<Cursor>.Some(cursor));
        await reader.DisposeAsync(); await handle.DisposeAsync();
        return items;
    }
}
