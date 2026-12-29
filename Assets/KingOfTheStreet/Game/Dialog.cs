using System;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>A panel over a dimmed screen, with a title, an optional detail and a column of buttons.</summary>
    public sealed class Dialog
    {
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);

        private readonly Transform canvas;
        private GameObject root;

        public Dialog(Transform canvas)
        {
            this.canvas = canvas;
        }

        public bool IsOpen => root != null;

        public void Open(string titleCode, string detailCode, object[] detailArgs, params (string code, Action action)[] buttons)
        {
            Close();
            RectTransform shade = UiFactory.Fill("Dialog", canvas);
            root = shade.gameObject;
            // It also keeps clicks from reaching the game behind it.
            shade.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0.55f);

            float height = 250f + buttons.Length * 95f;
            RectTransform panel = UiFactory.Box("Panel", shade, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780f, height));
            UiFactory.Panel(panel, UiFactory.Cream);
            UiFactory.Localized(UiFactory.Box("Title", panel, Top, new Vector2(0f, -35f), new Vector2(700f, 80f)),
                54, UiFactory.Ink, titleCode);
            if (detailCode != null)
                UiFactory.Localized(UiFactory.Box("Detail", panel, Top, new Vector2(0f, -120f), new Vector2(680f, 80f)),
                    30, UiFactory.Ink, detailCode, detailArgs);
            for (int i = 0; i < buttons.Length; i++)
            {
                Action action = buttons[i].action;
                UiFactory.TextButton(
                    UiFactory.Box("Button", panel, Top, new Vector2(0f, -215f - i * 95f), new Vector2(460f, 80f)),
                    buttons[i].code, () => action());
            }
        }

        public void Close()
        {
            if (root != null)
                UnityEngine.Object.Destroy(root);
            root = null;
        }
    }
}
