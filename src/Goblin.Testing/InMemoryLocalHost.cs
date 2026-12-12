using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>Opaque local handle of a session registered at an <see cref="InMemoryLocalHost"/>.</summary>
public sealed class InMemoryHostHandle : HostHandle
{
    internal InMemoryHostHandle(InMemoryLocalHost owner, InMemorySession session) { Owner = owner; Session = session; }
    internal InMemoryLocalHost Owner { get; }
    internal InMemorySession Session { get; }
}

/// <summary>Operations a <see cref="ScriptedControl"/> can be granted for.</summary>
[Flags]
public enum HostControlOps { None = 0, Pause = 1, Release = 2, All = Pause | Release }

/// <summary>
/// Local control right bound to one host, one host handle and a set of permitted operations; created only by
/// <see cref="InMemoryLocalHost.Grant"/> (the trusted factory). A control for host A or handle A grants nothing at host B or
/// handle B, and an operation outside the granted set is not authorized.
/// </summary>
public sealed class ScriptedControl : HostControlHandle
{
    internal ScriptedControl(InMemoryLocalHost? owner, InMemoryHostHandle? handle, HostControlOps ops) { Owner = owner; Handle = handle; Ops = ops; }
    internal InMemoryLocalHost? Owner { get; }
    internal InMemoryHostHandle? Handle { get; }
    internal HostControlOps Ops { get; }

    /// <summary>A control that authorizes nothing anywhere.</summary>
    public static ScriptedControl Denied() => new(null, null, HostControlOps.None);
}

/// <summary>
/// <see cref="ILocalHost"/> fake for the host-control authorization boundary only (CT-75/76/77): Pause and Release check
/// the host-, handle- and operation-bound control right, availability and match state (after a due deadline) before anything else changes, and answer Changed/Unchanged with the current
/// status. Create, Restore and Capture are not supported by this fake (they need a real start snapshot and save); they throw.
/// </summary>
public sealed class InMemoryLocalHost : ILocalHost
{
    public InMemoryHostHandle Register(InMemorySession session) => new(this, session ?? throw new ArgumentNullException(nameof(session)));

    /// <summary>Trusted factory: a control for exactly this host and handle with the given operations.</summary>
    public ScriptedControl Grant(InMemoryHostHandle handle, HostControlOps ops)
    {
        ArgumentNullException.ThrowIfNull(handle);
        if (!ReferenceEquals(handle.Owner, this)) throw new ArgumentException("The handle belongs to another host.", nameof(handle));
        return new ScriptedControl(this, handle, ops);
    }

    public ValueTask<HostControlResult> PauseAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default) =>
        Set(host, control, true, HostControlOps.Pause, cancellationToken);

    public ValueTask<HostControlResult> ReleaseAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default) =>
        Set(host, control, false, HostControlOps.Release, cancellationToken);

    public ValueTask<HostStartResult> CreateAsync(HostStartRequest request, HostCapabilities capabilities, RequestLimits limits, HostControlHandle control, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("InMemoryLocalHost does not create matches.");

    public ValueTask<HostRestoreResult> RestoreAsync(RuntimeSave save, HostCapabilities capabilities, RequestLimits limits, HostControlHandle control, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("InMemoryLocalHost does not restore a RuntimeSave.");

    public ValueTask<HostCaptureResult> CaptureSaveAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("InMemoryLocalHost does not capture a RuntimeSave.");

    private ValueTask<HostControlResult> Set(HostHandle host, HostControlHandle control, bool paused, HostControlOps op, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(host); ArgumentNullException.ThrowIfNull(control);
        if (cancellationToken.IsCancellationRequested) return new(new HostControlResult.CancelledCase());
        // Right first (bound to this host, this handle and this operation; no information without it), then availability,
        // then the safe cut: a due deadline commits first, so a match that the timeout ends is Finished for this request.
        if (control is not ScriptedControl c || !ReferenceEquals(c.Owner, this) || !ReferenceEquals(c.Handle, host) || (c.Ops & op) == 0)
            return Refused(HostControlRefusalCode.Unauthorized);
        var session = ((InMemoryHostHandle)host).Session;
        if (session.Unavailable) return Refused(HostControlRefusalCode.MatchUnavailable);
        // One serial cut (single clock reading): a due deadline commits first, then Finished is refused before Unchanged.
        return session.ChangePause(paused, refuseWhenFinished: true) switch
        {
            InMemorySession.PauseChange.Finished => Refused(HostControlRefusalCode.MatchFinished),
            InMemorySession.PauseChange.Unchanged => new(new HostControlResult.UnchangedCase(session.Status)),
            _ => new(new HostControlResult.ChangedCase(session.Status))
        };
    }

    private static ValueTask<HostControlResult> Refused(HostControlRefusalCode code) => new(new HostControlResult.RefusedCase(code));
}
