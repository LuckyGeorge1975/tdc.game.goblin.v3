using System.Security.Cryptography;
using System.Text.Json;
using Goblin.Contracts;

namespace Goblin.Content;

/// <summary>
/// goblin.start.v1 (baseline C1-CANON): SHA-256 over the domain, one LF and the canonical StartSnapshot without its
/// top-level <c>digest</c> member. The member is removed from the canonical bytes, never replaced or re-encoded.
/// </summary>
internal static class ContentDigest
{
    private static readonly byte[] Prefix = "goblin.start.v1\n{"u8.ToArray();

    internal static Digest Compute(StartSnapshot snapshot) => FromCanonical(ContractJson.SerializeHost(snapshot));

    internal static Digest FromCanonical(ReadOnlySpan<byte> canonical)
    {
        var reader = new Utf8JsonReader(canonical);
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject || !reader.Read() ||
            reader.TokenType != JsonTokenType.PropertyName || !reader.ValueTextEquals("digest") ||
            !reader.Read() || reader.TokenType != JsonTokenType.String)
            throw new InvalidOperationException("Unexpected canonical StartSnapshot schema.");
        var end = checked((int)reader.BytesConsumed);
        if (end >= canonical.Length || canonical[end] != (byte)',')
            throw new InvalidOperationException("Unexpected canonical StartSnapshot member boundary.");
        var input = new byte[Prefix.Length + canonical.Length - end - 1];
        Prefix.CopyTo(input, 0);
        canonical[(end + 1)..].CopyTo(input.AsSpan(Prefix.Length));
        return new Digest(Convert.ToHexStringLower(SHA256.HashData(input)));
    }
}
