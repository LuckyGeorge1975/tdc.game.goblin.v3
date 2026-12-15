using System.Text;
using Goblin.Content;
using Goblin.Contracts;
using Xunit;
using static Goblin.Content.Tests.ContentFixture;

namespace Goblin.Content.Tests;

public sealed class LoadTests
{
    [Fact]
    public async Task Valid_snapshot_loads_unchanged_and_repeatably()
    {
        var snapshot = Valid(); var bytes = Bytes(snapshot); var loader = Loader(bytes);
        var first = Assert.IsType<ContentResult.LoadedCase>(await loader.LoadAsync(Request(), Limits, TestContext.Current.CancellationToken));
        var second = Assert.IsType<ContentResult.LoadedCase>(await loader.LoadAsync(Request(), Limits, TestContext.Current.CancellationToken));
        Assert.Equal(bytes, Bytes(first.Snapshot)); Assert.Equal(Bytes(first.Snapshot), Bytes(second.Snapshot));
        Assert.Equal(snapshot.Digest, first.Snapshot.Digest);
    }

    [Fact]
    public async Task Digest_matches_the_independent_text_level_reference_and_expected_digest_is_honored()
    {
        var snapshot = Valid(); var digest = snapshot.Digest;
        Assert.Equal(digest.Value, IndependentDigest(Bytes(snapshot)));
        Assert.IsType<ContentResult.LoadedCase>(await Load(snapshot, request: Request(expected: digest)));
        var other = new Digest(new string('a', 64));
        Assert.Equal(["DigestMismatch@/expectedDigest"], Issues(await Load(snapshot, request: Request(expected: other))));
    }

    [Fact]
    public async Task Claimed_digest_must_match_the_computed_digest_and_every_body_change_is_visible()
    {
        var snapshot = Valid();
        Assert.Equal(["DigestMismatch@/digest"], Issues(await Load(snapshot with { Digest = new Digest(new string('b', 64)) })));
        var changed = snapshot with { Mission = snapshot.Mission with { Id = new MissionId("other") } }; // not re-sealed
        Assert.Equal(["DigestMismatch@/digest"], Issues(await Load(changed)));
        Assert.IsType<ContentResult.LoadedCase>(await Load(Seal(changed)));
    }

    [Fact]
    public async Task Digest_is_only_judged_after_structure_and_references_are_clean()
    {
        var s = Valid(); var broken = s with { Mission = s.Mission with { StartingSeat = new SeatId("Z") } }; // not re-sealed
        Assert.Equal(["UnknownDefinition@/mission/startingSeat#Z"], Issues(await Load(broken)));
    }

    [Fact]
    public async Task Unsorted_input_is_normalized_and_digest_binds_the_normalized_form()
    {
        var s = Valid(); var reversed = s with { Weapons = new(s.Weapons.Reverse()), Terrain = new(s.Terrain.Reverse()) };
        var result = Assert.IsType<ContentResult.LoadedCase>(await LoadBytes(Encoding.UTF8.GetBytes(ReorderJson(Bytes(s)))));
        Assert.Equal(Bytes(s), Bytes(result.Snapshot));
        _ = reversed;
    }
    private static string ReorderJson(byte[] canonical)
    {
        var node = System.Text.Json.Nodes.JsonNode.Parse(canonical)!.AsObject();
        foreach (var name in new[] { "weapons", "terrain" })
        {
            var items = node[name]!.AsArray().Select(n => n!.DeepClone()).Reverse().ToArray();
            node[name] = new System.Text.Json.Nodes.JsonArray(items);
        }
        return node.ToJsonString();
    }

    [Theory]
    [InlineData("goblin.content.v2")]
    [InlineData("GOBLIN.CONTENT.V1")]
    [InlineData("goblin.content.v1.1")]
    public async Task Unknown_expected_schema_is_rejected_before_the_source_is_touched(string schema)
    {
        var reader = new CountingReader(); var loader = new ContentLoader(reader);
        var result = await loader.LoadAsync(Request(schema: schema), Limits, TestContext.Current.CancellationToken);
        Assert.Equal(["UnsupportedSchemaVersion@/expectedSchema"], Issues(result)); Assert.Equal(0, reader.Calls);
    }

