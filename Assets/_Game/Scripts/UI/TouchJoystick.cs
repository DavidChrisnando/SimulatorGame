using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace HotelJuragan.UI
{
    /// <summary>The on-screen walking stick for phones.</summary>
    public sealed class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private RectTransform knob;

        private RectTransform area;

        private void Awake()
        {
            area = (RectTransform)transform;
        }

        // Opening a menu hides the stick, and then the finger's release is never reported.
        private void OnDisable() => Release();

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    area, eventData.position, eventData.pressEventCamera, out Vector2 point)) return;

            float radius = area.rect.width * 0.5f;
            Vector2 value = Vector2.ClampMagnitude((point - area.rect.center) / radius, 1f);
            player.TouchMove = value;
            knob.anchoredPosition = value * radius;
        }

        public void OnPointerUp(PointerEventData eventData) => Release();

        private void Release()
        {
            if (player != null) player.TouchMove = Vector2.zero;
            if (knob != null) knob.anchoredPosition = Vector2.zero;
        }
    }
}
