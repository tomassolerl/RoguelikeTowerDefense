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
        /// <summary>The last one of its branch, which other troops of its type already have.</summary>
        Taken,
        /// <summary>The troop lacks the upgrade before it.</summary>
        NeedsPrevious,
        TooExpensive,
        /// <summary>The next one, but a boss carries the troop.</summary>
        Away,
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
        private readonly List<Ball> balls = new List<Ball>();
        private readonly List<Bag> bags = new List<Bag>();
        private readonly List<Parcel> parcels = new List<Parcel>();
        private readonly List<Dust> dust = new List<Dust>();
        private readonly List<Egg> eggs = new List<Egg>();
        /// <summary>The ones that have come out of others in this step. They join the rest at its end.</summary>
        private readonly List<Enemy> arrivals = new List<Enemy>();
        /// <summary>Seconds fought in the run.</summary>
        private float now;
        /// <summary>Cells of road between one cloud of dust and the next. They are much larger, so there are no gaps.</summary>
        private const float DustEvery = 0.25f;
        /// <summary>What the last howl gives to the enemies that come out meanwhile.</summary>
        private float howlHaste;
        private float howlLeft;
        /// <summary>Cells between the centre of a ball and that of an enemy when it hits.</summary>
        private const float BallRadius = 0.4f;
        private readonly Random luck;
        private float concertHaste;
        private float concertLeft;
        /// <summary>What each type of troop has earned and does not add up to a whole point yet.</summary>
        private readonly Dictionary<string, float> partialExperience = new Dictionary<string, float>();
        private readonly Queue<Spawn> spawnQueue = new Queue<Spawn>();
        private float pendingTime;
        private float spawnTimer;
        private List<Distraction> distractions;
        private int waveSize;
        /// <summary>Whether the statistics have this run.</summary>
        private bool isCounted;
        /// <summary>Null outside the endless mode.</summary>
        private Naps naps;
        /// <summary>The last wave of this phase in which the player moved a prop, or chose not to. Negative if there is none.</summary>
        private int propMoveWave;
        /// <summary>What the enemies weakened are worth in the ranking.</summary>
        private int points;
        /// <summary>The run of the ranking when this one started. Null for none.</summary>
        private readonly RunResult bestBefore;

        /// <param name="seed">The same one gives the same maps and the same enemies, whatever the player does.</param>
        /// <param name="progress">The experience of the player, which grows during the run.</param>
        /// <param name="isPractice">Whether the player chose the seed. Then the cats earn no experience, no new one is found, and the statistics do not count it.</param>
        /// <param name="luck">Decides when a new cat is found. Null for one that is different in every run.</param>
        public GameSession(GameData data, int seed, Progress progress = null, bool isPractice = false, Random luck = null)
        {
            this.luck = luck ?? new Random();
            this.data = data;
            Progress = progress ?? new Progress();
            bestBefore = Progress.Best;
            Seed = seed;
            IsPractice = isPractice;
            Money = data.run.startingMoney;
            PreparePhase(PhaseMapSeed());
        }

        /// <summary>The run of the <see cref="Tutorial"/>. The cats earn experience, but the statistics do not count it, and winning it is not a win.</summary>
        internal static GameSession ForTutorial(GameData data, Progress progress) => new GameSession(data.ForTutorial(), 1, progress) { IsTutorial = true };

        /// <summary>A run of an event: with the cats and the upgrades that it gives, and without a trace in the progress of the player.</summary>
        public static GameSession ForEvent(GameData data, int seed, EventCat[] cats) =>
            new GameSession(data, seed, Progress.ForEvent(data, cats), true) { IsEvent = true };

        public int Seed { get; }
        public bool IsPractice { get; }
        public bool IsTutorial { get; private set; }
        /// <summary>It is also a practice.</summary>
        public bool IsEvent { get; private set; }
        /// <summary>What the run is worth in its event. Null until the first wave, and if a button of development has been used.</summary>
        public RunResult EventResult { get; private set; }
        /// <summary>Whether the statistics and the wins count it.</summary>
        private bool Counts => !IsPractice && !IsTutorial;
        public Progress Progress { get; }
        /// <summary>Only for development: makes every upgrade available in this run, whatever the experience.</summary>
        public bool AllUnlocked
        {
            get => allUnlocked;
            set
            {
                allUnlocked = value;
                Progress.Tamper();
            }
        }

        private bool allUnlocked;
        /// <summary>Only for development: the boss that comes in every wave that has one. Null for the one of the seed.</summary>
        public string OnlyBoss
        {
            get => onlyBoss;
            set
            {
                onlyBoss = value;
                Progress.Tamper();
            }
        }

        private string onlyBoss;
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
        /// <summary>The one that comes after this one. Null after the last.</summary>
        public PhaseData NextPhase => PhaseIndex + 1 < PhaseCount ? data.phases[PhaseIndex + 1] : null;
        /// <summary>In the endless mode, which comes after all of them, it is its own.</summary>
        public PhaseData Phase => IsEndless ? data.endless.phase : data.phases[PhaseIndex];
        /// <summary>Whether the player went on after winning. The run can no longer be won, and the cats earn no experience.</summary>
        public bool IsEndless { get; private set; }
        /// <summary>The wave being fought or, while waiting, the next one. Starts at zero.</summary>
        public int WaveIndex { get; private set; }
        /// <summary>No enemy has come out yet in this phase, or in the endless mode.</summary>
        public bool IsStartingPhase => State == SessionState.Waiting && WaveIndex == 0;
        /// <summary>Seconds left until the next wave.</summary>
        public float WaitTime { get; private set; }
        /// <summary>Whether a boss closes a wave of this phase. The index starts at zero.</summary>
        public bool HasBoss(int wave) => IsEndless ? data.endless.HasBoss(wave) : wave == Phase.waves.Length - 1 && !IsTutorial;
        public PhaseMap Map { get; private set; }
        /// <summary>The number that the map of this phase comes from. The same phase and number give the same map.</summary>
        public int MapSeed { get; private set; }
        public Route Route => Map.Route;
        public IReadOnlyList<Enemy> Enemies => enemies;
        public IReadOnlyList<Troop> Troops => troops;
        public IReadOnlyList<Projectile> Projectiles => projectiles;
        public IReadOnlyList<Stain> Stains => stains;
        public IReadOnlyList<Ball> Balls => balls;
        public IReadOnlyList<Bag> Bags => bags;
        public IReadOnlyList<Parcel> Parcels => parcels;
        public IReadOnlyList<Dust> Dust => dust;
        public IReadOnlyList<Egg> Eggs => eggs;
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
        /// <summary>An enemy has just come out, whatever it is and wherever it comes from.</summary>
        public event Action<Enemy> EnemyAppeared;
        /// <summary>An enemy has just gone under the ground.</summary>
        public event Action<Enemy> EnemyBurrowed;
        /// <summary>It is back on the road.</summary>
        public event Action<Enemy> EnemySurfaced;
        /// <summary>Something tried to slow down or to wet an enemy to which that does nothing.</summary>
        public event Action<Enemy> EnemyShruggedOff;
        /// <summary>A boss has just come out.</summary>
        public event Action<Enemy> BossAppeared;
        /// <summary>A boss moved a troop: from where. It goes on asleep if it was.</summary>
        public event Action<Troop, Point> TroopShoved;
        /// <summary>A boss has taken a troop from its cell, or the troop is back in it.</summary>
        public event Action<Enemy, Troop> TroopCaught;
        public event Action<Enemy, Troop> TroopFreed;
        /// <summary>A boss has just started to howl, and the others hurry.</summary>
        public event Action<Enemy> BossHowled;
        /// <summary>A boss has just dropped its pot of honey for good.</summary>
        public event Action<Enemy> PotDropped;
        /// <summary>A boss distracted some troops.</summary>
        public event Action<Enemy> BossLulled;
        /// <summary>A usual attack of a type of troop bounced off a boss and did nothing to it.</summary>
        public event Action<Enemy, TroopData> AttackBounced;
        /// <summary>A boss left a parcel, or one disappeared: what the troops see is not the same.</summary>
        public event Action ParcelsChanged;
        /// <summary>The player moved a prop: its place in <see cref="PhaseMap.Props"/>.</summary>
        public event Action<int> PropMoved;
        /// <summary>A hit with splash: where, and its radius in cells.</summary>
        public event Action<Point, float> Splashed;
        /// <summary>The attack of a type of troop has hit an enemy. Once for each shot, however many it reaches, and not if it bounces off.</summary>
        public event Action<Enemy, TroopData> AttackLanded;
        /// <summary>A ball has touched an enemy, also if it bounces off. Once for each enemy.</summary>
        public event Action<Enemy, Ball> BallTouched;
        /// <summary>A troop used its ability, and where. For the ones that reach everyone, on the troop itself.</summary>
        public event Action<Troop, Point> AbilityUsed;
        /// <summary>A type of troop has just earned enough experience to unlock an upgrade of a tier.</summary>
        public event Action<TroopData, int> UnlockReached;
        public event Action<SessionState> StateChanged;
        /// <summary>
        /// The player has just found a cat, on entering a phase. It comes after <see cref="StateChanged"/>, when the progress is
        /// already saved, and the cat can be bought at once.
        /// </summary>
        public event Action<TroopData> CatFound;

        public float RangeOf(TroopData troop) => troop.range + data.run.rangeOffset;

        /// <summary>With what other troops add to it and what the dust of a boss takes away.</summary>
        public float RangeOf(Troop troop) => RangeOf(troop.Data) + RangeChangeOf(troop);

        /// <summary>In cells: how much its range differs from that of its own values, because of other troops and of dust.</summary>
        public float RangeChangeOf(Troop troop)
        {
            float bonus = RangeBonusOf(troop);
            EnemyData boss = DustOn(troop);
            if (boss == null)
                return bonus;
            float range = troop.Data.range + bonus;
            float left = ReachesWholeMap(troop.Data) ? boss.dustFar : Math.Max(Math.Min(range, boss.dustLeast), range - boss.dustLoss);
            return left - troop.Data.range;
        }

        /// <summary>Whether the dust of a boss leaves it with less range. For the ones on the water, their base counts. The ones that fly are over it.</summary>
        public bool IsInDust(Troop troop) => DustOn(troop) != null;

        private EnemyData DustOn(Troop troop)
        {
            if (troop.Data.flies)
                return null;
            foreach (Dust cloud in dust)
                if (cloud.Position.DistanceTo(troop.Position) <= cloud.Radius)
                    return cloud.Boss;
            return null;
        }

        /// <summary>Whether a boss is so near that the troop cannot use its ability, whose cooldown stops. For the ones that move, their base counts.</summary>
        public bool IsSilenced(Troop troop) => enemies.Exists(e => e.IsActive && e.Data.silenceRange > 0f &&
            e.Position.DistanceTo(troop.Position) <= SilenceRangeOf(e.Data));

        /// <summary>From the centre of the boss, as the range of the troops. Zero for the ones that silence nobody.</summary>
        public float SilenceRangeOf(EnemyData boss) => boss.silenceRange > 0f ? boss.silenceRange + data.run.rangeOffset : 0f;

        /// <summary>How much faster it attacks thanks to others: 0.2 for 20 %. It never adds up; the best one counts.</summary>
        public float HasteOf(Troop troop)
        {
            if (troop.Data.IsSupport)
                return 0f;
            float best = Math.Max(concertLeft > 0f ? concertHaste : 0f, troop.HasteLeft > 0f ? troop.OwnHaste : 0f);
            foreach (Troop other in troops)
                if (Helps(other, troop))
                    best = Math.Max(best, other.Data.haste);
            return best;
        }

        /// <summary>From 0 to 1: how much more slowly it attacks because of the noise of a boss. A cat that plays for it cancels the noise. For the ones that move, their base counts.</summary>
        public float NoiseOn(Troop troop)
        {
            float most = 0f;
            foreach (Enemy enemy in enemies)
                if (enemy.IsActive && enemy.Data.noise > most && !troop.Data.IsSupport &&
                    enemy.Position.DistanceTo(troop.Position) <= NoiseRangeOf(enemy.Data))
                    most = enemy.Data.noise;
            return most > 0f && (concertLeft > 0f || troops.Exists(m => Helps(m, troop))) ? 0f : most;
        }

        /// <summary>From the centre of the boss, as the range of the troops. Zero for the ones without noise.</summary>
        public float NoiseRangeOf(EnemyData boss) => boss.noiseRange > 0f ? boss.noiseRange + data.run.rangeOffset : 0f;

        /// <summary>In cells: what others add to its range.</summary>
        public float RangeBonusOf(Troop troop)
        {
            float best = 0f;
            foreach (Troop other in troops)
                if (other.Data.rangeBonus > best && Helps(other, troop))
                    best = other.Data.rangeBonus;
            return best;
        }

        /// <summary>Whether the first one plays for the second. Props do not stop the music.</summary>
        public bool Helps(Troop musician, Troop troop) =>
            musician.Data.IsSupport && musician.IsAtWork && !troop.Data.IsSupport &&
            musician.Position.DistanceTo(troop.Position) <= RangeOf(musician);

        private bool IsKeptAwake(Troop troop) => troops.Exists(m => m.Data.keepsAwake && m.IsAtWork &&
            m.Position.DistanceTo(troop.Position) <= RangeOf(m));

        /// <summary>The stretch of road that the ball of a troop covers from there, as cells from the start. Empty if it does not roll.</summary>
        public (float from, float to) RollOf(TroopData type, Cell cell, float bonus = 0f)
        {
            float? start = type.rolls ? Route.Beside(cell) : null;
            return start == null ? (0f, 0f) : (Math.Max(0f, start.Value - type.range - bonus), start.Value);
        }

        /// <summary>Whether its range is wider than the map, whatever the cell.</summary>
        public bool ReachesWholeMap(TroopData troop) => troop.range > data.run.gridWidth + data.run.gridHeight / 2f;

        /// <summary>Whether the player has found it, or has it from the start.</summary>
        public bool Has(TroopData troop) => Progress.Has(troop);

        /// <summary>Whether the shop offers it now: the player has it, and there is money for it and ground where it fits.</summary>
        public bool CanBuy(TroopData troop) => Has(troop) && CanAfford(troop) && Map.Suits(troop);

        public bool CanAfford(TroopData troop) => Money >= troop.cost;

        /// <summary>Whether the troop fits in the cell, money aside.</summary>
        public bool CanPlace(TroopData type, Cell cell) =>
            Map.Allows(type, cell) && !troops.Exists(t => t.Cell.Equals(cell));

        /// <summary>Whether a troop placed there would have the point within range, with nothing in between.</summary>
        public bool Covers(TroopData type, Point from, Point to) =>
            from.DistanceTo(to) <= RangeOf(type) && Sees(type, from, to);

        /// <summary>Whether no prop stops it, whatever the distance.</summary>
        public bool Sees(TroopData type, Point from, Point to) => type.flies || Map.CanSee(from, to);

        /// <summary>The way that a troop would follow from there. Null for the ones that do not move.</summary>
        /// <param name="center">Only for the ones that fly.</param>
        public Circuit CircuitOf(TroopData type, Cell cell, Point center) =>
            !type.Moves ? null
            : type.flies ? Circuit.InTheAir(data.run, center, type.circuit)
            : Circuit.OnWater(Map.Water, cell, type.circuit);

        /// <summary>In cells: how far from its base the player can take the centre of its way.</summary>
        public float LeashOf(TroopData type) => type.leash + data.run.rangeOffset;

        /// <summary>Whether the player can choose what the troop goes round.</summary>
        public bool CanCenter(Troop troop) => IsPlaying && troop.Data.flies && troop.Data.Moves && troops.Contains(troop);

        /// <summary>Changes what a troop that flies goes round. Too far from its base, it takes the nearest point that is allowed.</summary>
        public bool CenterTroop(Troop troop, Point center)
        {
            if (!CanCenter(troop))
                return false;
            troop.Center = CenterFor(troop, center);
            Reroute(troop);
            return true;
        }

        /// <summary>The nearest point to the one that the player wants that is not too far from the base.</summary>
        public Point CenterFor(Troop troop, Point wanted)
        {
            float distance = troop.Position.DistanceTo(wanted), most = LeashOf(troop.Data);
            return distance <= most ? wanted : Circuit.Between(troop.Position, wanted, most / distance);
        }

        private void Reroute(Troop troop)
        {
            troop.Circuit = CircuitOf(troop.Data, troop.Cell, troop.Center);
            troop.OnCircuit = false;
        }

        // They go on between waves. Asleep or distracted, they go back to their base and stay there.
        private void MoveTroops()
        {
            foreach (Troop troop in troops)
            {
                troop.HasteLeft = Math.Max(0f, troop.HasteLeft - Step);
                if (troop.Circuit == null)
                    continue;
                float travel = troop.Data.moveSpeed * (troop.HasteLeft > 0f ? 1f + troop.OwnHaste : 1f) * Step;
                if (troop.IsDistracted && (troop.Data.flies || !troop.OnCircuit))
                {
                    troop.OnCircuit = false;
                    GoTowards(troop, troop.Position, travel);
                    continue;
                }
                if (!troop.OnCircuit)
                {
                    troop.Along = troop.Circuit.NearestTo(troop.body);
                    troop.OnCircuit = GoTowards(troop, troop.Circuit.PositionAt(troop.Along), travel);
                    continue;
                }
                if (troop.IsDistracted)
                {
                    // On the water it goes along its way as far as it can, because a straight line could cross the land.
                    float left = troop.Circuit.NearestTo(troop.Position) - troop.Along, length = troop.Circuit.Length;
                    if (Math.Abs(left) > length / 2f)
                        left -= Math.Sign(left) * length;
                    troop.OnCircuit = Math.Abs(left) > travel;
                    travel = Math.Max(-travel, Math.Min(travel, left));
                }
                troop.Along = troop.Circuit.Around(troop.Along + travel);
                troop.body = troop.Circuit.PositionAt(troop.Along);
            }
        }

        /// <summary>Returns whether it gets there.</summary>
        private static bool GoTowards(Troop troop, Point to, float travel)
        {
            float distance = troop.body.DistanceTo(to);
            troop.body = distance <= travel ? to : Circuit.Between(troop.body, to, travel / distance);
            return distance <= travel;
        }

        /// <summary>Buys and places a troop. Returns null, and charges nothing, when it is not allowed.</summary>
        public Troop PlaceTroop(TroopData type, Cell cell)
        {
            if (!IsPlaying || !Has(type) || !CanAfford(type) || !CanPlace(type, cell))
                return null;

            Money -= type.cost;
            if (Counts)
                Progress.Statistics.AddPlaced(type);
            var troop = new Troop(type, cell);
            troops.Add(troop);
            Reroute(troop);
            if (IsStartingPhase)
                WaitTime = 0f;
            return troop;
        }

        /// <summary>Moves a troop that sleeps or is distracted, which goes back to attacking. The others stay where they were placed.</summary>
        public bool MoveTroop(Troop troop, Cell cell)
        {
            if (!CanMove(troop) || !CanPlace(troop.Type, cell))
                return false;
            Take(troop, cell);
            WakeUp(troop);
            return true;
        }

        /// <param name="staysInTheAir">Only its base moves at once, and the cat flies to its new way.</param>
        private void Take(Troop troop, Cell cell, bool staysInTheAir = false)
        {
            Point from = troop.Position;
            troop.Cell = cell;
            // What it goes round moves with its base.
            troop.Center = new Point(troop.Center.X + cell.x - from.X, troop.Center.Y + cell.y - from.Y);
            if (!staysInTheAir)
                troop.body = troop.Position;
            Reroute(troop);
            troop.Beams.Clear();
        }

        private void WakeUp(Troop troop) => troop.WakeUp(IsEndless ? data.endless.naps.catRest : 0f);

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

        /// <summary>Whether the player can upgrade or sell it now. Not while a boss carries it.</summary>
        public bool CanChange(Troop troop) => IsPlaying && !troop.IsCaught && troops.Contains(troop);

        public UpgradeState StateOf(Troop troop, UpgradeData upgrade)
        {
            foreach (UpgradeData bought in troop.Upgrades)
                if (bought == upgrade)
                    return UpgradeState.Bought;
            if (troop.Branch != "" && upgrade.branch != troop.Branch)
                return UpgradeState.Closed;
            if (!AllUnlocked && !Progress.IsUnlocked(troop.Type, upgrade))
                return UpgradeState.Locked;
            if (IsTaken(troop, upgrade))
                return UpgradeState.Taken;
            if (upgrade.tier != troop.Level + 1)
                return UpgradeState.NeedsPrevious;
            if (troop.IsCaught)
                return UpgradeState.Away;
            return Money < upgrade.cost ? UpgradeState.TooExpensive : UpgradeState.Available;
        }

        /// <summary>Only counts the troops on the map: selling one leaves its place to another.</summary>
        private bool IsTaken(Troop troop, UpgradeData upgrade)
        {
            if (data.run.maxedPerBranch <= 0 || upgrade.tier < UpgradeData.MaxTier)
                return false;
            int count = 0;
            foreach (Troop other in troops)
                if (other != troop && other.Type == troop.Type && other.Branch == upgrade.branch && other.Level >= UpgradeData.MaxTier)
                    count++;
            return count >= data.run.maxedPerBranch;
        }

        /// <summary>Buys an upgrade for one troop. Returns false, and charges nothing, when it is not available.</summary>
        public bool Upgrade(Troop troop, UpgradeData upgrade)
        {
            if (!CanChange(troop) || StateOf(troop, upgrade) != UpgradeState.Available)
                return false;
            Money -= upgrade.cost;
            if (Counts)
                Progress.Statistics.AddBought(troop.Type, upgrade);
            float circuit = troop.Data.circuit;
            troop.Add(upgrade);
            if (troop.Data.circuit != circuit)
                Reroute(troop);
            return true;
        }

        public int SellValue(Troop troop) => (int)Math.Round(troop.Spent * data.run.sellShare);

        public bool Sell(Troop troop)
        {
            if (!CanChange(troop))
                return false;
            troops.Remove(troop);
            Money += SellValue(troop);
            return true;
        }

        /// <summary>Null when the troop has none.</summary>
        public AbilityData AbilityOf(Troop troop) => data.AbilityOf(troop.Data);

        public bool CanUseAbility(Troop troop) =>
            State == SessionState.Fighting && troop.IsAtWork && AbilityOf(troop) != null && troop.AbilityWait <= 0f && troops.Contains(troop) && !IsSilenced(troop);

        /// <param name="point">Where it lands, if the player chooses it. The other abilities ignore it.</param>
        public bool UseAbility(Troop troop, Point point = default)
        {
            if (!CanUseAbility(troop))
                return false;

            AbilityData ability = AbilityOf(troop);
            if (ability.aim == AbilityData.AimTroops)
            {
                troop.AbilityWait = ability.cooldown;
                concertHaste = ability.haste;
                concertLeft = ability.duration;
                foreach (Troop other in troops)
                    WakeUp(other);
                AbilityUsed?.Invoke(troop, troop.Position);
                return true;
            }

            if (ability.aim == AbilityData.AimSelf)
            {
                troop.AbilityWait = ability.cooldown;
                troop.OwnHaste = ability.haste;
                troop.HasteLeft = ability.duration;
                AbilityUsed?.Invoke(troop, troop.Body);
                return true;
            }

            List<Enemy> targets = enemies.FindAll(e => e.IsActive && CanReach(troop.Data, e));
            if (ability.aim != AbilityData.AimPoint && targets.Count == 0)
                return false;

            troop.AbilityWait = ability.cooldown;
            if (ability.aim == AbilityData.AimRoad)
            {
                AbilityUsed?.Invoke(troop, troop.Position);
                balls.Add(new Ball(troop.Data, Route.Length, 0f, ability) { Position = Route.PositionAt(Route.Length), Born = now });
                return true;
            }
            if (ability.aim == AbilityData.AimFirst)
            {
                Enemy first = Best(targets, e => e.Distance);
                AbilityUsed?.Invoke(troop, first.Position);
                first.StopRoll();
                first.Distance = Math.Max(0f, first.Distance - (first.IsBoss ? ability.bossBack : ability.back));
                first.Position = Route.PositionAt(first.Distance);
                return true;
            }
            if (ability.aim == AbilityData.AimStop)
            {
                AbilityUsed?.Invoke(troop, troop.Body);
                foreach (Enemy enemy in targets)
                    enemy.Stop(enemy.IsBoss ? ability.bossSlow : 1f, ability.duration);
                return true;
            }
            if (ability.aim == AbilityData.AimLift)
            {
                AbilityUsed?.Invoke(troop, troop.Body);
                foreach (Enemy enemy in targets)
                {
                    enemy.Lift(ability.back, troop.Data.liftTime, troop.Data.liftInterval);
                    Damage(enemy, ability.damage, troop.Level);
                }
                return true;
            }
            if (ability.aim == AbilityData.AimEveryone)
            {
                AbilityUsed?.Invoke(troop, troop.Position);
                Launch(troop, targets, true);
                return true;
            }

            if (ability.aim == AbilityData.AimNearest)
                point = Best(targets, e => -troop.Body.DistanceTo(e.Position)).Position;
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
            TroopData found = IsPractice ? null : Progress.EnterPhase(Phase.id, data, luck);
            SetState(SessionState.Waiting);
            if (found != null)
                CatFound?.Invoke(found);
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
            Progress.Tamper();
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
            concertLeft = 0f;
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
            Progress.Tamper();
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
            Progress.Tamper();
            ClearEnemies();
            EndPhase();
        }

        /// <summary>Only for development: puts one troop to sleep now, whatever the limits of the phase and of the troop.</summary>
        public void DistractOne()
        {
            if (!IsPlaying)
                return;
            Progress.Tamper();
            Distract(1, new Random(), true);
        }

        /// <summary>Only for development.</summary>
        public void AddMoney(int amount)
        {
            Progress.Tamper();
            Money += amount;
        }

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
            {
                if (troop.AbilityWait > 0f && !IsSilenced(troop))
                    troop.AbilityWait = Math.Max(0f, troop.AbilityWait - Step);
                troop.RestLeft = Math.Max(0f, troop.RestLeft - Step);
            }
            MoveTroops();
            if (State == SessionState.Waiting)
            {
                WaitTime -= Step;
                if (WaitTime <= 0f)
                    StartWave();
                return;
            }

            now += Step;
            SpawnEnemies();
            OpenBags();
            OpenEggs();
            TakeNaps();
            howlLeft = Math.Max(0f, howlLeft - Step);
            MoveEnemies();
            CheckParcels();
            foreach (Dust cloud in dust)
                cloud.TimeLeft -= Step;
            dust.RemoveAll(d => d.TimeLeft <= 0f);
            if (State == SessionState.Lost)
                return;
            concertLeft = Math.Max(0f, concertLeft - Step);
            SpreadStains();
            MoveProjectiles();
            MoveBalls();
            AttackWithTroops();
            foreach (Enemy enemy in arrivals)
                Add(enemy);
            arrivals.Clear();
            enemies.RemoveAll(e => !e.IsActive);
            if (spawnQueue.Count == 0 && enemies.Count == 0 && bags.Count == 0 && eggs.Count == 0)
                CompleteWave();
        }

        private void CountWave()
        {
            if (!Counts)
                return;
            if (!isCounted)
                Progress.Statistics.AddRun();
            isCounted = true;
            Progress.Statistics.Reach(data, Phase, WaveIndex + 1);
        }

        private void StartWave()
        {
            // Each wave has its own random numbers, so that skipping one does not change the next.
            var random = new SeededRandom(Seed, PhaseIndex, WaveIndex + 1);
            List<Spawn> spawns = IsEndless
                ? WaveGenerator.CreateEndless(data, WaveIndex, random, BossRandom(0), OnlyBoss)
                : WaveGenerator.Create(data, Phase, WaveIndex, random, BossRandom(0), OnlyBoss);
            foreach (Spawn spawn in spawns)
                spawnQueue.Enqueue(spawn);
            waveSize = spawnQueue.Count;
            CountWave();
            spawnTimer = 0f;
            WaitTime = 0f;
            SetState(SessionState.Fighting);
        }

        /// <summary>The boss of each wave has its own random numbers: first, the ones that choose it, and then the ones of what it does.</summary>
        private Random BossRandom(int use) => new SeededRandom(Seed, PhaseIndex, WaveIndex + 1, use);

        private void SpawnEnemies()
        {
            if (spawnQueue.Count == 0)
                return;
            spawnTimer -= Step;
            if (spawnTimer > 0f)
                return;
            Spawn spawn = spawnQueue.Dequeue();
            var enemy = new Enemy(spawn, Route.PositionAt(0f), spawn.IsBoss ? new BossPlan(spawn, Route, troops.Count, BossRandom(1)) : null);
            // The road starts one cell outside the grid.
            EnemyData type = enemy.Data;
            if (type.burrowLength > 0f)
                enemy.BurrowAt = 1f + Math.Max(0f, Route.Goal - type.burrowFree - type.burrowLength - 1f) * spawn.Moment;
            if (!string.IsNullOrEmpty(type.eggEnemy))
                enemy.EggAt = Route.Goal * (type.eggFrom + (type.eggTo - type.eggFrom) * spawn.Moment);
            Add(enemy);
            if (spawnQueue.Count > 0)
                spawnTimer += spawnQueue.Peek().Delay;
            DistractTroops();
            if (enemy.IsBoss)
                BossAppeared?.Invoke(enemy);
        }

        private void Add(Enemy enemy)
        {
            enemies.Add(enemy);
            if (howlLeft > 0f)
                enemy.Hurry(howlHaste, howlLeft);
            EnemyAppeared?.Invoke(enemy);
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

        /// <summary>Returns how many get distracted.</summary>
        /// <param name="always">Also the ones that have slept a short while ago.</param>
        /// <param name="boss">What distracts them. Null if they fall asleep.</param>
        private int Distract(int count, Random random, bool always = false, EnemyData boss = null)
        {
            // A troop with nowhere to go would never attack again.
            List<Troop> candidates = troops.FindAll(t => t.IsAtWork && (always || IsRested(t)) && !IsKeptAwake(t) && HasRoom(t.Type));
            int done = 0;
            for (; done < count && candidates.Count > 0; done++)
            {
                Troop troop = candidates[random.Next(candidates.Count)];
                candidates.Remove(troop);
                troop.Distract(WaveIndex, boss);
                TroopDistracted?.Invoke(troop);
            }
            return done;
        }

        /// <summary>In the phases, a troop gets distracted at most once in each wave, whatever the reason. In the endless mode, it only needs some time awake.</summary>
        private bool IsRested(Troop troop) => IsEndless ? troop.RestLeft <= 0f : troop.SleptInWave != WaveIndex;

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
                bool surfaces = enemy.Walk(Step);
                enemy.Position = Route.PositionAt(enemy.Distance);
                if (surfaces)
                    EnemySurfaced?.Invoke(enemy);
                if (enemy.Distance >= enemy.BurrowAt)
                    Burrow(enemy);
                if (enemy.Distance >= enemy.EggAt)
                {
                    enemy.EggAt = float.MaxValue;
                    eggs.Add(new Egg(enemy));
                }
                float damage = enemy.PassTime(Step);
                if (enemy.Plan != null)
                    Follow(enemy);
                if (damage > 0f)
                    LoseHealth(enemy, damage);
                if (!enemy.IsActive)
                    continue;
                if (enemy.Distance < Route.Goal)
                    continue;

                enemy.IsActive = false;
                Free(enemy);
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

        /// <summary>What a boss does where it is now.</summary>
        private void Follow(Enemy boss)
        {
            BossPlan plan = boss.Plan;
            if (plan.DashesAt(boss.Distance))
                boss.Dash();
            if (boss.Data.shoveChance > 0f)
                Shove(boss);
            if (plan.OpensAt(boss.Distance))
                boss.OpenUmbrella();
            if (plan.FliesAt(boss.Distance))
                boss.Fly();
            if (boss.Data.greetings > 0)
                Greet(boss);
            if (boss.Data.catches > 0)
                Catch(boss);
            if (plan.HowlsAt(boss.Distance))
                Howl(boss);
            if (plan.EatsAt(boss.Distance))
                boss.Eat();
            if (boss.Data.dustRadius > 0f && (boss.DustAt < 0f || Math.Abs(boss.Distance - boss.DustAt) >= DustEvery))
            {
                boss.DustAt = boss.Distance;
                dust.Add(new Dust(boss.Data, boss.Position));
            }
            int size = plan.BagAt(boss.Distance);
            if (size > 0)
                bags.Add(new Bag(boss.Data, boss.Distance, boss.Position, size));
            if (plan.LeavesParcelAt(boss.Distance))
                LeaveParcel(boss);
            int cats = plan.SleepersAt(boss.Distance);
            if (cats == 0)
                return;
            // Half of the cats, counting the ones that were already asleep, and also the ones that the player has already moved.
            int most = (int)(troops.Count * boss.Data.sleepShare);
            int room = Math.Min(most - plan.Slept, most - troops.FindAll(t => t.IsDistracted).Count);
            int done = Distract(Math.Min(cats, room), plan.Random, boss: boss.Data);
            plan.Slept += done;
            if (done > 0)
                BossLulled?.Invoke(boss);
        }

        private void Howl(Enemy boss)
        {
            boss.Howl();
            howlHaste = boss.Data.howlHaste;
            howlLeft = boss.Data.howlHasteTime;
            foreach (Enemy enemy in enemies)
                if (enemy != boss && enemy.IsActive)
                    enemy.Hurry(howlHaste, howlLeft);
            BossHowled?.Invoke(boss);
        }

        /// <summary>Whoever was attacking it loses it, and starts again with another one.</summary>
        private void Burrow(Enemy enemy)
        {
            enemy.Burrow(now);
            foreach (Troop troop in troops)
                troop.Beams.RemoveAll(b => b.Target == enemy);
            EnemyBurrowed?.Invoke(enemy);
        }

        /// <summary>A plain enemy of this wave that does not come in from the start of the road.</summary>
        private Enemy Hatch(string id, float distance)
        {
            WaveData wave = IsEndless ? data.endless.WaveAt(WaveIndex) : Phase.waves[WaveIndex];
            return new Enemy(new Spawn(data.Enemy(id), null, wave, Phase, 0f), Route.PositionAt(distance)) { Distance = distance };
        }

        private void OpenEggs()
        {
            foreach (Egg egg in eggs)
            {
                egg.TimeLeft -= Step;
                if (egg.TimeLeft <= 0f)
                    Add(Hatch(egg.Inside, egg.Distance));
            }
            eggs.RemoveAll(e => e.TimeLeft <= 0f);
        }

        /// <summary>What was inside an enemy that has just been weakened comes out where it was, a little apart along the road.</summary>
        private void LetOut(Enemy enemy)
        {
            EnemyData type = enemy.Data;
            for (int i = 0; i < type.inside; i++)
            {
                float distance = enemy.LandingDistance + type.insideGap * (i - (type.inside - 1) / 2f);
                // Never at the food already, nor before the start.
                arrivals.Add(Hatch(type.insideEnemy, Math.Max(0f, Math.Min(distance, Math.Max(enemy.LandingDistance, Route.Goal - type.insideGap)))));
            }
        }

        /// <summary>The enemies of a bag are like the plain ones of the wave.</summary>
        private void OpenBags()
        {
            foreach (Bag bag in bags)
            {
                bag.Wait -= Step;
                if (bag.Wait > 0f)
                    continue;
                bag.Wait += bag.Boss.bagGap;
                bag.Left--;
                Add(Hatch(bag.Boss.bagEnemy, bag.Distance));
            }
            bags.RemoveAll(b => b.Left <= 0);
        }

        /// <summary>In a free cell of land that touches the road where the boss is. It leaves none if there is no such cell.</summary>
        private void LeaveParcel(Enemy boss)
        {
            if (parcels.Count >= boss.Data.maxParcels)
                return;
            int x = (int)Math.Round(boss.Position.X), y = (int)Math.Round(boss.Position.Y);
            var free = new List<Cell>();
            foreach (Cell cell in Route.SidesOf(new Cell(x, y)))
                if (Map.AllowsProp(cell) && !troops.Exists(t => t.Cell.Equals(cell)))
                    free.Add(cell);
            if (free.Count == 0)
                return;
            var parcel = new Parcel(boss, free[boss.Plan.Random.Next(free.Count)]);
            parcels.Add(parcel);
            Map.AddParcel(parcel.Cell);
            ParcelsChanged?.Invoke();
        }

        private void CheckParcels()
        {
            foreach (Parcel parcel in parcels)
                parcel.TimeLeft -= Step;
            RemoveParcels(p => p.TimeLeft <= 0f || !p.Boss.IsActive);
        }

        private void RemoveParcels(Predicate<Parcel> match)
        {
            foreach (Parcel parcel in parcels)
                if (match(parcel))
                    Map.RemoveParcel(parcel.Cell);
            if (parcels.RemoveAll(match) > 0)
                ParcelsChanged?.Invoke();
        }

        /// <summary>It tries once with each troop, the first time that it goes by.</summary>
        private void Shove(Enemy boss)
        {
            var cell = new Cell((int)Math.Round(boss.Position.X), (int)Math.Round(boss.Position.Y));
            foreach (Troop troop in troops)
            {
                if (Math.Abs(troop.Cell.x - cell.x) + Math.Abs(troop.Cell.y - cell.y) != 1 || !boss.Plan.Passed.Add(troop) ||
                    boss.Plan.Random.NextDouble() >= boss.Data.shoveChance)
                    continue;
                Cell? to = NearestBesideRoad(troop);
                if (to == null)
                    continue;
                Point from = troop.Position;
                Take(troop, to.Value, troop.Data.flies && !troop.IsDistracted);
                TroopShoved?.Invoke(troop, from);
            }
        }

        /// <summary>It runs to the cats beside the road, one at a time, and each one steps aside when it gets there.</summary>
        private void Greet(Enemy boss)
        {
            if (boss.IsGreeting)
            {
                // The player can sell it or move it meanwhile, and something can send the boss back.
                float left = boss.GreetedAt - boss.Distance;
                if (!troops.Contains(boss.Greeted) || !Route.AllBeside(boss.Greeted.Cell).Contains(boss.GreetedAt) || left > boss.Data.greetFrom)
                {
                    boss.Greeted = null;
                    return;
                }
                if (left > 0f)
                    return;
                Troop cat = boss.Greeted;
                boss.Greeted = null;
                List<Cell> free = PlacesAside(cat);
                if (free.Count == 0)
                    return;
                Point from = cat.Position;
                boss.Plan.Passed.Add(cat);
                boss.Greetings++;
                Take(cat, free[boss.Plan.Random.Next(free.Count)], cat.Data.flies && !cat.IsDistracted);
                TroopShoved?.Invoke(cat, from);
                return;
            }
            if (boss.Greetings >= boss.Data.greetings)
                return;

            float nearest = Math.Min(boss.Distance + boss.Data.greetFrom, Route.Goal - boss.Data.greetFree);
            foreach (Troop troop in troops)
            {
                if (troop.Type.onWater || troop.IsCaught || boss.Plan.Passed.Contains(troop) || Array.IndexOf(boss.Data.greetSkips, troop.Type.id) >= 0)
                    continue;
                foreach (float place in Route.AllBeside(troop.Cell))
                {
                    if (place <= boss.Distance || place > nearest || place == nearest && boss.IsGreeting || PlacesAside(troop).Count == 0)
                        continue;
                    boss.Greeted = troop;
                    boss.GreetedAt = nearest = place;
                }
            }
        }

        /// <summary>The free cells around a troop where it fits and that do not touch the road. The diagonal ones, only if there is no other.</summary>
        private List<Cell> PlacesAside(Troop troop)
        {
            var sides = new List<Cell>();
            var corners = new List<Cell>();
            for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                {
                    var cell = new Cell(troop.Cell.x + x, troop.Cell.y + y);
                    if (CanPlace(troop.Type, cell) && Route.Beside(cell) == null)
                        (x == 0 || y == 0 ? sides : corners).Add(cell);
                }
            return sides.Count > 0 ? sides : corners;
        }

        /// <summary>It takes a cat beside it, once in each part of the road, and the cat escapes after a while.</summary>
        private void Catch(Enemy boss)
        {
            if (boss.Caught != null)
            {
                boss.CaughtLeft -= Step;
                if (boss.CaughtLeft <= 0f)
                    Free(boss);
            }
            boss.Plan.WantsCat |= boss.Plan.CatchesAt(boss.Distance);
            if (!boss.Plan.WantsCat || boss.Caught != null)
                return;
            var cell = new Cell((int)Math.Round(boss.Position.X), (int)Math.Round(boss.Position.Y));
            List<Troop> beside = troops.FindAll(t => t.IsAtWork && !t.Type.onWater && !t.Type.flies && !boss.Plan.Passed.Contains(t) &&
                Math.Abs(t.Cell.x - cell.x) + Math.Abs(t.Cell.y - cell.y) == 1);
            if (beside.Count == 0)
                return;
            Troop cat = beside[boss.Plan.Random.Next(beside.Count)];
            boss.Plan.WantsCat = false;
            boss.Plan.Passed.Add(cat);
            boss.Caught = cat;
            boss.CaughtLeft = boss.Data.catchTime;
            cat.BeCaught();
            TroopCaught?.Invoke(boss, cat);
        }

        /// <summary>The cat that a boss carries, if any, goes back to its cell.</summary>
        private void Free(Enemy boss)
        {
            Troop cat = boss.Caught;
            if (cat == null)
                return;
            boss.Caught = null;
            cat.BeFreed();
            TroopFreed?.Invoke(boss, cat);
        }

        /// <summary>The nearest free cell where the troop fits and that touches the road. Null if there is none.</summary>
        private Cell? NearestBesideRoad(Troop troop)
        {
            Cell? best = null;
            float distance = float.MaxValue;
            for (int x = 0; x < data.run.gridWidth; x++)
                for (int y = 0; y < data.run.gridHeight; y++)
                {
                    var cell = new Cell(x, y);
                    float away = troop.Position.DistanceTo(new Point(x, y));
                    if (away >= distance || !CanPlace(troop.Type, cell) || Route.Beside(cell) == null)
                        continue;
                    best = cell;
                    distance = away;
                }
            return best;
        }

        private void SpreadStains()
        {
            foreach (Stain stain in stains)
            {
                stain.TimeLeft -= Step;
                foreach (Enemy enemy in enemies)
                    if (enemy.IsActive && CanReach(stain.Source, enemy) && !stain.Touch(enemy))
                        EnemyShruggedOff?.Invoke(enemy);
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
                    Hit(projectile.Target, projectile.Source, projectile.LeavesStain, projectile.IsAbility);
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
                if (!troop.IsAtWork || troop.Data.IsSupport)
                    continue;
                foreach (Beam beam in troop.Beams)
                    beam.Time += Step;
                FinishBurst(troop);
                troop.Cooldown = Math.Max(0f, troop.Cooldown - Step * (1f - NoiseOn(troop)));
                // The tolerance absorbs rounding, which would otherwise delay every attack by one step.
                if (troop.Cooldown > Step / 10f)
                    continue;

                List<Enemy> targets = FindTargets(troop);
                if (targets.Count == 0)
                    continue;

                troop.Cooldown = troop.Data.attackInterval / (1f + HasteOf(troop));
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
        /// <param name="isAbility">Nothing deflects it.</param>
        private void Launch(Troop troop, List<Enemy> targets, bool isAbility = false)
        {
            if (targets.Count == 0)
                return;
            if (troop.Data.rolls)
            {
                (float from, float to) = RollOf(troop.Data, troop.Cell, RangeChangeOf(troop));
                balls.Add(new Ball(troop.Data, to, from) { Position = Route.PositionAt(to) });
                return;
            }
            if (troop.Data.ramp > 0f)
            {
                // Nothing deflects a laser: it is the answer to the umbrella.
                foreach (Beam beam in troop.Beams)
                    Damage(beam.Target, beam.Target.DamageFrom(troop.Type.id, troop.Data.damage *
                        (1f + Math.Min(troop.Data.rampMax, troop.Data.ramp * beam.Time))), troop.Level);
                return;
            }
            Enemy first = Best(targets, e => e.Distance);
            foreach (Enemy target in targets)
            {
                if (troop.Data.projectileSpeed > 0f)
                    projectiles.Add(new Projectile(troop, target, target == first, isAbility));
                else
                    Hit(target, troop.Data, target == first, isAbility);
            }
        }

        private void EarnExperience(Troop troop)
        {
            if (IsPractice || IsEndless)
                return;
            float earned = PointsPerAttack(troop) * data.run.ExperienceShare(troops.Count);
            AddExperience(troop.Type, earned);
            // Whoever helps earns the mean of what the troops that it helps do, so their number neither raises nor lowers it.
            foreach (Troop musician in troops)
                if (Helps(musician, troop))
                    AddExperience(musician.Type, earned / troops.FindAll(t => Helps(musician, t)).Count);
        }

        private void AddExperience(TroopData type, float earned)
        {
            partialExperience.TryGetValue(type.id, out float points);
            points += earned;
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
            if (troop.Data.rolls)
            {
                (float from, float to) = RollOf(troop.Data, troop.Cell, RangeChangeOf(troop));
                return enemies.FindAll(e => e.IsActive && CanReach(troop.Data, e) && e.Distance >= from && e.Distance <= to);
            }

            float range = RangeOf(troop);
            List<Enemy> targets = enemies.FindAll(e => e.IsActive && CanReach(troop.Data, e) &&
                troop.Body.DistanceTo(e.Position) <= range && Sees(troop.Data, troop.Body, e.Position));
            if (troop.Data.ramp > 0f)
                return Point(troop, targets);
            if (troop.Data.lifts > 0)
            {
                targets.Sort((a, b) => b.Distance.CompareTo(a.Distance));
                return targets.GetRange(0, Math.Min(targets.Count, troop.Data.lifts));
            }
            if (troop.Data.jet > 0f && targets.Count > 0)
                return InLine(troop, Best(targets, e => -troop.Body.DistanceTo(e.Position)), targets);
            if (troop.Data.target == TroopData.TargetAll || targets.Count <= 1)
                return targets;
            return new List<Enemy>
            {
                troop.Data.target == TroopData.TargetNearest
                    ? Best(targets, e => -troop.Body.DistanceTo(e.Position))
                    : Best(targets, e => e.Distance)
            };
        }

        /// <summary>The ones that a jet towards the first one goes through, up to the end of its range.</summary>
        private List<Enemy> InLine(Troop troop, Enemy first, List<Enemy> targets)
        {
            Point from = troop.Body;
            float length = from.DistanceTo(first.Position);
            if (length <= 0f)
                return targets;
            float x = (first.Position.X - from.X) / length, y = (first.Position.Y - from.Y) / length;
            float reach = RangeOf(troop);
            troop.JetEnd = new Point(from.X + x * reach, from.Y + y * reach);
            return targets.FindAll(e =>
            {
                float dx = e.Position.X - from.X, dy = e.Position.Y - from.Y;
                return dx * x + dy * y >= 0f && Math.Abs(dx * y - dy * x) <= troop.Data.jet;
            });
        }

        /// <summary>It keeps the enemies that it still reaches and, with what it has left, points at the ones with most health.</summary>
        private static List<Enemy> Point(Troop troop, List<Enemy> targets)
        {
            troop.Beams.RemoveAll(b => !targets.Contains(b.Target));
            targets.RemoveAll(e => troop.Beams.Exists(b => b.Target == e));
            while (troop.Beams.Count < Math.Max(1, troop.Data.beams) && targets.Count > 0)
            {
                Enemy next = Best(targets, e => e.Health);
                targets.Remove(next);
                troop.Beams.Add(new Beam { Target = next });
            }
            return troop.Beams.ConvertAll(b => b.Target);
        }

        private void MoveBalls()
        {
            foreach (Ball ball in balls)
            {
                ball.Distance -= ball.Speed * Step;
                ball.Position = Route.PositionAt(ball.Distance);
                foreach (Enemy enemy in enemies)
                {
                    // The ball of an ability that was already rolling when it went under the ground still hits it.
                    bool reaches = CanReach(ball.Source, enemy) || ball.IsAbility && IsLate(enemy, ball.Source) && enemy.BurrowedAt >= ball.Born;
                    if (!enemy.IsActive || !reaches || !ball.Touches(enemy, BallRadius))
                        continue;
                    BallTouched?.Invoke(enemy, ball);
                    if (ball.IsAbility)
                        Strike(enemy, ball);
                    else if (!Bounces(enemy, ball.Source))
                        Affect(enemy, ball.Source);
                }
            }
            balls.RemoveAll(b => b.Distance <= b.End);
        }

        /// <summary>What an ability that covers the road does to each enemy.</summary>
        private void Strike(Enemy enemy, Ball ball)
        {
            if (ball.Source.wet > 0f)
                Wet(enemy, ball.Source);
            if (ball.Damage > 0f)
                Damage(enemy, ball.Damage, ball.Source.Level);
            enemy.StopRoll();
            enemy.Distance = Math.Max(0f, enemy.Distance - (enemy.IsBoss ? ball.Ability.bossBack : ball.Ability.back));
            enemy.Position = Route.PositionAt(enemy.Distance);
        }

        private static Enemy Best(List<Enemy> candidates, Func<Enemy, float> score)
        {
            Enemy best = candidates[0];
            foreach (Enemy enemy in candidates)
                if (score(enemy) > score(best))
                    best = enemy;
            return best;
        }

        private static bool CanReach(TroopData troop, Enemy enemy) => !enemy.IsUnderground && (troop.reachesHigh || !enemy.FliesHigh);

        /// <summary>Whether the only thing that stops the troop is the ground. That does not stop an ability that was already going.</summary>
        private static bool IsLate(Enemy enemy, TroopData troop) => enemy.IsUnderground && (troop.reachesHigh || !enemy.FliesHigh);

        /// <summary>Affects the target and, if the troop has splash, the enemies nearest to it.</summary>
        /// <param name="isAbility">Nothing deflects it.</param>
        private void Hit(Enemy target, TroopData troop, bool leavesStain, bool isAbility)
        {
            // It may have taken off or gone under the ground while this was in the air.
            bool lands = (CanReach(troop, target) || isAbility && IsLate(target, troop)) && (isAbility || !Bounces(target, troop));
            if (lands && leavesStain && troop.stainTargets > 0)
                stains.Add(new Stain(troop, target));
            if (troop.splashRadius <= 0f)
            {
                if (lands)
                {
                    Affect(target, troop);
                    AttackLanded?.Invoke(target, troop);
                }
                return;
            }

            Point center = target.Position;
            List<Enemy> others = enemies.FindAll(
                e => e != target && e.IsActive && CanReach(troop, e) && center.DistanceTo(e.Position) <= troop.splashRadius);
            others.Sort((a, b) => center.DistanceTo(a.Position).CompareTo(center.DistanceTo(b.Position)));
            Splashed?.Invoke(center, troop.splashRadius);
            if (lands)
                Affect(target, troop);
            int most = troop.splashTargets > 0 ? Math.Min(others.Count, troop.splashTargets - 1) : others.Count;
            for (int i = 0; i < most; i++)
                if (isAbility || !Bounces(others[i], troop))
                {
                    Affect(others[i], troop);
                    lands = true;
                }
            if (lands)
                AttackLanded?.Invoke(target, troop);
        }

        /// <summary>Call it once for each usual attack that lands on an enemy, lasers aside. If it is true, the attack does nothing to it.</summary>
        private bool Bounces(Enemy enemy, TroopData troop)
        {
            if (!enemy.IsActive || !enemy.Deflects())
                return false;
            AttackBounced?.Invoke(enemy, troop);
            return true;
        }

        private void Affect(Enemy enemy, TroopData troop)
        {
            enemy.StopRoll();
            if (troop.wet > 0f)
                Wet(enemy, troop);
            if (troop.lifts > 0)
                enemy.Lift(troop.liftBack, troop.liftTime, troop.liftInterval);
            if (troop.slow > 0f && !enemy.Slow(troop.slow, troop.slowTime, troop.slowDamage, troop.Level))
                EnemyShruggedOff?.Invoke(enemy);
            float burn = troop.burn + troop.burnShare * troop.damage;
            if (burn > 0f)
                enemy.Burn(burn, troop.burnTime, troop.Level);
            if (troop.damage > 0f)
                Damage(enemy, enemy.DamageFrom(troop.id, troop.damage), troop.Level);
            if (troop.push > 0f && enemy.IsActive && enemy.PushWait <= 0f)
                Push(enemy, troop);
        }

        private void Wet(Enemy enemy, TroopData troop)
        {
            if (!enemy.Wet(troop.wet, troop.wetTime))
                EnemyShruggedOff?.Invoke(enemy);
        }

        private void Push(Enemy enemy, TroopData troop)
        {
            enemy.PushWait = troop.pushInterval;
            float from = enemy.Distance;
            // At most half of what it walks between pushes, so that nobody stays on the road forever.
            float back = Math.Min(troop.push, enemy.WalkingSpeed * troop.pushInterval / 2f);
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
        private void Damage(Enemy enemy, float amount, int level)
        {
            enemy.StopRoll();
            LoseHealth(enemy, enemy.Boosted(amount, level));
        }

        private void LoseHealth(Enemy enemy, float amount)
        {
            if (!enemy.IsActive)
                return;
            if (enemy.Suffer(amount))
                PotDropped?.Invoke(enemy);
            if (enemy.Health > 0f)
                return;
            enemy.IsActive = false;
            Free(enemy);
            Money += enemy.Data.reward;
            // What it had not laid yet pays now, so that being quick costs nothing.
            if (enemy.EggAt < float.MaxValue)
                Money += data.Enemy(enemy.Data.eggEnemy).reward;
            if (enemy.Data.inside > 0)
                LetOut(enemy);
            points += data.ranking.PointsOf(enemy);
            if (Counts)
                Progress.Statistics.AddWeakened(enemy);
            EnemyWeakened?.Invoke(enemy);
        }

        private void CompleteWave()
        {
            projectiles.Clear();
            balls.Clear();
            stains.Clear();
            dust.Clear();
            howlLeft = 0f;
            RemoveParcels(p => true);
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

        private void EndPhase()
        {
            if (Counts)
                Progress.Statistics.AddCleared(Phase);
            SetState(PhaseIndex < PhaseCount - 1 ? SessionState.PhaseCleared : SessionState.Won);
        }

        private void ClearEnemies()
        {
            spawnQueue.Clear();
            foreach (Enemy enemy in enemies)
                Free(enemy);
            enemies.Clear();
            arrivals.Clear();
            eggs.Clear();
            bags.Clear();
            dust.Clear();
            howlLeft = 0f;
            RemoveParcels(p => true);
            projectiles.Clear();
            balls.Clear();
            stains.Clear();
        }

        /// <summary>What the run is worth until now. Without waves if none has come out.</summary>
        public RunResult Result
        {
            get
            {
                int waves = State == SessionState.Waiting ? WaveIndex : WaveIndex + 1;
                for (int i = 0; i < PhaseIndex; i++)
                    waves += data.phases[i].waves.Length;
                int money = Money;
                foreach (Troop troop in troops)
                    money += SellValue(troop);
                return new RunResult { waves = waves, points = points, money = money };
            }
        }

        /// <summary>Call it also when the player leaves the run, which ends it. Each wave that starts counts, so closing the game loses little.</summary>
        public void Rank()
        {
            // Between waves there is nothing new to tell.
            if (State == SessionState.Waiting)
                return;
            if (IsEvent)
                EventResult = Progress.IsTampered ? null : Result;
            if (!Counts)
                return;
            RunResult run = Result;
            // It replaces what this same run was worth before, even if it had more money then.
            Progress.SetBest(bestBefore == null || data.ranking.ScoreOf(run) > data.ranking.ScoreOf(bestBefore) ? run : bestBefore);
        }

        private void SetState(SessionState state)
        {
            State = state;
            // Before anyone hears about it, because the progress is saved then. Practice runs leave no trace.
            if (Counts && state == SessionState.Won)
                Progress.AddWin();
            else if (Counts && state == SessionState.Lost && IsEndless)
                IsNewRecord = Progress.LoseEndless(WaveIndex + 1);
            if (state == SessionState.Fighting || IsOver)
                Rank();
            StateChanged?.Invoke(state);
        }
    }
}
