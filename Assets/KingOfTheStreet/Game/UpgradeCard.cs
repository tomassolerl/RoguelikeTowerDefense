using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>An upgrade of the tree. A click unlocks it with experience or, during a run, buys it.</summary>
    public sealed class UpgradeCard : MonoBehaviour
    {
        [Tooltip("Tier and branch, such as 1 or 3a.")]
        [SerializeField] private string id;
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText title;
        [SerializeField] private Text detail;
        [SerializeField] private Text state;

        [Header("Background")]
        [SerializeField] private Color available = Color.white;
        [Tooltip("While it waits for the second click that unlocks it.")]
        [SerializeField] private Color confirming = Color.white;
        [SerializeField] private Color bought = Color.white;
        [SerializeField] private Color reachable = Color.white;
        [SerializeField] private Color unreachable = Color.white;

        [Header("Text of the state")]
        [SerializeField] private Color availableText = Color.black;
        [SerializeField] private Color otherText = Color.black;

        public string Id => id;
        public Button Button => button;

        public void Show(Sprite sprite, string detailText, string stateText, UpgradeState newState,
            bool canUnlock, bool isConfirming)
        {
            picture.sprite = sprite;
            title.Set("mejora.nombre", id.ToUpperInvariant());
            detail.text = detailText;
            state.text = stateText;
            bool canClick = newState == UpgradeState.Available || canUnlock;
            state.color = canClick ? availableText : otherText;
            button.enabled = canClick;
            background.color = isConfirming ? confirming : canUnlock && newState != UpgradeState.Bought ? reachable : ColorOf(newState);
        }

        private Color ColorOf(UpgradeState newState)
        {
            switch (newState)
            {
                case UpgradeState.Available: return available;
                case UpgradeState.Bought: return bought;
                case UpgradeState.Closed:
                case UpgradeState.Locked: return unreachable;
                default: return reachable;
            }
        }
    }
}
