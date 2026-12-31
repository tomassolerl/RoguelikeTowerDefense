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

        [Header("Prop that can be moved")]
        [Tooltip("Covers the shop while the player decides.")]
        [SerializeField] private GameObject propNotice;

        [Header("Selected troop")]
        [SerializeField] private TroopPanel troopPanel;

        private readonly List<ShopCard> cards = new List<ShopCard>();
        private float openTabHeight;
        private string notice = "";
        private float noticeEnd;

        /// <summary>The player has just opened the shop, or closed it.</summary>
        public event Action<bool> ShopToggled;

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
                card.Init(troop, catalog.CatOf(troop.id).Plain, catalog.CardColorOf(troop.id), pickTroop);
                cards.Add(card);
            }
            for (int i = catalog.CatsToCome(data); i > 0; i--)
                Instantiate(cardPrefab, shop).InitToCome();
            troopPanel.Init(catalog);
        }

        /// <summary>Shows a padlock over the cats that the player lacks. Call it when a run starts.</summary>
        public void LockCards(Progress progress)
        {
            foreach (ShopCard card in cards)
                card.SetLocked(!progress.Has(card.Troop));
        }

        /// <summary>The player already knows that they have found the cat, so its card takes the place of the padlock. The shop opens to show it.</summary>
        public void BreakPadlock(TroopData cat)
        {
            cards.Find(c => c.Troop == cat).BreakPadlock();
            if (!shop.gameObject.activeSelf)
                ToggleShop();
        }

        public void ToggleShop()
        {
            bool open = !shop.gameObject.activeSelf;
            shop.gameObject.SetActive(open);
            shopTab.anchoredPosition = new Vector2(shopTab.anchoredPosition.x, open ? openTabHeight : closedTabHeight);
            ShopToggled?.Invoke(open);
        }

        /// <summary>Shows a message for a few seconds.</summary>
        public void Announce(string text)
        {
            notice = text;
            noticeEnd = Time.unscaledTime + noticeTime;
        }

        /// <param name="selected">The troop whose panel is open, or null.</param>
        /// <param name="dragged">The troop that the player is placing, or null.</param>
        /// <param name="isAiming">Whether the player is choosing where an ability lands.</param>
        /// <param name="isMovingProp">Whether the run waits for the player to move a prop.</param>
        public void Refresh(GameSession session, string speedCode, Troop selected, TroopData dragged, bool isAiming, bool isMovingProp)
        {
            propNotice.SetActive(isMovingProp);
            shopTab.gameObject.SetActive(!isMovingProp);
            troopPanel.Refresh(session, selected);
            speed.text = Texts.Get(speedCode);
            speedIcon.sprite = Array.Find(speedIcons, i => i.code == speedCode).sprite;
            string phaseName = Texts.Get(session.Phase.nameKey);
            phase.text = session.IsEndless ? phaseName : Texts.Get("hud.fase", session.PhaseIndex + 1, phaseName);
            wave.text = session.IsEndless
                ? Texts.Get("hud.oleada_infinita", session.WaveIndex + 1)
                : Texts.Get("hud.oleada", session.WaveIndex + 1, session.Phase.waves.Length);
            escaped.text = Texts.Get("hud.escapados_cifra", session.Escaped, session.MaxEscaped);
            money.text = Texts.Get("hud.cifra", session.Money);
            message.text = MessageOf(session, speedCode, isAiming);
            messageBox.SetActive(message.text != "");

            // The endless mode has more waves than dots, so they show the current ten.
            int first = session.IsEndless ? session.WaveIndex / waveDots.Length * waveDots.Length : 0;
            for (int i = 0; i < waveDots.Length; i++)
            {
                waveDots[i].gameObject.SetActive(session.IsEndless || i < session.Phase.waves.Length);
                waveDots[i].color = WaveColor(session, first + i);
            }
            foreach (ShopCard card in cards)
                card.Refresh(session, dragged);
        }

        private string MessageOf(GameSession session, string speedCode, bool isAiming)
        {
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
            if (session.State == SessionState.Waiting)
                return session.Troops.Count == 0
                    ? Texts.Get("tienda.ayuda")
                    : Texts.Get("hud.siguiente_oleada", Mathf.CeilToInt(session.WaitTime));
            return session.IsPractice ? Texts.Get("seed.practica") : "";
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
