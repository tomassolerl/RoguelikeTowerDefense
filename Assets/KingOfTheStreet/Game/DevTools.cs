#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Shortcuts to test the game. They exist in the editor and in development builds, never in the final game.</summary>
    public sealed class DevTools
    {
        public const int Money = 10000;

        private static readonly int[] Experience = { 1000, 500000 };
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);
        private static readonly Vector2 Size = new Vector2(260f, 36f);

        private readonly GameObject root;

        public DevTools(Transform canvas, int lastWave, Action skipToLastWave, Action skipPhase, Action addMoney, Action unlockUpgrades)
        {
            RectTransform area = UiFactory.Fill("Development", canvas);
            root = area.gameObject;
            Add(area, 3, "desarrollo.mejoras", unlockUpgrades);
            Add(area, 2, "desarrollo.ultima_oleada", skipToLastWave, lastWave);
            Add(area, 1, "desarrollo.saltar_fase", skipPhase);
            Add(area, 0, "desarrollo.dinero", addMoney, Money);
        }

        public bool Visible
        {
            set => root.SetActive(value);
        }

        /// <summary>For the type of troop that the upgrades screen shows, on both sides of its lower button.</summary>
        public static void AddExperienceButtons(Transform panel, Action reset, Action<int> add)
        {
            var top = new Vector2(0.5f, 1f);
            var size = new Vector2(320f, 60f);
            UiFactory.TextButton(UiFactory.Box("Reset", panel, top, new Vector2(-390f, -908f), size),
                "desarrollo.reiniciar_experiencia", () => reset());
            for (int i = 0; i < Experience.Length; i++)
            {
                int points = Experience[i];
                UiFactory.TextButton(UiFactory.Box("Add " + points, panel, top, new Vector2(390f + i * (size.x + 15f), -908f), size),
                    "desarrollo.experiencia", () => add(points), points);
            }
        }

        // In a column to the right of the shop, over its panel.
        private static void Add(Transform parent, int fromBottom, string code, Action action, params object[] args)
        {
            RectTransform box = UiFactory.Box(code, parent, BottomRight,
                new Vector2(-20f, 5f + fromBottom * (Size.y + 2f)), Size);
            UiFactory.TextButton(box, code, () => action(), args);
        }
    }
}
#endif
