using System;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Every text that the player reads comes from here, by its code and in the current language.</summary>
    public static class Texts
    {
        public static readonly string[] Languages = { "es", "en" };
        private const string PreferenceKey = "language";

        private static string language;
        private static TextTable table;

        /// <summary>Raised after the language changes, so that texts on screen can refresh.</summary>
        public static event Action Changed;

        public static string Language
        {
            get
            {
                EnsureLoaded();
                return language;
            }
            set
            {
                Load(value);
                PlayerPrefs.SetString(PreferenceKey, value);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static string Get(string code, params object[] args)
        {
            EnsureLoaded();
            return table.Get(code, args);
        }

        // Static state survives between plays when the editor does not reload the domain.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            table = null;
            Changed = null;
        }

        private static void EnsureLoaded()
        {
            if (table != null)
                return;
            string system = Application.systemLanguage == SystemLanguage.Spanish ? "es" : "en";
            string saved = PlayerPrefs.GetString(PreferenceKey, system);
            Load(Array.IndexOf(Languages, saved) >= 0 ? saved : system);
        }

        private static void Load(string newLanguage)
        {
            var file = Resources.Load<TextAsset>("Texts/" + newLanguage);
            table = new TextTable(JsonUtility.FromJson<TextFile>(file.text));
            language = newLanguage;
        }
    }
}
