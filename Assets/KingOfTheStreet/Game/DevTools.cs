#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Shortcuts to test the game. They exist in the editor and in development builds, never in the final game.</summary>
    public sealed class DevTools
    {
        public const int Money = 10000;

        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);
        private static readonly Vector2 Size = new Vector2(270f, 70f);

        private readonly GameObject root;

        public DevTools(Transform canvas, int lastWave, Action skipToLastWave, Action skipPhase, Action addMoney)
        {
            RectTransform area = UiFactory.Fill("Development", canvas);
            root = area.gameObject;
            Add(area, 2, "desarrollo.ultima_oleada", skipToLastWave, lastWave);
            Add(area, 1, "desarrollo.saltar_fase", skipPhase);
            Add(area, 0, "desarrollo.dinero", addMoney, Money);
        }

        public bool Visible
        {
            set => root.SetActive(value);
        }

        // To the right of the shop, over its panel.
        private static void Add(Transform parent, int fromRight, string code, Action action, params object[] args)
        {
            RectTransform box = UiFactory.Box(code, parent, BottomRight,
                new Vector2(-20f - fromRight * (Size.x + 10f), 45f), Size);
            UiFactory.TextButton(box, code, () => action(), args);
        }
    }
}
#endif
