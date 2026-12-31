using System;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Every text that the player reads comes from here, by its code and in the current language.</summary>
    public static class Texts
    {
        /// <summary>The first one is the language of the game until the player chooses another.</summary>
        public static readonly string[] Languages = { "en", "es", "zh-CN", "ja" };
        private const string PreferenceKey = "language";
        /// <summary>What the code of a text ends in when it is only for those who touch the screen, who have no click or right button.</summary>
        private const string TouchEnd = "_tactil";

        private static string language;
        private static TextTable table;
        private static Font titleFont;
        private static Font bodyFont;

        /// <summary>Raised after the language changes, or the player goes from the mouse to the screen, so that texts on screen can refresh.</summary>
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
                Preferences.Set(PreferenceKey, value);
                Preferences.Save();
                Changed?.Invoke();
            }
        }

        public static string Get(string code, params object[] args)
        {
            EnsureLoaded();
            string touch = TouchMode.IsOn && !string.IsNullOrEmpty(code) ? code + TouchEnd : code;
            return table.Get(table.Has(touch) ? touch : code, args);
        }

        /// <summary>The font that the current language needs. Null if those of the scene are enough.</summary>
        public static Font FontFor(bool isTitle)
        {
            EnsureLoaded();
            return isTitle ? titleFont : bodyFont;
        }

        // Static state survives between plays when the editor does not reload the domain.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void Reset()
        {
            table = null;
            Changed = null;
            TouchMode.Changed -= Refresh;
            TouchMode.Changed += Refresh;
        }

        private static void Refresh() => Changed?.Invoke();

        private static void EnsureLoaded()
        {
            if (table != null)
                return;
            string saved = Preferences.Get(PreferenceKey, Languages[0]);
            Load(Array.IndexOf(Languages, saved) >= 0 ? saved : Languages[0]);
        }

        private static void Load(string newLanguage)
        {
            var file = JsonUtility.FromJson<TextFile>(Resources.Load<TextAsset>("Texts/" + newLanguage).text);
            table = new TextTable(file);
            titleFont = LoadFont(file.titleFont);
            bodyFont = LoadFont(file.bodyFont);
            language = newLanguage;
        }

        private static Font LoadFont(string name) => string.IsNullOrEmpty(name) ? null : Resources.Load<Font>("Fonts/" + name);
    }
}
