using System.Collections;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Draws a session: the map, the cats, the enemies and what they throw.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const int FloorOrder = 0;
        private const int WaterOrder = 1;
        private const int RoadOrder = 2;
        private const int StainOrder = 3;
        private const int RangeOrder = 5;
        private const int HiddenOrder = 6;
        private const int UnitOrder = 10;
        private const int HighFlyerOrder = 900;
        private const int ProjectileOrder = 1000;
        private const int EffectOrder = 1100;
        private const int PreviewOrder = 1200;

        private const float EnemyScale = 0.85f;
        private const float BossScale = 1.8f;
        private const float AttackTime = 0.18f;
        private const float WeakenedTime = 0.9f;
        private const float SplashTime = 0.2f;
        private const float LeapTime = 0.45f;
        private const float BombTime = 0.35f;
        private const float PropScale = 1.15f;
        /// <summary>The hidden part of the road is worked out in squares of this many cells.</summary>
        private const float HiddenSquare = 0.25f;

        private static readonly Color Allowed = new Color(1f, 1f, 1f, 0.6f);
        private static readonly Color Forbidden = new Color(1f, 0.25f, 0.2f, 0.6f);
        private static readonly Color Aim = new Color(1f, 0.45f, 0.2f, 0.9f);
        private static readonly Color Hidden = new Color(0.9f, 0.1f, 0.1f, 0.45f);
        private static readonly Color Slowed = new Color(0.65f, 1f, 0.5f);
        private static readonly Color Burning = new Color(1f, 0.6f, 0.35f);

        private sealed class EnemyView
        {
            public SpriteRenderer Body;
            public SpriteRenderer BarBack;
            public SpriteRenderer Bar;
            /// <summary>Shows that a type of troop hurts it more. Null until then.</summary>
            public SpriteRenderer Mark;
            public float Scale;
        }

        private sealed class TroopView
        {
            public SpriteRenderer Body;
            public float AttackLeft;
            public int Level;
            public float LeapLeft;
            public Vector2 LeapTo;
        }

        private readonly Dictionary<Enemy, EnemyView> enemies = new Dictionary<Enemy, EnemyView>();
        private readonly Dictionary<Troop, TroopView> troops = new Dictionary<Troop, TroopView>();
        private readonly Dictionary<Projectile, SpriteRenderer> projectiles = new Dictionary<Projectile, SpriteRenderer>();
        private readonly Dictionary<Stain, SpriteRenderer> stains = new Dictionary<Stain, SpriteRenderer>();
        private readonly List<SpriteRenderer> hidden = new List<SpriteRenderer>();
        private readonly HashSet<object> seen = new HashSet<object>();
        private readonly List<object> gone = new List<object>();
        private GameSession session;
        private Transform map;
        private SpriteRenderer range;
        private SpriteRenderer preview;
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
            foreach (Transform child in transform)
                Destroy(child.gameObject);
            enemies.Clear();
            troops.Clear();
            projectiles.Clear();
            stains.Clear();
            hidden.Clear();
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
                PlaceRange(ToVector(Selected.Position), Selected.Data, Allowed);
            else
                HideHidden();
            preview.enabled = false;
        }

        /// <summary>Shows where a dragged troop would go. Call it after <see cref="Refresh"/>.</summary>
        public void ShowPreview(TroopData troop, Vector2 position, bool allowed)
        {
            Color color = allowed ? Allowed : Forbidden;
            preview.enabled = true;
            preview.sprite = Art.Get(troop.id);
            preview.color = allowed ? Color.white : Forbidden;
            preview.transform.localPosition = position;
            range.enabled = true;
            PlaceRange(position, troop, color);
        }

        /// <summary>Shows where an ability would land. Call it after <see cref="Refresh"/>.</summary>
        public void ShowAim(Vector2 position, float radius)
        {
            HideHidden();
            range.enabled = true;
            range.transform.localPosition = position;
            range.transform.localScale = Vector3.one * (radius * 2f);
            range.color = Aim;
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
            int used = 0;
            foreach (Cell cell in session.Route.Cells)
                for (float x = (HiddenSquare - 1f) / 2f; x < 0.5f; x += HiddenSquare)
                    for (float y = (HiddenSquare - 1f) / 2f; y < 0.5f; y += HiddenSquare)
                    {
                        var to = new Point(cell.x + x, cell.y + y);
                        if (from.DistanceTo(to) > session.RangeOf(troop) || session.Map.CanSee(from, to))
                            continue;
                        if (used == hidden.Count)
                        {
                            SpriteRenderer square = Art.Create("square", map, HiddenOrder);
                            square.color = Hidden;
                            square.transform.localScale = Vector3.one * HiddenSquare;
                            hidden.Add(square);
                        }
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
            map = new GameObject("Map").transform;
            map.SetParent(transform, false);
            for (int x = 0; x < run.gridWidth; x++)
                for (int y = 0; y < run.gridHeight; y++)
                    AddTile("floor_" + session.Phase.id, x, y, FloorOrder);
            foreach (Cell cell in session.Map.Water)
                AddTile("water", cell.x, cell.y, WaterOrder);
            foreach (Cell cell in session.Route.Cells)
                AddTile("road_" + session.Phase.id, cell.x, cell.y, RoadOrder);

            foreach (PropData prop in session.Phase.props ?? System.Array.Empty<PropData>())
            {
                SpriteRenderer view = Art.Create(prop.id, map, OrderAt(prop.cell.y));
                view.transform.localPosition = new Vector3(prop.cell.x, prop.cell.y);
                view.transform.localScale = Vector3.one * PropScale;
            }

            Point end = session.Route.PositionAt(session.Route.Length);
            Art.Create("food_bowl", map, UnitOrder).transform.localPosition = ToVector(end);
            range = Art.Create("circle", map, RangeOrder);
            range.enabled = false;
            preview = Art.Create("basic_cat", map, PreviewOrder);
            preview.enabled = false;
        }

        private void AddTile(string picture, int x, int y, int order)
        {
            SpriteRenderer tile = Art.Create(picture, map, order);
            tile.transform.localPosition = new Vector3(x, y);
            // A slight overlap hides the seams that appear while zooming.
            tile.transform.localScale = Vector3.one * 1.01f;
        }

        private void RefreshEnemies()
        {
            seen.Clear();
            foreach (Enemy enemy in session.Enemies)
            {
                seen.Add(enemy);
                if (!enemies.TryGetValue(enemy, out EnemyView view))
                    enemies.Add(enemy, view = CreateEnemy(enemy));

                Transform body = view.Body.transform;
                Vector2 position = ToVector(enemy.Position);
                // It faces where it goes, also when a hit pushes it back.
                float ahead = session.Route.PositionAt(enemy.Distance + 0.1f).X - enemy.Position.X;
                if (Mathf.Abs(ahead) > 0.01f)
                    view.Body.flipX = ahead < 0f;
                body.localPosition = position;
                body.localScale = new Vector3(1f, 1f + 0.06f * Mathf.Sin(enemy.Distance * 9f), 1f) * view.Scale;
                view.Body.sortingOrder = enemy.FliesHigh ? HighFlyerOrder : OrderAt(position.y);
                view.Body.color = (enemy.IsSlowed ? Slowed : Color.white) * (enemy.IsBurning ? Burning : Color.white);
                if (enemy.IsMarked && view.Mark == null)
                    view.Mark = Art.Create("mark", body, ProjectileOrder - 3);

                float health = enemy.Health / enemy.MaxHealth;
                bool hurt = health < 1f;
                view.BarBack.enabled = hurt;
                view.Bar.enabled = hurt;
                view.Bar.transform.localScale = new Vector3(0.66f * health, 0.07f, 1f);
                view.Bar.transform.localPosition = new Vector3(-0.33f * (1f - health), 0.5f, 0f);
            }
            RemoveUnseen(enemies, view => Destroy(view.Body.gameObject));
        }

        private EnemyView CreateEnemy(Enemy enemy)
        {
            bool isBoss = System.Array.IndexOf(session.Phase.bosses, enemy.Data.id) >= 0;
            VariantData variant = enemy.Variant;
            var view = new EnemyView
            {
                Body = Art.Create(Art.PictureOf(enemy.Data, variant), transform, UnitOrder),
                Scale = isBoss ? BossScale : EnemyScale * (variant?.size ?? 1f)
            };
            view.Body.transform.localPosition = ToVector(enemy.Position);
            view.BarBack = Art.Create("square", view.Body.transform, ProjectileOrder - 2);
            view.BarBack.color = new Color(0.17f, 0.11f, 0.1f);
            view.BarBack.transform.localPosition = new Vector3(0f, 0.5f);
            view.BarBack.transform.localScale = new Vector3(0.72f, 0.12f, 1f);
            view.Bar = Art.Create("square", view.Body.transform, ProjectileOrder - 1);
            view.Bar.color = new Color(0.4f, 0.85f, 0.35f);
            return view;
        }

        private void RefreshTroops()
        {
            seen.Clear();
            foreach (Troop troop in session.Troops)
            {
                seen.Add(troop);
                if (!troops.TryGetValue(troop, out TroopView view))
                {
                    view = new TroopView { Body = Art.Create(Art.PictureOf(troop), transform, UnitOrder), Level = troop.Level };
                    troops.Add(troop, view);
                }
                if (view.Level != troop.Level)
                {
                    view.Level = troop.Level;
                    view.Body.sprite = Art.Get(Art.PictureOf(troop));
                }
                // It leaps to where its ability lands, and back.
                Vector2 home = ToVector(troop.Position);
                view.LeapLeft = Mathf.Max(0f, view.LeapLeft - Time.deltaTime);
                float away = Mathf.Sin(view.LeapLeft / LeapTime * Mathf.PI);
                view.Body.transform.localPosition = Vector2.Lerp(home, view.LeapTo, away);
                view.Body.sortingOrder = view.LeapLeft > 0f ? HighFlyerOrder : OrderAt(home.y);
                view.AttackLeft = Mathf.Max(0f, view.AttackLeft - Time.deltaTime);
                float swing = Mathf.Sin(view.AttackLeft / AttackTime * Mathf.PI);
                view.Body.transform.localScale = Vector3.one * (1f + 0.18f * swing);
            }
            RemoveUnseen(troops, view => Destroy(view.Body.gameObject));
        }

        private void RefreshProjectiles()
        {
            seen.Clear();
            foreach (Projectile projectile in session.Projectiles)
            {
                seen.Add(projectile);
                if (!projectiles.TryGetValue(projectile, out SpriteRenderer view))
                {
                    view = Art.Create(projectile.Source.projectile, transform, ProjectileOrder);
                    view.transform.localScale = Vector3.one * 0.3f;
                    projectiles.Add(projectile, view);
                }
                view.transform.localPosition = ToVector(projectile.Position);
            }
            RemoveUnseen(projectiles, view => Destroy(view.gameObject));
        }

        private void RefreshStains()
        {
            seen.Clear();
            foreach (Stain stain in session.Stains)
            {
                seen.Add(stain);
                if (!stains.TryGetValue(stain, out SpriteRenderer view))
                {
                    view = Art.Create("stain", transform, StainOrder);
                    view.transform.localPosition = ToVector(stain.Position);
                    stains.Add(stain, view);
                }
                // It shrinks as enemies carry it away, and fades out in its last second.
                float left = (float)stain.TargetsLeft / stain.Source.stainTargets;
                view.transform.localScale = Vector3.one * (stain.Source.stainRadius * 2f * Mathf.Lerp(0.6f, 1f, left));
                view.color = new Color(1f, 1f, 1f, Mathf.Clamp01(stain.TimeLeft));
            }
            RemoveUnseen(stains, view => Destroy(view.gameObject));
        }

        private void RemoveUnseen<TKey, TView>(Dictionary<TKey, TView> views, System.Action<TView> remove)
        {
            gone.Clear();
            foreach (TKey key in views.Keys)
                if (!seen.Contains(key))
                    gone.Add(key);
            foreach (object key in gone)
            {
                remove(views[(TKey)key]);
                views.Remove((TKey)key);
            }
        }

        private void OnTroopAttacked(Troop troop)
        {
            if (troops.TryGetValue(troop, out TroopView view))
                view.AttackLeft = AttackTime;
        }

        private void OnAbilityUsed(Troop troop, Point point)
        {
            AbilityData ability = session.AbilityOf(troop);
            if (ability.aim == AbilityData.AimPoint)
                StartCoroutine(DropBomb(ToVector(point)));
            else if (ability.aim == AbilityData.AimNearest && troops.TryGetValue(troop, out TroopView view))
            {
                view.LeapLeft = LeapTime;
                view.LeapTo = ToVector(point);
            }
        }

        private IEnumerator DropBomb(Vector2 position)
        {
            SpriteRenderer bomb = Art.Create("bomb", transform, EffectOrder);
            for (float t = 0f; t < BombTime; t += Time.deltaTime)
            {
                float progress = t / BombTime;
                bomb.transform.localPosition = position + Vector2.up * Mathf.Max(0f, 1.5f * (1f - 2f * progress));
                bomb.color = new Color(1f, 1f, 1f, Mathf.Clamp01(2f - 2f * progress));
                yield return null;
            }
            Destroy(bomb.gameObject);
        }

        private void OnSplashed(Point center, float radius) => StartCoroutine(FadeSplash(center, radius));

        // Shows how far a hit reaches.
        private IEnumerator FadeSplash(Point center, float radius)
        {
            SpriteRenderer circle = Art.Create("circle", transform, RangeOrder);
            circle.transform.localPosition = ToVector(center);
            for (float t = 0f; t < SplashTime; t += Time.deltaTime)
            {
                float progress = t / SplashTime;
                circle.transform.localScale = Vector3.one * (radius * 2f * Mathf.Lerp(0.5f, 1f, progress));
                circle.color = new Color(1f, 0.85f, 0.4f, 0.7f * (1f - progress));
                yield return null;
            }
            Destroy(circle.gameObject);
        }

        // Enemies do not die: they sit dizzy for a moment and fade away.
        private void OnEnemyWeakened(Enemy enemy)
        {
            if (!enemies.TryGetValue(enemy, out EnemyView view))
                return;
            enemies.Remove(enemy);
            Destroy(view.Bar.gameObject);
            Destroy(view.BarBack.gameObject);
            if (view.Mark != null)
                Destroy(view.Mark.gameObject);
            StartCoroutine(FadeWeakened(view));
        }

        private static IEnumerator FadeWeakened(EnemyView view)
        {
            Transform body = view.Body.transform;
            body.localScale = new Vector3(1.05f, 0.8f, 1f) * view.Scale;
            SpriteRenderer stars = Art.Create("dizzy", body, EffectOrder);
            stars.transform.localPosition = new Vector3(0f, 0.5f);
            stars.transform.localScale = Vector3.one * 0.7f;
            for (float t = 0f; t < WeakenedTime; t += Time.deltaTime)
            {
                float alpha = Mathf.Clamp01(2f - 2f * t / WeakenedTime);
                view.Body.color = new Color(0.8f, 0.8f, 0.8f, alpha);
                stars.color = new Color(1f, 1f, 1f, alpha);
                stars.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 14f) * 12f);
                yield return null;
            }
            Destroy(view.Body.gameObject);
        }

        /// <summary>Whatever stands lower on the screen is drawn in front.</summary>
        private static int OrderAt(float y) => UnitOrder + Mathf.RoundToInt((20f - y) * 20f);

        private static Vector2 ToVector(Point point) => new Vector2(point.X, point.Y);
    }
}
