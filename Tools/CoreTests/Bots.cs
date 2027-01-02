using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KingOfTheStreet.Core;

/// <summary>Plays whole runs to judge the balance: dotnet run -c Release --project Tools/CoreTests -- --balance [name]</summary>
internal static class Bots
{
    private const int Runs = 20;

    private sealed class Player
    {
        public string Name;
        /// <summary>The troops it buys, in turns.</summary>
        public string[] Buys;
        public int MaxTroops = int.MaxValue;
        /// <summary>One cat that slows down for each of this many cats: more would only slow down the same enemies.</summary>
        public int SlowingShare = 5;
        /// <summary>The same for the ones that make others attack faster.</summary>
        public int HelpingShare = 5;
        /// <summary>It takes one of this many best cells, at random.</summary>
        public int Choices = 1;
        /// <summary>The highest tier that its experience has unlocked in every type of cat.</summary>
        public int Tier;
        /// <summary>The branches it takes, in turns.</summary>
        public string Branches = "a";
        /// <summary>If set, the cats that slow down take this branch.</summary>
        public string SlowingBranch;
        /// <summary>If set, the cats of the type <see cref="NewCat"/> take this branch.</summary>
        public string NewCatBranch;
        public string NewCat;
        /// <summary>The most cats that it takes to the last tier, among those that do damage. The others stay in <see cref="Rest"/>.</summary>
        public int MaxedCats = int.MaxValue;
        public int Rest = UpgradeData.MaxTier - 1;
        /// <summary>In the last phase it goes straight for cats at the last tier, instead of getting enough of the tier before.</summary>
        public bool Rushes;
        /// <summary>Bad with money: in the last phase it buys this many cats and takes all of them up at the same time.</summary>
        public int Spreads;
        /// <summary>Bad with money: every three waves it sells a cat, at a loss, to buy another one.</summary>
        public bool Resells;
        /// <summary>Bad with money: it never saves. It buys the best upgrade that it can pay now or, without one, another cat.</summary>
        public bool Impulsive;
        /// <summary>With this many cats, it starts to upgrade them.</summary>
        public int UpgradesFrom = 2;
        /// <summary>To compare: its cats never get distracted.</summary>
        public bool NoDistractions;
        /// <summary>Seconds that it takes to move a distracted cat.</summary>
        public float Reaction = 3;
        /// <summary>Whether it moves the prop that lets its cats see most road, whenever it can.</summary>
        public bool MovesProps;
        /// <summary>If set, it spends its experience on whole branches, in this order.</summary>
        public string UnlockOrder;
        /// <summary>After winning, it goes on with the endless mode until it loses.</summary>
        public bool GoesOn;
        /// <summary>If set, it goes straight to the endless mode with this money, as with the buttons of development.</summary>
        public int StartsWith;
        /// <summary>To compare: no common enemy flies high.</summary>
        public bool NoHighFlyers;
        /// <summary>It only uses cells that touch the road.</summary>
        public bool BesideRoad;
        /// <summary>If set, it leaves when it clears this phase, counting from 1.</summary>
        public int LastPhase;
    }

    private sealed class Result
    {
        public bool Won;
        public bool BossEscaped;
        public int Phase;
        public int Wave;
        public int[] Escaped;
        public int Troops;
        public float Minutes;
        /// <summary>Of those, the ones in the endless mode.</summary>
        public float EndlessMinutes;
        public int MostEnemies;
        /// <summary>Wave of the endless mode in which the first enemy escapes, counting from 1. Zero for none.</summary>
        public int FirstEscape;
        public string Attacks;
        public RunResult Ranked;
        /// <summary>From 0 to 1: how far along the road the last boss got.</summary>
        public float BossReached;
        /// <summary>Cats that fell asleep while there was a boss, and cats that it moved.</summary>
        public int Lulled;
        public int Shoved;
        /// <summary>Cats at the last tier when each wave of the last phase starts, and at the end. Shorter if the run ends before.</summary>
        public readonly List<int> Maxed = new List<int>();
        /// <summary>All the money earned until the same moments, spent or not.</summary>
        public readonly List<int> Earned = new List<int>();
    }

    private static readonly string[] AllFour = { "basic_cat", "stone_cat", "float_cat", "sick_cat" };

    private static readonly string[] BasicAndStone = { "basic_cat", "stone_cat" };
    private static readonly string[] WithSick = { "basic_cat", "stone_cat", "sick_cat" };

