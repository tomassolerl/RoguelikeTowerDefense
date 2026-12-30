using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;

// This file does not use Unity, so that the tests can run it. The rules of the game know nothing about it.
namespace KingOfTheStreet.Game
{
    /// <summary>What sounds once. The scene keeps the numbers, so a new one goes at the end.</summary>
    public enum Effect
    {
        /// <summary>Nothing sounds.</summary>
        None,
        Button,
        PlaceCat,
        Upgrade,
        Sell,
        Denied,
        Meow,
        Scratch,
        Throw,
        Stain,
        Splash,
        BowlingBall,
        Laser,
        MouseWeakened,
        BirdWeakened,
        EnemyEscaped,
        WaveStart,
        WaveCleared,
        Boss,
        Ability,
        CatAsleep,
        NewCat,
        PhaseCleared,
        Defeat
    }

    /// <summary>The tracks of each music, which play at once. The order is the one of <see cref="SoundRules.Tracks"/>.</summary>
    public enum MusicLayer
    {
        Calm,
        Wave,
        Boss
    }

    public static class SoundRules
    {
        /// <summary>How the file of each layer ends.</summary>
        public static readonly string[] Tracks = { "_calm", "_wave", "_boss" };

        /// <param name="session">Null outside a run.</param>
        public static bool HasBoss(GameSession session)
        {
            if (session == null || session.State != SessionState.Fighting)
                return false;
            foreach (Enemy enemy in session.Enemies)
                if (enemy.IsBoss && enemy.IsActive)
                    return true;
            return false;
        }

        /// <param name="session">Null outside a run.</param>
        public static bool Plays(MusicLayer layer, GameSession session)
        {
            switch (layer)
            {
                case MusicLayer.Calm: return true;
                case MusicLayer.Wave: return session != null && session.State == SessionState.Fighting;
                default: return HasBoss(session);
            }
        }

        /// <summary>What sounds when the run goes from one state to another.</summary>
        public static Effect OfChange(SessionState before, SessionState now)
        {
            if (now == before)
                return Effect.None;
            switch (now)
            {
                case SessionState.Fighting: return Effect.WaveStart;
                case SessionState.Waiting: return before == SessionState.Fighting ? Effect.WaveCleared : Effect.None;
                case SessionState.Lost: return Effect.Defeat;
                default: return Effect.PhaseCleared;
            }
        }

        /// <summary>From what the player chooses, from 0 to 100, to what the speakers get, from 0 to 1. The ear does not hear in a straight line.</summary>
        public static float GainOf(int volume) => (float)Math.Pow(Math.Max(0, Math.Min(100, volume)) / 100.0, 1.6);
    }

    /// <summary>Decides which effects sound, so that many cats at once do not tire or saturate. It counts real time, not the time of the run.</summary>
    public sealed class EffectLimiter
    {
        private readonly float gap;
        private readonly int maxEqual;
        private readonly int maxTotal;
        private readonly List<(Effect effect, double start, double end)> playing = new List<(Effect, double, double)>();

        /// <param name="newGap">Seconds before the same effect can sound again.</param>
        public EffectLimiter(float newGap, int newMaxEqual, int newMaxTotal)
        {
            gap = newGap;
            maxEqual = newMaxEqual;
            maxTotal = newMaxTotal;
        }

        /// <summary>Whether it can sound now. If so, it counts as playing.</summary>
        /// <param name="always">For the ones that no other can silence. They still count for the rest.</param>
        public bool TryPlay(Effect effect, double now, double length, bool always)
        {
            // The ones that have ended are kept for as long as the gap needs them.
            playing.RemoveAll(p => p.end <= now && p.start + gap <= now);
            if (!always)
            {
                int total = 0;
                int equal = 0;
                foreach ((Effect other, double start, double end) in playing)
                {
                    if (other == effect && now < start + gap)
                        return false;
                    if (end <= now)
                        continue;
                    total++;
                    if (other == effect)
                        equal++;
                }
                if (equal >= maxEqual || total >= maxTotal)
                    return false;
            }
            playing.Add((effect, now, now + length));
            return true;
        }
    }
}
