using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    public sealed class Enemy
    {
        public EnemyData Data { get; }
        /// <summary>Null for a plain enemy.</summary>
        public VariantData Variant { get; }
        public float MaxHealth { get; }
        /// <summary>Cells per second, while nothing slows it down.</summary>
        public float Speed { get; }
        public bool FliesHigh => Variant != null && Variant.fliesHigh;
        public bool IsSlowed => slowLeft > 0f;
        internal float CurrentSpeed => IsSlowed ? Speed * (1f - slow) : Speed;
        public float Health { get; internal set; }
        /// <summary>Cells covered since the start of the route.</summary>
        public float Distance { get; internal set; }
        public Point Position { get; internal set; }
        /// <summary>False once it is weakened or has escaped.</summary>
        public bool IsActive { get; internal set; } = true;

        public bool IsBurning => burnLeft > 0f;
        /// <summary>Whether a type of troop hurts it more than usual.</summary>
        public bool IsMarked => markBonus > 0f;

        private readonly int shieldLevel;
        private float slow;
        private float slowLeft;
        private float slowDamage;
        private int slowLevel;
        private float burn;
        private int burnLevel;
        private float burnLeft;
        private string markedFor;
        private float markBonus;
        internal float PushWait;
        /// <summary>What it still absorbs of the damage of the troops with few upgrades. The player does not see it.</summary>
        internal float Shield { get; private set; }

        internal Enemy(Spawn spawn, Point position)
        {
            Data = spawn.Enemy;
            Variant = spawn.Variant;
            Health = MaxHealth = spawn.Health;
            Shield = spawn.Shield;
            shieldLevel = spawn.ShieldLevel;
            Speed = spawn.Speed;
            Position = position;
        }

        /// <summary>Slowness does not add up: the strongest one stays, and each hit starts the time again.</summary>
        internal void Slow(float amount, float seconds, float damagePerSecond, int level)
        {
            slowLevel = IsSlowed ? Math.Max(slowLevel, level) : level;
            slow = IsSlowed ? Math.Max(slow, amount) : amount;
            slowDamage = IsSlowed ? Math.Max(slowDamage, damagePerSecond) : damagePerSecond;
            slowLeft = Math.Max(slowLeft, seconds);
        }

        /// <summary>Burns do not add up either.</summary>
        internal void Burn(float damagePerSecond, float seconds, int level)
        {
            burnLevel = IsBurning ? Math.Max(burnLevel, level) : level;
            burn = IsBurning ? Math.Max(burn, damagePerSecond) : damagePerSecond;
            burnLeft = Math.Max(burnLeft, seconds);
        }

        internal void Mark(string troopId, float bonus)
        {
            markedFor = troopId;
            markBonus = bonus;
        }

        internal float DamageFrom(string troopId, float amount) =>
            IsMarked && markedFor == troopId ? amount * (1f + markBonus) : amount;

        /// <summary>Returns the damage that reaches its health. The shield absorbs the rest, unless the troop has enough upgrades.</summary>
        internal float ThroughShield(float amount, int level)
        {
            if (level >= shieldLevel)
                return amount;
            float absorbed = Math.Min(Shield, amount);
            Shield -= absorbed;
            return amount - absorbed;
        }

        /// <summary>Returns the damage that the slowness and the burn do to its health meanwhile.</summary>
        internal float PassTime(float seconds)
        {
            float damage = (IsSlowed ? ThroughShield(slowDamage * seconds, slowLevel) : 0f) +
                (IsBurning ? ThroughShield(burn * seconds, burnLevel) : 0f);
            slowLeft = Math.Max(0f, slowLeft - seconds);
            burnLeft = Math.Max(0f, burnLeft - seconds);
            PushWait = Math.Max(0f, PushWait - seconds);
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
        public Cell Cell { get; }
        public Point Position => new Point(Cell.x, Cell.y);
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

        internal Troop(TroopData type, Cell cell)
        {
            Type = Data = type;
            Cell = cell;
            Spent = type.cost;
        }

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

    /// <summary>A thrown object that follows its target until it lands.</summary>
    public sealed class Projectile
    {
        /// <summary>The values of the troop when it threw it.</summary>
        public TroopData Source { get; }
        public Enemy Target { get; }
        public Point Position { get; internal set; }
        internal bool LeavesStain { get; }

        internal Projectile(Troop source, Enemy target, bool leavesStain)
        {
            Source = source.Data;
            Target = target;
            Position = source.Position;
            LeavesStain = leavesStain;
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

        internal void Touch(Enemy enemy)
        {
            if (TargetsLeft == 0 || Position.DistanceTo(enemy.Position) > Source.stainRadius || !touched.Add(enemy))
                return;
            TargetsLeft--;
            enemy.Slow(Source.slow, Source.slowTime, Source.slowDamage, Source.Level);
        }
    }
}
