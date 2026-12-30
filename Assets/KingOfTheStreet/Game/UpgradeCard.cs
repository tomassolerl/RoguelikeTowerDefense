using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>What the lower part of an upgrade card shows.</summary>
    public enum UpgradeLook
    {
        /// <summary>A button that unlocks it or buys it.</summary>
        Action,
        /// <summary>The player already has it.</summary>
        Done,
        /// <summary>How much of its experience the player has.</summary>
        Saving,
        /// <summary>A text, such as its price.</summary>
        Plain,
        /// <summary>A text over a dull card: something else comes first, or it is out of reach.</summary>
        Locked
    }

    /// <summary>What the figure on an upgrade card stands for. It chooses the icon beside it.</summary>
    public enum UpgradeCost
    {
        None,
        /// <summary>Unlocking it, for every run.</summary>
        Experience,
        /// <summary>Buying it, for a troop of this run.</summary>
        Money
    }

    /// <summary>An upgrade of the tree. Its button unlocks it with experience or, during a run, buys it.</summary>
    public sealed class UpgradeCard : MonoBehaviour
    {
        [Tooltip("Tier and branch, such as 1 or 3a.")]
        [SerializeField] private string id;
        [SerializeField] private Image background;
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText title;
        [SerializeField] private Text detail;
        [Tooltip("The frame that shows while it waits for the second click that unlocks it.")]
        [SerializeField] private GameObject confirming;

        [Header("Lower part")]
        [SerializeField] private Button button;
        [SerializeField] private Text buttonLabel;
        [Tooltip("Beside the text of the button: experience or money.")]
        [SerializeField] private Image buttonCost;
        [Tooltip("Holds the check, the icon of the cost and the state.")]
        [SerializeField] private GameObject stateRow;
        [SerializeField] private GameObject check;
        [SerializeField] private Image stateCost;
        [SerializeField] private Text state;
        [Tooltip("Holds the bar and its text.")]
        [SerializeField] private GameObject saving;
        [Tooltip("What fills the bar. Its right anchor moves.")]
        [SerializeField] private RectTransform savingFill;
        [SerializeField] private Text savingText;

        [Header("Icons of the cost")]
        [SerializeField] private Sprite experienceIcon;
        [SerializeField] private Sprite moneyIcon;

        [Header("Within reach, and locked")]
        [SerializeField] private Sprite normalCard;
        [SerializeField] private Sprite lockedCard;
        [SerializeField] private Color lockedPortrait = Color.white;
        [SerializeField] private Color lockedPicture = Color.white;
        [SerializeField] private Color doneText = Color.black;
        [SerializeField] private Color otherText = Color.black;

        public string Id => id;
        public Button Button => button;

        /// <param name="color">The one of the cat.</param>
        /// <param name="saved">With <see cref="UpgradeLook.Saving"/>, how much of the experience there is, from 0 to 1.</param>
        public void Show(Sprite sprite, Color color, string detailText, UpgradeLook look, string text, UpgradeCost cost, float saved, bool isConfirming)
        {
            bool isLocked = look == UpgradeLook.Locked;
            background.sprite = isLocked ? lockedCard : normalCard;
            portrait.color = isLocked ? lockedPortrait : color;
            picture.sprite = sprite;
            picture.color = isLocked ? lockedPicture : Color.white;
            title.Set("mejora.nombre", id.ToUpperInvariant());
            detail.text = detailText;
            confirming.SetActive(isConfirming);

            button.gameObject.SetActive(look == UpgradeLook.Action);
            saving.SetActive(look == UpgradeLook.Saving);
            stateRow.SetActive(look != UpgradeLook.Action && look != UpgradeLook.Saving);
            buttonLabel.text = savingText.text = state.text = text;
            buttonCost.gameObject.SetActive(look == UpgradeLook.Action);
            stateCost.gameObject.SetActive(look == UpgradeLook.Plain && cost != UpgradeCost.None);
            buttonCost.sprite = stateCost.sprite = cost == UpgradeCost.Experience ? experienceIcon : moneyIcon;
            check.SetActive(look == UpgradeLook.Done);
            state.color = look == UpgradeLook.Done ? doneText : otherText;
            savingFill.anchorMax = new Vector2(Mathf.Clamp01(saved), 1f);
        }
    }
}
