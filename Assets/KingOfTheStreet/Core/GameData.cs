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

        public TroopData Troop(string id) =>
            Array.Find(troops, t => t.id == id) ?? throw new ArgumentException("Unknown troop: " + id);

        public EnemyData Enemy(string id) =>
            Array.Find(enemies, e => e.id == id) ?? throw new ArgumentException("Unknown enemy: " + id);
    }

    [Serializable]
    public sealed class RunData
    {
        public int gridWidth;
        public int gridHeight;
        public int maxEscaped;
        public int startingMoney;
        public int waveReward;
        public int phaseReward;
        /// <summary>Seconds before the first wave of a phase. Placing a troop starts it at once.</summary>
        public float phaseDelay;
        public float waveDelay;
        /// <summary>Added to every range, so that ranges count from the edge of the troop's cell.</summary>
        public float rangeOffset;
        /// <summary>In cells: how much a prop hides around its centre.</summary>
        public float propRadius;
    }

    [Serializable]
    public sealed class TroopData
    {
        public const string TargetAll = "all";
        public const string TargetFirst = "first";
        public const string TargetNearest = "nearest";

        public string id;
        /// <summary>Code of its name in Resources/Texts.</summary>
        public string nameKey;
        public int cost;
        public float damage;
        /// <summary>Seconds between attacks.</summary>
        public float attackInterval;
        /// <summary>In cells.</summary>
        public float range;
        public string target;
        /// <summary>In cells, around the enemy that is hit. Zero means that nobody else is.</summary>
        public float splashRadius;
        /// <summary>Most enemies hurt by one hit with splash, counting its target.</summary>
        public int splashTargets;
        /// <summary>Cells per second. Zero means that the attack lands at once.</summary>
        public float projectileSpeed;
        /// <summary>Picture of what it throws, in Resources/Sprites.</summary>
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
    }

    [Serializable]
    public sealed class EnemyData
    {
        public string id;
        public float health;
        /// <summary>Cells per second.</summary>
        public float speed;
        public int reward;
        public int escapeCount;
    }

    /// <summary>
    /// A special kind of a common enemy. Its picture is Resources/Sprites/{enemy}_{variant}.
    /// </summary>
    [Serializable]
    public sealed class VariantData
    {
        public string id;
        /// <summary>The only enemy that has it. Empty means that all of them do.</summary>
        public string enemy;
        /// <summary>Troops need <see cref="TroopData.reachesHigh"/> to hit it.</summary>
        public bool fliesHigh;
        /// <summary>Multiplies the health of the enemy.</summary>
        public float health;
        /// <summary>Multiplies the speed of the enemy.</summary>
        public float speed;
        /// <summary>Multiplies the size of its picture.</summary>
        public float size;
        /// <summary>How much of the wave it takes up. A plain enemy takes 1.</summary>
        public int points;
    }

    /// <summary>A way for a group of enemies to come out. Times are multiples of the wave's spawnInterval.</summary>
    [Serializable]
    public sealed class PatternData
    {
        public string id;
        public int minSize;
        public int maxSize;
        /// <summary>Between one enemy and the next.</summary>
        public float gap;
        /// <summary>Before the next group.</summary>
        public float pause;
        /// <summary>Whether each enemy is chosen on its own. Otherwise, the whole group is equal.</summary>
        public bool mixed;
    }

    [Serializable]
    public sealed class PhaseData
    {
        public string id;
        /// <summary>Code of its name in Resources/Texts.</summary>
        public string nameKey;
        /// <summary>Corners of the route. The first and the last lie just outside the grid.</summary>
        public Cell[] route;
        /// <summary>Where only water troops fit.</summary>
        public Area[] water;
        /// <summary>Things that take up a cell and hide what is behind them.</summary>
        public PropData[] props;
        /// <summary>The common enemies that can come, and how often.</summary>
        public EnemyWeight[] enemies;
        public WaveData[] waves;
        /// <summary>One of these, chosen at random, closes the last wave.</summary>
        public string[] bosses;
    }

    [Serializable]
    public sealed class WaveData
    {
        /// <summary>What the wave adds up to: 1 for each plain enemy, and more for the hardest variants.</summary>
        public int points;
        /// <summary>Usual seconds between enemies. The pattern of each group changes it.</summary>
        public float spawnInterval;
        /// <summary>Multiplies the health of every enemy, the boss included.</summary>
        public float health;
        /// <summary>From 0 to 1: how likely an enemy is to be a variant.</summary>
        public float variantChance;
        /// <summary>Multiplies what the variants gain: with 1.5, one with double health has 2.5 times as much.</summary>
        public float variantPower;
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
        /// <summary>Its picture in Resources/Sprites.</summary>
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
