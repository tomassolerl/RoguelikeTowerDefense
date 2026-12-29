using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>What a troop on the map has, and what can be done with it. It stands to the right of the map.</summary>
    public sealed class TroopPanel
    {
        private const float Width = 320f;

        private static readonly Vector2 Top = new Vector2(0.5f, 1f);

        private readonly GameObject root;
        private readonly Image picture;
        private readonly Text name;
        private readonly Text level;
        private readonly Text details;
        private readonly Button ability;
        private readonly Text abilityLabel;
        private readonly Text sellLabel;

        public TroopPanel(Transform parent, Action useAbility, Action openUpgrades, Action sell)
        {
            RectTransform box = UiFactory.Box("Troop", parent, new Vector2(1f, 1f), new Vector2(-10f, -Hud.TopHeight - 5f), new Vector2(Width, 720f));
            UiFactory.Panel(box, UiFactory.Cream);
            root = box.gameObject;

            picture = UiFactory.Picture(UiFactory.Box("Picture", box, Top, new Vector2(0f, -14f), new Vector2(150f, 150f)), "square");
            name = UiFactory.Label(UiFactory.Box("Name", box, Top, new Vector2(0f, -168f), new Vector2(290f, 44f)), 32, UiFactory.Ink);
            level = UiFactory.Label(UiFactory.Box("Level", box, Top, new Vector2(0f, -212f), new Vector2(290f, 34f)), 24, UiFactory.Brown);
            details = UiFactory.Label(UiFactory.Box("Details", box, Top, new Vector2(0f, -254f), new Vector2(290f, 170f)), 24, UiFactory.Ink);

            abilityLabel = AddButton(box, 0, useAbility, out ability);
            AddButton(box, 1, openUpgrades, out _).gameObject.AddComponent<LocalizedText>().Set("menu.mejoras");
            sellLabel = AddButton(box, 2, sell, out _);
            root.SetActive(false);
        }

        /// <param name="troop">Null hides the panel.</param>
        public void Refresh(GameSession session, Troop troop)
        {
            root.SetActive(troop != null);
            if (troop == null)
                return;

            picture.sprite = Art.Get(Art.PictureOf(troop));
            UiFactory.SetText(name, Texts.Get(troop.Type.nameKey));
            UiFactory.SetText(level, troop.Branch == ""
                ? Texts.Get("tropa.nivel", troop.Level, UpgradeData.MaxTier)
                : Texts.Get("tropa.nivel_rama", troop.Level, UpgradeData.MaxTier, troop.Branch.ToUpperInvariant()));
            UiFactory.SetText(details, Describe(session, troop));
            UiFactory.SetText(sellLabel, Texts.Get("tropa.vender", session.SellValue(troop)));

            AbilityData active = session.AbilityOf(troop);
            ability.gameObject.SetActive(active != null);
            if (active == null)
                return;
            ability.interactable = session.CanUseAbility(troop);
            UiFactory.SetText(abilityLabel, troop.AbilityWait > 0f
                ? Texts.Get("habilidad.espera", Texts.Get(active.nameKey), Mathf.CeilToInt(troop.AbilityWait))
                : Texts.Get("habilidad.usar", Texts.Get(active.nameKey)));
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

        private static Text AddButton(Transform parent, int index, Action onClick, out Button button)
        {
            RectTransform box = UiFactory.Box("Button", parent, Top, new Vector2(0f, -436f - index * 92f), new Vector2(280f, 80f));
            button = UiFactory.Button(box, () => onClick());
            RectTransform label = UiFactory.Fill("Label", box);
            label.sizeDelta = new Vector2(-24f, -16f);
            return UiFactory.Label(label, 30, UiFactory.Ink);
        }
    }
}
