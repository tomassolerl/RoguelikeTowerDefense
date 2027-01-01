using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Says which version of the game this is: the one of the Player settings, so nobody has to write it twice.</summary>
    [RequireComponent(typeof(LocalizedText))]
    public sealed class VersionLabel : MonoBehaviour
    {
        private void Awake() => GetComponent<LocalizedText>().Set("menu.version", Application.version);
    }
}
