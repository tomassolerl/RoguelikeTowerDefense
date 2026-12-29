using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Shows the whole map between the top bar and the shop. It zooms, and never rotates.</summary>
    public sealed class BoardCamera
    {
        private const float MaxZoom = 3f;
        private const float ZoomPerNotch = 1.15f;
        /// <summary>Cells around the grid, where the road comes in and goes out.</summary>
        private const float Margin = 1f;

        private readonly Camera camera;
        private readonly float boardWidth;
        private readonly float boardHeight;
        private float zoom = 1f;
        private Vector2 position;

        public BoardCamera(Camera camera, int gridWidth, int gridHeight)
        {
            this.camera = camera;
            boardWidth = gridWidth + 2f * Margin;
            boardHeight = gridHeight + 2f * Margin;
            Center = new Vector2((gridWidth - 1) / 2f, (gridHeight - 1) / 2f);
            camera.orthographic = true;
        }

        private Vector2 Center { get; }

        public void ResetZoom() => zoom = 1f;

        public Vector2 ScreenToBoard(Vector2 screen) => camera.ScreenToWorldPoint(screen);

        /// <param name="top">Share of the screen height that the top bar covers.</param>
        /// <param name="bottom">Share of the screen height that the shop covers.</param>
        public void Refresh(float top, float bottom, float notches, Vector2 pointer)
        {
            float free = 1f - top - bottom;
            float fullSize = Mathf.Max(boardHeight / free, boardWidth / camera.aspect) / 2f;
            // Moves the map up, to the middle of the free area.
            Vector2 fullPosition = Center + Vector2.up * (fullSize * (top - bottom));

            Vector2 before = ScreenToBoard(pointer);
            zoom = Mathf.Clamp(zoom * Mathf.Pow(ZoomPerNotch, notches), 1f, MaxZoom);
            camera.orthographicSize = fullSize / zoom;
            if (notches != 0f)
                position += before - ScreenToBoard(pointer);

            float slackY = fullSize - fullSize / zoom;
            float slackX = slackY * camera.aspect;
            position.x = Mathf.Clamp(position.x, fullPosition.x - slackX, fullPosition.x + slackX);
            position.y = Mathf.Clamp(position.y, fullPosition.y - slackY, fullPosition.y + slackY);
            camera.transform.position = new Vector3(position.x, position.y, -10f);
        }
    }
}
