#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System.Collections;
using System.IO;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HotelJuragan.Tests
{
    /// <summary>Opens the real scene, with saved games in a separate folder so tests never touch a real one.</summary>
    internal static class TestScene
    {
        private const string ScenePath = "Assets/_Game/Scenes/Neighbourhood.unity";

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
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            Object.FindFirstObjectByType<HotelNameScreen>().Confirm(); // Does nothing if it isn't open.
        }

        public static void CleanUp()
        {
            Time.timeScale = 1f;
            // The scene is still running, so it must not write to the real folder from here on.
            foreach (HotelDirector director in Object.FindObjectsByType<HotelDirector>(FindObjectsSortMode.None)) director.enabled = false;
            SaveFile.FolderForTests = null;
        }
    }
}
#endif
