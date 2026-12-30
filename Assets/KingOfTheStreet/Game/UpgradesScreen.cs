using System;
using System.Collections.Generic;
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
    public sealed class UpgradesScreen : MonoBehaviour
    {
        [Serializable]
        private sealed class Branch
        {
            public string id;
            [Tooltip("Covers its place in the troops that do not have it yet.")]
            public GameObject missing;
        }

        [Serializable]
        private sealed class Line
        {
            [Tooltip("The upgrades that it leads to. It lights up when the player has any of them.")]
            public string[] ids;
            public Image[] parts;
        }

        [Serializable]
        private sealed class ExperienceButton
        {
            public TextButton button;
            public int points;
        }

        [SerializeField] private LocalizedText title;
        [Tooltip("Holds the money, which only shows during a run.")]
        [SerializeField] private GameObject moneyCard;
        [SerializeField] private LocalizedText money;
        [SerializeField] private LocalizedText experience;
        [Tooltip("The tabs are created inside, one for each troop of balance.json.")]
        [SerializeField] private Transform tabs;
        [SerializeField] private UpgradeTab tabPrefab;
        [SerializeField] private UpgradeCard[] cards;
        [SerializeField] private Branch[] branches;

        [Header("Lines between the upgrades")]
        [SerializeField] private Line[] lines;
        [SerializeField] private Color reachedLine = Color.white;
        [SerializeField] private Color otherLine = Color.white;

        [Header("Development")]
        [Tooltip("Holds the buttons that change the experience. They never show in the final game.")]
        [SerializeField] private GameObject devButtons;
        [SerializeField] private ExperienceButton[] experienceButtons;

        private readonly List<UpgradeTab> tabList = new List<UpgradeTab>();
        private GameData data;
        private Catalog catalog;
        private Progress progress;
        private TroopData type;
        private GameSession session;
        private Troop troop;
        private Action save;
        /// <summary>Unlocking spends what may have taken many runs, so it asks for a second click.</summary>
        private UpgradeData confirming;

        public bool IsOpen => gameObject.activeSelf;

        public void Init(GameData newData, Catalog newCatalog, Action newSave)
        {
            save = newSave;
            data = newData;
            catalog = newCatalog;
            type = data.troops[0];
            foreach (TroopData item in data.troops)
            {
                UpgradeTab tab = Instantiate(tabPrefab, tabs);
                tab.Init(item, catalog.CatOf(item.id).Plain, catalog.CardColorOf(item.id), () =>
                {
                    type = item;
                    Refresh();
                });
                tabList.Add(tab);
            }
            foreach (UpgradeCard card in cards)
                card.Button.onClick.AddListener(() => Click(UpgradeOf(card)));

            devButtons.SetActive(Debug.isDebugBuild);
            foreach (ExperienceButton item in experienceButtons)
            {
                item.button.Set("desarrollo.experiencia", () => ChangeProgress(() => progress.Add(type.id, item.points)));
                item.button.SetText("desarrollo.experiencia", item.points);
            }
        }

        /// <summary>Every type of troop.</summary>
        public void Open(Progress currentProgress)
        {
            progress = currentProgress;
            session = null;
            troop = null;
            Refresh();
            gameObject.SetActive(true);
        }

        /// <summary>One troop of a run.</summary>
        public void Open(GameSession currentSession, Troop chosen)
        {
            progress = currentSession.Progress;
            session = currentSession;
            troop = chosen;
            type = chosen.Type;
            Refresh();
            gameObject.SetActive(true);
        }

        public void Close() => gameObject.SetActive(false);

        /// <summary>Only for development.</summary>
        public void ResetExperience() => ChangeProgress(() => progress.Reset(type.id));

        private void ChangeProgress(Action change)
        {
            change();
            save();
            Refresh();
        }

        private void Click(UpgradeData upgrade)
        {
            if (StateOf(upgrade) == UpgradeState.Available)
                session.Upgrade(troop, upgrade);
            else if (confirming != upgrade)
            {
                Refresh(upgrade);
                return;
            }
            else if (progress.Unlock(type, upgrade))
                save();
            Refresh();
        }

        private void Refresh(UpgradeData toConfirm = null)
        {
            confirming = toConfirm;
            title.Set(troop == null ? "menu.mejoras" : type.nameKey);
            foreach (UpgradeTab tab in tabList)
            {
                tab.IsChosen = tab.Type == type;
                // With one troop of a run, only its type stays.
                tab.gameObject.SetActive(troop == null || tab.Type == type);
            }
            moneyCard.SetActive(troop != null);
            if (troop != null)
                money.Set("hud.cifra", session.Money);
            experience.Set("tropa.experiencia", progress.ExperienceOf(type.id));

            foreach (UpgradeCard card in cards)
            {
                UpgradeData upgrade = UpgradeOf(card);
                card.gameObject.SetActive(upgrade != null);
                if (upgrade == null)
                    continue;
                (UpgradeLook look, string text) = LookOf(upgrade);
                card.Show(catalog.CatOf(type.id).PictureOf(upgrade), catalog.CardColorOf(type.id), UpgradeTexts.Describe(data, upgrade),
                    look, text, (float)progress.ExperienceOf(type.id) / type.ExperienceFor(upgrade.tier), confirming == upgrade);
            }
            foreach (Line line in lines)
            {
                bool isReached = type.upgrades.Any(u => Array.IndexOf(line.ids, u.Id) >= 0 && IsReached(u));
                foreach (Image part in line.parts)
                    part.color = isReached ? reachedLine : otherLine;
            }
            foreach (Branch branch in branches)
                branch.missing.SetActive(!type.upgrades.Any(u => u.branch == branch.id));
        }

        private UpgradeData UpgradeOf(UpgradeCard card) => Array.Find(type.upgrades, u => u.Id == card.Id);

        private UpgradeState StateOf(UpgradeData upgrade)
        {
            if (troop != null)
                return session.StateOf(troop, upgrade);
            return progress.IsUnlocked(type, upgrade) ? UpgradeState.NeedsPrevious : UpgradeState.Locked;
        }

        // A troop can have upgrades that are locked again, if the experience was reset during the run.
        private bool CanUnlock(UpgradeData upgrade) =>
            StateOf(upgrade) is UpgradeState.Locked or UpgradeState.Bought && progress.CanUnlock(type, upgrade);

        /// <summary>Whether the troop has it or, outside a run, the player has unlocked it.</summary>
        private bool IsReached(UpgradeData upgrade) =>
            troop != null ? StateOf(upgrade) == UpgradeState.Bought : progress.IsUnlocked(type, upgrade);

        private (UpgradeLook look, string text) LookOf(UpgradeData upgrade)
        {
            int experienceCost = type.ExperienceFor(upgrade.tier);
            if (CanUnlock(upgrade))
                return (UpgradeLook.Action, Texts.Get(confirming == upgrade ? "mejora.confirmar" : "mejora.canjear", experienceCost));
            switch (StateOf(upgrade))
            {
                case UpgradeState.Bought: return (UpgradeLook.Done, Texts.Get("mejora.comprada"));
                case UpgradeState.Closed: return (UpgradeLook.Locked, Texts.Get("mejora.cerrada"));
                case UpgradeState.Available: return (UpgradeLook.Action, Texts.Get("mejora.comprar", upgrade.cost));
                case UpgradeState.Locked:
                    return progress.FollowsUnlocked(type, upgrade)
                        ? (UpgradeLook.Saving, Texts.Get("mejora.experiencia", progress.ExperienceOf(type.id), experienceCost))
                        : (UpgradeLook.Locked, Texts.Get("mejora.falta_anterior"));
                default:
                    return troop == null
                        ? (UpgradeLook.Done, Texts.Get("mejora.desbloqueada"))
                        : (UpgradeLook.Plain, Texts.Get("mejora.precio", upgrade.cost));
            }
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
