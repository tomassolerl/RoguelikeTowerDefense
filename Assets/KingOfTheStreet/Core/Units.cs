using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    public sealed class Enemy
    {
        public EnemyData Data { get; }
        /// <summary>Null for a plain enemy.</summary>
        public VariantData Variant { get; }
        /// <summary>The run is lost if it escapes.</summary>
        public bool IsBoss { get; }
        public float MaxHealth { get; }
        /// <summary>Cells per second, while nothing slows it down.</summary>
        public float Speed { get; }
        public bool FliesHigh => Variant != null && Variant.fliesHigh || IsFlying;
        /// <summary>Whether it is a boss that flies high for a while. What it already had goes on.</summary>
        public bool IsFlying => flightLeft > 0f;
        public bool IsSlowed => slowLeft > 0f && slow > 0f;
        /// <summary>Whether it is under the ground. Nothing hits it, but what it already had goes on.</summary>
        public bool IsUnderground => burrowLeft > 0f;
        /// <summary>From 0 to 1: how fast it rolls, between the start and the most that it gets to.</summary>
        public float Roll => Data.rollSpeed > 0f ? Math.Min(1f, rolled / Data.rollTime) : 0f;
        internal float CurrentSpeed => IsLifted || IsStanding ? 0f : WalkingSpeed;
        /// <summary>The same, even if it is standing still now.</summary>
        internal float WalkingSpeed => Speed * (IsHurried ? 1f + hurry : 1f) * (HasLostPot ? 1f + Data.potHaste : 1f) * (IsDashing || IsGreeting ? Data.dashSpeed : 1f) *
            (Data.rollSpeed > 0f ? 1f + (Data.rollSpeed / Data.speed - 1f) * Roll : 1f) * (1f + (RageGrowth - 1f) * Rage) *
            (HasUmbrella ? 1f - Data.umbrellaSlow : 1f) * (IsSlowed ? 1f - slow : 1f) * (IsStopped ? 1f - stop : 1f);
        /// <summary>Whether it is running, as some bosses do. What slows it down also slows its run.</summary>
        public bool IsDashing => dashLeft > 0f;
        /// <summary>Whether it is running towards a cat, to greet it. What slows it down also slows its run.</summary>
        public bool IsGreeting => Greeted != null;
        /// <summary>From 0 to 1: how angry it is, if losing health makes it faster.</summary>
        public float Rage => Data.rageSpeed > 0f ? 1f - Health / MaxHealth : 0f;
        private float RageGrowth => Data.rageSpeed > 0f ? Data.rageSpeed / Data.speed : 1f;
        /// <summary>The cat that it carries. Null for none.</summary>
        public Troop Caught { get; internal set; }
        /// <summary>Whether the howl of a boss makes it go faster. What slows it down still does.</summary>
        public bool IsHurried => hurryLeft > 0f;
        /// <summary>Whether it is a boss that stands still to howl.</summary>
        public bool IsHowling => howlLeft > 0f;
        /// <summary>Whether it is a boss that stands still to eat, and gets health back.</summary>
        public bool IsEating => mealLeft > 0f;
        /// <summary>A hit can still move it, but it goes on with what it does.</summary>
        public bool IsStanding => IsHowling || IsEating;
        /// <summary>Whether it dropped its pot of honey. Since then it is angry and goes faster, and it does not eat.</summary>
        public bool HasLostPot { get; private set; }
        /// <summary>Whether its umbrella is open. Then it goes slower, and some of the usual attacks bounce off it.</summary>
        public bool HasUmbrella => umbrellaLeft > 0f;
        /// <summary>Whether any troop hurts it more than usual.</summary>
        public bool IsWet => wetLeft > 0f;
        /// <summary>Whether it is in the air. It does not move until it is left farther back.</summary>
        public bool IsLifted => liftLeft > 0f;
        /// <summary>From 0 to 1: how much of the time in the air has gone by.</summary>
        public float LiftProgress => IsLifted ? 1f - liftLeft / liftTime : 0f;
        /// <summary>Cells from the start of the route where it comes down. The same as <see cref="Distance"/> on the ground.</summary>
        public float LandingDistance => IsLifted ? Math.Max(0f, Distance - liftBack) : Distance;
        /// <summary>Whether an ability has stopped it or, if it is a boss, made it slower.</summary>
        public bool IsStopped => stopLeft > 0f;
        public float Health { get; internal set; }
        /// <summary>Cells covered since the start of the route.</summary>
        public float Distance { get; internal set; }
        public Point Position { get; internal set; }
        /// <summary>False once it is weakened or has escaped.</summary>
        public bool IsActive { get; internal set; } = true;

        public bool IsBurning => burnLeft > 0f;
        /// <summary>Whether a type of troop hurts it more than usual.</summary>
        public bool IsMarked => markBonus > 0f;

        private readonly float boost;
        private readonly int boostLevel;
        private float slow;
        private float slowLeft;
        private float slowDamage;
        private int slowLevel;
        private float burn;
        private int burnLevel;
        private float burnLeft;
        private string markedFor;
        private float markBonus;
        private float wet;
        private float wetLeft;
        private float stop;
        private float stopLeft;
        private float liftLeft;
        private float liftBack;
        private float liftWait;
        private float liftTime;
        internal float PushWait;
        /// <summary>Cells from the start of the road where it goes under the ground, and where it lays its egg. Out of reach once it has done it, or if it never does.</summary>
        internal float BurrowAt = float.MaxValue;
        internal float EggAt = float.MaxValue;
        /// <summary>When it went under the ground, in the time of the session.</summary>
        internal float BurrowedAt;
        /// <summary>Cells that it still has to cover under the ground.</summary>
        private float burrowLeft;
        /// <summary>Seconds that it has rolled since the last hit.</summary>
        private float rolled;
        /// <summary>What it does along the road, if it is a boss that does something.</summary>
        internal readonly BossPlan Plan;
        private float dashLeft;
        private float umbrellaLeft;
        private float flightLeft;
        private float hurry;
        private float hurryLeft;
        private float howlLeft;
        private float mealLeft;
        /// <summary>Health that it has lost since it started to eat.</summary>
        private float mealDamage;
        /// <summary>Where its last cloud of dust is, in cells from the start of the road. Negative before the first one.</summary>
        internal float DustAt = -1f;
        /// <summary>The cat towards which it runs, and where on the road that cat is.</summary>
        internal Troop Greeted;
        internal float GreetedAt;
        /// <summary>How many it has made step aside.</summary>
        internal int Greetings;
        /// <summary>Seconds until the cat that it carries escapes.</summary>
        internal float CaughtLeft;

        /// <param name="plan">Null for one that only walks.</param>
        internal Enemy(Spawn spawn, Point position, BossPlan plan = null)
        {
            Plan = plan;
            Data = spawn.Enemy;
            Variant = spawn.Variant;
            IsBoss = spawn.IsBoss;
            Health = MaxHealth = spawn.Health;
            boost = spawn.Boost;
            boostLevel = spawn.BoostLevel;
            Speed = spawn.Speed;
            Position = position;
        }

        internal void Burrow(float now)
        {
            BurrowAt = float.MaxValue;
            BurrowedAt = now;
            burrowLeft = Data.burrowLength;
        }

        /// <summary>Goes forward. Returns whether it comes out of the ground now.</summary>
        internal bool Walk(float seconds)
        {
            float step = CurrentSpeed * seconds;
            Distance += step;
            // One that rolls starts again when something holds it.
            rolled = step > 0f ? rolled + seconds : 0f;
            if (!IsUnderground)
                return false;
            burrowLeft -= step;
            return !IsUnderground;
        }

        /// <summary>A hit stops its roll, and it starts again. What hurts little by little does not.</summary>
        internal void StopRoll() => rolled = 0f;

        internal void Dash() => dashLeft = Data.dashTime;

        internal void Fly() => flightLeft = Data.flightTime;

        internal void Howl() => howlLeft = Data.howlTime;

        internal void Hurry(float share, float seconds)
        {
            hurry = IsHurried ? Math.Max(hurry, share) : share;
            hurryLeft = Math.Max(hurryLeft, seconds);
        }

        internal void Eat()
        {
            if (HasLostPot)
                return;
            mealLeft = Data.mealTime;
            mealDamage = 0f;
        }

        /// <summary>Returns whether it drops its pot because of this damage.</summary>
        internal bool Suffer(float amount)
        {
            Health = Math.Max(0f, Health - amount);
            if (!IsEating || Health <= 0f)
                return false;
            mealDamage += amount;
            if (mealDamage < MaxHealth * Data.potDamage)
                return false;
            mealLeft = 0f;
            return HasLostPot = true;
        }

        internal void OpenUmbrella() => umbrellaLeft = Data.umbrellaTime;

        /// <summary>Whether a usual attack that lands now does nothing to it. Each attack asks once.</summary>
        internal bool Deflects() => HasUmbrella && Plan != null && Plan.Random.NextDouble() < Data.umbrellaBounce;

        /// <summary>
        /// Slowness does not add up: the strongest one stays, and each hit starts the time again. One that nothing slows
        /// down still takes the damage of it. Returns whether it slows it down.
        /// </summary>
        internal bool Slow(float amount, float seconds, float damagePerSecond, int level)
        {
            if (Data.slippery)
                amount = 0f;
            if (amount <= 0f && damagePerSecond <= 0f)
                return false;
            bool isOn = slowLeft > 0f;
            slowLevel = isOn ? Math.Max(slowLevel, level) : level;
            slow = isOn ? Math.Max(slow, amount) : amount;
            slowDamage = isOn ? Math.Max(slowDamage, damagePerSecond) : damagePerSecond;
            slowLeft = Math.Max(slowLeft, seconds);
            return amount > 0f;
        }

        /// <summary>Burns do not add up either.</summary>
        internal void Burn(float damagePerSecond, float seconds, int level)
        {
            burnLevel = IsBurning ? Math.Max(burnLevel, level) : level;
            burn = IsBurning ? Math.Max(burn, damagePerSecond) : damagePerSecond;
            burnLeft = Math.Max(burnLeft, seconds);
        }

        /// <summary>Being wet does not add up either. Returns whether it gets wet.</summary>
        internal bool Wet(float bonus, float seconds)
        {
            if (Data.slippery)
                return false;
            wet = IsWet ? Math.Max(wet, bonus) : bonus;
            wetLeft = Math.Max(wetLeft, seconds);
            return true;
        }

        /// <param name="share">From 0 to 1: the speed that it loses.</param>
        internal void Stop(float share, float seconds)
        {
            stop = IsStopped ? Math.Max(stop, share) : share;
            stopLeft = Math.Max(stopLeft, seconds);
        }

        /// <summary>Nothing happens to a boss, nor to one that was lifted a short while ago.</summary>
        internal void Lift(float back, float seconds, float interval)
        {
            if (IsBoss || !IsActive || IsLifted || liftWait > 0f)
                return;
            // At most half of what it walks until the next time, so that nobody stays on the road forever.
            liftBack = Math.Min(back, CurrentSpeed * interval / 2f);
            liftLeft = liftTime = seconds;
            liftWait = seconds + interval;
        }

        internal void Mark(string troopId, float bonus)
        {
            markedFor = troopId;
            markBonus = bonus;
        }

        internal float DamageFrom(string troopId, float amount) =>
            IsMarked && markedFor == troopId ? amount * (1f + markBonus) : amount;

        /// <summary>The troops with enough upgrades hit harder. The damage of the others is never reduced.</summary>
        internal float Boosted(float amount, int level) => (level >= boostLevel ? amount * boost : amount) * (IsWet ? 1f + wet : 1f);

        /// <summary>Returns the damage that the slowness and the burn do to its health meanwhile.</summary>
        internal float PassTime(float seconds)
        {
            float damage = (slowLeft > 0f ? Boosted(slowDamage * seconds, slowLevel) : 0f) +
                (IsBurning ? Boosted(burn * seconds, burnLevel) : 0f);
            slowLeft = Math.Max(0f, slowLeft - seconds);
            burnLeft = Math.Max(0f, burnLeft - seconds);
            PushWait = Math.Max(0f, PushWait - seconds);
            wetLeft = Math.Max(0f, wetLeft - seconds);
            stopLeft = Math.Max(0f, stopLeft - seconds);
            dashLeft = Math.Max(0f, dashLeft - seconds);
            umbrellaLeft = Math.Max(0f, umbrellaLeft - seconds);
            flightLeft = Math.Max(0f, flightLeft - seconds);
            hurryLeft = Math.Max(0f, hurryLeft - seconds);
            howlLeft = Math.Max(0f, howlLeft - seconds);
            if (IsEating)
            {
                Health = Math.Min(MaxHealth, Health + MaxHealth * Data.mealHealth * Math.Min(seconds, mealLeft) / Data.mealTime);
                mealLeft = Math.Max(0f, mealLeft - seconds);
            }
            liftWait = Math.Max(0f, liftWait - seconds);
            if (IsLifted)
            {
                liftLeft = Math.Max(0f, liftLeft - seconds);
                if (!IsLifted)
                    Distance = Math.Max(0f, Distance - liftBack);
            }
            return damage;
        }
    }

    public sealed class Troop
    {
        private readonly List<UpgradeData> upgrades = new List<UpgradeData>();

        /// <summary>What the shop sells, without upgrades.</summary>
        public TroopData Type { get; }
        /// <summary>Its current values, with its own upgrades.</summary>
        public TroopData Data { get; private set; }
        public Cell Cell { get; internal set; }
        /// <summary>It does not attack until the player moves it.</summary>
        public bool IsDistracted { get; private set; }
        /// <summary>The boss that has its attention. Null for one that has fallen asleep by itself, and for one that attacks.</summary>
        public EnemyData DistractedBy { get; private set; }
        /// <summary>The rules are the same for one that sleeps and for one that a boss distracts. Only what the player sees changes.</summary>
        public bool IsAsleep => IsDistracted && DistractedBy == null;
        /// <summary>A boss carries it. Until it is back in its cell, which nobody can take, it does nothing and the player cannot change it.</summary>
        public bool IsCaught { get; private set; }
        /// <summary>Whether it pays attention and is in its place.</summary>
        public bool IsAtWork => !IsDistracted && !IsCaught;
        /// <summary>The last wave of the phase in which it fell asleep or a boss distracted it. Negative for none.</summary>
        internal int SleptInWave { get; private set; } = -1;
        /// <summary>Seconds before it can get distracted again, whatever the reason, in the endless mode.</summary>
        internal float RestLeft;
        /// <summary>Where it was placed. The ones that move have their base there.</summary>
        public Point Position => new Point(Cell.x, Cell.y);
        /// <summary>Where the cat is now, and where it attacks from.</summary>
        public Point Body => Data.Moves ? body : Position;
        /// <summary>The way that it follows. Null for the ones that do not move.</summary>
        public Circuit Circuit { get; internal set; }
        /// <summary>What the player chose for the ones that fly: they go round it.</summary>
        public Point Center { get; internal set; }
        internal Point body;
        /// <summary>Cells from the start of its way.</summary>
        internal float Along;
        /// <summary>Where its last jet went. Only for the ones that have it.</summary>
        public Point JetEnd { get; internal set; }
        /// <summary>Whether its own ability makes it faster now.</summary>
        public bool IsHasty => HasteLeft > 0f;
        /// <summary>Whether it is on its way, and not going to it or to its base.</summary>
        internal bool OnCircuit;
        /// <summary>Seconds left of what its own ability gives it.</summary>
        internal float HasteLeft;
        internal float OwnHaste;
        /// <summary>From the first to the last.</summary>
        public IReadOnlyList<UpgradeData> Upgrades => upgrades;
        public int Level => upgrades.Count;
        /// <summary>Empty until it takes one.</summary>
        public string Branch => Level == 0 ? "" : upgrades[Level - 1].branch ?? "";
        /// <summary>Its price and that of its upgrades.</summary>
        public int Spent { get; private set; }
        /// <summary>Seconds until its ability is ready.</summary>
        public float AbilityWait { get; internal set; }
        internal float Cooldown;
        internal int ShotsLeft;
        internal float ShotWait;
        internal readonly List<Beam> Beams = new List<Beam>();
        /// <summary>The enemies that it is pointing at, if its damage grows while it does not change.</summary>
        public IEnumerable<Enemy> PointedAt
        {
            get
            {
                foreach (Beam beam in Beams)
                    yield return beam.Target;
            }
        }

        /// <summary>From 0 to 1: how much its damage on one of them has grown, out of the most that it can.</summary>
        public float RampOn(Enemy enemy)
        {
            Beam beam = Beams.Find(b => b.Target == enemy);
            return beam == null || Data.rampMax <= 0f ? 0f : Math.Min(1f, Data.ramp * beam.Time / Data.rampMax);
        }

        internal Troop(TroopData type, Cell cell)
        {
            Type = Data = type;
            Cell = cell;
            Center = body = Position;
            Spent = type.cost;
        }

        /// <param name="boss">What distracts it. Null for one that falls asleep.</param>
        internal void Distract(int wave, EnemyData boss = null)
        {
            IsDistracted = true;
            DistractedBy = boss;
            SleptInWave = wave;
            ShotsLeft = 0;
            Beams.Clear();
        }

        /// <param name="rest">Seconds before it can get distracted again.</param>
        internal void WakeUp(float rest)
        {
            if (!IsDistracted)
                return;
            IsDistracted = false;
            DistractedBy = null;
            RestLeft = rest;
            Beams.Clear();
        }

        internal void BeCaught()
        {
            IsCaught = true;
            ShotsLeft = 0;
            Beams.Clear();
        }

        internal void BeFreed() => IsCaught = false;

        internal void Add(UpgradeData upgrade)
        {
            // A new copy, because what it has already thrown keeps the old values.
            Data = Data.Copy();
            foreach (StatChange change in upgrade.changes)
                Data.Apply(change);
            upgrades.Add(upgrade);
            Data.Level = Level;
            Spent += upgrade.cost;
            Cooldown = Math.Min(Cooldown, Data.attackInterval);
        }
    }

    internal sealed class Beam
    {
        internal Enemy Target;
        /// <summary>Seconds on it.</summary>
        internal float Time;
    }

    /// <summary>It rolls along the road, against the enemies, and hits each of them once.</summary>
    public sealed class Ball
    {
        private readonly HashSet<Enemy> touched = new HashSet<Enemy>();

        /// <summary>The values of the troop when it threw it.</summary>
        public TroopData Source { get; }
        public Point Position { get; internal set; }
        /// <summary>Whether it comes from an ability.</summary>
        public bool IsAbility => Ability != null;
        /// <summary>When it started, in the time of the session.</summary>
        internal float Born;
        /// <summary>Cells from the start of the road.</summary>
        internal float Distance;
        /// <summary>Where it stops.</summary>
        internal readonly float End;
        /// <summary>Instead of the hit of the troop. Zero for that one.</summary>
        internal readonly float Damage;
        internal readonly float Speed;
        /// <summary>Null for the ball of a usual attack.</summary>
        internal readonly AbilityData Ability;

        internal Ball(TroopData source, float distance, float end, AbilityData ability = null)
        {
            Ability = ability;
            Speed = ability != null && ability.speed > 0f ? ability.speed : source.projectileSpeed;
            Source = source;
            Distance = distance;
            End = end;
            Damage = ability != null ? ability.damage : 0f;
        }

        internal bool Touches(Enemy enemy, float radius) =>
            Math.Abs(enemy.Distance - Distance) <= radius && touched.Add(enemy);
    }

    /// <summary>A thrown object that follows its target until it lands.</summary>
    public sealed class Projectile
    {
        /// <summary>The values of the troop when it threw it.</summary>
        public TroopData Source { get; }
        public Enemy Target { get; }
        public Point Position { get; internal set; }
        internal bool LeavesStain { get; }
        /// <summary>Whether it comes from an ability, which nothing deflects.</summary>
        internal bool IsAbility { get; }

        internal Projectile(Troop source, Enemy target, bool leavesStain, bool isAbility)
        {
            IsAbility = isAbility;
            Source = source.Data;
            Target = target;
            Position = source.Body;
            LeavesStain = leavesStain;
        }
    }

    /// <summary>What a boss drops on the road. Common enemies come out of it, one after another, where it fell.</summary>
    public sealed class Bag
    {
        public Point Position { get; }
        /// <summary>Enemies that are still inside.</summary>
        public int Left { get; internal set; }
        /// <summary>Cells from the start of the road.</summary>
        internal readonly float Distance;
        internal readonly EnemyData Boss;
        internal float Wait;

        internal Bag(EnemyData boss, float distance, Point position, int size)
        {
            Boss = boss;
            Distance = distance;
            Position = position;
            Left = size;
            Wait = boss.bagGap;
        }
    }

    /// <summary>What a boss leaves beside the road. While it lasts, it takes up its cell and hides the road, as a prop.</summary>
    public sealed class Parcel
    {
        public Cell Cell { get; }
        public float TimeLeft { get; internal set; }
        internal readonly Enemy Boss;

        internal Parcel(Enemy boss, Cell cell)
        {
            Boss = boss;
            Cell = cell;
            TimeLeft = boss.Data.parcelTime;
        }
    }

    /// <summary>What a boss raises where it goes by. The troops inside have less range while it lasts. It does not add up.</summary>
    public sealed class Dust
    {
        public Point Position { get; }
        /// <summary>In cells.</summary>
        public float Radius => Boss.dustRadius;
        public float TimeLeft { get; internal set; }
        internal readonly EnemyData Boss;

        internal Dust(EnemyData boss, Point position)
        {
            Boss = boss;
            Position = position;
            TimeLeft = boss.dustTime;
        }
    }

    /// <summary>What a hit leaves on the road. It slows down the next enemies that step on it, once each.</summary>
    public sealed class Stain
    {
        private readonly HashSet<Enemy> touched = new HashSet<Enemy>();

        public TroopData Source { get; }
        public Point Position { get; }
        public int TargetsLeft { get; private set; }
        /// <summary>Seconds until it dries.</summary>
        public float TimeLeft { get; internal set; }

        internal Stain(TroopData source, Enemy hit)
        {
            Source = source;
            Position = hit.Position;
            TargetsLeft = source.stainTargets;
            TimeLeft = source.stainTime;
            touched.Add(hit);
        }

        /// <summary>Returns false only if the enemy steps on it now and nothing slows it down. If it does not hurt it either, it leaves the stain as it was.</summary>
        internal bool Touch(Enemy enemy)
        {
            if (TargetsLeft == 0 || Position.DistanceTo(enemy.Position) > Source.stainRadius || !touched.Add(enemy))
                return true;
            bool slowed = enemy.Slow(Source.slow, Source.slowTime, Source.slowDamage, Source.Level);
            if (slowed || Source.slowDamage > 0f)
                TargetsLeft--;
            return slowed;
        }
    }

    /// <summary>What a common enemy lays on the road. Nothing can hit it, and after a while another enemy comes out of it.</summary>
    public sealed class Egg
    {
        public Point Position { get; }
        /// <summary>Seconds until it opens.</summary>
        public float TimeLeft { get; internal set; }
        /// <summary>Whether it was laid in the air, so it falls to the road.</summary>
        public bool Falls { get; }
        /// <summary>Cells from the start of the road.</summary>
        internal readonly float Distance;
        internal readonly string Inside;

        internal Egg(Enemy hen)
        {
            Position = hen.Position;
            Falls = hen.FliesHigh;
            Distance = hen.Distance;
            Inside = hen.Data.eggEnemy;
            TimeLeft = hen.Data.eggTime;
        }
    }
}
