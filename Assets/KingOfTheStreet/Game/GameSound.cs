using System;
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
            [Tooltip("Seconds before it can sound again, if it needs more than the others. Zero if not.")]
            [Min(0f)] public float gap;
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
        [SerializeField] private LoopPlayer loops;
        [SerializeField] private AmbientPlayer ambient;
        [Tooltip("What each effect plays through.")]
        [SerializeField] private AudioSource sourcePrefab;

        [Header("What each thing sounds like")]
        [SerializeField] private Sound[] sounds;
        [Tooltip("What each cat sounds like when it attacks.")]
        [SerializeField] private NamedEffect[] attacks;
        [Tooltip("What each cat sounds like when what it throws hits an enemy.")]
        [SerializeField] private NamedEffect[] hits;
        [Tooltip("What each ability sounds like. The ones that are not here sound like Ability.")]
        [SerializeField] private NamedEffect[] abilities;
        [Tooltip("What each enemy sounds like when it is weakened. The bosses all sound like BossWeakened.")]
        [SerializeField] private NamedEffect[] weakened;
        [Tooltip("What each enemy sounds like when it comes out.")]
        [SerializeField] private NamedEffect[] appeared;
        [Tooltip("What each enemy sounds like when something does nothing to it.")]
        [SerializeField] private NamedEffect[] shruggedOff;
        [Tooltip("What each boss sounds like when it moves a cat.")]
        [SerializeField] private NamedEffect[] shoves;
        [Tooltip("Seconds from placing a cat to its meow.")]
        [SerializeField, Min(0f)] private float meowDelay = 0.15f;

        [Header("When")]
        [Tooltip("Seconds from the end of a boss to what sounds when the phase or the run ends with it.")]
        [SerializeField, Min(0f)] private float bossDelay = 1.2f;
        [Tooltip("Seconds from the defeat to the record.")]
        [SerializeField, Min(0f)] private float recordDelay = 1.5f;
        [Tooltip("Share of the enemies that lose the run that have to escape for the danger to sound.")]
        [SerializeField, Range(0f, 1f)] private float dangerShare = 0.8f;
        [Tooltip("Seconds between whispers while a boss silences any cat.")]
        [SerializeField, Min(0.1f)] private float whisperGap = 8f;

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
        private SoundWatch watch;
        private SoundQueue queue;
        private SessionState state;
        private bool pressed;
        private bool pressHasSound;
        private float sampleAt;

        private void Awake()
        {
            limiter = new EffectLimiter(gap, maxEqual, maxTotal);
            watch = new SoundWatch(dangerShare, whisperGap);
            queue = new SoundQueue(bossDelay, recordDelay);
        }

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
            session.StateChanged += now => OnState(session, now);
            session.TroopAttacked += troop => Play(EffectOf(attacks, troop.Type.id));
            session.AttackLanded += (enemy, troop) => Play(EffectOf(hits, troop.id));
            session.BallTouched += (enemy, ball) => Play(EffectOf(hits, ball.Source.id));
            session.EnemyWeakened += OnWeakened;
            session.EnemyAppeared += enemy => Play(EffectOf(appeared, enemy.Data.id));
            session.EnemyShruggedOff += enemy => Play(EffectOf(shruggedOff, enemy.Data.id));
            session.EnemyBurrowed += enemy => Play(Effect.VoleDig);
            session.EnemySurfaced += enemy => Play(Effect.VoleSurface);
            session.EnemyEscaped += enemy => Play(Effect.EnemyEscaped);
            session.TroopDistracted += OnDistracted;
            session.AbilityUsed += (troop, point) => OnAbility(session.AbilityOf(troop));
            session.BossAppeared += boss => Play(Effect.Boss);
            session.BossLulled += boss => Play(Effect.ToyCarHorn);
            session.BossHowled += boss => Play(Effect.WolfHowl);
            session.PotDropped += boss => Play(Effect.BearDropsPot);
            session.TroopCaught += (boss, troop) => Play(Effect.NetCatch);
            session.TroopShoved += (troop, from) => OnShoved(session);
            session.PropMoved += index => Play(Effect.PropMove);
            session.UnlockReached += (troop, tier) => Play(Effect.UpgradeReady);
            session.CatFound += cat => Play(Effect.NewCat);
        }

        /// <summary>Call it every frame, once everything else has happened.</summary>
        /// <param name="session">Null in the main menu.</param>
        public void Refresh(GameSession session, bool isPaused)
        {
            music.Refresh(session, isPaused);
            loops.Refresh(session, isPaused);
            ambient.Refresh(session, isPaused);
            foreach (Effect effect in watch.Refresh(session, isPaused ? 0f : Time.unscaledDeltaTime))
                Play(effect);
            foreach (Effect effect in queue.Refresh(session, Time.unscaledTimeAsDouble))
                Play(effect);
            // A button that did something with an effect of its own does not sound twice.
            if (pressed && !pressHasSound)
                Play(Effect.Button);
            pressed = false;
            pressHasSound = false;
        }

        public void PlayPlacedCat()
        {
            Play(Effect.PlaceCat);
            queue.Add(Effect.Meow, Time.unscaledTimeAsDouble + meowDelay);
        }

        public void Play(Effect effect)
        {
            pressHasSound |= effect is Effect.Upgrade or Effect.Sell or Effect.Denied or Effect.ShopOpen or Effect.ShopClose;
            Sound sound = Array.Find(sounds, s => s.effect == effect);
            float volume = SoundVolumes.GainOf(SoundChannel.Effects);
            if (sound == null || sound.clip == null || volume <= 0f)
                return;
            float pitch = sound.varies ? Mathf.Lerp(lowestPitch, highestPitch, (float)random.NextDouble()) : 1f;
            if (!limiter.TryPlay(effect, Time.unscaledTimeAsDouble, sound.clip.length / pitch, sound.always, sound.gap))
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

        private void OnState(GameSession session, SessionState now)
        {
            queue.Change(state, now, session.IsNewRecord, Time.unscaledTimeAsDouble);
            state = now;
        }

        // The boss that distracts a cat has a sound of its own.
        private void OnDistracted(Troop troop)
        {
            if (troop.IsAsleep)
                Play(Effect.CatAsleep);
        }

        private void OnWeakened(Enemy enemy)
        {
            if (!enemy.IsBoss)
            {
                Play(EffectOf(weakened, enemy.Data.id));
                return;
            }
            Play(Effect.BossWeakened);
            queue.BossWeakened(Time.unscaledTimeAsDouble);
        }

        private void OnAbility(AbilityData ability)
        {
            pressHasSound = true;
            Effect effect = EffectOf(abilities, ability.id);
            Play(effect == Effect.None ? Effect.Ability : effect);
        }

        // The event does not say which boss it was, but only these move cats.
        private void OnShoved(GameSession session)
        {
            foreach (Enemy enemy in session.Enemies)
                if (enemy.IsActive && enemy.IsBoss)
                    Play(EffectOf(shoves, enemy.Data.id));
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
