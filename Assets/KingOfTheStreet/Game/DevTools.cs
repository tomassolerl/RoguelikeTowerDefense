using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Shortcuts to test the game. They show in the editor and in development builds, never in the final game.</summary>
    public sealed class DevTools : MonoBehaviour
    {
        public const int Money = 10000;

        [SerializeField] private TextButton lastWaveButton;
        [SerializeField] private TextButton moneyButton;
        [SerializeField] private TextButton repeatMapButton;
        [Tooltip("Map that the repeat button builds. It can be changed while playing. With 0, it repeats the current one.")]
        [SerializeField] private int mapToRepeat;

        private int shownMap = -1;

        public bool Visible
        {
            set => gameObject.SetActive(value && Debug.isDebugBuild);
        }

        public void Init(int lastWave)
        {
            lastWaveButton.SetText("desarrollo.ultima_oleada", lastWave);
            moneyButton.SetText("desarrollo.dinero", Money);
        }

        /// <summary>The map that the repeat button builds.</summary>
        public int MapToRepeat(GameSession session) => mapToRepeat > 0 ? mapToRepeat : session.MapSeed;

        public void Refresh(GameSession session)
        {
            int map = MapToRepeat(session);
            if (map == shownMap)
                return;
            shownMap = map;
            repeatMapButton.SetText("desarrollo.repetir_mapa", map);
        }
    }
}
