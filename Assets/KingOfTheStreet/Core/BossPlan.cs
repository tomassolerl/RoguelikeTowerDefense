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
        /// <summary>The road starts one cell outside the grid.</summary>
        private const float start = 1f;

        private readonly Queue<float> dashes = new Queue<float>();
        private readonly Queue<(float place, int cats)> sleeps = new Queue<(float, int)>();
        private readonly Queue<(float place, int size)> bags = new Queue<(float, int)>();
        private readonly Queue<float> parcels = new Queue<float>();
        private readonly Queue<float> umbrellas = new Queue<float>();
        private readonly Queue<float> flights = new Queue<float>();
        private readonly Queue<float> catches = new Queue<float>();
        private readonly Queue<float> howls = new Queue<float>();
        private readonly Queue<float> meals = new Queue<float>();

        /// <summary>To choose who is affected.</summary>
        internal Random Random { get; }
        /// <summary>The troops that it has already tried to move, has greeted or has caught.</summary>
        internal readonly HashSet<Troop> Passed = new HashSet<Troop>();
        /// <summary>How many it has distracted. The ones that the player has already moved count too.</summary>
        internal int Slept;
        /// <summary>Whether it takes the next cat that it goes by.</summary>
        internal bool WantsCat;

        /// <param name="troops">How many there are on the map.</param>
        internal BossPlan(Spawn boss, Route route, int troops, Random random)
        {
            EnemyData data = boss.Enemy;
            var places = new SeededRandom(random.Next());
            Random = new SeededRandom(random.Next());

            Spread(dashes, data.dashes, boss.Speed * data.dashSpeed * data.dashTime, data.dashFree, route, places);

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

            if (data.bagEvery > 0f)
                for (float place = data.bagEvery; place < route.Goal; place += data.bagEvery)
                    bags.Enqueue((place, places.Next(data.minBag, data.maxBag + 1)));
            if (data.parcelEvery > 0f)
                for (float place = data.parcelEvery; place < route.Goal; place += data.parcelEvery)
                    parcels.Enqueue(place);
            Spread(umbrellas, data.umbrellas, boss.Speed * (1f - data.umbrellaSlow) * data.umbrellaTime, data.umbrellaFree, route, places);
            Spread(flights, data.flights, boss.Speed * data.flightTime, data.flightFree, route, places);
            Spread(catches, data.catches, boss.Speed * data.catchTime, 0f, route, places);
            // It stands still meanwhile, so they take up no road.
            Spread(howls, data.howls, 0f, data.howlFree, route, places);
            Spread(meals, data.meals, 0f, data.mealFree, route, places);
        }

        /// <summary>One place in each equal part of the road, with room to finish in it and before the last stretch.</summary>
        /// <param name="length">In cells: what it covers each time.</param>
        /// <param name="free">In cells: the last stretch.</param>
        private static void Spread(Queue<float> places, int count, float length, float free, Route route, Random random)
        {
            float end = route.Goal - free;
            for (int i = 0; i < count; i++)
            {
                // On a short road, the last parts can start where there is no room left. Then they come a little earlier.
                float to = Math.Min(end - length * (count - i), route.Goal * (i + 1) / count - length);
                float from = Math.Min(to, Math.Max(start, route.Goal * i / count));
                places.Enqueue(Between(from, to, random));
            }
        }

        /// <summary>Whether it starts to run now. Each place counts once, even if something sends it back.</summary>
        internal bool DashesAt(float distance) => Passes(dashes, distance);

        internal bool OpensAt(float distance) => Passes(umbrellas, distance);

        internal bool FliesAt(float distance) => Passes(flights, distance);

        internal bool CatchesAt(float distance) => Passes(catches, distance);

        internal bool HowlsAt(float distance) => Passes(howls, distance);

        internal bool EatsAt(float distance) => Passes(meals, distance);

        internal bool LeavesParcelAt(float distance) => Passes(parcels, distance);

        /// <summary>How many enemies are in the bag that it drops now. Zero if it drops none.</summary>
        internal int BagAt(float distance)
        {
            if (bags.Count == 0 || distance < bags.Peek().place)
                return 0;
            return bags.Dequeue().size;
        }

        private static bool Passes(Queue<float> places, float distance)
        {
            if (places.Count == 0 || distance < places.Peek())
                return false;
            places.Dequeue();
            return true;
        }

        /// <summary>How many cats it tries to distract now.</summary>
        internal int SleepersAt(float distance)
        {
            if (sleeps.Count == 0 || distance < sleeps.Peek().place)
                return 0;
            return sleeps.Dequeue().cats;
        }

        private static float Between(float min, float max, Random random) => min + Math.Max(0f, max - min) * (float)random.NextDouble();
    }
}
