using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Shows the whole map between the top bar and the shop. It zooms, and never rotates.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class BoardCamera : MonoBehaviour
    {
        [SerializeField] private float maxZoom = 3f;
        [SerializeField] private float zoomPerNotch = 1.15f;
        [Tooltip("Cells around the grid that always stay clear of the interface.")]
        [SerializeField] private float margin = 0f;

        private Camera view;
        private float boardWidth;
        private float boardHeight;
        private Vector2 center;
        private float zoom = 1f;
        private Vector2 position;
        private Vector2 slideFrom;
        private Vector2 slideTo;
        private float stretch = 1f;

        public void Init(int gridWidth, int gridHeight)
        {
            view = GetComponent<Camera>();
            // The game has no light that needs it, and it costs a lot to a phone.
            view.allowHDR &= !Browser.IsWeb;
            boardWidth = gridWidth + 2f * margin;
            boardHeight = gridHeight + 2f * margin;
            center = new Vector2((gridWidth - 1) / 2f, (gridHeight - 1) / 2f);
        }

        /// <summary>To find where something of the map is on the screen.</summary>
        public Camera View => view;

        public void ResetZoom() => zoom = 1f;

        public Vector2 ScreenToBoard(Vector2 screen) => view.ScreenToWorldPoint(screen);

        /// <summary>The fingers move the map: what was under a point goes to another one, and the distance between them changes the zoom. It counts in the next <see cref="Refresh"/>.</summary>
        /// <param name="ratio">How many times farther from each other the fingers are. One if there is only one.</param>
        public void Slide(Vector2 from, Vector2 to, float ratio)
        {
            slideFrom = from;
            slideTo = to;
            stretch = ratio;
        }

        /// <param name="top">Share of the screen height that the top bar covers.</param>
        /// <param name="bottom">Share of the screen height that the shop covers.</param>
        public void Refresh(float top, float bottom, float notches, Vector2 pointer)
        {
            float free = 1f - top - bottom;
            float fullSize = Mathf.Max(boardHeight / free, boardWidth / view.aspect) / 2f;
            // Moves the map up, to the middle of the free area.
            Vector2 fullPosition = center + Vector2.up * (fullSize * (top - bottom));

            bool slides = slideFrom != slideTo || stretch != 1f;
            Vector2 from = slides ? slideFrom : pointer, to = slides ? slideTo : pointer;
            Vector2 before = ScreenToBoard(from);
            zoom = Mathf.Clamp(zoom * Mathf.Pow(zoomPerNotch, notches) * stretch, 1f, maxZoom);
            view.orthographicSize = fullSize / zoom;
            if (notches != 0f || slides)
                position += before - ScreenToBoard(to);
            slideFrom = slideTo;
            stretch = 1f;

            float slackY = fullSize - fullSize / zoom;
            float slackX = slackY * view.aspect;
            position.x = Mathf.Clamp(position.x, fullPosition.x - slackX, fullPosition.x + slackX);
            position.y = Mathf.Clamp(position.y, fullPosition.y - slackY, fullPosition.y + slackY);
            transform.position = new Vector3(position.x, position.y, -10f);
        }
    }
}
