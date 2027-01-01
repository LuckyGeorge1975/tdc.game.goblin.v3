using System.Text;
using System.Text.Json.Nodes;
using Goblin.Contracts;

namespace Goblin.Content;

/// <summary>
/// Explicit host limits over the parsed wire tree. Over-size input is reported as HostLimitExceeded at the exact path of
/// the offending array or string; nothing is truncated or accepted silently.
/// </summary>
internal static class WireLimits
{
    internal static void Check(JsonNode? node, RequestLimits limits, IssueList issues)
    {
        var path = new List<object>();
        Walk(node, limits, issues, path);
    }

    private static void Walk(JsonNode? node, RequestLimits limits, IssueList issues, List<object> path)
    {
        switch (node)
        {
            case JsonArray array:
                if ((ulong)array.Count > limits.MaximumCollectionItems) { issues.Add(ValidationCode.HostLimitExceeded, path.ToArray()); return; }
                for (var i = 0; i < array.Count; i++) { path.Add(i); Walk(array[i], limits, issues, path); path.RemoveAt(path.Count - 1); }
                break;
            case JsonObject obj:
                foreach (var (name, child) in obj) { path.Add(name); Walk(child, limits, issues, path); path.RemoveAt(path.Count - 1); }
                break;
            case JsonValue value when value.TryGetValue<string>(out var text):
                if ((ulong)Encoding.UTF8.GetByteCount(text) > limits.MaximumTextBytes) issues.Add(ValidationCode.HostLimitExceeded, path.ToArray());
                break;
        }
    }
}
