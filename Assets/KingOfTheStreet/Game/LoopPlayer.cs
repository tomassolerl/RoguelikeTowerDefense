using System;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>The sounds that go on while an enemy is on the map, such as an engine. Each one sounds once, however many enemies there are.</summary>
    public sealed class LoopPlayer : MonoBehaviour
    {
        [Serializable]
        private sealed class Loop
        {
            [Tooltip("The enemy, as in balance.json.")]
            public string id;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
            public LoopChange change;
            [Tooltip("What it starts from, if it gets louder along the road: a share of its volume.")]
            [Range(0f, 1f)] public float lowestShare = 0.5f;
            [Tooltip("What it gets to, if it goes higher with the roll.")]
            public float highestPitch = 1.5f;
            [Tooltip("Beats per minute of the clip, if it keeps time with the music. Zero if it does not.")]
            public float beatsPerMinute;

            [NonSerialized] public AudioSource source;
            /// <summary>How much of it is heard, from 0 to 1.</summary>
            [NonSerialized] public float share;
            /// <summary>How far it has changed, from 0 to 1.</summary>
            [NonSerialized] public float amount;
            /// <summary>When it starts, in the time of the speakers.</summary>
            [NonSerialized] public double start;
        }

        // Time for the engine to get it ready.
        private const double Headstart = 0.1;

        [SerializeField] private MusicPlayer music;
        [Tooltip("What each one plays through.")]
        [SerializeField] private AudioSource sourcePrefab;
        [SerializeField] private Loop[] loops;
        [Tooltip("Seconds that each one takes to come in or to go away.")]
        [SerializeField, Min(0.01f)] private float fade = 0.3f;

        public bool IsSilent => !Array.Exists(loops, l => l.source != null && l.source.isPlaying);

        /// <summary>Call it every frame, after the music. It looks at the run, and not at events, so that no way of leaving it keeps one going.</summary>
        /// <param name="session">Null in the main menu.</param>
        public void Refresh(GameSession session, bool isPaused)
        {
            float volume = SoundVolumes.GainOf(SoundChannel.Effects);
            foreach (Loop loop in loops)
            {
                bool goes = SoundRules.Goes(loop.id, loop.change, session, out float amount) && !isPaused;
                // The one that goes away does so as it was.
                if (goes)
                    loop.amount = amount;
                bool isPlaying = loop.source != null && loop.source.isPlaying;
                if (!isPlaying)
                {
                    loop.share = 0f;
                    if (!goes || loop.clip == null)
                        continue;
                    Play(loop);
                }
                if (!goes || AudioSettings.dspTime >= loop.start)
                    loop.share = Mathf.MoveTowards(loop.share, goes ? 1f : 0f, Time.unscaledDeltaTime / fade);
                if (!goes && loop.share <= 0f)
                {
                    loop.source.Stop();
                    continue;
                }
                float level = loop.change == LoopChange.LouderAlongTheRoad ? Mathf.Lerp(loop.lowestShare, 1f, loop.amount) : 1f;
                loop.source.volume = loop.volume * level * loop.share * volume;
                float pitch = goes ? PitchOf(loop) : loop.source.pitch;
                if (loop.source.pitch != pitch)
                    loop.source.pitch = pitch;
            }
        }

        private void Play(Loop loop)
        {
            if (loop.source == null)
            {
                loop.source = Instantiate(sourcePrefab, transform);
                loop.source.name = loop.clip.name;
                loop.source.clip = loop.clip;
                loop.source.loop = true;
                // The effects must never take its place.
                loop.source.priority = 0;
            }
            loop.source.volume = 0f;
            loop.source.timeSamples = 0;
            loop.source.pitch = PitchOf(loop);
            loop.start = AudioSettings.dspTime + (loop.beatsPerMinute > 0f ? music.TimeToBeat(Headstart) : 0.0);
            loop.source.PlayScheduled(loop.start);
        }

        private float PitchOf(Loop loop)
        {
            // The same beats as the music, whatever it plays and however fast.
            if (loop.beatsPerMinute > 0f && music.BeatsPerMinute > 0f)
                return music.BeatsPerMinute / loop.beatsPerMinute;
            return loop.change == LoopChange.HigherWithTheRoll ? Mathf.Lerp(1f, loop.highestPitch, loop.amount) : 1f;
        }
    }
}
