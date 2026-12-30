using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>A line of the general statistics: what it is, and its figure.</summary>
    public sealed class StatisticsRow : MonoBehaviour
    {
        [SerializeField] private LocalizedText title;
        [SerializeField] private LocalizedText figure;

        public LocalizedText Title => title;
        public LocalizedText Figure => figure;
    }
}
