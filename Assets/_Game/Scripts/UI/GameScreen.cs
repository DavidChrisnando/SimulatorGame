using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Everything drawn on the screen. For now: the phone controls and the button that turns the camera north.</summary>
    public sealed class GameScreen : MonoBehaviour
    {
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private Button northButton;
        [SerializeField] private GameObject touchControls;
        [Tooltip("Shows the phone controls on a computer too, for testing with the mouse.")]
        [SerializeField] private bool alwaysShowTouchControls;

        private void Awake()
        {
            // The Device version of Application also answers for the phone in Unity's Device Simulator.
            touchControls.SetActive(alwaysShowTouchControls || UnityEngine.Device.Application.isMobilePlatform);
            northButton.onClick.AddListener(followCamera.FaceNorth);
            CreateEventSystem();
        }

        private void Update()
        {
            northButton.gameObject.SetActive(followCamera.Turn != 0f);
        }

        // Unity needs one of these for buttons to work. Its default actions can't be stored in a scene.
        private static void CreateEventSystem()
        {
            if (EventSystem.current != null) return;
            var holder = new GameObject("EventSystem");
            holder.SetActive(false);
            holder.AddComponent<EventSystem>();
            holder.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            holder.SetActive(true);
        }
    }
}
