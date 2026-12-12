using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>Opaque local handle of a session registered at an <see cref="InMemoryLocalHost"/>.</summary>
public sealed class InMemoryHostHandle : HostHandle
{
    internal InMemoryHostHandle(InMemoryLocalHost owner, InMemorySession session) { Owner = owner; Session = session; }
    internal InMemoryLocalHost Owner { get; }
    internal InMemorySession Session { get; }
}

/// <summary>Local control right: a handle IDs alone cannot forge; the trusted adapter decides what it grants.</summary>
public sealed class ScriptedControl : HostControlHandle
{
    private ScriptedControl(bool granted) { Granted = granted; }
    public bool Granted { get; }
    public static ScriptedControl Allowed() => new(true);
    public static ScriptedControl Denied() => new(false);
}

/// <summary>
/// <see cref="ILocalHost"/> fake for the host-control authorization boundary only (CT-75/76/77): Pause and Release check
/// control right, host handle and match state before anything else changes, and answer Changed/Unchanged with the current
/// status. Create, Restore and Capture are not supported by this fake (they need a real start snapshot and save); they throw.
/// </summary>
public sealed class InMemoryLocalHost : ILocalHost
{
    public InMemoryHostHandle Register(InMemorySession session) => new(this, session ?? throw new ArgumentNullException(nameof(session)));

    public ValueTask<HostControlResult> PauseAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default) =>
        Set(host, control, true, cancellationToken);

    public ValueTask<HostControlResult> ReleaseAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default) =>
        Set(host, control, false, cancellationToken);

    public ValueTask<HostStartResult> CreateAsync(HostStartRequest request, HostCapabilities capabilities, RequestLimits limits, HostControlHandle control, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("InMemoryLocalHost does not create matches.");

    public ValueTask<HostRestoreResult> RestoreAsync(RuntimeSave save, HostCapabilities capabilities, RequestLimits limits, HostControlHandle control, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("InMemoryLocalHost does not restore a RuntimeSave.");

    public ValueTask<HostCaptureResult> CaptureSaveAsync(HostHandle host, HostControlHandle control, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("InMemoryLocalHost does not capture a RuntimeSave.");

    private ValueTask<HostControlResult> Set(HostHandle host, HostControlHandle control, bool paused, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(host); ArgumentNullException.ThrowIfNull(control);
        if (cancellationToken.IsCancellationRequested) return new(new HostControlResult.CancelledCase());
        // Right first (no information without it), then the handle, then the match state, then the no-op check.
        if (control is not ScriptedControl { Granted: true }) return Refused(HostControlRefusalCode.Unauthorized);
        if (host is not InMemoryHostHandle h || !ReferenceEquals(h.Owner, this) || h.Session.Unavailable) return Refused(HostControlRefusalCode.MatchUnavailable);
        var session = h.Session;
        if (session.Finished) return Refused(HostControlRefusalCode.MatchFinished); // before Unchanged
        if (session.Paused == paused) return new(new HostControlResult.UnchangedCase(session.Status));
        session.SetPaused(paused);
        return new(new HostControlResult.ChangedCase(session.Status));
    }

    private static ValueTask<HostControlResult> Refused(HostControlRefusalCode code) => new(new HostControlResult.RefusedCase(code));
}
