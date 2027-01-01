using Goblin.Contracts;

namespace Goblin.Client.App;

/// <summary>A local match as the head composes it; implemented next to the concrete host.</summary>
public interface ILocalMatch : IDisposable
{
    MatchId MatchId { get; }
    IGameSession BindSeat(SeatId seat);

    /// <summary>Returns a fresh match or throws; the caller disposes this one afterwards.</summary>
    ILocalMatch Restart();
}
