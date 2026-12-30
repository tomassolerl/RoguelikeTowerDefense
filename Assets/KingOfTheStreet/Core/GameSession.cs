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

    public enum UpgradeState
    {
        Bought,
        /// <summary>The troop took another branch.</summary>
        Closed,
        /// <summary>The player has not unlocked it for its type.</summary>
        Locked,
        /// <summary>The troop lacks the upgrade before it.</summary>
        NeedsPrevious,
        TooExpensive,
        Available
    }

    /// <summary>One run of the game: all of its rules and none of its presentation.</summary>
    public sealed class GameSession
    {
        /// <summary>The rules advance in fixed steps, so a run does not depend on the frame rate.</summary>
        public const float Step = 1f / 60f;

        private readonly GameData data;
        private readonly List<Enemy> enemies = new List<Enemy>();
        private readonly List<Troop> troops = new List<Troop>();
        private readonly List<Projectile> projectiles = new List<Projectile>();
        private readonly List<Stain> stains = new List<Stain>();
        /// <summary>What each type of troop has earned and does not add up to a whole point yet.</summary>
        private readonly Dictionary<string, float> partialExperience = new Dictionary<string, float>();
        private readonly Queue<Spawn> spawnQueue = new Queue<Spawn>();
        private float pendingTime;
        private float spawnTimer;
        private List<Distraction> distractions;
        private int waveSize;
        /// <summary>Null outside the endless mode.</summary>
        private Naps naps;
        /// <summary>The last wave of this phase in which the player moved a prop, or chose not to. Negative if there is none.</summary>
        private int propMoveWave;

        /// <param name="seed">The same one gives the same maps and the same enemies, whatever the player does.</param>
        /// <param name="progress">The experience of the player, which grows during the run.</param>
        /// <param name="isPractice">Whether the player chose the seed. Then the cats earn no experience.</param>
        public GameSession(GameData data, int seed, Progress progress = null, bool isPractice = false)
        {
            this.data = data;
            Progress = progress ?? new Progress();
            Seed = seed;
            IsPractice = isPractice;
            Money = data.run.startingMoney;
            PreparePhase(PhaseMapSeed());
        }

        public int Seed { get; }
        public bool IsPractice { get; }
        public Progress Progress { get; }
        /// <summary>Only for development: makes every upgrade available in this run, whatever the experience.</summary>
        public bool AllUnlocked { get; set; }
        public SessionState State { get; private set; } = SessionState.Waiting;
        public int Money { get; private set; }
        public int Escaped { get; private set; }
        public int MaxEscaped => data.run.maxEscaped;
        /// <summary>Whether a boss reached the food, which loses the run at once.</summary>
        public bool BossEscaped { get; private set; }
        /// <summary>Whether this run, once lost, set the record of the endless mode.</summary>
        public bool IsNewRecord { get; private set; }
        public int PhaseIndex { get; private set; }
        public int PhaseCount => data.phases.Length;
        /// <summary>In the endless mode, which comes after all of them, it is its own.</summary>
        public PhaseData Phase => IsEndless ? data.endless.phase : data.phases[PhaseIndex];
        /// <summary>Whether the player went on after winning. The run can no longer be won, and the cats earn no experience.</summary>
        public bool IsEndless { get; private set; }
        /// <summary>The wave being fought or, while waiting, the next one. Starts at zero.</summary>
        public int WaveIndex { get; private set; }
        /// <summary>Seconds left until the next wave.</summary>
        public float WaitTime { get; private set; }
        /// <summary>Whether a boss closes a wave of this phase. The index starts at zero.</summary>
        public bool HasBoss(int wave) => IsEndless ? data.endless.HasBoss(wave) : wave == Phase.waves.Length - 1;
        public PhaseMap Map { get; private set; }
        /// <summary>The number that the map of this phase comes from. The same phase and number give the same map.</summary>
        public int MapSeed { get; private set; }
        public Route Route => Map.Route;
        public IReadOnlyList<Enemy> Enemies => enemies;
        public IReadOnlyList<Troop> Troops => troops;
        public IReadOnlyList<Projectile> Projectiles => projectiles;
        public IReadOnlyList<Stain> Stains => stains;
        /// <summary>When cats get distracted in this phase. They come from the seed, and the player is not told in advance.</summary>
        public IReadOnlyList<Distraction> Distractions => distractions;
        /// <summary>
        /// Whether the player may move a prop now, and any has room. It lasts from the wait for the wave until its end, for one prop.
        /// </summary>
        public bool CanMoveProps
        {
            get
            {
                if (!IsPropWave)
                    return false;
                for (int i = 0; i < Map.Props.Count; i++)
                    if (PlacesForProp(i).Count > 0)
                        return true;
                return false;
            }
        }

        private bool IsPropWave => IsPlaying && data.run.propMoveWaves != null && propMoveWave != WaveIndex &&
            Array.IndexOf(data.run.propMoveWaves, WaveIndex + 1) >= 0;
        public bool IsOver => State == SessionState.Won || State == SessionState.Lost;

        private bool IsPlaying => State == SessionState.Waiting || State == SessionState.Fighting;

        public event Action<Enemy> EnemyWeakened;
        public event Action<Enemy> EnemyEscaped;
        public event Action<Troop> TroopAttacked;
        public event Action<Troop> TroopDistracted;
        /// <summary>The player moved a prop: its place in <see cref="PhaseMap.Props"/>.</summary>
        public event Action<int> PropMoved;
        /// <summary>A hit with splash: where, and its radius in cells.</summary>
        public event Action<Point, float> Splashed;
        /// <summary>A troop used its ability, and where. For the ones that reach everyone, on the troop itself.</summary>
        public event Action<Troop, Point> AbilityUsed;
        /// <summary>A type of troop has just earned enough experience to unlock an upgrade of a tier.</summary>
        public event Action<TroopData, int> UnlockReached;
        public event Action<SessionState> StateChanged;

        public float RangeOf(TroopData troop) => troop.range + data.run.rangeOffset;

        /// <summary>Whether its range is wider than the map, whatever the cell.</summary>
        public bool ReachesWholeMap(TroopData troop) => troop.range > data.run.gridWidth + data.run.gridHeight / 2f;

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

        /// <summary>Moves a distracted troop, which goes back to attacking. The others stay where they were placed.</summary>
        public bool MoveTroop(Troop troop, Cell cell)
        {
            if (!CanMove(troop) || !CanPlace(troop.Type, cell))
                return false;
            troop.Cell = cell;
            troop.IsDistracted = false;
            return true;
        }

        public bool CanMove(Troop troop) => IsPlaying && troop.IsDistracted && troops.Contains(troop);

        /// <summary>
        /// Where a prop may go now: the free cells of land around it, also diagonally. The road never changes, so it cannot go on it.
        /// </summary>
        /// <param name="index">Its place in <see cref="PhaseMap.Props"/>.</param>
        public List<Cell> PlacesForProp(int index)
        {
            var places = new List<Cell>();
            if (!IsPropWave)
                return places;
            Cell from = Map.Props[index].cell;
            for (int x = from.x - 1; x <= from.x + 1; x++)
                for (int y = from.y - 1; y <= from.y + 1; y++)
                {
                    var cell = new Cell(x, y);
                    if (Map.AllowsProp(cell) && !troops.Exists(t => t.Cell.Equals(cell)))
                        places.Add(cell);
                }
            return places;
        }

        public bool CanPlaceProp(int index, Cell cell) => PlacesForProp(index).Contains(cell);

        /// <summary>The player does not want to move a prop in this wave.</summary>
        public void SkipPropMove()
        {
            if (IsPropWave)
                propMoveWave = WaveIndex;
        }

        /// <param name="index">Its place in <see cref="PhaseMap.Props"/>.</param>
        public bool MoveProp(int index, Cell cell)
        {
            if (!CanPlaceProp(index, cell))
                return false;
            Map.MoveProp(index, cell);
            propMoveWave = WaveIndex;
            PropMoved?.Invoke(index);
            return true;
        }

        public UpgradeState StateOf(Troop troop, UpgradeData upgrade)
        {
            foreach (UpgradeData bought in troop.Upgrades)
                if (bought == upgrade)
                    return UpgradeState.Bought;
            if (troop.Branch != "" && upgrade.branch != troop.Branch)
                return UpgradeState.Closed;
            if (!AllUnlocked && !Progress.IsUnlocked(troop.Type, upgrade))
                return UpgradeState.Locked;
            if (upgrade.tier != troop.Level + 1)
                return UpgradeState.NeedsPrevious;
            return Money < upgrade.cost ? UpgradeState.TooExpensive : UpgradeState.Available;
        }

        /// <summary>Buys an upgrade for one troop. Returns false, and charges nothing, when it is not available.</summary>
        public bool Upgrade(Troop troop, UpgradeData upgrade)
        {
            if (!IsPlaying || !troops.Contains(troop) || StateOf(troop, upgrade) != UpgradeState.Available)
                return false;
            Money -= upgrade.cost;
            troop.Add(upgrade);
            return true;
        }

        public int SellValue(Troop troop) => (int)Math.Round(troop.Spent * data.run.sellShare);

        public bool Sell(Troop troop)
        {
            if (!IsPlaying || !troops.Remove(troop))
                return false;
            Money += SellValue(troop);
            return true;
        }

        /// <summary>Null when the troop has none.</summary>
        public AbilityData AbilityOf(Troop troop) => data.AbilityOf(troop.Data);

        public bool CanUseAbility(Troop troop) =>
            State == SessionState.Fighting && !troop.IsDistracted && AbilityOf(troop) != null && troop.AbilityWait <= 0f && troops.Contains(troop);

        /// <param name="point">Where it lands, if the player chooses it. The other abilities ignore it.</param>
        public bool UseAbility(Troop troop, Point point = default)
        {
            if (!CanUseAbility(troop))
                return false;

            AbilityData ability = AbilityOf(troop);
            List<Enemy> targets = enemies.FindAll(e => e.IsActive && CanReach(troop.Data, e));
            if (ability.aim != AbilityData.AimPoint && targets.Count == 0)
                return false;

            troop.AbilityWait = ability.cooldown;
            if (ability.aim == AbilityData.AimEveryone)
            {
                AbilityUsed?.Invoke(troop, troop.Position);
                Launch(troop, targets);
                return true;
            }

            if (ability.aim == AbilityData.AimNearest)
                point = Best(targets, e => -troop.Position.DistanceTo(e.Position)).Position;
            AbilityUsed?.Invoke(troop, point);
            Splashed?.Invoke(point, ability.radius);
            foreach (Enemy enemy in targets)
            {
                if (point.DistanceTo(enemy.Position) > ability.radius)
                    continue;
                Damage(enemy, enemy.DamageFrom(troop.Type.id, ability.damage), troop.Level);
                if (ability.markBonus > 0f)
                    enemy.Mark(troop.Type.id, ability.markBonus);
            }
            return true;
        }

        /// <summary>Moves on to the next map. Troops leave the board, and what was spent on them is returned.</summary>
        public void StartNextPhase()
        {
            if (State != SessionState.PhaseCleared)
                throw new InvalidOperationException("The phase is not cleared.");

            PhaseIndex++;
            PreparePhase(PhaseMapSeed());
            SetState(SessionState.Waiting);
        }

        /// <summary>
        /// Goes on after the victory, on another map and until the run is lost. What was spent on the troops is returned, and
        /// the enemies that escaped still count.
        /// </summary>
        public void StartEndless()
        {
            if (State != SessionState.Won)
                throw new InvalidOperationException("The run is not won.");

            IsEndless = true;
            PhaseIndex++;
            PreparePhase(PhaseMapSeed());
            SetState(SessionState.Waiting);
        }

        /// <summary>Only for development: starts the phase again on another map.</summary>
        /// <param name="mapSeed">Null for a new one.</param>
        public void ChangeMap(int? mapSeed = null)
        {
            if (!IsPlaying)
                return;
            PreparePhase(mapSeed ?? ShortSeed(new SeededRandom(MapSeed)));
            SetState(SessionState.Waiting);
        }

        private int PhaseMapSeed() => ShortSeed(new SeededRandom(Seed, PhaseIndex));

        // Easy to read and to write.
        private static int ShortSeed(Random random) => random.Next(1, 1000000);

        /// <summary>Clears the board and returns what was spent on its troops.</summary>
        private void PreparePhase(int mapSeed)
        {
            foreach (Troop troop in troops)
                Money += troop.Spent;
            troops.Clear();
            ClearEnemies();
            WaveIndex = 0;
            MapSeed = mapSeed;
            Map = MapGenerator.Create(data.run, Phase, mapSeed);
            WaitTime = data.run.phaseDelay;
            propMoveWave = -1;
            // The waves count from 1, so the zero is free.
            var random = new SeededRandom(Seed, PhaseIndex, 0);
            distractions = IsEndless ? new List<Distraction>() : Distraction.Plan(Phase, random);
            naps = IsEndless ? new Naps(data.endless.naps, random) : null;
        }

        /// <summary>Only for development: leaves the current wave and gets ready for the next one with a boss.</summary>
        public void SkipToBossWave()
        {
            if (!IsPlaying)
                return;
            ClearEnemies();
            WaveIndex = NextBossWave;
            WaitTime = data.run.waveDelay;
            SetState(SessionState.Waiting);
        }

        /// <summary>The next wave with a boss, or this one while it has not started. Starts at zero.</summary>
        public int NextBossWave
        {
            get
            {
                int wave = IsEndless && State == SessionState.Fighting ? WaveIndex + 1 : WaveIndex;
                while (!HasBoss(wave))
                    wave++;
                return wave;
            }
        }

        /// <summary>Only for development: ends the phase as if it were cleared, but pays no reward. The endless mode has no end.</summary>
        public void SkipPhase()
        {
            if (!IsPlaying || IsEndless)
                return;
            ClearEnemies();
            EndPhase();
        }

        /// <summary>Only for development: distracts one troop now, whatever the limit of the phase.</summary>
        public void DistractOne()
        {
            if (IsPlaying)
                Distract(1, new Random());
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
            foreach (Troop troop in troops)
                troop.AbilityWait = Math.Max(0f, troop.AbilityWait - Step);
            if (State == SessionState.Waiting)
            {
                WaitTime -= Step;
                if (WaitTime <= 0f)
                    StartWave();
                return;
            }

            SpawnEnemies();
            TakeNaps();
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
            // Each wave has its own random numbers, so that skipping one does not change the next.
            var random = new SeededRandom(Seed, PhaseIndex, WaveIndex + 1);
            List<Spawn> spawns = IsEndless
                ? WaveGenerator.CreateEndless(data, WaveIndex, random)
                : WaveGenerator.Create(data, Phase, WaveIndex, random);
            foreach (Spawn spawn in spawns)
                spawnQueue.Enqueue(spawn);
            waveSize = spawnQueue.Count;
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
            DistractTroops();
        }

        /// <summary>Call it once for each enemy that comes out.</summary>
        private void DistractTroops()
        {
            Distraction now = distractions.Find(d => d.Wave == WaveIndex);
            if (now == null || waveSize - spawnQueue.Count != 1 + (int)(now.Moment * (waveSize - 1)))
                return;
            int room = Phase.distraction.maxCats - troops.FindAll(t => t.IsDistracted).Count;
            Distract(Math.Min(now.Cats, room), new SeededRandom(Seed, PhaseIndex, -1 - WaveIndex));
        }

        private void TakeNaps()
        {
            if (naps == null)
                return;
            int cats = naps.Advance(Step, WaveIndex);
            if (cats == 0)
                return;
            int room = (int)(troops.Count * data.endless.naps.maxShare) - troops.FindAll(t => t.IsDistracted).Count;
            Distract(Math.Min(cats, room), naps.Random);
        }

        private void Distract(int count, Random random)
        {
            // A troop with nowhere to go would never attack again.
            List<Troop> candidates = troops.FindAll(t => !t.IsDistracted && HasRoom(t.Type));
            for (int i = 0; i < count && candidates.Count > 0; i++)
            {
                Troop troop = candidates[random.Next(candidates.Count)];
                candidates.Remove(troop);
                troop.IsDistracted = true;
                troop.ShotsLeft = 0;
                TroopDistracted?.Invoke(troop);
            }
        }

        private bool HasRoom(TroopData type)
        {
            for (int x = 0; x < data.run.gridWidth; x++)
                for (int y = 0; y < data.run.gridHeight; y++)
                    if (CanPlace(type, new Cell(x, y)))
                        return true;
            return false;
        }

        private void MoveEnemies()
        {
            foreach (Enemy enemy in enemies)
            {
                enemy.Distance += enemy.CurrentSpeed * Step;
                enemy.Position = Route.PositionAt(enemy.Distance);
                float damage = enemy.PassTime(Step);
                if (damage > 0f)
                    LoseHealth(enemy, damage);
                if (!enemy.IsActive)
                    continue;
                if (enemy.Distance < Route.Length)
                    continue;

                enemy.IsActive = false;
                int count = enemy.Data.escapeCount * (IsEndless ? data.endless.escapeFactor : 1);
                Escaped = Math.Min(Escaped + count, MaxEscaped);
                BossEscaped |= enemy.IsBoss;
                EnemyEscaped?.Invoke(enemy);
                if (BossEscaped || Escaped >= MaxEscaped)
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
                float travel = projectile.Source.projectileSpeed * Step;
                if (distance <= travel)
                {
                    projectiles.RemoveAt(i);
                    Hit(projectile.Target, projectile.Source, projectile.LeavesStain);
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
                if (troop.IsDistracted)
                    continue;
                FinishBurst(troop);
                troop.Cooldown = Math.Max(0f, troop.Cooldown - Step);
                // The tolerance absorbs rounding, which would otherwise delay every attack by one step.
                if (troop.Cooldown > Step / 10f)
                    continue;

                List<Enemy> targets = FindTargets(troop);
                if (targets.Count == 0)
                    continue;

                troop.Cooldown = troop.Data.attackInterval;
                troop.ShotsLeft = troop.Data.burst - 1;
                troop.ShotWait = data.run.burstInterval;
                TroopAttacked?.Invoke(troop);
                Launch(troop, targets);
                EarnExperience(troop);
            }
        }

        // Each shot aims again, because the one before may have weakened the target.
        private void FinishBurst(Troop troop)
        {
            if (troop.ShotsLeft <= 0)
                return;
            troop.ShotWait -= Step;
            if (troop.ShotWait > Step / 10f)
                return;
            troop.ShotsLeft--;
            troop.ShotWait = data.run.burstInterval;
            Launch(troop, FindTargets(troop));
        }

        /// <summary>One attack leaves one stain at most, on the most advanced of its targets.</summary>
        private void Launch(Troop troop, List<Enemy> targets)
        {
            if (targets.Count == 0)
                return;
            Enemy first = Best(targets, e => e.Distance);
            foreach (Enemy target in targets)
            {
                if (troop.Data.projectileSpeed > 0f)
                    projectiles.Add(new Projectile(troop, target, target == first));
                else
                    Hit(target, troop.Data, target == first);
            }
        }

        private void EarnExperience(Troop troop)
        {
            if (IsPractice || IsEndless)
                return;
            TroopData type = troop.Type;
            partialExperience.TryGetValue(type.id, out float points);
            points += PointsPerAttack(troop) * data.run.ExperienceShare(troops.Count);
            int whole = (int)points;
            partialExperience[type.id] = points - whole;
            if (whole == 0)
                return;

            int before = TierWithinReach(type);
            Progress.Add(type.id, whole);
            int after = TierWithinReach(type);
            if (after > before)
                UnlockReached?.Invoke(type, after);
        }

        private float PointsPerAttack(Troop troop) =>
            troop.Level == 0 ? data.run.experiencePerAttack : troop.Upgrades[troop.Level - 1].experience;

        /// <summary>The highest tier with an upgrade that can be unlocked now. Zero means none.</summary>
        private int TierWithinReach(TroopData type)
        {
            int tier = 0;
            foreach (UpgradeData upgrade in type.upgrades ?? new UpgradeData[0])
                if (upgrade.tier > tier && Progress.CanUnlock(type, upgrade))
                    tier = upgrade.tier;
            return tier;
        }

        private List<Enemy> FindTargets(Troop troop)
        {
            List<Enemy> targets = enemies.FindAll(
                e => e.IsActive && CanReach(troop.Data, e) && Covers(troop.Data, troop.Position, e.Position));
            if (troop.Data.target == TroopData.TargetAll || targets.Count <= 1)
                return targets;
            return new List<Enemy>
            {
                troop.Data.target == TroopData.TargetNearest
                    ? Best(targets, e => -troop.Position.DistanceTo(e.Position))
                    : Best(targets, e => e.Distance)
            };
        }

        private static Enemy Best(List<Enemy> candidates, Func<Enemy, float> score)
        {
            Enemy best = candidates[0];
            foreach (Enemy enemy in candidates)
                if (score(enemy) > score(best))
                    best = enemy;
            return best;
        }

        private static bool CanReach(TroopData troop, Enemy enemy) => troop.reachesHigh || !enemy.FliesHigh;

        /// <summary>Affects the target and, if the troop has splash, the enemies nearest to it.</summary>
        private void Hit(Enemy target, TroopData troop, bool leavesStain)
        {
            if (leavesStain && troop.stainTargets > 0)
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
            int most = troop.splashTargets > 0 ? Math.Min(others.Count, troop.splashTargets - 1) : others.Count;
            for (int i = 0; i < most; i++)
                Affect(others[i], troop);
        }

        private void Affect(Enemy enemy, TroopData troop)
        {
            if (troop.slow > 0f)
                enemy.Slow(troop.slow, troop.slowTime, troop.slowDamage, troop.Level);
            float burn = troop.burn + troop.burnShare * troop.damage;
            if (burn > 0f)
                enemy.Burn(burn, troop.burnTime, troop.Level);
            if (troop.damage > 0f)
                Damage(enemy, enemy.DamageFrom(troop.id, troop.damage), troop.Level);
            if (troop.push > 0f && enemy.IsActive && enemy.PushWait <= 0f)
                Push(enemy, troop);
        }

        private void Push(Enemy enemy, TroopData troop)
        {
            enemy.PushWait = troop.pushInterval;
            float from = enemy.Distance;
            // At most half of what it walks between pushes, so that nobody stays on the road forever.
            float back = Math.Min(troop.push, enemy.CurrentSpeed * troop.pushInterval / 2f);
            enemy.Distance = Math.Max(0f, from - back);
            enemy.Position = Route.PositionAt(enemy.Distance);
            if (troop.pushImpact <= 0f)
                return;

            List<Enemy> behind = enemies.FindAll(e => e != enemy && e.IsActive && CanReach(troop, e) &&
                e.Distance <= from && e.Distance >= enemy.Distance - data.run.bumpDistance);
            if (behind.Count > 0)
                Damage(Best(behind, e => e.Distance), troop.pushImpact, troop.Level);
        }

        /// <param name="level">Upgrades of the troop that does it.</param>
        private void Damage(Enemy enemy, float amount, int level) => LoseHealth(enemy, enemy.Boosted(amount, level));

        private void LoseHealth(Enemy enemy, float amount)
        {
            if (!enemy.IsActive)
                return;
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
            Money += IsEndless ? data.endless.WaveAt(WaveIndex).reward : Phase.waves[WaveIndex].reward;
            if (IsEndless || WaveIndex < Phase.waves.Length - 1)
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
            // Before anyone hears about it, because the progress is saved then. Practice runs leave no trace.
            if (!IsPractice && state == SessionState.Won)
                Progress.AddWin();
            else if (!IsPractice && state == SessionState.Lost && IsEndless)
                IsNewRecord = Progress.LoseEndless(WaveIndex + 1);
            StateChanged?.Invoke(state);
        }
    }
}
