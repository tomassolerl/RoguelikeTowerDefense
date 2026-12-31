using System;
using System.Collections.Generic;
using System.Text;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// The progress of the player as a text that they can copy and paste, to keep it or to take it to another device. Inside
    /// it is the same file that the game saves, made smaller, and a check that finds the codes with something missing.
    /// </summary>
    public static class SaveCode
    {
        /// <summary>Says that it is one of these codes, and how it is written.</summary>
        public const string Start = "KING1-";

        // Far more than any progress takes. It stops a broken code from filling the memory.
        private const int MaxLength = 1 << 20;
        private const int CheckLength = 4;

        // A piece that has already come out is told as how far back it is and how long: 3 bytes in all.
        private const int MaxPlain = 128;
        private const int MinRepeat = 4;
        private const int MaxRepeat = MinRepeat + 127;
        private const int MaxBack = 65535;

        public static string Write(string file)
        {
            byte[] plain = Encoding.UTF8.GetBytes(file);
            var bytes = new List<byte>(BytesOf(CheckOf(plain)));
            bytes.AddRange(Shrink(plain));
            return Start + Convert.ToBase64String(bytes.ToArray());
        }

        /// <param name="code">What the player has pasted. Spaces and line breaks, which some apps add, do not matter.</param>
        /// <param name="file">What <see cref="Write"/> took. Null if it is not a whole code.</param>
        public static bool TryRead(string code, out string file)
        {
            file = null;
            var clean = new StringBuilder();
            foreach (char c in code ?? "")
                // Some apps also add marks that cannot be seen.
                if (c > ' ' && c < 127)
                    clean.Append(c);
            string text = clean.ToString();
            if (!text.StartsWith(Start, StringComparison.OrdinalIgnoreCase) || text.Length > MaxLength)
                return false;
            byte[] bytes;
            try
            {
                bytes = Convert.FromBase64String(text.Substring(Start.Length));
            }
            catch (FormatException)
            {
                return false;
            }
            if (bytes.Length <= CheckLength || !TryGrow(bytes, CheckLength, out byte[] plain))
                return false;
            byte[] check = BytesOf(CheckOf(plain));
            for (int i = 0; i < CheckLength; i++)
                if (bytes[i] != check[i])
                    return false;
            file = Encoding.UTF8.GetString(plain);
            return true;
        }

        private static List<byte> Shrink(byte[] plain)
        {
            var result = new List<byte>();
            // Where each group of bytes came out for the last time.
            var last = new Dictionary<int, int>();
            int pending = 0;
            int place = 0;
            while (place < plain.Length)
            {
                int length = 0, back = 0;
                if (place + MinRepeat <= plain.Length)
                {
                    int group = plain[place] | plain[place + 1] << 8 | plain[place + 2] << 16 | plain[place + 3] << 24;
                    if (last.TryGetValue(group, out int before) && place - before <= MaxBack)
                    {
                        back = place - before;
                        while (length < MaxRepeat && place + length < plain.Length && plain[before + length] == plain[place + length])
                            length++;
                    }
                    last[group] = place;
                }
                if (length < MinRepeat)
                {
                    place++;
                    if (place - pending == MaxPlain)
                    {
                        AddPlain(result, plain, pending, place);
                        pending = place;
                    }
                    continue;
                }
                AddPlain(result, plain, pending, place);
                result.Add((byte)(128 + length - MinRepeat));
                result.Add((byte)back);
                result.Add((byte)(back >> 8));
                place += length;
                pending = place;
            }
            AddPlain(result, plain, pending, place);
            return result;
        }

        private static void AddPlain(List<byte> result, byte[] plain, int from, int to)
        {
            if (from == to)
                return;
            result.Add((byte)(to - from - 1));
            for (int i = from; i < to; i++)
                result.Add(plain[i]);
        }

        private static bool TryGrow(byte[] bytes, int place, out byte[] plain)
        {
            plain = null;
            var result = new List<byte>();
            while (place < bytes.Length)
            {
                int mark = bytes[place++];
                if (mark < 128)
                {
                    if (place + mark + 1 > bytes.Length)
                        return false;
                    for (int i = 0; i <= mark; i++)
                        result.Add(bytes[place++]);
                }
                else
                {
                    if (place + 2 > bytes.Length)
                        return false;
                    int from = result.Count - (bytes[place] | bytes[place + 1] << 8);
                    place += 2;
                    if (from < 0 || from == result.Count)
                        return false;
                    for (int i = 0; i < mark - 128 + MinRepeat; i++)
                        result.Add(result[from + i]);
                }
                if (result.Count > MaxLength)
                    return false;
            }
            plain = result.ToArray();
            return true;
        }

        // FNV-1a.
        private static uint CheckOf(byte[] bytes)
        {
            uint check = 2166136261;
            unchecked
            {
                foreach (byte b in bytes)
                    check = (check ^ b) * 16777619;
            }
            return check;
        }

        // The same order on every device, unlike BitConverter.
        private static byte[] BytesOf(uint number) =>
            new[] { (byte)number, (byte)(number >> 8), (byte)(number >> 16), (byte)(number >> 24) };
    }
}
