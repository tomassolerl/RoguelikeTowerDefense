using System;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A panel over a dimmed screen, with a title, an optional detail, a column of buttons and an optional seed.</summary>
    public sealed class Dialog : MonoBehaviour
    {
        [SerializeField] private LocalizedText title;
        [Tooltip("What grows on a touch screen, as long as it fits.")]
        [SerializeField] private RectTransform panel;
        [SerializeField, Min(1f)] private float touchGrowth = 1.25f;
        [Tooltip("Only shows when there is something to say.")]
        [SerializeField] private LocalizedText detail;
        [Tooltip("The points of a run. Only shows when it ends.")]
        [SerializeField] private LocalizedText score;
        [Tooltip("Only shows when the dialog asks for something.")]
        [SerializeField] private InputField input;
        [Tooltip("What the box says while it is empty.")]
        [SerializeField] private LocalizedText placeholder;
        [Tooltip("Holds the buttons, which are created each time that it opens.")]
        [SerializeField] private Transform buttons;
        [Tooltip("The first button of the dialogs that have a main action.")]
        [SerializeField] private TextButton mainButtonPrefab;
        [SerializeField] private TextButton buttonPrefab;

        [Header("Seed of the run")]
        [Tooltip("Only shows in the dialogs of a run.")]
        [SerializeField] private GameObject seedBox;
        [SerializeField] private LocalizedText seedText;
        [SerializeField] private TextButton copyButton;

        [Header("Settings")]
        [Tooltip("Only shows in the settings.")]
        [SerializeField] private GameObject volumes;

        private string seed;

        // Its height depends on what it has inside, which changes while it is open.
        private void LateUpdate()
        {
            const float margin = 20f;
            float room = ((RectTransform)transform).rect.height - margin;
            float size = !TouchMode.IsOn || panel.rect.height <= 0f ? 1f : Mathf.Clamp(room / panel.rect.height, 1f, touchGrowth);
            panel.localScale = Vector3.one * size;
        }

        public bool IsOpen => gameObject.activeSelf;

        /// <summary>The first option is the main action, and stands out.</summary>
        public void Open(string titleCode, string detailCode, object[] detailArgs, params (string code, Action action)[] options)
        {
            Show(titleCode, detailCode, detailArgs, options, true);
        }

        /// <summary>The same, when no option is the main one.</summary>
        public void OpenPlain(string titleCode, params (string code, Action action)[] options)
        {
            Show(titleCode, null, null, options, false);
        }

        /// <summary>The same as <see cref="Open"/>, with a box where the player writes. <see cref="Answer"/> has what it says.</summary>
        /// <param name="exampleCode">What the box says while it is empty.</param>
        /// <param name="isCapitals">Whether small letters turn into capitals, as in the seeds.</param>
        public void Ask(string titleCode, string detailCode, string exampleCode, bool isCapitals, params (string code, Action action)[] options)
        {
            Open(titleCode, detailCode, null, options);
            placeholder.Set(exampleCode);
            input.onValidateInput = (text, place, added) => isCapitals ? char.ToUpperInvariant(added) : added;
            Answer = "";
            input.gameObject.SetActive(true);
            input.ActivateInputField();
        }

        private void Show(string titleCode, string detailCode, object[] detailArgs, (string code, Action action)[] options, bool hasMain)
        {
            input.gameObject.SetActive(false);
            seedBox.SetActive(false);
            score.gameObject.SetActive(false);
            volumes.SetActive(false);
            title.Set(titleCode);
            SetDetail(detailCode, detailArgs ?? new object[0]);
            foreach (Transform old in buttons)
            {
                // It stays until the end of the frame, and the layout would count it.
                old.gameObject.SetActive(false);
                Destroy(old.gameObject);
            }
            for (int i = 0; i < options.Length; i++)
            {
                (string code, Action action) = options[i];
                Instantiate(hasMain && i == 0 ? mainButtonPrefab : buttonPrefab, buttons).Set(code, () => action());
            }
            gameObject.SetActive(true);
        }

        /// <summary>Whether the keys that the player presses go to the box of the dialog.</summary>
        public bool IsWriting => IsOpen && input.isFocused;

        public string Answer
        {
            get => input.text;
            set => input.text = value;
        }

        /// <summary>Changes the detail of the dialog that is open. Null hides it.</summary>
        public void SetDetail(string code, params object[] args)
        {
            detail.gameObject.SetActive(!string.IsNullOrEmpty(code));
            detail.Set(code, args);
        }

        /// <summary>Adds the points of the run to the dialog that is open.</summary>
        public void ShowScore(long points)
        {
            score.Set("fin.puntos", points);
            score.gameObject.SetActive(true);
        }

        /// <summary>Adds the seed to the dialog that is open, with a button that copies it.</summary>
        public void ShowSeed(string newSeed)
        {
            seed = newSeed;
            seedText.Set("seed.valor", seed);
            copyButton.SetText("seed.copiar");
            seedBox.SetActive(true);
        }

        /// <summary>Adds the volumes of the sound to the dialog that is open.</summary>
        public void ShowVolumes() => volumes.SetActive(true);

        public void CopySeed()
        {
            if (Browser.IsWeb)
            {
                Browser.ShowText(Texts.Get("seed.valor", seed), seed, Texts.Get("seed.copiar"), Texts.Get("menu.volver"));
                return;
            }
            GUIUtility.systemCopyBuffer = seed;
            copyButton.SetText("seed.copiada");
        }

        public void Close() => gameObject.SetActive(false);
    }
}
