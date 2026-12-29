using System;
using System.Collections.Generic;
using System.Linq;
using KingOfTheStreet.Core;

/// <summary>Plays whole runs to judge the balance: dotnet run --project Tools/CoreTests -- --balance</summary>
internal static class Bots
{
    public static void Report(Func<GameData> load)
    {
        foreach (int limit in new[] { 0, 1, 2, 4, 8, 16, 32 })
        {
            GameData data = load();
            var session = new GameSession(data, 1);
            var log = new List<string>();
            float time = 0;
            session.StateChanged += state =>
            {
                if (state != SessionState.Fighting && state != SessionState.Waiting)
                    log.Add($"{session.Phase.id} {state}: {session.Escaped} escaped, {session.Troops.Count} troops, {session.Money} money, {time / 60:0.0} min");
            };
            while (!session.IsOver)
            {
                if (session.State == SessionState.PhaseCleared)
                    session.StartNextPhase();
                Buy(data, session, limit);
                session.Advance(0.5f);
                time += 0.5f;
            }
            Console.WriteLine($"At most {limit} troops, wave {session.WaveIndex + 1}");
            log.ForEach(line => Console.WriteLine("  " + line));
        }
    }

    // Alternates both troops and always takes the free cell that covers most of the road.
    private static void Buy(GameData data, GameSession session, int limit)
    {
        while (session.Troops.Count < limit)
        {
            TroopData type = data.troops[session.Troops.Count % data.troops.Length];
            if (!session.CanAfford(type))
                return;
            var cells = from x in Enumerable.Range(0, data.run.gridWidth)
                        from y in Enumerable.Range(0, data.run.gridHeight)
                        let cell = new Cell(x, y)
                        where session.IsFree(cell)
                        orderby session.Route.Cells.Count(c =>
                            new Point(x, y).DistanceTo(new Point(c.x, c.y)) <= session.RangeOf(type)) descending
                        select (Cell?)cell;
            Cell? best = cells.FirstOrDefault();
            if (best == null)
                return;
            session.PlaceTroop(type, best.Value);
        }
    }
}
