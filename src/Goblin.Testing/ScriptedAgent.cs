using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>One scripted <see cref="ThinkHandle.Step"/> outcome of a <see cref="ScriptedAgent"/> search.</summary>
public abstract record ScriptedThink
{
    private ScriptedThink() { }
    /// <summary>The search continues; <paramref name="Best"/> becomes the new BestSoFar.</summary>
    public sealed record Running(uint Work, AgentPlan? Best = null) : ScriptedThink;
    /// <summary>The search completes with an optional plan.</summary>
    public sealed record Complete(uint Work, AgentPlan? Plan) : ScriptedThink;
    /// <summary>The search stops for the given reason (keeps the current BestSoFar).</summary>
    public sealed record Stop(AgentStopReason Reason, uint Work) : ScriptedThink;
}

/// <summary>
/// Scripted <see cref="IAgent"/>: <c>Begin</c> returns a fixed Stopped result or a handle that plays back a scripted list of
/// Step outcomes. It decides nothing and searches nothing; it only shows handle semantics of C1-HOST/CT-79: workUsed never
/// exceeds the slice, a cancel request takes effect at the next safe cut as Stopped(Cancelled), a stopped handle stays stopped
/// with workUsed 0 and the same reason, and BestSoFar grants no action rights (it is plain data).
/// </summary>
public sealed class ScriptedAgent : IAgent
{
    private readonly AgentStopReason? _beginStopped;
    private readonly IReadOnlyList<ScriptedThink> _script;
    private readonly List<DecisionContext> _begins = [];

    /// <summary>Begin always yields Stopped(reason) instead of a handle (invalid context, lost model).</summary>
    public ScriptedAgent(AgentStopReason beginStopped) { _beginStopped = beginStopped; _script = []; }

    /// <summary>Begin yields a handle that plays the script step by step; a script that runs dry is a test error.</summary>
    public ScriptedAgent(IEnumerable<ScriptedThink> script) { ArgumentNullException.ThrowIfNull(script); _script = script.ToArray(); }

    /// <summary>Every context passed to <see cref="Begin"/>, in call order.</summary>
    public IReadOnlyList<DecisionContext> Begins => _begins;

    /// <summary>The handle of the latest successful Begin.</summary>
    public ScriptedThinkHandle? LastHandle { get; private set; }

    public AgentBeginResult Begin(DecisionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _begins.Add(context);
        if (_beginStopped is { } reason) return new AgentBeginResult.StoppedCase(reason);
        LastHandle = new ScriptedThinkHandle(_script);
        return new AgentBeginResult.StartedCase(LastHandle);
    }
}

/// <summary>Cooperative search handle of <see cref="ScriptedAgent"/>; not thread-safe, like the contract (no parallel calls).</summary>
public sealed class ScriptedThinkHandle(IReadOnlyList<ScriptedThink> script) : ThinkHandle
{
    private int _next;
    private bool _cancelRequested;
    private AgentPlan? _best;
    private ThinkStatus? _terminal;

    /// <summary>Number of Step calls that reached the script (terminal repeats and cancel cuts are not counted).</summary>
    public int ScriptedSteps => _next;

    public override Option<AgentPlan> BestSoFar => _best is null ? Option<AgentPlan>.None : Option<AgentPlan>.Some(_best);

    public override void Cancel() => _cancelRequested = true; // a request, not a rollback; effective at the next safe cut

    public override ThinkStatus Step(ThinkSlice slice)
    {
        ArgumentNullException.ThrowIfNull(slice);
        if (_terminal is ThinkStatus.StoppedCase stopped) return stopped with { Best = BestSoFar, WorkUsed = 0 }; // stays stopped
        if (_terminal is not null) throw new InvalidOperationException("Step after Completed is not specified by the contract.");
        if (_cancelRequested)
        {
            _terminal = new ThinkStatus.StoppedCase(AgentStopReason.Cancelled, BestSoFar, 0);
            return _terminal;
        }
        if (_next >= script.Count) throw new InvalidOperationException("The scripted search ran out of steps.");
        var step = script[_next++];
        switch (step)
        {
            case ScriptedThink.Running running:
                if (running.Best is not null) _best = running.Best;
                return new ThinkStatus.RunningCase(Math.Min(running.Work, slice.WorkUnits));
            case ScriptedThink.Complete complete:
                _terminal = new ThinkStatus.CompletedCase(complete.Plan is null ? Option<AgentPlan>.None : Option<AgentPlan>.Some(complete.Plan),
                    Math.Min(complete.Work, slice.WorkUnits));
                if (complete.Plan is not null) _best = complete.Plan;
                return _terminal;
            case ScriptedThink.Stop stop:
                _terminal = new ThinkStatus.StoppedCase(stop.Reason, BestSoFar, Math.Min(stop.Work, slice.WorkUnits));
                return _terminal;
            default: throw new InvalidOperationException("Unknown scripted step.");
        }
    }
}

/// <summary>Local opaque simulation state that only the <see cref="ScriptedSimulator"/> that created it accepts.</summary>
public sealed class ScriptedSimulationState : SimulationState
{
    internal ScriptedSimulationState(ScriptedSimulator owner, bool finished) { Owner = owner; Finished = finished; }
    internal ScriptedSimulator Owner { get; }
    public bool Finished { get; }
}

/// <summary>
/// Scripted <see cref="SimulatorHandle"/> for CT-79/P3-F: a state that belongs to another simulator is a technical call
/// error (local exception, never a Rejected result and no invented rule code); on a valid finished state both operations
/// answer Rejected(MatchEnded); otherwise the scripted answers are returned. No rules, no RNG.
/// </summary>
public sealed class ScriptedSimulator(LegalActionsResult legal, SimulationStep? applied = null) : SimulatorHandle
{
    public ScriptedSimulationState Root(bool finished = false) => new(this, finished);

    public override SimulationLegalResult Legal(SimulationState state)
    {
        var s = Own(state);
        return s.Finished ? new SimulationLegalResult.RejectedCase(Ended) : new SimulationLegalResult.LegalCase(legal);
    }

    public override SimulationResult Apply(SimulationState state, Command command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var s = Own(state);
        return s.Finished ? new SimulationResult.RejectedCase(Ended) : new SimulationResult.AppliedCase(applied ?? new SimulationStep(s, Seq<PlayerEvent>.Empty));
    }

    private ScriptedSimulationState Own(SimulationState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state is not ScriptedSimulationState s || !ReferenceEquals(s.Owner, this))
            throw new ArgumentException("The simulation state belongs to another simulator.", nameof(state));
        return s;
    }

    private static Rejection Ended => new(RuleFailureCode.MatchEnded, Option<RuleRef>.None, new FailureDetails.NoneCase());
}
