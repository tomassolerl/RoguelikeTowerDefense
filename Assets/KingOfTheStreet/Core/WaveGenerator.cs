using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>An enemy of a wave that has not come out yet.</summary>
    public sealed class Spawn
    {
        public EnemyData Enemy { get; }
        /// <summary>Null for a plain enemy.</summary>
        public VariantData Variant { get; }
        public float Health { get; }
        /// <summary>Seconds since the previous one.</summary>
        public float Delay { get; }

        internal Spawn(EnemyData enemy, VariantData variant, float waveHealth, float delay)
        {
            Enemy = enemy;
            Variant = variant;
            Health = Math.Max(1f, (float)Math.Round(enemy.health * waveHealth * (variant?.health ?? 1f)));
            Delay = delay;
        }
    }

    /// <summary>
    /// Makes up a wave as a chain of groups. Each group follows a pattern chosen at random, and the points of the
    /// wave limit how much comes out, so two runs differ in what comes and in what order, but not in difficulty.
    /// </summary>
    public static class WaveGenerator
    {
        public static List<Spawn> Create(GameData data, PhaseData phase, int waveIndex, Random random)
        {
            WaveData wave = phase.waves[waveIndex];
            var spawns = new List<Spawn>();
            int points = wave.points;
            int last = -1;
            float delay = 0f;
            while (points > 0)
            {
                last = NextPattern(data.patterns.Length, last, random);
                PatternData pattern = data.patterns[last];
                int size = random.Next(pattern.minSize, pattern.maxSize + 1);
                EnemyData enemy = null;
                VariantData variant = null;
                for (int i = 0; i < size && points > 0; i++)
                {
                    if (i == 0 || pattern.mixed)
                    {
                        enemy = data.Enemy(PickEnemy(phase.enemies, random));
                        variant = PickVariant(data.variants, wave.variantChance, random);
                    }
                    if (variant != null && variant.points > points)
                        variant = null;
                    points -= variant?.points ?? 1;
                    spawns.Add(new Spawn(enemy, variant, wave.health, delay));
                    delay = pattern.gap * wave.spawnInterval;
                }
                delay = pattern.pause * wave.spawnInterval;
            }

            if (waveIndex == phase.waves.Length - 1)
            {
                EnemyData boss = data.Enemy(phase.bosses[random.Next(phase.bosses.Length)]);
                spawns.Add(new Spawn(boss, null, wave.health, delay));
            }
            return spawns;
        }

        /// <summary>The same pattern never comes twice in a row, unless it is the only one.</summary>
        private static int NextPattern(int count, int last, Random random)
        {
            if (last < 0 || count == 1)
                return random.Next(count);
            int next = random.Next(count - 1);
            return next < last ? next : next + 1;
        }

        private static string PickEnemy(EnemyWeight[] enemies, Random random)
        {
            int total = 0;
            foreach (EnemyWeight option in enemies)
                total += option.weight;
            int roll = random.Next(total);
            foreach (EnemyWeight option in enemies)
            {
                if (roll < option.weight)
                    return option.enemy;
                roll -= option.weight;
            }
            throw new InvalidOperationException();
        }

        private static VariantData PickVariant(VariantData[] variants, float chance, Random random) =>
            variants.Length > 0 && random.NextDouble() < chance ? variants[random.Next(variants.Length)] : null;
    }
}
