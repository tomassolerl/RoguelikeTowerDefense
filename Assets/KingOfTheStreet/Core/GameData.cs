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

    [Serializable]
    public sealed class PhaseData
    {
        public string id;
        /// <summary>Code of its name in Resources/Texts.</summary>
        public string nameKey;
        /// <summary>Corners of the route. The first and the last lie just outside the grid.</summary>
        public Cell[] route;
        public WaveData[] waves;
        /// <summary>One of these, chosen at random, closes the last wave.</summary>
        public string[] bosses;
    }

    [Serializable]
    public sealed class WaveData
    {
        public float spawnInterval;
        public WaveGroup[] groups;
    }

    [Serializable]
    public sealed class WaveGroup
    {
        public string enemy;
        public int count;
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
