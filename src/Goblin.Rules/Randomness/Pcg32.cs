using System.Numerics;
using Goblin.Contracts;

namespace Goblin.Rules.Randomness;

/// <summary>Immutable PCG32-XSH-RR-setseq state; every draw returns an explicit successor.</summary>
internal sealed class Pcg32
{
    internal static readonly VersionId Algorithm = new("pcg32-xsh-rr-setseq-v1");
    internal static readonly VersionId Initialization = new("pcg32-seed-stream-v1");
    internal static readonly VersionId DieMapping = new("u32-reject4-mod6-plus1-v1");
    internal const ulong MaximumStreamId = ulong.MaxValue >> 1;
    // ValidationIssue paths identify wire fields, independently of C# property names.
    private const string AlgorithmField = "algorithm";
    private const string InitializationField = "initialization";
    private const string DieMappingField = "dieMapping";
    private const string StreamIdField = "streamId";
    private const string IncrementField = "increment";
    private const ulong Multiplier = 6364136223846793005UL;
    private readonly ulong _state;
    private readonly ulong _increment;

    private Pcg32(ulong state, ulong increment) { _state = state; _increment = increment; }

    internal static RngCreation Create(RngStart start)
    {
        ArgumentNullException.ThrowIfNull(start);
        var issues = new List<ValidationIssue>();
        CheckVersion(start.Algorithm, Algorithm, AlgorithmField, issues);
        CheckVersion(start.Initialization, Initialization, InitializationField, issues);
        CheckVersion(start.DieMapping, DieMapping, DieMappingField, issues);
        CheckStream(start.StreamId, issues);
        if (issues.Count != 0) return new RngCreation.Invalid(new Seq<ValidationIssue>(issues));

        // The two warmups are not game draws. Overflow here is the specified modulo 2^64.
        var increment = (start.StreamId << 1) | 1UL;
        var firstWarmup = new Pcg32(0, increment).NextUInt32().Next;
        var seeded = new Pcg32(unchecked(firstWarmup._state + start.Seed), increment);
        return new RngCreation.Ready(seeded.NextUInt32().Next);
    }

    /// <summary>Restore current state, checking its stream against the saved RngStart.StreamId.</summary>
    internal static RngCreation Restore(RngState snapshot, ulong expectedStreamId)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var issues = new List<ValidationIssue>();
        CheckVersion(snapshot.Algorithm, Algorithm, AlgorithmField, issues);
        CheckStream(expectedStreamId, issues);
        if ((snapshot.Increment & 1UL) == 0 ||
            (expectedStreamId <= MaximumStreamId && snapshot.Increment != ((expectedStreamId << 1) | 1UL)))
            issues.Add(Issue(ValidationCode.InvalidValue, IncrementField));
        return issues.Count == 0
            ? new RngCreation.Ready(new Pcg32(snapshot.State, snapshot.Increment))
            : new RngCreation.Invalid(new Seq<ValidationIssue>(issues));
    }

    internal RngState Capture() => new(Algorithm, _state, _increment);

    internal RawDraw NextUInt32()
    {
        var next = unchecked(_state * Multiplier + _increment);
        // Truncate before rotation; output uses the OLD state, not the successor.
        var x = unchecked((uint)(((_state >> 18) ^ _state) >> 27));
        var rotation = (int)(_state >> 59);
        return new RawDraw(BitOperations.RotateRight(x, rotation), new Pcg32(next, _increment));
    }

    private static void CheckVersion(VersionId actual, VersionId expected, string field, List<ValidationIssue> issues)
    {
        if (actual != expected) issues.Add(Issue(ValidationCode.UnsupportedRulesVersion, field));
    }

    private static void CheckStream(ulong streamId, List<ValidationIssue> issues)
    {
        if (streamId > MaximumStreamId) issues.Add(Issue(ValidationCode.InvalidValue, StreamIdField));
    }

    private static ValidationIssue Issue(ValidationCode code, string field) =>
        new(code, new Seq<PathPart>([new PathPart.FieldCase(field)]), Option<IdText>.None, Option<RuleRef>.None);
}

internal readonly record struct RawDraw(uint Value, Pcg32 Next);

/// <summary>Local construction result, not a new wire or engine-start result.</summary>
internal abstract record RngCreation
{
    private protected RngCreation() { }
    internal sealed record Ready(Pcg32 Generator) : RngCreation;
    internal sealed record Invalid(Seq<ValidationIssue> Issues) : RngCreation;
}
