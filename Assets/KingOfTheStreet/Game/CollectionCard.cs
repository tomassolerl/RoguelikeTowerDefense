using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A cat of the collection, or the place of one that the player does not have yet.</summary>
    public sealed class CollectionCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText title;
        [Tooltip("Holds the experience and the upgrades, which only show for the cats that the player has.")]
        [SerializeField] private GameObject details;
        [SerializeField] private LocalizedText experience;
        [SerializeField] private LocalizedText upgrades;

        [Header("Not unlocked yet")]
        [SerializeField] private GameObject padlock;
        [SerializeField] private Sprite lockedCard;
        [SerializeField] private Sprite lockedPicture;
        [SerializeField] private Color lockedPortrait = Color.white;

        private TroopData type;
        private Sprite openCard;
        private Sprite openPicture;
        private Color openPortrait;

        public void Init(TroopData newType, Sprite sprite, Color color, UnityAction onClick)
        {
            type = newType;
            name = type.id;
            openCard = background.sprite;
            openPicture = sprite;
            openPortrait = color;
            button.onClick.AddListener(onClick);
        }

        /// <summary>A cat that the game does not have yet.</summary>
        public void InitToCome()
        {
            name = "Cat to come";
            SetLocked(true, "mejora.proximamente");
        }

        // It says nothing about a locked cat.
        private void SetLocked(bool isLocked, string titleCode)
        {
            background.sprite = isLocked ? lockedCard : openCard;
            portrait.color = isLocked ? lockedPortrait : openPortrait;
            picture.sprite = isLocked ? lockedPicture : openPicture;
            padlock.SetActive(isLocked);
            details.SetActive(!isLocked);
            title.Set(titleCode);
            button.interactable = !isLocked;
        }

        public void Refresh(Progress progress)
        {
            if (type == null)
                return;
            bool isLocked = !progress.Has(type);
            SetLocked(isLocked, isLocked ? "coleccion.bloqueado" : type.nameKey);
            int unlocked = 0;
            foreach (UpgradeData upgrade in type.upgrades)
                if (progress.IsUnlocked(type, upgrade))
                    unlocked++;
            experience.Set("tropa.experiencia", progress.ExperienceOf(type.id));
            upgrades.Set("coleccion.mejoras", unlocked, type.upgrades.Length);
        }
    }
}
