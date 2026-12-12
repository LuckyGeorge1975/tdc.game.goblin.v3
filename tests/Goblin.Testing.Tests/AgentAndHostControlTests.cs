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

    [Fact] // CT-76: unavailable match
    public async Task UnavailableMatchIsRefusedAsMatchUnavailable()
    {
        var (host, session, handle) = Host(out _);
        session.Unavailable = true;
        Assert.Equal(HostControlRefusalCode.MatchUnavailable, Assert.IsType<HostControlResult.RefusedCase>(await Pause(host, handle, host.Grant(handle, HostControlOps.All))).Code);
        Assert.False(session.Paused);
    }

    [Fact] // C1-HOST: control is bound to owner/host, handle and permitted operations
    public async Task ControlIsBoundToItsHostHandleAndOperationsAndGrantsNothingElsewhere()
    {
        var (hostA, sessionA, handleA) = Host(out _);
        var hostB = new InMemoryLocalHost();
        var sessionB = new SessionFixture().Session;
        var handleB = hostB.Register(sessionB);
        var controlA = hostA.Grant(handleA, HostControlOps.All);
        Assert.IsType<HostControlResult.ChangedCase>(await Pause(hostA, handleA, controlA));
        // the same control at host B with B's own valid handle: Unauthorized, no status/revision effect
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Pause(hostB, handleB, controlA)).Code);
        Assert.Equal((false, 0UL), (sessionB.Paused, sessionB.RuntimeRevision));
        // a control for B's handle does not work at host A's handle, nor with a foreign host/handle
        var controlB = hostB.Grant(handleB, HostControlOps.All);
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Release(hostA, handleA, controlB)).Code);
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Pause(hostA, handleB, controlA)).Code);
        // the matching control and handle used through the wrong host object: the owner binding alone refuses it
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Release(hostB, handleA, controlA)).Code);
        Assert.True(sessionA.Paused);
        Assert.Equal(1UL, sessionA.RuntimeRevision);
        Assert.Throws<ArgumentException>(() => hostA.Grant(handleB, HostControlOps.All)); // the trusted factory never mints a foreign binding
    }

    [Fact] // permitted operations: a pause-only control cannot release and vice versa
    public async Task AControlOnlyAuthorizesItsGrantedOperations()
    {
        var (host, session, handle) = Host(out _);
        var pauseOnly = host.Grant(handle, HostControlOps.Pause);
        var releaseOnly = host.Grant(handle, HostControlOps.Release);
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Release(host, handle, pauseOnly)).Code);
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Pause(host, handle, releaseOnly)).Code);
        Assert.Equal(0UL, session.RuntimeRevision);
        Assert.IsType<HostControlResult.ChangedCase>(await Pause(host, handle, pauseOnly));
        Assert.Equal(HostControlRefusalCode.Unauthorized, Assert.IsType<HostControlResult.RefusedCase>(await Release(host, handle, pauseOnly)).Code);
        Assert.True(session.Paused);
        Assert.IsType<HostControlResult.ChangedCase>(await Release(host, handle, releaseOnly));
        Assert.False(session.Paused);
    }

    [Fact] // CT-75/77: a due deadline commits first; if it ends the match the request is MatchFinished, not Changed
    public async Task DueTimeoutThatEndsTheMatchMakesThePauseRefusedAsFinished()
    {
        var f = new SessionFixture();
        var host = new InMemoryLocalHost();
        var handle = host.Register(f.Session);
        var clock = new FakeClock(new DurationMs(100));
        f.Session.UseClock(clock);
        f.Session.SetDeadline(new DurationMs(150), new TurnToken(Seat, 1));
        f.Rules.ViewAfterScript = version => { if (version == 8) f.Session.Finished = true; return View(version); }; // the timeout step ends the match
        clock.Set(new DurationMs(150));
        var result = await Pause(host, handle, host.Grant(handle, HostControlOps.All));
        Assert.Equal(HostControlRefusalCode.MatchFinished, Assert.IsType<HostControlResult.RefusedCase>(result).Code);
        Assert.Equal(8UL, f.Session.StateVersion); // the normal timeout commit stays
        Assert.Single(f.Session.TimeoutCommits);
        Assert.False(f.Session.Paused);
        Assert.Equal(0UL, f.Session.RuntimeRevision); // no additional pause/revision change
    }

    [Fact] // CT-77/stage 7: an already finished match gets no timeout step, neither from Pause nor from Release nor directly
    public async Task AlreadyFinishedMatchWithADueDeadlineGetsNoTimeoutCommit()
    {
        foreach (var pause in new[] { true, false })
        {
            var f = new SessionFixture();
            var host = new InMemoryLocalHost();
            var handle = host.Register(f.Session);
            var clock = new FakeClock(new DurationMs(100));
            f.Session.UseClock(clock);
            f.Session.SetDeadline(new DurationMs(150), new TurnToken(Seat, 1));
            f.Session.Finished = true; // finished before the request
            clock.Set(new DurationMs(150));
            var control = host.Grant(handle, HostControlOps.All);
            var result = pause ? await Pause(host, handle, control) : await Release(host, handle, control);
            Assert.Equal(HostControlRefusalCode.MatchFinished, Assert.IsType<HostControlResult.RefusedCase>(result).Code);
            Assert.Equal(7UL, f.Session.StateVersion);
            Assert.Empty(f.Session.TimeoutCommits);
            Assert.Equal(0UL, f.Session.RuntimeRevision);
            Assert.False(f.Session.ExpireIfDue());
            Assert.False(f.Session.ApplyTimeExpired(new TurnToken(Seat, 1)));
            Assert.Equal(7UL, f.Session.Capture().StateVersion); // capture does not time out a finished match either
        }
    }

    [Fact] // the due-deadline cut leaves the normal cases intact
    public async Task DueTimeoutThatDoesNotEndTheMatchStillCommitsBeforeThePause()
    {
        var f = new SessionFixture();
        var host = new InMemoryLocalHost();
        var handle = host.Register(f.Session);
        var clock = new FakeClock(new DurationMs(100));
        f.Session.UseClock(clock);
        f.Session.SetDeadline(new DurationMs(150), new TurnToken(Seat, 1));
        clock.Set(new DurationMs(150));
        var changed = Assert.IsType<HostControlResult.ChangedCase>(await Pause(host, handle, host.Grant(handle, HostControlOps.All)));
        Assert.Equal((8UL, true), (changed.Runtime.StateVersion, changed.Runtime.Paused));
        Assert.Single(f.Session.TimeoutCommits);
        Assert.IsType<HostControlResult.UnchangedCase>(await Pause(host, handle, host.Grant(handle, HostControlOps.All)));
    }

    [Fact] // CT-75: change bumps the revision once, the same target state again is Unchanged without a new revision
    public async Task PauseAndReleaseChangeOnceAndRepeatAsUnchangedWithoutNewRevision()
    {
        var (host, session, handle) = Host(out _);
        var allowed = host.Grant(handle, HostControlOps.All);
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
        var allowed = host.Grant(handle, HostControlOps.All);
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
        Assert.IsType<HostControlResult.CancelledCase>(await host.PauseAsync(handle, host.Grant(handle, HostControlOps.All), cts.Token));
        Assert.False(session.Paused);
        Assert.Equal(0UL, session.RuntimeRevision);
    }

    [Fact] // out of scope operations are explicit, not silently faked
    public async Task CreateRestoreAndCaptureAreNotSupportedByThisFake()
    {
        var (host, _, handle) = Host(out _);
        await Assert.ThrowsAsync<NotSupportedException>(async () => await host.CaptureSaveAsync(handle, host.Grant(handle, HostControlOps.All), TestContext.Current.CancellationToken));
    }
}
