using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Who has got furthest in the world: the first ones and, under them, the player if they are not there.</summary>
    public sealed class RankingScreen : MonoBehaviour
    {
        [Tooltip("What the player has to know, over the rows.")]
        [SerializeField] private LocalizedText message;
        [SerializeField] private RankingTable table;
        [Tooltip("Changes between the name of the player and being anonymous.")]
        [SerializeField] private TextButton choice;

        public bool IsOpen => gameObject.activeSelf;

        /// <summary>Until the server answers there are no names.</summary>
        public void Open()
        {
            gameObject.SetActive(true);
            message.Set("ranking.cargando");
            choice.gameObject.SetActive(false);
            table.Clear();
        }

        public void Close() => gameObject.SetActive(false);

        /// <param name="answer">Null if the server has not answered.</param>
        /// <param name="player">The name of the player, without the tag. Null if they have none.</param>
        public void Show(CloudMessage answer, GameData data, Progress progress, string player)
        {
            message.Set(
                answer == null ? "ranking.sin_conexion"
                : progress.IsTampered ? "ranking.bloqueado"
                : player == null ? "ranking.sin_nombre"
                : answer.place > 0 ? "ranking.detalle"
                : progress.Best == null ? "ranking.sin_partida"
                : "ranking.fuera");
            choice.gameObject.SetActive(answer != null && !progress.IsTampered);
            choice.SetText(
                player == null ? "jugador.elegir"
                : progress.Ranking == RankingChoice.WithName ? "ranking.como_anonimo"
                : "ranking.con_nombre");
            if (answer == null)
                table.Clear();
            else
                table.Show(data, answer.top, answer.place, answer.waves, answer.points, answer.anonymous, player);
        }
    }
}
