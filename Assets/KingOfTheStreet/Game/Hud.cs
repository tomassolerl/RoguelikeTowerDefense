using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>What the player sees over the map during a run.</summary>
    public sealed class Hud : MonoBehaviour
    {
        [Header("Heights, in canvas units, that the camera keeps clear")]
        [SerializeField] private float topHeight = 90f;
        [SerializeField] private float shopHeight = 200f;

        [Header("Top bar")]
        [SerializeField] private Text speed;
        [SerializeField] private Text message;
        [SerializeField] private Text phase;
        [SerializeField] private Text wave;
        [SerializeField] private Text escaped;
        [SerializeField] private Text money;
        [Tooltip("Seconds that a notice stays.")]
        [SerializeField] private float noticeTime = 5f;

        [Header("Shop")]
        [Tooltip("The cards are created inside, one for each troop of balance.json.")]
        [SerializeField] private RectTransform shop;
        [SerializeField] private ShopCard cardPrefab;
        [SerializeField] private RectTransform shopTab;
        [Tooltip("Height of the tab while the shop is closed. With the shop open, it stays where the scene has it.")]
        [SerializeField] private float closedTabHeight = 8f;

        [Header("Selected troop")]
        [SerializeField] private TroopPanel troopPanel;

        private readonly List<ShopCard> cards = new List<ShopCard>();
        private float openTabHeight;
        private string notice = "";
        private float noticeEnd;

        public float TopHeight => topHeight;
        public float ShopHeight => shopHeight;

        public bool Visible
        {
            set => gameObject.SetActive(value);
        }

        public void Init(GameData data, Catalog catalog, Action<TroopData> pickTroop)
        {
            openTabHeight = shopTab.anchoredPosition.y;
            foreach (TroopData troop in data.troops)
            {
                ShopCard card = Instantiate(cardPrefab, shop);
                card.Init(troop, catalog.CatOf(troop.id).Plain, pickTroop);
                cards.Add(card);
            }
            troopPanel.Init(catalog);
        }

        public void ToggleShop()
        {
            bool open = !shop.gameObject.activeSelf;
            shop.gameObject.SetActive(open);
            shopTab.anchoredPosition = new Vector2(shopTab.anchoredPosition.x, open ? openTabHeight : closedTabHeight);
        }

        /// <summary>Shows a message for a few seconds.</summary>
        public void Announce(string text)
        {
            notice = text;
            noticeEnd = Time.unscaledTime + noticeTime;
        }

        /// <param name="selected">The troop whose panel is open, or null.</param>
        /// <param name="isAiming">Whether the player is choosing where an ability lands.</param>
        public void Refresh(GameSession session, string speedCode, Troop selected, bool isAiming)
        {
            troopPanel.Refresh(session, selected);
            speed.text = Texts.Get(speedCode);
            phase.text = Texts.Get("hud.fase", session.PhaseIndex + 1, Texts.Get(session.Phase.nameKey));
            wave.text = Texts.Get("hud.oleada", session.WaveIndex + 1, session.Phase.waves.Length);
            escaped.text = Texts.Get("hud.escapados", session.Escaped, session.MaxEscaped);
            money.text = Texts.Get("hud.dinero", session.Money);

            if (isAiming)
                message.text = Texts.Get("habilidad.elegir");
            else if (Time.unscaledTime < noticeEnd)
                message.text = notice;
            else if (session.State == SessionState.Waiting)
                message.text = session.Troops.Count == 0
                    ? Texts.Get("tienda.ayuda")
                    : Texts.Get("hud.siguiente_oleada", Mathf.CeilToInt(session.WaitTime));
            else
                message.text = session.IsPractice ? Texts.Get("seed.practica") : "";

            foreach (ShopCard card in cards)
                card.Refresh(session);
        }
    }
}
