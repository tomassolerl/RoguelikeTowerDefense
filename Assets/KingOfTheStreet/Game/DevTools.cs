using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Shortcuts to test the game. They show in the editor and in development builds, never in the final game.</summary>
    public sealed class DevTools : MonoBehaviour
    {
        public const int Money = 10000;

        [SerializeField] private TextButton lastWaveButton;
        [SerializeField] private TextButton moneyButton;

        public bool Visible
        {
            set => gameObject.SetActive(value && Debug.isDebugBuild);
        }

        public void Init(int lastWave)
        {
            lastWaveButton.SetText("desarrollo.ultima_oleada", lastWave);
            moneyButton.SetText("desarrollo.dinero", Money);
        }
    }
}
