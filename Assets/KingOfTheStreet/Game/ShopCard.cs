using System;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A troop that the shop sells.</summary>
    public sealed class ShopCard : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private PressArea pressArea;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText title;
        [SerializeField] private LocalizedText cost;
        [SerializeField] private GameObject onlyOnWater;
        [Tooltip("How visible it is while it cannot be bought.")]
        [SerializeField, Range(0f, 1f)] private float unavailable = 0.4f;

        private TroopData troop;

        public void Init(TroopData newTroop, Sprite sprite, Action<TroopData> pick)
        {
            troop = newTroop;
            name = troop.id;
            picture.sprite = sprite;
            title.Set(troop.nameKey);
            cost.Set("hud.dinero", troop.cost);
            onlyOnWater.SetActive(troop.onWater);
            pressArea.Pressed += () => pick(troop);
        }

        public void Refresh(GameSession session) => group.alpha = session.CanBuy(troop) ? 1f : unavailable;
    }
}
