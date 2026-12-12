using Goblin.Contracts;
using Xunit;
using static Goblin.Testing.Tests.SessionFixture;

namespace Goblin.Testing.Tests;

/// <summary>Scripted writer-binding (stage 2) and deadline (stage 7) cases: CT-71, CT-81, CT-86 (deadline part), join/resume.</summary>
public class WriterAndDeadlineTests
{
    private static readonly VersionId Contract = new(ContractBaseline.ContractVersion);

    private static JoinRequest Join(JoinMode mode, VersionId? version = null, SeatId? seat = null) =>
        new(Match, seat ?? Seat, version ?? Contract, mode);

    private static async Task<WriterResumeInfo> JoinWriter(InMemorySession host)
    {
        var joined = Assert.IsType<JoinResult.JoinedCase>(await host.JoinAsync(Join(new JoinMode.WriterCase()), TestContext.Current.CancellationToken));
        return Assert.IsType<Option<WriterResumeInfo>.SomeCase>(joined.Snapshot.WriterResume).Value;
    }

    private static async Task<SubmitResult> Submit(IGameSession s, CommandEnvelope e) => await s.SubmitAsync(e, TestContext.Current.CancellationToken);

    private static async Task<SubmitReceipt> Receipt(IGameSession s, CommandEnvelope e) => Assert.IsType<SubmitResult.ReceiptCase>(await Submit(s, e)).Receipt;

    [Fact] // join: version, seat, resume info
    public async Task JoinChecksVersionAndSeatAndWriterJoinCarriesResumeInfoFromTheAtomicCut()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var ct = TestContext.Current.CancellationToken;
        Assert.Equal(RequestRefusalCode.UnsupportedContractVersion, Assert.IsType<JoinResult.RequestRefusedCase>(
            await host.JoinAsync(Join(new JoinMode.WriterCase(), new VersionId("goblin.contracts.V1")), ct)).Code);
        Assert.Equal(RequestRefusalCode.Unauthorized, Assert.IsType<JoinResult.RequestRefusedCase>(
            await host.JoinAsync(Join(new JoinMode.WriterCase(), seat: new SeatId("b")), ct)).Code);

        var first = await JoinWriter(host);
        Assert.Equal((8UL, Runtime), (first.NextClientSeq, first.RuntimeEpoch));
        Assert.IsType<Option<SubmitReceipt>.NoneCase>(first.LastReceipt);

