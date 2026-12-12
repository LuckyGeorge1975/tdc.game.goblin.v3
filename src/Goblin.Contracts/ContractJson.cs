using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Goblin.Contracts;

public sealed class ContractFormatException(string message) : JsonException(message);

/// <summary>Structural collection validation; adapters translate this issue in their own result envelope.</summary>
public sealed class ContractValidationException(ValidationIssue issue) : Exception("Invalid contract collection.")
{
    public ValidationIssue Issue { get; } = issue;
}

/// <summary>Closed structural codec. Domain/reference checks remain with Content/Rules/Runtime before hashing/admission.</summary>
public static class ContractJson
{
    private static readonly HashSet<string> PublicRoots = new(StringComparer.Ordinal)
    {
        "JoinRequest", "CommandEnvelope", "QueryEnvelope", "JoinResult", "SubmitResult", "QueryResult",
        "StreamItem", "Cursor", "PlayerView", "PlayerEvent", "AgentPlan", "ThinkSlice", "ThinkStatus", "SimulationRequest"
    };
    public static byte[] SerializePublic<T>(T value) => Serialize(value, true);
    public static T DeserializePublic<T>(ReadOnlySpan<byte> utf8) => Deserialize<T>(utf8, true);
    /// <summary>For trusted host/content composition only; never use as a public transport serializer.</summary>
    public static byte[] SerializeHost<T>(T value) => Serialize(value, false);
    public static T DeserializeHost<T>(ReadOnlySpan<byte> utf8) => Deserialize<T>(utf8, false);

    private static byte[] Serialize<T>(T value, bool publicBoundary)
    {
        var type = TypedCodec.Name<T>();
        if (publicBoundary && !PublicRoots.Contains(type)) throw new NotSupportedException("Not a public contract root.");
        return CanonicalJson.Encode(SchemaCatalog.Normalize(type, TypedCodec.Write(value), [], null));
    }
    private static T Deserialize<T>(ReadOnlySpan<byte> utf8, bool publicBoundary)
    {
        var type = TypedCodec.Name<T>();
        if (publicBoundary && !PublicRoots.Contains(type)) throw new NotSupportedException("Not a public contract root.");
        StrictJson.Validate(utf8);
        var value = JsonNode.Parse(utf8) ?? throw new ContractFormatException("Null contract root.");
        return TypedCodec.Read<T>(SchemaCatalog.Normalize(type, value, [], null));
    }
}

internal sealed record Field(string Name, string Type);
internal sealed record Shape(string? Base, string[]? Values, Field[]? Fields, Dictionary<string, Field[]>? Cases, bool IsOpaque)
{
    internal static Shape Alias(string name) => new(name, null, null, null, false);
    internal static Shape Enum(params string[] values) => new(null, values, null, null, false);
    internal static Shape Record(params Field[] fields) => new(null, null, fields, null, false);
    internal static Shape Union(Dictionary<string, Field[]> cases) => new(null, null, null, cases, false);
    internal static Shape Opaque() => new(null, null, null, null, true);
}
internal sealed record CollectionRule(bool Sorted, string[] Keys, ValidationCode DuplicateCode);

