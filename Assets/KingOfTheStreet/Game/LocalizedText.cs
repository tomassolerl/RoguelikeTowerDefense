using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Keeps a label in the current language.</summary>
    [RequireComponent(typeof(Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        private string code;
        private object[] args = new object[0];

        public void Set(string newCode, params object[] newArgs)
        {
            code = newCode;
            args = newArgs;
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
            if (code != null)
                GetComponent<Text>().text = Texts.Get(code, args);
        }
    }
}
