using Goblin.Contracts;

namespace Goblin.Content;

/// <summary>
/// Declared identifiers this loader accepts, taken from the frozen baseline (goblin.contracts.v1 §versions).
/// This is a data-form check only; whether an executable engine exists is decided later by Rules/Host.
/// </summary>
public sealed record ContentVersions(VersionId Contract, VersionId Content, VersionId Replay, VersionId Rules, VersionId Engine)
{
    public static ContentVersions Baseline { get; } = new(
        new VersionId(ContractBaseline.ContractVersion), new VersionId("goblin.content.v1"), new VersionId("goblin.replay.v1"),
        new VersionId("goblin.rules.v1"), new VersionId("goblin.rules-engine.v1"));
}
