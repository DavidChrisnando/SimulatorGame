using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Takes the same pictures of the running game at 08.00, 12.00, 18.00 and 20.00, to compare the look before and after a
/// change. How to use it is in docs/VISUAL_CHECKS.md. It lies outside Assets, so it is never part of the game.
/// </summary>
public static class LookShots
{
    private const string ScenePath = "Assets/_Game/Scenes/Neighbourhood.unity";
    private const string PhonePipeline = "Assets/Settings/Mobile_RPAsset.asset";
    private static readonly int[] Hours = { 8, 12, 18, 20 };

    private sealed class Shot
    {
        public string Name;
        public string Place; // The object the owner stands at. Null means the middle of the street.
        public Vector3 Beside;
        public float Metres;
    }

    // Keep these the same, or older pictures can't be compared any more. Add new ones at the end.
    private static readonly Shot[] Shots =
    {
        new Shot { Name = "street", Place = null, Beside = new Vector3(0f, 0.1f, 0f), Metres = 18f },
        new Shot { Name = "kamar-1", Place = "Kamar 1 spot", Beside = new Vector3(0f, 0.1f, -1.5f), Metres = 9f },
        new Shot { Name = "reception", Place = "Reception spot", Beside = new Vector3(0f, 0.1f, -1.8f), Metres = 9f }
    };

    /// <summary>Loads a copy of this saved game. From then on this Play session never writes to the real saved game.</summary>
    public static async Task<string> Open(string savePath)
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Press Play first.");
        if (!File.Exists(savePath)) throw new FileNotFoundException("There is no saved game here: " + savePath);

        string folder = Path.Combine(Application.temporaryCachePath, "LookShots");
        SaveFile.FolderForTests = folder;
        // The scene that is still open must not write its own game over the copy.
        foreach (HotelDirector open in Find<HotelDirector>()) open.enabled = false;
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        Directory.CreateDirectory(folder);
        File.Copy(savePath, Path.Combine(folder, "save.json"));

        AsyncOperation loading = EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
        while (!loading.isDone) await Task.Yield();
        await Seconds(1f);

