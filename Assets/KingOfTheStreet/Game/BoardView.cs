using System;
using System.Collections;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Draws a session: the map, the cats, the enemies and what they throw.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const int UnitOrder = 10;
        public const int HighFlyerOrder = 900;

        /// <summary>One of the shapes that, one over another, draw the water. Its colour is in scenery.json.</summary>
        [Serializable]
        private sealed class WaterLayer
        {
            [Tooltip("Cells that it comes out of the water on each side.")]
            public float grow;
            [Tooltip("Cells that it is moved down.")]
            public float drop;
        }

        [SerializeField] private Catalog catalog;

        [Header("In the scene")]
        [Tooltip("Holds the cells and the props, which are created for each phase.")]
        [SerializeField] private Transform map;
        [Tooltip("Holds the cats, the enemies and what they throw.")]
        [SerializeField] private Transform units;
        [SerializeField] private SpriteRenderer foodBowl;
        [SerializeField] private SpriteRenderer ground;
        [Tooltip("Darkens what lies outside the grid. A mask leaves the grid clear.")]
        [SerializeField] private SpriteRenderer shade;
        [Tooltip("The strip along the top of the grid.")]
        [SerializeField] private SpriteRenderer top;
        [Tooltip("The light of the phase, over the whole screen.")]
        [SerializeField] private SpriteRenderer screenLight;
        [SerializeField] private SpriteRenderer range;
        [SerializeField] private SpriteRenderer preview;

        [Header("Prefabs of the scenery. Each one starts at its order, with room for 999 more")]
        [SerializeField] private SpriteRenderer detail;
        [SerializeField] private SpriteRenderer water;
        [SerializeField] private SpriteRenderer waterDetail;
        [SerializeField] private SpriteRenderer road;
        [SerializeField] private SpriteRenderer bridge;
        [Tooltip("What grows beside the road, and the zebra crossings.")]
        [SerializeField] private SpriteRenderer roadDetail;
        [SerializeField] private SpriteRenderer surrounding;
        [Tooltip("From the lowest: edge, shore, deep, middle and highlight.")]
        [SerializeField] private WaterLayer[] waterLayers;

        [Header("Prefabs")]
        [Tooltip("Paints a piece of the road that a prop hides. Its size, in cells, is that of the pieces.")]
        [SerializeField] private SpriteRenderer hiddenRoad;
        [SerializeField] private SpriteRenderer stain;
        [SerializeField] private SpriteRenderer splash;
        [SerializeField] private SpriteRenderer bomb;
        [Tooltip("A laser beam. It stretches sideways, from the cat to the enemy.")]
        [SerializeField] private SpriteRenderer laserBeam;
        [Tooltip("The dot of the laser, on the enemy.")]
        [SerializeField] private SpriteRenderer laserDot;
        [Tooltip("What rises from the cats that play music.")]
        [SerializeField] private SpriteRenderer note;

        [Tooltip("The jet of water that goes through several enemies. It stretches sideways.")]
        [SerializeField] private SpriteRenderer jet;
        [Tooltip("One of the strokes that draw the way of a cat that moves.")]
        [SerializeField] private SpriteRenderer wayMark;
        [Tooltip("What the player drags to choose what a cat that flies goes round.")]
        [SerializeField] private SpriteRenderer wayCenter;
        [Tooltip("Shows where the enemies come in, until the first wave of the phase. It points right, and turns to where they go.")]
        [SerializeField] private SpriteRenderer entrance;
        [Tooltip("What a boss drops on the road, with mice inside.")]
        [SerializeField] private SpriteRenderer bag;
        [Tooltip("What a boss leaves beside the road, which hides it for a while.")]
        [SerializeField] private SpriteRenderer parcel;
        [Tooltip("One of the clouds that a boss raises where it goes by. The cats inside have less range.")]
        [SerializeField] private SpriteRenderer dustCloud;
        [Tooltip("What a boss drops when it loses its honey.")]
        [SerializeField] private SpriteRenderer honeyPot;
        [Tooltip("Over the cats that cannot use their ability because of a boss.")]
        [SerializeField] private SpriteRenderer abilityBlocked;
        [Tooltip("What a hen lays on the road.")]
        [SerializeField] private SpriteRenderer egg;
        [Tooltip("The same egg, just before it opens.")]
        [SerializeField] private Sprite crackedEgg;
        [Tooltip("The earth where a vole goes in and comes out.")]
        [SerializeField] private SpriteRenderer mound;
        [Tooltip("One of the drops that jump off an enemy that nothing slows down.")]
        [SerializeField] private SpriteRenderer waterDrop;

        [Header("Colours of the range")]
        [SerializeField] private Color allowed = Color.white;
        [SerializeField] private Color forbidden = Color.white;
        [SerializeField] private Color aim = Color.white;
        [Tooltip("While dust leaves the cat with less range.")]
        [SerializeField] private Color reduced = new Color(0.91f, 0.25f, 0.18f, 0.7f);

        [Header("Props that the player can move now")]
        [SerializeField] private Color movable = Color.white;
        [Tooltip("How much they grow with each beat.")]
        [SerializeField] private float movableGrowth = 0.1f;
        [Tooltip("Beats per second.")]
        [SerializeField] private float movableBeats = 1f;
        [Tooltip("Paints the cells where the one that is dragged can go.")]
        [SerializeField] private Color propPlace = Color.white;

        [Header("Way of the cats that move")]
        [Tooltip("Cells between two strokes.")]
        [SerializeField] private float wayGap = 0.42f;
        [Tooltip("Cells from its centre where the player can take it.")]
        [SerializeField] private float centerGrip = 0.45f;

        [Header("Arrow where the enemies come in")]
        [Tooltip("Cells that it moves to each side.")]
        [SerializeField] private float entranceSway = 0.15f;
        [Tooltip("Times per second.")]
        [SerializeField] private float entranceBeats = 1f;

        [Header("Seconds")]
        [SerializeField] private float splashTime = 0.2f;
        [SerializeField] private float bombTime = 0.35f;
        [Tooltip("That a note takes to rise and fade out.")]
        [SerializeField] private float noteTime = 1.1f;
        [Tooltip("Between one note of a cat and the next.")]
        [SerializeField] private float noteEvery = 1.4f;

        [Header("What the bosses do")]
        [Tooltip("Seconds between the marks that one leaves behind when it runs.")]
        [SerializeField] private float ghostEvery = 0.07f;
        [Tooltip("Seconds that each mark takes to fade out.")]
        [SerializeField] private float ghostTime = 0.4f;
        [SerializeField, Range(0f, 1f)] private float ghostAlpha = 0.45f;
        [Tooltip("Seconds between the strokes behind one that hurries: a child that runs to a cat, a bear without honey, the ones that hear a howl, or a dog that gets angry. The angrier, the more there are.")]
        [SerializeField] private float strokeEvery = 0.12f;
        [Tooltip("Seconds that each stroke takes to fade out, and the cells that it stands behind.")]
        [SerializeField] private float strokeTime = 0.35f;
        [SerializeField] private float strokeBehind = 0.75f;
        [Tooltip("From 0 to 1: how angry the dog has to be to leave them.")]
        [SerializeField, Range(0f, 1f)] private float strokeRage = 0.25f;
        [Tooltip("The wave of one that distracts cats: its colour, the cells that it reaches and its seconds.")]
        [SerializeField] private Color lull = new Color(0.97f, 0.77f, 0.25f, 0.5f);
        [SerializeField] private float lullRadius = 4f;
        [SerializeField] private float lullTime = 0.8f;
        [Tooltip("The circle of one that makes noise. It shows how far it reaches.")]
        [SerializeField] private Color noise = new Color(0.76f, 0.28f, 0.6f, 0.3f);
        [Tooltip("The circle of one that blocks abilities. It shows how far it reaches.")]
        [SerializeField] private Color silence = new Color(0.43f, 0.31f, 0.63f, 0.32f);
        [Tooltip("The rings of a howl: their colour, how many there are, the seconds between them, the cells that they reach and their seconds.")]
        [SerializeField] private Color howl = new Color(1f, 1f, 1f, 0.45f);
        [SerializeField] private int howlRings = 3;
        [SerializeField] private float howlEvery = 0.45f;
        [SerializeField] private float howlRadius = 6f;
        [SerializeField] private float howlTime = 1.1f;
        [Tooltip("From 0 to 1: how far from the road, out of what the dust covers, its clouds go.")]
        [SerializeField, Range(0f, 1f)] private float dustSpread = 0.7f;
        [Tooltip("Last seconds of a cloud, in which it fades out.")]
        [SerializeField] private float dustFade = 1f;
        [Tooltip("Seconds that the pot takes to fall, how far and how high it goes, in cells, and the seconds that it stays on the road.")]
        [SerializeField] private float potFall = 0.5f;
        [SerializeField] private Vector2 potReach = new Vector2(0.9f, 0.8f);
        [SerializeField] private float potStay = 3f;
        [Tooltip("In cells from the centre of the cat: where the mark of a blocked ability goes.")]
        [SerializeField] private Vector2 blockedPlace = new Vector2(0f, 0.75f);
        [Tooltip("Seconds that a bag or a parcel takes to appear.")]
        [SerializeField] private float dropTime = 0.25f;
        [Tooltip("Last seconds of a parcel, in which it blinks.")]
        [SerializeField] private float parcelBlink = 1.5f;
        [Tooltip("Seconds that what bounces off an umbrella is in the air, and how far and how high it goes, in cells.")]
        [SerializeField] private float bounceTime = 0.45f;
        [SerializeField] private Vector2 bounceReach = new Vector2(1.6f, 1.1f);
        [Tooltip("The ring where an attack bounces off, its radius, and how high over the boss it is.")]
        [SerializeField] private Color bounceRing = new Color(1f, 1f, 1f, 0.9f);
        [SerializeField] private float bounceRadius = 0.45f;
        [SerializeField] private float bounceHeight = 0.55f;

        [Header("What the common enemies do")]
        [Tooltip("Last seconds of an egg, in which it cracks and shakes, and degrees that it leans.")]
        [SerializeField] private float hatchTime = 1f;
        [SerializeField] private float hatchLean = 12f;
        [Tooltip("Cells and seconds that the egg of a hen in the air falls.")]
        [SerializeField] private float eggHeight = 0.9f;
        [SerializeField] private float eggFall = 0.35f;
        [Tooltip("Seconds that the earth stays where a vole went in or came out, and those that it takes to fade.")]
        [SerializeField] private float moundTime = 2.5f;
        [SerializeField] private float moundFade = 0.5f;
        [Tooltip("How many drops jump at once, their seconds in the air, how far and how high they go, in cells, and the seconds until more can jump.")]
        [SerializeField] private int dropCount = 3;
        [SerializeField] private float dropFlight = 0.45f;
        [SerializeField] private Vector2 dropReach = new Vector2(0.55f, 0.5f);
        [SerializeField] private float dropWait = 0.5f;

        private readonly Dictionary<Enemy, EnemyView> enemies = new Dictionary<Enemy, EnemyView>();
        private readonly Dictionary<Troop, TroopView> troops = new Dictionary<Troop, TroopView>();
        private readonly Dictionary<Projectile, SpriteRenderer> projectiles = new Dictionary<Projectile, SpriteRenderer>();
        private readonly Dictionary<Stain, SpriteRenderer> stains = new Dictionary<Stain, SpriteRenderer>();
        private readonly Dictionary<Ball, SpriteRenderer> balls = new Dictionary<Ball, SpriteRenderer>();
        private readonly Dictionary<Bag, SpriteRenderer> bags = new Dictionary<Bag, SpriteRenderer>();
        private readonly Dictionary<Egg, SpriteRenderer> eggs = new Dictionary<Egg, SpriteRenderer>();
        private readonly Dictionary<Parcel, SpriteRenderer> parcels = new Dictionary<Parcel, SpriteRenderer>();
        /// <summary>When each bag and each parcel appeared.</summary>
        private readonly Dictionary<object, float> dropped = new Dictionary<object, float>();
        private readonly Dictionary<Dust, SpriteRenderer> clouds = new Dictionary<Dust, SpriteRenderer>();
        /// <summary>How far a boss with noise or that blocks abilities reaches.</summary>
        private SpriteRenderer noiseCircle;
        private readonly List<SpriteRenderer> blocked = new List<SpriteRenderer>();
        /// <summary>They are used again and again. The ones left over are hidden.</summary>
        private readonly List<(SpriteRenderer beam, SpriteRenderer dot)> beams = new List<(SpriteRenderer, SpriteRenderer)>();
        private readonly List<SpriteRenderer> rolled = new List<SpriteRenderer>();
        private readonly List<SpriteRenderer> way = new List<SpriteRenderer>();
        private SpriteRenderer center;
        private SpriteRenderer arrow;
        private float noteWait;
        private float ghostWait;
        /// <summary>In the order of the map, with the size of each one.</summary>
        private readonly List<(SpriteRenderer view, Vector3 size)> props = new List<(SpriteRenderer, Vector3)>();
        private readonly List<SpriteRenderer> propPlaces = new List<SpriteRenderer>();
        private readonly List<SpriteRenderer> hidden = new List<SpriteRenderer>();
        private readonly HashSet<object> seen = new HashSet<object>();
        private readonly List<object> gone = new List<object>();
        private SceneryLooks looks;
        private GameSession session;
        private TroopData rangeTroop;
        private Vector2 rangePosition;
        private float rangeBonus;

        public Troop Selected { get; set; }

        public void Init(SceneryLooks sceneryLooks) => looks = sceneryLooks;

        public void Show(GameSession newSession, GameData data)
        {
            Clear();
            session = newSession;
            session.TroopAttacked += OnTroopAttacked;
            session.EnemyWeakened += OnEnemyWeakened;
            session.Splashed += OnSplashed;
            session.AbilityUsed += OnAbilityUsed;
            session.PropMoved += OnPropMoved;
            session.TroopShoved += OnTroopShoved;
            session.BossLulled += OnBossLulled;
            session.BossHowled += OnBossHowled;
            session.PotDropped += OnPotDropped;
            session.TroopFreed += OnTroopFreed;
            session.AttackBounced += OnAttackBounced;
            session.ParcelsChanged += HideHidden;
            session.EnemyBurrowed += OnEnemyCrossedGround;
            session.EnemySurfaced += OnEnemyCrossedGround;
            session.EnemyShruggedOff += OnEnemyShruggedOff;
            BuildMap(data.run);
        }

        /// <summary>Draws the map of a new phase.</summary>
        public void Rebuild(GameData data) => Show(session, data);

        public void Clear()
        {
            if (session != null)
            {
                session.TroopAttacked -= OnTroopAttacked;
                session.EnemyWeakened -= OnEnemyWeakened;
                session.Splashed -= OnSplashed;
                session.AbilityUsed -= OnAbilityUsed;
                session.PropMoved -= OnPropMoved;
                session.TroopShoved -= OnTroopShoved;
                session.BossLulled -= OnBossLulled;
                session.BossHowled -= OnBossHowled;
                session.PotDropped -= OnPotDropped;
                session.TroopFreed -= OnTroopFreed;
                session.AttackBounced -= OnAttackBounced;
                session.ParcelsChanged -= HideHidden;
                session.EnemyBurrowed -= OnEnemyCrossedGround;
                session.EnemySurfaced -= OnEnemyCrossedGround;
                session.EnemyShruggedOff -= OnEnemyShruggedOff;
            }
            StopAllCoroutines();
            foreach (Transform child in map)
                Destroy(child.gameObject);
            foreach (Transform child in units)
                Destroy(child.gameObject);
            enemies.Clear();
            troops.Clear();
            projectiles.Clear();
            stains.Clear();
            balls.Clear();
            bags.Clear();
            eggs.Clear();
            parcels.Clear();
            dropped.Clear();
            clouds.Clear();
            blocked.Clear();
            noiseCircle = null;
            beams.Clear();
            rolled.Clear();
            way.Clear();
            center = null;
            arrow = null;
            props.Clear();
            propPlaces.Clear();
            hidden.Clear();
            foodBowl.enabled = false;
            ground.enabled = false;
            shade.enabled = false;
            top.enabled = false;
            screenLight.enabled = false;
            range.enabled = false;
            preview.enabled = false;
            rangeTroop = null;
            Selected = null;
            session = null;
        }

        public void Refresh()
        {
            if (session == null)
                return;
            RefreshEnemies();
            RefreshTroops();
            RefreshBeams();
            RefreshProjectiles();
            RefreshBalls();
            RefreshStains();
            RefreshDrops();
            RefreshDust();
            RefreshNoise();
            RefreshBlocked();
            RefreshProps();
            RefreshEntrance();
            PlayMusic();

            bool showRange = Selected != null;
            range.enabled = showRange;
            if (showRange)
                PlaceRange(ToVector(Selected.Body), Selected.Data, session.RangeChangeOf(Selected), true, session.IsInDust(Selected));
            else
                HideHidden();
            ShowWay(Selected?.Circuit);
            PlaceCenter(showRange && session.CanCenter(Selected) ? Selected.Circuit.Center : (Point?)null);
            preview.enabled = false;
        }

        /// <summary>Shows where a dragged troop would go. Call it after <see cref="Refresh"/>.</summary>
        public void ShowPreview(TroopData troop, Vector2 position, bool fits) =>
            ShowPreview(troop, catalog.CatOf(troop.id).Stand ?? catalog.CatOf(troop.id).Plain, position, position, fits);

        /// <summary>The same for a troop of the map that the player moves.</summary>
        public void ShowPreview(Troop troop, Vector2 position, bool fits) =>
            ShowPreview(troop.Data, catalog.CatOf(troop.Type.id).Stand ?? catalog.CatOf(troop.Type.id).PictureOf(troop), position,
                position + ToVector(troop.Center) - ToVector(troop.Position), fits);

        /// <param name="around">What it would go round, if it flies.</param>
        private void ShowPreview(TroopData troop, Sprite picture, Vector2 position, Vector2 around, bool fits)
        {
            preview.enabled = true;
            preview.sprite = picture;
            preview.color = fits ? Color.white : forbidden;
            preview.transform.localPosition = position;
            range.enabled = true;
            Circuit circuit = fits && troop.Moves
                ? session.CircuitOf(troop, new Cell(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y)), new Point(around.x, around.y))
                : null;
            ShowWay(circuit);
            // What it reaches moves with it, so it shows from where it would start.
            PlaceRange(circuit == null ? position : ToVector(circuit.PositionAt(circuit.NearestTo(new Point(position.x, position.y)))), troop, 0f, fits);
        }

        /// <summary>Whether the player is pointing at what the selected cat goes round.</summary>
        public bool IsOnCenter(Vector2 position) =>
            Selected != null && session.CanCenter(Selected) && Vector2.Distance(position, ToVector(Selected.Circuit.Center)) <= centerGrip;

        /// <summary>Shows how the way of a cat would be round another point. Call it after <see cref="Refresh"/>.</summary>
        public void ShowCenter(Troop troop, Vector2 position)
        {
            Point place = session.CenterFor(troop, new Point(position.x, position.y));
            Circuit circuit = session.CircuitOf(troop.Data, troop.Cell, place);
            ShowWay(circuit);
            PlaceCenter(circuit.Center);
            // How far the player can take it.
            ShowAim(ToVector(troop.Position), session.LeashOf(troop.Data));
            range.color = allowed;
        }

        private void PlaceCenter(Point? place)
        {
            if (center == null)
            {
                if (place == null)
                    return;
                center = Instantiate(wayCenter, map);
            }
            center.enabled = place != null;
            if (place != null)
                center.transform.localPosition = ToVector(place.Value);
        }

        /// <param name="circuit">Null hides it.</param>
        private void ShowWay(Circuit circuit)
        {
            // At least a tenth of a cell apart, so that a wrong value in the scene cannot freeze the game.
            int count = circuit == null ? 0 : Mathf.RoundToInt(circuit.Length / Mathf.Max(0.1f, wayGap));
            for (int i = 0; i < count; i++)
            {
                if (i == way.Count)
                    way.Add(Instantiate(wayMark, map));
                float distance = circuit.Length * i / count;
                Vector2 ahead = ToVector(circuit.PositionAt(distance + 0.05f)) - ToVector(circuit.PositionAt(distance - 0.05f));
                way[i].enabled = true;
                way[i].transform.localPosition = ToVector(circuit.PositionAt(distance));
                way[i].transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(ahead.y, ahead.x) * Mathf.Rad2Deg);
            }
            for (int i = count; i < way.Count; i++)
                way[i].enabled = false;
        }

        /// <summary>Shows a prop where the player drags it. Call it after <see cref="Refresh"/>.</summary>
        /// <param name="index">Its place in the map.</param>
        public void ShowProp(int index, Vector2 position, bool fits)
        {
            (SpriteRenderer view, Vector3 size) = props[index];
            view.transform.localPosition = position;
            view.transform.localScale = size;
            view.color = fits ? Color.white : forbidden;
            view.sortingOrder = HighFlyerOrder;

            List<Cell> places = session.PlacesForProp(index);
            for (int i = 0; i < places.Count; i++)
            {
                if (i == propPlaces.Count)
                {
                    // The same square that paints the road, as large as a cell.
                    SpriteRenderer square = Instantiate(hiddenRoad, map);
                    square.transform.localScale = Vector3.one * 0.94f;
                    square.color = propPlace;
                    propPlaces.Add(square);
                }
                propPlaces[i].enabled = true;
                propPlaces[i].transform.localPosition = new Vector3(places[i].x, places[i].y);
            }
        }

        /// <summary>Shows where an ability would land. Call it after <see cref="Refresh"/>.</summary>
        public void ShowAim(Vector2 position, float radius)
        {
            HideHidden();
            range.enabled = true;
            range.transform.localPosition = position;
            range.transform.localScale = Vector3.one * (radius * 2f);
            range.color = aim;
        }

        /// <param name="bonus">What others add to its range. Negative if they take it away.</param>
        /// <param name="inDust">Whether dust leaves it with less range.</param>
        private void PlaceRange(Vector2 position, TroopData troop, float bonus, bool fits, bool inDust = false)
        {
            // A circle around the whole map would only tint it.
            range.enabled &= !troop.rolls && (inDust || !session.ReachesWholeMap(troop));
            range.transform.localPosition = position;
            range.transform.localScale = Vector3.one * ((session.RangeOf(troop) + bonus) * 2f);
            range.color = !fits ? forbidden : inDust ? reduced : allowed;
            // Props do not stop a ball or the music.
            if (troop.rolls || troop.IsSupport || troop.flies)
                HideHidden();
            else
                ShowHidden(position, troop, bonus);
            if (troop.rolls && fits)
                ShowRoll(troop, new Cell(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y)), bonus);
        }

        /// <summary>Paints the road that the ball of a troop would cover from there.</summary>
        private void ShowRoll(TroopData troop, Cell cell, float bonus)
        {
            (float from, float to) = session.RollOf(troop, cell, bonus);
            int used = 0;
            // The road of the cells outside the grid is not on the screen.
            for (float distance = to; distance >= Mathf.Max(1f, from); distance--)
            {
                if (used == rolled.Count)
                {
                    SpriteRenderer square = Instantiate(hiddenRoad, map);
                    square.transform.localScale = Vector3.one * 0.94f;
                    square.color = propPlace;
                    rolled.Add(square);
                }
                rolled[used].enabled = true;
                rolled[used].transform.localPosition = ToVector(session.Route.PositionAt(distance));
                used++;
            }
        }

        // Paints red the road that is within range but behind a prop.
        private void ShowHidden(Vector2 position, TroopData troop, float bonus)
        {
            if (rangeTroop == troop && rangePosition == position && rangeBonus == bonus)
                return;
            HideHidden();
            rangeTroop = troop;
            rangePosition = position;
            rangeBonus = bonus;

            var from = new Point(position.x, position.y);
            // At least a tenth of a cell, so that a tiny prefab cannot freeze the game.
            float square = Mathf.Max(0.1f, hiddenRoad.transform.localScale.x);
            int used = 0;
            foreach (Cell cell in session.Route.Cells)
                for (float x = (square - 1f) / 2f; x < 0.5f; x += square)
                    for (float y = (square - 1f) / 2f; y < 0.5f; y += square)
                    {
                        var to = new Point(cell.x + x, cell.y + y);
                        if (from.DistanceTo(to) > session.RangeOf(troop) + bonus || session.Map.CanSee(from, to))
                            continue;
                        if (used == hidden.Count)
                            hidden.Add(Instantiate(hiddenRoad, map));
                        hidden[used].enabled = true;
                        hidden[used].transform.localPosition = ToVector(to);
                        used++;
                    }
        }

        private void HideHidden()
        {
            rangeTroop = null;
            foreach (SpriteRenderer square in hidden)
                square.enabled = false;
            foreach (SpriteRenderer square in rolled)
                square.enabled = false;
        }

        private void BuildMap(RunData run)
        {
            PhaseData phase = session.Phase;
            PhaseLook look = looks.Of(phase);
            var picture = new MapPicture(run, session.Map, look, session.MapSeed, id => BoxOf(catalog.DrawingOf(id)));

            ShowLayer(ground, catalog.GroundOf(phase));
            PlaceAll(detail, picture.Details);
            PlaceWater(picture.Water, look);
            PlaceAll(waterDetail, picture.WaterDetails);
            int piece = 0;
            foreach (RoadPiece part in picture.Road)
            {
                Place(road, part.Cell.x, part.Cell.y, piece).sprite = catalog.RoadOf(phase, part.Shape);
                if (part.IsBridge)
                    Place(bridge, part.Cell.x, part.Cell.y, piece).sprite =
                        catalog.DrawingOf(part.Shape == RoadShape.Vertical ? "bridge_v" : "bridge_h");
                piece++;
            }
            PlaceAll(roadDetail, picture.RoadDetails);
            shade.enabled = true;
            shade.color = ColorOf(look.tint, look.tintAlpha);
            ShowLayer(top, catalog.TopOf(phase));
            PlaceAll(surrounding, picture.Surroundings);
            ShowLayer(screenLight, catalog.ScreenLightOf(phase));

            for (int i = 0; i < session.Map.Props.Count; i++)
            {
                PropData prop = session.Map.Props[i];
                SpriteRenderer view = Place(catalog.PropOf(prop.id), prop.cell.x, prop.cell.y, 0);
                if (picture.PropSprites[i] != null)
                    view.sprite = catalog.DrawingOf(picture.PropSprites[i]);
                props.Add((view, view.transform.localScale));
            }

            RefreshProps();

            // On the last cell of the grid: outside it, the shop could cover it. The enemies escape when they reach it.
            foodBowl.enabled = true;
            foodBowl.transform.localPosition = ToVector(session.Route.PositionAt(session.Route.Goal));
        }

        /// <param name="sprite">Null hides the layer.</param>
        private static void ShowLayer(SpriteRenderer layer, Sprite sprite)
        {
            layer.enabled = sprite != null;
            layer.sprite = sprite;
        }

        // Each layer is drawn whole before the next, so that a river and a lake that meet have no line between them.
        private void PlaceWater(IReadOnlyList<Box> areas, PhaseLook look)
        {
            string[] colors = { look.waterEdge, look.waterShore, look.waterDeep, look.waterMid, look.waterHighlight };
            int piece = 0;
            for (int i = 0; i < waterLayers.Length; i++)
                foreach (Box area in areas)
                {
                    Box box = area.Grown(waterLayers[i].grow);
                    SpriteRenderer view = Place(water, (box.MinX + box.MaxX) / 2f, (box.MinY + box.MaxY) / 2f - waterLayers[i].drop, piece++);
                    view.size = new Vector2(box.MaxX - box.MinX, box.MaxY - box.MinY);
                    view.color = ColorOf(colors[i], 1f);
                }
        }

        private void PlaceAll(SpriteRenderer prefab, IReadOnlyList<Drawing> drawings)
        {
            for (int i = 0; i < drawings.Count; i++)
            {
                Drawing drawing = drawings[i];
                SpriteRenderer view = Place(prefab, drawing.Position.X, drawing.Position.Y, i);
                view.sprite = catalog.DrawingOf(drawing.Sprite);
                view.transform.localScale *= drawing.Scale;
                view.transform.localRotation = Quaternion.Euler(0f, 0f, drawing.Angle);
            }
        }

        /// <param name="piece">The higher, the more in front among those of the same prefab.</param>
        private SpriteRenderer Place(SpriteRenderer prefab, float x, float y, int piece)
        {
            SpriteRenderer view = Instantiate(prefab, map);
            view.transform.localPosition = new Vector3(x, y);
            view.sortingOrder = prefab.sortingOrder + piece;
            return view;
        }

        private static Box BoxOf(Sprite sprite)
        {
            Bounds bounds = sprite.bounds;
            return new Box(bounds.min.x, bounds.min.y, bounds.max.x, bounds.max.y);
        }

        private static Color ColorOf(string code, float alpha)
        {
            if (!ColorUtility.TryParseHtmlString(code, out Color color))
                Debug.LogError("Wrong colour in scenery.json: " + code);
            color.a = alpha;
            return color;
        }

        // It also moves while the run is paused, which is when the player looks for it.
        private void RefreshEntrance()
        {
            if (arrow == null)
                arrow = Instantiate(entrance, map);
            arrow.enabled = session.IsStartingPhase;
            if (!arrow.enabled)
                return;
            // The road starts one cell outside the grid.
            Vector2 cell = ToVector(session.Route.PositionAt(1f)), way = cell - ToVector(session.Route.PositionAt(0f));
            arrow.transform.localPosition = cell + way * (entranceSway * Mathf.Sin(Time.unscaledTime * entranceBeats * 2f * Mathf.PI));
            arrow.transform.localRotation = Quaternion.FromToRotation(Vector3.right, way);
        }

        // The ones that the player can move beat, so that they are noticed.
        private void RefreshProps()
        {
            foreach (SpriteRenderer square in propPlaces)
                square.enabled = false;
            float beat = session.CanMoveProps ? (1f - Mathf.Cos(Time.time * movableBeats * 2f * Mathf.PI)) / 2f : 0f;
            for (int i = 0; i < props.Count; i++)
            {
                Cell cell = session.Map.Props[i].cell;
                (SpriteRenderer view, Vector3 size) = props[i];
                view.transform.localPosition = new Vector3(cell.x, cell.y);
                view.transform.localScale = size * (1f + movableGrowth * beat);
                view.color = Color.Lerp(Color.white, movable, beat);
                view.sortingOrder = OrderAt(cell.y);
            }
        }

        // What a selected cat does not see may have changed.
        private void OnPropMoved(int index) => HideHidden();

        private void RefreshEnemies()
        {
            seen.Clear();
            foreach (Enemy enemy in session.Enemies)
            {
                seen.Add(enemy);
                if (!enemies.TryGetValue(enemy, out EnemyView view))
                {
                    enemies.Add(enemy, view = Instantiate(catalog.EnemyOf(enemy.Data.id), units));
                    view.Init(enemy);
                }
                view.Carry(enemy.Caught == null ? null : catalog.CatOf(enemy.Caught.Type.id).PictureOf(enemy.Caught));
                // It faces where it goes, also when a hit pushes it back.
                view.Refresh(enemy, session.Route.PositionAt(enemy.Distance + 0.1f).X - enemy.Position.X,
                    ToVector(session.Route.PositionAt(enemy.LandingDistance)));
                if (enemy.IsDashing)
                    LeaveGhosts(view);
                if (!enemy.IsStanding && !enemy.IsUnderground && (enemy.IsGreeting || enemy.IsHurried || enemy.HasLostPot || enemy.Rage > strokeRage))
                    LeaveStrokes(enemy, view);
            }
            RemoveUnseen(enemies);
        }

        /// <summary>Copies of an enemy that runs, which fade out where it was.</summary>
        private void LeaveGhosts(EnemyView view)
        {
            ghostWait -= Time.deltaTime;
            if (ghostWait > 0f)
                return;
            ghostWait = ghostEvery;
            StartCoroutine(FadeGhost(view.Body));
        }

        /// <summary>White strokes behind an enemy that hurries.</summary>
        private void LeaveStrokes(Enemy enemy, EnemyView view)
        {
            view.StrokeWait -= Time.deltaTime * (enemy.IsGreeting || enemy.HasLostPot ? 1f : enemy.IsHurried ? 0.6f : enemy.Rage);
            if (view.StrokeWait > 0f)
                return;
            view.StrokeWait = strokeEvery;
            Vector2 place = ToVector(enemy.Position), ahead = ToVector(session.Route.PositionAt(enemy.Distance + 0.1f)) - place;
            if (ahead == Vector2.zero)
                return;
            ahead.Normalize();
            StartCoroutine(FadeStroke(place - ahead * strokeBehind + Vector2.Perpendicular(ahead) * UnityEngine.Random.Range(-0.4f, 0.4f), ahead));
        }

        private IEnumerator FadeStroke(Vector2 from, Vector2 ahead)
        {
            SpriteRenderer view = Instantiate(wayMark, units);
            view.sortingOrder = OrderAt(from.y) - 1;
            view.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(ahead.y, ahead.x) * Mathf.Rad2Deg);
            for (float t = 0f; t < strokeTime; t += Time.deltaTime)
            {
                float progress = t / strokeTime;
                view.transform.localPosition = from - ahead * (0.3f * progress);
                SetAlpha(view, wayMark.color.a * (1f - progress));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        /// <summary>It jumps from the net to its cell.</summary>
        private void OnTroopFreed(Enemy boss, Troop troop)
        {
            if (troops.TryGetValue(troop, out TroopView view))
                view.SlideFrom(ToVector(boss.Position));
        }

        private IEnumerator FadeGhost(SpriteRenderer body)
        {
            SpriteRenderer view = Instantiate(splash, units);
            view.sprite = body.sprite;
            view.flipX = body.flipX;
            view.sortingOrder = body.sortingOrder - 1;
            view.transform.localPosition = body.transform.localPosition;
            view.transform.localScale = body.transform.localScale;
            view.color = Color.white;
            for (float t = 0f; t < ghostTime; t += Time.deltaTime)
            {
                SetAlpha(view, ghostAlpha * (1f - t / ghostTime));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        private void OnTroopShoved(Troop troop, Point from)
        {
            if (troops.TryGetValue(troop, out TroopView view))
                view.SlideFrom(ToVector(from));
        }

        private void OnBossLulled(Enemy boss) => StartCoroutine(FadeSplash(boss.Position, lullRadius, lullTime, lull));

        private void OnBossHowled(Enemy boss) => StartCoroutine(SpreadHowl(boss));

        private IEnumerator SpreadHowl(Enemy boss)
        {
            for (int i = 0; i < howlRings; i++)
            {
                StartCoroutine(FadeSplash(boss.Position, howlRadius, howlTime, howl));
                for (float t = 0f; t < howlEvery; t += Time.deltaTime)
                    yield return null;
            }
        }

        private void OnPotDropped(Enemy boss) => StartCoroutine(DropPot(ToVector(boss.Position)));

        /// <summary>It falls beside the boss, and stays there for a while.</summary>
        private IEnumerator DropPot(Vector2 from)
        {
            SpriteRenderer view = Instantiate(honeyPot, units);
            Vector2 to = from + new Vector2(potReach.x, -0.3f);
            for (float t = 0f; t < potFall + potStay; t += Time.deltaTime)
            {
                float progress = Mathf.Clamp01(t / potFall);
                view.transform.localPosition = Vector2.Lerp(from, to, progress) + Vector2.up * (potReach.y * Mathf.Sin(progress * Mathf.PI));
                view.transform.localRotation = Quaternion.Euler(0f, 0f, -65f * progress);
                view.sortingOrder = progress < 1f ? HighFlyerOrder : OrderAt(to.y) - 1;
                SetAlpha(view, honeyPot.color.a * Mathf.Clamp01(potFall + potStay - t));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        /// <summary>Each cloud goes to one side of the road, so that together they cover what the dust does.</summary>
        private void RefreshDust()
        {
            seen.Clear();
            foreach (Dust dust in session.Dust)
            {
                seen.Add(dust);
                if (!clouds.TryGetValue(dust, out SpriteRenderer view))
                {
                    clouds.Add(dust, view = Instantiate(dustCloud, units));
                    view.transform.localPosition = ToVector(dust.Position) + UnityEngine.Random.insideUnitCircle * (dust.Radius * dustSpread);
                    view.flipX = UnityEngine.Random.value < 0.5f;
                    dropped[dust] = Time.time;
                }
                view.transform.localScale = dustCloud.transform.localScale * Mathf.SmoothStep(0.3f, 1f, (Time.time - dropped[dust]) / dropTime);
                SetAlpha(view, dustCloud.color.a * Mathf.Clamp01(dust.TimeLeft / dustFade));
            }
            RemoveUnseen(clouds);
        }

        /// <summary>The mark over each cat that has an ability and cannot use it because of a boss.</summary>
        private void RefreshBlocked()
        {
            int used = 0;
            foreach (Troop troop in session.Troops)
            {
                if (session.AbilityOf(troop) == null || !session.IsSilenced(troop))
                    continue;
                if (used == blocked.Count)
                    blocked.Add(Instantiate(abilityBlocked, units));
                blocked[used].enabled = true;
                blocked[used++].transform.localPosition = ToVector(troop.Body) + blockedPlace;
            }
            for (int i = used; i < blocked.Count; i++)
                blocked[i].enabled = false;
        }

        private void RefreshDrops()
        {
            seen.Clear();
            foreach (Bag drop in session.Bags)
                Show(bags, drop, bag, ToVector(drop.Position), 1f);
            RemoveUnseen(bags);
            RefreshEggs();
            seen.Clear();
            foreach (Parcel drop in session.Parcels)
            {
                bool dims = drop.TimeLeft < parcelBlink && Mathf.Repeat(drop.TimeLeft, 0.3f) < 0.15f;
                Show(parcels, drop, parcel, new Vector2(drop.Cell.x, drop.Cell.y), dims ? 0.5f : 1f);
            }
            RemoveUnseen(parcels);
        }

        private void RefreshEggs()
        {
            seen.Clear();
            foreach (Egg laid in session.Eggs)
            {
                Vector2 place = ToVector(laid.Position);
                Show(eggs, laid, egg, place, 1f);
                SpriteRenderer view = eggs[laid];
                float fallen = laid.Falls ? Mathf.Clamp01((Time.time - dropped[laid]) / eggFall) : 1f;
                view.transform.localPosition = place + Vector2.up * (eggHeight * (1f - fallen * fallen));
                bool opens = laid.TimeLeft < hatchTime;
                view.sprite = opens ? crackedEgg : egg.sprite;
                view.transform.localRotation = Quaternion.Euler(0f, 0f, opens ? hatchLean * Mathf.Sin(laid.TimeLeft * 22f) : 0f);
            }
            RemoveUnseen(eggs);
        }

        /// <summary>It leaves earth where it goes in and where it comes out.</summary>
        private void OnEnemyCrossedGround(Enemy enemy) => StartCoroutine(ShowMound(ToVector(enemy.Position)));

        private IEnumerator ShowMound(Vector2 place)
        {
            SpriteRenderer view = Instantiate(mound, units);
            view.transform.localPosition = place;
            view.sortingOrder = OrderAt(place.y) - 1;
            for (float t = 0f; t < moundTime + moundFade; t += Time.deltaTime)
            {
                view.transform.localScale = mound.transform.localScale * Mathf.SmoothStep(0.3f, 1f, t / dropTime);
                SetAlpha(view, mound.color.a * Mathf.Clamp01((moundTime + moundFade - t) / moundFade));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        // A stain tries at every step, so not every time counts.
        private void OnEnemyShruggedOff(Enemy enemy)
        {
            if (!enemies.TryGetValue(enemy, out EnemyView view) || Time.time - view.ShrugTime < dropWait)
                return;
            view.ShrugTime = Time.time;
            for (int i = 0; i < dropCount; i++)
                StartCoroutine(ThrowDrop(ToVector(enemy.Position), dropCount == 1 ? 0f : 2f * i / (dropCount - 1) - 1f));
        }

        /// <param name="side">From -1, to the left, to 1.</param>
        private IEnumerator ThrowDrop(Vector2 from, float side)
        {
            SpriteRenderer view = Instantiate(waterDrop, units);
            view.sortingOrder = HighFlyerOrder;
            view.transform.localRotation = Quaternion.Euler(0f, 0f, -40f * side);
            for (float t = 0f; t < dropFlight; t += Time.deltaTime)
            {
                float progress = t / dropFlight;
                view.transform.localPosition = from + new Vector2(dropReach.x * side * progress, 0.3f + dropReach.y * Mathf.Sin(progress * Mathf.PI));
                SetAlpha(view, waterDrop.color.a * Mathf.Clamp01(2f - 2f * progress));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        /// <summary>It grows when it appears.</summary>
        private void Show<T>(Dictionary<T, SpriteRenderer> views, T drop, SpriteRenderer prefab, Vector2 place, float alpha)
        {
            seen.Add(drop);
            if (!views.TryGetValue(drop, out SpriteRenderer view))
            {
                views.Add(drop, view = Instantiate(prefab, units));
                view.transform.localPosition = place;
                // Behind the enemies and the cats of its row.
                view.sortingOrder = OrderAt(place.y) - 1;
                dropped[drop] = Time.time;
            }
            view.transform.localScale = prefab.transform.localScale * Mathf.SmoothStep(0.3f, 1f, (Time.time - dropped[drop]) / dropTime);
            SetAlpha(view, alpha);
        }

        /// <summary>The circle that goes with a boss that makes noise or that blocks abilities.</summary>
        private void RefreshNoise()
        {
            Enemy boss = null;
            float reach = 0f;
            foreach (Enemy enemy in session.Enemies)
            {
                float far = Mathf.Max(session.NoiseRangeOf(enemy.Data), session.SilenceRangeOf(enemy.Data));
                if (!enemy.IsActive || far <= 0f)
                    continue;
                boss = enemy;
                reach = far;
            }
            if (noiseCircle == null)
            {
                if (boss == null)
                    return;
                noiseCircle = Instantiate(splash, units);
            }
            noiseCircle.enabled = boss != null;
            if (boss == null)
                return;
            Color color = session.NoiseRangeOf(boss.Data) > 0f ? noise : silence;
            noiseCircle.color = color;
            noiseCircle.transform.localPosition = ToVector(boss.Position);
            noiseCircle.transform.localScale = Vector3.one * (reach * 2f);
            // It beats without changing its size, which is how far it reaches.
            SetAlpha(noiseCircle, color.a * (0.75f + 0.25f * Mathf.Sin(Time.time * 9f)));
        }

        /// <summary>What a cat threw flies away, and a ring shows where any other attack bounces.</summary>
        private void OnAttackBounced(Enemy boss, TroopData troop)
        {
            if (enemies.TryGetValue(boss, out EnemyView view))
                view.Jolt();
            Vector2 place = ToVector(boss.Position) + Vector2.up * bounceHeight;
            StartCoroutine(FadeSplash(new Point(place.x, place.y), bounceRadius, bounceTime, bounceRing, HighFlyerOrder));
            if (!troop.rolls && !string.IsNullOrEmpty(troop.projectile))
                StartCoroutine(FlyAway(catalog.ProjectileOf(troop.projectile), place));
        }

        private IEnumerator FlyAway(SpriteRenderer prefab, Vector2 from)
        {
            SpriteRenderer view = Instantiate(prefab, units);
            view.sortingOrder = HighFlyerOrder;
            float side = UnityEngine.Random.value < 0.5f ? -bounceReach.x : bounceReach.x;
            for (float t = 0f; t < bounceTime; t += Time.deltaTime)
            {
                float progress = t / bounceTime;
                view.transform.localPosition = from + new Vector2(side * progress, bounceReach.y * Mathf.Sin(progress * Mathf.PI));
                view.transform.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Sign(side) * 540f * progress);
                SetAlpha(view, prefab.color.a * Mathf.Clamp01(3f - 3f * progress));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        private void RefreshTroops()
        {
            seen.Clear();
            foreach (Troop troop in session.Troops)
            {
                seen.Add(troop);
                if (!troops.TryGetValue(troop, out TroopView view))
                    troops.Add(troop, view = Instantiate(catalog.CatOf(troop.Type.id), units));
                // The player can change it in the middle of a run.
                view.Wear(catalog.CatOf(troop.Type.id).Skin, troop);
                EnemyData distraction = troop.DistractedBy;
                view.Refresh(troop, session.NoiseOn(troop) > 0f, distraction == null ? null : catalog.EnemyOf(distraction.id).PictureOf(null));
            }
            RemoveUnseen(troops);
        }

        /// <summary>Cells that it is drawn over the road, because it flies at times.</summary>
        private float HeightOf(Enemy enemy) => enemies.TryGetValue(enemy, out EnemyView view) ? view.Height : 0f;

        private void RefreshProjectiles()
        {
            seen.Clear();
            foreach (Projectile projectile in session.Projectiles)
            {
                seen.Add(projectile);
                if (!projectiles.TryGetValue(projectile, out SpriteRenderer view))
                    projectiles.Add(projectile, view = Instantiate(catalog.ProjectileOf(projectile.Source.projectile), units));
                // Towards one that flies, it rises as it gets near.
                float near = 1f - Mathf.Clamp01(projectile.Position.DistanceTo(projectile.Target.Position) / 2f);
                view.transform.localPosition = ToVector(projectile.Position) + Vector2.up * (HeightOf(projectile.Target) * near);
            }
            RemoveUnseen(projectiles);
        }

        private void RefreshBalls()
        {
            seen.Clear();
            foreach (Ball ball in session.Balls)
            {
                seen.Add(ball);
                Vector2 position = ToVector(ball.Position);
                if (!balls.TryGetValue(ball, out SpriteRenderer view))
                {
                    balls.Add(ball, view = Instantiate(catalog.ProjectileOf(ball.Source.projectile), units));
                    view.transform.localPosition = position;
                    if (ball.IsAbility)
                        view.transform.localScale *= 1.6f;
                }
                Vector2 step = position - (Vector2)view.transform.localPosition;
                if (ball.Source.rolls)
                {
                    // It turns as much as it rolls.
                    float turn = Mathf.Abs(step.x) > Mathf.Abs(step.y) ? -step.x : step.y;
                    view.transform.Rotate(0f, 0f, turn / (view.transform.localScale.x * 0.5f) * Mathf.Rad2Deg);
                }
                else if (Mathf.Abs(step.x) > 0.001f)
                    view.flipX = step.x < 0f;
                view.transform.localPosition = position;
                view.sortingOrder = OrderAt(position.y);
            }
            RemoveUnseen(balls);
        }

        private void RefreshBeams()
        {
            int used = 0;
            foreach (Troop troop in session.Troops)
            {
                int beam = 0;
                foreach (Enemy enemy in troop.PointedAt)
                {
                    Vector2 from = troops[troop].MuzzleOf(beam++);
                    if (!enemy.IsActive)
                        continue;
                    if (used == beams.Count)
                        beams.Add((Instantiate(laserBeam, units), Instantiate(laserDot, units)));
                    PlaceBeam(beams[used++], from, ToVector(enemy.Position) + Vector2.up * HeightOf(enemy), troop.RampOn(enemy));
                }
            }
            for (int i = 0; i < beams.Count; i++)
                beams[i].beam.enabled = beams[i].dot.enabled = i < used;
        }

        /// <param name="ramp">From 0 to 1. The more damage it does, the wider it is.</param>
        private void PlaceBeam((SpriteRenderer beam, SpriteRenderer dot) view, Vector2 from, Vector2 to, float ramp)
        {
            Vector2 way = to - from;
            float growth = Mathf.Lerp(0.55f, 1.3f, ramp);
            view.beam.transform.localPosition = (from + to) / 2f;
            view.beam.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
            view.beam.transform.localScale = new Vector3(way.magnitude, laserBeam.transform.localScale.y * growth, 1f);
            view.dot.transform.localPosition = to;
            view.dot.transform.localScale = laserDot.transform.localScale * growth;
        }

        // The cats that play for others do not attack, so this is what shows that they are at work.
        private void PlayMusic()
        {
            noteWait -= Time.deltaTime;
            if (noteWait > 0f || session.State != SessionState.Fighting)
                return;
            noteWait = noteEvery;
            foreach (Troop troop in session.Troops)
                if (troop.Data.IsSupport && troop.IsAtWork)
                    Play(troop);
            foreach (Enemy enemy in session.Enemies)
                if (session.NoiseRangeOf(enemy.Data) > 0f)
                    StartCoroutine(RaiseNote(ToVector(enemy.Position)));
        }

        private void Play(Troop troop)
        {
            troops[troop].Attack(null);
            StartCoroutine(RaiseNote(ToVector(troop.Position)));
        }

        private IEnumerator RaiseNote(Vector2 position)
        {
            SpriteRenderer view = Instantiate(note, units);
            float side = UnityEngine.Random.Range(-0.35f, 0.35f);
            for (float t = 0f; t < noteTime; t += Time.deltaTime)
            {
                float progress = t / noteTime;
                view.transform.localPosition = position + new Vector2(side + 0.08f * Mathf.Sin(progress * 9f), 0.35f + 0.7f * progress);
                SetAlpha(view, note.color.a * Mathf.Clamp01(2f - 2f * progress));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        /// <summary>The dot that sends an enemy back, where it was.</summary>
        private IEnumerator FlashDot(Vector2 position)
        {
            SpriteRenderer view = Instantiate(laserDot, units);
            view.transform.localPosition = position;
            for (float t = 0f; t < bombTime; t += Time.deltaTime)
            {
                float progress = t / bombTime;
                view.transform.localScale = laserDot.transform.localScale * Mathf.Lerp(1f, 5f, progress);
                SetAlpha(view, laserDot.color.a * (1f - progress));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        private void RefreshStains()
        {
            seen.Clear();
            foreach (Stain spot in session.Stains)
            {
                seen.Add(spot);
                if (!stains.TryGetValue(spot, out SpriteRenderer view))
                {
                    stains.Add(spot, view = Instantiate(stain, units));
                    view.transform.localPosition = ToVector(spot.Position);
                }
                // It shrinks as enemies carry it away, and fades out in its last second.
                float left = (float)spot.TargetsLeft / spot.Source.stainTargets;
                view.transform.localScale = Vector3.one * (spot.Source.stainRadius * 2f * Mathf.Lerp(0.6f, 1f, left));
                SetAlpha(view, stain.color.a * Mathf.Clamp01(spot.TimeLeft));
            }
            RemoveUnseen(stains);
        }

        private void RemoveUnseen<TKey, TView>(Dictionary<TKey, TView> views) where TView : Component
        {
            gone.Clear();
            foreach (TKey key in views.Keys)
                if (!seen.Contains(key))
                    gone.Add(key);
            foreach (object key in gone)
            {
                Destroy(views[(TKey)key].gameObject);
                views.Remove((TKey)key);
            }
        }

        private void OnTroopAttacked(Troop troop)
        {
            if (troops.TryGetValue(troop, out TroopView view))
                view.Attack(NearestTo(troop.Body));
            if (troop.Data.jet > 0f)
                StartCoroutine(ThrowJet(ToVector(troop.Body), ToVector(troop.JetEnd)));
        }

        /// <summary>Where a cat that attacks from there looks. The rules do not say which enemies it hits, and this is near enough.</summary>
        private Vector2? NearestTo(Point from)
        {
            Enemy nearest = null;
            foreach (Enemy enemy in session.Enemies)
                if (enemy.IsActive && !enemy.IsUnderground && (nearest == null || enemy.Position.DistanceTo(from) < nearest.Position.DistanceTo(from)))
                    nearest = enemy;
            return nearest == null ? (Vector2?)null : ToVector(nearest.Position);
        }

        private IEnumerator ThrowJet(Vector2 from, Vector2 to)
        {
            SpriteRenderer view = Instantiate(jet, units);
            Vector2 whole = to - from;
            view.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(whole.y, whole.x) * Mathf.Rad2Deg);
            for (float t = 0f; t < splashTime; t += Time.deltaTime)
            {
                float progress = t / splashTime;
                float length = Mathf.Clamp01(progress * 3f);
                view.transform.localPosition = from + whole * (length / 2f);
                view.transform.localScale = new Vector3(whole.magnitude * length, jet.transform.localScale.y, 1f);
                SetAlpha(view, jet.color.a * Mathf.Clamp01(2f - 2f * progress));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        private void OnAbilityUsed(Troop troop, Point point)
        {
            AbilityData ability = session.AbilityOf(troop);
            if (ability.aim == AbilityData.AimPoint)
                StartCoroutine(DropBomb(ToVector(point)));
            else if (ability.aim == AbilityData.AimNearest && troops.TryGetValue(troop, out TroopView view))
                view.LeapTo(ToVector(point));
            else if (ability.aim == AbilityData.AimFirst)
                StartCoroutine(FlashDot(ToVector(point)));
            else if (ability.aim == AbilityData.AimTroops)
                foreach (Troop other in session.Troops)
                    Play(other);
        }

        private IEnumerator DropBomb(Vector2 position)
        {
            SpriteRenderer view = Instantiate(bomb, units);
            for (float t = 0f; t < bombTime; t += Time.deltaTime)
            {
                float progress = t / bombTime;
                view.transform.localPosition = position + Vector2.up * Mathf.Max(0f, 1.5f * (1f - 2f * progress));
                SetAlpha(view, bomb.color.a * Mathf.Clamp01(2f - 2f * progress));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        private void OnSplashed(Point center, float radius)
        {
            // Nothing that looks like a hit is drawn on the one that only came to play.
            foreach (KeyValuePair<Enemy, EnemyView> shown in enemies)
                if (shown.Value.IsHappy && shown.Key.Position.DistanceTo(center) < 0.5f)
                    return;
            StartCoroutine(FadeSplash(center, radius, splashTime, splash.color));
        }

        // Shows how far a hit reaches.
        /// <param name="order">Null for that of the prefab, below the units.</param>
        private IEnumerator FadeSplash(Point center, float radius, float time, Color color, int? order = null)
        {
            SpriteRenderer view = Instantiate(splash, units);
            view.sortingOrder = order ?? splash.sortingOrder;
            view.transform.localPosition = ToVector(center);
            view.color = color;
            for (float t = 0f; t < time; t += Time.deltaTime)
            {
                float progress = t / time;
                view.transform.localScale = Vector3.one * (radius * 2f * Mathf.Lerp(0.5f, 1f, progress));
                SetAlpha(view, color.a * (1f - progress));
                yield return null;
            }
            Destroy(view.gameObject);
        }

        private void OnEnemyWeakened(Enemy enemy)
        {
            if (enemies.Remove(enemy, out EnemyView view))
                view.Weaken();
        }

        private static void SetAlpha(SpriteRenderer view, float alpha)
        {
            Color color = view.color;
            color.a = alpha;
            view.color = color;
        }

        /// <summary>Whatever stands lower on the screen is drawn in front.</summary>
        internal static int OrderAt(float y) => UnitOrder + Mathf.RoundToInt((20f - y) * 20f);

        internal static Vector2 ToVector(Point point) => new Vector2(point.X, point.Y);
    }
}
