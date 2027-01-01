using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>The corner of the main menu that shows the name of the player, which brings their progress to any device. The whole box is a button.</summary>
    public sealed class AccountBox : MonoBehaviour
    {
        // Not "code", which is only for the texts of the game.
        private const string HiddenKey = "hidesPlayer";

        [SerializeField] private GameObject box;
        [SerializeField] private LocalizedText title;
        [SerializeField] private Text player;
        [Tooltip("In order, until one has all the letters of the name, which can be in any language. Files of Resources/Fonts.")]
        [SerializeField] private string[] otherFonts = { "KingTitleJapanese", "KingTitleChinese" };
        [Tooltip("The one of the name in the languages that have none of their own.")]
        [SerializeField] private Font usualFont;

        private string shown;
        private string shownTitle;

        private void OnEnable() => Texts.Changed += Forget;

        private void OnDisable() => Texts.Changed -= Forget;

        // The language has changed the font of the name, so the next frame chooses it again.
        private void Forget() => shown = null;

        /// <summary>Whether only the name shows, without the tag, for those who show their screen to others.</summary>
        public static bool IsHidden
        {
            get => Preferences.Get(HiddenKey, 0) != 0;
            set => Preferences.Set(HiddenKey, value ? 1 : 0);
        }

        /// <param name="cloud">Null if the game has no server, and then there is no box.</param>
        public void Refresh(CloudSync cloud)
        {
            if (box.activeSelf != (cloud != null))
                box.SetActive(cloud != null);
            if (cloud == null)
                return;
            string newTitle = cloud.Name == null ? "jugador.sin_nombre" : cloud.IsOffline ? "jugador.sin_conexion" : "jugador.titulo";
            if (newTitle != shownTitle)
                title.Set(shownTitle = newTitle);
            string name = cloud.Name == null ? Texts.Get("jugador.elegir") : IsHidden ? Hide(cloud.Name) : cloud.Name;
            if (name == shown)
                return;
            player.text = shown = name;
            player.font = FontFor(name);
        }

        public static string Hide(string name) => name.Substring(0, name.LastIndexOf(PlayerName.Mark) + 1) + "***";

        private Font FontFor(string text)
        {
            Font usual = Texts.FontFor(true);
            if (usual == null)
                usual = usualFont;
            if (Has(usual, text))
                return usual;
            foreach (string file in otherFonts)
            {
                Font font = Resources.Load<Font>("Fonts/" + file);
                if (font != null && Has(font, text))
                    return font;
            }
            return usual;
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
