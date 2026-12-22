using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The shopping board behind the desk. It sells the prototype's single upgrade.</summary>
    public sealed class UpgradeBoard : Interactable
    {
        [SerializeField] private HotelDirector director;

        public override string Prompt
        {
            get
            {
                HotelGame game = director.Game;
                if (game.UpgradeOwned) return "Kipas angin baru sudah terpasang";
                string offer = $"Beli kipas angin baru ({Rupiah.Format(game.UpgradeCost)})";
                if (game.CanBuyUpgrade) return offer;
                return $"{offer}\nUang kurang {Rupiah.Format(game.UpgradeCost - game.Wallet.Balance)}";
            }
        }

        public override bool CanInteract => director.Game.CanBuyUpgrade;

        public override void Interact() => director.Game.BuyUpgrade();
    }
}
