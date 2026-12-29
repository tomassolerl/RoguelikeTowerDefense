using System;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A panel over a dimmed screen, with a title, an optional detail and a column of buttons.</summary>
    public sealed class Dialog : MonoBehaviour
    {
        [SerializeField] private LocalizedText title;
        [SerializeField] private LocalizedText detail;
        [Tooltip("Only shows when the dialog asks for something.")]
        [SerializeField] private InputField input;
        [Tooltip("Holds the buttons, which are created each time that it opens.")]
        [SerializeField] private Transform buttons;
        [SerializeField] private TextButton buttonPrefab;

        public bool IsOpen => gameObject.activeSelf;

        public void Open(string titleCode, string detailCode, object[] detailArgs, params (string code, Action action)[] options)
        {
            input.gameObject.SetActive(false);
            title.Set(titleCode);
            SetDetail(detailCode, detailArgs ?? new object[0]);
            foreach (Transform old in buttons)
            {
                // It stays until the end of the frame, and the layout would count it.
                old.gameObject.SetActive(false);
                Destroy(old.gameObject);
            }
            foreach ((string code, Action action) in options)
                Instantiate(buttonPrefab, buttons).Set(code, () => action());
            gameObject.SetActive(true);
        }

        /// <summary>The same, with a box where the player writes. <see cref="Answer"/> has what it says.</summary>
        public void Ask(string titleCode, string detailCode, params (string code, Action action)[] options)
        {
            Open(titleCode, detailCode, null, options);
            Answer = "";
            input.gameObject.SetActive(true);
            input.ActivateInputField();
        }

        public string Answer
        {
            get => input.text;
            set => input.text = value;
        }

        /// <summary>Changes the detail of the dialog that is open.</summary>
        public void SetDetail(string code, params object[] args) => detail.Set(code, args);

        public void Close() => gameObject.SetActive(false);
    }
}
