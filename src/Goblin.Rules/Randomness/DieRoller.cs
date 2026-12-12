namespace Goblin.Rules.Randomness;

internal static class DieRoller
{
    internal static DieRoll Roll(Pcg32 generator)
    {
        ArgumentNullException.ThrowIfNull(generator);
        var source = new PcgSource(generator);
        var sample = Sample(ref source);
        return new DieRoll(sample.Face, sample.RawDraws, source.Current);
    }

    // Both real PCG and scripted boundary fixtures use this exact rejection loop.
    internal static DieSample Sample<TSource>(ref TSource source) where TSource : struct, IRawSource
    {
        ulong rawDraws = 0;
        while (true)
        {
            var raw = source.NextUInt32();
            rawDraws++;
            // 2^32 mod 6 = 4. No retry cap, modulo shortcut or reinitialization.
            if (raw >= 4) return new DieSample(1 + raw % 6, rawDraws);
        }
    }

    private struct PcgSource(Pcg32 generator) : IRawSource
    {
        internal Pcg32 Current { get; private set; } = generator;
        public uint NextUInt32()
        {
            var draw = Current.NextUInt32();
            Current = draw.Next;
            return draw.Value;
        }
    }
}

internal interface IRawSource { uint NextUInt32(); }
internal readonly record struct DieSample(uint Face, ulong RawDraws);
internal readonly record struct DieRoll(uint Face, ulong RawDraws, Pcg32 Next);
