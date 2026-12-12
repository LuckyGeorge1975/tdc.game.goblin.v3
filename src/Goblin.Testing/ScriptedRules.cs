using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>
/// Predetermined outcomes for the test session. This is not a rules engine: it contains no game rules and
/// proves nothing about product conformance. Every Apply/Query answer is whatever the test scripted.
/// </summary>
public sealed class ScriptedRules
{
    private readonly Queue<Rejection?> _commandOutcomes = new();
    private readonly List<CommandEnvelope> _appliedCommands = [];

    /// <summary>Default for commands with no queued outcome: accepted.</summary>
    public Rejection? DefaultRejection { get; set; }

    /// <summary>Queues the answer for the next command that reaches the rules step: null accepts, otherwise rejects.</summary>
    public ScriptedRules ThenAccept() { _commandOutcomes.Enqueue(null); return this; }
    public ScriptedRules ThenReject(Rejection rejection) { _commandOutcomes.Enqueue(rejection); return this; }

    /// <summary>Commands that actually reached the rules step (never stale, replayed, out-of-order or paused ones).</summary>
    public IReadOnlyList<CommandEnvelope> AppliedCommands => _appliedCommands;

    /// <summary>Scripted answer for queries; the session only decides which outer result applies.</summary>
    public Func<Query, QueryPayload>? QueryAnswer { get; set; }
    /// <summary>Scripted player view after an accepted step; the fake never derives views from rules.</summary>
    public Func<ulong, PlayerView>? ViewAfterScript { get; set; }
    internal PlayerView ViewAfter(ulong version) => (ViewAfterScript ?? throw new InvalidOperationException("No scripted view."))(version);
    public Digest ViewHash { get; set; } = new(new string('0', 64));

    internal Rejection? Next(CommandEnvelope envelope)
    {
        _appliedCommands.Add(envelope);
        return _commandOutcomes.Count > 0 ? _commandOutcomes.Dequeue() : DefaultRejection;
    }
}
