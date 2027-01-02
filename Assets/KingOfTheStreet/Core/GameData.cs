using System;

namespace KingOfTheStreet.Core
{
    // Mirrors Resources/Data/balance.json. Public fields because Unity's JsonUtility only reads fields.

    [Serializable]
    public sealed class GameData
    {
        public RunData run;
        public TroopData[] troops;
        public EnemyData[] enemies;
        public VariantData[] variants;
        public PatternData[] patterns;
        public PhaseData[] phases;
        /// <summary>What comes after the last phase, if the player goes on.</summary>
        public EndlessData endless;
        public TutorialData tutorial;
        public AbilityData[] abilities;
        public RankingData ranking = new RankingData();
        /// <summary>The other looks that a cat can have.</summary>
        public SkinData[] skins = new SkinData[0];

        /// <summary>The same game with the phase of the tutorial as the only one, and without what the tutorial does not teach.</summary>
        internal GameData ForTutorial()
        {
            var data = (GameData)MemberwiseClone();
            data.phases = new[] { tutorial.phase };
            data.run = run.ForTutorial();
            return data;
        }

        public TroopData Troop(string id) =>
            Array.Find(troops, t => t.id == id) ?? throw new ArgumentException("Unknown troop: " + id);

        /// <summary>Null for one that this version of the game does not have.</summary>
        public SkinData Skin(string id) => Array.Find(skins, s => s.id == id);

        public EnemyData Enemy(string id) =>
            Array.Find(enemies, e => e.id == id) ?? throw new ArgumentException("Unknown enemy: " + id);

        /// <summary>The place of a phase in a run. The endless mode comes last. Negative for an unknown one.</summary>
        public int OrderOf(string phase) =>
            endless?.phase != null && endless.phase.id == phase ? phases.Length : Array.FindIndex(phases, p => p.id == phase);

        /// <summary>Where a wave of a whole run is, counted from 1 through every phase and then the endless mode: its phase and its number there.</summary>
        public (PhaseData phase, int wave) PhaseOf(int wave)
        {
            foreach (PhaseData phase in phases)
            {
                if (wave <= phase.waves.Length)
                    return (phase, wave);
                wave -= phase.waves.Length;
            }
            return (endless.phase, wave);
        }

        public PhaseData Phase(string id) =>
            Array.Find(phases, p => p.id == id) ?? throw new ArgumentException("Unknown phase: " + id);

        /// <summary>The enemies of the waves of any phase, bosses aside, and the ones that come out of them.</summary>
        public EnemyData[] CommonEnemies()
        {
            bool Comes(EnemyData enemy) => Array.Exists(phases, p => p.enemies != null && Array.Exists(p.enemies, e => e.enemy == enemy.id));
            return Array.FindAll(enemies, e => Comes(e) || Array.Exists(enemies, from => Comes(from) && (from.insideEnemy == e.id || from.eggEnemy == e.id)));
        }

        /// <summary>The bosses of all phases.</summary>
        public EnemyData[] Bosses() => Array.FindAll(enemies, e => Array.Exists(phases, p => Array.IndexOf(p.bosses, e.id) >= 0));

        /// <summary>The special kinds of a common enemy.</summary>
        public VariantData[] VariantsOf(EnemyData enemy) => enemy.neverVariant
            ? new VariantData[0]
            : Array.FindAll(variants, v => v.IsForAll || Array.IndexOf(v.enemies, enemy.id) >= 0);

        /// <summary>The special kinds that a boss can be in the endless mode. None of them flies high.</summary>
        public VariantData[] BossVariants() => Array.FindAll(variants, v => v.IsForAll && !v.fliesHigh);

        /// <summary>Null when the troop has no active ability.</summary>
        public AbilityData AbilityOf(TroopData troop) => string.IsNullOrEmpty(troop.ability)
            ? null
            : Array.Find(abilities, a => a.id == troop.ability) ?? throw new ArgumentException("Unknown ability: " + troop.ability);
    }

    /// <summary>The first lesson. See <see cref="Tutorial"/>.</summary>
    [Serializable]
    public sealed class TutorialData
    {
        /// <summary>The first cat that the player places, and whose first upgrade they get.</summary>
        public string troop;
        /// <summary>The variants that stop the run to tell about them.</summary>
        public string fast;
        public string tough;
        /// <summary>Enemies that the player sees weakened before the upgrade, at least.</summary>
        public int watched;
        /// <summary>In cells: a troop has to reach this much of the road, so that nobody places one where it is of no use.</summary>
        public float leastRoad;
        /// <summary>Its map, which is always the same, and its waves, enemy by enemy. It borrows the look and the music of the phase with its id.</summary>
        public PhaseData phase;
    }

    [Serializable]
    public sealed class RunData
    {
        internal RunData ForTutorial()
        {
            var run = (RunData)MemberwiseClone();
            run.propMoveWaves = new int[0];
            run.phaseReward = 0;
            return run;
        }

