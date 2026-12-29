using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KingOfTheStreet.Game
{
    /// <summary>What shows before the main menu: who makes the game, and then the loading screen.</summary>
    public sealed class StartScreens : MonoBehaviour
    {
        [Tooltip("Another picture can replace the placeholder logo.")]
        [SerializeField] private GameObject logo;
        [SerializeField] private float logoTime = 2f;

        [SerializeField] private GameObject loading;
        [Tooltip("The scene brings everything loaded, so this is all that it lasts.")]
        [SerializeField] private float loadingTime = 1f;
        [SerializeField] private RectTransform bar;
        [Tooltip("What fills the bar. The scene has it full.")]
        [SerializeField] private RectTransform progress;
        [Tooltip("They run along the bar, from where the scene has them.")]
        [SerializeField] private RectTransform[] runners;

        // The first frames can take long, and would use up the time of the screens.
        private static float Step => Mathf.Min(Time.unscaledDeltaTime, 0.05f);

        /// <summary>They cover the menu, which is already there when they go away.</summary>
        public IEnumerator Play()
        {
            gameObject.SetActive(true);
            logo.SetActive(true);
            loading.SetActive(false);
            // A click skips it.
            for (float t = 0f; t < logoTime && !(Pointer.current?.press.wasPressedThisFrame ?? false); t += Step)
                yield return null;
            logo.SetActive(false);

            loading.SetActive(true);
            Vector2 full = progress.sizeDelta;
            var starts = new Vector2[runners.Length];
            for (int i = 0; i < runners.Length; i++)
                starts[i] = runners[i].anchoredPosition;
            for (float t = 0f; t < loadingTime; t += Step)
            {
                float done = t / loadingTime;
                progress.sizeDelta = new Vector2(full.x * done, full.y);
                var step = new Vector2(done * bar.rect.width, 14f * Mathf.Abs(Mathf.Sin(t * 14f)));
                for (int i = 0; i < runners.Length; i++)
                    runners[i].anchoredPosition = starts[i] + step;
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
