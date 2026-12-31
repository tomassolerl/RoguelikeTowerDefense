using System;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Makes some pieces of the interface bigger while the player touches the screen. With a mouse they stay as the scene has them.</summary>
    public sealed class TouchLayout : MonoBehaviour
    {
        [Tooltip("Each one hangs from an edge of the screen, and grows from it.")]
        [SerializeField] private RectTransform[] pieces;
        [Tooltip("These also grow, but stay in their place.")]
        [SerializeField] private RectTransform[] still;
        [SerializeField, Min(1f)] private float growth = 1.2f;

        private Vector2[] places;

        /// <summary>How many times bigger they are now.</summary>
        public float Growth => TouchMode.IsOn ? growth : 1f;

        private void Awake() => places = Array.ConvertAll(pieces, p => p.anchoredPosition);

        private void OnEnable()
        {
            TouchMode.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => TouchMode.Changed -= Refresh;

        private void Refresh()
        {
            Vector3 size = Vector3.one * Growth;
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i].localScale = size;
                pieces[i].anchoredPosition = places[i] * Growth;
            }
            foreach (RectTransform piece in still)
                piece.localScale = size;
        }
    }
}
