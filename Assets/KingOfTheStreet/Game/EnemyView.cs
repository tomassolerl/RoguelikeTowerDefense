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
        [Tooltip("What makes the picture walk.")]
        [SerializeField] private PuppetView puppet;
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
        [Tooltip("Cells that it jumps when it is weakened, and seconds until it sits.")]
        [SerializeField] private float weakenedJump = 0.22f;
        [SerializeField] private float weakenedFall = 0.28f;
        [Tooltip("How flat a hit leaves it for a moment, and the share of its health that the hit must take.")]
        [SerializeField, Range(0f, 1f)] private float flinch = 0.35f;
        [SerializeField, Range(0f, 1f)] private float flinchDamage = 0.03f;
        [Tooltip("Most strides per second, so that the legs of one that runs can still be seen.")]
        [SerializeField] private float topStrides = 5f;
        [Tooltip("Cells that it rises when a cat lifts it.")]
        [SerializeField] private float liftHeight = 0.8f;
        [Tooltip("Degrees that it leans to each side while it dances.")]
        [SerializeField] private float danceLean = 16f;
        [Tooltip("Seconds that it shakes when an attack bounces off it, and how much it grows.")]
        [SerializeField] private float joltTime = 0.18f;
        [SerializeField] private float joltGrowth = 0.1f;

        [Header("Only for the one that flies at times")]
        [Tooltip("How it looks in the air, as plain and as each variant. Empty for the others.")]
        [SerializeField] private Picture[] flying;
        [Tooltip("What stays on the road while it flies.")]
        [SerializeField] private SpriteRenderer shadow;
        [Tooltip("In cells from where it is on the road.")]
        [SerializeField] private Vector2 shadowPlace;
        [Tooltip("Cells that it rises, and seconds that it takes.")]
        [SerializeField] private float flyHeight = 1f;
        [SerializeField] private float takeOffTime = 0.3f;

        [Header("Only for the happy one")]
        [Tooltip("How it looks when it gets tired and goes home, as plain and as each variant. With them, it never shows flames, marks or stars.")]
        [SerializeField] private Picture[] tired;
        [SerializeField] private float tiredTime = 1.8f;
        [Tooltip("Cells that it walks back before it fades out.")]
        [SerializeField] private float homeDistance = 1.2f;

        [Header("Only for the one that carries a cat in its net")]
        [Tooltip("The cat inside. Its picture changes with the cat.")]
        [SerializeField] private SpriteRenderer captive;
        [Tooltip("Where the cat goes, out of the size of the picture. It points right.")]
        [SerializeField] private Vector2 captivePlace;
        [Tooltip("The front of the net, over the cat, as large as the whole picture.")]
        [SerializeField] private SpriteRenderer net;

        [Header("Only for the one that gets angry")]
        [Tooltip("How much it grows with hardly any health left.")]
        [SerializeField] private float rageGrowth = 0.15f;

        [Header("Only for the ones that stand still")]
        [Tooltip("How it looks while it howls, as plain and as each variant. Empty for the others.")]
        [SerializeField] private Picture[] howling;
        [Tooltip("The same, while it eats.")]
        [SerializeField] private Picture[] eating;
        [Tooltip("The same, once it has dropped its pot.")]
        [SerializeField] private Picture[] angry;

        [Header("Only for the ones that come in a flock")]
        [Tooltip("In cells from the road, one for each of the flock, over and over, so that they do not cover each other.")]
        [SerializeField] private Vector2[] flockPlaces;

        [Header("Only for the one inside a ball")]
        [Tooltip("How it looks without the marks of the ball, as plain and as each variant. Empty for the others.")]
        [SerializeField] private Picture[] inside;
        [Tooltip("Only the marks, with the centre of the ball in the middle.")]
        [SerializeField] private Picture[] shells;
        [Tooltip("What turns, over the enemy and as large as its picture.")]
        [SerializeField] private SpriteRenderer shell;
        [Tooltip("In cells.")]
        [SerializeField] private float ballRadius = 0.4f;

        [Header("Only for the one that goes underground")]
        [Tooltip("The earth that moves over it. Empty for the others.")]
        [SerializeField] private Sprite earth;
        [Tooltip("Size of the earth, out of that of the enemy.")]
        [SerializeField] private float earthSize = 0.6f;

        /// <summary>For the marks that it leaves behind when it runs.</summary>
        public SpriteRenderer Body => body;

        private Vector3 size;
        private Vector3 fullBar;
        private Vector3 barPlace;
        private Sprite openPicture;
        /// <summary>Null for the ones without an umbrella.</summary>
        private Sprite closedPicture;
        private float joltLeft;
        /// <summary>Null for the ones that do not have it.</summary>
        private Sprite flyingPicture;
        private Sprite tiredPicture;
        private Sprite howlingPicture;
        private Sprite eatingPicture;
        private Sprite angryPicture;
        private SpriteRenderer shellView;
        private Vector2 flockPlace;
        /// <summary>How many of a flock have come out, whatever the flock.</summary>
        private static int flockCount;
        private SpriteRenderer shadowView;
        private SpriteRenderer captiveView;
        private SpriteRenderer netView;
        /// <summary>From 0, on the road, to 1.</summary>
        private float rise;
        private float lastDistance;
        private float lastHealth;
        private bool wasLifted;
        /// <summary>When it last landed or was hit, and how flat that leaves it.</summary>
        private float shakenAt = float.MinValue;
        private float shake;

        /// <summary>Seconds until the next stroke behind it, while it hurries.</summary>
        internal float StrokeWait;
        /// <summary>When water last jumped off it.</summary>
        internal float ShrugTime = float.MinValue;

        /// <summary>Whether it came to play, so nothing that looks like a hit is drawn on it.</summary>
        public bool IsHappy => tiredPicture != null;
        /// <summary>Cells over the road, because it flies.</summary>
        public float Height => flyHeight * Mathf.SmoothStep(0f, 1f, rise);

        public string Id => id;

        /// <param name="variant">Null for the plain enemy.</param>
        public Sprite PictureOf(VariantData variant) => variant == null ? body.sprite : Picture.Find(variants, variant.id, body);

        public void Init(Enemy enemy)
        {
            size = transform.localScale;
            lastDistance = enemy.Distance;
            lastHealth = enemy.Health;
            fullBar = bar.transform.localScale;
            barPlace = bar.transform.localPosition;
            if (enemy.Variant != null)
            {
                size *= enemy.Variant.size;
                body.sprite = PictureOf(enemy.Variant);
            }
            openPicture = body.sprite;
            if (closed != null && closed.Length > 0)
                closedPicture = OtherPicture(closed, enemy);
            if (flying != null && flying.Length > 0)
                flyingPicture = OtherPicture(flying, enemy);
            if (tired != null && tired.Length > 0)
                tiredPicture = OtherPicture(tired, enemy);
            if (howling != null && howling.Length > 0)
                howlingPicture = OtherPicture(howling, enemy);
            if (eating != null && eating.Length > 0)
                eatingPicture = OtherPicture(eating, enemy);
            if (angry != null && angry.Length > 0)
                angryPicture = OtherPicture(angry, enemy);
            if (inside != null && inside.Length > 0)
            {
                body.sprite = OtherPicture(inside, enemy);
                shellView = Instantiate(shell, transform);
                shellView.sprite = OtherPicture(shells, enemy);
            }
            if (flockPlaces != null && flockPlaces.Length > 0)
                flockPlace = flockPlaces[flockCount++ % flockPlaces.Length];
            if (shadow != null)
            {
                // Beside it, and not inside, because it stays on the road.
                shadowView = Instantiate(shadow, transform.parent);
                shadowView.enabled = false;
            }
            if (captive != null)
            {
                captiveView = Instantiate(captive, transform);
                netView = Instantiate(net, transform);
                Carry(null);
            }
            mark.gameObject.SetActive(false);
            dizzy.gameObject.SetActive(false);
        }

        private Sprite OtherPicture(Picture[] pictures, Enemy enemy) =>
            Picture.Find(pictures, enemy.Variant == null ? "plain" : enemy.Variant.id, body);

        private void OnDestroy()
        {
            if (shadowView != null)
                Destroy(shadowView.gameObject);
        }

        /// <summary>Shows the cat that it has in its net. Null for none.</summary>
        public void Carry(Sprite cat)
        {
            if (captiveView == null)
                return;
            captiveView.sprite = cat;
            captiveView.enabled = netView.enabled = cat != null;
        }

        /// <summary>An attack has just bounced off it.</summary>
        public void Jolt() => joltLeft = joltTime;

        /// <param name="ahead">Where it goes: to the left if it is negative.</param>
        /// <param name="landing">Where it comes down, if it is in the air.</param>
        public void Refresh(Enemy enemy, float ahead, Vector2 landing)
        {
            if (closedPicture != null)
                body.sprite = enemy.HasUmbrella ? openPicture : closedPicture;
            if (flyingPicture != null)
                body.sprite = enemy.IsFlying ? flyingPicture : openPicture;
            if (howlingPicture != null)
                body.sprite = enemy.IsHowling ? howlingPicture : openPicture;
            if (eatingPicture != null)
                body.sprite = enemy.IsEating ? eatingPicture : enemy.HasLostPot ? angryPicture : openPicture;
            if (earth != null)
                body.sprite = enemy.IsUnderground ? earth : openPicture;
            rise = Mathf.MoveTowards(rise, enemy.IsFlying ? 1f : 0f, Time.deltaTime / takeOffTime);
            joltLeft = Mathf.Max(0f, joltLeft - Time.deltaTime);
            if (Mathf.Abs(ahead) > 0.01f)
                body.flipX = ahead < 0f;
            float lifted = enemy.LiftProgress;
            transform.localPosition = Vector2.Lerp(BoardView.ToVector(enemy.Position), landing, Mathf.SmoothStep(0f, 1f, lifted)) +
                flockPlace + Vector2.up * (liftHeight * Mathf.Sin(lifted * Mathf.PI) + Height);
            transform.localRotation = Quaternion.Euler(0f, 0f, enemy.IsStopped ? danceLean * Mathf.Sin(Time.time * 9f) : 0f);
            Walk(enemy);
            transform.localScale = size *
                (1f + joltGrowth * Mathf.Sin(joltLeft / joltTime * Mathf.PI)) * (1f + rageGrowth * enemy.Rage) *
                (enemy.IsUnderground ? earthSize : 1f);
            body.sortingOrder = enemy.FliesHigh || rise > 0f || enemy.IsLifted ? BoardView.HighFlyerOrder : BoardView.OrderAt(enemy.Position.Y + flockPlace.y);
            body.color = (enemy.IsSlowed ? slowed : Color.white) * (enemy.IsBurning && !IsHappy ? burning : Color.white) * (enemy.IsWet ? wet : Color.white);
            if (enemy.IsUnderground)
                body.color = Color.white;
            if (enemy.IsMarked && !IsHappy)
                mark.gameObject.SetActive(!enemy.IsUnderground);
            PlaceParts(enemy);

            float health = enemy.Health / enemy.MaxHealth;
            bool hurt = health < 1f && !enemy.IsUnderground;
            barBack.enabled = hurt;
            bar.enabled = hurt;
            // It empties towards the left.
            bar.transform.localScale = new Vector3(fullBar.x * health, fullBar.y, fullBar.z);
            bar.transform.localPosition = barPlace + Vector3.left * (fullBar.x * (1f - health) / 2f);
        }

        /// <summary>Its legs follow the road that it covers, so they stop when it does.</summary>
        private void Walk(Enemy enemy)
        {
            float covered = enemy.Distance - lastDistance, health = lastHealth - enemy.Health;
            lastDistance = enemy.Distance;
            lastHealth = enemy.Health;
            float most = topStrides * Time.deltaTime;
            // One that something takes back to another place does not walk there.
            bool walks = covered != 0f && Mathf.Abs(covered) < 0.5f;
            if (walks)
                puppet.State.Strides += Mathf.Clamp(puppet.StridesIn(covered), -most, most);
            puppet.State.Walking = Mathf.MoveTowards(puppet.State.Walking, walks ? 1f : 0f, Time.deltaTime * 6f);

            if (wasLifted && !enemy.IsLifted)
                Shake(1f);
            else if (!IsHappy && health > enemy.MaxHealth * flinchDamage && Time.time - shakenAt > 0.25f)
                Shake(flinch);
            wasLifted = enemy.IsLifted;
            puppet.State.Squash = shake * Puppet.WobbleAt(Time.time - shakenAt);
        }

        private void Shake(float strength)
        {
            shake = strength;
            shakenAt = Time.time;
        }

        /// <summary>The marks of the ball, the shadow and what is in the net.</summary>
        private void PlaceParts(Enemy enemy)
        {
            if (shellView != null)
            {
                // It turns as much as it moves, so the faster it goes, the faster it turns.
                float turn = enemy.Distance / ballRadius * Mathf.Rad2Deg;
                shellView.transform.localRotation = Quaternion.Euler(0f, 0f, body.flipX ? turn : -turn);
                shellView.sortingOrder = body.sortingOrder + 1;
                shellView.color = body.color;
            }
            if (shadowView != null)
            {
                shadowView.enabled = rise > 0f;
                Vector2 place = BoardView.ToVector(enemy.Position) + shadowPlace;
                shadowView.transform.localPosition = place;
                shadowView.sortingOrder = BoardView.OrderAt(place.y) - 1;
            }
            if (captiveView == null)
                return;
            captiveView.flipX = netView.flipX = body.flipX;
            var held = new Vector2(body.flipX ? -captivePlace.x : captivePlace.x, captivePlace.y);
            // The net sways as he walks, and they go with it.
            Vector2 sway = puppet.ShiftAt(held);
            captiveView.transform.localPosition = held + sway;
            netView.transform.localPosition = net.transform.localPosition + (Vector3)sway;
            captiveView.sortingOrder = body.sortingOrder + 1;
            netView.sortingOrder = body.sortingOrder + 2;
        }

        /// <summary>Enemies do not die: they sit dizzy for a moment and fade away. The happy one yawns and goes home.</summary>
        public void Weaken()
        {
            if (shadowView != null)
                shadowView.enabled = false;
            Carry(null);
            if (shellView != null)
            {
                shellView.enabled = false;
                body.sprite = openPicture;
            }
            // Under the ground, what it already had can still weaken it. Then it comes up.
            if (earth != null)
                body.sprite = openPicture;
            StartCoroutine(IsHappy ? GoHome() : FadeWeakened());
        }

        private IEnumerator GoHome()
        {
            barBack.gameObject.SetActive(false);
            bar.gameObject.SetActive(false);
            body.sprite = tiredPicture;
            Vector3 from = transform.localPosition;
            // First it yawns, and then it walks back.
            float side = body.flipX ? 1f : -1f;
            for (float t = 0f; t < tiredTime; t += Time.deltaTime)
            {
                float progress = t / tiredTime, walked = Mathf.Clamp01(progress * 2f - 1f);
                if (walked > 0f)
                    body.flipX = side < 0f;
                puppet.State.Walking = Mathf.Clamp01(walked * 8f);
                puppet.State.Strides += walked > 0f ? 1.6f * Time.deltaTime : 0f;
                puppet.State.Squash = walked > 0f ? 0f : -0.35f * Mathf.Sin(progress * 2f * Mathf.PI);
                transform.localScale = size;
                transform.localPosition = from + Vector3.right * (side * homeDistance * walked);
                body.color = new Color(1f, 1f, 1f, Mathf.Clamp01(2f - 2f * walked));
                yield return null;
            }
            Destroy(gameObject);
        }

        private IEnumerator FadeWeakened()
        {
            barBack.gameObject.SetActive(false);
            bar.gameObject.SetActive(false);
            mark.gameObject.SetActive(false);
            dizzy.gameObject.SetActive(true);
            transform.localScale = size;
            Vector3 from = transform.localPosition;
            float side = body.flipX ? 1f : -1f;
            puppet.State.Walking = 0f;
            for (float t = 0f; t < weakenedTime; t += Time.deltaTime)
            {
                // It jumps back, lands sitting and stays there, dizzy, until it fades out.
                float jump = Mathf.Clamp01(t / weakenedFall);
                transform.localPosition = from + new Vector3(side * weakenedJump * jump, weakenedJump * Mathf.Sin(jump * Mathf.PI));
                transform.localRotation = Quaternion.Euler(0f, 0f, -side * 10f * Mathf.Sin(jump * Mathf.PI) + (jump < 1f ? 0f : 4f * Mathf.Sin(t * 7f)));
                puppet.State.Squash = jump < 1f ? -0.4f * Mathf.Sin(jump * Mathf.PI) : 0.7f + 0.8f * Puppet.WobbleAt(t - weakenedFall);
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
