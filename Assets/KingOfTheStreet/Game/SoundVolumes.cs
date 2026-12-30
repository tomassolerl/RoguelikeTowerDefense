using UnityEngine;

namespace KingOfTheStreet.Game
{
    public enum SoundChannel
    {
        Music,
        Effects
    }

    /// <summary>What the player chose in the settings, from 0 to 100. It is kept with the language, apart from the progress.</summary>
    public static class SoundVolumes
    {
        public const int Max = 100;

        private static readonly string[] Keys = { "music_volume", "effects_volume" };
        private static readonly int[] Defaults = { 60, 70 };

        public static int Get(SoundChannel channel) =>
            Mathf.Clamp(PlayerPrefs.GetInt(Keys[(int)channel], Defaults[(int)channel]), 0, Max);

        /// <summary>It sounds at once. <see cref="Save"/> writes it to disk.</summary>
        public static void Set(SoundChannel channel, int volume) =>
            PlayerPrefs.SetInt(Keys[(int)channel], Mathf.Clamp(volume, 0, Max));

        public static void Save() => PlayerPrefs.Save();

        /// <summary>From 0 to 1, for an AudioSource.</summary>
        public static float GainOf(SoundChannel channel) => SoundRules.GainOf(Get(channel));
    }
}
