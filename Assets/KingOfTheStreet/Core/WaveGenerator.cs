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
        /// <summary>The run is lost if it escapes.</summary>
        public bool IsBoss { get; }
        /// <summary>Multiplies the damage it takes from a troop with enough upgrades.</summary>
        public float Boost { get; }
        /// <summary>Upgrades that a troop needs for that.</summary>
        public int BoostLevel { get; }
        /// <summary>Cells per second.</summary>
        public float Speed { get; }
        /// <summary>Seconds since the previous one.</summary>
        public float Delay { get; }

        internal Spawn(EnemyData enemy, VariantData variant, WaveData wave, int boostLevel, float delay, bool isBoss = false, float moreHealth = 1f)
        {
            Enemy = enemy;
            IsBoss = isBoss;
            Variant = variant;
            Health = Math.Max(1f, (float)Math.Round(enemy.health * wave.health * Grow(variant?.health ?? 1f, wave) * moreHealth));
            Boost = wave.boost;
            BoostLevel = boostLevel;
            Speed = enemy.speed * Grow(variant?.speed ?? 1f, wave);
            Delay = delay;
        }

        /// <summary>Only what the variant gains grows with the waves. What it loses stays the same.</summary>
        private static float Grow(float multiplier, WaveData wave) =>
            multiplier <= 1f ? multiplier : 1f + (multiplier - 1f) * wave.variantPower;
    }

    /// <summary>
    /// Makes up a wave as a chain of groups. Each group follows a pattern chosen at random, and the points of the
    /// wave limit how much comes out, so two runs differ in what comes and in what order, but not in difficulty.
    /// </summary>
    public static class WaveGenerator
    {
        public static List<Spawn> Create(GameData data, PhaseData phase, int waveIndex, Random random)
        {
            bool isLast = waveIndex == phase.waves.Length - 1;
            return Create(data, phase, phase.waves[waveIndex], isLast ? phase.bosses : new string[0], 1f, random);
        }

        /// <param name="waveIndex">Starts at zero, and has no end.</param>
        public static List<Spawn> CreateEndless(GameData data, int waveIndex, Random random)
        {
            string[] bosses = data.endless.HasBoss(waveIndex) ? AllBosses(data) : new string[0];
            return Create(data, data.endless.phase, data.endless.WaveAt(waveIndex), bosses, data.endless.bossHealth, random);
        }

        private static string[] AllBosses(GameData data)
        {
            var bosses = new List<string>();
            foreach (PhaseData phase in data.phases)
                foreach (string boss in phase.bosses)
                    if (!bosses.Contains(boss))
                        bosses.Add(boss);
            return bosses.ToArray();
        }

        /// <param name="bosses">One of them, chosen at random, closes the wave. Empty for none.</param>
        private static List<Spawn> Create(GameData data, PhaseData phase, WaveData wave, string[] bosses, float bossHealth, Random random)
        {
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
                        variant = PickVariant(data.variants, enemy, wave.variantChance, random);
                    }
                    if (variant != null && variant.points > points)
                        variant = null;
                    points -= variant?.points ?? 1;
                    spawns.Add(new Spawn(enemy, variant, wave, phase.boostLevel, delay));
                    delay = pattern.gap * wave.spawnInterval;
                }
                delay = pattern.pause * wave.spawnInterval;
            }

            if (bosses.Length > 0)
            {
                EnemyData boss = data.Enemy(bosses[random.Next(bosses.Length)]);
                spawns.Add(new Spawn(boss, null, wave, phase.boostLevel, delay, true, bossHealth));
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

        private static VariantData PickVariant(VariantData[] variants, EnemyData enemy, float chance, Random random)
        {
            if (random.NextDouble() >= chance)
                return null;
            VariantData[] options = Array.FindAll(variants, v => string.IsNullOrEmpty(v.enemy) || v.enemy == enemy.id);
            return options.Length > 0 ? options[random.Next(options.Length)] : null;
        }
    }
}
