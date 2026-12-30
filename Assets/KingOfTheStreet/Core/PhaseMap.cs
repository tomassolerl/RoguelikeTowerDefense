using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>The board of a phase: its road, its water and the props that hide the road from the troops.</summary>
    public sealed class PhaseMap
    {
        private readonly RunData run;
        private readonly HashSet<Cell> water;
        private readonly HashSet<Cell> props = new HashSet<Cell>();
        /// <summary>What a boss leaves for a while. They hide the road as the props do.</summary>
        private readonly HashSet<Cell> parcels = new HashSet<Cell>();

        public Route Route { get; }
        /// <summary>It can include cells of the road, which crosses it on a bridge.</summary>
        public IReadOnlyCollection<Cell> Water => water;
        public IReadOnlyList<PropData> Props { get; private set; }

        /// <summary>From 0 to 1: of the road that the cats could reach from any free cell, how much the props hide.</summary>
        public float Hidden { get; private set; }
        /// <summary>
        /// From 0 to 1: how much of the road a cat reaches from the good cells. The more the road turns back on itself, the more.
        /// </summary>
        public float Fold { get; private set; }
        /// <summary>
        /// The higher, the harder. A shorter road, more of it hidden and fewer turns raise it. One point is worth about 1 %
        /// of the health of the enemies. The README explains where the weights come from. It stays the same when a prop moves.
        /// </summary>
        public float Difficulty { get; private set; }
        /// <summary>Cells where a water troop has at least two cells of road beside it.</summary>
        public int WaterSpots { get; private set; }

        /// <param name="props">Null for none.</param>
        public PhaseMap(RunData run, Route route, IEnumerable<Cell> water, IReadOnlyList<PropData> props)
        {
            this.run = run;
            Route = route;
            this.water = new HashSet<Cell>(water);
            Props = props ?? new PropData[0];
            foreach (PropData prop in Props)
                this.props.Add(prop.cell);
            Measure();
        }

        private void Measure()
        {
            const float beside = 1.5f;
            DifficultyData weights = run.difficulty;
            if (weights == null)
                return;

            var road = new List<Point>();
            foreach (Cell cell in Route.Cells)
                if (IsInside(cell))
                    road.Add(new Point(cell.x, cell.y));

            var reached = new List<int>();
            int total = 0, hidden = 0;
            for (int x = 0; x < run.gridWidth; x++)
                for (int y = 0; y < run.gridHeight; y++)
                {
                    var cell = new Cell(x, y);
                    if (Route.Contains(cell) || props.Contains(cell))
                        continue;
                    var from = new Point(x, y);
                    if (water.Contains(cell))
                    {
                        if (road.FindAll(p => from.DistanceTo(p) <= beside).Count >= 2)
                            WaterSpots++;
                        continue;
                    }
                    int count = 0;
                    foreach (Point to in road)
                    {
                        if (from.DistanceTo(to) > weights.sight)
                            continue;
                        count++;
                        if (!CanSee(from, to))
                            hidden++;
                    }
                    total += count;
                    reached.Add(count);
                }

            reached.Sort((a, b) => b.CompareTo(a));
            int cells = Math.Min(weights.goodCells, reached.Count), sum = 0;
            for (int i = 0; i < cells; i++)
                sum += reached[i];
            Hidden = total > 0 ? (float)hidden / total : 0f;
            Fold = cells > 0 ? (float)sum / cells / Route.Length : 0f;
            Difficulty = 50f + weights.perCell * (weights.usualLength - Route.Length)
                + weights.perHidden * (Hidden - weights.usualHidden) + weights.perFold * (weights.usualFold - Fold);
        }

        private bool IsInside(Cell cell) =>
            cell.x >= 0 && cell.x < run.gridWidth && cell.y >= 0 && cell.y < run.gridHeight;

        /// <summary>Whether the ground of the cell suits the troop, whatever else stands there.</summary>
        public bool Allows(TroopData troop, Cell cell) =>
            IsInside(cell) &&
            !Route.Contains(cell) &&
            !props.Contains(cell) &&
            !parcels.Contains(cell) &&
            water.Contains(cell) == troop.onWater &&
            (!troop.rolls || Route.Beside(cell) != null);

        /// <summary>Whether a prop fits in the cell, whatever troop stands there.</summary>
        internal bool AllowsProp(Cell cell) =>
            IsInside(cell) && !Route.Contains(cell) && !props.Contains(cell) && !parcels.Contains(cell) && !water.Contains(cell);

        internal void AddParcel(Cell cell) => parcels.Add(cell);

        internal void RemoveParcel(Cell cell) => parcels.Remove(cell);

        /// <summary>The prop keeps its place in <see cref="Props"/>.</summary>
        internal void MoveProp(int index, Cell cell)
        {
            // A new list, because that of a fixed road belongs to the data of the phase.
            var moved = new List<PropData>(Props);
            props.Remove(moved[index].cell);
            props.Add(cell);
            moved[index] = new PropData { id = moved[index].id, cell = cell };
            Props = moved;
        }

        /// <summary>Whether the map has the kind of ground that the troop needs.</summary>
        public bool Suits(TroopData troop) => !troop.onWater || water.Count > 0;

        /// <summary>Whether no prop or parcel stands in the straight line between both points.</summary>
        public bool CanSee(Point from, Point to) => !AnyHides(props, from, to) && !AnyHides(parcels, from, to);

        private bool AnyHides(HashSet<Cell> cells, Point from, Point to)
        {
            foreach (Cell prop in cells)
                if (DistanceToSegment(new Point(prop.x, prop.y), from, to) < run.propRadius)
                    return true;
            return false;
        }

        private static float DistanceToSegment(Point point, Point from, Point to)
        {
            float dx = to.X - from.X, dy = to.Y - from.Y;
            float squared = dx * dx + dy * dy;
            float t = squared <= 0f ? 0f : ((point.X - from.X) * dx + (point.Y - from.Y) * dy) / squared;
            t = Math.Max(0f, Math.Min(1f, t));
            return point.DistanceTo(new Point(from.X + dx * t, from.Y + dy * t));
        }
    }
}
