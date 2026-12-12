using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Xunit;
using static Goblin.Rules.Tests.Pcg32Tests;

namespace Goblin.Rules.Tests;

public sealed class DieRollerTests
{
    [Fact] // CT-34
    public void SyntheticZeroThreeFourRejectsTwiceAndConsumesExactlyThreeRawWords()
    {
        var source = new ScriptedSource([0, 3, 4, uint.MaxValue]);
        Assert.Equal(new DieSample(5, 3), DieRoller.Sample(ref source));
        Assert.Equal(3, source.Position);
        Assert.Equal(new DieSample(4, 1), DieRoller.Sample(ref source));
        Assert.Equal(4, source.Position);
    }

    [Theory]
    [InlineData(4U, 5U)]
    [InlineData(5U, 6U)]
    [InlineData(6U, 1U)]
    [InlineData(uint.MaxValue, 4U)]
    public void AcceptedBoundaryWordsHaveSpecifiedFace(uint raw, uint face)
    {
        var source = new ScriptedSource([raw]);
        Assert.Equal(new DieSample(face, 1), DieRoller.Sample(ref source));
    }

    [Fact]
    public void AllFourRejectedWordsAreConsumedBeforeNextAcceptedWord()
    {
        var source = new ScriptedSource([0, 1, 2, 3, 6]);
        Assert.Equal(new DieSample(1, 5), DieRoller.Sample(ref source));
    }

    [Fact]
    public void FreshPcgDieSequenceExcludesWarmupsFromRawDrawCount()
    {
        var current = Ready(Pcg32.Create(Start()));
        foreach (var face in new uint[] { 4, 4, 3, 2, 2, 5 })
        {
            var roll = DieRoller.Roll(current);
            Assert.Equal(face, roll.Face);
            Assert.Equal(1UL, roll.RawDraws);
            current = roll.Next;
        }
    }

    [Theory] // CT-66: real PCG rejection, independent of scripted-source fixture.
    [InlineData(166426116UL, 0x8000380009eae14aUL, 3U, 0xc8b84375U, 0xdbd01987U, 2U)]
    [InlineData(1739563282UL, 0x800020000de864c0UL, 0U, 0xd5ee6ff0U, 0xcd366011U, 5U)]
    public void RealRejectionVectorsAdvanceWithoutResetAndResumeAfterLogicalRoll(
        ulong seed, ulong initial, uint rejected, uint accepted, uint third, uint face)
    {
        var generator = Ready(Pcg32.Create(Start(seed)));
        Assert.Equal(initial, generator.Capture().State);
        var first = generator.NextUInt32();
        Assert.Equal(rejected, first.Value);
        var second = first.Next.NextUInt32();
        Assert.Equal(accepted, second.Value);
        Assert.Equal(third, second.Next.NextUInt32().Value);
        var roll = DieRoller.Roll(generator);
        Assert.Equal(face, roll.Face);
        Assert.Equal(2UL, roll.RawDraws); // one logical roll, two raw transitions
        Assert.Equal(second.Next.Capture(), roll.Next.Capture());
        Assert.Equal(initial, generator.Capture().State); // no mutation during sampling
        var saved = ContractJson.DeserializeHost<RngState>(ContractJson.SerializeHost(roll.Next.Capture()));
        var restored = Ready(Pcg32.Restore(saved, 54));
        var continued = DieRoller.Roll(restored);
        Assert.Equal(1 + third % 6, continued.Face);
        Assert.Equal(1UL, continued.RawDraws);
        Assert.Equal(DieRoller.Roll(roll.Next).Next.Capture(), continued.Next.Capture());
    }

    private struct ScriptedSource(uint[] words) : IRawSource
    {
        internal int Position { get; private set; }
        public uint NextUInt32() => words[Position++];
    }
}
