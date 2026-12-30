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

        public void Init(TroopData newType, Sprite sprite, Color color, UnityAction onClick)
        {
            type = newType;
            name = type.id;
            portrait.color = color;
            picture.sprite = sprite;
            title.Set(type.nameKey);
            button.onClick.AddListener(onClick);
        }

        /// <summary>A cat that the player does not have. It says nothing about it.</summary>
        public void InitLocked()
        {
            name = "Locked cat";
            background.sprite = lockedCard;
            portrait.color = lockedPortrait;
            picture.sprite = lockedPicture;
            padlock.SetActive(true);
            details.SetActive(false);
            title.Set("coleccion.bloqueado");
            button.interactable = false;
        }

        public void Refresh(Progress progress)
        {
            if (type == null)
                return;
            int unlocked = 0;
            foreach (UpgradeData upgrade in type.upgrades)
                if (progress.IsUnlocked(type, upgrade))
                    unlocked++;
            experience.Set("tropa.experiencia", progress.ExperienceOf(type.id));
            upgrades.Set("coleccion.mejoras", unlocked, type.upgrades.Length);
        }
    }
}
