using System.Text.Json;
using System.Text.Json.Nodes;
using Goblin.Contracts;

namespace Goblin.Rules.Validation;

/// <summary>Pure data validation. No RNG parameter, state creation, initial effects or engine admission.</summary>
internal sealed partial class StartSnapshotValidator(StartRulesBinding binding)
{
    internal Seq<ValidationIssue> Validate(StartSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        byte[] canonical;
        try { canonical = ContractJson.SerializeHost(snapshot); }
        catch (ContractValidationException ex) { return new Seq<ValidationIssue>([ex.Issue]); }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException or NullReferenceException)
        { return new Seq<ValidationIssue>([Issue(ValidationCode.InvalidValue, [])]); }

        // Call-local context keeps a validator reusable without shared mutable diagnostics or state.
        var context = new Validation(snapshot, binding);
        context.VersionsAndProfile();
        context.Definitions();
        context.Mission();
        // Only reference-valid data is admitted to semantic digest verification.
        if (context.Issues.Count == 0 && snapshot.Digest != StartDigest.FromCanonicalSnapshot(canonical))
            context.Add(ValidationCode.DigestMismatch, ["digest"]);
        return new Seq<ValidationIssue>(context.Issues);
    }

    private static ValidationIssue Issue(ValidationCode code, object[] path, string? id = null) =>
        new(code, new Seq<PathPart>(path.Select(p => p is string name ? (PathPart)new PathPart.FieldCase(name) :
            new PathPart.IndexCase(checked((uint)(int)p)))),
            id is null ? Option<IdText>.None : Option<IdText>.Some(new IdText(id)), Option<RuleRef>.None);

    private static object[] At(object[] path, params object[] tail) => [.. path, .. tail];

    private sealed partial class Validation(StartSnapshot start, StartRulesBinding known)
    {
        internal List<ValidationIssue> Issues { get; } = [];
        private readonly Dictionary<UnitTypeId, UnitDefinition> _units = start.UnitDefinitions.ToDictionary(d => d.Id);
        private readonly Dictionary<WeaponTypeId, WeaponDefinition> _weapons = start.Weapons.ToDictionary(d => d.Id);
        private readonly Dictionary<SystemTypeId, SystemDefinition> _systems = start.Systems.ToDictionary(d => d.Id);
        private readonly Dictionary<TerrainId, TerrainDefinition> _terrain = start.Terrain.ToDictionary(d => d.Id);
        private readonly Dictionary<Hex, TerrainCell> _cells = start.Mission.Cells.ToDictionary(c => c.Hex);
        private readonly HashSet<SeatId> _seats = start.Mission.Seats.Select(s => s.Id).ToHashSet();

        internal void Add(ValidationCode code, object[] path, string? id = null) => Issues.Add(Issue(code, path, id));
        private void Require(bool valid, ValidationCode code, object[] path, string? id = null)
        { if (!valid) Add(code, path, id); }

        internal void VersionsAndProfile()
        {
            var actual = start.Versions; var expected = known.Versions;
            CheckVersion(actual.Contract, expected.Contract, ValidationCode.UnsupportedSchemaVersion, ["versions", "contract"]);
            CheckVersion(actual.Content, expected.Content, ValidationCode.UnsupportedSchemaVersion, ["versions", "content"]);
            CheckVersion(actual.Replay, expected.Replay, ValidationCode.UnsupportedSchemaVersion, ["versions", "replay"]);
            CheckVersion(actual.Rules, expected.Rules, ValidationCode.UnsupportedRulesVersion, ["versions", "rules"]);
            CheckVersion(actual.Engine, expected.Engine, ValidationCode.UnsupportedEngineVersion, ["versions", "engine"]);
            var profile = start.Profile; var bound = known.Profile;
            Require(profile.Id == bound.Id, ValidationCode.UnsupportedProfile, ["profile", "id"]);
            Require(profile.Revision == bound.Revision, ValidationCode.UnsupportedProfile, ["profile", "revision"]);
            Require(profile.PhaseOrder.SequenceEqual(bound.PhaseOrder), ValidationCode.UnsupportedProfile, ["profile", "phaseOrder"]);
            Require(profile.CommandKinds.ToHashSet().SetEquals(bound.CommandKinds), ValidationCode.UnsupportedProfile, ["profile", "commandKinds"]);
            Require(profile.Rules.Select(r => r.Id).ToHashSet().SetEquals(bound.Rules.Select(r => r.Id)),
                ValidationCode.UnsupportedProfile, ["profile", "rules"]);
            for (var i = 0; i < profile.Rules.Count; i++) Ref(profile.Rules[i], ["profile", "rules", i], declared: false);
            Policy(profile.Visibility, bound.Visibility, "visibility"); Policy(profile.Los, bound.Los, "los");
            Policy(profile.Path, bound.Path, "path"); Policy(profile.GoalCheck, bound.GoalCheck, "goalCheck");
            Policy(profile.TriggerOrder, bound.TriggerOrder, "triggerOrder");
            if (profile.Clock is ClockPolicy.PerActivationCase clock)
                Require(clock.Allowance.Value > 0, ValidationCode.InvalidValue, ["profile", "clock", "allowance"]);
        }

        private void CheckVersion(VersionId actual, VersionId expected, ValidationCode code, object[] path)
        { if (actual != expected) Add(code, path); }

        private void Policy(RuleRef actual, RuleRef expected, string field)
        {
            Ref(actual, ["profile", field]);
            if (known.Rules.ContainsKey(actual.Id) && actual.Id != expected.Id)
                Add(ValidationCode.UnsupportedProfile, ["profile", field]);
        }

        private void Ref(RuleRef reference, object[] path, bool declared = true)
        {
            if (!known.Rules.TryGetValue(reference.Id, out var bound))
                Add(ValidationCode.UnknownDefinition, At(path, "id"), reference.Id.Value);
            else if (reference.Version != bound.Version)
                Add(ValidationCode.UnsupportedRulesVersion, At(path, "version"), reference.Id.Value);
            if (declared && !start.Profile.Rules.Contains(reference))
                Add(ValidationCode.UnknownDefinition, path, reference.Id.Value);
        }

        // Known data cannot silently alter chosen parameters under the same rules binding.
        private void Bound<T>(T actual, T? expected, object[] path, string id) where T : class
        {
            if (expected is null) { Add(ValidationCode.UnknownDefinition, At(path, "id"), id); return; }
            var a = JsonNode.Parse(ContractJson.SerializeHost(actual))!.AsObject();
            var b = JsonNode.Parse(ContractJson.SerializeHost(expected))!.AsObject();
            foreach (var field in a)
                if (!JsonNode.DeepEquals(field.Value, b[field.Key])) Add(ValidationCode.InvalidValue, At(path, field.Key), id);
        }

        internal void Definitions()
        {
            for (var i = 0; i < start.Weapons.Count; i++)
            {
                var w = start.Weapons[i]; object[] p = ["weapons", i];
                Bound(w, known.Weapons.GetValueOrDefault(w.Id), p, w.Id.Value);
                Ref(w.TargetPolicy, At(p, "targetPolicy")); Ref(w.CombinationPolicy, At(p, "combinationPolicy"));
                Require(w.UsesPerActivation > 0, ValidationCode.InvalidValue, At(p, "usesPerActivation"));
                if (w.Supply is FireSupply.MissionLimitedCase supply) Require(supply.Initial > 0, ValidationCode.InvalidValue, At(p, "supply", "initial"));
                if (w.Delivery is WeaponDelivery.SpotterFireCase spotted) Ref(spotted.Rule, At(p, "delivery", "rule"));
                if (w.Delivery is WeaponDelivery.HexMissileCase missile)
                {
                    Ref(missile.Rule, At(p, "delivery", "rule"));
                    Require(missile.Bands.Count > 0 && missile.Bands[0].Distance == 0, ValidationCode.InvalidValue, At(p, "delivery", "bands"));
                    for (var j = 0; j < missile.Bands.Count; j++)
                        if (j > 0) Require(missile.Bands[j].Distance > missile.Bands[j - 1].Distance, ValidationCode.InvalidValue, At(p, "delivery", "bands", j, "distance"));
                }
            }
            for (var i = 0; i < start.Systems.Count; i++)
            {
                var s = start.Systems[i]; object[] p = ["systems", i];
                Bound(s, known.Systems.GetValueOrDefault(s.Id), p, s.Id.Value); Ref(s.DestructionPolicy, At(p, "destructionPolicy"));
                Require(s.InitialTreads > 0, ValidationCode.InvalidValue, At(p, "initialTreads"));
                Movement(s.Movement, s.InitialTreads, At(p, "movement"));
                for (var j = 0; j < s.Components.Count; j++)
                {
                    object[] c = At(p, "components", j, "slot");
                    if (s.Components[j] is ComponentDefinition.WeaponCase w)
                        Require(_weapons.ContainsKey(w.Slot.WeaponTypeId), ValidationCode.UnknownDefinition, At(c, "weaponTypeId"), w.Slot.WeaponTypeId.Value);
                    if (s.Components[j] is ComponentDefinition.ToolCase t) Ref(t.Slot.Rule, At(c, "rule"));
                    if (s.Components[j] is ComponentDefinition.BayCase bay)
                        Require(start.UnitDefinitions.Any(u => u.CargoPolicy is Option<CargoDefinition>.SomeCase cargo && cargo.Value.Id == bay.Slot.CargoPolicyId),
                            ValidationCode.UnknownDefinition, At(c, "cargoPolicyId"), bay.Slot.CargoPolicyId.Value);
                }
            }
            for (var i = 0; i < start.UnitDefinitions.Count; i++) UnitDefinition(start.UnitDefinitions[i], ["unitDefinitions", i]);
            for (var i = 0; i < start.Terrain.Count; i++)
            {
                var t = start.Terrain[i]; object[] p = ["terrain", i];
                Bound(t, known.Terrain.GetValueOrDefault(t.Id), p, t.Id.Value);
                for (var j = 0; j < t.EntryCosts.Count; j++)
                    if (t.EntryCosts[j].Cost is EntryCost.CostCase cost)
                        Require(cost.Value > 0, ValidationCode.InvalidValue, At(p, "entryCosts", j, "cost", "value"), t.Id.Value);
                for (var j = 0; j < t.Defense.Count; j++)
                {
                    var d = t.Defense[j]; object[] dp = At(p, "defense", j);
                    Require(_units.ContainsKey(d.UnitTypeId), ValidationCode.UnknownDefinition, At(dp, "unitTypeId"), d.UnitTypeId.Value);
                    if (d.Adjustment is DefenseAdjustment.MultiplyCase multiply)
                    {
                        Require(multiply.Factor.Denominator > 0 && multiply.Factor.Numerator > 0, ValidationCode.InvalidValue, At(dp, "adjustment", "factor"));
                        Ref(multiply.RoundingRule, At(dp, "adjustment", "roundingRule"));
                    }
                }
                if (t.EntryEffect is Option<RuleRef>.SomeCase effect) Ref(effect.Value, At(p, "entryEffect", "value"));
            }
        }

        private void UnitDefinition(UnitDefinition u, object[] p)
        {
            Bound(u, known.Units.GetValueOrDefault(u.Id), p, u.Id.Value);
            Movement(u.Movement, null, At(p, "movement"));
            Require(u.GevEligible == (u.Movement is MovementBudget.TwoPhasesCase), ValidationCode.InvalidValue, At(p, "gevEligible"), u.Id.Value);
            for (var j = 0; j < u.Weapons.Count; j++)
                Require(_weapons.ContainsKey(u.Weapons[j].WeaponTypeId), ValidationCode.UnknownDefinition, At(p, "weapons", j, "weaponTypeId"), u.Weapons[j].WeaponTypeId.Value);
            switch (u.Damage)
            {
                case DamageDefinition.SquadsCase d:
                    Require(d.Maximum is >= 1 and <= 3 && u.Category == UnitCategory.Infantry, ValidationCode.InvalidValue, At(p, "damage"));
                    Ref(d.DamageRule, At(p, "damage", "damageRule")); break;
                case DamageDefinition.FixedInfantryCase d:
                    Require(d.InitialStages > 0 && u.Category == UnitCategory.Infantry, ValidationCode.InvalidValue, At(p, "damage"));
                    Ref(d.DamageRule, At(p, "damage", "damageRule")); break;
                case DamageDefinition.DisablingCase d:
                    Require(u.Category is UnitCategory.Vehicle or UnitCategory.Building, ValidationCode.InvalidValue, At(p, "category"));
                    Ref(d.DamageRule, At(p, "damage", "damageRule")); Ref(d.RecoveryRule, At(p, "damage", "recoveryRule")); break;
                case DamageDefinition.SystemCase d:
                    Require(u.Category == UnitCategory.System && u.Defense is DefenseModel.ByComponentCase, ValidationCode.InvalidValue, At(p, "damage"));
                    if (!_systems.TryGetValue(d.SystemTypeId, out var system)) Add(ValidationCode.UnknownDefinition, At(p, "damage", "systemTypeId"), d.SystemTypeId.Value);
                    else Slots(u, system, p);
                    break;
            }
            Require((u.SetupCost is SetupCost.PerInitialSquadCase) == (u.Damage is DamageDefinition.SquadsCase), ValidationCode.InvalidValue, At(p, "setupCost"));
            if (u.CargoPolicy is Option<CargoDefinition>.SomeCase cargo)
            {
                var c = cargo.Value; object[] cp = At(p, "cargoPolicy", "value");
                Require(c.Capacity > 0 && c.AllowedTypes.Count > 0, ValidationCode.InvalidValue, cp);
                for (var j = 0; j < c.AllowedTypes.Count; j++)
                    Require(_units.ContainsKey(c.AllowedTypes[j]), ValidationCode.UnknownDefinition, At(cp, "allowedTypes", j), c.AllowedTypes[j].Value);
                Ref(c.CostRule, At(cp, "costRule")); Ref(c.MixRule, At(cp, "mixRule")); Ref(c.TransferRule, At(cp, "transferRule"));
                Ref(c.FireRule, At(cp, "fireRule")); Ref(c.LossRule, At(cp, "lossRule"));
            }
            if (u.Engineering is Option<EngineeringDefinition>.SomeCase engineering)
            {
                var e = engineering.Value; object[] ep = At(p, "engineering", "value"); Ref(e.Rule, At(ep, "rule"));
                Require(e.Material.Initial <= e.Material.Maximum, ValidationCode.InvalidValue, At(ep, "material", "initial"));
                if (e.Tools is ToolRequirement.AtLeastCase tools)
                {
                    var slots = u.Damage is DamageDefinition.SystemCase sd && _systems.TryGetValue(sd.SystemTypeId, out var sys)
                        ? sys.Components.OfType<ComponentDefinition.ToolCase>().Select(t => t.Slot.Id).ToHashSet() : [];
                    Require(tools.Minimum > 0 && tools.Minimum <= tools.Eligible.Count, ValidationCode.InvalidValue, At(ep, "tools", "minimum"));
                    for (var j = 0; j < tools.Eligible.Count; j++)
                        Require(slots.Contains(tools.Eligible[j]), ValidationCode.UnknownDefinition, At(ep, "tools", "eligible", j), tools.Eligible[j].Value);
                }
            }
        }

        private void Slots(UnitDefinition u, SystemDefinition system, object[] p)
        {
            var slots = system.Components.OfType<ComponentDefinition.WeaponCase>().Select(c => c.Slot).ToArray();
            foreach (var ability in u.Weapons)
                Require(slots.Count(s => s.AbilityId == ability.Id && s.WeaponTypeId == ability.WeaponTypeId) == 1,
                    ValidationCode.InvalidValue, At(p, "weapons"), ability.Id.Value);
            foreach (var slot in slots)
                Require(u.Weapons.Count(a => a.Id == slot.AbilityId && a.WeaponTypeId == slot.WeaponTypeId) == 1,
                    ValidationCode.InvalidValue, At(p, "damage"), slot.AbilityId.Value);
            Require(u.Movement == system.Movement, ValidationCode.InvalidValue, At(p, "movement"));
            if (u.CargoPolicy is Option<CargoDefinition>.SomeCase cargo)
                foreach (var bay in system.Components.OfType<ComponentDefinition.BayCase>())
                    Require(bay.Slot.CargoPolicyId == cargo.Value.Id, ValidationCode.UnknownDefinition, At(p, "cargoPolicy"), bay.Slot.CargoPolicyId.Value);
        }

        private void Movement(MovementBudget movement, uint? maximum, object[] path)
        {
            if (movement is MovementBudget.OnePhaseCase one) Require(one.Movement > 0, ValidationCode.InvalidValue, At(path, "movement"));
            if (movement is MovementBudget.TwoPhasesCase two) Require(two.Movement > 0 && two.Gev > 0, ValidationCode.InvalidValue, path);
            if (movement is not MovementBudget.ByTreadsCase tread) return;
            Require(tread.Bands.Count > 0, ValidationCode.InvalidValue, At(path, "bands"));
            ulong next = 0;
            foreach (var (band, j) in tread.Bands.Select((band, index) => (band, index)).OrderBy(b => b.band.Minimum))
            {
                Require(band.Minimum == next && band.Maximum >= band.Minimum, ValidationCode.InvalidValue, At(path, "bands", j));
                next = (ulong)band.Maximum + 1;
            }
            if (maximum is { } max) Require(next == (ulong)max + 1, ValidationCode.InvalidValue, At(path, "bands"));
        }
    }
}
