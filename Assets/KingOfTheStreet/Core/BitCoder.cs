using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>How likely a yes is, from the ones that have already come out.</summary>
    internal sealed class Odds
    {
        private int no, yes;

        /// <param name="no">How many of each to start with, as if they had already come out.</param>
        public Odds(int no, int yes)
        {
            this.no = no;
            this.yes = yes;
        }

        /// <summary>Of a yes, out of 65536. Never none nor all.</summary>
        public uint Share => (uint)((2L * yes + 1) * 65536 / (2L * (no + yes) + 2));

        public void Count(bool answer)
        {
            if (answer)
                yes++;
            else
                no++;
        }
    }

    /// <summary>How likely each size of a number is, next to the size of another that it should be like.</summary>
    internal sealed class NumberOdds
    {
        private const int Steps = 4;

        /// <summary>Bits that the number should have when there is nothing to compare it with.</summary>
        public readonly int usual;
        public readonly Odds isZero = new Odds(1, 1);
        public readonly Odds isShorter = new Odds(1, 1);
        private readonly Odds[] shorter = Make(), longer = Make();

        public NumberOdds(int usual) => this.usual = usual;

        /// <summary>Whether it is still further than this many bits away.</summary>
        public Odds GoesOn(bool down, int step) => (down ? shorter : longer)[step < Steps ? step : Steps - 1];

        private static Odds[] Make()
        {
            var odds = new Odds[Steps];
            for (int i = 0; i < Steps; i++)
                odds[i] = new Odds(1, 1);
            return odds;
        }
    }

    /// <summary>
    /// Writes answers and numbers so that the likely ones take less than one bit, and reads them back. It is what is known as an
    /// adaptive arithmetic coder. Only whole numbers, so that it gives the same on every device.
    /// </summary>
    internal sealed class BitCoder
    {
        private const int MaxBits = 31;

        private readonly List<byte> written;
        private readonly byte[] read;
        private int place;
        // What is left of the range, and what has been read of it.
        private uint low, high = uint.MaxValue, value;

        /// <summary>To write.</summary>
        public BitCoder() => written = new List<byte>();

        /// <summary>To read.</summary>
        public BitCoder(byte[] bytes, int start)
        {
            read = bytes;
            place = start;
            for (int i = 0; i < 4; i++)
                value = value << 8 | Next();
        }

        /// <summary>Whether something that nobody writes has been read.</summary>
        public bool IsBroken { get; private set; }

        /// <summary>Writes the answer, or gives the one that it reads.</summary>
        public bool Flag(bool answer, Odds odds)
        {
            answer = Split(answer, odds.Share);
            odds.Count(answer);
            return answer;
        }

        /// <summary>Writes the number, or gives the one that it reads.</summary>
        /// <param name="like">One that it should be like. Zero if there is none.</param>
        public int Number(int number, NumberOdds odds, int like)
        {
            if (Flag(number == 0, odds.isZero))
                return 0;
            int size = SizeOf(number), guess = like > 0 ? SizeOf(like) : odds.usual > 0 ? odds.usual : 1;
            bool down = guess > 1 && Flag(size < guess, odds.isShorter);
            int bits = down ? guess - 1 : guess;
            for (int step = 0; bits > 1 || !down; step++)
            {
                if (!Flag(down ? size < bits : size > bits, odds.GoesOn(down, step)))
                    break;
                bits += down ? -1 : 1;
                if (bits > MaxBits)
                {
                    IsBroken = true;
                    return 0;
                }
            }
            // The first bit of a number is always one.
            int result = 1;
            for (int bit = bits - 2; bit >= 0; bit--)
                result = result << 1 | (Split((number >> bit & 1) != 0, 32768) ? 1 : 0);
            return result;
        }

        private static int SizeOf(int number)
        {
            int size = 0;
            for (; number > 0; number >>= 1)
                size++;
            return size;
        }

        private bool Split(bool answer, uint share)
        {
            uint middle = low + (uint)((ulong)(high - low) * share >> 16);
            if (read != null)
                answer = value <= middle;
            if (answer)
                high = middle;
            else
                low = middle + 1;
            // What both ends share is already settled.
            while ((low ^ high) >> 24 == 0)
            {
                if (read == null)
                    written.Add((byte)(high >> 24));
                else
                    value = value << 8 | Next();
                low <<= 8;
                high = high << 8 | 255;
            }
            return answer;
        }

        // Past the end, all are zeros: the writer counts on it.
        private uint Next() => place < read.Length ? read[place++] : 0u;

        /// <summary>What has been written, with only the bytes that it takes to tell it from anything else.</summary>
        public byte[] Finish()
        {
            for (int shift = 24; low > 0 && shift >= 0; shift -= 8)
            {
                // The first one from the low end on, with zeros after it.
                ulong start = (((ulong)low + (1ul << shift) - 1) >> shift) << shift;
                if (start > high)
                    continue;
                for (int i = 24; i >= shift; i -= 8)
                    written.Add((byte)(start >> i));
                break;
            }
            while (written.Count > 0 && written[written.Count - 1] == 0)
                written.RemoveAt(written.Count - 1);
            return written.ToArray();
        }
    }
}
