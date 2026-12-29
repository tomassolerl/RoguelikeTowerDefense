using System;
using System.Collections.Generic;
using System.Linq;
using KingOfTheStreet.Core;

/// <summary>Every public method is a test.</summary>
internal static class Tests
{
    // A straight road along row 5 of the grid, 21 cells long.
    private static GameData Small(int enemies = 1, float health = 5, int waves = 2, int phases = 2, int maxEscaped = 100) =>
        new GameData
        {
            run = new RunData
            {
                gridWidth = 20, gridHeight = 12, maxEscaped = maxEscaped, startingMoney = 200, waveReward = 25,
                phaseReward = 100, phaseDelay = 30, waveDelay = 4, rangeOffset = 0.5f
            },
            troops = new[]
            {
                new TroopData { id = "melee", cost = 50, damage = 3, attackInterval = 0.5f, range = 1, target = "all" },
                new TroopData { id = "thrower", cost = 80, damage = 2, attackInterval = 1, range = 4, target = "first", projectileSpeed = 12 }
            },
            enemies = new[]
            {
                new EnemyData { id = "mouse", health = health, speed = 1.3f, reward = 10, escapeCount = 1 },
                new EnemyData { id = "boss", health = health, speed = 0.65f, reward = 10, escapeCount = 1 }
            },
            phases = Enumerable.Range(0, phases).Select(p => new PhaseData
            {
                id = "phase" + p,
                route = new[] { new Cell(-1, 5), new Cell(20, 5) },
                bosses = new[] { "boss" },
                waves = Enumerable.Range(0, waves).Select(w => new WaveData
                {
                    spawnInterval = 1,
                    groups = new[] { new WaveGroup { enemy = "mouse", count = enemies } }
                }).ToArray()
            }).ToArray()
        };

    private static void RunUntil(GameSession session, Func<bool> done, float limit = 600)
    {
        for (float t = 0; t < limit; t += GameSession.Step)
        {
            if (done())
                return;
            session.Advance(GameSession.Step);
        }
        throw new Exception("Not reached in " + limit + " s");
    }

