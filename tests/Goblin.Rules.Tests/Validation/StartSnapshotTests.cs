using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Goblin.Contracts;
using Goblin.Rules.Validation;
using Xunit;
using static Goblin.Rules.Tests.Validation.StartFixture;

namespace Goblin.Rules.Tests.Validation;

public sealed class StartSnapshotTests
{
    private readonly StartSnapshot _reference = Create();
    private Seq<ValidationIssue> Check(StartSnapshot s, bool seal = true) => new StartSnapshotValidator(Bind(_reference)).Validate(seal ? Seal(s) : s);
    internal static string PathOf(ValidationIssue issue) => string.Join("/", issue.Path.Select(p => p switch
    {
        PathPart.FieldCase f => f.Name,
        PathPart.IndexCase i => i.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
        _ => throw new InvalidOperationException()
    }));
    private void Error(StartSnapshot s, ValidationCode code, string path, bool seal = true) =>
        Assert.Contains(Check(s, seal), issue => issue.Code == code && PathOf(issue) == path);

    [Theory]
    [InlineData("core")]
    [InlineData("core-defenders")]
    [InlineData("elimination")]
    public void Full_catalogue_and_all_three_goals_are_accepted_through_real_codec(string goal)
    {
        GoalDefinition objective = goal switch
        {
            "core" => _reference.Mission.Goal,
            "core-defenders" => new GoalDefinition.CoreAndDefendersCase(new GoalId("goal"), A, B, new UnitId("core")),
            _ => new GoalDefinition.EliminationCase(new GoalId("goal"), S(A, B))
        };
        var s = Mission(_reference, _reference.Mission with { Goal = objective });
        Assert.Equal(26, s.UnitDefinitions.Count); Assert.Equal(4, s.Systems.Count);
        Assert.Equal(12, s.Terrain.Count); Assert.Equal(4, s.UnitDefinitions.Select(u => u.Damage.GetType()).Distinct().Count());
        Assert.Empty(Check(ContractJson.DeserializeHost<StartSnapshot>(ContractJson.SerializeHost(s))));
    }

    [Fact]
    public void Every_selected_type_can_be_initialized_in_its_standard_state()
    {
        var units = Enumerable.Range(1, 26).Select(n => Unit(n == 23 ? "core" : $"unit-{n}", n, n == 23 ? B : A, (n - 1) % 8, (n - 1) / 8, n is 4 or 15 ? 3u : null));
        var s = Mission(_reference, _reference.Mission with { InitialUnits = new(units) });
        Assert.Empty(Check(s));
    }

    [Fact]
    public void Digest_matches_independent_top_level_removal_and_sha256_reference()
    {
        var canonical = JsonNode.Parse(ContractJson.SerializeHost(_reference))!.AsObject();
        Assert.True(canonical.Remove("digest"));
        // All strings in this fixture are ASCII without escapes; DOM preserves canonical property order.
        var input = Encoding.UTF8.GetBytes("goblin.start.v1\n" + canonical.ToJsonString());
        var expected = Convert.ToHexStringLower(SHA256.HashData(input));
        Assert.Equal(expected, _reference.Digest.Value);
        Assert.Empty(Check(_reference, false));
        Error(_reference with { Digest = new Digest(new string('f', 64)) }, ValidationCode.DigestMismatch, "digest", false);
    }

    [Fact]
    public void Sorted_input_permutations_preserve_digest_but_ordered_mission_priorities_do_not()
    {
        var s = _reference with
        {
            UnitDefinitions = new(_reference.UnitDefinitions.Reverse()),
            Weapons = new(_reference.Weapons.Reverse()),
            Terrain = new(_reference.Terrain.Reverse()),
            Systems = new(_reference.Systems.Reverse()),
            Mission = _reference.Mission with { Cells = new(_reference.Mission.Cells.Reverse()) }
        };
        Assert.Equal(_reference.Digest, StartDigest.Compute(s)); Assert.Empty(Check(s, false));
        var withPriorities = Mission(s, s.Mission with { Waves = S(Wave("first", "r1"), Wave("second", "r2")), Triggers = S(Trigger("t1"), Trigger("t2")) });
        var reversed = Seal(withPriorities with { Mission = withPriorities.Mission with { Waves = new(withPriorities.Mission.Waves.Reverse()), Triggers = new(withPriorities.Mission.Triggers.Reverse()) } });
        Assert.NotEqual(withPriorities.Digest, reversed.Digest); Assert.Empty(Check(withPriorities)); Assert.Empty(Check(reversed));
    }

