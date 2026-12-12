using Goblin.Contracts;
using Xunit;
using static Goblin.Testing.Tests.SessionFixture;

namespace Goblin.Testing.Tests;

/// <summary>Scripted agent-handle semantics (CT-79, handle part of CT-26) and the host-control authorization boundary (CT-75/76/77).</summary>
public class AgentAndHostControlTests
{
    private static readonly LegalActionsResult NoActions = new(Seq<Command>.Empty, ActionCoverage.Complete);
    private static readonly ThinkSlice Slice = new(10, new DurationMs(5));

    private static DecisionContext Context(ScriptedSimulator? simulator = null) => new(View(7), new Digest(new string('a', 64)),
        simulator ?? new ScriptedSimulator(NoActions), new ThinkBudget(new DurationMs(100), 4), new SearchSeed(42),
        new AgentProfile(new ProfileId("p"), new AgentBehavior.RuleBasedCase(RuleBasedClass.Low, new StrategyId("plan"), new StrategyId("move"), new StrategyId("fire"))),
        new AiPhaseBudgetSave(Seat, new ActivationRef(Seat, 1), Phase.Movement, new ProfileId("p"), new DurationMs(350), new DurationMs(350)),
        new RuntimeStamp(Runtime, 0));

    private static AgentPlan Plan(ulong version = 7) =>
        new(version, new Digest(new string('a', 64)), new Seq<Command>([new Command.EndPhaseCase()]), new RuntimeStamp(Runtime, 0));

    private static ThinkHandle Started(ScriptedAgent agent) =>
        Assert.IsType<AgentBeginResult.StartedCase>(agent.Begin(Context())).Handle;

    [Theory] // CT-79: invalid context / lost model gives Stopped instead of a fake handle
    [InlineData(AgentStopReason.Unavailable)]
    [InlineData(AgentStopReason.Failed)]
    public void BeginCanStopInsteadOfHandingOutAHandle(AgentStopReason reason)
    {
        var agent = new ScriptedAgent(reason);
        Assert.Equal(reason, Assert.IsType<AgentBeginResult.StoppedCase>(agent.Begin(Context())).Reason);
        Assert.Single(agent.Begins);
        Assert.Null(agent.LastHandle);
    }

    [Fact] // CT-79: workUsed never above the slice limit
    public void ReportedWorkNeverExceedsTheSliceLimit()
    {
        var agent = new ScriptedAgent([new ScriptedThink.Running(1000), new ScriptedThink.Complete(1000, Plan())]);
        var handle = Started(agent);
        Assert.Equal(10u, Assert.IsType<ThinkStatus.RunningCase>(handle.Step(Slice)).WorkUsed);
        var done = Assert.IsType<ThinkStatus.CompletedCase>(handle.Step(new ThinkSlice(3, new DurationMs(1))));
        Assert.Equal(3u, done.WorkUsed);
        Assert.Equal(Plan(), Assert.IsType<Option<AgentPlan>.SomeCase>(done.Plan).Value);
    }

    [Fact] // BestSoFar follows scripted progress and is plain data (no action right, no submit)
    public void BestSoFarFollowsTheScriptedProgress()
    {
        var agent = new ScriptedAgent([new ScriptedThink.Running(2), new ScriptedThink.Running(2, Plan(7)), new ScriptedThink.Stop(AgentStopReason.BudgetExhausted, 1)]);
        var handle = Started(agent);
        Assert.IsType<Option<AgentPlan>.NoneCase>(handle.BestSoFar);
        handle.Step(Slice);
        handle.Step(Slice);
        Assert.Equal(Plan(7), Assert.IsType<Option<AgentPlan>.SomeCase>(handle.BestSoFar).Value);
        var stopped = Assert.IsType<ThinkStatus.StoppedCase>(handle.Step(Slice));
        Assert.Equal(AgentStopReason.BudgetExhausted, stopped.Reason);
        Assert.Equal(Plan(7), Assert.IsType<Option<AgentPlan>.SomeCase>(stopped.Best).Value); // fallback data kept
    }

