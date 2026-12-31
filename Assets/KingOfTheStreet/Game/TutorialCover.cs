using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Goes with an image that covers the screen: takes every click except the ones inside its holes, which reach what is under it.</summary>
    public sealed class TutorialCover : MonoBehaviour, ICanvasRaycastFilter
    {
        /// <summary>In pixels of the screen. An empty one lets nothing through.</summary>
        public Rect Hole { get; set; }
        public Rect OtherHole { get; set; }

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) =>
            !Hole.Contains(screenPoint) && !OtherHole.Contains(screenPoint);
    }
}