    private static void Equal<T>(T expected, T actual, string what)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"{what}: expected {expected}, got {actual}");
    }

    private static void Near(float expected, float actual, float tolerance, string what)
    {
        if (Math.Abs(expected - actual) > tolerance)
            throw new Exception($"{what}: expected {expected}, got {actual}");
    }

    private static void True(bool condition, string what)
    {
        if (!condition)
            throw new Exception(what);
    }

    public static void EnemyWalks1Point3CellsPerSecond()
    {
        var session = new GameSession(Small(), 1);
        RunUntil(session, () => session.Enemies.Count == 1);
        float start = session.Enemies[0].Distance;
        session.Advance(10);
        Near(13, session.Enemies[0].Distance - start, 0.05f, "distance");
        Equal(5f, session.Enemies[0].Position.Y, "row");
    }

    public static void RouteFollowsItsCorners()
    {
        var route = new Route(new[] { new Cell(-1, 2), new Cell(3, 2), new Cell(3, 0) });
        Equal(6f, route.Length, "length");
        Point corner = route.PositionAt(4), end = route.PositionAt(99), middle = route.PositionAt(5);
        True(corner.X == 3 && corner.Y == 2, "corner");
        True(middle.X == 3 && middle.Y == 1, "middle");
        True(end.X == 3 && end.Y == 0, "end");
        True(route.Contains(new Cell(3, 1)) && !route.Contains(new Cell(2, 1)), "cells");
    }

    public static void EscapedEnemiesAreCountedAndPayNothing()
    {
        var session = new GameSession(Small(enemies: 3), 1);
        RunUntil(session, () => session.WaveIndex == 1);
        Equal(3, session.Escaped, "escaped");
        Equal(200 + 25, session.Money, "money");
    }

    public static void RunIsLostAtTheEscapeLimit()
    {
        var session = new GameSession(Small(enemies: 10, maxEscaped: 5), 1);
        RunUntil(session, () => session.IsOver);
        Equal(SessionState.Lost, session.State, "state");
        Equal(5, session.Escaped, "escaped");
        True(session.PlaceTroop(Small().Troop("melee"), new Cell(0, 0)) == null, "placed after the end");
    }

    public static void MeleeHitsEveryoneInRangeAndRewardsTen()
    {
        GameData data = Small(enemies: 2);
        data.phases[0].waves[0].spawnInterval = 0.1f;
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(5, 4));
        int attacks = 0, weakened = 0;
        session.TroopAttacked += _ => attacks++;
        session.EnemyWeakened += _ => weakened++;
        RunUntil(session, () => session.WaveIndex == 1);
        Equal(2, weakened, "weakened");
        True(attacks <= 3, "one attack must hit both enemies, attacks: " + attacks);
        Equal(200 - 50 + 20 + 25, session.Money, "money");
    }

    public static void MeleeDoesNotReachTwoRowsAway()
    {
        GameData data = Small();
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(5, 3));
        RunUntil(session, () => session.WaveIndex == 1);
        Equal(1, session.Escaped, "escaped");
    }

    public static void AttacksKeepTheirInterval()
    {
        GameData data = Small(health: 100000);
        data.enemies[0].speed = 0.1f;
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(0, 4));
        int attacks = 0;
        session.TroopAttacked += _ => attacks++;
        RunUntil(session, () => attacks == 1);
        session.Advance(5.01f);
        Equal(11, attacks, "attacks in five seconds, after the first");
    }

    public static void ThrowerAimsAtTheMostAdvanced()
    {
        GameData data = Small(enemies: 3, health: 1000);
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("thrower"), new Cell(5, 6));
        RunUntil(session, () => session.Enemies.Count == 3 && session.Projectiles.Count > 0);
        Equal(session.Enemies.Max(e => e.Distance), session.Projectiles[0].Target.Distance, "target");
        Enemy first = session.Projectiles[0].Target;
        float before = first.Health;
        RunUntil(session, () => first.Health < before);
        Equal(before - 2, first.Health, "health");
    }

    public static void TroopsOnlyFitOnFreeCellsAndCostMoney()
    {
        GameData data = Small();
        var session = new GameSession(data, 1);
        TroopData melee = data.Troop("melee");
        True(session.PlaceTroop(melee, new Cell(5, 5)) == null, "placed on the road");
        True(session.PlaceTroop(melee, new Cell(20, 0)) == null, "placed off the grid");
        Equal(200, session.Money, "money after refusals");
        True(session.PlaceTroop(melee, new Cell(5, 4)) != null, "refused a free cell");
        True(session.PlaceTroop(melee, new Cell(5, 4)) == null, "placed on another troop");
        Equal(150, session.Money, "money");
        session.PlaceTroop(data.Troop("thrower"), new Cell(0, 0));
        True(session.PlaceTroop(data.Troop("thrower"), new Cell(1, 0)) == null, "placed without money");
        Equal(70, session.Money, "money at the end");
    }

    public static void FirstTroopStartsTheWave()
    {
        GameData data = Small();
        var session = new GameSession(data, 1);
        session.Advance(5);
        Equal(SessionState.Waiting, session.State, "before");
        session.PlaceTroop(data.Troop("melee"), new Cell(5, 4));
        session.Advance(0.1f);
        Equal(SessionState.Fighting, session.State, "after");
    }

    public static void BossClosesTheLastWaveOnly()
    {
        GameData data = Small();
        var session = new GameSession(data, 1);
        var escaped = new List<string>();
        session.EnemyEscaped += e => escaped.Add(e.Data.id);
        RunUntil(session, () => session.State == SessionState.PhaseCleared);
        Equal("mouse,mouse,boss", string.Join(",", escaped), "order");
    }

    public static void NextPhaseReturnsTroopsAndKeepsTheRest()
    {
        GameData data = Small();
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(0, 0));
        RunUntil(session, () => session.State == SessionState.PhaseCleared);
        int money = session.Money, escaped = session.Escaped;
        Equal(200 - 50 + 2 * 25 + 100, money, "money before");
        session.StartNextPhase();
        Equal(money + 50, session.Money, "money after");
        Equal(escaped, session.Escaped, "escaped");
        Equal(0, session.Troops.Count, "troops");
        Equal(1, session.PhaseIndex, "phase");
        Equal(0, session.WaveIndex, "wave");
    }

    public static void LastPhaseWinsTheRun()
    {
        var session = new GameSession(Small(phases: 1), 1);
        RunUntil(session, () => session.IsOver);
        Equal(SessionState.Won, session.State, "state");
    }

    public static void SameSeedGivesTheSameRunAtAnyFrameRate()
    {
        GameData data = Program.LoadGame();
        string Play(float frame)
        {
            var session = new GameSession(data, 42);
            session.PlaceTroop(data.Troop("stone_cat"), new Cell(6, 6));
            for (int i = 0; i < 90 / frame; i++)
                session.Advance(frame);
            return session.Escaped + "/" + session.Money + "/" + session.WaveIndex;
        }
        Equal(Play(1f / 64), Play(1f / 32), "result");
    }

    public static void ShippedDataFollowsTheDesign()
    {
        GameData data = Program.LoadGame();
        Equal(4, data.phases.Length, "phases");
        Equal(100, data.run.maxEscaped, "escape limit");
        Equal(20, data.run.gridWidth, "width");
        Equal(12, data.run.gridHeight, "height");
        True(data.troops.Min(t => t.cost) <= data.run.startingMoney, "no troop is affordable at the start");
        foreach (PhaseData phase in data.phases)
        {
            Equal(10, phase.waves.Length, "waves of " + phase.id);
            True(phase.bosses.Length > 0, "no boss in " + phase.id);
            foreach (string enemy in phase.bosses.Concat(phase.waves.SelectMany(w => w.groups).Select(g => g.enemy)))
                data.Enemy(enemy);
            var route = new Route(phase.route);
            int outside = route.Cells.Count(c => c.x < 0 || c.y < 0 || c.x >= 20 || c.y >= 12);
            Equal(2, outside, "cells outside the grid in " + phase.id);
        }
        foreach (TroopData troop in data.troops)
        {
            True(troop.target == TroopData.TargetAll || troop.target == TroopData.TargetFirst, "target of " + troop.id);
            True(troop.attackInterval > 0, "interval of " + troop.id);
        }
    }

    public static void BothLanguagesHaveEveryText()
    {
        GameData data = Program.LoadGame();
        var spanish = new TextTable(Program.Load<TextFile>("Resources/Texts/es.json"));
        var english = new TextTable(Program.Load<TextFile>("Resources/Texts/en.json"));
        True(new HashSet<string>(spanish.Keys).SetEquals(english.Keys), "the languages have different texts");
        var needed = new HashSet<string>(Program.TextKeysInCode()
            .Concat(data.phases.Select(p => p.nameKey))
            .Concat(data.troops.Select(t => t.nameKey)));
        Equal("", string.Join(" ", needed.Except(spanish.Keys)), "texts without translation");
        Equal("", string.Join(" ", spanish.Keys.Except(needed)), "texts that nothing uses");
        Equal("missing.key", spanish.Get("missing.key"), "fallback");
    }
}
