using System.Collections;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>An enemy on the map. The size of its prefab is the size it has in the game, before that of its variant.</summary>
    public sealed class EnemyView : MonoBehaviour
    {
        [Tooltip("The same as in balance.json.")]
        [SerializeField] private string id;
        [SerializeField] private SpriteRenderer body;
        [Tooltip("One for each variant that it can have.")]
        [SerializeField] private Picture[] variants;
        [Tooltip("Only for the one with an umbrella: how it looks while it is closed, as plain and as each variant. The other pictures have it open.")]
        [SerializeField] private Picture[] closed;
        [SerializeField] private SpriteRenderer barBack;
        [SerializeField] private SpriteRenderer bar;
        [Tooltip("Shows that a type of cat hurts it more.")]
        [SerializeField] private SpriteRenderer mark;
        [Tooltip("What it shows when it is weakened.")]
        [SerializeField] private SpriteRenderer dizzy;
        [SerializeField] private Color slowed = Color.white;
        [SerializeField] private Color burning = Color.white;
        [SerializeField] private Color wet = Color.white;
        [SerializeField] private Color weakened = Color.white;
        [SerializeField] private float weakenedTime = 0.9f;
        [Tooltip("Cells that it rises when a cat lifts it.")]
        [SerializeField] private float liftHeight = 0.8f;
        [Tooltip("Degrees that it leans to each side while it dances.")]
        [SerializeField] private float danceLean = 16f;
        [Tooltip("Seconds that it shakes when an attack bounces off it, and how much it grows.")]
        [SerializeField] private float joltTime = 0.18f;
        [SerializeField] private float joltGrowth = 0.1f;

        /// <summary>For the marks that it leaves behind when it runs.</summary>
        public SpriteRenderer Body => body;

        private Vector3 size;
        private Vector3 fullBar;
        private Vector3 barPlace;
        private Sprite openPicture;
        /// <summary>Null for the ones without an umbrella.</summary>
        private Sprite closedPicture;
        private float joltLeft;

        public string Id => id;

        /// <param name="variant">Null for the plain enemy.</param>
        public Sprite PictureOf(VariantData variant) => variant == null ? body.sprite : Picture.Find(variants, variant.id, body);

        public void Init(Enemy enemy)
        {
            size = transform.localScale;
            fullBar = bar.transform.localScale;
            barPlace = bar.transform.localPosition;
            if (enemy.Variant != null)
            {
                size *= enemy.Variant.size;
                body.sprite = PictureOf(enemy.Variant);
            }
            openPicture = body.sprite;
            if (closed != null && closed.Length > 0)
                closedPicture = Picture.Find(closed, enemy.Variant == null ? "plain" : enemy.Variant.id, body);
            mark.gameObject.SetActive(false);
            dizzy.gameObject.SetActive(false);
        }

        /// <summary>An attack has just bounced off it.</summary>
        public void Jolt() => joltLeft = joltTime;

        /// <param name="ahead">Where it goes: to the left if it is negative.</param>
        /// <param name="landing">Where it comes down, if it is in the air.</param>
        public void Refresh(Enemy enemy, float ahead, Vector2 landing)
        {
            if (closedPicture != null)
                body.sprite = enemy.HasUmbrella ? openPicture : closedPicture;
            joltLeft = Mathf.Max(0f, joltLeft - Time.deltaTime);
            if (Mathf.Abs(ahead) > 0.01f)
                body.flipX = ahead < 0f;
            float lifted = enemy.LiftProgress;
            transform.localPosition = Vector2.Lerp(BoardView.ToVector(enemy.Position), landing, Mathf.SmoothStep(0f, 1f, lifted)) +
                Vector2.up * (liftHeight * Mathf.Sin(lifted * Mathf.PI));
            transform.localRotation = Quaternion.Euler(0f, 0f, enemy.IsStopped ? danceLean * Mathf.Sin(Time.time * 9f) : 0f);
            transform.localScale = Vector3.Scale(size, new Vector3(1f, 1f + 0.06f * Mathf.Sin(enemy.Distance * 9f), 1f)) *
                (1f + joltGrowth * Mathf.Sin(joltLeft / joltTime * Mathf.PI));
            body.sortingOrder = enemy.FliesHigh || enemy.IsLifted ? BoardView.HighFlyerOrder : BoardView.OrderAt(enemy.Position.Y);
            body.color = (enemy.IsSlowed ? slowed : Color.white) * (enemy.IsBurning ? burning : Color.white) * (enemy.IsWet ? wet : Color.white);
            if (enemy.IsMarked)
                mark.gameObject.SetActive(true);

            float health = enemy.Health / enemy.MaxHealth;
            bool hurt = health < 1f;
            barBack.enabled = hurt;
            bar.enabled = hurt;
            // It empties towards the left.
            bar.transform.localScale = new Vector3(fullBar.x * health, fullBar.y, fullBar.z);
            bar.transform.localPosition = barPlace + Vector3.left * (fullBar.x * (1f - health) / 2f);
        }

        /// <summary>Enemies do not die: they sit dizzy for a moment and fade away.</summary>
        public void Weaken() => StartCoroutine(FadeWeakened());

        private IEnumerator FadeWeakened()
        {
            barBack.gameObject.SetActive(false);
            bar.gameObject.SetActive(false);
            mark.gameObject.SetActive(false);
            dizzy.gameObject.SetActive(true);
            transform.localScale = Vector3.Scale(size, new Vector3(1.05f, 0.8f, 1f));
            for (float t = 0f; t < weakenedTime; t += Time.deltaTime)
            {
                float alpha = Mathf.Clamp01(2f - 2f * t / weakenedTime);
                body.color = new Color(weakened.r, weakened.g, weakened.b, alpha);
                dizzy.color = new Color(1f, 1f, 1f, alpha);
                dizzy.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 14f) * 12f);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
