using System;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// When the cats fall asleep in the endless mode: some at almost the same time, and then nobody for a long while. It
    /// only counts the time of the waves, and not the wait between them.
    /// </summary>
    public sealed class Naps
    {
        private readonly NapData data;
        private readonly Random moments;
        private float wait;
        /// <summary>Moments left before the next long rest.</summary>
        private int left;

        /// <param name="random">The moments come from it, so the same seed gives the same ones.</param>
        public Naps(NapData data, Random random)
        {
            this.data = data;
            moments = random;
            // Which cats fall asleep depends on the ones on the map, so it cannot use up the numbers of the moments.
            Random = new SeededRandom(random.Next());
            wait = Between(data.minRest, data.maxRest);
        }

        /// <summary>To choose who falls asleep.</summary>
        internal Random Random { get; }

        /// <summary>Returns how many cats fall asleep now, which is almost always zero.</summary>
        /// <param name="wave">The one being fought. Starts at zero.</param>
        public int Advance(float seconds, int wave)
        {
            wait -= seconds;
            if (wait > 0f)
                return 0;
            if (left == 0)
                left = moments.Next(data.minMoments, data.maxMoments + 1) + wave / data.wavesPerMoment;
            left--;
            wait += left > 0 ? Between(data.minGap, data.maxGap) : Between(data.minRest, data.maxRest);
            return moments.Next(1, data.maxCats + 1);
        }

        private float Between(float min, float max) => min + (max - min) * (float)moments.NextDouble();
    }
}
