using System;
using UnityEngine;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>A volume in the settings. It is heard while it moves.</summary>
    public sealed class VolumeSlider : MonoBehaviour
    {
        /// <summary>The player has moved one of them.</summary>
        public static event Action<SoundChannel> Moved;

        [SerializeField] private SoundChannel channel;
        [Tooltip("From 0 to 100, in whole numbers.")]
        [SerializeField] private Slider slider;
        [SerializeField] private LocalizedText figure;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Moved = null;

        private void Awake() => slider.onValueChanged.AddListener(Change);

        private void OnEnable()
        {
            slider.SetValueWithoutNotify(SoundVolumes.Get(channel));
            ShowFigure();
        }

        private void OnDisable() => SoundVolumes.Save();

        private void Change(float value)
        {
            SoundVolumes.Set(channel, Mathf.RoundToInt(value));
            ShowFigure();
            Moved?.Invoke(channel);
        }

        private void ShowFigure() => figure.Set("hud.cifra", SoundVolumes.Get(channel));
    }
}
