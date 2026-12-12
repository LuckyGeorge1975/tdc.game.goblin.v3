namespace Goblin.Contracts;

// Local abstractions: no data representation, reflection payload or serialization contract.
public abstract class MatchState { protected MatchState() { } }
public abstract class SimulationState { protected SimulationState() { } }
public abstract class HostHandle { protected HostHandle() { } }
public abstract class HostControlHandle { protected HostControlHandle() { } }
public abstract class SubscriptionHandle : IAsyncDisposable
{
    public abstract IAsyncEnumerable<StreamItem> ReadAllAsync(CancellationToken cancellationToken = default);
    public abstract ValueTask DisposeAsync();
}
public abstract class ThinkHandle
{
    public abstract ThinkStatus Step(ThinkSlice slice);
    public abstract Option<AgentPlan> BestSoFar { get; }
    public abstract void Cancel();
}
public abstract class SimulatorHandle
{
    public abstract SimulationLegalResult Legal(SimulationState state);
    public abstract SimulationResult Apply(SimulationState state, Command command);
}

public abstract record AreaQueryResult
{
    private protected AreaQueryResult() { }
    public sealed record Success(AreaResult Result) : AreaQueryResult;
    public sealed record Rejected(Rejection Rejection) : AreaQueryResult;
}
public abstract record LegalActionsQueryResult
{
    private protected LegalActionsQueryResult() { }
    public sealed record Success(LegalActionsResult Result) : LegalActionsQueryResult;
    public sealed record Rejected(Rejection Rejection) : LegalActionsQueryResult;
}

public interface IRulesEngine
{
    StartResult CreateMatch(StartSnapshot snapshot, RngStart rngStart);
    MatchSummary Summarize(MatchState state);
    ApplyResult Apply(MatchState state, SeatId seat, Command command);
    ApplyResult ApplySystem(MatchState state, SystemCommand command);
    AreaQueryResult QueryAreas(MatchState state, SeatId seat, AreaRequest request);
    LegalActionsQueryResult LegalActions(MatchState state, SeatId seat, Option<UnitId> unitId);
    AttackLegality ValidateAttack(MatchState state, SeatId seat, Seq<Contribution> contributions, TargetRef target);
    MovementLegality ValidateMove(MatchState state, SeatId seat, UnitId unitId, Seq<Hex> path);
    MovementLegality ValidateRam(MatchState state, SeatId seat, UnitId unitId, UnitId targetId, Seq<Hex> path);
    Seq<ValidationIssue> ValidateStart(StartSnapshot snapshot);
    HostStateImage Serialize(MatchState state);
    StartResult Deserialize(HostStateImage image, StartSnapshot snapshot);
}
public interface IViewProjector
{
    PlayerView Project(MatchState state, MatchId matchId, SeatId seat);
    ProjectedStep Filter(MatchState before, RuleStep step, MatchId matchId, SeatId seat);
}
/// <summary>Created by the trusted adapter for one authorized host/seat context; IDs alone grant no rights.</summary>
public interface IGameSession
{
    ValueTask<JoinResult> JoinAsync(JoinRequest request, CancellationToken cancellationToken = default);
    ValueTask<SubmitResult> SubmitAsync(CommandEnvelope envelope, CancellationToken cancellationToken = default);
    ValueTask<QueryResult> QueryAsync(QueryEnvelope envelope, CancellationToken cancellationToken = default);
    ValueTask<SubscribeResult> SubscribeAsync(Option<Cursor> afterCursor, CancellationToken cancellationToken = default);
}
public interface IContentLoader
{
    ValueTask<ContentResult> LoadAsync(ContentRequest request, RequestLimits limits, CancellationToken cancellationToken = default);
}
public interface IReplayVerifier { ReplayResult Verify(MatchRecord record); }
public interface IAgent { AgentBeginResult Begin(DecisionContext context); }
public interface ISimulatorFactory { SimulationCreateResult Create(SimulationRequest request); }
public interface IProfileAdmission { ProfileAdmission CheckAdmission(AgentProfile profile, HostCapabilities capabilities); }
public interface IMonotonicClock { DurationMs Now { get; } }
public interface ILocalHost
{
    ValueTask<HostStartResult> CreateAsync(HostStartRequest request, HostCapabilities capabilities, RequestLimits limits, HostControlHandle control, CancellationToken cancellationToken = default);
    ValueTask<HostRestoreResult> RestoreAsync(RuntimeSave save, HostCapabilities capabilities, RequestLimits limits, HostControlHandle control, CancellationToken cancellationToken = default);
    ValueTask<HostCaptureResult> CaptureSaveAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default);
    ValueTask<HostControlResult> PauseAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default);
    ValueTask<HostControlResult> ReleaseAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default);
}
