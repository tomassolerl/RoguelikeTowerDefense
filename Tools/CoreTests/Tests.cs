using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using KingOfTheStreet.Core;
using KingOfTheStreet.Game;

/// <summary>Every public method is a test.</summary>
internal static class Tests
{
    // A straight road along row 5 of the grid, 21 cells long.
    private static GameData Small(int enemies = 1, float health = 5, int waves = 2, int phases = 2, int maxEscaped = 100) =>
        new GameData
        {
            run = new RunData
            {
                gridWidth = 20, gridHeight = 12, maxEscaped = maxEscaped, startingMoney = 200,
                phaseReward = 100, phaseDelay = 30, waveDelay = 4, rangeOffset = 0.5f,
                propRadius = 0.45f, sellShare = 0.7f, experiencePerAttack = 1, experienceFloor = 1, burstInterval = 0.1f, bumpDistance = 0.4f, circuitHeight = 0.7f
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
                    boost = 1,
                    health = 1,
                    variantPower = 1,
                    reward = 25
                }).ToArray()
            }).ToArray()
        };

    private static GameData WithoutBoss(GameData data)
    {
        foreach (PhaseData phase in data.phases)
            phase.bosses = new string[0];
        return data;
    }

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


    // --- How the drawings bend: Motion.cs and movement.json.

    /// <summary>The drawings that the game shows on the map for cats and enemies.</summary>
    private static IEnumerable<string> MovingPictures()
    {
        GameData data = Program.LoadGame();
        return data.troops.Select(t => t.id).Concat(data.enemies.Select(e => e.id == "coat_mouse" ? "mouse" : e.id));
    }

    public static void MotionKnowsEveryCatAndEnemy()
    {
        Movements movements = Program.LoadMovements();
        foreach (string picture in MovingPictures())
        {
            True(Program.HasSprite(picture), "no drawing of " + picture);
            True(movements.Of(picture) != null, picture + " does not move");
        }
        Equal("mouse", movements.Of("mouse_fast").id, "how a variant moves");
        Equal("bird_high", movements.Of("bird_high").id, "how one that flies high moves");
        True(movements.Of("mousetrap") == null && movements.Of("egg") == null, "a drawing that does not move has a motion");
        Equal(movements.pictures.Length, movements.pictures.Select(m => m.id).Distinct().Count(), "motions with a different id");
        foreach (PictureMotion motion in movements.pictures)
            foreach (MotionPart part in motion.parts)
            {
                True(MotionPart.Kinds.Contains(part.kind), motion.id + " has an unknown part: " + part.kind);
                True(part.rx > 0f && part.ry > 0f, motion.id + " has a part without a size");
            }
    }

    private static (float[] x, float[] y) PoseOf(Puppet puppet, MotionState state)
    {
        float[] x = new float[Puppet.Points], y = new float[Puppet.Points];
        puppet.Pose(state, x, y);
        return (x, y);
    }

    public static void MotionStaysNearTheDrawing()
    {
        foreach (PictureMotion motion in Program.LoadMovements().pictures)
        {
            var puppet = new Puppet(motion);
            foreach ((float asleep, float distracted) in new[] { (0f, 0f), (1f, 0f), (0f, 1f) })
                foreach (float strike in new[] { -0.15f, 0f, 1f })
                    for (int i = 0; i < 40; i++)
                    {
                        (float[] x, float[] y) = PoseOf(puppet, new MotionState
                        {
                            Time = i * 0.37f, Strides = i * 0.13f, Walking = 1f, Asleep = asleep, Distracted = distracted, Strike = strike, AimX = 0.6f, AimY = -0.8f, Seed = 0.4f
                        });
                        for (int p = 0; p < Puppet.Points; p++)
                        {
                            float moved = MathF.Sqrt(MathF.Pow(x[p] - puppet.RestX(p), 2) + MathF.Pow(y[p] - puppet.RestY(p), 2));
                            True(moved < 0.35f, $"{motion.id} moves a point {moved} sizes away");
                        }
                    }
        }
    }

    public static void MotionHasNoJumps()
    {
        foreach (PictureMotion motion in Program.LoadMovements().pictures)
        {
            var puppet = new Puppet(motion);
            (float[] x, float[] y) last = PoseOf(puppet, default);
            // The time, the steps, falling asleep and getting distracted go on little by little, and so does the drawing. Eyes are apart: they blink at once.
            var eyes = new HashSet<int>();
            for (int p = 0; p < Puppet.Points; p++)
                if (motion.parts.Any(e => e.kind == MotionPart.Eye &&
                    MathF.Abs((puppet.RestX(p) + 0.5f) * 256f - e.x) <= e.rx && MathF.Abs((0.5f - puppet.RestY(p)) * 256f - e.y) <= e.ry))
                    eyes.Add(p);
            for (int i = 1; i < 1200; i++)
            {
                float time = i / 120f;
                (float[] x, float[] y) now = PoseOf(puppet, new MotionState
                    { Time = time, Strides = time * 1.5f, Walking = Math.Min(1f, time), Asleep = Math.Clamp(time - 5f, 0f, 1f) - Math.Clamp(time - 6f, 0f, 1f),
                        Distracted = Math.Clamp(time - 7.5f, 0f, 1f) });
                for (int p = 0; p < Puppet.Points; p++)
                    True(eyes.Contains(p) || MathF.Abs(now.x[p] - last.x[p]) + MathF.Abs(now.y[p] - last.y[p]) < 0.035f, $"{motion.id} jumps at {time} s");
                last = now;
            }
        }
    }

    public static void MotionStopsWithTheRoad()
    {
        PictureMotion motion = Program.LoadMovements().Of("wolf");
        var puppet = new Puppet(motion);
        MotionPart paw = motion.parts.First(p => p.kind == MotionPart.Leg);
        int point = Enumerable.Range(0, Puppet.Points).OrderBy(p =>
            MathF.Abs((puppet.RestX(p) + 0.5f) * 256f - paw.x) + MathF.Abs((0.5f - puppet.RestY(p)) * 256f - 226f)).First();
        float Way(float walking) => Enumerable.Range(0, 20).Max(i => PoseOf(puppet, new MotionState { Strides = i / 20f, Walking = walking }).x[point]) -
            Enumerable.Range(0, 20).Min(i => PoseOf(puppet, new MotionState { Strides = i / 20f, Walking = walking }).x[point]);
        True(Way(1f) > 0.05f, "its legs hardly move: " + Way(1f));
        True(Way(0f) < 0.0001f, "its legs move while it stands still");
        Equal(motion.stride, puppet.Stride, "cells of a stride");
        // A drawing without a motion stays as it is.
        (float[] x, float[] y) still = PoseOf(new Puppet(null), new MotionState { Walking = 1f, Strides = 0.3f, Time = 2f, Strike = 1f });
        True(Enumerable.Range(0, Puppet.Points).All(p => still.x[p] == puppet.RestX(p) && still.y[p] == puppet.RestY(p)), "a drawing without a motion bends");
    }

    public static void MotionOfAnAttackEndsStill()
    {
        Equal(0f, Puppet.StrikeAt(0f), "before it");
        Equal(0f, Puppet.StrikeAt(1f), "after it");
        True(Enumerable.Range(0, 100).Max(i => Puppet.StrikeAt(i / 100f)) > 0.99f, "it does not get there");
        for (int i = 1; i <= 200; i++)
            True(MathF.Abs(Puppet.StrikeAt(i / 200f) - Puppet.StrikeAt((i - 1) / 200f)) < 0.05f, "it jumps at " + i / 200f);
        Equal(1f, Puppet.WobbleAt(0f), "as it lands");
        Equal(0f, Puppet.WobbleAt(Puppet.WobbleTime), "at the end");
        True(MathF.Abs(Puppet.WobbleAt(Puppet.WobbleTime - 0.001f)) < 0.01f, "it stops at once");
    }

    /// <summary>The base prefabs draw with the puppet, and every cat has its closed eyes but the one with goggles.</summary>
    public static void MotionIsInThePrefabs()
    {
        foreach (string prefab in new[] { "Cats/Cat", "Enemies/Enemy" })
        {
            string text = Program.ReadPrefab(prefab);
            var ids = new HashSet<string>(Regex.Matches(text, @"^--- !u!\d+ &(\d+)", RegexOptions.Multiline).Select(m => m.Groups[1].Value));
            Equal(ids.Count, Regex.Matches(text, @"^--- !u!", RegexOptions.Multiline).Count, "different ids in " + prefab);
            foreach (Match match in Regex.Matches(text, @"\{fileID: (\d+)\}"))
                True(match.Groups[1].Value == "0" || ids.Contains(match.Groups[1].Value), prefab + " points to nothing: " + match.Value);
            True(Regex.IsMatch(text, @"puppet: \{fileID: [1-9]"), prefab + " does not use the puppet");
        }
        string scene = Program.SceneAndPrefabs();
        foreach (TroopData troop in Program.LoadGame().troops.Where(t => t.id != "laser_cat"))
            True(Program.HasSprite(troop.id + "_lids") && scene.Contains(Program.GuidOf(troop.id + "_lids")), "no closed eyes of " + troop.id);
        foreach (TroopData troop in Program.LoadGame().troops.Where(t => t.id != "laser_cat"))
            True(Program.HasSprite(troop.id + "_gaze") && scene.Contains(Program.GuidOf(troop.id + "_gaze")), "no distracted eyes of " + troop.id);
    }

    public static void MotionBlinksAndSleeps()
    {
        True(Puppet.HasEyesClosed(new MotionState { Asleep = 1f }), "it sleeps with its eyes open");
        True(Enumerable.Range(0, 100).Any(i => !Puppet.HasEyesClosed(new MotionState { Distracted = 1f, Time = i / 10f })), "a distracted one looks asleep");
        float closed = Enumerable.Range(0, 6000).Count(i => Puppet.HasEyesClosed(new MotionState { Time = i / 100f, Seed = 0.2f })) / 100f;
        True(closed > 1f && closed < 5f, "seconds of each minute with its eyes closed: " + closed);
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

    // The board shows where the enemies come in while this lasts.
    public static void EveryPhaseStartsUntilItsFirstWave()
    {
        GameData data = Small();
        var session = new GameSession(data, 1);
        Check("the first phase");
        RunUntil(session, () => session.State == SessionState.Waiting);
        Equal(false, session.IsStartingPhase, "before the second wave");
        session.SkipPhase();
        Equal(false, session.IsStartingPhase, "after clearing a phase");
        session.StartNextPhase();
        Check("the second phase");
        session = StartEndless(data);
        Check("the endless mode");

        void Check(string where)
        {
            Equal(true, session.IsStartingPhase, "before the first wave of " + where);
            RunUntil(session, () => session.State == SessionState.Fighting);
            Equal(false, session.IsStartingPhase, "during the first wave of " + where);
        }
    }

    // The cat beside the last cell needs three hits, and lands the last one when they are already at the food.
    public static void EveryEnemyThatReachesTheFoodCounts()
    {
        GameData data = Small(enemies: 8, health: 7);
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(19, 4));
        Point food = session.Route.PositionAt(session.Route.Goal);
        Equal("19 5", food.X + " " + food.Y, "the food is on the last cell of the grid");
        int reached = 0;
        session.EnemyWeakened += enemy => reached += enemy.Distance >= session.Route.Goal ? 1 : 0;
        session.EnemyEscaped += _ => reached++;
        for (int i = 0; i < 20000 && session.WaveIndex == 0; i++)
            session.Advance(0.02f);
        True(reached >= 6, "only " + reached + " reached the food");
        Equal(reached, session.Escaped, "all who reached the food count");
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
        RunUntil(session, () => session.IsOver);
        Equal("mouse,mouse,boss", string.Join(",", escaped), "order");
    }

    public static void RunIsLostWhenTheBossEscapes()
    {
        var session = new GameSession(Small(), 1);
        RunUntil(session, () => session.IsOver);
        Equal(SessionState.Lost, session.State, "state");
        True(session.BossEscaped, "it was the boss");
        Equal(3, session.Escaped, "escaped, far from the limit");

        session = new GameSession(Small(enemies: 10, maxEscaped: 5), 1);
        RunUntil(session, () => session.IsOver);
        True(!session.BossEscaped, "it was not the boss");
    }

    public static void NextPhaseReturnsTroopsAndKeepsTheRest()
    {
        GameData data = WithoutBoss(Small());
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
        var session = new GameSession(WithoutBoss(Small(phases: 1)), 1);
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
            True(phase.route == null, "fixed road in " + phase.id);
            foreach (string prop in phase.scenery.props ?? new string[0])
                True(Program.HasSprite(prop), "no picture of " + prop);
        }
        Equal("", string.Join(",", data.phases.Where(p => p.scenery.minProps == 0).Select(p => p.id)), "phases without props");
        SceneryData park = data.phases.First(p => p.id == "park").scenery;
        foreach (PhaseData phase in data.phases.Where(p => p.id == "street" || p.id == "countryside"))
            True(park.maxProps < phase.scenery.minProps, "the park has fewer props than " + phase.id);
        Equal("park,countryside", string.Join(",", data.phases.Where(p => p.scenery.minLakes > 0).Select(p => p.id)), "phases with water");
        WaveData[] waves = data.phases.SelectMany(p => p.waves).ToArray();
        for (int i = 1; i < waves.Length; i++)
            True(waves[i].points >= waves[i - 1].points && waves[i].health / waves[i].boost >= waves[i - 1].health / waves[i - 1].boost - 0.01f &&
                 waves[i].variantChance >= waves[i - 1].variantChance &&
                 waves[i].variantPower >= waves[i - 1].variantPower, "wave " + (i + 1) + " is easier than the one before");
        Equal("2,3,4,5", string.Join(",", data.phases.Select(p => p.boostLevel)), "upgrades that hit harder in each phase");
        True(data.phases.All(p => p.waves.All(w => w.boost >= 1) && p.waves[p.waves.Length - 1].boost > 1), "a phase that does not reward the upgrades");
        foreach (PatternData pattern in data.patterns)
            True(pattern.minSize > 0 && pattern.maxSize >= pattern.minSize && pattern.gap > 0 && pattern.pause > 0,
                "pattern " + pattern.id);
        True(data.variants.Any(v => v.health > 1 && v.speed < 1), "no slow and tough variant");
        True(data.variants.Any(v => v.health < 1 && v.speed > 1), "no fast and weak variant");
        True(data.variants.All(v => v.points > 0), "points of the variants");
        foreach (TroopData troop in data.troops)
        {
            True(new[] { TroopData.TargetAll, TroopData.TargetFirst, TroopData.TargetNearest, TroopData.TargetStrongest }.Contains(troop.target), "target of " + troop.id);
            True(Program.HasSprite(troop.id), "no picture of " + troop.id);
            True(troop.projectileSpeed <= 0 || Program.HasSprite(troop.projectile), "no picture of what " + troop.id + " throws");
            True(troop.slow >= 0 && troop.slow < 1 && (troop.slow == 0 || troop.slowTime > 0), "slowness of " + troop.id);
            True(troop.attackInterval > 0, "interval of " + troop.id);
            True(troop.splashRadius <= 0 || troop.splashTargets > 1, "splash of " + troop.id);
            Equal(UpgradeData.MaxTier, troop.experienceCosts.Length, "experience of " + troop.id);
            CheckUpgrades(data, troop);
        }
    }

    public static void EveryRoadIsWellMade()
    {
        GameData data = Program.LoadGame();
        int width = data.run.gridWidth, height = data.run.gridHeight;
        bool Inside(Cell c) => c.x >= 0 && c.y >= 0 && c.x < width && c.y < height;
        foreach (PhaseData phase in data.phases)
        {
            var shapes = new HashSet<string>();
            for (int seed = 1; seed <= 2500; seed++)
            {
                string where = $"{phase.id}, map {seed}";
                Cell[] corners = RouteGenerator.Create(data.run, phase.minLength, phase.maxLength, new Random(seed));
                shapes.Add(string.Join(" ", corners));
                var route = new Route(corners);
                True(route.Length >= phase.minLength && route.Length <= phase.maxLength, "length in " + where);
                Equal((int)route.Length + 1, route.Cells.Count, "the road crosses itself in " + where);
                Equal(2, route.Cells.Count(c => !Inside(c)), "cells outside the grid in " + where);
                True(!Inside(corners[0]) && !Inside(corners[corners.Length - 1]), "ends in " + where);

                // Two stretches never run side by side: a cell of the road only touches the one before and the next.
                foreach (Cell cell in route.Cells)
                {
                    int touching = route.Cells.Count(c => Math.Abs(c.x - cell.x) + Math.Abs(c.y - cell.y) == 1);
                    True(touching <= 2, "the road touches itself in " + where);
                }
            }
            True(shapes.Count > 1000, $"only {shapes.Count} different roads in {phase.id}");
        }
    }

    public static void EveryMapStaysWithinTheLimitsOfItsPhase()
    {
        GameData data = Program.LoadGame();
        TroopData cat = data.Troop("stone_cat");
        for (int i = 1; i < data.phases.Length; i++)
            True(data.phases[i].minDifficulty > data.phases[i - 1].maxDifficulty, data.phases[i].id + " is not harder than the phase before");
        foreach (PhaseData phase in data.phases)
        {
            var maps = Enumerable.Range(1, 500).AsParallel().Select(seed => (seed, map: MapGenerator.Create(data.run, phase, seed))).ToArray();
            foreach ((int seed, PhaseMap map) in maps)
            {
                string where = $"{phase.id}, map {seed}";
                SceneryData scenery = phase.scenery;
                True(map.Difficulty >= phase.minDifficulty && map.Difficulty <= phase.maxDifficulty, "difficulty in " + where);
                True(map.Props.Count >= scenery.minProps && map.Props.Count <= scenery.maxProps, "props in " + where);
                Equal(map.Props.Count, map.Props.Select(p => p.cell).Distinct().Count(), "different cells of the props in " + where);
                True(map.Props.All(p => !map.Route.Contains(p.cell) && !map.Water.Contains(p.cell)), "prop on the road or on water in " + where);
                True(map.Water.All(c => c.x >= 0 && c.y >= 0 && c.x < 20 && c.y < 12), "water outside the grid in " + where);
                True(map.WaterSpots >= scenery.minWaterSpots, "water spots in " + where);
                int room = map.Route.Cells.SelectMany(c => new[] { new Cell(c.x + 1, c.y), new Cell(c.x - 1, c.y), new Cell(c.x, c.y + 1), new Cell(c.x, c.y - 1) })
                    .Distinct().Count(c => map.Allows(cat, c));
                True(room >= 20, $"only {room} cells for cats beside the road in {where}");
            }
            True(maps.Select(m => Describe(m.map)).Distinct().Count() > 495, "equal maps in " + phase.id);
        }
    }

    public static void ShorterStraighterAndMoreHiddenRoadsAreHarder()
    {
        RunData run = Program.LoadGame().run;
        float Difficulty(Cell[] corners, params Cell[] props) => new PhaseMap(run, new Route(corners), new Cell[0],
            props.Select(c => new PropData { id = "box", cell = c }).ToArray()).Difficulty;
        Cell[] straight = { new Cell(-1, 5), new Cell(20, 5) };
        Cell[] folded = { new Cell(-1, 2), new Cell(14, 2), new Cell(14, 6), new Cell(-1, 6) };
        // The same length, with the road folded or spread out.
        Cell[] tight = { new Cell(-1, 4), new Cell(12, 4), new Cell(12, 7), new Cell(3, 7), new Cell(3, 12) };
        Cell[] wide = { new Cell(-1, 1), new Cell(18, 1), new Cell(18, 12) };
        Equal(new Route(wide).Length, new Route(tight).Length, "lengths to compare");
        True(Difficulty(wide) > Difficulty(tight), "a road without turns is not harder");
        True(Difficulty(straight, new Cell(5, 6), new Cell(9, 4), new Cell(14, 6)) > Difficulty(straight), "hiding it is not harder");
    }

    public static void EachRoadCellGetsThePieceThatJoinsItsNeighbours()
    {
        var cell = new Cell(3, 3);
        Cell north = new Cell(3, 4), south = new Cell(3, 2), east = new Cell(4, 3), west = new Cell(2, 3);
        foreach ((Cell a, Cell b, RoadShape shape) in new[]
        {
            (east, west, RoadShape.Horizontal), (north, south, RoadShape.Vertical), (north, east, RoadShape.NorthEast),
            (north, west, RoadShape.NorthWest), (south, east, RoadShape.SouthEast), (south, west, RoadShape.SouthWest)
        })
        {
            Equal(shape, MapPicture.ShapeOf(a, cell, b), "piece");
            Equal(shape, MapPicture.ShapeOf(b, cell, a), "piece the other way round");
        }
    }

    public static void WaterIsDrawnWithTheLargestRectangles()
    {
        string Areas(params Area[] areas) => string.Join(" ", MapPicture.WaterAreas(areas.SelectMany(a =>
            from x in Enumerable.Range(a.x, a.width) from y in Enumerable.Range(a.y, a.height) select new Cell(x, y)), 20, 12)
            .Select(b => FormattableString.Invariant($"{b.MinX + 0.5f},{b.MinY + 0.5f},{b.MaxX - 0.5f},{b.MaxY - 0.5f}")));
        const int far = MapPicture.Outside;
        var lake = new Area { x = 4, y = 3, width = 3, height = 2 };
        var river = new Area { x = 0, y = 5, width = 20, height = 2 };
        Equal("", Areas(), "no water");
        Equal("4,3,6,4", Areas(lake), "a lake");
        Equal($"{-far},5,{19 + far},6", Areas(river), "a river goes on outside");
        Equal($"6,{-far},7,{11 + far}", Areas(new Area { x = 6, y = 0, width = 2, height = 12 }), "a river that goes down");
        // The lake reaches the far side of the river, so that no shore is left between them.
        Equal($"{-far},5,{19 + far},6 4,3,6,6", Areas(river, lake), "a river with a lake beside it");
    }

    public static void EveryMapIsDrawnWhole()
    {
        GameData data = Program.LoadGame();
        SceneryLooks looks = Program.LoadLooks();
        var ends = new HashSet<string>();
        foreach (PhaseData phase in data.phases.Append(data.endless.phase))
            for (int seed = 1; seed <= 150; seed++)
            {
                string where = $"{phase.id}, map {seed}";
                PhaseMap map = MapGenerator.Create(data.run, phase, seed);
                MapPicture picture = Draw(data, looks, phase, map, seed);

                Equal((int)map.Route.Length + 1 + 2 * MapPicture.Outside, picture.Road.Count, "pieces of road in " + where);
                Equal(picture.Road.Count, picture.Road.Select(p => p.Cell).Distinct().Count(), "different cells of the road in " + where);
                True(map.Route.Cells.All(c => picture.Road.Any(p => p.Cell.Equals(c))), "road without a piece in " + where);
                for (int i = 1; i < picture.Road.Count; i++)
                    True(Sides(picture.Road[i - 1]).Contains(picture.Road[i].Cell) && Sides(picture.Road[i]).Contains(picture.Road[i - 1].Cell),
                        "road that does not join in " + where);
                foreach (RoadPiece end in new[] { picture.Road[MapPicture.Outside], picture.Road[^(MapPicture.Outside + 1)] })
                    ends.Add(end.Cell.x < 0 ? "left" : end.Cell.y < 0 ? "bottom" : end.Cell.x > 19 ? "right" : "top");

                var wet = new HashSet<Cell>(map.Water);
                for (int x = 0; x < 20; x++)
                    for (int y = 0; y < 12; y++)
                        Equal(wet.Contains(new Cell(x, y)), picture.Water.Any(a => a.Contains(x, y)), $"water at {x}, {y} in {where}");
                True(picture.Road.All(p => p.IsBridge == picture.Water.Any(a => a.Contains(p.Cell.x, p.Cell.y))), "bridges in " + where);

                True(picture.Details.Skip(looks.Of(phase).fixedDetails.Length).All(d => !picture.Road.Any(p => Box.Of(p.Cell).Contains(d.Position.X, d.Position.Y)) &&
                    !picture.Water.Any(a => a.Contains(d.Position.X, d.Position.Y))), "a detail on the road or on water in " + where);
                True(picture.WaterDetails.All(d => picture.Water.Any(a => a.Contains(d.Position.X, d.Position.Y))), "a lily on the ground in " + where);
                True(picture.Surroundings.All(d => !picture.Road.Any(p => p.Cell.Equals(new Cell((int)Math.Round(d.Position.X), (int)Math.Round(d.Position.Y))))),
                    "something on the road in " + where);
                Equal(map.Props.Count, picture.PropSprites.Count, "looks of the props in " + where);
            }
        Equal(4, ends.Count, "sides through which the roads of the test come in and go out");
    }

    public static void TheSameMapAlwaysLooksTheSame()
    {
        GameData data = Program.LoadGame();
        SceneryLooks looks = Program.LoadLooks();
        foreach (PhaseData phase in data.phases)
        {
            string Look(int seed) => Describe(Draw(data, looks, phase, MapGenerator.Create(data.run, phase, seed), seed));
            Equal(Look(7), Look(7), "the same map of " + phase.id);
            True(Look(7) != Look(8), "two maps look the same in " + phase.id);
        }
    }

    public static void EveryDrawingOfTheSceneryIsInTheCatalog()
    {
        GameData data = Program.LoadGame();
        SceneryLooks looks = Program.LoadLooks();
        HashSet<string> catalog = Program.DrawingsInCatalog();
        var used = new HashSet<string> { "bridge_h", "bridge_v", "water_wave", "lily", "lily_flower", "crossing_h", "crossing_v" };
        PhaseData[] phases = data.phases.Append(data.endless.phase).ToArray();
        foreach (PhaseLook look in phases.Select(looks.Of))
        {
            used.UnionWith(look.fixedDetails.Concat(look.surroundings).Select(p => p.sprite));
            used.UnionWith(look.details.SelectMany(d => d.sprites));
            used.UnionWith(look.otherLooks.Select(o => o.sprite));
            if (look.roadsideSprite != "")
                used.Add(look.roadsideSprite);
            True(look.fixedDetails.Concat(look.surroundings).All(p => p.scale > 0), "a scale is missing in " + look.id);
            True(look.otherLooks.All(o => data.phases.Any(p => p.scenery.props.Contains(o.prop))), "unknown prop in " + look.id);
            foreach (string color in new[] { look.waterEdge, look.waterShore, look.waterDeep, look.waterMid, look.waterHighlight })
                Equal(phases.First(p => p.id == look.id).scenery.maxLakes > 0, color.StartsWith("#"), "colours of the water of " + look.id);
        }
        Equal("", string.Join(" ", used.Where(id => !catalog.Contains(id))), "missing in the Catalog");
        Equal("", string.Join(" ", catalog.Where(id => !used.Contains(id))), "drawings that nothing uses");
    }

    private static MapPicture Draw(GameData data, SceneryLooks looks, PhaseData phase, PhaseMap map, int seed) =>
        new MapPicture(data.run, map, looks.Of(phase), seed, id => new Box(-1.5f, -1f, 1.5f, 1f));

    /// <summary>The two cells that a piece of road joins.</summary>
    private static Cell[] Sides(RoadPiece piece)
    {
        Cell c = piece.Cell;
        Cell north = new Cell(c.x, c.y + 1), south = new Cell(c.x, c.y - 1), east = new Cell(c.x + 1, c.y), west = new Cell(c.x - 1, c.y);
        return piece.Shape switch
        {
            RoadShape.Horizontal => new[] { east, west },
            RoadShape.Vertical => new[] { north, south },
            RoadShape.NorthEast => new[] { north, east },
            RoadShape.NorthWest => new[] { north, west },
            RoadShape.SouthEast => new[] { south, east },
            _ => new[] { south, west }
        };
    }

    private static string Describe(MapPicture picture) => string.Join(" ",
        picture.Details.Concat(picture.WaterDetails).Concat(picture.RoadDetails).Concat(picture.Surroundings)
            .Select(d => $"{d.Sprite} {d.Position.X} {d.Position.Y} {d.Scale} {d.Angle}").Concat(picture.PropSprites)
            .Concat(picture.Road.Select(p => p.Cell.ToString())));

    private static string Describe(PhaseMap map) => string.Join(" ", map.Route.Cells) + " / " +
        string.Join(" ", map.Props.Select(p => p.id + p.cell)) + " / " + string.Join(" ", map.Water);

    /// <summary>All that a run brings, in every phase. The player does as told in between.</summary>
    private static string DescribeRun(GameData data, int seed, Action<GameSession> play)
    {
        var session = new GameSession(data, seed);
        var text = new System.Text.StringBuilder();
        while (true)
        {
            text.Append(Describe(session.Map));
            text.Append(string.Join(" ", session.Distractions.Select(d => $"{d.Wave}/{d.Moment}/{d.Cats}")));
            play(session);
            for (int wave = 0; wave < session.Phase.waves.Length; wave++)
                text.Append(Describe(WaveGenerator.Create(data, session.Phase, wave, new SeededRandom(seed, session.PhaseIndex, wave + 1), new SeededRandom(seed, session.PhaseIndex, wave + 1, 0))));
            session.SkipPhase();
            if (session.State != SessionState.PhaseCleared)
                return text.ToString();
            session.StartNextPhase();
        }
    }

    public static void TheSameSeedGivesTheSameRunWhateverThePlayerDoes()
    {
        GameData data = Program.LoadGame();
        string idle = DescribeRun(data, 77, s => { });
        Equal(idle, DescribeRun(data, 77, s => s.Advance(40)), "after some waves");
        Equal(idle, DescribeRun(data, 77, s => { s.ChangeMap(); s.SkipToBossWave(); s.Advance(10); }), "after the development buttons");
        True(idle != DescribeRun(data, 78, s => { }), "two seeds give the same run");
    }

    public static void TheEnemiesThatComeAreTheOnesOfTheSeed()
    {
        GameData data = Program.LoadGame();
        data.run.maxEscaped = 100000;
        string Come(bool withCat, bool skip)
        {
            var session = new GameSession(data, 123);
            if (withCat)
                for (int x = 0; x < 20 && session.Troops.Count == 0; x++)
                    for (int y = 0; y < 12; y++)
                        session.PlaceTroop(data.Troop("stone_cat"), new Cell(x, y));
            if (skip)
                session.SkipToBossWave();
            var seen = new List<Enemy>();
            RunUntil(session, () =>
            {
                if (session.WaveIndex == 9)
                    seen.AddRange(session.Enemies.Where(e => !seen.Contains(e)));
                return session.IsOver;
            }, 1500);
            return string.Join(" ", seen.Select(e => $"{e.Data.id}/{e.Variant?.id}/{e.MaxHealth}/{e.Speed}"));
        }
        string plain = Come(false, false);
        True(plain.Length > 100, "nobody came");
        Equal(plain, Come(true, false), "with a cat");
        Equal(plain, Come(false, true), "skipping waves");
    }

    // If it fails, seeds that players wrote down would give another run. When the change is meant, raise "generation" in
    // balance.json and write here the new values.
    public static void TheGenerationIsRaisedWhenTheSameSeedGivesAnotherRun()
    {
        GameData data = Program.LoadGame();
        string run = string.Concat(new[] { 1, 2, 3, 999999999 }.Select(seed => DescribeRun(data, seed, s => { })));
        ulong hash = 14695981039346656037;
        foreach (char c in run)
            hash = unchecked((hash ^ c) * 1099511628211);
        Equal("13 37e2b074b39fac97", data.run.generation + " " + hash.ToString("x"), "generation and its runs");
    }

    public static void SeedsAreReadAsTheyAreShown()
    {
        int seed;
        for (int i = 0; i < 100; i++)
        {
            int made = RunSeed.New();
            Equal(SeedCheck.Valid, RunSeed.Read(" " + RunSeed.Format(3, made) + " ", 3, out seed), "check");
            Equal(made, seed, "seed");
        }
        foreach (int made in new[] { 1, 2, RunSeed.Max })
            foreach (int generation in new[] { 1, 3, RunSeed.MaxGeneration })
            {
                string code = RunSeed.Format(generation, made);
                Equal(SeedCheck.Valid, RunSeed.Read(code, generation, out seed), "check of " + code);
                Equal(made, seed, "seed of " + code);
            }
        Equal(SeedCheck.OtherGeneration, RunSeed.Read(RunSeed.Format(2, 55), 3, out seed), "another generation");
        Equal(0, seed, "seed of another generation");
        foreach (string text in new[] { null, "", "-", "55", "13-482913057", "00000000", "ABCDEFG", "ABCDEFGHJ", "ABCD-FGH", "ABCDÑFGH" })
            Equal(SeedCheck.NotASeed, RunSeed.Read(text, 3, out seed), "check of " + text);
    }

    public static void ASeedIsEightDigitsAndCapitalLetters()
    {
        var starts = new HashSet<string>();
        for (int made = 1; made <= 500; made++)
        {
            string code = RunSeed.Format(13, made);
            Equal(8, code.Length, "length of " + code);
            True(code.All(c => c >= '0' && c <= '9' || c >= 'A' && c <= 'Z'), code + " has other characters");
            starts.Add(code.Substring(0, 3));
        }
        True(starts.Count > 400, "the seeds of a version start alike: " + starts.Count);
        True(Program.LoadGame().run.generation <= RunSeed.MaxGeneration, "the generation does not fit in the seed");
        foreach (string language in Languages)
        {
            string example = new TextTable(Program.Load<TextFile>("Resources/Texts/" + language + ".json")).Get("seed.ejemplo");
            True(RunSeed.Read(example.Substring(example.Length - 8), 1, out _) != SeedCheck.NotASeed, "example of " + language);
        }
    }

    public static void ASeedForgivesCaseAndLettersThatLookLikeDigits()
    {
        for (int made = 1; made <= 500; made++)
        {
            string code = RunSeed.Format(13, made);
            foreach (string typed in new[] { code.ToLowerInvariant(), code.Replace('0', 'O').Replace('1', 'I'), code.Replace('0', 'o').Replace('1', 'l') })
            {
                Equal(SeedCheck.Valid, RunSeed.Read(typed, 13, out int seed), "check of " + typed);
                Equal(made, seed, "seed of " + typed);
            }
        }
    }

    public static void ASeedWithATypoIsNotValid()
    {
        for (int made = 1; made <= 50; made++)
        {
            string code = RunSeed.Format(13, made);
            for (int i = 0; i < code.Length; i++)
            {
                foreach (char c in "0123456789ABCDEFGHJKMNPQRSTVWXYZ".Where(c => c != code[i]))
                    Equal(SeedCheck.NotASeed, RunSeed.Read(code.Substring(0, i) + c + code.Substring(i + 1), 13, out _), code + " with " + c);
                for (int j = i + 1; j < code.Length; j++)
                {
                    char[] swapped = code.ToCharArray();
                    (swapped[i], swapped[j]) = (swapped[j], swapped[i]);
                    if (code[i] != code[j])
                        Equal(SeedCheck.NotASeed, RunSeed.Read(new string(swapped), 13, out _), code + " swapped");
                }
            }
        }
    }

    public static void PracticeGivesNoExperience()
    {
        GameData data = Program.LoadGame();
        int Earned(bool isPractice)
        {
            var progress = new Progress();
            var session = new GameSession(data, 5, progress, isPractice);
            int attacks = 0;
            session.TroopAttacked += t => attacks++;
            for (int x = 0; x < 20; x++)
                for (int y = 0; y < 12; y++)
                    session.PlaceTroop(data.Troop("stone_cat"), new Cell(x, y));
            RunUntil(session, () => attacks > 30);
            return progress.ExperienceOf("stone_cat");
        }
        True(Earned(false) > 0, "a normal run gives none");
        Equal(0, Earned(true), "experience");
    }

    public static void MapsChangeFromRunToRunButNotWithTheSameNumber()
    {
        GameData data = Program.LoadGame();
        var session = new GameSession(data, 5);
        string first = Describe(session.Map);
        int number = session.MapSeed;
        True(first != Describe(new GameSession(data, 6).Map), "another run has the same map");
        session.ChangeMap();
        True(first != Describe(session.Map), "the map did not change");
        session.ChangeMap(number);
        Equal(first, Describe(session.Map), "same number");
    }

    public static void ChangingTheMapStartsThePhaseAgain()
    {
        GameData data = Small(enemies: 5);
        var session = new GameSession(data, 1);
        int money = session.Money;
        Troop troop = session.PlaceTroop(data.troops[0], new Cell(4, 4));
        True(troop != null, "not placed");
        RunUntil(session, () => session.Enemies.Count > 0);
        session.ChangeMap();
        Equal(money, session.Money, "money");
        Equal(0, session.Troops.Count + session.Enemies.Count, "units left");
        Equal(SessionState.Waiting, session.State, "state");
        Equal(0, session.WaveIndex, "wave");
    }

    public static void EveryCommonEnemyHasAPictureOfEachVariant()
    {
        GameData data = Program.LoadGame();
        string scene = Program.SceneAndPrefabs();
        foreach (EnemyData enemy in data.CommonEnemies())
        {
            True(scene.Contains("value: " + enemy.id + "\n"), "no prefab of " + enemy.id);
            // The mice of a trench coat look like any other.
            string picture = enemy.id == "coat_mouse" ? "mouse" : enemy.id;
            foreach (string sprite in data.VariantsOf(enemy).Select(v => picture + "_" + v.id).Prepend(picture))
                True(Program.HasSprite(sprite) && scene.Contains(Program.GuidOf(sprite)), "no picture of " + sprite + " in the prefabs");
        }
        foreach (EnemyData boss in data.Bosses())
        {
            True(scene.Contains("value: " + boss.id + "\n"), "no prefab of " + boss.id);
            foreach (string sprite in data.BossVariants().Select(v => boss.id + "_" + v.id).Prepend(boss.id))
                True(Program.HasSprite(sprite) && scene.Contains(Program.GuidOf(sprite)), "no picture of " + sprite + " in the prefabs");
        }
    }

    private static string Describe(IEnumerable<Spawn> wave) =>
        string.Join(" ", wave.Select(s => FormattableString.Invariant($"{s.Enemy.id}/{s.Variant?.id}/{s.Delay:0.00}/{s.Health:0}/{s.Speed:0.00}")));

    public static void WavesChangeFromRunToRunButNotWithTheSameSeed()
    {
        GameData data = Program.LoadGame();
        foreach (PhaseData phase in data.phases)
            for (int wave = 0; wave < phase.waves.Length; wave++)
            {
                string Make(int seed) => Describe(WaveGenerator.Create(data, phase, wave, new Random(seed), new Random(seed)));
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
                    List<Spawn> spawns = WaveGenerator.Create(data, phase, wave, new Random(seed), new Random(seed));
                    int common = wave == phase.waves.Length - 1 ? spawns.Count - 1 : spawns.Count;
                    Equal(phase.waves[wave].points, PointsOf(spawns.Take(common)), "points");
                }
    }

    /// <summary>The ones of a flock come one after another, and count as one.</summary>
    private static List<Spawn> Appearances(IEnumerable<Spawn> wave)
    {
        var first = new List<Spawn>();
        int left = 0;
        foreach (Spawn spawn in wave)
        {
            if (left == 0)
            {
                first.Add(spawn);
                left = Math.Max(1, spawn.Enemy.flock);
            }
            else
                True(spawn.Enemy == first.Last().Enemy && spawn.Variant == first.Last().Variant, "a flock with different enemies");
            left--;
        }
        Equal(0, left, "enemies that a flock lacks");
        return first;
    }

    private static int PointsOf(IEnumerable<Spawn> wave) => Appearances(wave).Sum(s => s.Enemy.Points + (s.Variant?.points ?? 1) - 1);

    public static void VariantsChangeHealthAndSpeed()
    {
        GameData data = Small(enemies: 40, health: 20, waves: 1);
        data.phases[0].waves[0].variantChance = 1;
        data.phases[0].waves[0].health = 3;
        var session = new GameSession(data, 1);
        var seen = new Dictionary<string, Enemy>();
        session.EnemyEscaped += e => seen[e.Variant?.id ?? e.Data.id] = e;
        RunUntil(session, () => session.IsOver);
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
        List<Spawn> spawns = WaveGenerator.Create(data, data.phases[0], 0, new Random(1), new Random(1));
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
                True(WaveGenerator.Create(data, phase, 8, new Random(seed), new Random(seed))
                    .All(s => s.Variant == null || !s.Variant.fliesHigh || new[] { "bird", "pigeon", "duck", "hen" }.Contains(s.Enemy.id)), "something else flies high");
    }

    private static GameSession WithHighFlyers(GameData data)
    {
        data.variants = new[] { new VariantData { id = "high", fliesHigh = true, health = 1, speed = 1, size = 1, points = 1 } };
        data.phases[0].waves[0].variantChance = 1;
        data.phases[0].highShare = 1;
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

    private static void CheckUpgrades(GameData data, TroopData troop)
    {
        foreach (int tier in new[] { 1, 2 })
            Equal(1, troop.upgrades.Count(u => u.tier == tier && u.branch == ""), $"common upgrades of tier {tier} of {troop.id}");
        string[] branches = troop.upgrades.Where(u => u.tier > 2).Select(u => u.branch).Distinct().ToArray();
        True(branches.Length > 0 && branches.All(b => "abc".Contains(b) && b.Length == 1), "branches of " + troop.id);
        foreach (string branch in branches)
        {
            // Buying the whole branch also proves that every stat has a known name.
            GameData copy = Program.LoadWithNewCats();
            copy.phases[0].route = new[] { new Cell(-1, 5), new Cell(20, 5) };
            copy.phases[0].water = troop.onWater ? new[] { new Area { x = 0, y = 0, width = 1, height = 1 } } : null;
            var session = new GameSession(copy, 1) { AllUnlocked = true };
            session.AddMoney(10000);
            Troop placed = session.PlaceTroop(copy.Troop(troop.id), new Cell(0, troop.rolls ? 4 : 0));
            for (int tier = 1; tier <= 5; tier++)
            {
                UpgradeData upgrade = placed.Type.upgrades.Single(u => u.tier == tier && (tier < 3 || u.branch == branch));
                True(session.Upgrade(placed, upgrade), $"could not buy {upgrade.Id} of {troop.id}");
                True(upgrade.cost > 0 && upgrade.changes.Length > 0, $"{upgrade.Id} of {troop.id}");
                True(Program.HasSprite(troop.id + "_" + upgrade.Id), $"no picture of {upgrade.Id} of {troop.id}");
            }
            for (int tier = 1; tier < 5; tier++)
                True(placed.Upgrades[tier].cost > placed.Upgrades[tier - 1].cost, $"{placed.Upgrades[tier].Id} of {troop.id} is not dearer");
            True(placed.Data.projectileSpeed <= 0 || Program.HasSprite(placed.Data.projectile), "no picture of what it throws");
            AbilityData ability = session.AbilityOf(placed);
            True(ability == null || ability.cooldown > 0, "cooldown");
            Equal(branch == "c", ability != null, $"ability in branch {branch} of {troop.id}");
        }
    }

    // A troop with a branch of each kind, all of them for free.
    private static GameData WithUpgrades(GameData data, string id, params StatChange[] thirdTier)
    {
        UpgradeData Make(int tier, string branch, params StatChange[] changes) =>
            new UpgradeData { tier = tier, branch = branch, cost = 10, experience = tier + 1, changes = changes };
        TroopData type = data.Troop(id);
        type.experienceCosts = new[] { 3, 9, 27, 81, 243 };
        type.upgrades = new[]
        {
            Make(1, "", new StatChange { stat = "attackInterval", value = type.attackInterval / 2 }),
            Make(2, "", new StatChange { stat = "damage", value = 7 }),
            Make(3, "a", thirdTier), Make(4, "a"), Make(5, "a"),
            Make(3, "b"), Make(4, "b"), Make(5, "b")
        };
        return data;
    }

    private static Troop PlaceUpgraded(GameSession session, TroopData type, Cell cell)
    {
        session.AllUnlocked = true;
        session.AddMoney(100);
        Troop troop = session.PlaceTroop(type, cell);
        for (int tier = 1; tier <= 3; tier++)
            True(session.Upgrade(troop, type.upgrades.First(u => u.tier == tier)), "tier " + tier);
        return troop;
    }

    private static StatChange Stat(string stat, float value) => new StatChange { stat = stat, value = value };

    public static void UpgradesChangeOnlyTheirTroop()
    {
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        var session = new GameSession(data, 1) { AllUnlocked = true };
        Troop one = session.PlaceTroop(type, new Cell(0, 0)), other = session.PlaceTroop(type, new Cell(1, 0));
        True(session.Upgrade(one, type.upgrades[0]), "refused");
        Equal(200 - 100 - 10, session.Money, "money");
        Equal(0.25f, one.Data.attackInterval, "interval");
        Equal(0.5f, other.Data.attackInterval, "interval of the other");
        Equal(0.5f, type.attackInterval, "interval of the type");
        True(!session.Upgrade(one, type.upgrades[0]), "bought twice");
        Equal(90, session.Money, "money at the end");
    }

    public static void UpgradesGoInOrderAndOneBranchClosesTheOthers()
    {
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        UpgradeData Find(string id) => type.upgrades.Single(u => u.Id == id);
        var session = new GameSession(data, 1) { AllUnlocked = true };
        Troop troop = session.PlaceTroop(type, new Cell(0, 0));
        Equal(UpgradeState.NeedsPrevious, session.StateOf(troop, Find("2")), "second before the first");
        True(!session.Upgrade(troop, Find("3a")), "third before the first");
        foreach (string id in new[] { "1", "2", "3b" })
            True(session.Upgrade(troop, Find(id)), id);
        Equal(UpgradeState.Closed, session.StateOf(troop, Find("3a")), "other branch");
        Equal(UpgradeState.Closed, session.StateOf(troop, Find("4a")), "other branch, further on");
        Equal(UpgradeState.Bought, session.StateOf(troop, Find("1")), "common one");
        Equal(UpgradeState.NeedsPrevious, session.StateOf(troop, Find("5b")), "fifth before the fourth");
        True(session.Upgrade(troop, Find("4b")) && session.Upgrade(troop, Find("5b")), "rest of the branch");
        Equal(5, troop.Level, "level");

        Troop other = session.PlaceTroop(type, new Cell(1, 0));
        True(session.StateOf(other, Find("3a")) != UpgradeState.Closed, "another troop can take another branch");
        session.AddMoney(-session.Money);
        Equal(UpgradeState.TooExpensive, session.StateOf(other, Find("1")), "without money");
    }

    public static void OnlyOneTroopOfATypeHasTheLastUpgradeOfABranch()
    {
        GameData data = With(WithUpgrades(Small(), "melee"), WithUpgrades(Small(), "melee").Troop("melee"));
        data.troops[data.troops.Length - 1].id = "copy";
        data.run.maxedPerBranch = 1;
        TroopData type = data.Troop("melee"), copy = data.Troop("copy");
        var session = new GameSession(data, 1) { AllUnlocked = true };
        session.AddMoney(100000);
        Troop Place(TroopData kind, int x, string last)
        {
            Troop troop = session.PlaceTroop(kind, new Cell(x, 0));
            foreach (UpgradeData upgrade in kind.upgrades.Where(u => u.branch == "" || u.branch == last.Substring(1)).Where(u => u.tier <= last[0] - '0').OrderBy(u => u.tier))
                True(session.Upgrade(troop, upgrade), upgrade.Id);
            return troop;
        }
        UpgradeData last = type.upgrades.Single(u => u.Id == "5b");

        Troop second = Place(type, 1, "4b"), first = Place(type, 0, "5b"), young = Place(type, 2, "2b");
        int money = session.Money;
        Equal(UpgradeState.Taken, session.StateOf(second, last), "the same branch");
        Equal(UpgradeState.Taken, session.StateOf(young, last), "it shows before choosing the branch");
        True(!session.Upgrade(second, last), "bought");
        Equal(money, session.Money, "money");
        Equal(UpgradeState.Bought, session.StateOf(first, last), "the one that has it");

        Place(type, 3, "5a");
        Place(copy, 4, "5b");
        True(session.Sell(first), "sold");
        True(session.Upgrade(second, last), "its place is free again");
    }

    public static void TheGameAllowsOneLastUpgradePerBranch() =>
        Equal(1, Program.LoadGame().run.maxedPerBranch, "in the balance file");

    public static void ExperienceComesFromAttacksAndIsSpentOnUpgrades()
    {
        GameData data = WithUpgrades(Small(health: 100000), "melee");
        data.enemies[0].speed = 0.1f;
        TroopData type = data.Troop("melee");
        var progress = new Progress();
        var session = new GameSession(data, 1, progress);
        Troop troop = session.PlaceTroop(type, new Cell(0, 4));
        int attacks = 0;
        var reached = new List<int>();
        session.TroopAttacked += _ => attacks++;
        session.UnlockReached += (_, tier) => reached.Add(tier);
        RunUntil(session, () => attacks == 5);
        Equal(5, progress.ExperienceOf("melee"), "one point for each attack");
        Equal(0, progress.ExperienceOf("thrower"), "other types");
        Equal("1", string.Join(",", reached), "3 points for the first tier");
        Equal(UpgradeState.Locked, session.StateOf(troop, type.upgrades[0]), "with the points, before spending them");
        True(progress.Unlock(type, type.upgrades[0]), "unlock the first");
        Equal(2, progress.ExperienceOf("melee"), "what is left");
        True(!progress.Unlock(type, type.upgrades[0]), "the same one twice");
        Equal(2, progress.ExperienceOf("melee"), "nothing is spent the second time");
        Equal(UpgradeState.Available, session.StateOf(troop, type.upgrades[0]), "after unlocking it");
        Equal(UpgradeState.Available, new GameSession(data, 2, progress).StateOf(troop, type.upgrades[0]), "in the next run");
        RunUntil(session, () => attacks == 12);
        Equal("1,2", string.Join(",", reached), "3 x 3 points for the second tier");
    }

    public static void EachBranchIsUnlockedApart()
    {
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        UpgradeData Find(string id) => type.upgrades.First(u => u.Id == id);
        var progress = new Progress();
        progress.Add("melee", 3 + 9 + 27 + 81);
        True(!progress.CanUnlock(type, Find("3a")), "third before the first");
        True(progress.Unlock(type, Find("1")) && progress.Unlock(type, Find("2")), "the common ones");
        True(progress.CanUnlock(type, Find("3a")) && progress.CanUnlock(type, Find("3b")), "either branch");
        True(progress.Unlock(type, Find("3a")), "one of them");
        Equal(81, progress.ExperienceOf("melee"), "what is left");
        True(!progress.IsUnlocked(type, Find("3b")), "the other stays locked");
        True(!progress.CanUnlock(type, Find("4b")), "nor can it be skipped");
        True(progress.CanUnlock(type, Find("4a")), "the next one of the same branch");
        True(progress.Unlock(type, Find("3b")), "or the other branch, paying again");
        Equal(54, progress.ExperienceOf("melee"), "after paying twice for the third tier");
        True(!progress.CanUnlock(type, Find("4a")), "then the fourth has to wait");

        data.run.startingMoney = 10000;
        var session = new GameSession(data, 1, progress);
        Troop troop = session.PlaceTroop(type, new Cell(0, 4));
        True(session.Upgrade(troop, Find("1")) && session.Upgrade(troop, Find("2")) && session.Upgrade(troop, Find("3b")), "bought in the run");
        Equal(UpgradeState.Locked, session.StateOf(troop, Find("4b")), "the fourth in the run");
    }

    public static void ResettingATypeLeavesTheOthers()
    {
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        var progress = new Progress();
        progress.Add("melee", 20);
        progress.Add("thrower", 7);
        progress.Unlock(type, type.upgrades[0]);
        progress.Reset("melee");
        Equal(0, progress.ExperienceOf("melee"), "experience");
        True(!progress.IsUnlocked(type, type.upgrades[0]), "its upgrades are locked again");
        Equal(7, progress.ExperienceOf("thrower"), "the other type");
        progress.Add("melee", 3);
        True(progress.Unlock(type, type.upgrades[0]), "and can be unlocked again");
    }

    public static void ResettingDoesNotTouchTheTroopsOnTheMap()
    {
        GameData data = WithUpgrades(Small(health: 100000), "melee");
        data.enemies[0].speed = 0.1f;
        data.abilities = new[] { new AbilityData { id = "hunt", aim = "nearest", damage = 15, radius = 1, cooldown = 1 } };
        TroopData type = data.Troop("melee");
        UpgradeData Find(string id) => type.upgrades.First(u => u.Id == id);
        Find("5b").changes = new[] { new StatChange { stat = "ability", text = "hunt" } };
        var progress = new Progress();
        progress.Add("melee", 10000);
        foreach (string id in new[] { "1", "2", "3a", "3b", "4b", "5b" })
            True(progress.Unlock(type, Find(id)), "unlock " + id);
        var session = new GameSession(data, 1, progress);
        session.AddMoney(1000);
        Troop third = session.PlaceTroop(type, new Cell(0, 4)), fifth = session.PlaceTroop(type, new Cell(0, 6));
        foreach (string id in new[] { "1", "2", "3a" })
            True(session.Upgrade(third, Find(id)), "buy " + id);
        foreach (string id in new[] { "1", "2", "3b", "4b", "5b" })
            True(session.Upgrade(fifth, Find(id)), "buy " + id);
        RunUntil(session, () => session.Enemies.Count > 0);

        progress.Reset("melee");
        // The same as closing the game and opening it again.
        Progress read = Progress.FromFile(progress.ToFile(), data);
        Equal(0, read.ExperienceOf("melee"), "saved experience");
        True(type.upgrades.All(u => !read.IsUnlocked(type, u)), "nothing comes back from the file");

        Equal(3, third.Level, "level on the map");
        Equal(7f, third.Data.damage, "its values");
        Equal(UpgradeState.Bought, session.StateOf(third, Find("3a")), "what it has");
        Equal(UpgradeState.Closed, session.StateOf(third, Find("3b")), "the other branch");
        Equal(UpgradeState.Locked, session.StateOf(third, Find("4a")), "the next one");
        True(!session.Upgrade(third, Find("4a")), "cannot be bought");
        int attacks = 0;
        session.TroopAttacked += t => attacks += t == third ? 1 : 0;
        RunUntil(session, () => attacks == 3);
        True(progress.ExperienceOf("melee") > 0, "it earns experience again");
        True(session.UseAbility(fifth), "the ability still works");

        progress.Add("melee", 3 + 9 + 27 + 81);
        foreach (string id in new[] { "1", "2", "3a", "4a" })
            True(progress.Unlock(type, Find(id)), "unlock again " + id);
        True(session.Upgrade(third, Find("4a")), "and then the next one can be bought");
        progress.Reset("melee");
        True(session.Sell(third) && session.Sell(fifth), "both can be sold");
        session.Advance(5);
    }

    public static void ProgressOfVersionOneKeepsEverything()
    {
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        var old = new ProgressFile { version = 1, troops = new[]
        {
            new TroopProgress { id = "melee", experience = 100 },
            new TroopProgress { id = "thrower", experience = 40 }
        } };
        Progress read = Progress.FromFile(old, data);
        Equal(100, read.ExperienceOf("melee"), "experience");
        Equal(40, read.ExperienceOf("thrower"), "a type without upgrades");
        foreach (UpgradeData upgrade in type.upgrades)
            Equal(upgrade.tier <= 4, read.IsUnlocked(type, upgrade), "upgrade " + upgrade.Id + ", with 100 points of the 81 for the fourth tier");

        read.Unlock(type, type.upgrades[0]);
        ProgressFile file = read.ToFile();
        Equal(Progress.CurrentVersion, file.version, "version");
        Equal(100, Progress.FromFile(file, data).ExperienceOf("melee"), "not converted twice");
    }

    public static void EachTroopOnTheMapLowersTheExperience()
    {
        RunData run = Small().run;
        run.experienceWithTwo = 0.6f;
        run.experienceWithMore = 0.5f;
        run.experienceFloor = 0.1f;
        Near(1, run.ExperienceShare(1), 0.001f, "one troop");
        Near(0.6f, run.ExperienceShare(2), 0.001f, "two troops");
        Near(0.3f, run.ExperienceShare(3), 0.001f, "three troops");
        Near(0.1f, run.ExperienceShare(50), 0.001f, "the floor");
    }

    public static void UpgradedTroopsEarnMore()
    {
        GameData data = WithUpgrades(Small(health: 100000), "melee");
        data.enemies[0].speed = 0.1f;
        var session = new GameSession(data, 1);
        PlaceUpgraded(session, data.Troop("melee"), new Cell(0, 4));
        int attacks = 0;
        session.TroopAttacked += _ => attacks++;
        RunUntil(session, () => attacks == 5);
        Equal(20, session.Progress.ExperienceOf("melee"), "four points for each attack of the third tier");
    }

    public static void PartsOfAPointAddUpAndOtherTypesCountAsTroops()
    {
        GameData data = Small(health: 100000);
        data.enemies[0].speed = 0.1f;
        data.run.experienceWithTwo = 0.3f;
        data.run.experienceWithMore = 1;
        data.run.experienceFloor = 0;
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(0, 4));
        // Too far to attack, but on the map.
        session.PlaceTroop(data.Troop("slower"), new Cell(19, 0));
        int attacks = 0;
        session.TroopAttacked += _ => attacks++;
        RunUntil(session, () => attacks == 7);
        Equal(2, session.Progress.ExperienceOf("melee"), "whole points of 7 x 0.3");
        Equal(0, session.Progress.ExperienceOf("slower"), "the other type");
    }

    public static void ShippedExperienceRewardsUpgradesOverCopies()
    {
        GameData data = Program.LoadGame();
        RunData run = data.run;
        Near(1, run.ExperienceShare(1), 0.001f, "one troop");
        Near(0.6f, run.ExperienceShare(2), 0.001f, "two troops");
        Near(0.58f, run.ExperienceShare(3), 0.005f, "three troops");
        for (int troops = 1; troops < 200; troops++)
        {
            float share = run.ExperienceShare(troops);
            True(share > 0 && share >= run.ExperienceShare(troops + 1), "with " + troops);
        }
        // The ones that help others earn a share of what those do, whatever their own upgrades.
        foreach (TroopData type in data.troops.Where(t => !t.IsSupport))
            foreach (UpgradeData upgrade in type.upgrades)
            {
                float before = upgrade.tier == 1 ? run.experiencePerAttack : type.upgrades
                    .First(u => u.tier == upgrade.tier - 1 && (u.branch == "" || u.branch == upgrade.branch)).experience;
                True(upgrade.experience > before, $"{type.id} {upgrade.Id} earns more than the one before");
            }
    }

    public static void EachTierNeedsMoreExperience()
    {
        foreach (TroopData troop in Program.LoadGame().troops)
            for (int tier = 2; tier <= 5; tier++)
                foreach (UpgradeData upgrade in troop.upgrades.Where(u => u.tier == tier))
                    True(troop.ExperienceFor(upgrade) > troop.upgrades.Where(u => u.tier == tier - 1).Max(troop.ExperienceFor), $"{upgrade.Id} of {troop.id}");
    }

    public static void ABranchCanCostMoreOrLess()
    {
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        type.branchCosts = new[] { new BranchCost { branch = "b", share = 0.5f } };
        UpgradeData Find(string id) => type.upgrades.First(u => u.Id == id);
        var progress = new Progress();
        progress.Add("melee", 3 + 9 + 27 + 13);
        True(progress.Unlock(type, Find("1")) && progress.Unlock(type, Find("2")), "the common ones cost the same");
        Equal(27 + 13, progress.ExperienceOf("melee"), "after them");
        True(progress.Unlock(type, Find("3a")), "a branch at the usual cost");
        Equal(13, progress.ExperienceOf("melee"), "after it");
        True(!progress.CanUnlock(type, Find("3b")), "the other one costs 14");
        progress.Add("melee", 1);
        True(progress.Unlock(type, Find("3b")), "the cheaper one");
        Equal(0, progress.ExperienceOf("melee"), "nothing is left");
    }

    public static void ShippedBranchCostsNameRealBranches()
    {
        foreach (TroopData type in Program.LoadGame().troops)
            foreach (BranchCost cost in type.branchCosts ?? new BranchCost[0])
            {
                True(cost.branch != "" && type.upgrades.Any(u => u.branch == cost.branch), $"branch {cost.branch} of {type.id}");
                True(cost.share > 0, $"cost of branch {cost.branch} of {type.id}");
            }
    }

    public static void ProgressOfVersionTwoKeepsEverythingAndHasNoRecord()
    {
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        var old = new ProgressFile { version = 2, troops = new[] { new TroopProgress { id = "melee", experience = 55, upgrades = new[] { "1", "2", "3b" } } } };
        Progress read = Progress.FromFile(old, data);
        Equal(55, read.ExperienceOf("melee"), "experience");
        Equal("1 2 3b", string.Join(" ", type.upgrades.Where(u => read.IsUnlocked(type, u)).Select(u => u.Id)), "upgrades");
        Equal(0, read.Wins + read.Record, "wins and record");
    }

    public static void WinsAndTheRecordAreKept()
    {
        GameData data = Small(health: 1000);
        var progress = new Progress();
        GameSession session = StartEndless(data, progress);
        Equal(1, progress.Wins, "wins, already before losing");
        Equal(0, progress.Record, "record before losing");
        int seen = -1;
        session.StateChanged += state => seen = state == SessionState.Lost ? progress.Record : seen;
        RunUntil(session, () => session.IsOver);
        Equal(2, progress.Record, "record");
        Equal(2, seen, "record when the end is announced");
        True(session.IsNewRecord, "it is not new");

        session = StartEndless(data, progress);
        RunUntil(session, () => session.IsOver);
        True(!session.IsNewRecord, "the same wave is not a new record");
        Progress read = Progress.FromFile(progress.ToFile(), data);
        Equal(2, read.Wins, "wins in the file");
        Equal(2, read.Record, "record in the file");

        var practice = new Progress();
        session = StartEndless(data, practice, true);
        RunUntil(session, () => session.IsOver);
        True(!session.IsNewRecord && practice.Wins == 0 && practice.Record == 0, "a practice run counts");
        session = new GameSession(data, 1, practice);
        RunUntil(session, () => session.IsOver);
        Equal(0, practice.Wins + practice.Record, "losing before the endless mode counts");
    }

    public static void ProgressSurvivesTheFile()
    {
        var progress = new Progress();
        progress.Add("melee", 120);
        // A type that this version does not have stays in the file.
        progress.Add("from_another_version", 7);
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        progress.Unlock(type, type.upgrades[0]);
        Progress read = Progress.FromFile(progress.ToFile(), data);
        True(read.IsUnlocked(type, type.upgrades[0]) && !read.IsUnlocked(type, type.upgrades[1]), "only the unlocked upgrade");
        Equal(117, read.ExperienceOf("melee"), "experience");
        Equal(7, read.ExperienceOf("from_another_version"), "unknown type");
        Equal(0, read.ExperienceOf("thrower"), "nothing yet");

        foreach (ProgressFile bad in new[] { null, new ProgressFile(), new ProgressFile { version = 99, troops = new TroopProgress[0] } })
        {
            bool refused = false;
            try { Progress.FromFile(bad, data); }
            catch (Exception) { refused = true; }
            True(refused, "a broken or later file must not pass as an empty one");
        }
    }

    public static void SellingReturnsPartOfWhatWasSpent()
    {
        GameData data = WithUpgrades(Small(), "melee");
        var session = new GameSession(data, 1) { AllUnlocked = true };
        Troop troop = session.PlaceTroop(data.Troop("melee"), new Cell(0, 0));
        session.Upgrade(troop, troop.Type.upgrades[0]);
        Equal(42, session.SellValue(troop), "70 % of 50 + 10");
        True(session.Sell(troop), "refused");
        Equal(200 - 60 + 42, session.Money, "money");
        Equal(0, session.Troops.Count, "troops");
        True(!session.Sell(troop), "sold twice");
        True(session.CanPlace(troop.Type, new Cell(0, 0)), "its cell is still taken");
    }

    public static void NextPhaseAlsoReturnsTheUpgrades()
    {
        GameData data = WithUpgrades(Small(), "melee");
        var session = new GameSession(data, 1) { AllUnlocked = true };
        session.Upgrade(session.PlaceTroop(data.Troop("melee"), new Cell(0, 0)), data.Troop("melee").upgrades[0]);
        session.SkipPhase();
        session.StartNextPhase();
        Equal(200, session.Money, "money");
    }

    public static void BurnGoesOnAfterTheHitAndDoesNotAddUp()
    {
        GameData data = WithUpgrades(Small(health: 1000), "melee", Stat("burnShare", 0.2f), Stat("burn", 1), Stat("burnTime", 3), Stat("attackInterval", 1000));
        var session = new GameSession(data, 1);
        PlaceUpgraded(session, data.Troop("melee"), new Cell(5, 4));
        PlaceUpgraded(session, data.Troop("melee"), new Cell(5, 6));
        RunUntil(session, () => session.Enemies.Count == 1 && session.Enemies[0].IsBurning);
        session.Advance(5);
        // Two hits of 7 and one burn of 0.2 x 7 + 1 per second, for three seconds.
        Near(14 + 7.2f, 1000 - session.Enemies[0].Health, 0.1f, "damage");
    }

    public static void EveryHitTakesHealthAndEnoughUpgradesTakeMore()
    {
        Equal(100f - 3 * 3, HealthAfterHits(boostLevel: 1, upgrades: 0, hits: 3), "health without upgrades");
        Equal(100f - 3 * 7 * 2, HealthAfterHits(boostLevel: 3, upgrades: 3, hits: 3), "health with enough upgrades");
        Equal(100f - 3 * 7, HealthAfterHits(boostLevel: 4, upgrades: 3, hits: 3), "health one upgrade short");
    }

    private static float HealthAfterHits(int boostLevel, int upgrades, int hits)
    {
        GameData data = WithUpgrades(Small(health: 100), "melee", Stat("splashTargets", 1));
        data.phases[0].boostLevel = boostLevel;
        data.phases[0].waves[0].boost = 2;
        var session = new GameSession(data, 1) { AllUnlocked = true };
        int attacks = 0;
        session.TroopAttacked += _ => attacks++;
        if (upgrades > 0)
            PlaceUpgraded(session, data.Troop("melee"), new Cell(5, 4));
        else
            session.PlaceTroop(data.Troop("melee"), new Cell(5, 4));
        RunUntil(session, () => attacks == hits);
        return session.Enemies[0].Health;
    }

    public static void BurnsAlsoTakeMoreWithEnoughUpgrades()
    {
        foreach (int level in new[] { 3, 4 })
        {
            GameData data = WithUpgrades(Small(health: 1000), "melee", Stat("damage", 0), Stat("burn", 10), Stat("burnTime", 3), Stat("attackInterval", 1000));
            data.phases[0].boostLevel = level;
            data.phases[0].waves[0].boost = 2;
            var session = new GameSession(data, 1);
            PlaceUpgraded(session, data.Troop("melee"), new Cell(5, 4));
            RunUntil(session, () => session.Enemies.Count == 1 && session.Enemies[0].IsBurning);
            session.Advance(4);
            Near(level == 3 ? 940 : 970, session.Enemies[0].Health, 0.5f, "health after the burn, boost level " + level);
        }
    }

    public static void BurstThrowsSeveralShotsPerAttack()
    {
        GameData data = WithUpgrades(Small(health: 1000), "thrower", Stat("burst", 4), Stat("attackInterval", 1000));
        var session = new GameSession(data, 1);
        PlaceUpgraded(session, data.Troop("thrower"), new Cell(5, 4));
        int attacks = 0;
        session.TroopAttacked += _ => attacks++;
        RunUntil(session, () => attacks == 1);
        session.Advance(3);
        Equal(28f, 1000 - session.Enemies[0].Health, "damage of four shots");
        Equal(1, attacks, "attacks");
        Equal(4, session.Progress.ExperienceOf("thrower"), "experience of one attack of the third tier");
    }

    public static void SplashWithoutLimitReachesEveryoneInTheArea()
    {
        GameData data = WithUpgrades(Small(enemies: 6, health: 1000), "melee", Stat("splashTargets", 0), Stat("splashRadius", 2), Stat("attackInterval", 1000));
        data.phases[0].waves[0].spawnInterval = 0.2f;
        var session = new GameSession(data, 1);
        PlaceUpgraded(session, data.Troop("melee"), new Cell(5, 4));
        RunUntil(session, () => session.Enemies.Any(e => e.Health < 1000));
        Equal(6, session.Enemies.Count(e => e.Health < 1000), "hit");
    }

    public static void SlownessCanHurt()
    {
        GameData data = WithUpgrades(Small(health: 1000), "slower", Stat("slowDamage", 1), Stat("damage", 0), Stat("attackInterval", 1000));
        var session = new GameSession(data, 1);
        PlaceUpgraded(session, data.Troop("slower"), new Cell(5, 4));
        RunUntil(session, () => session.Enemies.Count == 1 && session.Enemies[0].IsSlowed);
        session.Advance(5);
        Near(3, 1000 - session.Enemies[0].Health, 0.05f, "one per second, for three seconds");
    }

    public static void AttackingEveryoneLeavesOnlyOneStain()
    {
        GameData data = WithUpgrades(Small(enemies: 5, health: 1000), "slower", new StatChange { stat = "target", text = "all" }, Stat("attackInterval", 1000));
        TroopData type = data.Troop("slower");
        type.stainTargets = 10;
        type.stainRadius = 0.5f;
        type.stainTime = 100;
        type.attackInterval = 1000;
        data.phases[0].waves[0].spawnInterval = 0.1f;
        var session = new GameSession(data, 1);
        PlaceUpgraded(session, type, new Cell(5, 4));
        // It would attack as soon as the first one comes within range.
        type.range = 0;
        session.Troops[0].Data.range = 0;
        RunUntil(session, () => session.Enemies.Count == 5);
        session.Troops[0].Data.range = 5;
        RunUntil(session, () => session.Enemies.All(e => e.IsSlowed));
        Equal(1, session.Stains.Count, "stains");
    }

    public static void PushSendsBackAndNeverHoldsForever()
    {
        GameData data = WithUpgrades(Small(health: 100000), "melee", Stat("push", 0.3f), Stat("pushInterval", 1), Stat("attackInterval", 0.1f));
        var session = new GameSession(data, 1);
        PlaceUpgraded(session, data.Troop("melee"), new Cell(5, 4));
        int back = 0;
        float last = 0, most = 0;
        RunUntil(session, () =>
        {
            if (session.WaveIndex == 1)
                return true;
            if (session.Enemies.Count == 0)
                return false;
            float now = session.Enemies[0].Distance;
            if (now < last)
            {
                back++;
                most = Math.Max(most, last - now);
            }
            last = now;
            return false;
        });
        True(back >= 2 && back <= 4, "pushes, once per second at most: " + back);
        Near(0.3f, most, 0.03f, "distance");
        Equal(1, session.Escaped, "it must go on");
    }

    public static void PushedEnemyHurtsTheOneBehind()
    {
        GameData data = WithUpgrades(Small(enemies: 2, health: 1000), "melee", Stat("push", 0.3f), Stat("pushInterval", 1),
            Stat("pushImpact", 1), Stat("splashRadius", 0), Stat("attackInterval", 1000));
        data.phases[0].waves[0].spawnInterval = 0.4f;
        var session = new GameSession(data, 1);
        PlaceUpgraded(session, data.Troop("melee"), new Cell(5, 4));
        RunUntil(session, () => session.Enemies.Any(e => e.Health < 1000));
        Equal("993,999", string.Join(",", session.Enemies.Select(e => e.Health)), "health");
    }

    private static GameSession WithAbility(AbilityData ability, string troop, int enemies, float health, out Troop placed)
    {
        GameData data = WithUpgrades(Small(enemies: enemies, health: health), troop, new StatChange { stat = "ability", text = ability.id });
        ability.cooldown = 15;
        data.abilities = new[] { ability };
        var session = new GameSession(data, 1);
        // Far from the road, so that it never attacks on its own.
        placed = PlaceUpgraded(session, data.Troop(troop), new Cell(0, 0));
        True(!session.UseAbility(placed), "used before the wave");
        return session;
    }

    public static void HuntHurtsAroundTheNearestEnemyAndRecharges()
    {
        GameSession session = WithAbility(new AbilityData { id = "hunt", aim = "nearest", damage = 15, radius = 1 }, "melee", 3, 1000, out Troop cat);
        RunUntil(session, () => session.Enemies.Count == 3);
        True(session.UseAbility(cat), "refused");
        // They walk 1.3 cells apart, and the second one is passing in front of the cat.
        Equal("1000,985,1000", string.Join(",", session.Enemies.Select(e => e.Health)), "health");
        True(!session.UseAbility(cat), "used twice");
        session.Advance(5);
        Near(10, cat.AbilityWait, 0.1f, "wait");
        RunUntil(session, () => session.CanUseAbility(cat));
    }

    public static void BombardmentMarksForTheSameTypeOnly()
    {
        GameSession session = WithAbility(new AbilityData { id = "bomb", aim = "point", damage = 10, radius = 0.5f, markBonus = 0.5f }, "thrower", 1, 1000, out Troop cat);
        RunUntil(session, () => session.Enemies.Count == 1);
        session.Advance(1);
        Enemy enemy = session.Enemies[0];
        True(session.UseAbility(cat, new Point(enemy.Position.X + 0.3f, enemy.Position.Y)), "refused");
        Equal(990f, enemy.Health, "bomb");
        True(enemy.IsMarked, "mark");
        Equal(15f, enemy.DamageFrom("thrower", 10), "same type");
        Equal(10f, enemy.DamageFrom("melee", 10), "another type");
    }

    public static void BileReachesEveryEnemyOnTheMap()
    {
        GameSession session = WithAbility(new AbilityData { id = "bile", aim = "everyone" }, "slower", 4, 1000, out Troop cat);
        RunUntil(session, () => session.Enemies.Count == 4);
        session.Advance(3);
        True(session.UseAbility(cat), "refused");
        Equal(4, session.Projectiles.Count, "thrown");
        RunUntil(session, () => session.Enemies.All(e => e.IsSlowed), 3);
    }

    /// <summary>One distraction of one cat, in the middle of the second wave.</summary>
    private static GameData WithDistraction(int enemies = 4, int maxCats = 1)
    {
        GameData data = Small(enemies: enemies, health: 100000, waves: 3);
        foreach (PhaseData phase in data.phases)
            phase.distraction = new DistractionData { minWaves = 1, maxWaves = 1, firstWave = 3, minMoment = 0.5f, maxMoment = 0.5f, maxCats = maxCats };
        return WithoutBoss(data);
    }

    public static void ADistractedCatDoesNotAttackUntilItIsMoved()
    {
        GameData data = WithDistraction();
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("thrower"), new Cell(10, 6));
        int attacks = 0, distracted = 0;
        session.TroopAttacked += t => attacks++;
        session.TroopDistracted += t => distracted++;
        True(!session.MoveTroop(cat, new Cell(3, 3)), "moved without being distracted");
        RunUntil(session, () => cat.IsDistracted);
        Equal(2, session.WaveIndex, "wave");
        Equal(2, session.Enemies.Count, "enemies out by then");
        attacks = 0;
        session.Advance(12);
        True(session.Enemies.Any(e => session.Covers(cat.Data, cat.Position, e.Position)), "nobody in range");
        Equal(0, attacks, "attacks while distracted");

        True(!session.MoveTroop(cat, new Cell(10, 6)), "moved to its own cell");
        True(!session.MoveTroop(cat, new Cell(10, 5)), "moved to the road");
        True(cat.IsDistracted, "still distracted");
        int money = session.Money;
        True(session.MoveTroop(cat, new Cell(12, 4)), "refused");
        Equal(new Cell(12, 4), cat.Cell, "cell");
        Equal(money, session.Money, "it is free");
        True(!session.MoveTroop(cat, new Cell(10, 6)), "moved twice");
        session.Advance(2);
        True(attacks > 0, "it does not attack after moving");
        Equal(1, distracted, "distractions");
    }

    public static void ADistractionLastsUntilThePlayerActs()
    {
        GameData data = Small(waves: 3);
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("melee"), new Cell(0, 0));
        session.DistractOne();
        True(cat.IsDistracted, "not distracted");
        True(cat.IsAsleep, "it does not sleep, without a boss");
        RunUntil(session, () => session.WaveIndex == 2);
        True(cat.IsDistracted, "it recovered by itself");
        True(session.CanMove(cat), "it cannot be moved between waves");
        True(session.Sell(cat), "it cannot be sold");
        True(!session.CanMove(cat), "moved after being sold");
    }

    public static void ACatWithNowhereToGoIsNotDistracted()
    {
        GameData data = Small();
        data.phases[0].water = new[] { new Area { x = 4, y = 4, width = 1, height = 1 } };
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("float"), new Cell(4, 4));
        session.DistractOne();
        True(!cat.IsDistracted, "it could never attack again");
    }

    public static void NoMoreCatsAreDistractedThanThePhaseAllows()
    {
        GameData data = WithDistraction(maxCats: 2);
        var seen = new HashSet<int>();
        for (int seed = 1; seed <= 30; seed++)
            for (int before = 0; before <= 2; before++)
            {
                var session = new GameSession(data, seed);
                session.AddMoney(1000);
                for (int x = 0; x < 6; x++)
                    session.PlaceTroop(data.Troop("melee"), new Cell(x, 0));
                for (int i = 0; i < before; i++)
                    session.DistractOne();
                session.SkipToBossWave();
                RunUntil(session, () => session.Enemies.Count == 3);
                int count = session.Troops.Count(t => t.IsDistracted);
                Equal(Math.Min(2, before + session.Distractions[0].Cats), count, "distracted");
                if (before == 0)
                    seen.Add(count);
            }
        Equal(2, seen.Count, "one and two at once");
    }

    public static void DistractionsGrowWithEachPhase()
    {
        GameData data = Program.LoadGame();
        Equal("1,1,2,3", string.Join(",", data.phases.Select(p => p.distraction.maxCats)), "cats at once");
        for (int i = 0; i < data.phases.Length; i++)
        {
            DistractionData limits = data.phases[i].distraction;
            True(limits.minWaves >= 1 && limits.maxWaves <= 6 && limits.minWaves <= limits.maxWaves, "from 1 to 6 waves");
            True(limits.firstWave >= 1 && limits.minMoment >= 0 && limits.maxMoment <= 1, "limits of " + data.phases[i].id);
            True(i == 0 || limits.minWaves > data.phases[i - 1].distraction.minWaves && limits.maxWaves > data.phases[i - 1].distraction.maxWaves,
                data.phases[i].id + " does not distract more than the phase before");

            var counts = new HashSet<int>();
            var cats = new HashSet<int>();
            for (int seed = 0; seed < 300; seed++)
            {
                List<Distraction> plan = Distraction.Plan(data.phases[i], new SeededRandom(seed));
                counts.Add(plan.Count);
                cats.UnionWith(plan.Select(d => d.Cats));
                Equal(plan.Count, plan.Select(d => d.Wave).Distinct().Count(), "different waves");
                True(plan.All(d => d.Wave >= limits.firstWave - 1 && d.Wave < 10), "waves");
            }
            True(counts.SetEquals(Enumerable.Range(limits.minWaves, limits.maxWaves - limits.minWaves + 1)), "waves with distractions");
            True(cats.SetEquals(Enumerable.Range(1, limits.maxCats)), "cats at once");
        }
    }

    public static void OnePropMovesInEachOfItsWaves()
    {
        GameData data = Small(waves: 4);
        data.run.propMoveWaves = new[] { 2, 4 };
        PropData[] props = { new PropData { id = "tree", cell = new Cell(5, 6) }, new PropData { id = "tree", cell = new Cell(9, 6) } };
        data.phases[0].props = props;
        data.phases[0].water = new[] { new Area { x = 0, y = 0, width = 2, height = 2 } };
        var session = new GameSession(data, 1);
        string road = string.Join(" ", session.Route.Cells);
        session.PlaceTroop(data.Troop("melee"), new Cell(5, 8));
        int moved = -1;
        session.PropMoved += i => moved = i;

        True(!session.MoveProp(0, new Cell(5, 7)), "moved in the first wave");
        session.SkipPropMove();
        RunUntil(session, () => session.WaveIndex == 1);
        True(session.CanMoveProps, "skipping in another wave counts");
        foreach (Cell cell in new[] { new Cell(5, 5), new Cell(4, 5), new Cell(5, 6), new Cell(5, 8), new Cell(7, 6), new Cell(3, 7), new Cell(9, 6) })
            True(!session.MoveProp(0, cell), "moved to " + cell);
        Equal("(4, 6) (4, 7) (5, 7) (6, 6) (6, 7)", string.Join(" ", session.PlacesForProp(0)), "around it, without the road");
        var from = new Point(5, 8);
        True(!session.Map.CanSee(from, new Point(5, 5)), "it hides nothing");
        True(session.MoveProp(0, new Cell(6, 7)), "refused");
        Equal(0, moved, "event");
        True(session.Map.CanSee(from, new Point(5, 5)), "it still hides the road");
        True(session.CanPlace(data.Troop("melee"), new Cell(5, 6)), "its old cell is taken");
        True(!session.CanPlace(data.Troop("melee"), new Cell(6, 7)), "its new cell is free");
        Equal("(6, 7) (9, 6)", string.Join(" ", session.Map.Props.Select(p => p.cell)), "props");
        Equal(new Cell(5, 6), props[0].cell, "the data changed");
        Equal(road, string.Join(" ", session.Route.Cells), "road");

        True(!session.MoveProp(1, new Cell(9, 7)), "moved two in a wave");
        RunUntil(session, () => session.WaveIndex == 2);
        True(!session.CanMoveProps, "moved in the third wave");
        RunUntil(session, () => session.WaveIndex == 3);
        True(session.CanMoveProps, "not in the last wave");
        session.SkipPropMove();
        True(!session.CanMoveProps && !session.MoveProp(1, new Cell(9, 7)), "moved after skipping");

        session.SkipPhase();
        True(!session.CanMoveProps, "moved after the phase");
        Equal("3,7", string.Join(",", Program.LoadGame().run.propMoveWaves), "waves of the game");
    }

    public static void PropsMoveOnlyToFreeLandAroundThem()
    {
        GameData data = Small();
        data.run.propMoveWaves = new[] { 1 };
        data.phases[0].props = new[] { new PropData { id = "tree", cell = new Cell(0, 0) }, new PropData { id = "tree", cell = new Cell(1, 0) } };
        data.phases[0].water = new[] { new Area { x = 0, y = 1, width = 3, height = 1 } };
        var session = new GameSession(data, 1);
        Equal(0, session.PlacesForProp(0).Count, "water, another prop and the edge");
        Equal("(2, 0)", string.Join(" ", session.PlacesForProp(1)), "beside it");
        True(session.CanMoveProps, "one has room");
        session.PlaceTroop(data.Troop("melee"), new Cell(2, 0));
        True(!session.CanMoveProps, "nobody has room");
    }

    public static void DevelopmentShortcuts()
    {
        GameData data = Small(enemies: 5, waves: 3);
        var session = new GameSession(data, 1);
        session.AddMoney(10000);
        Equal(10200, session.Money, "money");
        session.PlaceTroop(data.Troop("melee"), new Cell(0, 0));
        RunUntil(session, () => session.Enemies.Count > 0);

        session.SkipToBossWave();
        Equal(2, session.WaveIndex, "last wave");
        Equal(0, session.Enemies.Count, "enemies left");
        Equal(1, session.Troops.Count, "troops stay");
        RunUntil(session, () => session.Enemies.Any(e => e.Data.id == "boss"));

        int money = session.Money;
        session.SkipPhase();
        Equal(SessionState.PhaseCleared, session.State, "first phase");
        Equal(money, session.Money, "skipping pays nothing");
        session.SkipToBossWave();
        Equal(SessionState.PhaseCleared, session.State, "no jump between phases");
        session.StartNextPhase();
        session.SkipPhase();
        Equal(SessionState.Won, session.State, "last phase");
        session.SkipPhase();
        Equal(SessionState.Won, session.State, "after the end");
    }

    /// <summary>A run that has just gone on after winning. Boss every 2 waves until the fourth, and then in every one.</summary>
    private static GameSession StartEndless(GameData data, Progress progress = null, bool isPractice = false)
    {
        data.endless = new EndlessData
        {
            phase = data.phases[0],
            firstWave = new WaveData { points = 3, spawnInterval = 1, health = 1, boost = 1, variantPower = 1, reward = 40 },
            morePoints = 2, healthGrowth = 2, intervalGrowth = 0.5f, jumpEvery = 1000, jumpPoints = 1, jumpInterval = 1,
            bossEvery = 2, lateBossFrom = 4, lateBossEvery = 1, bossHealth = 3, escapeFactor = 1,
            naps = new NapData { maxShare = 0.75f, maxCats = 2, minMoments = 2, maxMoments = 2, wavesPerMoment = 10, minGap = 3, maxGap = 8, minRest = 60, maxRest = 120 }
        };
        var session = new GameSession(data, 1, progress, isPractice);
        while (session.State != SessionState.Won)
        {
            session.SkipPhase();
            if (session.State == SessionState.PhaseCleared)
                session.StartNextPhase();
        }
        session.StartEndless();
        return session;
    }

    public static void GoingOnReturnsTheTroopsAndKeepsTheEscaped()
    {
        GameData data = WithoutBoss(Small(phases: 1, waves: 1, enemies: 3));
        StartEndless(data);
        var session = new GameSession(data, 1);
        try
        {
            session.StartEndless();
        }
        catch (InvalidOperationException)
        {
            RunUntil(session, () => session.State == SessionState.Won);
            session.AddMoney(1000 - session.Money);
            Equal(3, session.Escaped, "escaped");
            session.StartEndless();
            True(session.IsEndless && session.State == SessionState.Waiting && session.WaveIndex == 0, "it does not start");
            Equal(3, session.Escaped, "escaped, after going on");
            session.PlaceTroop(data.Troop("melee"), new Cell(0, 0));
            session.ChangeMap();
            Equal(1000, session.Money, "money");
            session.SkipPhase();
            Equal(SessionState.Waiting, session.State, "it has no end");
            return;
        }
        throw new Exception("it goes on without winning");
    }

    public static void GoingOnAfterWinningReturnsWhatWasSpent()
    {
        GameData data = Small(phases: 1);
        StartEndless(data);
        var session = new GameSession(data, 1);
        int money = session.Money;
        session.PlaceTroop(data.Troop("melee"), new Cell(0, 0));
        session.SkipPhase();
        session.StartEndless();
        Equal(money, session.Money, "money");
        Equal(0, session.Troops.Count, "troops");
    }

    public static void EndlessWavesGrowWithoutLimit()
    {
        GameData data = Small();
        StartEndless(data);
        List<Spawn> Wave(int index) => WaveGenerator.CreateEndless(data, index, new SeededRandom(1, index), new SeededRandom(2, index));
        for (int i = 0; i < 6; i++)
        {
            Equal(3 + 2 * i, Wave(i).Count(s => !s.IsBoss), "enemies of wave " + (i + 1));
            Near(5 * (float)Math.Pow(2, i), Wave(i)[0].Health, 0.01f, "health in wave " + (i + 1));
        }
        Near(0.25f, Wave(2)[1].Delay, 0.001f, "time between enemies");
        Equal("2 4 5 6 7", string.Join(" ", Enumerable.Range(0, 7).Where(i => Wave(i).Any(s => s.IsBoss)).Select(i => i + 1)), "waves with a boss");
        Near(5 * 2 * 3, Wave(1).Last().Health, 0.01f, "health of the boss");
        Equal(2003, Wave(1000).Count(s => !s.IsBoss), "enemies of a very late wave");
    }

    public static void TheEndlessModeJumpsEveryFewWaves()
    {
        GameData data = Small();
        StartEndless(data);
        EndlessData endless = data.endless;
        endless.intervalGrowth = 1;
        endless.jumpEvery = 5;
        endless.jumpPoints = 2;
        endless.jumpInterval = 0.5f;
        Equal("3 5 7 9 11 26 30 34 38 42 92", string.Join(" ", Enumerable.Range(0, 11).Select(i => endless.WaveAt(i).points)), "points of each wave");
        Equal("1 1 1 1 1 0.5 0.5 0.5 0.5 0.5 0.25",
            string.Join(" ", Enumerable.Range(0, 11).Select(i => endless.WaveAt(i).spawnInterval.ToString(System.Globalization.CultureInfo.InvariantCulture))), "time between enemies");
    }

    public static void AnyBossOfTheRunComesInTheEndlessMode()
    {
        GameData data = Small(phases: 2);
        data.enemies = data.enemies.Append(new EnemyData { id = "other", health = 5, speed = 1, reward = 10, escapeCount = 1 }).ToArray();
        data.phases[1].bosses = new[] { "boss", "other" };
        StartEndless(data);
        var seen = Enumerable.Range(1, 50).Select(seed => WaveGenerator.CreateEndless(data, 1, new SeededRandom(seed), new SeededRandom(seed)).Last().Enemy.id);
        Equal("boss other", string.Join(" ", seen.Distinct().OrderBy(id => id)), "bosses");
    }

    public static void TheEndlessModeGivesNoExperienceAndEndsLikeTheRest()
    {
        GameData data = Small(health: 1000);
        var progress = new Progress();
        GameSession session = StartEndless(data, progress);
        int attacks = 0;
        session.TroopAttacked += t => attacks++;
        session.PlaceTroop(data.Troop("thrower"), new Cell(5, 6));
        RunUntil(session, () => attacks > 5);
        Equal(0, progress.ExperienceOf("thrower"), "experience");
        RunUntil(session, () => session.IsOver);
        Equal(SessionState.Lost, session.State, "end");
        True(session.BossEscaped, "not because of the boss");
        Equal(1, session.WaveIndex, "wave of the first boss");
    }

    public static void EndlessWavesPayAndGoOn()
    {
        GameData data = WithoutBoss(Small());
        GameSession session = StartEndless(data);
        int money = session.Money;
        RunUntil(session, () => session.WaveIndex == 4, 2000);
        Equal(money + 4 * 40, session.Money, "money");
        Equal(3 + 5 + 7 + 9, session.Escaped, "escaped");
        Equal(4, session.NextBossWave, "next wave with a boss");
        RunUntil(session, () => session.State == SessionState.Fighting);
        session.SkipToBossWave();
        Equal(5, session.WaveIndex, "the button of development");
    }

    public static void EachEscapeCountsMoreInTheEndlessMode()
    {
        GameData data = WithoutBoss(Small(phases: 1, waves: 1, enemies: 2));
        StartEndless(data);
        data.endless.escapeFactor = 5;
        var session = new GameSession(data, 1);
        RunUntil(session, () => session.State == SessionState.Won);
        Equal(2, session.Escaped, "in the phases");
        session.StartEndless();
        RunUntil(session, () => session.WaveIndex == 1);
        Equal(2 + 3 * 5, session.Escaped, "in the endless mode");
        RunUntil(session, () => session.IsOver, 2000);
        Equal(100, session.Escaped, "at the end, without going over the limit");
        True(!session.BossEscaped, "it was the boss");
    }

    public static void CatsFallAsleepInRowsWithLongRests()
    {
        NapData data = Program.LoadGame().endless.naps;
        List<(float time, int cats)> Naps(int seed, int wave)
        {
            var naps = new Naps(data, new SeededRandom(seed));
            var seen = new List<(float, int)>();
            for (int i = 0; i < 3600 * 60; i++)
            {
                int cats = naps.Advance(GameSession.Step, wave);
                if (cats > 0)
                    seen.Add((i * GameSession.Step, cats));
            }
            return seen;
        }
        var early = Naps(1, 0);
        Equal(string.Join(" ", early), string.Join(" ", Naps(1, 0)), "the same seed");
        True(string.Join(" ", early) != string.Join(" ", Naps(2, 0)), "another seed gives the same");
        Equal("1 2", string.Join(" ", early.Select(n => n.cats).Distinct().OrderBy(n => n)), "cats at the same moment");
        True(early[0].time >= data.minRest - 0.1f, "too soon");
        int rests = 0;
        for (int i = 1; i < early.Count; i++)
        {
            float gap = early[i].time - early[i - 1].time;
            bool isRest = gap >= data.minRest - 0.1f && gap <= data.maxRest + 0.1f;
            True(isRest || gap >= data.minGap - 0.1f && gap <= data.maxGap + 0.1f, "gap of " + gap);
            rests += isRest ? 1 : 0;
        }
        True(rests > 20 && early.Count > 2 * rests, "rests: " + rests + " of " + early.Count);
        True(Naps(1, 40).Count > 1.5f * early.Count, "they do not grow");
    }

    public static void NoMoreThanTheirShareOfCatsSleepAtOnce()
    {
        GameData data = WithoutBoss(Small(maxEscaped: 1000000));
        GameSession session = StartEndless(data);
        session.AddMoney(10000);
        for (int x = 0; x < 9; x++)
            session.PlaceTroop(data.Troop("melee"), new Cell(x, 0));
        int most = 0;
        // Nobody wakes them up.
        data.endless.intervalGrowth = 1;
        for (int i = 0; i < 1500; i++)
        {
            session.Advance(1);
            most = Math.Max(most, session.Troops.Count(t => t.IsDistracted));
        }
        Equal(6, most, "asleep, of 9");
    }

    public static void ShippedEndlessModeFollowsTheDesign()
    {
        GameData data = Program.LoadGame();
        EndlessData endless = data.endless;
        Equal("10 20 30 40 50 55 60 65 70", string.Join(" ", Enumerable.Range(1, 70).Where(w => endless.HasBoss(w - 1))), "waves with a boss");
        Near(0.75f, endless.naps.maxShare, 0.001f, "share of cats asleep");
        Equal(5, endless.escapeFactor, "what each escape counts");
        Equal(5, endless.jumpEvery, "waves between jumps");
        True(endless.jumpPoints >= 1.3f, "the jump of enemies is hardly noticed");
        for (int i = 1; i < 150; i++)
        {
            WaveData wave = endless.WaveAt(i), before = endless.WaveAt(i - 1);
            True(wave.points > before.points && wave.health > before.health && wave.spawnInterval > 0f, "wave " + (i + 1) + " is not harder");
        }
        // Raise "generation" when they change, as with the rest of the run.
        string run = Describe(MapGenerator.Create(data.run, endless.phase, 5)) + string.Concat(
            Enumerable.Range(0, 60).Select(w => Describe(WaveGenerator.CreateEndless(data, w, new SeededRandom(1, 4, w + 1), new SeededRandom(1, 4, w + 1, 0)))));
        ulong hash = 14695981039346656037;
        foreach (char c in run)
            hash = unchecked((hash ^ c) * 1099511628211);
        Equal("13 da2ee204a3c43eca", data.run.generation + " " + hash.ToString("x"), "generation and its endless mode");
    }

    public static void InterfaceMatchesTheData()
    {
        GameData data = Program.LoadGame();
        int dots = Program.ListInScene("waveDots").Length;
        True(data.phases.All(p => p.waves.Length == dots), "each wave needs its dot: there are " + dots);
        Equal(UpgradeData.MaxTier, Program.ListInScene("levelSteps").Length, "steps of the troop panel");
        Equal("", string.Join(" ", data.troops.Select(t => "id: " + t.id).Except(Program.ListInScene("cardColors"))), "cats without colour");
        Equal("", string.Join(" ", data.Bosses().Select(b => "id: " + b.id).Except(Program.ListInScene("cardColors"))), "bosses without colour");
        Equal("", string.Join(" ", Program.UnusedSprites("Interface")), "sprites that nothing uses");
    }

    public static void TheSaveOfTheOldFolderIsBroughtOnce()
    {
        string root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string old = Path.Combine(root, "DefaultCompany", "KingOfTheStreet");
        string now = Path.Combine(root, "TSoler Developer", "King of the Street");
        try
        {
            Directory.CreateDirectory(now);
            True(!OldSave.Bring(now, "a.json", "a.json.bak"), "there was nothing to bring");

            Directory.CreateDirectory(old);
            File.WriteAllText(Path.Combine(old, "a.json"), "old");
            File.WriteAllText(Path.Combine(old, "a.json.bak"), "older");
            True(OldSave.Bring(now, "a.json", "a.json.bak"), "the old save is brought");
            Equal("old older", File.ReadAllText(Path.Combine(now, "a.json")) + " " + File.ReadAllText(Path.Combine(now, "a.json.bak")), "what was brought");
            Equal("old", File.ReadAllText(Path.Combine(old, "a.json")), "the old save stays where it was");

            File.WriteAllText(Path.Combine(now, "a.json"), "new");
            True(!OldSave.Bring(now, "a.json", "a.json.bak"), "a newer save is never replaced");
            Equal("new", File.ReadAllText(Path.Combine(now, "a.json")), "the newer save");

            File.Delete(Path.Combine(now, "a.json"));
            True(!OldSave.Bring(now, "a.json", "a.json.bak"), "a backup of now is worth more than an old save");
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    public static void TheCreditsCarryTheLicenceOfEveryFont()
    {
        string credits = File.ReadAllText(Path.Combine(Program.Assets, "..", "StreamingAssets", "Credits.txt"));
        True(credits.Contains("SIL OPEN FONT LICENSE Version 1.1"), "the text of the licence");
        foreach (string licence in Directory.GetFiles(Path.Combine(Program.Assets, "Fonts"), "*-OFL.txt"))
            True(credits.Contains(File.ReadLines(licence).First().Trim()), "copyright of " + Path.GetFileName(licence));
    }

    public static void DevelopmentButtonsAreYellow() =>
        Equal("", string.Join(" ", Program.DevelopmentButtonsWithout("Yellow button")), "development buttons that look like the final ones");

    public static void AnUpgradeFollowsTheOneBeforeInItsBranch()
    {
        GameData data = Program.LoadGame();
        TroopData cat = data.Troop("basic_cat");
        UpgradeData Of(string id) => cat.upgrades.First(u => u.Id == id);
        var progress = new Progress();
        True(progress.FollowsUnlocked(cat, Of("1")), "the first one");
        True(!progress.FollowsUnlocked(cat, Of("2")), "the second one, at the start");
        progress.Add(cat.id, 10000000);
        foreach (string id in new[] { "1", "2", "3a" })
            True(progress.Unlock(cat, Of(id)), id);
        True(progress.FollowsUnlocked(cat, Of("4a")), "same branch");
        True(progress.FollowsUnlocked(cat, Of("3b")), "start of another branch");
        True(!progress.FollowsUnlocked(cat, Of("4b")), "another branch");
    }

    public static void TheFirstLanguageIsTheOneOfTheDevice()
    {
        string[] game = { "en", "es", "zh-CN", "ja" };
        foreach ((string device, string expected) in new[]
        {
            ("es-ES,es,en", "es"), ("es-MX", "es"), ("ES_es", "es"), ("ca,en", "es"), ("gl-ES", "es"), ("eu", "es"),
            ("zh-CN", "zh-CN"), ("zh-Hant-TW", "zh-CN"), ("ja-JP,en", "ja"), ("en-GB,es", "en"),
            // The first one that the game speaks, and English if there is none.
            ("fr-FR,es-ES,en", "es"), ("de-DE", "en"), ("est", "en"), ("", "en"), (null, "en"), (",, ", "en"),
        })
            Equal(expected, DeviceLanguage.Choose(device, game), $"first language for {device}");
    }

    public static void EveryLanguageHasEveryText()
    {
        GameData data = Program.LoadGame();
        var spanish = new TextTable(Program.Load<TextFile>("Resources/Texts/es.json"));
        var english = new TextTable(Program.Load<TextFile>("Resources/Texts/en.json"));
        TextTable[] languages = Languages.Select(l => new TextTable(Program.Load<TextFile>($"Resources/Texts/{l}.json"))).ToArray();
        foreach (TextTable language in languages)
            Equal("", string.Join(" ", spanish.Keys.Except(language.Keys).Concat(language.Keys.Except(spanish.Keys))), "the languages have different texts");
        var needed = new HashSet<string>(Program.TextKeysInCode()
            .Concat(Program.TextKeysInScene())
            .Concat(data.phases.Append(data.endless.phase).Append(data.tutorial.phase).Select(p => p.nameKey))
            .Concat(data.troops.Select(t => t.nameKey))
            .Concat(data.skins.Select(s => s.nameKey))
            .Concat(data.enemies.Select(e => e.nameKey))
            .Concat(data.Bosses().Select(b => b.detailKey))
            .Concat(data.CommonEnemies().Select(e => e.detailKey).Where(k => !string.IsNullOrEmpty(k)))
            .Concat(data.variants.Select(v => v.nameKey))
            .Concat(data.troops.Select(t => t.detailKey))
            .Concat(data.troops.SelectMany(t => t.upgrades).Select(u => u.textKey).Where(k => k != ""))
            .Concat(data.abilities.SelectMany(a => new[] { a.nameKey, a.textKey })));
        Equal("", string.Join(" ", needed.Except(spanish.Keys)), "texts without translation");
        // The ones for a touch screen take the place of another, whose code has the same start.
        Equal("", string.Join(" ", spanish.Keys.Except(needed).Where(k => !k.EndsWith(TouchEnd) || !needed.Contains(k.Substring(0, k.Length - TouchEnd.Length)))), "texts that nothing uses");
        foreach (TroopData troop in data.troops)
            foreach (UpgradeData upgrade in troop.upgrades)
            {
                // The abilities describe themselves.
                Equal(upgrade.changes.Any(c => c.stat == "ability") && upgrade.changes.All(c => !string.IsNullOrEmpty(c.text)), upgrade.textKey == "", $"description of {upgrade.Id} of {troop.id}");
                // It fails if a text asks for more values than the upgrade changes.
                foreach (TextTable language in languages)
                    language.Get(upgrade.textKey, upgrade.changes.Select(c => (object)c.value).ToArray());
            }
        True(spanish.Get("mejora.velocidad", 0.35f).Contains("0,35") && english.Get("mejora.velocidad", 0.35f).Contains("0.35"), "decimals");
        Equal("missing.key", spanish.Get("missing.key"), "fallback");
    }

    /// <summary>The same as in Texts.cs.</summary>
    private const string TouchEnd = "_tactil";

    /// <summary>Nobody can click, or press the right button, with a finger.</summary>
    public static void NoTextForATouchScreenSpeaksOfTheMouse()
    {
        True(File.ReadAllText(Path.Combine(Program.Assets, "Game", "Texts.cs")).Contains($"TouchEnd = \"{TouchEnd}\""), "the end of the codes in Texts.cs");
        foreach (string language in Languages)
        {
            var table = new TextTable(Program.Load<TextFile>($"Resources/Texts/{language}.json"));
            foreach (string key in table.Keys)
            {
                string shown = table.Get(table.Has(key + TouchEnd) ? key + TouchEnd : key);
                True(!Regex.IsMatch(shown, @"\bclick|\bclic\b|右键|右クリック|クリック", RegexOptions.IgnoreCase), key + " in " + language);
            }
        }
    }

    // ---- The progress as a text

    public static void TheCodeOfTheProgressGivesItBack()
    {
        foreach (string file in new[] { "a", "aaaaaaaaaaaaaaaaaaaaaaaaaaaa", "ñ 猫 🐈", new string('x', 1000), "{\"version\":9,\"troops\":[]}" })
        {
            True(SaveCode.TryRead(SaveCode.Write(file), out string back), file);
            Equal(file, back, "what comes back");
        }
        var random = new Random(3);
        for (int i = 0; i < 200; i++)
        {
            string file = string.Concat(Enumerable.Range(0, random.Next(1, 600)).Select(_ => "ab{}:1"[random.Next(6)]));
            True(SaveCode.TryRead(SaveCode.Write(file), out string back) && back == file, "random file " + i);
        }
    }

    public static void TheCodeOfTheProgressBearsWhatAppsAdd()
    {
        string code = SaveCode.Write("{\"version\":9}");
        string broken = "\uFEFF " + code.Substring(0, 12) + "\r\n" + code.Substring(12) + "\u200B \n";
        True(SaveCode.TryRead(broken, out string back) && back == "{\"version\":9}", "with spaces, line breaks and marks");
    }

    public static void ABrokenCodeOfTheProgressIsNotRead()
    {
        string code = SaveCode.Write("{\"version\":9,\"wins\":3,\"record\":12,\"cats\":[\"kite_cat\",\"surf_cat\"]}");
        foreach (string text in new[] { null, "", "BHTKPM61", SaveCode.Start, SaveCode.Start + "????", SaveCode.Start + "AAAAAAAA", code.Substring(5) })
            True(!SaveCode.TryRead(text, out _), "not a code: " + text);
        for (int i = SaveCode.Start.Length; i < code.Length; i++)
        {
            True(!SaveCode.TryRead(code.Substring(0, i), out _), "cut at " + i);
            // The last letters may have bits that do not count.
            if (i < code.Length - 4)
                True(!SaveCode.TryRead(code.Substring(0, i) + (code[i] == 'A' ? 'B' : 'A') + code.Substring(i + 1), out _), "changed at " + i);
        }
    }

    /// <summary>One who has everything, with a different number for each thing.</summary>
    private static ProgressFile FullProgress(GameData data, Func<int> next)
    {
        var progress = new Progress();
        foreach (TroopData troop in data.troops)
        {
            progress.Add(troop.id, 100000000);
            foreach (UpgradeData upgrade in troop.upgrades.OrderBy(u => u.tier))
                progress.Unlock(troop, upgrade);
        }
        while (progress.FindNext(data) != null) { }
        string[] bosses = data.phases.SelectMany(p => p.bosses).ToArray();
        foreach (EnemyData enemy in data.enemies)
            if (bosses.Contains(enemy.id))
                progress.MeetBoss(enemy.id);
            else
                progress.MeetEnemy(enemy.id);
        foreach (string scene in StoryScenes())
            progress.SeeScene(scene);
        progress.SeeTutorial();
        foreach (SkinData skin in data.skins)
        {
            progress.AddSkin(skin.id);
            progress.Wear(skin.troop, skin, data);
        }
        ProgressFile file = progress.ToFile();
        file.tampered = false;
        file.ranking = (int)RankingChoice.WithName;
        file.best = new RunResult { waves = next(), points = next(), money = next() };
        Tally[] Of(IEnumerable<string> ids) => ids.Select(id => new Tally { id = id, count = next() }).Where(t => t.count > 0).ToArray();
        file.wins = next();
        file.record = next();
        file.entries = data.phases.Select(p => new PhaseEntries { phase = p.id, count = next() }).Where(e => e.count > 0).ToArray();
        file.statistics = new StatisticsFile
        {
            runs = next(), farthestPhase = data.endless.phase.id, farthestWave = next(), phases = Of(data.phases.Select(p => p.id).Append(data.endless.phase.id)),
            placed = Of(data.troops.Select(t => t.id)),
            upgrades = Of(data.troops.SelectMany(t => t.upgrades.Select(u => t.id + "." + u.Id))),
            weakened = Of(data.enemies.SelectMany(e => data.variants.Select(v => e.id + "." + v.id).Append(e.id)))
        };
        return file;
    }

    private static string[] StoryScenes() => Program.LoadStory().scenes.Select(s => s.id).ToArray();

    /// <summary>Everything that a progress has, whatever the order. What is zero counts as missing.</summary>
    private static string Told(ProgressFile file)
    {
        string All(IEnumerable<string> lines) => string.Join(",", lines.OrderBy(l => l, StringComparer.Ordinal));
        string Counts(Tally[] tallies) => All(tallies.Where(t => t.count != 0).Select(t => t.id + "=" + t.count));
        StatisticsFile s = file.statistics;
        return string.Join("\n", file.version, file.wins, file.record, file.tutorial, file.tampered, file.ranking, file.best.waves, file.best.points, file.best.money, All(file.cats), All(file.bosses), All(file.enemies), All(file.scenes), All(file.skins), All(file.worn),
            All(file.entries.Where(e => e.count != 0).Select(e => e.phase + "=" + e.count)),
            All(file.troops.Where(t => t.experience != 0 || t.upgrades.Length > 0).Select(t => t.id + "=" + t.experience + ":" + All(t.upgrades))),
            s.runs, s.farthestPhase ?? "", s.farthestWave, Counts(s.phases), Counts(s.placed), Counts(s.upgrades), Counts(s.weakened));
    }

    public static void TheShortCodeLosesNothing()
    {
        GameData data = Program.LoadGame();
        void Check(ProgressFile file, string what)
        {
            string code = SaveCode.WriteShort(file);
            True(code != null && Regex.IsMatch(code, "^[0-9A-Za-z]+$"), what + ": letters and numbers");
            True(SaveCode.TryReadShort(" " + code + "\n", out ProgressFile back, out bool isLater) && !isLater, what + ": it is read");
            Equal(Told(file), Told(back), what);
            Progress.FromFile(back, data);
        }
        Check(new Progress().ToFile(), "nobody has played");
        int count = 1000;
        Check(FullProgress(data, () => count += 37), "everything");
        Check(FullProgress(data, () => int.MaxValue), "the most of everything");
        True(SaveCode.WriteShort(new Progress().ToFile()).Length < 20, "nobody has played: short");
        True(SaveCode.WriteShort(FullProgress(data, () => 1000)).Length < 600, "everything: short");
        var random = new Random(5);
        for (int i = 0; i < 300; i++)
        {
            // Not even what never happens in the game may be lost.
            ProgressFile file = FullProgress(data, () => random.Next(3) == 0 ? 0 : random.Next(1 << random.Next(1, 31)));
            T[] Some<T>(T[] all) => all.Where(_ => random.Next(2) == 0).ToArray();
            file.cats = Some(file.cats);
            file.bosses = Some(file.bosses);
            file.enemies = Some(file.enemies);
            file.scenes = Some(file.scenes);
            file.troops = Some(file.troops);
            file.skins = Some(file.skins);
            file.worn = Some(file.skins);
            file.tutorial = random.Next(2) == 0;
            file.tampered = random.Next(2) == 0;
            file.ranking = random.Next(4);
            foreach (TroopProgress troop in file.troops)
            {
                troop.upgrades = Some(troop.upgrades);
                troop.experience = random.Next(1 << random.Next(1, 31));
            }
            Check(file, "random progress " + i);
        }
    }

    public static void ABrokenShortCodeIsNotRead()
    {
        int count = 0;
        string code = SaveCode.WriteShort(FullProgress(Program.LoadGame(), () => count += 3));
        foreach (string text in new[] { null, "", SaveCode.ShortStart, "K20", "K2zzzz", "BHTKPM61", code.Substring(1), code + "0", code.Replace(code[9], '-') })
            True(!SaveCode.TryReadShort(text, out _, out _), "not a code: " + text);
        for (int i = SaveCode.ShortStart.Length; i < code.Length; i++)
        {
            True(!SaveCode.TryReadShort(code.Substring(0, i), out _, out _), "cut at " + i);
            True(!SaveCode.TryReadShort(code.Substring(0, i) + (code[i] == 'A' ? 'B' : 'A') + code.Substring(i + 1), out _, out _), "changed at " + i);
        }
    }

    /// <summary>What the short one does not know has to go in the long one, instead of being lost.</summary>
    public static void TheShortCodeDoesNotTakeWhatItDoesNotKnow()
    {
        ProgressFile file = FullProgress(Program.LoadGame(), () => 1);
        True(SaveCode.WriteShort(file) != null, "it knows all that there is now: if not, ShortSave needs another edition");
        file.cats = file.cats.Append("ghost_cat").ToArray();
        True(SaveCode.WriteShort(file) == null, "an unknown cat");
        file = FullProgress(Program.LoadGame(), () => 1);
        file.statistics.farthestPhase = "moon";
        True(SaveCode.WriteShort(file) == null, "an unknown phase");
        file = FullProgress(Program.LoadGame(), () => 1);
        file.version++;
        True(SaveCode.WriteShort(file) == null, "a later version");
    }

    /// <summary>The players keep them: a new version must still read these, which are of the 1.1.</summary>
    public static void TheCodesAlreadyCopiedAreStillRead()
    {
        True(SaveCode.TryReadShort("K22iL0ChfqXMERlBR4OSHKbyEJ8Hxck4V0g2KZmb0rU4B5UyTe5KO6jtNzABCmyj9OvaTNjgw5kJV0dnCfnFZcYh56sY3nc8D7KLXPKCFuR0S2ENYYfTfpebxBWMEHN7KTxcaYWUAHREaU5UaOqxAahw9YnhRTOscx0aYnGDMAP8nHgyXQPf5chIXuIe0Accvb9a4QxVp6aHRuGNR9YEVrDSj62rU2TMPpQRmFqEhdegQGGWIxNbes5zuffUOVBHkfPpxEUlgnOek8HHdZfFFagy17YZcrUmPWXlOFiAVEolHhXjuPBanGIdaD6CAaz01nihDpbQl5vDVBJHGkPVlZkSPNOQXAjQZ23u261ZdzhfyFcifeoSNQ2YxQuYo4XZ6feTEfOD9DU3KLMKS6iso0GOZoZ3LwZGATphA4je8iPHyj5WtMIyf0lb5ysL9fPoTPNZzMHtrrBnB", out ProgressFile back, out _), "the short one");
        Equal("10 110 6 16 10 6", string.Join(" ", back.troops.Length, back.troops.Sum(t => t.upgrades.Length), back.cats.Length, back.bosses.Length, back.enemies.Length, back.scenes.Length), "how much there is");
        Equal("3 6 21 night 24", $"{back.wins} {back.record} {back.statistics.runs} {back.statistics.farthestPhase} {back.statistics.farthestWave}", "the numbers");
        Tally[] counts = back.statistics.phases.Concat(back.statistics.placed).Concat(back.statistics.upgrades).Concat(back.statistics.weakened).ToArray();
        Equal("229 84501", $"{counts.Length} {counts.Sum(t => t.count)}", "the counts");
        Equal(69, back.statistics.placed.Single(t => t.id == "ufo_cat").count, "placed");
        True(SaveCode.TryRead("KING1-2BFmCzl7InZlcnNpb24iOjksIndpbnMiOjMsInJlY29yZCI6MTIsImNhdHMiOlsia2l0ZV9jYXQiLCJzdXJmgQsAAV19", out string text) && text == "{\"version\":9,\"wins\":3,\"record\":12,\"cats\":[\"kite_cat\",\"surf_cat\"]}", "the long one");
    }

    // ---- Touch screen

    public static void WhatIsDraggedShowsAboveTheFingerAndStillReachesTheBottom()
    {
        Equal(0f, TouchRules.Lift(0f, 100f), "at the bottom");
        Equal(300f, TouchRules.Lift(200f, 100f), "from twice the lift on, all of it");
        Equal(900f, TouchRules.Lift(800f, 100f), "higher");
        Equal(50f, TouchRules.Lift(50f, 0f), "without lift");
        for (int i = 1; i <= 400; i++)
            True(TouchRules.Lift(i, 100f) > TouchRules.Lift(i - 1, 100f), "it never goes back, at " + i);
    }

    public static void ACrowdedMapSharesOutThePoses()
    {
        Equal(1, TouchRules.FramesPerPose(0, 60), "none");
        Equal(1, TouchRules.FramesPerPose(60, 60), "as many as fit");
        Equal(2, TouchRules.FramesPerPose(61, 60), "one more");
        Equal(4, TouchRules.FramesPerPose(220, 60), "the most of the endless mode");
        Equal(1, TouchRules.FramesPerPose(220, 0), "without limit");
    }

    /// <summary>What the scene has to give to the code of the web version. A missing one would stop the game as it opens.</summary>
    public static void TheSceneHasWhatTheWebVersionNeeds()
    {
        string scene = File.ReadAllText(Path.Combine(Program.Assets, "Scenes", "Main.unity"));
        foreach (string field in new[] { "quitButton", "turnNotice", "touchLayout" })
        {
            string id = Regex.Match(scene, $@"\n  {field}: \{{fileID: (\d+)\}}").Groups[1].Value;
            True(id != "" && Regex.IsMatch(scene, $@"--- !u!\d+ &{id}\b"), field);
        }
        string[] ids = Regex.Matches(scene, @"\n--- !u!\d+ &(-?\d+)").Select(m => m.Groups[1].Value).ToArray();
        Equal(ids.Length, ids.Distinct().Count(), "ids of the scene");
        True(File.ReadAllText(Path.Combine(Program.Assets, "Prefabs", "Interface", "Dialog.prefab")).Contains("\n  panel: {fileID: 994977859952194733}"), "the panel of the dialogs");
        // The save of the players is under this name.
        True(File.ReadAllText(Path.Combine(Program.Assets, "Game", "Browser.cs")).Contains("Folder = \"king-of-the-street/\""), "where the browser keeps the progress");
    }

    /// <summary>The same as in Texts.cs, which needs Unity.</summary>
    private static readonly string[] Languages = { "en", "es", "zh-CN", "ja" };

    public static void TheGameHasThoseLanguagesAndStartsInEnglish()
    {
        string code = File.ReadAllText(Path.Combine(Program.Assets, "Game", "Texts.cs"));
        True(code.Contains("Languages = { \"" + string.Join("\", \"", Languages) + "\" }"), "languages of Texts.cs");
        Equal(string.Join(" ", Languages.OrderBy(l => l, StringComparer.Ordinal)),
            string.Join(" ", Directory.GetFiles(Path.Combine(Program.Assets, "Resources", "Texts"), "*.json").Select(Path.GetFileNameWithoutExtension).OrderBy(l => l, StringComparer.Ordinal)), "files of texts");
    }

    public static void TranslationsKeepTheValuesOfEachText()
    {
        Dictionary<string, string> Values(string language) => Program.Load<TextFile>($"Resources/Texts/{language}.json").entries
            .ToDictionary(e => e.key, e => string.Join(" ", Regex.Matches(e.value, @"\{[^}]*\}").Select(m => m.Value.Replace(" ", "")).Distinct().OrderBy(v => v, StringComparer.Ordinal)));
        Dictionary<string, string> spanish = Values("es");
        foreach (string language in Languages)
            foreach (KeyValuePair<string, string> text in Values(language))
                Equal(spanish[text.Key], text.Value, text.Key + " in " + language);
    }

    /// <summary>A character that a font does not have would show as an empty box.</summary>
    public static void TheFontsHaveEveryCharacterOfTheTexts()
    {
        foreach (string language in Languages)
        {
            TextFile file = Program.Load<TextFile>($"Resources/Texts/{language}.json");
            var used = file.entries.SelectMany(e => e.value).Where(c => c != '\n').Concat("0123456789.,%+-").Distinct().ToArray();
            foreach (string font in new[]
            {
                string.IsNullOrEmpty(file.titleFont) ? "Fonts/LilitaOne-Regular.ttf" : $"Resources/Fonts/{file.titleFont}.ttf",
                string.IsNullOrEmpty(file.bodyFont) ? "Fonts/Nunito-ExtraBold.ttf" : $"Resources/Fonts/{file.bodyFont}.ttf",
            })
            {
                HashSet<int> has = Program.CharactersOf(font);
                Equal("", string.Concat(used.Where(c => !has.Contains(c))), $"characters of {language} missing in {font}");
            }
        }
    }

    public static void EveryLabelFollowsTheFontOfTheLanguage() =>
        Equal("", string.Join(" ", Program.LabelsWithoutLanguageFont()), "labels without LanguageFont, or with the title box wrong");

    // ---- The progress in the server

    public static void TheNameOfAPlayerIsReadWithItsTag()
    {
        foreach ((string text, string name, string tag) in new[]
            { ("Tomasin#4YN", "Tomasin", "4YN"), (" tomasín # 4yn\n", "tomasín", "4YN"), ("猫猫＃il0", "猫猫", "110"), ("a#b c#OOO", "a#b c", "000"), ("King of the Street\r\nTomasín#4YN\n", "Tomasín", "4YN") })
        {
            True(PlayerName.TryRead(text, out string readName, out string readTag), text);
            Equal(name + " " + tag, readName + " " + readTag, text);
        }
        foreach (string text in new[] { null, "", "#4YN", "Tomasin", "Tomasin#4Y", "Tomasin#4YNN", "K2abc", "KING1-abc" })
            True(!PlayerName.TryRead(text, out _, out _), "not a player: " + text);
        Equal("Tomasín#4YN", PlayerName.Format("Tomasín", "4YN"), "as the player sees it");
    }

    public static void TheProgressTravelsBetweenDevices() => CloudTests.Run(new CloudTests.FakeServer().Send);

    public static void ASaveThatComesBackIsTheSame()
    {
        // Otherwise a device would believe that it has changed right after it takes what the server has.
        GameData data = Program.LoadGame();
        int count = 1000;
        string text = CloudTests.TextOf(Progress.FromFile(FullProgress(data, () => count += 37), data));
        Equal(text, CloudTests.TextOf(Progress.FromFile(CloudTests.FileOf(text), data)), "everything");
    }

    public static void EveryObjectHasOneParent() =>
        Equal("", string.Join(" ", Program.ObjectsWithWrongParent()), "objects in the list of a parent that is not theirs");

    public static void TheSceneHasTheBoxOfThePlayer()
    {
        string scene = File.ReadAllText(Path.Combine(Program.Assets, "Scenes", "Main.unity"));
        foreach (string field in new[] { "account", "box", "title", "player" })
        {
            string id = Regex.Match(scene, $@"\n  {field}: \{{fileID: (\d+)\}}").Groups[1].Value;
            True(id != "" && Regex.IsMatch(scene, $@"--- !u!\d+ &{id}\b"), field);
        }
        string address = Regex.Match(File.ReadAllText(Path.Combine(Program.Assets, "Resources", "Data", "server.json")), "\"address\": \"(.*)\"").Groups[1].Value;
        True(address == "" || address.StartsWith("https://") && !address.EndsWith("/"), "the address of the server");
    }

    // ---- The tabs under the map

    public static void OnlyOneTabUnderTheMapIsOpen()
    {
        var tabs = new BottomTabs();
        Equal(BottomTab.Shop, tabs.Open, "at the start");
        True(!tabs.Press(BottomTab.Abilities) && tabs.Open == BottomTab.Shop, "without abilities their tab does nothing");

        True(!tabs.Refresh(true) && tabs.Open == BottomTab.Shop, "the first ability only brings its tab");
        True(tabs.Press(BottomTab.Abilities) && tabs.Open == BottomTab.Abilities, "the abilities take the place of the shop");
        True(!tabs.Press(BottomTab.Abilities) && tabs.Open == BottomTab.None, "the same tab closes them");
        True(tabs.Press(BottomTab.Abilities) && tabs.Press(BottomTab.Shop) && tabs.Open == BottomTab.Shop, "the shop takes the place of the abilities");
        True(!tabs.Press(BottomTab.Shop) && tabs.Open == BottomTab.None, "the same tab closes the shop");

        True(!tabs.Refresh(false) && tabs.Open == BottomTab.None, "a closed tab stays closed without abilities");
        tabs.Refresh(true);
        tabs.Press(BottomTab.Abilities);
        True(tabs.Refresh(false) && tabs.Open == BottomTab.Shop && !tabs.HasAbilities, "the shop comes back once the last one is gone");
    }

    public static void TheTabOfTheAbilitiesHasWhatItNeeds()
    {
        string scene = File.ReadAllText(Path.Combine(Program.Assets, "Scenes", "Main.unity"));
        string card = File.ReadAllText(Path.Combine(Program.Assets, "Prefabs", "Interface", "Ability card.prefab"));
        void Has(string file, params string[] fields)
        {
            foreach (string field in fields)
            {
                string id = Regex.Match(file, $@"\n  {field}: \{{fileID: (\d+)\}}").Groups[1].Value;
                True(id != "" && Regex.IsMatch(file, $@"--- !u!\d+ &{id}\b"), field);
            }
        }
        Has(scene, "abilities", "abilitiesTab");
        Has(card, "button", "background", "portrait", "charge", "chargePortrait", "icon", "cat", "selection", "title", "state");
        True(scene.Contains("m_MethodName: ToggleAbilities"), "what its tab does");

        string cardId = Regex.Match(scene, @"\n  abilityCardPrefab: \{fileID: (\d+), guid: (\w+)").Groups[1].Value;
        True(cardId != "" && card.Contains("&" + cardId + "\n"), "the card of the scene");

        // A missing one would stop the game as soon as its cat reaches the last upgrade.
        string icons = Regex.Match(scene, @"\n  abilityIcons:\n((?:  - id: .*\n    sprite: .*\n)+)").Groups[1].Value;
        foreach (AbilityData ability in Program.LoadGame().abilities)
        {
            string guid = Regex.Match(icons, $@"- id: {ability.id}\n    sprite: \{{fileID: 21300000, guid: (\w+)").Groups[1].Value;
            string meta = Path.Combine(Program.Assets, "Resources", "Sprites", "Interface", "Abilities", ability.id + ".png.meta");
            True(guid != "" && File.ReadAllText(meta).Contains("guid: " + guid), "icon of " + ability.id);
        }
    }

    // ---- Bosses

    /// <summary>The last wave of the only phase brings this boss after one mouse, and nobody weakens it.</summary>
    private static GameData WithBoss(EnemyData boss, int waves = 1)
    {
        GameData data = Small(enemies: 1, health: 100000, waves: waves, phases: 1);
        boss.id = "boss";
        boss.health = 100000;
        boss.speed = 0.8f;
        boss.reward = 10;
        boss.escapeCount = 1;
        data.enemies[1] = boss;
        return data;
    }

    private static EnemyData Poodle() => new EnemyData { dashes = 2, dashSpeed = 6, dashTime = 0.5f, dashFree = 5 };
    private static EnemyData Mop(float chance) => new EnemyData { shoveChance = chance };
    private static EnemyData ToyCar() => new EnemyData { sleepShare = 0.5f, sleepCats = 2 };

    /// <summary>No mouse comes before the boss.</summary>
    private static GameData Alone(GameData data)
    {
        data.phases[0].waves[0].points = 0;
        return data;
    }

    private static Enemy WaitForBoss(GameSession session)
    {
        RunUntil(session, () => session.Enemies.Any(e => e.IsBoss));
        return session.Enemies.First(e => e.IsBoss);
    }

    public static void ThePoodleRunsOnceInEachHalfAndNeverAtTheEnd()
    {
        // The road is 21 cells long, and the food is on the cell 20.
        var places = new HashSet<string>();
        for (int seed = 1; seed <= 40; seed++)
        {
            string Dashes()
            {
                var session = new GameSession(WithBoss(Poodle()), seed);
                Enemy boss = WaitForBoss(session);
                var starts = new List<float>();
                float last = boss.Distance, covered = 0;
                bool ran = false;
                while (!session.IsOver)
                {
                    session.Advance(GameSession.Step);
                    if (boss.IsDashing && !ran)
                        starts.Add(boss.Distance);
                    if (ran)
                    {
                        covered += boss.Distance - last;
                        True(boss.Distance <= 15.1f, "it runs near the food, at " + boss.Distance);
                    }
                    ran = boss.IsDashing;
                    last = boss.Distance;
                }
                Equal(2, starts.Count, "runs");
                True(starts[0] >= 1 && starts[0] < 10 && starts[1] >= 10, "one in each half: " + string.Join(" ", starts));
                Near(2 * 2.4f, covered, 0.2f, "cells covered");
                return string.Join(" ", starts);
            }
            string first = Dashes();
            Equal(first, Dashes(), "the same seed");
            places.Add(first);
        }
        True(places.Count > 35, "the seed does not change the places");
    }

    public static void SlownessAlsoSlowsTheRunOfThePoodle()
    {
        GameData data = WithBoss(Poodle());
        var session = new GameSession(data, 1);
        Enemy boss = WaitForBoss(session);
        boss.Slow(0.5f, 1000, 0, 0);
        RunUntil(session, () => boss.IsDashing);
        float from = boss.Distance;
        RunUntil(session, () => !boss.IsDashing);
        Near(1.2f, boss.Distance - from, 0.1f, "cells covered");
    }

    public static void TheMopMovesCatsOnceToTheNearestCellBesideTheRoad()
    {
        GameData data = With(WithBoss(Mop(1)), Kite());
        var session = new GameSession(data, 1);
        session.AddMoney(1000);
        Troop near = session.PlaceTroop(data.Troop("melee"), new Cell(8, 4)), far = session.PlaceTroop(data.Troop("melee"), new Cell(8, 3));
        Troop next = session.PlaceTroop(data.Troop("melee"), new Cell(9, 4)), kite = session.PlaceTroop(data.Troop("kite"), new Cell(14, 6));
        Point center = kite.Center;
        var moves = new List<string>();
        session.TroopShoved += (t, from) => moves.Add($"({from.X}, {from.Y}) {t.Cell}");
        session.DistractOne();
        Troop asleep = session.Troops.Single(t => t.IsDistracted);
        RunUntil(session, () => session.IsOver);
        Equal(new Cell(8, 3), far.Cell, "one that does not touch the road");
        Equal(3, moves.Count, "moves: " + string.Join("; ", moves));
        Equal("(8, 4) (7, 4)", moves[0], "the nearest free cell");
        True(session.Troops.All(t => t == far || Math.Abs(t.Cell.y - 5) == 1), "away from the road");
        Equal(session.Troops.Count, session.Troops.Select(t => t.Cell).Distinct().Count(), "two in the same cell");
        Near(kite.Cell.x - 14, kite.Center.X - center.X, 0.01f, "the way of the kite moves with its base");
        True(asleep.IsDistracted, "being moved woke it up");
        True(near.Cell.x == 7 && next.Cell.x != 9, "cells");
    }

    public static void TheMopMovesOneOfEachFourCats()
    {
        int moved = 0, cats = 0;
        for (int seed = 1; seed <= 60; seed++)
        {
            GameData data = WithBoss(Mop(0.25f));
            var session = new GameSession(data, seed);
            session.AddMoney(10000);
            for (int x = 1; x < 19; x += 2)
                session.PlaceTroop(data.Troop("melee"), new Cell(x, 4));
            cats += session.Troops.Count;
            session.TroopShoved += (t, from) => moved++;
            RunUntil(session, () => session.IsOver);
        }
        Near(0.25f, (float)moved / cats, 0.05f, "share of the cats");
    }

    public static void TheMopLeavesACatWithoutRoomAndKeepsItsAbility()
    {
        GameData data = WithBoss(Mop(1));
        // One cell of water beside the road, and another one far away.
        data.phases[0].water = new[] { new Area { x = 4, y = 4, width = 1, height = 1 }, new Area { x = 4, y = 1, width = 1, height = 1 } };
        var session = new GameSession(data, 1);
        Troop alone = session.PlaceTroop(data.Troop("float"), new Cell(4, 4)), cat = session.PlaceTroop(data.Troop("melee"), new Cell(8, 4));
        Enemy boss = WaitForBoss(session);
        cat.AbilityWait = 1000;
        RunUntil(session, () => session.IsOver);
        Equal(new Cell(4, 4), alone.Cell, "the water cat");
        True(!cat.Cell.Equals(new Cell(8, 4)), "the other one stays");
        True(cat.AbilityWait > 900 && cat.AbilityWait < 1000, "the wait of its ability");
    }

    public static void TheToyCarPutsHalfOfTheCatsToSleepLittleByLittle()
    {
        foreach (int cats in new[] { 1, 2, 5, 8, 11 })
            foreach (bool wakes in new[] { false, true })
                for (int seed = 1; seed <= 10; seed++)
                {
                    GameData data = WithBoss(ToyCar());
                    var session = new GameSession(data, seed);
                    session.AddMoney(10000);
                    for (int x = 0; x < cats; x++)
                        session.PlaceTroop(data.Troop("melee"), new Cell(x, 0));
                    Enemy boss = WaitForBoss(session);
                    var slept = new List<Troop>();
                    var moments = new List<float>();
                    int now = 0;
                    session.TroopDistracted += t =>
                    {
                        slept.Add(t);
                        now++;
                        True(!t.IsAsleep && t.DistractedBy == boss.Data, "the car puts it to sleep");
                    };
                    while (!session.IsOver)
                    {
                        now = 0;
                        session.Advance(GameSession.Step);
                        True(now <= 2, "too many at once");
                        if (now > 0)
                            moments.Add(boss.Distance);
                        if (wakes)
                            foreach (Troop troop in session.Troops.Where(t => t.IsDistracted).ToArray())
                                True(session.MoveTroop(troop, new Cell(troop.Cell.x, troop.Cell.y + 1)) && troop.DistractedBy == null, "it does not go back to work");
                    }
                    Equal(cats / 2, slept.Count, "asleep, of " + cats);
                    Equal(slept.Count, slept.Distinct().Count(), "twice the same");
                    True(cats < 8 || moments.Last() - moments[0] > 3, "all of them at the same place");
                }
    }

    public static void TheToyCarCountsTheCatsThatWereAlreadyAsleep()
    {
        GameData data = WithBoss(ToyCar());
        var session = new GameSession(data, 1);
        session.AddMoney(10000);
        for (int x = 0; x < 6; x++)
            session.PlaceTroop(data.Troop("melee"), new Cell(x, 0));
        session.DistractOne();
        session.DistractOne();
        RunUntil(session, () => session.IsOver);
        Equal(3, session.Troops.Count(t => t.IsDistracted), "asleep or distracted, of 6");
        Equal(2, session.Troops.Count(t => t.IsAsleep), "asleep, of 6");
    }

    public static void ACatSleepsOnceInEachWaveOfAPhase()
    {
        GameData data = WithBoss(ToyCar(), waves: 2);
        data.phases[0].distraction = new DistractionData { minWaves = 1, maxWaves = 1, firstWave = 2, minMoment = 0, maxMoment = 0, maxCats = 2 };
        int both = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var session = new GameSession(data, seed);
            session.AddMoney(1000);
            for (int x = 0; x < 2; x++)
                session.PlaceTroop(data.Troop("melee"), new Cell(x, 0));
            // One of an earlier wave does not count.
            session.DistractOne();
            var slept = new List<(Troop troop, int wave)>();
            session.TroopDistracted += t => slept.Add((t, session.WaveIndex));
            while (!session.IsOver)
            {
                session.Advance(GameSession.Step);
                foreach (Troop troop in session.Troops.Where(t => t.IsDistracted).ToArray())
                    session.MoveTroop(troop, new Cell(troop.Cell.x, troop.Cell.y == 0 ? 1 : 0));
            }
            True(slept.All(s => s.wave == 1), "wave");
            Equal(slept.Count, slept.Distinct().Count(), "the same cat twice in a wave, with the seed " + seed);
            both += slept.Count == 2 ? 1 : 0;
        }
        True(both > 0, "nobody could have slept twice");
    }

    public static void InTheEndlessModeACatRestsAMinuteAwake()
    {
        GameData data = WithoutBoss(Small(maxEscaped: 1000000));
        GameSession session = StartEndless(data);
        data.endless.naps.catRest = 60;
        data.endless.intervalGrowth = 1;
        // Without the wait, the same cat would sleep every few seconds.
        data.endless.naps.minRest = data.endless.naps.maxRest = 5;
        session.AddMoney(1000);
        Troop[] cats = Enumerable.Range(0, 2).Select(x => session.PlaceTroop(data.Troop("melee"), new Cell(x, 0))).ToArray();
        float time = 0;
        var awake = cats.ToDictionary(c => c, _ => -1000f);
        var gaps = new List<float>();
        session.TroopDistracted += t => gaps.Add(time - awake[t]);
        for (; time < 1200; time += GameSession.Step)
        {
            session.Advance(GameSession.Step);
            foreach (Troop troop in cats.Where(t => t.IsDistracted))
            {
                True(session.MoveTroop(troop, new Cell(troop.Cell.x, troop.Cell.y == 0 ? 1 : 0)), "it does not wake up");
                awake[troop] = time;
            }
        }
        True(gaps.Count > 10, "they hardly sleep: " + gaps.Count);
        True(gaps.Min() >= 59.9f, "asleep again after " + gaps.Min() + " s");
        True(gaps.Where(g => g < 1000).Min() < 90, "they wait too long");
    }

    public static void BossesAreVariantsOnlyInTheEndlessMode()
    {
        GameData data = Program.LoadGame();
        for (int seed = 1; seed <= 200; seed++)
            foreach (PhaseData phase in data.phases)
            {
                Spawn boss = WaveGenerator.Create(data, phase, 9, new SeededRandom(seed), new SeededRandom(seed, 1)).Last();
                True(boss.IsBoss && boss.Variant == null, "a variant in " + phase.id);
            }
        Equal("0.20 0.30 0.40 0.50 0.60 0.60 0.60", string.Join(" ", new[] { 9, 19, 29, 39, 49, 54, 59 }
            .Select(w => FormattableString.Invariant($"{data.endless.BossVariantChanceAt(w):0.00}"))), "chance of each boss");
        foreach (var (wave, chance) in new[] { (9, 0.2f), (49, 0.6f) })
        {
            const int runs = 2000;
            Spawn[] bosses = Enumerable.Range(1, runs)
                .Select(seed => WaveGenerator.CreateEndless(data, wave, new SeededRandom(1), new SeededRandom(seed)).Last()).ToArray();
            Near(chance, (float)bosses.Count(b => b.Variant != null) / runs, 0.04f, "variants in wave " + (wave + 1));
            Equal("fast tough", string.Join(" ", bosses.Where(b => b.Variant != null).Select(b => b.Variant.id).Distinct().OrderBy(v => v)), "variants");
            Near(0.5f, (float)bosses.Count(b => b.Variant?.id == "tough") / bosses.Count(b => b.Variant != null), 0.07f, "tough ones");
            foreach (var one in bosses.GroupBy(b => b.Enemy.id))
            {
                Near(1f / data.Bosses().Length, (float)one.Count() / runs, 0.05f, "how often comes " + one.Key);
                Spawn plain = one.First(b => b.Variant == null), tough = one.First(b => b.Variant?.id == "tough"), fast = one.First(b => b.Variant?.id == "fast");
                True(tough.Health > plain.Health && tough.Speed < plain.Speed && fast.Health < plain.Health && fast.Speed > plain.Speed, "values of " + one.Key);
            }
        }
    }

    public static void TheBossOfTheHouseComesFromTheSeedAndChangesNothingElse()
    {
        GameData data = Program.LoadGame(), before = Program.LoadGame();
        Equal("robot_vacuum poodle mop toy_car", string.Join(" ", data.phases[0].bosses), "bosses of the house");
        CheckBosses(data, before, 0);
    }

    public static void TheBossOfTheStreetComesFromTheSeedAndChangesNothingElse()
    {
        GameData data = Program.LoadGame(), before = Program.LoadGame();
        Equal("garbage_truck courier loud_car pedestrian", string.Join(" ", data.phases[1].bosses), "bosses of the street");
        True(!data.phases.Skip(1).SelectMany(p => p.bosses).Contains("robot_vacuum"), "the robot vacuum comes out of the house");
        CheckBosses(data, before, 1);
    }

    /// <param name="before">Another copy of the data, in which the robot vacuum is the only boss of the phase.</param>
    private static void CheckBosses(GameData data, GameData before, int phase)
    {
        before.phases[phase].bosses = new[] { "robot_vacuum" };
        var seen = new Dictionary<string, int>();
        for (int seed = 1; seed <= 400; seed++)
        {
            List<Spawn> Last(GameData from) => WaveGenerator.Create(from, from.phases[phase], 9, new SeededRandom(seed, phase, 10), new SeededRandom(seed, phase, 10, 0));
            List<Spawn> wave = Last(data);
            Equal(Describe(wave), Describe(Last(data)), "the same seed");
            Equal(Describe(Last(before).SkipLast(1)), Describe(wave.SkipLast(1)), "the rest of the wave");
            True(wave.Last().IsBoss, "no boss");
            string boss = wave.Last().Enemy.id;
            seen[boss] = seen.GetValueOrDefault(boss) + 1;
        }
        Equal(4, seen.Count, "different bosses");
        True(seen.Values.All(n => n > 70 && n < 130), "how often each one comes: " + string.Join(" ", seen));
        // The one that comes is the one of the seed, with or without cats.
        for (int seed = 1; seed <= 8; seed++)
        {
            var bosses = new HashSet<string>();
            foreach (bool withCat in new[] { false, true })
            {
                var session = new GameSession(data, seed);
                for (int i = 0; i < phase; i++)
                {
                    session.SkipPhase();
                    session.StartNextPhase();
                }
                if (withCat)
                    for (int x = 0; x < 20 && session.Troops.Count == 0; x++)
                        session.PlaceTroop(data.Troop("basic_cat"), new Cell(x, 0));
                session.SkipToBossWave();
                bosses.Add(WaitForBoss(session).Data.id);
            }
            Equal(WaveGenerator.Create(data, data.phases[phase], 9, new SeededRandom(1), new SeededRandom(seed, phase, 10, 0)).Last().Enemy.id, string.Join(" ", bosses), "boss");
        }
    }

    public static void TheBossOfTheParkComesFromTheSeedAndChangesNothingElse()
    {
        GameData data = Program.LoadGame(), before = Program.LoadGame();
        Equal("crow kid bulldog dog_catcher", string.Join(" ", data.phases[2].bosses), "bosses of the park");
        CheckBosses(data, before, 2);
    }

    private static EnemyData Crow() => new EnemyData { flights = 3, flightTime = 2, flightFree = 5 };
    private static EnemyData Kid(int most = 3) => new EnemyData { dashSpeed = 2.5f, greetings = most, greetFrom = 2, greetFree = 5, greetSkips = new[] { "melee", "bowling" } };
    private static EnemyData Bulldog() => new EnemyData { rageSpeed = 1.6f };
    private static EnemyData Catcher() => new EnemyData { catches = 3, catchTime = 4 };

    public static void TheCrowFliesOnceInEachThirdAndNeverAtTheEnd()
    {
        var places = new HashSet<string>();
        for (int seed = 1; seed <= 40; seed++)
        {
            string Flights()
            {
                var session = new GameSession(WithBoss(Crow()), seed);
                Enemy boss = WaitForBoss(session);
                var starts = new List<float>();
                float time = 0;
                bool was = false;
                while (!session.IsOver)
                {
                    session.Advance(GameSession.Step);
                    Equal(boss.IsFlying, boss.FliesHigh, "high");
                    if (boss.IsFlying && !was)
                        starts.Add(boss.Distance);
                    if (boss.IsFlying)
                    {
                        time += GameSession.Step;
                        True(boss.Distance <= 15.1f, "it flies near the food, at " + boss.Distance);
                    }
                    was = boss.IsFlying;
                }
                Equal(3, starts.Count, "flights");
                // The food is on the cell 20.
                for (int i = 0; i < 3; i++)
                    True(starts[i] >= 20 * i / 3f - 0.05f && starts[i] <= 20 * (i + 1) / 3f, "one in each third: " + string.Join(" ", starts));
                Near(6, time, 0.1f, "seconds");
                return string.Join(" ", starts);
            }
            string first = Flights();
            Equal(first, Flights(), "the same seed");
            places.Add(first);
        }
        True(places.Count > 35, "the seed does not change the places");
    }

    public static void OnlyWhatReachesHighHitsTheCrowInTheAir()
    {
        foreach (string id in new[] { "melee", "slower", "thrower", "bowling", "laser" })
        {
            GameData data = With(Alone(WithBoss(Crow())), Bowling(), Laser());
            data.enemies[1].flights = 1;
            data.enemies[1].flightTime = 5;
            TroopData type = data.Troop(id);
            type.reachesHigh = id == "thrower" || id == "laser";
            type.damage = 1;
            type.stainTargets = id == "slower" ? 4 : 0;
            (type.stainRadius, type.stainTime) = (0.5f, 6);
            type.range = 30;
            var session = new GameSession(data, 1);
            session.PlaceTroop(type, new Cell(18, 4));
            Enemy boss = WaitForBoss(session);
            RunUntil(session, () => boss.IsFlying);
            float health = boss.Health;
            // What was already in the air when it took off does not hit it either.
            float last = health;
            bool wasSlow = boss.IsSlowed, slowed = false;
            RunUntil(session, () =>
            {
                if (!boss.IsFlying)
                    return true;
                last = boss.Health;
                slowed |= boss.IsSlowed && !wasSlow;
                wasSlow = boss.IsSlowed;
                return false;
            });
            Equal(type.reachesHigh, last < health, id + " hits it in the air");
            True(!slowed, id + " slows it in the air");
            health = boss.Health;
            RunUntil(session, () => boss.Distance > 17.5f);
            True(boss.Health < health, id + " does not hit it on the ground");
        }
    }

    public static void WhatTheCrowAlreadyHasGoesOnInTheAir()
    {
        GameData data = Alone(WithBoss(Crow()));
        var session = new GameSession(data, 1);
        Enemy boss = WaitForBoss(session);
        boss.Burn(10, 1000, 0);
        boss.Slow(0.5f, 1000, 0, 0);
        RunUntil(session, () => boss.IsFlying);
        float health = boss.Health, distance = boss.Distance;
        session.Advance(1);
        Near(10, health - boss.Health, 0.5f, "burn");
        Near(0.4f, boss.Distance - distance, 0.02f, "speed");
    }

    public static void AbilitiesHitTheCrowInTheAirOnlyIfTheCatReachesHigh()
    {
        GameData game = Program.LoadGame();
        foreach (AbilityData real in game.abilities.Where(a => a.damage > 0 && a.aim != AbilityData.AimRoad || a.aim == AbilityData.AimEveryone))
            foreach (bool high in new[] { false, true })
            {
                GameData data = Alone(WithBoss(Crow()));
                data.abilities = new[] { real };
                data.troops = new[] { new TroopData { id = "cat", cost = 10, damage = 5, attackInterval = 1000, range = 0, target = "first", projectileSpeed = 30,
                    reachesHigh = high, ability = real.id, liftTime = 1, liftInterval = 5 } };
                var session = new GameSession(data, 1);
                Troop cat = session.PlaceTroop(data.Troop("cat"), new Cell(0, 0));
                Enemy boss = WaitForBoss(session);
                RunUntil(session, () => boss.IsFlying);
                float health = boss.Health;
                session.UseAbility(cat, boss.Position);
                session.Advance(1);
                Equal(high, boss.Health < health, real.id);
            }
    }

    public static void TheChildRunsToTheCatsAndTheyStepAside()
    {
        GameData data = With(Alone(WithBoss(Kid())), Kite());
        var session = new GameSession(data, 1);
        session.AddMoney(1000);
        Troop thrower = session.PlaceTroop(data.Troop("thrower"), new Cell(6, 4)), away = session.PlaceTroop(data.Troop("thrower"), new Cell(8, 3));
        Troop kite = session.PlaceTroop(data.Troop("kite"), new Cell(11, 6));
        Point center = kite.Center;
        session.DistractOne();
        Troop asleep = session.Troops.Single(t => t.IsDistracted);
        thrower.AbilityWait = 1000;
        Enemy boss = WaitForBoss(session);
        var moves = new List<(Troop troop, Point from, float at)>();
        session.TroopShoved += (t, from) => moves.Add((t, from, boss.Distance));
        // The road starts outside the grid, so the cell 6 is at 7.
        RunUntil(session, () => boss.IsGreeting);
        Near(5, boss.Distance, 0.05f, "where it starts to run");
        float from = boss.Distance;
        session.Advance(0.5f);
        Near(0.8f * 2.5f * 0.5f, boss.Distance - from, 0.05f, "how fast");
        boss.Slow(0.5f, 0.2f, 0, 0);
        from = boss.Distance;
        session.Advance(0.2f);
        Near(0.8f * 2.5f * 0.5f * 0.2f, boss.Distance - from, 0.03f, "how fast while something slows it");
        RunUntil(session, () => moves.Count == 1);
        Near(7, boss.Distance, 0.05f, "where it stops");
        True(!boss.IsGreeting, "it goes on running");
        Equal(new Cell(6, 3), thrower.Cell, "the side comes before the corners");
        RunUntil(session, () => session.IsOver);
        Equal(2, moves.Count, "cats that step aside");
        Equal(new Cell(8, 3), away.Cell, "one that does not touch the road");
        Equal(new Cell(11, 7), kite.Cell, "the base of one that flies");
        Near(center.Y + 1, kite.Center.Y, 0.01f, "its way moves with it");
        True(asleep.IsDistracted, "it woke up");
        True(thrower.AbilityWait > 900, "the wait of its ability");
    }

    public static void ACatStepsAsideToACornerOnlyWithoutASideAndNeverWithoutRoom()
    {
        foreach (bool full in new[] { false, true })
        {
            GameData data = Alone(WithBoss(Kid()));
            data.phases[0].props = new[] { new PropData { id = "tree", cell = new Cell(6, 3) }, new PropData { id = "tree", cell = new Cell(5, 3) } };
            data.phases[0].water = new[] { new Area { x = 7, y = 3, width = full ? 1 : 0, height = full ? 1 : 0 } };
            var session = new GameSession(data, 1);
            Troop cat = session.PlaceTroop(data.Troop("thrower"), new Cell(6, 4));
            Enemy boss = WaitForBoss(session);
            bool ran = false;
            RunUntil(session, () =>
            {
                ran |= boss.IsGreeting;
                return session.IsOver;
            });
            Equal(!full, ran, "it runs");
            Equal(full ? new Cell(6, 4) : new Cell(7, 3), cat.Cell, "its cell");
        }
    }

    public static void TheChildGreetsThreeCatsAtMostAndNobodyNearTheFood()
    {
        GameData data = Alone(WithBoss(Kid()));
        var session = new GameSession(data, 1);
        session.AddMoney(10000);
        for (int x = 1; x < 20; x += 3)
            session.PlaceTroop(data.Troop("thrower"), new Cell(x, 4));
        var moved = new List<Troop>();
        session.TroopShoved += (t, from) => moved.Add(t);
        RunUntil(session, () => session.IsOver);
        Equal("3 3", moved.Count + " " + moved.Distinct().Count(), "cats");

        // The food is at 20, so nobody beyond 15, which is the cell 14.
        foreach (int x in new[] { 14, 15 })
        {
            session = new GameSession(Alone(WithBoss(Kid())), 1);
            Troop cat = session.PlaceTroop(data.Troop("thrower"), new Cell(x, 4));
            RunUntil(session, () => session.IsOver);
            Equal(x == 14, cat.Cell.y != 4, "the one in the cell " + x + " steps aside");
        }
    }

    public static void TheChildStopsRunningIfTheCatIsNotThereAnyMore()
    {
        GameData data = Alone(WithBoss(Kid()));
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("thrower"), new Cell(8, 4));
        Enemy boss = WaitForBoss(session);
        RunUntil(session, () => boss.IsGreeting);
        True(session.Sell(cat), "it cannot be sold");
        session.Advance(2 * GameSession.Step);
        True(!boss.IsGreeting && boss.CurrentSpeed == boss.Speed, "it runs to nobody");
    }

    /// <summary>In the real game, with cats of every kind.</summary>
    public static void OnTheRealMapsTheChildOnlyMovesTheCatsItShould()
    {
        GameData data = Program.LoadWithNewCats();
        data.phases[2].distraction = null;
        data.Enemy("kid").health = 1e9f;
        data.Enemy("kid").greetings = 100;
        var moved = new HashSet<string>();
        for (int seed = 1; seed <= 60; seed++)
        {
            GameSession session = AtTheParkBoss(data, seed, "kid");
            session.TroopShoved += (troop, from) =>
            {
                moved.Add(troop.Type.id);
                Cell cell = troop.Cell;
                True(cell.x >= 0 && cell.x < 20 && cell.y >= 0 && cell.y < 12, "outside the grid");
                True(!session.Map.Water.Contains(cell) && !session.Route.Contains(cell) && !session.Map.Props.Any(p => p.cell.Equals(cell)), "on something else");
                True(session.Route.Beside(cell) == null, "beside the road again");
                True(Math.Max(Math.Abs(cell.x - from.X), Math.Abs(cell.y - from.Y)) == 1, "too far");
                Equal(session.Troops.Count, session.Troops.Select(t => t.Cell).Distinct().Count(), "two in the same cell");
            };
            RunUntil(session, () => session.IsOver);
        }
        Equal("kite_cat laser_cat music_cat sick_cat stone_cat ufo_cat", string.Join(" ", moved.OrderBy(m => m)), "types that it moves");
    }

    private static GameSession AtTheParkBoss(GameData data, int seed, string boss)
    {
        data.run.maxEscaped = int.MaxValue;
        var session = new GameSession(data, seed) { OnlyBoss = boss };
        for (int i = 0; i < 2; i++)
        {
            session.SkipPhase();
            session.StartNextPhase();
        }
        session.AddMoney(1000000);
        var random = new Random(seed);
        for (int i = 0; i < 150; i++)
            session.PlaceTroop(data.troops[i % data.troops.Length], new Cell(random.Next(20), random.Next(12)));
        session.SkipToBossWave();
        return session;
    }

    public static void TheBulldogRunsFasterTheLessHealthItHas()
    {
        GameData data = Alone(WithBoss(Bulldog()));
        var session = new GameSession(data, 1);
        Enemy boss = WaitForBoss(session);
        foreach ((float left, float speed) in new[] { (1f, 0.8f), (0.75f, 1f), (0.5f, 1.2f), (0.25f, 1.4f), (0.001f, 1.6f) })
        {
            boss.Health = boss.MaxHealth * left;
            float from = boss.Distance;
            session.Advance(1);
            Near(speed, boss.Distance - from, 0.02f, "speed with " + left);
        }
        boss.Slow(0.5f, 10, 0, 0);
        float before = boss.Distance;
        session.Advance(1);
        Near(0.8f, boss.Distance - before, 0.02f, "while something slows it");
    }

    public static void TheCatcherTakesACatForAWhileAndItGoesBack()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            GameData data = With(Alone(WithBoss(Catcher())), Kite());
            data.phases[0].water = new[] { new Area { x = 0, y = 6, width = 20, height = 1 } };
            data.abilities = new[] { new AbilityData { id = "all", aim = AbilityData.AimEveryone, cooldown = 1 } };
            data.Troop("thrower").ability = "all";
            var session = new GameSession(data, seed);
            session.AddMoney(10000);
            for (int x = 0; x < 20; x++)
            {
                session.PlaceTroop(data.Troop(x % 5 == 4 ? "kite" : "thrower"), new Cell(x, 4));
                session.PlaceTroop(data.Troop("float"), new Cell(x, 6));
            }
            Troop sleeper = session.Troops.First(t => t.Type.id == "thrower" && t.Cell.x == 6);
            sleeper.Distract(0);
            Enemy boss = WaitForBoss(session);
            var cells = session.Troops.ToDictionary(t => t, t => t.Cell);
            var caught = new List<(Troop cat, float at)>();
            float time = 0, taken = 0;
            session.TroopCaught += (b, t) =>
            {
                True(session.Troops.Count(c => c.IsCaught) == 1 && b.Caught == t && boss == b, "one at a time");
                True(t.Type.id == "thrower" && t != sleeper, "it takes a " + t.Type.id);
                Near(b.Position.X, t.Cell.x, 0.51f, "beside it");
                caught.Add((t, b.Distance));
                taken = time;
            };
            session.TroopFreed += (b, t) =>
            {
                Equal(cells[t], t.Cell, "its cell");
                True(!t.IsCaught && b.Caught == null, "still caught");
                Near(4, time - taken, 0.05f, "seconds");
            };
            session.TroopAttacked += t => True(!t.IsCaught, "it attacks from the net");
            for (; !session.IsOver; time += GameSession.Step)
            {
                session.Advance(GameSession.Step);
                Troop inside = session.Troops.FirstOrDefault(t => t.IsCaught);
                if (inside == null)
                    continue;
                inside.AbilityWait = 0;
                True(!session.Sell(inside) && !session.CanChange(inside) && !session.CanUseAbility(inside) && !session.CanMove(inside), "the player can use it");
                True(!session.CanPlace(data.Troop("melee"), inside.Cell), "its cell is free");
            }
            Equal("3 3", caught.Count + " " + caught.Select(c => c.cat).Distinct().Count(), "cats");
            for (int i = 0; i < 3; i++)
                True(caught[i].at >= 20 * i / 3f - 0.05f && caught[i].at <= 20 * (i + 1) / 3f + 1.5f, "one in each third: " + string.Join(" ", caught.Select(c => c.at)));
            True(session.Troops.All(t => !t.IsCaught && t.Cell.Equals(cells[t])), "somebody is not back");
        }
    }

    public static void ACaughtCatNeitherHelpsNorUpgradesAndIsBackAtOnceWithoutTheCatcher()
    {
        foreach (string end in new[] { "weakened", "skip wave", "skip phase", "last wave" })
        {
            GameData data = With(Alone(WithBoss(Catcher())), Music());
            data.Troop("music").upgrades = new[] { new UpgradeData { tier = 1, branch = "", cost = 0, experience = 1, changes = new StatChange[0] } };
            var session = new GameSession(data, 1) { AllUnlocked = true };
            session.AddMoney(1000);
            // Only it is beside the road, and it is wherever the boss looks for a cat.
            for (int x = 0; x < 20; x++)
                session.PlaceTroop(data.Troop("music"), new Cell(x, 4));
            Troop other = session.PlaceTroop(data.Troop("melee"), new Cell(0, 0));
            Enemy boss = WaitForBoss(session);
            RunUntil(session, () => boss.Caught != null);
            Troop cat = boss.Caught;
            other.Cell = new Cell(cat.Cell.x, 3);
            Cell cell = cat.Cell;
            True(!session.Helps(cat, other), "it plays from the net");
            True(!session.Upgrade(cat, data.Troop("music").upgrades[0]), "it can be upgraded");
            if (end == "skip wave")
                session.SkipToBossWave();
            else if (end == "skip phase")
                session.SkipPhase();
            else
            {
                boss.Health = 0.1f;
                boss.Burn(10, 1, 0);
                session.Advance(GameSession.Step);
                Equal(SessionState.Won, session.State, "the wave and the phase end");
            }
            True(!cat.IsCaught && cat.Cell.Equals(cell) && session.Troops.Contains(cat), "not back after: " + end);
        }
    }

    public static void OnTheRealMapsEveryCaughtCatIsBackWhenTheWaveEnds()
    {
        GameData data = Program.LoadWithNewCats();
        int caught = 0;
        for (int seed = 1; seed <= 40; seed++)
        {
            GameSession session = AtTheParkBoss(data, seed, "dog_catcher");
            var cells = session.Troops.ToDictionary(t => t, t => t.Cell);
            session.TroopCaught += (boss, cat) =>
            {
                caught++;
                True(!cat.Type.onWater && !cat.Type.flies && !cat.IsDistracted && session.Route.Beside(cat.Cell) != null, "it takes a " + cat.Type.id);
            };
            session.StateChanged += state =>
            {
                if (state != SessionState.Fighting)
                    True(session.Troops.All(t => !t.IsCaught && (t.Cell.Equals(cells[t]))), "somebody is not back");
            };
            RunUntil(session, () => session.State == SessionState.PhaseCleared || session.IsOver);
        }
        True(caught > 20, "too few to tell: " + caught);
    }

    public static void TheBossOfTheCountrysideComesFromTheSeedAndChangesNothingElse()
    {
        GameData data = Program.LoadGame(), before = Program.LoadGame();
        Equal("wolf scarecrow tractor bear", string.Join(" ", data.phases[3].bosses), "bosses of the countryside");
        Equal(16, data.phases.SelectMany(p => p.bosses).Distinct().Count(), "different bosses in the run");
        CheckBosses(data, before, 3);
    }

    private static EnemyData Wolf() => new EnemyData { howls = 3, howlTime = 2, howlFree = 5, howlHaste = 0.3f, howlHasteTime = 4 };
    private static EnemyData Scarecrow() => new EnemyData { silenceRange = 2 };
    private static EnemyData Tractor() => new EnemyData { dustRadius = 1.5f, dustTime = 4, dustLoss = 1, dustLeast = 1, dustFar = 4 };
    private static EnemyData Bear() => new EnemyData { meals = 3, mealTime = 3, mealFree = 5, mealHealth = 0.05f, potDamage = 0.08f, potHaste = 0.15f };

    /// <summary>Checks that a boss stands still once in each third of the road, never near the food, and then goes on.</summary>
    private static void CheckStops(Func<EnemyData> create, Func<Enemy, bool> isStanding, float seconds)
    {
        var places = new HashSet<string>();
        for (int seed = 1; seed <= 40; seed++)
        {
            string Stops()
            {
                var session = new GameSession(Alone(WithBoss(create())), seed);
                Enemy boss = WaitForBoss(session);
                var starts = new List<float>();
                float time = 0, still = 0, last = boss.Distance;
                while (!session.IsOver)
                {
                    bool was = isStanding(boss);
                    session.Advance(GameSession.Step);
                    if (!was)
                    {
                        Near(0.8f * GameSession.Step, boss.Distance - last, 0.0001f, "it walks");
                        if (isStanding(boss))
                            starts.Add(boss.Distance);
                    }
                    else
                    {
                        Equal(last, boss.Distance, "it moves while it stands still");
                        still += GameSession.Step;
                    }
                    last = boss.Distance;
                    time += GameSession.Step;
                }
                Equal(3, starts.Count, "stops");
                for (int i = 0; i < 3; i++)
                    True(starts[i] >= 20 * i / 3f - 0.05f && starts[i] <= Math.Min(15.05f, 20 * (i + 1) / 3f + 0.05f), "one in each third: " + string.Join(" ", starts));
                Near(3 * seconds, still, 0.1f, "seconds");
                Near(20 / 0.8f + 3 * seconds, time, 0.3f, "the whole road");
                return string.Join(" ", starts);
            }
            string first = Stops();
            Equal(first, Stops(), "the same seed");
            places.Add(first);
        }
        True(places.Count > 35, "the seed does not change the places");
    }

    public static void TheWolfStandsStillToHowlOnceInEachThirdAndGoesOn() => CheckStops(Wolf, b => b.IsHowling, 2);

    public static void TheBearStandsStillToEatOnceInEachThirdAndGoesOn() => CheckStops(Bear, b => b.IsEating, 3);

    /// <summary>A wolf that howls, with mice before it.</summary>
    private static GameSession AtTheHowl(int mice, out Enemy wolf)
    {
        GameData data = WithBoss(Wolf());
        data.phases[0].waves[0].points = mice;
        var session = new GameSession(data, 1);
        Enemy boss = null;
        session.BossHowled += b => boss = b;
        RunUntil(session, () => boss != null);
        wolf = boss;
        return session;
    }

    public static void TheHowlHurriesEveryoneElseForAWhile()
    {
        GameSession session = AtTheHowl(3, out Enemy wolf);
        Enemy[] mice = session.Enemies.Where(e => !e.IsBoss).ToArray();
        Equal(3, mice.Length, "mice");
        float[] from = mice.Select(m => m.Distance).ToArray();
        session.Advance(1);
        for (int i = 0; i < mice.Length; i++)
            Near(1.3f * 1.3f, mice[i].Distance - from[i], 0.03f, "speed of a mouse");
        True(mice.All(m => m.IsHurried) && !wolf.IsHurried, "who hurries");
        // Something slows one of them down, and both things count.
        mice[0].Slow(0.5f, 10, 0, 0);
        float before = mice[0].Distance;
        session.Advance(1);
        Near(1.3f * 1.3f * 0.5f, mice[0].Distance - before, 0.03f, "speed of the one that is slow");
        session.Advance(1);
        True(!wolf.IsHowling && !wolf.IsHurried, "the wolf");
        Near(0.8f, wolf.CurrentSpeed, 0.001f, "it goes on at its speed");
        True(mice.All(m => m.IsHurried), "they stop too soon");
        session.Advance(1.05f);
        True(mice.All(m => !m.IsHurried), "they do not stop");
        Near(1.3f, mice[1].CurrentSpeed, 0.001f, "speed afterwards");
    }

    public static void WhoComesOutDuringTheHowlHurriesForWhatIsLeft()
    {
        GameData real = Program.LoadGame();
        real.run.maxEscaped = int.MaxValue;
        real.Enemy("wolf").health = 1e9f;
        // The boss comes out last, so the bags of a truck stand in for the ones that come out during the howl.
        real.Enemy("wolf").bagEvery = 1;
        (real.Enemy("wolf").bagEnemy, real.Enemy("wolf").minBag, real.Enemy("wolf").maxBag, real.Enemy("wolf").bagGap) = ("mouse", 2, 2, 1);
        var run = new GameSession(real, 1) { OnlyBoss = "wolf" };
        for (int i = 0; i < 3; i++)
        {
            run.SkipPhase();
            run.StartNextPhase();
        }
        run.SkipToBossWave();
        Enemy wolf = null;
        run.BossHowled += b => wolf = b;
        RunUntil(run, () => wolf != null);
        var known = new HashSet<Enemy>(run.Enemies);
        var late = new List<Enemy>();
        for (float t = GameSession.Step; t < 3.9f; t += GameSession.Step)
        {
            run.Advance(GameSession.Step);
            foreach (Enemy enemy in run.Enemies.Where(known.Add))
            {
                late.Add(enemy);
                True(enemy.IsHurried, "one that comes out after " + t);
            }
        }
        True(late.Count > 0, "nobody came out");
        run.Advance(0.2f);
        True(late.All(e => !e.IsHurried), "they hurry for longer than the rest");
    }

    public static void AHitMovesTheOnesThatStandStillButTheyGoOn()
    {
        foreach (EnemyData kind in new[] { Wolf(), Bear() })
        {
            GameData data = Alone(WithBoss(kind));
            TroopData type = data.Troop("melee");
            (type.push, type.pushInterval, type.range, type.attackInterval) = (0.3f, 1, 30, 0.5f);
            var session = new GameSession(data, 1);
            session.PlaceTroop(type, new Cell(0, 0));
            Enemy boss = WaitForBoss(session);
            RunUntil(session, () => boss.IsStanding);
            float from = boss.Distance;
            session.Advance(1.5f);
            True(boss.IsStanding, "it is interrupted");
            True(boss.Distance < from - 0.2f, "it is not pushed");
            session.Advance(1.6f);
            True(!boss.IsStanding, "it never ends");
        }
    }

    public static void NobodyNearTheScarecrowUsesItsAbilityAndTheCooldownStops()
    {
        GameData data = With(WithBoss(Scarecrow()), Music(), Kite());
        data.phases[0].waves[0].points = 0;
        data.abilities = new[] { new AbilityData { id = "all", aim = AbilityData.AimEveryone, cooldown = 100 } };
        foreach (TroopData type in data.troops)
            type.ability = "all";
        var session = new GameSession(data, 1);
        session.AddMoney(1000);
        Troop near = session.PlaceTroop(data.Troop("melee"), new Cell(8, 4)), far = session.PlaceTroop(data.Troop("melee"), new Cell(8, 8));
        // A musician does not protect it.
        session.PlaceTroop(data.Troop("music"), new Cell(9, 4));
        Troop kite = session.PlaceTroop(data.Troop("kite"), new Cell(4, 9));
        session.CenterTroop(kite, new Point(4, 7));
        Enemy boss = WaitForBoss(session);
        near.AbilityWait = far.AbilityWait = 50;
        int attacks = 0;
        session.TroopAttacked += t => attacks += t == near && session.IsSilenced(near) ? 1 : 0;
        float time = 0, silenced = 0;
        bool overIt = false;
        while (true)
        {
            float before = near.AbilityWait;
            bool wasNear = session.IsSilenced(near);
            session.Advance(GameSession.Step);
            if (session.IsOver)
                break;
            time += GameSession.Step;
            foreach (Troop troop in new[] { near, far, kite })
                Equal(boss.Position.DistanceTo(troop.Position) <= 2.5f, session.IsSilenced(troop), "silence on " + troop.Type.id);
            overIt |= !session.IsSilenced(kite) && boss.Position.DistanceTo(kite.Body) <= 2.5f;
            Near(wasNear ? 0f : GameSession.Step, before - near.AbilityWait, 0.0005f, "the wait");
            silenced += wasNear ? GameSession.Step : 0f;
            if (session.IsSilenced(near))
            {
                float wait = near.AbilityWait;
                near.AbilityWait = 0;
                True(!session.CanUseAbility(near) && !session.UseAbility(near), "it uses its ability");
                near.AbilityWait = wait;
            }
        }
        True(overIt, "the kite never flew near it, away from its base");
        True(silenced > 4, "too short: " + silenced);
        True(attacks > 5, "it does not attack");
        Near(50 - time, far.AbilityWait, 0.1f, "the wait of the one far away");
        Near(50 - time + silenced, near.AbilityWait, 0.1f, "the wait goes on where it was");
    }

    public static void AnAbilityThatIsAlreadyGoingEndsNearTheScarecrow()
    {
        GameData data = With(Alone(WithBoss(Scarecrow())), Kite());
        data.abilities = new[] { new AbilityData { id = "whirl", aim = AbilityData.AimSelf, cooldown = 30, haste = 2, duration = 8 } };
        data.Troop("kite").ability = "whirl";
        var session = new GameSession(data, 1);
        Troop kite = session.PlaceTroop(data.Troop("kite"), new Cell(6, 4));
        Enemy boss = WaitForBoss(session);
        RunUntil(session, () => boss.Distance > 4f);
        True(!session.IsSilenced(kite) && session.UseAbility(kite), "refused");
        float time = 0;
        bool silenced = false;
        RunUntil(session, () =>
        {
            time += GameSession.Step;
            silenced |= kite.IsHasty && session.IsSilenced(kite);
            return !kite.IsHasty;
        });
        True(silenced, "the scarecrow never got near");
        Near(8, time, 0.1f, "seconds of the ability");
    }

    public static void InTheDustTheCatsLoseACellOfRangeForAWhile()
    {
        GameData data = With(Alone(WithBoss(Tractor())), Music(), Kite(), Bowling());
        data.phases[0].water = new[] { new Area { x = 0, y = 6, width = 20, height = 1 } };
        data.troops = data.troops.Append(new TroopData { id = "sniper", cost = 10, damage = 1, attackInterval = 1, range = 100, target = "first" })
            .Append(new TroopData { id = "tiny", cost = 10, damage = 1, attackInterval = 1, range = 0.75f, target = "first" }).ToArray();
        var session = new GameSession(data, 1);
        session.AddMoney(1000);
        // The range that each one has, and the one that it has inside. The half cell is what every range adds.
        var cats = new List<(Troop troop, float usual, float inside)>
        {
            (session.PlaceTroop(data.Troop("thrower"), new Cell(8, 4)), 4.5f, 3.5f),
            (session.PlaceTroop(data.Troop("melee"), new Cell(9, 4)), 1.5f, 1.5f),
            (session.PlaceTroop(data.Troop("music"), new Cell(14, 4)), 2.5f, 1.5f),
            (session.PlaceTroop(data.Troop("kite"), new Cell(3, 4)), 1f, 1f),
            (session.PlaceTroop(data.Troop("float"), new Cell(5, 6)), 1.5f, 1.5f),
            (session.PlaceTroop(data.Troop("bowling"), new Cell(17, 4)), 5.5f, 4.5f),
            (session.PlaceTroop(data.Troop("sniper"), new Cell(18, 4)), 100.5f, 4.5f),
            (session.PlaceTroop(data.Troop("tiny"), new Cell(19, 4)), 1.25f, 1.25f),
            (session.PlaceTroop(data.Troop("thrower"), new Cell(8, 2)), 4.5f, 4.5f)
        };
        Enemy boss = WaitForBoss(session);
        var time = new float[cats.Count];
        while (!session.IsOver)
        {
            session.Advance(GameSession.Step);
            for (int i = 0; i < cats.Count; i++)
            {
                (Troop troop, float usual, float inside) = cats[i];
                Near(session.IsInDust(troop) ? inside : usual, session.RangeOf(troop), 0.001f, "range of " + troop.Type.id);
                time[i] += session.IsInDust(troop) ? GameSession.Step : 0f;
            }
        }
        Equal(0f, time[3], "seconds of the one that flies");
        Equal(0f, time[8], "seconds of the one far away");
        // It covers the 2.24 cells near the cat in 2.8 seconds, and the last cloud lasts four more.
        Near(2.24f / 0.8f + 4, time[0], 0.65f, "seconds in the dust");
        Equal(0, new GameSession(data, 1).Dust.Count, "dust in another run");
    }

    public static void TheDustAlsoCutsWhatTheCatsReach()
    {
        // The cat is two cells away from the road, so without one cell of range it hits nobody.
        GameData data = Alone(WithBoss(Tractor()));
        data.enemies[1].dustRadius = 2.1f;
        data.Troop("melee").range = 2;
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("melee"), new Cell(8, 3));
        WaitForBoss(session);
        int inside = 0, outside = 0;
        session.TroopAttacked += _ =>
        {
            if (session.IsInDust(cat))
                inside++;
            else
                outside++;
        };
        RunUntil(session, () => session.IsOver);
        Equal(0, inside, "attacks in the dust");
        True(outside > 0, "it never attacks");
    }

    public static void TheMusicReachesLessInTheDust()
    {
        GameData data = With(Alone(WithBoss(Tractor())), Music());
        data.Troop("music").rangeBonus = 1;
        var session = new GameSession(data, 1);
        session.AddMoney(1000);
        Troop musician = session.PlaceTroop(data.Troop("music"), new Cell(8, 4)), beside = session.PlaceTroop(data.Troop("thrower"), new Cell(9, 4));
        Troop two = session.PlaceTroop(data.Troop("thrower"), new Cell(8, 2));
        True(session.Helps(musician, beside) && session.Helps(musician, two), "before the dust");
        WaitForBoss(session);
        RunUntil(session, () => session.IsInDust(musician));
        True(session.Helps(musician, beside) && !session.Helps(musician, two), "in the dust");
        RunUntil(session, () => session.IsInDust(beside));
        // What the music adds and what the dust takes away.
        Near(4.5f, session.RangeOf(beside), 0.001f, "range of the one that it helps");
        RunUntil(session, () => !session.IsInDust(musician));
        True(session.Helps(musician, two), "after the dust");
    }

    public static void NoCatHasLessThanOneCellInTheDust()
    {
        GameData data = Program.LoadWithNewCats();
        data.run.maxEscaped = int.MaxValue;
        data.Enemy("tractor").health = 1e9f;
        int checkedCats = 0;
        for (int seed = 1; seed <= 15; seed++)
        {
            var session = new GameSession(data, seed) { OnlyBoss = "tractor", AllUnlocked = true };
            for (int i = 0; i < 3; i++)
            {
                session.SkipPhase();
                session.StartNextPhase();
            }
            session.AddMoney(10000000);
            var random = new Random(seed);
            for (int i = 0; i < 150; i++)
            {
                Troop troop = session.PlaceTroop(data.troops[i % data.troops.Length], new Cell(random.Next(20), random.Next(12)));
                string branch = "abc"[random.Next(3)].ToString();
                for (int tier = 1; troop != null && tier <= i % 6; tier++)
                    session.Upgrade(troop, troop.Type.upgrades.First(u => u.tier == tier && (string.IsNullOrEmpty(u.branch) || u.branch == branch)));
            }
            session.SkipToBossWave();
            WaitForBoss(session);
            for (int i = 0; i < 60; i++)
            {
                session.Advance(0.5f);
                foreach (Troop troop in session.Troops.Where(session.IsInDust))
                {
                    checkedCats++;
                    float range = session.RangeOf(troop) - data.run.rangeOffset;
                    True(!troop.Data.flies && range >= Math.Min(1, troop.Data.range) - 0.001f, troop.Type.id + " has " + range);
                    True(!session.ReachesWholeMap(troop.Data) || Math.Abs(range - 4) < 0.001f, "the one that reaches the whole map has " + range);
                }
            }
        }
        True(checkedCats > 500, "too few to tell: " + checkedCats);
    }

    public static void TheBearGetsHealthBackWhileItEatsButNeverMoreThanItHad()
    {
        foreach (float left in new[] { 0.5f, 0.98f, 1f })
        {
            var session = new GameSession(Alone(WithBoss(Bear())), 1);
            Enemy boss = WaitForBoss(session);
            boss.Health = boss.MaxHealth * left;
            RunUntil(session, () => boss.IsEating);
            float before = boss.Health;
            session.Advance(1.5f);
            Near(Math.Min(boss.MaxHealth, before + boss.MaxHealth * 0.025f), boss.Health, boss.MaxHealth * 0.001f, "half of a meal");
            RunUntil(session, () =>
            {
                True(boss.Health <= boss.MaxHealth, "more than it had");
                return !boss.IsEating;
            });
            float after = boss.Health;
            Near(Math.Min(boss.MaxHealth, before + boss.MaxHealth * 0.05f), after, boss.MaxHealth * 0.001f, "a whole meal");
            session.Advance(0.3f);
            Equal(after, boss.Health, "it goes on after the meal");
            True(!boss.HasLostPot, "it drops the pot by itself");
        }
    }

    public static void EnoughDamageInAMealMakesTheBearDropItsPotForGood()
    {
        foreach (string damage in new[] { "burn", "stain", "too little", "between meals" })
        {
            var session = new GameSession(Alone(WithBoss(Bear())), 1);
            Enemy boss = WaitForBoss(session);
            int dropped = 0;
            session.PotDropped += b => dropped += b == boss ? 1 : 0;
            if (damage == "between meals")
            {
                boss.Burn(boss.MaxHealth * 0.5f, 1, 0);
                session.Advance(1.1f);
                True(!boss.HasLostPot, "it drops it while it walks");
                continue;
            }
            RunUntil(session, () => boss.IsEating);
            float share = damage == "too little" ? 0.02f : 0.05f;
            if (damage == "stain")
                boss.Slow(0.5f, 3, boss.MaxHealth * share, 0);
            else
                boss.Burn(boss.MaxHealth * share, 3, 0);
            session.Advance(1.4f);
            True(boss.IsEating && !boss.HasLostPot, "too soon");
            if (damage == "too little")
            {
                // The next meal starts from zero.
                RunUntil(session, () => !boss.IsEating);
                RunUntil(session, () => boss.IsEating);
                boss.Burn(boss.MaxHealth * share, 3, 0);
                RunUntil(session, () => !boss.IsEating);
                Equal(0, dropped, "pots");
                continue;
            }
            session.Advance(0.4f);
            True(boss.HasLostPot && !boss.IsEating, "it goes on eating");
            session.Advance(2);
            float health = boss.Health, from = boss.Distance;
            session.Advance(1);
            Near(0.8f * 1.15f, boss.Distance - from, 0.02f, "speed without the pot");
            RunUntil(session, () =>
            {
                True(!boss.IsEating && boss.Health == health, "it eats again");
                return session.IsOver;
            });
            Equal(1, dropped, "pots");
        }
    }

    private static EnemyData Truck() => new EnemyData { bagEvery = 6, bagEnemy = "mouse", minBag = 2, maxBag = 3, bagGap = 0.4f };
    private static EnemyData Courier() => new EnemyData { parcelEvery = 6, parcelTime = 8, maxParcels = 3 };
    private static EnemyData LoudCar() => new EnemyData { noiseRange = 2, noise = 0.4f };
    private static EnemyData Walker(float bounce = 0.5f) => new EnemyData { umbrellas = 3, umbrellaTime = 3, umbrellaFree = 5, umbrellaSlow = 0.15f, umbrellaBounce = bounce };

    public static void TheTruckDropsBagsOfPlainMice()
    {
        var sizes = new HashSet<int>();
        for (int seed = 1; seed <= 10; seed++)
        {
            string Bags()
            {
                GameData data = WithBoss(Truck());
                data.phases[0].waves[0].health = 2;
                var session = new GameSession(data, seed);
                Enemy boss = WaitForBoss(session);
                var known = new HashSet<Enemy>(session.Enemies);
                var born = new List<(float at, float boss, Enemy mouse)>();
                while (!session.IsOver)
                {
                    session.Advance(GameSession.Step);
                    foreach (Enemy enemy in session.Enemies.Where(known.Add))
                        born.Add((enemy.Distance, boss.Distance, enemy));
                }
                True(born.All(b => !b.mouse.IsBoss && b.mouse.Variant == null && b.mouse.Data.id == "mouse" && b.mouse.MaxHealth == 200000), "not a plain mouse of the wave");
                True(born.All(b => b.boss - b.at < 1.5f), "far from the truck");
                // The road is 20 cells long up to the food, so there are bags at 6, 12 and 18.
                int[] bags = born.GroupBy(b => (int)Math.Round(b.at / 6)).OrderBy(g => g.Key).Select(g => g.Count()).ToArray();
                Equal(3, bags.Length, "bags");
                True(bags.All(b => b == 2 || b == 3), "mice in each bag: " + string.Join(" ", bags));
                sizes.UnionWith(bags);
                True(born.All(b => Math.Abs(b.at - 6 * Math.Round(b.at / 6)) < 0.1f), "where they come out");
                return string.Join(" ", bags);
            }
            Equal(Bags(), Bags(), "the same seed");
        }
        Equal(2, sizes.Count, "sizes of the bags");
    }

    public static void TheMiceOfABagPayAndEscapeAsAnyOther()
    {
        GameData data = WithBoss(Truck());
        var session = new GameSession(data, 1);
        Enemy boss = WaitForBoss(session);
        RunUntil(session, () => session.Bags.Count > 0);
        // The wave goes on until the bag is empty, even without the truck.
        foreach (Enemy enemy in session.Enemies)
            enemy.IsActive = false;
        int left = session.Bags[0].Left, escaped = session.Escaped;
        session.Advance(GameSession.Step);
        Equal(SessionState.Fighting, session.State, "with a full bag");
        RunUntil(session, () => session.Bags.Count == 0);
        Equal(left, session.Enemies.Count, "mice");
        Enemy first = session.Enemies[0];
        first.Health = 0.1f;
        int money = session.Money;
        first.Burn(10, 1, 0);
        session.Advance(GameSession.Step);
        Equal(money + 10, session.Money, "reward");
        RunUntil(session, () => session.State != SessionState.Fighting);
        Equal(escaped + left - 1, session.Escaped, "escaped");
        True(session.State != SessionState.Lost && !session.BossEscaped, "a mouse loses the run");
    }

    public static void ParcelsHideTheRoadForAWhile()
    {
        GameData data = With(WithBoss(Courier()), Kite());
        var session = new GameSession(data, 1);
        session.AddMoney(1000);
        TroopData thrower = data.Troop("thrower");
        int changes = 0;
        session.ParcelsChanged += () => changes++;
        RunUntil(session, () => session.Parcels.Count == 1);
        Parcel parcel = session.Parcels[0];
        Equal(1, changes, "warnings to the board");
        Cell cell = parcel.Cell;
        Equal(1, Math.Abs(cell.y - 5), "beside the road");
        Near(5, cell.x, 1, "where the boss is");
        // From the other side of the parcel, looking at the road behind it.
        Point from = new Point(cell.x, cell.y + (cell.y - 5)), road = new Point(cell.x, 5);
        True(!session.Covers(thrower, from, road) && !session.Map.CanSee(from, road), "it hides nothing");
        True(session.Covers(data.Troop("kite"), new Point(cell.x, cell.y), road) && session.Sees(data.Troop("kite"), from, road), "it stops the ones that fly");
        True(!session.CanPlace(thrower, cell) && session.PlaceTroop(thrower, cell) == null, "a cat fits on it");
        Troop cat = session.PlaceTroop(thrower, new Cell(0, 0));
        session.DistractOne();
        True(cat.IsDistracted && !session.MoveTroop(cat, cell), "a sleeping cat fits on it");
        session.Advance(7.9f);
        True(session.Parcels.Contains(parcel), "it does not last 8 s");
        session.Advance(0.2f);
        True(!session.Parcels.Contains(parcel), "it lasts more than 8 s");
        True(session.Covers(thrower, from, road) && session.CanPlace(thrower, cell), "it is still there");
        True(session.MoveTroop(cat, cell), "it does not fit afterwards");
    }

    public static void ParcelsGoWithTheCourier()
    {
        GameData data = WithBoss(Courier());
        var session = new GameSession(data, 1);
        Enemy boss = WaitForBoss(session);
        RunUntil(session, () => session.Parcels.Count == 1);
        Cell cell = session.Parcels[0].Cell;
        boss.Health = 0.1f;
        boss.Burn(10, 1, 0);
        session.Advance(GameSession.Step);
        Equal(0, session.Parcels.Count, "parcels");
        True(session.CanPlace(data.Troop("melee"), cell), "its cell is taken");

        session = new GameSession(data, 1);
        RunUntil(session, () => session.Parcels.Count == 1);
        session.SkipToBossWave();
        True(session.Parcels.Count == 0 && session.CanPlace(data.Troop("melee"), cell), "after leaving the wave");

        EnemyData courier = Courier();
        courier.parcelEvery = 1;
        courier.parcelTime = 1000;
        session = new GameSession(WithBoss(courier), 1);
        int most = 0;
        RunUntil(session, () =>
        {
            most = Math.Max(most, session.Parcels.Count);
            return session.IsOver;
        });
        Equal(3, most, "at once");
    }

    public static void ParcelsOnlyFallOnFreeLandBesideTheRoad()
    {
        GameData data = Program.LoadGame();
        data.phases[1].distraction = null;
        EnemyData courier = data.Enemy("courier");
        courier.parcelEvery = 1;
        courier.maxParcels = 100;
        courier.health = 1e9f;
        int parcels = 0;
        for (int seed = 1; seed <= 40; seed++)
            // The park has water, too.
            foreach (int phase in new[] { 1, 2 })
            {
                var session = new GameSession(data, seed) { OnlyBoss = "courier" };
                for (int i = 0; i < phase; i++)
                {
                    session.SkipPhase();
                    session.StartNextPhase();
                }
                session.AddMoney(1000000);
                var random = new Random(seed);
                for (int i = 0; i < 60; i++)
                    session.PlaceTroop(data.Troop(i % 3 == 0 ? "float_cat" : "basic_cat"), new Cell(random.Next(20), random.Next(12)));
                foreach (Troop troop in session.Troops)
                    troop.Distract(0);
                session.SkipToBossWave();
                WaitForBoss(session);
                var known = new HashSet<Parcel>();
                while (!session.IsOver)
                {
                    session.Advance(GameSession.Step);
                    foreach (Parcel parcel in session.Parcels.Where(known.Add))
                    {
                        Cell cell = parcel.Cell;
                        True(cell.x >= 0 && cell.x < 20 && cell.y >= 0 && cell.y < 12, "outside the grid");
                        True(!session.Troops.Any(t => t.Cell.Equals(cell)), "on a cat");
                        True(!session.Map.Props.Any(p => p.cell.Equals(cell)), "on a prop");
                        True(!session.Map.Water.Contains(cell), "on the water");
                        True(!session.Route.Contains(cell), "on the road");
                        True(session.Route.Beside(cell) != null, "away from the road");
                    }
                    Equal(session.Parcels.Count, session.Parcels.Select(p => p.Cell).Distinct().Count(), "two in the same cell");
                }
                parcels += known.Count;
            }
        True(parcels > 500, "too few to tell: " + parcels);
    }

    public static void ANoisyCarSlowsTheCatsNearItUnlessTheyHaveMusic()
    {
        GameData data = With(WithBoss(LoudCar()), Music(), Kite());
        var session = new GameSession(data, 1);
        session.AddMoney(1000);
        Troop near = session.PlaceTroop(data.Troop("melee"), new Cell(8, 4)), far = session.PlaceTroop(data.Troop("melee"), new Cell(8, 8));
        Troop helped = session.PlaceTroop(data.Troop("melee"), new Cell(12, 4)), musician = session.PlaceTroop(data.Troop("music"), new Cell(14, 4));
        Troop kite = session.PlaceTroop(data.Troop("kite"), new Cell(4, 9));
        session.CenterTroop(kite, new Point(4, 7));
        Enemy boss = WaitForBoss(session);
        bool overIt = false;
        while (!session.IsOver)
        {
            session.Advance(GameSession.Step);
            if (!boss.IsActive)
                break;
            foreach (Troop troop in new[] { near, far, kite })
            {
                bool expected = boss.Position.DistanceTo(troop.Position) <= 2.5f;
                Equal(expected ? 0.4f : 0f, session.NoiseOn(troop), "noise on " + troop.Type.id);
                overIt |= !expected && troop == kite && boss.Position.DistanceTo(troop.Body) <= 2.5f;
            }
            Equal(0f, session.NoiseOn(helped), "noise on the one with music");
            Equal(0f, session.NoiseOn(musician), "noise on the musician");
            Equal(0.25f, session.HasteOf(helped), "the music goes on");
        }
        True(overIt, "the kite never flew near the car, away from its base");
    }

    public static void NoiseMakesAttacks40PercentSlower()
    {
        float Rate(float noise, bool music)
        {
            // It stands still, so that the cat is always near it.
            GameData data = With(WithBoss(new EnemyData { noiseRange = noise > 0 ? 30 : 0, noise = noise }), Music());
            data.phases[0].bosses = new[] { "boss" };
            data.enemies[1].speed = 0.1f;
            var session = new GameSession(data, 1);
            session.PlaceTroop(data.Troop("melee"), new Cell(1, 4));
            if (music)
                session.PlaceTroop(data.Troop("music"), new Cell(2, 4));
            Enemy boss = WaitForBoss(session);
            RunUntil(session, () => boss.Distance > 1.5f);
            int attacks = 0;
            session.TroopAttacked += _ => attacks++;
            session.Advance(6);
            return attacks;
        }
        float usual = Rate(0, false);
        Near(0.6f, Rate(0.4f, false) / usual, 0.1f, "attacks near the car");
        Near(1.25f, Rate(0.4f, true) / usual, 0.1f, "attacks near the car with music");
    }

    public static void TheUmbrellaOpensOnceInEachThirdAndNeverAtTheEnd()
    {
        var places = new HashSet<string>();
        for (int seed = 1; seed <= 40; seed++)
        {
            string Openings()
            {
                // Two seconds, because three would not leave room for the last one in such a short road.
                EnemyData walker = Walker();
                walker.umbrellaTime = 2;
                var session = new GameSession(WithBoss(walker), seed);
                Enemy boss = WaitForBoss(session);
                var starts = new List<float>();
                float open = 0, covered = 0, last = boss.Distance;
                bool was = false;
                while (!session.IsOver)
                {
                    session.Advance(GameSession.Step);
                    if (boss.HasUmbrella && !was)
                        starts.Add(boss.Distance);
                    if (was)
                    {
                        open += GameSession.Step;
                        covered += boss.Distance - last;
                        True(boss.Distance <= 15.15f, "open near the food, at " + boss.Distance);
                    }
                    was = boss.HasUmbrella;
                    last = boss.Distance;
                }
                Equal(3, starts.Count, "times");
                // The food is on the cell 20.
                for (int i = 0; i < 3; i++)
                    True(starts[i] >= 20 * i / 3f - 0.05f && starts[i] <= 20 * (i + 1) / 3f, "one in each third: " + string.Join(" ", starts));
                Near(6, open, 0.1f, "seconds");
                Near(0.8f * 0.85f, covered / open, 0.01f, "speed");
                return string.Join(" ", starts);
            }
            string first = Openings();
            Equal(first, Openings(), "the same seed");
            places.Add(first);
        }
        True(places.Count > 35, "the seed does not change the places");
    }

    public static void HalfOfTheAttacksBounceOffTheUmbrella()
    {
        GameData data = Alone(WithBoss(Walker()));
        data.enemies[1].umbrellaTime = 1000;
        TroopData melee = data.Troop("melee");
        int hits = 0, bounces = 0;
        for (int seed = 1; seed <= 40; seed++)
        {
            var session = new GameSession(data, seed);
            Troop cat = session.PlaceTroop(melee, new Cell(12, 4));
            Enemy boss = WaitForBoss(session);
            RunUntil(session, () => boss.HasUmbrella);
            session.AttackBounced += (enemy, troop) =>
            {
                Equal("melee", troop.id, "whose attack");
                bounces += enemy == boss ? 1 : 0;
            };
            int attacks = 0;
            float health = boss.Health;
            session.TroopAttacked += t => attacks++;
            int before = bounces;
            RunUntil(session, () => session.IsOver);
            hits += attacks;
            Near(health - 3 * (attacks - (bounces - before)), boss.Health, 0.5f, "health");
            True(attacks > 0 && session.Progress.ExperienceOf("melee") >= attacks, "attacks that bounce give no experience");
        }
        Near(0.5f, (float)bounces / hits, 0.06f, "share that bounces");
    }

    /// <summary>A boss whose umbrella is open and off which everything bounces.</summary>
    private static Enemy UnderTheUmbrella(GameSession session)
    {
        Enemy boss = WaitForBoss(session);
        RunUntil(session, () => boss.HasUmbrella);
        return boss;
    }

    public static void AnAttackThatBouncesDoesNothingAtAll()
    {
        GameData data = With(Alone(WithBoss(Walker(1))), Bowling());
        data.enemies[1].umbrellaTime = 1000;
        foreach (string id in new[] { "melee", "thrower", "slower", "bowling" })
        {
            TroopData troop = data.Troop(id);
            troop.range = 30;
            (troop.slow, troop.slowTime, troop.burn, troop.burnTime, troop.wet, troop.wetTime, troop.push, troop.pushInterval) = (0.5f, 3, 1, 3, 0.2f, 3, 0.3f, 1);
            (troop.stainTargets, troop.stainRadius, troop.stainTime) = (4, 0.5f, 6);
            var session = new GameSession(data, 1);
            Enemy boss = UnderTheUmbrella(session);
            session.PlaceTroop(troop, new Cell(18, 4));
            float health = boss.Health, last = boss.Distance;
            int bounces = 0;
            session.AttackBounced += (e, t) => bounces += e == boss ? 1 : 0;
            RunUntil(session, () =>
            {
                True(!boss.IsSlowed && !boss.IsBurning && !boss.IsWet && boss.Health == health && boss.Distance >= last, id + " did something");
                last = boss.Distance;
                return boss.Distance > 16;
            });
            True(bounces > 2, "bounces of " + id);
            Equal(0, session.Stains.Count(s => s.Position.DistanceTo(boss.Position) < 1), "stains of " + id);
        }
    }

    public static void TheLaserAlwaysHitsUnderTheUmbrella()
    {
        GameData data = With(Alone(WithBoss(Walker(1))), Laser());
        data.enemies[1].umbrellaTime = 1000;
        var session = new GameSession(data, 1);
        session.AttackBounced += (e, t) => throw new Exception("it bounced");
        Enemy boss = UnderTheUmbrella(session);
        Troop cat = session.PlaceTroop(data.Troop("laser"), new Cell(12, 4));
        int attacks = 0;
        session.TroopAttacked += _ => attacks++;
        float health = boss.Health;
        RunUntil(session, () => attacks == 8);
        // 1 of damage, and a quarter more for each half a second on the same enemy, up to 3.
        Near(1 + 1.25f + 1.5f + 1.75f + 2 + 2.25f + 2.5f + 2.75f, health - boss.Health, 0.3f, "damage");
        True(cat.RampOn(boss) > 0.8f, "what it had gathered");
    }

    public static void AbilitiesGoThroughTheUmbrella()
    {
        GameData game = Program.LoadGame();
        foreach (AbilityData real in game.abilities)
        {
            if (real.aim == AbilityData.AimTroops || real.aim == AbilityData.AimSelf)
                continue;
            GameData data = Alone(WithBoss(Walker(1)));
            data.enemies[1].umbrellaTime = 1000;
            data.abilities = new[] { real };
            // One that never attacks on its own: only its ability can do anything.
            data.troops = new[] { new TroopData { id = "cat", cost = 10, damage = 5, attackInterval = 1000, range = 0, target = "first", projectileSpeed = 10,
                slow = 0.5f, slowTime = 3, reachesHigh = true, ability = real.id, liftTime = 1, liftInterval = 5 } };
            var session = new GameSession(data, 1);
            Troop cat = session.PlaceTroop(data.Troop("cat"), new Cell(0, 0));
            Enemy boss = UnderTheUmbrella(session);
            session.Advance(2);
            float health = boss.Health, distance = boss.Distance;
            session.AttackBounced += (e, t) => throw new Exception(real.id + " bounced");
            True(session.UseAbility(cat, boss.Position), real.id + " refused");
            float speed = boss.CurrentSpeed;
            bool back = boss.Distance < distance;
            RunUntil(session, () =>
            {
                back |= boss.Distance < distance;
                return boss.Health < health || boss.CurrentSpeed < speed || boss.IsStopped || back;
            }, 10);
        }
    }

    public static void EachBossIsShownOnceAndRemembered()
    {
        GameData data = Program.LoadGame();
        var progress = new Progress();
        Equal("True False True", $"{progress.MeetBoss("mop")} {progress.MeetBoss("mop")} {progress.MeetBoss("poodle")}", "first time");
        ProgressFile file = progress.ToFile();
        Equal("False True", $"{Progress.FromFile(file, data).MeetBoss("mop")} {Progress.FromFile(file, data).MeetBoss("toy_car")}", "after saving");
        progress.ResetAll();
        True(progress.MeetBoss("mop"), "after the reset for development");

        var session = new GameSession(data, 3);
        var seen = new List<Enemy>();
        session.BossAppeared += seen.Add;
        session.SkipToBossWave();
        Enemy boss = WaitForBoss(session);
        session.Advance(5);
        True(seen.Count == 1 && seen[0] == boss, "the notice of the boss");
    }

    public static void ProgressOfVersion5KeepsEverything()
    {
        GameData data = Program.LoadGame();
        var older = new ProgressFile
        {
            version = 5, wins = 2, record = 7, cats = new[] { "kite_cat" }, entries = new[] { new PhaseEntries { phase = "park", count = 4 } },
            troops = new[] { new TroopProgress { id = "basic_cat", experience = 9, upgrades = new[] { "1" } } },
            statistics = new StatisticsFile { runs = 11, weakened = new[] { new Tally { id = "robot_vacuum", count = 5 } } }
        };
        Progress read = Progress.FromFile(older, data);
        TroopData basic = data.Troop("basic_cat");
        Equal("9 True True 4 2 7 11 5", $"{read.ExperienceOf("basic_cat")} {read.IsUnlocked(basic, basic.upgrades[0])} {read.Has(data.Troop("kite_cat"))} " +
            $"{read.EntriesTo("park")} {read.Wins} {read.Record} {read.Statistics.Runs} {read.Statistics.WeakenedOf(data.Enemy("robot_vacuum"))}", "what it had");
        True(read.MeetBoss("robot_vacuum"), "nobody knows yet which bosses it had seen");
        Equal(Progress.CurrentVersion, read.ToFile().version, "version");
    }

    // ---- New cats: how they work

    private static TroopData Bowling() => new TroopData
    {
        id = "bowling", cost = 10, damage = 2, attackInterval = 2, range = 5, target = "first", projectileSpeed = 6, rolls = true
    };

    private static TroopData Laser() => new TroopData
    {
        id = "laser", cost = 10, damage = 1, attackInterval = 0.5f, range = 3, target = "strongest", ramp = 0.5f, rampMax = 2, reachesHigh = true
    };

    private static TroopData Music() => new TroopData { id = "music", cost = 10, attackInterval = 1, range = 2, target = "first", haste = 0.25f };

    private static GameData With(GameData data, params TroopData[] more)
    {
        data.troops = data.troops.Concat(more).ToArray();
        return data;
    }

    public static void TheBowlingCatOnlyFitsBesideTheRoad()
    {
        var session = new GameSession(With(Small(), Bowling()), 1);
        TroopData cat = Bowling();
        True(session.CanPlace(cat, new Cell(8, 6)) && session.CanPlace(cat, new Cell(8, 4)), "beside the road");
        True(!session.CanPlace(cat, new Cell(8, 7)), "two cells away");
        True(!session.CanPlace(cat, new Cell(8, 5)), "on the road");
        var turn = new PhaseMap(Small().run, new Route(new[] { new Cell(-1, 5), new Cell(4, 5), new Cell(4, 12) }), new Cell[0], null);
        True(!turn.Allows(cat, new Cell(5, 4)), "it touches only a corner");
        Equal(9f, turn.Route.Beside(new Cell(3, 9)).Value, "the cell of the road beside it");
        Equal(9f, turn.Route.DistanceOf(new Cell(4, 9)), "distance after a turn");
    }

    public static void TheBallHitsEveryoneOnceAndStops()
    {
        GameData data = WithoutBoss(With(Small(enemies: 4, health: 1000), Bowling()));
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("bowling"), new Cell(10, 6));
        (float from, float to) = session.RollOf(cat.Data, cat.Cell);
        Equal(6f, from, "where it stops");
        Equal(11f, to, "where it starts");
        RunUntil(session, () => session.Balls.Count > 0);
        True(session.Enemies.Max(e => e.Distance) >= from, "it threw the ball with nobody in its stretch");
        RunUntil(session, () => session.Balls.Count == 0);
        True(session.Enemies.All(e => e.Health == 1000 || e.Health == 998), "someone was hit twice by one ball");
        RunUntil(session, () => session.Enemies.Count(e => e.Health < 1000) == 4);
    }

    public static void TheLaserHurtsMoreWhileItDoesNotChange()
    {
        GameData data = WithoutBoss(With(Small(health: 1000), Laser()));
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("laser"), new Cell(10, 6));
        var hits = new List<float>();
        float before = 1000;
        RunUntil(session, () =>
        {
            Enemy enemy = session.Enemies.FirstOrDefault();
            if (enemy != null && enemy.Health < before)
            {
                hits.Add(before - enemy.Health);
                before = enemy.Health;
            }
            return enemy != null && enemy.Distance > 18;
        });
        Near(1f, hits[0], 0.05f, "first hit");
        Near(1.25f, hits[1], 0.05f, "after half a second");
        Near(3f, hits.Last(), 0.05f, "the most");
        True(hits.Zip(hits.Skip(1), (a, b) => b >= a - 0.001f).All(ok => ok), "it went down on the same enemy");
    }

    public static void TheLaserChoosesTheStrongestAndKeepsIt()
    {
        GameData data = With(Small(enemies: 6, health: 200, waves: 1), Laser());
        data.enemies[1].health = 5000;
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("laser"), new Cell(10, 6));
        Enemy last = null;
        RunUntil(session, () =>
        {
            Enemy now = cat.PointedAt.FirstOrDefault();
            if (last != null && now != last && last.IsActive)
                True(cat.Position.DistanceTo(last.Position) > session.RangeOf(cat) - 0.1f, "it let go of an enemy within range");
            last = now;
            return now != null && now.IsBoss;
        });
    }

    public static void MusicMakesTheOthersFasterAndDoesNotAddUp()
    {
        int Attacks(int musicians, bool asleep = false)
        {
            GameData data = WithoutBoss(With(Small(enemies: 30, health: 100000), Music()));
            var session = new GameSession(data, 1);
            Troop cat = session.PlaceTroop(data.Troop("melee"), new Cell(10, 6));
            for (int i = 0; i < musicians; i++)
                session.PlaceTroop(data.Troop("music"), new Cell(9 + i, 7));
            Near(musicians == 0 ? 0f : 0.25f, session.HasteOf(cat), 0.001f, "haste");
            int attacks = 0;
            session.TroopAttacked += t =>
            {
                Equal("melee", t.Type.id, "who attacks");
                attacks++;
            };
            RunUntil(session, () => attacks > 0);
            for (int i = 0; asleep && i < 50 && session.Troops.Any(t => !t.IsDistracted && t.Type.IsSupport); i++)
                session.DistractOne();
            if (asleep)
            {
                session.MoveTroop(cat, new Cell(11, 6));
                Equal(0f, session.HasteOf(cat), "haste while the musician sleeps");
                return 0;
            }
            session.Advance(10);
            return attacks;
        }
        int alone = Attacks(0), one = Attacks(1);
        Near(1.25f, (float)one / alone, 0.08f, "attacks with music");
        Equal(one, Attacks(2), "attacks with two musicians");
        Attacks(1, true);
    }

    public static void TheMusicianEarnsTheSameWhateverTheNumberOfCats()
    {
        float Share(int cats)
        {
            GameData data = WithoutBoss(With(Small(enemies: 60, health: 100000), Music()));
            data.run.experienceWithTwo = data.run.experienceWithMore = 1;
            data.run.startingMoney = 10000;
            data.Troop("music").range = 30;
            var session = new GameSession(data, 1);
            session.PlaceTroop(data.Troop("music"), new Cell(10, 9));
            for (int i = 0; i < cats; i++)
                session.PlaceTroop(data.Troop("melee"), new Cell(4 + i, 6));
            session.Advance(60);
            int others = session.Progress.ExperienceOf("melee");
            True(others > 50, "the others attacked");
            return session.Progress.ExperienceOf("music") / ((float)others / cats);
        }
        foreach (int cats in new[] { 1, 2, 3, 5, 6, 10 })
            Near(1f, Share(cats), 0.05f, "with " + cats + " cats, compared with one of them");
    }

    public static void CatsNearTheAlarmClockDoNotSleep()
    {
        GameData data = With(Small(), Music());
        data.Troop("music").keepsAwake = true;
        var session = new GameSession(data, 1);
        Troop near = session.PlaceTroop(data.Troop("melee"), new Cell(9, 7)), music = session.PlaceTroop(data.Troop("music"), new Cell(10, 7));
        for (int i = 0; i < 20; i++)
            session.DistractOne();
        True(!near.IsDistracted && !music.IsDistracted, "they sleep");
        Troop far = session.PlaceTroop(data.Troop("melee"), new Cell(1, 7));
        session.DistractOne();
        True(far.IsDistracted, "the one far away does not sleep");
    }

    public static void TheNewAbilitiesWork()
    {
        GameData data = With(Small(enemies: 5, health: 1000, waves: 1), Bowling(), Laser(), Music());
        data.abilities = new[]
        {
            new AbilityData { id = "strike", aim = "road", cooldown = 10, damage = 60 },
            new AbilityData { id = "dot", aim = "first", cooldown = 10, back = 4, bossBack = 1 },
            new AbilityData { id = "concert", aim = "troops", cooldown = 10, haste = 0.6f, duration = 2 }
        };
        data.Troop("bowling").ability = "strike";
        data.Troop("laser").ability = "dot";
        data.Troop("music").ability = "concert";
        var session = new GameSession(data, 1);
        Troop music = session.PlaceTroop(data.Troop("music"), new Cell(1, 10)), laser = session.PlaceTroop(data.Troop("laser"), new Cell(1, 11));
        Troop bowling = session.PlaceTroop(data.Troop("bowling"), new Cell(18, 6)), sleeper = session.PlaceTroop(data.Troop("melee"), new Cell(19, 11));
        RunUntil(session, () => session.Enemies.Count > 2);
        Enemy first = session.Enemies.OrderByDescending(e => e.Distance).First();
        float distance = first.Distance;
        True(session.UseAbility(laser), "red dot");
        Near(Math.Max(0, distance - 4), first.Distance, 0.01f, "where it goes back to");
        True(!session.UseAbility(laser), "it is not ready again");

        for (int i = 0; i < 50 && !sleeper.IsDistracted; i++)
            session.DistractOne();
        if (music.IsDistracted)
            session.MoveTroop(music, new Cell(2, 10));
        True(session.UseAbility(music), "concert");
        True(session.Troops.All(t => !t.IsDistracted), "someone still sleeps");
        Near(0.6f, session.HasteOf(sleeper), 0.001f, "haste in the concert");
        session.Advance(2.1f);
        Near(0f, session.HasteOf(sleeper), 0.001f, "haste after it");

        var before = session.Enemies.ToDictionary(e => e, e => e.Health);
        True(session.UseAbility(bowling), "strike");
        RunUntil(session, () => !session.Balls.Any(b => b.IsAbility));
        True(before.All(e => e.Key.Health <= e.Value - 60), "the ball missed someone");
    }

    // ---- Cats that move, and the last branches of the float cat

    private static TroopData Kite() => new TroopData
    {
        id = "kite", cost = 10, damage = 1, attackInterval = 0.5f, range = 0.5f, target = "all", flies = true, reachesHigh = true,
        circuit = 2, moveSpeed = 4, leash = 3
    };

    private static TroopData Surfer() => new TroopData
    {
        id = "surfer", cost = 10, damage = 1, attackInterval = 0.5f, range = 1, target = "all", onWater = true, circuit = 3, moveSpeed = 2
    };

    private static TroopData Ufo() => new TroopData
    {
        id = "ufo", cost = 10, damage = 1, attackInterval = 0.5f, range = 30, target = "first", flies = true, reachesHigh = true,
        circuit = 3, moveSpeed = 2, leash = 5, lifts = 2, liftBack = 2, liftTime = 1, liftInterval = 6
    };

    private static List<Point> Around(Circuit way) =>
        Enumerable.Range(0, 200).Select(i => way.PositionAt(way.Length * i / 200)).ToList();

    private static bool IsOver(Point point, ICollection<Cell> cells) =>
        cells.Contains(new Cell((int)Math.Round(point.X), (int)Math.Round(point.Y)));

    public static void ACatThatFliesGoesRoundAndItsBaseStays()
    {
        GameData data = With(Small(), Kite());
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("kite"), new Cell(10, 7));
        session.Advance(2);
        True(cat.Position.DistanceTo(new Point(10, 7)) == 0, "the base moved");
        var places = new List<Point>();
        for (int i = 0; i < 100; i++)
        {
            Point before = cat.Body;
            session.Advance(0.1f);
            places.Add(cat.Body);
            True(before.DistanceTo(cat.Body) < 0.45f, "it jumped");
        }
        Near(12f, places.Max(p => p.X), 0.1f, "right");
        Near(8f, places.Min(p => p.X), 0.1f, "left");
        Near(8.4f, places.Max(p => p.Y), 0.1f, "top");
        Near(5.6f, places.Min(p => p.Y), 0.1f, "bottom");
    }

    public static void ACatThatFliesNeedsAFreeCellButSeesOverTheProps()
    {
        GameData data = WithoutBoss(With(Small(health: 1000), Kite()));
        data.phases[0].props = new[] { new PropData { id = "tree", cell = new Cell(10, 6) }, new PropData { id = "tree", cell = new Cell(9, 6) }, new PropData { id = "tree", cell = new Cell(11, 6) } };
        data.Troop("kite").circuit = 0.1f;
        data.Troop("kite").range = data.Troop("melee").range = 2;
        var session = new GameSession(data, 1);
        True(!session.CanPlace(data.Troop("kite"), new Cell(10, 6)), "on a prop");
        True(!session.CanPlace(data.Troop("kite"), new Cell(10, 5)), "on the road");
        True(session.Covers(data.Troop("kite"), new Point(10, 7), new Point(10, 5)), "over the prop");
        True(!session.Covers(data.Troop("melee"), new Point(10, 7), new Point(10, 5)), "the one on the ground sees through it");
        session.PlaceTroop(data.Troop("kite"), new Cell(10, 7));
        RunUntil(session, () => session.Enemies.Any(e => e.Health < 1000));
    }

    public static void ThePlayerChoosesWhatACatThatFliesGoesRound()
    {
        GameData data = With(Small(), Kite());
        var session = new GameSession(data, 1);
        Troop cat = session.PlaceTroop(data.Troop("kite"), new Cell(10, 7));
        True(session.CenterTroop(cat, new Point(12, 5)), "within the range of its base");
        Near(14f, Around(cat.Circuit).Max(p => p.X), 0.02f, "its way");
        session.CenterTroop(cat, new Point(20, 7));
        Near(13.5f, cat.Center.X, 0.01f, "too far, it stays at the limit");
        True(!session.CenterTroop(session.PlaceTroop(data.Troop("melee"), new Cell(3, 7)), new Point(4, 7)), "one that does not fly");
    }

    public static void AWayInTheAirNeverLeavesTheGrid()
    {
        GameData data = With(Small(), Kite());
        var session = new GameSession(data, 1);
        foreach (Cell corner in new[] { new Cell(0, 0), new Cell(19, 0), new Cell(0, 11), new Cell(19, 11) })
        {
            Circuit way = session.CircuitOf(data.Troop("kite"), corner, new Point(corner.x, corner.y));
            True(Around(way).All(p => p.X >= -0.01f && p.X <= 19.01f && p.Y >= -0.01f && p.Y <= 11.01f), "it leaves the grid from " + corner);
            Near(4f, Around(way).Max(p => p.X) - Around(way).Min(p => p.X), 0.02f, "it is not smaller");
            Near(corner.x == 0 ? 2f : 17f, way.Center.X, 0.01f, "its real centre");
        }
    }

    public static void TheSurferGoesRoundALakeAndUpAndDownANarrowRiver()
    {
        var lake = new List<Cell>();
        for (int x = 4; x < 8; x++)
            for (int y = 7; y < 10; y++)
                lake.Add(new Cell(x, y));
        Circuit way = Circuit.OnWater(lake, new Cell(5, 8), 3);
        Near(10f, way.Length, 2f, "along the shore");
        True(Around(way).All(p => IsOver(p, lake)), "it leaves the lake");
        True(new[] { 4f, 7f }.All(x => Around(way).Any(p => Math.Abs(p.X - x) < 0.01f)), "it reaches both sides");

        Cell[] river = Enumerable.Range(0, 12).Select(y => new Cell(3, y)).ToArray();
        way = Circuit.OnWater(river, new Cell(3, 6), 3);
        Near(3f, Around(way).Min(p => p.Y), 0.1f, "one end");
        Near(9f, Around(way).Max(p => p.Y), 0.1f, "the other");
        Near(12f, way.Length, 0.1f, "there and back");

        Cell[] apart = { new Cell(1, 1), new Cell(3, 1) };
        Equal(0f, Circuit.OnWater(apart, apart[0], 3).Length, "water that is not joined");
        Near(1f, Circuit.OnWater(apart, apart[0], 3).PositionAt(5).X, 0f, "with no room it stays on its base");
    }

    public static void NoSurferOfTheGameLeavesTheWater()
    {
        GameData data = Program.LoadGame();
        TroopData surfer = Surfer();
        foreach (PhaseData phase in data.phases.Skip(2))
            for (int seed = 1; seed <= 15; seed++)
            {
                PhaseMap map = MapGenerator.Create(data.run, phase, seed);
                foreach (Cell cell in map.Water.Where(c => map.Allows(surfer, c)))
                {
                    Circuit way = Circuit.OnWater(map.Water, cell, surfer.circuit);
                    True(Around(way).All(p => IsOver(p, map.Water.ToHashSet())), phase.id + " " + seed + " from " + cell);
                    True(way.Length > 0, "it does not move");
                }
            }
    }

    public static void ACatThatMovesSleepsOnItsBaseAndWakesUpWhenItIsMoved()
    {
        foreach (string id in new[] { "kite", "surfer" })
        {
            GameData data = WithoutBoss(With(Small(enemies: 60, health: 100000), Kite(), Surfer()));
            data.phases[0].water = new[] { new Area { x = 6, y = 6, width = 6, height = 3 } };
            var session = new GameSession(data, 1);
            Troop cat = session.PlaceTroop(data.Troop(id), id == "kite" ? new Cell(14, 7) : new Cell(8, 7));
            RunUntil(session, () => session.Enemies.Count > 12);
            for (int i = 0; i < 20 && cat.Body.DistanceTo(cat.Position) < 1; i++)
                session.Advance(0.2f);
            session.DistractOne();
            bool attacked = false;
            session.TroopAttacked += _ => attacked = true;
            session.Advance(8);
            Near(0f, cat.Body.DistanceTo(cat.Position), 0.01f, id + " goes back to its base");
            True(!attacked, id + " attacks asleep");
            Cell next = id == "kite" ? new Cell(15, 7) : new Cell(9, 7);
            True(session.MoveTroop(cat, next), id + " can be moved");
            Near(0f, cat.Body.DistanceTo(new Point(next.x, next.y)), 0.1f, id + " starts from its new base");
            session.Advance(4);
            True(cat.Body.DistanceTo(cat.Position) > 0.5f && attacked, id + " goes on");
        }
    }

    public static void TheUfoLeavesThemFartherBackButNotTheBoss()
    {
        GameData data = With(Small(enemies: 4, health: 1000, waves: 1), Ufo());
        data.Troop("ufo").attackInterval = 100;
        var session = new GameSession(data, 1);
        RunUntil(session, () => session.Enemies.Count > 3 && !session.Enemies.Any(e => e.IsLifted));
        session.PlaceTroop(data.Troop("ufo"), new Cell(10, 8));
        List<Enemy> order = session.Enemies.OrderByDescending(e => e.Distance).ToList();
        session.Advance(0.05f);
        True(order[0].IsLifted && order[1].IsLifted && !order[2].IsLifted, "the first two");
        True(order.Take(2).All(e => e.Health == 999), "damage");
        float from = order[0].Distance;
        session.Advance(0.5f);
        Equal(from, order[0].Distance, "it walks in the air");
        session.Advance(0.6f);
        Near(from - 2, order[0].Distance, 0.25f, "farther back");

        data = With(Small(enemies: 1, health: 1000, waves: 1), Ufo());
        session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("ufo"), new Cell(10, 8));
        RunUntil(session, () => session.Enemies.Any(e => e.IsBoss && e.Health < 990));
        True(!session.Enemies.Single(e => e.IsBoss).IsLifted, "the boss");
    }

    public static void LiftingNeverHoldsForever()
    {
        GameData data = WithoutBoss(With(Small(health: 100000, waves: 1), Ufo()));
        data.run.startingMoney = 1000;
        data.Troop("ufo").liftBack = 50;
        var session = new GameSession(data, 1);
        for (int i = 0; i < 8; i++)
            session.PlaceTroop(data.Troop("ufo"), new Cell(5 + i, 8));
        RunUntil(session, () => session.Escaped > 0, 120);
    }

    public static void TheJetGoesThroughEveryoneInLine()
    {
        GameData data = WithoutBoss(Small(enemies: 5, health: 1000));
        data.phases[0].water = new[] { new Area { x = 10, y = 6, width = 1, height = 1 } };
        TroopData cat = data.Troop("float");
        cat.range = 6;
        cat.jet = 0.8f;
        cat.attackInterval = 100;
        cat.target = "first";
        var session = new GameSession(data, 1);
        RunUntil(session, () => session.Enemies.Count == 5 && session.Enemies.Max(e => e.Distance) > 9.5f);
        session.PlaceTroop(cat, new Cell(10, 6));
        session.Advance(0.05f);
        True(session.Enemies.Count(e => e.Health < 1000) >= 2, "only one was hit");
    }

    public static void WetEnemiesTakeMoreFromEveryoneForAWhile()
    {
        GameData data = WithoutBoss(Small(health: 1000));
        data.phases[0].water = new[] { new Area { x = 3, y = 6, width = 1, height = 1 } };
        TroopData cat = data.Troop("float");
        cat.wet = 0.2f;
        cat.wetTime = 3;
        cat.attackInterval = 1000;
        data.Troop("thrower").range = 30;
        data.Troop("thrower").projectileSpeed = 0;
        var session = new GameSession(data, 1);
        session.PlaceTroop(cat, new Cell(3, 6));
        session.PlaceTroop(data.Troop("thrower"), new Cell(10, 7));
        var hits = new List<(float damage, bool wet)>();
        float before = 1000;
        RunUntil(session, () =>
        {
            Enemy enemy = session.Enemies.FirstOrDefault();
            if (enemy != null && enemy.Health < before)
            {
                // The hit of the cat that wets it is 5 and also takes more.
                if (before - enemy.Health < 4)
                    hits.Add((before - enemy.Health, enemy.IsWet));
                before = enemy.Health;
            }
            return enemy != null && enemy.Distance > 15;
        });
        True(hits.Any(h => h.wet) && hits.Last().wet == false, "it gets wet, and dry");
        foreach ((float damage, bool wet) in hits)
            Near(wet ? 2.4f : 2f, damage, 0.01f, wet ? "wet" : "dry");
    }

    public static void TheAbilitiesOfTheCatsThatMoveWork()
    {
        GameData data = With(Small(enemies: 4, health: 1000, waves: 1), Kite(), Ufo());
        data.abilities = new[]
        {
            new AbilityData { id = "whirl", aim = "self", cooldown = 20, haste = 2, duration = 3 },
            new AbilityData { id = "party", aim = "stop", cooldown = 20, duration = 2, bossSlow = 0.5f },
            new AbilityData { id = "mothership", aim = "lift", cooldown = 20, damage = 50, back = 3 },
            new AbilityData { id = "wave", aim = "road", cooldown = 20, damage = 10, speed = 30, back = 2, bossBack = 1 }
        };
        data.enemies[1].health = 5000;
        data.phases[0].water = new[] { new Area { x = 0, y = 10, width = 2, height = 1 } };
        data.Troop("kite").ability = "whirl";
        data.Troop("slower").ability = "party";
        data.Troop("ufo").ability = "mothership";
        data.Troop("ufo").range = 0;
        data.Troop("float").ability = "wave";
        data.Troop("float").wet = 0.5f;
        data.Troop("float").wetTime = 5;
        data.Troop("slower").range = 0;
        var session = new GameSession(data, 1);
        Troop kite = session.PlaceTroop(data.Troop("kite"), new Cell(16, 9)), party = session.PlaceTroop(data.Troop("slower"), new Cell(1, 8));
        Troop ufo = session.PlaceTroop(data.Troop("ufo"), new Cell(15, 9)), wave = session.PlaceTroop(data.Troop("float"), new Cell(1, 10));
        RunUntil(session, () => session.Enemies.Any(e => e.IsBoss && e.Distance > 2));

        True(session.UseAbility(kite), "whirl");
        Near(2f, session.HasteOf(kite), 0.001f, "its haste");
        Near(0f, session.HasteOf(party), 0.001f, "that of the others");
        session.Advance(3.1f);
        Near(0f, session.HasteOf(kite), 0.001f, "afterwards");

        Dictionary<Enemy, float> before = session.Enemies.ToDictionary(e => e, e => e.Distance);
        True(session.UseAbility(party), "party");
        session.Advance(1);
        foreach (var enemy in before)
            Near(enemy.Key.IsBoss ? enemy.Key.Speed / 2 : 0f, enemy.Key.Distance - enemy.Value, 0.05f, "how far it goes");
        session.Advance(1.2f);

        before = session.Enemies.ToDictionary(e => e, e => e.Distance);
        Dictionary<Enemy, float> health = session.Enemies.ToDictionary(e => e, e => e.Health);
        True(session.UseAbility(ufo), "mothership");
        True(health.All(e => e.Key.Health == e.Value - 50), "damage to everyone");
        True(session.Enemies.All(e => e.IsLifted == !e.IsBoss), "everyone but the boss");
        session.Advance(1.05f);
        foreach (var enemy in before.Where(e => !e.Key.IsBoss))
            Near(Math.Max(0, enemy.Value - 3), enemy.Key.Distance, 0.2f, "farther back");

        health = session.Enemies.ToDictionary(e => e, e => e.Health);
        before = session.Enemies.ToDictionary(e => e, e => e.Distance);
        True(session.UseAbility(wave), "wave");
        RunUntil(session, () => session.Balls.Count == 0);
        foreach (var enemy in before)
        {
            True(enemy.Key.IsWet && enemy.Key.Health <= health[enemy.Key] - 15, "wet and hurt");
            True(enemy.Key.Distance < enemy.Value + (enemy.Key.IsBoss ? 0f : 0.1f), "pushed");
        }
    }

    public static void TheNewUpgradesOnlyChangeWhatTheRulesKnow()
    {
        GameData data = Program.LoadWithNewCats();
        foreach (TroopData type in data.troops)
            foreach (string branch in type.upgrades.Select(u => u.branch).Where(b => b != "").Distinct())
            {
                UpgradeData[] way = type.upgrades.Where(u => u.branch == "" || u.branch == branch).OrderBy(u => u.tier).ToArray();
                Equal("1 2 3 4 5", string.Join(" ", way.Select(u => u.tier)), type.id + " " + branch);
                var troop = new Troop(type, new Cell(0, 0));
                foreach (UpgradeData upgrade in way)
                    troop.Add(upgrade);
                data.AbilityOf(troop.Data);
            }
        Equal("abc", string.Concat(data.Troop("float_cat").upgrades.Select(u => u.branch).Distinct().OrderBy(b => b)), "branches of the float cat");
    }

    // ---- New cats: how the player finds them

    private static GameData WithCatsToFind()
    {
        GameData data = Small(phases: 4);
        data.run.unlockChance = 0.05f;
        data.run.unlockEntries = 20;
        return With(data,
            new TroopData { id = "one", unlockPhase = "phase1", cost = 10, range = 1, attackInterval = 1, target = "first" },
            new TroopData { id = "two", unlockPhase = "phase2", cost = 10, range = 1, attackInterval = 1, target = "first" },
            new TroopData { id = "three", unlockPhase = "phase2", cost = 10, range = 1, attackInterval = 1, target = "first" });
    }

    private sealed class FixedLuck : Random
    {
        private readonly double value;
        public FixedLuck(double value) => this.value = value;
        public override double NextDouble() => value;
        public override int Next(int max) => 0;
    }

    public static void ACatIsFoundForCertainInEntry20()
    {
        GameData data = WithCatsToFind();
        var progress = new Progress();
        var unlucky = new FixedLuck(0.99);
        for (int cat = 0; cat < 2; cat++)
        {
            for (int i = 1; i <= 19; i++)
                True(progress.EnterPhase("phase2", data, unlucky) == null, "found in entry " + i);
            True(progress.EnterPhase("phase2", data, unlucky) != null, "not found in entry 20");
            Equal(0, progress.EntriesTo("phase2"), "the count starts again");
        }
        True(progress.Has(data.Troop("two")) && progress.Has(data.Troop("three")), "both found");
        Equal(0, progress.EntriesTo("phase1"), "each phase has its own count");
        for (int i = 0; i < 40; i++)
            True(progress.EnterPhase("phase2", data, new FixedLuck(0)) == null, "found when there was none left");
        Equal(0, progress.EntriesTo("phase2"), "entries with none left do not count");
        True(progress.EnterPhase("phase3", data, unlucky) == null, "found in a phase without cats");
        Equal(0, progress.EntriesTo("phase3"), "entries to a phase without cats");
    }

    public static void TheChanceOfFindingACatIsOneIn20()
    {
        GameData data = WithCatsToFind();
        data.run.unlockEntries = int.MaxValue;
        var random = new Random(4);
        const int tries = 100000;
        int found = 0;
        for (int i = 0; i < tries; i++)
            if (new Progress().EnterPhase("phase1", data, random) != null)
                found++;
        Near(0.05f, (float)found / tries, 0.002f, "share");
        Near(0.05f, Program.LoadGame().run.unlockChance, 0.00001f, "chance in the game");
        Equal(20, Program.LoadGame().run.unlockEntries, "entries in the game");
    }

    public static void AFoundCatCanBeBoughtAtOnceAndIsKept()
    {
        GameData data = WithCatsToFind();
        var progress = new Progress();
        var session = new GameSession(data, 1, progress, false, new FixedLuck(0));
        TroopData cat = data.Troop("one"), found = null;
        session.CatFound += c => found = c;
        bool savedInTime = false;
        session.StateChanged += state => savedInTime |= state == SessionState.Waiting && progress.ToFile().cats.Contains("one");
        True(!session.CanBuy(cat) && session.PlaceTroop(cat, new Cell(4, 4)) == null, "bought before finding it");
        session.SkipPhase();
        session.StartNextPhase();
        Equal(cat, found, "the cat found");
        True(savedInTime, "it was not there when the progress is saved");
        True(session.CanBuy(cat) && session.PlaceTroop(cat, new Cell(4, 4)) != null, "not bought");
        True(Progress.FromFile(progress.ToFile(), data).Has(cat), "not kept");
        True(new Progress().Has(data.troops[0]), "the first cats are always there");
    }

    public static void TheCatsToFindAreInTheirPhase()
    {
        GameData data = Program.LoadGame();
        Equal("basic_cat stone_cat sick_cat float_cat", string.Join(" ", data.troops.Where(t => new Progress().Has(t)).Select(t => t.id)), "from the start");
        Equal("street: bowling_cat kite_cat; park: music_cat laser_cat surf_cat; countryside: ufo_cat", string.Join("; ", data.phases
            .Select(p => (p.id, cats: string.Join(" ", data.troops.Where(t => t.unlockPhase == p.id).Select(t => t.id))))
            .Where(p => p.cats != "").Select(p => p.id + ": " + p.cats)), "to find");
    }

    public static void TheSceneHasEveryCat()
    {
        GameData data = Program.LoadGame();
        Equal(data.troops.Length, Program.ListInScene("cats").Length, "prefabs in the Catalog");
        Equal(string.Join(" ", data.troops.Select(t => "id: " + t.id).Concat(data.Bosses().Select(b => "id: " + b.id))), string.Join(" ", Program.ListInScene("cardColors")), "colours in the Catalog");
        foreach (TroopData troop in data.troops)
            True(Regex.IsMatch(Program.SceneAndPrefabs(), "propertyPath: id\\s+value: " + troop.id + "\\s"), "no prefab of " + troop.id);
        True(Program.ListInScene("projectiles").Contains("id: " + data.Troop("bowling_cat").projectile), "no prefab of the ball");
    }

    public static void DevelopmentCanFindAndLoseCats()
    {
        GameData data = WithCatsToFind();
        var progress = new Progress();
        TroopData found = progress.FindNext(data);
        True(found == data.Troop("one") && progress.Has(found), "the first that is missing");
        while (progress.FindNext(data) != null) { }
        True(data.troops.All(progress.Has), "not all");
        progress.ResetCats();
        True(!progress.Has(found) && progress.Has(data.troops[0]), "not lost");
    }

    public static void ChosenSeedsNeitherFindCatsNorCount()
    {
        GameData data = WithCatsToFind();
        var progress = new Progress();
        progress.EnterPhase("phase2", data, new FixedLuck(0));
        progress.EnterPhase("phase1", data, new FixedLuck(0.99));
        ProgressFile before = progress.ToFile();
        var session = new GameSession(data, 1, progress, true, new FixedLuck(0));
        session.CatFound += c => throw new Exception("found " + c.id);
        for (int i = 0; i < 3; i++)
        {
            session.SkipPhase();
            session.StartNextPhase();
        }
        ProgressFile after = progress.ToFile();
        Equal(string.Join(" ", before.cats), string.Join(" ", after.cats), "cats");
        Equal(string.Join(" ", before.entries.Select(e => e.phase + e.count)), string.Join(" ", after.entries.Select(e => e.phase + e.count)), "entries");
        True(session.Has(data.Troop("two")) && !session.Has(data.Troop("one")), "the cats that it can use");
    }

    public static void FindingCatsDoesNotChangeTheRun()
    {
        string Run(double luck)
        {
            GameData data = Program.LoadGame();
            data.troops[3].unlockPhase = "street";
            var session = new GameSession(data, 9, null, false, new FixedLuck(luck));
            session.SkipPhase();
            session.StartNextPhase();
            session.PlaceTroop(data.troops[0], new Cell(0, 0));
            session.Advance(60);
            return Describe(session.Map) + string.Join(" ", session.Enemies.Select(e => $"{e.Data.id}/{e.Variant?.id}/{e.MaxHealth}/{e.Distance}"));
        }
        Equal(Run(0), Run(0.99), "the run");
    }

    public static void DevelopmentCanResetEverything()
    {
        GameData data = WithCatsToFind();
        var full = new ProgressFile
        {
            version = Progress.CurrentVersion, wins = 2, record = 14, cats = data.troops.Select(t => t.id).ToArray(),
            entries = data.phases.Select(p => new PhaseEntries { phase = p.id, count = 7 }).ToArray(),
            troops = data.troops.Select(t => new TroopProgress { id = t.id, experience = 55, upgrades = new[] { "1" } }).ToArray()
        };
        Progress progress = Progress.FromFile(full, data);
        progress.ResetAll();
        ProgressFile file = progress.ToFile();
        Equal("0 0 0 0 0", $"{file.troops.Length} {file.cats.Length} {file.entries.Length} {file.wins} {file.record}", "what is saved");
        Equal(false, data.troops.All(progress.Has), "the cats to find are missing again");
    }

    public static void ProgressOfVersion3IsKeptWithoutNewCats()
    {
        GameData data = WithCatsToFind();
        var old = new ProgressFile { version = 3, wins = 2, record = 14, troops = new[] { new TroopProgress { id = "melee", experience = 55, upgrades = new[] { "1" } } } };
        Progress read = Progress.FromFile(old, data);
        Equal(55, read.ExperienceOf("melee"), "experience");
        Equal("2 14", read.Wins + " " + read.Record, "wins and record");
        True(read.Has(data.troops[0]) && !read.Has(data.Troop("one")), "cats");
        Equal(0, read.EntriesTo("phase1"), "entries");
    }

    // ---- Ranking

    private static RunResult Ran(int waves, int points, int money) => new RunResult { waves = waves, points = points, money = money };

    public static void TheRankingPutsFirstWhoeverGotFurther()
    {
        RankingData ranking = Program.LoadGame().ranking;
        True(ranking.ScoreOf(Ran(34, 0, 0)) > ranking.ScoreOf(Ran(33, int.MaxValue / 2, int.MaxValue)), "nothing makes up for a wave");
        True(ranking.ScoreOf(Ran(33, 5000, 1001)) > ranking.ScoreOf(Ran(33, 5000, 1000)), "one coin counts");
        True(ranking.ScoreOf(Ran(33, 5001, 1000)) > ranking.ScoreOf(Ran(33, 5000, 1001)), "and one point more than that");
        Equal(33L * ranking.waveWeight + 5000 * 33 + 1000 * 25, ranking.ScoreOf(Ran(33, 5000, 1000)), "the sum");
        (long points, long money)[] most = Limits.Of(Program.LoadGame());
        for (int i = 0; i < most.Length; i++)
            True(most[i].points * (i + 1) + most[i].money * ranking.money < ranking.waveWeight, "all that fits in a run weighs less than a wave, in the wave " + (i + 1));
        True(ranking.ScoreOf(Ran(1000, int.MaxValue, int.MaxValue)) < 1L << 53, "the server keeps it whole");
    }

    public static void TheRankingSaysHowFarAndHowManyPoints()
    {
        GameData data = Program.LoadGame();
        foreach ((int wave, int phase, int number) in new[] { (1, 0, 1), (10, 0, 10), (11, 1, 1), (33, 3, 3), (40, 3, 10) })
            Equal((data.phases[phase].id, number), (data.PhaseOf(wave).phase.id, data.PhaseOf(wave).wave), "the wave " + wave);
        Equal((data.endless.phase.id, 17), (data.PhaseOf(57).phase.id, data.PhaseOf(57).wave), "in the endless mode");
        RunResult run = Ran(43, 6100, 11000);
        Equal(537300L, data.ranking.TotalOf(run), "the points that the players see");
        Equal(43 * data.ranking.waveWeight, data.ranking.ScoreOf(run) - data.ranking.TotalOf(run), "without the waves");
    }

    public static void EachKindOfEnemyHasItsPoints()
    {
        GameData data = Program.LoadGame();
        var wave = new WaveData { health = 1, variantPower = 1 };
        int Of(string enemy, string variant, bool isBoss = false) => data.ranking.PointsOf(new Enemy(
            new Spawn(data.Enemy(enemy), data.variants.SingleOrDefault(v => v.id == variant), wave, data.phases[0], 0f, isBoss), new Point(0, 0)));
        Equal("5 5 5 15", $"{Of("mouse", null)} {Of("coat_mouse", null)} {Of("hen", null)} {Of("trench_coat", null)}", "plain");
        Equal("7 9 20", $"{Of("mouse", "fast")} {Of("mouse", "tough")} {Of("duck", "high")}", "variants");
        Equal("15 15", $"{Of("trench_coat", "fast")} {Of("trench_coat", "tough")}", "of two kinds, the best one");
        Equal("50 75 75", $"{Of("crow", null, true)} {Of("bear", "fast", true)} {Of("bear", "tough", true)}", "bosses");
    }

    public static void TheRankingKeepsTheBestRunAndHowItEnded()
    {
        GameData data = Program.LoadGame();
        data.run.maxEscaped = 5;
        // Three cats get far with these, and nobody gets past the first wave without any.
        foreach (WaveData wave in data.phases[0].waves.Take(5))
            wave.health = 0.01f;
        var progress = new Progress();
        int points = 0;
        RunResult Play(bool isPractice, bool withCat)
        {
            var session = new GameSession(data, 3, progress, isPractice);
            points = 0;
            session.EnemyWeakened += e => points += data.ranking.PointsOf(e);
            if (withCat)
                foreach (Cell cell in session.Route.Cells.Select(c => new Cell(c.x, c.y + 1)).Where(c => session.CanPlace(data.troops[0], c)).Take(3).ToArray())
                    session.PlaceTroop(data.troops[0], cell);
            while (!session.IsOver)
                session.Advance(0.5f);
            Equal(points, session.Result.points, "points");
            Equal(session.Money + session.Troops.Sum(session.SellValue), session.Result.money, "money");
            Equal(session.WaveIndex + 1, session.Result.waves, "waves");
            return session.Result;
        }
        string Told(RunResult r) => r == null ? "none" : $"{r.waves} {r.points} {r.money}";
        Play(true, true);
        Equal("none", Told(progress.Best), "practice does not count");
        RunResult good = Play(false, true);
        Equal(Told(good), Told(progress.Best), "the first one");
        RunResult bad = Play(false, false);
        True(data.ranking.ScoreOf(bad) < data.ranking.ScoreOf(good), "the one without cats is worse");
        Equal(Told(good), Told(progress.Best), "a worse one does not replace it");
        Equal(Told(good), Told(Progress.FromFile(CloudTests.FileOf(CloudTests.TextOf(progress)), data).Best), "after saving");
    }

    public static void WavesCountFromTheFirstPhaseToTheEndlessMode()
    {
        GameData data = Program.LoadGame();
        var session = new GameSession(data, 3);
        Equal(0, session.Result.waves, "before the first one");
        session.SkipToBossWave();
        Equal(9, session.Result.waves, "before the last one of the phase");
        session.SkipPhase();
        Equal(10, session.Result.waves, "a phase cleared");
        session.StartNextPhase();
        Equal(10, session.Result.waves, "waiting for the next one");
        RunUntil(session, () => session.State == SessionState.Fighting, 60);
        Equal(11, session.Result.waves, "the first one of the second phase");
        while (session.State != SessionState.Won)
        {
            session.SkipToBossWave();
            session.SkipPhase();
            if (session.State == SessionState.PhaseCleared)
                session.StartNextPhase();
        }
        Equal(40, session.Result.waves, "won");
        session.StartEndless();
        RunUntil(session, () => session.State == SessionState.Fighting, 60);
        Equal(41, session.Result.waves, "the first one of the endless mode");
    }

    /// <summary>Tomás: any of them keeps the player out, and only erasing everything lets them in again, until the next one.</summary>
    public static void AnyButtonOfDevelopmentKeepsThePlayerOutOfTheRanking()
    {
        GameData data = Program.LoadGame();
        foreach ((string name, Action<GameSession, Progress> press) in new (string, Action<GameSession, Progress>)[]
        {
            ("money", (s, p) => s.AddMoney(1)), ("boss wave", (s, p) => s.SkipToBossWave()), ("phase", (s, p) => s.SkipPhase()), ("map", (s, p) => s.ChangeMap()),
            ("sleep", (s, p) => s.DistractOne()), ("boss", (s, p) => s.OnlyBoss = "mop"), ("upgrades", (s, p) => s.AllUnlocked = true), ("record", (s, p) => p.ResetRecord()),
            ("find a cat", (s, p) => p.FindNext(data)), ("lose the cats", (s, p) => p.ResetCats()), ("reset a cat", (s, p) => p.Reset("basic_cat")), ("experience", (s, p) => p.Tamper())
        })
        {
            Progress progress = Progress.FromFile(new ProgressFile { version = Progress.CurrentVersion, troops = new TroopProgress[0], best = Ran(20, 9, 9), ranking = 1 }, data);
            for (int time = 0; time < 2; time++)
            {
                True(!progress.IsTampered, name + ": not yet");
                var session = new GameSession(data, 3, progress);
                press(session, progress);
                True(progress.IsTampered && progress.Best == null, name);
                while (!session.IsOver && session.State != SessionState.PhaseCleared)
                    session.Advance(1f);
                True(progress.Best == null, name + ": the run does not count");
                Progress read = Progress.FromFile(CloudTests.FileOf(CloudTests.TextOf(progress)), data);
                True(read.IsTampered, name + ": another device knows it");
                True(SaveCode.TryReadShort(SaveCode.WriteShort(progress.ToFile()), out ProgressFile file, out _) && file.tampered, name + ": the code too");
                progress.ResetAll();
            }
            Equal("False WithName", $"{progress.IsTampered} {progress.Ranking}", name + ": after erasing everything");
        }
    }

    public static void ProgressOfVersion9StartsOutOfTheRanking()
    {
        Progress read = Progress.FromFile(new ProgressFile { version = 9, wins = 2, tutorial = true, troops = new TroopProgress[0] }, Program.LoadGame());
        Equal("2 True False NotAsked none", $"{read.Wins} {read.HasSeenTutorial} {read.IsTampered} {read.Ranking} {(read.Best == null ? "none" : "some")}", "what it has");
        foreach ((int saved, RankingChoice choice) in new[] { (1, RankingChoice.WithName), (2, RankingChoice.Anonymous), (3, RankingChoice.Anonymous), (9, RankingChoice.NotAsked) })
            Equal(choice, Progress.FromFile(new ProgressFile { version = Progress.CurrentVersion, ranking = saved, troops = new TroopProgress[0] }, Program.LoadGame()).Ranking, "the \"no\" of the first 1.3 is anonymous: " + saved);
    }

    private static readonly SkinData[] TwoSkins =
    {
        new SkinData { id = "basic_cat_one", troop = "basic_cat" }, new SkinData { id = "basic_cat_two", troop = "basic_cat" }
    };

    public static void ACatWearsOnlyASkinThatThePlayerHas()
    {
        GameData data = Program.LoadGame();
        data.skins = TwoSkins;
        var progress = new Progress();
        string Worn() => progress.SkinOf("basic_cat", data)?.id;
        progress.Wear("basic_cat", TwoSkins[0], data);
        Equal(null, Worn(), "one that the player lacks");
        True(progress.AddSkin("basic_cat_one") && !progress.AddSkin("basic_cat_one") && progress.AddSkin("basic_cat_two"), "each one is new only once");
        Equal(null, Worn(), "winning it does not put it on");
        progress.Wear("stone_cat", TwoSkins[0], data);
        Equal(null, progress.SkinOf("stone_cat", data)?.id, "that of another cat");
        progress.Wear("basic_cat", TwoSkins[0], data);
        progress.Wear("basic_cat", TwoSkins[1], data);
        Equal("basic_cat_two", Worn(), "the last one");
        progress.AddSkin("of_a_later_version");
        progress = Progress.FromFile(CloudTests.FileOf(CloudTests.TextOf(progress)), data);
        Equal("basic_cat_two", Worn(), "it is saved");
        Equal("basic_cat_one,basic_cat_two,of_a_later_version", string.Join(",", progress.ToFile().skins), "nothing is lost");
        True(SaveCode.WriteShort(progress.ToFile()) == null, "the short code leaves the unknown one for the long one");
        progress.Wear("basic_cat", null, data);
        Equal(null, Worn(), "its own look again");
        progress.Wear("basic_cat", TwoSkins[0], data);
        progress.ResetAll();
        Equal("0 0", $"{progress.ToFile().skins.Length} {progress.ToFile().worn.Length}", "erasing everything");
    }

    public static void ProgressOfVersion10HasNoSkins()
    {
        GameData data = Program.LoadGame();
        var old = new ProgressFile { version = 10, wins = 3, record = 7, ranking = 1, best = Ran(20, 9, 9), troops = new[] { new TroopProgress { id = "basic_cat", experience = 40, upgrades = new[] { "1" } } } };
        ProgressFile read = Progress.FromFile(old, data).ToFile();
        Equal($"{Progress.CurrentVersion} 3 7 1 20 40 1 0 0",
            $"{read.version} {read.wins} {read.record} {read.ranking} {read.best.waves} {read.troops[0].experience} {read.troops[0].upgrades.Length} {read.skins.Length} {read.worn.Length}", "what it keeps");
    }

    /// <summary>Each skin has all the drawings that its cat changes with, and the events give skins that the game has.</summary>
    public static void EverySkinHasItsPictures()
    {
        GameData data = Program.LoadGame();
        True(data.skins.Length > 0, "there is one");
        foreach (SkinData skin in data.skins)
        {
            TroopData troop = data.Troop(skin.troop);
            string prefab = System.IO.File.ReadAllText(System.IO.Path.Combine(Program.Assets, "Resources", "Skins", skin.id + ".prefab"));
            foreach (string end in troop.upgrades.Select(u => "_" + u.Id).Concat(new[] { "", "_lids", "_gaze" }))
                True(prefab.Contains(SkinPicture(skin.id + end)), "the picture " + skin.id + end);
        }
        string events = ServerFile("events.js");
        MatchCollection given = Regex.Matches(events, @"number: (\d+), skin: '(\w+)', from: '([\dT:-]+)', to: '([\dT:-]+)', generation: (\d+)");
        True(given.Count > 0, "the events");
        foreach (Match match in given)
        {
            True(data.Skin(match.Groups[2].Value) != null, "the prize of the event " + match.Groups[1].Value);
        }
        Equal(data.run.generation, int.Parse(given[given.Count - 1].Groups[5].Value), "the last event is for the maps and the waves of now: if they change in the middle of it, its seed gives another run");
    }

    /// <summary>The guid of a picture of a skin, as the prefab has it.</summary>
    private static string SkinPicture(string name) =>
        Regex.Match(System.IO.File.ReadAllText(System.IO.Path.Combine(Program.Assets, "Resources", "Sprites", "Skins", name + ".png.meta")), "guid: ([0-9a-f]+)").Groups[1].Value;

    private static string ServerFile(string name) => System.IO.File.ReadAllText(System.IO.Path.Combine(Program.Assets, "..", "..", "Server", "src", name));

    /// <summary>Tomás: everybody plays with the same cats and upgrades, and it gives no experience and does not count for the ranking.</summary>
    public static void AnEventRunHasWhatItGivesAndLeavesNoTrace()
    {
        GameData data = Program.LoadGame();
        EventCat[] cats = { new EventCat { id = "basic_cat", upgrades = new[] { "4a", "3b" } }, new EventCat { id = "kite_cat", upgrades = new[] { "5c" } }, new EventCat { id = "of another version" } };
        var session = GameSession.ForEvent(data, 5, cats);
        True(session.IsEvent && session.IsPractice, "what it is");
        string UpgradesOf(string id) => string.Join(" ", data.Troop(id).upgrades.Where(u => session.Progress.IsUnlocked(data.Troop(id), u)).Select(u => u.Id).OrderBy(u => u, StringComparer.Ordinal));
        Equal("1 2 3a 3b 4a", UpgradesOf("basic_cat"), "the ones before come too");
        Equal("1 2 3c 4c 5c", UpgradesOf("kite_cat"), "a cat to find");
        Equal("", UpgradesOf("stone_cat"), "without upgrades");
        Equal("basic_cat float_cat kite_cat sick_cat stone_cat", string.Join(" ", data.troops.Where(session.Progress.Has).Select(t => t.id).OrderBy(t => t, StringComparer.Ordinal)), "the cats");
        True(!session.Progress.IsTampered, "as if the player had earned it");
        True(session.EventResult == null, "nothing yet");
        string before = CloudTests.TextOf(session.Progress);
        Cell cell = default;
        for (int x = 0; x < data.run.gridWidth; x++)
            for (int y = 0; y < data.run.gridHeight; y++)
                if (session.CanPlace(data.troops[0], new Cell(x, y)))
                    cell = new Cell(x, y);
        True(session.PlaceTroop(data.troops[0], cell) != null, "a cat");
        RunUntil(session, () => session.State == SessionState.Fighting, 60);
        Equal(1, session.EventResult.waves, "the first wave");
        while (!session.IsOver && session.State != SessionState.PhaseCleared)
            session.Advance(1f);
        True(session.EventResult.waves > 1, "how it ends");
        Equal(before, CloudTests.TextOf(session.Progress), "no trace");

        var other = GameSession.ForEvent(data, 5, cats);
        Equal(Describe(GameSession.ForEvent(data, 5, cats).Map), Describe(other.Map), "the same for everybody");
        other.AddMoney(1);
        RunUntil(other, () => other.State == SessionState.Fighting, 60);
        True(other.EventResult == null, "the buttons of development leave it out");
    }

    /// <summary>A mistake in what an event gives would only show once it is open.</summary>
    public static void TheEventsGiveWhatTheGameHas()
    {
        GameData data = Program.LoadGame();
        string list = ServerFile("events.js").Split("export const EVENTS = [")[1].Split("\n];")[0];
        var given = System.Text.RegularExpressions.Regex.Matches(list, @"(\w+_cat): \[([^\]]*)\]");
        True(given.Count > 0, "some cats");
        foreach (System.Text.RegularExpressions.Match cat in given)
        {
            TroopData type = Array.Find(data.troops, t => t.id == cat.Groups[1].Value);
            True(type != null, cat.Value);
            foreach (string id in cat.Groups[2].Value.Replace("'", "").Split(", "))
                True(type.upgrades.Any(u => u.Id == id), cat.Value);
        }
    }

    /// <summary>A run of an event is not for the ranking, so it is not the moment to talk about it.</summary>
    public static void OnlyARunOfTheRankingAsksHowToBeInIt()
    {
        GameData data = Program.LoadGame();
        var progress = new Progress();
        // As the menu does, which ends the run.
        GameSession Leave(GameSession session)
        {
            RunUntil(session, () => session.State == SessionState.Fighting, 60);
            session.Rank();
            return session;
        }
        True(!progress.AsksRanking(null), "nothing to show");
        GameSession inEvent = Leave(GameSession.ForEvent(data, 5, new EventCat[0]));
        True(!progress.AsksRanking(inEvent), "after the first one");
        GameSession normal = Leave(new GameSession(data, 5, progress));
        True(progress.AsksRanking(normal), "after a normal run");
        True(!progress.AsksRanking(inEvent), "after an event, even with a run in the ranking");
        True(progress.AsksRanking(null), "the next time");
        progress.Ranking = RankingChoice.Anonymous;
        True(!progress.AsksRanking(normal), "already answered");
    }

    /// <summary>The best run waits in the device until the server has it, and each one goes only once.</summary>
    public static void TheBestRunOfAnEventReachesTheServer()
    {
        RankingData ranking = Program.LoadGame().ranking;
        var kept = new Dictionary<string, string>();
        string Read(string key) => kept.TryGetValue(key, out string value) ? value : null;
        void Write(string key, string value) => kept[key] = value;
        int status = 200;
        var sent = new List<string>();
        var server = new CloudTests.FakeServer();
        var cloud = new CloudSync(Read, Write, (path, question, answered) =>
        {
            if (path != "/event-run")
            {
                server.Send(path, question, answered);
                return;
            }
            sent.Add($"{question.number}:{question.waves}/{question.points}/{question.money}");
            answered(status, new CloudMessage());
        }, "device");
        EventRuns Open() => new EventRuns(cloud, Read, Write, ranking);
        EventRuns runs = Open();
        runs.Add(1, Ran(5, 10, 10));
        True(!runs.IsPending, "without a name there is nobody to give it to");
        cloud.Create("Gato con botas", "{}", _ => { });
        runs.Add(1, null);
        runs.Add(1, Ran(0, 0, 300));
        True(!runs.IsPending, "without a wave there is nothing");

        status = 0;
        runs.Add(1, Ran(5, 10, 10));
        runs.Refresh();
        True(runs.IsPending, "without a connection");
        runs = Open();
        True(runs.IsPending, "after closing the game");
        status = 200;
        bool told = false;
        runs.Refresh(() => told = true);
        True(told && !runs.IsPending, "it arrives");
        runs.Add(1, Ran(4, 99, 99));
        runs.Refresh();
        Equal("1:5/10/10 1:5/10/10", string.Join(" ", sent), "a worse one does not go");
        runs.Add(1, Ran(5, 11, 10));
        runs.Refresh();
        runs.Add(2, Ran(1, 1, 1));
        status = 410;
        runs.Refresh();
        True(!Open().IsPending, "the event is over: it does not insist");
        Equal("1:5/11/10 2:1/1/1", string.Join(" ", sent.Skip(2)), "a better one does, and any of the next event");
        status = 429;
        runs.Add(3, Ran(2, 2, 2));
        runs.Refresh();
        True(runs.IsPending, "a busy server");
    }

    public static void TheServerOrdersTheRankingAsTheGame()
    {
        GameData data = Program.LoadGame();
        string code = System.IO.File.ReadAllText(System.IO.Path.Combine(Program.Assets, "..", "..", "Server", "src", "ranking.js"));
        Equal(data.ranking.waveWeight + " " + data.ranking.money, Regex.Match(code, @"WAVE = (\d+);").Groups[1].Value + " " + Regex.Match(code, @"MONEY = (\d+);").Groups[1].Value, "the weights");
        Equal(Limits.Write(data), System.IO.File.ReadAllText(System.IO.Path.Combine(Program.Assets, "..", "..", "Server", "src", "limits.js")), "the limits: make them again with --limits");
        (long points, long money)[] limits = Limits.Of(data);
        for (int seed = 1; seed <= 30; seed++)
        {
            long points = 0, money = data.run.startingMoney;
            for (int i = 0; i < 65; i++)
            {
                PhaseData phase = i < 40 ? data.phases[i / 10] : data.endless.phase;
                List<Spawn> spawns = i < 40
                    ? WaveGenerator.Create(data, phase, i % 10, new SeededRandom(seed, i), new SeededRandom(seed, i, 1))
                    : WaveGenerator.CreateEndless(data, i - 40, new SeededRandom(seed, i), new SeededRandom(seed, i, 1));
                foreach (Spawn spawn in spawns)
                {
                    points += data.ranking.PointsOf(new Enemy(spawn, new Point(0, 0))) + (spawn.Enemy.inside + (string.IsNullOrEmpty(spawn.Enemy.eggEnemy) ? 0 : 1)) * data.ranking.common;
                    money += spawn.Enemy.reward + (spawn.Enemy.inside > 0 ? spawn.Enemy.inside * data.Enemy(spawn.Enemy.insideEnemy).reward : 0) +
                        (string.IsNullOrEmpty(spawn.Enemy.eggEnemy) ? 0 : data.Enemy(spawn.Enemy.eggEnemy).reward);
                }
                money += i < 40 ? phase.waves[i % 10].reward : data.endless.WaveAt(i - 40).reward;
                True(points <= limits[i].points && money <= limits[i].money, $"wave {i + 1} of the seed {seed}: {points} {money} of {limits[i]}");
            }
        }
    }

    // ---- Statistics

    private static string Describe(Statistics statistics, GameData data) =>
        $"{statistics.Runs} runs; " + string.Join(" ", data.phases.Select(statistics.ClearedOf)) + $"; {statistics.FarthestPhase} {statistics.FarthestWave}; " +
        string.Join(" ", data.troops.Select(statistics.PlacedOf));

    public static void StatisticsCountWhatThePlayerDoes()
    {
        GameData data = WithUpgrades(Small(), "melee");
        TroopData type = data.Troop("melee");
        UpgradeData first = Array.Find(type.upgrades, u => u.Id == "1"), second = Array.Find(type.upgrades, u => u.Id == "2");
        var progress = new Progress();
        Statistics statistics = progress.Statistics;
        var session = new GameSession(data, 1, progress) { AllUnlocked = true };
        session.AddMoney(100000);
        int weakened = 0;
        session.EnemyWeakened += e => weakened++;
        Troop troop = session.PlaceTroop(type, new Cell(0, 4));
        True(troop != null && session.Upgrade(troop, first) && !session.Upgrade(troop, first), "bought once");
        Equal(0, statistics.Runs, "runs before the first wave");
        session.Sell(troop);
        troop = session.PlaceTroop(type, new Cell(0, 4));
        True(session.Upgrade(troop, first) && session.Upgrade(troop, second), "bought");
        True(session.PlaceTroop(type, new Cell(0, 4)) == null, "the cell is taken");
        for (int x = 1; x < 9; x++)
            session.PlaceTroop(type, new Cell(x, 4));
        RunUntil(session, () => session.State == SessionState.PhaseCleared || session.IsOver);
        Equal(SessionState.PhaseCleared, session.State, "state");
        Equal(1, statistics.Runs, "runs");
        Equal(10, statistics.PlacedOf(type), "placed, with the one that was sold");
        Equal("2 1", statistics.BoughtOf(type, first) + " " + statistics.BoughtOf(type, second), "upgrades");
        int counted = data.enemies.Sum(e => statistics.WeakenedOf(e, null) + data.variants.Sum(v => statistics.WeakenedOf(e, v)));
        True(weakened > 0 && counted == weakened, $"{counted} counted of {weakened} weakened");
        Equal(1, data.Bosses().Sum(b => statistics.WeakenedOf(b, null)), "bosses");
        Equal(1, statistics.ClearedOf(data.phases[0]), "phases cleared");
        Equal(data.phases[0].id + " " + data.phases[0].waves.Length, statistics.FarthestPhase + " " + statistics.FarthestWave, "farthest wave");

        // The next run does not get as far.
        session = new GameSession(data, 1, progress);
        RunUntil(session, () => session.State == SessionState.Fighting);
        Equal(2, statistics.Runs, "runs after another one");
        Equal(data.phases[0].waves.Length, statistics.FarthestWave, "farthest wave after another run");
        Equal(Describe(statistics, data), Describe(Progress.FromFile(progress.ToFile(), data).Statistics, data), "after saving");
        Equal(statistics.BoughtOf(type, first), Progress.FromFile(progress.ToFile(), data).Statistics.BoughtOf(type, first), "upgrades after saving");
    }

    public static void StatisticsTellTheVariantsApart()
    {
        GameData data = Program.LoadGame();
        var progress = new Progress();
        var session = new GameSession(data, 5, progress) { AllUnlocked = true };
        var seen = new Dictionary<string, int>();
        session.EnemyWeakened += e => seen[e.Data.id + "/" + e.Variant?.id] = seen.GetValueOrDefault(e.Data.id + "/" + e.Variant?.id) + 1;
        TroopData type = data.Troop("stone_cat");
        // In the park there are birds too.
        for (int phase = 0; phase < 2; phase++)
        {
            session.SkipPhase();
            session.StartNextPhase();
        }
        session.AddMoney(1000000);
        for (int x = 0; x < data.run.gridWidth; x++)
            for (int y = 0; y < data.run.gridHeight; y++)
            {
                Troop troop = session.PlaceTroop(type, new Cell(x, y));
                foreach (string id in new[] { "1", "2", "3a", "4a", "5a" })
                    if (troop != null)
                        session.Upgrade(troop, Array.Find(type.upgrades, u => u.Id == id));
            }
        RunUntil(session, () => session.State == SessionState.PhaseCleared || session.IsOver);
        Statistics statistics = progress.Statistics;
        foreach (EnemyData enemy in data.CommonEnemies().Concat(data.Bosses()))
            foreach (VariantData variant in data.VariantsOf(enemy).Append(null))
                Equal(seen.GetValueOrDefault(enemy.id + "/" + variant?.id), statistics.WeakenedOf(enemy, variant), enemy.id + "/" + variant?.id);
        foreach (EnemyData enemy in data.CommonEnemies())
            Equal(seen.Where(s => s.Key.StartsWith(enemy.id + "/")).Sum(s => s.Value), statistics.WeakenedOf(enemy), "all of " + enemy.id);
        True(new[] { "mouse/", "trench_coat/", "coat_mouse/", "pigeon/", "hamster/", "hamster/tough", "duck/", "duck/high" }.All(seen.ContainsKey), "too few kinds: " + string.Join(" ", seen.Keys));
        Equal("mouse bird trench_coat coat_mouse pigeon hamster duck vole hen chick", string.Join(" ", data.CommonEnemies().Select(e => e.id)), "common enemies");
        Equal("robot_vacuum poodle mop toy_car garbage_truck courier loud_car pedestrian crow kid bulldog dog_catcher wolf scarecrow tractor bear", string.Join(" ", data.Bosses().Select(e => e.id)), "bosses");
        Equal("tough fast; tough fast high; tough fast; ; tough fast high; tough fast; tough fast high; tough fast; tough fast high; ", string.Join("; ", data.CommonEnemies().Select(e => string.Join(" ", data.VariantsOf(e).Select(v => v.id)))), "variants");
    }

    public static void TheEndlessModeCountsForTheStatistics()
    {
        GameData data = Small(health: 1000);
        var progress = new Progress();
        GameSession session = StartEndless(data, progress);
        RunUntil(session, () => session.IsOver);
        Equal(data.endless.phase.id + " " + progress.Record, progress.Statistics.FarthestPhase + " " + progress.Statistics.FarthestWave, "farthest wave");
        True(data.phases.All(p => progress.Statistics.ClearedOf(p) == 1), "phases cleared");
    }

    public static void ChosenSeedsLeaveNoStatistics()
    {
        GameData data = WithUpgrades(Small(health: 1000), "melee");
        var progress = new Progress();
        GameSession session = StartEndless(data, progress, true);
        session.AllUnlocked = true;
        session.AddMoney(1000);
        TroopData type = data.Troop("melee");
        Troop troop = session.PlaceTroop(type, new Cell(0, 4));
        True(troop != null && session.Upgrade(troop, type.upgrades[0]), "a troop with an upgrade");
        RunUntil(session, () => session.IsOver);
        StatisticsFile file = progress.ToFile().statistics;
        Equal("0 0 0 0 0 0", $"{file.runs} {file.phases.Length} {file.placed.Length} {file.upgrades.Length} {file.weakened.Length} {file.farthestWave}", "what is saved");
    }

    public static void ProgressOfVersion4StartsTheStatisticsWithWhatIsKnown()
    {
        GameData data = Program.LoadGame();
        ProgressFile Old(int wins, int record) => new ProgressFile
        {
            version = 4, wins = wins, record = record, cats = new[] { "kite_cat" }, entries = new[] { new PhaseEntries { phase = "park", count = 7 } },
            troops = new[] { new TroopProgress { id = "basic_cat", experience = 55, upgrades = new[] { "1" } } },
            // What JsonUtility leaves when the file has none.
            statistics = new StatisticsFile()
        };
        Progress read = Progress.FromFile(Old(3, 14), data);
        Equal("3 runs; 3 3 3 3; night 14; 0 0 0 0 0 0 0 0 0 0", Describe(read.Statistics, data), "with wins and a record");
        TroopData basic = data.Troop("basic_cat");
        Equal("55 True True 7 3 14", $"{read.ExperienceOf("basic_cat")} {read.IsUnlocked(basic, basic.upgrades[0])} {read.Has(data.Troop("kite_cat"))} {read.EntriesTo("park")} {read.Wins} {read.Record}", "the rest");
        Equal("1 runs; 1 1 1 1; countryside 10; 0 0 0 0 0 0 0 0 0 0", Describe(Progress.FromFile(Old(1, 0), data).Statistics, data), "with one win");
        Equal("0 runs; 0 0 0 0;  0; 0 0 0 0 0 0 0 0 0 0", Describe(Progress.FromFile(Old(0, 0), data).Statistics, data), "without wins");
        Equal("3 runs; 3 3 3 3; night 14; 0 0 0 0 0 0 0 0 0 0", Describe(Progress.FromFile(read.ToFile(), data).Statistics, data), "not converted twice");
        read.ResetAll();
        Equal("0 runs; 0 0 0 0;  0; 0 0 0 0 0 0 0 0 0 0", Describe(read.Statistics, data), "after the reset for development");
    }

    // ---- The common enemies of 0.7.5

    /// <summary>One wave without a boss, in which only this enemy comes.</summary>
    private static GameData WithCommon(EnemyData enemy, int points = 1, params TroopData[] troops)
    {
        GameData data = WithoutBoss(With(Small(enemies: points, waves: 1, phases: 1), troops));
        enemy.id = "new";
        enemy.reward = 10;
        enemy.escapeCount = Math.Max(1, enemy.escapeCount);
        data.enemies = data.enemies.Append(enemy).ToArray();
        data.phases[0].enemies = new[] { new EnemyWeight { enemy = "new", weight = 1 } };
        return data;
    }

    private static EnemyData Coat(float health = 5) => new EnemyData { health = health, speed = 1, inside = 3, insideEnemy = "mouse", insideGap = 0.5f, points = 3, escapeCount = 3 };
    private static EnemyData Hamster() => new EnemyData { health = 1000, speed = 1, rollSpeed = 2.2f, rollTime = 4 };
    private static EnemyData Duck() => new EnemyData { health = 1000, speed = 1, slippery = true };
    private static EnemyData Vole(float health = 1000) => new EnemyData { health = health, speed = 1, burrowLength = 3, burrowFree = 5 };
    private static EnemyData Hen(float health = 1000) => new EnemyData { health = health, speed = 1, eggEnemy = "mouse", eggTime = 3, eggFrom = 0.25f, eggTo = 0.6f };

    private static Enemy WaitForOne(GameSession session)
    {
        RunUntil(session, () => session.Enemies.Count > 0);
        return session.Enemies[0];
    }

    /// <summary>In every wave, and not only on average.</summary>
    public static void EachPhaseHasItsShareInEveryWave()
    {
        GameData data = Program.LoadGame();
        string OriginOf(Spawn spawn) => data.phases.First(p => p.enemies.Any(e => e.enemy == spawn.Enemy.id)).id;
        void Check(PhaseData phase, string expected, IEnumerable<Spawn> wave, string what)
        {
            List<Spawn> all = Appearances(wave.Where(s => !s.IsBoss));
            string[] shares = expected.Split(' ');
            for (int i = 0; i < data.phases.Length; i++)
            {
                Spawn[] own = all.Where(s => OriginOf(s) == data.phases[i].id).ToArray();
                float share = i < shares.Length ? int.Parse(shares[i]) / 100f : 0f;
                // The last points of a wave may not be enough for the enemy that was next.
                True(Math.Abs(own.Length - share * all.Count) <= (share == 0f ? 0f : 2f), $"{what}: {own.Length} of {all.Count} from {data.phases[i].id}");
                int first = own.Count(s => s.Enemy.id == data.phases[i].enemies[0].enemy);
                True(Math.Abs(first * 2 - own.Length) <= 3, $"{what}: {first} of {own.Length} are {data.phases[i].enemies[0].enemy}");
            }
        }
        string[] mixes = { "100", "30 70", "15 15 70", "10 10 10 70" };
        for (int p = 0; p < 4; p++)
            for (int wave = 0; wave < 10; wave++)
                for (int seed = 0; seed < 20; seed++)
                    Check(data.phases[p], mixes[p], WaveGenerator.Create(data, data.phases[p], wave, new SeededRandom(seed, wave), new SeededRandom(seed)), $"{data.phases[p].id} {wave + 1}, seed {seed}");
        foreach (int wave in new[] { 0, 9, 24 })
            for (int seed = 0; seed < 10; seed++)
                Check(data.endless.phase, "25 25 25 25", WaveGenerator.CreateEndless(data, wave, new SeededRandom(seed, wave), new SeededRandom(seed)), $"endless {wave + 1}, seed {seed}");
    }

    public static void OnlyTheEnemiesOfThePhaseAreVariants()
    {
        GameData data = Program.LoadGame();
        int pigeons = 0, flyers = 0, streets = 0;
        for (int p = 0; p < 4; p++)
            for (int wave = 0; wave < 10; wave++)
                for (int seed = 0; seed < 40; seed++)
                {
                    PhaseData phase = data.phases[p];
                    List<Spawn> common = Appearances(WaveGenerator.Create(data, phase, wave, new SeededRandom(seed, wave), new SeededRandom(seed)).Where(s => !s.IsBoss));
                    foreach (Spawn spawn in common.Where(s => s.Variant != null))
                    {
                        True(phase.enemies.Any(e => e.enemy == spawn.Enemy.id), spawn.Enemy.id + " " + spawn.Variant.id + " in " + phase.id);
                        True(p > 0 || !spawn.Variant.fliesHigh, "someone flies high in the house");
                    }
                    if (p != 1)
                        continue;
                    streets++;
                    pigeons += common.Count(s => s.Enemy.id == "pigeon");
                    flyers += common.Count(s => s.Variant != null && s.Variant.fliesHigh);
                }
        True(flyers > 0 && flyers < pigeons / 20 && flyers < streets / 4, $"{flyers} high flocks out of {pigeons}, in {streets} waves of the street");

        var seen = new HashSet<string>();
        for (int wave = 0; wave < 20; wave++)
            for (int seed = 0; seed < 10; seed++)
                seen.UnionWith(WaveGenerator.CreateEndless(data, wave, new SeededRandom(seed, wave), new SeededRandom(seed)).Where(s => !s.IsBoss && s.Variant != null).Select(s => s.Enemy.id + "/" + s.Variant.id));
        Equal("bird/fast bird/high bird/tough duck/fast duck/high duck/tough hamster/fast hamster/tough hen/fast hen/high hen/tough mouse/fast mouse/tough " +
            "pigeon/fast pigeon/high pigeon/tough trench_coat/fast trench_coat/tough vole/fast vole/tough", string.Join(" ", seen.OrderBy(s => s, StringComparer.Ordinal)), "variants of the endless mode");
    }

    public static void ACoatLetsOutThreeMice()
    {
        GameData data = WithCommon(Coat(), 3);
        data.enemies[0].health = 1000;
        var session = new GameSession(data, 1);
        int money = 0;
        Enemy coat = WaitForOne(session);
        Equal(1, session.Enemies.Count, "one coat for three points");
        session.PlaceTroop(data.Troop("melee"), new Cell(10, 6));
        session.EnemyWeakened += e => money += e.Data.reward;
        RunUntil(session, () => !coat.IsActive);
        float at = coat.Distance;
        Equal(10, money, "reward of the coat");
        session.Advance(GameSession.Step);
        Equal("mouse mouse mouse", string.Join(" ", session.Enemies.Select(e => e.Data.id)), "what comes out");
        True(session.Enemies.All(e => e.Variant == null && Math.Abs(e.Distance - at) < 0.6f), "where they come out");
        float[] places = session.Enemies.Select(e => e.Distance).OrderBy(d => d).ToArray();
        Near(0.5f, places[1] - places[0], 0.01f, "apart");
        Near(0.5f, places[2] - places[1], 0.01f, "apart");
        Equal(SessionState.Fighting, session.State, "the wave ended with mice left");
        RunUntil(session, () => session.State != SessionState.Fighting);
        Equal(3, session.Escaped, "the three escape one by one");
    }

    public static void AWholeCoatCountsAsThreeAndGivesNothing()
    {
        GameData data = WithCommon(Coat(1000), 3);
        var session = new GameSession(data, 1);
        RunUntil(session, () => session.State != SessionState.Fighting && session.Escaped > 0);
        Equal(3, session.Escaped, "escaped");
        data = Program.LoadGame();
        Equal(data.Enemy("mouse").health / 2, data.Enemy("coat_mouse").health, "health of the mice of the coat");
        Equal(data.Enemy("mouse").speed, data.Enemy("coat_mouse").speed, "their speed");
        Equal(data.Enemy("mouse").reward * 3, data.Enemy("trench_coat").reward + 3 * data.Enemy("coat_mouse").reward, "three points give the money of three");
    }

    public static void PigeonsComeInAFlock()
    {
        GameData data = WithCommon(new EnemyData { health = 1000, speed = 1, points = 2, flock = 4, flockGap = 0.2f }, 4);
        data.phases[0].waves[0].variantChance = 1;
        data.phases[0].waves[0].points = 6;
        data.variants[0].points = 2;
        List<Spawn> wave = WaveGenerator.Create(data, data.phases[0], 0, new Random(3), new Random(3));
        Equal(0, wave.Count % 4, "whole flocks");
        for (int i = 0; i < wave.Count; i++)
        {
            Equal(wave[i / 4 * 4].Variant, wave[i].Variant, "variant of the flock");
            True(i % 4 == 0 || Math.Abs(wave[i].Delay - 0.2f) < 0.001f, "close together");
        }
        var session = new GameSession(data, 1);
        RunUntil(session, () => session.State != SessionState.Fighting && session.Escaped > 0);
        Equal(wave.Count % 4, session.Escaped % 4, "each one counts");
        True(session.Escaped >= 8, "escaped: " + session.Escaped);
    }

    public static void TheHamsterRollsFasterUntilItIsHit()
    {
        GameData data = WithCommon(Hamster());
        var session = new GameSession(data, 1);
        Enemy hamster = WaitForOne(session);
        float SpeedNow()
        {
            float from = hamster.Distance;
            session.Advance(GameSession.Step);
            return (hamster.Distance - from) / GameSession.Step;
        }
        Near(1f, SpeedNow(), 0.05f, "when it comes in");
        session.Advance(2);
        Near(1.6f, SpeedNow(), 0.05f, "half way");
        session.Advance(3);
        Near(2.2f, SpeedNow(), 0.02f, "the most");
        hamster.Burn(1, 1, 0);
        session.Advance(0.5f);
        Near(2.2f, SpeedNow(), 0.02f, "a burn does not stop it");
        session.PlaceTroop(data.Troop("thrower"), new Cell((int)hamster.Position.X, 6));
        float health = hamster.Health;
        RunUntil(session, () => hamster.Health < health - 1);
        Near(1f, SpeedNow(), 0.05f, "after a hit");
    }

    public static void NothingSlowsOrWetsTheDuck()
    {
        GameData data = WithCommon(Duck(), 1, Ufo());
        data.Troop("slower").stainRadius = 0.5f;
        data.Troop("slower").stainTime = 6;
        data.Troop("slower").stainTargets = 4;
        (data.Troop("melee").wet, data.Troop("melee").wetTime) = (0.5f, 3);
        var session = new GameSession(data, 1);
        int shrugs = 0;
        Enemy duck = WaitForOne(session);
        session.EnemyShruggedOff += e => shrugs++;
        session.PlaceTroop(data.Troop("slower"), new Cell(6, 6));
        session.PlaceTroop(data.Troop("melee"), new Cell(9, 6));
        float from = duck.Distance;
        for (float t = 0; t < 14; t += GameSession.Step)
        {
            session.Advance(GameSession.Step);
            True(!duck.IsSlowed && !duck.IsWet, "slowed or wet");
        }
        Near(14f, duck.Distance - from, 0.1f, "cells in 14 seconds");
        True(shrugs > 0, "no drops");
        True(duck.Health < 1000 && duck.Health % 3 == 1, "it takes the plain damage: " + duck.Health);
        // The rest does work on it.
        Troop ufo = session.PlaceTroop(data.Troop("ufo"), new Cell(17, 7));
        True(ufo != null, "no place for the UFO");
        RunUntil(session, () => duck.IsLifted);
        duck.Hurry(0.3f, 1);
        True(duck.IsHurried, "a howl hurries it");
    }

    public static void TheDuckLeavesTheStainForTheOthers()
    {
        GameData data = WithCommon(Duck());
        TroopData slower = data.Troop("slower");
        (slower.stainRadius, slower.stainTime, slower.stainTargets) = (30, 100, 4);
        var session = new GameSession(data, 1);
        WaitForOne(session);
        session.PlaceTroop(slower, new Cell(3, 6));
        RunUntil(session, () => session.Stains.Count > 0);
        session.Advance(2);
        Equal(4, session.Stains[0].TargetsLeft, "targets that it has left");
    }

    public static void TheVoleGoesOnceUnderTheGround()
    {
        var places = new HashSet<float>();
        for (int seed = 0; seed < 40; seed++)
        {
            var session = new GameSession(WithCommon(Vole()), seed);
            float from = -1, to = -1;
            int times = 0;
            session.EnemyBurrowed += e => (from, times) = (e.Distance, times + 1);
            session.EnemySurfaced += e => to = e.Distance;
            Enemy vole = WaitForOne(session);
            RunUntil(session, () => !vole.IsActive);
            Equal(1, times, "times");
            Near(3f, to - from, 0.05f, "cells under the ground");
            True(from >= 1f && to <= session.Route.Goal - 5 + 0.05f, $"from {from} to {to}, with the food at {session.Route.Goal}");
            places.Add(from);
            var again = new GameSession(WithCommon(Vole()), seed);
            float same = -1;
            again.EnemyBurrowed += e => same = e.Distance;
            RunUntil(again, () => same >= 0);
            Equal(from, same, "the same seed gives another place");
        }
        True(places.Count > 30, "always in the same place");
    }

    public static void NothingHitsTheVoleUnderTheGround()
    {
        GameData data = WithCommon(Vole(), 1, Laser(), Ufo(), Bowling());
        data.Troop("laser").range = 30;
        var session = new GameSession(data, 1);
        Enemy vole = WaitForOne(session);
        Troop laser = session.PlaceTroop(data.Troop("laser"), new Cell(2, 3));
        foreach (string id in new[] { "melee", "thrower", "bowling" })
            for (int x = 1; x < 20; x += 3)
                session.PlaceTroop(data.Troop(id), new Cell(x + (id == "melee" ? 0 : id == "thrower" ? 1 : 2), 6));
        session.PlaceTroop(data.Troop("ufo"), new Cell(10, 8));
        RunUntil(session, () => vole.IsUnderground);
        float health = vole.Health;
        True(health < 1000, "nobody attacked it before");
        while (true)
        {
            session.Advance(GameSession.Step);
            if (!vole.IsUnderground)
                break;
            Equal(health, vole.Health, "health under the ground");
            True(!vole.IsLifted && !laser.PointedAt.Contains(vole), "the UFO or the laser has it");
        }
        // It can be attacked again.
        RunUntil(session, () => vole.Health < health);
    }

    public static void TheLaserStartsAgainAfterTheVoleComesOut()
    {
        GameData data = WithCommon(Vole(), 1, Laser());
        data.Troop("laser").range = 30;
        var session = new GameSession(data, 1);
        Enemy vole = WaitForOne(session);
        session.PlaceTroop(data.Troop("laser"), new Cell(10, 6));
        float before = vole.Health, last = 0;
        RunUntil(session, () =>
        {
            if (vole.Health < before)
                (last, before) = (before - vole.Health, vole.Health);
            return vole.IsUnderground;
        });
        RunUntil(session, () => !vole.IsUnderground);
        RunUntil(session, () => vole.Health < before);
        True(last > 1.2f, "the first time it did not go up: " + last);
        Near(1f, before - vole.Health, 0.05f, "first hit after it comes out");
    }

    public static void OnlyAnAbilityThatWasAlreadyGoingReachesTheVole()
    {
        GameSession Make(out Troop cat, out Enemy vole)
        {
            GameData data = WithCommon(Vole());
            data.troops[1].upgrades = WithUpgrades(Small(), "thrower", new StatChange { stat = "ability", text = "bomb" }).Troop("thrower").upgrades;
            data.abilities = new[] { new AbilityData { id = "bomb", aim = "everyone", cooldown = 15 } };
            var session = new GameSession(data, 1);
            cat = PlaceUpgraded(session, data.Troop("thrower"), new Cell(0, 0));
            vole = WaitForOne(session);
            return session;
        }
        GameSession session = Make(out Troop cat, out Enemy vole);
        RunUntil(session, () => vole.IsUnderground);
        float health = vole.Health;
        session.UseAbility(cat);
        RunUntil(session, () => !vole.IsUnderground);
        Equal(health, vole.Health, "health after an ability used while it was under the ground");

        // Used just before it goes in, what is in the air still lands.
        float at = vole.Distance - 3;
        session = Make(out cat, out vole);
        RunUntil(session, () => vole.Distance > at - 0.15f);
        health = vole.Health;
        True(session.UseAbility(cat), "refused");
        RunUntil(session, () => vole.IsUnderground);
        RunUntil(session, () => !vole.IsUnderground);
        True(vole.Health < health, "it did not land");
    }

    public static void TheHenLaysOneEggAndAChickComesOut()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            GameData data = WithCommon(Hen());
            data.enemies[0].speed = 0.1f;
            var session = new GameSession(data, seed);
            Enemy hen = WaitForOne(session);
            RunUntil(session, () => session.Eggs.Count > 0);
            float share = hen.Distance / session.Route.Goal;
            True(share > 0.24f && share < 0.61f, "it lays at " + share);
            Point place = session.Eggs[0].Position;
            True(!session.Eggs[0].Falls, "it falls");
            float seconds = 0;
            RunUntil(session, () => { seconds += GameSession.Step; return session.Eggs.Count == 0; });
            Near(3f, seconds, 0.1f, "seconds until it opens");
            Enemy chick = session.Enemies.Single(e => e != hen);
            True(chick.Data.id == "mouse" && chick.Variant == null && chick.Position.DistanceTo(place) < 0.1f, "what comes out");
            RunUntil(session, () => !hen.IsActive);
            Equal(1, session.Enemies.Count(e => e.IsActive), "one egg");
        }
    }

    public static void TheWaveWaitsForTheEgg()
    {
        GameData data = WithCommon(Hen());
        data.enemies[0].speed = 3;
        data.enemies[2].eggTime = 60;
        var session = new GameSession(data, 1);
        Enemy hen = WaitForOne(session);
        RunUntil(session, () => !hen.IsActive);
        session.Advance(5);
        Equal(SessionState.Fighting, session.State, "it ended with an egg left");
        Equal(1, session.Eggs.Count, "eggs");
        RunUntil(session, () => session.State != SessionState.Fighting);
        Equal(2, session.Escaped, "the hen and the chick");
    }

    public static void AWeakenedHenLaysNoEgg()
    {
        GameData data = WithCommon(Hen(1));
        var session = new GameSession(data, 1);
        WaitForOne(session);
        int eggs = 0;
        session.PlaceTroop(data.Troop("thrower"), new Cell(1, 6));
        RunUntil(session, () => { eggs += session.Eggs.Count; return session.State != SessionState.Fighting; });
        Equal(0, eggs + session.Escaped, "eggs and escaped");
    }

    public static void TheEggOfAHighHenFallsToTheRoad()
    {
        GameData data = WithCommon(Hen());
        data.variants = new[] { new VariantData { id = "high", health = 1, speed = 1, size = 1, points = 1, fliesHigh = true } };
        data.phases[0].highShare = 1;
        data.phases[0].waves[0].variantChance = 1;
        var session = new GameSession(data, 1);
        Enemy hen = WaitForOne(session);
        True(hen.FliesHigh, "it does not fly");
        RunUntil(session, () => session.Eggs.Count > 0);
        True(session.Eggs[0].Falls, "it does not fall");
        RunUntil(session, () => session.Eggs.Count == 0);
        True(!session.Enemies.Single(e => e != hen).FliesHigh, "the chick flies");
    }

    /// <summary>Pushes, the UFO, a howl and a truck.</summary>
    public static void TheNewEnemiesGetOnWithTheRest()
    {
        // The UFO: a hamster starts its roll again, and a coat in the air lets the mice out where it would land.
        GameData data = WithCommon(Hamster(), 1, Ufo());
        var session = new GameSession(data, 1);
        Enemy hamster = WaitForOne(session);
        session.Advance(5);
        Equal(1f, hamster.Roll, "roll");
        session.PlaceTroop(data.Troop("ufo"), new Cell(10, 7));
        RunUntil(session, () => hamster.IsLifted);
        RunUntil(session, () => !hamster.IsLifted);
        True(hamster.Roll < 0.1f, "roll after the UFO: " + hamster.Roll);

        // A howl also hurries whoever is under the ground, and it still covers three cells.
        session = new GameSession(WithCommon(Vole()), 1);
        Enemy vole = WaitForOne(session);
        RunUntil(session, () => vole.IsUnderground);
        float from = vole.Distance;
        vole.Hurry(0.3f, 1);
        session.Advance(1);
        Near(1.3f, vole.Distance - from, 0.05f, "a cell and a bit");
        RunUntil(session, () => !vole.IsUnderground);
        Near(3f, vole.Distance - from, 0.05f, "cells under the ground");

        // A truck still leaves plain mice, and a push moves a duck back.
        data = Program.LoadGame();
        Equal("mouse", data.Enemy("garbage_truck").bagEnemy, "what a truck carries");
        data = WithCommon(Duck());
        TroopData melee = data.Troop("melee");
        (melee.push, melee.pushInterval, melee.range) = (0.3f, 1, 30);
        session = new GameSession(data, 1);
        Enemy duck = WaitForOne(session);
        session.PlaceTroop(melee, new Cell(10, 6));
        bool back = false;
        float last = duck.Distance;
        RunUntil(session, () => { back |= duck.Distance < last; last = duck.Distance; return back; }, 20);
    }

    public static void EachEnemyIsAnnouncedOnceAndItIsSaved()
    {
        GameData data = Program.LoadGame();
        var progress = new Progress();
        Equal("True False True", $"{progress.MeetEnemy("mouse")} {progress.MeetEnemy("mouse")} {progress.MeetEnemy("bird")}", "first time");
        ProgressFile file = progress.ToFile();
        Progress read = Progress.FromFile(file, data);
        Equal("False True", $"{read.MeetEnemy("bird")} {read.MeetEnemy("duck")}", "after saving");
        read.ResetAll();
        True(read.MeetEnemy("mouse"), "after the reset for development");
        // All have a notice but the ones that come out of another.
        Equal("coat_mouse chick", string.Join(" ", data.CommonEnemies().Where(e => string.IsNullOrEmpty(e.detailKey)).Select(e => e.id)), "without a notice");
        // In the first wave of a new player, in the house, both come.
        var session = new GameSession(data, 1);
        var seen = new HashSet<string>();
        session.EnemyAppeared += e => seen.Add(e.Data.id);
        RunUntil(session, () => session.State == SessionState.Fighting);
        RunUntil(session, () => session.State != SessionState.Fighting);
        Equal("bird mouse", string.Join(" ", seen.OrderBy(s => s)), "first wave");
    }

    public static void ProgressOfVersion6KnowsWhomItWeakened()
    {
        GameData data = Program.LoadGame();
        var older = new ProgressFile
        {
            version = 6, wins = 1, record = 3, bosses = new[] { "mop" },
            troops = new[] { new TroopProgress { id = "basic_cat", experience = 9, upgrades = new[] { "1" } } },
            statistics = new StatisticsFile { runs = 4, weakened = new[] { new Tally { id = "mouse", count = 5 } } }
        };
        Progress read = Progress.FromFile(older, data);
        Equal("9 1 3 4 False", $"{read.ExperienceOf("basic_cat")} {read.Wins} {read.Record} {read.Statistics.Runs} {read.MeetBoss("mop")}", "what it had");
        Equal("False True True", $"{read.MeetEnemy("mouse")} {read.MeetEnemy("bird")} {read.MeetEnemy("duck")}", "enemies to announce");
    }

    public static void TheStatisticsOnlyShowWhatIsDiscovered()
    {
        GameData data = Program.LoadGame();
        EnemyData mouse = data.Enemy("mouse"), duck = data.Enemy("duck");
        VariantData tough = data.variants.First(v => v.id == "tough");
        var fresh = new Progress();
        True(data.CommonEnemies().All(e => data.VariantsOf(e).Append(null).All(v => !fresh.HasDiscovered(e, v))), "a new player knows an enemy");
        True(data.Bosses().All(b => !fresh.HasDiscoveredBoss(b)), "a new player knows a boss");

        // Seeing a common enemy is not enough, but seeing a boss is. Each kind goes on its own.
        fresh.MeetEnemy("mouse");
        fresh.MeetBoss("mop");
        True(!fresh.HasDiscovered(mouse, null), "it was only seen");
        Equal("mop", string.Join(" ", data.Bosses().Where(fresh.HasDiscoveredBoss).Select(b => b.id)), "bosses");
        fresh.Statistics.AddWeakened(new Enemy(new Spawn(mouse, tough, data.phases[0].waves[0], data.phases[0], 0), new Point(0, 0)));
        True(fresh.HasDiscovered(mouse, tough) && !fresh.HasDiscovered(mouse, null) && !fresh.HasDiscovered(duck, tough), "kinds");
        Progress read = Progress.FromFile(fresh.ToFile(), data);
        True(read.HasDiscovered(mouse, tough) && read.HasDiscoveredBoss(data.Enemy("mop")), "after saving");

        // What the player already had: before version 6, only the bosses that were weakened are known.
        foreach (int version in new[] { 5, 6 })
        {
            Progress older = Progress.FromFile(new ProgressFile
            {
                version = version, troops = new TroopProgress[0], bosses = version < 6 ? null : new[] { "wolf" },
                statistics = new StatisticsFile { weakened = new[] { new Tally { id = "mouse", count = 5 }, new Tally { id = "robot_vacuum", count = 1 } } }
            }, data);
            True(older.HasDiscovered(mouse, null) && !older.HasDiscovered(mouse, tough), "enemies of version " + version);
            Equal(version < 6 ? "robot_vacuum" : "robot_vacuum wolf", string.Join(" ", data.Bosses().Where(older.HasDiscoveredBoss).Select(b => b.id)), "bosses of version " + version);
        }
    }

    private static string LayersOf(GameSession session) =>
        string.Join(" ", Enum.GetValues(typeof(MusicLayer)).Cast<MusicLayer>().Where(l => SoundRules.Plays(l, session)));

    public static void MusicLayersFollowTheRun()
    {
        Equal("Calm", LayersOf(null), "in the menu");
        var session = new GameSession(Small(waves: 1, phases: 2), 1);
        Equal("Calm", LayersOf(session), "while waiting");
        RunUntil(session, () => session.State == SessionState.Fighting);
        Equal("Calm Wave", LayersOf(session), "in a wave");
        RunUntil(session, () => session.Enemies.Any(e => e.IsBoss));
        Equal("Calm Wave Boss", LayersOf(session), "with a boss");
        session.SkipPhase();
        Equal("Calm", LayersOf(session), "after skipping the phase in the middle of the boss");
        session.StartNextPhase();
        Equal("Calm", LayersOf(session), "in the next phase");
        RunUntil(session, () => session.State == SessionState.Lost);
        Equal("Calm", LayersOf(session), "after losing, with the boss on the food");
    }

    public static void EachChangeOfTheRunHasItsEffect()
    {
        Equal(Effect.WaveStart, SoundRules.OfChange(SessionState.Waiting, SessionState.Fighting), "a wave starts");
        Equal(Effect.WaveCleared, SoundRules.OfChange(SessionState.Fighting, SessionState.Waiting), "a wave ends");
        Equal(Effect.PhaseCleared, SoundRules.OfChange(SessionState.Fighting, SessionState.PhaseCleared), "a phase ends");
        Equal(Effect.Victory, SoundRules.OfChange(SessionState.Fighting, SessionState.Won), "the run is won");
        Equal(Effect.Defeat, SoundRules.OfChange(SessionState.Fighting, SessionState.Lost), "the run is lost");
        Equal(Effect.None, SoundRules.OfChange(SessionState.PhaseCleared, SessionState.Waiting), "the next phase starts");
        Equal(Effect.None, SoundRules.OfChange(SessionState.Won, SessionState.Waiting), "the endless mode starts");
        Equal(Effect.None, SoundRules.OfChange(SessionState.Waiting, SessionState.Waiting), "nothing changes");
    }

    public static void TheSameEffectWaitsALittle()
    {
        var limiter = new EffectLimiter(0.06f, 4, 16);
        True(limiter.TryPlay(Effect.Scratch, 10, 0.02, false), "the first one");
        True(!limiter.TryPlay(Effect.Scratch, 10.05, 0.02, false), "too soon, even if the first one has ended");
        True(limiter.TryPlay(Effect.Throw, 10.05, 0.02, false), "another effect does not wait");
        True(limiter.TryPlay(Effect.Scratch, 10.07, 0.02, false), "after the gap");
        True(limiter.TryPlay(Effect.DuckQuack, 11, 0.02, false, 2), "one with a gap of its own");
        True(!limiter.TryPlay(Effect.DuckQuack, 12.9, 0.02, false, 2) && limiter.TryPlay(Effect.Scratch, 12.9, 0.02, false), "too soon only for it");
        True(limiter.TryPlay(Effect.DuckQuack, 13.1, 0.02, false, 2), "after its own gap");
    }

    public static void EffectsHaveALimitButTheMomentsOfTheRunDoNot()
    {
        var limiter = new EffectLimiter(0.06f, 4, 6);
        for (int i = 0; i < 4; i++)
            True(limiter.TryPlay(Effect.Scratch, i * 0.1, 1, false), "scratch " + i);
        True(!limiter.TryPlay(Effect.Scratch, 0.5, 1, false), "a fifth equal one");
        True(limiter.TryPlay(Effect.Throw, 0.5, 1, false) && limiter.TryPlay(Effect.Laser, 0.5, 1, false), "others, up to six");
        True(!limiter.TryPlay(Effect.Splash, 0.5, 1, false), "a seventh one");
        True(limiter.TryPlay(Effect.Defeat, 0.5, 1, true) && limiter.TryPlay(Effect.Defeat, 0.5, 1, true), "a moment of the run");
        True(limiter.TryPlay(Effect.Scratch, 2, 1, false), "once they have ended");
    }

    public static void VolumeGoesFromSilenceToAll()
    {
        Equal(0f, SoundRules.GainOf(0), "at 0");
        Equal(1f, SoundRules.GainOf(100), "at 100");
        for (int i = 1; i <= 100; i++)
            True(SoundRules.GainOf(i) > SoundRules.GainOf(i - 1), "it grows at " + i);
    }

    public static void SceneHasEverySound()
    {
        GameData data = Program.LoadGame();
        string scene = Program.SceneAndPrefabs();
        string list = Regex.Match(scene, @"\n  sounds:\n((?:  - .*\n(?:    .*\n)*)+)").Groups[1].Value;
        var sounds = Regex.Matches(list, @"- effect: (\d+)\n    clip: \{fileID: 8300000, guid: (\w+), type: 3\}")
            .ToDictionary(m => (Effect)int.Parse(m.Groups[1].Value), m => m.Groups[2].Value);
        foreach (Effect effect in Enum.GetValues(typeof(Effect)).Cast<Effect>().Where(e => e != Effect.None))
        {
            string file = Regex.Replace(effect.ToString(), "(?<!^)([A-Z])", "_$1").ToLowerInvariant();
            True(sounds.TryGetValue(effect, out string guid) && guid == Program.GuidOfAudio("Effects/" + file), "the scene lacks the sound of " + effect);
        }

        HashSet<string> Ids(string field) => Regex.Matches(Regex.Match(scene, @"\n  " + field + @":\n((?:  - id: .*\n    effect: .*\n)+)").Groups[1].Value, @"id: (\w+)")
            .Select(m => m.Groups[1].Value).ToHashSet();
        // The one that helps the others does not attack, so it makes no sound.
        Equal(string.Join(" ", data.troops.Where(t => !t.IsSupport).Select(t => t.id).OrderBy(i => i)), string.Join(" ", Ids("attacks").OrderBy(i => i)), "cats with a sound");
        var bosses = data.Bosses().Select(b => b.id).ToHashSet();
        Equal(string.Join(" ", data.enemies.Select(e => e.id).Where(i => !bosses.Contains(i)).OrderBy(i => i)), string.Join(" ", Ids("weakened").OrderBy(i => i)), "common enemies with a sound");

        Equal(string.Join(" ", data.abilities.Select(a => a.id).OrderBy(i => i)), string.Join(" ", Ids("abilities").OrderBy(i => i)), "abilities with a sound");
        foreach (string id in Ids("hits"))
            True(data.troops.Any(t => t.id == id), "no cat " + id);
        foreach (string field in new[] { "appeared", "shruggedOff", "shoves" })
            foreach (string id in Ids(field))
                True(data.enemies.Any(e => e.id == id), "no enemy " + id);

        var loops = Regex.Matches(scene, @"- id: (\w+)\n    clip: \{fileID: 8300000, guid: (\w+), type: 3\}").ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        foreach ((string id, string file) in new[] { ("robot_vacuum", "vacuum_hum"), ("loud_car", "loud_car_beat"), ("tractor", "tractor_engine"), ("hamster", "hamster_roll") })
            True(data.Enemy(id) != null && loops[id] == Program.GuidOfAudio("Effects/" + file), "the scene lacks the sound of " + id);

        foreach (PhaseData phase in data.phases.Append(data.endless.phase))
        {
            foreach (string track in SoundRules.Tracks)
                True(Program.GuidOfAudio("Music/" + phase.id + track) != "", "no music of " + phase.id + track);
            True(Program.GuidOfAudio("Ambient/ambient_" + phase.id) != "", "no ambience of " + phase.id);
            True(Regex.IsMatch(scene, @"- id: " + phase.id + @"\n    beatsPerMinute: \d+\n"), "no beats of " + phase.id);
        }
    }

    /// <summary>What the watch finds until the run ends, as a list of effects. It looks once every few steps, as a frame does.</summary>
    private static List<Effect> Watched(GameSession session, Func<bool> done = null, SoundWatch watch = null)
    {
        watch ??= new SoundWatch(0.8f, 8);
        var heard = new List<Effect>(watch.Refresh(session, 0));
        RunUntil(session, () =>
        {
            heard.AddRange(watch.Refresh(session, GameSession.Step));
            return session.IsOver || done != null && done();
        });
        return heard;
    }

    private static int Count(List<Effect> heard, Effect effect) => heard.Count(e => e == effect);

    public static void WhatABossDoesSoundsOnceEachTime()
    {
        foreach ((EnemyData boss, Effect effect, int times) in new[]
        {
            (Poodle(), Effect.PoodleDash, 2), (Crow(), Effect.CrowFly, 3), (Bear(), Effect.BearEat, 3),
            (new EnemyData { umbrellas = 3, umbrellaTime = 3, umbrellaFree = 5 }, Effect.UmbrellaOpen, 3)
        })
            Equal(times, Count(Watched(new GameSession(Alone(WithBoss(boss)), 1)), effect), effect.ToString());
    }

    public static void TheBulldogBarksAtEachQuarterOfItsHealth()
    {
        var session = new GameSession(Alone(WithBoss(Bulldog())), 1);
        var watch = new SoundWatch(0.8f, 8);
        Enemy boss = WaitForBoss(session);
        int BarksAt(float health)
        {
            boss.Health = boss.MaxHealth * health;
            return Count(watch.Refresh(session, 0.1f).ToList(), Effect.BulldogBark);
        }
        Equal("0 0 1 0 1 0 1 0", string.Join(" ", new[] { 1f, 0.76f, 0.75f, 0.6f, 0.4f, 0.3f, 0.2f, 0.01f }.Select(BarksAt)), "barks");
        // A single hit goes through the three.
        var other = new GameSession(Alone(WithBoss(Bulldog())), 1);
        boss = WaitForBoss(other);
        session = other;
        Equal(1, BarksAt(0.1f), "after a hard hit");
    }

    public static void WhatIsLeftOnTheRoadSoundsWhenItFalls()
    {
        GameData data = Program.LoadGame();
        foreach ((string id, Effect effect) in new[] { ("garbage_truck", Effect.TruckBag), ("courier", Effect.ParcelDrop) })
        {
            data.Enemy(id).health = 1e9f;
            var session = new GameSession(data, 3) { OnlyBoss = id };
            session.SkipPhase();
            session.StartNextPhase();
            session.SkipToBossWave();
            var left = new HashSet<object>();
            List<Effect> heard = Watched(session, () =>
            {
                left.UnionWith(session.Bags);
                left.UnionWith(session.Parcels);
                return false;
            });
            True(left.Count > 1, id + " leaves too few");
            Equal(left.Count, Count(heard, effect), id);
        }
        Equal(1, Count(Watched(new GameSession(WithCommon(Hen()), 1)), Effect.EggLaid), "eggs");
    }

    public static void TheScarecrowWhispersWhenItReachesACatAndEverySoOften()
    {
        GameData data = Alone(WithBoss(Scarecrow()));
        data.run.startingMoney = 1000;
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("melee"), new Cell(8, 4));
        var watch = new SoundWatch(0.8f, 2);
        var times = new List<float>();
        float time = 0f, silenced = 0f;
        RunUntil(session, () =>
        {
            time += GameSession.Step;
            silenced += session.IsSilenced(session.Troops[0]) ? GameSession.Step : 0f;
            if (watch.Refresh(session, GameSession.Step).Contains(Effect.ScarecrowWhisper))
                times.Add(time);
            // The time of a pause does not count.
            True(!watch.Refresh(session, 0).Contains(Effect.ScarecrowWhisper), "a whisper in a pause");
            return session.IsOver;
        });
        Equal((int)Math.Ceiling(silenced / 2), times.Count, "whispers");
        for (int i = 1; i < times.Count; i++)
            Near(2, times[i] - times[i - 1], 0.05f, "between whispers");
    }

    public static void TheLastThreeSecondsOfTheWaitSound()
    {
        var session = new GameSession(Small(waves: 2), 1);
        Equal(3, Count(Watched(session, () => session.State == SessionState.Fighting), Effect.Countdown), "a wait");
        var watch = new SoundWatch(0.8f, 8);
        Equal(3, Count(Watched(session, () => session.WaveIndex == 1 && session.State == SessionState.Fighting, watch), Effect.Countdown), "the next one");

        GameData data = Small();
        var early = new GameSession(data, 1);
        Equal(1, Count(Watched(early, () => early.WaitTime < 2.5f), Effect.Countdown), "up to 2.5 seconds");
        early = new GameSession(data, 1);
        watch.Refresh(early, 0);
        early.PlaceTroop(data.Troop("melee"), new Cell(8, 4));
        Equal(0, Count(Watched(early, () => early.State == SessionState.Fighting, watch), Effect.Countdown), "a wave that comes early");
    }

    public static void DangerSoundsOnceInARun()
    {
        var watch = new SoundWatch(0.8f, 8);
        for (int run = 0; run < 2; run++)
        {
            var session = new GameSession(WithoutBoss(Small(enemies: 20, waves: 2, maxEscaped: 10)), 1);
            int escaped = -1;
            RunUntil(session, () =>
            {
                if (!watch.Refresh(session, GameSession.Step).Contains(Effect.Danger))
                    return session.IsOver;
                Equal(-1, escaped, "danger twice");
                escaped = session.Escaped;
                return false;
            });
            Equal(8, escaped, "escaped, in run " + run);
        }
        var lost = new GameSession(Alone(WithBoss(Poodle())), 1);
        Equal(0, Count(Watched(lost), Effect.Danger), "when the boss loses the run");
    }

    public static void TheEndOfThePhaseWaitsForTheBoss()
    {
        string At(SoundQueue queue, GameSession session, double time) => string.Join(" ", queue.Refresh(session, time));
        var session = new GameSession(Small(), 1);
        foreach ((SessionState end, string effect) in new[] { (SessionState.PhaseCleared, "PhaseCleared"), (SessionState.Won, "Victory") })
        {
            var queue = new SoundQueue(1.2f, 1.5f);
            At(queue, session, 1);
            queue.BossWeakened(10);
            queue.Change(SessionState.Fighting, end, false, 10);
            Equal("", At(queue, session, 10) + At(queue, session, 11.1), "at first");
            Equal(effect, At(queue, session, 11.3), "later");
            Equal("", At(queue, session, 12), "only once");
            queue.Change(SessionState.Fighting, end, false, 20);
            Equal(effect, At(queue, session, 20), "without a boss");
        }

        var endless = new SoundQueue(1.2f, 1.5f);
        At(endless, session, 1);
        endless.BossWeakened(10);
        endless.Change(SessionState.Fighting, SessionState.Waiting, false, 10);
        Equal("", At(endless, session, 10) + At(endless, session, 13), "in the endless mode");
        endless.Change(SessionState.Fighting, SessionState.Waiting, false, 20);
        Equal("WaveCleared", At(endless, session, 20), "a wave without a boss");
        endless.Change(SessionState.Fighting, SessionState.Lost, true, 30);
        Equal("Defeat", At(endless, session, 30), "the defeat");
        Equal("Record", At(endless, session, 31.6), "the record");
    }

    public static void NothingSoundsAfterLeavingTheRunOrTheMap()
    {
        foreach (string way in new[] { "menu", "run", "map", "phase" })
        {
            var session = new GameSession(Small(), 1);
            var queue = new SoundQueue(1.2f, 1.5f);
            queue.Refresh(session, 1);
            queue.BossWeakened(10);
            queue.Change(SessionState.Fighting, SessionState.PhaseCleared, false, 10);
            queue.Refresh(session, 10.5);
            GameSession next = way == "menu" ? null : way == "run" ? new GameSession(Small(), 2) : session;
            if (way == "map")
                session.ChangeMap();
            if (way == "phase")
            {
                session.SkipPhase();
                session.StartNextPhase();
            }
            Equal(0, queue.Refresh(next, 10.6).Count + queue.Refresh(next, 20).Count, way);
        }
    }

    public static void ASoundGoesOnWhileItsEnemyIsOnTheMap()
    {
        True(!SoundRules.Goes("new", LoopChange.None, null, out _), "in the menu");
        GameData data = WithCommon(Hamster(), 2);
        var session = new GameSession(data, 1);
        True(!SoundRules.Goes("new", LoopChange.None, session, out _), "before the wave");
        Enemy first = WaitForOne(session);
        RunUntil(session, () => session.Enemies.Count == 2);
        session.Advance(1);
        True(SoundRules.Goes("new", LoopChange.HigherWithTheRoll, session, out float roll) && !SoundRules.Goes("mouse", LoopChange.None, session, out _), "only its own");
        Near(first.Roll, roll, 0.001f, "the fastest");
        True(roll > session.Enemies[1].Roll, "one of them rolls faster");
        SoundRules.Goes("new", LoopChange.LouderAlongTheRoad, session, out float road);
        Near(first.Distance / session.Route.Goal, road, 0.001f, "the road");
        session.SkipPhase();
        True(!SoundRules.Goes("new", LoopChange.None, session, out _), "after skipping the phase");
    }

    public static void TheCarStartsOnABeat()
    {
        double beat = 60.0 / 104;
        foreach (double position in new[] { 0, 0.3, beat, 5.55, 18.4 })
            foreach (double pitch in new[] { 1, 1.06 })
            {
                double wait = SoundRules.TimeToBeat(position, 104, pitch, 0.1);
                True(wait >= 0.0999 && wait < 0.1001 + beat / pitch, "wait of " + wait);
                double beats = (position + wait * pitch) / beat;
                True(Math.Abs(beats - Math.Round(beats)) < 1e-6, "out of time: " + beats);
            }
    }

    public static void AnAttackLandsOnceHoweverManyItReaches()
    {
        GameData data = WithoutBoss(Small(enemies: 3, health: 1000, waves: 1, phases: 1));
        data.phases[0].waves[0].spawnInterval = 0.1f;
        data.troops[1].splashRadius = 1;
        var session = new GameSession(data, 1);
        session.PlaceTroop(data.Troop("thrower"), new Cell(8, 4));
        int thrown = 0, landed = 0, splashes = 0;
        session.TroopAttacked += t => thrown++;
        session.Splashed += (p, r) => splashes++;
        session.AttackLanded += (e, t) =>
        {
            Equal("thrower", t.id, "who");
            landed++;
        };
        RunUntil(session, () => thrown == 5 && session.Projectiles.Count == 0);
        Equal(5, landed, "landed");
        Equal(5, splashes, "splashes");
    }

    public static void ABallTouchesEachEnemyOnce()
    {
        GameData data = Program.LoadWithNewCats();
        var session = new GameSession(data, 1);
        session.SkipPhase();
        session.StartNextPhase();
        session.AddMoney(100000);
        TroopData bowling = data.Troop("bowling_cat");
        for (int x = 0; x < 20; x++)
            for (int y = 0; y < 12; y++)
                session.PlaceTroop(bowling, new Cell(x, y));
        var touched = new HashSet<(Enemy, Ball)>();
        session.BallTouched += (enemy, ball) =>
        {
            Equal("bowling_cat", ball.Source.id, "whose");
            True(touched.Add((enemy, ball)), "twice");
        };
        RunUntil(session, () => touched.Count > 20);
    }

    // --- The story -------------------------------------------------------------------------------------------------

    private static string IdOf(StoryScene scene) => scene?.id ?? "none";

    /// <summary>What shows if the player goes on or leaves from here.</summary>
    private static string ScenesFrom(StoryData story, GameSession session) =>
        $"{IdOf(story.BeforeNextPhase(session))} {IdOf(story.BeforeEndless(session))} {IdOf(story.BeforeMenu(session))}";

    public static void EachSceneShowsAtItsMoment()
    {
        StoryData story = Program.LoadStory();
        Equal("postcard", IdOf(story.SceneAt(StoryScene.Run)), "a new run");
        Equal("none", IdOf(story.BeforeMenu(null)), "opening the game");
        foreach (bool isPractice in new[] { false, true })
        {
            var session = new GameSession(Program.LoadGame(), 1, new Progress(), isPractice);
            foreach (string scene in new[] { "escape", "green_place", "last_stretch" })
            {
                Equal("none none none", ScenesFrom(story, session), "leaving from the pause, before " + scene);
                session.SkipPhase();
                Equal(scene + " none none", ScenesFrom(story, session), "after the boss");
                session.StartNextPhase();
            }
            Equal("none none none", ScenesFrom(story, session), "leaving from the pause, in the last phase");
            session.SkipPhase();
            Equal("none arrival paw_print", ScenesFrom(story, session), "after winning");
            session.StartEndless();
            Equal("none none none", ScenesFrom(story, session), "leaving the endless mode");
        }
    }

    public static void LosingShowsNoScene()
    {
        StoryData story = Program.LoadStory();
        var phases = new GameSession(Small(enemies: 5, maxEscaped: 1), 1);
        RunUntil(phases, () => phases.IsOver);
        Equal("Lost none none none", phases.State + " " + ScenesFrom(story, phases), "in a phase");

        GameData data = Program.LoadGame();
        var endless = new GameSession(data, 1);
        for (int i = 1; i < data.phases.Length; i++)
        {
            endless.SkipPhase();
            endless.StartNextPhase();
        }
        endless.SkipPhase();
        endless.StartEndless();
        RunUntil(endless, () => endless.IsOver);
        Equal("Lost none none none", endless.State + " " + ScenesFrom(story, endless), "in the endless mode");
    }

    public static void TheStoryDoesNotChangeTheRun()
    {
        StoryData story = Program.LoadStory();
        string Run(bool tells)
        {
            var progress = new Progress();
            var session = new GameSession(Program.LoadGame(), 7, progress);
            string maps = "";
            for (int i = 0; i < 3; i++)
            {
                maps += session.MapSeed + " ";
                session.SkipPhase();
                if (tells)
                {
                    StoryScene scene = story.BeforeNextPhase(session);
                    var show = new StoryShow(story, scene, false);
                    while (!show.IsOver)
                        show.Advance(0.1f);
                    progress.SeeScene(scene.id);
                }
                session.StartNextPhase();
            }
            return maps + session.MapSeed;
        }
        Equal(Run(false), Run(true), "maps");
    }

    public static void ASceneOffersToGoOnAndThenClosesByItself()
    {
        StoryData story = Program.LoadStory();
        Equal("5 15", $"{story.continueAt} {story.closeAt}", "seconds");
        foreach (StoryScene scene in story.scenes)
            foreach (bool seen in new[] { false, true })
            {
                var show = new StoryShow(story, scene, seen);
                show.Advance(4.99f);
                True(!show.OffersToContinue, "too soon in " + scene.id);
                show.Advance(0.02f);
                True(show.OffersToContinue && !show.IsOver, "it does not offer it in " + scene.id);
                show.Advance(9.98f);
                True(!show.IsOver, "it closes too soon in " + scene.id);
                show.Advance(0.02f);
                True(show.IsOver, "it does not close in " + scene.id);
                Equal(0, show.Advance(1f).Count, "sounds after closing");
            }
    }

    // A click, the space bar and Escape all come to the same call.
    public static void OnlyASeenSceneCanBeSkippedAtOnce()
    {
        StoryData story = Program.LoadStory();
        foreach (StoryScene scene in story.scenes)
        {
            var first = new StoryShow(story, scene, false);
            True(!first.TryClose(), "at the start of " + scene.id);
            first.Advance(4.99f);
            True(!first.TryClose() && !first.IsOver, "before the text of " + scene.id);
            first.Advance(0.01f);
            True(first.TryClose() && first.IsOver, "with the text of " + scene.id);
            True(!first.TryClose(), "twice");

            var later = new StoryShow(story, scene, true);
            True(later.TryClose() && later.IsOver, "the second time, in " + scene.id);
        }
    }

    // The code that reads them needs Unity, so this only looks at it.
    public static void AClickTheSpaceBarAndEscapeCloseAScene()
    {
        string root = Program.ReadCode("GameRoot"), screen = Program.ReadCode("StoryScreen");
        string branch = root.Substring(root.IndexOf("if (storyScreen.IsOpen)"), 500);
        True(branch.Contains("storyScreen.Refresh(escape ||") && branch.Contains("spaceKey.wasPressedThisFrame") && branch.Contains("return;"), "keys");
        True(screen.Contains("OnPointerClick(PointerEventData eventData) => clicked = true") && screen.Contains("keyPressed || clicked"), "click");
    }

    // It needs Unity too.
    public static void F11ChangesTheFullScreenOnAnyScreen()
    {
        string root = Program.ReadCode("GameRoot");
        string update = root.Substring(root.IndexOf(" void Update()"));
        int key = update.IndexOf("f11Key.wasPressedThisFrame");
        True(key > 0 && key < update.IndexOf("return;"), "before anything that stops the frame");
        Equal(3, root.Split("SetFullScreen(").Length - 1, "the key and the button do the same");
    }

    public static void EachSceneIsSavedOnItsOwn()
    {
        StoryData story = Program.LoadStory();
        GameData data = Program.LoadGame();
        var progress = new Progress();
        progress.SeeScene("escape");
        progress.SeeScene("escape");
        progress.SeeScene("paw_print");
        Progress read = Progress.FromFile(progress.ToFile(), data);
        Equal("escape paw_print", string.Join(" ", story.scenes.Select(s => s.id).Where(read.HasSeenScene)), "seen");
        Equal(2, read.ToFile().scenes.Length, "saved once each");
        read.ResetAll();
        True(!story.scenes.Any(s => read.HasSeenScene(s.id)), "after the reset for development");
    }

    public static void ProgressOfVersion7KeepsEverythingAndHasSeenNoScene()
    {
        GameData data = Program.LoadGame();
        var older = new ProgressFile
        {
            version = 7, wins = 2, record = 9, cats = new[] { "bowling_cat" }, bosses = new[] { "mop" }, enemies = new[] { "duck" },
            entries = new[] { new PhaseEntries { phase = "park", count = 12 } },
            troops = new[] { new TroopProgress { id = "basic_cat", experience = 9, upgrades = new[] { "1", "2" } } },
            statistics = new StatisticsFile { runs = 4, weakened = new[] { new Tally { id = "mouse", count = 5 } } }
        };
        Progress read = Progress.FromFile(older, data);
        ProgressFile file = read.ToFile();
        Equal(Progress.CurrentVersion, file.version, "version");
        Equal("2 9 bowling_cat mop duck park 12", $"{file.wins} {file.record} {file.cats.Single()} {file.bosses.Single()} {file.enemies.Single()} {file.entries.Single().phase} {file.entries.Single().count}", "what it had");
        Equal("basic_cat 9 1,2", $"{file.troops.Single().id} {file.troops.Single().experience} {string.Join(",", file.troops.Single().upgrades)}", "troops");
        Equal("4 5", $"{read.Statistics.Runs} {read.Statistics.WeakenedOf(data.Enemy("mouse"))}", "statistics");
        True(!Program.LoadStory().scenes.Any(s => read.HasSeenScene(s.id)), "it has seen a scene");
    }

    public static void TheSoundsKeepUpWithThePictureHoweverLongTheFrames()
    {
        StoryData story = Program.LoadStory();
        foreach (StoryScene scene in story.scenes)
            foreach (float frame in new[] { 1f / 144f, 1f / 60f, 1f / 10f, 1f / 3f, 1.1f })
            {
                var show = new StoryShow(story, scene, false);
                var heard = new List<StorySound>(show.Advance(0f));
                True(heard.All(s => s.at == 0f) && heard.Count > 0, "at the start of " + scene.id);
                while (!show.IsOver)
                    foreach (StorySound sound in show.Advance(frame))
                    {
                        // It sounds in the first frame that shows its moment, and says how late it is.
                        float late = show.Time - sound.at;
                        True(late >= 0f && late < frame + 0.001f, $"{scene.id}: {sound.sound} {late} late with frames of {frame}");
                        heard.Add(sound);
                    }
                Equal(string.Join(" ", scene.sounds.Select(s => s.at)), string.Join(" ", heard.Select(s => s.at)), $"{scene.id} with frames of {frame}");
            }
    }

    public static void EachPanelComesInWithItsSound()
    {
        StoryData story = Program.LoadStory();
        StoryMotionData entrance = story.Motion("panel");
        Equal(1.8f, story.panelGap, "seconds between panels");
        foreach (StoryScene scene in story.scenes)
        {
            var show = new StoryShow(story, scene, false);
            int panels = Regex.Matches(Program.ReadStoryPage(scene.id).Split("\n  panels:\n")[1].Split("\n---")[0], "fileID").Count;
            float[] sounds = scene.sounds.Where(s => s.sound.EndsWith("_panel")).Select(s => s.at).ToArray();
            Equal(panels, sounds.Length, "panels of " + scene.id);
            for (int i = 0; i < panels; i++)
            {
                float start = show.StartOfPanel(i);
                True(Math.Abs(start - sounds[i]) < 0.06f, $"panel {i} of {scene.id}");
                Equal(0f, entrance.At(-0.01f, story.panelTime).alpha, "before");
                Equal(1f, entrance.At(story.closeAt - start, story.panelTime).alpha, "after");
            }
        }
    }

    public static void TheMotionsOfTheStoryRepeatButThePostcardFallsOnce()
    {
        StoryData story = Program.LoadStory();
        Equal("drop panel", string.Join(" ", story.motions.Where(m => m.once).Select(m => m.id).OrderBy(i => i)), "only once");
        StoryMotionData drop = story.Motion("drop"), hop = story.Motion("hop"), drive = story.Motion("drive"), flicker = story.Motion("flicker");
        foreach (float time in new[] { 4f, 9f, 15f })
            Equal(265f, drop.At(time, 4f).y, "the postcard after " + time);
        Equal("0 -13 0", $"{hop.At(0f, 0.5f).y} {hop.At(0.5f, 0.5f).y} {hop.At(1f, 0.5f).y}", "back and forth");
        True(Math.Abs(hop.At(0.25f, 0.5f).y + 6.5f) < 0.01f, "half way");
        True(drive.At(4.4f, 4.5f).x < -2800f && drive.At(4.6f, 4.5f).x > -100f, "it starts again");
        Equal("1 0.35", FormattableString.Invariant($"{flicker.At(0.6f, 1f).alpha} {flicker.At(0.8f, 1f).alpha}"), "it jumps");
        foreach (StoryMotionData motion in story.motions)
        {
            Equal(4, motion.ease.Length, "ease of " + motion.id);
            True(motion.keys.Length > 1 && motion.keys[0].at == 0f && motion.keys.Last().at == 1f, "keys of " + motion.id);
            True(motion.keys.Zip(motion.keys.Skip(1), (a, b) => a.at < b.at).All(o => o), "order of the keys of " + motion.id);
        }
    }

    public static void TheStoryHasEverythingItNeeds()
    {
        StoryData story = Program.LoadStory();
        GameData data = Program.LoadGame();
        string sprites = string.Join("\n", Program.SpriteGuids());
        Equal(string.Join(" ", data.phases.Skip(1).Select(p => p.id)), string.Join(" ", story.scenes.Where(s => s.moment == StoryScene.Phase).Select(s => s.phase)), "phases");
        Equal(story.scenes.Length, story.scenes.Select(s => s.id).Distinct().Count(), "ids");
        foreach (StoryScene scene in story.scenes)
        {
            True(scene.sounds.Zip(scene.sounds.Skip(1), (a, b) => a.at <= b.at).All(o => o), "order of the sounds of " + scene.id);
            foreach (StorySound sound in scene.sounds)
            {
                True(Program.GuidOfAudio(sound.sound) != "", "no sound " + sound.sound);
                True(sound.at < story.closeAt && sound.volume > 0f && sound.volume <= 1f && sound.pitch > 0f, "sound of " + scene.id + " at " + sound.at);
            }
            string page = Program.ReadStoryPage(scene.id);
            foreach (Match motion in Regex.Matches(page, @"\n  motion: (\w+)\n  duration: ([\d.]+)"))
                True(story.Motion(motion.Groups[1].Value) != null && motion.Groups[2].Value != "0", scene.id + " has a wrong motion: " + motion.Groups[1].Value);
            foreach (Match sprite in Regex.Matches(page, @"m_Sprite: \{fileID: 21300000, guid: (\w+)"))
                True(sprites.Contains(sprite.Groups[1].Value), scene.id + " lacks a drawing");
            foreach (string id in Regex.Matches(page, @"\{fileID: (\d{4,})\}").Select(m => m.Groups[1].Value).Distinct())
                True(page.Contains("&" + id + "\n"), scene.id + " has a broken link: " + id);
        }
        Equal("", string.Join(" ", Program.UnusedSprites("Story")), "drawings that nothing uses");
        True(Program.SceneAndPrefabs().Contains("  code: historia.continuar\n"), "the text to go on");
    }

    public static void OnlyTheEndOfTheBossThePhaseAndTheRunAreHeardWholeBeforeAScene()
    {
        Equal("PhaseCleared BossWeakened Victory", string.Join(" ", Enum.GetValues(typeof(Effect)).Cast<Effect>().Where(SoundRules.EndsBeforeStory)), "effects");
        var queue = new SoundQueue(1.2f, 1.5f);
        var session = new GameSession(Small(), 1);
        queue.Refresh(session, 1);
        queue.BossWeakened(10);
        queue.Change(SessionState.Fighting, SessionState.PhaseCleared, false, 10);
        queue.Add(Effect.Meow, 10.5);
        queue.Hush();
        True(!queue.IsEmpty, "it still has to sound");
        Equal("PhaseCleared", string.Join(" ", queue.Refresh(session, 11.3)), "what sounds");
        True(queue.IsEmpty, "nothing else");
    }

    public static void OneOrTwoCatsWithoutUpgradesBeatTheTutorial()
    {
        GameData data = Program.LoadGame();
        TroopData type = data.Troop(data.tutorial.troop);
        List<Cell> cells = Bots.TutorialCells(new Tutorial(data, new Progress()), type);
        True(cells.Count >= 40, "places for the first cat: " + cells.Count);
        for (int i = 0; i < cells.Count; i++)
        {
            Equal("0 0 0", string.Join(" ", Bots.PlayTutorial(data, type, cells[i])), $"escaped with a cat on {cells[i].x},{cells[i].y}");
            Cell other = cells[(i + 7) % cells.Count];
            Equal("0 0 0", string.Join(" ", Bots.PlayTutorial(data, type, cells[i], other)), $"escaped with cats on {cells[i].x},{cells[i].y} and {other.x},{other.y}");
        }
    }

    public static void TheTutorialCannotBeLost()
    {
        GameSession session = GameSession.ForTutorial(Program.LoadGame(), new Progress());
        while (!session.IsOver)
            session.Advance(0.1f);
        Equal(SessionState.Won, session.State, "without a single cat");
        Equal(40, session.Escaped, "escaped");
    }

    public static void TheTutorialGoesStepByStepWhereverTheCatIs()
    {
        GameData data = Program.LoadGame();
        TroopData type = data.Troop(data.tutorial.troop);
        int late = 0, places = 0;
        foreach (Cell cell in Bots.TutorialCells(new Tutorial(data, new Progress()), type))
        {
            var progress = new Progress();
            var tutorial = new Tutorial(data, progress);
            GameSession session = tutorial.Session;
            var steps = new List<TutorialStep>();
            string where = $" with the cat on {cell.x},{cell.y}";
            Troop selected = null;
            bool isTreeOpen = false;
            for (int turn = 0; tutorial.Step != TutorialStep.End; turn++)
            {
                True(turn < 20000, "it got stuck in " + tutorial.Step + where);
                if (steps.Count == 0 || steps.Last() != tutorial.Step)
                    steps.Add(tutorial.Step);
                TutorialStep now = tutorial.Step;
                tutorial.GoOn();
                switch (now)
                {
                    case TutorialStep.Place: session.PlaceTroop(type, cell); break;
                    case TutorialStep.Start: tutorial.Begin(); break;
                    case TutorialStep.Select: selected = tutorial.Cat; break;
                    case TutorialStep.Open: isTreeOpen = tutorial.CanOpenUpgrades; break;
                    case TutorialStep.Unlock:
                        // Where it reaches little of the road, the first wave may end before.
                        True(session.WaveIndex == 0 || session.State == SessionState.Waiting && session.WaveIndex == 1, "the exchange comes before the second wave" + where);
                        late += session.WaveIndex;
                        places++;
                        True(progress.Unlock(type, tutorial.Lesson), "enough experience" + where);
                        break;
                    case TutorialStep.Buy: True(session.Upgrade(tutorial.Cat, tutorial.Lesson), "enough money" + where); break;
                    case TutorialStep.Back: isTreeOpen = !tutorial.CanCloseUpgrades; break;
                }
                // As in the game: time only goes by in the steps that let it.
                if (!tutorial.Holds)
                    session.Advance(0.05f);
                tutorial.Refresh(selected, isTreeOpen);
            }
            string all = string.Join(" ", Enum.GetValues(typeof(TutorialStep)).Cast<TutorialStep>().Where(s => s != TutorialStep.End));
            Equal(all, string.Join(" ", steps), "steps" + where);
            Equal(SessionState.Won, session.State, "end" + where);
            Equal(0, session.Escaped, "escaped" + where);
            True(session.CanAfford(type), "money for a second cat" + where);
            True(progress.IsUnlocked(type, tutorial.Lesson), "the upgrade stays");
            Equal("0 0 0 0", $"{progress.Wins} {progress.Record} {progress.Statistics.Runs} {progress.Statistics.WeakenedOf(data.Enemy("mouse"))}", "what it must not count");
            Equal(0, progress.ToFile().cats?.Length ?? 0, "cats found");
        }
        True(late < places / 4, $"it comes after the first wave in {late} of {places} places");
    }

    public static void TheTutorialOnlyLetsThePlayerDoWhatItAsksFor()
    {
        GameData data = Program.LoadGame();
        var tutorial = new Tutorial(data, new Progress());
        TroopData first = tutorial.FirstType, other = data.Troop("stone_cat") ?? data.troops[1];
        True(!tutorial.Offers(first) && !tutorial.CanChangeSpeed && !tutorial.CanOpenUpgrades, "while it explains the map");
        tutorial.Begin();
        tutorial.Refresh(null, false);
        Equal(TutorialStep.Food, tutorial.Step, "it waits for the player");
        for (int i = 0; i < 5; i++)
            tutorial.GoOn();
        Equal(TutorialStep.Place, tutorial.Step, "the step that is not only read stays");
        True(tutorial.Offers(first) && !tutorial.Offers(other), "only the basic cat");
        True(!tutorial.Accepts(first, new Cell(0, 0)), "far from the road");
        True(tutorial.Accepts(first, new Cell(4, 7)), "next to the road");
        tutorial.Session.PlaceTroop(first, new Cell(4, 7));
        tutorial.Refresh(null, false);
        Equal(TutorialStep.Range, tutorial.Step, "after placing it");
        True(!tutorial.Offers(first), "a second cat has to wait");
    }

    public static void TheTutorialLeavesTheRunsAsTheyWere()
    {
        GameData data = Program.LoadGame();
        int phases = data.phases.Length;
        float health = data.Enemy("mouse").health;
        var tutorial = new Tutorial(data, new Progress());
        Equal(phases, data.phases.Length, "phases");
        Equal(health, data.Enemy("mouse").health, "health of a mouse");
        True(data.phases.All(p => p.id != "tutorial" && p.waves.All(w => w.line == null)), "waves of a run");
        True(!new GameSession(data, 1, new Progress()).IsTutorial && tutorial.Session.IsTutorial, "which one is the tutorial");
    }

    public static void OnlyWhoHasNotPlayedStartsWithTheTutorial()
    {
        GameData data = Program.LoadGame();
        True(!new Progress().HasSeenTutorial, "a new player");
        True(!Progress.FromFile(new ProgressFile { version = 8, troops = new TroopProgress[0] }, data).HasSeenTutorial, "version 8 without a single run");
        var played = new ProgressFile { version = 8, scenes = new[] { "postal" }, troops = new[] { new TroopProgress { id = "basic_cat", experience = 9 } } };
        Progress read = Progress.FromFile(played, data);
        True(read.HasSeenTutorial, "version 8 with a run");
        Equal(9, read.ExperienceOf("basic_cat"), "experience");
        True(Progress.FromFile(read.ToFile(), data).HasSeenTutorial, "it is saved");
        var halfway = new Progress();
        halfway.Add("basic_cat", 5);
        True(!Progress.FromFile(halfway.ToFile(), data).HasSeenTutorial, "who left it halfway");
        halfway.SeeTutorial();
        True(Progress.FromFile(halfway.ToFile(), data).HasSeenTutorial, "who finished it or skipped it");
    }

    public static void TheTutorialHasItsPagesItsTextsAndItsLinks()
    {
        GameData data = Program.LoadGame();
        var spanish = new TextTable(Program.Load<TextFile>("Resources/Texts/es.json"));
        var english = new TextTable(Program.Load<TextFile>("Resources/Texts/en.json"));
        string scene = Program.SceneAndPrefabs();
        string pages = Regex.Match(scene, @"\n  pages:\n((?:  - step: \d+\n    code: .*\n    target: .*\n)+)").Groups[1].Value;
        List<Match> found = Regex.Matches(pages, @"step: (\d+)\n    code: (\S+)\n    target: \{fileID: (\d+)\}").ToList();
        Equal(string.Join(" ", Enumerable.Range(0, (int)TutorialStep.End)), string.Join(" ", found.Select(m => m.Groups[1].Value)), "steps with a page");
        foreach (string link in found.Select(m => m.Groups[3].Value).Where(l => l != "0"))
            True(scene.Contains("--- !u!224 &" + link), "a page points at nothing: " + link);
        string[] codes = found.Select(m => m.Groups[2].Value)
            .Concat(new[] { "tutorial.lejos", "tutorial.saltar", "tutorial.continuar", "tutorial.fin_titulo", "tutorial.fin_detalle", "menu.tutorial", "fase.tutorial" })
            .Concat(data.troops.Select(t => t.detailKey)).ToArray();
        foreach (string code in codes)
            True(!string.IsNullOrEmpty(code) && spanish.Get(code) != code && english.Get(code) != code, "a text is missing: " + code);
        foreach (string field in new[] { "guide", "shopTip" })
            True(Regex.IsMatch(scene, @"\n  " + field + @": \{fileID: [1-9]\d*\}\n"), field + " is not linked");
        foreach (string method in new[] { "StartTutorial", "GoOnWithTutorial", "SkipTutorial" })
            True(scene.Contains("      value: " + method + "\n"), "no button for " + method);
    }

    public static void APhaseStartsByItselfOnceThePlayerTouchesNothing()
    {
        var start = new PhaseStart(5f);
        True(!start.IsWaiting && !start.PassTime(60f, true, false), "it only waits when asked to");
        start.Wait();
        for (int i = 0; i < 100; i++)
            True(!start.PassTime(1f, false, false), "without cats");
        Near(5f, start.TimeLeft, 0.001f, "the time does not go by without cats");
        for (int i = 0; i < 100; i++)
        {
            True(!start.PassTime(4f, true, false), "before the time");
            True(!start.PassTime(1f, true, true), "whoever keeps clicking");
        }
        Near(5f, start.TimeLeft, 0.001f, "a click starts the time again");
        True(!start.PassTime(4.5f, true, false), "half a second to go");
        Near(0.5f, start.TimeLeft, 0.001f, "time left");
        True(start.PassTime(0.5f, true, false) && !start.IsWaiting, "it starts");
        True(!start.PassTime(60f, true, false), "only once");
    }

    public static void ThePlayerCanStartAPhaseAndTheNextOneWaitsAgain()
    {
        var start = new PhaseStart(5f);
        start.Wait();
        start.PassTime(4f, true, false);
        start.Stop();
        True(!start.IsWaiting && !start.PassTime(60f, true, false), "the player started it, and may stop it again");
        start.Wait();
        True(start.IsWaiting && !start.PassTime(4f, true, false), "the next phase counts from zero");
        // Selling the only cat.
        start.PassTime(0.1f, false, false);
        True(!start.PassTime(4f, true, false) && start.PassTime(1f, true, false), "without its last cat it counts again");
    }

    // The code that uses it needs Unity, so this only looks at it.
    public static void EveryPhaseWaitsButTheTutorialAndTheEndlessModeDoNotStartByThemselves()
    {
        Equal(5f, Program.LoadGame().run.autoStartDelay, "seconds");
        string root = Program.ReadCode("GameRoot");
        string Method(string name) => root.Substring(root.IndexOf(" void " + name + "("), 1100).Split("\n        }")[0];
        foreach (string method in new[] { "Enter", "BeginNextPhase" })
            True(Method(method).Contains("WaitToStart();"), method + " waits");
        foreach (string method in new[] { "BeginTutorial", "BeginEndless" })
            True(Method(method).Contains("SetSpeed(StoppedSpeed);") && Method(method).Contains("phaseStart.Stop();"), method + " needs the button");
        True(Method("ChangeSpeed").Contains("phaseStart.Stop();"), "the button starts it");
    }

    public static void DucksGoSlowerThanTheOthersThatCanBeSlowedDown()
    {
        GameData data = Program.LoadGame();
        EnemyData duck = data.Enemy("duck");
        True(duck.slippery && duck.speed < data.Enemy("bird").speed && duck.speed < data.Enemy("mouse").speed, "speed of the duck: " + duck.speed);
    }
}
