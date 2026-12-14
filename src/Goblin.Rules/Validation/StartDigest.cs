using System.Security.Cryptography;
using System.Text.Json;
using Goblin.Contracts;

namespace Goblin.Rules.Validation;

internal static class StartDigest
{
    internal static Digest Compute(StartSnapshot snapshot) => FromCanonicalSnapshot(ContractJson.SerializeHost(snapshot));

    internal static Digest FromCanonicalSnapshot(ReadOnlySpan<byte> canonical)
    {
        // The existing closed codec sorts keys. "digest" is the first StartSnapshot key.
        // Remove exactly this top-level member by slicing its canonical bytes; never re-encode strings/arrays.
        var reader = new Utf8JsonReader(canonical);
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject || !reader.Read() ||
            reader.TokenType != JsonTokenType.PropertyName || !reader.ValueTextEquals("digest") ||
            !reader.Read() || reader.TokenType != JsonTokenType.String)
            throw new InvalidOperationException("Unexpected canonical StartSnapshot schema.");
        var end = checked((int)reader.BytesConsumed);
        if (end >= canonical.Length || canonical[end] != (byte)',')
            throw new InvalidOperationException("Unexpected canonical StartSnapshot member boundary.");
        ReadOnlySpan<byte> prefix = "goblin.start.v1\n{"u8;
        var input = new byte[prefix.Length + canonical.Length - end - 1];
        prefix.CopyTo(input);
        canonical[(end + 1)..].CopyTo(input.AsSpan(prefix.Length));
        return new Digest(Convert.ToHexStringLower(SHA256.HashData(input)));
    }
}
