using Goblin.Content.FirstContact;
using Goblin.Contracts;
using Goblin.Rules;
using Goblin.Runtime;

namespace Goblin.Host.Standalone;

/// <summary>Trusted local composition root for a two-human, no-clock First Contact match.</summary>
/// <remarks>Offers seat binding and fresh matches through <see cref="Restart"/> for local hotseat play.</remarks>
public sealed class FirstContactHost : HostHandle, IDisposable
{
    private readonly LocalMatch match;

    private FirstContactHost(LocalMatch match) => this.match = match;

    public MatchId MatchId => match.MatchId;

    public static HostStartResult Start(RequestLimits limits) =>
        Start(FirstContactMission.CreateSnapshot(FirstContactCatalog.Reference),
            FirstContactComposition.CreateRng(FirstContactMission.SeedValue, FirstContactMission.StreamValue), limits);

    public static HostStartResult Start(StartSnapshot candidate, RngStart rng, RequestLimits limits)
    {
        var (engine, projector) = FirstContactComposition.Bind(FirstContactCatalog.Reference);
        return Wrap(LocalMatch.Start(engine, projector, FirstContactComposition.HashView, candidate, rng, limits));
    }

    public IGameSession BindSeat(SeatId seat) => match.BindSeat(seat);

    public HostStartResult Restart() => Wrap(match.Restart());

    public void Dispose() => match.Dispose();

    private static HostStartResult Wrap(HostStartResult result) =>
        result is HostStartResult.CreatedCase { Host: LocalMatch local, Runtime: var status }
            ? new HostStartResult.CreatedCase(new FirstContactHost(local), status)
            : result;
}
