using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>What <see cref="ProgressFile"/> keeps of the statistics. A missing list is an empty one.</summary>
    [Serializable]
    public sealed class StatisticsFile
    {
        public int runs;
        public Tally[] phases;
        public Tally[] placed;
        public Tally[] upgrades;
        public Tally[] weakened;
        /// <summary>The phase of the farthest wave that the player has fought. Empty for none.</summary>
        public string farthestPhase;
        /// <summary>That wave, counting from 1.</summary>
        public int farthestWave;
    }

    /// <summary>How many times something has happened.</summary>
    [Serializable]
    public sealed class Tally
    {
        public string id;
        public int count;
    }

    /// <summary>What the player has done in all of their runs. Practice runs do not count.</summary>
    public sealed class Statistics
    {
        // They also keep what this version of the game does not know.
        private readonly Dictionary<string, int> phases = new Dictionary<string, int>();
        private readonly Dictionary<string, int> placed = new Dictionary<string, int>();
        private readonly Dictionary<string, int> upgrades = new Dictionary<string, int>();
        private readonly Dictionary<string, int> weakened = new Dictionary<string, int>();

        /// <summary>Runs whose first wave came out, even if the player left them.</summary>
        public int Runs { get; private set; }
        /// <summary>The phase of the farthest wave that the player has fought. Null for none.</summary>
        public string FarthestPhase { get; private set; }
        /// <summary>That wave, counting from 1.</summary>
        public int FarthestWave { get; private set; }

        public int ClearedOf(PhaseData phase) => CountOf(phases, phase.id);

        /// <summary>The ones sold later count too.</summary>
        public int PlacedOf(TroopData type) => CountOf(placed, type.id);

        /// <summary>How many times it was bought with money, for one troop of a run.</summary>
        public int BoughtOf(TroopData type, UpgradeData upgrade) => CountOf(upgrades, IdOf(type, upgrade));

        /// <param name="variant">Null for the plain enemy.</param>
        public int WeakenedOf(EnemyData enemy, VariantData variant) => CountOf(weakened, IdOf(enemy, variant));

        /// <summary>Of any kind. The bosses are told as one, though some of them are variants in the endless mode.</summary>
        public int WeakenedOf(EnemyData enemy)
        {
            int total = 0;
            foreach (KeyValuePair<string, int> pair in weakened)
                if (pair.Key == enemy.id || pair.Key.StartsWith(enemy.id + ".", StringComparison.Ordinal))
                    total += pair.Value;
            return total;
        }

        internal void AddRun() => Runs++;
        internal void AddCleared(PhaseData phase) => Add(phases, phase.id, 1);
        internal void AddPlaced(TroopData type) => Add(placed, type.id, 1);
        internal void AddBought(TroopData type, UpgradeData upgrade) => Add(upgrades, IdOf(type, upgrade), 1);
        internal void AddWeakened(Enemy enemy) => Add(weakened, IdOf(enemy.Data, enemy.Variant), 1);

        /// <param name="wave">Counting from 1.</param>
        internal void Reach(GameData data, PhaseData phase, int wave)
        {
            int order = data.OrderOf(phase.id), farthest = data.OrderOf(FarthestPhase);
            if (order < farthest || order == farthest && wave <= FarthestWave)
                return;
            FarthestPhase = phase.id;
            FarthestWave = wave;
        }

        /// <summary>
        /// What can be told from a file without statistics. Each win was a run that cleared every phase, and the record is a
        /// wave of the endless mode. The rest was not saved.
        /// </summary>
        internal static Statistics FromOlder(GameData data, int wins, int record)
        {
            var statistics = new Statistics { Runs = wins };
            if (wins > 0)
            {
                foreach (PhaseData phase in data.phases)
                    Add(statistics.phases, phase.id, wins);
                PhaseData last = data.phases[data.phases.Length - 1];
                statistics.Reach(data, last, last.waves.Length);
            }
            if (record > 0 && data.endless?.phase != null)
                statistics.Reach(data, data.endless.phase, record);
            return statistics;
        }

        internal static Statistics FromFile(StatisticsFile file)
        {
            var statistics = new Statistics();
            if (file == null)
                return statistics;
            statistics.Runs = Math.Max(0, file.runs);
            statistics.FarthestPhase = string.IsNullOrEmpty(file.farthestPhase) ? null : file.farthestPhase;
            statistics.FarthestWave = Math.Max(0, file.farthestWave);
            Read(file.phases, statistics.phases);
            Read(file.placed, statistics.placed);
            Read(file.upgrades, statistics.upgrades);
            Read(file.weakened, statistics.weakened);
            return statistics;
        }

        internal StatisticsFile ToFile() => new StatisticsFile
        {
            runs = Runs, farthestPhase = FarthestPhase, farthestWave = FarthestWave,
            phases = Write(phases), placed = Write(placed), upgrades = Write(upgrades), weakened = Write(weakened)
        };

        private static string IdOf(TroopData type, UpgradeData upgrade) => type.id + "." + upgrade.Id;

        private static string IdOf(EnemyData enemy, VariantData variant) => variant == null ? enemy.id : enemy.id + "." + variant.id;

        private static int CountOf(Dictionary<string, int> counts, string id) => counts.TryGetValue(id, out int count) ? count : 0;

        private static void Add(Dictionary<string, int> counts, string id, int more) => counts[id] = CountOf(counts, id) + more;

        private static void Read(Tally[] from, Dictionary<string, int> to)
        {
            foreach (Tally tally in from ?? new Tally[0])
                to[tally.id] = Math.Max(0, tally.count);
        }

        private static Tally[] Write(Dictionary<string, int> counts)
        {
            var list = new List<Tally>();
            foreach (KeyValuePair<string, int> pair in counts)
                list.Add(new Tally { id = pair.Key, count = pair.Value });
            return list.ToArray();
        }
    }
}
