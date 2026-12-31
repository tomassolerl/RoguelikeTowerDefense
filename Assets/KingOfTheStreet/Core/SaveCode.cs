using System;
using System.Collections.Generic;
using System.Text;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// The progress of the player as a text that they can copy and paste, to keep it or to take it to another device. Inside
    /// it is all that the game saves, and a check that finds the codes with something missing.
    /// </summary>
    public static class SaveCode
    {
        /// <summary>Says that it is one of the short ones, which only have letters and numbers.</summary>
        public const string ShortStart = "K2";
        /// <summary>Says that it has the whole file. It is far longer, and only for what does not fit in the short ones.</summary>
        public const string Start = "KING1-";

        private const string Digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        private const int ShortCheckLength = 3;
        // Ten times what everything takes.
        private const int MaxShortLength = 4000;

        // Far more than any progress takes. It stops a broken code from filling the memory.
        private const int MaxLength = 1 << 20;
        private const int CheckLength = 4;

        // A piece that has already come out is told as how far back it is and how long: 3 bytes in all.
        private const int MaxPlain = 128;
        private const int MinRepeat = 4;
        private const int MaxRepeat = MinRepeat + 127;
        private const int MaxBack = 65535;

        /// <summary>The short one. Null if the progress has something that does not fit in it.</summary>
        public static string WriteShort(ProgressFile file)
        {
            byte[] content = ShortSave.Write(file);
            if (content == null)
                return null;
            byte[] check = BytesOf(CheckOf(content));
            var bytes = new List<byte>();
            for (int i = 0; i < ShortCheckLength; i++)
                bytes.Add(check[i]);
            bytes.AddRange(content);
            return ShortStart + ToDigits(bytes);
        }

        /// <param name="code">What the player has pasted, as in <see cref="TryRead"/>.</param>
        /// <param name="isLater">Whether it is a whole code, but of a later version of the game.</param>
        public static bool TryReadShort(string code, out ProgressFile file, out bool isLater)
        {
            file = null;
            isLater = false;
            string text = Clean(code);
            if (!text.StartsWith(ShortStart, StringComparison.OrdinalIgnoreCase) || text.Length > MaxShortLength)
                return false;
            byte[] bytes = FromDigits(text.Substring(ShortStart.Length));
            if (bytes == null || bytes.Length < ShortCheckLength)
                return false;
            var content = new byte[bytes.Length - ShortCheckLength];
            Array.Copy(bytes, ShortCheckLength, content, 0, content.Length);
            byte[] check = BytesOf(CheckOf(content));
            for (int i = 0; i < ShortCheckLength; i++)
                if (bytes[i] != check[i])
                    return false;
            file = ShortSave.Read(content, 0, out isLater);
            return file != null;
        }

        /// <summary>All the bytes as one long number, after a one that keeps the zeros of the start.</summary>
        private static string ToDigits(List<byte> bytes)
        {
            var number = new List<int> { 1 };
            foreach (byte b in bytes)
                number.Add(b);
            var text = new StringBuilder();
            while (number.Count > 0)
                text.Insert(0, Digits[Divide(number, 256, Digits.Length)]);
            return text.ToString();
        }

        private static byte[] FromDigits(string text)
        {
            var number = new List<int>();
            foreach (char c in text)
            {
                int digit = Digits.IndexOf(c);
                if (digit < 0 || number.Count == 0 && digit == 0)
                    return null;
                number.Add(digit);
            }
            var bytes = new List<byte>();
            while (number.Count > 0)
                bytes.Insert(0, (byte)Divide(number, Digits.Length, 256));
            if (bytes.Count == 0 || bytes[0] != 1)
                return null;
            bytes.RemoveAt(0);
            return bytes.ToArray();
        }

        /// <summary>Divides a number, given by its digits, and returns what is left over.</summary>
        private static int Divide(List<int> number, int digits, int by)
        {
            int left = 0;
            for (int i = 0; i < number.Count; i++)
            {
                left = left * digits + number[i];
                number[i] = left / by;
                left %= by;
            }
            int zeros = 0;
            while (zeros < number.Count && number[zeros] == 0)
                zeros++;
            number.RemoveRange(0, zeros);
            return left;
        }

        // Some apps also add marks that cannot be seen.
        private static string Clean(string code)
        {
            var clean = new StringBuilder();
            foreach (char c in code ?? "")
                if (c > ' ' && c < 127)
                    clean.Append(c);
            return clean.ToString();
        }

        /// <summary>The long one.</summary>
        /// <param name="file">The text of the file that the game saves.</param>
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
            string text = Clean(code);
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
