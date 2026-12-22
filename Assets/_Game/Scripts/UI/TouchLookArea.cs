using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace HotelJuragan.UI
{
    /// <summary>An invisible area behind the buttons. Dragging a finger across it turns the view.</summary>
    public sealed class TouchLookArea : MonoBehaviour, IDragHandler
    {
        [SerializeField] private PlayerController player;
        [Tooltip("How far the view turns when a finger crosses the full height of the screen.")]
        [SerializeField] private float degreesPerScreenHeight = 160f;

        public void OnDrag(PointerEventData eventData)
        {
            player.Look(eventData.delta * (degreesPerScreenHeight / Screen.height));
        }
    }
}
