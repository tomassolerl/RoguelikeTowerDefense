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

        public string Id => id;
        public Sprite Plain => body.sprite;

        // Only for the prefab: a cat on the map changes the picture of its body.
        public Sprite PictureOf(UpgradeData upgrade) => Picture.Find(upgrades, upgrade.Id, body);

        public Sprite PictureOf(Troop troop) => troop.Level == 0 ? Plain : PictureOf(troop.Upgrades[troop.Level - 1]);

        private void Awake()
        {
            size = transform.localScale;
            yarnPlace = yarn.transform.localPosition;
            sleepPlace = sleep.transform.localPosition;
        }

        /// <summary>Where one of its beams starts.</summary>
        public Vector2 MuzzleOf(int beam) =>
            (Vector2)transform.localPosition + (muzzles.Length == 0 ? Vector2.zero : muzzles[beam % muzzles.Length]);

        public void Attack() => attackLeft = attackTime;

        /// <summary>It leaps to where its ability lands, and back.</summary>
        public void LeapTo(Vector2 point)
        {
            leapLeft = leapTime;
            leapTo = point;
        }

        public void Refresh(Troop troop)
        {
            if (level != troop.Level)
            {
                level = troop.Level;
                body.sprite = PictureOf(troop);
            }
            Vector2 home = BoardView.ToVector(troop.Position);
            leapLeft = Mathf.Max(0f, leapLeft - Time.deltaTime);
            float away = Mathf.Sin(leapLeft / leapTime * Mathf.PI);
            transform.localPosition = Vector2.Lerp(home, leapTo, away);
            body.sortingOrder = leapLeft > 0f ? BoardView.HighFlyerOrder : BoardView.OrderAt(home.y);
            attackLeft = Mathf.Max(0f, attackLeft - Time.deltaTime);
            float swing = Mathf.Sin(attackLeft / attackTime * Mathf.PI);
            transform.localScale = size * (1f + attackGrowth * swing);
            Play(troop.IsDistracted);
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
