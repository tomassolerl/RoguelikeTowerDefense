using System;
using System.Globalization;

namespace KingOfTheStreet.Core
{
    public enum SeedCheck
    {
        Valid,
        NotASeed,
        /// <summary>It comes from a version of the game that made other maps or other waves.</summary>
        OtherGeneration
    }

    /// <summary>
    /// What the player sees of a run, such as 1-482913057: the generation, which is the version of the maps and waves, and
    /// the number that all of them come from. The same seed always gives the same run.
    /// </summary>
    public static class RunSeed
    {
        /// <summary>Nine digits at most.</summary>
        public const int Max = 999999999;

        public static int New() => new Random().Next(1, Max + 1);

        public static string Format(int generation, int seed) =>
            generation.ToString(CultureInfo.InvariantCulture) + "-" + seed.ToString(CultureInfo.InvariantCulture);

        /// <param name="generation">The one of this version of the game.</param>
        public static SeedCheck Read(string text, int generation, out int seed)
        {
            seed = 0;
            string[] parts = (text ?? "").Trim().Split('-');
            if (parts.Length != 2 || !TryNumber(parts[0], out int from) || !TryNumber(parts[1], out int number) || number > Max)
                return SeedCheck.NotASeed;
            if (from != generation)
                return SeedCheck.OtherGeneration;
            seed = number;
            return SeedCheck.Valid;
        }

        private static bool TryNumber(string text, out int number) =>
            int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out number) && number > 0;
    }

    /// <summary>
    /// Random numbers that are the same on every platform and version of .NET, which does not promise it for its own.
    /// </summary>
    public sealed class SeededRandom : Random
    {
        private ulong state;

        /// <param name="parts">Each part of a run has its own, so that nothing that happens in one changes another.</param>
        public SeededRandom(params int[] parts) : base(0)
        {
            foreach (int part in parts)
            {
                state ^= (uint)part;
                state = NextNumber();
            }
        }

        // SplitMix64, by Sebastiano Vigna, in the public domain.
        private ulong NextNumber()
        {
            unchecked
            {
                ulong z = state += 0x9E3779B97F4A7C15UL;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }

        protected override double Sample() => (NextNumber() >> 11) / (double)(1UL << 53);

        public override double NextDouble() => Sample();

        public override int Next() => Next(0, int.MaxValue);

        public override int Next(int maxValue) => Next(0, maxValue);

        public override int Next(int minValue, int maxValue) =>
            minValue + (int)(Sample() * ((long)maxValue - minValue));
    }
}