        public int gridWidth;
        public int gridHeight;
        public int maxEscaped;
        public int startingMoney;
        public int phaseReward;
        /// <summary>Seconds before the first wave of a phase. Placing a troop starts it at once.</summary>
        public float phaseDelay;
        /// <summary>Seconds without touching anything after which a phase starts by itself, with any cat on the map.</summary>
        public float autoStartDelay;
        public float waveDelay;
        /// <summary>Added to every range, so that ranges count from the edge of the troop's cell.</summary>
        public float rangeOffset;
        /// <summary>In cells: how much a prop hides around its centre.</summary>
        public float propRadius;
        /// <summary>From 0 to 1: how much of what was spent on a troop comes back when it is sold.</summary>
        public float sellShare;
        /// <summary>Points that a type of troop earns each time that one of its troops attacks, without upgrades.</summary>
        public float experiencePerAttack;
        /// <summary>From 0 to 1: share of those points that every troop earns while there are two on the map.</summary>
        public float experienceWithTwo;
        /// <summary>From 0 to 1: multiplies that share for each troop from the third one on.</summary>
        public float experienceWithMore;
        /// <summary>From 0 to 1: the share never goes below this.</summary>
        public float experienceFloor;
        /// <summary>Seconds between the shots of a burst.</summary>
        public float burstInterval;
        /// <summary>From 0 to 1: chance of finding a new cat when the player enters a phase that has some left.</summary>
        public float unlockChance;
        /// <summary>The entry that finds one for certain, if none of the ones before did.</summary>
        public int unlockEntries;
        /// <summary>How many troops of a type can have the last upgrade of the same branch at once. Without it, there is no limit.</summary>
        public int maxedPerBranch;
        /// <summary>In cells: how close a pushed enemy has to come to another one to bump into it.</summary>
        public float bumpDistance;
        /// <summary>The height of the way of the cats that fly, as a share of its width.</summary>
        public float circuitHeight;
        /// <summary>The waves of each phase, counting from 1, in which the player may move one prop.</summary>
        public int[] propMoveWaves;

        /// <summary>
        /// Version of the maps and waves, which every seed carries inside. Raise it when a change in the rules or in this file gives
        /// another run for the same seed: a test warns about it.
        /// </summary>
        public int generation;
        public DifficultyData difficulty;

        /// <summary>
        /// From 0 to 1: the part of its points that every troop earns. Each troop on the map, of any type, lowers it.
        /// The player is not told about it.
        /// </summary>
        public float ExperienceShare(int troopsOnMap) => troopsOnMap <= 1
            ? 1f
            : Math.Max(experienceFloor, experienceWithTwo * (float)Math.Pow(experienceWithMore, troopsOnMap - 2));
    }

    /// <summary>How the difficulty of a map is worked out. With the usual values it is 50.</summary>
    [Serializable]
    public sealed class DifficultyData
    {
        /// <summary>In cells: how far a cat sees when the map is measured.</summary>
        public float sight;
        /// <summary>How many of the cells that reach most road count as good.</summary>
        public int goodCells;
        public float usualLength;
        public float usualHidden;
        public float usualFold;
        /// <summary>Points for each cell that the road is shorter.</summary>
        public float perCell;
        /// <summary>Points if the props hid the whole road.</summary>
        public float perHidden;
        /// <summary>Points for losing all the turns.</summary>
        public float perFold;
    }

    /// <summary>What the map of a phase can have, besides its road.</summary>
    [Serializable]
    public sealed class SceneryData
    {
        /// <summary>Their prefabs in the Catalog of the scene.</summary>
        public string[] props;
        public int minProps;
        public int maxProps;
        public int minLakes;
        public int maxLakes;
        /// <summary>From 0 to 1.</summary>
        public float riverChance;
        /// <summary>Fewest water cells with road beside them, so that water troops are of use.</summary>
        public int minWaterSpots;
    }

    [Serializable]
    public sealed class TroopData
    {
        public const string TargetAll = "all";
        public const string TargetFirst = "first";
        public const string TargetNearest = "nearest";
        /// <summary>The one with most health left. It keeps it for as long as it can reach it.</summary>
        public const string TargetStrongest = "strongest";

