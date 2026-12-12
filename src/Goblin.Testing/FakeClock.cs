using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>Manually advanced monotonic clock for scripted tests; it never reads wall-clock time.</summary>
public sealed class FakeClock : IMonotonicClock
{
    private DurationMs _now;
    public FakeClock(DurationMs start = default) => _now = start;
    public DurationMs Now => _now;
    /// <summary>Moves the clock forward; the same value is allowed, a smaller one is rejected (monotonic).</summary>
    public void Set(DurationMs value)
    {
        if (value.Value < _now.Value) throw new ArgumentOutOfRangeException(nameof(value), "A monotonic clock cannot move backwards.");
        _now = value;
    }
}
