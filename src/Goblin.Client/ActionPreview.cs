using Goblin.Contracts;

namespace Goblin.Client.Core;

/// <summary>A host answer for one concrete command, valid only for the view it was requested on.</summary>
public abstract record ActionPreview
{
    private protected ActionPreview(Command command) => Command = command;
    public Command Command { get; }
    public abstract bool IsLegal { get; }

    public sealed record Move(Command.MoveCase Order, MovementLegality Legality) : ActionPreview(Order)
    {
        public override bool IsLegal => Legality is MovementLegality.LegalCase;
    }

    public sealed record Attack(Command.AttackCase Order, AttackLegality Legality) : ActionPreview(Order)
    {
        public override bool IsLegal => Legality is AttackLegality.LegalCase;
    }
}

/// <summary>The displayed state an end-phase confirmation belongs to.</summary>
public sealed record PhaseEndOffer(TurnStamp Turn, RuntimeStamp Runtime, ulong StateVersion, Digest ViewHash);

/// <summary>Language-neutral message for the UI; texts and localization belong to the view layer.</summary>
public abstract record Notice
{
    private protected Notice() { }
    public sealed record Rejected(Rejection Rejection) : Notice;
    public sealed record Refused(RequestRefusalCode Code) : Notice;
    /// <summary>The view or runtime moved on; request a new preview and confirm again.</summary>
    public sealed record Outdated : Notice;
    /// <summary>A submit ended without an answer; only <see cref="GameFlow.RetryAsync"/> may resolve it.</summary>
    public sealed record SubmitUnclear : Notice;
    /// <summary>The host history changed while a submit was unresolved; it is not sent again.</summary>
    public sealed record IntentLost : Notice;
    public sealed record RejoinRequired : Notice;
    public sealed record MatchUnavailable : Notice;
}
