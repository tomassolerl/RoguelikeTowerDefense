using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>The board of a phase: its road, its water and the props that hide the road from the troops.</summary>
    public sealed class PhaseMap
    {
        private readonly RunData run;
        private readonly HashSet<Cell> water = new HashSet<Cell>();
        private readonly HashSet<Cell> props = new HashSet<Cell>();

        public Route Route { get; }
        /// <summary>It can include cells of the road, which crosses it on a bridge.</summary>
        public IReadOnlyCollection<Cell> Water => water;

        public PhaseMap(RunData run, PhaseData phase)
        {
            this.run = run;
            Route = new Route(phase.route);
            foreach (Area area in phase.water ?? Array.Empty<Area>())
                for (int x = area.x; x < area.x + area.width; x++)
                    for (int y = area.y; y < area.y + area.height; y++)
                        water.Add(new Cell(x, y));
            foreach (PropData prop in phase.props ?? Array.Empty<PropData>())
                props.Add(prop.cell);
        }

        /// <summary>Whether the ground of the cell suits the troop, whatever else stands there.</summary>
        public bool Allows(TroopData troop, Cell cell) =>
            cell.x >= 0 && cell.x < run.gridWidth &&
            cell.y >= 0 && cell.y < run.gridHeight &&
            !Route.Contains(cell) &&
            !props.Contains(cell) &&
            water.Contains(cell) == troop.onWater;

        /// <summary>Whether the map has the kind of ground that the troop needs.</summary>
        public bool Suits(TroopData troop) => !troop.onWater || water.Count > 0;

        /// <summary>Whether no prop stands in the straight line between both points.</summary>
        public bool CanSee(Point from, Point to)
        {
            foreach (Cell prop in props)
                if (DistanceToSegment(new Point(prop.x, prop.y), from, to) < run.propRadius)
                    return false;
            return true;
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
