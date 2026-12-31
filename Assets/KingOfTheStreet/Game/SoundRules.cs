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
        Defeat,
        KiteAttack,
        SurfAttack,
        UfoAttack,
        StoneHit,
        BallHit,
        AbilityHunt,
        AbilityBombardment,
        AbilityBile,
        AbilityBigWave,
        AbilityStrike,
        AbilityRedDot,
        AbilityConcert,
        AbilityWhirl,
        AbilityParty,
        AbilityMothership,
        BossWeakened,
        PoodleDash,
        MopPush,
        ToyCarHorn,
        TruckBag,
        ParcelDrop,
        UmbrellaOpen,
        CrowFly,
        KidLaugh,
        BulldogBark,
        NetCatch,
        WolfHowl,
        ScarecrowWhisper,
        BearEat,
        BearDropsPot,
        CoatOpen,
        PigeonCoo,
        DuckQuack,
        VoleDig,
        VoleSurface,
        EggLaid,
        EggHatch,
        Countdown,
        Danger,
        Victory,
        Record,
        EnemyNew,
        PropMove,
        ShopOpen,
        ShopClose,
        UpgradeReady
    }

    /// <summary>The tracks of each music, which play at once. The order is the one of <see cref="SoundRules.Tracks"/>.</summary>
    public enum MusicLayer
    {
        Calm,
        Wave,
        Boss
    }

    /// <summary>How a sound that goes on changes while it does.</summary>
    public enum LoopChange
    {
        None,
        /// <summary>It grows as the enemy goes along the road.</summary>
        LouderAlongTheRoad,
        /// <summary>It goes higher as the enemy rolls faster.</summary>
        HigherWithTheRoll
    }

    public static class SoundRules
    {
        /// <summary>Whether a scene of the story waits for it to end. It cuts the others short.</summary>
        public static bool EndsBeforeStory(Effect effect) => effect is Effect.BossWeakened or Effect.PhaseCleared or Effect.Victory;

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
                case SessionState.Won: return Effect.Victory;
                default: return Effect.PhaseCleared;
            }
        }

        /// <summary>
        /// Whether a type of enemy is on the map, for the sound that goes on with it. However many there are, it is one sound.
        /// </summary>
        /// <param name="session">Null outside a run.</param>
        /// <param name="amount">From 0 to 1: how far it has changed. The enemy that is farthest counts.</param>
        public static bool Goes(string enemyId, LoopChange change, GameSession session, out float amount)
        {
            amount = 0f;
            if (session == null || session.State != SessionState.Fighting)
                return false;
            bool goes = false;
            foreach (Enemy enemy in session.Enemies)
            {
                if (!enemy.IsActive || enemy.Data.id != enemyId)
                    continue;
                goes = true;
                if (change == LoopChange.LouderAlongTheRoad)
                    amount = Math.Max(amount, Math.Min(1f, enemy.Distance / session.Route.Goal));
                else if (change == LoopChange.HigherWithTheRoll)
                    amount = Math.Max(amount, enemy.Roll);
            }
            return goes;
        }

        /// <summary>Seconds until the next beat of a music that leaves time to get ready.</summary>
        /// <param name="position">Seconds from the start of its file.</param>
        /// <param name="beatsPerMinute">Those of the file, as it was recorded.</param>
        /// <param name="pitch">How much faster it plays now.</param>
        /// <param name="least">Seconds that it has to leave.</param>
        public static double TimeToBeat(double position, double beatsPerMinute, double pitch, double least)
        {
            double beat = 60.0 / beatsPerMinute;
            double soonest = position + least * pitch;
            return (Math.Ceiling(soonest / beat) * beat - position) / pitch;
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
        private readonly List<(Effect effect, double again, double end)> playing = new List<(Effect, double, double)>();

        /// <param name="newGap">Seconds before the same effect can sound again.</param>
        public EffectLimiter(float newGap, int newMaxEqual, int newMaxTotal)
        {
            gap = newGap;
            maxEqual = newMaxEqual;
            maxTotal = newMaxTotal;
        }

        /// <summary>Whether it can sound now. If so, it counts as playing.</summary>
        /// <param name="always">For the ones that no other can silence. They still count for the rest.</param>
        /// <param name="ownGap">Seconds before it can sound again, if it needs more than the usual.</param>
        public bool TryPlay(Effect effect, double now, double length, bool always, float ownGap = 0f)
        {
            // The ones that have ended are kept for as long as the gap needs them.
            playing.RemoveAll(p => p.end <= now && p.again <= now);
            if (!always)
            {
                int total = 0;
                int equal = 0;
                foreach ((Effect other, double again, double end) in playing)
                {
                    if (other == effect && now < again)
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
            playing.Add((effect, now + Math.Max(gap, ownGap), now + length));
            return true;
        }
    }
    /// <summary>
    /// Finds what sounds because of how the run is, and has no event of its own. It compares each frame with the one before.
    /// </summary>
    public sealed class SoundWatch
    {
        private const int Growls = 4;

        private readonly float dangerShare;
        private readonly float whisperEvery;
        private readonly List<Effect> found = new List<Effect>();
        // What was happening in the last frame, and in this one.
        private HashSet<(object, Effect, int)> before = new HashSet<(object, Effect, int)>();
        private HashSet<(object, Effect, int)> now = new HashSet<(object, Effect, int)>();
        private GameSession session;
        private PhaseMap map;
        private int wave;
        private float wait;
        private float whisperLeft;
        private bool isSilenced;
        private bool isInDanger;

        /// <param name="newDangerShare">From 0 to 1: how many of the enemies that lose the run have to escape to warn the player.</param>
        /// <param name="newWhisperEvery">Seconds, while a boss silences any cat.</param>
        public SoundWatch(float newDangerShare, float newWhisperEvery)
        {
            dangerShare = newDangerShare;
            whisperEvery = newWhisperEvery;
        }

        /// <summary>Call it every frame. The list is only good until the next call.</summary>
        /// <param name="current">Null outside a run.</param>
        /// <param name="seconds">Since the last call. Zero while the run is paused.</param>
        public IReadOnlyList<Effect> Refresh(GameSession current, float seconds)
        {
            found.Clear();
            if (current != session)
            {
                session = current;
                map = null;
                isSilenced = false;
                isInDanger = false;
                before.Clear();
            }
            if (session == null)
                return found;

            foreach (Enemy enemy in session.Enemies)
                if (enemy.IsActive)
                    Look(enemy);
            foreach (Bag bag in session.Bags)
                Note(bag, Effect.TruckBag);
            foreach (Egg egg in session.Eggs)
                Note(egg, Effect.EggLaid);
            foreach (Parcel parcel in session.Parcels)
                Note(parcel, Effect.ParcelDrop);
            (before, now) = (now, before);
            now.Clear();

            CountDown();
            Whisper(seconds);
            if (!isInDanger && session.State != SessionState.Lost && session.Escaped >= session.MaxEscaped * dangerShare)
            {
                isInDanger = true;
                found.Add(Effect.Danger);
            }
            return found;
        }

        private void Look(Enemy enemy)
        {
            if (enemy.IsDashing)
                Note(enemy, Effect.PoodleDash);
            if (enemy.HasUmbrella)
                Note(enemy, Effect.UmbrellaOpen);
            if (enemy.IsFlying)
                Note(enemy, Effect.CrowFly);
            if (enemy.IsEating)
                Note(enemy, Effect.BearEat);
            for (int i = 1; i < Growls && enemy.Rage * Growls >= i; i++)
                Note(enemy, Effect.BulldogBark, i);
        }

        private void Note(object what, Effect effect, int step = 0)
        {
            now.Add((what, effect, step));
            // A single hit can go through more than one step.
            if (!before.Contains((what, effect, step)) && !found.Contains(effect))
                found.Add(effect);
        }

        /// <summary>The last three seconds before a wave. Not if it comes early.</summary>
        private void CountDown()
        {
            float left = session.State == SessionState.Waiting ? session.WaitTime : 0f;
            if (map == session.Map && wave == session.WaveIndex && left > 0f)
                for (int second = 1; second <= 3; second++)
                    if (wait >= second && left < second)
                    {
                        found.Add(Effect.Countdown);
                        break;
                    }
            map = session.Map;
            wave = session.WaveIndex;
            wait = left;
        }

        private void Whisper(float seconds)
        {
            bool wasSilenced = isSilenced;
            isSilenced = false;
            foreach (Troop troop in session.Troops)
                isSilenced |= session.IsSilenced(troop);
            whisperLeft -= seconds;
            if (!isSilenced || wasSilenced && whisperLeft > 0f)
                return;
            whisperLeft = whisperEvery;
            found.Add(Effect.ScarecrowWhisper);
        }
    }

    /// <summary>
    /// The effects that wait for others to end, in real time. The end of a boss is heard before the end of its phase.
    /// </summary>
    public sealed class SoundQueue
    {
        private readonly float afterBoss;
        private readonly float afterDefeat;
        private readonly List<(Effect effect, double time)> waiting = new List<(Effect, double)>();
        private readonly List<Effect> due = new List<Effect>();
        private double bossEnd = double.NegativeInfinity;
        private GameSession session;
        private PhaseMap map;

        /// <param name="newAfterBoss">Seconds from the end of a boss to what sounds at the end of its phase.</param>
        /// <param name="newAfterDefeat">Seconds from the defeat to the record.</param>
        public SoundQueue(float newAfterBoss, float newAfterDefeat)
        {
            afterBoss = newAfterBoss;
            afterDefeat = newAfterDefeat;
        }

        public void Add(Effect effect, double time) => waiting.Add((effect, time));

        public void BossWeakened(double now) => bossEnd = now;

        public bool IsEmpty => waiting.Count == 0;

        /// <summary>Forgets the ones that a scene of the story does not wait for.</summary>
        public void Hush() => waiting.RemoveAll(w => !SoundRules.EndsBeforeStory(w.effect));

        /// <summary>Call it when the run goes from one state to another.</summary>
        public void Change(SessionState before, SessionState after, bool isRecord, double now)
        {
            Effect effect = SoundRules.OfChange(before, after);
            bool isBossEnding = now < bossEnd + afterBoss;
            // In the endless mode the run goes on, and the end of the boss is enough.
            if (effect == Effect.WaveCleared && isBossEnding)
                return;
            if (effect != Effect.None)
                Add(effect, effect is Effect.PhaseCleared or Effect.Victory && isBossEnding ? bossEnd + afterBoss : now);
            if (after == SessionState.Lost && isRecord)
                Add(Effect.Record, now + afterDefeat);
        }

        /// <summary>
        /// The ones whose time has come. Call it every frame. When the player leaves the run or the map, the ones that were
        /// waiting are forgotten. The list is only good until the next call.
        /// </summary>
        /// <param name="current">Null outside a run.</param>
        public IReadOnlyList<Effect> Refresh(GameSession current, double now)
        {
            due.Clear();
            if (current != session || current?.Map != map)
            {
                // What has just been added in the same frame is of the new one.
                waiting.RemoveAll(w => w.time > now);
                bossEnd = double.NegativeInfinity;
                session = current;
                map = current?.Map;
            }
            foreach ((Effect effect, double time) in waiting)
                if (time <= now)
                    due.Add(effect);
            waiting.RemoveAll(w => w.time <= now);
            return due;
        }
    }
}
