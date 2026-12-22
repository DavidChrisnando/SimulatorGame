using UnityEngine;
using UnityEngine.EventSystems;

namespace HotelJuragan.UI
{
    /// <summary>One loose corner of the sheet. It can be dragged to its place, or tapped before tapping the place.</summary>
    public sealed class SheetCorner : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private TidySheetScreen screen;
        [SerializeField] private int number;

        private bool dragged;

        public void OnPointerDown(PointerEventData eventData) => dragged = false;

        public void OnDrag(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    (RectTransform)transform.parent, eventData.position, eventData.pressEventCamera, out Vector2 point)) return;
            dragged = true;
            screen.MoveCorner(number, point);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (dragged) screen.DropCorner(number);
            else screen.TapCorner(number);
        }
    }
}
