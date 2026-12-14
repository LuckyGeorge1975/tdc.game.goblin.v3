using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Goblin.Rules.Validation;

namespace Goblin.Rules.Missions;

/// <summary>Actual start operation, not a partially implemented IRulesEngine or product-engine registration.</summary>
internal sealed class MatchFactory(StartRulesBinding binding)
{
    internal StartResult CreateMatch(StartSnapshot start, RngStart random)
    {
        ArgumentNullException.ThrowIfNull(start); ArgumentNullException.ThrowIfNull(random);
        var issues = new StartSnapshotValidator(binding).Validate(start);
        if (issues.Count != 0) return new StartResult.StartRejectedCase(issues);
        var creation = Pcg32.Create(random);
        if (creation is RngCreation.Invalid invalid) return new StartResult.StartRejectedCase(invalid.Issues);
        var prepared = StateInitializer.Prepare(binding, start, ((RngCreation.Ready)creation).Generator, random.StreamId);
        var beginning = ActivationBegin.Resolve(prepared, prepared.Stamp);
        return new StartResult.CreatedCase(beginning.Next, beginning.Events);
    }

    internal StartResult Deserialize(HostStateImage image, StartSnapshot start) => new StateCodec(binding).Deserialize(image, start) switch
    {
        StateLoad.Ready loaded => new StartResult.CreatedCase(loaded.State, Seq<GameEvent>.Empty),
        StateLoad.Invalid invalid => new StartResult.StartRejectedCase(invalid.Issues),
        _ => throw new InvalidOperationException()
    };
}
