using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>A position on the board, in cells. Whole numbers are cell centres.</summary>
    public readonly struct Point
    {
        public readonly float X;
        public readonly float Y;

        public Point(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float DistanceTo(Point other)
        {
            float dx = X - other.X, dy = Y - other.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }

    /// <summary>The road that every enemy of a phase follows.</summary>
    public sealed class Route
    {
        private readonly Cell[] corners;
        private readonly HashSet<Cell> cells = new HashSet<Cell>();

        /// <summary>From one end to the other. Both are outside the grid.</summary>
        public float Length { get; }

        /// <summary>Where the food is, on the last cell of the grid. Whoever reaches it escapes.</summary>
        public float Goal => Length - 1f;

        /// <summary>Every cell of the road, including the two outside the grid.</summary>
        public IReadOnlyCollection<Cell> Cells => cells;

        public Route(Cell[] corners)
        {
            if (corners == null || corners.Length < 2)
                throw new ArgumentException("A route needs at least two corners.");
            this.corners = corners;
            cells.Add(corners[0]);
            for (int i = 1; i < corners.Length; i++)
            {
                Cell from = corners[i - 1], to = corners[i];
                if (from.Equals(to) || (from.x != to.x && from.y != to.y))
                    throw new ArgumentException("Route corners must be joined by straight lines: " + from + " to " + to);
                int stepX = Math.Sign(to.x - from.x), stepY = Math.Sign(to.y - from.y);
                for (Cell cell = from; !cell.Equals(to);)
                {
                    cell = new Cell(cell.x + stepX, cell.y + stepY);
                    cells.Add(cell);
                }
                Length += SegmentLength(i);
            }
        }

        public bool Contains(Cell cell) => cells.Contains(cell);

        public Point PositionAt(float distance)
        {
            distance = Math.Max(0f, Math.Min(distance, Length));
            for (int i = 1; i < corners.Length; i++)
            {
                float length = SegmentLength(i);
                if (distance <= length || i == corners.Length - 1)
                {
                    float t = distance / length;
                    Cell from = corners[i - 1], to = corners[i];
                    return new Point(from.x + (to.x - from.x) * t, from.y + (to.y - from.y) * t);
                }
                distance -= length;
            }
            throw new InvalidOperationException();
        }

        /// <summary>Cells from the start of the road to one of its cells.</summary>
        public float DistanceOf(Cell cell)
        {
            float before = 0f;
            for (int i = 1; i < corners.Length; i++)
            {
                Cell from = corners[i - 1], to = corners[i];
                int along = Math.Abs(cell.x - from.x) + Math.Abs(cell.y - from.y);
                int left = Math.Abs(cell.x - to.x) + Math.Abs(cell.y - to.y);
                if (along + left == (int)SegmentLength(i))
                    return before + along;
                before += SegmentLength(i);
            }
            throw new ArgumentException("The road does not go through " + cell);
        }

        /// <summary>The furthest point of the road that touches a side of the cell. Null if none does.</summary>
        public float? Beside(Cell cell)
        {
            float? best = null;
            foreach (Cell next in SidesOf(cell))
                if (Contains(next))
                    best = Math.Max(best ?? 0f, DistanceOf(next));
            return best;
        }

        /// <summary>The points of the road that touch a side of the cell, from the first to the last.</summary>
        internal List<float> AllBeside(Cell cell)
        {
            var places = new List<float>();
            foreach (Cell next in SidesOf(cell))
                if (Contains(next))
                    places.Add(DistanceOf(next));
            places.Sort();
            return places;
        }

        internal static Cell[] SidesOf(Cell cell) =>
            new[] { new Cell(cell.x - 1, cell.y), new Cell(cell.x + 1, cell.y), new Cell(cell.x, cell.y - 1), new Cell(cell.x, cell.y + 1) };

        private float SegmentLength(int i) =>
            Math.Abs(corners[i].x - corners[i - 1].x) + Math.Abs(corners[i].y - corners[i - 1].y);
    }
}
