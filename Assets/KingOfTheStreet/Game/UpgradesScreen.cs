using System;
using System.Linq;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// The tree of upgrades. It shows each type of troop, where experience unlocks upgrades for good, or the tree of
    /// one troop of a run, where the unlocked ones are also bought for it.
    /// </summary>
    public sealed class UpgradesScreen
    {
        private const float CardWidth = 320f;
        private const float CardHeight = 200f;
        private const float ColumnGap = 30f;
        private const float RowGap = 14f;
        private const float TreeTop = 240f;
        private const float LineWidth = 8f;

        private static readonly string[] Branches = { "a", "b", "c" };
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Color Bought = new Color(0.72f, 0.92f, 0.62f);
        private static readonly Color Reachable = Color.white;
        private static readonly Color Unreachable = new Color(0.8f, 0.77f, 0.74f);

        private readonly Transform canvas;
        private readonly GameData data;
        private readonly Action save;
        private GameObject root;
        private Progress progress;
        private TroopData type;
        private GameSession session;
        private Troop troop;
        /// <summary>Unlocking spends what may have taken many runs, so it asks for a second click.</summary>
        private UpgradeData confirming;

        public UpgradesScreen(Transform canvas, GameData data, Action save)
        {
            this.canvas = canvas;
            this.data = data;
            this.save = save;
            type = data.troops[0];
        }

        public bool IsOpen => root != null;

        /// <summary>Every type of troop.</summary>
        public void Open(Progress currentProgress)
        {
            progress = currentProgress;
            session = null;
            troop = null;
            Build();
        }

        /// <summary>One troop of a run.</summary>
        public void Open(GameSession currentSession, Troop chosen)
        {
            progress = currentSession.Progress;
            session = currentSession;
            troop = chosen;
            type = chosen.Type;
            Build();
        }

        public void Close()
        {
            if (root != null)
                UnityEngine.Object.Destroy(root);
            root = null;
            confirming = null;
        }

        private void Build(UpgradeData toConfirm = null)
        {
            Close();
            confirming = toConfirm;
            RectTransform shade = UiFactory.Shade("Upgrades", canvas);
            root = shade.gameObject;
            RectTransform panel = UiFactory.Box("Panel", shade, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1800f, 1000f));
            UiFactory.Panel(panel, UiFactory.Cream);

            UiFactory.Localized(UiFactory.Box("Title", panel, Top, new Vector2(0f, -20f), new Vector2(900f, 80f)),
                54, UiFactory.Ink, troop == null ? "menu.mejoras" : type.nameKey);
            if (troop == null)
                AddTabs(panel);
            else
                UiFactory.Localized(UiFactory.Box("Money", panel, Top, new Vector2(0f, -110f), new Vector2(600f, 60f)),
                    38, UiFactory.Brown, "hud.dinero", session.Money);
            UiFactory.Localized(UiFactory.Box("Experience", panel, Top, new Vector2(0f, -188f), new Vector2(900f, 40f)),
                28, UiFactory.Ink, "tropa.experiencia", progress.ExperienceOf(type.id));

            AddLines(panel);
            foreach (UpgradeData upgrade in type.upgrades)
                AddCard(panel, upgrade);
            for (int row = 0; row < Branches.Length; row++)
                if (!HasBranch(row))
                    AddMissingBranch(panel, row);

            UiFactory.TextButton(UiFactory.Box("Back", panel, Top, new Vector2(0f, -900f), new Vector2(420f, 76f)), "menu.volver", Close);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            DevTools.AddExperienceButtons(panel,
                () => ChangeProgress(() => progress.Reset(type.id)),
                () => ChangeProgress(() => progress.Add(type.id, DevTools.Experience)));
#endif
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void ChangeProgress(Action change)
        {
            change();
            save();
            Build();
        }
#endif

        private bool HasBranch(int row) => type.upgrades.Any(u => u.branch == Branches[row]);

        private void AddTabs(Transform panel)
        {
            const float width = 400f, gap = 20f;
            float start = -(data.troops.Length - 1) * (width + gap) / 2f;
            for (int i = 0; i < data.troops.Length; i++)
            {
                TroopData tab = data.troops[i];
                RectTransform box = UiFactory.Box(tab.id, panel, Top, new Vector2(start + i * (width + gap), -105f), new Vector2(width, 76f));
                Button button = UiFactory.Button(box, () =>
                {
                    type = tab;
                    Build();
                });
                button.targetGraphic.color = tab == type ? UiFactory.Orange : Color.white;
                UiFactory.Picture(UiFactory.Box("Picture", box, new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(64f, 64f)), tab.id);
                UiFactory.Localized(UiFactory.Box("Name", box, new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(300f, 60f)),
                    28, UiFactory.Ink, tab.nameKey);
            }
        }

        // The first two tiers stand in the middle row, and each branch has its own.
        private static Vector2 PlaceOf(int tier, int row) => new Vector2(
            40f + (tier - 1) * (CardWidth + ColumnGap),
            -TreeTop - row * (CardHeight + RowGap));

        private void AddCard(Transform panel, UpgradeData upgrade)
        {
            int row = string.IsNullOrEmpty(upgrade.branch) ? 1 : Array.IndexOf(Branches, upgrade.branch);
            UpgradeState state = troop != null
                ? session.StateOf(troop, upgrade)
                : progress.IsUnlocked(type, upgrade) ? UpgradeState.NeedsPrevious : UpgradeState.Locked;
            // A troop can have upgrades that are locked again, if the experience was reset during the run.
            bool canUnlock = (state == UpgradeState.Locked || state == UpgradeState.Bought) && progress.CanUnlock(type, upgrade);

            RectTransform box = UiFactory.Box(upgrade.Id, panel, TopLeft, PlaceOf(upgrade.tier, row), new Vector2(CardWidth, CardHeight));
            if (state == UpgradeState.Available)
                UiFactory.Button(box, () =>
                {
                    session.Upgrade(troop, upgrade);
                    Build();
                });
            else if (canUnlock)
                UiFactory.Button(box, () => Unlock(upgrade)).targetGraphic.color = confirming == upgrade ? UiFactory.Orange
                    : state == UpgradeState.Bought ? Bought : Color.white;
            else
                UiFactory.Panel(box, state == UpgradeState.Bought ? Bought
                    : state == UpgradeState.Closed || state == UpgradeState.Locked ? Unreachable : Reachable);

            UiFactory.Picture(UiFactory.Box("Picture", box, TopLeft, new Vector2(12f, -14f), new Vector2(90f, 90f)),
                Art.PictureOf(type, upgrade));
            UiFactory.Localized(UiFactory.Box("Name", box, TopLeft, new Vector2(106f, -12f), new Vector2(200f, 34f)),
                26, UiFactory.Ink, "mejora.nombre", upgrade.Id.ToUpperInvariant());
            UiFactory.Label(UiFactory.Box("Detail", box, TopLeft, new Vector2(106f, -46f), new Vector2(200f, 104f)),
                22, UiFactory.Ink).text = UpgradeTexts.Describe(data, upgrade);
            UiFactory.Label(UiFactory.Box("State", box, new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(290f, 34f)),
                24, state == UpgradeState.Available || canUnlock ? UiFactory.Ink : UiFactory.Brown).text = canUnlock ? UnlockText(upgrade) : StateText(upgrade, state);
        }

        private void Unlock(UpgradeData upgrade)
        {
            if (confirming != upgrade)
            {
                Build(upgrade);
                return;
            }
            if (progress.Unlock(type, upgrade))
                save();
            Build();
        }

        private string StateText(UpgradeData upgrade, UpgradeState state)
        {
            switch (state)
            {
                case UpgradeState.Bought: return Texts.Get("mejora.comprada");
                case UpgradeState.Closed: return Texts.Get("mejora.cerrada");
                case UpgradeState.Available: return Texts.Get("mejora.comprar", upgrade.cost);
                case UpgradeState.Locked: return LockedText(upgrade);
                default: return Texts.Get(troop == null ? "mejora.desbloqueada" : "mejora.precio", upgrade.cost);
            }
        }

        private string UnlockText(UpgradeData upgrade) =>
            Texts.Get(confirming == upgrade ? "mejora.confirmar" : "mejora.canjear", type.ExperienceFor(upgrade.tier));

        private string LockedText(UpgradeData upgrade)
        {
            int cost = type.ExperienceFor(upgrade.tier);
            return progress.ExperienceOf(type.id) < cost
                ? Texts.Get("mejora.experiencia", progress.ExperienceOf(type.id), cost)
                : Texts.Get("mejora.falta_anterior");
        }

        private static void AddMissingBranch(Transform panel, int row)
        {
            RectTransform box = UiFactory.Box("Missing " + Branches[row], panel, TopLeft,
                PlaceOf(UpgradeData.FirstBranchTier, row), new Vector2(3f * CardWidth + 2f * ColumnGap, CardHeight));
            UiFactory.Panel(box, Unreachable);
            UiFactory.Localized(UiFactory.Fill("Text", box), 28, UiFactory.Brown, "mejora.proximamente");
        }

        private static void AddLines(Transform panel)
        {
            float Middle(int row) => PlaceOf(1, row).y - CardHeight / 2f;
            void Line(float x, float y, float width, float height)
            {
                RectTransform line = UiFactory.Box("Line", panel, TopLeft, new Vector2(x, y), new Vector2(width, height));
                line.gameObject.AddComponent<Image>().color = UiFactory.Brown;
            }

            for (int tier = 1; tier < UpgradeData.MaxTier; tier++)
                for (int row = 0; row < Branches.Length; row++)
                    if (row == 1 || tier >= UpgradeData.FirstBranchTier)
                        Line(PlaceOf(tier, row).x + CardWidth, Middle(row) + LineWidth / 2f, ColumnGap, LineWidth);

            float fork = PlaceOf(UpgradeData.FirstBranchTier, 0).x - ColumnGap / 2f;
            Line(fork - LineWidth / 2f, Middle(0) + LineWidth / 2f, LineWidth, Middle(0) - Middle(2) + LineWidth);
            foreach (int row in new[] { 0, 2 })
                Line(fork, Middle(row) + LineWidth / 2f, ColumnGap / 2f, LineWidth);
        }
    }

    /// <summary>Puts upgrades and abilities into words, with the numbers of the balance file.</summary>
    public static class UpgradeTexts
    {
        public static string Describe(GameData data, UpgradeData upgrade)
        {
            StatChange ability = Array.Find(upgrade.changes, c => c.stat == nameof(TroopData.ability));
            if (ability != null)
                return Describe(Array.Find(data.abilities, a => a.id == ability.text));
            return Texts.Get(upgrade.textKey, upgrade.changes.Select(c => (object)c.value).ToArray());
        }

        private static string Describe(AbilityData ability) => Texts.Get(ability.nameKey) + ". " +
            Texts.Get(ability.textKey, ability.damage, ability.cooldown, ability.markBonus);
    }
}
