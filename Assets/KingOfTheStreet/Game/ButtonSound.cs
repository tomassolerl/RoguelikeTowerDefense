using System;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Goes on every button, so that pressing it is heard. The ones that do something with an effect of its own only sound with that one.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class ButtonSound : MonoBehaviour
    {
        /// <summary>The player has pressed any of them.</summary>
        public static event Action Pressed;

        // Static state survives between plays when the editor does not reload the domain.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Pressed = null;

        private void Awake() => GetComponent<Button>().onClick.AddListener(() => Pressed?.Invoke());
    }
}
