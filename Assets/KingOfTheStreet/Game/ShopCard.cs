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

        [Tooltip("Holds the price, which only shows for the cats that the player has.")]
        [SerializeField] private GameObject price;

        [Header("Locked")]
        [SerializeField] private GameObject padlock;
        [SerializeField] private Sprite lockedPicture;
        [SerializeField] private Color lockedPortrait = Color.white;

        [Header("While it can be bought, and while it cannot")]
        [SerializeField] private Color available = Color.white;
        [SerializeField] private Color unavailable = Color.white;
        [SerializeField] private Color unavailablePortrait = Color.white;
        [SerializeField] private Color unavailablePicture = Color.white;

        private TroopData troop;
        private Sprite openPicture;
        private Color portraitColor;
        private bool isLocked;

        public TroopData Troop => troop;

        public void Init(TroopData newTroop, Sprite sprite, Color color, Action<TroopData> pick)
        {
            troop = newTroop;
            name = troop.id;
            openPicture = sprite;
            portraitColor = color;
            cost.Set("hud.cifra", troop.cost);
            onlyOnWater.SetActive(troop.onWater);
            pressArea.Pressed += () => pick(troop);
        }

        /// <summary>A cat that the game does not have yet.</summary>
        public void InitToCome()
        {
            name = "Cat to come";
            SetLocked(true, "mejora.proximamente");
        }

        /// <summary>Whether it hides which cat it is. Buying it is up to the rules.</summary>
        public void SetLocked(bool locked) => SetLocked(locked, locked ? "coleccion.bloqueado" : troop.nameKey);

        /// <summary>The player has just found the cat. The animation of the padlock will go here; until then, it goes away at once.</summary>
        public void BreakPadlock() => SetLocked(false);

        private void SetLocked(bool locked, string titleCode)
        {
            isLocked = locked;
            padlock.SetActive(locked);
            price.SetActive(!locked);
            title.Set(titleCode);
            selection.SetActive(false);
            if (!locked)
            {
                picture.sprite = openPicture;
                return;
            }
            background.color = unavailable;
            portrait.color = lockedPortrait;
            picture.sprite = lockedPicture;
            picture.color = Color.white;
        }

        /// <param name="dragged">The troop that the player is placing, or null.</param>
        public void Refresh(GameSession session, TroopData dragged)
        {
            if (isLocked)
                return;
            bool canBuy = session.CanBuy(troop);
            background.color = canBuy ? available : unavailable;
            portrait.color = canBuy ? portraitColor : unavailablePortrait;
            picture.color = canBuy ? Color.white : unavailablePicture;
            selection.SetActive(dragged == troop);
        }
    }
}
