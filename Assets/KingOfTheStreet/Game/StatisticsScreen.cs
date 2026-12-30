using System;
using System.Collections.Generic;
using System.Linq;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// What the player has done in all of their runs, in four parts. The cats open how many times each upgrade was bought. The
    /// buttons of the scene call its public methods.
    /// </summary>
    public sealed class StatisticsScreen : MonoBehaviour
    {
        [Tooltip("The frame around the part that shows. It moves to its button.")]
        [SerializeField] private RectTransform selection;
        [Tooltip("The buttons of the four parts: general, cats, enemies and bosses.")]
        [SerializeField] private RectTransform[] tabs;
        [Tooltip("The line over the cards.")]
        [SerializeField] private LocalizedText summary;

        [Header("General")]
        [Tooltip("The rows are created inside.")]
        [SerializeField] private Transform rows;
        [SerializeField] private StatisticsRow rowPrefab;

        [Header("Cats, enemies and bosses")]
        [SerializeField] private ScrollRect scroll;
        [Tooltip("The cards are created inside.")]
        [SerializeField] private Transform cards;
        [SerializeField] private StatisticsCard cardPrefab;

        [Header("Upgrades of a cat")]
        [Tooltip("In columns: the cat and its common upgrades, and then each branch.")]
        [SerializeField] private Transform upgradeCards;

        private readonly List<StatisticsRow> rowList = new List<StatisticsRow>();
        private readonly List<StatisticsCard> cardList = new List<StatisticsCard>();
        private readonly List<StatisticsCard> upgradeList = new List<StatisticsCard>();
        private GameData data;
        private Catalog catalog;
        private Progress progress;
        /// <summary>Whether it shows the upgrades of a cat, from which the player goes back to all of them.</summary>
        private bool isInCat;

        public bool IsOpen => gameObject.activeSelf;

        private Statistics Counts => progress.Statistics;

        public void Init(GameData newData, Catalog newCatalog, Progress newProgress)
        {
            data = newData;
            catalog = newCatalog;
            progress = newProgress;
        }

        public void Open()
        {
            // The cards need to be awake to change.
            gameObject.SetActive(true);
            ShowGeneral();
        }

        public void Close() => gameObject.SetActive(false);

        public void GoBack()
        {
            if (isInCat)
                ShowCats();
            else
                Close();
        }

        public void ShowGeneral()
        {
            ShowPart(0, rows);
            summary.Set(null);
            int used = 0;
            StatisticsRow Next(string titleCode, params object[] args)
            {
                if (used == rowList.Count)
                    rowList.Add(Instantiate(rowPrefab, rows));
                rowList[used].Title.Set(titleCode, args);
                return rowList[used++];
            }

            Next("estadisticas.partidas").Figure.Set("hud.cifra", Counts.Runs);
            foreach (PhaseData phase in data.phases)
                Next("estadisticas.fase_superada", Texts.Get(phase.nameKey)).Figure.Set("hud.cifra", Counts.ClearedOf(phase));
            LocalizedText farthest = Next("estadisticas.ronda").Figure;
            PhaseData last = data.phases.Append(data.endless.phase).FirstOrDefault(p => p.id == Counts.FarthestPhase);
            if (last == null)
                farthest.Set("estadisticas.ninguna");
            else
                farthest.Set("estadisticas.ronda_valor", Texts.Get(last.nameKey), Counts.FarthestWave);
        }

        public void ShowCats()
        {
            ShowPart(1, scroll.transform);
            summary.Set("estadisticas.pulsa_gato");
            StatisticsCard[] all = Cards(cardList, cards, data.troops.Length);
            for (int i = 0; i < all.Length; i++)
            {
                TroopData type = data.troops[i];
                if (progress.Has(type))
                    ShowCat(all[i], type, () => ShowUpgrades(type));
                else
                    all[i].ShowLocked(Texts.Get("estadisticas.por_descubrir"));
            }
        }

        private void ShowCat(StatisticsCard card, TroopData type, UnityEngine.Events.UnityAction onClick) =>
            card.Show(catalog.CatOf(type.id).Plain, catalog.CardColorOf(type.id), Texts.Get(type.nameKey), "estadisticas.colocado",
                Counts.PlacedOf(type), "", onClick);

        private void ShowUpgrades(TroopData type)
        {
            ShowPart(1, upgradeCards);
            isInCat = true;
            summary.Set("estadisticas.compradas");
            UpgradeData[] upgrades = type.upgrades.OrderBy(u => u.branch ?? "", StringComparer.Ordinal).ThenBy(u => u.tier).ToArray();
            StatisticsCard[] all = Cards(upgradeList, upgradeCards, upgrades.Length + 1);
            ShowCat(all[0], type, null);
            for (int i = 0; i < upgrades.Length; i++)
                all[i + 1].Show(catalog.CatOf(type.id).PictureOf(upgrades[i]), catalog.CardColorOf(type.id),
                    Texts.Get("mejora.nombre", upgrades[i].Id.ToUpperInvariant()), "estadisticas.comprada", Counts.BoughtOf(type, upgrades[i]),
                    UpgradeTexts.Describe(data, upgrades[i]));
        }

        public void ShowEnemies() => ShowWeakened(2, "estadisticas.total_enemigos",
            data.CommonEnemies().SelectMany(e => data.VariantsOf(e).Prepend(null).Select(v => (e, v))).ToArray());

        public void ShowBosses() => ShowWeakened(3, "estadisticas.total_jefes",
            data.Bosses().Select(b => (b, (VariantData)null)).ToArray(), true);

        /// <summary>The ones that the player has not discovered do not say who they are.</summary>
        /// <param name="areBosses">It counts all the kinds of each one together, and seeing it is enough to discover it.</param>
        private void ShowWeakened(int part, string totalCode, (EnemyData enemy, VariantData variant)[] kinds, bool areBosses = false)
        {
            int CountOf(EnemyData enemy, VariantData variant) => areBosses ? Counts.WeakenedOf(enemy) : Counts.WeakenedOf(enemy, variant);

            ShowPart(part, scroll.transform);
            summary.Set(totalCode, kinds.Sum(k => CountOf(k.enemy, k.variant)));
            StatisticsCard[] all = Cards(cardList, cards, kinds.Length);
            for (int i = 0; i < kinds.Length; i++)
            {
                (EnemyData enemy, VariantData variant) = kinds[i];
                Sprite picture = catalog.EnemyOf(enemy.id).PictureOf(variant);
                if (!(areBosses ? progress.HasDiscoveredBoss(enemy) : progress.HasDiscovered(enemy, variant)))
                {
                    all[i].ShowLocked(Texts.Get("estadisticas.por_descubrir"), picture);
                    continue;
                }
                string enemyName = Texts.Get(enemy.nameKey);
                all[i].Show(picture, null, variant == null ? enemyName : Texts.Get(variant.nameKey, enemyName),
                    "estadisticas.debilitado", CountOf(enemy, variant));
            }
        }

        private void ShowPart(int part, Transform content)
        {
            isInCat = false;
            selection.position = tabs[part].position;
            rows.gameObject.SetActive(content == rows);
            scroll.gameObject.SetActive(content == scroll.transform);
            upgradeCards.gameObject.SetActive(content == upgradeCards);
            scroll.verticalNormalizedPosition = 1f;
        }

        /// <summary>The cards stay from one part to the next. The ones that are not needed hide.</summary>
        private StatisticsCard[] Cards(List<StatisticsCard> list, Transform parent, int needed)
        {
            while (list.Count < needed)
                list.Add(Instantiate(cardPrefab, parent));
            for (int i = 0; i < list.Count; i++)
                list[i].gameObject.SetActive(i < needed);
            return list.Take(needed).ToArray();
        }
    }
}
