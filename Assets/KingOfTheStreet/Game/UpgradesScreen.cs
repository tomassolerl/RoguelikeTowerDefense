using System;
using System.Linq;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// The tree of upgrades of a type of troop, where experience unlocks them for good. When it opens from one troop of
    /// a run, the unlocked ones are also bought for it.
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
        [Tooltip("Whose upgrades they are.")]
        [SerializeField] private UpgradeTab tab;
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

        private GameData data;
        private Catalog catalog;
        private Progress progress;
        private TroopData type;
        private GameSession session;
        private Troop troop;
        private Action save;
        private GameSound sound;
        /// <summary>Unlocking spends what may have taken many runs, so it asks for a second click.</summary>
        private UpgradeData confirming;

        public bool IsOpen => gameObject.activeSelf;

        public void Init(GameData newData, Catalog newCatalog, Action newSave, GameSound newSound)
        {
            sound = newSound;
            save = newSave;
            data = newData;
            catalog = newCatalog;
            foreach (UpgradeCard card in cards)
                card.Button.onClick.AddListener(() => Click(UpgradeOf(card)));

            ShowDevButtons(true);
            foreach (ExperienceButton item in experienceButtons)
            {
                item.button.Set("desarrollo.experiencia", () => ChangeProgress(() => progress.Add(type.id, item.points)));
                item.button.SetText("desarrollo.experiencia", item.points);
            }
        }

        /// <summary>A type of troop, outside a run.</summary>
        public void Open(Progress currentProgress, TroopData chosen)
        {
            progress = currentProgress;
            session = null;
            troop = null;
            type = chosen;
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

        /// <summary>They only show after pressing Alt + D.</summary>
        public void ShowDevButtons(bool visible) => devButtons.SetActive(visible);

        /// <summary>Only for development.</summary>
        public void ResetExperience() => ChangeProgress(() => progress.Reset(type.id));

        private void ChangeProgress(Action change)
        {
            progress.Tamper();
            change();
            save();
            Refresh();
        }

        private void Click(UpgradeData upgrade)
        {
            if (StateOf(upgrade) == UpgradeState.Available)
            {
                if (session.Upgrade(troop, upgrade))
                    sound.Play(Effect.Upgrade);
            }
            else if (confirming != upgrade)
            {
                Refresh(upgrade);
                return;
            }
            else if (progress.Unlock(type, upgrade))
            {
                save();
                sound.Play(Effect.Upgrade);
            }
            Refresh();
        }

        private void Refresh(UpgradeData toConfirm = null)
        {
            confirming = toConfirm;
            title.Set("menu.mejoras");
            tab.Show(type, catalog.CatOf(type.id).Plain, catalog.CardColorOf(type.id));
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
                (UpgradeLook look, string text, UpgradeCost cost) = LookOf(upgrade);
                card.Show(catalog.CatOf(type.id).PictureOf(upgrade), catalog.CardColorOf(type.id), UpgradeTexts.Describe(data, upgrade),
                    look, text, cost, (float)progress.ExperienceOf(type.id) / type.ExperienceFor(upgrade), confirming == upgrade);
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

        private (UpgradeLook look, string text, UpgradeCost cost) LookOf(UpgradeData upgrade)
        {
            int experienceCost = type.ExperienceFor(upgrade);
            if (CanUnlock(upgrade))
                return (UpgradeLook.Action, Texts.Get(confirming == upgrade ? "mejora.confirmar" : "mejora.canjear", experienceCost), UpgradeCost.Experience);
            switch (StateOf(upgrade))
            {
                case UpgradeState.Bought: return (UpgradeLook.Done, Texts.Get("mejora.comprada"), UpgradeCost.None);
                case UpgradeState.Closed: return (UpgradeLook.Locked, Texts.Get("mejora.cerrada"), UpgradeCost.None);
                case UpgradeState.Taken: return (UpgradeLook.Locked, Texts.Get("mejora.ocupada"), UpgradeCost.None);
                case UpgradeState.Available: return (UpgradeLook.Action, Texts.Get("mejora.comprar", upgrade.cost), UpgradeCost.Money);
                case UpgradeState.Away: return (UpgradeLook.Plain, Texts.Get("tropa.en_la_red"), UpgradeCost.None);
                // Experience does not open it.
                case UpgradeState.Locked when session != null && session.IsEvent:
                    return (UpgradeLook.Locked, Texts.Get("evento.no_disponible"), UpgradeCost.None);
                case UpgradeState.Locked:
                    return progress.FollowsUnlocked(type, upgrade)
                        ? (UpgradeLook.Saving, Texts.Get("mejora.experiencia", progress.ExperienceOf(type.id), experienceCost), UpgradeCost.Experience)
                        : (UpgradeLook.Locked, Texts.Get("mejora.falta_anterior"), UpgradeCost.None);
                default:
                    return troop == null
                        ? (UpgradeLook.Done, Texts.Get("mejora.desbloqueada"), UpgradeCost.None)
                        : (UpgradeLook.Plain, Texts.Get("mejora.precio", upgrade.cost), UpgradeCost.Money);
            }
        }
    }

    /// <summary>Puts upgrades and abilities into words, with the numbers of the balance file.</summary>
    public static class UpgradeTexts
    {
        public static string Describe(GameData data, UpgradeData upgrade)
        {
            StatChange ability = Array.Find(upgrade.changes, c => c.stat == nameof(TroopData.ability));
            string values = string.IsNullOrEmpty(upgrade.textKey) ? "" : Texts.Get(upgrade.textKey, upgrade.changes.Select(c => (object)c.value).ToArray());
            if (ability == null)
                return values;
            string active = Describe(Array.Find(data.abilities, a => a.id == ability.text));
            return values == "" ? active : Texts.Get("mejora.dos_frases", values, active);
        }

        private static string Describe(AbilityData ability) => Texts.Get("mejora.dos_frases", Texts.Get(ability.nameKey),
            Texts.Get(ability.textKey, ability.damage, ability.cooldown, ability.markBonus, ability.back, ability.bossBack, ability.haste, ability.duration));
    }
}
