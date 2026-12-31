using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// Plays the music of each phase. Its three tracks start at the same time and never stop on their own, only their volume
    /// changes: otherwise, they would drift apart.
    /// </summary>
    public sealed class MusicPlayer : MonoBehaviour
    {
        /// <summary>The three tracks of one music.</summary>
        private sealed class Tune
        {
            public string name;
            public AudioSource[] tracks;
            /// <summary>How much of each track is heard, from 0 to 1.</summary>
            public float[] shares;
            /// <summary>How much of the whole is heard, from 0 to 1.</summary>
            public float share;
            public bool isPlaying;
        }

        [Serializable]
        private sealed class Rhythm
        {
            [Tooltip("The phase, as in balance.json.")]
            public string id;
            public float beatsPerMinute;
        }

        // At exactly zero, the engine may stop working out the track, and then it could come back out of step.
        private const float Silence = 0.0001f;
        // Time for the engine to get the three ready.
        private const double Headstart = 0.1;

        [Tooltip("What each track plays through.")]
        [SerializeField] private AudioSource sourcePrefab;
        [Tooltip("Folder in Resources. Each file is named after its phase, and ends in _calm, _wave or _boss.")]
        [SerializeField] private string folder = "Audio/Music/";
        [Tooltip("The phase whose music plays in the main menu.")]
        [SerializeField] private string menuMusic = "street";
        [Tooltip("The beats of each music as it was recorded, for the sounds that keep time with it.")]
        [SerializeField] private Rhythm[] rhythms;
        [Tooltip("Seconds that a track takes to come in or to go away.")]
        [SerializeField, Min(0.01f)] private float layerFade = 0.5f;
        [Tooltip("Seconds that a music takes to give way to another.")]
        [SerializeField, Min(0.01f)] private float tuneFade = 1f;
        [Tooltip("Speed and pitch while there is a boss.")]
        [SerializeField] private float bossPitch = 1.06f;
        [Tooltip("How much is heard while the run is paused.")]
        [SerializeField, Range(0f, 1f)] private float pausedShare = 0.5f;

        private readonly List<Tune> tunes = new List<Tune>();
        private readonly int layers = SoundRules.Tracks.Length;
        private float pause = 1f;
        /// <summary>How much is left of all of it: nothing during a scene of the story.</summary>
        private float left = 1f;
        private Tune current;

        /// <summary>Those that are heard now. Zero if they are not known.</summary>
        public float BeatsPerMinute { get; private set; }

        public bool IsSilent => left <= 0f;

        private void OnEnable() => AudioSettings.OnAudioConfigurationChanged += StartAgain;

        private void OnDisable() => AudioSettings.OnAudioConfigurationChanged -= StartAgain;

        // Unity stops everything when, for example, the player unplugs the headphones.
        private void StartAgain(bool deviceChanged)
        {
            foreach (Tune tune in tunes)
                tune.isPlaying = false;
        }

        /// <summary>Call it every frame. It looks at the run, and not at events, so that no way of getting there leaves a track behind.</summary>
        /// <param name="session">Null in the main menu.</param>
        /// <param name="isHushed">Whether a scene of the story needs silence.</param>
        public void Refresh(GameSession session, bool isPaused, bool isHushed)
        {
            // After the silence, the music of before does not come back.
            if (IsSilent)
                foreach (Tune tune in tunes)
                    tune.share = 0f;
            left = Mathf.MoveTowards(left, isHushed ? 0f : 1f, Time.unscaledDeltaTime / layerFade);
            string wanted = session == null ? menuMusic : session.Phase.id;
            if (!tunes.Exists(t => t.name == wanted))
                tunes.Add(Load(wanted));

            pause = Mathf.MoveTowards(pause, isPaused ? pausedShare : 1f, Time.unscaledDeltaTime / layerFade);
            float volume = SoundVolumes.GainOf(SoundChannel.Music) * pause * left;
            float pitch = SoundRules.HasBoss(session) ? bossPitch : 1f;
            current = tunes.Find(t => t.name == wanted);
            BeatsPerMinute = RecordedBeats(wanted) * pitch;
            for (int i = tunes.Count - 1; i >= 0; i--)
            {
                Tune tune = tunes[i];
                bool isWanted = tune.name == wanted;
                if (!tune.isPlaying)
                    TryStart(tune, session);
                if (tune.isPlaying || !isWanted)
                    tune.share = Mathf.MoveTowards(tune.share, isWanted ? 1f : 0f, Time.unscaledDeltaTime / tuneFade);
                if (!isWanted && tune.share <= 0f)
                {
                    Unload(tune);
                    tunes.RemoveAt(i);
                    continue;
                }
                for (int layer = 0; layer < layers; layer++)
                {
                    // The one that goes away does so as it was.
                    if (isWanted)
                        tune.shares[layer] = Mathf.MoveTowards(tune.shares[layer], ShareOf(layer, session), Time.unscaledDeltaTime / layerFade);
                    AudioSource track = tune.tracks[layer];
                    if (track == null)
                        continue;
                    track.volume = Mathf.Max(tune.shares[layer], Silence) * tune.share * volume;
                    if (isWanted && track.pitch != pitch)
                        track.pitch = pitch;
                }
            }
        }

        private float RecordedBeats(string tuneName) => Array.Find(rhythms, r => r.id == tuneName)?.beatsPerMinute ?? 0f;

        /// <summary>Seconds until the next beat of the music that is heard. Zero if there is none to follow.</summary>
        /// <param name="least">Seconds that it has to leave.</param>
        public double TimeToBeat(double least)
        {
            AudioSource calm = current != null && current.isPlaying ? current.tracks[(int)MusicLayer.Calm] : null;
            float beats = current != null ? RecordedBeats(current.name) : 0f;
            if (calm == null || beats <= 0f)
                return 0.0;
            return SoundRules.TimeToBeat((double)calm.timeSamples / calm.clip.frequency, beats, calm.pitch, least);
        }

        private static float ShareOf(int layer, GameSession session) => SoundRules.Plays((MusicLayer)layer, session) ? 1f : 0f;

        /// <summary>A track without its file does not sound.</summary>
        private Tune Load(string tuneName)
        {
            var tune = new Tune { name = tuneName, tracks = new AudioSource[layers], shares = new float[layers] };
            for (int layer = 0; layer < layers; layer++)
            {
                var clip = Resources.Load<AudioClip>(folder + tuneName + SoundRules.Tracks[layer]);
                if (clip == null)
                    continue;
                AudioSource track = Instantiate(sourcePrefab, transform);
                track.name = clip.name;
                track.clip = clip;
                track.loop = true;
                // The effects must never take its place.
                track.priority = 0;
                track.volume = 0f;
                clip.LoadAudioData();
                tune.tracks[layer] = track;
            }
            return tune;
        }

        private void TryStart(Tune tune, GameSession session)
        {
            // One that fails must not leave the others waiting for ever.
            if (Array.Exists(tune.tracks, t => t != null && t.clip.loadState == AudioDataLoadState.Loading))
                return;
            double start = AudioSettings.dspTime + Headstart;
            for (int layer = 0; layer < layers; layer++)
            {
                AudioSource track = tune.tracks[layer];
                if (track == null)
                    continue;
                if (track.clip.loadState == AudioDataLoadState.Unloaded)
                {
                    track.clip.LoadAudioData();
                    return;
                }
                tune.shares[layer] = ShareOf(layer, session);
            }
            foreach (AudioSource track in tune.tracks)
            {
                if (track == null)
                    continue;
                track.Stop();
                track.timeSamples = 0;
                track.PlayScheduled(start);
            }
            tune.isPlaying = true;
        }

        private static void Unload(Tune tune)
        {
            foreach (AudioSource track in tune.tracks)
            {
                if (track == null)
                    continue;
                track.Stop();
                track.clip.UnloadAudioData();
                Destroy(track.gameObject);
            }
        }
    }
}
