using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>The type of troop whose upgrades show.</summary>
    public sealed class UpgradeTab : MonoBehaviour
    {
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText title;

        public void Show(TroopData type, Sprite sprite, Color color)
        {
            portrait.color = color;
            picture.sprite = sprite;
            title.Set(type.nameKey);
        }
    }
}
