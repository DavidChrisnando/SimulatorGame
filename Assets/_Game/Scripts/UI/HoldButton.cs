using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace HotelJuragan.UI
{
    /// <summary>Makes the action button work like the E key: it can be pressed once or held down.</summary>
    public sealed class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private OwnerInteractor interactor;

        // Hiding the button means the finger's release is never reported.
        private void OnDisable() => Release();

        public void OnPointerDown(PointerEventData eventData) => interactor.PressButton();

        public void OnPointerUp(PointerEventData eventData) => Release();

        private void Release()
        {
            if (interactor != null) interactor.ReleaseButton();
        }
    }
}
