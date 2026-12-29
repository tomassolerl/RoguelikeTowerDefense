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
        [SerializeField] private float attackTime = 0.18f;
        [Tooltip("How much it grows when it attacks.")]
        [SerializeField] private float attackGrowth = 0.18f;
        [SerializeField] private float leapTime = 0.45f;

        private Vector3 size;
        private int level;
        private float attackLeft;
        private float leapLeft;
        private Vector2 leapTo;

        public string Id => id;
        public Sprite Plain => body.sprite;

        // Only for the prefab: a cat on the map changes the picture of its body.
        public Sprite PictureOf(UpgradeData upgrade) => Picture.Find(upgrades, upgrade.Id, body);

        public Sprite PictureOf(Troop troop) => troop.Level == 0 ? Plain : PictureOf(troop.Upgrades[troop.Level - 1]);

        private void Awake() => size = transform.localScale;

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
        }
    }
}
