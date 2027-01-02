using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Every cat that the player has, and the places of the ones still to come. Each cat opens its upgrades.</summary>
    public sealed class CollectionScreen : MonoBehaviour
    {
        [Tooltip("The cards are created inside, one for each troop of balance.json and then the ones to come, up to the places of the Catalog.")]
        [SerializeField] private Transform cards;
        [SerializeField] private CollectionCard cardPrefab;

        private readonly List<CollectionCard> cardList = new List<CollectionCard>();
        private Progress progress;
        private GameData data;
        private Catalog catalog;

        public bool IsOpen => gameObject.activeSelf;

        public void Init(GameData newData, Catalog newCatalog, Progress newProgress, Action<TroopData> onPick, Action<TroopData> onDress)
        {
            progress = newProgress;
            data = newData;
            catalog = newCatalog;
            foreach (TroopData type in data.troops)
            {
                CollectionCard card = Instantiate(cardPrefab, cards);
                card.Init(type, catalog.CardColorOf(type.id), () => onPick(type), () => onDress(type));
                cardList.Add(card);
            }
            for (int i = catalog.CatsToCome(data); i > 0; i--)
                Instantiate(cardPrefab, cards).InitToCome();
        }

        public void Open()
        {
            Refresh();
            gameObject.SetActive(true);
        }

        public void Close() => gameObject.SetActive(false);

        public void Refresh()
        {
            foreach (CollectionCard card in cardList)
                card.Refresh(progress, data, catalog);
        }
    }
}