    [Fact] // CT-79: cancel is a request, effective at the next safe cut, terminal and without restart
    public void CancelStopsAtTheNextStepAndTheStoppedHandleStaysStopped()
    {
        var agent = new ScriptedAgent([new ScriptedThink.Running(5, Plan()), new ScriptedThink.Running(5)]);
        var handle = Started(agent);
        handle.Step(Slice);
        handle.Cancel();
        var first = Assert.IsType<ThinkStatus.StoppedCase>(handle.Step(Slice));
        Assert.Equal((AgentStopReason.Cancelled, 0u), (first.Reason, first.WorkUsed));
        Assert.Equal(Plan(), Assert.IsType<Option<AgentPlan>.SomeCase>(first.Best).Value); // no rollback of BestSoFar
        for (var i = 0; i < 3; i++)
            Assert.Equal(first, handle.Step(Slice)); // same reason, workUsed 0, never restarted
        Assert.Equal(1, agent.LastHandle!.ScriptedSteps); // the script was not consumed again
        handle.Cancel(); // no effect on a stopped handle
        Assert.Equal(first, handle.Step(Slice));
    }

    [Fact] // a scripted stop is as terminal as a cancel
    public void ScriptedStopIsTerminalWithTheSameReasonAndZeroWork()
    {
        var handle = Started(new ScriptedAgent([new ScriptedThink.Stop(AgentStopReason.InvalidPlan, 4)]));
        var stopped = Assert.IsType<ThinkStatus.StoppedCase>(handle.Step(Slice));
        Assert.Equal((AgentStopReason.InvalidPlan, 4u), (stopped.Reason, stopped.WorkUsed));
        var again = Assert.IsType<ThinkStatus.StoppedCase>(handle.Step(Slice));
        Assert.Equal((AgentStopReason.InvalidPlan, 0u), (again.Reason, again.WorkUsed));
    }

    [Fact] // CT-79 / P3-F: foreign state is a technical call error, finished valid state is a rule rejection
    public void ForeignSimulationStateIsAnExceptionNotARejectionAndFinishedStateRejectsWithMatchEnded()
    {
        var sim = new ScriptedSimulator(NoActions);
        var other = new ScriptedSimulator(NoActions);
        Assert.Throws<ArgumentException>(() => sim.Legal(other.Root()));
        Assert.Throws<ArgumentException>(() => sim.Apply(other.Root(), new Command.EndPhaseCase()));
        Assert.IsType<SimulationLegalResult.LegalCase>(sim.Legal(sim.Root()));
        Assert.IsType<SimulationResult.AppliedCase>(sim.Apply(sim.Root(), new Command.EndPhaseCase()));
        var ended = sim.Root(finished: true);
        Assert.Equal(RuleFailureCode.MatchEnded, Assert.IsType<SimulationLegalResult.RejectedCase>(sim.Legal(ended)).Rejection.Code);
        Assert.Equal(RuleFailureCode.MatchEnded, Assert.IsType<SimulationResult.RejectedCase>(sim.Apply(ended, new Command.EndPhaseCase())).Rejection.Code);
    }

    [Fact]
    public void AgentRecordsTheContextsItWasGiven()
    {
        var agent = new ScriptedAgent([new ScriptedThink.Running(1)]);
        var context = Context();
        agent.Begin(context);
        Assert.Same(context, Assert.Single(agent.Begins));
    }

    // ---- host-control authorization boundary ----

    private static (InMemoryLocalHost Host, InMemorySession Session, InMemoryHostHandle Handle) Host(out SessionFixture f)
    {
        f = new SessionFixture();
        var host = new InMemoryLocalHost();
        return (host, f.Session, host.Register(f.Session));
    }

    private static async Task<HostControlResult> Pause(InMemoryLocalHost h, HostHandle handle, HostControlHandle c) => await h.PauseAsync(handle, c, TestContext.Current.CancellationToken);
    private static async Task<HostControlResult> Release(InMemoryLocalHost h, HostHandle handle, HostControlHandle c) => await h.ReleaseAsync(handle, c, TestContext.Current.CancellationToken);

