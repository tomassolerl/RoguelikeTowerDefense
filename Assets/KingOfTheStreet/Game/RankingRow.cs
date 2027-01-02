using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A player in the ranking: their place, their name, how far they got and their points.</summary>
    public sealed class RankingRow : MonoBehaviour
    {
        [SerializeField] private LocalizedText place;
        [SerializeField] private Text player;
        [SerializeField] private LocalizedText wave;
        [SerializeField] private LocalizedText points;
        [Tooltip("Lights up the row of whoever plays here.")]
        [SerializeField] private Image mark;

        private Font usual;

        public void Show(int newPlace, string newName, bool isMine)
        {
            if (usual == null)
                usual = player.font;
            place.Set("ranking.puesto", newPlace);
            player.text = newName;
            player.font = NameFont.For(newName, usual);
            mark.enabled = isMine;
        }

        /// <param name="phase">Null if nobody is in this place.</param>
        /// <param name="newWave">Of that phase, from 1.</param>
        public void ShowRun(PhaseData phase, int newWave, long newPoints)
        {
            if (phase == null)
            {
                wave.Set(null);
                points.Set(null);
                return;
            }
            wave.Set("estadisticas.ronda_valor", Texts.Get(phase.nameKey), newWave);
            points.Set("ranking.puntos", newPoints);
        }
    }
}