    [Fact]
    public void Repeated_validation_is_stable_and_preserves_owned_input_even_on_rejection()
    {
        var s = Seal(_reference with { Mission = _reference.Mission with { InitialUnits = new(_reference.Mission.InitialUnits.Where(u => u.Owner != A)) } });
        var bytes = ContractJson.SerializeHost(s); var validator = new StartSnapshotValidator(Bind(_reference));
        var first = validator.Validate(s); Assert.NotEmpty(first);
        Assert.Equal(first, validator.Validate(s)); Assert.Equal(bytes, ContractJson.SerializeHost(s));
        Assert.Equal(_reference.Digest, StartDigest.Compute(_reference)); Assert.Empty(validator.Validate(_reference));
    }

    [Theory]
    [InlineData("contract", ValidationCode.UnsupportedSchemaVersion)]
    [InlineData("content", ValidationCode.UnsupportedSchemaVersion)]
    [InlineData("replay", ValidationCode.UnsupportedSchemaVersion)]
    [InlineData("rules", ValidationCode.UnsupportedRulesVersion)]
    [InlineData("engine", ValidationCode.UnsupportedEngineVersion)]
    public void Unknown_version_is_rejected_at_its_wire_field(string field, ValidationCode code)
    {
        var bad = new VersionId("unknown"); var v = _reference.Versions;
        v = field switch { "contract" => v with { Contract = bad }, "content" => v with { Content = bad }, "replay" => v with { Replay = bad }, "rules" => v with { Rules = bad }, _ => v with { Engine = bad } };
        Error(_reference with { Versions = v }, code, $"versions/{field}");
    }

    [Fact]
    public void Candidate_cannot_authorize_new_rules_or_change_a_known_rule_role()
    {
        var injected = Rule("candidate-invented");
        var profile = _reference.Profile with { Visibility = injected, Rules = new(_reference.Profile.Rules.Append(injected)) };
        Error(_reference with { Profile = profile }, ValidationCode.UnknownDefinition, "profile/visibility/id");
        Error(_reference with { Profile = _reference.Profile with { Visibility = _reference.Profile.Los } }, ValidationCode.UnsupportedProfile, "profile/visibility");
        Error(_reference with { Profile = _reference.Profile with { Los = _reference.Profile.Los with { Version = new VersionId("r2") } } }, ValidationCode.UnsupportedRulesVersion, "profile/los/version");
    }

    [Fact]
    public void Profile_identity_revision_phase_order_and_command_set_are_bound()
    {
        Error(_reference with { Profile = _reference.Profile with { Id = new ProfileId("other") } }, ValidationCode.UnsupportedProfile, "profile/id");
        Error(_reference with { Profile = _reference.Profile with { Revision = new VersionId("r2") } }, ValidationCode.UnsupportedProfile, "profile/revision");
        Error(_reference with { Profile = _reference.Profile with { PhaseOrder = S(Phase.Fire, Phase.Movement, Phase.Gev) } }, ValidationCode.UnsupportedProfile, "profile/phaseOrder");
        Error(_reference with { Profile = _reference.Profile with { CommandKinds = S(CommandKind.Move) } }, ValidationCode.UnsupportedProfile, "profile/commandKinds");
    }

    [Fact]
    public void Clock_is_explicit_and_positive_when_enabled()
    {
        var p = _reference.Profile with { Clock = new ClockPolicy.PerActivationCase(new DurationMs(120000), DisconnectPolicy.KeepClockRunning) };
        Assert.Empty(Check(_reference with { Profile = p }));
        Error(_reference with { Profile = p with { Clock = new ClockPolicy.PerActivationCase(new DurationMs(0), DisconnectPolicy.KeepClockRunning) } }, ValidationCode.InvalidValue, "profile/clock/allowance");
    }

    [Fact]
    public void Zero_entry_cost_is_not_normalized_and_uses_CT69_path()
    {
        var t = _reference.Terrain[0]; var entries = t.EntryCosts.ToArray(); var j = Array.FindIndex(entries, e => e.Cost is EntryCost.CostCase);
        entries[j] = entries[j] with { Cost = new EntryCost.CostCase(0) };
        var all = _reference.Terrain.ToArray(); all[0] = t with { EntryCosts = new(entries) };
        Error(_reference with { Terrain = new(all) }, ValidationCode.InvalidValue, $"terrain/0/entryCosts/{j}/cost/value");
        Assert.IsType<EntryCost.CostCase>(entries[j].Cost); Assert.Equal(0u, ((EntryCost.CostCase)entries[j].Cost).Value);
    }

