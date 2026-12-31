using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// The content of Resources/Data/story.json: the scenes that tell the story, when each one shows, what it sounds like
    /// and how its drawings move. Where each drawing goes is in the prefab of its scene. None of it changes the rules.
    /// </summary>
    [Serializable]
    public sealed class StoryData
    {
        /// <summary>Seconds until the player is offered to go on. Until then, a scene that they have not seen cannot be closed.</summary>
        public float continueAt;
        /// <summary>Seconds until a scene closes by itself.</summary>
        public float closeAt;
        /// <summary>Seconds between a panel and the next.</summary>
        public float panelGap;
        /// <summary>Seconds that a panel takes to come in, with the motion called "panel".</summary>
        public float panelTime;
        public StoryScene[] scenes;
        public StoryMotionData[] motions;

        /// <summary>Null if there is no scene then.</summary>
        /// <param name="phase">Only for the scenes between phases: the one that starts.</param>
        public StoryScene SceneAt(string moment, string phase = null) =>
            Array.Find(scenes, s => s.moment == moment && (moment != StoryScene.Phase || s.phase == phase));

        /// <summary>The one that shows before the next phase of a run. Null if it is not between phases.</summary>
        public StoryScene BeforeNextPhase(GameSession session) =>
            session.State == SessionState.PhaseCleared ? SceneAt(StoryScene.Phase, session.NextPhase.id) : null;

        /// <summary>The one that shows before the endless mode. Null if the run has not been won.</summary>
        public StoryScene BeforeEndless(GameSession session) =>
            session.State == SessionState.Won ? SceneAt(StoryScene.Endless) : null;

        /// <summary>The one that shows when the player goes to the main menu. Only right after winning: neither after losing nor half way.</summary>
        /// <param name="session">The run that they leave. Null if there is none.</param>
        public StoryScene BeforeMenu(GameSession session) =>
            session != null && session.State == SessionState.Won ? SceneAt(StoryScene.Menu) : null;

        public StoryMotionData Motion(string id) => Array.Find(motions, m => m.id == id);
    }

    [Serializable]
    public sealed class StoryScene
    {
        /// <summary>Before a new run.</summary>
        public const string Run = "run";
        /// <summary>Before a phase that is not the first.</summary>
        public const string Phase = "phase";
        /// <summary>After winning, before the endless mode.</summary>
        public const string Endless = "endless";
        /// <summary>After winning, before the main menu.</summary>
        public const string Menu = "menu";

        /// <summary>Also the name of its prefab, in Resources/Story.</summary>
        public string id;
        public string moment;
        /// <summary>The phase that starts after it. Only for that moment.</summary>
        public string phase;
        /// <summary>In the order in which they sound.</summary>
        public StorySound[] sounds;
    }

    [Serializable]
    public sealed class StorySound
    {
        /// <summary>Seconds from the start of the scene.</summary>
        public float at;
        /// <summary>The file, in Resources/Audio.</summary>
        public string sound;
        public float volume;
        public float pitch;
    }

    /// <summary>How a drawing moves over and over, or only once. How long it takes is in each drawing.</summary>
    [Serializable]
    public sealed class StoryMotionData
    {
        public string id;
        /// <summary>Goes back the way it came, instead of jumping to the start.</summary>
        public bool alternate;
        /// <summary>Stays at the end.</summary>
        public bool once;
        /// <summary>Jumps from each key to the next, with nothing in between.</summary>
        public bool hold;
        /// <summary>How it speeds up and slows down between keys: the four numbers of a cubic-bezier of CSS.</summary>
        public float[] ease;
        public StoryPose[] keys;

        /// <param name="time">Seconds since it started. It can be negative: then it has not.</param>
        /// <param name="duration">Seconds from the first key to the last.</param>
        public StoryPose At(float time, float duration)
        {
            double turns = Math.Max(0.0, time) / duration;
            double done = turns - Math.Floor(turns);
            if (once && turns >= 1.0)
                done = 1.0;
            else if (alternate && (long)Math.Floor(turns) % 2 == 1)
                done = 1.0 - done;

            int next = 1;
            while (next < keys.Length - 1 && done >= keys[next].at)
                next++;
            StoryPose from = keys[next - 1];
            StoryPose to = keys[next];
            if (hold)
                return done >= to.at ? to : from;
            return StoryPose.Between(from, to, Eased((done - from.at) / (to.at - from.at)));
        }

        private float Eased(double share)
        {
            if (share <= 0.0 || share >= 1.0)
                return share <= 0.0 ? 0f : 1f;
            // The curve is given by its two inner points, so its height at a place has to be looked for.
            double low = 0.0;
            double high = 1.0;
            for (int i = 0; i < 24; i++)
            {
                double middle = (low + high) / 2.0;
                if (Curve(middle, ease[0], ease[2]) < share)
                    low = middle;
                else
                    high = middle;
            }
            return (float)Curve(low, ease[1], ease[3]);
        }

        private static double Curve(double t, double first, double second)
        {
            double left = 1.0 - t;
            return 3.0 * left * left * t * first + 3.0 * left * t * t * second + t * t * t;
        }
    }

    /// <summary>How far a drawing is from its place. Right and down are positive, and so is turning with the clock.</summary>
    [Serializable]
    public struct StoryPose
    {
        /// <summary>When it gets there, from 0 to 1.</summary>
        public float at;
        public float x;
        public float y;
        /// <summary>Degrees.</summary>
        public float turn;
        public float scaleX;
        public float scaleY;
        public float alpha;

        public static StoryPose Between(StoryPose a, StoryPose b, float share) => new StoryPose
        {
            x = a.x + (b.x - a.x) * share,
            y = a.y + (b.y - a.y) * share,
            turn = a.turn + (b.turn - a.turn) * share,
            scaleX = a.scaleX + (b.scaleX - a.scaleX) * share,
            scaleY = a.scaleY + (b.scaleY - a.scaleY) * share,
            alpha = Math.Min(1f, Math.Max(0f, a.alpha + (b.alpha - a.alpha) * share))
        };
    }

    /// <summary>
    /// One showing of a scene. The drawings and the sounds follow the same clock, so they stay together however long the
    /// frames take.
    /// </summary>
    public sealed class StoryShow
    {
        private readonly StoryData data;
        private readonly bool wasSeen;
        private readonly List<StorySound> due = new List<StorySound>();
        private int next;

        /// <param name="newWasSeen">Whether the player saw it to the end some other time. If so, they can skip it.</param>
        public StoryShow(StoryData newData, StoryScene scene, bool newWasSeen)
        {
            data = newData;
            Scene = scene;
            wasSeen = newWasSeen;
        }

        public StoryScene Scene { get; }
        /// <summary>Seconds that have been shown.</summary>
        public float Time { get; private set; }
        /// <summary>Whether the text that offers to go on shows.</summary>
        public bool OffersToContinue => Time >= data.continueAt;
        public bool CanClose => wasSeen || OffersToContinue;
        public bool IsOver { get; private set; }

        /// <summary>
        /// Returns the sounds whose time has come. Each one has been going for <see cref="Time"/> minus its own time. The
        /// list is only good until the next call.
        /// </summary>
        /// <param name="seconds">Zero to get those of the very start.</param>
        public IReadOnlyList<StorySound> Advance(float seconds)
        {
            due.Clear();
            if (IsOver)
                return due;
            Time += seconds;
            for (; next < Scene.sounds.Length && Scene.sounds[next].at <= Time; next++)
                due.Add(Scene.sounds[next]);
            if (Time >= data.closeAt)
                IsOver = true;
            return due;
        }

        /// <summary>The player clicks or presses a key. Returns whether that closes it.</summary>
        public bool TryClose()
        {
            if (!CanClose || IsOver)
                return false;
            IsOver = true;
            return true;
        }

        /// <summary>When each panel comes in.</summary>
        public float StartOfPanel(int panel) => panel * data.panelGap;
    }
}
