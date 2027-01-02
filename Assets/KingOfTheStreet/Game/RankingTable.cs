using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>The first ones and, under them, the player if they are not there. The ranking and the events share it.</summary>
    public sealed class RankingTable : MonoBehaviour
    {
        private const int First = 5;

        [Tooltip("The first ones are created inside.")]
        [SerializeField] private Transform rows;
        [Tooltip("The player, when they are not among the first ones.")]
        [SerializeField] private Transform ownRow;
        [SerializeField] private RankingRow rowPrefab;

        private readonly List<RankingRow> rowList = new List<RankingRow>();
        private RankingRow own;

        public void Clear() => Show(null, null, 0, 0, 0, 0, null);

        /// <param name="top">Null for none.</param>
        /// <param name="place">That of the player, or zero. What follows is theirs too.</param>
        /// <param name="player">The name of the player, without the tag. Null if they have none.</param>
        public void Show(GameData data, RankedPlayer[] top, int place, int waves, long points, int anonymous, string player)
        {
            int count = top?.Length ?? 0;
            while (rowList.Count < First)
                rowList.Add(Instantiate(rowPrefab, rows));
            for (int i = 0; i < First; i++)
                if (i < count)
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
            own.Show(place, NameOf(player, anonymous), true);
            ShowRun(own, data, waves, points);
        }

        private static string NameOf(string player, int anonymous) => anonymous > 0 ? Texts.Get("ranking.anonimo", anonymous) : player;

        private static void ShowRun(RankingRow row, GameData data, int waves, long points)
        {
            (PhaseData phase, int wave) = data.PhaseOf(waves);
            row.ShowRun(phase, wave, points);
        }
    }
}
