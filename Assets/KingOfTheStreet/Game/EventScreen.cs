using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>The event that is open, its prize and how it goes. Without one, how the last one ended and when the next one starts.</summary>
    public sealed class EventScreen : MonoBehaviour
    {
        [Tooltip("What the player has to know, over the rows.")]
        [SerializeField] private LocalizedText message;
        [Tooltip("The time left, or whose results these are.")]
        [SerializeField] private LocalizedText time;
        [SerializeField] private RankingTable table;

        [Header("Prize")]
        [SerializeField] private GameObject prize;
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText prizeName;

        [Header("Buttons")]
        [Tooltip("Starts the run, or asks for a name first.")]
        [SerializeField] private TextButton play;
        [Tooltip("Changes between the event that is open and the one before.")]
        [SerializeField] private TextButton other;

        private GameData data;
        private Catalog catalog;
        private CloudMessage answer;
        private string player;
        private float answeredAt;
        private bool showsLast;

        public bool IsOpen => gameObject.activeSelf;

        public void Init(GameData newData, Catalog newCatalog)
        {
            data = newData;
            catalog = newCatalog;
        }

        /// <summary>Until the server answers it shows what it said before, if anything.</summary>
        public void Open()
        {
            gameObject.SetActive(true);
            showsLast = false;
            answer = null;
            message.Set("ranking.cargando");
            time.Set(null);
            prize.SetActive(false);
            play.gameObject.SetActive(false);
            other.gameObject.SetActive(false);
            table.Clear();
        }

        public void Close() => gameObject.SetActive(false);

        /// <summary>Whether what it shows has just ended, or the next one has just started, and the server has to be asked again.</summary>
        public bool IsOld => IsOpen && answer != null && (answer.OpenEvent != null || answer.next > 0) && SecondsLeft <= 0;

        /// <param name="newAnswer">Null if the server has not answered.</param>
        /// <param name="newPlayer">The name of the player, without the tag. Null if they have none.</param>
        /// <param name="newAnsweredAt">In the time that <see cref="Time.realtimeSinceStartup"/> counts.</param>
        public void Show(CloudMessage newAnswer, string newPlayer, float newAnsweredAt)
        {
            answer = newAnswer;
            player = newPlayer;
            answeredAt = newAnsweredAt;
            Refresh();
        }

        /// <summary>From its button.</summary>
        public void ShowOther()
        {
            showsLast = !showsLast;
            Refresh();
        }

        private void Refresh()
        {
            EventInfo open = answer?.OpenEvent, last = answer?.LastEvent;
            EventInfo shown = open == null || showsLast && last != null ? last : open;
            bool isOpen = shown != null && shown == open;
            bool isOther = open != null && open.generation != data.run.generation;
            message.Set(
                answer == null ? "ranking.sin_conexion"
                : shown == null ? "evento.ninguno"
                : !isOpen ? "evento.ganadores"
                : isOther ? "evento.otra_version"
                : player == null ? "evento.sin_nombre"
                : "evento.reglas");
            play.gameObject.SetActive(isOpen && !isOther);
            play.SetText(player == null ? "jugador.elegir" : "menu.jugar");
            other.gameObject.SetActive(open != null && last != null);
            other.SetText(isOpen ? "evento.anterior" : "evento.actual");
            ShowPrize(shown == null ? null : data.Skin(shown.skin));
            if (shown == null)
                table.Clear();
            else
                table.Show(data, shown.top, shown.place, shown.waves, shown.points, shown.anonymous, player);
            RefreshTime();
        }

        /// <param name="skin">Null for none, or if it is of a later version of the game.</param>
        private void ShowPrize(SkinData skin)
        {
            prize.SetActive(skin != null);
            if (skin == null)
                return;
            portrait.color = catalog.CardColorOf(skin.troop);
            picture.sprite = catalog.SkinOf(skin).Plain;
            prizeName.Set(skin.nameKey);
        }

        private int SecondsLeft =>
            Mathf.CeilToInt((answer.OpenEvent != null ? answer.OpenEvent.left : answer.next) - (Time.realtimeSinceStartup - answeredAt));

        private void Update()
        {
            if (answer != null)
                RefreshTime();
        }

        private void RefreshTime()
        {
            if (answer == null || answer.OpenEvent == null && answer.next <= 0)
            {
                time.Set(null);
                return;
            }
            int minutes = Mathf.Max(1, Mathf.CeilToInt(SecondsLeft / 60f));
            int hours = minutes / 60, days = hours / 24;
            string left = days > 0 ? Texts.Get("evento.dias", days, hours % 24) : Texts.Get("evento.horas", hours, minutes % 60);
            time.Set(answer.OpenEvent != null ? "evento.termina" : "evento.empieza", left);
        }
    }
}
