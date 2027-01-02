using System;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Says that the player has found a cat, or that a boss comes for the first time. It covers the whole screen, and a click anywhere closes it.</summary>
    public sealed class NewCatNotice : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private LocalizedText title;
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat or to the boss.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText catName;
        [Tooltip("What the cat or the boss does.")]
        [SerializeField] private LocalizedText detail;
        [Tooltip("Seconds in which clicks do not count, so that one meant for something else does not close it.")]
        [SerializeField] private float deafTime = 0.5f;

        private float openedAt;
        private Action onClose;

        public bool IsOpen => gameObject.activeSelf;

        public void Open(TroopData cat, Sprite sprite, Color color, Action newOnClose) =>
            Open("gatonuevo.titulo", cat.nameKey, cat.detailKey, sprite, color, newOnClose);

        public void Open(EnemyData boss, Sprite sprite, Color color) =>
            Open("jefe.titulo", boss.nameKey, boss.detailKey, sprite, color, null);

        /// <summary>The player has won a skin.</summary>
        public void Open(SkinData skin, Sprite sprite, Color color) =>
            Open("aspecto.titulo", skin.nameKey, "aspecto.detalle", sprite, color, null);

        private void Open(string titleKey, string nameKey, string detailKey, Sprite sprite, Color color, Action newOnClose)
        {
            title.Set(titleKey);
            onClose = newOnClose;
            portrait.color = color;
            picture.sprite = sprite;
            catName.Set(nameKey);
            detail.gameObject.SetActive(!string.IsNullOrEmpty(detailKey));
            detail.Set(detailKey);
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
