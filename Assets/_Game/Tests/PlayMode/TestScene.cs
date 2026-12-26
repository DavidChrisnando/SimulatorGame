#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System.Collections;
using System.IO;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HotelJuragan.Tests
{
    /// <summary>Opens the real scene, with saved games in a separate folder so tests never touch a real one.</summary>
    internal static class TestScene
    {
        private const string ScenePath = "Assets/_Game/Scenes/Neighbourhood.unity";

        /// <summary>True makes every guest after the first one stay for only a few hours.</summary>
        public static bool EverybodyRests { get; set; }

        /// <summary>True lets the owner sweep leaves and invite people, who then always come along.</summary>
        public static bool HasPeopleInStreet { get; set; }

        /// <summary>True makes the owner put the sheet on the bed after cleaning. Otherwise a cleaned room is ready.</summary>
        public static bool MakesBeds { get; set; }

        /// <summary>True leaves orders at the gate until the owner fetches them. Otherwise they go straight into the stock.</summary>
        public static bool BoxesWaitAtGate { get; set; }

        /// <summary>True lets someone book a room by phone, the day before the wedding.</summary>
        public static bool TakesBookings { get; set; }

        /// <summary>True lets the electricity, the water or the WiFi fail, and guests make noise.</summary>
        public static bool HasTroubles { get; set; }

        /// <summary>True makes it rain every day from the third on. Someone who shelters then always takes a free room, if people may be invited.</summary>
        public static bool HasRain { get; set; }

        /// <summary>True lets the street come together on Friday evening and Sunday morning.</summary>
        public static bool HasGatherings { get; set; }
        /// <summary>True lets Bu Sri and Pak RT have their stories.</summary>
        public static bool HasQuests { get; set; }

        /// <summary>Starts a new game and skips the title screen.</summary>
        public static IEnumerator LoadNewGame()
        {
            string folder = Path.Combine(Application.temporaryCachePath, "TestSaves");
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            Directory.CreateDirectory(folder);
            SaveFile.FolderForTests = folder;
            HotelDirector.IgnoreSaveOnNextLoad();
            yield return LoadAgain();
        }

        /// <summary>The same as closing the game and opening it again. A new game gets the first suggested name.</summary>
        public static IEnumerator LoadAgain()
        {
            var economy = AssetDatabase.LoadAssetAtPath<EconomyConfig>("Assets/_Game/Data/EconomyConfig.asset");
            string usual = JsonUtility.ToJson(economy);
            try
            {
                // Everybody stays one night without wishes, so a test always sees the same. The scene reads this only once.
                economy.restChance = economy.longStayChance = economy.wishChance = economy.insistChance = 0f;
                economy.nightsAreQuick = false;
                if (!BoxesWaitAtGate) economy.minutesToFetchBoxes = 0;
                economy.takesBookings = TakesBookings;
                if (!HasTroubles) economy.troubles.roomsNeeded = 99;
                economy.bedsAreMadeByHand = MakesBeds;
                if (!HasPeopleInStreet) economy.invitesPerDay = 0;
                economy.inviteChanceWhenTidy = economy.inviteChanceInRain = 1f;
                economy.rainChance = HasRain ? 1f : 0f;
                economy.streetGathers = HasGatherings;
                economy.neighboursHaveQuests = HasQuests;
                economy.visitorsOnWeekday = 1;
                economy.visitorsAtWeekend = 2;
                if (EverybodyRests)
                {
                    economy.restChance = 1f;
                    economy.bargainChance = 0f;
                }
                AsyncOperation loading = EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
                while (!loading.isDone) yield return null;
            }
            finally
            {
                JsonUtility.FromJsonOverwrite(usual, economy);
            }
            yield return null;
            var who = Object.FindFirstObjectByType<OwnerChoiceScreen>();
            if (who != null) who.Confirm(); // Then the name screen opens.
            Object.FindFirstObjectByType<HotelNameScreen>().Confirm(); // Does nothing if it isn't open.
        }

        public static void CleanUp()
        {
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            EverybodyRests = HasPeopleInStreet = MakesBeds = BoxesWaitAtGate = TakesBookings = HasTroubles = HasRain = HasGatherings = false;
            EverybodyRests = HasPeopleInStreet = MakesBeds = BoxesWaitAtGate = TakesBookings = HasTroubles = HasRain = HasQuests = false;
            // The scene is still running, so it must not write to the real folder from here on.
            foreach (HotelDirector director in Object.FindObjectsByType<HotelDirector>(FindObjectsSortMode.None)) director.enabled = false;
            SaveFile.FolderForTests = null;
        }
    }
}
#endif