        public string id;
        /// <summary>Code of its name in Resources/Texts.</summary>
        public string nameKey;
        /// <summary>Code of a line that says what it does. Only the cats that the player has to find need it.</summary>
        public string detailKey;
        /// <summary>The phase where the player finds it. Empty for the ones that they have from the start.</summary>
        public string unlockPhase;
        public int cost;
        public float damage;
        /// <summary>Seconds between attacks.</summary>
        public float attackInterval;
        /// <summary>In cells.</summary>
        public float range;
        public string target;
        /// <summary>In cells, around the enemy that is hit. Zero means that nobody else is.</summary>
        public float splashRadius;
        /// <summary>Most enemies hurt by one hit with splash, counting its target. Zero means no limit.</summary>
        public int splashTargets;
        /// <summary>Cells per second. Zero means that the attack lands at once.</summary>
        public float projectileSpeed;
        /// <summary>What it throws: an id in the Catalog of the scene.</summary>
        public string projectile;
        /// <summary>It only fits on water. The others only fit on land.</summary>
        public bool onWater;
        /// <summary>Whether its attacks reach the enemies that fly high.</summary>
        public bool reachesHigh;
        /// <summary>From 0 to 1: the speed that its hit takes away.</summary>
        public float slow;
        /// <summary>Seconds that the slowness lasts.</summary>
        public float slowTime;
        /// <summary>How many more enemies are slowed by the stain that its hit leaves. Zero means no stain.</summary>
        public int stainTargets;
        /// <summary>In cells.</summary>
        public float stainRadius;
        /// <summary>Seconds until the stain dries, even if few enemies stepped on it.</summary>
        public float stainTime;
        /// <summary>Damage per second to the enemies while they are slowed by it.</summary>
        public float slowDamage;
        /// <summary>Damage per second of the burn that its hit leaves.</summary>
        public float burn;
        /// <summary>The same, as a share of <see cref="damage"/>. Both add up.</summary>
        public float burnShare;
        /// <summary>Seconds that the burn lasts.</summary>
        public float burnTime;
        /// <summary>Shots of each attack. Zero and one are the same.</summary>
        public int burst;
        /// <summary>In cells: how far back its hit sends an enemy.</summary>
        public float push;
        /// <summary>Seconds before the same enemy can be pushed again, by any troop.</summary>
        public float pushInterval;
        /// <summary>Damage to the enemy that a pushed one bumps into.</summary>
        public float pushImpact;
        /// <summary>
        /// It throws a ball that rolls along the road, against the enemies, and hits all of them once. Then
        /// <see cref="range"/> is how far it rolls, and it only fits beside the road.
        /// </summary>
        public bool rolls;
        /// <summary>With 0.2, the troops within its range attack 20 % faster. If several reach a troop, the best one counts.</summary>
        public float haste;
        /// <summary>In cells: what it adds to the range of the troops within its own.</summary>
        public float rangeBonus;
        /// <summary>The troops within its range, itself included, do not get distracted.</summary>
        public bool keepsAwake;
        /// <summary>With 0.5, each second on the same enemy adds 50 % of <see cref="damage"/> to each attack.</summary>
        public float ramp;
        /// <summary>The most that <see cref="ramp"/> adds.</summary>
        public float rampMax;
        /// <summary>Enemies that it attacks at the same time, with a ramp for each. Zero and one are the same.</summary>
        public int beams;
        /// <summary>It stays in the air: it flies over the props, which do not stop it from seeing, and only its base needs a free cell.</summary>
        public bool flies;
        /// <summary>
        /// In cells: how far it goes from the centre of its way, or from its base on the water. Its range moves with it. Zero
        /// for the ones that stay where they are placed.
        /// </summary>
        public float circuit;
        /// <summary>Cells per second along its way.</summary>
        public float moveSpeed;
        /// <summary>In cells: how far from its base the player can take the centre of its way.</summary>
        public float leash;
        /// <summary>In cells: how far from the line to its target its hit reaches everyone, to the end of its range. Zero hits only the target.</summary>
        public float jet;
        /// <summary>With 0.2, the enemies that it wets take 20 % more damage from any troop. It does not add up.</summary>
        public float wet;
        /// <summary>Seconds that the enemies stay wet.</summary>
        public float wetTime;
        /// <summary>Most enemies in each attack, from the one furthest ahead. It lifts them and leaves them farther back, except the bosses. Zero for the troops that do not lift.</summary>
        public int lifts;
        /// <summary>In cells: how far back it leaves them.</summary>
        public float liftBack;
        /// <summary>Seconds that they are in the air.</summary>
        public float liftTime;
        /// <summary>Seconds before the same enemy can be lifted again, by any troop.</summary>
        public float liftInterval;
        /// <summary>Id of its active ability. Empty means none.</summary>
        public string ability;
        /// <summary>Points of experience that its type spends to unlock one upgrade of each tier, in one branch.</summary>
        public int[] experienceCosts;
        /// <summary>The branches that cost more or less than <see cref="experienceCosts"/>. The others cost just that.</summary>
        public BranchCost[] branchCosts;
        public UpgradeData[] upgrades;

        /// <summary>How many upgrades it has. See <see cref="PhaseData.boostLevel"/>.</summary>
        [NonSerialized] internal int Level;

        /// <summary>It never attacks: it makes the others attack faster.</summary>
        public bool IsSupport => haste > 0f;

        /// <summary>It goes round and round, and leaves a base where it was placed.</summary>
        public bool Moves => circuit > 0f;

        /// <summary>Before what its branch changes.</summary>
        public int ExperienceFor(int tier) => experienceCosts[tier - 1];

