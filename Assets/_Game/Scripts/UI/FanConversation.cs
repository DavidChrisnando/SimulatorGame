using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The choice at the door of a room with a broken fan: time or money. Both prices are shown before the player decides.</summary>
    public sealed class FanConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private HotelGame Game => director.Game;

        private void Start()
        {
            director.CheckFanRequested += Ask;
        }

        private void OnDestroy()
        {
            if (director != null) director.CheckFanRequested -= Ask;
        }

        private string Words(string id, params object[] values) => director.Texts.Get(id, values);

        private void Ask(Room room)
        {
            if (!Game.CanRepairFan(room)) return;
            int seconds = Mathf.CeilToInt((float)Game.RepairSecondsLeft(room) - 0.001f);
            string cost = Rupiah.Format(Game.TechnicianCost(room));
            panel.Show(Words("fan.broken_title", room.Number, director.Texts.Cooling(room)),
                Words("fan.broken", GameClock.FormatTime(Game.Fans.DueAt), Game.TechnicianMinutes(room), director.Texts.ItsCooling(room)),
                new Choice(Words("fan.repair", seconds), () => Game.StartRepair(room)),
                new Choice(Words("fan.technician", cost), () => Game.CallTechnician(room), Game.CanCallTechnician(room)),
                new Choice(Words("fan.later"), null));
        }
    }
}
