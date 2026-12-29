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

        [SerializeField] private Catalog catalog;

        [Header("In the scene")]
        [Tooltip("Holds the cells and the props, which are created for each phase.")]
        [SerializeField] private Transform map;
        [Tooltip("Holds the cats, the enemies and what they throw.")]
        [SerializeField] private Transform units;
        [SerializeField] private SpriteRenderer foodBowl;
        [SerializeField] private SpriteRenderer range;
        [SerializeField] private SpriteRenderer preview;

        [Header("Prefabs")]
        [SerializeField] private SpriteRenderer floor;
        [SerializeField] private SpriteRenderer road;
        [SerializeField] private SpriteRenderer water;
        [Tooltip("Paints a piece of the road that a prop hides. Its size, in cells, is that of the pieces.")]
        [SerializeField] private SpriteRenderer hiddenRoad;
        [SerializeField] private SpriteRenderer stain;
        [SerializeField] private SpriteRenderer splash;
        [SerializeField] private SpriteRenderer bomb;

        [Header("Colours of the range")]
        [SerializeField] private Color allowed = Color.white;
        [SerializeField] private Color forbidden = Color.white;
        [SerializeField] private Color aim = Color.white;

        [Header("Seconds")]
        [SerializeField] private float splashTime = 0.2f;
        [SerializeField] private float bombTime = 0.35f;

        private readonly Dictionary<Enemy, EnemyView> enemies = new Dictionary<Enemy, EnemyView>();
        private readonly Dictionary<Troop, TroopView> troops = new Dictionary<Troop, TroopView>();
        private readonly Dictionary<Projectile, SpriteRenderer> projectiles = new Dictionary<Projectile, SpriteRenderer>();
        private readonly Dictionary<Stain, SpriteRenderer> stains = new Dictionary<Stain, SpriteRenderer>();
        private readonly List<SpriteRenderer> hidden = new List<SpriteRenderer>();
        private readonly HashSet<object> seen = new HashSet<object>();
        private readonly List<object> gone = new List<object>();
        private GameSession session;
        private TroopData rangeTroop;
        private Vector2 rangePosition;

        public Troop Selected { get; set; }

        public void Show(GameSession newSession, GameData data)
        {
            Clear();
            session = newSession;
            session.TroopAttacked += OnTroopAttacked;
            session.EnemyWeakened += OnEnemyWeakened;
            session.Splashed += OnSplashed;
            session.AbilityUsed += OnAbilityUsed;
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
            hidden.Clear();
            foodBowl.enabled = false;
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
            RefreshProjectiles();
            RefreshStains();

            bool showRange = Selected != null;
            range.enabled = showRange;
            if (showRange)
                PlaceRange(ToVector(Selected.Position), Selected.Data, allowed);
            else
                HideHidden();
            preview.enabled = false;
        }

        /// <summary>Shows where a dragged troop would go. Call it after <see cref="Refresh"/>.</summary>
        public void ShowPreview(TroopData troop, Vector2 position, bool fits)
        {
            preview.enabled = true;
            preview.sprite = catalog.CatOf(troop.id).Plain;
            preview.color = fits ? Color.white : forbidden;
            preview.transform.localPosition = position;
            range.enabled = true;
            PlaceRange(position, troop, fits ? allowed : forbidden);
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

        private void PlaceRange(Vector2 position, TroopData troop, Color color)
        {
            // A circle around the whole map would only tint it.
            range.enabled &= !session.ReachesWholeMap(troop);
            range.transform.localPosition = position;
            range.transform.localScale = Vector3.one * (session.RangeOf(troop) * 2f);
            range.color = color;
            ShowHidden(position, troop);
        }

        // Paints red the road that is within range but behind a prop.
        private void ShowHidden(Vector2 position, TroopData troop)
        {
            if (rangeTroop == troop && rangePosition == position)
                return;
            HideHidden();
            rangeTroop = troop;
            rangePosition = position;

            var from = new Point(position.x, position.y);
            // At least a tenth of a cell, so that a tiny prefab cannot freeze the game.
            float square = Mathf.Max(0.1f, hiddenRoad.transform.localScale.x);
            int used = 0;
            foreach (Cell cell in session.Route.Cells)
                for (float x = (square - 1f) / 2f; x < 0.5f; x += square)
                    for (float y = (square - 1f) / 2f; y < 0.5f; y += square)
                    {
                        var to = new Point(cell.x + x, cell.y + y);
                        if (from.DistanceTo(to) > session.RangeOf(troop) || session.Map.CanSee(from, to))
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
        }

        private void BuildMap(RunData run)
        {
            Sprite floorPicture = catalog.FloorOf(session.Phase), roadPicture = catalog.RoadOf(session.Phase);
            for (int x = 0; x < run.gridWidth; x++)
                for (int y = 0; y < run.gridHeight; y++)
                    Place(floor, x, y).sprite = floorPicture;
            foreach (Cell cell in session.Map.Water)
                Place(water, cell.x, cell.y);
            foreach (Cell cell in session.Route.Cells)
                Place(road, cell.x, cell.y).sprite = roadPicture;
            foreach (PropData prop in session.Phase.props ?? System.Array.Empty<PropData>())
                Place(catalog.PropOf(prop.id), prop.cell.x, prop.cell.y).sortingOrder = OrderAt(prop.cell.y);

            foodBowl.enabled = true;
            foodBowl.transform.localPosition = ToVector(session.Route.PositionAt(session.Route.Length));
        }

        private SpriteRenderer Place(SpriteRenderer prefab, int x, int y)
        {
            SpriteRenderer view = Instantiate(prefab, map);
            view.transform.localPosition = new Vector3(x, y);
            return view;
        }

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
                // It faces where it goes, also when a hit pushes it back.
                view.Refresh(enemy, session.Route.PositionAt(enemy.Distance + 0.1f).X - enemy.Position.X);
            }
            RemoveUnseen(enemies);
        }

        private void RefreshTroops()
        {
            seen.Clear();
            foreach (Troop troop in session.Troops)
            {
                seen.Add(troop);
                if (!troops.TryGetValue(troop, out TroopView view))
                    troops.Add(troop, view = Instantiate(catalog.CatOf(troop.Type.id), units));
                view.Refresh(troop);
            }
            RemoveUnseen(troops);
        }

        private void RefreshProjectiles()
        {
            seen.Clear();
            foreach (Projectile projectile in session.Projectiles)
            {
                seen.Add(projectile);
                if (!projectiles.TryGetValue(projectile, out SpriteRenderer view))
                    projectiles.Add(projectile, view = Instantiate(catalog.ProjectileOf(projectile.Source.projectile), units));
                view.transform.localPosition = ToVector(projectile.Position);
            }
            RemoveUnseen(projectiles);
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
                view.Attack();
        }

        private void OnAbilityUsed(Troop troop, Point point)
        {
            AbilityData ability = session.AbilityOf(troop);
            if (ability.aim == AbilityData.AimPoint)
                StartCoroutine(DropBomb(ToVector(point)));
            else if (ability.aim == AbilityData.AimNearest && troops.TryGetValue(troop, out TroopView view))
                view.LeapTo(ToVector(point));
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

        private void OnSplashed(Point center, float radius) => StartCoroutine(FadeSplash(center, radius));

        // Shows how far a hit reaches.
        private IEnumerator FadeSplash(Point center, float radius)
        {
            SpriteRenderer view = Instantiate(splash, units);
            view.transform.localPosition = ToVector(center);
            for (float t = 0f; t < splashTime; t += Time.deltaTime)
            {
                float progress = t / splashTime;
                view.transform.localScale = Vector3.one * (radius * 2f * Mathf.Lerp(0.5f, 1f, progress));
                SetAlpha(view, splash.color.a * (1f - progress));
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
