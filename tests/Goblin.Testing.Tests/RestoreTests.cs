using Goblin.Contracts;
using Xunit;
using static Goblin.Testing.Tests.SessionFixture;

namespace Goblin.Testing.Tests;

/// <summary>Scripted restore/epoch-change cases (CT-72/82/83/84/89) against the fake; no product conformance is claimed.</summary>
public class RestoreTests
{
    private static async Task<SubmitReceipt> Receipt(InMemorySession s, CommandEnvelope e) =>
        Assert.IsType<SubmitResult.ReceiptCase>(await s.SubmitAsync(e, TestContext.Current.CancellationToken)).Receipt;

    private static async Task<SubmitResult> Submit(InMemorySession s, CommandEnvelope e) =>
        await s.SubmitAsync(e, TestContext.Current.CancellationToken);

    private static InMemorySession Restored(SessionSave save, RuntimeEpochId runtime, EpochId stream, ScriptedRules? rules = null) =>
        Assert.IsType<SessionRestoreResult.Restored>(InMemorySession.Restore(save, runtime, stream, rules ?? NewRules())).Session;

    private static async Task<List<StreamItem>> UpToBarrier(InMemorySession session, Option<Cursor> cursor)
    {
        var handle = Assert.IsType<SubscribeResult.SubscribedCase>(await session.SubscribeAsync(cursor, TestContext.Current.CancellationToken)).Handle;
        var items = new List<StreamItem>();
        await foreach (var item in handle.ReadAllAsync(TestContext.Current.CancellationToken))
        {
            items.Add(item);
            if (item is StreamItem.SynchronizedCase) break;
        }
        await handle.DisposeAsync();
        return items;
    }

