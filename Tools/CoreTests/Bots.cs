using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KingOfTheStreet.Core;

/// <summary>Plays whole runs to judge the balance: dotnet run -c Release --project Tools/CoreTests -- --balance</summary>
internal static class Bots
{
    private const int Runs = 20;

    private sealed class Player
    {
        public string Name;
        /// <summary>The troops it buys, in turns.</summary>
        public string[] Buys;
        public int MaxTroops = int.MaxValue;
        /// <summary>It takes one of this many best cells, at random.</summary>
        public int Choices = 1;
    }

    private static readonly Player[] Players =
    {
        new Player { Name = "No cats", Buys = new[] { "basic_cat" }, MaxTroops = 0 },
        new Player { Name = "At most 4 cats", Buys = new[] { "basic_cat", "stone_cat" }, MaxTroops = 4 },
        new Player { Name = "At most 10 cats", Buys = new[] { "basic_cat", "stone_cat" }, MaxTroops = 10 },
        new Player { Name = "Only basic cats, best cells", Buys = new[] { "basic_cat" } },
        new Player { Name = "Only stone cats, best cells", Buys = new[] { "stone_cat" } },
        new Player { Name = "Both, best cells", Buys = new[] { "basic_cat", "stone_cat" } },
        new Player { Name = "Both, careless cells", Buys = new[] { "basic_cat", "stone_cat" }, Choices = 60 },
    };

    public static void Report(Func<GameData> load)
    {
        foreach (Player player in Players)
        {
            var results = new (bool won, int phase, int wave, int[] escaped, int troops, float minutes)[Runs];
            Parallel.For(0, Runs, seed => results[seed] = Play(load(), player, seed));
            Console.WriteLine($"{player.Name}: wins {results.Count(r => r.won)} of {Runs}");
            var lost = results.Where(r => !r.won).Select(r => $"{r.phase + 1}-{r.wave + 1}").OrderBy(r => r.Length).ThenBy(r => r);
            Console.WriteLine("  lost in: " + string.Join(" ", lost));
            Console.WriteLine("  mean escaped by phase: " + string.Join(" / ",
                Enumerable.Range(0, 4).Select(p => results.Average(r => r.escaped[p]).ToString("0"))) +
                $", most troops {results.Max(r => r.troops)}, {results.Average(r => r.minutes):0} min");
        }
    }

    private static (bool, int, int, int[], int, float) Play(GameData data, Player player, int seed)
    {
        var session = new GameSession(data, seed);
        var random = new Random(seed);
        var escaped = new int[data.phases.Length];
        session.EnemyEscaped += _ => escaped[session.PhaseIndex]++;
        int troops = 0;
        float time = 0;
        while (!session.IsOver)
        {
            if (session.State == SessionState.PhaseCleared)
                session.StartNextPhase();
            Buy(data, session, player, random);
            troops = Math.Max(troops, session.Troops.Count);
            session.Advance(0.5f);
            time += 0.5f;
        }
        return (session.State == SessionState.Won, session.PhaseIndex, session.WaveIndex, escaped, troops, time / 60);
    }

    private static void Buy(GameData data, GameSession session, Player player, Random random)
    {
        while (session.Troops.Count < player.MaxTroops)
        {
            TroopData type = data.Troop(player.Buys[session.Troops.Count % player.Buys.Length]);
            if (!session.CanAfford(type))
                return;
            var best = (from x in Enumerable.Range(0, data.run.gridWidth)
                        from y in Enumerable.Range(0, data.run.gridHeight)
                        let cell = new Cell(x, y)
                        where session.IsFree(cell)
                        let covered = session.Route.Cells.Count(c =>
                            new Point(x, y).DistanceTo(new Point(c.x, c.y)) <= session.RangeOf(type))
                        where covered > 0
                        orderby covered descending
                        select cell).Take(player.Choices).ToList();
            if (best.Count == 0)
                return;
            session.PlaceTroop(type, best[random.Next(best.Count)]);
        }
    }
}
