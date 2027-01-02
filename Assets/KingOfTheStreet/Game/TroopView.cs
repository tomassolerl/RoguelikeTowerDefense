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
        [Tooltip("What makes the picture breathe, attack and sleep.")]
        [SerializeField] private PuppetView puppet;
        [Tooltip("The closed eyes, over the picture, to blink and to sleep. The one called plain is for every upgrade without its own. One without a sprite has its eyes covered.")]
        [SerializeField] private Picture[] lids;
        [Tooltip("The eyes that look up to one side, for while a boss distracts it. They work as the closed ones.")]
        [SerializeField] private Picture[] gazes;
        [Tooltip("One for each upgrade. The cat shows that of the last one it took.")]
        [SerializeField] private Picture[] upgrades;
        [Tooltip("Where each of its laser beams starts, in cells from the centre. Empty for the cats without them.")]
        [SerializeField] private Vector2[] muzzles;
        [Tooltip("Seconds that it takes to strike and to come back.")]
        [SerializeField] private float attackTime = 0.35f;
        [Tooltip("How flat it gets when it is placed, moved or upgraded, before it bounces back.")]
        [SerializeField, Range(0f, 1f)] private float landing = 0.8f;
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

        [Header("While it sleeps")]
        [Tooltip("The ball that it has fallen asleep with.")]
        [SerializeField] private SpriteRenderer yarn;
        [Tooltip("One of the Z that rise from its head, so that the player sees it from afar. It is where they start, and as large as they get.")]
        [SerializeField] private SpriteRenderer sleep;
        [Tooltip("How many there are at once, how far they go, in cells, and the seconds that each one takes.")]
        [SerializeField] private int sleepCount = 3;
        [SerializeField] private Vector2 sleepWay = new Vector2(0.3f, 0.62f);
        [SerializeField] private float sleepTime = 2.7f;
        [Tooltip("Seconds that it takes to fall asleep and to wake up.")]
        [SerializeField] private float drowsyTime = 0.6f;

        [Header("While a boss distracts it")]
        [Tooltip("The cloud of what it thinks of. The player has to see it from afar.")]
        [SerializeField] private SpriteRenderer thought;
        [Tooltip("Inside the cloud: the picture of the boss.")]
        [SerializeField] private SpriteRenderer thoughtPicture;
        [Tooltip("How far the cloud goes up and down, in cells, how much the boss turns inside it, in degrees, and the seconds that both take.")]
        [SerializeField] private float thoughtFloat = 0.04f;
        [SerializeField] private float thoughtTurn = 8f;
        [SerializeField] private float thoughtTime = 1.6f;
        [Tooltip("Seconds that the cloud takes to come out.")]
        [SerializeField] private float thoughtGrow = 0.25f;

        private Vector3 size;
        private Vector3 sleepPlace;
        private Vector3 sleepSize;
        private SpriteRenderer[] sleeps;
        private Vector3 thoughtPlace;
        private Vector3 thoughtSize;
        private float thoughtOut;
        private int level;
        /// <summary>The picture of the prefab, without upgrades.</summary>
        private Sprite ownLook;
        private Cell? cell;
        private bool wasDistracted;
        /// <summary>When it was last placed, moved, upgraded or woken up, and how flat that leaves it.</summary>
        private float shakenAt = float.MinValue;
        private float shake;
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
        public Sprite Plain => Skin != null ? Skin.Plain : body.sprite;
        /// <summary>What the cats of this type wear, in the prefab, and what this one wears, on the map. Null for their own look.</summary>
        public CatSkin Skin { get; set; }
        /// <summary>What stands in the cell of a cat that moves. Null for the others.</summary>
        public Sprite Stand => stand == null ? null : stand.sprite;

        // Only for the prefab: a cat on the map changes the picture of its body.
        public Sprite PictureOf(UpgradeData upgrade) => Skin != null ? Skin.PictureOf(upgrade.Id) : Picture.Find(upgrades, upgrade.Id, body);

        public Sprite PictureOf(Troop troop) => troop.Level == 0 ? Plain : PictureOf(troop.Upgrades[troop.Level - 1]);

        /// <summary>Changes the look of a cat of the map. Nothing else changes.</summary>
        public void Wear(CatSkin skin, Troop troop)
        {
            if (Skin == skin)
                return;
            Skin = skin;
            Dress(troop);
        }

        private void Dress(Troop troop)
        {
            string upgrade = troop.Level == 0 ? "plain" : troop.Upgrades[troop.Level - 1].Id;
            body.sprite = troop.Level == 0 ? Skin != null ? Skin.Plain : ownLook : PictureOf(troop);
            puppet.Lids = EyesOf(Skin != null ? Skin.Lids : lids, upgrade);
            puppet.Gaze = EyesOf(Skin != null ? Skin.Gazes : gazes, upgrade);
        }

        private void Awake()
        {
            ownLook = body.sprite;
            size = transform.localScale;
            sleepPlace = sleep.transform.localPosition;
            sleepSize = sleep.transform.localScale;
            sleeps = new SpriteRenderer[Mathf.Max(1, sleepCount)];
            sleeps[0] = sleep;
            for (int i = 1; i < sleeps.Length; i++)
                sleeps[i] = Instantiate(sleep, transform);
            thoughtPlace = thought.transform.localPosition;
            thoughtSize = thought.transform.localScale;
            puppet.Lids = EyesOf(lids, "plain");
            puppet.Gaze = EyesOf(gazes, "plain");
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

        private static Sprite EyesOf(Picture[] eyes, string upgrade)
        {
            Picture own = System.Array.Find(eyes, e => e.id == upgrade) ?? System.Array.Find(eyes, e => e.id == "plain");
            return own?.sprite;
        }

        /// <summary>Where one of its beams starts. It goes with the hand that holds it.</summary>
        public Vector2 MuzzleOf(int beam)
        {
            Vector2 muzzle = muzzles.Length == 0 ? Vector2.zero : muzzles[beam % muzzles.Length];
            return (Vector2)transform.localPosition + muzzle + puppet.ShiftAt(muzzle / size.x) * size.x;
        }

        /// <param name="target">What it attacks. Null for one that only plays.</param>
        public void Attack(Vector2? target)
        {
            attackLeft = attackTime;
            Vector2 way = target == null ? Vector2.zero : (target.Value - (Vector2)transform.localPosition).normalized;
            puppet.State.AimX = way.x;
            puppet.State.AimY = way.y;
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
        /// <param name="distraction">The picture of the boss that distracts it. Null for none.</param>
        public void Refresh(Troop troop, bool isDeafened, Sprite distraction)
        {
            Color color = isDeafened ? deafened : Color.white;
            color.a = troop.IsCaught ? awayAlpha : 1f;
            body.color = color;
            if (level != troop.Level)
            {
                level = troop.Level;
                Dress(troop);
                Shake(landing);
            }
            // Also the first time, when the player has just placed it. The ones that a boss moves slide there instead.
            if (cell == null || !cell.Value.Equals(troop.Cell))
            {
                cell = troop.Cell;
                if (slideLeft <= 0f)
                    Shake(landing);
            }
            // It stretches as it wakes up.
            if (wasDistracted && !troop.IsDistracted)
                Shake(-landing);
            wasDistracted = troop.IsDistracted;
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
            // Little by little, because a fast cat attacks again before it has come back.
            puppet.State.Strike = Mathf.MoveTowards(puppet.State.Strike, attackLeft > 0f ? Puppet.StrikeAt(1f - attackLeft / attackTime) : 0f, Time.deltaTime * 16f);
            puppet.State.Squash = shake * Puppet.WobbleAt(Time.time - shakenAt) - 0.5f * away;
            puppet.State.Asleep = Mathf.MoveTowards(puppet.State.Asleep, troop.IsAsleep ? 1f : 0f, Time.deltaTime / drowsyTime);
            puppet.State.Distracted = Mathf.MoveTowards(puppet.State.Distracted, distraction != null ? 1f : 0f, Time.deltaTime / drowsyTime);
            transform.localRotation = Quaternion.Euler(0f, 0f, troop.IsHasty ? hastyLean * Mathf.Sin(Time.time * 20f) : 0f);
            ShowSleep(troop.IsAsleep);
            ShowThought(distraction);
            ShowBeam(troop);
        }

        private void Shake(float strength)
        {
            shake = strength;
            shakenAt = Time.time;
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

        /// <summary>The Z rise one after another, grow and fade out.</summary>
        private void ShowSleep(bool isAsleep)
        {
            yarn.gameObject.SetActive(isAsleep);
            yarn.sortingOrder = body.sortingOrder + 1;
            for (int i = 0; i < sleeps.Length; i++)
            {
                sleeps[i].gameObject.SetActive(isAsleep);
                if (!isAsleep)
                    continue;
                float way = Mathf.Repeat(Time.time / sleepTime + (float)i / sleeps.Length, 1f);
                var place = new Vector3(sleepWay.x * way + 0.05f * Mathf.Sin(way * 9f), sleepWay.y * way);
                sleeps[i].transform.localPosition = sleepPlace + place;
                sleeps[i].transform.localScale = sleepSize * Mathf.Lerp(0.4f, 1f, way);
                Color color = sleeps[i].color;
                color.a = Mathf.Clamp01(5f * way) * Mathf.Clamp01(4f - 4f * way);
                sleeps[i].color = color;
            }
        }

        private void ShowThought(Sprite distraction)
        {
            thought.gameObject.SetActive(distraction != null);
            if (distraction == null)
            {
                thoughtOut = 0f;
                return;
            }
            thoughtPicture.sprite = distraction;
            thoughtOut = Mathf.MoveTowards(thoughtOut, 1f, Time.deltaTime / thoughtGrow);
            float swing = Mathf.Sin(Time.time / thoughtTime * 2f * Mathf.PI);
            thought.transform.localPosition = thoughtPlace + Vector3.up * (thoughtFloat * swing);
            thought.transform.localScale = thoughtSize * Mathf.SmoothStep(0f, 1f, thoughtOut);
            thoughtPicture.transform.localRotation = Quaternion.Euler(0f, 0f, thoughtTurn * swing);
        }
    }
}
