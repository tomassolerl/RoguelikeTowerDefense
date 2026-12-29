using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    public enum SessionState
    {
        /// <summary>Counting down to the next wave.</summary>
        Waiting,
        Fighting,
        /// <summary>The boss is weakened. Waits for <see cref="GameSession.StartNextPhase"/>.</summary>
        PhaseCleared,
        Won,
        Lost
    }

    /// <summary>One run of the game: all of its rules and none of its presentation.</summary>
    public sealed class GameSession
    {
        /// <summary>The rules advance in fixed steps, so a run does not depend on the frame rate.</summary>
        public const float Step = 1f / 60f;

        private readonly GameData data;
        private readonly Random random;
        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Troop> troops = new List<Troop>();
        private readonly List<Projectile> projectiles = new List<Projectile>();
        private readonly List<Stain> stains = new List<Stain>();
        private readonly Queue<Spawn> spawnQueue = new Queue<Spawn>();
        private float pendingTime;
        private float spawnTimer;

        public GameSession(GameData data, int seed)
        {
            this.data = data;
            Seed = seed;
            random = new Random(seed);
            Money = data.run.startingMoney;
            Map = new PhaseMap(data.run, Phase);
            WaitTime = data.run.phaseDelay;
        }

        public int Seed { get; }
        public SessionState State { get; private set; } = SessionState.Waiting;
        public int Money { get; private set; }
        public int Escaped { get; private set; }
        public int MaxEscaped => data.run.maxEscaped;
        public int PhaseIndex { get; private set; }
        public int PhaseCount => data.phases.Length;
        public PhaseData Phase => data.phases[PhaseIndex];
        /// <summary>The wave being fought or, while waiting, the next one. Starts at zero.</summary>
        public int WaveIndex { get; private set; }
        /// <summary>Seconds left until the next wave.</summary>
        public float WaitTime { get; private set; }
        public PhaseMap Map { get; private set; }
        public Route Route => Map.Route;
        public IReadOnlyList<Enemy> Enemies => enemies;
        public IReadOnlyList<Troop> Troops => troops;
        public IReadOnlyList<Projectile> Projectiles => projectiles;
        public IReadOnlyList<Stain> Stains => stains;
        public bool IsOver => State == SessionState.Won || State == SessionState.Lost;

        private bool IsPlaying => State == SessionState.Waiting || State == SessionState.Fighting;

        public event Action<Enemy> EnemyWeakened;
        public event Action<Enemy> EnemyEscaped;
        public event Action<Troop> TroopAttacked;
        /// <summary>A hit with splash: where, and its radius in cells.</summary>
        public event Action<Point, float> Splashed;
        public event Action<SessionState> StateChanged;

        public float RangeOf(TroopData troop) => troop.range + data.run.rangeOffset;

        /// <summary>Whether the shop offers it now: there is money for it and ground where it fits.</summary>
        public bool CanBuy(TroopData troop) => CanAfford(troop) && Map.Suits(troop);

        public bool CanAfford(TroopData troop) => Money >= troop.cost;

        /// <summary>Whether the troop fits in the cell, money aside.</summary>
        public bool CanPlace(TroopData type, Cell cell) =>
            Map.Allows(type, cell) && !troops.Exists(t => t.Cell.Equals(cell));

        /// <summary>Whether a troop placed there would have the point within range, with nothing in between.</summary>
        public bool Covers(TroopData type, Point from, Point to) =>
            from.DistanceTo(to) <= RangeOf(type) && Map.CanSee(from, to);

        /// <summary>Buys and places a troop. Returns null, and charges nothing, when it is not allowed.</summary>
        public Troop PlaceTroop(TroopData type, Cell cell)
        {
            if (!IsPlaying || !CanAfford(type) || !CanPlace(type, cell))
                return null;

            Money -= type.cost;
            var troop = new Troop(type, cell);
            troops.Add(troop);
            if (State == SessionState.Waiting && WaveIndex == 0)
                WaitTime = 0f;
            return troop;
        }

        /// <summary>Moves on to the next map. Troops leave the board and their price is returned.</summary>
        public void StartNextPhase()
        {
            if (State != SessionState.PhaseCleared)
                throw new InvalidOperationException("The phase is not cleared.");

            foreach (Troop troop in troops)
                Money += troop.Data.cost;
            troops.Clear();
            projectiles.Clear();
            stains.Clear();
            PhaseIndex++;
            WaveIndex = 0;
            Map = new PhaseMap(data.run, Phase);
            WaitTime = data.run.phaseDelay;
            SetState(SessionState.Waiting);
        }

        /// <summary>Only for development: leaves the current wave and gets ready for the last one of the phase.</summary>
        public void SkipToLastWave()
        {
            if (!IsPlaying)
                return;
            ClearEnemies();
            WaveIndex = Phase.waves.Length - 1;
            WaitTime = data.run.waveDelay;
            SetState(SessionState.Waiting);
        }

        /// <summary>Only for development: ends the phase as if it were cleared, but pays no reward.</summary>
        public void SkipPhase()
        {
            if (!IsPlaying)
                return;
            ClearEnemies();
            EndPhase();
        }

        /// <summary>Only for development.</summary>
        public void AddMoney(int amount) => Money += amount;

        public void Advance(float seconds)
        {
            pendingTime += seconds;
            while (pendingTime >= Step)
            {
                pendingTime -= Step;
                if (!IsPlaying)
                {
                    pendingTime = 0f;
                    return;
                }
                RunStep();
            }
        }

        private void RunStep()
        {
            if (State == SessionState.Waiting)
            {
                WaitTime -= Step;
                if (WaitTime <= 0f)
                    StartWave();
                return;
            }

            SpawnEnemies();
            MoveEnemies();
            if (State == SessionState.Lost)
                return;
            SpreadStains();
            MoveProjectiles();
            AttackWithTroops();
            enemies.RemoveAll(e => !e.IsActive);
            if (spawnQueue.Count == 0 && enemies.Count == 0)
                CompleteWave();
        }

        private void StartWave()
        {
            foreach (Spawn spawn in WaveGenerator.Create(data, Phase, WaveIndex, random))
                spawnQueue.Enqueue(spawn);
            spawnTimer = 0f;
            WaitTime = 0f;
            SetState(SessionState.Fighting);
        }

        private void SpawnEnemies()
        {
            if (spawnQueue.Count == 0)
                return;
            spawnTimer -= Step;
            if (spawnTimer > 0f)
                return;
            enemies.Add(new Enemy(spawnQueue.Dequeue(), Route.PositionAt(0f)));
            if (spawnQueue.Count > 0)
                spawnTimer += spawnQueue.Peek().Delay;
        }

        private void MoveEnemies()
        {
            foreach (Enemy enemy in enemies)
            {
                enemy.Distance += enemy.CurrentSpeed * Step;
                enemy.PassTime(Step);
                enemy.Position = Route.PositionAt(enemy.Distance);
                if (enemy.Distance < Route.Length)
                    continue;

                enemy.IsActive = false;
                Escaped = Math.Min(Escaped + enemy.Data.escapeCount, MaxEscaped);
                EnemyEscaped?.Invoke(enemy);
                if (Escaped >= MaxEscaped)
                {
                    SetState(SessionState.Lost);
                    return;
                }
            }
        }

        private void SpreadStains()
        {
            foreach (Stain stain in stains)
            {
                stain.TimeLeft -= Step;
                foreach (Enemy enemy in enemies)
                    if (enemy.IsActive && CanReach(stain.Source, enemy))
                        stain.Touch(enemy);
            }
            stains.RemoveAll(s => s.TargetsLeft == 0 || s.TimeLeft <= 0f);
        }

        private void MoveProjectiles()
        {
            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                Projectile projectile = projectiles[i];
                if (!projectile.Target.IsActive)
                {
                    projectiles.RemoveAt(i);
                    continue;
                }

                Point from = projectile.Position, to = projectile.Target.Position;
                float distance = from.DistanceTo(to);
                float travel = projectile.Source.Data.projectileSpeed * Step;
                if (distance <= travel)
                {
                    projectiles.RemoveAt(i);
                    Hit(projectile.Target, projectile.Source.Data);
                    continue;
                }
                float t = travel / distance;
                projectile.Position = new Point(from.X + (to.X - from.X) * t, from.Y + (to.Y - from.Y) * t);
            }
        }

        private void AttackWithTroops()
        {
            foreach (Troop troop in troops)
            {
                troop.Cooldown = Math.Max(0f, troop.Cooldown - Step);
                // The tolerance absorbs rounding, which would otherwise delay every attack by one step.
                if (troop.Cooldown > Step / 10f)
                    continue;

                List<Enemy> targets = FindTargets(troop);
                if (targets.Count == 0)
                    continue;

                troop.Cooldown = troop.Data.attackInterval;
                TroopAttacked?.Invoke(troop);
                foreach (Enemy target in targets)
                {
                    if (troop.Data.projectileSpeed > 0f)
                        projectiles.Add(new Projectile(troop, target));
                    else
                        Hit(target, troop.Data);
                }
            }
        }

        private List<Enemy> FindTargets(Troop troop)
        {
            List<Enemy> targets = enemies.FindAll(
                e => e.IsActive && CanReach(troop.Data, e) && Covers(troop.Data, troop.Position, e.Position));
            if (troop.Data.target == TroopData.TargetAll || targets.Count <= 1)
                return targets;

            bool nearest = troop.Data.target == TroopData.TargetNearest;
            Enemy best = targets[0];
            foreach (Enemy enemy in targets)
                if (nearest
                    ? troop.Position.DistanceTo(enemy.Position) < troop.Position.DistanceTo(best.Position)
                    : enemy.Distance > best.Distance)
                    best = enemy;
            return new List<Enemy> { best };
        }

        private static bool CanReach(TroopData troop, Enemy enemy) => troop.reachesHigh || !enemy.FliesHigh;

        /// <summary>Affects the target and, if the troop has splash, the enemies nearest to it.</summary>
        private void Hit(Enemy target, TroopData troop)
        {
            if (troop.stainTargets > 0)
                stains.Add(new Stain(troop, target));
            if (troop.splashRadius <= 0f)
            {
                Affect(target, troop);
                return;
            }

            Point center = target.Position;
            List<Enemy> others = enemies.FindAll(
                e => e != target && e.IsActive && CanReach(troop, e) && center.DistanceTo(e.Position) <= troop.splashRadius);
            others.Sort((a, b) => center.DistanceTo(a.Position).CompareTo(center.DistanceTo(b.Position)));
            Splashed?.Invoke(center, troop.splashRadius);
            Affect(target, troop);
            for (int i = 0; i < others.Count && i < troop.splashTargets - 1; i++)
                Affect(others[i], troop);
        }

        private void Affect(Enemy enemy, TroopData troop)
        {
            if (troop.slow > 0f)
                enemy.Slow(troop.slow, troop.slowTime);
            if (troop.damage > 0f)
                Damage(enemy, troop.damage);
        }

        private void Damage(Enemy enemy, float amount)
        {
            enemy.Health = Math.Max(0f, enemy.Health - amount);
            if (enemy.Health > 0f)
                return;
            enemy.IsActive = false;
            Money += enemy.Data.reward;
            EnemyWeakened?.Invoke(enemy);
        }

        private void CompleteWave()
        {
            projectiles.Clear();
            stains.Clear();
            Money += data.run.waveReward;
            if (WaveIndex < Phase.waves.Length - 1)
            {
                WaveIndex++;
                WaitTime = data.run.waveDelay;
                SetState(SessionState.Waiting);
                return;
            }
            Money += data.run.phaseReward;
            EndPhase();
        }

        private void EndPhase() =>
            SetState(PhaseIndex < PhaseCount - 1 ? SessionState.PhaseCleared : SessionState.Won);

        private void ClearEnemies()
        {
            spawnQueue.Clear();
            enemies.Clear();
            projectiles.Clear();
            stains.Clear();
        }

        private void SetState(SessionState state)
        {
            State = state;
            StateChanged?.Invoke(state);
        }
    }
}
