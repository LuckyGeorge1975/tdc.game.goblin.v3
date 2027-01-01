using Goblin.Client.Core;
using Goblin.Contracts;
using Xunit;
using static Goblin.Client.Tests.FakeSession;

namespace Goblin.Client.Tests;

public sealed class GameFlowTests
{
    private static readonly Seq<Hex> Path = new([new Hex(0, 0), new Hex(1, 0)]);

    private static async Task<(GameFlow Flow, FakeSession Session)> Joined()
    {
        var session = new FakeSession();
        var flow = new GameFlow(session, Match, Seat);
        await flow.JoinAsync();
        flow.Apply(Synchronized(7));
        flow.Select(Tank);
        return (flow, session);
    }

    [Fact]
    public async Task ConfirmedMoveSendsExactlyThePreviewedCommandAndWaitsForTheView()
    {
        var (flow, session) = await Joined();
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);

        var sent = Assert.Single(session.Submitted);
        Assert.Equal((3UL, 7UL, new Command.MoveCase(Tank, Path)), (sent.ClientSeq, sent.ExpectedStateVersion, sent.Command));
        Assert.False(flow.CanAct);
        flow.Apply(Update(7));
        Assert.True(flow.CanAct);
        Assert.Equal(Tank, flow.SelectedUnit);
    }

    [Fact]
    public async Task ConfirmedShotCarriesOneDirectContribution()
    {
        var (flow, session) = await Joined();
        await flow.PreviewShotAsync(new AbilityId("gun"), Enemy);
        await flow.ConfirmAsync(flow.Preview!);

        var attack = Assert.IsType<Command.AttackCase>(Assert.Single(session.Submitted).Command);
        Assert.Equal(new Contribution(Tank, new AbilityId("gun"), new FireMethod.DirectCase()), Assert.Single(attack.Contributions));
        Assert.Equal(new TargetRef.UnitCase(Enemy), attack.Target);
    }

    [Fact]
    public async Task ForeignUnitsCannotBeSelected()
    {
        var (flow, _) = await Joined();
        flow.Select(Enemy);
        Assert.Equal(Tank, flow.SelectedUnit);
    }

    [Fact]
    public async Task CancelDropsThePreviewBeforeTheSelectionAndSendsNothing()
    {
        var (flow, session) = await Joined();
        await flow.PreviewMoveAsync(Path);
        flow.Cancel();
        Assert.Null(flow.Preview);
        Assert.Equal(Tank, flow.SelectedUnit);
        flow.Cancel();
        Assert.Null(flow.SelectedUnit);
        Assert.Empty(session.Submitted);
    }

    [Fact]
    public async Task DoubleConfirmSendsOnce()
    {
        var (flow, session) = await Joined();
        var answer = new TaskCompletionSource<SubmitResult>();
        session.OnSubmit = _ => answer.Task;
        await flow.PreviewMoveAsync(Path);
        var shown = flow.Preview!;

        var first = flow.ConfirmAsync(shown);
        await flow.ConfirmAsync(shown);
        Assert.True(flow.IsSubmitting);
        answer.SetResult(Accepted(session.Submitted[0]));
        await first;
        await flow.ConfirmAsync(shown);

        Assert.Single(session.Submitted);
    }

    [Fact]
    public async Task PhaseChangeDiscardsThePreviewAndIgnoresOldButtons()
    {
        var (flow, session) = await Joined();
        var movement = flow.PhaseEnd!;
        await flow.PreviewMoveAsync(Path);
        var shown = flow.Preview!;

        flow.Apply(Update(7, Phase.Fire));
        Assert.Null(flow.Preview);
        await flow.ConfirmAsync(shown);
        await flow.EndPhaseAsync(movement);
        Assert.Empty(session.Submitted);

        await flow.EndPhaseAsync(flow.PhaseEnd!);
        Assert.IsType<Command.EndPhaseCase>(Assert.Single(session.Submitted).Command);
    }

    [Fact]
    public async Task LateQueryAnswerForAnOlderViewIsDiscarded()
    {
        var (flow, session) = await Joined();
        var answer = new TaskCompletionSource<QueryResult>();
        session.OnQuery = _ => answer.Task;

        var pending = flow.PreviewMoveAsync(Path);
        flow.Apply(Update(7));
        answer.SetResult(Legal(session.Queried[0]));
        await pending;

        Assert.Null(flow.Preview);
    }

    [Fact]
    public async Task PauseAndReleaseAtTheSameVersionRequireANewPreview()
    {
        var (flow, _) = await Joined();
        await flow.PreviewMoveAsync(Path);

        flow.Apply(new StreamItem.RuntimeCase(Status(7, revision: 1, paused: true)));
        Assert.False(flow.CanAct);
        flow.Apply(new StreamItem.RuntimeCase(Status(7, revision: 2)));

        Assert.True(flow.CanAct);
        Assert.Null(flow.Preview);
    }

    [Fact]
    public async Task IllegalPreviewStaysVisibleButCannotBeConfirmed()
    {
        var (flow, session) = await Joined();
        session.OnQuery = query => Task.FromResult<QueryResult>(new QueryResult.SuccessCase(query.StateVersion,
            Hash(query.StateVersion), new QueryPayload.MovementLegalityCase(
                new MovementLegality.IllegalCase(Reject(RuleFailureCode.BudgetExceeded))), query.Runtime));

        await flow.PreviewMoveAsync(Path);
        Assert.NotNull(flow.Preview);
        Assert.False(flow.CanConfirm);
        await flow.ConfirmAsync(flow.Preview);

        Assert.Empty(session.Submitted);
    }

    [Fact]
    public async Task RejectionKeepsTheSelectionAndUsesUpTheSequence()
    {
        var (flow, session) = await Joined();
        session.OnSubmit = envelope => Task.FromResult<SubmitResult>(new SubmitResult.ReceiptCase(
            new SubmitReceipt.RejectedCase(Ref(envelope), 7, Reject(RuleFailureCode.PathUnavailable))));
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);

        Assert.IsType<Notice.Rejected>(flow.Notice);
        Assert.Equal(Tank, flow.SelectedUnit);
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);
        Assert.Equal([3UL, 4UL], session.Submitted.Select(e => e.ClientSeq));
    }

    [Fact]
    public async Task StaleReceiptLocksUntilTheViewCatchesUpWithoutResending()
    {
        var (flow, session) = await Joined();
        session.OnSubmit = envelope => Task.FromResult<SubmitResult>(new SubmitResult.ReceiptCase(
            new SubmitReceipt.StaleCase(Ref(envelope), 7, 8)));
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);

        Assert.IsType<Notice.Outdated>(flow.Notice);
        Assert.False(flow.CanAct);
        flow.Apply(Update(7));
        Assert.True(flow.CanAct);
        Assert.Null(flow.Preview);
        Assert.Single(session.Submitted);
    }

    [Fact]
    public async Task UnansweredSubmitIsRetriedUnchanged()
    {
        var (flow, session) = await Joined();
        session.OnSubmit = _ => Task.FromException<SubmitResult>(new IOException());
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);
        Assert.IsType<Notice.SubmitUnclear>(flow.Notice);
        Assert.False(flow.CanAct);

        session.OnSubmit = envelope => Task.FromResult(Accepted(envelope));
        await flow.RetryAsync();

        Assert.Equal(2, session.Submitted.Count);
        Assert.Same(session.Submitted[0], session.Submitted[1]);
        Assert.False(flow.CanRetry);
    }

    [Fact]
    public async Task NewHostHistoryDropsTheUnansweredSubmit()
    {
        var (flow, session) = await Joined();
        session.OnSubmit = _ => Task.FromException<SubmitResult>(new IOException());
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);

        flow.Apply(new StreamItem.SnapshotCase(Snapshot(5, nextSeq: 2, epoch: Runtime2)));

        Assert.IsType<Notice.IntentLost>(flow.Notice);
        Assert.False(flow.CanRetry);
        Assert.Equal(5UL, flow.View!.StateVersion);
        flow.Apply(Synchronized(5, epoch: Runtime2));
        Assert.True(flow.CanAct);
    }

    [Fact]
    public async Task SequenceConflictLocksUntilRejoin()
    {
        var (flow, session) = await Joined();
        session.OnSubmit = _ => Task.FromResult<SubmitResult>(new SubmitResult.OutOfOrderCase(9));
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);
        Assert.IsType<Notice.RejoinRequired>(flow.Notice);
        Assert.False(flow.CanAct);

        session.Joined = Snapshot(7, nextSeq: 9);
        session.OnSubmit = envelope => Task.FromResult(Accepted(envelope));
        await flow.JoinAsync();
        flow.Apply(Synchronized(7));
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);

        Assert.Equal(9UL, session.Submitted[^1].ClientSeq);
    }

    [Fact]
    public async Task PhaseEndShownBeforeARestoreDoesNothing()
    {
        var (flow, session) = await Joined();
        var shown = flow.PhaseEnd!;

        flow.Apply(new StreamItem.SnapshotCase(Snapshot(7, epoch: Runtime2)));
        flow.Apply(Synchronized(7, epoch: Runtime2));
        await flow.EndPhaseAsync(shown);

        Assert.True(flow.CanAct);
        Assert.Empty(session.Submitted);
    }

    [Fact]
    public async Task JoinAndSnapshotStayLockedUntilSynchronized()
    {
        var flow = new GameFlow(new FakeSession(), Match, Seat);
        await flow.JoinAsync();
        Assert.False(flow.CanAct);
        flow.Apply(Synchronized(7));
        Assert.True(flow.CanAct);

        flow.Apply(new StreamItem.SnapshotCase(Snapshot(7)));
        Assert.False(flow.CanAct);
        Assert.Null(flow.PhaseEnd);
    }

    [Fact]
    public async Task RuntimeAheadOfTheViewLocksUntilItsUpdateArrives()
    {
        var (flow, _) = await Joined();
        flow.Apply(new StreamItem.RuntimeCase(Status(8, revision: 1, paused: true)));
        Assert.False(flow.CanAct);
        Assert.False(flow.IsPaused);

        flow.Apply(Update(7));

        Assert.True(flow.IsPaused);
        Assert.False(flow.CanAct);
    }

    [Theory]
    [InlineData(RequestRefusalCode.RequestLimitExceeded)]
    [InlineData(RequestRefusalCode.WriterReplaced)]
    public async Task RetryRefusedBeforeTheReceiptSearchKeepsTheOriginalRequest(RequestRefusalCode code)
    {
        var (flow, session) = await Joined();
        session.OnSubmit = _ => Task.FromException<SubmitResult>(new IOException());
        await flow.PreviewMoveAsync(Path);
        await flow.ConfirmAsync(flow.Preview!);

        session.OnSubmit = _ => Task.FromResult<SubmitResult>(new SubmitResult.RequestRefusedCase(code));
        await flow.RetryAsync();

        Assert.True(flow.CanRetry);
        Assert.False(flow.CanAct);
        session.OnSubmit = envelope => Task.FromResult(Accepted(envelope));
        await flow.JoinAsync();
        Assert.False(flow.CanRetry);
        flow.Apply(Synchronized(7));
        Assert.False(flow.CanAct);
        await flow.RetryAsync();
        Assert.All(session.Submitted, sent => Assert.Same(session.Submitted[0], sent));
        Assert.False(flow.CanRetry);
    }

    [Fact]
    public async Task PendingQueryBlocksThePhaseEnd()
    {
        var (flow, session) = await Joined();
        var shown = flow.PhaseEnd!;
        var answer = new TaskCompletionSource<QueryResult>();
        session.OnQuery = _ => answer.Task;

        var pending = flow.PreviewMoveAsync(Path);
        Assert.False(flow.CanAct);
        await flow.EndPhaseAsync(shown);
        answer.SetResult(Legal(session.Queried[0]));
        await pending;

        Assert.Empty(session.Submitted);
        Assert.True(flow.CanAct);
    }

    [Fact]
    public async Task StaleRuntimeLocksUntilThatRuntimeArrives()
    {
        var (flow, session) = await Joined();
        session.OnQuery = query => Task.FromResult<QueryResult>(
            new QueryResult.StaleRuntimeCase(query.Runtime, new RuntimeStamp(Runtime, 2)));
        await flow.PreviewMoveAsync(Path);

        Assert.False(flow.CanAct);
        flow.Apply(new StreamItem.RuntimeCase(Status(7, revision: 1)));
        Assert.False(flow.CanAct);
        flow.Apply(new StreamItem.RuntimeCase(Status(7, revision: 2)));
        Assert.True(flow.CanAct);
    }

    [Fact]
    public async Task LateBarrierOfTheReplacedSubscriptionDoesNotUnlockARejoin()
    {
        var (flow, _) = await Joined();
        var replaced = flow.Subscription;
        await flow.JoinAsync();

        flow.Apply(replaced, Synchronized(7));
        Assert.False(flow.CanAct);
        flow.Apply(Synchronized(7));
        Assert.True(flow.CanAct);
    }

    [Fact]
    public async Task ResubscribeAfterResyncRejectsOldItemsWithoutJoiningAgain()
    {
        var (flow, _) = await Joined();
        var old = flow.Subscription;
        flow.Apply(old, new StreamItem.EndCase(StreamEndReason.ResyncRequired));
        flow.Apply(old, Synchronized(7));
        Assert.False(flow.CanAct);

        var current = flow.BeginSubscription();
        flow.Apply(current, new StreamItem.SnapshotCase(Snapshot(7)));
        flow.Apply(old, Synchronized(7));
        Assert.False(flow.CanAct);

        flow.Apply(current, Synchronized(7));
        Assert.True(flow.CanAct);
    }

    [Theory]
    [InlineData(StreamEndReason.TransportLost, false)]
    [InlineData(StreamEndReason.ResyncRequired, false)]
    [InlineData(StreamEndReason.ResyncRequired, true)]
    public async Task ReplacedSnapshotKeepsWriterLockedAfterBarrier(StreamEndReason reason, bool hasPendingSubmit)
    {
        var (flow, session) = await Joined();
        if (hasPendingSubmit)
        {
            session.OnSubmit = _ => Task.FromException<SubmitResult>(new IOException());
            await flow.EndPhaseAsync(flow.PhaseEnd!);
            Assert.True(flow.CanRetry);
        }

        flow.Apply(new StreamItem.EndCase(reason));
        var current = flow.BeginSubscription();
        flow.Apply(current, new StreamItem.SnapshotCase(ReplacedSnapshot(7)));
        flow.Apply(current, Synchronized(7));

        Assert.False(flow.CanAct);
        Assert.False(flow.CanRetry);
        Assert.Null(flow.PhaseEnd);
        Assert.Equal(new Notice.Refused(RequestRefusalCode.WriterReplaced), flow.Notice);
    }

    [Fact]
    public async Task StaleReplacedSnapshotsDoNotLockTheCurrentWriter()
    {
        var (flow, _) = await Joined();
        flow.Apply(new StreamItem.SnapshotCase(Snapshot(7) with { Cursor = new Cursor(FakeSession.Stream, 2) }));
        flow.Apply(Synchronized(7));
        flow.Apply(new StreamItem.SnapshotCase(ReplacedSnapshot(6) with { Cursor = new Cursor(FakeSession.Stream, 3) }));
        flow.Apply(new StreamItem.SnapshotCase(ReplacedSnapshot(7) with { Cursor = new Cursor(FakeSession.Stream, 1) }));

        Assert.True(flow.CanAct);
        Assert.Null(flow.Notice);
    }

    private static Snapshot ReplacedSnapshot(ulong version) => Snapshot(version) with
    {
        WriterResume = Option<WriterResumeInfo>.None,
        SessionStatus = new([new SessionStatus(Seat, SeatConnection.Connected, WriterStatus.Replaced)])
    };

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RetryWaitsForTheCurrentBarrier(bool afterStreamEnd)
    {
        var (flow, session) = await Joined();
        session.OnSubmit = _ => Task.FromException<SubmitResult>(new IOException());
        await flow.EndPhaseAsync(flow.PhaseEnd!);

        if (afterStreamEnd)
        {
            flow.Apply(new StreamItem.EndCase(StreamEndReason.ResyncRequired));
            Assert.False(flow.CanRetry);
            await flow.JoinAsync();
        }
        else flow.Apply(new StreamItem.SnapshotCase(Snapshot(7)));

        Assert.False(flow.CanRetry);
        await flow.RetryAsync();
        Assert.Single(session.Submitted);

        flow.Apply(Synchronized(7));
        await flow.RetryAsync();
        Assert.Equal(2, session.Submitted.Count);
        Assert.Same(session.Submitted[0], session.Submitted[1]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OverlappingQueryAnswersNeverLowerTheRuntimeLock(bool laterIsPause)
    {
        var (flow, session) = await Joined();
        var first = new TaskCompletionSource<QueryResult>();
        var second = new TaskCompletionSource<QueryResult>();
        session.OnQuery = _ => session.Queried.Count == 1 ? first.Task : second.Task;
        var older = flow.PreviewMoveAsync(Path);
        var newer = flow.PreviewMoveAsync(Path);

        first.SetResult(new QueryResult.StaleRuntimeCase(session.Queried[0].Runtime, new RuntimeStamp(Runtime, 3)));
        await older;
        second.SetResult(laterIsPause
            ? new QueryResult.RequestRefusedCase(RequestRefusalCode.MatchPaused)
            : new QueryResult.StaleRuntimeCase(session.Queried[1].Runtime, new RuntimeStamp(Runtime, 2)));
        await newer;

        flow.Apply(new StreamItem.RuntimeCase(Status(7, revision: 2)));
        Assert.False(flow.CanAct);
        flow.Apply(new StreamItem.RuntimeCase(Status(8, revision: 3)));
        Assert.False(flow.CanAct);
        flow.Apply(Update(7));
        Assert.True(flow.CanAct);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task PausedRefusalLocksUntilALaterRuntime(bool onSubmit)
    {
        var (flow, session) = await Joined();
        if (onSubmit)
        {
            session.OnSubmit = _ => Task.FromResult<SubmitResult>(
                new SubmitResult.RequestRefusedCase(RequestRefusalCode.MatchPaused));
            await flow.EndPhaseAsync(flow.PhaseEnd!);
        }
        else
        {
            session.OnQuery = _ => Task.FromResult<QueryResult>(
                new QueryResult.RequestRefusedCase(RequestRefusalCode.MatchPaused));
            await flow.PreviewMoveAsync(Path);
        }

        Assert.False(flow.CanAct);
        flow.Apply(new StreamItem.RuntimeCase(Status(7, revision: 2)));
        Assert.True(flow.CanAct);
    }
}
