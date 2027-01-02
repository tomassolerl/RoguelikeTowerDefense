using System;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Every text that the player reads comes from here, by its code and in the current language.</summary>
    public static class Texts
    {
        /// <summary>The first one is for whoever has the device in a language that the game does not speak.</summary>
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

        // Before anything saves a progress, which is how it knows that the player is new.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureLoaded()
        {
            if (table != null)
                return;
            string saved = Preferences.Get(PreferenceKey, "");
            if (Array.IndexOf(Languages, saved) < 0)
            {
                // The game always started in English until 1.4: whoever already played and never changed it keeps it.
                saved = ProgressStore.Exists ? Languages[0] : DeviceLanguage.Choose(OfDevice(), Languages);
                Preferences.Set(PreferenceKey, saved);
                Preferences.Save();
            }
            Load(saved);
        }

        private static string OfDevice()
        {
            if (Browser.IsWeb)
                return Browser.Languages;
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Spanish:
                case SystemLanguage.Catalan:
                case SystemLanguage.Basque:
                    return "es";
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                case SystemLanguage.ChineseTraditional:
                    return "zh";
                case SystemLanguage.Japanese:
                    return "ja";
                default:
                    return "en";
            }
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
