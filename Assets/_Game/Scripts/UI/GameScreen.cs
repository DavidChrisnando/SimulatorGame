using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>The main screen: money, the current goal, the action button, information about a room and the phone controls.</summary>
    public sealed class GameScreen : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerInteractor interactor;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private ChoicePanel choicePanel;

        [Header("Always visible")]
        [SerializeField] private Text moneyText;
        [SerializeField] private Text goalText;

        [Header("Near something useful")]
        [SerializeField] private Button actionButton;
        [SerializeField] private Text actionText;
        [SerializeField] private GameObject infoPanel;
        [SerializeField] private Text infoTitle;
        [SerializeField] private Text infoBody;

        [Header("Camera and phone controls")]
        [SerializeField] private Button northButton;
        [SerializeField] private GameObject touchControls;
        [Tooltip("Shows the phone controls on a computer too, for testing with the mouse.")]
        [SerializeField] private bool alwaysShowTouchControls;

        private HotelGame game;

        private void Awake()
        {
            CreateEventSystem();
        }

        private void Start()
        {
            game = director.Game;
            game.Changed += Refresh;
            northButton.GetComponentInChildren<Text>(true).text = director.Texts.Get("button.north");
            northButton.onClick.AddListener(followCamera.FaceNorth);
            actionButton.onClick.AddListener(interactor.TryAct);
            Refresh();
        }

        private void OnDestroy()
        {
            if (game != null) game.Changed -= Refresh;
        }

        private void Refresh()
        {
            moneyText.text = Rupiah.Format(game.Wallet.Balance);
            goalText.text = director.Texts.Get(CurrentGoal());
        }

        private string CurrentGoal()
        {
            if (!game.OwnsPlot) return "goal.talk";
            Room firstRoom = game.Rooms[0];
            if (firstRoom.State == RoomState.NotBuilt) return "goal.build";
            if (firstRoom.State == RoomState.Building) return "goal.building";
            if (!game.IsOpen) return "goal.open";
            return "goal.wait_guest";
        }

        private void Update()
        {
            // The Device version of Application also answers for the phone in Unity's Device Simulator.
            bool usesTouch = alwaysShowTouchControls || UnityEngine.Device.Application.isMobilePlatform;
            touchControls.SetActive(usesTouch && !choicePanel.IsOpen);
            northButton.gameObject.SetActive(followCamera.Turn != 0f);
            ShowSpot(choicePanel.IsOpen ? null : interactor.Current, usesTouch);
        }

        private void ShowSpot(ActionSpot spot, bool usesTouch)
        {
            string label = spot != null ? spot.ActionLabel : "";
            actionButton.gameObject.SetActive(label != "");
            if (label != "")
            {
                actionText.text = usesTouch ? label : "[E] " + label;
                actionButton.interactable = spot.CanAct;
            }

            string title = spot != null ? spot.InfoTitle : "";
            infoPanel.SetActive(title != "");
            if (title != "")
            {
                infoTitle.text = title;
                infoBody.text = spot.InfoBody;
            }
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
