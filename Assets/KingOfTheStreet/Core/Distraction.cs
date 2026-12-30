using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>A moment of a phase when some cats stop attacking, until the player moves them.</summary>
    public sealed class Distraction
    {
        /// <summary>Starts at zero.</summary>
        public int Wave { get; }
        /// <summary>From 0 to 1: how much of the wave has come out by then.</summary>
        public float Moment { get; }
        /// <summary>Fewer get distracted if there are not that many on the map.</summary>
        public int Cats { get; }

        private Distraction(int wave, float moment, int cats)
        {
            Wave = wave;
            Moment = moment;
            Cats = cats;
        }

        /// <summary>The ones of a whole phase, from the first wave to the last. At most one for each wave.</summary>
        public static List<Distraction> Plan(PhaseData phase, Random random)
        {
            var plan = new List<Distraction>();
            DistractionData limits = phase.distraction;
            if (limits == null || limits.maxCats <= 0)
                return plan;

            var waves = new List<int>();
            for (int wave = Math.Max(1, limits.firstWave) - 1; wave < phase.waves.Length; wave++)
                waves.Add(wave);
            int count = random.Next(limits.minWaves, limits.maxWaves + 1);
            for (int i = 0; i < count && waves.Count > 0; i++)
            {
                int place = random.Next(waves.Count);
                float moment = limits.minMoment + (limits.maxMoment - limits.minMoment) * (float)random.NextDouble();
                plan.Add(new Distraction(waves[place], moment, random.Next(1, limits.maxCats + 1)));
                waves.RemoveAt(place);
            }
            plan.Sort((a, b) => a.Wave.CompareTo(b.Wave));
            return plan;
        }
    }
}
