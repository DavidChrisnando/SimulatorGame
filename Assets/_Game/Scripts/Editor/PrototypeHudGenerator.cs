using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.EditorTools
{
    /// <summary>Builds the prototype's screen: money, goal, prompts, booking panel and phone controls.</summary>
    internal static class PrototypeHudGenerator
    {
        private static readonly Color Dark = new Color(0f, 0f, 0f, 0.6f);
        private static readonly Color Light = new Color(1f, 1f, 1f, 0.35f);
        private static readonly Color Green = new Color(0.2f, 0.6f, 0.3f);
        private static readonly Color Red = new Color(0.7f, 0.25f, 0.2f);
        private static readonly Color Grey = new Color(0.4f, 0.4f, 0.4f);

        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

        public static void Build(SceneBuilder b, HotelDirector director, PlayerController player, PlayerInteractor interactor)
        {
            GameObject canvas = b.Ensure("HUD", null, CreateCanvas, item => { });
            Transform screen = canvas != null ? canvas.transform : null;

            // Objects lower in this list are drawn on top of the ones above.
            GameObject touch = Stretch(b, "Touch controls", screen, () => new GameObject("", typeof(RectTransform)));
            Transform touchArea = touch != null ? touch.transform : null;
            GameObject look = Stretch(b, "Look area", touchArea, () => CreateImage(Color.clear));
            GameObject stick = Rect(b, "Joystick", touchArea, BottomLeft, new Vector2(90f, 90f), new Vector2(300f, 300f), () => CreateImage(Light));
            GameObject knob = Rect(b, "Joystick knob", stick != null ? stick.transform : null, Centre, Vector2.zero, new Vector2(120f, 120f), () => CreateImage(Light, false));
            Button use = MakeButton(b, "Interact button", touchArea, BottomRight, new Vector2(-110f, 130f), new Vector2(260f, 160f), "Pakai", Green);

            Rect(b, "Crosshair", screen, Centre, Vector2.zero, new Vector2(8f, 8f), () => CreateImage(Color.white, false));
            Text money = Label(b, "Money", screen, TopLeft, new Vector2(40f, -30f), new Vector2(500f, 80f), 56, TextAnchor.MiddleLeft);
            Text goal = Label(b, "Goal", screen, Top, new Vector2(0f, -30f), new Vector2(900f, 80f), 36, TextAnchor.MiddleCenter);
            Text speech = Label(b, "Speech", screen, Bottom, new Vector2(0f, 90f), new Vector2(900f, 120f), 38, TextAnchor.MiddleCenter);
            Text prompt = Label(b, "Prompt", screen, Centre, new Vector2(0f, -120f), new Vector2(900f, 120f), 40, TextAnchor.MiddleCenter);

            GameObject panel = Rect(b, "Booking panel", screen, Centre, Vector2.zero, new Vector2(900f, 460f), () => CreateImage(Dark));
            Transform panelArea = panel != null ? panel.transform : null;
            Text booking = Label(b, "Booking text", panelArea, Top, new Vector2(0f, -30f), new Vector2(840f, 240f), 42, TextAnchor.MiddleCenter);
            Button accept = MakeButton(b, "Accept button", panelArea, Bottom, new Vector2(-285f, 40f), new Vector2(260f, 110f), "Terima", Green);
            Button reject = MakeButton(b, "Reject button", panelArea, Bottom, new Vector2(0f, 40f), new Vector2(260f, 110f), "Tolak", Red);
            Button later = MakeButton(b, "Later button", panelArea, Bottom, new Vector2(285f, 40f), new Vector2(260f, 110f), "Nanti dulu", Grey);

            b.Connect(SceneBuilder.Need<TouchLookArea>(look), "player", player);
            var joystick = SceneBuilder.Need<TouchJoystick>(stick);
            b.Connect(joystick, "player", player);
            b.Connect(joystick, "knob", knob != null ? knob.transform : null);

            var hud = SceneBuilder.Need<Hud>(canvas);
            b.Connect(hud, "director", director);
            b.Connect(hud, "player", player);
            b.Connect(hud, "interactor", interactor);
            b.Connect(hud, "moneyText", money);
            b.Connect(hud, "goalText", goal);
            b.Connect(hud, "promptText", prompt);
            b.Connect(hud, "speechText", speech);
            b.Connect(hud, "bookingPanel", panel);
            b.Connect(hud, "bookingText", booking);
            b.Connect(hud, "acceptButton", accept);
            b.Connect(hud, "rejectButton", reject);
            b.Connect(hud, "laterButton", later);
            b.Connect(hud, "touchControls", touch);
            b.Connect(hud, "interactButton", use);
        }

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

        private static Text Label(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position,
            Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateText("", fontSize, alignment));
            return made != null ? made.GetComponent<Text>() : null;
        }

        private static Button MakeButton(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position,
            Vector2 size, string words, Color colour)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateImage(colour));
            Stretch(b, id + " text", made != null ? made.transform : null, () => CreateText(words, 38, TextAnchor.MiddleCenter));
            return SceneBuilder.Need<Button>(made);
        }
    }
}
