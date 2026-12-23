using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The choice at a door when a room can be improved in more than one way. Every button shows the price and what it brings.</summary>
    public sealed class UpgradeConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private HotelGame Game => director.Game;

        private void Start()
        {
            director.ChooseUpgradeRequested += Ask;
        }

        private void OnDestroy()
        {
            if (director != null) director.ChooseUpgradeRequested -= Ask;
        }

        private string Words(string id, params object[] values) => director.Texts.Get(id, values);

        private void Ask(Room room)
        {
            var choices = Game.UpgradesFor(room).Select(upgrade => new Choice(
                Words("upgrade.offer", Words("upgrade." + ((int)upgrade.Kind + 1)), Rupiah.Format(upgrade.Cost), Rupiah.Format(upgrade.Gain)),
                () => Game.Buy(room, upgrade.Kind), Game.Wallet.Balance >= upgrade.Cost)).ToList();
            choices.Add(new Choice(Words("upgrade.later"), null));
            panel.Show(Words("room.name", room.Number), Words("upgrade.ask", Rupiah.Format(Game.Wallet.Balance)), choices.ToArray());
        }
    }
}
