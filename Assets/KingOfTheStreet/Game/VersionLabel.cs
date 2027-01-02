using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Says which version of the game this is: the one of the Player settings, so nobody has to write it twice.</summary>
    [RequireComponent(typeof(LocalizedText))]
    public sealed class VersionLabel : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<LocalizedText>().Set(Cloud.TestServer == null ? "menu.version" : "menu.version_pruebas", Application.version);
            // The yellow of all that is only for testing.
            if (Cloud.TestServer != null)
                GetComponent<Text>().color = new Color(1, 1, 0);
        }
    }
}
