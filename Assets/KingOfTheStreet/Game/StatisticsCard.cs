using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>How many times something has happened with a cat, an upgrade or an enemy.</summary>
    public sealed class StatisticsCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [Tooltip("Behind the picture. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private Text title;
        [Tooltip("Holds the figure and what it counts, which do not show for the cats that the player lacks.")]
        [SerializeField] private GameObject count;
        [SerializeField] private LocalizedText figure;
        [Tooltip("What the figure counts, such as the times that it was placed.")]
        [SerializeField] private LocalizedText caption;
        [Tooltip("What an upgrade does. Empty in the other cards.")]
        [SerializeField] private Text detail;

        [Header("Not unlocked yet")]
        [SerializeField] private GameObject padlock;
        [SerializeField] private Sprite lockedCard;
        [SerializeField] private Sprite lockedPicture;
        [SerializeField] private Color lockedPortrait = Color.white;

        [Header("Behind the enemies")]
        [SerializeField] private Color plainPortrait = Color.white;

        private Sprite openCard;

        private void Awake() => openCard = background.sprite;

        /// <param name="color">Null for the one of the enemies.</param>
        /// <param name="onClick">Null when it opens nothing.</param>
        public void Show(Sprite sprite, Color? color, string titleText, string captionCode, int times, string detailText = "", UnityAction onClick = null)
        {
            SetLook(false, sprite, color ?? plainPortrait, titleText);
            figure.Set("hud.cifra", times);
            caption.Set(captionCode);
            detail.text = detailText;
            button.onClick.RemoveAllListeners();
            button.enabled = onClick != null;
            if (onClick != null)
                button.onClick.AddListener(onClick);
        }

        /// <summary>A cat that the player has not found.</summary>
        public void ShowLocked(string titleText)
        {
            SetLook(true, lockedPicture, lockedPortrait, titleText);
            detail.text = "";
            button.enabled = false;
        }

        private void SetLook(bool isLocked, Sprite sprite, Color color, string titleText)
        {
            background.sprite = isLocked ? lockedCard : openCard;
            portrait.color = color;
            picture.sprite = sprite;
            title.text = titleText;
            padlock.SetActive(isLocked);
            count.SetActive(!isLocked);
        }
    }
}
