using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>Shortcuts for trying things out in Play mode without playing for half an hour first.</summary>
    internal static class TestMenu
    {
        private const string Folder = "Hotel Juragan/Test/";

        [MenuItem(Folder + "Add Rp1.000.000")]
        private static void AddMoney() => Game.AddTestMoney(1000000);

        [MenuItem(Folder + "Pass 1 hour")]
        private static void PassHour() => Game.PassTime(60);

        [MenuItem(Folder + "Pass until midnight")]
        private static void PassUntilMidnight() => Game.PassTime(GameClock.MinutesPerDay - Game.Clock.MinuteOfDay);

        [MenuItem(Folder + "Add 12 finished stays")]
        private static void AddStays() => Game.AddTestStays(12);

        [MenuItem(Folder + "Buy everything for the first star")]
        private static void BuyForStar()
        {
            Game.AddTestMoney(3000000);
            foreach (Room room in Game.Rooms)
            {
                Game.BuyMattress(room);
                Game.BuyFan(room);
            }
            Game.BuyBreakfastDisplay();
            Game.BuyCanopy();
        }

        [MenuItem(Folder + "Add Rp30.000.000")]
        private static void AddMuchMoney() => Game.AddTestMoney(30000000);

        [MenuItem(Folder + "Furnish every built room")]
        private static void FurnishRooms()
        {
            Game.AddTestMoney(35000000);
            foreach (Room room in Game.Rooms)
            {
                Game.BuyMattress(room);
                Game.BuyFan(room);
                Game.BuyAc(room);
                Game.Buy(room, UpgradeKind.Bathroom);
                Game.BuyBed(room);
                Game.BuyBed(room);
            }
        }

        [MenuItem(Folder + "Furnish every built room", true)]
        [MenuItem(Folder + "Add Rp30.000.000", true)]
        [MenuItem(Folder + "Buy everything for the first star", true)]
        [MenuItem(Folder + "Add Rp1.000.000", true)]
        [MenuItem(Folder + "Add 12 finished stays", true)]
        [MenuItem(Folder + "Pass 1 hour", true)]
        [MenuItem(Folder + "Pass until midnight", true)]
        private static bool IsPlaying() => Application.isPlaying && Game != null;

        private static HotelGame Game
        {
            get
            {
                var director = Object.FindFirstObjectByType<HotelDirector>();
                return director != null ? director.Game : null;
            }
        }
    }
}
