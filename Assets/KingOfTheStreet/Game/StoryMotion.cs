using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Moves a drawing of the story around the place, the turn and the size that it has in the editor.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class StoryMotion : MonoBehaviour
    {
        [Tooltip("One of the motions of Resources/Data/story.json.")]
        [SerializeField] private string motion;
        [Tooltip("Seconds that it takes to go from the start of the motion to its end.")]
        [SerializeField, Min(0.01f)] private float duration = 1f;
        [Tooltip("Seconds that it has already been moving when the scene starts, so that not all of them move at once.")]
        [SerializeField, Min(0f)] private float ahead;

        private RectTransform place;
        private CanvasGroup group;
        private StoryMotionData data;
        private Vector2 position;
        private Vector3 scale;
        private float turn;

        /// <summary>Call it before anything else.</summary>
        public void Init(StoryData story)
        {
            place = (RectTransform)transform;
            // Only the ones that fade have it.
            group = GetComponent<CanvasGroup>();
            position = place.anchoredPosition;
            scale = place.localScale;
            turn = place.localEulerAngles.z;
            data = story.Motion(motion);
            if (data == null)
                Debug.LogError("There is no motion " + motion + " in story.json", this);
        }

        /// <param name="time">Seconds since the scene started.</param>
        public void Show(float time)
        {
            if (data != null)
                Pose(place, group, data.At(time + ahead, duration), position, scale, turn);
        }

        /// <summary>In the interface, up is positive and so is turning against the clock.</summary>
        public static void Pose(RectTransform place, CanvasGroup group, StoryPose pose, Vector2 position, Vector3 scale, float turn)
        {
            place.anchoredPosition = position + new Vector2(pose.x, -pose.y);
            place.localRotation = Quaternion.Euler(0f, 0f, turn - pose.turn);
            place.localScale = new Vector3(scale.x * pose.scaleX, scale.y * pose.scaleY, 1f);
            if (group != null)
                group.alpha = pose.alpha;
        }
    }
}