        public int ExperienceFor(UpgradeData upgrade)
        {
            foreach (BranchCost cost in branchCosts ?? new BranchCost[0])
                if (cost.branch == upgrade.branch)
                    return (int)Math.Round(ExperienceFor(upgrade.tier) * (double)cost.share);
            return ExperienceFor(upgrade.tier);
        }

        internal TroopData Copy() => (TroopData)MemberwiseClone();

        internal void Apply(StatChange change)
        {
            switch (change.stat)
            {
                case nameof(damage): damage = change.value; break;
                case nameof(attackInterval): attackInterval = change.value; break;
                case nameof(range): range = change.value; break;
                case nameof(target): target = change.text; break;
                case nameof(splashRadius): splashRadius = change.value; break;
                case nameof(splashTargets): splashTargets = (int)change.value; break;
                case nameof(projectileSpeed): projectileSpeed = change.value; break;
                case nameof(projectile): projectile = change.text; break;
                case nameof(slow): slow = change.value; break;
                case nameof(slowTime): slowTime = change.value; break;
                case nameof(slowDamage): slowDamage = change.value; break;
                case nameof(burn): burn = change.value; break;
                case nameof(burnShare): burnShare = change.value; break;
                case nameof(burnTime): burnTime = change.value; break;
                case nameof(burst): burst = (int)change.value; break;
                case nameof(push): push = change.value; break;
                case nameof(pushInterval): pushInterval = change.value; break;
                case nameof(pushImpact): pushImpact = change.value; break;
                case nameof(haste): haste = change.value; break;
                case nameof(rangeBonus): rangeBonus = change.value; break;
                case nameof(keepsAwake): keepsAwake = change.value > 0f; break;
                case nameof(ramp): ramp = change.value; break;
                case nameof(rampMax): rampMax = change.value; break;
                case nameof(beams): beams = (int)change.value; break;
                case nameof(reachesHigh): reachesHigh = change.value > 0f; break;
                case nameof(circuit): circuit = change.value; break;
                case nameof(moveSpeed): moveSpeed = change.value; break;
                case nameof(jet): jet = change.value; break;
                case nameof(wet): wet = change.value; break;
                case nameof(wetTime): wetTime = change.value; break;
                case nameof(lifts): lifts = (int)change.value; break;
                case nameof(liftBack): liftBack = change.value; break;
                case nameof(ability): ability = change.text; break;
                default: throw new ArgumentException("Unknown stat: " + change.stat);
            }
        }
    }

    /// <summary>How much experience the upgrades of one branch cost, compared with the usual.</summary>
    [Serializable]
    public sealed class BranchCost
    {
        public string branch;
        /// <summary>With 0.85, they cost 15 % less.</summary>
        public float share;
    }

    /// <summary>
    /// One of the improvements of a troop. Tiers 1 and 2 are common, and from the third one on they belong to a branch.
    /// Its picture is in the prefab of the troop.
    /// </summary>
    [Serializable]
    public sealed class UpgradeData
    {
        public const int MaxTier = 5;
        public const int FirstBranchTier = 3;

        public int tier;
        /// <summary>"a", "b" or "c". Empty in the common tiers.</summary>
        public string branch;
        public int cost;
        /// <summary>
        /// Points for each attack of a troop from this upgrade until the next one. They grow with the tier, and more in the
        /// branches that attack less, so that every branch takes a similar number of runs.
        /// </summary>
        public float experience;
        /// <summary>Code of its description in Resources/Texts, which receives the value of each change, in order.</summary>
        public string textKey;
        public StatChange[] changes;

        public string Id => tier + branch;
    }

    /// <summary>A new value for one of the fields of <see cref="TroopData"/>.</summary>
    [Serializable]
    public sealed class StatChange
    {
        public string stat;
        public float value;
        /// <summary>Instead of <see cref="value"/>, in the fields that hold a word.</summary>
        public string text;
    }

    /// <summary>Something that a troop does when the player asks for it.</summary>
    [Serializable]
    public sealed class AbilityData
    {
        /// <summary>It lands on the enemy nearest to the troop, wherever it is.</summary>
        public const string AimNearest = "nearest";
        /// <summary>The player chooses where it lands.</summary>
        public const string AimPoint = "point";
        /// <summary>The usual attack of the troop, at every enemy on the map.</summary>
        public const string AimEveryone = "everyone";
        /// <summary>A ball that rolls along the whole road, from the food to the start.</summary>
        public const string AimRoad = "road";
        /// <summary>The enemy furthest ahead, wherever it is, goes back.</summary>
        public const string AimFirst = "first";
        /// <summary>All the troops: they wake up, and attack faster for a while.</summary>
        public const string AimTroops = "troops";
        /// <summary>The troop itself, which moves and attacks faster for a while.</summary>
        public const string AimSelf = "self";
        /// <summary>Every enemy on the map stops for a while. The bosses only go slower.</summary>
        public const string AimStop = "stop";
        /// <summary>Every enemy on the map is lifted and left farther back. The bosses only take the damage.</summary>
        public const string AimLift = "lift";

