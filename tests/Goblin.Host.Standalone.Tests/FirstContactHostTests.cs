using System.Security.Cryptography;
using System.Text;
using Goblin.Content.FirstContact;
using Goblin.Contracts;
using Goblin.Rules;
using Xunit;

namespace Goblin.Host.Standalone.Tests;

public sealed class FirstContactHostTests
{
    private static readonly RequestLimits Limits = new(1_000_000, 10_000, 10_000, 100);
    private static readonly SeatId A = new("A");
    private static readonly SeatId B = new("B");
    private static readonly VersionId Contract = new(ContractBaseline.ContractVersion);
    private static readonly Command.EndPhaseCase EndPhase = new();
    private static readonly Query.LegalActionsCase LegalActions = new(Option<UnitId>.None);

    [Fact]
    public async Task Published_mission_queries_moves_and_hands_control_to_the_other_seat()
    {
        using var host = Created(FirstContactHost.Start(Limits));
        var first = host.BindSeat(A);
        var second = host.BindSeat(B);
        var initial = await Join(host, first, A);
        await Join(host, second, B);
        Assert.Equal(14, initial.View.Units.Count);
        Assert.IsType<Option<ClockSample>.NoneCase>(initial.Clock);

        await using var updates = Assert.IsType<SubscribeResult.SubscribedCase>(
            await second.SubscribeAsync(Option<Cursor>.None, TestContext.Current.CancellationToken)).Handle;
        await using var reader = updates.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        var secondView = Assert.IsType<StreamItem.SnapshotCase>(await Next(reader)).Snapshot;
        Assert.Equal(secondView.Cursor, Assert.IsType<StreamItem.SynchronizedCase>(await Next(reader)).Cursor);
        Assert.NotEqual(initial.Cursor.Epoch, secondView.Cursor.Epoch);

        var query = new QueryEnvelope(host.MatchId, A, initial.View.StateVersion, initial.Runtime.Stamp, LegalActions);
        var success = Assert.IsType<QueryResult.SuccessCase>(await first.QueryAsync(query, TestContext.Current.CancellationToken));
        Assert.Equal(initial.ViewHash, success.ViewHash);
        Assert.IsType<QueryResult.RequestRefusedCase>(await second.QueryAsync(query, TestContext.Current.CancellationToken));
        var move = Assert.IsType<QueryPayload.LegalActionsCase>(success.Payload).Result.Actions.OfType<Command.MoveCase>().First();
        var validation = Assert.IsType<QueryResult.SuccessCase>(await first.QueryAsync(
            query with { Query = new Query.ValidateMoveCase(move.UnitId, move.Path) }, TestContext.Current.CancellationToken));
        Assert.IsType<MovementLegality.LegalCase>(Assert.IsType<QueryPayload.MovementLegalityCase>(validation.Payload).Result);

        var envelope = new CommandEnvelope(host.MatchId, initial.Runtime.Stamp.Epoch, A, Sequence(initial),
            initial.View.StateVersion, move);
        var accepted = await first.SubmitAsync(envelope, TestContext.Current.CancellationToken);
        Assert.IsType<SubmitReceipt.AcceptedCase>(Assert.IsType<SubmitResult.ReceiptCase>(accepted).Receipt);
        Assert.Equal(accepted, await first.SubmitAsync(envelope, TestContext.Current.CancellationToken));
        Assert.IsType<SubmitResult.ConflictCase>(await first.SubmitAsync(envelope with { Command = EndPhase }, TestContext.Current.CancellationToken));

        var update = Assert.IsType<StreamItem.UpdateCase>(await Next(reader)).Update;
        Assert.Equal(B, update.ViewAfter.SeatId);
        Assert.Contains(update.Events, item => item is PlayerEvent.UnitShownCase shown && shown.Unit.Id == move.UnitId);
        Assert.IsType<QueryResult.StaleQueryCase>(await first.QueryAsync(query, TestContext.Current.CancellationToken));

        var running = Assert.IsType<TurnState.RunningCase>(update.ViewAfter.Turn);
        var sequence = envelope.ClientSeq + 1;
        var version = update.ToVersion;
        while (running.Stamp.ActiveSeat == A)
        {
            var phase = await first.SubmitAsync(envelope with
            {
                ClientSeq = sequence++, ExpectedStateVersion = version, Command = EndPhase
            }, TestContext.Current.CancellationToken);
            Assert.IsType<SubmitReceipt.AcceptedCase>(Assert.IsType<SubmitResult.ReceiptCase>(phase).Receipt);
            update = Assert.IsType<StreamItem.UpdateCase>(await Next(reader)).Update;
            version = update.ToVersion;
            running = Assert.IsType<TurnState.RunningCase>(update.ViewAfter.Turn);
        }
        Assert.Equal(B, running.Stamp.ActiveSeat);
        Assert.IsType<QueryResult.SuccessCase>(await second.QueryAsync(
            query with { SeatId = B, StateVersion = version }, TestContext.Current.CancellationToken));

        await using var replay = Assert.IsType<SubscribeResult.SubscribedCase>(
            await second.SubscribeAsync(Option<Cursor>.Some(secondView.Cursor), TestContext.Current.CancellationToken)).Handle;
        await using var replayReader = replay.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.Equal(secondView.Cursor.Position + 1, Assert.IsType<StreamItem.UpdateCase>(await Next(replayReader)).Update.Cursor.Position);
    }

