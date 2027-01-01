namespace KingOfTheStreet.Core
{
    /// <summary>
    /// How the player brings their progress to another device: the name that they have chosen and the tag of 3 characters that the
    /// server adds to it, such as Tomás#4YN. The server makes the tags, in Server/src/names.js, and says which names are good.
    /// </summary>
    public static class PlayerName
    {
        public const char Mark = '#';
        private const int TagLength = 3;

        /// <param name="text">As the player writes it: in the tag, small letters count as capitals, and I, L and O as the digits that they look like. It can have lines before, as the note that the game makes.</param>
        public static bool TryRead(string text, out string name, out string tag)
        {
            name = tag = null;
            // Keyboards in Chinese and Japanese write a wider one.
            string whole = (text ?? "").Replace('＃', Mark).Trim();
            int mark = whole.LastIndexOf(Mark);
            if (mark < 1)
                return false;
            string end = whole.Substring(mark + 1).Trim().ToUpperInvariant().Replace('I', '1').Replace('L', '1').Replace('O', '0');
            string start = whole.Substring(0, mark).Trim();
            start = start.Substring(start.LastIndexOf('\n') + 1);
            if (end.Length != TagLength || start.Length == 0)
                return false;
            name = start;
            tag = end;
            return true;
        }

        public static string Format(string name, string tag) => name + Mark + tag;

        /// <summary>What the other players can see.</summary>
        public static string WithoutTag(string whole) => TryRead(whole, out string name, out _) ? name : whole;
    }
}
