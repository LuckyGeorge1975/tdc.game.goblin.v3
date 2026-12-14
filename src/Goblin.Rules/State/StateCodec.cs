using System.Buffers;
using System.Security.Cryptography;
using System.Text.Json;
using Goblin.Contracts;
using Goblin.Rules.Validation;

namespace Goblin.Rules.State;

internal abstract record StateLoad
{
    private protected StateLoad() { }
    internal sealed record Ready(RulesState State) : StateLoad;
    internal sealed record Invalid(Seq<ValidationIssue> Issues) : StateLoad;
}

/// <summary>Internal closed private schema; not an executable-engine registry or complete IRulesEngine adapter.</summary>
internal sealed class StateCodec(StartRulesBinding binding)
{
    internal HostStateImage Serialize(RulesState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (new StartSnapshotValidator(binding).Validate(state.Start).Count != 0) throw new ArgumentException("Unbound start.", nameof(state));
        StateIntegrity.Ensure(new RulesState(binding, state.Start, state.Version, state.Data));
        var bytes = Write(state);
        return new(state.Start.Versions.Engine, state.Start.Versions.Rules, state.Version, new Bytes(bytes), Hash(bytes));
    }
    internal StateLoad Deserialize(HostStateImage image, StartSnapshot start)
    {
        ArgumentNullException.ThrowIfNull(image); ArgumentNullException.ThrowIfNull(start);
        var issues = new StartSnapshotValidator(binding).Validate(start);
        if (issues.Count != 0) return new StateLoad.Invalid(issues);
        if (image.EngineVersion != binding.Versions.Engine) return Error(ValidationCode.UnsupportedEngineVersion, "engineVersion");
        if (image.RulesVersion != binding.Versions.Rules) return Error(ValidationCode.UnsupportedRulesVersion, "rulesVersion");
        try
        {
            var bytes = image.CanonicalState.ToArray(); using var doc = JsonDocument.Parse(bytes);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count(p => p.Name == "format") != 1) throw new InvalidStateException("format");
            if (Read<VersionId>(root, "format") != new VersionId("goblin.rules-state.v1")) return Error(ValidationCode.UnsupportedSchemaVersion, "canonicalState");
            Object(root, "data", "engineVersion", "format", "rulesVersion", "startDigest", "stateVersion");
            if (Read<VersionId>(root, "engineVersion") != image.EngineVersion || Read<VersionId>(root, "rulesVersion") != image.RulesVersion ||
                Read<ulong>(root, "stateVersion") != image.StateVersion || Read<Digest>(root, "startDigest") != start.Digest)
                return Error(ValidationCode.InvalidValue, "canonicalState");
            if (Hash(bytes) != image.StateHash) return Error(ValidationCode.DigestMismatch, "stateHash");
            var state = new RulesState(binding, start, image.StateVersion, ReadData(root.GetProperty("data")));
            StateIntegrity.Ensure(state);
            // Typed fragments are decoded by the existing strict codec; every private object has exact keys.
            // Re-encoding checks canonical spelling, private Sorted arrays, whitespace and duplicate fields.
            if (!bytes.AsSpan().SequenceEqual(Write(state))) return Error(ValidationCode.InvalidValue, "canonicalState");
            return new StateLoad.Ready(state); // no begin, trigger execution, events, RNG draw or host publication
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidStateException or ContractValidationException)
        { return Error(ValidationCode.InvalidValue, "canonicalState"); }
    }
    private static StateLoad.Invalid Error(ValidationCode code, string path) => new(new Seq<ValidationIssue>([
        new(code,new Seq<PathPart>([new PathPart.FieldCase(path)]),Option<IdText>.None,Option<RuleRef>.None)]));

    internal static Digest Hash(ReadOnlySpan<byte> bytes)
    {
        ReadOnlySpan<byte> prefix = "goblin.state.v1\n"u8; var input = new byte[prefix.Length + bytes.Length];
        prefix.CopyTo(input); bytes.CopyTo(input.AsSpan(prefix.Length)); return new(Convert.ToHexStringLower(SHA256.HashData(input)));
    }
    // This writes only the closed Rules-private objects. Contract values remain the existing canonical fragments.
    // All private property names are fixed ASCII and deliberately in canonical key order.
    private static byte[] Write(RulesState state)
    {
        var buffer = new ArrayBufferWriter<byte>(); using var w = new Utf8JsonWriter(buffer);
        w.WriteStartObject(); w.WritePropertyName("data"); WriteData(w, state.Data);
        Field(w, "engineVersion", state.Start.Versions.Engine); Field(w, "format", new VersionId("goblin.rules-state.v1"));
        Field(w, "rulesVersion", state.Start.Versions.Rules); Field(w, "startDigest", state.Start.Digest); Field(w, "stateVersion", state.Version);
        w.WriteEndObject(); w.Flush(); return buffer.WrittenSpan.ToArray();
    }
    private static void Field<T>(Utf8JsonWriter w, string name, T value)
    { w.WritePropertyName(name); w.WriteRawValue(ContractJson.SerializeHost(value), skipInputValidation: false); }
    private static void Array<T>(Utf8JsonWriter w, string name, IEnumerable<T> items, Action<Utf8JsonWriter, T> write)
    { w.WritePropertyName(name); w.WriteStartArray(); foreach (var item in items) write(w, item); w.WriteEndArray(); }
    private static void WriteData(Utf8JsonWriter w, StateData d)
    {
        w.WriteStartObject();
        Array(w, "activations", d.Activations.OrderBy(a => a.SeatId.Value, StringComparer.Ordinal), (x, a) => { x.WriteStartObject(); Field(x, "number", a.Number); Field(x, "seatId", a.SeatId); x.WriteEndObject(); });
        Field(w, "boundaryComplete", d.BoundaryComplete);
        Field(w, "cells", new Seq<TerrainCell>(d.Cells.OrderBy(c => c.Hex.R).ThenBy(c => c.Hex.Q))); Field(w, "completedRounds", d.CompletedRounds);
        w.WritePropertyName("counters"); w.WriteStartObject(); Field(w, "attack", d.Counters.Attack); Field(w, "effect", d.Counters.Effect); Field(w, "logicalRolls", d.Counters.LogicalRolls);
        Field(w, "rawDraws", d.Counters.RawDraws); Field(w, "ruin", d.Counters.Ruin); Field(w, "wreck", d.Counters.Wreck); w.WriteEndObject();
        Array(w, "emergencyStacks", d.EmergencyStacks.OrderBy(s => s.Hex.R).ThenBy(s => s.Hex.Q), (x, s) => { x.WriteStartObject(); Field(x, "carrierId", s.CarrierId); Field(x, "hex", s.Hex); Field(x, "members", new Seq<UnitId>(s.Members.OrderBy(i => i.Value, StringComparer.Ordinal))); x.WriteEndObject(); });
        Field(w, "limit", d.Limit); Field(w, "rng", d.Rng);
        Array(w, "ruins", d.Ruins.OrderBy(r => r.Id.Value, StringComparer.Ordinal), (x, r) => WriteRemnant(x, r.Id, r.Hex, r.SourceType, r.SourceUnitId));
        Field(w, "streamId", d.StreamId);
        Array(w, "triggers", d.Triggers, (x, t) => { x.WriteStartObject(); Field(x, "fired", t.Fired); Field(x, "id", t.Id); x.WriteEndObject(); });
        Field(w, "turn", d.Turn);
        Array(w, "units", d.Units.OrderBy(u => u.Id.Value, StringComparer.Ordinal), WriteUnit);
        Array(w, "waves", d.Waves, (x, v) => { x.WriteStartObject(); Field(x, "attempts", v.Attempts); Field(x, "id", v.Id); Field(x, "nextAttempt", v.NextAttempt); Field(x, "released", v.Released); Field(x, "status", v.Status); x.WriteEndObject(); });
        Array(w, "wrecks", d.Wrecks.OrderBy(r => r.Id.Value, StringComparer.Ordinal), (x, r) => WriteRemnant(x, r.Id, r.Hex, r.SourceType, r.SourceUnitId)); w.WriteEndObject();
    }
    private static void WriteRemnant<T>(Utf8JsonWriter w, T id, Hex hex, UnitTypeId type, UnitId unit)
    { w.WriteStartObject(); Field(w, "hex", hex); Field(w, "id", id); Field(w, "sourceType", type); Field(w, "sourceUnitId", unit); w.WriteEndObject(); }
    private static void WriteUnit(Utf8JsonWriter w, RuleUnit u)
    {
        w.WriteStartObject(); Field(w, "carrierUse", u.CarrierUse); Field(w, "condition", u.Condition); Field(w, "engineeringUse", u.EngineeringUse); Field(w, "id", u.Id);
        Field(w, "location", u.Location); Field(w, "material", u.Material); Field(w, "movementUse", new Seq<MovementUse>(u.MovementUse.OrderBy(m => m.Stage.ToString(), StringComparer.Ordinal)));
        Field(w, "owner", u.Owner); Field(w, "transportTiming", u.TransportTiming); Field(w, "typeId", u.TypeId); Field(w, "weaponUse", new Seq<WeaponUse>(u.WeaponUse.OrderBy(a => a.AbilityId.Value, StringComparer.Ordinal))); w.WriteEndObject();
    }
    private static JsonElement Object(JsonElement e, params string[] fields)
    {
        if (e.ValueKind != JsonValueKind.Object) throw new InvalidStateException("object");
        var names = e.EnumerateObject().Select(p => p.Name).ToArray();
        if (names.Length != fields.Length || names.Distinct(StringComparer.Ordinal).Count() != fields.Length || !names.ToHashSet(StringComparer.Ordinal).SetEquals(fields)) throw new InvalidStateException("fields");
        return e;
    }
    private static T Read<T>(JsonElement e, string name) => ContractJson.DeserializeHost<T>(System.Text.Encoding.UTF8.GetBytes(e.GetProperty(name).GetRawText()));
    private static Seq<T> Array<T>(JsonElement e, string name, Func<JsonElement, T> read)
    {
        var array = e.GetProperty(name);
        if (array.ValueKind != JsonValueKind.Array) throw new InvalidStateException(name);
        return new(array.EnumerateArray().Select(read));
    }
    private static StateData ReadData(JsonElement input)
    {
        var e = Object(input, "activations", "boundaryComplete", "cells", "completedRounds", "counters", "emergencyStacks", "limit", "rng", "ruins", "streamId", "triggers", "turn", "units", "waves", "wrecks");
        var activations = Array(e, "activations", a => { Object(a, "number", "seatId"); return new SeatActivation(Read<SeatId>(a, "seatId"), Read<ulong>(a, "number")); });
        var c = Object(e.GetProperty("counters"), "attack", "effect", "logicalRolls", "rawDraws", "ruin", "wreck");
        var counters = new StateCounters(Read<ulong>(c, "attack"), Read<ulong>(c, "effect"), Read<ulong>(c, "wreck"), Read<ulong>(c, "ruin"), Read<ulong>(c, "rawDraws"), Read<ulong>(c, "logicalRolls"));
        var stacks = Array(e, "emergencyStacks", s => { Object(s, "carrierId", "hex", "members"); return new EmergencyStack(Read<Hex>(s, "hex"), Read<UnitId>(s, "carrierId"), Read<Seq<UnitId>>(s, "members")); });
        var triggers = Array(e, "triggers", t => { Object(t, "fired", "id"); return new TriggerMark(Read<TriggerId>(t, "id"), Read<bool>(t, "fired")); });
        var units = Array(e, "units", ReadUnit);
        var waves = Array(e, "waves", v => { Object(v, "attempts", "id", "nextAttempt", "released", "status"); return new RuleWave(Read<WaveId>(v, "id"), Read<WaveStatus>(v, "status"), Read<bool>(v, "released"), Read<uint>(v, "attempts"), Read<Option<ActivationRef>>(v, "nextAttempt")); });
        var wrecks = Array(e, "wrecks", r => { Object(r, "hex", "id", "sourceType", "sourceUnitId"); return new RuleWreck(Read<WreckId>(r, "id"), Read<Hex>(r, "hex"), Read<UnitId>(r, "sourceUnitId"), Read<UnitTypeId>(r, "sourceType")); });
        var ruins = Array(e, "ruins", r => { Object(r, "hex", "id", "sourceType", "sourceUnitId"); return new RuleRuin(Read<RuinId>(r, "id"), Read<Hex>(r, "hex"), Read<UnitId>(r, "sourceUnitId"), Read<UnitTypeId>(r, "sourceType")); });
        return new(Read<TurnState>(e, "turn"), activations, Read<Seq<TerrainCell>>(e, "cells"), units, waves, triggers, Read<Option<MissionTurnLimit>>(e, "limit"), Read<ulong>(e, "completedRounds"), wrecks, ruins, stacks, Read<RngState>(e, "rng"), Read<ulong>(e, "streamId"), counters, Read<bool>(e, "boundaryComplete"));
    }
    private static RuleUnit ReadUnit(JsonElement e)
    {
        Object(e, "carrierUse", "condition", "engineeringUse", "id", "location", "material", "movementUse", "owner", "transportTiming", "typeId", "weaponUse");
        return new(Read<UnitId>(e, "id"), Read<UnitTypeId>(e, "typeId"), Read<SeatId>(e, "owner"), Read<UnitLocation>(e, "location"), Read<UnitCondition>(e, "condition"), Read<Seq<WeaponUse>>(e, "weaponUse"),
            Read<TransportTiming>(e, "transportTiming"), Read<uint>(e, "material"), Read<Seq<MovementUse>>(e, "movementUse"), Read<EngineeringUse>(e, "engineeringUse"), Read<CarrierUse>(e, "carrierUse"));
    }
}
