using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Xunit;

namespace Goblin.Rules.Tests;

public sealed class Pcg32Tests
{
    internal static RngStart Start(ulong seed = 42, ulong stream = 54) =>
        new(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, seed, stream);
    internal static Pcg32 Ready(RngCreation result) => Assert.IsType<RngCreation.Ready>(result).Generator;

    // Approved C1-RNG values, not calculated by the implementation under test (CT-23/31).
    [Theory]
    [InlineData(0UL, 0UL, 0x5851f42d4c957f2eUL,
        new uint[] { 0xe4c14788, 0x379c6516, 0x5c4ab3bb },
        new ulong[] { 0xc0b18ccf4e252d17, 0xcbb5f646404a560c, 0xc7033129d2bd141d })]
    [InlineData(42UL, 54UL, 0x185706b82c2e03f8UL,
        new uint[] { 0xa15c02b7, 0x7b47f409, 0xba1d3330 },
        new ulong[] { 0x2b47fed88766bb05, 0x8b33296d19bf5b4e, 0xf7079824c154bf23 })]
    [InlineData(ulong.MaxValue, 9223372036854775807UL, 0x4f5c17a566d501a5UL,
        new uint[] { 0x2675c047, 0x7779a837, 0xa145aa13 },
        new ulong[] { 0xd6eeda8eb04b2500, 0x2945a042cd9080ff, 0x3daf93f29ad02dd2 })]
    public void InitializationAndRawWordsMatchApprovedVectors(ulong seed, ulong stream, ulong initial, uint[] words, ulong[] states)
    {
        var generator = Ready(Pcg32.Create(Start(seed, stream)));
        Assert.Equal(initial, generator.Capture().State);
        for (var i = 0; i < words.Length; i++)
        {
            var draw = generator.NextUInt32();
            Assert.Equal(words[i], draw.Value);
            Assert.Equal(states[i], draw.Next.Capture().State);
            Assert.Equal((stream << 1) | 1UL, draw.Next.Capture().Increment);
            generator = draw.Next;
        }
    }

    [Fact] // CT-31: actual host encoding roundtrip, no seed-based restart.
    public void SnapshotAfterThirdRawWordContinuesWithFourthAndDoesNotMutateOriginal()
    {
        var original = Ready(Pcg32.Create(Start()));
        var originalSnapshot = original.Capture();
        var current = original;
        for (var i = 0; i < 3; i++) current = current.NextUInt32().Next;
        var saved = ContractJson.DeserializeHost<RngState>(ContractJson.SerializeHost(current.Capture()));
        var restored = Ready(Pcg32.Restore(saved, 54));
        foreach (var expected in new uint[] { 0x83d2f293, 0xbfa4784b, 0xcbed606e })
        {
            var normal = current.NextUInt32();
            var loaded = restored.NextUInt32();
            Assert.Equal(expected, loaded.Value);
            Assert.Equal(normal.Value, loaded.Value);
            Assert.Equal(normal.Next.Capture(), loaded.Next.Capture());
            current = normal.Next; restored = loaded.Next;
        }
        Assert.Equal(originalSnapshot, original.Capture());
        Assert.Equal(0xa15c02b7U, original.NextUInt32().Value);
    }

    [Theory] // CT-31: every state word is legal, including zero and maximum.
    [InlineData(0UL, 0UL)]
    [InlineData(ulong.MaxValue, 9223372036854775807UL)]
    public void RestorePreservesBoundaryStateAndStreamWithoutWarmups(ulong state, ulong stream)
    {
        var snapshot = new RngState(Pcg32.Algorithm, state, (stream << 1) | 1UL);
        Assert.Equal(snapshot, Ready(Pcg32.Restore(snapshot, stream)).Capture());
    }

    [Theory]
    [InlineData(9223372036854775808UL)]
    [InlineData(ulong.MaxValue)]
    public void HighStreamBitIsRejectedRatherThanSilentlyTruncated(ulong stream)
    {
        AssertIssue(Pcg32.Create(Start(stream: stream)), ValidationCode.InvalidValue, "streamId");
        AssertIssue(Pcg32.Restore(new RngState(Pcg32.Algorithm, 0, 1), stream), ValidationCode.InvalidValue, "streamId");
    }

    [Theory]
    [InlineData(0UL)]
    [InlineData(2UL)]
    [InlineData(108UL)]
    [InlineData(111UL)] // odd, but wrong for stream 54
    [InlineData(ulong.MaxValue)]
    public void EvenOrMismatchedSnapshotIncrementIsRejected(ulong increment) =>
        AssertIssue(Pcg32.Restore(new RngState(Pcg32.Algorithm, 7, increment), 54), ValidationCode.InvalidValue, "increment");

    [Theory]
    [InlineData("algorithm")]
    [InlineData("initialization")]
    [InlineData("dieMapping")]
    public void UnknownStartProcedureIsRejected(string field)
    {
        var bad = new VersionId("unknown-v1");
        var start = Start();
        start = field switch
        {
            "algorithm" => start with { Algorithm = bad },
            "initialization" => start with { Initialization = bad },
            _ => start with { DieMapping = bad }
        };
        AssertIssue(Pcg32.Create(start), ValidationCode.UnsupportedRulesVersion, field);
    }

    [Fact]
    public void SnapshotAlgorithmAndUninitializedIdsAreRejectedWithoutAccessingInvalidValue()
    {
        AssertIssue(Pcg32.Restore(new RngState(new VersionId("other"), 1, 109), 54), ValidationCode.UnsupportedRulesVersion, "algorithm");
        AssertIssue(Pcg32.Create(Start() with { Algorithm = default }), ValidationCode.UnsupportedRulesVersion, "algorithm");
    }

    private static void AssertIssue(RngCreation result, ValidationCode code, string field)
    {
        var issue = Assert.Single(Assert.IsType<RngCreation.Invalid>(result).Issues);
        Assert.Equal(code, issue.Code);
        Assert.Equal(field, Assert.IsType<PathPart.FieldCase>(Assert.Single(issue.Path)).Name);
    }
}