internal static partial class SchemaCatalog
{
    internal static JsonNode Normalize(string type, JsonNode? value, List<PathPart> path, string? field)
    {
        if (value is null) throw new ContractFormatException("Null is not Option.None or Fact.Unknown.");
        if (type.StartsWith("Seq<", StringComparison.Ordinal))
        {
            if (value is not JsonArray input) throw new ContractFormatException("Expected array.");
            var inner = type[4..^1];
            var array = new JsonArray();
            for (var i = 0; i < input.Count; i++)
                array.Add(Normalize(inner, input[i], [.. path, new PathPart.IndexCase((uint)i)], null));
            if (field is not null)
            {
                if (!Collections.TryGetValue(field, out var order)) throw new InvalidOperationException("Missing C1-ORDER binding: " + field);
                ApplyOrder(array, inner, order, path);
            }
            return array;
        }
        if (type.StartsWith("Option<", StringComparison.Ordinal) || type.StartsWith("Fact<", StringComparison.Ordinal))
        {
            var option = type.StartsWith("Option<", StringComparison.Ordinal);
            var inner = type[(option ? 7 : 5)..^1];
            var obj = RequireObject(value);
            var kind = Tag(obj);
            var hasValue = kind == (option ? "Some" : "Known");
            if (!hasValue && (option ? kind != "None" : kind is not ("Unknown" or "NotApplicable")))
                throw new ContractFormatException("Unknown Option/Fact variant.");
            RequireFields(obj, hasValue ? [new Field("value", inner)] : [], true);
            var result = new JsonObject { ["kind"] = kind };
            if (hasValue) result["value"] = Normalize(inner, obj["value"], [.. path, new PathPart.FieldCase("value")], field);
            return result;
        }
        if (!Shapes.TryGetValue(type, out var shape)) return Scalar(type, value);
        if (shape.IsOpaque) throw new NotSupportedException(type + " is local, never serialized.");
        if (shape.Base is not null) return Normalize(shape.Base, value, path, field);
        if (shape.Values is not null)
        {
            var name = String(value);
            if (!shape.Values.Contains(name, StringComparer.Ordinal)) throw new ContractFormatException("Unknown enum tag.");
            return JsonValue.Create(name)!;
        }
        var record = RequireObject(value);
        var variant = shape.Cases is null ? null : Tag(record);
        Field[] fields;
        if (shape.Cases is not null)
        {
            if (!shape.Cases.TryGetValue(variant!, out fields!)) throw new ContractFormatException("Unknown union tag.");
        }
        else fields = shape.Fields!;
        RequireFields(record, fields, variant is not null);
        var output = new JsonObject();
        if (variant is not null) output["kind"] = variant;
        foreach (var member in fields)
        {
            var memberPath = variant is null ? type + "." + member.Name : type + "." + variant + "." + member.Name;
            output[member.Name] = Normalize(member.Type, record[member.Name], [.. path, new PathPart.FieldCase(member.Name)], memberPath);
        }
        return output;
    }