        public string id;
        public string nameKey;
        /// <summary>Receives the damage, the seconds of the cooldown, the bonus of the mark, the cells that an enemy and a boss go back, the haste and its seconds.</summary>
        public string textKey;
        public string aim;
        public float cooldown;
        public float damage;
        /// <summary>In cells.</summary>
        public float radius;
        /// <summary>From 0 to 1: extra damage that the enemies left receive afterwards from this type of troop.</summary>
        public float markBonus;
        /// <summary>In cells: how far it sends an enemy back.</summary>
        public float back;
        /// <summary>The same, for a boss.</summary>
        public float bossBack;
        /// <summary>From 0 to 1: the speed that it takes away from a boss, when the others stop.</summary>
        public float bossSlow;
        /// <summary>Cells per second of what rolls along the road. Zero for the speed of what the troop throws.</summary>
        public float speed;
        /// <summary>As <see cref="TroopData.haste"/>, for all the troops or for the one that uses it.</summary>
        public float haste;
        /// <summary>Seconds that it lasts.</summary>
        public float duration;
    }

    [Serializable]
    public sealed class EnemyData
    {
        public string id;
        /// <summary>Code of its name in Resources/Texts.</summary>
        public string nameKey;
        public float health;
        /// <summary>Cells per second.</summary>
        public float speed;
        public int reward;
        public int escapeCount;
        /// <summary>Code of a line that says what it does, for the notice of the first time that it comes. Empty for no notice.</summary>
        public string detailKey;

        // What some common enemies do. Zero in all of them for an enemy that only walks.

        /// <summary>How much of a wave it takes up, with all that comes with it. Zero and one are the same.</summary>
        public int points;
        /// <summary>How many come together, all as the same variant. Zero and one are the same.</summary>
        public int flock;
        /// <summary>Seconds between one of them and the next.</summary>
        public float flockGap;
        /// <summary>It never comes as a variant.</summary>
        public bool neverVariant;

        /// <summary>The enemies that come out when it is weakened, never as a variant, and how many.</summary>
        public string insideEnemy;
        public int inside;
        /// <summary>In cells: how far apart they come out.</summary>
        public float insideGap;

        /// <summary>Cells per second once it has rolled for <see cref="rollTime"/> without a hit. It starts at <see cref="speed"/>. Zero if it does not roll.</summary>
        public float rollSpeed;
        /// <summary>Seconds.</summary>
        public float rollTime;

        /// <summary>Nothing slows it down or wets it. All the damage and the rest of the effects are as usual.</summary>
        public bool slippery;

        /// <summary>In cells: how far it goes under the ground, once, from a point that comes from the seed. Meanwhile, nothing hits it.</summary>
        public float burrowLength;
        /// <summary>In cells: the last stretch of the road, in which it is never under the ground.</summary>
        public float burrowFree;

        /// <summary>What hatches from the egg that it lays once, never as a variant. Empty if it lays none.</summary>
        public string eggEnemy;
        /// <summary>Seconds until it hatches.</summary>
        public float eggTime;
        /// <summary>From 0 to 1: the part of the road where it lays it, at a point that comes from the seed.</summary>
        public float eggFrom;
        public float eggTo;

        /// <summary>At least 1.</summary>
        public int Points => Math.Max(1, points);

        // What the bosses do. Zero in all of them for an enemy that only walks.

        /// <summary>Times that it runs, one in each equal part of the road, at a point that comes from the seed.</summary>
        public int dashes;
        /// <summary>Multiplies its speed while it runs.</summary>
        public float dashSpeed;
        /// <summary>Seconds that it runs each time.</summary>
        public float dashTime;
        /// <summary>In cells: the last stretch of the road, in which it never runs.</summary>
        public float dashFree;
        /// <summary>From 0 to 1: how likely it is to move each cat beside the road to another cell beside it, the first time that it goes by.</summary>
        public float shoveChance;
        /// <summary>From 0 to 1: the most cats that it distracts in its way, of all that are on the map.</summary>
        public float sleepShare;
        /// <summary>Most cats that it distracts at the same moment.</summary>
        public int sleepCats;

        /// <summary>In cells: it drops a bag each time that it covers this. See <see cref="Bag"/>.</summary>
        public float bagEvery;
        /// <summary>The common enemy that comes out of the bags, never as a variant.</summary>
        public string bagEnemy;
        /// <summary>Fewest and most enemies in each bag.</summary>
        public int minBag;
        public int maxBag;
        /// <summary>Seconds until the first one comes out of the bag, and between one and the next.</summary>
        public float bagGap;

