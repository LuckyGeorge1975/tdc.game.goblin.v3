using Goblin.Client.Core;
using Goblin.Contracts;

namespace Goblin.Client.App;

/// <summary>
/// Drives one <see cref="GameFlow"/> per hotseat player and their streams. Legality, paths and ranges come from the
/// session only. Call every member on the UI context; awaits deliberately resume there.
/// </summary>
public sealed class MatchController : IDisposable
{
    public static readonly SeatId SeatA = new("A");
    public static readonly SeatId SeatB = new("B");

    private ILocalMatch _match;
    private Player _a = null!;
    private Player _b = null!;
    private CancellationTokenSource _lifetime = new();
    private readonly List<string> _log = [];
    private int _overlayGeneration;
    private object? _overlayKey;

    public MatchController(ILocalMatch match)
    {
        _match = match;
        CreatePlayers();
    }

    public SeatId ActiveViewSeat { get; private set; } = SeatA;
    public GameFlow Flow => Current.Flow;
    public AreaResult? Overlay { get; private set; }
    public IReadOnlyList<string> Log => _log;
    public event Action? Changed;

    private Player Current => ActiveViewSeat == SeatA ? _a : _b;

    /// <summary>The seat whose turn it is, if that is not the one currently shown.</summary>
    public SeatId? HandoverTo => Flow.View?.Turn is TurnState.RunningCase running
        && running.Stamp.ActiveSeat != ActiveViewSeat ? running.Stamp.ActiveSeat : null;

    public async Task StartAsync()
    {
        var token = _lifetime.Token;
        foreach (var player in new[] { _a, _b })
        {
            await player.Flow.JoinAsync(token);
            if (token.IsCancellationRequested) return;
            if (player.Flow.View is not null) _ = PumpAsync(player, token);
        }
        await RefreshAsync();
    }

    public async Task RestartAsync()
    {
        var next = _match.Restart();
        _lifetime.Cancel();
        _lifetime.Dispose();
        _match.Dispose();
        _match = next;
        _lifetime = new();
        _log.Clear();
        ActiveViewSeat = SeatA;
        CreatePlayers();
        await StartAsync();
    }

    public async Task SwitchSeatAsync(SeatId seat)
    {
        Flow.Cancel();
        Flow.Cancel();
        ActiveViewSeat = seat;
        await RefreshAsync();
    }

    public async Task SelectUnitAsync(UnitId unit)
    {
        Flow.Select(unit);
        await RefreshAsync();
    }

    public async Task CancelAsync()
    {
        Flow.Cancel();
        await RefreshAsync();
    }

    public async Task ConfirmAsync()
    {
        if (Flow.Preview is { } shown) await Flow.ConfirmAsync(shown, _lifetime.Token);
        await RefreshAsync();
    }

    public async Task EndPhaseAsync(PhaseEndOffer offer)
    {
        await Flow.EndPhaseAsync(offer, _lifetime.Token);
        await RefreshAsync();
    }

    public async Task RetryAsync()
    {
        await Flow.RetryAsync(_lifetime.Token);
        await RefreshAsync();
    }

    public async Task RejoinAsync()
    {
        var player = Current;
        await player.Flow.JoinAsync(_lifetime.Token);
        _ = PumpAsync(player, _lifetime.Token);
        await RefreshAsync();
    }

    /// <summary>A click or Enter on a board cell.</summary>
    public async Task ActivateAsync(Hex hex)
    {
        var flow = Flow;
        if (flow.View is not { } view) return;
        var units = view.Units.Where(u => Units.HexOf(u) == hex && !Units.IsDestroyed(u)).ToArray();
        var own = units.FirstOrDefault(u => Units.OwnerOf(u) == ActiveViewSeat);
        if (own is not null)
        {
            await SelectUnitAsync(own.Id);
            return;
        }
        if (flow.SelectedUnit is not { } selected || view.Turn is not TurnState.RunningCase running) return;

        if (running.Stamp.Phase == Phase.Fire)
        {
            var target = units.FirstOrDefault();
            if (target is not null && Units.AbilityOf(view, selected) is { } ability)
                await flow.PreviewShotAsync(ability.Id, target.Id, _lifetime.Token);
        }
        else if (Overlay is AreaResult.MovementCase movement && movement.UnitId == selected
            && movement.Cells.FirstOrDefault(c => c.Hex == hex) is { } cell)
        {
            await flow.PreviewMoveAsync(cell.Preview.Path, _lifetime.Token);
        }
        Changed?.Invoke();
    }

