using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>"Pulang": from past the gateways of the street, one tap brings the owner back to the hotel's gate. It says so when a guest waits.</summary>
    public sealed class HomeButton : MonoBehaviour
    {
        private const float LooksEvery = 0.5f; // Real seconds.

        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private Button button;
        [Tooltip("In front of the hotel's gate, facing the hotel.")]
        [SerializeField] private Vector3 gate = new Vector3(0f, 0f, 2.3f);

        private Text words;
        private float looksAt;

        private void Start()
        {
            words = button.GetComponentInChildren<Text>(true);
            words.lineSpacing = 0.7f; // This font has much air between its lines.
            button.onClick.AddListener(GoHome);
            button.gameObject.SetActive(false);
        }

        private void Update()
        {
            bool isShown = director.IsOwnerOutside && owner.ControlsEnabled;
            if (isShown != button.gameObject.activeSelf)
            {
                button.gameObject.SetActive(isShown);
                looksAt = 0f;
            }
            if (!isShown || Time.unscaledTime < looksAt) return;
            looksAt = Time.unscaledTime + LooksEvery;
            words.text = director.Texts.Get(IsGuestWaiting ? "button.home_guest" : "button.home");
        }

        /// <summary>Someone minds if the owner takes long. A dirty room can wait.</summary>
        private bool IsGuestWaiting => director.Game.Tasks().Any(task => task.Kind == TaskKind.Serve || task.Kind == TaskKind.BookedGuest || task.Kind == TaskKind.Towel);

        private void GoHome()
        {
            owner.MoveTo(gate, Quaternion.identity);
            followCamera.JumpToOwner();
        }
    }
}