        var writer = host.Bind(first.BindingId);
        var receipt = await Receipt(writer, Command(8, 7)); // stale-free accept
        var again = await JoinWriter(host); // seq state comes from the control state, not from cursor/version
        Assert.Equal(9UL, again.NextClientSeq);
        Assert.Equal(receipt, Assert.IsType<Option<SubmitReceipt>.SomeCase>(again.LastReceipt).Value);
        Assert.NotEqual(first.BindingId, again.BindingId);
    }

    [Fact] // CT-71: replaced writer is refused for everything, also old retries; receipts stay with the key
    public async Task ReplacedWriterIsRefusedEvenForOldRetriesWhileTheNewBindingGetsTheOriginalReceipt()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var a = host.Bind((await JoinWriter(host)).BindingId);
        var original = Command(8, 7);
        var receipt = await Receipt(a, original);
        Assert.Single(f.Rules.AppliedCommands);

        var b = host.Bind((await JoinWriter(host)).BindingId); // replaces A at the serial point
        // old binding: exact retry, conflicting retry and fresh request are all WriterReplaced, with no effect
        foreach (var request in new[] { original, Command(8, 8), Command(9, 8) })
            Assert.Equal(RequestRefusalCode.WriterReplaced, Assert.IsType<SubmitResult.RequestRefusedCase>(await Submit(a, request)).Code);
        Assert.Equal((8UL, 9UL, 1), (host.StateVersion, host.NextClientSeq, f.Rules.AppliedCommands.Count));
        // the idempotency key is not tied to the binding: B repeats the same request and gets the original receipt
        Assert.Equal(receipt, Assert.IsType<SubmitResult.ReceiptCase>(await Submit(b, original)).Receipt);
        Assert.IsType<SubmitResult.ConflictCase>(await Submit(b, Command(8, 8)));
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(b, Command(9, 8)));
        Assert.Equal(2, f.Rules.AppliedCommands.Count);
    }

    [Fact] // CT-81: read-only, agent-bound seat, internal controller
    public async Task ReadOnlyCannotWriteButReadsAndAnAgentBoundSeatRefusesPublicWriters()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var ct = TestContext.Current.CancellationToken;
        var writer = host.Bind((await JoinWriter(host)).BindingId);
        var readOnly = host.Bind(null);
        var readOnlyJoin = Assert.IsType<JoinResult.JoinedCase>(await readOnly.JoinAsync(Join(new JoinMode.ReadOnlyCase()), ct));
        Assert.IsType<Option<WriterResumeInfo>.NoneCase>(readOnlyJoin.Snapshot.WriterResume); // no binding handed out

        Assert.Equal(RequestRefusalCode.Unauthorized, Assert.IsType<SubmitResult.RequestRefusedCase>(await Submit(readOnly, Command(8, 7))).Code);
        Assert.Empty(f.Rules.AppliedCommands);
        // a read-only join did not displace the writer
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(writer, Command(8, 7)));
        // reads: geometry and current legality with the current context
        var stamp = host.Stamp;
        Assert.IsType<QueryResult.SuccessCase>(await readOnly.QueryAsync(Query(8, stamp, Areas()), ct));
        Assert.IsType<QueryResult.SuccessCase>(await readOnly.QueryAsync(Query(8, stamp, Legal()), ct));
        Assert.IsType<SubscribeResult.SubscribedCase>(await readOnly.SubscribeAsync(Option<Cursor>.None, ct));

        host.SeatIsAgentBound = true;
        Assert.Equal(RequestRefusalCode.Unauthorized, Assert.IsType<JoinResult.RequestRefusedCase>(
            await host.JoinAsync(Join(new JoinMode.WriterCase()), ct)).Code);
        Assert.IsType<JoinResult.JoinedCase>(await host.JoinAsync(Join(new JoinMode.ReadOnlyCase()), ct)); // read-only view stays possible
        // the internal runtime controller path is separately authorized and goes through the same stages
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(host, Command(9, 8)));
        Assert.Equal(10UL, host.NextClientSeq);
    }

    [Fact] // stage 2 before stage 3: no foreign receipt data without write authority
    public async Task UnauthorizedBindingNeverSeesReceiptsOrSeqData()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var writer = host.Bind((await JoinWriter(host)).BindingId);
        var original = Command(8, 7);
        await Receipt(writer, original);
        var readOnly = host.Bind(null);
        var result = await Submit(readOnly, original);
        Assert.Equal(RequestRefusalCode.Unauthorized, Assert.IsType<SubmitResult.RequestRefusedCase>(result).Code);
        Assert.IsNotType<SubmitResult.OutOfOrderCase>(await Submit(readOnly, Command(42, 7)));
    }

    private static TurnToken Token(ulong activation = 1) => new(Seat, activation);

    private sealed class Deadlined
    {
        public readonly SessionFixture F = new();
        public readonly FakeClock Clock = new(new DurationMs(100));
        public Deadlined(ulong at = 150) { F.Session.UseClock(Clock); F.Session.SetDeadline(new DurationMs(at), Token()); }
    }

    [Fact] // stage 7: timeout first, then the request against the new state
    public async Task ReachedDeadlineCommitsTimeoutFirstAndTheOldExpectedVersionIsStaleWithSeqConsumption()
    {
        var d = new Deadlined();
        var host = d.F.Session;
        // before the deadline nothing happens
        Assert.False(host.ExpireIfDue());
        d.Clock.Set(new DurationMs(150)); // exactly at the deadline counts as reached
        var receipt = await Receipt(host, Command(8, 7));
        var stale = Assert.IsType<SubmitReceipt.StaleCase>(receipt);
        Assert.Equal((7UL, 8UL), (stale.Expected, stale.Actual)); // timeout moved the version first
        Assert.Equal(9UL, host.NextClientSeq); // stale consumes the seq
        Assert.Empty(d.F.Rules.AppliedCommands); // no command effect
        Assert.Equal([Token()], host.TimeoutCommits);
        Assert.Equal(1UL, host.Cursor.Position);
        // exactly once: later requests and ticks do not time out again
        Assert.False(host.ExpireIfDue());
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(host, Command(9, 8)));
        Assert.Single(host.TimeoutCommits);
    }

    [Fact]
    public async Task RequestExpectingTheNewVersionIsJudgedAgainstTheStateAfterTheTimeout()
    {
        var d = new Deadlined();
        var host = d.F.Session;
        d.Clock.Set(new DurationMs(151));
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(host, Command(8, 8))); // version 7 -> timeout 8 -> accepted 9
        Assert.Equal(9UL, host.StateVersion);
        Assert.Equal(2UL, host.Cursor.Position);
    }

    [Fact] // C1-HOST: deadline before pause
    public async Task DueTimeoutCommitsAtTheUnpausedCutBeforeThePauseTakesEffect()
    {
        var d = new Deadlined();
        var host = d.F.Session;
        d.Clock.Set(new DurationMs(150));
        host.SetPaused(true);
        Assert.Equal(8UL, host.StateVersion);
        Assert.Equal([Token()], host.TimeoutCommits);
        Assert.True(host.Paused);
        Assert.Equal(8UL, host.Capture().StateVersion); // consistent with the same cut
        Assert.Single(host.TimeoutCommits);
    }

    [Fact] // pause exemption, token binding, historical receipts
    public async Task PausedBeforeTheDeadlineNeverTimesOutAndHistoricalReceiptsStayAnswerable()
    {
        var d = new Deadlined();
        var host = d.F.Session;
        var original = Command(8, 7);
        var receipt = await Receipt(host, original);
        host.SetPaused(true); // before the deadline
        d.Clock.Set(new DurationMs(500));
        Assert.False(host.ExpireIfDue());
        Assert.Equal(8UL, host.Capture().StateVersion);
        Assert.Equal(RequestRefusalCode.MatchPaused, Assert.IsType<SubmitResult.RequestRefusedCase>(await Submit(host, Command(9, 8))).Code);
        Assert.Equal(receipt, Assert.IsType<SubmitResult.ReceiptCase>(await Submit(host, original)).Receipt); // stage 3 before any timeout
        Assert.Empty(host.TimeoutCommits);
        host.SetPaused(false);
        Assert.False(host.ApplyTimeExpired(Token(2))); // a token that is not the current deadline's has no effect
        Assert.Empty(host.TimeoutCommits);
        // the pause held the activation clock: 50 of 100..150 were left, the time spent paused does not count
        Assert.False(host.ExpireIfDue());
        d.Clock.Set(new DurationMs(549));
        Assert.False(host.ExpireIfDue());
        d.Clock.Set(new DurationMs(550));
        Assert.True(host.ExpireIfDue()); // the current token fires once the remaining time has run
        Assert.Single(host.TimeoutCommits);
    }

    [Fact]
    public async Task NoClockSessionNeverTimesOutOnEitherEntryPath()
    {
        var f = new SessionFixture();
        f.Session.SetDeadline(new DurationMs(0), Token());
        Assert.False(f.Session.ExpireIfDue());
        Assert.False(f.Session.ApplyTimeExpired(Token()));
        Assert.Equal(7UL, f.Session.StateVersion);
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f.Session, Command(8, 7)));
        Assert.Empty(f.Session.TimeoutCommits);
    }

    private static async Task<Snapshot> ResyncSnapshot(IGameSession s)
    {
        var handle = Assert.IsType<SubscribeResult.SubscribedCase>(await s.SubscribeAsync(Option<Cursor>.None, TestContext.Current.CancellationToken)).Handle;
        await using var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.True(await reader.MoveNextAsync());
        var snapshot = Assert.IsType<StreamItem.SnapshotCase>(reader.Current).Snapshot;
        await handle.DisposeAsync();
        return snapshot;
    }

    [Fact] // resync of the current writer carries the control state and creates no new binding
    public async Task WriterResyncCarriesCurrentControlStateAfterAStaleReceiptWithoutRebinding()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var resume = await JoinWriter(host);
        var writer = host.Bind(resume.BindingId);
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(writer, Command(8, 7)));
        var stale = await Receipt(writer, Command(9, 7)); // stale consumes seq; version is 8
        Assert.IsType<SubmitReceipt.StaleCase>(stale);

        var info = Assert.IsType<Option<WriterResumeInfo>.SomeCase>((await ResyncSnapshot(writer)).WriterResume).Value;
        Assert.Equal((resume.BindingId, 10UL, Runtime), (info.BindingId, info.NextClientSeq, info.RuntimeEpoch));
        Assert.NotEqual(host.StateVersion + 1, info.NextClientSeq); // not derived from version/cursor
        Assert.Equal(stale, Assert.IsType<Option<SubmitReceipt>.SomeCase>(info.LastReceipt).Value);
        // binding unchanged: still the active writer, the next seq is still accepted
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(writer, Command(10, 8)));
    }

    [Fact]
    public async Task ReadOnlyAndReplacedBindingsGetNoWriteControlDataOnResync()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var old = host.Bind((await JoinWriter(host)).BindingId);
        Assert.IsType<Option<WriterResumeInfo>.SomeCase>((await ResyncSnapshot(old)).WriterResume);
        await JoinWriter(host); // replaces the old binding
        Assert.IsType<Option<WriterResumeInfo>.NoneCase>((await ResyncSnapshot(old)).WriterResume);
        Assert.IsType<Option<WriterResumeInfo>.NoneCase>((await ResyncSnapshot(host.Bind(null))).WriterResume);
    }

    [Fact] // CT-86, deadline part: the cut follows the normal timeout commit
    public async Task CaptureBeforeTheDeadlineIsConsistentAndAtOrAfterItFollowsTheTimeoutCommit()
    {
        var d = new Deadlined();
        var host = d.F.Session;
        var before = host.Capture();
        Assert.Equal((7UL, 8UL), (before.StateVersion, before.NextClientSeq));
        Assert.Empty(host.TimeoutCommits);

        var handle = Assert.IsType<SubscribeResult.SubscribedCase>(await host.SubscribeAsync(Option<Cursor>.None, TestContext.Current.CancellationToken)).Handle;
        await using var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.True(await reader.MoveNextAsync()); Assert.True(await reader.MoveNextAsync()); // snapshot, barrier

        d.Clock.Set(new DurationMs(150));
        var cut = host.Capture();
        Assert.Equal(8UL, cut.StateVersion); // timeout committed before the cut
        Assert.Single(host.TimeoutCommits);
        Assert.True(await reader.MoveNextAsync()); // ordered update published with the commit
        var update = Assert.IsType<StreamItem.UpdateCase>(reader.Current).Update;
        Assert.Equal((7UL, 8UL, 1UL), (update.FromVersion, update.ToVersion, update.Cursor.Position));
        Assert.Equal(cut.StateVersion, host.Capture().StateVersion); // no second timeout by capturing again
        Assert.Single(host.TimeoutCommits);
        await handle.DisposeAsync();
    }
}
