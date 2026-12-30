using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Shortcuts to test the game. They show in the editor and in development builds, never in the final game.</summary>
    public sealed class DevTools : MonoBehaviour
    {
        public const int Money = 10000;

        [SerializeField] private TextButton lastWaveButton;
        [Tooltip("Chooses the boss that comes.")]
        [SerializeField] private TextButton bossButton;
        [SerializeField] private TextButton moneyButton;
        [SerializeField] private TextButton repeatMapButton;
        [Tooltip("Map that the repeat button builds. It can be changed while playing. With 0, it repeats the current one.")]
        [SerializeField] private int mapToRepeat;
        [Tooltip("Tells how hard the map is, and why.")]
        [SerializeField] private LocalizedText mapDetails;

        private int shownMap = -1;
        private int shownWave = -1;
        private PhaseMap measuredMap;

        private bool isInRun;
        private bool isHidden;

        /// <summary>Whether there is a run to test.</summary>
        public bool Visible
        {
            set
            {
                isInRun = value;
                Show();
            }
        }

        /// <summary>Whether the player has hidden them, to see the game as it will be.</summary>
        public bool Hidden
        {
            get => isHidden;
            set
            {
                isHidden = value;
                Show();
            }
        }

        private void Show() => gameObject.SetActive(isInRun && !isHidden && Debug.isDebugBuild);

        public void Init()
        {
            moneyButton.SetText("desarrollo.dinero", Money);
            ShowBoss(null);
        }

        /// <param name="boss">Null for the one of the seed.</param>
        public void ShowBoss(EnemyData boss) =>
            bossButton.SetText("desarrollo.jefe", Texts.Get(boss == null ? "desarrollo.jefe_azar" : boss.nameKey));

        /// <summary>The map that the repeat button builds.</summary>
        public int MapToRepeat(GameSession session) => mapToRepeat > 0 ? mapToRepeat : session.MapSeed;

        public void Refresh(GameSession session)
        {
            PhaseMap current = session.Map;
            if (current != measuredMap)
            {
                measuredMap = current;
                mapDetails.Set("desarrollo.mapa", Mathf.RoundToInt(current.Difficulty), session.Phase.minDifficulty,
                    session.Phase.maxDifficulty, current.Route.Length, Mathf.RoundToInt(current.Hidden * 100f),
                    Mathf.RoundToInt(current.Fold * 100f));
            }
            int wave = session.NextBossWave;
            if (wave != shownWave)
            {
                shownWave = wave;
                lastWaveButton.SetText("desarrollo.ultima_oleada", wave + 1);
            }
            int map = MapToRepeat(session);
            if (map == shownMap)
                return;
            shownMap = map;
            repeatMapButton.SetText("desarrollo.repetir_mapa", map);
        }
    }
}
