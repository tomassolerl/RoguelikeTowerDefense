using System;
using System.Collections;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>Everything that is heard. What each thing sounds like is chosen here, in the Inspector. Whatever has no sound stays silent.</summary>
    public sealed class GameSound : MonoBehaviour
    {
        [Serializable]
        private sealed class Sound
        {
            public Effect effect;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
            [Tooltip("Changes its pitch a little each time, so that it does not tire.")]
            public bool varies;
            [Tooltip("Sounds however many others do. For the moments of the run.")]
            public bool always;
        }

        [Serializable]
        private sealed class NamedEffect
        {
            [Tooltip("The one of balance.json.")]
            public string id;
            public Effect effect;
        }

        [SerializeField] private MusicPlayer music;
        [Tooltip("What each effect plays through.")]
        [SerializeField] private AudioSource sourcePrefab;

        [Header("What each thing sounds like")]
        [SerializeField] private Sound[] sounds;
        [Tooltip("What each cat sounds like when it attacks.")]
        [SerializeField] private NamedEffect[] attacks;
        [Tooltip("What each enemy sounds like when it is weakened. The bosses have none, because the wave ends with a sound of its own.")]
        [SerializeField] private NamedEffect[] weakened;
        [Tooltip("Seconds from placing a cat to its meow.")]
        [SerializeField, Min(0f)] private float meowDelay = 0.15f;

        [Header("So that they do not tire or saturate")]
        [SerializeField] private float lowestPitch = 0.93f;
        [SerializeField] private float highestPitch = 1.07f;
        [Tooltip("Seconds before the same effect can sound again.")]
        [SerializeField, Min(0f)] private float gap = 0.06f;
        [SerializeField, Min(1)] private int maxEqual = 4;
        [SerializeField, Min(1)] private int maxTotal = 16;
        [Tooltip("Seconds between the samples that are heard while the volume of the effects moves.")]
        [SerializeField, Min(0f)] private float sampleGap = 0.15f;

        private readonly List<AudioSource> sources = new List<AudioSource>();
        // Only for the sound: the numbers of a run have to stay the same.
        private readonly System.Random random = new System.Random();
        private EffectLimiter limiter;
        private SessionState state;
        private bool pressed;
        private bool pressHasSound;
        private float sampleAt;

        private void Awake() => limiter = new EffectLimiter(gap, maxEqual, maxTotal);

        private void OnEnable()
        {
            ButtonSound.Pressed += OnButton;
            VolumeSlider.Moved += OnVolume;
        }

        private void OnDisable()
        {
            ButtonSound.Pressed -= OnButton;
            VolumeSlider.Moved -= OnVolume;
        }

        /// <summary>Call it when a run starts.</summary>
        public void Listen(GameSession session)
        {
            state = session.State;
            session.StateChanged += OnState;
            session.TroopAttacked += troop => Play(EffectOf(attacks, troop.Type.id));
            session.EnemyWeakened += enemy => Play(EffectOf(weakened, enemy.Data.id));
            session.EnemyEscaped += enemy => Play(Effect.EnemyEscaped);
            session.TroopDistracted += troop => Play(Effect.CatAsleep);
            session.AbilityUsed += (troop, point) => Play(Effect.Ability);
            session.BossAppeared += boss => Play(Effect.Boss);
            session.CatFound += cat => Play(Effect.NewCat);
        }

        /// <summary>Call it every frame, once everything else has happened.</summary>
        /// <param name="session">Null in the main menu.</param>
        public void Refresh(GameSession session, bool isPaused)
        {
            music.Refresh(session, isPaused);
            // A button that did something with an effect of its own does not sound twice.
            if (pressed && !pressHasSound)
                Play(Effect.Button);
            pressed = false;
            pressHasSound = false;
        }

        public void PlayPlacedCat()
        {
            Play(Effect.PlaceCat);
            StartCoroutine(Meow());
        }

        private IEnumerator Meow()
        {
            yield return new WaitForSecondsRealtime(meowDelay);
            Play(Effect.Meow);
        }

        public void Play(Effect effect)
        {
            pressHasSound |= effect is Effect.Upgrade or Effect.Sell or Effect.Denied or Effect.Ability;
            Sound sound = Array.Find(sounds, s => s.effect == effect);
            float volume = SoundVolumes.GainOf(SoundChannel.Effects);
            if (sound == null || sound.clip == null || volume <= 0f)
                return;
            float pitch = sound.varies ? Mathf.Lerp(lowestPitch, highestPitch, (float)random.NextDouble()) : 1f;
            if (!limiter.TryPlay(effect, Time.unscaledTimeAsDouble, sound.clip.length / pitch, sound.always))
                return;
            AudioSource source = FreeSource();
            source.clip = sound.clip;
            source.pitch = pitch;
            source.volume = sound.volume * volume;
            source.Play();
        }

        private AudioSource FreeSource()
        {
            AudioSource free = sources.Find(s => !s.isPlaying);
            if (free != null)
                return free;
            free = Instantiate(sourcePrefab, transform);
            sources.Add(free);
            return free;
        }

        private void OnState(SessionState now)
        {
            Play(SoundRules.OfChange(state, now));
            state = now;
        }

        private void OnButton() => pressed = true;

        // The music is heard by itself. The effects need one to compare.
        private void OnVolume(SoundChannel channel)
        {
            if (channel != SoundChannel.Effects || Time.unscaledTime < sampleAt)
                return;
            sampleAt = Time.unscaledTime + sampleGap;
            Play(Effect.Button);
        }

        private static Effect EffectOf(NamedEffect[] list, string id) =>
            Array.Find(list, e => e.id == id)?.effect ?? Effect.None;
    }
}
