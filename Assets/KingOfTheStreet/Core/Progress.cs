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
    }

    [Serializable]
    public sealed class TroopProgress
    {
        public string id;
        public int experience;
    }

    /// <summary>What the player keeps from one run to the next: the experience of each type of troop.</summary>
    public sealed class Progress
    {
        public const int CurrentVersion = 1;

        // It also keeps the types that this version of the game does not know.
        private readonly Dictionary<string, int> experience = new Dictionary<string, int>();

        /// <summary>Throws an exception when the file is broken or comes from a later version of the game.</summary>
        public static Progress FromFile(ProgressFile file)
        {
            if (file == null || file.version < 1 || file.troops == null)
                throw new FormatException("The progress file is broken.");
            if (file.version > CurrentVersion)
                throw new NotSupportedException("The progress file comes from a later version of the game.");

            var progress = new Progress();
            foreach (TroopProgress troop in file.troops)
                progress.Add(troop.id, troop.experience);
            return progress;
        }

        public ProgressFile ToFile()
        {
            var troops = new List<TroopProgress>();
            foreach (KeyValuePair<string, int> pair in experience)
                troops.Add(new TroopProgress { id = pair.Key, experience = pair.Value });
            return new ProgressFile { version = CurrentVersion, troops = troops.ToArray() };
        }

        public int ExperienceOf(string troopId) => experience.TryGetValue(troopId, out int points) ? points : 0;

        public void Add(string troopId, int points) =>
            experience[troopId] = (int)Math.Min(int.MaxValue, (long)ExperienceOf(troopId) + Math.Max(0, points));

        public bool Unlocks(TroopData type, int tier) => ExperienceOf(type.id) >= type.ExperienceFor(tier);

        /// <summary>The highest tier that is unlocked. Zero means none.</summary>
        public int TierOf(TroopData type)
        {
            int tier = 0;
            while (tier < UpgradeData.MaxTier && Unlocks(type, tier + 1))
                tier++;
            return tier;
        }
    }
}
