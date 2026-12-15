using System.Text;
using System.Text.Json.Nodes;
using Goblin.Content;
using Goblin.Contracts;
using Xunit;
using static Goblin.Content.Tests.ContentFixture;

namespace Goblin.Content.Tests;

public sealed class FormatAndLimitTests
{
    private static byte[] Json(Action<JsonObject> edit) { var node = JsonNode.Parse(Bytes(Valid()))!.AsObject(); edit(node); return Encoding.UTF8.GetBytes(node.ToJsonString()); }

    [Fact]
    public async Task Broken_bytes_are_invalid_at_the_root_never_exceptions_never_unavailable()
    {
        var good = Encoding.UTF8.GetString(Bytes(Valid()));
        var cases = new byte[][]
        {
            [], Encoding.UTF8.GetBytes("null"), Encoding.UTF8.GetBytes("[]"), Encoding.UTF8.GetBytes("{"), Encoding.UTF8.GetBytes("not json"),
            Encoding.UTF8.GetBytes(good + " trailing"), Encoding.UTF8.GetBytes(good[..^1]), [0xFF, 0xFE, 0x00, 0x01],
            Encoding.UTF8.GetBytes("{" + good[1..^1] + ",\"extra\":1}"),                   // unknown field
            Encoding.UTF8.GetBytes(good.Replace("{\"digest\"", "{\"digest\":\"" + new string('0', 64) + "\",\"digest\"")), // duplicate field
            Json(n => n["mission"]!.AsObject().Remove("goal")),                          // missing field
            Json(n => n["weapons"]!.AsArray()[0]!["range"] = 3.5),                       // wrong number form
        };
        foreach (var bytes in cases) Assert.Equal(["InvalidValue@/"], Issues(await LoadBytes(bytes)));
    }

    [Fact]
    public async Task Duplicate_sorted_ids_are_reported_by_the_structural_codec_at_the_element_path()
    {
        var node = JsonNode.Parse(Bytes(Valid()))!.AsObject(); var weapons = node["weapons"]!.AsArray(); weapons.Add(weapons[0]!.DeepClone());
        Assert.Equal(["DuplicateId@/weapons/2"], Issues(await LoadBytes(Encoding.UTF8.GetBytes(node.ToJsonString()))));
    }

    [Fact]
    public async Task Frame_limit_is_exact_at_the_boundary()
    {
        var bytes = Bytes(Valid()); var n = (uint)bytes.Length;
        Assert.IsType<ContentResult.LoadedCase>(await LoadBytes(bytes, Limits with { MaximumFrameBytes = n }));
        Assert.Equal(["HostLimitExceeded@/"], Issues(await LoadBytes(bytes, Limits with { MaximumFrameBytes = n - 1 })));
        Assert.Equal(["HostLimitExceeded@/"], Issues(await LoadBytes(bytes, Limits with { MaximumFrameBytes = 0 })));
    }

    [Fact]
    public async Task Collection_limit_is_exact_and_names_the_largest_offending_collections_path()
    {
        var s = Valid(); var cellCount = (uint)s.Mission.Cells.Count; // 15, the biggest collection
        Assert.IsType<ContentResult.LoadedCase>(await Load(s, Limits with { MaximumCollectionItems = cellCount }));
        var result = Issues(await Load(s, Limits with { MaximumCollectionItems = cellCount - 1 }));
        Assert.Equal(["HostLimitExceeded@/mission/cells"], result);
        // Every over-size collection is listed in document order, no silent truncation or partial acceptance.
        var tight = Issues(await Load(s, Limits with { MaximumCollectionItems = 2 }));
        Assert.Contains("HostLimitExceeded@/mission/cells", tight); Assert.Contains("HostLimitExceeded@/mission/initialUnits", tight);
        Assert.All(tight, i => Assert.StartsWith("HostLimitExceeded@", i));
    }

    private static uint LongestString(JsonNode node) => node switch
    {
        JsonObject o => o.Select(p => p.Value is null ? 0u : LongestString(p.Value)).DefaultIfEmpty().Max(),
        JsonArray a => a.Select(x => x is null ? 0u : LongestString(x)).DefaultIfEmpty().Max(),
        JsonValue v when v.TryGetValue<string>(out var t) => (uint)Encoding.UTF8.GetByteCount(t),
        _ => 0u
    };

    [Fact]
    public async Task Text_limit_is_exact_at_the_longest_string_value()
    {
        var s = Valid();
        var max = LongestString(JsonNode.Parse(Bytes(s))!); Assert.True(max >= 64); // the 64-digit digest is a string value too
        Assert.IsType<ContentResult.LoadedCase>(await Load(s, Limits with { MaximumTextBytes = max }));
        var over = Issues(await Load(s, Limits with { MaximumTextBytes = max - 1 }));
        Assert.NotEmpty(over); Assert.All(over, i => Assert.StartsWith("HostLimitExceeded@/", i));
        Assert.Equal(over.Length, over.Distinct().Count()); // each offending string once, no duplicates
    }

    [Fact]
    public async Task Limit_paths_refer_to_the_normalized_order_not_the_input_order()
    {
        var node = JsonNode.Parse(Bytes(Valid()))!.AsObject(); var weapons = node["weapons"]!.AsArray();
        var extra = weapons[0]!.DeepClone(); extra["id"] = new string('z', 80); // sorts last once normalized
        weapons.Insert(0, extra);
        var result = await LoadBytes(Encoding.UTF8.GetBytes(node.ToJsonString()), Limits with { MaximumTextBytes = 70 });
        Assert.Equal(["HostLimitExceeded@/weapons/2/id"], Issues(result));
    }

    [Fact]
    public async Task Limit_errors_win_over_reference_errors_and_never_turn_into_a_partial_load()
    {
        var s = Valid(); var broken = s with { Mission = s.Mission with { StartingSeat = new SeatId("Z") } };
        Assert.Equal(["HostLimitExceeded@/mission/cells"], Issues(await Load(broken, Limits with { MaximumCollectionItems = 14 })));
    }

    [Theory]
    [InlineData(0u, 1)]
    [InlineData(1u, 1)]
    [InlineData(2u, 2)]
    [InlineData(3u, 3)]
    [InlineData(100u, 5)]
    public async Task Issue_cap_never_truncates_silently(uint cap, int expectedCount)
    {
        var s = Valid(); // five unknown references
        var broken = Mission(s, m => m with { Cells = new(m.Cells.Select(c => c.Hex.R == 0 && c.Hex.Q < 5 ? c with { TerrainId = new TerrainId("Missing" + c.Hex.Q) } : c)) });
        var issues = Issues(await Load(broken, Limits with { MaximumValidationIssues = cap }));
        Assert.Equal(expectedCount, issues.Length);
        if (expectedCount < 5) Assert.Equal("HostLimitExceeded@/", issues[^1]);
        else Assert.DoesNotContain(issues, i => i.StartsWith("HostLimitExceeded"));
        Assert.Equal(Enumerable.Range(0, Math.Min(expectedCount, 5) - (expectedCount < 5 ? 1 : 0)).Select(i => $"UnknownDefinition@/mission/cells/{i}/terrainId#Missing{i}"),
            issues.Where(i => i.StartsWith("Unknown")));
    }
}
