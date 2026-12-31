using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>What is heard of each place, under the music, during the whole phase.</summary>
    public sealed class AmbientPlayer : MonoBehaviour
    {
        private sealed class Place
        {
            public string id;
            /// <summary>Null if there is no file for it.</summary>
            public AudioSource source;
            /// <summary>How much of it is heard, from 0 to 1.</summary>
            public float share;
        }

        [Tooltip("What each one plays through.")]
        [SerializeField] private AudioSource sourcePrefab;
        [Tooltip("Folder in Resources and start of the name of each file, which ends in its phase.")]
        [SerializeField] private string path = "Audio/Ambient/ambient_";
        [SerializeField, Range(0f, 1f)] private float volume = 0.3f;
        [Tooltip("Seconds that a place takes to give way to another.")]
        [SerializeField, Min(0.01f)] private float fade = 1f;
        [Tooltip("How much is heard while the run is paused, and the seconds that it takes to change.")]
        [SerializeField, Range(0f, 1f)] private float pausedShare = 0.5f;
        [SerializeField, Min(0.01f)] private float pauseFade = 0.5f;

        private readonly List<Place> places = new List<Place>();
        private float pause = 1f;
        /// <summary>How much is left of all of it: nothing during a scene of the story.</summary>
        private float left = 1f;

        public bool IsSilent => left <= 0f;

        /// <summary>Call it every frame.</summary>
        /// <param name="session">Null in the main menu, where there is none.</param>
        /// <param name="isHushed">Whether a scene of the story needs silence.</param>
        public void Refresh(GameSession session, bool isPaused, bool isHushed)
        {
            // After the silence, the place of before does not come back.
            if (IsSilent)
                foreach (Place place in places)
                    place.share = 0f;
            left = Mathf.MoveTowards(left, isHushed ? 0f : 1f, Time.unscaledDeltaTime / pauseFade);
            string wanted = session?.Phase.id;
            if (wanted != null && !places.Exists(p => p.id == wanted))
                places.Add(Load(wanted));

            pause = Mathf.MoveTowards(pause, isPaused ? pausedShare : 1f, Time.unscaledDeltaTime / pauseFade);
            float gain = volume * pause * left * SoundVolumes.GainOf(SoundChannel.Effects);
            for (int i = places.Count - 1; i >= 0; i--)
            {
                Place place = places[i];
                bool isWanted = place.id == wanted;
                // Also when the engine stopped it, for example because the player unplugged the headphones.
                if (isWanted && place.source != null && !place.source.isPlaying && !TryStart(place.source))
                    continue;
                place.share = Mathf.MoveTowards(place.share, isWanted ? 1f : 0f, Time.unscaledDeltaTime / fade);
                if (!isWanted && place.share <= 0f)
                {
                    Unload(place);
                    places.RemoveAt(i);
                }
                else if (place.source != null)
                {
                    place.source.volume = place.share * gain;
                }
            }
        }

        private Place Load(string id)
        {
            var place = new Place { id = id };
            var clip = Resources.Load<AudioClip>(path + id);
            if (clip == null)
                return place;
            place.source = Instantiate(sourcePrefab, transform);
            place.source.name = clip.name;
            place.source.clip = clip;
            place.source.loop = true;
            // The effects must never take its place.
            place.source.priority = 0;
            place.source.volume = 0f;
            clip.LoadAudioData();
            return place;
        }

        private static bool TryStart(AudioSource source)
        {
            if (source.clip.loadState == AudioDataLoadState.Unloaded)
                source.clip.LoadAudioData();
            if (source.clip.loadState != AudioDataLoadState.Loaded)
                return false;
            source.Play();
            return true;
        }

        private static void Unload(Place place)
        {
            if (place.source == null)
                return;
            place.source.Stop();
            place.source.clip.UnloadAudioData();
            Destroy(place.source.gameObject);
        }
    }
}
