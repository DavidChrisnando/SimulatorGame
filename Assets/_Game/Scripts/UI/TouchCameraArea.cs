using System.Collections.Generic;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace HotelJuragan.UI
{
    /// <summary>
    /// An invisible area behind the buttons. One finger that started on the right half
    /// turns the camera, and two fingers zoom.
    /// </summary>
    public sealed class TouchCameraArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private FollowCamera followCamera;

        private readonly Dictionary<int, Vector2> fingers = new Dictionary<int, Vector2>();

        // Hiding this area means the fingers' release is never reported.
        private void OnDisable() => fingers.Clear();

        public void OnPointerDown(PointerEventData eventData) => fingers[eventData.pointerId] = eventData.position;

        public void OnPointerUp(PointerEventData eventData) => fingers.Remove(eventData.pointerId);

        public void OnDrag(PointerEventData eventData)
        {
            if (!fingers.ContainsKey(eventData.pointerId)) return;

            float before = FingerGap();
            fingers[eventData.pointerId] = eventData.position;

            if (fingers.Count == 2)
            {
                float after = FingerGap();
                if (before > 1f && after > 1f) followCamera.ZoomBy(before / after);
            }
            else if (fingers.Count == 1 && eventData.pressPosition.x > Screen.width * 0.5f)
            {
                followCamera.RotateByDrag(eventData.delta.x / Screen.width);
            }
        }

        private float FingerGap()
        {
            if (fingers.Count != 2) return 0f;
            Vector2 sum = Vector2.zero;
            float sign = 1f;
            foreach (Vector2 position in fingers.Values)
            {
                sum += position * sign;
                sign = -1f;
            }
            return sum.magnitude;
        }
    }
}
