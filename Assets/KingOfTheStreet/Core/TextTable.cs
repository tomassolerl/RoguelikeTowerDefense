using System;
using System.Collections.Generic;
using System.Globalization;

namespace KingOfTheStreet.Core
{
    /// <summary>Mirrors the files in Resources/Texts, one per language.</summary>
    [Serializable]
    public sealed class TextFile
    {
        public string language;

        // Fonts of Resources/Fonts, for the languages whose characters the fonts of the scene do not have.
        public string titleFont;
        public string bodyFont;

        public TextEntry[] entries;
    }

    [Serializable]
    public sealed class TextEntry
    {
        public string key;
        public string value;
    }

    public sealed class TextTable
    {
        private readonly Dictionary<string, string> values = new Dictionary<string, string>();

        // Numbers follow the language of the game, not that of the computer.
        private readonly CultureInfo culture;

        public TextTable(TextFile file)
        {
            culture = CultureInfo.GetCultureInfo(file.language);
            foreach (TextEntry entry in file.entries)
                values.Add(entry.key, entry.value);
        }

        public IReadOnlyCollection<string> Keys => values.Keys;

        public bool Has(string key) => key != null && values.ContainsKey(key);

        /// <summary>A missing text shows its key, which makes the gap easy to spot in the game.</summary>
        public string Get(string key, params object[] args)
        {
            if (!values.TryGetValue(key, out string value))
                return key;
            return args.Length == 0 ? value : string.Format(culture, value, args);
        }
    }
}