        /// <summary>In cells: it leaves a parcel beside the road each time that it covers this. See <see cref="Parcel"/>.</summary>
        public float parcelEvery;
        /// <summary>Seconds that each parcel lasts.</summary>
        public float parcelTime;
        /// <summary>Most parcels at once.</summary>
        public int maxParcels;

        /// <summary>In cells: the troops this close to it attack more slowly, unless a cat that plays music helps them.</summary>
        public float noiseRange;
        /// <summary>With 0.4, they attack 40 % more slowly.</summary>
        public float noise;

        /// <summary>Times that it opens its umbrella, one in each equal part of the road, at a point that comes from the seed.</summary>
        public int umbrellas;
        /// <summary>Seconds that it stays open each time.</summary>
        public float umbrellaTime;
        /// <summary>In cells: the last stretch of the road, in which it is never open.</summary>
        public float umbrellaFree;
        /// <summary>From 0 to 1: the speed that it loses while it is open.</summary>
        public float umbrellaSlow;
        /// <summary>From 0 to 1: how likely each usual attack is to bounce off it while it is open. Abilities and lasers never do.</summary>
        public float umbrellaBounce;

        /// <summary>Times that it flies high, one in each equal part of the road, at a point that comes from the seed. Meanwhile, only the troops with <see cref="TroopData.reachesHigh"/> hit it.</summary>
        public int flights;
        /// <summary>Seconds that it flies each time.</summary>
        public float flightTime;
        /// <summary>In cells: the last stretch of the road, in which it never flies.</summary>
        public float flightFree;

        /// <summary>Most cats beside the road that it runs to greet, at <see cref="dashSpeed"/>. Each one steps aside to a cell away from the road.</summary>
        public int greetings;
        /// <summary>In cells of road: how far from the cat it starts to run.</summary>
        public float greetFrom;
        /// <summary>In cells: the last stretch of the road, in which it greets nobody.</summary>
        public float greetFree;
        /// <summary>The troops that it does not greet, besides the ones on the water.</summary>
        public string[] greetSkips;

        /// <summary>Cells per second with hardly any health left. It gets there little by little from <see cref="speed"/>. Zero if it never changes.</summary>
        public float rageSpeed;

        /// <summary>Most cats beside the road that it takes away for a while, one in each equal part of the road. Never the ones on the water or in the air.</summary>
        public int catches;
        /// <summary>Seconds that it takes each one.</summary>
        public float catchTime;

        /// <summary>Times that it stands still to howl, one in each equal part of the road, at a point that comes from the seed. The other enemies hurry.</summary>
        public int howls;
        /// <summary>Seconds that it stands still each time.</summary>
        public float howlTime;
        /// <summary>In cells: the last stretch of the road, in which it never howls.</summary>
        public float howlFree;
        /// <summary>With 0.3, the others go 30 % faster. It does not hurry itself.</summary>
        public float howlHaste;
        /// <summary>Seconds that they hurry, from the start of the howl. The ones that come out meanwhile, only for what is left.</summary>
        public float howlHasteTime;

        /// <summary>In cells: the troops this close to it cannot use their ability, and its cooldown stops.</summary>
        public float silenceRange;

        /// <summary>In cells: how far from the road that it covers its dust gets. See <see cref="Dust"/>.</summary>
        public float dustRadius;
        /// <summary>Seconds that the dust lasts in each place.</summary>
        public float dustTime;
        /// <summary>In cells: the range that a troop loses inside, down to <see cref="dustLeast"/>. The ones that fly lose none.</summary>
        public float dustLoss;
        public float dustLeast;
        /// <summary>In cells: the range inside for a troop that reaches the whole map.</summary>
        public float dustFar;

        /// <summary>Times that it stands still to eat from its pot, one in each equal part of the road, at a point that comes from the seed. It gets health back.</summary>
        public int meals;
        /// <summary>Seconds that it eats each time.</summary>
        public float mealTime;
        /// <summary>In cells: the last stretch of the road, in which it never eats.</summary>
        public float mealFree;
        /// <summary>From 0 to 1: the share of its whole health that it gets back in each meal, little by little.</summary>
        public float mealHealth;
        /// <summary>From 0 to 1: with this share of its whole health in damage during one meal, it drops the pot for good.</summary>
        public float potDamage;
        /// <summary>With 0.15, it goes 15 % faster without its pot.</summary>
        public float potHaste;
    }

    /// <summary>
    /// A special kind of a common enemy. Its picture is in the prefab of the enemy.
    /// </summary>
    [Serializable]
    public sealed class VariantData
    {
        public string id;
        /// <summary>Code of its name in Resources/Texts. It receives that of the enemy.</summary>
        public string nameKey;
        /// <summary>The only enemies that have it. Empty means that all of them do.</summary>
        public string[] enemies;
        /// <summary>Troops need <see cref="TroopData.reachesHigh"/> to hit it.</summary>
        public bool fliesHigh;
        /// <summary>Multiplies the health of the enemy.</summary>
        public float health;
        /// <summary>Multiplies the speed of the enemy.</summary>
        public float speed;
        /// <summary>Multiplies the size of its picture.</summary>
        public float size;
        /// <summary>How much of the wave it takes up if the plain enemy takes 1. The rest is added to <see cref="EnemyData.points"/>.</summary>
        public int points;

