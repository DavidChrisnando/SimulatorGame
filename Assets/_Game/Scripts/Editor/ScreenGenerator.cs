using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.EditorTools
{
    /// <summary>Builds what is drawn on the screen, and the writing on signs in the world.</summary>
    internal static class ScreenGenerator
    {
        private static readonly Color Dark = new Color(0f, 0f, 0f, 0.6f);
        private static readonly Color Light = new Color(1f, 1f, 1f, 0.35f);

        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);

        public static void Build(SceneBuilder b, OwnerController owner, FollowCamera followCamera)
        {
            GameObject canvas = b.Ensure("Screen", null, CreateCanvas, item => { });
            Transform screen = canvas != null ? canvas.transform : null;

            // Objects lower in this list are drawn on top of the ones above.
            GameObject touch = Stretch(b, "Touch controls", screen, CreateEmpty);
            Transform touchArea = touch != null ? touch.transform : null;
            GameObject cameraArea = Stretch(b, "Camera area", touchArea, () => CreateImage(Color.clear));
            GameObject touchSafe = Stretch(b, "Touch safe area", touchArea, CreateEmpty);
            GameObject stick = Rect(b, "Joystick", touchSafe != null ? touchSafe.transform : null, BottomLeft, new Vector2(90f, 90f), new Vector2(300f, 300f), () => CreateImage(Light));
            GameObject knob = Rect(b, "Joystick knob", stick != null ? stick.transform : null, Centre, Vector2.zero, new Vector2(120f, 120f), () => CreateImage(Light, false));

            GameObject safe = Stretch(b, "Safe area", screen, CreateEmpty);
            Button north = MakeButton(b, "North button", safe != null ? safe.transform : null, TopRight, new Vector2(-40f, -140f), new Vector2(110f, 90f), "Utara", Dark);

            SceneBuilder.Need<SafeArea>(touchSafe);
            SceneBuilder.Need<SafeArea>(safe);
            b.Connect(SceneBuilder.Need<TouchCameraArea>(cameraArea), "followCamera", followCamera);
            var joystick = SceneBuilder.Need<TouchJoystick>(stick);
            b.Connect(joystick, "owner", owner);
            b.Connect(joystick, "knob", knob != null ? knob.transform : null);

            var gameScreen = SceneBuilder.Need<GameScreen>(canvas);
            b.Connect(gameScreen, "followCamera", followCamera);
            b.Connect(gameScreen, "northButton", north);
            b.Connect(gameScreen, "touchControls", touch);
        }

        /// <summary>Writing on a sign in the world. It is readable from the south, where the camera starts.</summary>
        public static void SignText(SceneBuilder b, string id, Transform sign, Vector2 metres, string words, float letterHeight)
        {
            // Text is sharper when it is made large and then shrunk, so 100 units are one metre.
            GameObject canvas = b.Ensure(id, sign, () =>
            {
                var holder = new GameObject("", typeof(Canvas));
                holder.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
                var rect = (RectTransform)holder.transform;
                rect.sizeDelta = metres * 100f;
                rect.localScale = Vector3.one * 0.01f;
                return holder;
            }, item => { });
            Stretch(b, id + " words", canvas != null ? canvas.transform : null,
                () => CreateText(words, Mathf.RoundToInt(letterHeight * 100f), TextAnchor.MiddleCenter));
        }

        private static GameObject CreateEmpty() => new GameObject("", typeof(RectTransform));

        private static GameObject CreateCanvas()
        {
            var holder = new GameObject("", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            holder.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = holder.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return holder;
        }

        private static GameObject CreateImage(Color colour, bool touchable = true)
        {
            var holder = new GameObject("", typeof(RectTransform));
            var image = holder.AddComponent<Image>();
            image.color = colour;
            image.raycastTarget = touchable;
            return holder;
        }

        private static GameObject CreateText(string words, int size, TextAnchor alignment)
        {
            var holder = new GameObject("", typeof(RectTransform));
            var text = holder.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = words;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            // Keeps white text readable in front of light walls.
            holder.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f);
            return holder;
        }

        private static GameObject Rect(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position,
            Vector2 size, System.Func<GameObject> create)
        {
            return b.Ensure(id, parent, create, item =>
            {
                var rect = (RectTransform)item.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
                rect.anchoredPosition = position;
                rect.sizeDelta = size;
            });
        }

        private static GameObject Stretch(SceneBuilder b, string id, Transform parent, System.Func<GameObject> create)
        {
            return b.Ensure(id, parent, create, item =>
            {
                var rect = (RectTransform)item.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.pivot = Centre;
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = Vector2.zero;
            });
        }

        private static Button MakeButton(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position,
            Vector2 size, string words, Color colour)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateImage(colour));
            Stretch(b, id + " text", made != null ? made.transform : null, () => CreateText(words, 32, TextAnchor.MiddleCenter));
            return SceneBuilder.Need<Button>(made);
        }
    }
}
