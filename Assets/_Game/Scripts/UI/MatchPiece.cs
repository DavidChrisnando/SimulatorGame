using UnityEngine;
using UnityEngine.EventSystems;

namespace HotelJuragan.UI
{
    /// <summary>One piece of a mini-game, such as a corner of the sheet. It can be dragged to its place, or tapped before tapping the place.</summary>
    public sealed class MatchPiece : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private MatchScreen screen;
        [SerializeField] private int number;

        private bool dragged;

        public void OnPointerDown(PointerEventData eventData) => dragged = false;

        public void OnDrag(PointerEventData eventData)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    (RectTransform)transform.parent, eventData.position, eventData.pressEventCamera, out Vector2 point)) return;
            dragged = true;
            screen.MovePiece(number, point);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (dragged) screen.DropPiece(number);
            else screen.TapPiece(number);
        }
    }
}