        public bool IsForAll => enemies == null || enemies.Length == 0;
    }

    /// <summary>A way for a group of enemies to come out. Times are multiples of the wave's spawnInterval.</summary>
    [Serializable]
    public sealed class PatternData
    {
        public string id;
        /// <summary>In points of the wave.</summary>
        public int minSize;
        public int maxSize;
        /// <summary>Between one enemy and the next, for each of its points.</summary>
        public float gap;
        /// <summary>Before the next group.</summary>
        public float pause;
        /// <summary>Whether any enemies come together. Otherwise, all of the group are the same one, though not the same variant.</summary>
        public bool mixed;
    }

    [Serializable]
    public sealed class PhaseData
    {
        public string id;
        /// <summary>Code of its name in Resources/Texts.</summary>
        public string nameKey;
        /// <summary>Limits of <see cref="PhaseMap.Difficulty"/>. Every map of the phase stays within them.</summary>
        public float minDifficulty;
        public float maxDifficulty;
        /// <summary>Fewest and most cells of its road, which is made up for each run.</summary>
        public int minLength;
        public int maxLength;
        public SceneryData scenery;
        /// <summary>
        /// Corners of a fixed road, for a map that is always the same. The first and the last lie just outside the grid.
        /// Empty makes up a new map.
        /// </summary>
        public Cell[] route;
        /// <summary>Only for a fixed road: where only water troops fit.</summary>
        public Area[] water;
        /// <summary>Only for a fixed road: things that take up a cell and hide what is behind them.</summary>
        public PropData[] props;
        /// <summary>Its own common enemies, and how often each one comes compared with the others.</summary>
        public EnemyWeight[] enemies;
        /// <summary>From which phases the enemies of each wave come. Empty means that all of them are its own.</summary>
        public PhaseShare[] mix;
        /// <summary>From 0 to 1: how many of the variants fly high, among the enemies that can.</summary>
        public float highShare;
        /// <summary>The troops with this many upgrades hit harder: see <see cref="WaveData.boost"/>. The player is not told about it.</summary>
        public int boostLevel;
        /// <summary>Null for a phase in which no cat gets distracted.</summary>
        public DistractionData distraction;
        public WaveData[] waves;
        /// <summary>One of these, chosen at random, closes the last wave. The run is lost if it escapes.</summary>
        public string[] bosses;
    }

    /// <summary>What part of the enemies of a wave are the own ones of a phase. A flock counts as one.</summary>
    [Serializable]
    public sealed class PhaseShare
    {
        public string phase;
        /// <summary>Compared with the others.</summary>
        public int share;
    }

    /// <summary>How often the cats of a phase get distracted. See <see cref="Distraction"/>.</summary>
    [Serializable]
    public sealed class DistractionData
    {
        /// <summary>Fewest and most waves of the phase in which it happens.</summary>
        public int minWaves;
        public int maxWaves;
        /// <summary>The first wave in which it can happen, counting from 1.</summary>
        public int firstWave;
        /// <summary>From 0 to 1: how much of the wave has come out by then, at least and at most.</summary>
        public float minMoment;
        public float maxMoment;
        /// <summary>Most cats distracted at once. Zero means that it never happens.</summary>
        public int maxCats;
    }

    [Serializable]
    public sealed class WaveData
    {
        /// <summary>What the wave adds up to: 1 for each plain enemy, and more for the hardest variants and for the ones that bring others. See <see cref="EnemyData.points"/>.</summary>
        public int points;
        /// <summary>Usual seconds between enemies. The pattern of each group changes it.</summary>
        public float spawnInterval;
        /// <summary>Multiplies the health of every enemy, the boss included.</summary>
        public float health;
        /// <summary>
        /// Multiplies the damage of the troops with enough upgrades. The others do their usual damage. See
        /// <see cref="PhaseData.boostLevel"/>.
        /// </summary>
        public float boost;
        /// <summary>From 0 to 1: how likely an enemy is to be a variant.</summary>
        public float variantChance;
        /// <summary>Multiplies what the variants gain: with 1.5, one with double health has 2.5 times as much.</summary>
        public float variantPower;
        /// <summary>Money for clearing the wave.</summary>
        public int reward;
        /// <summary>
        /// Only for a wave that is always the same: one variant for each enemy, in order, and an empty one for the plain ones. They
        /// come one by one, each <see cref="spawnInterval"/>, and all of them are the first enemy of the phase.
        /// </summary>
        public string[] line;
    }

