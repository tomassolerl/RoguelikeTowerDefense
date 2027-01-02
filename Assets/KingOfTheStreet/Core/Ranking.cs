using System;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// What a run is worth in the ranking. The server repeats the sum in
    /// Server/src/ranking.js, and a test checks that both agree.
    /// </summary>
    [Serializable]
    public sealed class RankingData
    {
        /// <summary>Points of each enemy weakened. If it is of several kinds, the best one counts.</summary>
        public int common;
        /// <summary>The ones that let others out when they are weakened.</summary>
        public int carrier;
        public int fast;
        public int tough;
        public int high;
        public int boss;
        /// <summary>A boss with a variant, which only comes in the endless mode.</summary>
        public int bossVariant;
        /// <summary>Multiplies the money, so that it weighs about as much as the points times the waves. Nothing is divided, so nothing is rounded.</summary>
        public int money;
        /// <summary>What each wave is worth, which is more than all the rest together can be.</summary>
        public long waveWeight;

        public int PointsOf(Enemy enemy)
        {
            if (enemy.IsBoss)
                return enemy.Variant == null ? boss : bossVariant;
            int points = enemy.Data.inside > 0 ? carrier : common;
            VariantData variant = enemy.Variant;
            return variant == null ? points : Math.Max(points, variant.fliesHigh ? high : variant.speed > 1f ? fast : tough);
        }

        /// <summary>The points that the players see: the enemies and the money. They only decide among runs that end in the same wave.</summary>
        public long TotalOf(RunResult run) => Math.Min(waveWeight - 1, (long)run.points * run.waves + (long)run.money * money);

        /// <summary>The only number that orders the ranking: whoever got further is always ahead, whatever the rest, which decides among those of the same wave.</summary>
        public long ScoreOf(RunResult run) =>
            run.waves * waveWeight + TotalOf(run);
    }

    /// <summary>How a run ended, for the ranking.</summary>
    [Serializable]
    public sealed class RunResult
    {
        /// <summary>The last one that came out, counting those of every phase and then those of the endless mode. From 1.</summary>
        public int waves;
        /// <summary>Of all the enemies weakened.</summary>
        public int points;
        /// <summary>With what selling every cat would give.</summary>
        public int money;
    }

    /// <summary>
    /// How the player is in the ranking, which everybody sees. Their name is there only if they say so. The numbers are saved.
    /// 2 was the "no" of the first 1.3: see <see cref="Progress.FromFile"/>.
    /// </summary>
    public enum RankingChoice
    {
        /// <summary>They are anonymous until they answer.</summary>
        NotAsked = 0,
        WithName = 1,
        /// <summary>As "Anonymous" and a number that the server gives.</summary>
        Anonymous = 3
    }
}
