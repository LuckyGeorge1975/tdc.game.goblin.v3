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

    [Fact] // CT-02 companion: other stream epoch and zero catch-up
    public async Task ForeignEpochCursorGetsSnapshotAndBarrierAndBarrierAlsoComesWithNothingToCatchUp()
    {
        var f = new SessionFixture();
        var snapshot = new Snapshot(f.Session.Cursor, View(7), new(new string('c', 64)), Option<ClockSample>.None,
            Option<WriterResumeInfo>.None, Seq<SessionStatus>.Empty, f.Session.Status);
        var foreign = new Cursor(new EpochId(new Guid("00000000-0000-4000-8000-000000002099")), 0);
        var items = await Read(f, foreign, snapshot);
        Assert.IsType<StreamItem.SnapshotCase>(items[0]);
        Assert.IsType<StreamItem.SynchronizedCase>(Assert.Single(items.Skip(1)));
        var current = await Read(f, f.Session.Cursor);
        Assert.IsType<StreamItem.SynchronizedCase>(Assert.Single(current));
    }

    [Fact] // CT-19, fake side
    public async Task ReceiptAndSnapshotStayEqualAfterCallerMutatesItsInputLists()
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
    }

    private static async Task<List<StreamItem>> Read(SessionFixture f, Cursor cursor, Snapshot? snapshot = null)
    {
        var result = await f.Session.SubscribeAsync(Option<Cursor>.Some(cursor), snapshot, TestContext.Current.CancellationToken);
        await using var handle = Assert.IsType<SubscribeResult.SubscribedCase>(result).Handle;
        var items = new List<StreamItem>();
        await foreach (var item in handle.ReadAllAsync(TestContext.Current.CancellationToken)) items.Add(item);
        return items;
    }
}