    [Fact]
    public void Known_definition_values_cannot_be_changed_with_same_identity()
    {
        var units = _reference.UnitDefinitions.ToArray(); units[4] = units[4] with { SetupCost = new SetupCost.PerUnitCase(1) };
        Error(_reference with { UnitDefinitions = new(units) }, ValidationCode.InvalidValue, "unitDefinitions/4/setupCost");
        var weapons = _reference.Weapons.ToArray(); weapons[0] = weapons[0] with { Attack = new Magnitude.ConstantCase(999) };
        Error(_reference with { Weapons = new(weapons) }, ValidationCode.InvalidValue, "weapons/0/attack");
    }

    [Fact]
    public void Definitions_must_resolve_all_nested_reference_kinds()
    {
        var units = _reference.UnitDefinitions.ToArray(); units[4] = units[4] with { Weapons = S(new AbilityDefinition(new AbilityId("fire"), new WeaponTypeId("missing"))) };
        Error(_reference with { UnitDefinitions = new(units) }, ValidationCode.UnknownDefinition, "unitDefinitions/4/weapons/0/weaponTypeId");
        units = _reference.UnitDefinitions.ToArray(); units[0] = units[0] with { Damage = new DamageDefinition.SystemCase(new SystemTypeId("missing")) };
        Error(_reference with { UnitDefinitions = new(units) }, ValidationCode.UnknownDefinition, "unitDefinitions/0/damage/systemTypeId");
        var systems = _reference.Systems.ToArray(); var forge = systems[1]; var parts = forge.Components.ToArray();
        var bayIndex = Array.FindIndex(parts, c => c is ComponentDefinition.BayCase); var bay = ((ComponentDefinition.BayCase)parts[bayIndex]).Slot;
        parts[bayIndex] = new ComponentDefinition.BayCase(bay with { CargoPolicyId = new CargoPolicyId("missing") }); systems[1] = forge with { Components = new(parts) };
        Error(_reference with { Systems = new(systems) }, ValidationCode.UnknownDefinition, $"systems/1/components/{bayIndex}/slot/cargoPolicyId");
    }

    [Fact]
    public void System_weapon_ability_bindings_are_bijective_and_tread_bands_cannot_have_gaps()
    {
        var units = _reference.UnitDefinitions.ToArray(); units[0] = units[0] with { Weapons = new(units[0].Weapons.Skip(1)) };
        Error(_reference with { UnitDefinitions = new(units) }, ValidationCode.InvalidValue, "unitDefinitions/0/damage");
        var systems = _reference.Systems.ToArray(); var system = systems[0]; var bands = ((MovementBudget.ByTreadsCase)system.Movement).Bands.ToArray(); bands[1] = bands[1] with { Minimum = bands[1].Minimum + 1 };
        systems[0] = system with { Movement = new MovementBudget.ByTreadsCase(new(bands)) };
        Error(_reference with { Systems = new(systems) }, ValidationCode.InvalidValue, "systems/0/movement/bands/1");
    }

    [Theory]
    [InlineData("unit")]
    [InlineData("cell")]
    [InlineData("definition")]
    [InlineData("wave")]
    [InlineData("trigger")]
    public void Duplicate_collections_are_rejected_by_existing_closed_codec(string kind)
    {
        var m = _reference.Mission; var s = _reference;
        s = kind switch
        {
            "unit" => s with { Mission = m with { InitialUnits = new(m.InitialUnits.Append(m.InitialUnits[0])) } },
            "cell" => s with { Mission = m with { Cells = new(m.Cells.Append(m.Cells[0])) } },
            "definition" => s with { UnitDefinitions = new(s.UnitDefinitions.Append(s.UnitDefinitions[0])) },
            "wave" => s with { Mission = m with { Waves = S(Wave(), Wave()) } },
            _ => s with { Mission = m with { Triggers = S(Trigger(), Trigger()) } }
        };
        Assert.Contains(Check(s, false), i => i.Code is ValidationCode.DuplicateId or ValidationCode.InvalidMap);
    }

    [Fact]
    public void Malformed_typed_graph_is_rejected_without_state_creation()
    {
        Assert.Contains(Check(_reference with { Profile = null! }, false), i => i.Code == ValidationCode.InvalidValue);
        Assert.Contains(Check(_reference with { Mission = _reference.Mission with { StartingSeat = default } }, false), i => i.Code == ValidationCode.InvalidValue);
    }
}
