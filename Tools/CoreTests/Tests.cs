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
                phaseReward = 100, phaseDelay = 30, waveDelay = 4, rangeOffset = 0.5f,
                propRadius = 0.45f
            },
            troops = new[]
            {
                new TroopData { id = "melee", cost = 50, damage = 3, attackInterval = 0.5f, range = 1, target = "first", splashRadius = 1, splashTargets = 3 },
                new TroopData { id = "thrower", cost = 80, damage = 2, attackInterval = 1, range = 4, target = "first", projectileSpeed = 12, reachesHigh = true },
                new TroopData { id = "slower", cost = 10, attackInterval = 2, range = 3, target = "first", projectileSpeed = 10, reachesHigh = true, slow = 0.5f, slowTime = 3 },
                new TroopData { id = "float", cost = 10, damage = 5, attackInterval = 0.5f, range = 1, target = "nearest", onWater = true }
            },
            enemies = new[]
            {
                new EnemyData { id = "mouse", health = health, speed = 1.3f, reward = 10, escapeCount = 1 },
                new EnemyData { id = "boss", health = health, speed = 0.65f, reward = 10, escapeCount = 1 }
            },
            variants = new[]
            {
                new VariantData { id = "tough", health = 2, speed = 0.5f, size = 1, points = 2 },
                new VariantData { id = "fast", health = 0.5f, speed = 2, size = 1, points = 1 }
            },
            patterns = new[] { new PatternData { id = "steady", minSize = 1, maxSize = 1, gap = 1, pause = 1 } },
            phases = Enumerable.Range(0, phases).Select(p => new PhaseData
            {
                id = "phase" + p,
                route = new[] { new Cell(-1, 5), new Cell(20, 5) },
                bosses = new[] { "boss" },
                enemies = new[] { new EnemyWeight { enemy = "mouse", weight = 1 } },
                waves = Enumerable.Range(0, waves).Select(w => new WaveData
                {
                    points = enemies,
                    spawnInterval = 1,
                    health = 1,
                    variantPower = 1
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

    public static void OneMeleeHitWeakensNeighboursAndRewardsTen()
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

    public static void SplashHurtsTheMostAdvancedAndItsTwoNearest()
    {
        GameData data = Small(enemies: 6, health: 1000);
        // One enemy every 0.26 cells: four of them fit in the area.
        data.phases[0].waves[0].spawnInterval = 0.2f;
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(5, 4));
        int attacks = 0;
        session.TroopAttacked += _ => attacks++;
        RunUntil(session, () => session.Enemies.Count == 6 && attacks == 0);
        RunUntil(session, () => attacks == 2);
        List<Enemy> byAdvance = session.Enemies.OrderByDescending(e => e.Distance).ToList();
        Equal("6,6,6,0,0,0", string.Join(",", byAdvance.Select(e => 1000 - e.Health)), "damage by order of advance");
    }

    public static void SplashDoesNotReachFarEnemies()
    {
        GameData data = Small(enemies: 2, health: 1000);
        // 1.3 cells apart: both in range, but out of the area of each other.
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(5, 4));
        int attacks = 0;
        session.TroopAttacked += _ => attacks++;
        RunUntil(session, () => attacks == 3);
        Equal(9f, 1000 - session.Enemies[0].Health, "damage of the first");
        Equal(1000f, session.Enemies[1].Health, "health of the second");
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
            foreach (string enemy in phase.bosses.Concat(phase.enemies.Select(e => e.enemy)))
                data.Enemy(enemy);
            True(phase.enemies.All(e => e.weight > 0), "weights in " + phase.id);
            True(phase.waves.All(w => w.points > 0 && w.spawnInterval > 0 && w.health > 0), "waves of " + phase.id);
            var route = new Route(phase.route);
            int outside = route.Cells.Count(c => c.x < 0 || c.y < 0 || c.x >= 20 || c.y >= 12);
            Equal(2, outside, "cells outside the grid in " + phase.id);
            var map = new PhaseMap(data.run, phase);
            True(map.Water.All(c => c.x >= 0 && c.y >= 0 && c.x < 20 && c.y < 12), "water outside the grid in " + phase.id);
            foreach (PropData prop in phase.props ?? new PropData[0])
            {
                True(!route.Contains(prop.cell) && !map.Water.Contains(prop.cell), "prop on the road or on water in " + phase.id);
                True(Program.HasSprite(prop.id), "no picture of " + prop.id);
            }
        }
        Equal("street,countryside", string.Join(",", data.phases.Where(p => p.props != null).Select(p => p.id)), "phases with props");
        Equal("park,countryside", string.Join(",", data.phases.Where(p => p.water != null).Select(p => p.id)), "phases with water");
        WaveData[] waves = data.phases.SelectMany(p => p.waves).ToArray();
        for (int i = 1; i < waves.Length; i++)
            True(waves[i].points >= waves[i - 1].points && waves[i].health >= waves[i - 1].health &&
                 waves[i].variantChance >= waves[i - 1].variantChance &&
                 waves[i].variantPower >= waves[i - 1].variantPower, "wave " + (i + 1) + " is easier than the one before");
        foreach (PatternData pattern in data.patterns)
            True(pattern.minSize > 0 && pattern.maxSize >= pattern.minSize && pattern.gap > 0 && pattern.pause > 0,
                "pattern " + pattern.id);
        True(data.variants.Any(v => v.health > 1 && v.speed < 1), "no slow and tough variant");
        True(data.variants.Any(v => v.health < 1 && v.speed > 1), "no fast and weak variant");
        True(data.variants.All(v => v.points > 0), "points of the variants");
        foreach (TroopData troop in data.troops)
        {
            True(new[] { TroopData.TargetAll, TroopData.TargetFirst, TroopData.TargetNearest }.Contains(troop.target), "target of " + troop.id);
            True(Program.HasSprite(troop.id), "no picture of " + troop.id);
            True(troop.projectileSpeed <= 0 || Program.HasSprite(troop.projectile), "no picture of what " + troop.id + " throws");
            True(troop.slow >= 0 && troop.slow < 1 && (troop.slow == 0 || troop.slowTime > 0), "slowness of " + troop.id);
            True(troop.attackInterval > 0, "interval of " + troop.id);
            True(troop.splashRadius <= 0 || troop.splashTargets > 1, "splash of " + troop.id);
        }
    }

    public static void EveryCommonEnemyHasAPictureOfEachVariant()
    {
        GameData data = Program.LoadGame();
        foreach (string enemy in data.phases.SelectMany(p => p.enemies).Select(e => e.enemy).Distinct())
            foreach (VariantData variant in data.variants.Where(v => string.IsNullOrEmpty(v.enemy) || v.enemy == enemy))
                True(Program.HasSprite(enemy + "_" + variant.id), "no picture of " + enemy + "_" + variant.id);
    }

    private static string Describe(IEnumerable<Spawn> wave) =>
        string.Join(" ", wave.Select(s => $"{s.Enemy.id}/{s.Variant?.id}/{s.Delay:0.00}"));

    public static void WavesChangeFromRunToRunButNotWithTheSameSeed()
    {
        GameData data = Program.LoadGame();
        foreach (PhaseData phase in data.phases)
            for (int wave = 0; wave < phase.waves.Length; wave++)
            {
                string Make(int seed) => Describe(WaveGenerator.Create(data, phase, wave, new Random(seed)));
                Equal(20, Enumerable.Range(0, 20).Select(Make).Distinct().Count(), $"different waves in {phase.id} {wave + 1}");
                Equal(Make(7), Make(7), "same seed");
            }
    }

    public static void WavesSpendExactlyTheirPoints()
    {
        GameData data = Program.LoadGame();
        foreach (PhaseData phase in data.phases)
            for (int wave = 0; wave < phase.waves.Length; wave++)
                for (int seed = 0; seed < 50; seed++)
                {
                    List<Spawn> spawns = WaveGenerator.Create(data, phase, wave, new Random(seed));
                    int common = wave == phase.waves.Length - 1 ? spawns.Count - 1 : spawns.Count;
                    Equal(phase.waves[wave].points, spawns.Take(common).Sum(s => s.Variant?.points ?? 1), "points");
                }
    }

    public static void VariantsChangeHealthAndSpeed()
    {
        GameData data = Small(enemies: 40, health: 20, waves: 1);
        data.phases[0].waves[0].variantChance = 1;
        data.phases[0].waves[0].health = 3;
        var session = new GameSession(data, 1);
        var seen = new Dictionary<string, Enemy>();
        session.EnemyEscaped += e => seen[e.Variant?.id ?? e.Data.id] = e;
        RunUntil(session, () => session.State == SessionState.PhaseCleared);
        Equal(120f, seen["tough"].MaxHealth, "tough health");
        Near(0.65f, seen["tough"].Speed, 0.001f, "tough speed");
        Equal(30f, seen["fast"].MaxHealth, "fast health");
        Near(2.6f, seen["fast"].Speed, 0.001f, "fast speed");
        Equal(60f, seen["boss"].MaxHealth, "the boss grows with the wave and has no variant");
        Near(0.65f, seen["boss"].Speed, 0.001f, "boss speed");
    }

    public static void VariantsGrowOnlyInWhatTheyGain()
    {
        GameData data = Small(enemies: 40, health: 20, waves: 1);
        WaveData wave = data.phases[0].waves[0];
        wave.variantChance = 1;
        wave.variantPower = 1.5f;
        List<Spawn> spawns = WaveGenerator.Create(data, data.phases[0], 0, new Random(1));
        Spawn tough = spawns.First(s => s.Variant?.id == "tough"), fast = spawns.First(s => s.Variant?.id == "fast");
        Equal(50f, tough.Health, "tough health");
        Near(0.65f, tough.Speed, 0.001f, "tough speed");
        Equal(10f, fast.Health, "fast health");
        Near(3.25f, fast.Speed, 0.001f, "fast speed");
    }

    public static void VariantOfOneEnemyDoesNotComeOnOthers()
    {
        GameData data = Program.LoadGame();
        for (int seed = 0; seed < 50; seed++)
            foreach (PhaseData phase in data.phases)
                True(WaveGenerator.Create(data, phase, 8, new Random(seed))
                    .All(s => s.Variant == null || !s.Variant.fliesHigh || s.Enemy.id == "bird"), "something else flies high");
    }

    private static GameSession WithHighFlyers(GameData data)
    {
        data.variants = new[] { new VariantData { id = "high", fliesHigh = true, health = 1, speed = 1, size = 1, points = 1 } };
        data.phases[0].waves[0].variantChance = 1;
        return new GameSession(data, 1);
    }

    public static void MeleeDoesNotReachHighFlyers()
    {
        GameData data = Small(enemies: 3);
        GameSession session = WithHighFlyers(data);
        session.PlaceTroop(data.Troop("melee"), new Cell(5, 4));
        RunUntil(session, () => session.WaveIndex == 1);
        Equal(3, session.Escaped, "escaped");
    }

    public static void ThrowerReachesHighFlyers()
    {
        GameData data = Small(enemies: 3);
        GameSession session = WithHighFlyers(data);
        session.PlaceTroop(data.Troop("thrower"), new Cell(5, 4));
        RunUntil(session, () => session.WaveIndex == 1);
        Equal(0, session.Escaped, "escaped");
    }

    public static void SlowHalvesTheSpeedAndDoesNotAddUp()
    {
        GameData data = Small();
        // It attacks once and then waits for longer than the slowness lasts.
        data.Troop("slower").attackInterval = 100;
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("slower"), new Cell(3, 4));
        session.PlaceTroop(data.Troop("slower"), new Cell(3, 6));
        RunUntil(session, () => session.Enemies.Count == 1 && session.Enemies[0].IsSlowed);
        Enemy enemy = session.Enemies[0];
        float start = enemy.Distance;
        session.Advance(2);
        Near(1.3f, enemy.Distance - start, 0.05f, "distance while slowed");
        Equal(5f, enemy.Health, "health");
        session.Advance(1.2f);
        True(!enemy.IsSlowed, "still slowed after three seconds");
        start = enemy.Distance;
        session.Advance(2);
        Near(2.6f, enemy.Distance - start, 0.05f, "distance afterwards");
    }

    public static void StainSlowsTheNextFourEnemies()
    {
        GameData data = Small(enemies: 8);
        TroopData slower = data.Troop("slower");
        slower.attackInterval = 1000;
        slower.stainTargets = 4;
        slower.stainRadius = 0.5f;
        slower.stainTime = 100;
        var session = new GameSession(data, 1);
        session.PlaceTroop(slower, new Cell(3, 4));
        var slowed = new HashSet<Enemy>();
        int most = 0;
        RunUntil(session, () =>
        {
            slowed.UnionWith(session.Enemies.Where(e => e.IsSlowed));
            most = Math.Max(most, session.Stains.Count);
            return session.WaveIndex == 1;
        });
        Equal(5, slowed.Count, "the target and the next four");
        Equal(1, most, "stains");
        Equal(0, session.Stains.Count, "stains left");
    }

    public static void StainDries()
    {
        GameData data = Small();
        TroopData slower = data.Troop("slower");
        slower.attackInterval = 1000;
        slower.stainTargets = 4;
        slower.stainRadius = 0.5f;
        slower.stainTime = 2;
        var session = new GameSession(data, 1);
        session.PlaceTroop(slower, new Cell(3, 4));
        RunUntil(session, () => session.Stains.Count == 1);
        session.Advance(1.9f);
        Equal(1, session.Stains.Count, "before");
        session.Advance(0.2f);
        Equal(0, session.Stains.Count, "after");
    }

    public static void WaterIsOnlyForWaterTroops()
    {
        GameData data = Small();
        data.phases[0].water = new[] { new Area { x = 4, y = 3, width = 2, height = 3 } };
        var session = new GameSession(data, 1);
        TroopData melee = data.Troop("melee"), floating = data.Troop("float");
        True(!session.CanPlace(melee, new Cell(4, 4)), "land troop on water");
        True(!session.CanPlace(floating, new Cell(6, 4)), "water troop on land");
        True(!session.CanPlace(floating, new Cell(4, 5)), "water troop on a bridge");
        True(session.PlaceTroop(floating, new Cell(5, 4)) != null, "water troop refused on water");
        True(session.CanPlace(melee, new Cell(6, 4)), "land troop refused on the shore");
    }

    public static void NearestTargetIsNotTheMostAdvanced()
    {
        GameData data = Small(enemies: 2, health: 1000);
        data.phases[0].water = new[] { new Area { x = 5, y = 4, width = 1, height = 1 } };
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("float"), new Cell(5, 4));
        // The first one has just gone past the cat, and the second one is about to.
        RunUntil(session, () => session.Enemies.Count == 2 && session.Enemies[1].Position.X > 4.6f);
        float before = session.Enemies[0].Health, second = session.Enemies[1].Health;
        session.Advance(0.55f);
        Equal(before, session.Enemies[0].Health, "health of the first");
        True(session.Enemies[1].Health < second, "the nearest one was not hit");
    }

    public static void PropsTakeUpTheirCellAndHideWhatIsBehind()
    {
        GameData data = Small(health: 1000);
        data.phases[0].props = new[] { new PropData { id = "box", cell = new Cell(5, 4) } };
        var session = new GameSession(data, 1);
        TroopData thrower = data.Troop("thrower");
        True(!session.CanPlace(thrower, new Cell(5, 4)), "placed on a prop");
        var from = new Point(5, 2);
        True(!session.Covers(thrower, from, new Point(5, 5)), "sees through the prop");
        True(session.Covers(thrower, from, new Point(7, 5)), "does not see past the side of the prop");
        True(!session.Covers(thrower, from, new Point(9, 5)), "sees further than its range");

        Troop troop = session.PlaceTroop(thrower, new Cell(5, 2));
        var seen = new List<float>();
        session.TroopAttacked += _ => seen.Add(session.Enemies[0].Position.X);
        thrower.attackInterval = 0.05f;
        RunUntil(session, () => session.WaveIndex == 1);
        True(seen.Any(x => x < 4) && seen.Any(x => x > 6), "it must attack on both sides");
        True(seen.All(x => Math.Abs(x - 5) > 0.4f), "it attacked through the prop");
    }

    public static void DevelopmentShortcuts()
    {
        GameData data = Small(enemies: 5, waves: 3);
        var session = new GameSession(data, 1);
        session.AddMoney(10000);
        Equal(10200, session.Money, "money");
        session.PlaceTroop(data.Troop("melee"), new Cell(0, 0));
        RunUntil(session, () => session.Enemies.Count > 0);

        session.SkipToLastWave();
        Equal(2, session.WaveIndex, "last wave");
        Equal(0, session.Enemies.Count, "enemies left");
        Equal(1, session.Troops.Count, "troops stay");
        RunUntil(session, () => session.Enemies.Any(e => e.Data.id == "boss"));

        int money = session.Money;
        session.SkipPhase();
        Equal(SessionState.PhaseCleared, session.State, "first phase");
        Equal(money, session.Money, "skipping pays nothing");
        session.SkipToLastWave();
        Equal(SessionState.PhaseCleared, session.State, "no jump between phases");
        session.StartNextPhase();
        session.SkipPhase();
        Equal(SessionState.Won, session.State, "last phase");
        session.SkipPhase();
        Equal(SessionState.Won, session.State, "after the end");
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
