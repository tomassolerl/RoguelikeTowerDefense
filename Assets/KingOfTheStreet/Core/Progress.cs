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
        public const int CurrentVersion = 3;

        // It also keeps the types that this version of the game does not know.
        private readonly Dictionary<string, int> experience = new Dictionary<string, int>();
        private readonly Dictionary<string, List<string>> unlocked = new Dictionary<string, List<string>>();

        /// <summary>Throws an exception when the file is broken or comes from a later version of the game.</summary>
        /// <param name="types">The troops of the game, needed to convert older files.</param>
        public static Progress FromFile(ProgressFile file, TroopData[] types)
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
            if (file.version == 1)
                progress.KeepReachedTiers(types);
            return progress;
        }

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
            return new ProgressFile { version = CurrentVersion, troops = troops.ToArray(), wins = Wins, record = Record };
        }

        /// <summary>Runs in which the last phase was cleared.</summary>
        public int Wins { get; private set; }
        /// <summary>Wave of the endless mode in which the best run was lost, counting from 1. Zero for none.</summary>
        public int Record { get; private set; }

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
        public void ResetRecord() => Record = 0;

        /// <summary>What the type has left to spend.</summary>
        public int ExperienceOf(string troopId) => experience.TryGetValue(troopId, out int points) ? points : 0;

        public void Add(string troopId, int points) =>
            experience[troopId] = (int)Math.Min(int.MaxValue, (long)ExperienceOf(troopId) + Math.Max(0, points));

        /// <summary>Only for development: leaves a type without experience or unlocked upgrades.</summary>
        public void Reset(string troopId)
        {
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
