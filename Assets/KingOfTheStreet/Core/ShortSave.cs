using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// The progress of the player in as few bytes as possible, for <see cref="SaveCode"/>. It loses nothing: it leaves the names
    /// out, because both sides know them and their order, and tells each number from what the ones before it make likely.
    /// </summary>
    internal static class ShortSave
    {
        /// <summary>The names that a code can hold, in the order in which it tells them.</summary>
        private sealed class Names
        {
            public int version;
            /// <summary>The troops that everybody has.</summary>
            public string[] firstTroops;
            /// <summary>The ones that have to be found.</summary>
            public string[] otherTroops;
            public string[] upgrades;
            public string[] commons;
            public string[] bosses;
            public string[] variants;
            public string[] phases;
            public string[] scenes;
            /// <summary>Since version 11.</summary>
            public string[] skins;
        }

        /// <summary>
        /// The codes that players have already copied need these as they are: never change one. When the game has a new name, or
        /// <see cref="Progress.CurrentVersion"/> goes up, add another at the end with all of them. A test tells when it is missing.
        /// </summary>
        private static readonly Names[] Editions =
        {
            new Names
            {
                version = 9,
                firstTroops = new[] { "basic_cat", "stone_cat", "sick_cat", "float_cat" },
                otherTroops = new[] { "bowling_cat", "kite_cat", "music_cat", "laser_cat", "surf_cat", "ufo_cat" },
                upgrades = new[] { "1", "2", "3a", "4a", "5a", "3b", "4b", "5b", "3c", "4c", "5c" },
                commons = new[] { "mouse", "bird", "trench_coat", "coat_mouse", "pigeon", "hamster", "duck", "vole", "hen", "chick" },
                bosses = new[]
                {
                    "robot_vacuum", "poodle", "mop", "toy_car", "garbage_truck", "courier", "loud_car", "pedestrian",
                    "crow", "kid", "bulldog", "dog_catcher", "wolf", "scarecrow", "tractor", "bear"
                },
                variants = new[] { "tough", "fast", "high" },
                phases = new[] { "house", "street", "park", "countryside", "night" },
                scenes = new[] { "postcard", "escape", "green_place", "last_stretch", "arrival", "paw_print" }
            },
            // The ranking.
            new Names
            {
                version = 10,
                firstTroops = new[] { "basic_cat", "stone_cat", "sick_cat", "float_cat" },
                otherTroops = new[] { "bowling_cat", "kite_cat", "music_cat", "laser_cat", "surf_cat", "ufo_cat" },
                upgrades = new[] { "1", "2", "3a", "4a", "5a", "3b", "4b", "5b", "3c", "4c", "5c" },
                commons = new[] { "mouse", "bird", "trench_coat", "coat_mouse", "pigeon", "hamster", "duck", "vole", "hen", "chick" },
                bosses = new[]
                {
                    "robot_vacuum", "poodle", "mop", "toy_car", "garbage_truck", "courier", "loud_car", "pedestrian",
                    "crow", "kid", "bulldog", "dog_catcher", "wolf", "scarecrow", "tractor", "bear"
                },
                variants = new[] { "tough", "fast", "high" },
                phases = new[] { "house", "street", "park", "countryside", "night" },
                scenes = new[] { "postcard", "escape", "green_place", "last_stretch", "arrival", "paw_print" }
            },
            // The skins.
            new Names
            {
                version = 11,
                firstTroops = new[] { "basic_cat", "stone_cat", "sick_cat", "float_cat" },
                otherTroops = new[] { "bowling_cat", "kite_cat", "music_cat", "laser_cat", "surf_cat", "ufo_cat" },
                upgrades = new[] { "1", "2", "3a", "4a", "5a", "3b", "4b", "5b", "3c", "4c", "5c" },
                commons = new[] { "mouse", "bird", "trench_coat", "coat_mouse", "pigeon", "hamster", "duck", "vole", "hen", "chick" },
                bosses = new[]
                {
                    "robot_vacuum", "poodle", "mop", "toy_car", "garbage_truck", "courier", "loud_car", "pedestrian",
                    "crow", "kid", "bulldog", "dog_catcher", "wolf", "scarecrow", "tractor", "bear"
                },
                variants = new[] { "tough", "fast", "high" },
                phases = new[] { "house", "street", "park", "countryside", "night" },
                scenes = new[] { "postcard", "escape", "green_place", "last_stretch", "arrival", "paw_print" },
                skins = new[] { "basic_cat_tortie" }
            }
        };

        /// <returns>Null if the progress has something that does not fit here.</returns>
        public static byte[] Write(ProgressFile file)
        {
            int edition = Editions.Length - 1;
            if (file.version != Editions[edition].version)
                return null;
            var left = new Content(file, Editions[edition].phases);
            var coder = new BitCoder();
            coder.Number(edition, new NumberOdds(0), 0);
            Tell(coder, Editions[edition], left);
            return left.IsEmpty ? coder.Finish() : null;
        }

        /// <param name="isLater">Whether it comes from a later version of the game.</param>
        /// <returns>Null if it cannot be read.</returns>
        public static ProgressFile Read(byte[] bytes, int start, out bool isLater)
        {
            var coder = new BitCoder(bytes, start);
            int edition = coder.Number(0, new NumberOdds(0), 0);
            isLater = edition >= Editions.Length;
            if (isLater)
                return null;
            Content content = Tell(coder, Editions[edition], new Content());
            return coder.IsBroken ? null : content.ToFile(Editions[edition].version, Editions[edition].phases);
        }

        /// <summary>Goes through all of it, and it is the same way for both sides: the coder writes each number, or gives the one that it reads.</summary>
        /// <param name="from">It takes out what it writes. Empty to read.</param>
        private static Content Tell(BitCoder coder, Names names, Content from)
        {
            var to = new Content();
            // How often each thing happened before, no and yes. They only make the code shorter, but changing one breaks the older codes.
            var never = new Odds(60, 1);
            var maybe = new Odds(1, 1);
            var always = new Odds(1, 30);

            int Number(string list, string key, NumberOdds odds, int like) => to.Put(list, key, coder.Number(from.Take(list, key), odds, like));
            bool Flag(string list, string key, Odds odds) => to.Put(list, key, coder.Flag(from.Take(list, key) != 0, odds) ? 1 : 0) != 0;

            int runs = Number(Content.Single, "runs", new NumberOdds(5), 0);
            var clearedOdds = new NumberOdds(0);
            int cleared = runs;
            foreach (string phase in names.phases)
                cleared = Number(Content.Phases, phase, clearedOdds, cleared);
            // Each win clears the last phase, so they are the same but in old files.
            string last = names.phases[names.phases.Length - 2];
            int lastCleared = to.Of(Content.Phases, last);
            if (coder.Flag(from.Of(Content.Single, "wins") == lastCleared, always))
            {
                from.Take(Content.Single, "wins");
                to.Put(Content.Single, "wins", lastCleared);
            }
            else
                Number(Content.Single, "wins", new NumberOdds(0), lastCleared);
            Number(Content.Single, "record", new NumberOdds(4), lastCleared > 0 ? 15 : 0);
            Number(Content.Single, "farthestPhase", new NumberOdds(2), 3);
            Number(Content.Single, "farthestWave", new NumberOdds(3), 7);
            Flag(Content.Single, "tutorial", always);
            var entryOdds = new NumberOdds(3);
            foreach (string phase in names.phases)
                Number(Content.Entries, phase, entryOdds, 7);
            foreach (string scene in names.scenes)
                Flag(Content.Scenes, scene, maybe);

            var foundOdds = new Odds(1, 1);
            var experienceOdds = new NumberOdds(15);
            var placedOdds = new NumberOdds(6);
            var boughtOdds = new NumberOdds(0);
            // One for each tier, because the last ones take far longer.
            var unlockedOdds = new Odds[10];
            for (int i = 0; i < unlockedOdds.Length; i++)
                unlockedOdds[i] = new Odds(1, 1);
            var missingOdds = new NumberOdds(0);
            int experience = 0, placed = 0;
            for (int i = 0; i < names.firstTroops.Length + names.otherTroops.Length; i++)
            {
                bool isFirst = i < names.firstTroops.Length;
                string troop = isFirst ? names.firstTroops[i] : names.otherTroops[i - names.firstTroops.Length];
                bool has = Flag(Content.Cats, troop, isFirst ? never : foundOdds) || isFirst;
                // Whoever lacks it has nothing of it.
                if (!coder.Flag(has || from.HasOf(troop), has ? always : never))
                    continue;
                int points = Number(Content.Experience, troop, has ? experienceOdds : missingOdds, experience);
                int times = Number(Content.Placed, troop, has ? placedOdds : missingOdds, placed);
                experience = points > 0 ? points : experience;
                placed = times > 0 ? times : placed;
                foreach (string upgrade in names.upgrades)
                {
                    string before = Before(upgrade);
                    int tier = upgrade[0] - '0';
                    bool follows = before == null || to.Of(Content.Unlocked, troop + "." + before) != 0;
                    bool isUnlocked = Flag(Content.Unlocked, troop + "." + upgrade, follows ? unlockedOdds[tier] : never);
                    // It is bought at most as many times as the one before it.
                    int most = before == null ? times : to.Of(Content.Bought, troop + "." + before);
                    if (isUnlocked && most > 0)
                        Number(Content.Bought, troop + "." + upgrade, boughtOdds, most);
                    else if (coder.Flag(from.Of(Content.Bought, troop + "." + upgrade) > 0, never))
                        Number(Content.Bought, troop + "." + upgrade, missingOdds, most);
                }
            }

            var seenOdds = new Odds(30, 1);
            var metOdds = new Odds(1, 1);
            var weakenedOdds = new NumberOdds(8);
            var variantOdds = new NumberOdds(0);
            int weakened = 0;
            foreach (string enemy in names.commons)
            {
                int count = Number(Content.Weakened, enemy, weakenedOdds, weakened);
                weakened = count > 0 ? count : weakened;
                foreach (string variant in names.variants)
                    if (count > 0 || coder.Flag(from.Of(Content.Weakened, enemy + "." + variant) > 0, never))
                        Number(Content.Weakened, enemy + "." + variant, variantOdds, count / 3);
                Flag(Content.Enemies, enemy, count > 0 ? always : seenOdds);
            }
            var bossOdds = new NumberOdds(0);
            int beaten = lastCleared / 4;
            foreach (string boss in names.bosses)
            {
                int count = Number(Content.Weakened, boss, bossOdds, beaten);
                beaten = count > 0 ? count : beaten;
                foreach (string variant in names.variants)
                    if (coder.Flag(from.Of(Content.Weakened, boss + "." + variant) > 0, never))
                        Number(Content.Weakened, boss + "." + variant, missingOdds, 1);
                Flag(Content.Bosses, boss, count > 0 ? always : metOdds);
            }
            if (names.version < 10)
                return to;
            Flag(Content.Single, "tampered", never);
            Number(Content.Single, "ranking", new NumberOdds(0), 1);
            int waves = Number(Content.Single, "bestWaves", new NumberOdds(3), 30);
            if (coder.Flag(waves > 0 || from.Of(Content.Single, "bestPoints") > 0 || from.Of(Content.Single, "bestMoney") > 0, waves > 0 ? always : never))
            {
                Number(Content.Single, "bestPoints", new NumberOdds(12), 0);
                Number(Content.Single, "bestMoney", new NumberOdds(12), 0);
            }
            if (names.version < 11)
                return to;
            var wonOdds = new Odds(8, 1);
            foreach (string skin in names.skins)
                if (Flag(Content.Skins, skin, wonOdds))
                    Flag(Content.Worn, skin, maybe);
            return to;
        }

        /// <summary>The upgrade that has to come first. Null if there is none.</summary>
        private static string Before(string upgrade)
        {
            int tier = upgrade[0] - '0';
            return tier == 1 ? null : (tier - 1) + (tier > 3 ? upgrade.Substring(1) : "");
        }

        /// <summary>All the numbers of a progress, each in a list and under a name. Zero is the same as not being there.</summary>
        private sealed class Content
        {
            public const string Single = "single", Phases = "phases", Entries = "entries", Scenes = "scenes", Cats = "cats", Experience = "experience",
                Unlocked = "unlocked", Placed = "placed", Bought = "bought", Weakened = "weakened", Enemies = "enemies", Bosses = "bosses",
                Skins = "skins", Worn = "worn";

            private readonly Dictionary<string, Dictionary<string, int>> lists = new Dictionary<string, Dictionary<string, int>>();
            private bool isStrange;

            public Content() { }

            public Content(ProgressFile file, string[] phases)
            {
                Put(Single, "wins", file.wins);
                Put(Single, "record", file.record);
                Put(Single, "tutorial", file.tutorial ? 1 : 0);
                Put(Single, "tampered", file.tampered ? 1 : 0);
                Put(Single, "ranking", file.ranking);
                Put(Single, "bestWaves", file.best?.waves ?? 0);
                Put(Single, "bestPoints", file.best?.points ?? 0);
                Put(Single, "bestMoney", file.best?.money ?? 0);
                foreach (TroopProgress troop in file.troops ?? new TroopProgress[0])
                {
                    Put(Experience, troop.id, troop.experience);
                    foreach (string upgrade in troop.upgrades ?? new string[0])
                        Put(Unlocked, troop.id + "." + upgrade, 1);
                }
                foreach (PhaseEntries phase in file.entries ?? new PhaseEntries[0])
                    Put(Entries, phase.phase, phase.count);
                PutAll(Cats, file.cats);
                PutAll(Scenes, file.scenes);
                PutAll(Enemies, file.enemies);
                PutAll(Bosses, file.bosses);
                PutAll(Skins, file.skins);
                PutAll(Worn, file.worn);
                StatisticsFile statistics = file.statistics ?? new StatisticsFile();
                Put(Single, "runs", statistics.runs);
                Put(Single, "farthestWave", statistics.farthestWave);
                if (!string.IsNullOrEmpty(statistics.farthestPhase))
                {
                    int phase = Array.IndexOf(phases, statistics.farthestPhase);
                    isStrange |= phase < 0;
                    Put(Single, "farthestPhase", phase + 1);
                }
                PutAll(Phases, statistics.phases);
                PutAll(Placed, statistics.placed);
                PutAll(Bought, statistics.upgrades);
                PutAll(Weakened, statistics.weakened);
            }

            /// <summary>Whether everything has been taken out.</summary>
            public bool IsEmpty
            {
                get
                {
                    foreach (Dictionary<string, int> list in lists.Values)
                        if (list.Count > 0)
                            return false;
                    return !isStrange;
                }
            }

            public int Of(string list, string key) =>
                lists.TryGetValue(list, out Dictionary<string, int> found) && found.TryGetValue(key, out int number) ? number : 0;

            public int Take(string list, string key)
            {
                int number = Of(list, key);
                if (number != 0)
                    lists[list].Remove(key);
                return number;
            }

            public int Put(string list, string key, int number)
            {
                isStrange |= number < 0;
                if (number == 0)
                    return 0;
                if (!lists.TryGetValue(list, out Dictionary<string, int> found))
                    lists[list] = found = new Dictionary<string, int>();
                return found[key] = number;
            }

            /// <summary>Whether there is anything of a troop, found or not.</summary>
            public bool HasOf(string troop)
            {
                if (Of(Experience, troop) != 0 || Of(Placed, troop) != 0)
                    return true;
                foreach (string list in new[] { Unlocked, Bought })
                    if (lists.TryGetValue(list, out Dictionary<string, int> found))
                        foreach (string key in found.Keys)
                            if (key.StartsWith(troop + ".", StringComparison.Ordinal))
                                return true;
                return false;
            }

            public ProgressFile ToFile(int version, string[] phases)
            {
                var troops = new Dictionary<string, List<string>>();
                foreach (string troop in Keys(Experience))
                    troops[troop] = new List<string>();
                foreach (string key in Keys(Unlocked))
                {
                    int dot = key.LastIndexOf('.');
                    string troop = key.Substring(0, dot);
                    if (!troops.TryGetValue(troop, out List<string> upgrades))
                        troops[troop] = upgrades = new List<string>();
                    upgrades.Add(key.Substring(dot + 1));
                }
                var progress = new List<TroopProgress>();
                foreach (KeyValuePair<string, List<string>> troop in troops)
                    progress.Add(new TroopProgress { id = troop.Key, experience = Of(Experience, troop.Key), upgrades = troop.Value.ToArray() });
                var entries = new List<PhaseEntries>();
                foreach (string phase in Keys(Entries))
                    entries.Add(new PhaseEntries { phase = phase, count = Of(Entries, phase) });
                int farthest = Of(Single, "farthestPhase");
                return new ProgressFile
                {
                    version = version, troops = progress.ToArray(), wins = Of(Single, "wins"), record = Of(Single, "record"), entries = entries.ToArray(),
                    cats = Keys(Cats), scenes = Keys(Scenes), enemies = Keys(Enemies), bosses = Keys(Bosses), tutorial = Of(Single, "tutorial") != 0,
                    tampered = Of(Single, "tampered") != 0, ranking = Of(Single, "ranking"),
                    best = new RunResult { waves = Of(Single, "bestWaves"), points = Of(Single, "bestPoints"), money = Of(Single, "bestMoney") },
                    skins = Keys(Skins), worn = Keys(Worn),
                    statistics = new StatisticsFile
                    {
                        runs = Of(Single, "runs"), farthestPhase = farthest > 0 && farthest <= phases.Length ? phases[farthest - 1] : "",
                        farthestWave = Of(Single, "farthestWave"),
                        phases = Tallies(Phases), placed = Tallies(Placed), upgrades = Tallies(Bought), weakened = Tallies(Weakened)
                    }
                };
            }

            private string[] Keys(string list)
            {
                if (!lists.TryGetValue(list, out Dictionary<string, int> found))
                    return new string[0];
                var keys = new string[found.Count];
                found.Keys.CopyTo(keys, 0);
                return keys;
            }

            private Tally[] Tallies(string list) => Array.ConvertAll(Keys(list), key => new Tally { id = key, count = Of(list, key) });

            private void PutAll(string list, string[] ids)
            {
                foreach (string id in ids ?? new string[0])
                    Put(list, id, 1);
            }

            private void PutAll(string list, Tally[] tallies)
            {
                foreach (Tally tally in tallies ?? new Tally[0])
                    Put(list, tally.id, tally.count);
            }
        }
    }
}
