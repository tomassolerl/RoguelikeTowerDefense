using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// Says, in a corner of the map, that an enemy comes for the first time. The run goes on, clicks go through it, and it
    /// goes away by itself. If two enemies come together, it shows one after the other.
    /// </summary>
    public sealed class EnemyNotice : MonoBehaviour
    {
        [SerializeField] private Image picture;
        [SerializeField] private LocalizedText enemyName;
        [Tooltip("What the enemy does.")]
        [SerializeField] private LocalizedText detail;
        [Tooltip("Fades the whole notice.")]
        [SerializeField] private CanvasGroup group;
        [Tooltip("Seconds that each one stays, and those that it takes to come and to go.")]
        [SerializeField] private float stayTime = 7f;
        [SerializeField] private float fadeTime = 0.25f;

        private readonly Queue<(EnemyData enemy, Sprite sprite)> waiting = new Queue<(EnemyData, Sprite)>();
        private float shownTime;

        /// <summary>One of them has just come up.</summary>
        public event Action Shown;

        public void Add(EnemyData enemy, Sprite sprite)
        {
            waiting.Enqueue((enemy, sprite));
            if (!gameObject.activeSelf)
                ShowNext();
        }

        /// <summary>Call it each frame in which nothing covers the map, so that the player has time to read it.</summary>
        public void PassTime(float seconds)
        {
            if (!gameObject.activeSelf)
                return;
            shownTime += seconds;
            group.alpha = Mathf.Clamp01(Mathf.Min(shownTime, stayTime - shownTime) / fadeTime);
            if (shownTime >= stayTime)
                ShowNext();
        }

        public void Clear()
        {
            waiting.Clear();
            gameObject.SetActive(false);
        }

        private void ShowNext()
        {
            gameObject.SetActive(waiting.Count > 0);
            if (waiting.Count == 0)
                return;
            (EnemyData enemy, Sprite sprite) = waiting.Dequeue();
            shownTime = 0f;
            group.alpha = 0f;
            picture.sprite = sprite;
            enemyName.Set(enemy.nameKey);
            detail.Set(enemy.detailKey);
            Shown?.Invoke();
        }
    }
}
