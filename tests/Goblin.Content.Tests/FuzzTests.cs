using System.Text;
using System.Text.Json.Nodes;
using Goblin.Contracts;
using Xunit;
using static Goblin.Content.Tests.ContentFixture;

namespace Goblin.Content.Tests;

public sealed class FuzzTests
{
    [Fact]
    public async Task Mutated_bytes_never_throw_and_anything_loaded_is_digest_sound()
    {
        var good = Bytes(Valid()); var rnd = new Random(94); var loaded = 0; var invalid = 0;
        for (var i = 0; i < 4000; i++)
        {
            var bytes = (byte[])good.Clone();
            switch (rnd.Next(5))
            {
                case 0: bytes[rnd.Next(bytes.Length)] ^= (byte)(1 << rnd.Next(8)); break;
                case 1: bytes = bytes[..rnd.Next(bytes.Length)]; break;
                case 2: bytes = [.. bytes[..rnd.Next(bytes.Length)], .. bytes[rnd.Next(bytes.Length)..]]; break;
                case 3: { var at = rnd.Next(bytes.Length); bytes = [.. bytes[..at], (byte)rnd.Next(256), .. bytes[at..]]; break; }
                default: bytes[rnd.Next(bytes.Length)] = (byte)rnd.Next(32, 127); break;
            }
            var result = await LoadBytes(bytes);
            switch (result)
            {
                case ContentResult.LoadedCase ok:
                    loaded++; var canonical = Bytes(ok.Snapshot);
                    Assert.Equal(ok.Snapshot.Digest.Value, IndependentDigest(canonical)); // Loaded implies a verified digest
                    break;
                case ContentResult.InvalidCase invalidCase: invalid++; Assert.NotEmpty(invalidCase.Issues); break;
                default: Assert.Fail("Unexpected outcome for in-memory bytes: " + result.GetType().Name); break;
            }
        }
        Assert.True(invalid > 3000, $"fuzz should mostly be rejected (invalid={invalid}, loaded={loaded})");
    }

    [Fact]
    public async Task Single_value_corruptions_with_a_resealed_digest_are_judged_by_references_not_by_the_digest()
    {
        var rnd = new Random(95); var snapshotBytes = Bytes(Valid()); var unknownSeen = 0;
        for (var i = 0; i < 1500; i++)
        {
            var root = JsonNode.Parse(snapshotBytes)!.AsObject();
            var strings = new List<(JsonNode Parent, object Key, string Value)>();
            Collect(root, strings);
            var pick = strings[rnd.Next(strings.Count)];
            if (pick.Key is string name && name == "digest") continue;
            Set(pick, "ghost" + rnd.Next(5));
            var mutated = Encoding.UTF8.GetBytes(root.ToJsonString());
            ContentResult result;
            try
            {   // Re-seal using the independent digest when the mutant is still structurally valid.
                var typed = ContractJson.DeserializeHost<StartSnapshot>(mutated);
                result = await LoadBytes(Bytes(Seal(typed)));
            }
            catch (Exception ex) when (ex is System.Text.Json.JsonException or ArgumentException or ContractValidationException) { result = await LoadBytes(mutated); }
            if (result is ContentResult.InvalidCase invalid && invalid.Issues.Any(x => x.Code == ValidationCode.UnknownDefinition)) unknownSeen++;
            Assert.IsNotType<ContentResult.UnavailableCase>(result);
            if (result is ContentResult.InvalidCase bad) Assert.DoesNotContain(bad.Issues, x => x.Code == ValidationCode.DigestMismatch); // sealed or structurally rejected earlier
        }
        Assert.True(unknownSeen > 100, "reference corruption should be detected often: " + unknownSeen);
    }

    private static void Collect(JsonNode node, List<(JsonNode, object, string)> into)
    {
        switch (node)
        {
            case JsonObject o: foreach (var (k, v) in o) { if (v is JsonValue jv && jv.TryGetValue<string>(out var s)) into.Add((o, k, s)); else if (v is not null) Collect(v, into); } break;
            case JsonArray a: for (var i = 0; i < a.Count; i++) { if (a[i] is JsonValue jv && jv.TryGetValue<string>(out var s)) into.Add((a, i, s)); else if (a[i] is not null) Collect(a[i]!, into); } break;
        }
    }
    private static void Set((JsonNode Parent, object Key, string Value) p, string value)
    { if (p.Parent is JsonObject o) o[(string)p.Key] = value; else ((JsonArray)p.Parent)[(int)p.Key] = value; }
}
