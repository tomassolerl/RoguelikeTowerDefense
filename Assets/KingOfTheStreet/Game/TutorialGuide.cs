using System;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// The basic cat that explains the tutorial: what it says, a frame and an arrow on what it talks about, and a cover that only
    /// lets through the clicks that the step asks for. What comes next is up to <see cref="Tutorial"/>.
    /// </summary>
    public sealed class TutorialGuide : MonoBehaviour
    {
        [Serializable]
        private sealed class Page
        {
            public TutorialStep step;
            [Tooltip("Code of its text in Resources/Texts.")]
            public string code;
            [Tooltip("What it talks about. Empty if it is on the map or in the shop, or if there is nothing to point at.")]
            public RectTransform target;
        }

        [SerializeField] private Page[] pages;
        [SerializeField] private LocalizedText text;
        [Tooltip("What it says if the player leaves the cat where it does not reach the road.")]
        [SerializeField] private string tooFarCode = "tutorial.lejos";
        [Tooltip("Only shows in the steps that the player just reads.")]
        [SerializeField] private GameObject nextButton;

        [Header("What it points with")]
        [SerializeField] private RectTransform frame;
        [SerializeField] private RectTransform arrow;
        [Tooltip("In canvas units: the room between the frame and what is inside, and how far the arrow moves.")]
        [SerializeField] private float frameMargin = 10f;
        [SerializeField] private float arrowTravel = 14f;
        [Tooltip("In cells: the size of the frame around something of the map.")]
        [SerializeField] private float cellFrame = 1.3f;

        [Header("Clicks")]
        [SerializeField] private TutorialCover cover;
        [Tooltip("The pause of the HUD, which always works on the map.")]
        [SerializeField] private RectTransform pauseButton;

        private RectTransform area;
        private Tutorial tutorial;
        private Func<TroopData, RectTransform> cardOf;
        private TutorialStep shownStep;
        private bool isTooFar;

        private void Awake() => area = (RectTransform)transform;

        /// <param name="newCardOf">Where the shop has each cat.</param>
        public void Open(Tutorial newTutorial, Func<TroopData, RectTransform> newCardOf)
        {
            tutorial = newTutorial;
            cardOf = newCardOf;
            isTooFar = false;
            gameObject.SetActive(true);
            Say();
        }

        public void Close()
        {
            tutorial = null;
            gameObject.SetActive(false);
        }

        /// <summary>The player has left the first cat where it does not reach the road.</summary>
        public void SayTooFar()
        {
            isTooFar = tutorial.Step == TutorialStep.Place;
            Say();
        }

        /// <summary>Call it every frame of the tutorial.</summary>
        /// <param name="isCovered">Whether something else covers the map, so that the guide has to wait.</param>
        /// <param name="view">The camera of the map.</param>
        public void Refresh(bool isCovered, Camera view)
        {
            gameObject.SetActive(!isCovered);
            if (isCovered)
                return;
            if (shownStep != tutorial.Step)
            {
                isTooFar = false;
                Say();
            }
            bool hasTarget = TryFind(view, out Rect target);
            frame.gameObject.SetActive(hasTarget);
            arrow.gameObject.SetActive(hasTarget);
            if (hasTarget)
                Point(target);

            // The player only has to click on what the step asks for. While the cat is being placed or the waves go on, the rules decide.
            cover.gameObject.SetActive(tutorial.Holds && tutorial.Step != TutorialStep.Place);
            cover.Hole = hasTarget && !tutorial.IsRead ? target : Rect.zero;
            cover.OtherHole = tutorial.IsInTree ? Rect.zero : RectOf(pauseButton);
        }

        private void Say()
        {
            shownStep = tutorial.Step;
            text.Set(isTooFar ? tooFarCode : PageOf(shownStep)?.code, tutorial.Session.MaxEscaped);
            nextButton.SetActive(tutorial.IsRead);
            // Otherwise the space bar would press the last button again.
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private Page PageOf(TutorialStep step) => Array.Find(pages, p => p.step == step);

        /// <summary>In pixels of the screen.</summary>
        private bool TryFind(Camera view, out Rect target)
        {
            target = Rect.zero;
            GameSession session = tutorial.Session;
            switch (tutorial.Step)
            {
                case TutorialStep.Food:
                    target = Around(view, session.Route.PositionAt(session.Route.Goal));
                    return true;
                case TutorialStep.Road:
                    target = Around(view, session.Route.PositionAt(1f));
                    return true;
                case TutorialStep.Props:
                    PropData prop = session.Map.Props[0];
                    target = Around(view, new Point(prop.cell.x, prop.cell.y));
                    return true;
                case TutorialStep.Range:
                case TutorialStep.Select:
                    target = Around(view, tutorial.Cat.Position);
                    return true;
                case TutorialStep.Fast:
                case TutorialStep.Tough:
                    target = Around(view, tutorial.Shown.Position);
                    return tutorial.Shown.IsActive;
                case TutorialStep.Place:
                    target = RectOf(cardOf(tutorial.FirstType));
                    return true;
            }
            RectTransform found = PageOf(tutorial.Step)?.target;
            if (found == null || !found.gameObject.activeInHierarchy)
                return false;
            target = RectOf(found);
            return true;
        }

        private Rect Around(Camera view, Point place)
        {
            float half = cellFrame / 2f;
            Vector2 low = view.WorldToScreenPoint(new Vector3(place.X - half, place.Y - half));
            Vector2 high = view.WorldToScreenPoint(new Vector3(place.X + half, place.Y + half));
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        // The canvas covers the screen, so its corners are already in pixels.
        private static Rect RectOf(RectTransform item)
        {
            var corners = new Vector3[4];
            item.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        private void Point(Rect target)
        {
            Vector2 low = ToArea(target.min), high = ToArea(target.max);
            // It beats, so that the eye goes to it. The clock is the real one, because the run stands still.
            float beat = Mathf.Sin(Time.unscaledTime * 5f);
            Vector2 middle = (low + high) / 2f;
            frame.anchoredPosition = middle;
            frame.sizeDelta = high - low + Vector2.one * (2f * frameMargin + 6f * beat);

            // Above it, unless it would leave the screen.
            float height = arrow.rect.height;
            float over = high.y + frameMargin + arrowTravel * 2f;
            bool fits = over + height < area.rect.yMax;
            float gap = arrowTravel * (1.5f + 0.5f * beat) + frameMargin + height / 2f;
            arrow.anchoredPosition = new Vector2(middle.x, fits ? high.y + gap : low.y - gap);
            arrow.localRotation = Quaternion.Euler(0f, 0f, fits ? -90f : 90f);
        }

        private Vector2 ToArea(Vector2 screen)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screen, null, out Vector2 local);
            return local;
        }
    }
}
