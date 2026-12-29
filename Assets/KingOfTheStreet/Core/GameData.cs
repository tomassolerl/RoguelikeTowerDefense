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
    }

    [Serializable]
    public sealed class TroopData
    {
        public const string TargetAll = "all";
        public const string TargetFirst = "first";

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
    /// A special kind of any common enemy. Its picture is Resources/Sprites/{enemy}_{variant}.
    /// </summary>
    [Serializable]
    public sealed class VariantData
    {
        public string id;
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