    public void Dispose()
    {
        _lifetime.Cancel();
        _match.Dispose();
    }

    private void CreatePlayers()
    {
        _a = new Player(SeatA, _match);
        _b = new Player(SeatB, _match);
        Overlay = null;
        _overlayKey = null;
        _overlayGeneration++;
    }

    private async Task PumpAsync(Player player, CancellationToken token)
    {
        try
        {
            var resubscribe = true;
            while (resubscribe && !token.IsCancellationRequested)
            {
                resubscribe = false;
                var generation = player.Flow.BeginSubscription();
                if (await player.Session.SubscribeAsync(Option<Cursor>.None, token)
                    is not SubscribeResult.SubscribedCase(var handle))
                {
                    _log.Add($"Keine Verbindung für Seite {player.Seat.Value}.");
                    break;
                }
                await using (handle)
                {
                    await foreach (var item in handle.ReadAllAsync(token))
                    {
                        if (token.IsCancellationRequested || generation != player.Flow.Subscription) break;
                        player.Flow.Apply(generation, item);
                        if (player.Seat == SeatA && item is StreamItem.UpdateCase(var update))
                            _log.AddRange(update.Events.Select(Texts.Event).OfType<string>());
                        if (item is StreamItem.EndCase(var reason))
                            resubscribe = reason is StreamEndReason.ResyncRequired or StreamEndReason.TransportLost;
                        await RefreshAsync();
                    }
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            _log.Add($"Verbindungsfehler: {error.Message}");
            Changed?.Invoke();
        }
    }

    // The overlay has its own generation: a late area answer for an older selection is discarded.
    private async Task RefreshAsync()
    {
        var flow = Flow;
        var request = AreaFor(flow);
        var offer = flow.PhaseEnd;
        object? key = request is null || offer is null ? null
            : (ActiveViewSeat, request, offer.StateVersion, offer.Runtime);
        if (!Equals(key, _overlayKey))
        {
            _overlayKey = key;
            Overlay = null;
            var generation = ++_overlayGeneration;
            if (key is not null)
            {
                var envelope = new QueryEnvelope(_match.MatchId, ActiveViewSeat, offer!.StateVersion,
                    offer.Runtime, new Query.AreasCase(request!));
                var result = await Current.Session.QueryAsync(envelope, _lifetime.Token);
                if (generation != _overlayGeneration) return;
                if (result is QueryResult.SuccessCase { Payload: QueryPayload.AreasCase(var area) }) Overlay = area;
            }
        }
        Changed?.Invoke();
    }

    private static AreaRequest? AreaFor(GameFlow flow)
    {
        if (flow.SelectedUnit is not { } unit || flow.View is not { Turn: TurnState.RunningCase running } view)
            return null;
        return running.Stamp.Phase switch
        {
            Phase.Movement => MovementSpent(view, unit, running.Stamp) ? null : new AreaRequest.MovementCase(unit, MovementStage.Movement),
            Phase.Gev => MovementSpent(view, unit, running.Stamp) ? null : new AreaRequest.MovementCase(unit, MovementStage.Gev),
            _ => Units.AbilityOf(view, unit) is { } ability ? new AreaRequest.WeaponRangeCase(unit, ability.Id) : null,
        };
    }

    internal static bool MovementSpent(PlayerView view, UnitId unit, TurnStamp stamp)
    {
        var stage = stamp.Phase == Phase.Gev ? MovementStage.Gev : MovementStage.Movement;
        var activation = new ActivationRef(stamp.ActiveSeat, stamp.Activation);
        return view.Units.FirstOrDefault(u => u.Id == unit)?.MovementUse is Fact<Seq<MovementUse>>.KnownCase(var uses)
            && uses.Any(use => use.Stage == stage && use.Activation == activation && use.ActionsConsumed > 0);
    }

    private sealed class Player
    {
        public Player(SeatId seat, ILocalMatch match)
        {
            Seat = seat;
            Session = match.BindSeat(seat);
            Flow = new GameFlow(Session, match.MatchId, seat);
        }

        public SeatId Seat { get; }
        public IGameSession Session { get; }
        public GameFlow Flow { get; }
    }
}
