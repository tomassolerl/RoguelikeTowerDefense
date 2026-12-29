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

        private float slow;
        private float slowLeft;

        internal Enemy(Spawn spawn, Point position)
        {
            Data = spawn.Enemy;
            Variant = spawn.Variant;
            Health = MaxHealth = spawn.Health;
            Speed = spawn.Speed;
            Position = position;
        }

        /// <summary>Slowness does not add up: the strongest one stays, and each hit starts the time again.</summary>
        internal void Slow(float amount, float seconds)
        {
            slow = IsSlowed ? Math.Max(slow, amount) : amount;
            slowLeft = Math.Max(slowLeft, seconds);
        }

        internal void PassTime(float seconds) => slowLeft = Math.Max(0f, slowLeft - seconds);
    }

    public sealed class Troop
    {
        public TroopData Data { get; }
        public Cell Cell { get; }
        public Point Position => new Point(Cell.x, Cell.y);
        internal float Cooldown;

        internal Troop(TroopData data, Cell cell)
        {
            Data = data;
            Cell = cell;
        }
    }

    /// <summary>A thrown object that follows its target until it lands.</summary>
    public sealed class Projectile
    {
        public Troop Source { get; }
        public Enemy Target { get; }
        public Point Position { get; internal set; }

        internal Projectile(Troop source, Enemy target)
        {
            Source = source;
            Target = target;
            Position = source.Position;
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
            enemy.Slow(Source.slow, Source.slowTime);
        }
    }
}
