using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Chooses the type of troop whose upgrades show.</summary>
    public sealed class UpgradeTab : MonoBehaviour
    {
        [SerializeField] private Button button;
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText title;
        [Tooltip("The frame of the chosen one.")]
        [SerializeField] private GameObject selection;

        public TroopData Type { get; private set; }

        public bool IsChosen
        {
            set => selection.SetActive(value);
        }

        public void Init(TroopData type, Sprite sprite, Color color, UnityAction onClick)
        {
            Type = type;
            name = type.id;
            portrait.color = color;
            picture.sprite = sprite;
            title.Set(type.nameKey);
            button.onClick.AddListener(onClick);
        }
    }
}