    private static JsonObject RequireObject(JsonNode value) => value as JsonObject ?? throw new ContractFormatException("Expected object.");
    private static string Tag(JsonObject obj) => obj["kind"] is { } tag ? String(tag) : throw new ContractFormatException("Missing kind.");
    private static void RequireFields(JsonObject obj, Field[] fields, bool union)
    {
        var expected = fields.Select(f => f.Name).ToHashSet(StringComparer.Ordinal);
        if (union) expected.Add("kind");
        if (obj.Count != expected.Count || obj.Any(p => !expected.Contains(p.Key))) throw new ContractFormatException("Unknown or missing contract field.");
    }
    private static string String(JsonNode value) => value is JsonValue scalar && scalar.TryGetValue<string>(out var text) ? text : throw new ContractFormatException("Expected JSON string.");
    private static JsonNode Scalar(string type, JsonNode value)
    {
        switch (type)
        {
            case "String": ScalarRules.Unicode(String(value)); break;
            case "IdText":
                try { ScalarRules.RequireId(String(value)); } catch (ArgumentException) { throw new ContractFormatException("Invalid ID text."); }
                break;
            case "Hex64":
                try { ScalarRules.RequireDigest(String(value)); } catch (ArgumentException) { throw new ContractFormatException("Invalid digest."); }
                break;
            case "Uuid":
                if (!Guid.TryParseExact(String(value), "D", out var uuid) || uuid == Guid.Empty) throw new ContractFormatException("Invalid UUID.");
                return JsonValue.Create(uuid.ToString("D", CultureInfo.InvariantCulture))!;
            case "Bytes":
                try { var bytes = Convert.FromBase64String(String(value)); if (Convert.ToBase64String(bytes) != String(value)) throw new FormatException(); }
                catch (FormatException) { throw new ContractFormatException("Noncanonical Base64."); }
                break;
            case "I64": case "U64":
                var text = String(value);
                if (!ScalarRules.Decimal(text, type == "I64") ||
                    (type == "I64" ? !long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _) : !ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
                    throw new ContractFormatException("Invalid 64-bit decimal string.");
                break;
            case "I32": case "U32":
                var raw = value.ToJsonString();
                if (!ScalarRules.Decimal(raw, type == "I32") ||
                    (type == "I32" ? !int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _) : !uint.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
                    throw new ContractFormatException("Invalid 32-bit integer token.");
                break;
            case "Bool":
                if (value is not JsonValue boolValue || !boolValue.TryGetValue<bool>(out _)) throw new ContractFormatException("Expected boolean.");
                break;
            default: throw new NotSupportedException("Unknown catalog type: " + type);
        }
        return value.DeepClone();
    }

    private static void ApplyOrder(JsonArray array, string itemType, CollectionRule rule, List<PathPart> path)
    {
        if (rule.Keys.Length == 0) return;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var items = array.Select((node, index) => (Node: node!, Index: index, Key: rule.Keys.Select(key => Key(itemType, node!, key)).ToArray())).ToArray();
        foreach (var item in items)
        {
            var identity = string.Join('\0', item.Key.Select(k => k.Numeric ? "n:" + k.Value : "s:" + k.Value));
            if (!seen.Add(identity)) throw new ContractValidationException(new ValidationIssue(rule.DuplicateCode, new Seq<PathPart>([.. path, new PathPart.IndexCase((uint)item.Index)]), Option<IdText>.None, Option<RuleRef>.None));
        }
        if (!rule.Sorted) return;
        Array.Sort(items, (a, b) =>
        {
            for (var i = 0; i < a.Key.Length; i++)
            {
                var result = a.Key[i].Numeric
                    ? BigInteger.Parse(a.Key[i].Value, CultureInfo.InvariantCulture).CompareTo(BigInteger.Parse(b.Key[i].Value, CultureInfo.InvariantCulture))
                    : Utf8Comparer.Instance.Compare(a.Key[i].Value, b.Key[i].Value);
                if (result != 0) return result;
            }
            return 0;
        });
        array.Clear();
        foreach (var item in items) array.Add(item.Node);
    }
    private static (bool Numeric, string Value) Key(string type, JsonNode node, string key)
    {
        if (key != "value")
            foreach (var segment in key.Split('.'))
            {
                var shape = Shapes[type];
                var fields = shape.Cases is null ? shape.Fields! : shape.Cases[Tag(node.AsObject())];
                type = fields.Single(f => f.Name == segment).Type;
                node = node[segment] ?? throw new ContractFormatException("Missing collection key.");
            }
        while (Shapes.TryGetValue(type, out var alias) && alias.Base is not null) type = alias.Base;
        var numeric = type is "I32" or "U32" or "I64" or "U64";
        var value = type is "I32" or "U32" ? node.ToJsonString() : String(node);
        return (numeric, value);
    }
}

internal sealed class Utf8Comparer : IComparer<string>
{
    internal static readonly Utf8Comparer Instance = new();
    public int Compare(string? x, string? y) => ScalarRules.Utf8.GetBytes(x!).AsSpan().SequenceCompareTo(ScalarRules.Utf8.GetBytes(y!));
}

internal static class CanonicalJson
{
    internal static byte[] Encode(JsonNode node)
    {
        var builder = new StringBuilder();
        Write(node, builder);
        return ScalarRules.Utf8.GetBytes(builder.ToString());
    }
    private static void Write(JsonNode? node, StringBuilder output)
    {
        switch (node)
        {
            case JsonObject obj:
                output.Append('{'); var first = true;
                foreach (var entry in obj.OrderBy(p => p.Key, Utf8Comparer.Instance))
                { if (!first) output.Append(','); first = false; Text(entry.Key, output); output.Append(':'); Write(entry.Value, output); }
                output.Append('}'); break;
            case JsonArray array:
                output.Append('['); for (var i = 0; i < array.Count; i++) { if (i != 0) output.Append(','); Write(array[i], output); } output.Append(']'); break;
            case JsonValue value when value.TryGetValue<string>(out var text): Text(text, output); break;
            case JsonValue value: output.Append(value.ToJsonString()); break;
            default: throw new ContractFormatException("Null canonical value.");
        }
    }
    private static void Text(string value, StringBuilder output)
    {
        ScalarRules.Unicode(value); output.Append('"');
        foreach (var c in value)
            if (c == '"') output.Append("\\\"");
            else if (c == '\\') output.Append("\\\\");
            else if (c < 32) output.Append("\\u00").Append(((int)c).ToString("x2", CultureInfo.InvariantCulture));
            else output.Append(c);
        output.Append('"');
    }
}

internal static class StrictJson
{
    internal static void Validate(ReadOnlySpan<byte> utf8)
    {
        // Reject invalid physical UTF-8 before JSON replacement can occur, with the same format error boundary.
        try { _ = ScalarRules.Utf8.GetCharCount(utf8); }
        catch (DecoderFallbackException) { throw new ContractFormatException("Invalid UTF-8."); }
        var reader = new Utf8JsonReader(utf8, new JsonReaderOptions { CommentHandling = JsonCommentHandling.Disallow, MaxDepth = 128 });
        var objects = new Stack<HashSet<string>>();
        while (reader.Read())
        {
            if (reader.TokenType is JsonTokenType.String or JsonTokenType.PropertyName) ValidateEscapes(reader.ValueSpan);
            if (reader.TokenType == JsonTokenType.StartObject) objects.Push(new(StringComparer.Ordinal));
            if (reader.TokenType == JsonTokenType.EndObject) objects.Pop();
            if (reader.TokenType == JsonTokenType.PropertyName && !objects.Peek().Add(reader.GetString()!)) throw new ContractFormatException("Duplicate object key.");
        }
    }
    private static void ValidateEscapes(ReadOnlySpan<byte> value)
    {
        for (var i = 0; i < value.Length; i++)
        {
            if (value[i] != '\\') continue;
            if (++i >= value.Length) throw new ContractFormatException("Truncated escape.");
            if (value[i] != 'u') continue;
            var scalar = Hex(value.Slice(i + 1, 4)); i += 4;
            if (scalar is >= 0xDC00 and <= 0xDFFF) throw new ContractFormatException("Unpaired low surrogate.");
            if (scalar is < 0xD800 or > 0xDBFF) continue;
            if (i + 6 >= value.Length || value[i + 1] != '\\' || value[i + 2] != 'u') throw new ContractFormatException("Unpaired high surrogate.");
            var low = Hex(value.Slice(i + 3, 4));
            if (low is < 0xDC00 or > 0xDFFF) throw new ContractFormatException("Unpaired high surrogate.");
            i += 6;
        }
    }
    private static int Hex(ReadOnlySpan<byte> value) => int.Parse(Encoding.ASCII.GetString(value), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
}

internal static partial class TypedCodec
{
    private static JsonNode Write_Bool(bool v) => JsonValue.Create(v)!;
    private static bool Read_Bool(JsonNode n) => n.GetValue<bool>();
    private static JsonNode Write_String(string v) { ArgumentNullException.ThrowIfNull(v); return JsonValue.Create(v)!; }
    private static string Read_String(JsonNode n) => n.GetValue<string>();
    private static JsonNode Write_I32(int v) => JsonValue.Create(v)!;
    private static int Read_I32(JsonNode n) => n.GetValue<int>();
    private static JsonNode Write_U32(uint v) => JsonValue.Create(v)!;
    private static uint Read_U32(JsonNode n) => n.GetValue<uint>();
    private static JsonNode Write_I64(long v) => JsonValue.Create(v.ToString(CultureInfo.InvariantCulture))!;
    private static long Read_I64(JsonNode n) => long.Parse(n.GetValue<string>(), CultureInfo.InvariantCulture);
    private static JsonNode Write_U64(ulong v) => JsonValue.Create(v.ToString(CultureInfo.InvariantCulture))!;
    private static ulong Read_U64(JsonNode n) => ulong.Parse(n.GetValue<string>(), CultureInfo.InvariantCulture);
    private static JsonNode Write_IdText(IdText v) => Write_String(v.Value);
    private static IdText Read_IdText(JsonNode n) => new(n.GetValue<string>());
    private static JsonNode Write_Uuid(Guid v) => Write_String(v.ToString("D", CultureInfo.InvariantCulture));
    private static Guid Read_Uuid(JsonNode n) => Guid.ParseExact(n.GetValue<string>(), "D");
    private static JsonNode Write_Hex64(string v) => Write_String(v);
    private static string Read_Hex64(JsonNode n) => Read_String(n);
    private static JsonNode Write_Bytes(Bytes v) => Write_String(Convert.ToBase64String(v.ToArray()));
    private static Bytes Read_Bytes(JsonNode n) => new(Convert.FromBase64String(n.GetValue<string>()));
}
