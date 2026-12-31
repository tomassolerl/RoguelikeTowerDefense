using System;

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
    /// What the player sees of a run: a code of 8 digits and capital letters, such as BHTKPM61. Inside it are the generation,
    /// which is the version of the maps and waves, and the number that all of them come from. The same seed always gives the
    /// same run.
    /// </summary>
    public static class RunSeed
    {
        public const int Length = 8;

        public const int Max = (1 << SeedBits) - 1;

        /// <summary>The code has no room for a higher one.</summary>
        public const int MaxGeneration = (1 << GenerationBits) - 1;

        // 32 characters, 5 bits each. I, L, O and U are out, because they look like 1, 1, 0 and V.
        private const string Characters = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        private const int CharacterBits = 5;

        // Together they fill all the characters but the last one, which is the check.
        private const int SeedBits = 28;
        private const int GenerationBits = 7;
        private const int Bits = SeedBits + GenerationBits;
        private const ulong Mask = (1UL << Bits) - 1;

        // The first one can be any odd number. The second one undoes it: in the last 35 bits, their product is 1.
        private const ulong Mixer = 0x17F4A7C15UL;
        private const ulong Unmixer = 0x19937733DUL;

        public static int New() => new Random().Next(1, Max + 1);

        public static string Format(int generation, int seed)
        {
            if (generation < 1 || generation > MaxGeneration)
                throw new ArgumentOutOfRangeException(nameof(generation));
            if (seed < 1 || seed > Max)
                throw new ArgumentOutOfRangeException(nameof(seed));
            ulong number = Mix((ulong)generation << SeedBits | (uint)seed);
            var code = new char[Length];
            int check = 0;
            for (int i = 0; i < Length - 1; i++)
            {
                int value = (int)(number >> (Length - 2 - i) * CharacterBits) & 31;
                code[i] = Characters[value];
                check = NextCheck(check, value);
            }
            code[Length - 1] = Characters[check];
            return new string(code);
        }

        /// <param name="text">Small letters count as capitals, and I, L and O as the digits that they look like.</param>
        /// <param name="generation">The one of this version of the game.</param>
        public static SeedCheck Read(string text, int generation, out int seed)
        {
            seed = 0;
            string code = (text ?? "").Trim().ToUpperInvariant().Replace('I', '1').Replace('L', '1').Replace('O', '0');
            if (code.Length != Length)
                return SeedCheck.NotASeed;
            ulong number = 0;
            int check = 0;
            for (int i = 0; i < Length; i++)
            {
                int value = Characters.IndexOf(code[i]);
                if (value < 0 || i == Length - 1 && value != check)
                    return SeedCheck.NotASeed;
                if (i == Length - 1)
                    break;
                number = number << CharacterBits | (uint)value;
                check = NextCheck(check, value);
            }
            number = Unmix(number);
            int from = (int)(number >> SeedBits);
            int made = (int)(number & Max);
            if (from == 0 || made == 0)
                return SeedCheck.NotASeed;
            if (from != generation)
                return SeedCheck.OtherGeneration;
            seed = made;
            return SeedCheck.Valid;
        }

        // Without it, all the codes of a version would start the same, and those of seeds in a row would be almost equal.
        private static ulong Mix(ulong number) => Fold(number * Mixer & Mask) * Mixer & Mask;

        private static ulong Unmix(ulong number) => Fold(number * Unmixer & Mask) * Unmixer & Mask;

        // It undoes itself, because it moves more than half of the bits.
        private static ulong Fold(ulong number) => number ^ number >> Bits / 2 + 1;

        // The check changes with any single wrong character, and when two of them swap places: each place counts a
        // different power of 2 in the field of 32 elements, whose polynomial is x^5 + x^2 + 1.
        private static int NextCheck(int check, int value)
        {
            int next = (check ^ value) << 1;
            return next > 31 ? next ^ 37 : next;
        }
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
