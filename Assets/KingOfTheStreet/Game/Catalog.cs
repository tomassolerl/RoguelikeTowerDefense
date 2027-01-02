using System;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>What the game draws for each id of the balance file.</summary>
    public sealed class Catalog : MonoBehaviour
    {
        [Serializable]
        private sealed class Piece
        {
            public string id;
            public SpriteRenderer prefab;
        }

        [Serializable]
        private sealed class NamedSprite
        {
            public string id;
            public Sprite sprite;
        }

        [Serializable]
        private sealed class CardColor
        {
            public string id;
            public Color color = Color.white;
        }

        [Serializable]
        private sealed class Ground
        {
            public string phase;
            [Tooltip("It repeats over the whole screen.")]
            public Sprite floor;
            [Tooltip("The strip along the top of the grid. It repeats sideways.")]
            public Sprite top;
            [Tooltip("Covers the screen, below the units. Empty for none.")]
            public Sprite screenLight;
            [Header("Road, by the sides through which it goes on")]
            public Sprite horizontal;
            public Sprite vertical;
            public Sprite northEast;
            public Sprite northWest;
            public Sprite southEast;
            public Sprite southWest;
        }

        [SerializeField] private TroopView[] cats;
        [Tooltip("What goes behind each cat in the shop, its panel and the upgrades, and behind each boss in its notice.")]
        [SerializeField] private CardColor[] cardColors;
        [Tooltip("The icon of each active ability of balance.json.")]
        [SerializeField] private NamedSprite[] abilityIcons;
        [Tooltip("Places for cats in the shop and in the collection. The ones that balance.json does not fill say that a cat is coming.")]
        [SerializeField, Min(0)] private int catPlaces = 10;
        [SerializeField] private EnemyView[] enemies;
        [SerializeField] private Piece[] props;
        [SerializeField] private Piece[] projectiles;
        [SerializeField] private Ground[] grounds;
        [Tooltip("The sprites that scenery.json names, and the bridges.")]
        [SerializeField] private NamedSprite[] drawings;

        /// <summary>How many cats the game announces but does not have yet.</summary>
        public int CatsToCome(GameData data) => Mathf.Max(0, catPlaces - data.troops.Length);

        public TroopView CatOf(string id) => Find(cats, c => c.Id == id, id);

        /// <summary>From now on every picture of a cat is the one of what it wears. Whoever keeps one has to ask for it again.</summary>
        public void Wear(Progress progress, GameData data)
        {
            foreach (TroopData troop in data.troops)
            {
                SkinData skin = progress.SkinOf(troop.id, data);
                CatOf(troop.id).Skin = skin == null ? null : SkinOf(skin);
            }
        }

        public CatSkin SkinOf(SkinData skin) => Resources.Load<CatSkin>("Skins/" + skin.id);

        public Color CardColorOf(string id) => Find(cardColors, c => c.id == id, id).color;

        public Sprite AbilityIconOf(string id) => Find(abilityIcons, a => a.id == id, id).sprite;

        public EnemyView EnemyOf(string id) => Find(enemies, e => e.Id == id, id);

        public SpriteRenderer PropOf(string id) => Find(props, p => p.id == id, id).prefab;

        public SpriteRenderer ProjectileOf(string id) => Find(projectiles, p => p.id == id, id).prefab;

        public Sprite GroundOf(PhaseData phase) => Of(phase).floor;

        public Sprite TopOf(PhaseData phase) => Of(phase).top;

        /// <summary>Null for none.</summary>
        public Sprite ScreenLightOf(PhaseData phase) => Of(phase).screenLight;

        public Sprite RoadOf(PhaseData phase, RoadShape shape)
        {
            Ground ground = Of(phase);
            switch (shape)
            {
                case RoadShape.Horizontal: return ground.horizontal;
                case RoadShape.Vertical: return ground.vertical;
                case RoadShape.NorthEast: return ground.northEast;
                case RoadShape.NorthWest: return ground.northWest;
                case RoadShape.SouthEast: return ground.southEast;
                default: return ground.southWest;
            }
        }

        public Sprite DrawingOf(string id) => Find(drawings, d => d.id == id, id).sprite;

        private Ground Of(PhaseData phase) => Find(grounds, g => g.phase == phase.id, phase.id);

        private static T Find<T>(T[] list, Predicate<T> match, string id) where T : class =>
            Array.Find(list, match) ?? throw new ArgumentException("Missing in the Catalog of the scene: " + id);
    }
}
