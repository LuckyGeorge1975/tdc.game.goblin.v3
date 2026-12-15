using Goblin.Contracts;

namespace Goblin.Content;

/// <summary>Call-local, ordered diagnostics. Never shared between loads.</summary>
internal sealed class IssueList
{
    private readonly List<ValidationIssue> _items = [];
    internal int Count => _items.Count;
    internal IReadOnlyList<ValidationIssue> Items => _items;

    internal void Add(ValidationCode code, IEnumerable<object> path, string? inputId = null) =>
        _items.Add(Make(code, path, inputId));

    internal static ValidationIssue Make(ValidationCode code, IEnumerable<object> path, string? inputId = null) =>
        new(code, new Seq<PathPart>(path.Select(p => p switch
        {
            string name => (PathPart)new PathPart.FieldCase(name),
            int index => new PathPart.IndexCase(checked((uint)index)),
            _ => throw new ArgumentException("Path parts are field names or indexes.", nameof(path))
        })), inputId is null ? Option<IdText>.None : Option<IdText>.Some(new IdText(inputId)), Option<RuleRef>.None);
}