    private static readonly Player[] Players =
    {
        new Player { Name = "Attention: good cells, without distractions", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", NoDistractions = true },
        new Player { Name = "Attention: good cells, moves cats and props", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", MovesProps = true },
        new Player { Name = "Attention: good cells, moves only cats", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc" },
        new Player { Name = "Attention: good cells, moves cats after 15 s", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", Reaction = 15 },
        new Player { Name = "Attention: good cells, moves nothing", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", Reaction = float.MaxValue },
        new Player { Name = "Attention: careless cells, without distractions", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", NoDistractions = true },
        new Player { Name = "Attention: careless cells, moves cats and props", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", MovesProps = true },
        new Player { Name = "Attention: careless cells, moves only cats", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc" },
        new Player { Name = "Attention: careless cells, moves nothing", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", Reaction = float.MaxValue },
        new Player { Name = "No cats", Buys = new[] { "basic_cat" }, MaxTroops = 0 },
        new Player { Name = "At most 4 cats", Buys = new[] { "basic_cat", "stone_cat" }, MaxTroops = 4 },
        new Player { Name = "At most 10 cats", Buys = new[] { "basic_cat", "stone_cat" }, MaxTroops = 10 },
        new Player { Name = "Only basic cats, best cells", Buys = new[] { "basic_cat" } },
        new Player { Name = "Only stone cats, best cells", Buys = new[] { "stone_cat" } },
        new Player { Name = "Basic and stone, best cells", Buys = new[] { "basic_cat", "stone_cat" } },
        new Player { Name = "Basic and stone, careless cells", Buys = new[] { "basic_cat", "stone_cat" }, Choices = 60 },
        new Player { Name = "Basic, stone and float, best cells", Buys = new[] { "basic_cat", "stone_cat", "float_cat" } },
        new Player { Name = "All four, best cells", Buys = AllFour },
        new Player { Name = "All four, careless cells", Buys = AllFour, Choices = 60 },
        new Player { Name = "Upgrades up to 2", Buys = AllFour, Choices = 60, Tier = 2, Branches = "abc" },
        new Player { Name = "Upgrades up to 3", Buys = AllFour, Choices = 60, Tier = 3, Branches = "abc" },
        new Player { Name = "Upgrades up to 4", Buys = AllFour, Choices = 60, Tier = 4, Branches = "abc" },
        new Player { Name = "Upgrades up to 5", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc" },
        new Player { Name = "None at 5, the rest up to 4", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", MaxedCats = 0 },
        new Player { Name = "1 at 5, the rest up to 4", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", MaxedCats = 1 },
        new Player { Name = "2 at 5, the rest up to 4", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", MaxedCats = 2 },
        new Player { Name = "3 at 5, the rest up to 4", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", MaxedCats = 3 },
        new Player { Name = "4 at 5, the rest up to 4", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", MaxedCats = 4 },
        new Player { Name = "6 at 5, the rest up to 4", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", MaxedCats = 6 },
        new Player { Name = "Rushes", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", Rushes = true },
        new Player { Name = "Rushes, good cells", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", Rushes = true },
        new Player { Name = "14 cats before saving", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", Spreads = 14 },
        new Player { Name = "Bad with money: resells", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", Resells = true },
        new Player { Name = "Bad with money: never saves", Buys = AllFour, Choices = 60, Tier = 5, Branches = "abc", Impulsive = true },
        new Player { Name = "14 cats before saving, good cells", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", Spreads = 14 },
        new Player { Name = "Bad with money: resells, good cells", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", Resells = true },
        new Player { Name = "Bad with money: never saves, good cells", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", Impulsive = true },
        new Player { Name = "2 at 5, good cells", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", MaxedCats = 2 },
        new Player { Name = "3 at 5, good cells", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", MaxedCats = 3 },
        new Player { Name = "4 at 5, good cells", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc", MaxedCats = 4 },
        new Player { Name = "Upgrades up to 5, good cells", Buys = AllFour, Choices = 5, Tier = 5, Branches = "abc" },
        new Player { Name = "Upgrades up to 4 of stone, branch b, good cells", Buys = new[] { "stone_cat" }, Choices = 5, Tier = 4, Branches = "b" },
        new Player { Name = "Upgrades of basic, branch a", Buys = new[] { "basic_cat" }, Choices = 60, Tier = 5, Branches = "a" },
        new Player { Name = "Upgrades of basic, branch b", Buys = new[] { "basic_cat" }, Choices = 60, Tier = 5, Branches = "b" },
        new Player { Name = "Upgrades of basic, branch c", Buys = new[] { "basic_cat" }, Choices = 60, Tier = 5, Branches = "c" },
        new Player { Name = "Upgrades of stone, branch a", Buys = new[] { "stone_cat" }, Choices = 60, Tier = 5, Branches = "a" },
        new Player { Name = "Upgrades of stone, branch b", Buys = new[] { "stone_cat" }, Choices = 60, Tier = 5, Branches = "b" },
        new Player { Name = "Upgrades of stone, branch c", Buys = new[] { "stone_cat" }, Choices = 60, Tier = 5, Branches = "c" },
        new Player { Name = "Upgrades of basic and stone", Buys = BasicAndStone, Choices = 60, Tier = 5, Branches = "a" },
        new Player { Name = "Upgrades of basic, stone and sick, branch a", Buys = WithSick, Choices = 60, Tier = 5, Branches = "a", SlowingBranch = "a" },
        new Player { Name = "Upgrades of basic, stone and sick, branch b", Buys = WithSick, Choices = 60, Tier = 5, Branches = "a", SlowingBranch = "b" },
        new Player { Name = "Upgrades of basic, stone and sick, branch c", Buys = WithSick, Choices = 60, Tier = 5, Branches = "a", SlowingBranch = "c" },
        new Player { Name = "Upgrades of basic, stone and float", Buys = new[] { "basic_cat", "stone_cat", "float_cat" }, Choices = 60, Tier = 5, Branches = "a" },
    };

    /// <summary>Whether the tutorial is as easy as it has to be: its three waves with cats that never get an upgrade, wherever the player puts them.</summary>
    public static void ReportTutorial(GameData data)
    {
        TroopData type = data.Troop(data.tutorial.troop);
        var lesson = new Tutorial(data, new Progress());
        List<Cell> cells = TutorialCells(lesson, type);
        Console.WriteLine($"road {lesson.Session.Route.Length} cells, {cells.Count} places for the first cat");
        Tell("one cat", cells.Select(c => PlayTutorial(data, type, c)).ToList());
        Tell("two cats", (from a in cells from b in cells where a.x * 100 + a.y < b.x * 100 + b.y select PlayTutorial(data, type, a, b)).ToList());

        void Tell(string name, List<int[]> runs)
        {
            for (int wave = 0; wave < 3; wave++)
            {
                int[] escaped = runs.Select(r => r[wave]).OrderBy(e => e).ToArray();
                Console.WriteLine(FormattableString.Invariant($"{name}, wave {wave + 1}: {escaped.Average():0.0} escape, at worst {escaped.Last()}, none in {100.0 * escaped.Count(e => e == 0) / escaped.Length:0} % of the runs, {type.id}"));
            }
        }
    }

    internal static List<Cell> TutorialCells(Tutorial lesson, TroopData type) =>
        (from x in Enumerable.Range(0, 20) from y in Enumerable.Range(0, 12) let cell = new Cell(x, y)
         where lesson.Session.CanPlace(type, cell) && lesson.Accepts(type, cell) select cell).ToList();

    /// <summary>How many escape in each wave, with no upgrades.</summary>
    internal static int[] PlayTutorial(GameData data, TroopData type, params Cell[] cells)
    {
        GameSession session = GameSession.ForTutorial(data, new Progress());
        foreach (Cell cell in cells)
            session.PlaceTroop(type, cell);
        var escaped = new int[session.Phase.waves.Length];
        session.EnemyEscaped += _ => escaped[session.WaveIndex]++;
        while (!session.IsOver)
            session.Advance(0.1f);
        return escaped;
    }

    /// <summary>Sums up many maps of each phase and draws the first ones.</summary>
    public static void ReportMaps(GameData data)
    {
        const int maps = 1000, drawn = 4;
        foreach (PhaseData phase in data.phases)
        {
            PhaseMap[] all = Enumerable.Range(1, maps).AsParallel().AsOrdered()
                .Select(seed => MapGenerator.Create(data.run, phase, seed)).ToArray();
            string Range(Func<PhaseMap, float> value, string format) =>
                $"{all.Min(value).ToString(format)} to {all.Max(value).ToString(format)}, mean {all.Average(value).ToString(format)}";
            Console.WriteLine($"{phase.id}: difficulty {Range(m => m.Difficulty, "0")}; length {Range(m => m.Route.Length, "0")}; " +
                $"hidden {Range(m => m.Hidden, "0%")}; turns {Range(m => m.Fold, "0%")}; props {Range(m => m.Props.Count, "0")}; " +
                $"water spots {Range(m => m.WaterSpots, "0")}");
            for (int i = 0; i < drawn; i++)
            {
                Console.WriteLine($"  map {i + 1}, difficulty {all[i].Difficulty:0}");
                for (int y = data.run.gridHeight - 1; y >= 0; y--)
                    Console.WriteLine("    " + string.Concat(Enumerable.Range(0, data.run.gridWidth).Select(x =>
                    {
                        var cell = new Cell(x, y);
                        return all[i].Route.Contains(cell) ? '#' : all[i].Water.Contains(cell) ? '~' :
                            all[i].Props.Any(p => p.cell.Equals(cell)) ? 'o' : '.';
                    })));
            }
        }
    }

    /// <param name="filter">Only the ways of playing whose name contains it.</param>
    public static void Report(Func<GameData> load, string filter)
    {
        foreach (Player player in Players.Where(p => p.Name.Contains(filter)))
        {
            var results = new Result[Runs];
            Parallel.For(0, Runs, seed => results[seed] = Play(load(), player, seed, null));
            Console.WriteLine($"{player.Name}: wins {results.Count(r => r.Won)} of {Runs}");
            var lost = results.Where(r => !r.Won).Select(r => $"{r.Phase + 1}-{r.Wave + 1}").OrderBy(r => r.Length).ThenBy(r => r);
            Console.WriteLine("  lost in: " + string.Join(" ", lost));
            Console.WriteLine("  lost because the boss escaped, by phase: " + string.Join(" / ",
                Enumerable.Range(0, 4).Select(p => results.Count(r => r.BossEscaped && r.Phase == p))));
            Console.WriteLine("  mean escaped by phase: " + string.Join(" / ",
                Enumerable.Range(0, 4).Select(p => results.Average(r => r.Escaped[p]).ToString("0"))) +
                $", most troops {results.Max(r => r.Troops)}, {results.Average(r => r.Minutes):0} min");
            Console.WriteLine("  attacks in the first run: " + results[0].Attacks);
            foreach (int wave in new[] { 1, 5, 8, 10, 11 })
            {
                Result[] there = results.Where(r => r.Maxed.Count >= wave).ToArray();
                if (there.Length > 0)
                    Console.WriteLine($"  {(wave > 10 ? "after the last wave" : "4-" + wave)}: {there.Average(r => r.Maxed[wave - 1]):0.0} cats at the last tier " +
                        $"({there.Min(r => r.Maxed[wave - 1])} to {there.Max(r => r.Maxed[wave - 1])}), {there.Average(r => r.Earned[wave - 1]):0} earned, in {there.Length} runs");
            }
        }
    }

    /// <summary>
    /// How hard each phase is, with cats up to the upgrade that it asks for and up to one less: how many runs clear it, among
    /// the ones that get there, and what escapes. Also what its waves bring and pay.
    /// </summary>
    public static void ReportPhases(Func<GameData> load, int runs, int only)
    {
        GameData all = load();
        for (int phase = 1; phase <= all.phases.Length; phase++)
        {
            if (only > 0 && only != phase)
                continue;
            PhaseData there = all.phases[phase - 1];
            Console.WriteLine(there.id + ", mean of each wave, as enemies / with a variant / flying high / money: " + string.Join("  ", Enumerable.Range(0, there.waves.Length).Select(wave =>
            {
                List<Spawn>[] waves = Enumerable.Range(1, 200).Select(seed => WaveGenerator.Create(all, there, wave, new SeededRandom(seed), new SeededRandom(seed)).Where(s => !s.IsBoss).ToList()).ToArray();
                return $"{waves.Average(w => w.Count):0.0}/{waves.Average(w => w.Count(s => s.Variant != null)):0.0}/{waves.Average(w => w.Count(s => s.Variant?.fliesHigh == true)):0.0}/{waves.Average(w => w.Sum(s => PaysWithAll(all, s.Enemy))):0}";
            })));
            foreach (int tier in new[] { phase + 1, phase })
                foreach (int choices in new[] { 5, 60 })
                {
                    var player = new Player { Buys = AllFour, Choices = choices, Tier = tier, Branches = "abc", LastPhase = phase };
                    var results = new Result[runs];
                    int number = phase;
                    Parallel.For(0, runs, seed =>
                    {
                        // Only this phase can end the run, so that every run gets to it.
                        GameData data = load();
                        foreach (PhaseData before in data.phases.Take(number - 1))
                            foreach (WaveData wave in before.waves)
                                wave.health = 0.01f;
                        results[seed] = Play(data, player, seed, null);
                    });
                    Console.WriteLine($"  upgrades up to {tier}, {(choices == 5 ? "good" : "careless")} cells: clears {100f * results.Count(r => r.Won) / runs:0} %, " +
                        $"boss escapes {100f * results.Count(r => r.BossEscaped) / runs:0} %, {results.Average(r => r.Escaped[number - 1]):0.0} escape, lost in " +
                        string.Join(" ", results.Where(r => !r.Won).GroupBy(r => r.Wave + 1).OrderBy(g => g.Key).Select(g => g.Key + "x" + g.Count())));
                }
        }
    }

    /// <summary>What an enemy pays with all that comes out of it.</summary>
    private static int PaysWithAll(GameData data, EnemyData enemy) => enemy.reward +
        (enemy.inside > 0 ? enemy.inside * data.Enemy(enemy.insideEnemy).reward : 0) +
        (string.IsNullOrEmpty(enemy.eggEnemy) ? 0 : data.Enemy(enemy.eggEnemy).reward);
    /// <summary>What each new cat changes when it joins the usual four, all of them with every upgrade.</summary>
    /// <param name="filter">Only the teams whose name contains it.</param>
    public static void ReportNewCats(Func<GameData> load, string filter, int runs)
    {
        var teams = new List<(string name, string[] buys, string branch)> { ("nobody", new string[0], null) };
        foreach (string branch in new[] { "a", "b", "c" })
            teams.Add(("float_cat " + branch, new string[0], branch));
        foreach (string cat in new[] { "bowling_cat", "laser_cat", "music_cat", "kite_cat", "surf_cat", "ufo_cat" })
            foreach (string branch in new[] { "a", "b", "c" })
                teams.Add((cat + " " + branch, new[] { cat }, branch));
        teams.Add(("trio of 0.6.0", new[] { "bowling_cat", "laser_cat", "music_cat" }, null));
        teams.Add(("trio of 0.6.5", new[] { "kite_cat", "surf_cat", "ufo_cat" }, null));
        teams.Add(("all ten", new[] { "bowling_cat", "laser_cat", "music_cat", "kite_cat", "surf_cat", "ufo_cat" }, null));
        foreach (var team in teams.Where(t => t.name.Contains(filter)))
        {
            string line = $"{team.name,-15}";
            foreach (int choices in new[] { 5, 60 })
            {
                var player = new Player { Buys = AllFour.Concat(team.buys).ToArray(), Choices = choices, Tier = UpgradeData.MaxTier, Branches = "abc", NewCatBranch = team.branch, NewCat = team.name.Split(' ')[0] };
                var results = new Result[runs];
                Parallel.For(0, runs, seed => results[seed] = Play(load(), player, seed, null));
                line += $"  {(choices == 5 ? "good" : "careless")} cells: wins {100f * results.Count(r => r.Won) / runs:0} %, reaches phase 4 {100f * results.Count(r => r.Phase == 3) / runs:0} %," +
                    $" boss escapes {100f * results.Count(r => r.BossEscaped) / runs:0} %";
            }
            Console.WriteLine(line);
        }
    }

    /// <summary>How hard each boss of a phase is: the same runs, with each of them in turn.</summary>
    /// <param name="runs">Of each way of playing.</param>
    /// <param name="phase">Counting from 1.</param>
    /// <param name="filter">Only these ways of playing, by their whole names, with | between them.</param>
    /// <param name="cats">Instead of the usual number of cats of the phase, to compare it with another one. Zero for the usual one.</param>
    /// <param name="onlyBoss">Only the boss can end the run, so that every run gets to it.</param>
    public static void ReportBosses(Func<GameData> load, int runs, int phase, string filter, int cats, bool onlyBoss)
    {
        // The ones that sometimes win tell more than the ones that always or never do. Each phase asks for one more upgrade.
        int tier = phase + 1, few = cats > 0 ? cats : 3 + 2 * phase;
        foreach (Player player in new[]
        {
            new Player { Name = $"good cells, {few - 1} cats", Choices = 5, MaxTroops = few - 1 },
            new Player { Name = $"careless cells, {few} cats", Choices = 60, MaxTroops = few },
            new Player { Name = $"careless cells, {few + 2} cats", Choices = 60, MaxTroops = few + 2 },
            new Player { Name = $"careless cells, {few + 2} cats, moves them after 15 s", Choices = 60, MaxTroops = few + 2, Reaction = 15 },
            new Player { Name = $"careless cells, {few + 2} cats, never moves them", Choices = 60, MaxTroops = few + 2, Reaction = float.MaxValue },
            new Player { Name = "careless cells", Choices = 60 },
            new Player { Name = "good cells", Choices = 5 },
            new Player { Name = "careless cells, no cat that reaches high", Choices = 60, Buys = new[] { "basic_cat", "float_cat", "sick_cat" }, NoHighFlyers = true },
            new Player { Name = $"careless cells, {few + 2} cats, no cat that reaches high", Choices = 60, MaxTroops = few + 2, Buys = new[] { "basic_cat", "float_cat", "sick_cat" }, NoHighFlyers = true },
            new Player { Name = $"beside the road, {few + 2} cats, none that a child leaves alone", Choices = 60, MaxTroops = few + 2, Buys = new[] { "stone_cat", "sick_cat" }, BesideRoad = true },
            new Player { Name = $"beside the road, {few + 2} cats", Choices = 60, MaxTroops = few + 2, BesideRoad = true },
            // Every cat depends on its ability.
            new Player { Name = "careless cells, only branch c", Choices = 60, Branches = "c" },
            new Player { Name = "good cells, only branch c", Choices = 5, Branches = "c" }
        }.Where(p => filter == "" || filter.Split('|').Contains(p.Name)))
        {
            player.Buys ??= AllFour;
            player.Tier = tier;
            if (player.Branches != "c")
                player.Branches = "abc";
            player.LastPhase = phase;
            Console.WriteLine($"Upgrades up to {tier}, {player.Name}:");
            // The robot vacuum too, which was the only boss until each phase had its own.
            foreach (string boss in load().phases[phase - 1].bosses.Prepend("robot_vacuum").Distinct())
            {
                var results = new Result[runs];
                Parallel.For(0, runs, seed =>
                {
                    GameData data = load();
                    data.phases[phase - 1].bosses = new[] { boss };
                    if (onlyBoss)
                    {
                        data.run.maxEscaped = int.MaxValue;
                        foreach (PhaseData before in data.phases.Take(phase - 1))
                            before.bosses = new[] { "mouse" };
                    }
                    if (player.NoHighFlyers)
                        data.variants = data.variants.Where(v => !v.fliesHigh).ToArray();
                    results[seed] = Play(data, player, seed, null);
                });
                // The runs that end before are the same with all of them.
                Result[] there = results.Where(r => r.Phase == phase - 1 && r.Wave == load().phases[phase - 1].waves.Length - 1 && r.BossReached > 0f).ToArray();
                if (there.Length == 0)
                {
                    Console.WriteLine("  nobody gets to the boss");
                    break;
                }
                Console.WriteLine($"  {boss,-13} beaten in {100f * there.Count(r => r.Won) / there.Length:0} % of {there.Length} runs, " +
                    $"boss escapes {100f * there.Count(r => r.BossEscaped) / there.Length:0} %, " +
                    $"it gets to {100f * there.Average(r => r.BossReached):0} % of the road, {there.Average(r => r.Escaped[phase - 1]):0} escaped, " +
                    $"{there.Average(r => r.Lulled):0.0} cats asleep, {there.Average(r => r.Shoved):0.0} moved");
            }
        }
    }

    /// <summary>How far the runs that win get in the endless mode, and how long it lasts.</summary>
    /// <param name="runs">Of each way of playing, counting the ones that never get there.</param>
    public static void ReportEndless(Func<GameData> load, int runs)
    {
        // The one with which Tomás tried the mode: 4 basic, 3 stone, 2 sick and 2 float cats, all of them at the last tier.
        string[] team =
        {
            "basic_cat", "stone_cat", "float_cat", "basic_cat", "stone_cat", "sick_cat", "basic_cat", "stone_cat", "float_cat", "basic_cat", "sick_cat"
        };
        foreach (Player player in new[]
        {
            new Player { Name = "Good cells", Buys = AllFour, Choices = 5 },
            new Player { Name = "Good cells, moves cats after 15 s", Buys = AllFour, Choices = 5, Reaction = 15 },
            new Player { Name = "Careless cells", Buys = AllFour, Choices = 60 },
            new Player { Name = "Starts with 11 cats at the last tier and buys no more", Buys = team, SlowingShare = 1, MaxTroops = team.Length, Choices = 5, StartsWith = 60000 }
        })
        {
            player.Tier = UpgradeData.MaxTier;
            player.Branches = "abc";
            player.GoesOn = true;
            var results = new Result[runs];
            Parallel.For(0, runs, seed => results[seed] = Play(load(), player, seed, null));
            Result[] there = results.Where(r => r.Phase == load().phases.Length).ToArray();
            string Spread(Func<Result, float> value)
            {
                float[] sorted = there.Select(value).OrderBy(v => v).ToArray();
                return string.Join(" / ", new[] { 0.1f, 0.25f, 0.5f, 0.75f, 0.9f, 1f }.Select(p => sorted[(int)(p * (sorted.Length - 1))].ToString("0")));
            }
            Console.WriteLine($"{player.Name}: {there.Length} of {runs} get there. 10 / 25 / 50 / 75 / 90 / 100 %:");
            if (there.Length == 0)
                continue;
            Console.WriteLine("  wave where they lose: " + Spread(r => r.Wave + 1));
            Console.WriteLine("  wave of the first escape: " + Spread(r => r.FirstEscape));
            Console.WriteLine("  minutes: " + Spread(r => r.EndlessMinutes));
            Console.WriteLine("  most cats: " + Spread(r => r.Troops));
            Console.WriteLine("  most enemies at once: " + Spread(r => r.MostEnemies));
            Console.WriteLine($"  lost because the boss escaped: {there.Count(r => r.BossEscaped)}");
        }
    }

    /// <summary>How far the runs of an event get with what it gives, to choose it: hard, but not impossible.</summary>
    /// <param name="cats">As "basic_cat 5a 4b, bowling_cat 4c": each cat with the last upgrade of each of its branches.</param>
    /// <param name="runs">Of each way of playing.</param>
    /// <param name="seed">The one of the event. Zero for another one in each run.</param>
    public static void ReportEvent(Func<GameData> load, string cats, int runs, int seed)
    {
        EventCat[] given = Given(cats);
        Console.WriteLine(cats);
        string[] buys = given.Select(c => c.id).ToArray();
        foreach (Player player in new[]
        {
            new Player { Name = "good cells", Choices = 5, MovesProps = true },
            new Player { Name = "good cells, slow with the distracted cats", Choices = 5, Reaction = 15 },
            new Player { Name = "careless cells", Choices = 60 },
            new Player { Name = "careless cells, never saves", Choices = 60, Impulsive = true }
        })
        {
            player.Buys = buys;
            player.Tier = UpgradeData.MaxTier;
            player.Branches = "abc";
            player.GoesOn = true;
            var results = new Result[runs];
            Parallel.For(0, runs, i =>
            {
                GameData data = load();
                results[i] = Play(data, player, seed > 0 ? seed : i + 1, Progress.ForEvent(data, given), i);
            });
            int[] waves = results.Select(r => r.Ranked.waves).OrderBy(w => w).ToArray();
            string Wave(float part)
            {
                int wave = waves[(int)(part * (runs - 1))];
                return wave > 40 ? "endless " + (wave - 40) : $"{(wave - 1) / 10 + 1}-{(wave - 1) % 10 + 1}";
            }
            string Share(int from) => $"{100f * waves.Count(w => w > from) / runs:0} %";
            Console.WriteLine($"  {player.Name}: clears the phases {Share(10)}, {Share(20)}, {Share(30)}, {Share(40)}; 10 / 50 / 90 / 100 % of the runs end in {Wave(0.1f)} / {Wave(0.5f)} / {Wave(0.9f)} / {Wave(1f)}");
        }
    }

    /// <summary>Everybody plays the same seed, and some are much kinder than others. This tries many, drawn at random, to choose one.</summary>
    public static void FindEventSeeds(Func<GameData> load, string cats, int seeds)
    {
        const int attempts = 10;
        EventCat[] given = Given(cats);
        int[] drawn = Enumerable.Range(0, seeds).Select(_ => System.Security.Cryptography.RandomNumberGenerator.GetInt32(1, RunSeed.Max)).ToArray();
        var wins = new int[seeds];
        Parallel.For(0, seeds * attempts, i =>
        {
            var player = new Player { Buys = given.Select(c => c.id).ToArray(), Choices = 5, MovesProps = true, Tier = UpgradeData.MaxTier, Branches = "abc" };
            GameData data = load();
            if (Play(data, player, drawn[i % seeds], Progress.ForEvent(data, given), i / seeds).Won)
                System.Threading.Interlocked.Increment(ref wins[i % seeds]);
        });
        Console.WriteLine($"{cats}: of {attempts} attempts with good cells at each seed, wins");
        foreach (var group in wins.Select((w, i) => (w, seed: drawn[i])).GroupBy(p => p.w, p => p.seed).OrderBy(g => g.Key))
            Console.WriteLine($"  {group.Key,2}: {string.Join(" ", group)}");
    }

    private static EventCat[] Given(string cats) => cats.Split(',').Select(c => c.Trim().Split(' '))
        .Select(c => new EventCat { id = c[0], upgrades = c.Skip(1).ToArray() }).ToArray();

    /// <summary>
    /// How many runs each way of playing needs to unlock a whole branch, and all of them. The ones that upgrade play
    /// one run after another from zero, each starting with another branch. The ones that only repeat cats earn the
    /// same in every run, so a few are enough.
    /// </summary>
    /// <param name="filter">Only the cats, among the new ones, whose id contains it.</param>
    public static void ReportExperience(Func<GameData> load, string filter)
    {
        var basic = new[] { "basic_cat" };
        if (filter == "")
            ReportUnlocks(load, "All four, with upgrades", AllFour);
        foreach (TroopData cat in load().troops.Skip(AllFour.Length).Where(t => t.id.Contains(filter)))
            ReportUnlocks(load, "All four and " + cat.id + ", with upgrades", AllFour.Append(cat.id).ToArray());
        if (filter != "")
            return;
        ReportUnlocks(load, "Only basic cats, with upgrades", basic);
        ReportRepeating(load, "All four, only repeating", AllFour);
        ReportRepeating(load, "Only basic cats, only repeating", basic);
    }

    private static void ReportUnlocks(Func<GameData> load, string name, string[] buys)
    {
        const int limit = 200;
        string[] orders = { "abc", "bca", "cab" };
        TroopData[] types = load().troops.Where(t => buys.Contains(t.id)).ToArray();
        var third = new int[orders.Length, types.Length];
        var fourth = new int[orders.Length, types.Length];
        var first = new int[orders.Length, types.Length];
        var all = new int[orders.Length, types.Length];
        Parallel.For(0, orders.Length, p =>
        {
            var player = new Player { Buys = buys, Choices = 60, Tier = UpgradeData.MaxTier, Branches = orders[p], UnlockOrder = orders[p], SlowingBranch = "a" };
            var progress = new Progress();
            for (int run = 1; run <= limit && Enumerable.Range(0, types.Length).Any(t => all[p, t] == 0); run++)
            {
                GameData data = load();
                Play(data, player, p * 1000 + run, progress);
                Unlock(data, progress, player);
                for (int t = 0; t < types.Length; t++)
                {
                    if (third[p, t] == 0 && types[t].upgrades.Any(u => u.tier == 3 && progress.IsUnlocked(types[t], u)))
                        third[p, t] = run;
                    if (fourth[p, t] == 0 && types[t].upgrades.Any(u => u.tier == 4 && progress.IsUnlocked(types[t], u)))
                        fourth[p, t] = run;
                    if (first[p, t] == 0 && types[t].upgrades.Any(u => u.tier == 5 && progress.IsUnlocked(types[t], u)))
                        first[p, t] = run;
                    if (all[p, t] == 0 && types[t].upgrades.All(u => progress.IsUnlocked(types[t], u)))
                        all[p, t] = run;
                }
            }
        });
        Console.WriteLine(name + ", runs until the third tier, the fourth, the first whole branch and all of them:");
        for (int t = 0; t < types.Length; t++)
            Console.WriteLine($"  {types[t].id}: {Row(third, t)}, {Row(fourth, t)}, {Row(first, t)}, {Row(all, t)}");
    }

    /// <summary>Plays one run after another from an empty save, to see how far each one gets and when upgrades arrive.</summary>
    public static void ReportCareer(Func<GameData> load)
    {
        const int players = 6, runs = 60;
        string[] orders = { "abc", "bca", "cab" };
        var results = new (bool won, int phase, int wave, int unlocked, float hours)[players, runs];
        Parallel.For(0, players, p =>
        {
            string order = orders[p % orders.Length];
            var player = new Player { Buys = AllFour, Choices = 60, Tier = UpgradeData.MaxTier, Branches = order, UnlockOrder = order, SlowingBranch = "a" };
            var progress = new Progress();
            float hours = 0;
            for (int run = 0; run < runs; run++)
            {
                GameData data = load();
                Result result = Play(data, player, p * 1000 + run + 1, progress);
                Unlock(data, progress, player);
                hours += result.Minutes / 60;
                results[p, run] = (result.Won, result.Phase, result.Wave, data.troops.Sum(t => t.upgrades.Count(u => progress.IsUnlocked(t, u))), hours);
            }
        });
        string Row(Func<int, string> value) => string.Join("  ", Enumerable.Range(0, players).Select(value));
        Console.WriteLine("Where each player gets to, as phase-wave, and the upgrades it has unlocked:");
        foreach (int run in new[] { 1, 2, 3, 5, 8, 10, 15, 20, 25, 30, 40, 50, 60 })
            Console.WriteLine($"  run {run}, {Enumerable.Range(0, players).Average(p => results[p, run - 1].hours):0.0} h: " + Row(p =>
            {
                var r = results[p, run - 1];
                return $"{(r.won ? "wins" : $"{r.phase + 1}-{r.wave + 1}")} ({r.unlocked})";
            }));
        for (int phase = 1; phase <= 4; phase++)
            Console.WriteLine($"  first run that clears phase {phase}: " + Row(p => (1 + Enumerable.Range(0, runs)
                .TakeWhile(r => !results[p, r].won && results[p, r].phase < phase).Count()).ToString()));
        Console.WriteLine($"  wins in {runs} runs: " + Row(p => Enumerable.Range(0, runs).Count(r => results[p, r].won).ToString()));
        Console.WriteLine("  most runs in a row without unlocks: " + Row(p =>
        {
            int most = 0, current = 0;
            for (int run = 1; run < runs; run++)
            {
                current = results[p, run].unlocked > results[p, run - 1].unlocked ? 0 : current + 1;
                most = Math.Max(most, current);
            }
            return most.ToString();
        }));
    }

    /// <summary>What the two parts of the score of the ranking weigh, by how far the runs get.</summary>
    /// <param name="runs">Of each way of playing.</param>
    public static void ReportRanking(Func<GameData> load, int runs)
    {
        RankingData ranking = load().ranking;
        var all = new List<(RunResult run, int seed)>();
        foreach (int tier in new[] { 0, 1, 2, 3, 4, 5 })
            foreach (int choices in new[] { 5, 60 })
            {
                var player = new Player { Buys = AllFour, Choices = choices, Tier = tier, Branches = "abc", GoesOn = true };
                var results = new RunResult[runs];
                Parallel.For(0, runs, seed => results[seed] = Play(load(), player, seed, null).Ranked);
                all.AddRange(results.Select((r, seed) => (r, seed)));
            }
        double Money(RunResult run) => (double)run.money * ranking.money;
        double Enemies(RunResult run) => (double)run.points * run.waves;
        Console.WriteLine("waves: runs, points of the enemies, points x waves, weighed money, and how much the first is of the second");
        foreach (var group in all.Select(a => a.run).GroupBy(r => (r.waves - 1) / 5).OrderBy(g => g.Key))
        {
            double Middle(Func<RunResult, double> value) => group.Select(value).OrderBy(v => v).ElementAt(group.Count() / 2);
            Console.WriteLine(FormattableString.Invariant($"  {group.Key * 5 + 1,2} to {group.Key * 5 + 5,2}: {group.Count(),4}, {Middle(r => r.points),7:0}, {Middle(Enemies),9:0}, {Middle(Money),9:0}, {Middle(r => Enemies(r) / Money(r)):0.00}"));
        }
        Console.WriteLine("most of both together: " + all.Max(a => Enemies(a.run) + Money(a.run)).ToString("0"));
        // Without the weight of the waves.
        var sums = all.Select(a => (a.run.waves, sum: Enemies(a.run) + Money(a.run))).ToList();
        long pairs = 0, wrong = 0;
        foreach (var a in sums)
            foreach (var b in sums.Where(b => b.waves < a.waves))
            {
                pairs++;
                wrong += b.sum > a.sum ? 1 : 0;
            }
        Console.WriteLine(FormattableString.Invariant($"without the weight of the waves, who got less far goes first in {100.0 * wrong / pairs:0.0} % of the pairs"));
        Console.WriteLine($"runs with exactly the same score as another: {all.Select(a => ranking.ScoreOf(a.run)).GroupBy(s => s).Where(g => g.Count() > 1).Sum(g => g.Count())} of {all.Count}");
    }

    private static string Row(int[,] runs, int column) =>
        string.Join("/", Enumerable.Range(0, runs.GetLength(0)).Select(p => runs[p, column]));

    private static void ReportRepeating(Func<GameData> load, string name, string[] buys)
    {
        const int runs = 9;
        TroopData[] types = load().troops.Where(t => buys.Contains(t.id)).ToArray();
        var earned = new Progress[runs];
        Parallel.For(0, runs, run =>
            Play(load(), new Player { Buys = buys, Choices = 60 }, run, earned[run] = new Progress()));
        Console.WriteLine(name + ", runs until the first whole branch: " + string.Join("  ", types.Select(type =>
            type.id + " " + Math.Ceiling(Enumerable.Range(1, UpgradeData.MaxTier).Sum(tier => (double)type.ExperienceFor(tier)) * runs /
                earned.Sum(p => p.ExperienceOf(type.id))))));
    }

    /// <param name="progress">Null to start with what the player says.</param>
    /// <param name="attempt">Another number is another attempt at the same seed.</param>
    private static Result Play(GameData data, Player player, int seed, Progress progress, int attempt = 0)
    {
        if (progress == null)
        {
            progress = new Progress();
            foreach (TroopData type in data.troops)
                foreach (UpgradeData upgrade in type.upgrades.Where(u => u.tier <= player.Tier).OrderBy(u => u.tier))
                {
                    progress.Add(type.id, type.ExperienceFor(upgrade));
                    progress.Unlock(type, upgrade);
                }
        }
        if (player.NoDistractions)
            foreach (PhaseData phase in data.phases)
                phase.distraction = null;
        var session = new GameSession(data, seed, progress);
        var attacks = data.troops.ToDictionary(t => t.id, _ => 0);
        session.TroopAttacked += t => attacks[t.Type.id]++;
        var random = new Random(seed + attempt * 100003);
        int lost = 0;
        bool resell = false;
        var escaped = new int[data.phases.Length];
        session.EnemyEscaped += e => escaped[Math.Min(session.PhaseIndex, escaped.Length - 1)] += e.Data.escapeCount;
        var result = new Result { Escaped = escaped };
        session.EnemyEscaped += _ =>
        {
            if (session.IsEndless && result.FirstEscape == 0)
                result.FirstEscape = session.WaveIndex + 1;
        };
        void Note()
        {
            if (session.PhaseIndex != data.phases.Length - 1)
                return;
            result.Maxed.Add(session.Troops.Count(t => t.Level == UpgradeData.MaxTier));
            result.Earned.Add(session.Money + session.Troops.Sum(t => t.Spent) + lost);
        }
        session.StateChanged += state =>
        {
            if (state == SessionState.Won || state == SessionState.Fighting)
                Note();
            if (state == SessionState.Fighting)
                resell = player.Resells && session.WaveIndex % 3 == 2;
        };
        while (player.StartsWith > 0 && session.State != SessionState.Won)
        {
            session.SkipPhase();
            if (session.State == SessionState.PhaseCleared)
                session.StartNextPhase();
        }
        session.AddMoney(player.StartsWith);
        int turn = 0;
        var distracted = new Dictionary<Troop, float>();
        Enemy boss = null;
        session.BossAppeared += b =>
        {
            boss = b;
            result.Lulled = result.Shoved = 0;
        };
        session.TroopDistracted += _ => result.Lulled += boss != null && boss.IsActive ? 1 : 0;
        session.TroopShoved += (_, __) => result.Shoved++;
        while (!session.IsOver || player.GoesOn && session.State == SessionState.Won)
        {
            if (session.IsOver)
                session.StartEndless();
            foreach (Troop troop in session.Troops.Where(t => t.IsDistracted))
            {
                distracted.TryGetValue(troop, out float time);
                distracted[troop] = time + 0.5f;
                if (time < player.Reaction)
                    continue;
                distracted.Remove(troop);
                List<Cell> cells = BestCells(data, session, troop.Type, player);
                if (cells.Count > 0)
                {
                    session.MoveTroop(troop, cells[random.Next(cells.Count)]);
                    Center(data, session, troop, player, random);
                }
            }
            if (player.MovesProps && session.CanMoveProps && session.State == SessionState.Fighting)
                MoveProp(data, session);
            if (session.State == SessionState.PhaseCleared && session.PhaseIndex + 1 == player.LastPhase)
                break;
            if (session.State == SessionState.PhaseCleared)
                session.StartNextPhase();
            if (player.UnlockOrder != null)
                Unlock(data, progress, player);
            if (resell && session.Troops.Count > 1)
            {
                Troop sold = session.Troops[random.Next(session.Troops.Count)];
                lost += sold.Spent - session.SellValue(sold);
                session.Sell(sold);
            }
            resell = false;
            while (Upgrade(session, player) && Buy(data, session, player, random, ref turn))
            {
            }
            foreach (Troop troop in session.Troops.Where(session.CanUseAbility))
                session.UseAbility(troop, session.Enemies.OrderBy(e => -e.Distance).Select(e => e.Position).FirstOrDefault());
            result.Troops = Math.Max(result.Troops, session.Troops.Count);
            session.Advance(0.5f);
            result.Minutes += 0.5f / 60;
            if (session.IsEndless)
                result.EndlessMinutes += 0.5f / 60;
            result.MostEnemies = Math.Max(result.MostEnemies, session.Enemies.Count);
        }
        result.BossReached = boss == null ? 0f : boss.Distance / session.Route.Goal;
        result.Won = session.State == SessionState.Won || player.LastPhase > 0 && session.State == SessionState.PhaseCleared;
        result.BossEscaped = session.BossEscaped;
        result.Phase = session.PhaseIndex;
        result.Wave = session.WaveIndex;
        result.Ranked = session.Result;
        result.Attacks = string.Join(", ", attacks.Select(a => a.Key + " " + a.Value));
        return result;
    }

    /// <summary>
    /// Returns false while it saves for the next upgrade. First it takes every cat to what the phase asks for, one after
    /// another. Once it has a good number of cats, it goes on with the upgrades beyond that.
    /// </summary>
    private static bool Upgrade(GameSession session, Player player)
    {
        while (player.Tier > 0)
        {
            if (session.Troops.Count < player.UpgradesFrom)
                return true;
            var options = session.Troops.Select((troop, i) => (troop, upgrade: Next(session, troop, player, i)))
                .Where(n => n.upgrade != null && !n.troop.IsCaught).OrderByDescending(n => n.troop.Level).ToList();
            if (player.Spreads > 0 && session.PhaseIndex == 3)
            {
                // Everyone goes up together, the last one first.
                var lowest = options.LastOrDefault();
                if (session.Troops.Count < player.Spreads || lowest.upgrade == null)
                    return true;
                if (!session.Upgrade(lowest.troop, lowest.upgrade))
                    return false;
                continue;
            }
            if (player.Impulsive)
            {
                var now = options.FirstOrDefault(n => n.upgrade.cost <= session.Money);
                if (now.upgrade == null)
                    return true;
                session.Upgrade(now.troop, now.upgrade);
                continue;
            }
            bool isLast = session.PhaseIndex >= 3;
            int needed = isLast && !player.Rushes ? UpgradeData.MaxTier - 1 : session.Phase.boostLevel;
            var next = options.FirstOrDefault(n => n.troop.Level < needed);
            if (next.upgrade == null && session.Troops.Count >= (isLast ? 8 : 5 + session.PhaseIndex + session.WaveIndex / 2))
                next = options.FirstOrDefault();
            if (next.upgrade == null)
                return true;
            if (!session.Upgrade(next.troop, next.upgrade))
                return false;
        }
        return true;
    }

    private static void Unlock(GameData data, Progress progress, Player player)
    {
        foreach (TroopData type in data.troops)
            while (NextToUnlock(type, progress, player.UnlockOrder) is UpgradeData next && progress.Unlock(type, next))
            {
            }
    }

    private static UpgradeData NextToUnlock(TroopData type, Progress progress, string order) => type.upgrades
        .Where(u => !progress.IsUnlocked(type, u))
        .OrderBy(u => u.branch == "" ? -1 : order.IndexOf(u.branch, StringComparison.Ordinal)).ThenBy(u => u.tier)
        .FirstOrDefault();

    private static UpgradeData Next(GameSession session, Troop troop, Player player, int index)
    {
        if (troop.Level >= player.Tier)
            return null;
        if (player.MaxedCats < int.MaxValue && troop.Level >= player.Rest && (troop.Type.slow > 0 ||
            session.Troops.Count(t => t != troop && t.Level > player.Rest) >= player.MaxedCats))
            return null;
        string branch = troop.Type.slow > 0 && player.SlowingBranch != null
            ? player.SlowingBranch
            : player.NewCatBranch != null && troop.Type.id == player.NewCat ? player.NewCatBranch
            : player.Branches[index % player.Branches.Length].ToString();
        UpgradeData[] options = troop.Type.upgrades.Where(u => u.tier == troop.Level + 1 &&
            (troop.Branch == "" || u.branch == troop.Branch) && session.Progress.IsUnlocked(troop.Type, u) &&
            session.StateOf(troop, u) != UpgradeState.Taken).ToArray();
        // The branch that goes furthest and, among equals, its turn. The last upgrade is for the first cat that took the branch.
        return options.OrderByDescending(u => troop.Type.upgrades.Count(o => o.branch == u.branch && session.Progress.IsUnlocked(troop.Type, o) &&
                (o.tier < UpgradeData.MaxTier || !session.Troops.Any(t => t != troop && t.Type == troop.Type && t.Branch == o.branch))))
            .ThenByDescending(u => u.branch == branch).FirstOrDefault();
    }

    /// <summary>The free cells that reach most road.</summary>
    private static List<Cell> BestCells(GameData data, GameSession session, TroopData type, Player player) =>
        (from x in Enumerable.Range(0, data.run.gridWidth)
         from y in Enumerable.Range(0, data.run.gridHeight)
         let cell = new Cell(x, y)
         where session.CanPlace(type, cell) && (!player.BesideRoad || session.Route.Beside(cell) != null)
         let covered = Worth(session, type, cell)
         where covered > 0
         orderby covered descending
         select cell).Take(player.Choices).ToList();

    /// <summary>Cells of road that it reaches from there or, if it helps others, how many of them.</summary>
    private static float Worth(GameSession session, TroopData type, Cell cell)
    {
        var from = new Point(cell.x, cell.y);
        if (type.Moves)
            return WorthOfWay(session, type, session.CircuitOf(type, cell, from));
        if (type.IsSupport)
            return session.Troops.Count(t => !t.Type.IsSupport && from.DistanceTo(t.Position) <= session.RangeOf(type));
        if (!type.rolls)
            return session.Route.Cells.Count(c => session.Covers(type, from, new Point(c.x, c.y)));
        var roll = session.RollOf(type, cell);
        return roll.to - roll.from;
    }

    /// <summary>The same for the ones that move: the mean along their way.</summary>
    private static float WorthOfWay(GameSession session, TroopData type, Circuit way)
    {
        const int samples = 12;
        float covered = 0;
        for (int i = 0; i < samples; i++)
        {
            Point from = way.PositionAt(way.Length * i / samples);
            covered += session.Route.Cells.Count(c => session.Covers(type, from, new Point(c.x, c.y)));
        }
        return covered / samples;
    }

    /// <summary>Takes the way of a cat that flies to one of the places where it reaches most road.</summary>
    private static void Center(GameData data, GameSession session, Troop troop, Player player, Random random)
    {
        if (!session.CanCenter(troop))
            return;
        float leash = session.LeashOf(troop.Data);
        List<Point> best = (from x in Enumerable.Range(0, data.run.gridWidth)
                            from y in Enumerable.Range(0, data.run.gridHeight)
                            let center = new Point(x, y)
                            where center.DistanceTo(troop.Position) <= leash
                            orderby WorthOfWay(session, troop.Data, session.CircuitOf(troop.Data, troop.Cell, center)) descending
                            select center).Take(Math.Min(player.Choices, 10)).ToList();
        session.CenterTroop(troop, best[random.Next(best.Count)]);
    }

    /// <summary>Moves the prop to the cell around it that lets its cats see most road, unless none improves it.</summary>
    private static void MoveProp(GameData data, GameSession session)
    {
        PhaseMap map = session.Map;
        // Without the weights of the difficulty, which would be worked out for each map.
        var run = new RunData { gridWidth = data.run.gridWidth, gridHeight = data.run.gridHeight, propRadius = data.run.propRadius };
        int Seen(int moved, Cell to)
        {
            var with = new PhaseMap(run, map.Route, map.Water, map.Props.Select((p, i) => i == moved ? new PropData { id = p.id, cell = to } : p).ToArray());
            return session.Troops.Sum(t => map.Route.Cells.Count(c =>
            {
                var road = new Point(c.x, c.y);
                return t.Position.DistanceTo(road) <= session.RangeOf(t.Data) && with.CanSee(t.Position, road);
            }));
        }
        int best = Seen(-1, default), prop = -1;
        Cell place = default;
        for (int i = 0; i < map.Props.Count; i++)
            foreach (Cell cell in session.PlacesForProp(i))
            {
                int seen = Seen(i, cell);
                if (seen <= best)
                    continue;
                (best, prop, place) = (seen, i, cell);
            }
        if (prop >= 0)
            session.MoveProp(prop, place);
        else
            session.SkipPropMove();
    }

    /// <summary>A few cats that slow down or that help others are enough, and they come after some that attack.</summary>
    private static bool IsEnough(GameSession session, TroopData type, Player player) =>
        type.slow > 0 && session.Troops.Count(t => t.Type.slow > 0) >= session.Troops.Count / player.SlowingShare ||
        type.IsSupport && session.Troops.Count(t => t.Type.IsSupport) >= session.Troops.Count / player.HelpingShare;

    /// <summary>Buys one troop. Returns false when it cannot.</summary>
    private static bool Buy(GameData data, GameSession session, Player player, Random random, ref int turn)
    {
        int skipped = 0;
        while (session.Troops.Count < player.MaxTroops && skipped < player.Buys.Length)
        {
            TroopData type = data.Troop(player.Buys[turn % player.Buys.Length]);
            if (IsEnough(session, type, player))
            {
                turn++;
                skipped++;
                continue;
            }
            if (!session.CanAfford(type))
                return false;
            List<Cell> best = BestCells(data, session, type, player);
            turn++;
            // There is no cell for it, such as a water troop on a map without water.
            if (best.Count == 0)
            {
                skipped++;
                continue;
            }
            Troop placed = session.PlaceTroop(type, best[random.Next(best.Count)]);
            Center(data, session, placed, player, random);
            return true;
        }
        return false;
    }
}
