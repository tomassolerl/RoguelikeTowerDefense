using System;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>A panel over a dimmed screen, with a title, an optional detail and a column of buttons.</summary>
    public sealed class Dialog : MonoBehaviour
    {
        [SerializeField] private LocalizedText title;
        [SerializeField] private LocalizedText detail;
        [Tooltip("Holds the buttons, which are created each time that it opens.")]
        [SerializeField] private Transform buttons;
        [SerializeField] private TextButton buttonPrefab;

        public bool IsOpen => gameObject.activeSelf;

        public void Open(string titleCode, string detailCode, object[] detailArgs, params (string code, Action action)[] options)
        {
            title.Set(titleCode);
            detail.Set(detailCode, detailArgs ?? new object[0]);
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

        public void Close() => gameObject.SetActive(false);
    }
}
