using Goblin.Client.App;
using Goblin.Contracts;
using Goblin.Host.Standalone;

namespace Goblin.Client;

internal sealed class FirstContactLocalMatch(FirstContactHost host) : ILocalMatch
{
    private static readonly RequestLimits Limits = new(1_000_000, 10_000, 10_000, 100);

    public MatchId MatchId => host.MatchId;

    public static ILocalMatch Start() => FromResult(FirstContactHost.Start(Limits));

    public IGameSession BindSeat(SeatId seat) => host.BindSeat(seat);

    public ILocalMatch Restart() => FromResult(host.Restart());

    public void Dispose() => host.Dispose();

    private static FirstContactLocalMatch FromResult(HostStartResult result)
    {
        if (result is HostStartResult.CreatedCase { Host: FirstContactHost created })
            return new FirstContactLocalMatch(created);

        throw new InvalidOperationException($"First Contact could not start ({result.GetType().Name}).");
    }
}
