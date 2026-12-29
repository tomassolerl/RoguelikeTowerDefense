using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>The button that every screen shares.</summary>
    public sealed class TextButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private LocalizedText label;

        public void SetText(string code, params object[] args) => label.Set(code, args);

        public void Set(string code, UnityAction onClick)
        {
            SetText(code);
            button.onClick.AddListener(onClick);
        }
    }
}
