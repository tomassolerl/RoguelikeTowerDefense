using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Builds the pieces that every screen shares.</summary>
    public static class UiFactory
    {
        public static readonly Color Ink = new Color(0.17f, 0.11f, 0.1f);
        public static readonly Color Cream = new Color(1f, 0.95f, 0.85f);
        public static readonly Color Orange = new Color(1f, 0.66f, 0.32f);
        public static readonly Color Brown = new Color(0.65f, 0.35f, 0.05f);
        public static readonly Color Sand = new Color(0.98f, 0.8f, 0.5f);

        /// <summary>A rectangle fixed to a point of its parent, which is also its own pivot.</summary>
        public static RectTransform Box(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        /// <summary>A rectangle that fills its parent.</summary>
        public static RectTransform Fill(string name, Transform parent)
        {
            RectTransform rect = Box(name, parent, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            return rect;
        }

        /// <summary>Dims the whole screen, and keeps clicks from reaching what is behind.</summary>
        public static RectTransform Shade(string name, Transform canvas)
        {
            RectTransform shade = Fill(name, canvas);
            shade.gameObject.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
            return shade;
        }

        public static Image Panel(RectTransform rect, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = Art.Get("panel");
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1.2f;
            image.color = color;
            return image;
        }

        public static Image Picture(RectTransform rect, string name)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = Art.Get(name);
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        public static Text Label(RectTransform rect, int size, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 12;
            text.resizeTextMaxSize = size;
            return text;
        }

        // The layout is rebuilt on every assignment, even of the same text.
        public static void SetText(Text label, string value)
        {
            if (label.text != value)
                label.text = value;
        }

        public static LocalizedText Localized(RectTransform rect, int size, Color color, string code, params object[] args)
        {
            Label(rect, size, color);
            var text = rect.gameObject.AddComponent<LocalizedText>();
            text.Set(code, args);
            return text;
        }

        public static Button Button(RectTransform rect, UnityAction onClick)
        {
            Image image = Panel(rect, Orange);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            return button;
        }

        public static void TextButton(RectTransform rect, string code, UnityAction onClick, params object[] args)
        {
            Button(rect, onClick);
            RectTransform label = Fill("Label", rect);
            label.sizeDelta = new Vector2(-30f, -16f);
            Localized(label, 34, Ink, code, args);
        }
    }

    /// <summary>Reports the press itself. A Button only reports the release.</summary>
    public sealed class PressArea : MonoBehaviour, IPointerDownHandler
    {
        public event Action Pressed;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                Pressed?.Invoke();
        }
    }
}