    [Fact]
    public async Task Each_declared_version_is_checked_individually_with_its_own_code_and_path()
    {
        var s = Valid(); var v = s.Versions; var unknown = new VersionId("goblin.unknown.v9");
        var cases = new (VersionSet Versions, string Expected)[]
        {
            (v with { Contract = unknown }, "UnsupportedSchemaVersion@/versions/contract"),
            (v with { Content = unknown }, "UnsupportedSchemaVersion@/versions/content"),
            (v with { Replay = unknown }, "UnsupportedSchemaVersion@/versions/replay"),
            (v with { Rules = unknown }, "UnsupportedRulesVersion@/versions/rules"),
            (v with { Engine = unknown }, "UnsupportedEngineVersion@/versions/engine"),
        };
        foreach (var (versions, expected) in cases) Assert.Equal([expected], Issues(await Load(Seal(s with { Versions = versions }))));
        Assert.Equal(["UnsupportedSchemaVersion@/versions/contract", "UnsupportedSchemaVersion@/versions/replay"],
            Issues(await Load(Seal(s with { Versions = v with { Contract = unknown, Replay = unknown } }))));
    }

    [Fact]
    public async Task Rule_catalogue_profile_and_engine_availability_are_not_judged_by_content()
    {
        // A profile naming rules the loader has never heard of is still well-formed, referentially complete data.
        var s = Valid();
        var odd = Seal(s with { Profile = s.Profile with { Rules = S(Rule("no.such.rule")), Id = new ProfileId("other.profile") } });
        Assert.IsType<ContentResult.LoadedCase>(await Load(odd));
        // Placement/cargo/budget legality stays with Rules: a unit standing on impassable water still loads.
        var wet = Mission(s, m => m with { Cells = new(m.Cells.Select(c => c.Hex.Equals(new Hex(0, 0)) ? c with { TerrainId = new TerrainId("River") } : c)) });
        Assert.IsType<ContentResult.LoadedCase>(await Load(wet));
    }

    [Fact]
    public async Task Concurrent_loads_share_no_state()
    {
        var snapshot = Valid(); var loader = Loader(Bytes(snapshot));
        var results = await Task.WhenAll(Enumerable.Range(0, 64).Select(_ => Task.Run(async () => await loader.LoadAsync(Request(), Limits, TestContext.Current.CancellationToken))));
        Assert.All(results, r => Assert.Equal(Bytes(snapshot), Bytes(Assert.IsType<ContentResult.LoadedCase>(r).Snapshot)));
    }

    [Fact]
    public async Task Embedded_bytes_and_request_are_isolated_from_later_caller_changes()
    {
        var bytes = Bytes(Valid()); var loader = Loader(bytes); var request = Request(); var limits = Limits;
        Array.Clear(bytes); // caller mutates the array it registered
        Assert.IsType<ContentResult.LoadedCase>(await loader.LoadAsync(request, limits, TestContext.Current.CancellationToken));
        Assert.Equal(Request(), request); Assert.Equal(Limits, limits);
    }

    [Fact]
    public async Task Cancellation_before_and_during_read_propagates_without_a_result()
    {
        var bytes = Bytes(Valid()); var reader = new CountingReader(bytes);
        using var already = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken); await already.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await new ContentLoader(reader).LoadAsync(Request(), Limits, already.Token));
        Assert.Equal(0, reader.Calls);
        using var during = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken); reader.CancelDuringRead = during;
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await new ContentLoader(reader).LoadAsync(Request(), Limits, during.Token));
        Assert.Equal(1, reader.Calls);
        // The loader holds nothing from the cancelled attempt.
        Assert.IsType<ContentResult.LoadedCase>(await new ContentLoader(new CountingReader(bytes)).LoadAsync(Request(), Limits, TestContext.Current.CancellationToken));
    }

    private sealed class CountingReader(byte[]? bytes = null) : IContentSourceReader
    {
        internal int Calls; internal CancellationTokenSource? CancelDuringRead;
        public ValueTask<ContentRead> ReadAsync(ContentSource source, uint maximumBytes, CancellationToken cancellationToken)
        {
            Calls++; CancelDuringRead?.Cancel();
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult<ContentRead>(bytes is null ? new ContentRead.UnavailableCase() : new ContentRead.BytesCase(bytes));
        }
    }
}