        if (!Only<HotelDirector>().HasProgress) throw new InvalidOperationException("This saved game can't be used. Read the Console.");
        Only<TitleScreen>().PressUpper(); // Lanjutkan
        // Older saves don't know yet whether the owner is a girl or a boy, and that question would cover every picture.
        var look = Only<OwnerChoiceScreen>();
        if (look.IsOpen) look.Confirm();
        var name = Only<HotelNameScreen>();
        if (name.IsOpen) name.Confirm();
        await Seconds(2f);
        if (look.IsOpen || name.IsOpen) throw new InvalidOperationException("A question about the owner or the hotel's name is still open.");
        return "Opened a copy of " + savePath;
    }

    /// <summary>Takes every picture twice, with and without the screen, in this folder. The label is "before" or "after".</summary>
    public static async Task<string> Take(string folder, string label)
    {
        if (!Application.isPlaying || SaveFile.FolderForTests == null) throw new InvalidOperationException("Run LookShots.Open first.");
        Directory.CreateDirectory(folder);

        HotelGame game = Only<HotelDirector>().Game;
        var owner = Only<OwnerController>();
        var follow = Only<FollowCamera>();
        List<Canvas> screens = Find<Canvas>().Where(canvas => canvas.isRootCanvas && canvas.enabled && canvas.renderMode != RenderMode.WorldSpace).ToList();
        var phonePipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(PhonePipeline);
        if (phonePipeline == null) throw new FileNotFoundException("The phone's render settings are missing: " + PhonePipeline);
        RenderPipelineAsset usualPipeline = QualitySettings.renderPipeline;
        float usualDetail = QualitySettings.lodBias;
        SkinWeights usualWeights = QualitySettings.skinWeights;
        AnisotropicFiltering usualFiltering = QualitySettings.anisotropicFiltering;
        var blocker = new object();
        int taken = 0;
        try
        {
            // On a computer, Unity leaves out the quality level called Mobile. So this sets everything that differs from PC.
            QualitySettings.renderPipeline = phonePipeline;
            QualitySettings.lodBias = 1f;
            QualitySettings.skinWeights = SkinWeights.TwoBones;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
            // The rules stand still now, so nobody comes or goes between the pictures.
            owner.SetBlocked(blocker, true);
            foreach (int hour in Hours)
            {
                TurnClockTo(game.Clock, hour);
                await Seconds(4f); // The light follows the clock smoothly.
                foreach (Shot shot in Shots)
                {
                    Stand(owner, shot);
                    follow.FaceNorth();
                    follow.ZoomBy(0.001f); // Closest first, so the next line always ends at the same distance.
                    follow.ZoomBy(shot.Metres / ClosestDistance(follow));
                    await Seconds(1.5f);
                    string name = $"{shot.Name}-{hour:00}00-{label}";
                    await Save(Path.Combine(folder, name + ".png"));
                    foreach (Canvas screen in screens) screen.enabled = false;
                    await Save(Path.Combine(folder, name + "-clean.png"));
                    foreach (Canvas screen in screens) screen.enabled = true;
                    taken += 2;
                }
            }
        }
        finally
        {
            foreach (Canvas screen in screens) if (screen != null) screen.enabled = true;
            QualitySettings.renderPipeline = usualPipeline;
            QualitySettings.lodBias = usualDetail;
            QualitySettings.skinWeights = usualWeights;
            QualitySettings.anisotropicFiltering = usualFiltering;
            // The controls stay blocked on purpose. The clock was moved without the rules, so stop Play now.
        }
        return $"{taken} pictures in {folder}, {Screen.width} x {Screen.height}, with the phone's render settings. Stop Play before doing anything else.";
    }

    /// <summary>Moves only the clock, without the rules. This game can't be played on afterwards, and is only a copy.</summary>
    private static void TurnClockTo(GameClock clock, int hour)
    {
        MethodInfo addMinute = typeof(GameClock).GetMethod("AddMinute", BindingFlags.Instance | BindingFlags.NonPublic);
        if (addMinute == null) throw new MissingMethodException("GameClock.AddMinute has another name now. Change LookShots too.");
        while (clock.MinuteOfDay != hour * 60) addMinute.Invoke(clock, null);
    }

    private static void Stand(OwnerController owner, Shot shot)
    {
        Vector3 place = Vector3.zero;
        if (shot.Place != null)
        {
            GameObject found = GameObject.Find(shot.Place);
            if (found == null) throw new InvalidOperationException("This place isn't in the scene: " + shot.Place);
            place = found.transform.position;
        }
        // A character controller puts the owner back unless it is off while moving.
        var body = owner.GetComponent<CharacterController>();
        body.enabled = false;
        owner.transform.SetPositionAndRotation(place + shot.Beside, Quaternion.identity);
        body.enabled = true;
    }

    private static float ClosestDistance(FollowCamera follow)
    {
        FieldInfo field = typeof(FollowCamera).GetField("config", BindingFlags.Instance | BindingFlags.NonPublic);
        return ((WalkAndCameraConfig)field.GetValue(follow)).closestDistance;
    }

    private static async Task Save(string path)
    {
        await Task.Yield();
        if (File.Exists(path)) File.Delete(path);
        ScreenCapture.CaptureScreenshot(path);
        float until = Time.realtimeSinceStartup + 10f;
        while (!File.Exists(path))
        {
            if (Time.realtimeSinceStartup > until) throw new TimeoutException("No picture was written. Is the Game window visible? " + path);
            await Task.Yield();
        }
        await Seconds(0.2f);
    }

    private static async Task Seconds(float seconds)
    {
        float until = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < until) await Task.Yield();
    }

    private static T[] Find<T>() where T : UnityEngine.Object => UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None);

    private static T Only<T>() where T : UnityEngine.Object => Find<T>().Single();
}
