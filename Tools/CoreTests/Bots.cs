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
        public int SlowingShare = 10;
        /// <summary>It takes one of this many best cells, at random.</summary>
        public int Choices = 1;
        /// <summary>The highest tier that its experience has unlocked in every type of cat.</summary>
        public int Tier;
        /// <summary>The branches it takes, in turns.</summary>
        public string Branches = "a";
        /// <summary>If set, it upgrades the cats that slow down before the others, and with this branch.</summary>
        public string SlowingBranch;
        /// <summary>With this many cats, plus one every two waves, it starts to upgrade them.</summary>
        public int UpgradesFrom = 6;
    }

    private static readonly string[] AllFour = { "basic_cat", "stone_cat", "float_cat", "sick_cat" };

    private static readonly string[] BasicAndStone = { "basic_cat", "stone_cat" };
    private static readonly string[] WithSick = { "basic_cat", "stone_cat", "sick_cat" };

    private static readonly Player[] Players =
    {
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

    /// <param name="filter">Only the ways of playing whose name contains it.</param>
    public static void Report(Func<GameData> load, string filter)
    {
        foreach (Player player in Players.Where(p => p.Name.Contains(filter)))
        {
            var results = new (bool won, int phase, int wave, int[] escaped, int troops, float minutes, string attacks)[Runs];
            Parallel.For(0, Runs, seed => results[seed] = Play(load(), player, seed, null));
            Console.WriteLine($"{player.Name}: wins {results.Count(r => r.won)} of {Runs}");
            var lost = results.Where(r => !r.won).Select(r => $"{r.phase + 1}-{r.wave + 1}").OrderBy(r => r.Length).ThenBy(r => r);
            Console.WriteLine("  lost in: " + string.Join(" ", lost));
            Console.WriteLine("  mean escaped by phase: " + string.Join(" / ",
                Enumerable.Range(0, 4).Select(p => results.Average(r => r.escaped[p]).ToString("0"))) +
                $", most troops {results.Max(r => r.troops)}, {results.Average(r => r.minutes):0} min");
            Console.WriteLine("  attacks in the first run: " + results[0].attacks);
        }
    }

    /// <summary>
    /// How many runs each way of playing needs to unlock the last tier. The ones that upgrade play one run after
    /// another from zero. The ones that only repeat cats earn the same in every run, so a few are enough.
    /// </summary>
    public static void ReportExperience(Func<GameData> load)
    {
        var basic = new[] { "basic_cat" };
        ReportRuns(load, new Player { Name = "All four, with upgrades", Buys = AllFour, Choices = 60, Tier = UpgradeData.MaxTier, Branches = "abc" });
        ReportRuns(load, new Player { Name = "Only basic cats, with upgrades", Buys = basic, Choices = 60, Tier = UpgradeData.MaxTier, Branches = "abc" });
        ReportRuns(load, new Player { Name = "All four, only repeating", Buys = AllFour, Choices = 60 });
        ReportRuns(load, new Player { Name = "Only basic cats, only repeating", Buys = basic, Choices = 60 });
    }

    private static void ReportRuns(Func<GameData> load, Player player)
    {
        const int players = 4, limit = 60;
        TroopData[] types = load().troops.Where(t => player.Buys.Contains(t.id)).ToArray();
        var needed = new int[players, types.Length];
        Parallel.For(0, players, p =>
        {
            var progress = new Progress();
            int runs = player.Tier > 0 ? limit : 3;
            for (int run = 1; run <= runs && Enumerable.Range(0, types.Length).Any(t => needed[p, t] == 0); run++)
            {
                Play(load(), player, p * 1000 + run, progress);
                for (int t = 0; t < types.Length; t++)
                    if (needed[p, t] == 0 && progress.TierOf(types[t]) == UpgradeData.MaxTier)
                        needed[p, t] = run;
            }
            for (int t = 0; t < types.Length; t++)
                if (needed[p, t] == 0)
                    needed[p, t] = (int)Math.Ceiling((double)types[t].experienceTotal * runs / Math.Max(1, progress.ExperienceOf(types[t].id)));
        });
        Console.WriteLine(player.Name + ", runs until the last tier: " + string.Join("  ", types.Select((type, t) =>
            type.id + " " + string.Join("/", Enumerable.Range(0, players).Select(p => needed[p, t])))));
    }

    /// <param name="progress">Null to start with what the player says.</param>
    private static (bool, int, int, int[], int, float, string) Play(GameData data, Player player, int seed, Progress progress)
    {
        if (progress == null)
        {
            progress = new Progress();
            foreach (TroopData type in data.troops)
                progress.Add(type.id, player.Tier == 0 ? 0 : type.ExperienceFor(player.Tier));
        }
        var session = new GameSession(data, seed, progress);
        var attacks = data.troops.ToDictionary(t => t.id, _ => 0);
        session.TroopAttacked += t => attacks[t.Type.id]++;
        var random = new Random(seed);
        var escaped = new int[data.phases.Length];
        session.EnemyEscaped += _ => escaped[session.PhaseIndex]++;
        int troops = 0, turn = 0;
        float time = 0;
        while (!session.IsOver)
        {
            if (session.State == SessionState.PhaseCleared)
                session.StartNextPhase();
            while (Upgrade(session, player) && Buy(data, session, player, random, ref turn))
            {
            }
            foreach (Troop troop in session.Troops.Where(session.CanUseAbility))
                session.UseAbility(troop, session.Enemies.OrderBy(e => -e.Distance).Select(e => e.Position).FirstOrDefault());
            troops = Math.Max(troops, session.Troops.Count);
            session.Advance(0.5f);
            time += 0.5f;
        }
        return (session.State == SessionState.Won, session.PhaseIndex, session.WaveIndex, escaped, troops, time / 60,
            string.Join(", ", attacks.Select(a => a.Key + " " + a.Value)));
    }

    /// <summary>Returns false while it saves for the next upgrade. It finishes a cat before the next one.</summary>
    private static bool Upgrade(GameSession session, Player player)
    {
        while (player.Tier > 0)
        {
            // One cat more every two waves, so that it neither fills the map nor keeps to the first ones.
            if (session.Troops.Count < player.UpgradesFrom + (session.PhaseIndex * 10 + session.WaveIndex) / 2)
                return true;
            var next = session.Troops.Select((troop, i) => (troop, upgrade: Next(session, troop, player, i)))
                .OrderByDescending(n => player.SlowingBranch != null && n.troop.Type.slow > 0)
                .FirstOrDefault(n => n.upgrade != null);
            if (next.upgrade == null)
                return true;
            if (!session.Upgrade(next.troop, next.upgrade))
                return false;
        }
        return true;
    }

    private static UpgradeData Next(GameSession session, Troop troop, Player player, int index)
    {
        if (troop.Level >= player.Tier || !session.Progress.Unlocks(troop.Type, troop.Level + 1))
            return null;
        string branch = troop.Type.slow > 0 && player.SlowingBranch != null
            ? player.SlowingBranch
            : player.Branches[index % player.Branches.Length].ToString();
        UpgradeData[] options = troop.Type.upgrades.Where(u => u.tier == troop.Level + 1 &&
            (troop.Branch == "" || u.branch == troop.Branch)).ToArray();
        return options.FirstOrDefault(u => u.branch == branch) ?? options[0];
    }

    /// <summary>Buys one troop. Returns false when it cannot.</summary>
    private static bool Buy(GameData data, GameSession session, Player player, Random random, ref int turn)
    {
        int skipped = 0;
        while (session.Troops.Count < player.MaxTroops && skipped < player.Buys.Length)
        {
            TroopData type = data.Troop(player.Buys[turn % player.Buys.Length]);
            if (type.slow > 0 && session.Troops.Count(t => t.Data.slow > 0) >= session.Troops.Count / player.SlowingShare)
            {
                turn++;
                skipped++;
                continue;
            }
            if (!session.CanAfford(type))
                return false;
            var best = (from x in Enumerable.Range(0, data.run.gridWidth)
                        from y in Enumerable.Range(0, data.run.gridHeight)
                        let cell = new Cell(x, y)
                        where session.CanPlace(type, cell)
                        let covered = session.Route.Cells.Count(c =>
                            session.Covers(type, new Point(x, y), new Point(c.x, c.y)))
                        where covered > 0
                        orderby covered descending
                        select cell).Take(player.Choices).ToList();
            turn++;
            // There is no cell for it, such as a water troop on a map without water.
            if (best.Count == 0)
            {
                skipped++;
                continue;
            }
            session.PlaceTroop(type, best[random.Next(best.Count)]);
            return true;
        }
        return false;
    }
}
