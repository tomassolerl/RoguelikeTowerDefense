using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>What the player sees over the map during a run.</summary>
    public sealed class Hud
    {
        /// <summary>Heights in canvas units. The camera keeps the map clear of both.</summary>
        public const float TopHeight = 90f;
        public const float ShopHeight = 200f;
        private const float NoticeTime = 5f;

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 BottomLeft = Vector2.zero;
        private static readonly Vector2 Left = new Vector2(0f, 0.5f);

        private sealed class Card
        {
            public TroopData Troop;
            public CanvasGroup Group;
        }

        private readonly GameObject root;
        private readonly GameObject shop;
        private readonly RectTransform shopTab;
        private readonly Text speed;
        private readonly Text phase;
        private readonly Text wave;
        private readonly Text escaped;
        private readonly Text money;
        private readonly Text message;
        private string notice = "";
        private float noticeEnd;
        private readonly TroopPanel troopPanel;
        private readonly List<Card> cards = new List<Card>();

        public Hud(Transform canvas, GameData data, Action pause, Action changeSpeed, Action<TroopData> pickTroop,
            Action useAbility, Action openUpgrades, Action sell)
        {
            RectTransform area = UiFactory.Fill("HUD", canvas);
            root = area.gameObject;

            RectTransform pauseButton = UiFactory.Box("Pause", area, TopLeft, new Vector2(14f, -10f), new Vector2(70f, 70f));
            UiFactory.Button(pauseButton, () => pause());
            foreach (float x in new[] { -10f, 10f })
            {
                RectTransform bar = UiFactory.Box("Bar", pauseButton, new Vector2(0.5f, 0.5f), new Vector2(x, 0f), new Vector2(10f, 32f));
                Image image = bar.gameObject.AddComponent<Image>();
                image.color = UiFactory.Ink;
                image.raycastTarget = false;
            }

            RectTransform speedButton = UiFactory.Box("Speed", area, TopLeft, new Vector2(98f, -10f), new Vector2(170f, 70f));
            UiFactory.Button(speedButton, () => changeSpeed());
            speed = UiFactory.Label(UiFactory.Fill("Label", speedButton), 30, UiFactory.Ink);

            message = UiFactory.Label(
                UiFactory.Box("Message", area, TopLeft, new Vector2(285f, -10f), new Vector2(770f, 70f)), 32, UiFactory.Cream);

            money = Indicator(area, 0);
            escaped = Indicator(area, 1);
            wave = Indicator(area, 2);
            phase = Indicator(area, 3);

            RectTransform shopArea = UiFactory.Box("Shop", area, BottomLeft, Vector2.zero, new Vector2(0f, ShopHeight - 40f));
            shopArea.anchorMax = new Vector2(1f, 0f);
            UiFactory.Panel(shopArea, UiFactory.Cream);
            shop = shopArea.gameObject;
            for (int i = 0; i < data.troops.Length; i++)
                AddCard(shopArea, data.troops[i], i, pickTroop);

            shopTab = UiFactory.Box("Shop tab", area, BottomLeft, Vector2.zero, new Vector2(180f, 50f));
            UiFactory.TextButton(shopTab, "tienda.titulo", ToggleShop);
            PlaceShopTab();
            troopPanel = new TroopPanel(area, useAbility, openUpgrades, sell);
        }

        public bool Visible
        {
            set => root.SetActive(value);
        }

        public void ToggleShop()
        {
            shop.SetActive(!shop.activeSelf);
            PlaceShopTab();
        }

        /// <summary>Shows a message for a few seconds.</summary>
        public void Announce(string text)
        {
            notice = text;
            noticeEnd = Time.unscaledTime + NoticeTime;
        }

        /// <param name="selected">The troop whose panel is open, or null.</param>
        /// <param name="isAiming">Whether the player is choosing where an ability lands.</param>
        public void Refresh(GameSession session, string speedCode, Troop selected, bool isAiming)
        {
            troopPanel.Refresh(session, selected);
            UiFactory.SetText(speed, Texts.Get(speedCode));
            UiFactory.SetText(phase, Texts.Get("hud.fase", session.PhaseIndex + 1, Texts.Get(session.Phase.nameKey)));
            UiFactory.SetText(wave, Texts.Get("hud.oleada", session.WaveIndex + 1, session.Phase.waves.Length));
            UiFactory.SetText(escaped, Texts.Get("hud.escapados", session.Escaped, session.MaxEscaped));
            UiFactory.SetText(money, Texts.Get("hud.dinero", session.Money));

            string text = "";
            if (isAiming)
                text = Texts.Get("habilidad.elegir");
            else if (Time.unscaledTime < noticeEnd)
                text = notice;
            else if (session.State == SessionState.Waiting)
                text = session.Troops.Count == 0
                    ? Texts.Get("tienda.ayuda")
                    : Texts.Get("hud.siguiente_oleada", Mathf.CeilToInt(session.WaitTime));
            UiFactory.SetText(message, text);

            foreach (Card card in cards)
                card.Group.alpha = session.CanBuy(card.Troop) ? 1f : 0.4f;
        }

        private static Text Indicator(Transform parent, int fromRight)
        {
            const float width = 200f;
            RectTransform box = UiFactory.Box("Indicator", parent, TopRight,
                new Vector2(-14f - fromRight * (width + 8f), -10f), new Vector2(width, 70f));
            UiFactory.Panel(box, UiFactory.Cream).raycastTarget = false;
            RectTransform label = UiFactory.Fill("Label", box);
            label.sizeDelta = new Vector2(-24f, -12f);
            return UiFactory.Label(label, 28, UiFactory.Ink);
        }

        private void AddCard(Transform parent, TroopData troop, int index, Action<TroopData> pickTroop)
        {
            RectTransform box = UiFactory.Box(troop.id, parent, Left, new Vector2(20f + index * 330f, 0f), new Vector2(320f, 130f));
            UiFactory.Panel(box, Color.white);
            var group = box.gameObject.AddComponent<CanvasGroup>();
            box.gameObject.AddComponent<PressArea>().Pressed += () => pickTroop(troop);
            cards.Add(new Card { Troop = troop, Group = group });

            UiFactory.Picture(UiFactory.Box("Picture", box, Left, new Vector2(10f, 0f), new Vector2(110f, 110f)), troop.id);
            UiFactory.Localized(UiFactory.Box("Name", box, Left, new Vector2(125f, troop.onWater ? 32f : 24f), new Vector2(180f, troop.onWater ? 50f : 60f)),
                26, UiFactory.Ink, troop.nameKey);
            UiFactory.Localized(UiFactory.Box("Cost", box, Left, new Vector2(125f, troop.onWater ? -14f : -32f), new Vector2(180f, 40f)),
                24, UiFactory.Brown, "hud.dinero", troop.cost);
            if (troop.onWater)
                UiFactory.Localized(UiFactory.Box("Water", box, Left, new Vector2(125f, -48f), new Vector2(180f, 26f)),
                    20, new Color(0.1f, 0.4f, 0.65f), "tienda.solo_agua");
        }

        private void PlaceShopTab() =>
            shopTab.anchoredPosition = new Vector2(20f, shop.activeSelf ? ShopHeight - 48f : 8f);
    }
}
