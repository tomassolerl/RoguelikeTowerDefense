using System;
using System.Collections.Generic;
using System.Linq;
using KingOfTheStreet.Core;

/// <summary>The most that a run can have for the ranking when it gets to each wave. The server refuses what is over it.</summary>
internal static class Limits
{
    /// <summary>Nobody gets near: in the simulations, no run has gone beyond the wave 30 of the endless mode.</summary>
    private const int EndlessWaves = 100;

    public static (long points, long money)[] Of(GameData data)
    {
        // For each point that a wave has to spend. Variants cost more, but it is enough to count them as if they cost the same as in the waves.
        double pointsEach = 0, moneyEach = 0;
        foreach (EnemyData enemy in data.CommonEnemies().Where(e => data.phases.Any(p => p.enemies.Any(w => w.enemy == e.id))))
            foreach (VariantData variant in data.VariantsOf(enemy).Prepend(null))
            {
                double cost = enemy.Points + (variant?.points ?? 1) - 1;
                int others = enemy.inside + (string.IsNullOrEmpty(enemy.eggEnemy) ? 0 : 1);
                int each = variant == null ? 0 : variant.fliesHigh ? data.ranking.high : Math.Max(data.ranking.fast, data.ranking.tough);
                int own = Math.Max(each, enemy.inside > 0 ? data.ranking.carrier : data.ranking.common);
                pointsEach = Math.Max(pointsEach, (own * Math.Max(1, enemy.flock) + others * data.ranking.common) / cost);
                int pays = enemy.reward * Math.Max(1, enemy.flock) + (enemy.inside > 0 ? enemy.inside * data.Enemy(enemy.insideEnemy).reward : 0) +
                    (string.IsNullOrEmpty(enemy.eggEnemy) ? 0 : data.Enemy(enemy.eggEnemy).reward);
                moneyEach = Math.Max(moneyEach, pays / cost);
            }
        // A boss can bring others: the mice of the bags, all along the longest road, and some more if something sends it back.
        EnemyData[] bosses = data.Bosses();
        double bags = bosses.Where(b => b.bagEvery > 0).Max(b => b.maxBag * (2 * data.phases.Max(p => p.maxLength) / b.bagEvery));
        double bossPoints = data.ranking.bossVariant + bags * data.ranking.common, bossMoney = bosses.Max(b => b.reward) + bags * 10;

        var limits = new List<(long, long)>();
        double points = 0, money = data.run.startingMoney;
        void Add(WaveData wave, bool hasBoss, int more)
        {
            points += wave.points * pointsEach + (hasBoss ? bossPoints : 0);
            money += wave.points * moneyEach + (hasBoss ? bossMoney : 0) + wave.reward + more;
            limits.Add(((long)Math.Ceiling(points), (long)Math.Ceiling(money)));
        }
        foreach (PhaseData phase in data.phases)
            for (int i = 0; i < phase.waves.Length; i++)
                Add(phase.waves[i], i == phase.waves.Length - 1, i == phase.waves.Length - 1 ? data.run.phaseReward : 0);
        for (int i = 0; i < EndlessWaves; i++)
            Add(data.endless.WaveAt(i), data.endless.HasBoss(i), 0);
        return limits.ToArray();
    }

    public static string Write(GameData data) =>
        "// Made by: dotnet run --project Tools/CoreTests -- --limits. For each wave, the most points and the most money that a run can have.\n" +
        "export const LIMITS = [\n" + string.Concat(Of(data).Select(l => $"  [{l.points}, {l.money}],\n")) + "];\n";
}
