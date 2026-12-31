using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Changes the font of a label in the languages that need another one. Every label has this component.</summary>
    [RequireComponent(typeof(Text))]
    public sealed class LanguageFont : MonoBehaviour
    {
        [Tooltip("On for Lilita One, off for Nunito.")]
        [SerializeField] private bool isTitle;

        private Text label;
        private Font original;

        private void Awake()
        {
            label = GetComponent<Text>();
            original = label.font;
        }

        private void OnEnable()
        {
            Texts.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => Texts.Changed -= Refresh;

        private void Refresh()
        {
            Font font = Texts.FontFor(isTitle);
            label.font = font == null ? original : font;
        }
    }
}