    [Fact]
    public async Task Terminal_state_is_published_and_restart_retires_old_sessions()
    {
        var original = FirstContactMission.CreateSnapshot(FirstContactCatalog.Reference);
        var limited = original with { Mission = original.Mission with { TurnLimit = Option<MissionTurnLimit>.Some(new(1)) } };
        var rng = FirstContactComposition.CreateRng(FirstContactMission.SeedValue, FirstContactMission.StreamValue);
        Assert.IsType<HostStartResult.InvalidCase>(FirstContactHost.Start(limited, rng, Limits));

        using var host = Created(FirstContactHost.Start(Rehash(limited), rng, Limits));
        var first = host.BindSeat(A);
        var second = host.BindSeat(B);
        var firstView = await Join(host, first, A);
        var secondView = await Join(host, second, B);
        await using var updates = Assert.IsType<SubscribeResult.SubscribedCase>(
            await first.SubscribeAsync(Option<Cursor>.None, TestContext.Current.CancellationToken)).Handle;
        await using var reader = updates.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        await Next(reader);
        await Next(reader);

        var view = firstView.View;
        var sequenceA = Sequence(firstView);
        var sequenceB = Sequence(secondView);
        var cursor = firstView.Cursor;
        for (var phase = 0; phase < 6 && view.Turn is TurnState.RunningCase running; phase++)
        {
            var isFirst = running.Stamp.ActiveSeat == A;
            var session = isFirst ? first : second;
            var result = await session.SubmitAsync(new(host.MatchId, firstView.Runtime.Stamp.Epoch, running.Stamp.ActiveSeat,
                isFirst ? sequenceA++ : sequenceB++, view.StateVersion, EndPhase), TestContext.Current.CancellationToken);
            Assert.IsType<SubmitReceipt.AcceptedCase>(Assert.IsType<SubmitResult.ReceiptCase>(result).Receipt);
            var update = Assert.IsType<StreamItem.UpdateCase>(await Next(reader)).Update;
            view = update.ViewAfter;
            cursor = update.Cursor;
            if (view.Turn is TurnState.FinishedCase finished)
                Assert.Contains(new PlayerEvent.MatchShownCase(finished.Outcome), update.Events);
        }

        Assert.IsType<TurnState.FinishedCase>(view.Turn);
        var rejected = Assert.IsType<QueryResult.RejectedCase>(await first.QueryAsync(
            new(host.MatchId, A, view.StateVersion, firstView.Runtime.Stamp, LegalActions), TestContext.Current.CancellationToken));
        Assert.Equal(RuleFailureCode.MatchEnded, rejected.Rejection.Code);

        using var replacement = Created(host.Restart());
        Assert.IsType<SubmitResult.MatchUnavailableCase>(await first.SubmitAsync(
            new(host.MatchId, firstView.Runtime.Stamp.Epoch, A, sequenceA, view.StateVersion, EndPhase), TestContext.Current.CancellationToken));
        Assert.Equal(StreamEndReason.MatchUnavailable, Assert.IsType<StreamItem.EndCase>(await Next(reader)).Reason);

        var freshSession = replacement.BindSeat(A);
        var fresh = await Join(replacement, freshSession, A);
        Assert.NotEqual(host.MatchId, replacement.MatchId);
        Assert.NotEqual(firstView.Runtime.Stamp.Epoch, fresh.Runtime.Stamp.Epoch);
        Assert.Equal(firstView.View.StateVersion, fresh.View.StateVersion);
        Assert.Equal(Sequence(firstView), Sequence(fresh));
        await using var freshUpdates = Assert.IsType<SubscribeResult.SubscribedCase>(
            await freshSession.SubscribeAsync(Option<Cursor>.Some(cursor), TestContext.Current.CancellationToken)).Handle;
        await using var freshReader = freshUpdates.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.Equal(fresh, Assert.IsType<StreamItem.SnapshotCase>(await Next(freshReader)).Snapshot);
    }

