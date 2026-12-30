using System;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A troop that the shop sells.</summary>
    public sealed class ShopCard : MonoBehaviour
    {
        [SerializeField] private PressArea pressArea;
        [SerializeField] private Image background;
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [Tooltip("The frame that shows while the player places this cat.")]
        [SerializeField] private GameObject selection;
        [SerializeField] private LocalizedText title;
        [SerializeField] private LocalizedText cost;
        [SerializeField] private GameObject onlyOnWater;

        [Header("While it can be bought, and while it cannot")]
        [SerializeField] private Color available = Color.white;
        [SerializeField] private Color unavailable = Color.white;
        [SerializeField] private Color unavailablePortrait = Color.white;
        [SerializeField] private Color unavailablePicture = Color.white;

        private TroopData troop;
        private Color portraitColor;

        public void Init(TroopData newTroop, Sprite sprite, Color color, Action<TroopData> pick)
        {
            troop = newTroop;
            name = troop.id;
            picture.sprite = sprite;
            portraitColor = color;
            title.Set(troop.nameKey);
            cost.Set("hud.cifra", troop.cost);
            onlyOnWater.SetActive(troop.onWater);
            pressArea.Pressed += () => pick(troop);
        }

        /// <param name="dragged">The troop that the player is placing, or null.</param>
        public void Refresh(GameSession session, TroopData dragged)
        {
            bool canBuy = session.CanBuy(troop);
            background.color = canBuy ? available : unavailable;
            portrait.color = canBuy ? portraitColor : unavailablePortrait;
            picture.color = canBuy ? Color.white : unavailablePicture;
            selection.SetActive(dragged == troop);
        }
    }
}
