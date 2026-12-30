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
        [Tooltip("Holds the figure and what it counts, which do not show while it has a padlock.")]
        [SerializeField] private GameObject count;
        [SerializeField] private LocalizedText figure;
        [Tooltip("What the figure counts, such as the times that it was placed.")]
        [SerializeField] private LocalizedText caption;
        [Tooltip("What an upgrade does. Empty in the other cards.")]
        [SerializeField] private Text detail;

        [Header("Not discovered yet")]
        [SerializeField] private GameObject padlock;
        [SerializeField] private Sprite lockedCard;
        [Tooltip("The one of every cat. The enemies and the bosses use their own picture, all in one colour.")]
        [SerializeField] private Sprite lockedPicture;
        [Tooltip("Black, so that nothing of the picture shows but its shape. The more see-through, the lighter.")]
        [SerializeField] private Color silhouette = new Color(0f, 0f, 0f, 0.55f);
        [SerializeField] private Color lockedPortrait = Color.white;

        [Header("Behind the enemies")]
        [SerializeField] private Color plainPortrait = Color.white;

        private Sprite openCard;
        private UnityAction press;

        private void Awake() => openCard = background.sprite;

        /// <param name="color">Null for the one of the enemies.</param>
        /// <param name="onClick">Null when it opens nothing.</param>
        public void Show(Sprite sprite, Color? color, string titleText, string captionCode, int times, string detailText = "", UnityAction onClick = null)
        {
            SetLook(false, sprite, Color.white, color ?? plainPortrait, titleText);
            figure.Set("hud.cifra", times);
            caption.Set(captionCode);
            detail.text = detailText;
            // Only its own, because the button also has the one of its sound.
            if (press != null)
                button.onClick.RemoveListener(press);
            press = onClick;
            button.enabled = onClick != null;
            if (onClick != null)
                button.onClick.AddListener(onClick);
        }

        /// <summary>A cat, an enemy or a boss that the player has not discovered.</summary>
        /// <param name="sprite">Only its shape shows. Null for the cats, which share one.</param>
        public void ShowLocked(string titleText, Sprite sprite = null)
        {
            SetLook(true, sprite != null ? sprite : lockedPicture, sprite != null ? silhouette : Color.white, lockedPortrait, titleText);
            detail.text = "";
            button.enabled = false;
        }

        private void SetLook(bool isLocked, Sprite sprite, Color tint, Color color, string titleText)
        {
            background.sprite = isLocked ? lockedCard : openCard;
            portrait.color = color;
            picture.sprite = sprite;
            picture.color = tint;
            title.text = titleText;
            padlock.SetActive(isLocked);
            count.SetActive(!isLocked);
        }
    }
}
