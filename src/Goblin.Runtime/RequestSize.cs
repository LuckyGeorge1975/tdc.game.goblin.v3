using System.Text;
using System.Text.Json;
using Goblin.Contracts;

namespace Goblin.Runtime;

internal static class RequestSize
{
    public static RequestRefusalCode? CheckPublic<T>(T request, RequestLimits limits)
    {
        try
        {
            return Exceeds(request, limits) ? RequestRefusalCode.RequestLimitExceeded : null;
        }
        catch (Exception ex) when (IsInvalidShape(ex) || ex is ContractValidationException)
        {
            return RequestRefusalCode.InvalidFrame;
        }
    }

    // The typed codec can encounter null members, default IDs and invalid enum values.
    public static bool IsInvalidShape(Exception ex) =>
        ex is JsonException or ArgumentException or InvalidOperationException or NullReferenceException;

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
