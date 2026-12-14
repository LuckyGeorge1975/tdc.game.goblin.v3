using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Goblin.Contracts;
using Goblin.Rules.Randomness;
using Goblin.Rules.State;
using Goblin.Rules.Tests.Validation;
using Xunit;

namespace Goblin.Rules.Tests.State;

public sealed class StateTests
{
    private static RuleUnit Unit(RulesState s, int type) => s.Data.Units.Single(u => u.TypeId == StartFixture.Type(type));
    private static RulesState Change(RulesState s, RuleUnit unit) => s.With(s.Data with { Units = new(s.Data.Units.Select(u => u.Id == unit.Id ? unit : u)) });
    private static RulesState Load(RulesState s, HostStateImage image) => Assert.IsType<StateLoad.Ready>(StateFixture.Codec(s).Deserialize(image, s.Start)).State;
    private static Digest Hash(byte[] bytes) => new(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes("goblin.state.v1\n").Concat(bytes).ToArray())));
    private static HostStateImage Mutate(HostStateImage image, Action<JsonObject> mutate)
    {
        var node = JsonNode.Parse(image.CanonicalState.ToArray())!.AsObject(); mutate(node);
        var bytes = Encoding.UTF8.GetBytes(node.ToJsonString()); return image with { CanonicalState = new Bytes(bytes), StateHash = Hash(bytes) };
    }
    private static void Invalid(RulesState s, HostStateImage image, ValidationCode code = ValidationCode.InvalidValue, string path = "canonicalState")
    {
        var result = Assert.IsType<StateLoad.Invalid>(StateFixture.Codec(s).Deserialize(image, s.Start));
        Assert.Contains(result.Issues, i => i.Code == code && StartSnapshotTests.PathOf(i) == path);
    }
    private static JsonObject Data(JsonObject root) => root["data"]!.AsObject();
    private static JsonObject JsonUnit(JsonObject root, string type) => Data(root)["units"]!.AsArray().Select(n => n!.AsObject()).Single(u => u["typeId"]!.GetValue<string>() == type);

    [Fact]
    public void Full_selected_standard_models_are_owned_and_projected_without_creating_a_match()
    {
        var s = StateFixture.Prepare(StateFixture.Start(complete: true));
        Assert.Equal(26, s.Data.Units.Count); Assert.Equal(1UL, s.Activation(StartFixture.A)); Assert.Equal(0UL, s.Activation(StartFixture.B));
        Assert.Equal(3u, Unit(s, 16).Material); Assert.Equal(6u, Unit(s, 18).Material);
        Assert.Equal(3u, Assert.IsType<UnitCondition.SquadsCase>(Unit(s, 4).Condition).Current);
        Assert.Equal(2u, Assert.IsType<UnitCondition.FixedInfantryCase>(Unit(s, 17).Condition).Stages);
        Assert.Equal(45u, Assert.IsType<UnitCondition.SystemCase>(Unit(s, 1).Condition).Treads);
        Assert.Equal(1u, Assert.IsType<AmmunitionState.MissionRemainingCase>(Assert.Single(Unit(s, 13).WeaponUse).Ammunition).Count);
        var view = StateProjection.Project(s, StateFixture.Match, StartFixture.B);
        Assert.Equal(26, view.Units.Count); Assert.Equal(0UL, view.StateVersion); Assert.Equal(StateFixture.Match, view.MatchId);
        var system = view.Units.Single(u => u.Id == Unit(s, 1).Id); var stats = Assert.IsType<Fact<UnitStatsView>.KnownCase>(system.Stats).Value;
        Assert.IsType<Fact<uint>.NotApplicableCase>(stats.Defense); Assert.IsType<Fact<uint>.NotApplicableCase>(stats.GevBudget);
        Assert.Equal(3u, Assert.IsType<Fact<uint>.KnownCase>(stats.MovementBudget).Value);
        Assert.Equal(4, Assert.IsType<Fact<UnitStatsView>.KnownCase>(view.Units.Single(u => u.Id == Unit(s, 7).Id).Stats).Value.Abilities.Count);
        Assert.Throws<ArgumentException>(() => StateProjection.Project(s, StateFixture.Match, new SeatId("missing")));
    }

    [Fact]
    public void Both_seats_see_complete_open_information_without_rng_or_state_hash()
    {
        var s = StateFixture.Prepare(StateFixture.Start(missions: true)); var image = StateFixture.Codec(s).Serialize(s);
        var a = StateProjection.Project(s, StateFixture.Match, StartFixture.A); var b = StateProjection.Project(s, StateFixture.Match, StartFixture.B);
        Assert.Equal(a.Units, b.Units); Assert.Equal(a.Waves, b.Waves); Assert.Equal(a.Cells, b.Cells);
        var bytes = ContractJson.SerializePublic(a); var node = JsonNode.Parse(bytes)!;
        Assert.Null(node["rng"]); Assert.Null(node["stateHash"]); Assert.Null(node["canonicalState"]);
        var expected = new Digest(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes("goblin.view.v1\n").Concat(bytes).ToArray())));
        Assert.Equal(expected, StateProjection.Hash(a)); Assert.Equal(image, StateFixture.Codec(s).Serialize(s));
    }

    [Fact]
    public void Header_and_hash_bind_exact_full_private_canonical_bytes()
    {
        var s = StateFixture.Prepare(StateFixture.Start(complete: true, missions: true)); var image = StateFixture.Codec(s).Serialize(s);
        var root = JsonNode.Parse(image.CanonicalState.ToArray())!.AsObject();
        Assert.Equal(new[] { "data", "engineVersion", "format", "rulesVersion", "startDigest", "stateVersion" }, root.Select(p => p.Key));
        Assert.Equal("goblin.rules-state.v1", root["format"]!.GetValue<string>()); Assert.Equal("0", root["stateVersion"]!.GetValue<string>());
        Assert.Equal(s.Start.Digest.Value, root["startDigest"]!.GetValue<string>()); Assert.Equal(Hash(image.CanonicalState.ToArray()), image.StateHash);
        var loaded = Load(s, image); Assert.Equal(image, StateFixture.Codec(s).Serialize(loaded));
        Assert.Equal(StateProjection.Project(s, StateFixture.Match, StartFixture.A), StateProjection.Project(loaded, StateFixture.Match, StartFixture.A));
    }

    [Fact]
    public void Current_rng_continues_without_seed_restart_or_any_load_draw()
    {
        var rng = StateFixture.Rng(17); var s = StateFixture.Prepare(draws: 17); var before = rng.Capture();
        var image = StateFixture.Codec(s).Serialize(s); var restored = Load(s, image);
        Assert.Equal(before, restored.Data.Rng); Assert.Equal(before, rng.Capture());
        var next = Assert.IsType<RngCreation.Ready>(Pcg32.Restore(restored.Data.Rng, restored.Data.StreamId)).Generator.NextUInt32();
        Assert.Equal(rng.NextUInt32().Value, next.Value); Assert.Equal(rng.NextUInt32().Next.Capture(), next.Next.Capture());
        Assert.Equal(image, StateFixture.Codec(s).Serialize(Load(s, image)));
    }

    [Fact]
    public void Copies_views_and_restores_do_not_share_mutable_ownership()
    {
        var s = StateFixture.Prepare(); var codec = StateFixture.Codec(s); var before = codec.Serialize(s); var view = StateProjection.Project(s, StateFixture.Match, StartFixture.A);
        var source = s.Data.Units.ToArray(); var copy = s.With(s.Data with { Units = new Seq<RuleUnit>(source) }); source[0] = source[0] with { Material = 999 };
        var bytes = before.CanonicalState.ToArray(); bytes[0] = 0; Assert.Equal(before, codec.Serialize(copy)); Assert.Equal(before, codec.Serialize(s));
        var left = Load(s, before); var right = Load(s, before); var actor = left.Data.Units.Single(u => u.Id == new UnitId("attacker")); var uses = actor.WeaponUse.ToArray(); uses[0] = uses[0] with { UsesConsumed = 1 };
        var changed = Change(left, actor with { WeaponUse = new(uses) }); Assert.NotEqual(before.StateHash, codec.Serialize(changed).StateHash);
        Assert.Equal(before, codec.Serialize(right)); Assert.Equal(before, codec.Serialize(left)); Assert.Equal(view, StateProjection.Project(s, StateFixture.Match, StartFixture.A));
    }

    [Fact]
    public void Sorted_storage_order_is_irrelevant_but_mission_order_is_preserved()
    {
        var s = StateFixture.Prepare(StateFixture.Start(complete: true, missions: true)); var codec = StateFixture.Codec(s);
        var reversed = s.With(s.Data with { Units = new(s.Data.Units.Reverse()), Cells = new(s.Data.Cells.Reverse()), Activations = new(s.Data.Activations.Reverse()) });
        Assert.Equal(codec.Serialize(s), codec.Serialize(reversed));
        Invalid(s, Mutate(codec.Serialize(s), r => { var a = Data(r)["waves"]!.AsArray(); var first = a[0]!.DeepClone(); a[0] = a[1]!.DeepClone(); a[1] = first; }));
        Invalid(s, Mutate(codec.Serialize(s), r => { var a = Data(r)["triggers"]!.AsArray(); var first = a[0]!.DeepClone(); a[0] = a[1]!.DeepClone(); a[1] = first; }));
    }

    [Fact]
    public void Own_activation_comparison_survives_other_seat_and_finished_roundtrip()
    {
        var s = StateFixture.Prepare(); Readiness from = new Readiness.FromCase(new ActivationRef(StartFixture.B, 1));
        Assert.False(s.Ready(StartFixture.B, from)); Assert.True(s.Ready(StartFixture.A, new Readiness.FromCase(new ActivationRef(StartFixture.A, 1))));
        var outcome = new MatchOutcome.WinnerCase(StartFixture.B, s.Start.Profile.GoalCheck, Option<GoalId>.None);
        var finished = s.With(s.Data with { Turn = new TurnState.FinishedCase(new TurnStamp(StartFixture.A, Phase.Fire, 1, 1), outcome) });
        var loaded = Load(finished, StateFixture.Codec(s).Serialize(finished));
        Assert.False(loaded.Ready(StartFixture.B, from)); Assert.True(loaded.Ready(StartFixture.A, new Readiness.FromCase(new ActivationRef(StartFixture.A, 1))));
        Assert.IsType<TurnState.FinishedCase>(loaded.Data.Turn); Assert.Equal(0UL, loaded.Activation(StartFixture.B));
    }

    [Theory]
    [InlineData("unknownRoot")]
    [InlineData("missingRoot")]
    [InlineData("unknownData")]
    [InlineData("missingData")]
    [InlineData("unknownUnit")]
    [InlineData("missingUnit")]
    [InlineData("owner")]
    [InlineData("condition")]
    [InlineData("squads")]
    [InlineData("ammo")]
    [InlineData("material")]
    [InlineData("rng")]
    [InlineData("stream")]
    [InlineData("modules")]
    [InlineData("readiness")]
    [InlineData("triggers")]
    [InlineData("wave")]
    [InlineData("activation")]
    [InlineData("occupied")]
    [InlineData("water")]
    [InlineData("consumption")]
    [InlineData("carrier")]
    public void Private_schema_or_reference_violation_is_rejected_even_with_recomputed_hash(string mutation)
    {
        var s = StateFixture.Prepare(StateFixture.Start(complete: true, missions: true)); var image = StateFixture.Codec(s).Serialize(s);
        image = Mutate(image, r =>
        {
            switch (mutation)
            {
                case "unknownRoot": r["extra"] = 1; break;
                case "missingRoot": r.Remove("data"); break;
                case "unknownData": Data(r)["extra"] = 1; break;
                case "missingData": Data(r).Remove("triggers"); break;
                case "unknownUnit": JsonUnit(r, "U05")["typeId"] = "missing"; break;
                case "missingUnit": Data(r)["units"]!.AsArray().RemoveAt(0); break;
                case "owner": JsonUnit(r, "U05")["owner"] = "B"; break;
                case "condition": JsonUnit(r, "U05")["condition"] = JsonNode.Parse("{\"kind\":\"Squads\",\"current\":3}"); break;
                case "squads": JsonUnit(r, "U04")["condition"]!["current"] = 4; break;
                case "ammo": JsonUnit(r, "U13")["weaponUse"]![0]!["ammunition"]!["count"] = 2; break;
                case "material": JsonUnit(r, "U16")["material"] = 4; break;
                case "rng": Data(r)["rng"]!["increment"] = "2"; break;
                case "stream": Data(r)["streamId"] = "55"; break;
                case "modules": JsonUnit(r, "U01")["condition"]!["modules"]!.AsArray().RemoveAt(0); break;
                case "readiness": JsonUnit(r, "U01")["condition"]!["modules"]![0]!["readiness"] = JsonNode.Parse("{\"kind\":\"From\",\"activation\":{\"seatId\":\"B\",\"number\":\"1\"}}"); break;
                case "triggers": Data(r)["triggers"]![0]!["id"] = "missing"; break;
                case "wave": Data(r)["waves"]![0]!["attempts"] = 1; break;
                case "activation": Data(r)["activations"]![0]!["number"] = "0"; break;
                case "occupied": JsonUnit(r, "U06")["location"] = JsonUnit(r, "U05")["location"]!.DeepClone(); break;
                case "water": Data(r)["cells"]![0]!["terrainId"] = "Water"; break;
                case "consumption": JsonUnit(r, "U05")["movementUse"]![0]!["costSpent"] = 1; break;
                case "carrier": JsonUnit(r, "U05")["location"] = JsonNode.Parse("{\"kind\":\"CarriedBy\",\"carrierId\":\"u12\",\"mount\":{\"kind\":\"OpenDeck\"}}"); break;
            }
        });
        Invalid(s, image);
    }

    [Fact]
    public void Duplicate_public_fragment_collection_is_a_load_rejection_not_an_exception()
    {
        var s = StateFixture.Prepare(StateFixture.Start(complete: true)); var image = StateFixture.Codec(s).Serialize(s);
        Invalid(s, Mutate(image, r => { var modules = JsonUnit(r, "U01")["condition"]!["modules"]!.AsArray(); modules.Add(modules[0]!.DeepClone()); }));
    }

    [Theory]
    [InlineData("engineVersion")]
    [InlineData("rulesVersion")]
    [InlineData("stateVersion")]
    [InlineData("startDigest")]
    public void Known_outer_inner_copy_mismatch_is_invalid_value(string field)
    {
        var s = StateFixture.Prepare(); var image = StateFixture.Codec(s).Serialize(s);
        Invalid(s, Mutate(image, r => r[field] = field == "stateVersion" ? "1" : field == "startDigest" ? new string('f', 64) : "other"));
        Invalid(s, image with { StateVersion = 1 });
    }

    [Fact]
    public void Unknown_support_format_hash_and_noncanonical_bytes_have_defined_failures()
    {
        var s = StateFixture.Prepare(); var image = StateFixture.Codec(s).Serialize(s);
        Invalid(s, image with { EngineVersion = new VersionId("other") }, ValidationCode.UnsupportedEngineVersion, "engineVersion");
        Invalid(s, image with { RulesVersion = new VersionId("other") }, ValidationCode.UnsupportedRulesVersion, "rulesVersion");
        Invalid(s, Mutate(image, r => r["format"] = "other"), ValidationCode.UnsupportedSchemaVersion);
        Invalid(s, image with { StateHash = new Digest(new string('f', 64)) }, ValidationCode.DigestMismatch, "stateHash");
        var spaced = Encoding.UTF8.GetBytes(" " + Encoding.UTF8.GetString(image.CanonicalState.ToArray()));
        Invalid(s, image with { CanonicalState = new Bytes(spaced), StateHash = Hash(spaced) });
        var duplicate = Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(image.CanonicalState.ToArray()).Replace("{\"data\":", "{\"stateVersion\":\"0\",\"data\":"));
        Invalid(s, image with { CanonicalState = new Bytes(duplicate), StateHash = Hash(duplicate) });
    }

    [Fact]
    public void UInt64_state_version_and_counters_remain_lossless()
    {
        var s = StateFixture.Prepare(); s = s.With(s.Data with { Counters = new(ulong.MaxValue, ulong.MaxValue, 0, 0, ulong.MaxValue, ulong.MaxValue) }, 9007199254740993UL);
        var image = StateFixture.Codec(s).Serialize(s); var loaded = Load(s, image);
        Assert.Equal(9007199254740993UL, loaded.Version); Assert.Equal(ulong.MaxValue, loaded.Data.Counters.Effect); Assert.Equal(image, StateFixture.Codec(s).Serialize(loaded));
    }

    [Fact]
    public void Nondefault_private_rights_waves_once_remnants_and_rng_roundtrip_without_reexecution()
    {
        // Technical private-schema fixture; not a claim that CreateMatch/Apply already executes these steps.
        var s = StateFixture.Prepare(StateFixture.Start(complete: true, missions: true), 17);
        var engineer = Unit(s, 16); s = Change(s, engineer with { Material = 2, EngineeringUse = new(new PastActivation.AtCase(new ActivationRef(StartFixture.A, 1))) });
        var tank = Unit(s, 5); var uses = tank.WeaponUse.ToArray(); uses[0] = uses[0] with { UsesConsumed = 1, LastTarget = Option<TargetRef>.Some(new TargetRef.UnitCase(new UnitId("core"))) };
        s = Change(s, tank with { WeaponUse = new(uses), MovementUse = StartFixture.S(new MovementUse(MovementStage.Movement, new ActivationRef(StartFixture.A, 1), 1, 2)) });
        var broken = Unit(s, 6); s = Change(s, broken with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) });
        var building = Unit(s, 19); s = Change(s, building with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) });
        var core = Unit(s, 23); s = Change(s, core with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(new RecoveryState.CombatCase(new ActivationRef(StartFixture.B, 2)))) });
        var waves = s.Data.Waves.ToArray(); waves[0] = waves[0] with { Released = true, Attempts = 1, NextAttempt = Option<ActivationRef>.Some(new ActivationRef(StartFixture.A, 2)) };
        var triggers = s.Data.Triggers.ToArray(); triggers[0] = triggers[0] with { Fired = true };
        s = s.With(s.Data with
        {
            Waves = new(waves),
            Triggers = new(triggers),
            Limit = Option<MissionTurnLimit>.None,
            Counters = new(1, 2, 1, 1, 17, 3),
            Wrecks = StartFixture.S(new RuleWreck(new WreckId("wreck-1"), ((UnitLocation.MapCellCase)broken.Location).Hex, broken.Id, broken.TypeId)),
            Ruins = StartFixture.S(new RuleRuin(new RuinId("ruin-1"), ((UnitLocation.MapCellCase)building.Location).Hex, building.Id, building.TypeId))
        }, 7);
        var image = StateFixture.Codec(s).Serialize(s); var restored = Load(s, image);
        Assert.Equal(image, StateFixture.Codec(s).Serialize(restored)); Assert.Equal(s.Data, restored.Data);
        Assert.True(restored.Data.Triggers[0].Fired); Assert.Equal(1u, restored.Data.Waves[0].Attempts); Assert.IsType<Option<MissionTurnLimit>.NoneCase>(restored.Data.Limit);
        Assert.Equal(17UL, restored.Data.Counters.RawDraws); Assert.Equal(s.Data.Rng, restored.Data.Rng);
        Assert.Equal(StateProjection.Project(s, StateFixture.Match, StartFixture.B), StateProjection.Project(restored, StateFixture.Match, StartFixture.B));
    }

    [Fact]
    public void Cargo_timing_bays_and_bounded_emergency_stacks_are_preserved()
    {
        var start = StateFixture.Start(); start = StartFixture.Mission(start, start.Mission with
        {
            InitialUnits = StartFixture.S(
            StartFixture.Unit("core", 23, StartFixture.B, 4), StartFixture.Unit("carrier", 12, StartFixture.A, 0),
            StartFixture.Carried("inf-a", 4, "carrier", 1), StartFixture.Carried("inf-b", 15, "carrier", 2),
            StartFixture.Unit("forge", 18, StartFixture.A, 1), StartFixture.Carried("drone", 14, "forge", bay: "bay-0"))
        });
        var s = StateFixture.Prepare(start); var drone = Unit(s, 14); s = Change(s, drone with { TransportTiming = new(new PastActivation.AtCase(new ActivationRef(StartFixture.A, 1)), new PastActivation.NeverCase(), new Readiness.FromCase(new ActivationRef(StartFixture.A, 2))) });
        var carrier = Unit(s, 12); s = Change(s, carrier with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) });
        var hex = ((UnitLocation.MapCellCase)carrier.Location).Hex;
        foreach (var inf in s.Data.Units.Where(u => s.Definition(u).Category == UnitCategory.Infantry).ToArray()) s = Change(s, inf with { Location = new UnitLocation.MapCellCase(hex) });
        s = s.With(s.Data with { EmergencyStacks = StartFixture.S(new EmergencyStack(hex, carrier.Id, StartFixture.S(new UnitId("inf-a"), new UnitId("inf-b")))) });
        var image = StateFixture.Codec(s).Serialize(s); var restored = Load(s, image);
        Assert.Equal(s.Data, restored.Data); Assert.False(restored.Ready(StartFixture.A, Unit(restored, 14).TransportTiming.PassengerFireReadiness));
        var noException = s.With(s.Data with { EmergencyStacks = Seq<EmergencyStack>.Empty }); Assert.Throws<InvalidStateException>(() => StateFixture.Codec(s).Serialize(noException));
    }

    [Fact]
    public void Complete_system_platform_can_leave_one_wreck_but_partial_tread_loss_cannot()
    {
        var s = StateFixture.Prepare(StateFixture.Start(complete: true)); var platform = Unit(s, 1); var system = (UnitCondition.SystemCase)platform.Condition;
        var modules = system.Modules.Select(m => m switch { ComponentState.WeaponCase w => (ComponentState)(w with { Life = ModuleLife.Destroyed }), _ => m });
        s = Change(s, platform with { Condition = system with { Treads = 0, Modules = new(modules) } });
        var wreck = new RuleWreck(new WreckId("system-wreck"), ((UnitLocation.MapCellCase)platform.Location).Hex, platform.Id, platform.TypeId);
        s = s.With(s.Data with { Wrecks = StartFixture.S(wreck) }); Assert.Equal(UnitActivity.Destroyed, s.Activity(Unit(s, 1)));
        Assert.Equal(StateFixture.Codec(s).Serialize(s), StateFixture.Codec(s).Serialize(Load(s, StateFixture.Codec(s).Serialize(s))));
        var alive = Change(s, platform with { Condition = system with { Treads = 0 } }); Assert.Throws<InvalidStateException>(() => StateFixture.Codec(s).Serialize(alive));
    }


    [Fact]
    public void Forge_tools_keep_platform_alive_but_bays_do_not()
    {
        var s = StateFixture.Prepare(StateFixture.Start(complete: true)); var forge = Unit(s, 18); var condition = (UnitCondition.SystemCase)forge.Condition;
        var weaponsGone = condition.Modules.Select(m => m is ComponentState.WeaponCase w ? w with { Life = ModuleLife.Destroyed } : m);
        s = Change(s, forge with { Condition = condition with { Treads = 0, Modules = new(weaponsGone) } }); Assert.Equal(UnitActivity.Active, s.Activity(Unit(s, 18)));
        var sc = (UnitCondition.SystemCase)Unit(s, 18).Condition;
        s = Change(s, Unit(s, 18) with { Condition = sc with { Modules = new(sc.Modules.Select(m => m is ComponentState.ToolCase t ? t with { Destroyed = true } : m)) } });
        Assert.All(((UnitCondition.SystemCase)Unit(s, 18).Condition).Modules.OfType<ComponentState.BayCase>(), b => Assert.False(b.Destroyed));
        Assert.Equal(UnitActivity.Destroyed, s.Activity(Unit(s, 18))); Assert.Equal(StateFixture.Codec(s).Serialize(s), StateFixture.Codec(s).Serialize(Load(s, StateFixture.Codec(s).Serialize(s))));
    }


    [Fact]
    public void Starting_seat_is_not_inferred_from_collection_order()
    {
        var start = StateFixture.Start(); start = StartFixture.Mission(start, start.Mission with { StartingSeat = StartFixture.B, Seats = new(start.Mission.Seats.Reverse()) });
        var s = StateFixture.Prepare(start); Assert.Equal(StartFixture.B, s.Stamp.ActiveSeat); Assert.Equal(1UL, s.Activation(StartFixture.B)); Assert.Equal(0UL, s.Activation(StartFixture.A));
        var restored = Load(s, StateFixture.Codec(s).Serialize(s)); Assert.Equal(s.Stamp, restored.Stamp); Assert.Equal(0UL, restored.Activation(StartFixture.A));
    }


    [Theory]
    [InlineData("early-round")]
    [InlineData("running-limit")]
    [InlineData("expired-wave")]
    [InlineData("too-many-attempts")]
    [InlineData("due-recovery")]
    public void Saved_temporal_boundaries_are_checked_even_with_a_valid_hash(string change)
    {
        var start = StateFixture.Start(missions: change is "expired-wave" or "too-many-attempts");
        start = StartFixture.Mission(start, start.Mission with { TurnLimit = Option<MissionTurnLimit>.Some(new(5)) });
        var s = StateFixture.Prepare(start);
        if (change == "early-round")
        {
            var attacker = s.Data.Units.Single(u => u.Id == new UnitId("attacker"));
            s = Change(s, attacker with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) });
            s = s.With(s.Data with { Turn = new TurnState.FinishedCase(s.Stamp, new MatchOutcome.WinnerCase(StartFixture.B, start.Profile.GoalCheck, Option<GoalId>.None)) });
        }
        var image = Mutate(StateFixture.Codec(s).Serialize(s), r =>
        {
            var d = Data(r);
            switch (change)
            {
                case "early-round": d["completedRounds"] = "1"; break;
                case "running-limit":
                    d["completedRounds"] = "5"; d["turn"]!["stamp"]!["round"] = "6"; d["turn"]!["stamp"]!["activation"] = "6";
                    foreach (var a in d["activations"]!.AsArray()) a!["number"] = a["seatId"]!.GetValue<string>() == "A" ? "6" : "5";
                    foreach (var u in d["units"]!.AsArray())
                    {
                        var epoch = u!["owner"]!.GetValue<string>() == "A" ? "6" : "5";
                        u["carrierUse"]!["activation"]!["number"] = epoch;
                        foreach (var w in u["weaponUse"]!.AsArray()) w!["activation"]!["number"] = epoch;
                        foreach (var m in u["movementUse"]!.AsArray()) m!["activation"]!["number"] = epoch;
                    }
                    break;
                case "expired-wave":
                case "too-many-attempts":
                    var wave = d["waves"]![0]!; wave["released"] = true; wave["attempts"] = change == "expired-wave" ? 1 : 2;
                    wave["nextAttempt"] = JsonNode.Parse(change == "expired-wave" ? "{\"kind\":\"Some\",\"value\":{\"number\":\"1\",\"seatId\":\"A\"}}" : "{\"kind\":\"Some\",\"value\":{\"number\":\"2\",\"seatId\":\"A\"}}");
                    break;
                case "due-recovery":
                    d["units"]!.AsArray().Single(u => u!["id"]!.GetValue<string>() == "attacker")!["condition"] = JsonNode.Parse(ContractJson.SerializeHost<UnitCondition>(new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(new RecoveryState.TerrainCase(new ActivationRef(StartFixture.A, 1))))));
                    break;
            }
        });
        Invalid(s, image);
    }

    [Fact]
    public void Last_full_round_and_future_recovery_remain_loadable()
    {
        var start = StateFixture.Start();
        start = StartFixture.Mission(start, start.Mission with { TurnLimit = Option<MissionTurnLimit>.Some(new(1)) });
        var s = StateFixture.Prepare(start);
        var attacker = s.Data.Units.Single(u => u.Id == new UnitId("attacker"));
        var disabled = Change(s, attacker with { Condition = new UnitCondition.DisablingCase(UnitActivity.Disabled, Option<RecoveryState>.Some(new RecoveryState.TerrainCase(new ActivationRef(StartFixture.A, 2)))) });
        Assert.Equal(disabled.Data, Load(disabled, StateFixture.Codec(s).Serialize(disabled)).Data);
        var finished = Change(s, attacker with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) });
        finished = finished.With(finished.Data with
        {
            Activations = StartFixture.S(new SeatActivation(StartFixture.A, 1), new SeatActivation(StartFixture.B, 1)),
            CompletedRounds = 1,
            Turn = new TurnState.FinishedCase(new TurnStamp(StartFixture.B, Phase.Gev, 1, 1), new MatchOutcome.WinnerCase(StartFixture.B, start.Profile.GoalCheck, Option<GoalId>.None))
        });
        Assert.Equal(finished.Data, Load(finished, StateFixture.Codec(s).Serialize(finished)).Data);
    }

    [Theory]
    [InlineData("extra")]
    [InlineData("missing")]
    public void Unknown_format_precedes_a_different_future_header(string change)
    {
        var state = StateFixture.Prepare();
        var image = Mutate(StateFixture.Codec(state).Serialize(state), r =>
        {
            r["format"] = "goblin.rules-state.v2";
            if (change == "extra") r["extra"] = "future"; else r.Remove("data");
        });
        Invalid(state, image, ValidationCode.UnsupportedSchemaVersion);
    }

    [Fact]
    public void Prepared_boundary_cannot_be_saved_projected_or_restored_as_a_completed_start()
    {
        var start = StateFixture.Start(); var prepared = StateInitializer.Prepare(StartFixture.Bind(start), start, StateFixture.Rng(), 54);
        Assert.False(prepared.Data.BoundaryComplete);
        Assert.Throws<InvalidStateException>(() => StateFixture.Codec(prepared).Serialize(prepared));
        Assert.Throws<InvalidStateException>(() => StateProjection.Project(prepared, StateFixture.Match, StartFixture.A));
        var technical = StateFixture.Prepare(start);
        Invalid(technical, Mutate(StateFixture.Codec(technical).Serialize(technical), r => Data(r)["boundaryComplete"] = false));
    }

    [Theory]
    [InlineData("limit")]
    [InlineData("capacity")]
    [InlineData("destroyed-bay")]
    [InlineData("water-wreck")]
    [InlineData("water-ruin")]
    public void Additional_integrity_guards_reject_a_validly_hashed_image(string change)
    {
        var state = StateFixture.Prepare(StateFixture.Start(complete: true, missions: true));
        if (change is "water-wreck" or "water-ruin")
        {
            var source = Unit(state, change == "water-wreck" ? 6 : 19);
            state = Change(state, source with { Condition = new UnitCondition.DisablingCase(UnitActivity.Destroyed, Option<RecoveryState>.None) });
            var hex = ((UnitLocation.MapCellCase)source.Location).Hex;
            state = change == "water-wreck" ? state.With(state.Data with { Wrecks = StartFixture.S(new RuleWreck(new("wreck"), hex, source.Id, source.TypeId)) }) :
                state.With(state.Data with { Ruins = StartFixture.S(new RuleRuin(new("ruin"), hex, source.Id, source.TypeId)) });
        }
        var image = Mutate(StateFixture.Codec(state).Serialize(state), r =>
        {
            JsonNode Location(string carrier, string? bay = null) => JsonNode.Parse(ContractJson.SerializeHost<UnitLocation>(new UnitLocation.CarriedByCase(new(carrier), bay is null ? new MountRef.OpenDeckCase() : new MountRef.DroneBayCase(new(bay)))))!;
            switch (change)
            {
                case "limit": Data(r)["limit"]!["value"]!["maximumRounds"] = "4"; break;
                case "capacity": JsonUnit(r, "U04")["location"] = Location("u12"); JsonUnit(r, "U15")["location"] = Location("u12"); break;
                case "destroyed-bay":
                    JsonUnit(r, "U14")["location"] = Location("u18", "bay-0");
                    JsonUnit(r, "U18")["condition"]!["modules"]!.AsArray().Single(m => m!["id"]!.GetValue<string>() == "bay-0")!["destroyed"] = true; break;
                case "water-wreck": case "water-ruin":
                    var source = JsonUnit(r, change == "water-wreck" ? "U06" : "U19"); var hex = source["location"]!["hex"]!;
                    Data(r)["cells"]!.AsArray().Single(c => JsonNode.DeepEquals(c!["hex"], hex))!["terrainId"] = "Water"; break;
            }
        });
        Invalid(state, image);
    }

    [Theory]
    [InlineData("root")]
    [InlineData("data")]
    [InlineData("units")]
    [InlineData("counters")]
    [InlineData("weapons")]
    public void Wrong_json_kinds_are_explicit_input_errors_without_catching_programming_exceptions(string change)
    {
        var state = StateFixture.Prepare();
        var image = Mutate(StateFixture.Codec(state).Serialize(state), r =>
        {
            switch (change)
            {
                case "root": r["format"] = 1; break;
                case "data": r["data"] = 1; break;
                case "units": Data(r)["units"] = new JsonObject(); break;
                case "counters": Data(r)["counters"] = new JsonArray(); break;
                case "weapons": Data(r)["units"]![0]!["weaponUse"] = 1; break;
            }
        });
        Invalid(state, image);
    }

    [Fact]
    public void Published_pending_wave_has_a_future_window_even_before_its_first_attempt()
    {
        var state = StateFixture.Prepare(StateFixture.Start(missions: true));
        Invalid(state, Mutate(StateFixture.Codec(state).Serialize(state), r =>
        {
            var wave = Data(r)["waves"]![0]!; wave["released"] = true;
            wave["nextAttempt"] = JsonNode.Parse(ContractJson.SerializeHost(Option<ActivationRef>.Some(new(StartFixture.A, 1))));
        }));
    }

}
