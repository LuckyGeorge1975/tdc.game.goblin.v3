using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Xunit;

namespace Goblin.Contracts.Tests;

public sealed class ContractBindingTests
{
    [Fact]
    public void ToolDestructionPreservesItsOwnEventTagAndComponentId()
    {
        GameEvent effect = new GameEvent.ToolDestroyedCase(new("effect:1"), new("forge"), new("tool-0"),
            new EffectCause.DirectAttackCase(new("attack:1")));
        var bytes = ContractJson.SerializeHost(effect);
        Assert.Contains("\"kind\":\"ToolDestroyed\"", Encoding.UTF8.GetString(bytes));
        Assert.Equal(effect, ContractJson.DeserializeHost<GameEvent>(bytes));
    }

    [Theory]
    [InlineData(9007199254740993UL)]
    [InlineData(ulong.MaxValue)]
    public void LargeCountersRoundTripAsStrings(ulong value)
    {
        var cursor = new Cursor(new EpochId(Guid.Parse("00000000-0000-4000-8000-000000000001")), value);
        var bytes = ContractJson.SerializePublic(cursor);
        Assert.Contains("\"position\":\"" + value.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\"", Encoding.UTF8.GetString(bytes));
        Assert.Equal(cursor, ContractJson.DeserializePublic<Cursor>(bytes));
    }

