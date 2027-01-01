using System.Text;
using System.Text.Json;
using Goblin.Contracts;

namespace Goblin.Runtime;

internal static class RequestSize
{
    public static bool Exceeds<T>(T request, RequestLimits limits, bool host = false)
    {
        var frame = host ? ContractJson.SerializeHost(request) : ContractJson.SerializePublic(request);
        if (frame.Length > limits.MaximumFrameBytes)
            return true;

        using var document = JsonDocument.Parse(frame);
        return Exceeds(document.RootElement, limits);
    }

    private static bool Exceeds(JsonElement value, RequestLimits limits) => value.ValueKind switch
    {
        JsonValueKind.Object => value.EnumerateObject().Any(property => Exceeds(property.Value, limits)),
        JsonValueKind.Array => value.GetArrayLength() > limits.MaximumCollectionItems ||
            value.EnumerateArray().Any(item => Exceeds(item, limits)),
        JsonValueKind.String => Encoding.UTF8.GetByteCount(value.GetString()!) > limits.MaximumTextBytes,
        _ => false
    };
}
