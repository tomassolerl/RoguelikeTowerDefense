using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// Makes up the map of a phase: the road, the water and the props. It tries until the difficulty of the map is within
    /// the limits of the phase.
    /// </summary>
    public static class MapGenerator
    {
        private const int MaxTries = 3000;
        private const int RiverWidth = 2;
        /// <summary>In cells of road. More would leave it running along the river instead of crossing it.</summary>
        private const int MaxBridge = 6;
        private const int MinLakeSide = 2;
        private const int MaxLakeSide = 4;
        /// <summary>In cells, around the road. Farther away a prop would hide nothing.</summary>
        private const int PropDistance = 2;

        /// <param name="seed">The same phase and seed always give the same map.</param>
        public static PhaseMap Create(RunData run, PhaseData phase, int seed)
        {
            if (phase.route != null && phase.route.Length > 0)
                return new PhaseMap(run, new Route(phase.route), CellsOf(phase.water), phase.props);

            var random = new SeededRandom(seed);
            for (int i = 0; i < MaxTries; i++)
            {
                PhaseMap map = Try(run, phase, random);
                if (map != null && map.Difficulty >= phase.minDifficulty && map.Difficulty <= phase.maxDifficulty)
                    return map;
            }
            throw new InvalidOperationException("No map of " + phase.id + " fits in its limits. Seed: " + seed);
        }

        /// <summary>Returns null when the water has no room, or too little of it is of use.</summary>
        private static PhaseMap Try(RunData run, PhaseData phase, Random random)
        {
            var route = new Route(RouteGenerator.Create(run, phase.minLength, phase.maxLength, random));
            SceneryData scenery = phase.scenery;
            var water = new HashSet<Cell>();
            if (random.NextDouble() < scenery.riverChance && !AddRiver(run, route, water, random))
                return null;
            int lakes = random.Next(scenery.minLakes, scenery.maxLakes + 1);
            for (int i = 0; i < lakes; i++)
                AddLake(run, route, water, random);

            var map = new PhaseMap(run, route, water, PlaceProps(run, scenery, route, water, random));
            return map.WaterSpots >= scenery.minWaterSpots ? map : null;
        }

        /// <summary>From one side of the grid to the other. The road crosses it on a bridge.</summary>
        private static bool AddRiver(RunData run, Route route, HashSet<Cell> water, Random random)
        {
            bool vertical = random.Next(2) == 0;
            int across = vertical ? run.gridWidth : run.gridHeight;
            int along = vertical ? run.gridHeight : run.gridWidth;
            int first = random.Next(2, across - RiverWidth - 1);
            int bridge = 0;
            for (int i = first; i < first + RiverWidth; i++)
                for (int j = 0; j < along; j++)
                {
                    Cell cell = vertical ? new Cell(i, j) : new Cell(j, i);
                    water.Add(cell);
                    if (route.Contains(cell))
                        bridge++;
                }
            return bridge <= MaxBridge;
        }

        /// <summary>A pond beside the road, not under it. It leaves the map as it was when it finds no room.</summary>
        private static void AddLake(RunData run, Route route, HashSet<Cell> water, Random random)
        {
            int width = random.Next(MinLakeSide, MaxLakeSide + 1), height = random.Next(MinLakeSide, MaxLakeSide + 1);
            var places = new List<List<Cell>>();
            for (int x = 0; x <= run.gridWidth - width; x++)
                for (int y = 0; y <= run.gridHeight - height; y++)
                {
                    List<Cell> cells = CellsOf(new[] { new Area { x = x, y = y, width = width, height = height } });
                    if (!cells.Exists(route.Contains) && cells.Exists(c => IsNear(route, c, 1)))
                        places.Add(cells);
                }
            if (places.Count > 0)
                water.UnionWith(places[random.Next(places.Count)]);
        }

        private static List<PropData> PlaceProps(RunData run, SceneryData scenery, Route route, HashSet<Cell> water, Random random)
        {
            var free = new List<Cell>();
            for (int x = 0; x < run.gridWidth; x++)
                for (int y = 0; y < run.gridHeight; y++)
                {
                    var cell = new Cell(x, y);
                    if (!route.Contains(cell) && !water.Contains(cell) && IsNear(route, cell, PropDistance))
                        free.Add(cell);
                }

            var props = new List<PropData>();
            int count = random.Next(scenery.minProps, scenery.maxProps + 1);
            for (int i = 0; i < count && free.Count > 0; i++)
            {
                int place = random.Next(free.Count);
                props.Add(new PropData { id = scenery.props[random.Next(scenery.props.Length)], cell = free[place] });
                free.RemoveAt(place);
            }
            return props;
        }

        private static bool IsNear(Route route, Cell cell, int distance)
        {
            for (int x = cell.x - distance; x <= cell.x + distance; x++)
                for (int y = cell.y - distance; y <= cell.y + distance; y++)
                    if (route.Contains(new Cell(x, y)))
                        return true;
            return false;
        }

        private static List<Cell> CellsOf(Area[] areas)
        {
            var cells = new List<Cell>();
            foreach (Area area in areas ?? new Area[0])
                for (int x = area.x; x < area.x + area.width; x++)
                    for (int y = area.y; y < area.y + area.height; y++)
                        cells.Add(new Cell(x, y));
            return cells;
        }
    }
}
