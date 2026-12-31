using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KingOfTheStreet.Game
{
    /// <summary>Whether the player touches the screen instead of using a mouse. The interface and some texts change with it.</summary>
    public static class TouchMode
    {
        /// <summary>A phone or a tablet, which is always so. A computer with a touch screen follows what was used last.</summary>
        public static bool IsPhone => Application.isMobilePlatform;

        public static bool IsOn { get; private set; }

        /// <summary>Raised after it changes.</summary>
        public static event Action Changed;

        // Static state survives between plays when the editor does not reload the domain.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Changed = null;
            IsOn = IsPhone;
        }

        /// <summary>Call it every frame, before anything looks at it.</summary>
        public static void Refresh()
        {
            bool isOn = IsPhone || Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed ||
                IsOn && !(Mouse.current != null && Mouse.current.leftButton.isPressed);
            if (isOn == IsOn)
                return;
            IsOn = isOn;
            Changed?.Invoke();
        }
    }
}
