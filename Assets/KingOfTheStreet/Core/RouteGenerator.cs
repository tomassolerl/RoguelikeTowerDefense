using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// Makes up the road of a map. It comes in through one side of the grid and goes out through another point of it. It
    /// never touches itself, so there is always room for troops between two stretches.
    /// </summary>
    public static class RouteGenerator
    {
        private const int MaxTries = 100000;
        /// <summary>Leaves at least two cells free between a stretch and the one that comes back.</summary>
        private const int MinStretch = 3;
        private const int MaxStretch = 9;
        /// <summary>In cells, between where the road comes in and where it goes out.</summary>
        private const int MinGapBetweenEnds = 6;

        private static readonly Cell[] Directions = { new Cell(1, 0), new Cell(0, 1), new Cell(-1, 0), new Cell(0, -1) };

        /// <summary>Returns the corners of the road. The same seed and the same limits always give the same one.</summary>
        public static Cell[] Create(RunData run, int minLength, int maxLength, Random random)
        {
            for (int i = 0; i < MaxTries; i++)
            {
                Cell[] corners = Try(run, minLength, maxLength, random);
                if (corners != null)
                    return corners;
            }
            throw new InvalidOperationException("No road of " + minLength + " to " + maxLength + " cells fits in the grid.");
        }

        /// <summary>One random walk. Returns null when it gets stuck or its length does not suit.</summary>
        private static Cell[] Try(RunData run, int minLength, int maxLength, Random random)
        {
            int direction = random.Next(Directions.Length);
            Cell start = Entrance(run, direction, random);
            var corners = new List<Cell> { start };
            var cells = new List<Cell> { start };
            while (cells.Count - 1 < maxLength)
            {
                int first = cells.Count;
                if (corners.Count > 1 && GoOut(run, cells, direction, maxLength))
                {
                    Cell end = cells[cells.Count - 1];
                    int gap = Math.Abs(end.x - start.x) + Math.Abs(end.y - start.y);
                    if (cells.Count - 1 >= minLength && gap >= MinGapBetweenEnds)
                    {
                        corners.Add(end);
                        return corners.ToArray();
                    }
                    cells.RemoveRange(first, cells.Count - first);
                }

                int stretch = random.Next(MinStretch, MaxStretch + 1);
                for (int i = 0; i < stretch; i++)
                    if (!Step(run, cells, direction))
                        return null;
                corners.Add(cells[cells.Count - 1]);
                direction = (direction + (random.Next(2) == 0 ? 1 : 3)) % Directions.Length;
            }
            return null;
        }

        /// <summary>A cell just outside the grid, on the side that the direction comes from.</summary>
        private static Cell Entrance(RunData run, int direction, Random random)
        {
            Cell step = Directions[direction];
            if (step.x != 0)
                return new Cell(step.x > 0 ? -1 : run.gridWidth, random.Next(1, run.gridHeight - 1));
            return new Cell(random.Next(1, run.gridWidth - 1), step.y > 0 ? -1 : run.gridHeight);
        }

        /// <summary>Goes straight on until it leaves the grid. When it cannot, it leaves the cells as they were.</summary>
        private static bool GoOut(RunData run, List<Cell> cells, int direction, int maxLength)
        {
            int first = cells.Count;
            while (cells.Count - 1 < maxLength)
            {
                Cell next = Next(cells, direction);
                if (Touches(cells, next))
                    break;
                cells.Add(next);
                if (next.x < 0 || next.y < 0 || next.x >= run.gridWidth || next.y >= run.gridHeight)
                    return true;
            }
            cells.RemoveRange(first, cells.Count - first);
            return false;
        }

        /// <summary>The edge of the grid stays free, except where the road comes in and goes out.</summary>
        private static bool Step(RunData run, List<Cell> cells, int direction)
        {
            Cell next = Next(cells, direction);
            bool comingIn = cells.Count == 1;
            bool inside = next.x >= 1 && next.y >= 1 && next.x < run.gridWidth - 1 && next.y < run.gridHeight - 1;
            if (!comingIn && !inside || Touches(cells, next))
                return false;
            cells.Add(next);
            return true;
        }

        private static Cell Next(List<Cell> cells, int direction)
        {
            Cell last = cells[cells.Count - 1], step = Directions[direction];
            return new Cell(last.x + step.x, last.y + step.y);
        }

        /// <summary>Whether the cell is next to the road, corners included. The last two cells do not count.</summary>
        private static bool Touches(List<Cell> cells, Cell cell)
        {
            for (int i = 0; i < cells.Count - 2; i++)
                if (Math.Abs(cells[i].x - cell.x) <= 1 && Math.Abs(cells[i].y - cell.y) <= 1)
                    return true;
            return false;
        }
    }
}
