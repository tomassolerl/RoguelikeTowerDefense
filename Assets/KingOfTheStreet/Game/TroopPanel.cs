using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>What a troop on the map has, and what can be done with it. It stands to the right of the map.</summary>
    public sealed class TroopPanel : MonoBehaviour
    {
        [SerializeField] private Image picture;
        [SerializeField] private Text title;
        [SerializeField] private Text level;
        [SerializeField] private Text details;
        [SerializeField] private Button ability;
        [SerializeField] private Text abilityLabel;
        [SerializeField] private Text sellLabel;

        private Catalog catalog;

        public void Init(Catalog newCatalog) => catalog = newCatalog;

        /// <param name="troop">Null hides the panel.</param>
        public void Refresh(GameSession session, Troop troop)
        {
            gameObject.SetActive(troop != null);
            if (troop == null)
                return;

            picture.sprite = catalog.CatOf(troop.Type.id).PictureOf(troop);
            title.text = Texts.Get(troop.Type.nameKey);
            level.text = troop.Branch == ""
                ? Texts.Get("tropa.nivel", troop.Level, UpgradeData.MaxTier)
                : Texts.Get("tropa.nivel_rama", troop.Level, UpgradeData.MaxTier, troop.Branch.ToUpperInvariant());
            details.text = Describe(session, troop);
            sellLabel.text = Texts.Get("tropa.vender", session.SellValue(troop));

            AbilityData active = session.AbilityOf(troop);
            ability.gameObject.SetActive(active != null);
            if (active == null)
                return;
            ability.interactable = session.CanUseAbility(troop);
            abilityLabel.text = troop.AbilityWait > 0f
                ? Texts.Get("habilidad.espera", Texts.Get(active.nameKey), Mathf.CeilToInt(troop.AbilityWait))
                : Texts.Get("habilidad.usar", Texts.Get(active.nameKey));
        }

        private static string Describe(GameSession session, Troop troop)
        {
            TroopData values = troop.Data;
            var lines = new List<string>();
            if (values.damage > 0f)
                lines.Add(Texts.Get("tropa.dano", values.damage));
            if (values.slow > 0f)
                lines.Add(Texts.Get("tropa.ralentiza", values.slow, values.slowTime));
            lines.Add(Texts.Get("tropa.velocidad", values.attackInterval));
            lines.Add(session.ReachesWholeMap(values) ? Texts.Get("tropa.alcance_total") : Texts.Get("tropa.alcance", values.range));
            lines.Add(Texts.Get("tropa.experiencia", session.Progress.ExperienceOf(troop.Type.id)));
            return string.Join("\n", lines);
        }
    }
}
