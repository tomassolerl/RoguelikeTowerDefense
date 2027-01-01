using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Who has got furthest in the world: the first ones and, under them, the player if they are not there. The score never shows.</summary>
    public sealed class RankingScreen : MonoBehaviour
    {
        private const int First = 5;

        [Tooltip("What the player has to know, over the rows.")]
        [SerializeField] private LocalizedText message;
        [Tooltip("The first ones are created inside.")]
        [SerializeField] private Transform rows;
        [Tooltip("The player, when they are not among the first ones.")]
        [SerializeField] private Transform ownRow;
        [SerializeField] private RankingRow rowPrefab;
        [Tooltip("Puts the name of the player in the ranking, or takes it out.")]
        [SerializeField] private TextButton choice;

        private readonly List<RankingRow> rowList = new List<RankingRow>();
        private RankingRow own;

        public bool IsOpen => gameObject.activeSelf;

        /// <summary>Until the server answers there are no names.</summary>
        public void Open()
        {
            gameObject.SetActive(true);
            message.Set("ranking.cargando");
            choice.gameObject.SetActive(false);
            Show(new RankedPlayer[0], 0, "");
        }

        public void Close() => gameObject.SetActive(false);

        /// <param name="answer">Null if the server has not answered.</param>
        /// <param name="player">The name of the player, without the tag. Null if they have none.</param>
        public void Show(CloudMessage answer, Progress progress, string player)
        {
            bool isShown = progress.Ranking == RankingChoice.Shown;
            message.Set(
                answer == null ? "ranking.sin_conexion"
                : progress.IsTampered ? "ranking.bloqueado"
                : player == null ? "ranking.sin_nombre"
                : !isShown ? "ranking.oculto"
                : answer.place > 0 ? "ranking.detalle"
                : progress.Best == null ? "ranking.sin_partida"
                : "ranking.fuera");
            choice.gameObject.SetActive(answer != null && (!progress.IsTampered || isShown && player != null));
            choice.SetText(player == null ? "jugador.elegir" : isShown ? "ranking.quitar" : "ranking.aparecer");
            Show(answer?.top ?? new RankedPlayer[0], answer?.place ?? 0, player);
        }

        private void Show(RankedPlayer[] top, int place, string player)
        {
            while (rowList.Count < First)
                rowList.Add(Instantiate(rowPrefab, rows));
            for (int i = 0; i < First; i++)
                if (i < top.Length)
                    rowList[i].Show(i + 1, string.IsNullOrEmpty(top[i].name) ? Texts.Get("ranking.anonimo") : top[i].name, top[i].you);
                else
                    rowList[i].Show(i + 1, "", false);
            ownRow.gameObject.SetActive(place > First);
            if (place <= First)
                return;
            if (own == null)
                own = Instantiate(rowPrefab, ownRow);
            own.Show(place, player, true);
        }
    }
}
