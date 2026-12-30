using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>A cat on the map. The size of its prefab is the size it has in the game.</summary>
    public sealed class TroopView : MonoBehaviour
    {
        [Tooltip("The same as in balance.json.")]
        [SerializeField] private string id;
        [SerializeField] private SpriteRenderer body;
        [Tooltip("One for each upgrade. The cat shows that of the last one it took.")]
        [SerializeField] private Picture[] upgrades;
        [Tooltip("Where each of its laser beams starts, in cells from the centre. Empty for the cats without them.")]
        [SerializeField] private Vector2[] muzzles;
        [SerializeField] private float attackTime = 0.18f;
        [Tooltip("How much it grows when it attacks.")]
        [SerializeField] private float attackGrowth = 0.18f;
        [SerializeField] private float leapTime = 0.45f;
        [Tooltip("Seconds that it takes to slide to another cell when a boss moves it.")]
        [SerializeField] private float slideTime = 0.35f;

        [Tooltip("Its colour while the noise of a boss makes it attack more slowly.")]
        [SerializeField] private Color deafened = new Color(0.95f, 0.62f, 0.85f);

        [Tooltip("How much of it shows in its cell while a boss carries it.")]
        [SerializeField, Range(0f, 1f)] private float awayAlpha = 0.3f;

        [Header("Only for the cats that move")]
        [Tooltip("What stays where the cat was placed. The player selects the cat there.")]
        [SerializeField] private SpriteRenderer stand;
        [Tooltip("What joins the cat to its base. It stretches sideways. Empty for none.")]
        [SerializeField] private SpriteRenderer thread;
        [Tooltip("In cells from the centre of the base.")]
        [SerializeField] private Vector2 threadOnStand;
        [Tooltip("In cells from the centre of the cat.")]
        [SerializeField] private Vector2 threadOnCat;
        [Tooltip("What shows below the cat when it attacks. Empty for none.")]
        [SerializeField] private SpriteRenderer beam;
        [SerializeField] private float beamTime = 1f;
        [Tooltip("Degrees that it leans while its ability makes it faster.")]
        [SerializeField] private float hastyLean = 25f;

        [Header("While it is distracted")]
        [Tooltip("The ball that it plays with. It rolls from side to side.")]
        [SerializeField] private SpriteRenderer yarn;
        [Tooltip("The three Z over its head, so that the player sees it from afar. They stand in for an animation.")]
        [SerializeField] private SpriteRenderer sleep;
        [Tooltip("Cells that the ball rolls to each side.")]
        [SerializeField] private float rollDistance = 0.3f;
        [Tooltip("Seconds that the ball takes to come and go.")]
        [SerializeField] private float rollTime = 1.6f;
        [Tooltip("Degrees that the cat leans after the ball.")]
        [SerializeField] private float lean = 8f;

        private Vector3 size;
        private Vector3 yarnPlace;
        private Vector3 sleepPlace;
        private int level;
        private float attackLeft;
        private float leapLeft;
        private Vector2 leapTo;
        private float slideLeft;
        private Vector2 slideFrom;
        private float beamLeft;
        private float beamAlpha;
        /// <summary>Copies of the prefabs of the same name.</summary>
        private SpriteRenderer standView;
        private SpriteRenderer threadView;
        private SpriteRenderer beamView;

        public string Id => id;
        public Sprite Plain => body.sprite;
        /// <summary>What stands in the cell of a cat that moves. Null for the others.</summary>
        public Sprite Stand => stand == null ? null : stand.sprite;

        // Only for the prefab: a cat on the map changes the picture of its body.
        public Sprite PictureOf(UpgradeData upgrade) => Picture.Find(upgrades, upgrade.Id, body);

        public Sprite PictureOf(Troop troop) => troop.Level == 0 ? Plain : PictureOf(troop.Upgrades[troop.Level - 1]);

        private void Awake()
        {
            size = transform.localScale;
            yarnPlace = yarn.transform.localPosition;
            sleepPlace = sleep.transform.localPosition;
            if (stand != null)
                standView = Instantiate(stand, transform.parent);
            if (thread != null)
                threadView = Instantiate(thread, transform.parent);
            if (beam != null)
            {
                beamView = Instantiate(beam, transform);
                beamAlpha = beam.color.a;
                beamView.enabled = false;
            }
        }

        private void OnDestroy()
        {
            // They are beside it, and not inside, because they do not move with it.
            if (standView != null)
                Destroy(standView.gameObject);
            if (threadView != null)
                Destroy(threadView.gameObject);
        }

        /// <summary>Where one of its beams starts.</summary>
        public Vector2 MuzzleOf(int beam) =>
            (Vector2)transform.localPosition + (muzzles.Length == 0 ? Vector2.zero : muzzles[beam % muzzles.Length]);

        public void Attack()
        {
            attackLeft = attackTime;
            beamLeft = beamTime;
        }

        /// <summary>It leaps to where its ability lands, and back.</summary>
        public void LeapTo(Vector2 point)
        {
            leapLeft = leapTime;
            leapTo = point;
        }

        /// <summary>It slides to its cell from another one.</summary>
        public void SlideFrom(Vector2 point)
        {
            slideLeft = slideTime;
            slideFrom = point;
        }

        /// <param name="isDeafened">Whether the noise of a boss makes it attack more slowly.</param>
        public void Refresh(Troop troop, bool isDeafened)
        {
            Color color = isDeafened ? deafened : Color.white;
            color.a = troop.IsCaught ? awayAlpha : 1f;
            body.color = color;
            if (level != troop.Level)
            {
                level = troop.Level;
                body.sprite = PictureOf(troop);
            }
            slideLeft = Mathf.Max(0f, slideLeft - Time.deltaTime);
            Vector2 slide = (slideFrom - BoardView.ToVector(troop.Position)) * Mathf.SmoothStep(0f, 1f, slideLeft / slideTime);
            // The ones that are flying do it by themselves. Only their base slides.
            Vector2 home = BoardView.ToVector(troop.Body) + (troop.Data.flies && !troop.IsDistracted ? Vector2.zero : slide);
            leapLeft = Mathf.Max(0f, leapLeft - Time.deltaTime);
            float away = Mathf.Sin(leapLeft / leapTime * Mathf.PI);
            transform.localPosition = Vector2.Lerp(home, leapTo, away);
            body.sortingOrder = leapLeft > 0f || troop.Data.flies && !troop.IsDistracted
                ? BoardView.HighFlyerOrder + 10
                : BoardView.OrderAt(home.y);
            PlaceStand(troop, home, slide);
            attackLeft = Mathf.Max(0f, attackLeft - Time.deltaTime);
            float swing = Mathf.Sin(attackLeft / attackTime * Mathf.PI);
            transform.localScale = size * (1f + attackGrowth * swing);
            Play(troop.IsDistracted);
            if (troop.IsHasty)
                transform.localRotation = Quaternion.Euler(0f, 0f, hastyLean * Mathf.Sin(Time.time * 20f));
            ShowBeam(troop);
        }

        private void PlaceStand(Troop troop, Vector2 home, Vector2 slide)
        {
            if (standView == null)
                return;
            Vector2 place = BoardView.ToVector(troop.Position) + slide;
            standView.transform.localPosition = place;
            standView.sortingOrder = BoardView.OrderAt(place.y) - 1;
            if (threadView == null)
                return;
            Vector2 from = place + threadOnStand, way = home + threadOnCat - from;
            threadView.enabled = !troop.IsDistracted;
            threadView.sortingOrder = body.sortingOrder - 1;
            threadView.transform.localPosition = from + way / 2f;
            threadView.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
            threadView.transform.localScale = new Vector3(way.magnitude, thread.transform.localScale.y, 1f);
        }

        private void ShowBeam(Troop troop)
        {
            if (beamView == null)
                return;
            beamLeft = troop.IsDistracted ? 0f : Mathf.Max(0f, beamLeft - Time.deltaTime);
            beamView.enabled = beamLeft > 0f;
            beamView.sortingOrder = body.sortingOrder - 1;
            Color color = beamView.color;
            color.a = beamAlpha * Mathf.Clamp01(3f * beamLeft / beamTime);
            beamView.color = color;
        }

        private void Play(bool isDistracted)
        {
            yarn.gameObject.SetActive(isDistracted);
            sleep.gameObject.SetActive(isDistracted);
            float side = isDistracted ? Mathf.Sin(Time.time / rollTime * 2f * Mathf.PI) : 0f;
            transform.localRotation = Quaternion.Euler(0f, 0f, -lean * side);
            if (!isDistracted)
                return;
            yarn.sortingOrder = body.sortingOrder + 1;
            yarn.transform.localPosition = yarnPlace + Vector3.right * (rollDistance * side);
            yarn.transform.localRotation = Quaternion.Euler(0f, 0f, -150f * side);
            sleep.transform.localPosition = sleepPlace + Vector3.up * (0.05f * Mathf.Abs(side));
        }
    }
}
