using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// Says, in a corner of the map, that an enemy comes for the first time, or that a boss has distracted a cat. The run goes on, clicks go through it, and it
    /// goes away by itself. If two things come together, it shows one after the other.
    /// </summary>
    public sealed class EnemyNotice : MonoBehaviour
    {
        [SerializeField] private Image picture;
        [Tooltip("What kind of notice it is.")]
        [SerializeField] private LocalizedText heading;
        [SerializeField] private LocalizedText enemyName;
        [Tooltip("What the enemy does, or what to do with the cat.")]
        [SerializeField] private LocalizedText detail;
        [Tooltip("Fades the whole notice.")]
        [SerializeField] private CanvasGroup group;
        [Tooltip("Seconds that each one stays, and those that it takes to come and to go.")]
        [SerializeField] private float stayTime = 7f;
        [SerializeField] private float fadeTime = 0.25f;

        private readonly Queue<Notice> waiting = new Queue<Notice>();
        private Notice shown;
        private float shownTime;

        private sealed class Notice
        {
            public string Heading;
            public string Name;
            public string Detail;
            public Sprite Sprite;
            /// <summary>Null for one that stays its whole time.</summary>
            public Func<bool> IsUseful;
        }

        /// <summary>The notice of an enemy has just come up.</summary>
        public event Action Shown;

        public void Add(EnemyData enemy, Sprite sprite) =>
            Add(new Notice { Heading = "enemigonuevo.titulo", Name = enemy.nameKey, Detail = enemy.detailKey, Sprite = sprite });

        /// <param name="isStillDistracted">Once it is false, the notice goes away or does not come up.</param>
        public void AddDistraction(Sprite cat, Func<bool> isStillDistracted) =>
            Add(new Notice { Heading = "aviso.titulo", Name = "distraido.titulo", Detail = "distraido.detalle", Sprite = cat, IsUseful = isStillDistracted });

        private void Add(Notice notice)
        {
            waiting.Enqueue(notice);
            if (!gameObject.activeSelf)
                ShowNext();
        }

        /// <summary>Call it each frame in which nothing covers the map, so that the player has time to read it.</summary>
        public void PassTime(float seconds)
        {
            if (!gameObject.activeSelf)
                return;
            shownTime += seconds;
            if (shown.IsUseful != null && !shown.IsUseful())
                shownTime = Mathf.Max(shownTime, stayTime - fadeTime);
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
            while (waiting.Count > 0 && waiting.Peek().IsUseful != null && !waiting.Peek().IsUseful())
                waiting.Dequeue();
            gameObject.SetActive(waiting.Count > 0);
            if (waiting.Count == 0)
                return;
            shown = waiting.Dequeue();
            shownTime = 0f;
            group.alpha = 0f;
            picture.sprite = shown.Sprite;
            heading.Set(shown.Heading);
            enemyName.Set(shown.Name);
            detail.Set(shown.Detail);
            // The boss that distracts a cat already has a sound.
            if (shown.IsUseful == null)
                Shown?.Invoke();
        }
    }
}
