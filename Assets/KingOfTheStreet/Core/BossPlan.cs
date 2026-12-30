using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// What a boss does along the road and where. It is worked out when it comes out, from numbers that are only for it, so
    /// the same seed gives the same places. Which cats it affects also depends on the ones on the map.
    /// </summary>
    internal sealed class BossPlan
    {
        private readonly Queue<float> dashes = new Queue<float>();
        private readonly Queue<(float place, int cats)> sleeps = new Queue<(float, int)>();

        /// <summary>To choose who is affected.</summary>
        internal Random Random { get; }
        /// <summary>The troops that it has already tried to move.</summary>
        internal readonly HashSet<Troop> Passed = new HashSet<Troop>();
        /// <summary>How many it has put to sleep. The ones that wake up count too.</summary>
        internal int Slept;

        /// <param name="troops">How many there are on the map.</param>
        internal BossPlan(Spawn boss, Route route, int troops, Random random)
        {
            EnemyData data = boss.Enemy;
            var places = new SeededRandom(random.Next());
            Random = new SeededRandom(random.Next());

            // The road starts one cell outside the grid. It has to stop running before the last stretch.
            const float start = 1f;
            float length = boss.Speed * data.dashSpeed * data.dashTime, end = route.Goal - data.dashFree - length;
            for (int i = 0; i < data.dashes; i++)
            {
                float from = Math.Max(start, route.Goal * i / data.dashes);
                float to = Math.Min(end, route.Goal * (i + 1) / data.dashes - length);
                dashes.Enqueue(Between(Math.Min(from, end), Math.Max(from, to), places));
            }

            var groups = new List<int>();
            for (int left = (int)(troops * data.sleepShare); left > 0;)
            {
                int cats = Math.Min(left, places.Next(1, Math.Max(1, data.sleepCats) + 1));
                groups.Add(cats);
                left -= cats;
            }
            // One group in each equal part of the road, away from its ends so that two of them do not come together.
            const float edge = 0.2f;
            float part = groups.Count > 0 ? (route.Goal - start) / groups.Count : 0f;
            for (int i = 0; i < groups.Count; i++)
                sleeps.Enqueue((start + part * (i + Between(edge, 1f - edge, places)), groups[i]));
        }

        /// <summary>Whether it starts to run now. Each place counts once, even if something sends it back.</summary>
        internal bool DashesAt(float distance)
        {
            if (dashes.Count == 0 || distance < dashes.Peek())
                return false;
            dashes.Dequeue();
            return true;
        }

        /// <summary>How many cats it tries to put to sleep now.</summary>
        internal int SleepersAt(float distance)
        {
            if (sleeps.Count == 0 || distance < sleeps.Peek().place)
                return 0;
            return sleeps.Dequeue().cats;
        }

        private static float Between(float min, float max, Random random) => min + Math.Max(0f, max - min) * (float)random.NextDouble();
    }
}
