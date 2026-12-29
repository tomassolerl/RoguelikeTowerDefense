using System.Collections.Generic;
using System.Linq;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Loads the pictures in Resources/Sprites. Each one measures one cell.</summary>
    public static class Art
    {
        private const float PanelBorder = 80f;

        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        private static Material material;

        /// <summary>A troop has a picture for each upgrade: that of the last one it took.</summary>
        public static string PictureOf(Troop troop) =>
            troop.Level == 0 ? troop.Type.id : PictureOf(troop.Type, troop.Upgrades[troop.Level - 1]);

        public static string PictureOf(TroopData type, UpgradeData upgrade) => type.id + "_" + upgrade.Id;

        public static string PictureOf(EnemyData enemy, VariantData variant) =>
            variant == null ? enemy.id : enemy.id + "_" + variant.id;

        /// <summary>The ones worth loading before the game starts. The others load when they are first needed.</summary>
        public static List<string> PicturesOf(GameData data) => data.troops
            .SelectMany(t => t.upgrades.Select(u => PictureOf(t, u)).Prepend(t.id))
            .Concat(data.enemies.Select(e => e.id))
            .Concat(data.phases.SelectMany(p => new[] { "floor_" + p.id, "road_" + p.id }))
            .ToList();

        /// <summary>Unity keeps what it loads this way, so <see cref="Get"/> finds it at once later.</summary>
        public static ResourceRequest LoadAsync(string name)
        {
            ResourceRequest request = Resources.LoadAsync<Texture2D>("Sprites/" + name);
            request.completed += _ => Get(name);
            return request;
        }

        public static Sprite Get(string name)
        {
            if (Sprites.TryGetValue(name, out Sprite sprite) && sprite != null)
                return sprite;

            var texture = Resources.Load<Texture2D>("Sprites/" + name);
            if (texture == null)
            {
                Debug.LogError("Missing picture: Sprites/" + name);
                texture = Texture2D.whiteTexture;
            }
            Vector4 border = name == "panel" ? Vector4.one * PanelBorder : Vector4.zero;
            sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), texture.width, 0, SpriteMeshType.FullRect, border);
            Sprites[name] = sprite;
            return sprite;
        }

        public static SpriteRenderer Create(string name, Transform parent, int order)
        {
            var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(parent, false);
            // The default material of a 2D URP project needs lights, and the game has none.
            if (material == null)
                material = new Material(Shader.Find("Sprites/Default"));
            renderer.sharedMaterial = material;
            renderer.sprite = Get(name);
            renderer.sortingOrder = order;
            return renderer;
        }
    }
}
