using System.Text;
using System.Text.Json.Nodes;
using Goblin.Contracts;
using Xunit;
using static Goblin.Testing.Tests.SessionFixture;

namespace Goblin.Testing.Tests;

/// <summary>C1-RUNTIME submit stage 1 (frame/limit check) with explicit host RequestLimits: Join, Submit, Query and raw frames.</summary>
public class RequestLimitTests
{
    private static RequestLimits Lim(uint frame = 100_000, uint items = 1000, uint text = 1000, uint issues = 10) => new(frame, items, text, issues);

    private static int Size<T>(T value) => ContractJson.SerializePublic(value).Length;

    private static Command Move(int hexes, string unit = "tank-a") =>
        new Command.MoveCase(new UnitId(unit), new Seq<Hex>(Enumerable.Range(0, hexes).Select(i => new Hex(i, 0))));

    private static async Task<SubmitResult> Submit(IGameSession s, CommandEnvelope e) => await s.SubmitAsync(e, TestContext.Current.CancellationToken);

    private static void AssertLimit(SubmitResult result) =>
        Assert.Equal(RequestRefusalCode.RequestLimitExceeded, Assert.IsType<SubmitResult.RequestRefusedCase>(result).Code);

    private static void AssertNoEffect(SessionFixture f, ulong version = 7, ulong nextSeq = 8)
    {
        Assert.Equal((version, nextSeq, 0UL), (f.Session.StateVersion, f.Session.NextClientSeq, f.Session.Cursor.Position));
        Assert.Empty(f.Rules.AppliedCommands);
        Assert.Empty(f.Session.TimeoutCommits);
    }

    [Fact] // frame bytes: the exact canonical size is still accepted, one byte less is not
    public async Task FrameByteLimitIsInclusive()
    {
        var envelope = Command(8, 7);
        var size = (uint)Size(envelope);
        var ok = new SessionFixture { Session = { Limits = Lim(frame: size) } };
        Assert.IsType<SubmitReceipt.AcceptedCase>(Assert.IsType<SubmitResult.ReceiptCase>(await Submit(ok.Session, envelope)).Receipt);
        var over = new SessionFixture { Session = { Limits = Lim(frame: size - 1) } };
        AssertLimit(await Submit(over.Session, envelope));
        AssertNoEffect(over);
    }

    [Fact] // collection items: the longest array counts, nothing is truncated
    public async Task CollectionItemLimitIsInclusiveAndNeverTruncates()
    {
        var f = new SessionFixture { Session = { Limits = Lim(items: 3) } };
        AssertLimit(await Submit(f.Session, Command(8, 7, Move(4))));
        AssertNoEffect(f);
        Assert.IsType<SubmitReceipt.AcceptedCase>(Assert.IsType<SubmitResult.ReceiptCase>(await Submit(f.Session, Command(8, 7, Move(3)))).Receipt);
        Assert.Equal(3, Assert.Single(f.Rules.AppliedCommands).Command is Command.MoveCase m ? m.Path.Count : -1); // whole path applied, not cut
    }

    [Fact] // text bytes of string values (IDs are ASCII); property names are not payload text
    public async Task TextByteLimitIsInclusive()
    {
        var f = new SessionFixture { Session = { Limits = Lim(text: 50) } };
        var fifty = new string('u', 50);
        Assert.IsType<SubmitResult.ReceiptCase>(await Submit(f.Session, Command(8, 7, Move(1, fifty))));
        AssertLimit(await Submit(f.Session, Command(9, 8, Move(1, new string('u', 51)))));
        Assert.Equal(9UL, f.Session.NextClientSeq); // the refused request consumed nothing
        // the 36-byte match/epoch ids fit under 50 without being refused by themselves
        Assert.IsType<SubmitResult.ReceiptCase>(await Submit(f.Session, Command(9, 8)));
    }

