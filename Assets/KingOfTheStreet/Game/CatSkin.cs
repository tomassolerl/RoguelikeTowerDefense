using System;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Another look for a cat: a picture for each one that its prefab has. It is a prefab of Resources/Skins, which loads only when a cat wears it.</summary>
    public sealed class CatSkin : MonoBehaviour
    {
        [SerializeField] private Sprite plain;
        [Tooltip("One for each upgrade of the cat.")]
        [SerializeField] private Picture[] upgrades;
        [Tooltip("The closed eyes, as in the prefab of the cat.")]
        [SerializeField] private Picture[] lids;
        [Tooltip("The eyes that look up to one side, as in the prefab of the cat.")]
        [SerializeField] private Picture[] gazes;

        public Sprite Plain => plain;
        public Picture[] Lids => lids;
        public Picture[] Gazes => gazes;

        /// <summary>The plain one stands in for a missing one.</summary>
        public Sprite PictureOf(string upgrade)
        {
            Picture picture = Array.Find(upgrades, p => p.id == upgrade);
            return picture != null && picture.sprite != null ? picture.sprite : plain;
        }
    }
}
