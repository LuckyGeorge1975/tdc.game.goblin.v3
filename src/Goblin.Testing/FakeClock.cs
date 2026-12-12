using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>Manually advanced monotonic clock for scripted tests; it never reads wall-clock time.</summary>
public sealed class FakeClock : IMonotonicClock
{
    private DurationMs _now;
    public FakeClock(DurationMs start = default) => _now = start;
    public DurationMs Now => _now;
    public void Set(DurationMs value) => _now = value;
}