    [Fact] // CT-76: no control right means Refused(Unauthorized) with no effect, ahead of everything else
    public async Task DeniedControlIsRefusedWithoutAnyEffect()
    {
        var (host, session, handle) = Host(out _);
        var revision = session.RuntimeRevision;
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Pause(host, handle, ScriptedControl.Denied())).Code);
        Assert.False(session.Paused);
        session.SetPaused(true);
        revision = session.RuntimeRevision;
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Release(host, handle, ScriptedControl.Denied())).Code);
        Assert.True(session.Paused);
        Assert.Equal(revision, session.RuntimeRevision);
        // the right also comes before the match state: a denied caller learns nothing about a finished/unavailable match
        session.Finished = true;
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Pause(host, handle, ScriptedControl.Denied())).Code);
    }

    [Fact] // CT-76: foreign host handle and unavailable match
    public async Task ForeignHandleAndUnavailableMatchAreRefusedAsMatchUnavailable()
    {
        var (host, session, handle) = Host(out _);
        var foreign = new InMemoryLocalHost().Register(new SessionFixture().Session);
        Assert.Equal(HostControlRefusalCode.MatchUnavailable, Assert.IsType<HostControlResult.RefusedCase>(await Pause(host, foreign, ScriptedControl.Allowed())).Code);
        session.Unavailable = true;
        Assert.Equal(HostControlRefusalCode.MatchUnavailable, Assert.IsType<HostControlResult.RefusedCase>(await Pause(host, handle, ScriptedControl.Allowed())).Code);
        Assert.False(session.Paused);
    }

    [Fact] // CT-75: change bumps the revision once, the same target state again is Unchanged without a new revision
    public async Task PauseAndReleaseChangeOnceAndRepeatAsUnchangedWithoutNewRevision()
    {
        var (host, session, handle) = Host(out _);
        var allowed = ScriptedControl.Allowed();
        var changed = Assert.IsType<HostControlResult.ChangedCase>(await Pause(host, handle, allowed));
        Assert.True(changed.Runtime.Paused);
        Assert.Equal(1UL, changed.Runtime.Stamp.Revision);
        var unchanged = Assert.IsType<HostControlResult.UnchangedCase>(await Pause(host, handle, allowed));
        Assert.Equal(changed.Runtime, unchanged.Runtime);
        Assert.Equal(1UL, session.RuntimeRevision);
        var released = Assert.IsType<HostControlResult.ChangedCase>(await Release(host, handle, allowed));
        Assert.False(released.Runtime.Paused);
        Assert.Equal(2UL, released.Runtime.Stamp.Revision);
        Assert.IsType<HostControlResult.UnchangedCase>(await Release(host, handle, allowed));
        Assert.Equal(2UL, session.RuntimeRevision);
        Assert.Equal(7UL, session.StateVersion); // control never moves the rules version
    }

    [Fact] // CT-77: finished match refuses pause and release before Unchanged; reading stays possible
    public async Task FinishedMatchRefusesPauseAndReleaseBeforeUnchanged()
    {
        var (host, session, handle) = Host(out _);
        var allowed = ScriptedControl.Allowed();
        session.Finished = true;
        foreach (var result in new[] { await Pause(host, handle, allowed), await Release(host, handle, allowed) }) // release: already "not paused"
            Assert.Equal(HostControlRefusalCode.MatchFinished, Assert.IsType<HostControlResult.RefusedCase>(result).Code);
        Assert.Equal(0UL, session.RuntimeRevision);
        Assert.False(session.Paused);
        Assert.Equal(7UL, session.Capture().StateVersion); // capture/read path stays open
    }

    [Fact] // CT-76: a cancelled request changes nothing
    public async Task CancelledRequestLeavesTheHostUntouched()
    {
        var (host, session, handle) = Host(out _);
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        Assert.IsType<HostControlResult.CancelledCase>(await host.PauseAsync(handle, ScriptedControl.Allowed(), cts.Token));
        Assert.False(session.Paused);
        Assert.Equal(0UL, session.RuntimeRevision);
    }

    [Fact] // out of scope operations are explicit, not silently faked
    public async Task CreateRestoreAndCaptureAreNotSupportedByThisFake()
    {
        var (host, _, handle) = Host(out _);
        await Assert.ThrowsAsync<NotSupportedException>(async () => await host.CaptureSaveAsync(handle, ScriptedControl.Allowed(), TestContext.Current.CancellationToken));
    }
}
