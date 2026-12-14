using System.Text;
using System.Text.Json.Nodes;
using Goblin.Contracts;

namespace Goblin.Testing;

/// <summary>
/// Fake-side measure of the explicit host <see cref="RequestLimits"/> (C1-RUNTIME submit stage 1), taken on the canonical public
/// wire form of a request: frame bytes = canonical UTF-8 length, collection items = the longest JSON array, text bytes = the
/// longest string value in UTF-8 (property names are not payload text; closed <c>kind</c> discriminators and decimal U64
/// strings count like any string value). The contract names the limits but not this measure, so it is a stated choice of this fake. An exceeded limit
/// refuses the whole request, never truncates; a limit equal to the measured value is still accepted.
/// </summary>
internal static class RequestLimitGuard
{
    internal static bool Exceeds<T>(T value, RequestLimits? limits)
    {
        if (limits is null) return false;
        var frame = ContractJson.SerializePublic(value);
        if ((ulong)frame.Length > limits.MaximumFrameBytes) return true;
        return Exceeds(JsonNode.Parse(frame), limits);
    }

    private static bool Exceeds(JsonNode? node, RequestLimits limits)
    {
        switch (node)
        {
            case JsonObject obj:
                foreach (var (_, child) in obj)
                {
                    if (Exceeds(child, limits)) return true; // property names are never payload text
                }
                return false;
            case JsonArray array:
                if ((ulong)array.Count > limits.MaximumCollectionItems) return true;
                return array.Any(child => Exceeds(child, limits));
            case JsonValue scalar when scalar.TryGetValue<string>(out var text):
                return (ulong)Encoding.UTF8.GetByteCount(text) > limits.MaximumTextBytes;
            default:
                return false;
        }
    }
}
