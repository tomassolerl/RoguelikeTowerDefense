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
        /// <summary>From 0 to 1: when it does what it does once in its way, if anything. It comes from the seed.</summary>
        public float Moment { get; }

        internal Spawn(EnemyData enemy, VariantData variant, WaveData wave, PhaseData phase, float delay, bool isBoss = false, float moreHealth = 1f, float moment = 0f)
        {
            Moment = moment;
            Enemy = enemy;
            IsBoss = isBoss;
            Variant = variant;
            Health = Math.Max(1f, (float)Math.Round(enemy.health * wave.health * Grow(variant?.health ?? 1f, wave) * moreHealth));
            Boost = wave.boost;
            BoostLevel = phase.boostLevel;
            Speed = enemy.speed * Grow(variant?.speed ?? 1f, wave);
            Delay = delay;
        }

        /// <summary>Only what the variant gains grows with the waves. What it loses stays the same.</summary>
        private static float Grow(float multiplier, WaveData wave) =>
            multiplier <= 1f ? multiplier : 1f + (multiplier - 1f) * wave.variantPower;
    }

    /// <summary>
    /// Makes up a wave: first what comes, with the share that each phase has in it, and then its order, as a chain of
    /// groups. Each group follows a pattern chosen at random, and the points of the wave limit how much comes out, so two
    /// runs differ in what comes and in what order, but not in difficulty.
    /// </summary>
    public static class WaveGenerator
    {
        /// <param name="bossRandom">Only for the boss, so that nothing about it changes the enemies before it.</param>
        /// <param name="onlyBoss">Only for development: this one comes, whatever the numbers say.</param>
        public static List<Spawn> Create(GameData data, PhaseData phase, int waveIndex, Random random, Random bossRandom, string onlyBoss = null)
        {
            WaveData wave = phase.waves[waveIndex];
            if (wave.line != null && wave.line.Length > 0)
                return CreateLine(data, phase, wave);
            List<Spawn> spawns = Create(data, phase, wave, false, random, out float delay);
            if (waveIndex == phase.waves.Length - 1 && phase.bosses.Length > 0)
                spawns.Add(new Spawn(PickBoss(data, phase.bosses, bossRandom, onlyBoss), null, wave, phase, delay, true));
            return spawns;
        }

        private static List<Spawn> CreateLine(GameData data, PhaseData phase, WaveData wave)
        {
            var spawns = new List<Spawn>();
            EnemyData enemy = data.Enemy(phase.enemies[0].enemy);
            foreach (string id in wave.line)
            {
                VariantData variant = id == "" ? null : Array.Find(data.variants, v => v.id == id) ?? throw new ArgumentException("Unknown variant: " + id);
                spawns.Add(new Spawn(enemy, variant, wave, phase, spawns.Count == 0 ? 0f : wave.spawnInterval));
            }
            return spawns;
        }

        /// <param name="waveIndex">Starts at zero, and has no end.</param>
        /// <param name="bossRandom">Only for the boss.</param>
        public static List<Spawn> CreateEndless(GameData data, int waveIndex, Random random, Random bossRandom, string onlyBoss = null)
        {
            EndlessData endless = data.endless;
            WaveData wave = endless.WaveAt(waveIndex);
            List<Spawn> spawns = Create(data, endless.phase, wave, true, random, out float delay);
            string[] bosses = AllBosses(data);
            if (endless.HasBoss(waveIndex) && bosses.Length > 0)
            {
                EnemyData boss = PickBoss(data, bosses, bossRandom, onlyBoss);
                VariantData variant = PickVariant(data.BossVariants(), endless.BossVariantChanceAt(waveIndex), 0f, bossRandom);
                spawns.Add(new Spawn(boss, variant, wave, endless.phase, delay, true, endless.bossHealth));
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

        /// <param name="anyVariant">Whether the enemies of other phases can be variants too.</param>
        /// <param name="delay">Seconds before a boss would come out.</param>
        private static List<Spawn> Create(GameData data, PhaseData phase, WaveData wave, bool anyVariant, Random random, out float delay)
        {
            var spawns = new List<Spawn>();
            List<Card> deck = Deck(data, phase, wave, anyVariant, random);
            int last = -1;
            delay = 0f;
            while (deck.Count > 0)
            {
                last = NextPattern(data.patterns.Length, last, random);
                PatternData pattern = data.patterns[last];
                EnemyData first = deck[0].Enemy;
                for (int left = random.Next(pattern.minSize, pattern.maxSize + 1); left > 0;)
                {
                    int next = pattern.mixed ? 0 : deck.FindIndex(c => c.Enemy == first);
                    if (next < 0 || deck.Count == 0)
                        break;
                    Card card = deck[next];
                    deck.RemoveAt(next);
                    for (int i = 0; i < Math.Max(1, card.Enemy.flock); i++)
                        spawns.Add(new Spawn(card.Enemy, card.Variant, wave, phase, i == 0 ? delay : card.Enemy.flockGap, moment: MomentOf(card.Enemy, random)));
                    // The ones that bring others leave more room behind, so that the wave takes the same time.
                    delay = pattern.gap * wave.spawnInterval * card.Enemy.Points;
                    left -= card.Enemy.Points;
                }
                delay = pattern.pause * wave.spawnInterval;
            }
            return spawns;
        }

        private static float MomentOf(EnemyData enemy, Random random) =>
            enemy.burrowLength > 0f || !string.IsNullOrEmpty(enemy.eggEnemy) ? (float)random.NextDouble() : 0f;

        /// <summary>One enemy of a wave, or one flock, before it has a place in it.</summary>
        private sealed class Card
        {
            internal EnemyData Enemy;
            internal VariantData Variant;
        }

        /// <summary>
        /// All that comes in a wave, in any order. Each enemy comes from the phase that is furthest below its share, so the
        /// shares show in every wave, and not only on average.
        /// </summary>
        private static List<Card> Deck(GameData data, PhaseData phase, WaveData wave, bool anyVariant, Random random)
        {
            var origins = new List<(PhaseData phase, float share)>();
            if (phase.mix == null || phase.mix.Length == 0)
                origins.Add((phase, 1f));
            else
                foreach (PhaseShare part in phase.mix)
                    origins.Add((data.Phase(part.phase), part.share));

            var kinds = new List<Kind>();
            float whole = 0f;
            foreach ((PhaseData origin, float share) in origins)
            {
                whole += share;
                float weights = 0f;
                foreach (EnemyWeight option in origin.enemies)
                    weights += option.weight;
                foreach (EnemyWeight option in origin.enemies)
                    kinds.Add(new Kind { Origin = origin, Enemy = data.Enemy(option.enemy), Share = share, InOrigin = option.weight / weights });
            }

            var deck = new List<Card>();
            for (int points = wave.points; points > 0;)
            {
                List<Kind> fit = kinds.FindAll(k => k.Enemy.Points <= points);
                if (fit.Count == 0)
                    break;
                PhaseData from = Neediest(fit, k => k.Share / whole * (deck.Count + 1) - CountOf(kinds, k.Origin), random).Origin;
                fit.RemoveAll(k => k.Origin != from);
                Kind kind = Neediest(fit, k => k.InOrigin * (CountOf(kinds, from) + 1) - k.Count, random);
                kind.Count++;
                VariantData variant = anyVariant || from == phase ? PickVariant(data.VariantsOf(kind.Enemy), wave.variantChance, phase.highShare, random) : null;
                int cost = kind.Enemy.Points + (variant?.points ?? 1) - 1;
                if (cost > points)
                {
                    variant = null;
                    cost = kind.Enemy.Points;
                }
                points -= cost;
                deck.Add(new Card { Enemy = kind.Enemy, Variant = variant });
            }
            for (int i = deck.Count - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                (deck[i], deck[other]) = (deck[other], deck[i]);
            }
            return deck;
        }

        private sealed class Kind
        {
            internal PhaseData Origin;
            internal EnemyData Enemy;
            /// <summary>That of its phase, compared with the other phases.</summary>
            internal float Share;
            /// <summary>From 0 to 1, among those of its phase.</summary>
            internal float InOrigin;
            /// <summary>How many there are in the wave.</summary>
            internal int Count;
        }

        private static int CountOf(List<Kind> kinds, PhaseData origin)
        {
            int count = 0;
            foreach (Kind kind in kinds)
                if (kind.Origin == origin)
                    count += kind.Count;
            return count;
        }

        /// <summary>The one that lacks most. Among equals, any of them.</summary>
        private static Kind Neediest(List<Kind> kinds, Func<Kind, float> lack, Random random)
        {
            float most = float.MinValue;
            foreach (Kind kind in kinds)
                most = Math.Max(most, lack(kind));
            List<Kind> best = kinds.FindAll(k => lack(k) > most - 0.001f);
            return best[random.Next(best.Count)];
        }

        /// <summary>The same pattern never comes twice in a row, unless it is the only one.</summary>
        private static int NextPattern(int count, int last, Random random)
        {
            if (last < 0 || count == 1)
                return random.Next(count);
            int next = random.Next(count - 1);
            return next < last ? next : next + 1;
        }

        /// <param name="highShare">From 0 to 1: how many of the variants fly high, if the enemy can.</param>
        private static VariantData PickVariant(VariantData[] options, float chance, float highShare, Random random)
        {
            if (random.NextDouble() >= chance)
                return null;
            VariantData[] high = Array.FindAll(options, v => v.fliesHigh), low = Array.FindAll(options, v => !v.fliesHigh);
            if (high.Length > 0)
                options = random.NextDouble() < highShare ? high : low;
            return options.Length > 0 ? options[random.Next(options.Length)] : null;
        }
    }
}
