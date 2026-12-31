using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>One scene of the story, with all its panels. In the prefab, everything is where it goes before it moves.</summary>
    public sealed class StoryPage : MonoBehaviour
    {
        private const string PanelMotion = "panel";

        [Tooltip("In the order in which they come in.")]
        [SerializeField] private RectTransform[] panels;

        private StoryData data;
        private StoryMotionData entrance;
        private StoryMotion[] motions;
        private CanvasGroup[] groups;
        private Vector2[] positions;

        public void Init(StoryData story)
        {
            data = story;
            entrance = data.Motion(PanelMotion);
            motions = GetComponentsInChildren<StoryMotion>(true);
            foreach (StoryMotion motion in motions)
                motion.Init(data);
            groups = new CanvasGroup[panels.Length];
            positions = new Vector2[panels.Length];
            for (int i = 0; i < panels.Length; i++)
            {
                groups[i] = panels[i].GetComponent<CanvasGroup>();
                positions[i] = panels[i].anchoredPosition;
            }
        }

        public void Show(StoryShow show)
        {
            for (int i = 0; i < panels.Length; i++)
                StoryMotion.Pose(panels[i], groups[i], entrance.At(show.Time - show.StartOfPanel(i), data.panelTime), positions[i], Vector3.one, 0f);
            foreach (StoryMotion motion in motions)
                motion.Show(show.Time);
        }
    }
}
