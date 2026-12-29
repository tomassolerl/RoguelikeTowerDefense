namespace KingOfTheStreet.Core
{
    public sealed class Enemy
    {
        public EnemyData Data { get; }
        /// <summary>Null for a plain enemy.</summary>
        public VariantData Variant { get; }
        public float MaxHealth { get; }
        /// <summary>Cells per second.</summary>
        public float Speed { get; }
        public float Health { get; internal set; }
        /// <summary>Cells covered since the start of the route.</summary>
        public float Distance { get; internal set; }
        public Point Position { get; internal set; }
        /// <summary>False once it is weakened or has escaped.</summary>
        public bool IsActive { get; internal set; } = true;

        internal Enemy(Spawn spawn, Point position)
        {
            Data = spawn.Enemy;
            Variant = spawn.Variant;
            Health = MaxHealth = spawn.Health;
            Speed = Data.speed * (Variant?.speed ?? 1f);
            Position = position;
        }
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
}