    [Fact] // CT-72: older save, lost later request
    public async Task RestoreOfOlderSaveStartsPausedWithSavedCutAndLosesLaterRequestWithoutEffect()
    {
        var f = new SessionFixture(version: 7, nextSeq: 8);
        var save = f.Session.Capture();
        var lost = Command(8, 7);
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f.Session, lost)); // Accepted after the save, then host failure

        var rules = NewRules();
        var host = Restored(save, Runtime2, Stream2, rules);
        Assert.Equal((7UL, 8UL, true), (host.StateVersion, host.NextClientSeq, host.Paused));
        Assert.Equal(new RuntimeStamp(Runtime2, 0), host.Stamp);
        Assert.Equal(new Cursor(Stream2, 0), host.Cursor);

        // the lost request is never executed again, also not while paused (stage 4 before stage 6)
        var refused = Assert.IsType<SubmitResult.RequestRefusedCase>(await Submit(host, lost));
        Assert.Equal(RequestRefusalCode.HistoryChanged, refused.Code);
        Assert.Empty(rules.AppliedCommands);
        Assert.Equal((7UL, 8UL), (host.StateVersion, host.NextClientSeq));

        // a newly formed intent with the current epoch is accepted only after release
        var fresh = Command(8, 7, epoch: Runtime2);
        Assert.Equal(RequestRefusalCode.MatchPaused, Assert.IsType<SubmitResult.RequestRefusedCase>(await Submit(host, fresh)).Code);
        host.SetPaused(false);
        Assert.Equal(new RuntimeStamp(Runtime2, 1), host.Stamp);
        var accepted = Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(host, fresh));
        Assert.Equal((8UL, new Cursor(Stream2, 1)), (accepted.StateVersion, accepted.Cursor));
    }

    [Fact] // CT-72: stored receipts stay exact, NextClientSeq is not reinitialized
    public async Task SavedReceiptStaysExactAcrossEpochsAndSeqIsNotRenumbered()
    {
        var f = new SessionFixture(version: 6, nextSeq: 7);
        var original = Command(7, 6);
        var receipt = await Receipt(f.Session, original);
        var save = f.Session.Capture();
        Assert.Equal((7UL, 8UL), (save.StateVersion, save.NextClientSeq));

        var rules = NewRules();
        var host = Restored(save, Runtime2, Stream2, rules);
        // exact original receipt for the original epoch even though the host is paused and in another epoch
        Assert.Equal(receipt, Assert.IsType<SubmitResult.ReceiptCase>(await Submit(host, original)).Receipt);
        // same seq under the new epoch is another key: below NextClientSeq, so not mappable and without effect
        Assert.Equal(8UL, Assert.IsType<SubmitResult.OutOfOrderCase>(await Submit(host, Command(7, 7, epoch: Runtime2))).NextClientSeq);
        // changed content for the original key is still a Conflict
        Assert.IsType<SubmitResult.ConflictCase>(await Submit(host, Command(7, 6, new Command.MoveCase(new UnitId("u"), new Seq<Hex>([new Hex(0, 0)])))));
        Assert.Empty(rules.AppliedCommands);
        Assert.Equal(save, host.Capture() with { RuntimeEpoch = save.RuntimeEpoch, StreamEpoch = save.StreamEpoch });
    }

    [Fact] // CT-83 and the receipt-cursor part of CT-82
    public async Task OldCursorGetsSnapshotInNewStreamEpochAndNewUpdateStartsAtPositionOne()
    {
        var f = new SessionFixture(version: 7, nextSeq: 8);
        var save = f.Session.Capture(); // cut at version 7, before the commit that is lost
        var oldAccepted = Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f.Session, Command(8, 7))).Cursor;
        var host = Restored(save, Runtime2, Stream2);
        Assert.NotEqual(save.StreamEpoch, host.Cursor.Epoch);

        foreach (var cursor in new[] { new Cursor(StreamEpoch, 20), oldAccepted }) // old sitting cursor and a receipt cursor
        {
            var items = await UpToBarrier(host, Option<Cursor>.Some(cursor));
            var snapshot = Assert.IsType<StreamItem.SnapshotCase>(items[0]).Snapshot;
            var barrier = Assert.IsType<StreamItem.SynchronizedCase>(Assert.Single(items.Skip(1)));
            Assert.Equal(new Cursor(Stream2, 0), snapshot.Cursor);
            Assert.Equal(7UL, snapshot.View.StateVersion);
            Assert.Equal(host.Status, barrier.Runtime);
            Assert.True(barrier.Runtime.Paused);
        }

        // live: release keeps the stream epoch, the first new update has position 1 in the new epoch
        var handle = Assert.IsType<SubscribeResult.SubscribedCase>(await host.SubscribeAsync(Option<Cursor>.None, TestContext.Current.CancellationToken)).Handle;
        await using var reader = handle.ReadAllAsync(TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.True(await reader.MoveNextAsync()); Assert.True(await reader.MoveNextAsync()); // snapshot, barrier
        host.SetPaused(false);
        Assert.Equal(Stream2, host.Cursor.Epoch);
        Assert.True(await reader.MoveNextAsync());
        Assert.False(Assert.IsType<StreamItem.RuntimeCase>(reader.Current).Status.Paused);
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(host, Command(8, 7, epoch: Runtime2)));
        Assert.True(await reader.MoveNextAsync());
        Assert.Equal(new Cursor(Stream2, 1), Assert.IsType<StreamItem.UpdateCase>(reader.Current).Update.Cursor);
        await handle.DisposeAsync();

        // a query with the pre-restore stamp is stale-runtime, not answered
        var stale = await host.QueryAsync(Query(8, new RuntimeStamp(Runtime, 0), Legal()), TestContext.Current.CancellationToken);
        Assert.IsType<QueryResult.StaleRuntimeCase>(stale);
    }

    [Fact] // CT-84
    public async Task SameSaveRestoredTwiceGivesIndependentBranchesWithDistinctEpochs()
    {
        var f = new SessionFixture(version: 6, nextSeq: 7);
        var saved = Command(7, 6);
        var savedReceipt = await Receipt(f.Session, saved);
        var save = f.Session.Capture();
        var lostAfterSave = Command(8, 7);
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(f.Session, lostAfterSave));

        var rules1 = NewRules(); var rules2 = NewRules();
        var first = Restored(save, Runtime2, Stream2, rules1);
        var second = Restored(save, Runtime3, Stream3, rules2);
        Assert.Equal(3, new[] { save.RuntimeEpoch, first.Stamp.Epoch, second.Stamp.Epoch }.Distinct().Count());
        Assert.Equal(3, new[] { save.StreamEpoch, first.Cursor.Epoch, second.Cursor.Epoch }.Distinct().Count());
        Assert.Equal((7UL, 8UL), (first.StateVersion, first.NextClientSeq));
        Assert.Equal((7UL, 8UL), (second.StateVersion, second.NextClientSeq));

        first.SetPaused(false);
        var firstCommit = Command(8, 7, epoch: Runtime2);
        Assert.IsType<SubmitReceipt.AcceptedCase>(await Receipt(first, firstCommit));

        // the second branch keeps the saved cut and sees none of the first branch
        Assert.Equal((7UL, 8UL, true), (second.StateVersion, second.NextClientSeq, second.Paused));
        Assert.Equal(save.Receipts, second.Capture().Receipts);
        Assert.Equal(RequestRefusalCode.HistoryChanged, Assert.IsType<SubmitResult.RequestRefusedCase>(await Submit(second, lostAfterSave)).Code);
        Assert.Equal(RequestRefusalCode.HistoryChanged, Assert.IsType<SubmitResult.RequestRefusedCase>(await Submit(second, firstCommit)).Code);
        Assert.Equal(savedReceipt, Assert.IsType<SubmitResult.ReceiptCase>(await Submit(second, saved)).Receipt);
        Assert.Empty(rules2.AppliedCommands);
        Assert.Single(rules1.AppliedCommands);
    }

    [Fact] // CT-89
    public async Task ReceiptLogsMayMixOriginEpochsButNotRepeatASeq()
    {
        static ReceiptLogEntry Entry(RuntimeEpochId epoch, ulong seq)
        {
            var request = Command(seq, seq - 1, epoch: epoch);
            return new(request, new SubmitReceipt.AcceptedCase(new ReceiptRef(Match, epoch, Seat, seq), seq, new Cursor(StreamEpoch, seq)));
        }
        var baseSave = new SessionFixture().Session.Capture();

        // E0/Seq7 and E1/Seq8: valid, NextSeq continues, both receipts exact under their own epoch
        var mixed = baseSave with { StateVersion = 8, NextClientSeq = 9, Receipts = new([Entry(Runtime, 7), Entry(OtherRuntime, 8)]) };
        var host = Restored(mixed, Runtime2, Stream2);
        Assert.Equal(9UL, host.NextClientSeq);
        Assert.Equal(mixed.Receipts[0].Receipt, Assert.IsType<SubmitResult.ReceiptCase>(await Submit(host, mixed.Receipts[0].Request)).Receipt);
        Assert.Equal(mixed.Receipts[1].Receipt, Assert.IsType<SubmitResult.ReceiptCase>(await Submit(host, mixed.Receipts[1].Request)).Receipt);

        // Seq7 twice from different epochs: Invalid at the second one, nothing published
        var duplicated = baseSave with { StateVersion = 8, NextClientSeq = 9, Receipts = new([Entry(Runtime, 7), Entry(OtherRuntime, 7)]) };
        var invalid = Assert.IsType<SessionRestoreResult.Invalid>(InMemorySession.Restore(duplicated, Runtime2, Stream2, NewRules()));
        var issue = Assert.Single(invalid.Issues);
        Assert.Equal(ValidationCode.InvalidValue, issue.Code);
        Assert.Equal(new Seq<PathPart>([new PathPart.FieldCase("receiptLogs"), new PathPart.IndexCase(0), new PathPart.FieldCase("receipts"),
            new PathPart.IndexCase(1), new PathPart.FieldCase("request"), new PathPart.FieldCase("clientSeq")]), issue.Path);
    }

    [Fact]
    public void RestoreRequiresFreshEpochs()
    {
        var save = new SessionFixture().Session.Capture();
        Assert.Throws<ArgumentException>(() => InMemorySession.Restore(save, save.RuntimeEpoch, Stream2, NewRules()));
        Assert.Throws<ArgumentException>(() => InMemorySession.Restore(save, Runtime2, save.StreamEpoch, NewRules()));
    }
}
