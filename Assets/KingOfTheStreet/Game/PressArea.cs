using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KingOfTheStreet.Game
{
    /// <summary>Reports the press itself. A Button only reports the release.</summary>
    public sealed class PressArea : MonoBehaviour, IPointerDownHandler
    {
        public event Action Pressed;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                Pressed?.Invoke();
        }
    }
}
