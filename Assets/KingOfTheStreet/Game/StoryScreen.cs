using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// Shows the scenes of the story over everything else. While it is open, nothing under it takes clicks or keys, and the
    /// run stands still. When each scene shows, what it sounds like and how it moves are in story.json, and its drawings,
    /// in the prefab with its name in Resources/Story.
    /// </summary>
    public sealed class StoryScreen : MonoBehaviour, IPointerClickHandler
    {
        // Making the page and sending its drawings to the graphics card can take long. That time is not part of the scene.
        private const int FramesToSettle = 2;
        // Below this, a sound starts from its start: nobody notices.
        private const float SmallDelay = 0.03f;

        [Tooltip("The dark background and all that is over it.")]
        [SerializeField] private CanvasGroup cover;
        [Tooltip("Seconds that the background takes to hide what there was.")]
        [SerializeField, Min(0.01f)] private float coverTime = 0.3f;
        [Tooltip("Where the page goes. It measures 1600 x 900, and the canvas makes it fit in any screen.")]
        [SerializeField] private RectTransform place;
        [SerializeField] private string pageFolder = "Story/";
        [Tooltip("The text that offers to go on.")]
        [SerializeField] private CanvasGroup more;
        [SerializeField, Min(0.01f)] private float moreTime = 0.35f;
        [SerializeField] private StoryMotion moreMotion;
        [Tooltip("What its sounds play through.")]
        [SerializeField] private AudioSource sourcePrefab;
        [SerializeField] private string soundFolder = "Audio/";

        private readonly List<AudioSource> sources = new List<AudioSource>();
        private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private StoryData data;
        private StoryScene scene;
        private bool wasSeen;
        private Action onClose;
        private ResourceRequest loading;
        private StoryPage page;
        /// <summary>Null until the background hides everything.</summary>
        private StoryShow show;
        private int settling;
        private bool clicked;
        private bool isAway;

        public bool IsOpen => gameObject.activeSelf;

        public void Init(StoryData newData)
        {
            data = newData;
            moreMotion.Init(data);
            gameObject.SetActive(false);
        }

        /// <param name="newWasSeen">Whether the player can skip it.</param>
        /// <param name="newOnClose">What comes after it. It also has to note that the player has seen it.</param>
        public void Open(StoryScene newScene, bool newWasSeen, Action newOnClose)
        {
            scene = newScene;
            wasSeen = newWasSeen;
            onClose = newOnClose;
            show = null;
            clicked = false;
            isAway = false;
            cover.alpha = 0f;
            more.alpha = 0f;
            loading = Resources.LoadAsync<GameObject>(pageFolder + scene.id);
            foreach (StorySound sound in scene.sounds)
                Load(sound.sound);
            Deselect();
            gameObject.SetActive(true);
        }

        /// <summary>Call it every frame while it is open, instead of everything else.</summary>
        /// <param name="keyPressed">Whether the player has just pressed one of the keys that close it.</param>
        /// <param name="holds">Whether what there was has to stay in sight a little longer.</param>
        /// <param name="isSilent">Whether nothing else is heard. The scene waits for it.</param>
        public void Refresh(bool keyPressed, bool holds, bool isSilent)
        {
            bool wantsToClose = keyPressed || clicked;
            clicked = false;
            if (show == null)
            {
                if (holds && cover.alpha <= 0f)
                    return;
                cover.alpha = Mathf.MoveTowards(cover.alpha, 1f, Time.unscaledDeltaTime / coverTime);
                if (cover.alpha >= 1f && isSilent && loading.isDone && AreClipsReady())
                    Begin();
                return;
            }
            if (isAway)
                return;
            if (wantsToClose)
                show.TryClose();
            float step = settling > 0 ? 0f : Time.unscaledDeltaTime;
            settling = Mathf.Max(0, settling - 1);
            foreach (StorySound sound in show.Advance(step))
                Play(sound, show.Time - sound.at);
            if (show.IsOver)
            {
                Close();
                return;
            }
            Draw();
        }

        // On release, not on press: the map would take a press in the same frame in which the scene goes away. The click that
        // opened it was over before it covered anything.
        public void OnPointerClick(PointerEventData eventData) => clicked = true;

        // The picture, the sounds and the clock stop together, and go on together.
        private void OnApplicationFocus(bool hasFocus)
        {
            isAway = !hasFocus;
            // The first frame back lasts for as long as the player was away.
            settling = FramesToSettle;
            foreach (AudioSource source in sources)
                if (hasFocus)
                    source.UnPause();
                else
                    source.Pause();
        }

        private void Begin()
        {
            show = new StoryShow(data, scene, wasSeen);
            settling = FramesToSettle;
            if (loading.asset is GameObject prefab)
            {
                page = Instantiate(prefab, place, false).GetComponent<StoryPage>();
                page.Init(data);
            }
            else
            {
                Debug.LogError("There is no page for the scene " + scene.id, this);
            }
            Draw();
        }

        private void Draw()
        {
            if (page != null)
                page.Show(show);
            float shown = show.Time - data.continueAt;
            moreMotion.Show(Mathf.Max(0f, shown));
            // After Show: it writes the alpha of this same CanvasGroup and would undo this one.
            more.alpha = show.OffersToContinue ? Mathf.Clamp01(shown / moreTime) : 0f;
        }

        private void Close()
        {
            foreach (AudioSource source in sources)
            {
                source.Stop();
                source.clip = null;
            }
            if (page != null)
                Destroy(page.gameObject);
            page = null;
            show = null;
            loading = null;
            clips.Clear();
            gameObject.SetActive(false);
            Deselect();
            onClose?.Invoke();
            // Its drawings are large.
            Resources.UnloadUnusedAssets();
        }

        // The button that opened it is still there, and the space bar would press it again.
        private static void Deselect()
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private void Load(string sound)
        {
            if (clips.ContainsKey(sound))
                return;
            var clip = Resources.Load<AudioClip>(soundFolder + sound);
            if (clip == null)
                Debug.LogError("There is no sound " + sound, this);
            else if (clip.loadState == AudioDataLoadState.Unloaded)
                clip.LoadAudioData();
            clips[sound] = clip;
        }

        private bool AreClipsReady()
        {
            foreach (AudioClip clip in clips.Values)
                if (clip != null && clip.loadState == AudioDataLoadState.Loading)
                    return false;
            return true;
        }

        /// <param name="late">Seconds since it should have started. A long frame does not leave it behind the picture.</param>
        private void Play(StorySound sound, float late)
        {
            AudioClip clip = clips[sound.sound];
            float from = late > SmallDelay ? late * sound.pitch : 0f;
            if (clip == null || from >= clip.length)
                return;
            AudioSource source = sources.Find(s => !s.isPlaying);
            if (source == null)
            {
                source = Instantiate(sourcePrefab, transform);
                sources.Add(source);
            }
            source.clip = clip;
            source.pitch = sound.pitch;
            source.volume = sound.volume * SoundVolumes.GainOf(SoundChannel.Effects);
            source.Play();
            source.time = from;
        }
    }
}
