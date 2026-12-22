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
        private static readonly Color DarkPanel = new Color(0f, 0f, 0f, 0.8f);
        private static readonly Color Green = new Color(0.2f, 0.6f, 0.3f);

        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);

        public static void Build(SceneBuilder b, HotelDirector director, OwnerController owner, FollowCamera followCamera)
        {
            GameObject canvas = b.Ensure("Screen", null, CreateCanvas, item => { });
            Transform screen = Of(canvas);

            // Objects lower in this list are drawn on top of the ones above.
            GameObject touch = Stretch(b, "Touch controls", screen, CreateEmpty);
            GameObject cameraArea = Stretch(b, "Camera area", Of(touch), () => CreateImage(Color.clear));
            GameObject touchSafe = Stretch(b, "Touch safe area", Of(touch), CreateEmpty);
            GameObject stick = Rect(b, "Joystick", Of(touchSafe), BottomLeft, new Vector2(90f, 90f), new Vector2(300f, 300f), () => CreateImage(Light));
            GameObject knob = Rect(b, "Joystick knob", Of(stick), Centre, Vector2.zero, new Vector2(120f, 120f), () => CreateImage(Light, false));

            GameObject safe = Stretch(b, "Safe area", screen, CreateEmpty);
            Text money = Label(b, "Money", Of(safe), TopLeft, new Vector2(40f, -30f), new Vector2(500f, 80f), 52, TextAnchor.MiddleLeft);
            Text goal = Label(b, "Goal", Of(safe), Top, new Vector2(0f, -30f), new Vector2(900f, 90f), 36, TextAnchor.MiddleCenter);
            Button north = MakeButton(b, "North button", Of(safe), TopRight, new Vector2(-40f, -140f), new Vector2(130f, 90f), Dark);
            Button action = MakeButton(b, "Action button", Of(safe), BottomRight, new Vector2(-60f, 90f), new Vector2(340f, 150f), Green);

            GameObject info = Rect(b, "Info panel", Of(safe), Bottom, new Vector2(0f, 40f), new Vector2(720f, 200f), () => CreateImage(Dark, false));
            Text infoTitle = Label(b, "Info title", Of(info), Top, new Vector2(0f, -15f), new Vector2(680f, 55f), 40, TextAnchor.MiddleCenter);
            Text infoBody = Label(b, "Info body", Of(info), Top, new Vector2(0f, -75f), new Vector2(680f, 110f), 32, TextAnchor.UpperCenter);

            GameObject choices = Rect(b, "Choice panel", Of(safe), Bottom, new Vector2(0f, 20f), new Vector2(1500f, 340f), () => CreateImage(DarkPanel));
            Text choiceTitle = Label(b, "Choice title", Of(choices), Top, new Vector2(0f, -15f), new Vector2(1440f, 50f), 38, TextAnchor.MiddleCenter);
            Text choiceBody = Label(b, "Choice body", Of(choices), Top, new Vector2(0f, -70f), new Vector2(1440f, 110f), 36, TextAnchor.MiddleCenter);
            Button choice1 = MakeButton(b, "Choice 1", Of(choices), Bottom, new Vector2(-490f, 20f), new Vector2(460f, 120f), Green);
            Button choice2 = MakeButton(b, "Choice 2", Of(choices), Bottom, new Vector2(0f, 20f), new Vector2(460f, 120f), Green);
            Button choice3 = MakeButton(b, "Choice 3", Of(choices), Bottom, new Vector2(490f, 20f), new Vector2(460f, 120f), Green);

            SceneBuilder.Need<SafeArea>(touchSafe);
            SceneBuilder.Need<SafeArea>(safe);
            b.Connect(SceneBuilder.Need<TouchCameraArea>(cameraArea), "followCamera", followCamera);
            var joystick = SceneBuilder.Need<TouchJoystick>(stick);
            b.Connect(joystick, "owner", owner);
            b.Connect(joystick, "knob", Of(knob));

            var choicePanel = SceneBuilder.Need<ChoicePanel>(canvas);
            b.Connect(choicePanel, "owner", owner);
            b.Connect(choicePanel, "panel", choices);
            b.Connect(choicePanel, "title", choiceTitle);
            b.Connect(choicePanel, "body", choiceBody);
            b.Connect(choicePanel, "buttons", choice1, choice2, choice3);

            var pakRt = SceneBuilder.Need<PakRtConversation>(canvas);
            b.Connect(pakRt, "director", director);
            b.Connect(pakRt, "panel", choicePanel);

            var gameScreen = SceneBuilder.Need<GameScreen>(canvas);
            b.Connect(gameScreen, "director", director);
            b.Connect(gameScreen, "interactor", owner != null ? owner.GetComponent<OwnerInteractor>() : null);
            b.Connect(gameScreen, "followCamera", followCamera);
            b.Connect(gameScreen, "choicePanel", choicePanel);
            b.Connect(gameScreen, "moneyText", money);
            b.Connect(gameScreen, "goalText", goal);
            b.Connect(gameScreen, "actionButton", action);
            b.Connect(gameScreen, "actionText", action != null ? action.GetComponentInChildren<Text>(true) : null);
            b.Connect(gameScreen, "infoPanel", info);
            b.Connect(gameScreen, "infoTitle", infoTitle);
            b.Connect(gameScreen, "infoBody", infoBody);
            b.Connect(gameScreen, "northButton", north);
            b.Connect(gameScreen, "touchControls", touch);
        }

        private static Transform Of(GameObject item) => item != null ? item.transform : null;

        /// <summary>Writing on a sign in the world. It is readable from the south, where the camera starts.</summary>
        public static void SignText(SceneBuilder b, string id, Transform sign, Vector2 metres, string words, float letterHeight, Color colour)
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
            Stretch(b, id + " words", Of(canvas), () => CreateText(TextAnchor.MiddleCenter),
                item => StyleText(item, words, Mathf.RoundToInt(letterHeight * 100f), colour));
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

        private static GameObject CreateText(TextAnchor alignment)
        {
            var holder = new GameObject("", typeof(RectTransform));
            var text = holder.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = alignment;
            text.raycastTarget = false;
            return holder;
        }

        // Keeps white text on the screen readable in front of anything.
        private static GameObject CreateShadowedText(TextAnchor alignment)
        {
            GameObject holder = CreateText(alignment);
            holder.AddComponent<Shadow>().effectDistance = new Vector2(2f, -2f);
            return holder;
        }

        private static void StyleText(GameObject item, string words, int size, Color colour)
        {
            var text = item.GetComponent<Text>();
            text.text = words;
            text.fontSize = size;
            text.color = colour;
        }

        private static GameObject Rect(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position,
            Vector2 size, System.Func<GameObject> create, System.Action<GameObject> style = null)
        {
            return b.Ensure(id, parent, create, item =>
            {
                var rect = (RectTransform)item.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
                rect.anchoredPosition = position;
                rect.sizeDelta = size;
                style?.Invoke(item);
            });
        }

        private static GameObject Stretch(SceneBuilder b, string id, Transform parent, System.Func<GameObject> create,
            System.Action<GameObject> style = null)
        {
            return b.Ensure(id, parent, create, item =>
            {
                var rect = (RectTransform)item.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.pivot = Centre;
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = Vector2.zero;
                style?.Invoke(item);
            });
        }

        /// <summary>Text on the screen. The game fills in the words.</summary>
        private static Text Label(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position,
            Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateShadowedText(alignment),
                item => StyleText(item, "", fontSize, Color.white));
            return made != null ? made.GetComponent<Text>() : null;
        }

        private static Button MakeButton(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position,
            Vector2 size, Color colour)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateImage(colour));
            Stretch(b, id + " text", Of(made), () => CreateShadowedText(TextAnchor.MiddleCenter),
                item => StyleText(item, "", 34, Color.white));
            return SceneBuilder.Need<Button>(made);
        }
    }
}
