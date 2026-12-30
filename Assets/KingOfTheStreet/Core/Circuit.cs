using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>The closed way that a cat follows again and again around its base.</summary>
    public sealed class Circuit
    {
        private const int EllipseSides = 48;
        /// <summary>In cells: how much of each corner is cut on the water, so that the turns are not square.</summary>
        private const float CornerCut = 0.35f;

        // The last one is the first one again.
        private readonly List<Point> points;
        private readonly float[] starts;

        /// <summary>In cells. Zero when there is no room to move.</summary>
        public float Length { get; }
        /// <summary>What it goes round in the air, once it is inside the grid. On the water, its base.</summary>
        public Point Center { get; }

        private Circuit(List<Point> points, Point center)
        {
            Center = center;
            points.Add(points[0]);
            this.points = points;
            starts = new float[points.Count];
            for (int i = 1; i < points.Count; i++)
                starts[i] = starts[i - 1] + points[i - 1].DistanceTo(points[i]);
            Length = starts[points.Count - 1];
        }

        /// <summary>In the air, around a point. If it does not fit in the grid, the whole of it moves inwards.</summary>
        /// <param name="radius">In cells, sideways. <see cref="RunData.circuitHeight"/> gives the other one.</param>
        public static Circuit InTheAir(RunData run, Point center, float radius)
        {
            float height = radius * run.circuitHeight;
            float x = Inside(center.X, radius, run.gridWidth - 1), y = Inside(center.Y, height, run.gridHeight - 1);
            var points = new List<Point>();
            for (int i = 0; i < EllipseSides; i++)
            {
                double angle = -2 * Math.PI * i / EllipseSides;
                points.Add(new Point(x + radius * (float)Math.Cos(angle), y + height * (float)Math.Sin(angle)));
            }
            return new Circuit(points, new Point(x, y));
        }

        private static float Inside(float center, float radius, float last) =>
            radius * 2f >= last ? last / 2f : Math.Max(radius, Math.Min(last - radius, center));

        /// <summary>
        /// Along the shore of the water that is joined to the base, no farther from it than the radius on each axis. Where
        /// the water is one cell wide, it goes and comes back.
        /// </summary>
        public static Circuit OnWater(IReadOnlyCollection<Cell> water, Cell from, float radius)
        {
            var known = new HashSet<Cell>(water);
            var region = new HashSet<Cell> { from };
            var left = new Queue<Cell>();
            left.Enqueue(from);
            while (left.Count > 0)
            {
                Cell cell = left.Dequeue();
                for (int side = 0; side < 4; side++)
                {
                    Cell next = Beside(cell, side);
                    if (Math.Abs(next.x - from.x) <= radius && Math.Abs(next.y - from.y) <= radius && known.Contains(next) && region.Add(next))
                        left.Enqueue(next);
                }
            }

            // With the shore always on the same hand, from a cell that has nothing below it nor to its left.
            Cell start = from;
            foreach (Cell cell in region)
                if (cell.y < start.y || cell.y == start.y && cell.x < start.x)
                    start = cell;
            int first = Next(region, start, 0);
            var way = new List<Cell>();
            if (first >= 0)
            {
                Cell now = start;
                int heading = first;
                do
                {
                    way.Add(now);
                    now = Beside(now, heading);
                    heading = Next(region, now, heading);
                }
                while (!now.Equals(start) || heading != first);
            }
            else
                way.Add(start);
            return new Circuit(WithoutCorners(way), new Point(from.x, from.y));
        }

        // Right, up, left and down.
        private static Cell Beside(Cell cell, int side) =>
            new Cell(cell.x + (side == 0 ? 1 : side == 2 ? -1 : 0), cell.y + (side == 1 ? 1 : side == 3 ? -1 : 0));

        /// <summary>To its right if it can, then ahead, then to its left, and back if there is no other way. Negative if it is alone.</summary>
        private static int Next(HashSet<Cell> region, Cell cell, int heading)
        {
            foreach (int turn in new[] { 3, 0, 1, 2 })
                if (region.Contains(Beside(cell, (heading + turn) % 4)))
                    return (heading + turn) % 4;
            return -1;
        }

        private static List<Point> WithoutCorners(List<Cell> way)
        {
            var points = new List<Point>();
            for (int i = 0; i < way.Count; i++)
            {
                Cell before = way[(i + way.Count - 1) % way.Count], cell = way[i], after = way[(i + 1) % way.Count];
                bool turns = (cell.x - before.x) * (after.y - cell.y) != (cell.y - before.y) * (after.x - cell.x);
                if (!turns)
                {
                    points.Add(new Point(cell.x, cell.y));
                    continue;
                }
                points.Add(new Point(cell.x + (before.x - cell.x) * CornerCut, cell.y + (before.y - cell.y) * CornerCut));
                points.Add(new Point(cell.x + (after.x - cell.x) * CornerCut, cell.y + (after.y - cell.y) * CornerCut));
            }
            return points;
        }

        /// <param name="distance">In cells, from the start. It goes round as many times as it takes.</param>
        public Point PositionAt(float distance)
        {
            if (Length <= 0f)
                return points[0];
            distance = Around(distance);
            int i = 1;
            while (i < points.Count - 1 && starts[i] < distance)
                i++;
            float side = starts[i] - starts[i - 1];
            return Between(points[i - 1], points[i], side <= 0f ? 0f : (distance - starts[i - 1]) / side);
        }

        internal float Around(float distance) => Length <= 0f ? 0f : (distance % Length + Length) % Length;

        /// <summary>Where on the way, in cells from the start, it passes closest to a point.</summary>
        public float NearestTo(Point point)
        {
            float best = 0f, least = float.MaxValue;
            for (int i = 1; i < points.Count; i++)
            {
                Point from = points[i - 1], to = points[i];
                float dx = to.X - from.X, dy = to.Y - from.Y, squared = dx * dx + dy * dy;
                float t = squared <= 0f ? 0f : ((point.X - from.X) * dx + (point.Y - from.Y) * dy) / squared;
                t = Math.Max(0f, Math.Min(1f, t));
                float distance = point.DistanceTo(Between(from, to, t));
                if (distance >= least)
                    continue;
                least = distance;
                best = starts[i - 1] + (starts[i] - starts[i - 1]) * t;
            }
            return best;
        }

        internal static Point Between(Point from, Point to, float t) =>
            new Point(from.X + (to.X - from.X) * t, from.Y + (to.Y - from.Y) * t);
    }
}
