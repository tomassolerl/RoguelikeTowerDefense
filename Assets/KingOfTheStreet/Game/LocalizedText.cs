using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Keeps a label in the current language.</summary>
    [RequireComponent(typeof(Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [Tooltip("Code of the text in Resources/Texts. What the label says in the editor is only a sample. Empty if a script writes it.")]
        [SerializeField] private string code;

        private object[] args = new object[0];

        /// <param name="newCode">Null leaves the label empty.</param>
        public void Set(string newCode, params object[] newArgs)
        {
            code = newCode;
            args = newArgs;
            if (string.IsNullOrEmpty(code))
                GetComponent<Text>().text = "";
            Refresh();
        }

        private void OnEnable()
        {
            Texts.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => Texts.Changed -= Refresh;

        private void Refresh()
        {
            if (!string.IsNullOrEmpty(code))
                GetComponent<Text>().text = Texts.Get(code, args);
        }
    }
}
