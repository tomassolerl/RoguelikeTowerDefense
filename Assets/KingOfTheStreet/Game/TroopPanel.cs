using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>What a troop on the map has, and what can be done with it. It stands to the right of the map.</summary>
    public sealed class TroopPanel : MonoBehaviour
    {
        [Tooltip("Behind the cat. It takes the colour that the Catalog gives to the cat.")]
        [SerializeField] private Image portrait;
        [SerializeField] private Image picture;
        [SerializeField] private Text title;
        [Tooltip("What fills each of the steps, from the first upgrade to the last.")]
        [SerializeField] private GameObject[] levelSteps;
        [SerializeField] private Text level;

        [Header("Details. The row of each one hides when the troop does not have it")]
        [SerializeField] private Text damage;
        [SerializeField] private Text slow;
        [SerializeField] private Text attackSpeed;
        [SerializeField] private Text range;
        [SerializeField] private Text experience;

        [Header("Ability")]
        [SerializeField] private Button ability;
        [SerializeField] private Image abilityBackground;
        [SerializeField] private Sprite abilityReady;
        [SerializeField] private Sprite abilityWaiting;
        [SerializeField] private Text abilityLabel;
        [SerializeField] private Color abilityReadyText = Color.black;
        [SerializeField] private Color abilityWaitingText = Color.white;

        [Header("Sale")]
        [SerializeField] private Text sellLabel;

        private Catalog catalog;
        private Button sell;

        public void Init(Catalog newCatalog)
        {
            catalog = newCatalog;
            sell = sellLabel.GetComponentInParent<Button>(true);
        }

        /// <param name="troop">Null hides the panel.</param>
        public void Refresh(GameSession session, Troop troop)
        {
            gameObject.SetActive(troop != null);
            if (troop == null)
                return;

            picture.sprite = catalog.CatOf(troop.Type.id).PictureOf(troop);
            portrait.color = catalog.CardColorOf(troop.Type.id);
            title.text = Texts.Get(troop.Type.nameKey);
            for (int i = 0; i < levelSteps.Length; i++)
                levelSteps[i].SetActive(i < troop.Level);
            level.text = troop.Branch == ""
                ? Texts.Get("tropa.nivel", troop.Level, UpgradeData.MaxTier)
                : Texts.Get("tropa.nivel_rama", troop.Level, UpgradeData.MaxTier, troop.Branch.ToUpperInvariant());
            Describe(session, troop);
            // A boss carries it, and nobody can sell it until it is back.
            sell.interactable = !troop.IsCaught;
            sellLabel.text = troop.IsCaught ? Texts.Get("tropa.en_la_red") : Texts.Get("tropa.vender", session.SellValue(troop));

            AbilityData active = session.AbilityOf(troop);
            ability.gameObject.SetActive(active != null);
            if (active == null)
                return;
            bool canUse = session.CanUseAbility(troop);
            ability.interactable = canUse;
            abilityBackground.sprite = canUse ? abilityReady : abilityWaiting;
            abilityLabel.color = canUse ? abilityReadyText : abilityWaitingText;
            // A boss is too near. The wait has stopped, so its seconds would mislead.
            abilityLabel.text = session.IsSilenced(troop) ? Texts.Get("habilidad.bloqueada") : troop.AbilityWait > 0f
                ? Texts.Get("habilidad.espera", Texts.Get(active.nameKey), Mathf.CeilToInt(troop.AbilityWait))
                : Texts.Get("habilidad.usar", Texts.Get(active.nameKey));
        }

        private void Describe(GameSession session, Troop troop)
        {
            TroopData values = troop.Data;
            ShowDetail(damage, values.damage <= 0f ? "" : values.ramp > 0f
                ? Texts.Get("tropa.dano_sube", values.damage, Round(values.damage * (1f + values.rampMax)))
                : Texts.Get("tropa.dano", values.damage));
            ShowDetail(slow, values.slow > 0f ? Texts.Get("tropa.ralentiza", values.slow, values.slowTime) : "");
            ShowDetail(attackSpeed, values.IsSupport
                ? Texts.Get("tropa.ritmo", values.haste)
                : Texts.Get("tropa.velocidad", Round(values.attackInterval / (1f + session.HasteOf(troop)))));
            bool inDust = session.IsInDust(troop);
            ShowDetail(range, session.ReachesWholeMap(values) && !inDust ? Texts.Get("tropa.alcance_total") :
                Texts.Get(values.rolls ? inDust ? "tropa.recorrido_polvo" : "tropa.recorrido" : inDust ? "tropa.alcance_polvo" : "tropa.alcance",
                    Round(values.range + session.RangeChangeOf(troop))));
            ShowDetail(experience, Texts.Get("tropa.experiencia", session.Progress.ExperienceOf(troop.Type.id)));
        }

        private static double Round(float value) => System.Math.Round(value, 2);

        // The label is inside its row, next to the icon.
        private static void ShowDetail(Text label, string text)
        {
            label.text = text;
            label.transform.parent.gameObject.SetActive(text != "");
        }
    }
}
