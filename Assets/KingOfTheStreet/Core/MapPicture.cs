using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>The sides through which the road goes on from a cell. North is up and east is right.</summary>
    public enum RoadShape
    {
        Horizontal,
        Vertical,
        NorthEast,
        NorthWest,
        SouthEast,
        SouthWest
    }

    public readonly struct RoadPiece
    {
        public readonly Cell Cell;
        public readonly RoadShape Shape;
        /// <summary>Whether the cell has water, so the road needs a bridge.</summary>
        public readonly bool IsBridge;

        public RoadPiece(Cell cell, RoadShape shape, bool isBridge)
        {
            Cell = cell;
            Shape = shape;
            IsBridge = isBridge;
        }

        public bool IsStraight => Shape == RoadShape.Horizontal || Shape == RoadShape.Vertical;
    }

    /// <summary>A box, in cells. Whole numbers are cell centres.</summary>
    public readonly struct Box
    {
        public readonly float MinX;
        public readonly float MinY;
        public readonly float MaxX;
        public readonly float MaxY;

        public Box(float minX, float minY, float maxX, float maxY)
        {
            MinX = minX;
            MinY = minY;
            MaxX = maxX;
            MaxY = maxY;
        }

        /// <summary>The whole of a cell.</summary>
        public static Box Of(Cell cell) => new Box(cell.x - 0.5f, cell.y - 0.5f, cell.x + 0.5f, cell.y + 0.5f);

        /// <summary>With a negative number it shrinks.</summary>
        public Box Grown(float by) => new Box(MinX - by, MinY - by, MaxX + by, MaxY + by);

        public bool Contains(float x, float y) => x > MinX && x < MaxX && y > MinY && y < MaxY;

        public bool Overlaps(Box other) =>
            MinX < other.MaxX && MaxX > other.MinX && MinY < other.MaxY && MaxY > other.MinY;
    }

    /// <summary>A sprite on the map.</summary>
    public readonly struct Drawing
    {
        public readonly string Sprite;
        public readonly Point Position;
        public readonly float Scale;
        /// <summary>In degrees.</summary>
        public readonly float Angle;

        public Drawing(string sprite, float x, float y, float scale = 1f, float angle = 0f)
        {
            Sprite = sprite;
            Position = new Point(x, y);
            Scale = scale;
            Angle = angle;
        }
    }

    /// <summary>
    /// Where each drawing of a map goes. It is only for show: it has its own random numbers, so the rules never notice it,
    /// and the same map always looks the same. Each list is in the order in which it is drawn.
    /// </summary>
    public sealed class MapPicture
    {
        /// <summary>Cells that the road and the river go on for outside the grid, so that no screen shows where they end.</summary>
        public const int Outside = 16;

        // Keeps these random numbers apart from those of the map, which come from the same number.
        private const int Salt = 7919;
        /// <summary>In cells. How far the drawing of the water comes out of its cells.</summary>
        private const float Shore = 0.2f;
        /// <summary>In cells. What a surrounding may overlap the road, as its picture does not fill its box.</summary>
        private const float Slack = 0.2f;
        /// <summary>In cells, from the centre of the road.</summary>
        private const float RoadEdge = 0.46f;
        private const int MaxCrossings = 2;
        /// <summary>Cells of road without crossings, at its ends and after each one.</summary>
        private const int CrossingGap = 4;
        private const int BetweenCrossings = 13;
        /// <summary>Where the details fall: what a 16:9 screen shows.</summary>
        private static readonly Box DetailArea = new Box(-5.5f, -4f, 24.5f, 13f);

        private readonly List<RoadPiece> road = new List<RoadPiece>();
        private readonly List<Box> water;
        private readonly List<Drawing> details = new List<Drawing>();
        private readonly List<Drawing> waterDetails = new List<Drawing>();
        private readonly List<Drawing> roadDetails = new List<Drawing>();
        private readonly List<Drawing> surroundings = new List<Drawing>();
        private readonly List<string> propSprites = new List<string>();
        private readonly Random random;

        /// <summary>Also the stretches outside the grid.</summary>
        public IReadOnlyList<RoadPiece> Road => road;
        /// <summary>They overlap where the river and the lakes meet. A river goes on outside the grid.</summary>
        public IReadOnlyList<Box> Water => water;
        /// <summary>On the ground.</summary>
        public IReadOnlyList<Drawing> Details => details;
        public IReadOnlyList<Drawing> WaterDetails => waterDetails;
        /// <summary>Over the road: what grows beside it and the zebra crossings.</summary>
        public IReadOnlyList<Drawing> RoadDetails => roadDetails;
        public IReadOnlyList<Drawing> Surroundings => surroundings;
        /// <summary>One for each prop of the map. Null when it keeps its usual drawing.</summary>
        public IReadOnlyList<string> PropSprites => propSprites;

        /// <param name="mapSeed">The number that the map comes from.</param>
        /// <param name="boxOf">The box of a sprite around its pivot, at its normal size.</param>
        public MapPicture(RunData run, PhaseMap map, PhaseLook look, int mapSeed, Func<string, Box> boxOf)
        {
            random = new SeededRandom(mapSeed, Salt);
            water = WaterAreas(map.Water, run.gridWidth, run.gridHeight);
            LayRoad(map.Route);
            Scatter(look);
            FloatOnWater(run, map);
            DecorateRoad(look);
            Surround(look, boxOf);
            foreach (PropData prop in map.Props)
                propSprites.Add(OtherLookOf(look, prop));
        }

        private void LayRoad(Route route)
        {
            var cells = new List<Cell>();
            for (int i = 0; i <= (int)Math.Round(route.Length); i++)
            {
                Point point = route.PositionAt(i);
                cells.Add(new Cell((int)Math.Round(point.X), (int)Math.Round(point.Y)));
            }
            // One more at each end, only to know where the last piece goes on.
            for (int i = 0; i <= Outside; i++)
            {
                cells.Insert(0, Beyond(cells[1], cells[0]));
                cells.Add(Beyond(cells[cells.Count - 2], cells[cells.Count - 1]));
            }
            for (int i = 1; i < cells.Count - 1; i++)
            {
                Cell cell = cells[i];
                road.Add(new RoadPiece(cell, ShapeOf(cells[i - 1], cell, cells[i + 1]), water.Exists(a => a.Contains(cell.x, cell.y))));
            }
        }

        private static Cell Beyond(Cell before, Cell last) => new Cell(2 * last.x - before.x, 2 * last.y - before.y);

        /// <summary>The piece for a cell of road, from its neighbours along the road, in any order.</summary>
        public static RoadShape ShapeOf(Cell before, Cell cell, Cell after)
        {
            bool north = before.y > cell.y || after.y > cell.y, south = before.y < cell.y || after.y < cell.y;
            bool east = before.x > cell.x || after.x > cell.x, west = before.x < cell.x || after.x < cell.x;
            if (east && west)
                return RoadShape.Horizontal;
            if (north && south)
                return RoadShape.Vertical;
            if (north)
                return east ? RoadShape.NorthEast : RoadShape.NorthWest;
            return east ? RoadShape.SouthEast : RoadShape.SouthWest;
        }

        /// <summary>
        /// Every rectangle of water that cannot grow. As they overlap, a river and a lake that meet have no line between them.
        /// One that crosses the grid from side to side goes on outside.
        /// </summary>
        public static List<Box> WaterAreas(IEnumerable<Cell> water, int gridWidth, int gridHeight)
        {
            var wet = new HashSet<Cell>(water);
            var areas = new List<Box>();
            for (int left = 0; left < gridWidth; left++)
                for (int bottom = 0; bottom < gridHeight; bottom++)
                    for (int right = left; wet.Contains(new Cell(right, bottom)); right++)
                        for (int top = bottom; IsWet(wet, left, bottom, right, top); top++)
                        {
                            if (IsWet(wet, left - 1, bottom, right, top) || IsWet(wet, left, bottom - 1, right, top) ||
                                IsWet(wet, left, bottom, right + 1, top) || IsWet(wet, left, bottom, right, top + 1))
                                continue;
                            int x = left == 0 && right == gridWidth - 1 ? Outside : 0;
                            int y = bottom == 0 && top == gridHeight - 1 ? Outside : 0;
                            areas.Add(new Box(left - x - 0.5f, bottom - y - 0.5f, right + x + 0.5f, top + y + 0.5f));
                        }
            return areas;
        }

        private static bool IsWet(HashSet<Cell> wet, int left, int bottom, int right, int top)
        {
            for (int x = left; x <= right; x++)
                for (int y = bottom; y <= top; y++)
                    if (!wet.Contains(new Cell(x, y)))
                        return false;
            return true;
        }

        private void Scatter(PhaseLook look)
        {
            foreach (PlacedSprite detail in look.fixedDetails ?? new PlacedSprite[0])
                details.Add(new Drawing(detail.sprite, detail.x, detail.y, detail.scale));
            foreach (ScatteredSprites group in look.details ?? new ScatteredSprites[0])
                for (int i = 0; i < group.count; i++)
                {
                    float x = Between(DetailArea.MinX, DetailArea.MaxX), y = Between(DetailArea.MinY, DetailArea.MaxY);
                    string sprite = group.sprites[random.Next(group.sprites.Length)];
                    float angle = group.turned ? random.Next(360) : 0f;
                    if (road.Exists(p => Box.Of(p.Cell).Grown(group.margin).Contains(x, y)) ||
                        water.Exists(a => a.Grown(Shore + group.margin).Contains(x, y)))
                        continue;
                    details.Add(new Drawing(sprite, x, y, 1f, angle));
                }
        }

        private void FloatOnWater(RunData run, PhaseMap map)
        {
            var wet = new HashSet<Cell>(map.Water);
            for (int x = 0; x < run.gridWidth; x++)
                for (int y = 0; y < run.gridHeight; y++)
                {
                    var cell = new Cell(x, y);
                    if (!wet.Contains(cell) || map.Route.Contains(cell))
                        continue;
                    // Half of the cells have a wave, and one of six, a lily.
                    int kind = random.Next(12);
                    if (kind < 6)
                        waterDetails.Add(new Drawing("water_wave", x, y + Between(-0.2f, 0.2f)));
                    else if (kind < 8)
                        waterDetails.Add(new Drawing(kind == 6 ? "lily" : "lily_flower", x + Between(-0.15f, 0.15f), y + Between(-0.15f, 0.15f)));
                }
        }

        private void DecorateRoad(PhaseLook look)
        {
            if (!string.IsNullOrEmpty(look.roadsideSprite))
                foreach (RoadPiece piece in road)
                    // Not on the shore either.
                    if (piece.IsStraight && !water.Exists(a => a.Grown(1f).Contains(piece.Cell.x, piece.Cell.y)))
                        for (int i = -1; i <= 1; i++)
                        {
                            if (random.NextDouble() >= look.roadsideChance)
                                continue;
                            float along = i * 0.33f, across = random.Next(2) == 0 ? RoadEdge : -RoadEdge;
                            bool vertical = piece.Shape == RoadShape.Vertical;
                            roadDetails.Add(new Drawing(look.roadsideSprite,
                                piece.Cell.x + (vertical ? across : along), piece.Cell.y + (vertical ? along : across)));
                        }

            if (!look.crossings)
                return;
            int first = Outside + CrossingGap, count = 0;
            for (int i = first; i < road.Count - first && count < MaxCrossings; i++)
            {
                RoadShape shape = road[i].Shape;
                if (!road[i].IsStraight || !road.GetRange(i - 2, 5).TrueForAll(p => p.Shape == shape))
                    continue;
                roadDetails.Add(new Drawing(shape == RoadShape.Horizontal ? "crossing_h" : "crossing_v", road[i].Cell.x, road[i].Cell.y));
                count++;
                i += BetweenCrossings - 1;
            }
        }

        private void Surround(PhaseLook look, Func<string, Box> boxOf)
        {
            foreach (PlacedSprite item in look.surroundings ?? new PlacedSprite[0])
            {
                Box box = boxOf(item.sprite);
                Box place = new Box(item.x + box.MinX * item.scale, item.y + box.MinY * item.scale,
                    item.x + box.MaxX * item.scale, item.y + box.MaxY * item.scale).Grown(-Slack);
                if (!road.Exists(p => Box.Of(p.Cell).Overlaps(place)) && !water.Exists(a => a.Grown(0.1f).Overlaps(place)))
                    surroundings.Add(new Drawing(item.sprite, item.x, item.y, item.scale));
            }
        }

        private string OtherLookOf(PhaseLook look, PropData prop)
        {
            foreach (OtherLook other in look.otherLooks ?? new OtherLook[0])
                if (other.prop == prop.id && random.NextDouble() < other.chance)
                    return other.sprite;
            return null;
        }

        private float Between(float min, float max) => min + (float)random.NextDouble() * (max - min);
    }
}
