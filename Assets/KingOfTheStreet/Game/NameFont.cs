using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>The font for the name of a player, which can be in any language, whatever the one of the game.</summary>
    public static class NameFont
    {
        /// <summary>In order, until one has all the letters. Files of Resources/Fonts.</summary>
        private static readonly string[] Others = { "KingTitleJapanese", "KingTitleChinese" };

        /// <param name="usual">That of the languages that have none of their own.</param>
        public static Font For(string text, Font usual)
        {
            Font font = Texts.FontFor(true);
            if (font == null)
                font = usual;
            if (Has(font, text))
                return font;
            foreach (string file in Others)
            {
                Font other = Resources.Load<Font>("Fonts/" + file);
                if (other != null && Has(other, text))
                    return other;
            }
            return font;
        }

        private static bool Has(Font font, string text)
        {
            foreach (char c in text)
                if (c != ' ' && !font.HasCharacter(c))
                    return false;
            return true;
        }
    }
}
