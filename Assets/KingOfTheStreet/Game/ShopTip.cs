using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Says what a cat of the shop does, over its card, while the pointer is on it.</summary>
    public sealed class ShopTip : MonoBehaviour
    {
        [SerializeField] private LocalizedText title;
        [SerializeField] private LocalizedText detail;

        /// <param name="card">The tip goes over it, without leaving the screen.</param>
        public void Show(TroopData troop, RectTransform card)
        {
            title.Set(troop.nameKey);
            detail.Set(troop.detailKey);
            var place = (RectTransform)transform;
            Rect screen = ((RectTransform)place.parent).rect;
            float half = place.rect.width * place.localScale.x / 2f;
            float x = place.parent.InverseTransformPoint(card.TransformPoint(card.rect.center)).x;
            place.anchoredPosition = new Vector2(Mathf.Clamp(x, screen.xMin + half, screen.xMax - half) - screen.center.x, place.anchoredPosition.y);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
