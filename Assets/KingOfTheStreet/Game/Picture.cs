using System;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>One of the looks of a cat or of an enemy.</summary>
    [Serializable]
    public sealed class Picture
    {
        [Tooltip("Upgrade of the cat, such as 3a, or variant of the enemy, such as fast.")]
        public string id;
        public Sprite sprite;

        /// <summary>The plain picture stands in for a missing one.</summary>
        public static Sprite Find(Picture[] pictures, string id, SpriteRenderer plain)
        {
            Picture picture = Array.Find(pictures, p => p.id == id);
            if (picture != null && picture.sprite != null)
                return picture.sprite;
            Debug.LogError("Missing picture " + id + " in the prefab " + plain.name, plain);
            return plain.sprite;
        }
    }
}
