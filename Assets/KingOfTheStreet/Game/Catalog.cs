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
        private sealed class Ground
        {
            public string phase;
            public Sprite floor;
            public Sprite road;
        }

        [SerializeField] private TroopView[] cats;
        [SerializeField] private EnemyView[] enemies;
        [SerializeField] private Piece[] props;
        [SerializeField] private Piece[] projectiles;
        [SerializeField] private Ground[] grounds;

        public TroopView CatOf(string id) => Find(cats, c => c.Id == id, id);

        public EnemyView EnemyOf(string id) => Find(enemies, e => e.Id == id, id);

        public SpriteRenderer PropOf(string id) => Find(props, p => p.id == id, id).prefab;

        public SpriteRenderer ProjectileOf(string id) => Find(projectiles, p => p.id == id, id).prefab;

        public Sprite FloorOf(PhaseData phase) => Find(grounds, g => g.phase == phase.id, phase.id).floor;

        public Sprite RoadOf(PhaseData phase) => Find(grounds, g => g.phase == phase.id, phase.id).road;

        private static T Find<T>(T[] list, Predicate<T> match, string id) where T : class =>
            Array.Find(list, match) ?? throw new ArgumentException("Missing in the Catalog of the scene: " + id);
    }
}
