using System;

namespace KingOfTheStreet.Core
{
    /// <summary>In which language the game speaks the first time, before the player chooses one.</summary>
    public static class DeviceLanguage
    {
        /// <param name="preferred">The codes of the languages of the device, such as "es-ES,en", with the one that the player likes best first.</param>
        /// <param name="available">Those of the game. The first one is for everybody else.</param>
        public static string Choose(string preferred, string[] available)
        {
            foreach (string code in (preferred ?? "").Split(','))
            {
                string wanted = BaseOf(code);
                // Whoever has the device in another language of Spain reads Spanish.
                if (wanted == "ca" || wanted == "eu" || wanted == "gl")
                    wanted = "es";
                string found = wanted == "" ? null : Array.Find(available, a => BaseOf(a) == wanted);
                if (found != null)
                    return found;
            }
            return available[0];
        }

        // Without the country: a phone of Mexico says es-MX, and one of Taiwan, zh-TW.
        private static string BaseOf(string code) => code.Trim().Split('-', '_')[0].ToLowerInvariant();
    }
}
