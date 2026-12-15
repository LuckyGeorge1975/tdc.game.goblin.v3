using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Goblin.Rules.Tests.Validation;

namespace Goblin.Rules.Tests.State;

internal static class StateFixture
{
    internal static readonly MatchId Match = new(Guid.Parse("bd7e3736-54f4-4d3e-911c-68aa5202f95d"));
    internal static StartSnapshot Start(bool complete = false, bool missions = false)
    {
        var s = StartFixture.Create(); var m = s.Mission;
        if (complete) m = m with { InitialUnits = new(Enumerable.Range(1, 26).Select(n => StartFixture.Unit(n == 23 ? "core" : $"u{n:00}", n, n == 23 ? StartFixture.B : StartFixture.A, (n - 1) % 8, (n - 1) / 8, n is 4 or 15 ? 3u : null))) };
        if (missions) m = m with { Waves = StartFixture.S(StartFixture.Wave("w1", "r1"), StartFixture.Wave("w2", "r2")), Triggers = StartFixture.S(StartFixture.Trigger("t1"), StartFixture.Trigger("t2")), TurnLimit = Option<MissionTurnLimit>.Some(new(5)) };
        return StartFixture.Mission(s, m);
    }
    internal static Pcg32 Rng(ulong draws = 0)
    {
        var rng = ((RngCreation.Ready)Pcg32.Create(new(Pcg32.Algorithm, Pcg32.Initialization, Pcg32.DieMapping, 42, 54))).Generator;
        for (ulong i = 0; i < draws; i++) rng = rng.NextUInt32().Next;
        return rng;
    }
    internal static RulesState Prepare(StartSnapshot? s = null, ulong draws = 0)
    { s ??= Start(); var prepared = StateInitializer.Prepare(StartFixture.Bind(s), s, Rng(draws), 54);
        // Technical private-schema fixtures intentionally supply their own stable snapshot.
        // Product code must use MatchFactory and finish the full boundary before serialization/projection.
        return prepared.With(prepared.Data with { BoundaryComplete = true }); }
    internal static StateCodec Codec(RulesState s) => new(s.Binding);
}
