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
        [SerializeField] private Image background;
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText title;
        [SerializeField] private Color chosen = Color.white;
        [SerializeField] private Color other = Color.white;

        public TroopData Type { get; private set; }

        public bool IsChosen
        {
            set => background.color = value ? chosen : other;
        }

        public void Init(TroopData type, Sprite sprite, UnityAction onClick)
        {
            Type = type;
            name = type.id;
            picture.sprite = sprite;
            title.Set(type.nameKey);
            button.onClick.AddListener(onClick);
        }
    }
}
