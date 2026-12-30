using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Stretches a sprite over all that the camera shows, whatever the zoom. It goes inside the camera.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class FillScreen : MonoBehaviour
    {
        private Camera view;
        private SpriteRenderer picture;

        private void Awake()
        {
            view = GetComponentInParent<Camera>();
            picture = GetComponent<SpriteRenderer>();
        }

        // After the camera has moved.
        private void LateUpdate()
        {
            if (!picture.enabled || picture.sprite == null)
                return;
            float height = view.orthographicSize * 2f;
            Vector2 size = picture.sprite.bounds.size;
            transform.localScale = new Vector3(height * view.aspect / size.x, height / size.y, 1f);
        }
    }
}
