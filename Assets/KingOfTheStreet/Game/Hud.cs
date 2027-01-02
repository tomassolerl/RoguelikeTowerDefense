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
        [Serializable]
        private sealed class SpeedIcon
        {
            [Tooltip("Code of the text of the speed.")]
            public string code;
            public Sprite sprite;
        }

        [Header("Heights, in canvas units, that the camera keeps clear")]
        [SerializeField] private float topHeight = 96f;
        [SerializeField] private float shopHeight = 216f;

        [Tooltip("What the closed shop covers on a touch screen, where the map takes the place that it leaves.")]
        [SerializeField] private float closedShopHeight = 70f;
        [Tooltip("Seconds that the shop takes to hide while the player drags a cat, or to come back.")]
        [SerializeField, Min(0.01f)] private float tuckTime = 0.18f;
        [SerializeField] private TouchLayout touchLayout;

        [Header("Top bar")]
        [SerializeField] private Text speed;
        [SerializeField] private Image speedIcon;
        [SerializeField] private SpeedIcon[] speedIcons;
        [Tooltip("Holds the message. It hides when there is nothing to say.")]
        [SerializeField] private GameObject messageBox;
        [SerializeField] private Text message;
        [SerializeField] private Text phase;
        [SerializeField] private Text wave;
        [SerializeField] private Text escaped;
        [SerializeField] private Text money;
        [Tooltip("Seconds that a notice stays.")]
        [SerializeField] private float noticeTime = 5f;

        [Header("Dots of the waves")]
        [Tooltip("One for each wave, in order. In the endless mode, the current ten.")]
        [SerializeField] private Image[] waveDots;
        [SerializeField] private Color clearedWave = Color.white;
        [SerializeField] private Color currentWave = Color.white;
        [SerializeField] private Color pendingWave = Color.white;
        [Tooltip("A wave with a boss, until it is cleared.")]
        [SerializeField] private Color bossWave = Color.white;

        [Header("Shop")]
        [Tooltip("The cards are created inside, one for each troop of balance.json and then the ones to come, up to the places of the Catalog.")]
        [SerializeField] private RectTransform shop;
        [SerializeField] private ShopCard cardPrefab;
        [SerializeField] private RectTransform shopTab;
        [Tooltip("Height of the tab while the shop is closed. With the shop open, it stays where the scene has it.")]
        [SerializeField] private float closedTabHeight = 8f;
        [Tooltip("Says what the cat under the pointer does.")]
        [SerializeField] private ShopTip shopTip;

        [Header("Abilities, which take the place of the shop")]
        [Tooltip("The cards are created inside, one for each cat on the map that has an active ability.")]
        [SerializeField] private RectTransform abilities;
        [SerializeField] private AbilityCard abilityCardPrefab;
        [Tooltip("Stands to the right of the one of the shop. It hides while no cat has an active ability.")]
        [SerializeField] private RectTransform abilitiesTab;
        [Tooltip("Between both tabs.")]
        [SerializeField] private float tabGap = 8f;
        [Tooltip("Colour of a tab while the other one is open.")]
        [SerializeField] private Color restingTab = Color.white;

        [Header("Prop that can be moved")]
        [Tooltip("Covers the shop while the player decides.")]
        [SerializeField] private GameObject propNotice;

        [Header("Selected troop")]
        [SerializeField] private TroopPanel troopPanel;

        [Tooltip("Seconds that what a cat does stays after the player taps its card, as there is no pointer to leave over it.")]
        [SerializeField] private float tapTipTime = 4f;

        private readonly List<ShopCard> cards = new List<ShopCard>();
        private readonly List<AbilityCard> abilityCards = new List<AbilityCard>();
        private readonly BottomTabs tabs = new BottomTabs();
        private Catalog catalog;
        private Action<Troop> useAbility;
        private float openTabHeight;
        private float shopPlace;
        /// <summary>From 0, with the shop in its place, to 1.</summary>
        private float tucked;
        /// <summary>From 0, with a tab open, to 1.</summary>
        private float freed;
        private float tipEnd;
        private string notice = "";
        private float noticeEnd;
        private Tutorial tutorial;

        /// <summary>The player has just opened the shop or the abilities, or closed them.</summary>
        public event Action<bool> TabToggled;

        public float TopHeight => topHeight * touchLayout.Growth;
        public float ShopHeight => Mathf.Lerp(shopHeight, closedShopHeight, freed);

        public bool Visible
        {
            set => gameObject.SetActive(value);
        }

        public void Init(GameData data, Catalog newCatalog, Action<TroopData> pickTroop, Action<Troop> newUseAbility)
        {
            catalog = newCatalog;
            useAbility = newUseAbility;
            openTabHeight = shopTab.anchoredPosition.y;
            shopPlace = shop.anchoredPosition.y;
            foreach (TroopData troop in data.troops)
            {
                ShopCard card = Instantiate(cardPrefab, shop);
                card.Init(troop, catalog.CatOf(troop.id).Plain, catalog.CardColorOf(troop.id), pickTroop);
                card.Hovered += ShowTip;
                cards.Add(card);
            }
            for (int i = catalog.CatsToCome(data); i > 0; i--)
                Instantiate(cardPrefab, shop).InitToCome();
            troopPanel.Init(catalog);
            ShowTab();
        }

        /// <summary>Call it when what the cats wear changes.</summary>
        public void RefreshPictures()
        {
            foreach (ShopCard card in cards)
                card.SetPicture(catalog.CatOf(card.Troop.id).Plain);
        }

        /// <summary>Shows a padlock over the cats that the player lacks. Call it when a run starts.</summary>
        public void LockCards(Progress progress, bool isEvent)
        {
            foreach (ShopCard card in cards)
                card.SetLocked(!progress.Has(card.Troop), isEvent);
        }

        /// <summary>Follows the steps of the tutorial, or stops doing so. Call it when a run starts.</summary>
        /// <param name="newTutorial">Null outside it.</param>
        public void Follow(Tutorial newTutorial)
        {
            tutorial = newTutorial;
            shopTip.Hide();
            if (tutorial != null)
                OpenShop();
        }

        public RectTransform CardOf(TroopData troop) => (RectTransform)cards.Find(c => c.Troop == troop).transform;

        /// <summary>For a touch screen: the player has tapped the card of a cat.</summary>
        public void TapTip(TroopData troop)
        {
            ShopCard card = cards.Find(c => c.Troop == troop);
            if (card.IsLocked)
                return;
            ShowTip(card, true);
            tipEnd = Time.unscaledTime + tapTipTime;
        }

        private void ShowTip(ShopCard card, bool isOver)
        {
            // The finger leaves the card as soon as the tap ends.
            if (!isOver && Time.unscaledTime < tipEnd)
                return;
            // The arrow of the tutorial goes in the same place.
            bool isPointedAt = tutorial != null && tutorial.Step == TutorialStep.Place;
            if (isOver && !isPointedAt && !string.IsNullOrEmpty(card.Troop.detailKey))
                shopTip.Show(card.Troop, (RectTransform)card.transform);
            else
                shopTip.Hide();
        }

        /// <summary>The player already knows that they have found the cat, so its card takes the place of the padlock. The shop opens to show it.</summary>
        public void BreakPadlock(TroopData cat)
        {
            cards.Find(c => c.Troop == cat).BreakPadlock();
            OpenShop();
        }

        private void OpenShop()
        {
            if (tabs.Open != BottomTab.Shop)
                Press(BottomTab.Shop);
        }

        public void ToggleShop()
        {
            // The tutorial needs it until the player knows how it works.
            if (tabs.Open == BottomTab.Shop && tutorial != null && !tutorial.IsFree)
                return;
            Press(BottomTab.Shop);
        }

        public void ToggleAbilities() => Press(BottomTab.Abilities);

        private void Press(BottomTab tab)
        {
            bool isOpen = tabs.Press(tab);
            ShowTab();
            TabToggled?.Invoke(isOpen);
        }

        /// <summary>Shows what the open tab has, and hides the rest.</summary>
        private void ShowTab()
        {
            shopTip.Hide();
            shop.gameObject.SetActive(tabs.Open == BottomTab.Shop);
            abilities.gameObject.SetActive(tabs.Open == BottomTab.Abilities);
            shopTab.GetComponent<Image>().color = tabs.Open == BottomTab.Abilities ? restingTab : Color.white;
            abilitiesTab.GetComponent<Image>().color = tabs.Open == BottomTab.Shop ? restingTab : Color.white;
            PlaceShop();
        }

        /// <summary>One card for each cat with an active ability, in the order in which they were placed.</summary>
        private void RefreshAbilities(GameSession session, Troop aiming)
        {
            int count = 0;
            foreach (Troop troop in session.Troops)
            {
                if (session.AbilityOf(troop) == null)
                    continue;
                if (count == abilityCards.Count)
                {
                    abilityCards.Add(Instantiate(abilityCardPrefab, abilities));
                    abilityCards[count].Init(catalog, useAbility);
                }
                abilityCards[count].gameObject.SetActive(true);
                abilityCards[count++].Refresh(session, troop, troop == aiming);
            }
            for (int i = count; i < abilityCards.Count; i++)
                abilityCards[i].gameObject.SetActive(false);
            if (tabs.Refresh(count > 0))
                ShowTab();
        }

        /// <summary>Moves what the open tab has down, out of the screen, or up to its place again.</summary>
        /// <param name="frees">Whether the map takes the room that it leaves.</param>
        private void Tuck(bool frees, bool hides)
        {
            float step = Time.unscaledDeltaTime / tuckTime;
            bool isOpen = tabs.Open != BottomTab.None;
            tucked = Mathf.MoveTowards(tucked, hides ? 1f : 0f, step);
            freed = Mathf.MoveTowards(freed, TouchMode.IsOn && (frees || !isOpen) ? 1f : 0f, step);
            PlaceShop();
        }

        private void PlaceShop()
        {
            float down = shopHeight * 1.5f * Mathf.SmoothStep(0f, 1f, tucked);
            shop.anchoredPosition = new Vector2(shop.anchoredPosition.x, shopPlace - down);
            abilities.anchoredPosition = shop.anchoredPosition;
            shopTab.anchoredPosition = new Vector2(shopTab.anchoredPosition.x, (tabs.Open != BottomTab.None ? openTabHeight : closedTabHeight) - down);
            // The one of the shop is wider on a touch screen.
            abilitiesTab.anchoredPosition = shopTab.anchoredPosition + Vector2.right * (shopTab.rect.width * shopTab.localScale.x + tabGap);
        }

        /// <summary>Shows a message for a few seconds.</summary>
        public void Announce(string text)
        {
            notice = text;
            noticeEnd = Time.unscaledTime + noticeTime;
        }

        /// <param name="selected">The troop whose panel is open, or null.</param>
        /// <param name="dragged">The troop that the player is placing, or null.</param>
        /// <param name="aiming">The troop whose ability waits for the player to choose where it lands, or null.</param>
        /// <param name="isMovingProp">Whether the run waits for the player to move a prop.</param>
        /// <param name="startsIn">Seconds until the phase starts by itself. Null if it does not wait for that.</param>
        /// <param name="hidesShop">Whether the player drags something out of it on a touch screen.</param>
        public void Refresh(GameSession session, string speedCode, Troop selected, TroopData dragged, Troop aiming, bool isMovingProp, float? startsIn, bool hidesShop)
        {
            propNotice.SetActive(isMovingProp);
            RefreshAbilities(session, aiming);
            // What is bigger on a touch screen would cover the last cards, so the shop also goes away while a cat is selected.
            Tuck(hidesShop, hidesShop || TouchMode.IsOn && selected != null);
            if (tipEnd > 0f && Time.unscaledTime >= tipEnd)
            {
                tipEnd = 0f;
                shopTip.Hide();
            }
            // It would cover the place where the cat goes.
            if (dragged != null || isMovingProp)
                shopTip.Hide();
            shopTab.gameObject.SetActive(!isMovingProp);
            abilitiesTab.gameObject.SetActive(!isMovingProp && tabs.HasAbilities);
            troopPanel.Refresh(session, selected);
            speed.text = Texts.Get(speedCode);
            speedIcon.sprite = Array.Find(speedIcons, i => i.code == speedCode).sprite;
            string phaseName = Texts.Get(session.Phase.nameKey);
            phase.text = session.IsEndless || session.IsTutorial ? phaseName : Texts.Get("hud.fase", session.PhaseIndex + 1, phaseName);
            wave.text = session.IsEndless
                ? Texts.Get("hud.oleada_infinita", session.WaveIndex + 1)
                : Texts.Get("hud.oleada", session.WaveIndex + 1, session.Phase.waves.Length);
            escaped.text = Texts.Get("hud.escapados_cifra", session.Escaped, session.MaxEscaped);
            money.text = Texts.Get("hud.cifra", session.Money);
            message.text = MessageOf(session, speedCode, aiming != null, startsIn);
            messageBox.SetActive(message.text != "");

            // The endless mode has more waves than dots, so they show the current ten.
            int first = session.IsEndless ? session.WaveIndex / waveDots.Length * waveDots.Length : 0;
            for (int i = 0; i < waveDots.Length; i++)
            {
                waveDots[i].gameObject.SetActive(session.IsEndless || i < session.Phase.waves.Length);
                waveDots[i].color = WaveColor(session, first + i);
            }
            foreach (ShopCard card in cards)
                card.Refresh(session, dragged, tutorial == null || tutorial.Offers(card.Troop));
        }

        private string MessageOf(GameSession session, string speedCode, bool isAiming, float? startsIn)
        {
            // Its guide says what to do, and the first wave waits for the player.
            if (session.IsTutorial && session.IsStartingPhase)
                return "";
            if (isAiming)
                return Texts.Get("habilidad.elegir");
            if (Time.unscaledTime < noticeEnd)
                return notice;
            foreach (Troop troop in session.Troops)
                if (troop.IsDistracted)
                    return Texts.Get(troop.IsAsleep ? "hud.gato_dormido" : "hud.gato_distraido");
            foreach (Troop troop in session.Troops)
                if (troop.IsCaught)
                    return Texts.Get("hud.gato_en_la_red");
            if (session.IsEndless && session.State == SessionState.Waiting && session.WaveIndex == 0 && speedCode == "velocidad.parado")
                return Texts.Get("infinito.preparacion");
            if (startsIn != null && session.Troops.Count > 0)
                return Texts.Get("hud.empieza_sola", Mathf.CeilToInt(startsIn.Value));
            if (session.State == SessionState.Waiting)
                return session.Troops.Count == 0
                    ? Texts.Get("tienda.ayuda")
                    : Texts.Get("hud.siguiente_oleada", Mathf.CeilToInt(session.WaitTime));
            return session.IsEvent ? Texts.Get("evento.partida") : session.IsPractice ? Texts.Get("seed.practica") : "";
        }

        private Color WaveColor(GameSession session, int wave)
        {
            if (wave < session.WaveIndex || session.State is SessionState.PhaseCleared or SessionState.Won)
                return clearedWave;
            if (session.HasBoss(wave))
                return bossWave;
            return wave == session.WaveIndex ? currentWave : pendingWave;
        }
    }
}