    [Fact]
    public async Task Rejoining_as_writer_preserves_receipts_and_revokes_the_previous_writer()
    {
        var token = TestContext.Current.CancellationToken;
        using var host = Created(FirstContactHost.Start(Limits));
        var oldWriter = host.BindSeat(A);
        var original = await Join(host, oldWriter, A);
        var request = new CommandEnvelope(host.MatchId, original.Runtime.Stamp.Epoch, A, Sequence(original),
            original.View.StateVersion, EndPhase);
        var result = Assert.IsType<SubmitResult.ReceiptCase>(await oldWriter.SubmitAsync(request, token));
        Assert.IsType<SubmitReceipt.AcceptedCase>(result.Receipt);

        var reader = host.BindSeat(A);
        var readOnly = Assert.IsType<JoinResult.JoinedCase>(await reader.JoinAsync(
            new(host.MatchId, A, Contract, new JoinMode.ReadOnlyCase()), token)).Snapshot;
        Assert.IsType<Option<WriterResumeInfo>.NoneCase>(readOnly.WriterResume);
        Assert.Equal(new SubmitResult.RequestRefusedCase(RequestRefusalCode.Unauthorized),
            await reader.SubmitAsync(request, token));
        Assert.Equal(result, await oldWriter.SubmitAsync(request, token));

        var newWriter = host.BindSeat(A);
        var resumed = await Join(host, newWriter, A);
        var resume = Assert.IsType<Option<WriterResumeInfo>.SomeCase>(resumed.WriterResume).Value;
        Assert.Equal(request.ClientSeq + 1, resume.NextClientSeq);
        Assert.Equal(Option<SubmitReceipt>.Some(result.Receipt), resume.LastReceipt);
        Assert.Equal(new SubmitResult.RequestRefusedCase(RequestRefusalCode.WriterReplaced),
            await oldWriter.SubmitAsync(request, token));
        Assert.Equal(result, await newWriter.SubmitAsync(request, token));
    }

    private static FirstContactHost Created(HostStartResult start) =>
        Assert.IsType<FirstContactHost>(Assert.IsType<HostStartResult.CreatedCase>(start).Host);

    private static async Task<Snapshot> Join(FirstContactHost host, IGameSession session, SeatId seat) =>
        Assert.IsType<JoinResult.JoinedCase>(await session.JoinAsync(
            new JoinRequest(host.MatchId, seat, Contract, new JoinMode.WriterCase()), TestContext.Current.CancellationToken)).Snapshot;

    private static ulong Sequence(Snapshot snapshot) =>
        Assert.IsType<Option<WriterResumeInfo>.SomeCase>(snapshot.WriterResume).Value.NextClientSeq;

    private static async Task<StreamItem> Next(IAsyncEnumerator<StreamItem> reader)
    {
        Assert.True(await reader.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(5)));
        return reader.Current;
    }

    private static StartSnapshot Rehash(StartSnapshot start)
    {
        var canonical = Encoding.UTF8.GetString(ContractJson.SerializeHost(start));
        var payload = Encoding.UTF8.GetBytes("goblin.start.v1\n{" + canonical[(canonical.IndexOf(',') + 1)..]);
        return start with { Digest = new(Convert.ToHexStringLower(SHA256.HashData(payload))) };
    }
}
