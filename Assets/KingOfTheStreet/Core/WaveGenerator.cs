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
        /// <param name="bossRandom">Only for the boss, so that nothing about it changes the enemies before it.</param>
        /// <param name="onlyBoss">Only for development: this one comes, whatever the numbers say.</param>
        public static List<Spawn> Create(GameData data, PhaseData phase, int waveIndex, Random random, Random bossRandom, string onlyBoss = null)
        {
            WaveData wave = phase.waves[waveIndex];
            List<Spawn> spawns = Create(data, phase, wave, random, out float delay);
            if (waveIndex == phase.waves.Length - 1 && phase.bosses.Length > 0)
                spawns.Add(new Spawn(PickBoss(data, phase.bosses, bossRandom, onlyBoss), null, wave, phase.boostLevel, delay, true));
            return spawns;
        }

        /// <param name="waveIndex">Starts at zero, and has no end.</param>
        /// <param name="bossRandom">Only for the boss.</param>
        public static List<Spawn> CreateEndless(GameData data, int waveIndex, Random random, Random bossRandom, string onlyBoss = null)
        {
            EndlessData endless = data.endless;
            WaveData wave = endless.WaveAt(waveIndex);
            List<Spawn> spawns = Create(data, endless.phase, wave, random, out float delay);
            string[] bosses = AllBosses(data);
            if (endless.HasBoss(waveIndex) && bosses.Length > 0)
            {
                EnemyData boss = PickBoss(data, bosses, bossRandom, onlyBoss);
                VariantData variant = PickVariant(data.BossVariants(), endless.BossVariantChanceAt(waveIndex), bossRandom);
                spawns.Add(new Spawn(boss, variant, wave, endless.phase.boostLevel, delay, true, endless.bossHealth));
            }
            return spawns;
        }

        // It always takes a number, so that what comes after does not change with the boss that development asks for.
        private static EnemyData PickBoss(GameData data, string[] bosses, Random random, string only)
        {
            string picked = bosses[random.Next(bosses.Length)];
            return data.Enemy(only ?? picked);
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

        /// <param name="delay">Seconds before a boss would come out.</param>
        private static List<Spawn> Create(GameData data, PhaseData phase, WaveData wave, Random random, out float delay)
        {
            var spawns = new List<Spawn>();
            int points = wave.points;
            int last = -1;
            delay = 0f;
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
                        variant = PickVariant(data.VariantsOf(enemy), wave.variantChance, random);
                    }
                    if (variant != null && variant.points > points)
                        variant = null;
                    points -= variant?.points ?? 1;
                    spawns.Add(new Spawn(enemy, variant, wave, phase.boostLevel, delay));
                    delay = pattern.gap * wave.spawnInterval;
                }
                delay = pattern.pause * wave.spawnInterval;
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

        private static VariantData PickVariant(VariantData[] options, float chance, Random random)
        {
            if (random.NextDouble() >= chance)
                return null;
            return options.Length > 0 ? options[random.Next(options.Length)] : null;
        }
    }
}
