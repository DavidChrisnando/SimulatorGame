using System.Linq;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEditor;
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
        private static readonly Color Grey = new Color(0.35f, 0.38f, 0.4f);
        private static readonly Color PhoneCase = new Color(0.04f, 0.05f, 0.06f);
        private static readonly Color PhoneWallpaper = new Color32(0xEB, 0xDC, 0xB5, 0xFF); // Krem Kapur
        private static readonly Color PortraitBack = new Color32(0xFF, 0xF7, 0xE6, 0xFF); // The same as behind the owners in their pictures.
        private static readonly Color OnlyToRead = new Color32(0xF1, 0xE8, 0xD2, 0xFF); // The same as in PhoneScreen.
        private static readonly Color AdBack = new Color(0.16f, 0.1f, 0.25f);
        private static readonly Color OldGlass = new Color(1f, 1f, 1f, 0.18f); // Buttons on the dark wallpaper of before.
        private static readonly Color BrightRed = new Color(0.85f, 0.16f, 0.14f);
        private static readonly Color Red = new Color(0.55f, 0.2f, 0.2f);
        private static readonly Color Ink = new Color32(0x2B, 0x2F, 0x36, 0xFF);
        // The colours of Jiliani's screens. Names are from her palette (pull request 2).
        private static readonly Color Cream = new Color32(0xFC, 0xF7, 0xEB, 0xFF);
        private static readonly Color Coral = new Color32(0xF2, 0x70, 0x5B, 0xFF); // Koral Juragan
        private static readonly Color Yellow = new Color32(0xF0, 0xC7, 0x4A, 0xFF); // Kuning Papan
        private static readonly Color HoneyWood = new Color32(0xB9, 0x85, 0x53, 0xFF); // Kayu Madu
        private static readonly Color GlassBlue = new Color32(0x7F, 0xB4, 0xCF, 0xFF); // Kaca Langit
        private static readonly Color DarkGold = new Color32(0x89, 0x63, 0x00, 0xFF);
        private const string FontFolder = "Assets/_Game/Art/Fonts";
        private const string Headline = "Baloo2-Bold";
        private const string Plain = "Nunito-Bold";
        private const string PhonePictures = "Assets/_Game/Art/UI/Phone/";
        private const float RimWidth = 5f;

        private static readonly Vector2 Centre = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 BottomLeft = new Vector2(0f, 0f);

        // The screen is drawn as if it were about 1080 high. On a 5.5 inch phone, 40 is then about as large as Android's
        // text size 16, and 120 is as large as its smallest button (48). Don't go below these. Shorten the words instead.
        private const int WordSize = 40;
        private const float ButtonHeight = 120f;

        public static void Build(SceneBuilder b, HotelDirector director, OwnerController owner, FollowCamera followCamera, Transform table, GoalArrow goalArrow)
        {
            GameObject canvas = b.Ensure("Screen", null, CreateCanvas, item => { });
            Transform screen = Of(canvas);

            // Objects lower in this list are drawn on top of the ones above.
            GameObject touch = Stretch(b, "Touch controls", screen, CreateEmpty);
            GameObject cameraArea = Stretch(b, "Camera area", Of(touch), () => CreateImage(Color.clear));
            GameObject touchSafe = Stretch(b, "Touch safe area", Of(touch), CreateEmpty);
            GameObject stick = Rect(b, "Joystick", Of(touchSafe), BottomLeft, new Vector2(70f, 60f), new Vector2(280f, 280f), () => CreateImage(Color.clear), MakeClear);
            Rounded(b, "Joystick edge", Of(stick), Centre, Vector2.zero, new Vector2(280f, 280f), Cream, 140f, 5f);
            Rounded(b, "Joystick back", Of(stick), Centre, Vector2.zero, new Vector2(270f, 270f), new Color(Cream.r, Cream.g, Cream.b, 0.4f), 135f);
            GameObject knob = Rect(b, "Joystick knob", Of(stick), Centre, Vector2.zero, new Vector2(120f, 120f), () => CreateImage(Color.clear, false), MakeClear);
            Card(b, "Joystick knob card", Of(knob), Cream, 60f, 0f);

            GameObject safe = Stretch(b, "Safe area", screen, CreateEmpty);
            b.Retire("Money strip");
            b.Retire("Room count strip");
            b.Retire("Goal");
            GameObject speechStrip = NoteCard(b, "Speech strip", Of(safe), Bottom, new Vector2(-85f, 40f), new Vector2(880f, 160f));
            // Jiliani's main screen (pull request 7): cream cards with a dark line, a yellow sign for the goal and a coral action button.
            GameObject moneyCard = CardBox(b, "Money card", Of(safe), TopLeft, new Vector2(28f, -18f), new Vector2(380f, 96f), 26f);
            Text money = CardWords(b, "Money", Of(safe), TopLeft, new Vector2(118f, -18f), new Vector2(420f, 96f), 56, Headline);
            GameObject moneyIcon = CardIcon(b, "Money icon", Of(safe), TopLeft, new Vector2(48f, -37f), 58f, Symbol.Money);
            GameObject clockCard = CardBox(b, "Clock card", Of(safe), TopLeft, new Vector2(28f, -130f), new Vector2(480f, 68f), 22f);
            Text clock = CardWords(b, "Clock", Of(safe), TopLeft, new Vector2(100f, -130f), new Vector2(460f, 68f), WordSize, Plain);
            GameObject clockIcon = CardIcon(b, "Clock icon", Of(safe), TopLeft, new Vector2(48f, -143f), 42f, Symbol.Clock);

            Button speed = CardButton(b, "Speed button", Of(safe), TopLeft, new Vector2(28f, -212f), new Vector2(220f, ButtonHeight), Color.white, 26f);
            GameObject speedMark = Rounded(b, "Speed mark", Of(speed), Centre, new Vector2(-51f, 0f), new Vector2(92f, 92f), Yellow, 18f);
            SetRim(speedMark, 4f);
            var speeds = new Object[2];
            for (int i = 0; i < speeds.Length; i++)
            {
                speeds[i] = CardWords(b, "Speed " + (i + 1), Of(speed), Centre, new Vector2(-51f + 102f * i, 0f), new Vector2(92f, 92f), 42, Headline, TextAnchor.MiddleCenter);
            }
            Button skip = CardButton(b, "Skip button", Of(safe), TopLeft, new Vector2(262f, -212f), new Vector2(230f, ButtonHeight), Color.white, 26f, wordsEnd: 60f, fontSize: 42);
            CardIcon(b, "Skip icon", Of(skip), new Vector2(1f, 0.5f), new Vector2(-22f, 0f), 46f, Symbol.Faster);

            GameObject goalStrip = Rect(b, "Goal strip", Of(safe), Top, new Vector2(0f, -18f), new Vector2(852f, 158f), () => CreateImage(Color.clear, false), MakeClear);
            Card(b, "Goal card", Of(goalStrip), Yellow, 14f, 0f);
            Rounded(b, "Goal nail 1", Of(goalStrip), new Vector2(0f, 0.5f), new Vector2(15f, 0f), new Vector2(10f, 10f), Ink, 5f);
            Rounded(b, "Goal nail 2", Of(goalStrip), new Vector2(1f, 0.5f), new Vector2(-15f, 0f), new Vector2(10f, 10f), Ink, 5f);
            Text goal = CardWords(b, "Goal words", Of(goalStrip), Centre, Vector2.zero, new Vector2(780f, 140f), WordSize, Headline, TextAnchor.MiddleCenter);
            if (goal != null) goal.lineSpacing = 0.7f; // This font has much air between its lines.

            GameObject roomsCard = CardBox(b, "Rooms card", Of(safe), TopRight, new Vector2(-512f, -18f), new Vector2(350f, 96f), 26f, TopLeft);
            GameObject countIcon = CardIcon(b, "Room count icon", Of(safe), TopRight, new Vector2(-440f, -39f), 54f, Symbol.Bed);
            Text roomCount = CardWords(b, "Room count", Of(safe), TopRight, new Vector2(-354f, -18f), new Vector2(78f, 96f), 44, Headline);
            GameObject roomsLine = Rounded(b, "Rooms card line", Of(safe), TopRight, new Vector2(-344f, -36f), new Vector2(3f, 60f), new Color(0.8f, 0.77f, 0.66f), 1f);
            GameObject ratingIcon = CardIcon(b, "Rating icon", Of(safe), TopRight, new Vector2(-286f, -42f), 48f, Symbol.Star);
            Recolour(ratingIcon, DarkGold);
            Text rating = CardWords(b, "Rating", Of(safe), TopRight, new Vector2(-176f, -18f), new Vector2(102f, 96f), 44, Headline);
            Button moneyTap = TapArea(b, "Money tap", Of(safe), TopLeft, new Vector2(28f, -18f), new Vector2(480f, 184f));
            Button roomsTap = TapArea(b, "Rooms tap", Of(safe), TopRight, new Vector2(-344f, -18f), new Vector2(168f, ButtonHeight));
            Button ratingTap = TapArea(b, "Rating tap", Of(safe), TopRight, new Vector2(-162f, -18f), new Vector2(180f, ButtonHeight));

            foreach (string old in new[] { "Order tiles", "Hand tiles", "Storage tiles" }) b.Retire(old); // Pictures without names, which nobody understood.
            Button orderNote = CardButton(b, "Order note", Of(safe), TopRight, new Vector2(-162f, -152f), new Vector2(400f, 140f), Cream, 26f);
            Text orderTitle = CardWords(b, "Order title words", Of(orderNote), TopLeft, new Vector2(20f, -10f), new Vector2(364f, 52f), WordSize, Headline);
            ItemTiles orderTiles = Items(b, "Order list", Of(orderNote), new Vector2(16f, -66f), 368f, 2);

            // New objects come last, on top of the phone and the other panels. These belong below them, and the cards below everything.
            foreach (GameObject item in new[] { ratingIcon, countIcon, roomsLine, moneyIcon, clockIcon, speechStrip, ObjectOf(orderNote), ObjectOf(speed),
                ObjectOf(moneyTap), ObjectOf(roomsTap), ObjectOf(ratingTap), moneyCard, clockCard, roomsCard })
            {
                if (item != null) item.transform.SetAsFirstSibling();
            }
            Text speech = CardWords(b, "Guest speech", Of(safe), Bottom, new Vector2(-85f, 43f), new Vector2(836f, 154f), WordSize, Plain, TextAnchor.MiddleCenter);
            if (speech != null)
            {
                speech.lineSpacing = 0.85f;
                speech.verticalOverflow = VerticalWrapMode.Truncate; // A rare fourth line makes the letters smaller instead of sticking out.
                speech.resizeTextForBestFit = true;
                speech.resizeTextMinSize = 32;
                speech.resizeTextMaxSize = WordSize;
            }
            Button north = CardButton(b, "North button", Of(safe), TopRight, new Vector2(-28f, -152f), new Vector2(120f, ButtonHeight), Color.white, 26f);
            Recolour(IconOn(b, north, Symbol.North), Ink);
            Button action = CardButton(b, "Action button", Of(safe), BottomRight, new Vector2(-40f, 60f), new Vector2(236f, 236f), Coral, 118f, 12f);
            GameObject actionIcon = CardIcon(b, "Action icon", Of(action), Centre, new Vector2(0f, 30f), 72f, Symbol.Review);
            if (action != null) action.GetComponentInChildren<Text>(true).lineSpacing = 0.7f;
            GameObject ring = Rect(b, "Hold ring", Of(action != null ? action.gameObject : null), Top, new Vector2(0f, 130f), new Vector2(110f, 110f), CreateRing);
            GameObject popup = Rect(b, "Money popup", screen, Centre, Vector2.zero, new Vector2(700f, 130f), () => CreateShadowedText(TextAnchor.MiddleCenter),
                item => StyleText(item, "", 50, new Color(0.6f, 1f, 0.5f)));

            GameObject info = NoteCard(b, "Info panel", Of(safe), Bottom, new Vector2(-85f, 40f), new Vector2(880f, 200f));
            Text infoTitle = CardWords(b, "Info title", Of(info), Top, new Vector2(0f, -14f), new Vector2(840f, 60f), 46, Headline, TextAnchor.MiddleCenter);
            Text infoBody = CardWords(b, "Info body", Of(info), Top, new Vector2(0f, -76f), new Vector2(840f, 112f), WordSize, Plain, TextAnchor.UpperCenter);
            if (infoBody != null) infoBody.lineSpacing = 0.85f;

            ItemTiles storageTiles = Items(b, "Storage list", Of(info), new Vector2(20f, -78f), 415f, 8);
            b.SetNumber(storageTiles, "columns", 2);
            // One row for each kind of thing. GameScreen leaves out the title if all four are there.
            GameObject handCard = CardBox(b, "Hand card", Of(safe), BottomLeft, new Vector2(28f, 350f), new Vector2(420f, 140f), 26f);
            Text handTitle = CardWords(b, "Hand title", Of(handCard), TopLeft, new Vector2(20f, -10f), new Vector2(380f, 52f), WordSize, Headline);
            ItemTiles handTiles = Items(b, "Hand list", Of(handCard), new Vector2(16f, -66f), 388f, 4);
            if (handCard != null) handCard.transform.SetAsFirstSibling(); // Below the phone and the other panels.

            // The answers stand at the right, near the thumb, and what a person says in a bubble at the left. ChoicePanel fits both to their words.
            GameObject choices = NoteCard(b, "Choice panel", Of(safe), BottomRight, new Vector2(-28f, 30f), new Vector2(620f, 500f), true);
            Text choiceTitle = CardWords(b, "Choice title", Of(choices), TopLeft, new Vector2(24f, -24f), new Vector2(572f, 60f), 46, Headline);
            Text choiceBody = CardWords(b, "Choice body", Of(choices), TopLeft, new Vector2(24f, -96f), new Vector2(572f, 100f), WordSize, Plain, TextAnchor.UpperLeft);
            if (choiceBody != null) choiceBody.lineSpacing = 0.85f;
            Button[] answers = Enumerable.Range(1, ChoicePanel.MostChoices)
                .Select(i => CardButton(b, "Choice " + i, Of(choices), TopLeft, new Vector2(24f, -96f - (i - 1) * 132f), new Vector2(572f, ButtonHeight), Color.white, 26f)).ToArray();
            foreach (Button answer in answers.Where(item => item != null))
            {
                var words = answer.GetComponentInChildren<Text>(true);
                words.alignment = TextAnchor.MiddleLeft;
                words.lineSpacing = 0.7f;
                words.verticalOverflow = VerticalWrapMode.Truncate; // Unity only makes long words smaller when they may not stick out.
            }
            Button choiceCancel = CrossButton(b, "Choice cancel", Of(choices));
            GameObject bubble = CardBox(b, "Talk bubble", Of(safe), TopLeft, new Vector2(100f, -214f), new Vector2(1090f, 200f), 26f);
            GameObject portrait = Rounded(b, "Talk portrait", Of(bubble), TopLeft, new Vector2(-60f, 6f), new Vector2(160f, 160f), Yellow, 80f);
            SetRim(portrait, RimWidth);
            GameObject faceIcon = CardIcon(b, "Talk portrait icon", Of(portrait), Centre, Vector2.zero, 100f, Symbol.Occupied);
            GameObject face = Face(b, "Talk face", Of(portrait), Centre, Vector2.zero, 164f);
            GameObject speakerTag = Rounded(b, "Talk name tag", Of(bubble), TopLeft, new Vector2(124f, -20f), new Vector2(300f, 56f), Yellow, 28f);
            SetRim(speakerTag, 4f);
            Text speaker = CardWords(b, "Talk name", Of(bubble), TopLeft, new Vector2(142f, -20f), new Vector2(700f, 56f), WordSize, Headline);
            Text spoken = CardWords(b, "Talk words", Of(bubble), TopLeft, new Vector2(124f, -82f), new Vector2(900f, 100f), WordSize, Plain, TextAnchor.UpperLeft);
            if (spoken != null) spoken.lineSpacing = 0.9f;
            // A new object comes last, on top of the pause screen. This one belongs next to the answers.
            if (bubble != null && choices != null && bubble.transform.GetSiblingIndex() > choices.transform.GetSiblingIndex())
            {
                bubble.transform.SetSiblingIndex(choices.transform.GetSiblingIndex());
            }

            // In the place of the buttons for the small games, which only show at the hotel.
            Button home = CardButton(b, "Home button", Of(safe), BottomRight, new Vector2(-40f, 445f), new Vector2(360f, ButtonHeight), Color.white, 26f);

            Button pause = CardButton(b, "Pause button", Of(safe), TopRight, new Vector2(-28f, -18f), new Vector2(120f, ButtonHeight), Color.white, 26f);
            Recolour(IconOn(b, pause, Symbol.Pause), Ink);

            var ads = SceneBuilder.Need<AdScreen>(canvas);
            BuildPhone(b, SceneBuilder.Need<PhoneScreen>(canvas), Of(safe), director, owner);

            BuildTidySheet(b, SceneBuilder.Need<TidySheetScreen>(canvas), Of(safe), director, owner);
            BuildBreakfastOrders(b, SceneBuilder.Need<BreakfastOrderScreen>(canvas), Of(safe), director, owner);
            BuildWordGame(b, SceneBuilder.Need<LaundryGame>(canvas), "Laundry", 2, 4, Of(safe), director, owner);
            BuildWordGame(b, SceneBuilder.Need<WireGame>(canvas), "Wire", 3, 3, Of(safe), director, owner);
            BuildWordGame(b, SceneBuilder.Need<GardenGame>(canvas), "Garden", 2, 4, Of(safe), director, owner);
            BuildRecap(b, SceneBuilder.Need<DayRecap>(canvas), Of(safe), director, owner);

            // Created after everything that can offer an ad, so it covers all of it.
            GameObject adOverlay = Stretch(b, "Ad screen", screen, () => CreateImage(AdBack));
            b.Connect(ads, "director", director);
            b.Connect(ads, "owner", owner);
            b.Connect(ads, "overlay", adOverlay);
            b.Connect(ads, "title", Label(b, "Ad title", Of(adOverlay), Centre, new Vector2(0f, 230f), new Vector2(1500f, 100f), 72, TextAnchor.MiddleCenter));
            b.Connect(ads, "body", Label(b, "Ad body", Of(adOverlay), Centre, new Vector2(0f, 40f), new Vector2(1500f, 200f), WordSize, TextAnchor.MiddleCenter));
            b.Connect(ads, "closeButton", MakeButton(b, "Ad close button", Of(adOverlay), Centre, new Vector2(0f, -200f), new Vector2(560f, 130f), Grey));

            // Created last, so it covers everything else.
            GameObject title = WholeScreen(b, "Title screen", screen);
            // The name of the game hangs there like the painted sign of the goal.
            GameObject titleSign = Rounded(b, "Title sign", Of(title), Centre, new Vector2(0f, 245f), new Vector2(920f, 160f), Yellow, 22f);
            SetRim(titleSign, RimWidth, 8f);
            Rounded(b, "Title nail 1", Of(titleSign), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(14f, 14f), Ink, 7f);
            Rounded(b, "Title nail 2", Of(titleSign), new Vector2(1f, 0.5f), new Vector2(-18f, 0f), new Vector2(14f, 14f), Ink, 7f);
            if (titleSign != null) titleSign.transform.SetAsFirstSibling();
            Text titleName = CardWords(b, "Title name", Of(title), Centre, new Vector2(0f, 245f), new Vector2(1500f, 160f), 110, Headline, TextAnchor.MiddleCenter);
            Text titleMessage = CardWords(b, "Title message", Of(title), Centre, new Vector2(0f, 100f), new Vector2(1500f, 100f), WordSize, Plain, TextAnchor.MiddleCenter);
            Button upper = CardButton(b, "Title upper button", Of(title), Centre, new Vector2(0f, -40f), new Vector2(560f, 130f), Coral, 26f);
            Button lower = CardButton(b, "Title lower button", Of(title), Centre, new Vector2(0f, -200f), new Vector2(560f, 130f), Color.white, 26f);

            Button smooth = CardButton(b, "Frame rate button", Of(title), TopRight, new Vector2(-40f, -40f), new Vector2(560f, ButtonHeight), Color.white, 26f);
            Button volume = CardButton(b, "Volume button", Of(title), BottomRight, new Vector2(-40f, 40f), new Vector2(560f, ButtonHeight), Color.white, 26f);
            Text frameRateWords = Information(b, "Frame rate words", Of(safe), TopLeft, new Vector2(28f, -350f), new Vector2(640f, 52f), WordSize);
            Button erase = CardButton(b, "Title erase button", Of(title), Centre, new Vector2(0f, -360f), new Vector2(560f, 130f), Color.white, 26f);

            GameObject naming = WholeScreen(b, "Name screen", screen);
            Text nameStory = CardWords(b, "Name story", Of(naming), Centre, new Vector2(0f, 425f), new Vector2(1500f, 110f), WordSize, Plain, TextAnchor.MiddleCenter);
            if (nameStory != null) nameStory.lineSpacing = 0.85f;
            Text nameTitle = CardWords(b, "Name title", Of(naming), Centre, new Vector2(0f, 320f), new Vector2(1500f, 90f), 64, Headline, TextAnchor.MiddleCenter);
            Text nameHint = CardWords(b, "Name hint", Of(naming), Centre, new Vector2(0f, 240f), new Vector2(1500f, 60f), WordSize, Plain, TextAnchor.MiddleCenter);
            InputField nameField = MakeInputField(b, "Name field", Of(naming), Centre, new Vector2(0f, 120f), new Vector2(900f, 130f));
            Button nameIdea = CardButton(b, "Name suggest button", Of(naming), Centre, new Vector2(-300f, -50f), new Vector2(560f, 130f), Color.white, 26f);
            Button nameCancel = CardButton(b, "Name cancel button", Of(naming), Centre, new Vector2(0f, -210f), new Vector2(560f, 130f), Color.white, 26f);
            Button nameStart = CardButton(b, "Name start button", Of(naming), Centre, new Vector2(300f, -50f), new Vector2(560f, 130f), Coral, 26f);

            if (frameRateWords != null && safe != null && frameRateWords.transform.parent != safe.transform)
            {
                frameRateWords.transform.SetSiblingIndex(safe.transform.GetSiblingIndex()); // It was on top of everything at first.
            }

            // Money that floats up is drawn below the phone and the other panels.
            if (popup != null && safe != null && popup.transform.GetSiblingIndex() > safe.transform.GetSiblingIndex())
            {
                popup.transform.SetSiblingIndex(safe.transform.GetSiblingIndex());
            }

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
            b.Connect(choicePanel, "buttons", answers.Cast<Object>().ToArray());
            b.Connect(choicePanel, "bubble", Of(bubble));
            b.Connect(choicePanel, "speakerTag", Of(speakerTag));
            b.Connect(choicePanel, "speaker", speaker);
            b.Connect(choicePanel, "spoken", spoken);
            b.Connect(choicePanel, "face", face != null ? face.GetComponent<RawImage>() : null);
            b.Connect(choicePanel, "faceIcon", faceIcon);
            b.Connect(choicePanel, "cancelButton", choiceCancel);

            var guests = SceneBuilder.Need<GuestConversation>(canvas);
            b.Connect(guests, "director", director);
            b.Connect(guests, "panel", choicePanel);

            b.Connect(SceneBuilder.Need<HoldButton>(action != null ? action.gameObject : null), "interactor", owner != null ? owner.GetComponent<OwnerInteractor>() : null);

            var moneyPopup = SceneBuilder.Need<MoneyPopup>(canvas);
            b.Connect(moneyPopup, "director", director);
            b.Connect(moneyPopup, "words", popup != null ? popup.GetComponent<Text>() : null);
            b.Connect(moneyPopup, "table", table);
            b.Connect(moneyPopup, "view", followCamera != null ? followCamera.GetComponent<Camera>() : null);

            GameObject pointer = Rect(b, "Edge arrow", Of(safe), Centre, Vector2.zero, new Vector2(80f, 80f), CreateArrow);
            var edgeArrow = SceneBuilder.Need<EdgeArrow>(canvas);
            b.Connect(edgeArrow, "director", director);
            b.Connect(edgeArrow, "owner", owner);
            b.Connect(edgeArrow, "goal", goalArrow);
            b.Connect(edgeArrow, "view", followCamera != null ? followCamera.GetComponent<Camera>() : null);
            b.Connect(edgeArrow, "arrow", Of(pointer));
            b.Connect(edgeArrow, "covers", new[]
            {
                "Money card", "Clock card", "Goal strip", "Rooms card", "Pause button", "North button", "Skip button", "Joystick", "Speech strip",
                "Info panel", "Action button", "Hold ring", "Phone button", "Sheet button", "Order button", "Laundry button", "Wire button", "Garden button", "Hand card", "Order note", "Speed button", "Home button"
            }.Select(b.Find).Where(item => item != null).Select(item => (Object)item.transform).ToArray());

            var titleScreen = SceneBuilder.Need<TitleScreen>(canvas);
            b.Connect(titleScreen, "director", director);
            b.Connect(titleScreen, "owner", owner);
            b.Connect(titleScreen, "overlay", title);
            b.Connect(titleScreen, "title", titleName);
            b.Connect(titleScreen, "message", titleMessage);
            b.Connect(titleScreen, "upperButton", upper);
            b.Connect(titleScreen, "lowerButton", lower);
            b.Connect(titleScreen, "eraseButton", erase);
            b.Connect(titleScreen, "pauseButton", pause);

            var sounds = SceneBuilder.Need<GameSounds>(canvas);
            b.Connect(sounds, "director", director);
            b.Connect(sounds, "interactor", owner != null ? owner.GetComponent<OwnerInteractor>() : null);
            GameObject bathroom = b.Find("Toilet");
            if (bathroom != null && bathroom.TryGetComponent(out BathroomFixtures fixtures)) b.Connect(sounds, "bathroom", fixtures);
            b.Connect(sounds, "volumeButton", volume);
            b.Connect(sounds, "replacements", NeighbourhoodGenerator.Data<SoundSet>("SoundSet"));

            var frameRate = SceneBuilder.Need<FrameRate>(canvas);
            b.Connect(frameRate, "director", director);
            b.Connect(frameRate, "button", smooth);
            b.Connect(frameRate, "measured", frameRateWords);

            var nameScreen = SceneBuilder.Need<HotelNameScreen>(canvas);
            b.Connect(nameScreen, "director", director);
            b.Connect(nameScreen, "owner", owner);
            b.Connect(nameScreen, "overlay", naming);
            b.Connect(nameScreen, "story", nameStory);
            b.Connect(nameScreen, "title", nameTitle);
            b.Connect(nameScreen, "hint", nameHint);
            b.Connect(nameScreen, "nameField", nameField);
            b.Connect(nameScreen, "suggestButton", nameIdea);
            b.Connect(nameScreen, "startButton", nameStart);
            b.Connect(nameScreen, "cancelButton", nameCancel);
            b.Connect(titleScreen, "nameScreen", nameScreen);
            BuildOwnerChoice(b, canvas, naming, director, owner, nameScreen, titleScreen);

            var pakRt = SceneBuilder.Need<PakRtConversation>(canvas);
            b.Connect(pakRt, "director", director);
            b.Connect(pakRt, "panel", choicePanel);
            b.Connect(pakRt, "owner", owner);
            NeighbourhoodGenerator.ConnectCatConversation(b, canvas, director, choicePanel);
            NeighbourhoodGenerator.ConnectMoments(b, canvas, director, choicePanel);

            var signs = SceneBuilder.Need<SignConversation>(canvas);
            b.Connect(signs, "director", director);
            b.Connect(signs, "panel", choicePanel);

            var cleaner = SceneBuilder.Need<CleanerConversation>(canvas);
            b.Connect(cleaner, "director", director);
            b.Connect(cleaner, "panel", choicePanel);

            var goHome = SceneBuilder.Need<HomeButton>(canvas);
            b.Connect(goHome, "director", director);
            b.Connect(goHome, "owner", owner);
            b.Connect(goHome, "followCamera", followCamera);
            b.Connect(goHome, "button", home);

            var warung = SceneBuilder.Need<WarungConversation>(canvas);
            b.Connect(warung, "director", director);
            b.Connect(warung, "panel", choicePanel);

            var fans = SceneBuilder.Need<FanConversation>(canvas);
            b.Connect(fans, "director", director);
            b.Connect(fans, "panel", choicePanel);
            var upgrades = SceneBuilder.Need<UpgradeConversation>(canvas);
            b.Connect(upgrades, "director", director);
            b.Connect(upgrades, "panel", choicePanel);

            var gameScreen = SceneBuilder.Need<GameScreen>(canvas);
            b.Connect(gameScreen, "director", director);
            b.Connect(gameScreen, "interactor", owner != null ? owner.GetComponent<OwnerInteractor>() : null);
            b.Connect(gameScreen, "owner", owner);
            b.Connect(gameScreen, "followCamera", followCamera);
            b.Connect(gameScreen, "choicePanel", choicePanel);
            b.Connect(gameScreen, "moneyText", money);
            b.Connect(gameScreen, "goalText", goal);
            b.Connect(gameScreen, "roomCountText", roomCount);
            b.Connect(gameScreen, "ratingText", rating);
            b.Connect(gameScreen, "speechText", speech);
            b.Connect(gameScreen, "clockText", clock);
            b.Connect(gameScreen, "skipButton", skip);
            b.Connect(gameScreen, "speechStrip", speechStrip);
            b.Connect(gameScreen, "roomCountIcon", countIcon);
            b.Connect(gameScreen, "ratingIcon", ratingIcon);
            b.Connect(gameScreen, "holdRing", ring != null ? ring.GetComponent<Image>() : null);
            b.Connect(gameScreen, "actionButton", action);
            var actionLook = SceneBuilder.Need<ActionButtonLook>(ObjectOf(action));
            b.Connect(actionLook, "card", action != null ? action.targetGraphic : null);
            b.Connect(actionLook, "picture", actionIcon != null ? actionIcon.GetComponent<GameIcon>() : null);
            b.Connect(actionLook, "words", action != null ? action.GetComponentInChildren<Text>(true) : null);
            b.Connect(gameScreen, "actionLook", actionLook);
            b.Connect(gameScreen, "infoPanel", info);
            b.Connect(gameScreen, "infoTitle", infoTitle);
            b.Connect(gameScreen, "infoBody", infoBody);
            b.Connect(gameScreen, "storageTiles", storageTiles);
            b.Connect(gameScreen, "handTiles", handTiles);
            b.Connect(gameScreen, "orderTiles", orderTiles);
            b.Connect(gameScreen, "orderNote", orderNote);
            b.Connect(gameScreen, "orderTitle", orderTitle);
            b.Connect(gameScreen, "handCard", Of(handCard));
            b.Connect(gameScreen, "handTitle", handTitle);
            b.Connect(gameScreen, "speedButton", speed);
            b.Connect(gameScreen, "speedMark", speedMark != null ? speedMark.GetComponent<RoundedShape>() : null);
            b.Connect(gameScreen, "speedWords", speeds);
            b.Connect(gameScreen, "moneyCard", Of(moneyCard));
            b.Connect(gameScreen, "clockCard", Of(clockCard));
            b.Connect(gameScreen, "roomsCard", Of(roomsCard));
            b.Connect(gameScreen, "roomsLine", roomsLine);
            b.Connect(gameScreen, "moneyTap", moneyTap);
            b.Connect(gameScreen, "roomsTap", roomsTap);
            b.Connect(gameScreen, "ratingTap", ratingTap);
            b.Connect(gameScreen, "northButton", north);
            b.Connect(gameScreen, "touchControls", touch);
            MotionGenerator.Build(b, canvas, director);
        }

        /// <summary>The wrap-up of the day: the profit on top, income on the left, costs on the right.</summary>
        private static void BuildRecap(SceneBuilder b, DayRecap recap, Transform safe, HotelDirector director, OwnerController owner)
        {
            GameObject panel = Rect(b, "Recap panel", safe, Centre, Vector2.zero, new Vector2(1340f, 880f), () => CreateImage(Color.clear), MakeClear);
            Transform inside = Of(panel);
            // Behind the numbers, in the colour of the rows on the phone that are only to read.
            foreach (float x in new[] { 20f, 690f })
            {
                GameObject column = Rounded(b, x < 100f ? "Recap income card" : "Recap cost card", inside, TopLeft, new Vector2(x, -248f), new Vector2(630f, 296f), OnlyToRead, 20f);
                if (column != null) column.transform.SetAsFirstSibling();
            }
            Card(b, "Recap card", inside, Cream, 30f, 8f);

            Text Numbers(string id, Vector2 anchor, Vector2 position, Vector2 size, TextAnchor alignment)
            {
                Text made = CardWords(b, id, inside, anchor, position, size, WordSize, Plain, alignment);
                if (made != null) made.lineSpacing = 0.8f; // Six lines fit.
                return made;
            }

            b.Connect(recap, "director", director);
            b.Connect(recap, "owner", owner);
            b.Connect(recap, "overlay", panel);
            b.Connect(recap, "title", CardWords(b, "Recap title", inside, Top, new Vector2(0f, -12f), new Vector2(1280f, 74f), 44, Headline, TextAnchor.MiddleCenter));
            b.Connect(recap, "profit", CardWords(b, "Recap profit", inside, Top, new Vector2(0f, -70f), new Vector2(1280f, 126f), 76, Headline, TextAnchor.MiddleCenter));
            b.Connect(recap, "comparison", CardWords(b, "Recap comparison", inside, Top, new Vector2(0f, -184f), new Vector2(1280f, 58f), WordSize, Plain, TextAnchor.MiddleCenter));
            b.Connect(recap, "incomeWords", Numbers("Recap income words", TopLeft, new Vector2(40f, -255f), new Vector2(305f, 284f), TextAnchor.UpperLeft));
            b.Connect(recap, "incomeValues", Numbers("Recap income values", TopLeft, new Vector2(345f, -255f), new Vector2(285f, 284f), TextAnchor.UpperRight));
            b.Connect(recap, "costWords", Numbers("Recap cost words", TopLeft, new Vector2(710f, -255f), new Vector2(305f, 284f), TextAnchor.UpperLeft));
            b.Connect(recap, "costValues", Numbers("Recap cost values", TopLeft, new Vector2(1015f, -255f), new Vector2(285f, 284f), TextAnchor.UpperRight));
            // The first line of each column, in thicker letters. These hang 3 lower, so they start higher. One line of them is 64 high.
            Text Total(string id, float x, float width, TextAnchor alignment) =>
                CardWords(b, id, inside, TopLeft, new Vector2(x, -252f), new Vector2(width, 66f), WordSize, Headline, alignment);
            b.Connect(recap, "totals", Total("Recap income total words", 40f, 305f, TextAnchor.UpperLeft), Total("Recap income total", 345f, 285f, TextAnchor.UpperRight),
                Total("Recap cost total words", 710f, 305f, TextAnchor.UpperLeft), Total("Recap cost total", 1015f, 285f, TextAnchor.UpperRight));
            b.Connect(recap, "guests", CardWords(b, "Recap guests", inside, Top, new Vector2(0f, -548f), new Vector2(1280f, 58f), WordSize, Plain, TextAnchor.MiddleCenter));
            b.Connect(recap, "extra", Numbers("Recap extra", Top, new Vector2(0f, -606f), new Vector2(1280f, 106f), TextAnchor.UpperCenter));
            Button close = CardButton(b, "Recap close", inside, Bottom, new Vector2(290f, 30f), new Vector2(500f, 130f), Coral, 26f);
            Button offer = CardButton(b, "Recap ad button", inside, Bottom, new Vector2(-290f, 30f), new Vector2(500f, 130f), Yellow, 26f);
            if (offer != null) offer.GetComponentInChildren<Text>(true).lineSpacing = 0.7f; // This font has much air between its lines.
            b.Connect(recap, "closeButton", close);
            b.Connect(recap, "adButton", offer);
            b.Connect(recap, "ads", recap.GetComponent<AdScreen>());
        }

        /// <summary>The owner's phone: a panel on the right with a title, five rows that also hold the receipt, and buttons below.</summary>
        private static void BuildPhone(SceneBuilder b, PhoneScreen phone, Transform safe, HotelDirector director, OwnerController owner)
        {
            const int rowCount = 5;
            Button open = CardButton(b, "Phone button", safe, BottomRight, new Vector2(-420f, 60f), new Vector2(150f, 150f), Color.white, 75f);
            GameObject openIcon = Icon(b, "Phone button icon", Of(open), Centre, new Vector2(0f, 22f), 74f, Symbol.Phone, false);
            Recolour(openIcon, Ink);
            b.Connect(phone, "phoneIcon", openIcon);
            b.Connect(phone, "phoneName", CardWords(b, "Phone button name", Of(openIcon), Centre, new Vector2(0f, -62f), new Vector2(120f, 50f), WordSize, Headline, TextAnchor.MiddleCenter));
            BuildPhoneHome(b, phone, safe);

            // An open app: the same phone, turned sideways. The frame is drawn around the screen.
            GameObject panel = Rect(b, "Phone", safe, Centre, Vector2.zero, new Vector2(1500f, 900f), () => CreateImage(Cream), item => item.GetComponent<Image>().color = Cream);
            Transform inside = Of(panel);
            // Behind the title and the buttons. New objects come last, so it moves to the back.
            GameObject bar = Rect(b, "Phone bar", inside, Top, Vector2.zero, new Vector2(1500f, 132f), () => CreateImage(Ink, false));
            Rect(b, "Phone bar colour", Of(bar), Top, Vector2.zero, new Vector2(1500f, 127f), () => CreateImage(Yellow, false));
            if (bar != null) bar.transform.SetAsFirstSibling();
            GameObject appPicture = Rect(b, "Phone app picture", inside, TopLeft, new Vector2(24f, -12f), new Vector2(108f, 108f), () => CreateShape<AppIcon>(false));
            GivePictures(b, appPicture, "_Tile");
            Text title = CardWords(b, "Phone title", inside, TopLeft, new Vector2(156f, -12f), new Vector2(1100f, 58f), 48, Headline);
            Text clock = CardWords(b, "Phone clock", inside, TopLeft, new Vector2(156f, -70f), new Vector2(1100f, 52f), WordSize, Plain);
            Button close = CardButton(b, "Phone close", inside, TopRight, new Vector2(-20f, -6f), new Vector2(160f, ButtonHeight), Color.white, 26f, 4f);

            var padlockPicture = AssetDatabase.LoadAssetAtPath<Texture2D>(PhonePictures + "Lock.png");
            var rows = new Object[rowCount];
            for (int i = 0; i < rowCount; i++) rows[i] = PhoneRowParts(b, "Phone row " + (i + 1), inside, new Vector2(0f, -140f - 125f * i), padlockPicture);
            Object[] pictures = System.Enum.GetNames(typeof(PhonePicture)).Skip(1).Select(name => (Object)AssetDatabase.LoadAssetAtPath<Texture2D>(PhonePictures + name + ".png")).ToArray();
            if (pictures.All(picture => picture != null)) b.Connect(phone, "pictures", pictures);
            else Debug.LogError("A picture for the phone is missing in " + PhonePictures);

            GameObject map = Rect(b, "Phone map", inside, Top, new Vector2(0f, -142f), new Vector2(1460f, 620f), () => CreateShape<VillageMap>(false));
            if (map != null) b.Connect(map.GetComponent<VillageMap>(), "font", AssetDatabase.LoadAssetAtPath<Font>($"{FontFolder}/{Headline}.ttf"));
            b.Connect(phone, "map", map != null ? map.GetComponent<VillageMap>() : null);

            Text words = CardWords(b, "Phone receipt words", inside, TopLeft, new Vector2(280f, -150f), new Vector2(420f, 600f), WordSize, Plain, TextAnchor.UpperLeft);
            Text amounts = CardWords(b, "Phone receipt values", inside, TopRight, new Vector2(-280f, -150f), new Vector2(520f, 600f), WordSize, Plain, TextAnchor.UpperRight);
            foreach (Text column in new[] { words, amounts }.Where(item => item != null)) column.lineSpacing = 0.85f;

            Button back = CardButton(b, "Phone back", inside, BottomLeft, new Vector2(20f, 16f), new Vector2(290f, ButtonHeight), Color.white, 26f);
            Button newer = CardButton(b, "Phone newer", inside, BottomRight, new Vector2(-300f, 16f), new Vector2(260f, ButtonHeight), Color.white, 26f);
            Button older = CardButton(b, "Phone older", inside, BottomRight, new Vector2(-20f, 16f), new Vector2(260f, ButtonHeight), Color.white, 26f);

            b.Connect(phone, "director", director);
            b.Connect(phone, "owner", owner);
            b.Connect(phone, "panel", panel);
            b.Connect(phone, "phoneButton", open);
            b.Connect(phone, "title", title);
            b.Connect(phone, "clockText", clock);
            b.Connect(phone, "closeButton", close);
            b.Connect(phone, "rowViews", rows);
            b.Connect(phone, "receiptWords", words);
            b.Connect(phone, "receiptValues", amounts);
            b.Connect(phone, "backButton", back);
            b.Connect(phone, "newerButton", newer);
            b.Connect(phone, "olderButton", older);
            b.Connect(phone, "appIcon", appPicture != null ? appPicture.GetComponent<AppIcon>() : null);
            b.Connect(phone, "ads", phone.GetComponent<AdScreen>());
            b.Connect(phone, "nameScreen", phone.GetComponent<HotelNameScreen>());
            b.Retire("Phone level"); // The level is an app now.

            Rounded(b, "Phone frame", inside, Centre, Vector2.zero, new Vector2(1544f, 944f), PhoneCase, 44f, 24f);
        }

        /// <summary>
        /// Jiliani's pictures of the nine apps, in the order of PhonePage. Beside the title of an open app they stand on a tile.
        /// </summary>
        private static void GivePictures(SceneBuilder b, GameObject icon, string kind = "")
        {
            string[] names = { "Uang", "Ulasan", "Terlewat", "Saran", "Usaha", "Tim", "Kamar", "Belanja", "Bank" };
            Object[] pictures = names.Select(name => (Object)AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/_Game/Art/UI/App_{name}{kind}.png")).ToArray();
            if (icon != null && pictures.All(picture => picture != null)) b.Connect(icon.GetComponent<AppIcon>(), "pictures", pictures);
        }

        /// <summary>A place for one of the faces in Portraits.png. Null without that picture.</summary>
        private static GameObject Face(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, float size)
        {
            var faces = AssetDatabase.LoadAssetAtPath<Texture>("Assets/_Game/Art/UI/Portraits.png");
            if (faces == null) return null;
            return Rect(b, id, parent, anchor, position, new Vector2(size, size), () =>
            {
                var made = new GameObject("", typeof(RectTransform), typeof(RawImage));
                made.GetComponent<RawImage>().texture = faces;
                made.GetComponent<RawImage>().raycastTarget = false;
                made.SetActive(false); // Shown together with a person.
                return made;
            });
        }

        /// <summary>A colour for shapes that are in the scene already. Rounded only colours the ones it makes.</summary>
        private static void Repaint(SceneBuilder b, Color colour, params string[] ids)
        {
            foreach (string id in ids)
            {
                GameObject shape = b.Find(id);
                if (shape == null || shape.GetComponent<RoundedShape>().color == colour) continue;
                shape.GetComponent<RoundedShape>().color = colour;
                EditorUtility.SetDirty(shape.GetComponent<RoundedShape>());
            }
        }

        /// <summary>The first screen of the phone: the time, the day and nine apps.</summary>
        private static void BuildPhoneHome(SceneBuilder b, PhoneScreen phone, Transform safe)
        {
            const int appCount = 9;
            GameObject home = Rounded(b, "Phone home", safe, new Vector2(1f, 0.5f), new Vector2(-60f, 0f), new Vector2(604f, 946f), PhoneCase, 64f, touchable: true);
            GameObject wallpaper = Rounded(b, "Phone wallpaper", Of(home), Centre, Vector2.zero, new Vector2(564f, 906f), PhoneWallpaper, 46f);
            if (wallpaper != null) wallpaper.GetComponent<RoundedShape>().color = PhoneWallpaper; // Older scenes have another colour.
            Transform screen = Of(wallpaper);
            Rounded(b, "Phone camera hole", screen, Top, new Vector2(0f, -14f), new Vector2(30f, 30f), Color.black, 15f);
            for (int i = 0; i < 4; i++)
            {
                Rounded(b, "Phone signal " + (i + 1), screen, BottomLeft, new Vector2(40f + 12f * i, 864f), new Vector2(8f, 10f + 6f * i), Color.white, 2f);
            }
            Rounded(b, "Phone battery", screen, TopRight, new Vector2(-46f, -16f), new Vector2(50f, 26f), Color.white, 7f, 3f);
            Rounded(b, "Phone battery charge", screen, TopRight, new Vector2(-59f, -22f), new Vector2(31f, 14f), Color.white, 2f);
            Rounded(b, "Phone battery tip", screen, TopRight, new Vector2(-39f, -24f), new Vector2(5f, 10f), Color.white, 2f);
            Repaint(b, Ink, "Phone signal 1", "Phone signal 2", "Phone signal 3", "Phone signal 4", "Phone battery", "Phone battery charge", "Phone battery tip");

            b.Connect(phone, "homePanel", home);
            b.Connect(phone, "homeClock", PhoneWords(Label(b, "Phone home clock", screen, Top, new Vector2(0f, -44f), new Vector2(520f, 106f), 92, TextAnchor.MiddleCenter, Ink), Headline));
            Text homeLine = PhoneWords(Label(b, "Phone home line", screen, Top, new Vector2(0f, -146f), new Vector2(530f, 102f), WordSize, TextAnchor.UpperCenter, Ink), Plain);
            if (homeLine != null) homeLine.lineSpacing = 0.8f;
            b.Connect(phone, "homeLine", homeLine);

            var apps = new Object[appCount];
            var names = new Object[appCount];
            var marks = new Object[appCount];
            for (int i = 0; i < appCount; i++)
            {
                string id = "Phone app " + (i + 1);
                var place = new Vector2(180f * (i % 3 - 1), -248f - 176f * (i / 3));
                GameObject app = Rect(b, id, screen, Top, place, new Vector2(120f, ButtonHeight), () => CreateShape<AppIcon>(true));
                if (app != null) app.GetComponent<AppIcon>().Show((PhonePage)i);
                GivePictures(b, app);
                apps[i] = SceneBuilder.Need<Button>(app);
                names[i] = PhoneWords(Label(b, id + " name", Of(app), Bottom, new Vector2(0f, -50f), new Vector2(178f, 48f), WordSize, TextAnchor.MiddleCenter, Ink), Plain);
                marks[i] = NewMark(b, id + " new", app, new Vector2(98f, 52f), "");
            }
            b.Connect(phone, "appButtons", apps);
            b.Connect(phone, "appNames", names);
            b.Connect(phone, "newMarks", marks);
            b.Connect(phone, "newMarkOnButton", NewMark(b, "Phone button new", b.Find("Phone button"), new Vector2(56f, 56f), "!"));

            b.Connect(phone, "stockBadge", Badge(b, "Phone stock badge", PhonePage.Stock));
            b.Connect(phone, "roomBadge", Badge(b, "Phone room badge", PhonePage.Prices));
            b.Connect(phone, "reviewBadge", Badge(b, "Phone review badge", PhonePage.Reviews));
            b.Connect(phone, "homeCloseButton", CardButton(b, "Phone home close", screen, Bottom, new Vector2(0f, 10f), new Vector2(240f, ButtonHeight), Color.white, 26f, 4f));
            b.Connect(phone, "decorButton", CardButton(b, "Phone decor button", screen, Bottom, new Vector2(-128f, 10f), new Vector2(132f, ButtonHeight), Color.white, 26f, 4f));
            b.Connect(phone, "mapButton", CardButton(b, "Phone map button", screen, Bottom, new Vector2(20f, 10f), new Vector2(132f, ButtonHeight), Color.white, 26f, 4f));
        }

        /// <summary>A red exclamation mark on the corner of an app that needs the player.</summary>
        private static GameObject Badge(SceneBuilder b, string id, PhonePage app)
        {
            GameObject badge = Rounded(b, id, Of(b.Find("Phone app " + ((int)app + 1))), TopRight, new Vector2(16f, 16f), new Vector2(52f, 52f), Red, 26f);
            Stretch(b, id + " text", Of(badge), () => CreateText(TextAnchor.MiddleCenter), item => StyleText(item, "!", WordSize, Color.white));
            return badge;
        }

        /// <summary>Letters on the first screen of the phone.</summary>
        private static Text PhoneWords(Text words, string font)
        {
            SetLetters(ObjectOf(words), font);
            return words;
        }

        /// <summary>A bright mark on the corner of a button, for something the player hasn't seen yet.</summary>
        private static GameObject NewMark(SceneBuilder b, string id, GameObject on, Vector2 size, string words)
        {
            GameObject mark = Rect(b, id, Of(on), TopLeft, new Vector2(-18f, 8f), size, () => CreateShape<RoundedShape>(false), item =>
            {
                var shape = item.GetComponent<RoundedShape>();
                shape.color = BrightRed;
                shape.Set(size.y / 2f, 0f);
            });
            Stretch(b, id + " text", Of(mark), () => CreateText(TextAnchor.MiddleCenter), item => StyleText(item, words, WordSize, Color.white));
            return mark;
        }

        private static GameObject CreateShape<T>(bool touchable) where T : MaskableGraphic
        {
            var holder = new GameObject("", typeof(RectTransform));
            holder.AddComponent<T>().raycastTarget = touchable;
            return holder;
        }

        /// <summary>A box with round corners. Without an edge it is filled.</summary>
        private static GameObject Rounded(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, Vector2 size,
            Color colour, float radius, float edge = 0f, bool touchable = false)
        {
            return Rect(b, id, parent, anchor, position, size, () =>
            {
                GameObject made = CreateShape<RoundedShape>(touchable);
                var shape = made.GetComponent<RoundedShape>();
                shape.color = colour;
                shape.Set(radius, edge);
                return made;
            });
        }

        /// <summary>The "Seprai rapi" mini-game: a bed from above, a sheet with two loose corners, and the places they belong.</summary>
        private static void BuildTidySheet(SceneBuilder b, TidySheetScreen tidy, Transform safe, HotelDirector director, OwnerController owner)
        {
            Button open = CardButton(b, "Sheet button", safe, BottomRight, new Vector2(-40f, 445f), new Vector2(360f, ButtonHeight), Color.white, 26f);
            GameObject panel = GamePanel(b, "Sheet", safe, out Text title, out Text hint);
            Transform inside = Of(panel);
            GameObject frame = Rounded(b, "Sheet bed frame", inside, Centre, new Vector2(0f, -10f), new Vector2(840f, 500f), Ink, 18f);
            if (frame != null) frame.transform.SetSiblingIndex(1); // Between the card and the bed.
            GameObject bed = Rect(b, "Sheet bed", inside, Centre, new Vector2(0f, -10f), new Vector2(820f, 480f), () => CreateImage(HoneyWood), item => item.GetComponent<Image>().color = HoneyWood);
            GameObject sheet = Stretch(b, "Sheet cloth", Of(bed), CreateSheet);
            GameObject pillow = Rect(b, "Sheet pillow", Of(bed), Centre, new Vector2(-340f, 0f), new Vector2(100f, 380f), () => CreateImage(Color.clear, false), MakeClear);
            Card(b, "Sheet pillow card", Of(pillow), GlassBlue, 26f, 0f);

            var ends = new[] { new Vector2(340f, 180f), new Vector2(340f, -180f) };
            var starts = new[] { new Vector2(-90f, 110f), new Vector2(-170f, -90f) };
            var places = new Object[2];
            var corners = new Object[2];
            for (int i = 0; i < 2; i++)
            {
                places[i] = CardButton(b, "Sheet place " + (i + 1), Of(bed), Centre, ends[i], new Vector2(160f, 160f), Cream, 26f, 0f);
            }
            for (int i = 0; i < 2; i++)
            {
                string id = "Sheet corner " + (i + 1);
                GameObject corner = Rect(b, id, Of(bed), Centre, starts[i], new Vector2(120f, 120f), () => CreateImage(Color.clear), MakeClear);
                Card(b, id + " card", Of(corner), Yellow, 26f, 6f);
                GameObject cornerNumber = Rect(b, id + " number", Of(corner), Centre, Vector2.zero, new Vector2(120f, 120f), () => CreateShadowedText(TextAnchor.MiddleCenter),
                    item => StyleText(item, (i + 1).ToString(), 50, Ink));
                SetLetters(cornerNumber, Headline);
                var handle = SceneBuilder.Need<MatchPiece>(corner);
                b.Connect(handle, "screen", tidy);
                b.SetNumber(handle, "number", i);
                corners[i] = Of(corner);
            }

            ConnectMatch(b, tidy, "Sheet", director, owner, open, panel, title, hint, corners, places);
            b.Connect(tidy, "sheet", sheet != null ? sheet.GetComponent<SheetShape>() : null);
        }

        /// <summary>The breakfast orders: two trays with an order above each, and four things to put on them.</summary>
        private static void BuildBreakfastOrders(SceneBuilder b, BreakfastOrderScreen screen, Transform safe, HotelDirector director, OwnerController owner)
        {
            Button open = CardButton(b, "Order button", safe, BottomRight, new Vector2(-40f, 445f), new Vector2(360f, ButtonHeight), Color.white, 26f);
            GameObject panel = GamePanel(b, "Order", safe, out Text title, out Text hint);
            Transform inside = Of(panel);

            var trays = new Object[2];
            var words = new Object[2];
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -290f : 290f;
                Text order = CardWords(b, "Order words " + (i + 1), inside, Centre, new Vector2(x, 190f), new Vector2(560f, 100f), WordSize, Plain, TextAnchor.MiddleCenter);
                if (order != null) order.lineSpacing = 0.8f;
                words[i] = order;
                trays[i] = CardButton(b, "Order tray " + (i + 1), inside, Centre, new Vector2(x, 30f), new Vector2(500f, 190f), HoneyWood, 40f);
            }
            Object[] food = Pictures("Food_NasiKuning", "Food_Lontong", "Food_Bubur", "Food_Gorengan");
            Object[] drinks = Pictures("Drink_Teh", "Drink_Kopi", "Drink_Susu", "Drink_JaheHangat");
            bool hasPictures = food.Concat(drinks).All(picture => picture != null);
            var pieces = new Object[4];
            var pictures = new Object[4];
            for (int i = 0; i < 4; i++)
            {
                string id = "Order piece " + (i + 1);
                GameObject piece = hasPictures
                    ? PicturePiece(b, id, inside, new Vector2(-427f + 285f * i, -180f), out pictures[i])
                    : WordPiece(b, id, inside, new Vector2(-427f + 285f * i, -190f));
                var handle = SceneBuilder.Need<MatchPiece>(piece);
                b.Connect(handle, "screen", screen);
                b.SetNumber(handle, "number", i);
                pieces[i] = Of(piece);
            }
            ConnectMatch(b, screen, "Order", director, owner, open, panel, title, hint, pieces, trays);
            b.Connect(screen, "orderWords", words);
            if (!hasPictures || pictures.Any(picture => picture == null)) return;
            b.Connect(screen, "piecePictures", pictures);
            b.Connect(screen, "foodPictures", food);
            b.Connect(screen, "drinkPictures", drinks);

            Object[] Pictures(params string[] names) =>
                names.Select(name => (Object)AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/_Game/Art/UI/Icon_{name}_01.png")).ToArray();
        }

        /// <summary>A mini-game with a row of places above and a row of pieces with words below.</summary>
        private static void BuildWordGame(SceneBuilder b, MatchScreen screen, string id, int placeCount, int pieceCount,
            Transform safe, HotelDirector director, OwnerController owner)
        {
            const float width = 1160f;
            Button open = CardButton(b, id + " button", safe, BottomRight, new Vector2(-40f, 445f), new Vector2(360f, ButtonHeight), Color.white, 26f);
            GameObject panel = GamePanel(b, id, safe, out Text title, out Text hint);
            Transform inside = Of(panel);

            var places = new Object[placeCount];
            for (int i = 0; i < placeCount; i++)
            {
                float step = width / placeCount;
                Button place = CardButton(b, $"{id} place {i + 1}", inside, Centre, new Vector2((i - (placeCount - 1) * 0.5f) * step, 80f), new Vector2(Mathf.Min(500f, step - 40f), 240f), Color.white, 40f);
                Text words = place != null ? place.GetComponentInChildren<Text>(true) : null;
                if (words != null) words.alignment = TextAnchor.UpperCenter; // The pieces cover the middle.
                places[i] = place;
            }
            var pieces = new Object[pieceCount];
            for (int i = 0; i < pieceCount; i++)
            {
                string name = $"{id} piece {i + 1}";
                var start = new Vector2((i - (pieceCount - 1) * 0.5f) * width / pieceCount, -190f);
                GameObject piece = WordPiece(b, name, inside, start);
                var handle = SceneBuilder.Need<MatchPiece>(piece);
                b.Connect(handle, "screen", screen);
                b.SetNumber(handle, "number", i);
                pieces[i] = Of(piece);
            }
            ConnectMatch(b, screen, id, director, owner, open, panel, title, hint, pieces, places);
        }

        /// <summary>What the clinic needs on the screen: the dark between the street and its door, and the talk with the midwife.</summary>
        internal static void BuildVillageScreens(SceneBuilder b, HotelDirector director, GameObject midwife)
        {
            GameObject canvas = b.Find("Screen");
            if (canvas == null) return;
            GameObject dark = Stretch(b, "Clinic dark", canvas.transform, () =>
            {
                GameObject made = CreateImage(new Color(0.09f, 0.08f, 0.1f));
                made.AddComponent<CanvasGroup>();
                return made;
            });
            var visit = SceneBuilder.Need<ClinicVisit>(canvas);
            b.Connect(visit, "director", director);
            b.Connect(visit, "followCamera", Object.FindFirstObjectByType<FollowCamera>());
            b.Connect(visit, "panel", Object.FindFirstObjectByType<ChoicePanel>(FindObjectsInactive.Include));
            b.Connect(visit, "dark", dark != null ? dark.GetComponent<CanvasGroup>() : null);
            b.Connect(visit, "midwife", midwife);
            GameObject gateway = b.Find("Gapura east");
            b.Connect(visit, "gateway", gateway != null ? gateway.GetComponent<HideWhenBlocking>() : null);
        }

        /// <summary>The cream card of a mini-game, with its title and what to do.</summary>
        private static GameObject GamePanel(SceneBuilder b, string id, Transform safe, out Text title, out Text hint)
        {
            GameObject panel = Rect(b, id + " game", safe, Centre, Vector2.zero, new Vector2(1200f, 880f), () => CreateImage(Color.clear), MakeClear);
            Card(b, id + " game card", Of(panel), Cream, 30f, 8f);
            title = CardWords(b, id + " title", Of(panel), Top, new Vector2(0f, -20f), new Vector2(1140f, 60f), 44, Headline, TextAnchor.MiddleCenter);
            hint = CardWords(b, id + " hint", Of(panel), Top, new Vector2(0f, -85f), new Vector2(1140f, 100f), WordSize, Plain, TextAnchor.MiddleCenter);
            if (hint != null) hint.lineSpacing = 0.8f;
            return panel;
        }

        /// <summary>Something to drag, with words on it. The root receives the taps and the card shows the colour.</summary>
        private static GameObject WordPiece(SceneBuilder b, string id, Transform inside, Vector2 start)
        {
            GameObject piece = Rect(b, id, inside, Centre, start, new Vector2(240f, ButtonHeight), () => CreateImage(Color.clear), MakeClear);
            Card(b, id + " card", Of(piece), Yellow, 26f, 6f);
            SetLetters(Stretch(b, id + " words", Of(piece), () => CreateShadowedText(TextAnchor.MiddleCenter), item => StyleText(item, "", WordSize, Ink)), Headline);
            return piece;
        }

        /// <summary>The same with a picture above its words. As high as a tray, so two of them fill one.</summary>
        private static GameObject PicturePiece(SceneBuilder b, string id, Transform inside, Vector2 start, out Object picture)
        {
            const float height = 190f;
            const float wordsHeight = 62f;
            GameObject piece = Rect(b, id, inside, Centre, start, new Vector2(240f, height), () => CreateImage(Color.clear), MakeClear);
            Card(b, id + " card", Of(piece), Yellow, 26f, 6f);
            SetLetters(Rect(b, id + " words", Of(piece), Centre, new Vector2(0f, (wordsHeight - height) * 0.5f + 6f), new Vector2(236f, wordsHeight),
                () => CreateShadowedText(TextAnchor.MiddleCenter), item => StyleText(item, "", WordSize, Ink)), Headline);
            GameObject made = Rect(b, id + " picture", Of(piece), Top, new Vector2(0f, -8f), new Vector2(118f, 118f), () =>
            {
                var holder = new GameObject("", typeof(RectTransform), typeof(RawImage));
                holder.GetComponent<RawImage>().raycastTarget = false; // The piece itself receives the taps.
                return holder;
            });
            picture = made != null ? made.GetComponent<RawImage>() : null;
            return piece;
        }

        /// <summary>What every mini-game needs, with the two buttons at the bottom of its panel.</summary>
        private static void ConnectMatch(SceneBuilder b, MatchScreen screen, string id, HotelDirector director, OwnerController owner, Button open,
            GameObject panel, Text title, Text hint, Object[] pieces, Object[] places)
        {
            b.Connect(screen, "director", director);
            b.Connect(screen, "owner", owner);
            b.Connect(screen, "interactor", owner != null ? owner.GetComponent<OwnerInteractor>() : null);
            b.Connect(screen, "openButton", open);
            b.Connect(screen, "panel", panel);
            b.Connect(screen, "title", title);
            b.Connect(screen, "hint", hint);
            b.Connect(screen, "pieces", pieces);
            b.Connect(screen, "places", places);
            b.Connect(screen, "normalButton", CardButton(b, id + " normal button", Of(panel), Bottom, new Vector2(-260f, 25f), new Vector2(480f, ButtonHeight), Color.white, 26f));
            b.Connect(screen, "cancelButton", CrossButton(b, id + " cancel", Of(panel)));
            b.Connect(screen, "quickButton", CardButton(b, id + " quick button", Of(panel), Bottom, new Vector2(260f, 25f), new Vector2(480f, ButtonHeight), Coral, 26f));
        }

        private static GameObject CreateArrow()
        {
            var holder = new GameObject("", typeof(RectTransform));
            var shape = holder.AddComponent<ArrowShape>();
            shape.color = new Color(1f, 0.8f, 0.15f);
            shape.raycastTarget = false;
            return holder;
        }

        private static GameObject CreateSheet()
        {
            var holder = new GameObject("", typeof(RectTransform));
            var sheet = holder.AddComponent<SheetShape>();
            sheet.color = new Color(0.93f, 0.92f, 0.88f);
            sheet.raycastTarget = false;
            return holder;
        }

        /// <summary>
        /// One row of the phone with everything it can show. PhoneRowView puts the parts in their places, as a wide line or as a card.
        /// </summary>
        private static PhoneRowView PhoneRowParts(SceneBuilder b, string id, Transform parent, Vector2 position, Texture2D padlockPicture)
        {
            var left = new Vector2(0f, 0.5f);
            GameObject made = Rect(b, id, parent, Top, position, new Vector2(1460f, ButtonHeight), () => CreateImage(Color.clear), MakeClear);
            Transform row = Of(made);
            Text words = CardWords(b, id + " words", row, left, new Vector2(24f, 0f), new Vector2(1000f, 112f), WordSize, Plain);
            if (words != null)
            {
                words.lineSpacing = 0.85f;
                words.verticalOverflow = VerticalWrapMode.Truncate; // Unity only makes long words smaller when they may not stick out.
            }
            GameObject pill = Rounded(b, id + " pill", row, Bottom, new Vector2(0f, 16f), new Vector2(252f, 124f), Yellow, 26f);
            SetRim(pill, RimWidth, 4f);
            if (pill != null) pill.transform.SetAsFirstSibling(); // Behind the value, which older scenes have already. The card goes behind both.
            Text value = CardWords(b, id + " value", row, new Vector2(1f, 0.5f), new Vector2(-24f, 0f), new Vector2(400f, 112f), WordSize, Headline, TextAnchor.MiddleRight);
            if (value != null)
            {
                value.lineSpacing = 0.8f;
                value.verticalOverflow = VerticalWrapMode.Truncate;
            }
            GameObject picture = PhoneDrawing(b, id + " picture", row, new Vector2(20f, 0f), 100f, null);
            GameObject face = Face(b, id + " face", row, left, new Vector2(18f, 0f), 108f);
            GameObject padlock = PhoneDrawing(b, id + " padlock", row, new Vector2(84f, -24f), 52f, padlockPicture);
            GameObject meter = Rounded(b, id + " meter", row, left, new Vector2(144f, -46f), new Vector2(720f, 18f), Color.white, 12f);
            SetRim(meter, 4f);
            GameObject fill = Rounded(b, id + " meter fill", Of(meter), left, new Vector2(4f, 0f), new Vector2(360f, 10f), Color.white, 8f);

            RoundedShape card = Card(b, id + " card", row, Color.white, 20f, 0f);
            AsButton(made, card);
            var view = SceneBuilder.Need<PhoneRowView>(made);
            b.Connect(view, "card", card);
            b.Connect(view, "words", words);
            b.Connect(view, "value", value);
            b.Connect(view, "pill", pill != null ? pill.GetComponent<RoundedShape>() : null);
            b.Connect(view, "picture", picture != null ? picture.GetComponent<RawImage>() : null);
            b.Connect(view, "face", face != null ? face.GetComponent<RawImage>() : null);
            b.Connect(view, "padlock", padlock != null ? padlock.GetComponent<RawImage>() : null);
            b.Connect(view, "meter", meter != null ? meter.GetComponent<RoundedShape>() : null);
            b.Connect(view, "meterFill", fill != null ? fill.GetComponent<RoundedShape>() : null);
            return view;
        }

        /// <summary>A place for one of the pictures in Art/UI/Phone.</summary>
        private static GameObject PhoneDrawing(SceneBuilder b, string id, Transform parent, Vector2 position, float size, Texture2D drawing)
        {
            return Rect(b, id, parent, new Vector2(0f, 0.5f), position, new Vector2(size, size), () =>
            {
                var made = new GameObject("", typeof(RectTransform), typeof(RawImage));
                made.GetComponent<RawImage>().texture = drawing;
                made.GetComponent<RawImage>().raycastTarget = false; // The row itself receives the taps.
                return made;
            });
        }

        /// <summary>The small sign above a door: an icon and a room number. The marker chooses its colours.</summary>
        public static T DoorSign<T>(SceneBuilder b, HotelDirector director, Transform building, string id, Vector3 position, float width = 0.95f) where T : DoorMarker
        {
            const float height = 0.5f;
            const float picture = 36f;
            // The holder keeps the position, because Unity controls the values of a canvas itself.
            Transform holder = b.Group(id, building, position);
            var size = new Vector2(width, height);
            GameObject canvas = b.Ensure(id + " canvas", holder, () => CreateWorldCanvas(size), item => ((RectTransform)item.transform).sizeDelta = size * 100f);
            b.Retire(id + " colour"); // The large signs of older versions.
            GameObject back = Rounded(b, id + " back", Of(canvas), Centre, Vector2.zero, size * 100f, Color.white, 25f);
            SetRim(back, 3f);
            GameObject icon = Icon(b, id + " icon", Of(canvas), new Vector2(0f, 0.5f), new Vector2(10f, 0f), picture, Symbol.Free, false);
            var room = new Vector2(width * 100f - picture - 20f, height * 100f);
            GameObject label = Rect(b, id + " label", Of(canvas), new Vector2(1f, 0.5f), new Vector2(-6f, 0f), room,
                () => CreateText(TextAnchor.MiddleCenter), item => StyleText(item, "", 38, Ink));

            var marker = SceneBuilder.Need<T>(holder != null ? holder.gameObject : null);
            b.Connect(marker, "director", director);
            b.Connect(marker, "canvas", canvas);
            b.Connect(marker, "back", back != null ? back.GetComponent<RoundedShape>() : null);
            b.Connect(marker, "icon", icon != null ? icon.GetComponent<GameIcon>() : null);
            b.Connect(marker, "label", label != null ? label.GetComponent<Text>() : null);
            return marker;
        }

        private static GameObject CreateWorldCanvas(Vector2 metres)
        {
            // Text is sharper when it is made large and then shrunk, so 100 units are one metre.
            var holder = new GameObject("", typeof(Canvas));
            holder.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var rect = (RectTransform)holder.transform;
            rect.sizeDelta = metres * 100f;
            rect.localScale = Vector3.one * 0.01f;
            return holder;
        }

        /// <summary>A box in the style of Jiliani's screens: one colour, a dark line around it and a little more line below.</summary>
        private static GameObject CardBox(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, float radius, Vector2? pivot = null)
        {
            // With its own pivot, the edge on that side stays where it is when the game changes the width.
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateShape<RoundedShape>(false), item => ((RectTransform)item.transform).pivot = pivot ?? anchor);
            if (made == null) return null;
            made.GetComponent<RoundedShape>().color = Cream;
            made.GetComponent<RoundedShape>().Set(radius);
            SetRim(made, RimWidth, 4f);
            return made;
        }

        /// <summary>The same, as large as what it lies in, and below everything else there.</summary>
        private static RoundedShape Card(SceneBuilder b, string id, Transform parent, Color colour, float radius, float below)
        {
            GameObject made = Stretch(b, id, parent, () => CreateShape<RoundedShape>(false));
            if (made == null) return null;
            made.transform.SetAsFirstSibling();
            var shape = made.GetComponent<RoundedShape>();
            shape.color = colour;
            shape.Set(radius);
            shape.SetRim(RimWidth, Ink, below);
            return shape;
        }

        private static void SetRim(GameObject box, float width, float below = 0f)
        {
            if (box != null) box.GetComponent<RoundedShape>().SetRim(width, Ink, below);
        }

        /// <summary>A button with a card. In older scenes it had a picture, which is still there to receive the taps.</summary>
        private static Button CardButton(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color colour, float radius, float below = 8f,
            float wordsEnd = 0f, int fontSize = WordSize)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateImage(Color.clear), MakeClear);
            GameObject words = Stretch(b, id + " text", Of(made), () => CreateShadowedText(TextAnchor.MiddleCenter), item =>
            {
                StyleText(item, "", fontSize, Ink);
                ((RectTransform)item.transform).offsetMax = new Vector2(-wordsEnd, 0f); // A picture can stand there.
            });
            SetLetters(words, Headline);
            return AsButton(made, Card(b, id + " card", Of(made), colour, radius, below));
        }

        /// <summary>A round button with a cross, over the upper right corner of a panel. The finger may miss the circle a little.</summary>
        private static Button CrossButton(SceneBuilder b, string id, Transform panel)
        {
            GameObject made = Rect(b, id, panel, TopRight, new Vector2(28f, 28f), new Vector2(120f, 120f), () => CreateImage(Color.clear), MakeClear);
            GameObject circle = Rounded(b, id + " circle", Of(made), Centre, Vector2.zero, new Vector2(84f, 84f), Coral, 42f);
            SetRim(circle, 5f);
            foreach (int turn in new[] { 45, -45 })
            {
                GameObject line = Rounded(b, id + (turn > 0 ? " line 1" : " line 2"), Of(circle), Centre, Vector2.zero, new Vector2(46f, 9f), Ink, 4.5f);
                if (line != null) line.transform.localRotation = Quaternion.Euler(0f, 0f, turn);
            }
            return AsButton(made, circle != null ? circle.GetComponent<RoundedShape>() : null);
        }

        /// <summary>Lets the card show whether the button is pressed.</summary>
        private static Button AsButton(GameObject made, RoundedShape card)
        {
            var button = SceneBuilder.Need<Button>(made);
            if (button == null || card == null) return button;
            button.targetGraphic = card;
            ColorBlock colours = button.colors;
            colours.disabledColor = Color.white; // Unity would make it half transparent. ButtonLook gives it another colour instead.
            button.colors = colours;
            return button;
        }

        private static void MakeClear(GameObject item)
        {
            var image = item.GetComponent<Image>();
            image.color = Color.clear;
            image.sprite = null;
        }

        /// <summary>Dark words on a card. The game fills them in.</summary>
        private static Text CardWords(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, int fontSize, string font, TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            Text made = Label(b, id, parent, anchor, position, size, fontSize, alignment, Ink);
            SetLetters(ObjectOf(made), font);
            return made;
        }

        private static void SetLetters(GameObject words, string font)
        {
            if (words == null) return;
            var text = words.GetComponent<Text>();
            var letters = AssetDatabase.LoadAssetAtPath<Font>($"{FontFolder}/{font}.ttf");
            if (letters != null) text.font = letters;
            // These fonts have much air above and below the letters. Without this, Unity would hide a line that fits.
            text.verticalOverflow = VerticalWrapMode.Overflow;
            NoEdge(words);
        }

        private static GameObject CardIcon(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, float size, Symbol kind)
        {
            GameObject made = Icon(b, id, parent, anchor, position, size, kind, false);
            if (made == null) return null;
            NoEdge(made);
            Recolour(made, Ink);
            return made;
        }

        /// <summary>The dark edge and the shadow of older scenes are only for white letters in front of the world.</summary>
        private static void NoEdge(GameObject item)
        {
            foreach (Shadow edge in item.GetComponents<Shadow>()) edge.enabled = false;
        }

        private static GameObject ObjectOf(Component item) => item != null ? item.gameObject : null;

        private static Transform Of(Component item) => item != null ? item.transform : null;

        /// <summary>A card behind words. In older scenes it was a picture, which stays there without a colour and can receive the taps.</summary>
        private static GameObject NoteCard(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, bool touchable = false)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateImage(Color.clear, touchable), MakeClear);
            Card(b, id + " card", Of(made), Cream, 26f, 4f);
            return made;
        }

        /// <summary>Round corners, and a new colour for a box that still has one of the dark colours of older versions.</summary>
        private static void RecolourBox(GameObject item, Color colour)
        {
            var image = item.GetComponent<Image>();
            if (image.color == Dark || image.color == DarkPanel || image.color == OldGlass) image.color = colour;
            if (image.sprite != null) return;
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 0.35f; // The corners of this small picture are three times as large then.
        }

        /// <summary>Letters without a box. A dark edge keeps them readable in front of the sky and of a white wall.</summary>
        private static Text Information(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, int fontSize)
        {
            Text made = Label(b, id, parent, anchor, position, size, fontSize, TextAnchor.MiddleLeft);
            if (made == null) return null;
            made.alignment = TextAnchor.MiddleLeft; // Some were on the other side in older scenes.
            AddEdge(made.gameObject);
            return made;
        }

        private static void AddEdge(GameObject item)
        {
            if (item.GetComponent<Outline>() != null) return;
            var edge = SceneBuilder.Need<Outline>(item);
            edge.effectColor = new Color(0f, 0f, 0f, 0.8f);
            edge.effectDistance = new Vector2(2.5f, -2.5f);
        }

        private static GameObject Icon(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, float size, Symbol kind, bool hasEdge = true)
        {
            GameObject made = Rect(b, id, parent, anchor, position, new Vector2(size, size), () => CreateShape<GameIcon>(false));
            if (made == null) return null;
            var icon = made.GetComponent<GameIcon>();
            icon.Show(kind);
            b.Connect(icon, "replacements", NeighbourhoodGenerator.Data<IconSet>("IconSet"));
            if (hasEdge) AddEdge(made);
            return made;
        }

        private static void Recolour(GameObject icon, Color colour)
        {
            if (icon != null) icon.GetComponent<GameIcon>().color = colour;
        }

        /// <summary>A picture in the middle of a button instead of words.</summary>
        private static GameObject IconOn(SceneBuilder b, Button button, Symbol kind)
        {
            if (button == null) return null;
            float size = 0.6f * ((RectTransform)button.transform).sizeDelta.y;
            return Icon(b, button.name + " icon", button.transform, Centre, Vector2.zero, size, kind, false);
        }

        /// <summary>A screen that covers the whole game, in the colour of the phone's wallpaper.</summary>
        private static GameObject WholeScreen(SceneBuilder b, string id, Transform parent)
        {
            return Stretch(b, id, parent, () => CreateImage(PhoneWallpaper), item => item.GetComponent<Image>().color = PhoneWallpaper);
        }

        /// <summary>Jiliani's two owners side by side. Without their pictures there is nothing to choose, so the game doesn't ask.</summary>
        private static void BuildOwnerChoice(SceneBuilder b, GameObject canvas, GameObject naming, HotelDirector director, OwnerController owner,
            HotelNameScreen nameScreen, TitleScreen titleScreen)
        {
            Texture[] portraits = NeighbourhoodGenerator.OwnerModels.Select(file => AssetDatabase.LoadAssetAtPath<Texture>($"{NeighbourhoodGenerator.CharacterFolder}/{file}_Portrait.png")).ToArray();
            if (naming == null || portraits.Any(portrait => portrait == null) || !NeighbourhoodGenerator.HasOwnerModels) return;

            GameObject overlay = WholeScreen(b, "Owner screen", naming.transform.parent);
            Text title = CardWords(b, "Owner title", Of(overlay), Centre, new Vector2(0f, 430f), new Vector2(1500f, 80f), 64, Headline, TextAnchor.MiddleCenter);
            var pictures = new Object[portraits.Length];
            var labels = new Object[portraits.Length];
            var frames = new Object[portraits.Length];
            for (int i = 0; i < portraits.Length; i++)
            {
                string id = "Owner look " + (i + 1);
                float x = i == 0 ? -260f : 260f;
                Texture portrait = portraits[i];
                GameObject frame = Rect(b, id + " frame", Of(overlay), Centre, new Vector2(x, 100f), new Vector2(312f, 572f), () => CreateImage(Color.clear, false), MakeClear);
                Card(b, id + " frame card", Of(frame), Yellow, 40f, 0f);
                GameObject back = Rounded(b, id + " back", Of(overlay), Centre, new Vector2(x, 100f), new Vector2(280f, 540f), PortraitBack, 26f);
                SetRim(back, RimWidth);
                GameObject picture = Rect(b, id + " picture", Of(overlay), Centre, new Vector2(x, 100f), new Vector2(260f, 520f),
                    () => new GameObject("", typeof(RectTransform), typeof(RawImage)), item => item.GetComponent<RawImage>().texture = portrait);
                // New objects come last. These belong below the picture, and the frame below both.
                if (back != null) back.transform.SetAsFirstSibling();
                if (frame != null) frame.transform.SetAsFirstSibling();
                frames[i] = frame;
                pictures[i] = SceneBuilder.Need<Button>(picture);
                labels[i] = CardButton(b, id + " button", Of(overlay), Centre, new Vector2(x, -250f), new Vector2(400f, ButtonHeight), Color.white, 26f);
            }
            Button start = CardButton(b, "Owner start button", Of(overlay), Centre, new Vector2(0f, -388f), new Vector2(560f, ButtonHeight), Coral, 26f);

            var screen = SceneBuilder.Need<OwnerChoiceScreen>(canvas);
            b.Connect(screen, "director", director);
            b.Connect(screen, "owner", owner);
            b.Connect(screen, "overlay", overlay);
            b.Connect(screen, "title", title);
            b.Connect(screen, "pictures", pictures);
            b.Connect(screen, "labels", labels);
            b.Connect(screen, "frames", frames);
            b.Connect(screen, "startButton", start);
            b.Connect(screen, "nameScreen", nameScreen);
            b.Connect(titleScreen, "ownerScreen", screen);
        }

        /// <summary>An invisible button over something that is already on the screen.</summary>
        private static Button TapArea(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            return SceneBuilder.Need<Button>(Rect(b, id, parent, anchor, position, size, () => CreateImage(Color.clear)));
        }

        /// <summary>Boxes with a picture and a number, for the storage and for what the owner carries.</summary>
        private static ItemTiles Items(SceneBuilder b, string id, Transform card, Vector2 position, float width, int count)
        {
            GameObject list = Rect(b, id, card, TopLeft, position, new Vector2(width, 56f), CreateEmpty);
            if (list == null) return null;
            var backs = new Object[count];
            var icons = new Object[count];
            var names = new Object[count];
            var amounts = new Object[count];
            for (int i = 0; i < count; i++)
            {
                string row = id + " " + (i + 1);
                GameObject back = Rounded(b, row, Of(list), TopLeft, new Vector2(0f, -66f * i), new Vector2(width, 56f), Light, 16f);
                if (back == null) continue;
                GameObject icon = CardIcon(b, row + " icon", Of(back), new Vector2(0f, 0.5f), new Vector2(10f, 0f), 46f, Symbol.Sheet);
                backs[i] = back.GetComponent<RoundedShape>();
                icons[i] = icon != null ? icon.GetComponent<GameIcon>() : null;
                names[i] = CardWords(b, row + " name", Of(back), new Vector2(0f, 0.5f), new Vector2(66f, 0f), new Vector2(300f, 56f), WordSize, Plain);
                amounts[i] = CardWords(b, row + " amount", Of(back), new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(140f, 56f), WordSize, Headline, TextAnchor.MiddleRight);
            }
            foreach (Text words in names.Concat(amounts).OfType<Text>()) words.horizontalOverflow = HorizontalWrapMode.Overflow; // Always one line.
            var items = SceneBuilder.Need<ItemTiles>(list);
            b.Connect(items, "backs", backs);
            b.Connect(items, "icons", icons);
            b.Connect(items, "names", names);
            b.Connect(items, "amounts", amounts);
            return items;
        }

        private static GameObject CreateRing()
        {
            GameObject holder = CreateImage(Color.white, false);
            var image = holder.GetComponent<Image>();
            // Unity's own round button picture. An image without a picture can't be filled part of the way.
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Radial360;
            image.fillAmount = 0f;
            return holder;
        }

        private static Transform Of(GameObject item) => item != null ? item.transform : null;

        /// <summary>Writing on a sign in the world. It is readable from the south, where the camera starts.</summary>
        public static void SignText(SceneBuilder b, string id, Transform sign, Vector2 metres, string words, float letterHeight, Color colour)
        {
            GameObject canvas = b.Ensure(id, sign, () => CreateWorldCanvas(metres), item => { });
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
            Vector2 size, int fontSize, TextAnchor alignment, Color? colour = null)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateShadowedText(alignment), item => StyleText(item, "", fontSize, colour ?? Color.white));
            if (made == null) return null;
            var text = made.GetComponent<Text>();
            if (!colour.HasValue) return text;
            text.alignment = alignment;
            made.GetComponent<Shadow>().enabled = false; // It is only for white letters.
            return text;
        }

        /// <summary>A white box to type in. On a phone, tapping it opens the keyboard.</summary>
        private static InputField MakeInputField(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            // Not inside the box, because Unity draws the line where you type below everything in there.
            GameObject back = Rounded(b, id + " back", parent, anchor, position, size, Color.white, 26f);
            SetRim(back, RimWidth);
            if (back != null) back.transform.SetAsFirstSibling();
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateImage(Color.clear), MakeClear);
            GameObject words = Stretch(b, id + " text", Of(made), () => CreateText(TextAnchor.MiddleCenter), item => StyleText(item, "", 56, Ink));
            SetLetters(words, Headline);
            var field = SceneBuilder.Need<InputField>(made);
            b.Connect(field, "m_TextComponent", words != null ? words.GetComponent<Text>() : null);
            return field;
        }

        private static Button MakeButton(SceneBuilder b, string id, Transform parent, Vector2 anchor, Vector2 position,
            Vector2 size, Color colour)
        {
            GameObject made = Rect(b, id, parent, anchor, position, size, () => CreateImage(colour), item => RecolourBox(item, colour));
            Stretch(b, id + " text", Of(made), () => CreateShadowedText(TextAnchor.MiddleCenter),
                item => StyleText(item, "", WordSize, Color.white));
            return SceneBuilder.Need<Button>(made);
        }
    }
}
