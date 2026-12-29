using System.Collections.Generic;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Loads the pictures in Resources/Sprites. Each one measures one cell.</summary>
    public static class Art
    {
        private const float PanelBorder = 80f;

        private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();
        private static Material material;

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
