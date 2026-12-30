using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Every cat that the player has, and the places of the ones still to come. Each cat opens its upgrades.</summary>
    public sealed class CollectionScreen : MonoBehaviour
    {
        [Tooltip("The cards are created inside, one for each troop of balance.json and then the locked ones.")]
        [SerializeField] private Transform cards;
        [SerializeField] private CollectionCard cardPrefab;
        [Tooltip("Cats that the game does not have yet. They show as a silhouette with a padlock.")]
        [SerializeField, Min(0)] private int lockedCats;

        private readonly List<CollectionCard> cardList = new List<CollectionCard>();
        private Progress progress;

        public bool IsOpen => gameObject.activeSelf;

        public void Init(GameData data, Catalog catalog, Progress newProgress, Action<TroopData> onPick)
        {
            progress = newProgress;
            foreach (TroopData type in data.troops)
            {
                CollectionCard card = Instantiate(cardPrefab, cards);
                card.Init(type, catalog.CatOf(type.id).Plain, catalog.CardColorOf(type.id), () => onPick(type));
                cardList.Add(card);
            }
            for (int i = 0; i < lockedCats; i++)
                Instantiate(cardPrefab, cards).InitLocked();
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
                card.Refresh(progress);
        }
    }
}
