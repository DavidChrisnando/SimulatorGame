using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace HotelJuragan.UI
{
    /// <summary>Tells the panel when the mouse or a finger is on an answer.</summary>
    public sealed class ChoiceButton : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, IPointerDownHandler, IPointerExitHandler
    {
        public Action<bool> Pointed { get; set; }

        public void OnPointerEnter(PointerEventData eventData) => Pointed?.Invoke(true);

        // A panel can open under a mouse that is already there, and then there is no enter.
        public void OnPointerMove(PointerEventData eventData) => Pointed?.Invoke(true);

        public void OnPointerDown(PointerEventData eventData) => Pointed?.Invoke(true);

        public void OnPointerExit(PointerEventData eventData) => Pointed?.Invoke(false);
    }
}