    [Fact] // stage 1 precedes stage 2: no binding, seat or availability answer, no seq, no rules, no due timeout
    public async Task LimitComesBeforeBindingSeatAvailabilityAndDeadline()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var clock = new FakeClock(new DurationMs(100));
        host.UseClock(clock);
        host.SetDeadline(new DurationMs(150), new TurnToken(Seat, 1));
        clock.Set(new DurationMs(150)); // the deadline is due; stage 7 must not run for a refused frame
        var writerJoin = Assert.IsType<JoinResult.JoinedCase>(await host.JoinAsync(new JoinRequest(Match, Seat, new VersionId(ContractBaseline.ContractVersion), new JoinMode.WriterCase()), TestContext.Current.CancellationToken));
        var oldWriter = host.Bind(Assert.IsType<Option<WriterResumeInfo>.SomeCase>(writerJoin.Snapshot.WriterResume).Value.BindingId);
        await host.JoinAsync(new JoinRequest(Match, Seat, new VersionId(ContractBaseline.ContractVersion), new JoinMode.WriterCase()), TestContext.Current.CancellationToken); // replaces oldWriter
        host.Limits = Lim(items: 1);
        var tooBig = Command(8, 7, Move(2));
        AssertLimit(await Submit(oldWriter, tooBig)); // otherwise WriterReplaced
        AssertLimit(await Submit(host.Bind(null), tooBig)); // otherwise Unauthorized (read-only)
        AssertLimit(await Submit(host, tooBig with { SeatId = new SeatId("b") })); // otherwise Unauthorized (seat)
        AssertLimit(await Submit(host, tooBig with { MatchId = new MatchId(Guid.NewGuid()) })); // otherwise MatchUnavailable
        host.Unavailable = true;
        AssertLimit(await Submit(host, tooBig));
        host.Unavailable = false;
        AssertNoEffect(f);
        Assert.Equal(7UL, host.StateVersion);
        host.Limits = null;
        Assert.IsType<SubmitReceipt.StaleCase>(Assert.IsType<SubmitResult.ReceiptCase>(await Submit(host, Command(8, 7))).Receipt); // now the due deadline runs: seq 8 still free
    }

    [Fact] // an oversized retry never touches the stored receipt of that key
    public async Task OversizedRetryLeavesTheStoredReceiptUntouched()
    {
        var f = new SessionFixture();
        var original = Command(8, 7);
        var receipt = Assert.IsType<SubmitResult.ReceiptCase>(await Submit(f.Session, original)).Receipt;
        f.Session.Limits = Lim(frame: 10);
        AssertLimit(await Submit(f.Session, original)); // even the exact retry is refused at stage 1, with no receipt leak
        f.Session.Limits = null;
        Assert.Equal(receipt, Assert.IsType<SubmitResult.ReceiptCase>(await Submit(f.Session, original)).Receipt);
        Assert.Equal(9UL, f.Session.NextClientSeq);
    }

    [Fact] // query and join: same stage-1 refusal without effect
    public async Task QueryAndJoinAreRefusedAtTheLimitWithoutEffect()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var ct = TestContext.Current.CancellationToken;
        var writer = host.Bind(Assert.IsType<Option<WriterResumeInfo>.SomeCase>(Assert.IsType<JoinResult.JoinedCase>(
            await host.JoinAsync(new JoinRequest(Match, Seat, new VersionId(ContractBaseline.ContractVersion), new JoinMode.WriterCase()), ct)).Snapshot.WriterResume).Value.BindingId);
        host.Limits = Lim(frame: 10);
        var query = Query(7, host.Stamp, Areas());
        Assert.Equal(RequestRefusalCode.RequestLimitExceeded, Assert.IsType<QueryResult.RequestRefusedCase>(await host.QueryAsync(query, ct)).Code);
        var join = new JoinRequest(Match, Seat, new VersionId(ContractBaseline.ContractVersion), new JoinMode.WriterCase());
        Assert.Equal(RequestRefusalCode.RequestLimitExceeded, Assert.IsType<JoinResult.RequestRefusedCase>(await host.JoinAsync(join, ct)).Code);
        host.Limits = null;
        // the refused join created no new binding: the earlier writer still writes
        Assert.IsType<SubmitResult.ReceiptCase>(await Submit(writer, Command(8, 7)));
        Assert.IsType<QueryResult.SuccessCase>(await host.QueryAsync(Query(8, host.Stamp, Areas()), ct));
    }

    [Fact] // raw frames: size before decoding; undecodable frames are not mapped to a refusal (pending issue 108)
    public async Task RawFramesAreCheckedForSizeBeforeDecodingAndDecodeErrorsAreNotMapped()
    {
        var f = new SessionFixture();
        var host = f.Session;
        var ct = TestContext.Current.CancellationToken;
        var valid = ContractJson.SerializePublic(Command(8, 7));
        host.Limits = Lim(frame: 10);
        // garbage larger than the limit is refused as too large, which also shows it was not decoded
        AssertLimit(await host.SubmitFrameAsync(Encoding.UTF8.GetBytes(new string('x', 50)), cancellationToken: ct));
        host.Limits = Lim(frame: (uint)valid.Length);
        var extra = JsonNode.Parse(valid)!.AsObject();
        extra["unexpected"] = 1;
        foreach (var bad in new[] { "{"u8.ToArray(), "[]"u8.ToArray(), Array.Empty<byte>(), Encoding.UTF8.GetBytes(extra.ToJsonString()).Take(valid.Length).ToArray() })
            Assert.ThrowsAny<System.Text.Json.JsonException>(() => host.SubmitFrameAsync(bad, cancellationToken: ct));
        host.Limits = Lim(frame: 100_000);
        var unknownField = Encoding.UTF8.GetBytes(extra.ToJsonString());
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => host.SubmitFrameAsync(unknownField, cancellationToken: ct));
        AssertNoEffect(f); // no seq, no rule effect; no InvalidFrame/UnsupportedVariant is claimed until the codec reports a reliable reason
        Assert.IsType<SubmitReceipt.AcceptedCase>(Assert.IsType<SubmitResult.ReceiptCase>(await host.SubmitFrameAsync(valid, cancellationToken: ct)).Receipt);
        Assert.Equal(8UL, host.StateVersion);
    }

    [Fact] // a decoded frame still goes through the binding: read-only is Unauthorized
    public async Task DecodedFrameUsesTheGivenBinding()
    {
        var f = new SessionFixture();
        var valid = ContractJson.SerializePublic(Command(8, 7));
        var result = await f.Session.SubmitFrameAsync(valid, f.Session.Bind(null), TestContext.Current.CancellationToken);
        Assert.Equal(RequestRefusalCode.Unauthorized, Assert.IsType<SubmitResult.RequestRefusedCase>(result).Code);
        AssertNoEffect(f);
    }

    [Fact] // no explicit limit means no limit (the host chooses the values, the fake invents none)
    public async Task WithoutLimitsNothingIsRefused()
    {
        var f = new SessionFixture();
        Assert.Null(f.Session.Limits);
        Assert.IsType<SubmitResult.ReceiptCase>(await Submit(f.Session, Command(8, 7, Move(500, new string('u', 90)))));
    }
}
