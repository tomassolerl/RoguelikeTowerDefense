using System;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>The active ability of a cat on the map, in the tab of the abilities. Pressing it uses it.</summary>
    public sealed class AbilityCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [Tooltip("Goes up behind the icon while the ability gets ready. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image charge;
        [SerializeField] private Image icon;
        [Tooltip("Which cat has it.")]
        [SerializeField] private Image cat;
        [Tooltip("The frame that shows while the player chooses where it lands.")]
        [SerializeField] private GameObject selection;
        [SerializeField] private LocalizedText title;
        [SerializeField] private LocalizedText state;

        [Header("While it can be used, and while it cannot")]
        [SerializeField] private Color available = Color.white;
        [SerializeField] private Color unavailable = Color.white;
        [SerializeField] private Color unavailableIcon = Color.white;

        private Catalog catalog;
        private Troop troop;

        /// <param name="use">Receives the cat that the card shows when the player presses it.</param>
        public void Init(Catalog newCatalog, Action<Troop> use)
        {
            catalog = newCatalog;
            button.onClick.AddListener(() => use(troop));
        }

        /// <param name="newTroop">A cat on the map that has an ability.</param>
        /// <param name="isAiming">Whether the player is choosing where this one lands.</param>
        public void Refresh(GameSession session, Troop newTroop, bool isAiming)
        {
            AbilityData ability = session.AbilityOf(newTroop);
            if (troop != newTroop)
            {
                troop = newTroop;
                name = ability.id;
                title.Set(ability.nameKey);
                icon.sprite = catalog.AbilityIconOf(ability.id);
                cat.sprite = catalog.CatOf(troop.Type.id).PictureOf(troop);
                charge.color = catalog.CardColorOf(troop.Type.id);
            }

            bool canUse = session.CanUseAbility(troop);
            button.interactable = canUse;
            background.color = canUse ? available : unavailable;
            icon.color = canUse ? Color.white : unavailableIcon;
            selection.SetActive(isAiming);
            // It is only full when the player can use it, so that it never looks ready before.
            float left = Mathf.Clamp01(troop.AbilityWait / ability.cooldown);
            charge.gameObject.SetActive(canUse || left > 0f && left < 1f);
            charge.rectTransform.anchorMax = new Vector2(1f, 1f - left);

            // A boss is too near. The wait has stopped, so its seconds would mislead.
            if (session.IsSilenced(troop))
                state.Set("habilidades.bloqueada");
            else if (troop.AbilityWait > 0f)
                state.Set("habilidades.segundos", Mathf.CeilToInt(troop.AbilityWait));
            else
                state.Set(canUse ? "habilidades.lista" : "habilidades.no_disponible");
        }
    }
}
