using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// Mirrors the file where the progress of the player is saved. Players keep it between versions of the game: to
    /// change its format, raise <see cref="Progress.CurrentVersion"/> and convert the older ones in
    /// <see cref="Progress.FromFile"/>.
    /// </summary>
    [Serializable]
    public sealed class ProgressFile
    {
        public int version;
        public TroopProgress[] troops;
        /// <summary>Runs in which the last phase was cleared. Since version 3.</summary>
        public int wins;
        /// <summary>Wave of the endless mode in which the best run was lost. Zero for none. Since version 3.</summary>
        public int record;
        /// <summary>The troops found, by id, besides the ones that everybody has. Since version 4.</summary>
        public string[] cats;
        /// <summary>Since version 4.</summary>
        public PhaseEntries[] entries;
        /// <summary>Since version 5.</summary>
        public StatisticsFile statistics;
        /// <summary>The bosses that the player has already seen, by id. Since version 6.</summary>
        public string[] bosses;
        /// <summary>The common enemies that the player has already seen, by id. Since version 7.</summary>
        public string[] enemies;
        /// <summary>The scenes of the story that the player has already seen, by id. Since version 8.</summary>
        public string[] scenes;
        /// <summary>Whether the player has finished or skipped the tutorial. Since version 9.</summary>
        public bool tutorial;
        /// <summary>Whether the player has used a button of development, which keeps them out of the ranking. Since version 10.</summary>
        public bool tampered;
        /// <summary>A <see cref="RankingChoice"/>. Since version 10.</summary>
        public int ranking;
        /// <summary>The run of the ranking. Without waves if there is none. Since version 10.</summary>
        public RunResult best;
        /// <summary>The looks that the player has won, by id. Since version 11.</summary>
        public string[] skins;
        /// <summary>The ones that their cats wear. Since version 11.</summary>
        public string[] worn;
    }

    /// <summary>How many times the player has entered a phase since they last found a cat there.</summary>
    [Serializable]
    public sealed class PhaseEntries
    {
        public string phase;
        public int count;
    }

    [Serializable]
    public sealed class TroopProgress
    {
        public string id;
        /// <summary>What it has left to spend. In version 1, all that it had earned.</summary>
        public int experience;
        /// <summary>The upgrades it has unlocked, by <see cref="UpgradeData.Id"/>. Since version 2.</summary>
        public string[] upgrades;
    }

    /// <summary>
    /// What the player keeps from one run to the next. Each type of troop saves experience and spends it to unlock
    /// upgrades, one by one, which stay unlocked.
    /// </summary>
    public sealed class Progress
    {
        public const int CurrentVersion = 11;

        // It also keeps the types that this version of the game does not know.
        private readonly Dictionary<string, int> experience = new Dictionary<string, int>();
        private readonly Dictionary<string, List<string>> unlocked = new Dictionary<string, List<string>>();

        private readonly List<string> cats = new List<string>();
        private readonly List<string> bosses = new List<string>();
        private readonly List<string> enemies = new List<string>();
        private readonly List<string> scenes = new List<string>();
        // Also the ones that this version of the game does not know.
        private readonly List<string> skins = new List<string>();
        private readonly List<string> worn = new List<string>();
        private readonly Dictionary<string, int> entries = new Dictionary<string, int>();

        /// <summary>Throws an exception when the file is broken or comes from a later version of the game.</summary>
        /// <param name="data">Needed to convert older files.</param>
        public static Progress FromFile(ProgressFile file, GameData data)
        {
            if (file == null || file.version < 1 || file.troops == null)
                throw new FormatException("The progress file is broken.");
            if (file.version > CurrentVersion)
                throw new NotSupportedException("The progress file comes from a later version of the game.");

            // Older files do not say them, so they are zero.
            var progress = new Progress { Wins = Math.Max(0, file.wins), Record = Math.Max(0, file.record) };
            foreach (TroopProgress troop in file.troops)
            {
                progress.Add(troop.id, troop.experience);
                if (troop.upgrades != null)
                    foreach (string upgrade in troop.upgrades)
                        progress.Keep(troop.id, upgrade);
            }
            foreach (string cat in file.cats ?? new string[0])
                progress.AddCat(cat);
            foreach (PhaseEntries phase in file.entries ?? new PhaseEntries[0])
                progress.entries[phase.phase] = Math.Max(0, phase.count);
            // Before version 6 there was no list, so the notice of each boss comes once more.
            foreach (string boss in file.bosses ?? new string[0])
                progress.MeetBoss(boss);
            if (file.version == 1)
                progress.KeepReachedTiers(data.troops);
            progress.Statistics = file.version < 5
                ? Statistics.FromOlder(data, progress.Wins, progress.Record)
                : Statistics.FromFile(file.statistics);
            foreach (string enemy in file.enemies ?? new string[0])
                progress.MeetEnemy(enemy);
            // Before version 8 there were no scenes, so nobody has seen any.
            foreach (string scene in file.scenes ?? new string[0])
                progress.SeeScene(scene);
            // Before version 7 there was no list, but whoever has weakened an enemy has seen it.
            if (file.version < 7)
                foreach (EnemyData enemy in data.CommonEnemies())
                    if (progress.Statistics.WeakenedOf(enemy) > 0)
                        progress.MeetEnemy(enemy.id);
            // Before version 9 there was no tutorial, and whoever has already played does not need it.
            progress.HasSeenTutorial = file.version < 9 ? progress.HasPlayed : file.tutorial;
            // Before version 10 nothing was known about these three: the ranking starts empty.
            progress.IsTampered = file.tampered;
            // The "no" of the first 1.3 is that of now, so nobody is asked twice.
            progress.Ranking = file.ranking == 2 ? RankingChoice.Anonymous : Enum.IsDefined(typeof(RankingChoice), file.ranking) ? (RankingChoice)file.ranking : RankingChoice.NotAsked;
            progress.Best = file.best != null && file.best.waves > 0 ? file.best : null;
            // Before version 11 there were no skins.
            foreach (string skin in file.skins ?? new string[0])
                progress.AddSkin(skin);
            foreach (string skin in file.worn ?? new string[0])
                if (progress.skins.Contains(skin))
                    Meet(progress.worn, skin);
            return progress;
        }

        /// <summary>Whether there is a trace of any run. The skins do not count: the server always gives them back.</summary>
        public bool HasPlayed => Wins > 0 || Record > 0 || Statistics.Runs > 0 || experience.Count > 0 || cats.Count > 0 || bosses.Count > 0 || enemies.Count > 0;

        // In version 1, reaching a tier unlocked it in every branch, and nothing was spent.
        private void KeepReachedTiers(TroopData[] types)
        {
            foreach (TroopData type in types)
                foreach (UpgradeData upgrade in type.upgrades ?? new UpgradeData[0])
                    if (ExperienceOf(type.id) >= type.ExperienceFor(upgrade.tier))
                        Keep(type.id, upgrade.Id);
        }

        public ProgressFile ToFile()
        {
            var troops = new List<TroopProgress>();
            foreach (KeyValuePair<string, int> pair in experience)
                troops.Add(new TroopProgress
                {
                    id = pair.Key,
                    experience = pair.Value,
                    upgrades = unlocked.TryGetValue(pair.Key, out List<string> upgrades) ? upgrades.ToArray() : new string[0]
                });
            var phases = new List<PhaseEntries>();
            foreach (KeyValuePair<string, int> pair in entries)
                phases.Add(new PhaseEntries { phase = pair.Key, count = pair.Value });
            return new ProgressFile
            {
                version = CurrentVersion, troops = troops.ToArray(), wins = Wins, record = Record, cats = cats.ToArray(), entries = phases.ToArray(),
                statistics = Statistics.ToFile(), bosses = bosses.ToArray(), enemies = enemies.ToArray(),
                scenes = scenes.ToArray(), tutorial = HasSeenTutorial,
                tampered = IsTampered, ranking = (int)Ranking, best = Best ?? new RunResult(),
                skins = skins.ToArray(), worn = worn.ToArray()
            };
        }

        /// <summary>Whether the player can buy it: they have found it, or everybody has it.</summary>
        public bool Has(TroopData type) => string.IsNullOrEmpty(type.unlockPhase) || cats.Contains(type.id);

        /// <summary>Entries to a phase since the last cat found there, without counting the ones that had none left to find.</summary>
        public int EntriesTo(string phase) => entries.TryGetValue(phase, out int count) ? count : 0;

        /// <summary>Call it once each time that the player enters a phase. Returns the cat that they find, or null.</summary>
        /// <param name="random">Not the one of the seed, because this must not change the maps or the waves.</param>
        public TroopData EnterPhase(string phase, GameData data, Random random)
        {
            TroopData[] left = Array.FindAll(data.troops, t => t.unlockPhase == phase && !Has(t));
            if (string.IsNullOrEmpty(phase) || left.Length == 0)
                return null;
            entries[phase] = EntriesTo(phase) + 1;
            if (EntriesTo(phase) < data.run.unlockEntries && random.NextDouble() >= data.run.unlockChance)
                return null;
            entries[phase] = 0;
            TroopData found = left[random.Next(left.Length)];
            AddCat(found.id);
            return found;
        }

        /// <summary>Only for development: the next cat that the player lacks, found right now. Null if there is none.</summary>
        public TroopData FindNext(GameData data)
        {
            Tamper();
            TroopData found = Array.Find(data.troops, t => !Has(t));
            if (found != null)
                AddCat(found.id);
            return found;
        }

        /// <summary>Only for development: loses the cats found, and starts counting the entries again.</summary>
        public void ResetCats()
        {
            Tamper();
            cats.Clear();
            entries.Clear();
        }

        /// <summary>
        /// Only for development: leaves it as that of someone who has never played, who can be in the ranking again. Only what they
        /// said about showing their name stays.
        /// </summary>
        public void ResetAll()
        {
            experience.Clear();
            unlocked.Clear();
            ResetCats();
            bosses.Clear();
            enemies.Clear();
            scenes.Clear();
            HasSeenTutorial = false;
            Wins = 0;
            ResetRecord();
            Statistics = new Statistics();
            Best = null;
            // The server still knows what the player has won, and gives it back.
            skins.Clear();
            worn.Clear();
            // The last thing, because the ones before mark it.
            IsTampered = false;
        }

        /// <summary>
        /// Whether the player has used any button of development. The progress carries the mark wherever it goes, and only
        /// <see cref="ResetAll"/> takes it away.
        /// </summary>
        public bool IsTampered { get; private set; }

        /// <summary>Call it when a button of development does anything. What the player had in the ranking goes too.</summary>
        public void Tamper()
        {
            IsTampered = true;
            Best = null;
        }

        /// <summary>The run that the ranking compares with those of the others. Null for none.</summary>
        public RunResult Best { get; private set; }

        public RankingChoice Ranking { get; set; }

        /// <summary>Whether to ask the player how they want to be in the ranking, on the way back to the menu.</summary>
        /// <param name="left">The run that they leave, or null. One of an event is not for the ranking, so it can wait.</param>
        public bool AsksRanking(GameSession left) => Ranking == RankingChoice.NotAsked && Best != null && (left == null || !left.IsEvent);

        internal void SetBest(RunResult run)
        {
            if (!IsTampered)
                Best = run;
        }

        private void AddCat(string id)
        {
            if (!cats.Contains(id))
                cats.Add(id);
        }

        /// <summary>The progress of an event, where everybody has the same cats and upgrades. It is not saved.</summary>
        /// <param name="cats">What the event gives. The cats that everybody has are always there, but without upgrades if it does not name them.</param>
        public static Progress ForEvent(GameData data, EventCat[] cats)
        {
            var progress = new Progress();
            foreach (EventCat cat in cats ?? new EventCat[0])
            {
                TroopData type = Array.Find(data.troops, t => t.id == cat.id);
                if (type == null)
                    continue;
                progress.AddCat(type.id);
                foreach (string last in cat.upgrades ?? new string[0])
                {
                    UpgradeData upTo = Array.Find(type.upgrades, u => u.Id == last);
                    foreach (UpgradeData upgrade in type.upgrades)
                        if (upTo != null && upgrade.tier <= upTo.tier && (string.IsNullOrEmpty(upgrade.branch) || upgrade.branch == upTo.branch))
                            progress.Keep(type.id, upgrade.Id);
                }
            }
            return progress;
        }

        /// <summary>Returns whether the player did not have it.</summary>
        public bool AddSkin(string id) => Meet(skins, id);

        public bool HasSkin(SkinData skin) => skins.Contains(skin.id);

        /// <summary>What the cats of a type wear. Null for their own look.</summary>
        public SkinData SkinOf(string troopId, GameData data) => Array.Find(data.skins, s => s.troop == troopId && worn.Contains(s.id));

        /// <summary>From then on the cats of that type wear it.</summary>
        /// <param name="skin">Null for their own look. One that the player lacks changes nothing.</param>
        public void Wear(string troopId, SkinData skin, GameData data)
        {
            if (skin != null && (skin.troop != troopId || !HasSkin(skin)))
                return;
            foreach (SkinData other in data.skins)
                if (other.troop == troopId)
                    worn.Remove(other.id);
            if (skin != null)
                worn.Add(skin.id);
        }

        /// <summary>Call it when a boss comes out. Returns whether it is the first time that the player sees it.</summary>
        public bool MeetBoss(string id) => Meet(bosses, id);

        /// <summary>The same for the common ones.</summary>
        public bool MeetEnemy(string id) => Meet(enemies, id);

        /// <summary>Call it when a scene of the story closes, however it does. From then on, the player can skip it.</summary>
        public void SeeScene(string id) => Meet(scenes, id);

        public bool HasSeenScene(string id) => scenes.Contains(id);

        /// <summary>Whether the player has finished the tutorial or skipped it. Until then it comes before the first run, and what the cats earn in it stays.</summary>
        public bool HasSeenTutorial { get; private set; }

        public void SeeTutorial() => HasSeenTutorial = true;

        /// <summary>Whether the statistics show this kind of a common enemy: the player has weakened it.</summary>
        /// <param name="variant">Null for the plain one.</param>
        public bool HasDiscovered(EnemyData enemy, VariantData variant) => Statistics.WeakenedOf(enemy, variant) > 0;

        /// <summary>Whether the statistics show a boss: it is enough to have seen it. Files from before version 6 only say which ones were weakened.</summary>
        public bool HasDiscoveredBoss(EnemyData boss) => bosses.Contains(boss.id) || Statistics.WeakenedOf(boss) > 0;

        private static bool Meet(List<string> known, string id)
        {
            if (known.Contains(id))
                return false;
            known.Add(id);
            return true;
        }

        /// <summary>Runs in which the last phase was cleared.</summary>
        public int Wins { get; private set; }
        /// <summary>Wave of the endless mode in which the best run was lost, counting from 1. Zero for none.</summary>
        public int Record { get; private set; }

        public Statistics Statistics { get; private set; } = new Statistics();

        public void AddWin() => Wins++;

        /// <summary>Returns whether it is a new record.</summary>
        /// <param name="wave">The one in which the run was lost, counting from 1.</param>
        public bool LoseEndless(int wave)
        {
            if (wave <= Record)
                return false;
            Record = wave;
            return true;
        }

        /// <summary>Only for development.</summary>
        public void ResetRecord()
        {
            Tamper();
            Record = 0;
        }

        /// <summary>What the type has left to spend.</summary>
        public int ExperienceOf(string troopId) => experience.TryGetValue(troopId, out int points) ? points : 0;

        public void Add(string troopId, int points) =>
            experience[troopId] = (int)Math.Min(int.MaxValue, (long)ExperienceOf(troopId) + Math.Max(0, points));

        /// <summary>Only for development: leaves a type without experience or unlocked upgrades.</summary>
        public void Reset(string troopId)
        {
            Tamper();
            experience.Remove(troopId);
            unlocked.Remove(troopId);
        }

        public bool IsUnlocked(TroopData type, UpgradeData upgrade) =>
            unlocked.TryGetValue(type.id, out List<string> upgrades) && upgrades.Contains(upgrade.Id);

        /// <summary>Whether the upgrade is still locked, the one before it is not, and there is experience for it.</summary>
        public bool CanUnlock(TroopData type, UpgradeData upgrade) =>
            ExperienceOf(type.id) >= type.ExperienceFor(upgrade) && !IsUnlocked(type, upgrade) && FollowsUnlocked(type, upgrade);

        /// <summary>Spends experience on one upgrade of one branch. Returns false, and spends nothing, when it cannot.</summary>
        public bool Unlock(TroopData type, UpgradeData upgrade)
        {
            if (!CanUnlock(type, upgrade))
                return false;
            experience[type.id] -= type.ExperienceFor(upgrade);
            Keep(type.id, upgrade.Id);
            return true;
        }

        /// <summary>Whether the upgrade before it is unlocked, or it is the first.</summary>
        public bool FollowsUnlocked(TroopData type, UpgradeData upgrade) =>
            upgrade.tier == 1 || Array.Exists(type.upgrades, before => before.tier == upgrade.tier - 1 &&
                (string.IsNullOrEmpty(before.branch) || before.branch == upgrade.branch) && IsUnlocked(type, before));

        private void Keep(string troopId, string upgradeId)
        {
            if (!unlocked.TryGetValue(troopId, out List<string> upgrades))
                unlocked[troopId] = upgrades = new List<string>();
            if (!upgrades.Contains(upgradeId))
                upgrades.Add(upgradeId);
        }
    }
}
