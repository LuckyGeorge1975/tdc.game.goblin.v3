using Goblin.Contracts;
using Goblin.Rules.Validation;

namespace Goblin.Rules.Tests.Validation;

// Test-only reference catalogue, DP-01..12 / MOV-REST @ approved 8ac297c.
// Descriptive rule/ability/slot/repair IDs below are fixture identifiers, NOT a new product rule package.
// The reference is composed separately from each candidate: a candidate never authorizes itself.
internal static class StartFixture
{
    internal static readonly SeatId A = new("A"), B = new("B");
    internal static RuleRef Rule(string id) => new(new RuleId(id), new VersionId("r1"));
    internal static Seq<T> S<T>(params T[] items) => new(items);
    internal static UnitTypeId Type(int n) => new($"U{n:00}");
    internal static StartSnapshot Seal(StartSnapshot s) => s with { Digest = StartDigest.Compute(s) };
    internal static StartSnapshot Mission(StartSnapshot s, MissionDefinition m) => Seal(s with { Mission = m });
    internal static InitialUnit Unit(string id, int type, SeatId seat, int q, int r = 0, uint? squads = null) =>
        new(new UnitId(id), Type(type), seat, new InitialPlacement.MapCellCase(new Hex(q, r)), squads is { } n ? Option<uint>.Some(n) : Option<uint>.None);
    internal static InitialUnit Carried(string id, int type, string carrier, uint? squads = null, string? bay = null) =>
        Unit(id, type, A, 0, squads: squads) with
        {
            Placement = new InitialPlacement.CarriedByCase(new UnitId(carrier),
            bay is null ? new MountRef.OpenDeckCase() : new MountRef.DroneBayCase(new ComponentId(bay)))
        };
    internal static ReinforcementWave Wave(string id = "wave", string unit = "reserve", int type = 5) =>
        new(new WaveId(id), A, new ActivationRef(A, 1), new WaveRelease.ByTriggerCase(),
            S(new WaveUnit(Unit(unit, type, A, 0) with { Placement = new InitialPlacement.WaveEntryCase() }, S(new Hex(6, 0), new Hex(7, 0)))));
    internal static MissionTrigger Trigger(string id = "trigger") => new(new TriggerId(id), ConditionMode.All,
        S<TriggerCondition>(new TriggerCondition.AtActivationCase(new ActivationRef(A, 3), Boundary.BeforeActivation)),
        S<TriggerAction>(new TriggerAction.RemoveTurnLimitCase()), Rule("triggers.once"), TriggerRepeat.Once);
    internal static StartRulesBinding Bind(StartSnapshot reference) => new(reference, Type(23), Type(14), Rule("fire.treads"));
    internal static StartSnapshot Create()
    {
        var rules = new[] {"visibility.open","los.strict","path.cost-lex","goal.standard","triggers.once",
            "damage.squads","damage.fixed","damage.disable","recover.specific","destruct.system","fire.target",
            "fire.combine","fire.ap-target","fire.no-combine","fire.spotter","fire.area","fire.treads","engineering.standard",
            "cargo.cost","cargo.forge-cost","cargo.mix","cargo.transfer","cargo.fire","cargo.loss","round.integer","terrain.hazard"};
        var profile = new RuleProfile(new ProfileId("goblin.open-complete.v1"), new VersionId("r1"), new(rules.Select(Rule)),
            Rule("visibility.open"), S(Phase.Movement, Phase.Fire, Phase.Gev), Rule("los.strict"), Rule("path.cost-lex"), Rule("goal.standard"),
            new ClockPolicy.NoClockCase(), new(Enum.GetValues<CommandKind>()), Rule("triggers.once"));
        var weapons = new List<WeaponDefinition>(); var systems = new List<SystemDefinition>(); var units = new List<UnitDefinition>();
        // DP-01 / PTS-01..03. S entries below are replaced with CurrentSquads, not fixed A/D.
        uint[] attack = { 0, 0, 1, 3, 1, 4, 2, 6, 6, 6, 2, 1, 1, 6, 2, 1, 2, 1, 0, 0, 0, 0, 1, 0, 0, 1, 1 };
        uint[] range = { 0, 0, 3, 4, 1, 2, 2, 3, 8, 6, 2, 2, 2, 8, 8, 1, 1, 1, 0, 0, 0, 0, 1, 0, 0, 2, 2 };
        uint[] defense = { 0, 0, 3, 2, 1, 3, 2, 5, 1, 2, 2, 1, 2, 2, 1, 1, 2, 1, 0, 2, 0, 0, 2, 5, 4, 3, 2 };
        uint[] move = { 0, 0, 3, 2, 2, 3, 3, 3, 0, 1, 4, 4, 3, 1, 0, 2, 2, 2, 0, 0, 0, 0, 2, 0, 0, 1, 2 };
        uint[] price = { 0, 90, 6, 6, 2, 6, 3, 18, 12, 12, 6, 3, 6, 18, 6, 3, 9, 3, 36, 3, 150, 48, 4, 6, 4, 3, 3 };
        WeaponTypeId Weapon(string id, uint a, uint r, uint? componentD = null, bool ap = false, bool limited = false, bool spotter = false, bool area = false, bool squads = false)
        {
            var wid = new WeaponTypeId(id);
            weapons.Add(new(wid, squads ? new Magnitude.CurrentSquadsCase() : new Magnitude.ConstantCase(a), r, 1,
                limited ? new FireSupply.MissionLimitedCase(1) : new FireSupply.MissionUnlimitedCase(), Rule(ap ? "fire.ap-target" : "fire.target"),
                Rule(area ? "fire.no-combine" : "fire.combine"), componentD is { } d ? Option<uint>.Some(d) : Option<uint>.None,
                area ? new WeaponDelivery.HexMissileCase(Rule("fire.area"), S(new BlastBand(0, new Magnitude.ConstantCase(6)), new BlastBand(1, new Magnitude.ConstantCase(3)))) :
                spotter ? new WeaponDelivery.SpotterFireCase(Rule("fire.spotter")) : new WeaponDelivery.DirectFireCase()));
            return wid;
        }
        var main = Weapon("system-main", 4, 3, 4); var side = Weapon("system-side", 3, 2, 3);
        var rocket = Weapon("system-rocket", 6, 5, 3, limited: true); var ap = Weapon("system-ap", 1, 1, 1, ap: true);
        for (var n = 1; n <= 26; n++)
        {
            var isSystem = n is 1 or 18 or 20 or 21; var isInf = n is 4 or 15 or 16 or 17 or 22;
            var squads = n is 4 or 15; var skimmer = n is 2 or 10 or 11 or 12 or 26; var gev = n is 2 or 10 or 11 or 12;
            var category = isSystem ? UnitCategory.System : isInf ? UnitCategory.Infantry : n is 19 or 23 or 24 ? UnitCategory.Building : UnitCategory.Vehicle;
            var abilities = new List<AbilityDefinition>(); var components = new List<ComponentDefinition>();
            MovementBudget movement = move[n] == 0 ? new MovementBudget.NoMoveCase() : gev ? new MovementBudget.TwoPhasesCase(move[n], n is 10 or 11 ? 3u : 2u) : new MovementBudget.OnePhaseCase(move[n]);
            DamageDefinition damage = isInf ? squads ? new DamageDefinition.SquadsCase(3, Rule("damage.squads")) : new DamageDefinition.FixedInfantryCase(2, Rule("damage.fixed")) :
                new DamageDefinition.DisablingCase(Rule("damage.disable"), Rule("recover.specific"));
            if (isSystem)
            {
                uint treads = n == 20 ? 60u : n == 21 ? 30u : 45u; var step = treads / 3;
                // Preserve table priority order; coverage checking must not sort the input itself.
                movement = new MovementBudget.ByTreadsCase(S(new TreadBand(2 * step + 1, treads, 3), new TreadBand(step + 1, 2 * step, 2), new TreadBand(1, step, 1), new TreadBand(0, 0, 0)));
                void Slots(string kind, int count, WeaponTypeId wid)
                {
                    for (var k = 0; k < count; k++) { var id = $"{kind}-{k}"; var aid = new AbilityId(id); abilities.Add(new(aid, wid)); components.Add(new ComponentDefinition.WeaponCase(new(new ComponentId(id), wid, aid))); }
                }
                Slots("main", n == 18 ? 0 : n == 20 ? 2 : 1, main); Slots("side", n == 18 ? 0 : n == 20 ? 6 : n == 21 ? 2 : 4, side);
                Slots("rocket", n == 18 || n == 21 ? 0 : n == 20 ? 6 : 2, rocket); Slots("ap", n == 18 ? 2 : n == 20 ? 12 : n == 21 ? 4 : 8, ap);
                if (n == 18) for (var k = 0; k < 2; k++) components.Add(new ComponentDefinition.ToolCase(new(new ComponentId($"tool-{k}"), Rule("engineering.standard"), 3)));
                if (n == 18) for (var k = 0; k < 2; k++) components.Add(new ComponentDefinition.BayCase(new(new ComponentId($"bay-{k}"), new CargoPolicyId("forge"), 2)));
                var sid = new SystemTypeId($"system-{n}"); systems.Add(new(sid, treads, new(components), movement, Rule("destruct.system"))); damage = new DamageDefinition.SystemCase(sid);
            }
            else if (n == 7)
            {
                var main7 = Weapon("siege-main", 3, 3); var ap7 = Weapon("siege-ap", 1, 1, ap: true);
                abilities.AddRange([new(new AbilityId("main-0"), main7), new(new AbilityId("main-1"), main7), new(new AbilityId("ap-0"), ap7), new(new AbilityId("ap-1"), ap7)]);
            }
            else if (attack[n] > 0) abilities.Add(new(new AbilityId("fire"), Weapon($"weapon-{n}", attack[n], range[n], limited: n == 13, spotter: n is 8 or 9, area: n == 13, squads: squads)));
            Option<CargoDefinition> cargo = Option<CargoDefinition>.None;
            if (n is 12 or 18) cargo = Option<CargoDefinition>.Some(new(new CargoPolicyId(n == 12 ? "deck" : "forge"),
                n == 12 ? S(Type(4), Type(15), Type(16), Type(17), Type(22), Type(14)) : S(Type(14)), n == 12 ? 3u : 2u,
                Rule(n == 12 ? "cargo.cost" : "cargo.forge-cost"), Rule("cargo.mix"), Rule("cargo.transfer"), Rule("cargo.fire"), Rule("cargo.loss")));
            Option<EngineeringDefinition> engineering = Option<EngineeringDefinition>.None;
            if (n is 16 or 18) engineering = Option<EngineeringDefinition>.Some(new(Rule("engineering.standard"), new(n == 16 ? 3u : 6u, n == 16 ? 3u : 6u),
                n == 16 ? new ToolRequirement.NoToolCase() : new ToolRequirement.AtLeastCase(1, S(new ComponentId("tool-0"), new ComponentId("tool-1")))));
            units.Add(new(Type(n), isSystem ? MovementKind.System : n == 15 ? MovementKind.AmphibiousInfantry : isInf ? MovementKind.Infantry : skimmer ? MovementKind.Skimmer : move[n] == 0 ? MovementKind.Fixed : MovementKind.Tracked,
                movement, gev, damage, new(abilities), new RepairClassId("fixture-repair"), cargo,
                isSystem ? new DefenseModel.ByComponentCase() : new DefenseModel.ScalarCase(squads ? new Magnitude.CurrentSquadsCase() : new Magnitude.ConstantCase(defense[n])), engineering, category,
                n == 15 ? TerrainAccess.Amphibious : skimmer ? TerrainAccess.Skimmer : TerrainAccess.Land,
                squads ? new SetupCost.PerInitialSquadCase(price[n]) : new SetupCost.PerUnitCase(price[n])));
        }
        var terrain = new List<TerrainDefinition>();
        foreach (var ground in Enum.GetValues<GroundKind>())
        {
            var water = ground is GroundKind.Water or GroundKind.River; var rough = ground is GroundKind.Forest or GroundKind.Rubble or GroundKind.Mountain or GroundKind.Ridge or GroundKind.Urban;
            var costs = Enum.GetValues<MovementKind>().Select(kind => new MovementCostEntry(kind,
                kind == MovementKind.Fixed || water && kind is not (MovementKind.Skimmer or MovementKind.AmphibiousInfantry) ? new EntryCost.ImpassableCase() :
                new EntryCost.CostCase(rough || ground is GroundKind.Marsh or GroundKind.Crater && kind != MovementKind.Skimmer ? 2u : 1u)));
            var cover = units.Select(u =>
            {
                var factor = ground == GroundKind.Urban ? u.Category == UnitCategory.Infantry ? 3 : 2 :
                u.Category == UnitCategory.Infantry && ground is GroundKind.Forest or GroundKind.Rubble or GroundKind.Marsh or GroundKind.Mountain or GroundKind.Ridge or GroundKind.Crater or GroundKind.FieldPosition ? 2 : 1;
                return new DefenseEntry(u.Id, factor == 1 ? new DefenseAdjustment.UnchangedCase() : new DefenseAdjustment.MultiplyCase(new Rational(factor, 1), Rule("round.integer")));
            });
            terrain.Add(new(new TerrainId(ground.ToString()), new(costs), new(cover), rough,
                ground is GroundKind.Forest or GroundKind.Marsh or GroundKind.Rubble or GroundKind.Urban ? Option<RuleRef>.Some(Rule("terrain.hazard")) : Option<RuleRef>.None, ground));
        }
        var cells = from r in Enumerable.Range(0, 6) from q in Enumerable.Range(0, 8) select new TerrainCell(new(q, r), new TerrainId("Open"), false);
        var mission = new MissionDefinition(new MissionId("fixture"), S(new SeatDefinition(A, new RoleId("attacker")), new SeatDefinition(B, new RoleId("defender"))), A, new(cells),
            S(Unit("attacker", 5, A, 0), Unit("defender", 5, B, 2), Unit("core", 23, B, 4)), new GoalDefinition.CoreCase(new GoalId("goal"), A, B, new UnitId("core")),
            Option<MissionTurnLimit>.None, Seq<ReinforcementWave>.Empty, Seq<MissionTrigger>.Empty, Seq<ForceBudget>.Empty);
        return Seal(new(new(new("goblin.contracts.v1"), new("goblin.rules.v1"), new("goblin.rules-engine.v1"), new("goblin.content.v1"), new("goblin.replay.v1")), profile, mission, new(units), new(weapons), new(systems), new(terrain), new Digest(new string('0', 64))));
    }
}
