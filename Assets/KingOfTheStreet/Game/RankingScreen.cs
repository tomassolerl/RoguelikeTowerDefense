using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Who has got furthest in the world: the first ones and, under them, the player if they are not there.</summary>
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
        [Tooltip("Changes between the name of the player and being anonymous.")]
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
            Show(null, new RankedPlayer[0], new CloudMessage(), "");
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
                : progress.Ranking == RankingChoice.NotAsked ? "ranking.sin_elegir"
                : answer.place > 0 ? "ranking.detalle"
                : progress.Best == null ? "ranking.sin_partida"
                : "ranking.fuera");
            choice.gameObject.SetActive(answer != null && !progress.IsTampered);
            choice.SetText(
                player == null ? "jugador.elegir"
                : progress.Ranking == RankingChoice.NotAsked ? "ranking.elegir"
                : progress.Ranking == RankingChoice.WithName ? "ranking.como_anonimo"
                : "ranking.con_nombre");
            Show(data, answer?.top ?? new RankedPlayer[0], answer ?? new CloudMessage(), player);
        }

        private void Show(GameData data, RankedPlayer[] top, CloudMessage mine, string player)
        {
            int place = mine.place;
            while (rowList.Count < First)
                rowList.Add(Instantiate(rowPrefab, rows));
            for (int i = 0; i < First; i++)
                if (i < top.Length)
                {
                    rowList[i].Show(i + 1, NameOf(top[i].name, top[i].anonymous), top[i].you);
                    ShowRun(rowList[i], data, top[i].waves, top[i].points);
                }
                else
                {
                    rowList[i].Show(i + 1, "", false);
                    rowList[i].ShowRun(null, 0, 0);
                }
            ownRow.gameObject.SetActive(place > First);
            if (place <= First)
                return;
            if (own == null)
                own = Instantiate(rowPrefab, ownRow);
            own.Show(place, NameOf(player, mine.anonymous), true);
            ShowRun(own, data, mine.waves, mine.points);
        }

        private static string NameOf(string player, int anonymous) => anonymous > 0 ? Texts.Get("ranking.anonimo", anonymous) : player;

        private static void ShowRun(RankingRow row, GameData data, int waves, long points)
        {
            (PhaseData phase, int wave) = data.PhaseOf(waves);
            row.ShowRun(phase, wave, points);
        }
    }
}
