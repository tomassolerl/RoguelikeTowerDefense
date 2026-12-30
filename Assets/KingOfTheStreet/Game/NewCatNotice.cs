using System;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Says that the player has found a cat. It covers the whole screen, and a click anywhere closes it.</summary>
    public sealed class NewCatNotice : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText catName;
        [Tooltip("What the cat does.")]
        [SerializeField] private LocalizedText detail;
        [Tooltip("Seconds in which clicks do not count, so that one meant for something else does not close it.")]
        [SerializeField] private float deafTime = 0.5f;

        private float openedAt;
        private Action onClose;

        public bool IsOpen => gameObject.activeSelf;

        public void Open(TroopData cat, Sprite sprite, Color color, Action newOnClose)
        {
            onClose = newOnClose;
            portrait.color = color;
            picture.sprite = sprite;
            catName.Set(cat.nameKey);
            detail.gameObject.SetActive(!string.IsNullOrEmpty(cat.detailKey));
            detail.Set(cat.detailKey);
            openedAt = Time.unscaledTime;
            gameObject.SetActive(true);
        }

        // On release, not on press: the map would take a press in the same frame in which the notice goes away.
        public void OnPointerClick(PointerEventData eventData) => TryClose();

        public void TryClose()
        {
            if (!IsOpen || Time.unscaledTime - openedAt < deafTime)
                return;
            Hide();
            onClose?.Invoke();
        }

        /// <summary>Without doing what comes after closing it.</summary>
        public void Hide() => gameObject.SetActive(false);
    }
}