    [Theory]
    [InlineData("9007199254740993")]
    [InlineData("\"18446744073709551616\"")]
    [InlineData("\"01\"")]
    [InlineData("\"-0\"")]
    [InlineData("\"+1\"")]
    [InlineData("\"1e3\"")]
    public void CounterCodecRejectsLossyOrNoncanonicalForms(string raw) =>
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<ulong>(Encoding.UTF8.GetBytes(raw)));

    [Theory]
    [InlineData("{\"q\":1.0,\"r\":0}")]
    [InlineData("{\"q\":1e0,\"r\":0}")]
    [InlineData("{\"q\":-0,\"r\":0}")]
    [InlineData("{\"q\":2147483648,\"r\":0}")]
    public void AxialCoordinatesRequireExactIntegerTokens(string json) =>
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<Hex>(Encoding.UTF8.GetBytes(json)));

    [Fact]
    public void UnionDiscriminatorCanFollowPayloadAndOrderedPathsArePreserved()
    {
        const string input = "{\"path\":[{\"r\":1,\"q\":2},{\"q\":0,\"r\":0}],\"unitId\":\"tank-a\",\"kind\":\"Move\"}";
        var move = Assert.IsType<Command.MoveCase>(ContractJson.DeserializeHost<Command>(Encoding.UTF8.GetBytes(input)));
        Assert.Equal(new Hex(2, 1), move.Path[0]);
        var canonical = Encoding.UTF8.GetString(ContractJson.SerializeHost<Command>(move));
        Assert.Equal("{\"kind\":\"Move\",\"path\":[{\"q\":2,\"r\":1},{\"q\":0,\"r\":0}],\"unitId\":\"tank-a\"}", canonical);
        Assert.NotEqual(canonical, Encoding.UTF8.GetString(ContractJson.SerializeHost<Command>(move with { Path = new(move.Path.Reverse()) })));
    }

    [Theory]
    [InlineData("{\"kind\":\"FutureCommand\"}")]
    [InlineData("{\"kind\":\"EndPhase\",\"extra\":true}")]
    [InlineData("{\"kind\":\"EndPhase\",\"kind\":\"EndPhase\"}")]
    [InlineData("{\"kind\":\"EndPhase\",\"k\\u0069nd\":\"EndPhase\"}")]
    [InlineData("{\"kind\":\"Move\",\"unitId\":\"u\"}")]
    [InlineData("null")]
    public void ClosedMessagesRejectUnknownMissingDuplicateOrNullData(string json) =>
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<Command>(Encoding.UTF8.GetBytes(json)));

    [Fact]
    public void OrdinaryRecordKindIsAnEnumNotAUnionDiscriminator()
    {
        var input = Encoding.UTF8.GetBytes("{\"kind\":\"Tracked\",\"cost\":{\"value\":2,\"kind\":\"Cost\"}}");
        var entry = ContractJson.DeserializeHost<MovementCostEntry>(input);
        Assert.Equal(MovementKind.Tracked, entry.Kind);
        Assert.Equal(2U, Assert.IsType<EntryCost.CostCase>(entry.Cost).Value);
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<MovementKind>(Encoding.UTF8.GetBytes("0")));
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<MovementKind>(Encoding.UTF8.GetBytes("\"tracked\"")));
    }

    [Fact]
    public void ListsAndBytesRetainOwnershipAfterInputOrReturnedCopiesChange()
    {
        var path = new[] { new Hex(1, 0), new Hex(2, 0) };
        Command command = new Command.MoveCase(new UnitId("u"), new Seq<Hex>(path));
        var before = ContractJson.SerializeHost(command);
        path[0] = new Hex(99, 99);
        var returned = Assert.IsType<Command.MoveCase>(command).Path.ToArray();
        returned[0] = new Hex(-99, -99);
        Assert.Equal(before, ContractJson.SerializeHost(command));
        var raw = new byte[] { 1, 2, 3 };
        var bytes = new Bytes(raw);
        raw[0] = 9; bytes.ToArray()[1] = 9;
        Assert.Equal(new byte[] { 1, 2, 3 }, bytes.ToArray());
        Assert.Equal(bytes, ContractJson.DeserializeHost<Bytes>(ContractJson.SerializeHost(bytes)));
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<Bytes>(Encoding.UTF8.GetBytes("\"AQ ID\"")));
    }

    [Fact]
    public void SortedCoordinatesUseNumericTupleKeysAndDuplicatesReportTheOriginalElementPath()
    {
        AreaResult a = new AreaResult.LineOfSightCase(new UnitId("u"), new Hex(0, 0), new Seq<Hex>([new(10, 0), new(-2, 0), new(0, -1)]));
        AreaResult b = new AreaResult.LineOfSightCase(new UnitId("u"), new Hex(0, 0), new Seq<Hex>([new(0, -1), new(-2, 0), new(10, 0)]));
        Assert.Equal(ContractJson.SerializeHost(a), ContractJson.SerializeHost(b));
        var decoded = Assert.IsType<AreaResult.LineOfSightCase>(ContractJson.DeserializeHost<AreaResult>(ContractJson.SerializeHost(a)));
        Assert.Equal(new Hex(0, -1), decoded.Cells[0]);
        Assert.Equal(new Hex(-2, 0), decoded.Cells[1]);
        var bad = a is AreaResult.LineOfSightCase sight ? sight with { Cells = new Seq<Hex>([new(2, 0), new(2, 0)]) } : throw new InvalidOperationException();
        var exception = Assert.Throws<ContractValidationException>(() => ContractJson.SerializeHost<AreaResult>(bad));
        Assert.Equal(ValidationCode.InvalidMap, exception.Issue.Code);
        Assert.Equal("cells", Assert.IsType<PathPart.FieldCase>(exception.Issue.Path[0]).Name);
        Assert.Equal(1U, Assert.IsType<PathPart.IndexCase>(exception.Issue.Path[1]).Value);
    }

    [Fact]
    public void SortedEnumsAndFactWrappedListsUseTheirDeclaredFieldOrder()
    {
        var cap1 = Capabilities(new([KnownHostFeature.Threads, KnownHostFeature.CooperativeSteps]));
        var cap2 = Capabilities(new([KnownHostFeature.CooperativeSteps, KnownHostFeature.Threads]));
        Assert.Equal(ContractJson.SerializeHost(cap1), ContractJson.SerializeHost(cap2));
        var duplicate = cap1 with { Features = new([KnownHostFeature.Threads, KnownHostFeature.Threads]) };
        Assert.Throws<ContractValidationException>(() => ContractJson.SerializeHost(duplicate));
        var view = EmptyUnit() with { MovementUse = new Fact<Seq<MovementUse>>.KnownCase(new([
            new(MovementStage.Movement, new(new("a"), 1), 0, 0), new(MovementStage.Gev, new(new("a"), 1), 0, 0)])) };
        var normalized = ContractJson.DeserializeHost<UnitView>(ContractJson.SerializeHost(view));
        var values = Assert.IsType<Fact<Seq<MovementUse>>.KnownCase>(normalized.MovementUse).Value;
        Assert.Equal(MovementStage.Gev, values[0].Stage); // UTF-8 tag order, not enum ordinal
    }

    [Fact]
    public void OrderedSlotsKeepPriorityAndRejectDuplicateSlotIdentifiers()
    {
        var rule = new RuleRef(new RuleId("destroy"), new VersionId("v1"));
        ComponentDefinition Slot(string id) => new ComponentDefinition.ToolCase(new ToolSlot(new ComponentId(id), rule, 1));
        var definition = new SystemDefinition(new SystemTypeId("s"), 10, new([Slot("z"), Slot("a")]), new MovementBudget.NoMoveCase(), rule);
        var reversed = definition with { Components = new(definition.Components.Reverse()) };
        Assert.NotEqual(Encoding.UTF8.GetString(ContractJson.SerializeHost(definition)), Encoding.UTF8.GetString(ContractJson.SerializeHost(reversed)));
        var duplicate = definition with { Components = new([Slot("z"), Slot("z")]) };
        Assert.Equal(ValidationCode.DuplicateId, Assert.Throws<ContractValidationException>(() => ContractJson.SerializeHost(duplicate)).Issue.Code);
    }

    [Fact]
    public void CanonicalEscapesAndUtf8KeyOrderMatchTheIndependentBaselineVector()
    {
        const string text = "a\"b\\c\u0001\u001f\u007fé\u2028😀";
        var actual = ContractJson.SerializeHost(text);
        Assert.Equal(Convert.FromHexString("22615c22625c5c635c75303030315c75303031667fc3a9e280a8f09f988022"), actual);
        var obj = new JsonObject { ["😀"] = "b", ["\uffee"] = "a" };
        Assert.StartsWith("{\"\uffee\":", Encoding.UTF8.GetString(CanonicalJson.Encode(obj)));
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<string>(Encoding.UTF8.GetBytes("\"\\ud800\"")));
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<string>(Encoding.UTF8.GetBytes("\"\\udc00\"")));
        Assert.Equal("😀", ContractJson.DeserializeHost<string>(Encoding.UTF8.GetBytes("\"\\ud83d\\ude00\"")));
    }

    [Fact]
    public void InvalidPhysicalUtf8IsAFormatErrorAndEscapedBackslashesDoNotCreateFakeSurrogates()
    {
        Assert.Throws<ContractFormatException>(() => ContractJson.DeserializeHost<string>(new byte[] { 34, 0xC0, 0xAF, 34 }));
        Assert.Equal("\\ud800", ContractJson.DeserializeHost<string>(Encoding.UTF8.GetBytes("\"\\\\ud800\"")));
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<Guid>(Encoding.UTF8.GetBytes("\"00000000-0000-0000-0000-000000000000\"")));
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<Option<uint>>(Encoding.UTF8.GetBytes("{\"kind\":\"Some\",\"value\":null}")));
        Assert.ThrowsAny<JsonException>(() => ContractJson.DeserializeHost<Fact<uint>>(Encoding.UTF8.GetBytes("{\"kind\":\"Unknown\",\"value\":0}")));
    }

    [Fact]
    public void PublicBoundaryCannotEncodeRngHostDataOrLocalHandles()
    {
        var rng = new RngStart(new("pcg32-xsh-rr-setseq-v1"), new("pcg32-seed-stream-v1"), new("u32-reject4-mod6-plus1-v1"), 1, 2);
        Assert.Throws<NotSupportedException>(() => ContractJson.SerializePublic(rng));
        Assert.Throws<NotSupportedException>(() => ContractJson.DeserializePublic<RngStart>(ContractJson.SerializeHost(rng)));
        var local = new StartResult.CreatedCase(new TestState(), Seq<GameEvent>.Empty);
        Assert.Throws<NotSupportedException>(() => ContractJson.SerializeHost<StartResult>(local));
        Assert.Throws<NotSupportedException>(() => ContractJson.SerializeHost<AreaQueryResult>(new AreaQueryResult.Rejected(new(RuleFailureCode.MatchEnded, Option<RuleRef>.None, new FailureDetails.NoneCase()))));
        Assert.Equal(rng, ContractJson.DeserializeHost<RngStart>(ContractJson.SerializeHost(rng)));
    }

    [Fact]
    public void UnknownVersionIsPreservedForAdmissionRatherThanSilentlyMappedToTheCurrentOne()
    {
        var request = new JoinRequest(new(Guid.Parse("00000000-0000-4000-8000-000000000001")), new("a"), new("goblin.contracts.future"), new JoinMode.ReadOnlyCase());
        Assert.Equal(request.ContractVersion, ContractJson.DeserializePublic<JoinRequest>(ContractJson.SerializePublic(request)).ContractVersion);
        Assert.Throws<ArgumentException>(() => new UnitId("bad id"));
        Assert.Throws<ArgumentException>(() => new Digest(new string('F', 64)));
        Assert.NotEqual(typeof(UnitId), typeof(SeatId));
        Assert.NotEqual(typeof(EpochId), typeof(RuntimeEpochId));
    }

    [Fact]
    public void AllApprovedExamplesRoundTripThroughTheirTypedBinding()
    {
        var count = 0;
        foreach (var resource in typeof(ContractBindingTests).Assembly.GetManifestResourceNames().Where(n => n.Contains(".Fixtures.", StringComparison.Ordinal)))
        {
            using var stream = typeof(ContractBindingTests).Assembly.GetManifestResourceStream(resource)!;
            using var buffer = new MemoryStream(); stream.CopyTo(buffer); var bytes = buffer.ToArray();
            var type = resource.Split('.')[^2].Split('-')[1];
            byte[] Roundtrip<T>() => ContractJson.SerializeHost(ContractJson.DeserializeHost<T>(bytes));
            var canonical = type switch
            {
                "Command" => Roundtrip<Command>(), "GoalDefinition" => Roundtrip<GoalDefinition>(),
                "TriggerCondition" => Roundtrip<TriggerCondition>(), "TriggerAction" => Roundtrip<TriggerAction>(),
                "EngineeringJob" => Roundtrip<EngineeringJob>(), "AiPhaseBudgetSave" => Roundtrip<AiPhaseBudgetSave>(),
                "RuntimeClockSave" => Roundtrip<RuntimeClockSave>(), "UnitCondition" => Roundtrip<UnitCondition>(),
                "AreaRequest" => Roundtrip<AreaRequest>(), "AreaResult" => Roundtrip<AreaResult>(),
                "CommandEnvelope" => Roundtrip<CommandEnvelope>(), "QueryEnvelope" => Roundtrip<QueryEnvelope>(),
                "StreamItem" => Roundtrip<StreamItem>(), "HostRestoreResult" => Roundtrip<HostRestoreResult>(),
                _ => throw new InvalidOperationException(resource)
            };
            using var actual = JsonDocument.Parse(canonical);
            using var expected = JsonDocument.Parse(bytes);
            Assert.True(JsonElement.DeepEquals(expected.RootElement, actual.RootElement), resource);
            count++;
        }
        Assert.Equal(16, count);
    }

    [Fact]
    public void CompiledFieldsEnumsAndAllNinetyFourCollectionBindingsMatchTheApprovedCatalog()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "docs", "contracts.md"))) directory = directory.Parent;
        Assert.NotNull(directory);
        var text = File.ReadAllText(Path.Combine(directory.FullName, "docs", "contracts.md"));
        var assembly = typeof(Command).Assembly;
        Type Resolve(string name) => name switch
        {
            "Bool" => typeof(bool), "String" or "Hex64" => typeof(string), "I32" => typeof(int), "U32" => typeof(uint),
            "I64" => typeof(long), "U64" => typeof(ulong), "Uuid" => typeof(Guid),
            _ when name.Contains('<') => assembly.GetType("Goblin.Contracts." + name[..name.IndexOf('<')] + "`1", true)!.MakeGenericType(Resolve(name[(name.IndexOf('<') + 1)..^1])),
            _ => assembly.GetType("Goblin.Contracts." + name, true)!
        };
        void CheckFields(Type type, JsonElement fields)
        { foreach (var field in fields.EnumerateObject()) Assert.Equal(Resolve(field.Value.GetString()!), type.GetProperty(char.ToUpperInvariant(field.Name[0]) + field.Name[1..])!.PropertyType); }
        foreach (Match block in Regex.Matches(text, "<!-- C1-SCHEMA:[^>]+-->\\n```json\\n(.*?)\\n```", RegexOptions.Singleline))
        {
            using var document = JsonDocument.Parse(block.Groups[1].Value);
            var group = document.RootElement.EnumerateObject().Single();
            if (group.Name == "records") foreach (var entry in group.Value.EnumerateObject()) CheckFields(Resolve(entry.Name), entry.Value);
            if (group.Name == "enums") foreach (var entry in group.Value.EnumerateObject()) Assert.Equal(entry.Value.EnumerateArray().Select(v => v.GetString()), Enum.GetNames(Resolve(entry.Name)));
            if (group.Name == "unions") foreach (var entry in group.Value.EnumerateObject().Where(e => e.Name != "Fact"))
                foreach (var variant in entry.Value.EnumerateObject()) CheckFields(Resolve(entry.Name).GetNestedType(variant.Name + "Case")!, variant.Value);
        }
        var fields = Regex.Matches(text, "(?m)^\\| ([A-Za-z0-9_.]+) \\| (?:Ordered|Sorted\\([^|]+\\)) \\|").Select(m => m.Groups[1].Value).ToArray();
        Assert.Equal(94, fields.Length);
        Assert.Equal(fields.Order(StringComparer.Ordinal), SchemaCatalog.Collections.Keys.Order(StringComparer.Ordinal));
        foreach (var field in fields)
        {
            var parts = field.Split('.'); var type = Resolve(parts[0]); var property = parts.Length == 3 ? type.GetNestedType(parts[1] + "Case")!.GetProperty(char.ToUpperInvariant(parts[2][0]) + parts[2][1..])! : type.GetProperty(char.ToUpperInvariant(parts[1][0]) + parts[1][1..])!;
            type = property.PropertyType;
            while (type.IsGenericType && type.GetGenericTypeDefinition() != typeof(Seq<>)) type = type.GetGenericArguments()[0];
            Assert.True(type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Seq<>), field);
        }
    }

    private static HostCapabilities Capabilities(Seq<KnownHostFeature> features) => new(new("test"), RuleBasedClass.Medium, features, Seq<IdText>.Empty, Seq<VersionId>.Empty, false);
    private static UnitView EmptyUnit() => new(new("u"), new Fact<UnitTypeId>.UnknownCase(), new Fact<SeatId>.UnknownCase(), new Fact<UnitLocation>.UnknownCase(), new Fact<UnitCondition>.UnknownCase(), new Fact<Seq<WeaponUse>>.UnknownCase(), new Fact<TransportTiming>.UnknownCase(), new Fact<uint>.UnknownCase(), new Fact<UnitActivity>.UnknownCase(), new Fact<Seq<MovementUse>>.UnknownCase(), new Fact<EngineeringUse>.UnknownCase(), new Fact<UnitStatsView>.UnknownCase(), new Fact<CarrierUse>.UnknownCase());
    private sealed class TestState : MatchState;
}