    /// <summary>
    /// The endless mode. Its waves are not listed: each one is worked out from the first, and there is no last one.
    /// </summary>
    [Serializable]
    public sealed class EndlessData
    {
        /// <summary>Its map and its enemies. It has no waves, bosses or distractions of its own.</summary>
        public PhaseData phase;
        public WaveData firstWave;
        /// <summary>Added to the points of each wave after the first. There is no limit.</summary>
        public float morePoints;
        /// <summary>Multiplies the health of the enemies from one wave to the next.</summary>
        public float healthGrowth;
        /// <summary>Multiplies the time between enemies from one wave to the next, so that large waves do not last forever.</summary>
        public float intervalGrowth;
        /// <summary>Each time that this many waves go by, the next one takes a jump, which lasts for the rest of the run.</summary>
        public int jumpEvery;
        /// <summary>Multiplies the points of the wave in each jump.</summary>
        public float jumpPoints;
        /// <summary>Multiplies the time between enemies in each jump. Otherwise, more enemies would only mean longer waves.</summary>
        public float jumpInterval;
        /// <summary>A boss closes one of this many waves...</summary>
        public int bossEvery;
        /// <summary>...until this one, counting from 1. From then on, it closes one of <see cref="lateBossEvery"/>.</summary>
        public int lateBossFrom;
        public int lateBossEvery;
        /// <summary>Multiplies the health of the bosses, on top of that of the wave.</summary>
        public float bossHealth;
        /// <summary>From 0 to 1: how likely the first boss is to be a variant. It only happens in this mode.</summary>
        public float bossVariantChance;
        /// <summary>Added to it for each boss after the first...</summary>
        public float moreBossVariants;
        /// <summary>...up to this.</summary>
        public float maxBossVariants;
        /// <summary>Multiplies what each enemy that reaches the food adds to the count of the escaped.</summary>
        public int escapeFactor;
        public NapData naps;

        /// <param name="index">Starts at zero.</param>
        public WaveData WaveAt(int index)
        {
            int jumps = index / jumpEvery;
            return new WaveData
            {
                // Nobody gets as far as the limit of int, but going over it would leave a wave without enemies.
                points = (int)Math.Min(int.MaxValue, Math.Round((firstWave.points + morePoints * index) * Math.Pow(jumpPoints, jumps))),
                spawnInterval = firstWave.spawnInterval * (float)(Math.Pow(intervalGrowth, index) * Math.Pow(jumpInterval, jumps)),
                health = firstWave.health * (float)Math.Pow(healthGrowth, index),
                boost = firstWave.boost,
                variantChance = firstWave.variantChance,
                variantPower = firstWave.variantPower,
                reward = firstWave.reward
            };
        }

        /// <param name="index">Starts at zero.</param>
        public bool HasBoss(int index) => (index + 1) % (index + 1 <= lateBossFrom ? bossEvery : lateBossEvery) == 0;

        /// <param name="index">The wave that the boss closes. Starts at zero.</param>
        public float BossVariantChanceAt(int index)
        {
            int before = 0;
            for (int wave = 0; wave < index; wave++)
                if (HasBoss(wave))
                    before++;
            return Math.Min(maxBossVariants, bossVariantChance + moreBossVariants * before);
        }
    }

    /// <summary>How the cats fall asleep in the endless mode. See <see cref="Naps"/>.</summary>
    [Serializable]
    public sealed class NapData
    {
        /// <summary>Seconds before a cat that the player has moved can fall asleep or get distracted again, whatever the reason. The player is not told about it.</summary>
        public float catRest;
        /// <summary>From 0 to 1: the most cats asleep at once, of all that are on the map.</summary>
        public float maxShare;
        /// <summary>Most cats that fall asleep at the same moment.</summary>
        public int maxCats;
        /// <summary>Fewest and most moments in a row, before a long rest.</summary>
        public int minMoments;
        public int maxMoments;
        /// <summary>One more of them after each time that this many waves go by.</summary>
        public int wavesPerMoment;
        /// <summary>Seconds between the moments in a row.</summary>
        public float minGap;
        public float maxGap;
        /// <summary>Seconds without anyone falling asleep, before the first ones and after each row.</summary>
        public float minRest;
        public float maxRest;
    }

    /// <summary>A rectangle of cells, from its lower left corner.</summary>
    [Serializable]
    public sealed class Area
    {
        public int x;
        public int y;
        public int width;
        public int height;
    }

    [Serializable]
    public sealed class PropData
    {
        /// <summary>Its prefab in the Catalog of the scene.</summary>
        public string id;
        public Cell cell;
    }

    [Serializable]
    public sealed class EnemyWeight
    {
        public string enemy;
        public int weight;
    }

    [Serializable]
    public struct Cell : IEquatable<Cell>
    {
        public int x;
        public int y;

        public Cell(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public bool Equals(Cell other) => x == other.x && y == other.y;
        public override bool Equals(object obj) => obj is Cell other && Equals(other);
        public override int GetHashCode() => x * 397 ^ y;
        public override string ToString() => "(" + x + ", " + y + ")";
    }
}
