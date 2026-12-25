using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Covers the Game window with a start button while the game isn't running. The still picture there looks like a frozen game.
    /// It also keeps the picture sharp: resetting the windows switches "Low Resolution Aspect Ratios" on again, which blurs it.
    /// Only the editor window is changed: the scene, the saved game and the phone version stay as they are.
    /// </summary>
    [InitializeOnLoad]
    public static class PlayReminder
    {
        private const string PanelName = "Hotel Juragan start panel";
        private const double SecondsBetweenLooks = 0.25;

        private static readonly Type GameWindow = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
        /// <summary>Unity's own switch, which has no public name. Without it the picture stays as it is.</summary>
        private static readonly PropertyInfo LowResolution = GameWindow?.GetProperty("lowResolutionForAspectRatios",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        private static readonly MethodInfo TestsRun = AppDomain.CurrentDomain.GetAssemblies()
            .Select(item => item.GetType("UnityEditor.TestTools.TestRunner.Api.TestRunnerApi")).FirstOrDefault(item => item != null)
            ?.GetMethod("IsRunActive", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);

        private static double nextLook;
        private static bool isStarting;

        static PlayReminder()
        {
            if (Application.isBatchMode || GameWindow == null) return;
            EditorApplication.update += Look;
            EditorApplication.playModeStateChanged += _ => { isStarting = false; nextLook = 0; };
        }

        private static bool IsNeeded => !EditorApplication.isPlaying && !(TestsRun != null && (bool)TestsRun.Invoke(null, null))
            && (isStarting || !EditorApplication.isPlayingOrWillChangePlaymode);

        private static void Look()
        {
            if (EditorApplication.timeSinceStartup < nextLook) return;
            nextLook = EditorApplication.timeSinceStartup + SecondsBetweenLooks;
            bool isNeeded = IsNeeded;
            foreach (EditorWindow window in Resources.FindObjectsOfTypeAll(GameWindow).Cast<EditorWindow>())
            {
                KeepSharp(window);
                VisualElement panel = window.rootVisualElement.Q(PanelName);
                if (isNeeded && panel == null) window.rootVisualElement.Add(NewPanel());
                else if (!isNeeded && panel != null) panel.RemoveFromHierarchy();
            }
        }

        private static void KeepSharp(EditorWindow window)
        {
            if (LowResolution == null || !LowResolution.CanRead || !LowResolution.CanWrite || LowResolution.PropertyType != typeof(bool)) return;
            if (!(bool)LowResolution.GetValue(window)) return;
            LowResolution.SetValue(window, false);
            window.Repaint();
        }

        private static VisualElement NewPanel()
        {
            var panel = new VisualElement { name = PanelName };
            panel.style.position = Position.Absolute;
            panel.style.left = panel.style.right = panel.style.bottom = 0f;
            panel.style.top = 21f; // Below the bar of the Game window.
            panel.style.alignItems = Align.Center;
            panel.style.justifyContent = Justify.Center;
            panel.style.backgroundColor = new Color(0.98f, 0.94f, 0.86f);

            var words = new Label("The game isn't running yet");
            words.style.fontSize = 34f;
            words.style.color = new Color(0.2f, 0.15f, 0.1f);
            words.style.whiteSpace = WhiteSpace.Normal;
            words.style.unityTextAlign = TextAnchor.MiddleCenter;
            words.style.marginBottom = 28f;
            panel.Add(words);

            var start = new Button { text = "▶  Start the game" };
            start.style.fontSize = 30f;
            start.style.color = Color.white;
            start.style.backgroundColor = new Color(0.18f, 0.58f, 0.28f);
            start.style.paddingLeft = start.style.paddingRight = 44f;
            start.style.paddingTop = start.style.paddingBottom = 20f;
            start.clicked += () =>
            {
                if (isStarting || EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (EditorUtility.scriptCompilationFailed)
                {
                    words.text = "The game can't start right now. Please tell Claude.";
                    return;
                }
                isStarting = true;
                start.SetEnabled(false);
                start.style.display = DisplayStyle.None;
                words.text = "Loading, please wait. This can take a minute.";
                // A moment later, so that the new words are on the screen before Unity gets busy.
                panel.schedule.Execute(() => EditorApplication.isPlaying = true).ExecuteLater(300);
            };
            panel.Add(start);
            return panel;
        }
    }
}
