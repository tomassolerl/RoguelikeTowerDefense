using System.Collections;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>What shows before the main menu: who makes the game, and then the loading screen.</summary>
    public static class StartScreens
    {
        private const float LogoTime = 2f;
        /// <summary>So that the loading screen does not just flash by.</summary>
        private const float ShortestLoad = 1f;
        private const float BarWidth = 900f;

        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        public static IEnumerator Play(Transform canvas, GameData data)
        {
            // Another image can replace the placeholder logo.
            RectTransform logo = Screen("Logo", canvas, UiFactory.Cream);
            UiFactory.Picture(UiFactory.Box("Picture", logo, Middle, new Vector2(0f, 90f), new Vector2(340f, 340f)), "basic_cat");
            UiFactory.Localized(UiFactory.Box("Name", logo, Middle, new Vector2(0f, -170f), new Vector2(1200f, 110f)),
                72, UiFactory.Ink, "inicio.desarrolladora");
            // A click skips it.
            for (float t = 0f; t < LogoTime && !(Pointer.current?.press.wasPressedThisFrame ?? false); t += Time.unscaledDeltaTime)
                yield return null;
            Object.Destroy(logo.gameObject);

            RectTransform loading = Screen("Loading", canvas, UiFactory.Sand);
            UiFactory.Localized(UiFactory.Box("Title", loading, Middle, new Vector2(0f, 250f), new Vector2(1300f, 150f)),
                110, UiFactory.Ink, "menu.titulo");
            RectTransform cat = UiFactory.Box("Cat", loading, Middle, Vector2.zero, new Vector2(150f, 150f));
            UiFactory.Picture(cat, "basic_cat");
            RectTransform mouse = UiFactory.Box("Mouse", loading, Middle, Vector2.zero, new Vector2(100f, 100f));
            UiFactory.Picture(mouse, "mouse");
            RectTransform back = UiFactory.Box("Bar", loading, Middle, new Vector2(0f, -170f), new Vector2(BarWidth, 26f));
            back.gameObject.AddComponent<Image>().color = UiFactory.Ink;
            RectTransform bar = UiFactory.Box("Progress", back, new Vector2(0f, 0.5f), new Vector2(4f, 0f), new Vector2(0f, 18f));
            bar.gameObject.AddComponent<Image>().color = UiFactory.Orange;
            UiFactory.Localized(UiFactory.Box("Text", loading, Middle, new Vector2(0f, -230f), new Vector2(600f, 60f)),
                36, UiFactory.Ink, "carga.cargando");

            List<string> pictures = Art.PicturesOf(data);
            int loaded = 0;
            for (float t = 0f; loaded < pictures.Count || t < ShortestLoad; t += Time.unscaledDeltaTime)
            {
                float done = Mathf.Min((float)loaded / pictures.Count, t / ShortestLoad);
                bar.sizeDelta = new Vector2((BarWidth - 8f) * done, 18f);
                // The cat runs after the mouse along the bar.
                float x = (done - 0.5f) * BarWidth, hop = 14f * Mathf.Abs(Mathf.Sin(t * 14f));
                mouse.anchoredPosition = new Vector2(x + 90f, -105f + hop);
                cat.anchoredPosition = new Vector2(x - 60f, -80f + hop);
                if (loaded < pictures.Count)
                {
                    ResourceRequest request = Art.LoadAsync(pictures[loaded++]);
                    if (!request.isDone)
                        yield return request;
                    // Several small pictures fit in one frame.
                    if (loaded % 4 != 0)
                        continue;
                }
                yield return null;
            }
            Object.Destroy(loading.gameObject);
        }

        private static RectTransform Screen(string name, Transform canvas, Color color)
        {
            RectTransform area = UiFactory.Fill(name, canvas);
            area.gameObject.AddComponent<Image>().color = color;
            return area;
        }
    }
}
