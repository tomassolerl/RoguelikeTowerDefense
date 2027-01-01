using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A player in the ranking: their place and their name.</summary>
    public sealed class RankingRow : MonoBehaviour
    {
        [SerializeField] private LocalizedText place;
        [SerializeField] private Text player;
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
    }
}
