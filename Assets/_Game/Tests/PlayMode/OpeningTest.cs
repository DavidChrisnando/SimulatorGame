#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace HotelJuragan.Tests
{
    /// <summary>Plays the game in the real scene: walks to each place and uses the action button and answers.</summary>
    public sealed class OpeningTest
    {
        private OwnerController owner;
        private OwnerInteractor interactor;
        private ChoicePanel panel;
        private HotelGame game;

        private IEnumerator Load()
        {
            yield return TestScene.LoadNewGame();
            FindParts();
        }

        private void FindParts()
        {
            owner = UnityEngine.Object.FindFirstObjectByType<OwnerController>();
            interactor = owner.GetComponent<OwnerInteractor>();
            panel = UnityEngine.Object.FindFirstObjectByType<ChoicePanel>();
            game = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Game;
        }

        [UnityTest]
        public IEnumerator TidyTheLandBuildTheRoomAndOpen()
        {
            yield return Load();
            var arrow = UnityEngine.Object.FindFirstObjectByType<GoalArrow>();
            Assert.AreEqual("Tidy land spot", arrow.Target.name);
            Assert.AreEqual(5000000, game.Wallet.Balance);
            Assert.IsNull(GameObject.Find("Pak RT body"), "Nobody has to be spoken to first.");
            Assert.IsNull(GameObject.Find("Sale sign"), "The land belongs to the family.");

            yield return WalkTo(new Vector3(0f, 0f, 5.2f));
            yield return Press();
            Assert.IsTrue(game.IsLandTidy, "One tap is enough.");
            Assert.AreEqual("Kamar 1 spot", arrow.Target.name);

            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Buy();
            Assert.AreEqual(RoomState.Building, game.Rooms[0].State);
            Assert.IsNull(arrow.Target, "There is nowhere to go while the workers are busy.");
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            Assert.IsNotNull(GameObject.Find("Kamar 1 finished"));
            Assert.IsNull(GameObject.Find("Plot rubbish"));

            owner.TouchMove = Vector2.up;
            yield return new WaitForSeconds(1f);
            Assert.Less(owner.transform.position.z, 11f, "The door should stop the owner.");

            yield return WalkTo(new Vector3(0f, 0f, 5f));
            yield return Press();
            Assert.IsTrue(panel.IsOpen, "The player chooses a sign.");
            Assert.IsFalse(game.IsOpen);
            Assert.IsFalse(owner.ControlsEnabled);
            panel.Choose(1);
            Assert.IsNotNull(GameObject.Find("Business sign board wood"), "The sign hangs there to look at.");
            Assert.IsTrue(panel.IsOpen);
            Assert.IsFalse(game.IsOpen, "Nothing is decided yet.");
            panel.Choose(3);
            Assert.IsFalse(panel.IsOpen);
            Assert.IsTrue(game.IsOpen);
            Assert.AreEqual(1, game.SignStyle);
            Assert.IsNotNull(GameObject.Find("Business sign board wood"));
            Assert.IsNull(GameObject.Find("Business sign board"), "Only the chosen board hangs there.");
            Assert.AreEqual(1000000, game.Wallet.Balance);
            Assert.IsNull(arrow.Target, "The first guest hasn't arrived yet.");
        }

        [UnityTest]
        [Timeout(90000)]
        public IEnumerator PakRtGoesHomeAndComesBackWithNews()
        {
            yield return Load();
            var pakRt = UnityEngine.Object.FindFirstObjectByType<PakRtSpot>();
            Assert.AreEqual("", pakRt.ActionLabel);
            Assert.IsNull(GameObject.Find("Pak RT body"), "He is at home.");
            game.TidyLand();

            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            yield return WaitFor(() => game.GuestAtTable != null, 40f, "the first guest");
            Assert.IsNull(GameObject.Find("Pak RT body"), "He doesn't come before the first guest has paid.");
            game.AnswerQuestion();
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment(); // He congratulates, and tells what sells well in this street.
            yield return WaitFor(() => pakRt.ActionLabel != "", 10f, "Pak RT to come");
            Assert.AreEqual("Bicara", pakRt.ActionLabel);
            yield return WaitFor(() => GameObject.Find("Pak RT body") == null, 25f, "Pak RT to leave again");

            SaveFile.Write(game.ToSave());
            yield return Reopen();
            yield return null;
            Assert.IsNull(GameObject.Find("Pak RT body"), "He isn't there in a saved game either.");
        }

        [UnityTest]
        public IEnumerator TheToiletIsFixedAtItsDoor()
        {
            yield return Load();
            Assert.IsNull(GameObject.Find("Toilet"), "The toilet comes with Kamar 1.");
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            game.TidyLand();
            director.Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            Assert.IsNotNull(GameObject.Find("Toilet"));
            Assert.IsNull(GameObject.Find("Toilet marker canvas"), "There is no sign while everything is fine.");
            game.OpenBusiness();

            // Problems need many days, so the saved game gets one.
            yield return null;
            SaveData save = game.ToSave();
            save.toiletProblem = ToiletProblem.NoPaper;
            save.toiletStartedAt = save.minute;
            // Everything of the old scene is switched off first, so it can't write over this save.
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().enabled = false;
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            FindParts();
            UnityEngine.Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;

            Assert.AreEqual(ToiletProblem.NoPaper, game.Toilet.Problem);
            Assert.IsNotNull(GameObject.Find("Toilet marker canvas"));
            int papers = game.Stock.AmountOf(StockItem.Paper);
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-2.5f, 0f, 7f));
            HideWhenBlocking roof = GameObject.Find("Bathroom roof").GetComponent<HideWhenBlocking>();
            Assert.IsFalse(roof.IsHidden, "The bathroom has a roof.");
            yield return WalkTo(GameObject.Find("Toilet spot").transform.position);
            yield return null;
            Assert.IsNull(GameObject.Find("Toilet").GetComponentInParent<HideWhenBlocking>(), "The bathroom stays visible when the owner is near.");
            Assert.IsTrue(roof.IsHidden, "Its roof lifts off, so the player sees the inside.");
            foreach (string house in new[] { "Warung Bu Sri", "Pak RT house" })
            {
                Assert.IsNull(GameObject.Find(house).GetComponent<HideWhenBlocking>(), house + " stays in sight.");
            }
            interactor.PressButton();
            yield return WaitFor(() => game.Toilet.Problem == ToiletProblem.None, 5f, "the toilet to be fixed");
            interactor.ReleaseButton();
            Assert.AreEqual(papers - 1, game.Stock.AmountOf(StockItem.Paper));
            Assert.IsNull(GameObject.Find("Toilet marker canvas"));

            var path = new UnityEngine.AI.NavMeshPath();
            foreach (string place in new[] { "Point toilet inside", "Point toilet seat", "Point toilet shower" })
            {
                Vector3 to = GameObject.Find(place).transform.position;
                UnityEngine.AI.NavMesh.CalculatePath(GameObject.Find("Point toilet").transform.position, to, UnityEngine.AI.NavMesh.AllAreas, path);
                Assert.AreEqual(UnityEngine.AI.NavMeshPathStatus.PathComplete, path.status, "Guests can walk to " + place);
                Assert.Less(Vector3.Distance(path.corners.Last(), to), 0.15f, "The way ends at " + place);
            }

            var fixtures = UnityEngine.Object.FindFirstObjectByType<BathroomFixtures>();
            yield return WalkTo(fixtures.transform.TransformPoint(new Vector3(0.85f, 0f, 0f)));
            Assert.AreEqual("Cuci Tangan", interactor.Current.ActionLabel);
            interactor.PressButton();
            yield return null;
            yield return null;
            interactor.ReleaseButton();
            Assert.IsTrue(fixtures.IsUsed(BathroomUse.Sink));
            Assert.IsNotNull(GameObject.Find("Bathroom tap drop 1"), "The water runs.");
            yield return WaitFor(() => !fixtures.IsUsed(BathroomUse.Sink), 5f, "clean hands");
            yield return null;
            Assert.IsNull(GameObject.Find("Bathroom tap drop 1"));
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheLewatiHintOnlyShowsWithItsButton()
        {
            yield return Load();
            Text words = WordsOf("Guest speech");
            string hint = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Texts.Get("hint.skip");
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();

            yield return WaitFor(() =>
            {
                Assert.AreNotEqual(hint, words.text, "The first guest is on the way, so there is nothing to skip.");
                return game.GuestAtTable != null;
            }, 40f, "the guest to reach the table");
            game.AnswerQuestion();
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            yield return WaitFor(() => words.text == hint, 40f, "the hint during the first stay");
            Assert.IsNotNull(GameObject.Find("Skip button"), "The hint needs its button.");

            game.StartSkipping();
            yield return null;
            yield return null;
            Assert.AreNotEqual(hint, words.text, "The hint goes as soon as the time runs fast.");
        }

        [UnityTest]
        public IEnumerator LewatiStopsForTheTaxNewsUntilThePlayerPressesItAgain()
        {
            yield return Load();
            game.AddTestMoney(5000000);
            game.TidyLand();
            for (int i = 0; i < 4; i++)
            {
                if (i == 1) game.OpenBusiness();
                Room room = game.Rooms[i == 0 ? 0 : 1];
                game.StartBuilding(room);
                game.FinishBuilding(room);
            }
            game.AddTestStays(12);
            yield return null;
            SaveData save = game.ToSave();
            long newsAt = GameClock.StartOfDay(8) + 9 * 60 + 30;
            save.minute = newsAt - 25;
            save.firstTaxDay = 15;
            save.plannedDay = 8; // And nobody comes today.
            save.visitors.Clear();
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            FindParts();
            UnityEngine.Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
            Assert.IsTrue(game.StartSkipping());
            yield return WaitFor(() => game.Clock.Minute >= newsAt, 5f, "the news");
            Assert.AreEqual(newsAt, game.Clock.Minute);
            yield return new WaitForSeconds(3f); // With Lewati this would be three hours.
            Assert.LessOrEqual(game.Clock.Minute, newsAt + 8, "The time goes at its normal speed again.");
            Assert.IsNotNull(GameObject.Find("Skip button"));
        }

        [UnityTest]
        public IEnumerator PayingTheTaxIsSaidEvenWhenOtherWordsWait()
        {
            yield return Load();
            game.AddTestMoney(5000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(12);
            yield return null;
            SaveData save = game.ToSave();
            save.transactions.Add(new Transaction { id = 100, kind = TransactionKind.RoomPayment, amount = 1000000, minute = GameClock.StartOfDay(3) });
            save.balance += 1000000;
            save.minute = GameClock.StartOfDay(8) + 10 * 60 - 1;
            save.firstTaxDay = 8;
            save.plannedDay = 8; // And nobody comes today.
            save.visitors.Clear();
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            FindParts();
            UnityEngine.Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;

            var screen = UnityEngine.Object.FindFirstObjectByType<GameScreen>();
            for (int i = 1; i <= 5; i++) screen.SendMessage("ShowWords", "Small news " + i);
            long paid = 0;
            game.TaxPaid += amount => paid = amount;
            game.PassTime(2);
            Assert.AreEqual(50000, paid);
            string expected = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Texts.Get("tax.paid", Rupiah.Format(paid));
            yield return WaitFor(() => WordsOf("Guest speech").text == expected, 15f, "the words about the tax");
        }

        [UnityTest]
        public IEnumerator TheButtonDoesNotJumpBetweenTwoSpots()
        {
            yield return Load();
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(3);
            ActionSpot room = GameObject.Find("Kamar 1 spot").GetComponent<ActionSpot>();
            ActionSpot storage = GameObject.Find("Storage spot").GetComponent<ActionSpot>();
            Vector3 PartWay(float part) => Vector3.Lerp(room.transform.position, storage.transform.position, part);

            Assert.AreSame(storage, ActionSpot.Closest(PartWay(0.55f), null));
            Assert.AreSame(room, ActionSpot.Closest(PartWay(0.55f), room), "Hardly closer, so nothing changes yet.");
            Assert.AreSame(storage, ActionSpot.Closest(PartWay(0.9f), room));
            Assert.AreSame(storage, ActionSpot.Closest(PartWay(0.45f), storage));
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheScreenShowsOneMessageAtATime()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            MoveTo(new Vector3(-4f, 0.1f, 9.5f)); // At the door of Kamar 1, where its panel shows.
            bool sawPanel = false;
            for (float time = 0f; time < 12f; time += Time.deltaTime)
            {
                yield return null;
                bool panelShows = GameObject.Find("Info panel") != null;
                sawPanel |= panelShows;
                int messages = new[] { "Speech strip", "Info panel", "Choice panel" }.Count(name => GameObject.Find(name) != null);
                Assert.LessOrEqual(messages, 1, "Two messages are on the screen.");
            }
            Assert.IsTrue(sawPanel, "The door tells about its room.");
        }

        [UnityTest]
        public IEnumerator ThePhoneCoversTheInformationAndTheGoalLeavesTheHotelsNameFree()
        {
            yield return Load();
            Transform safe = GameObject.Find("Safe area").transform;
            int phone = safe.Find("Phone").GetSiblingIndex();
            foreach (string item in new[] { "Money", "Money card", "Clock", "Clock card", "Rooms card", "Order note", "Room count", "Room count icon", "Rating", "Rating icon", "Goal strip", "Speech strip", "Pause button" })
            {
                Assert.Less(safe.Find(item).GetSiblingIndex(), phone, item + " would be drawn on top of the phone.");
            }

            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            MoveTo(new Vector3(0f, 0.1f, 0f));
            yield return new WaitForSeconds(1.5f); // Until the camera stands still.
            Transform name = GameObject.Find("Business sign face").transform;
            float top = Camera.main.WorldToViewportPoint(name.position + Vector3.up * 0.2f).y;
            const float threeLines = 1f - (18f + 158f) / 1080f; // Where a goal of three lines ends at 16:9.
            Assert.Less(top, threeLines, "The goal covers the name of the hotel at the gate.");

            var screen = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            screen.Open();
            yield return null;
            yield return null;
            var strip = (RectTransform)safe.Find("Speech strip");
            Rect home = OnScreen((RectTransform)GameObject.Find("Phone home").transform, null);
            Assert.IsFalse(OnScreen(strip, null).Overlaps(home), "A message runs under the phone.");
            Assert.Greater(OnScreen(strip, null).xMin, 0f, "The message leaves the screen.");
            screen.OpenApp(PhonePage.History);
            yield return null;
            yield return null;
            Assert.IsFalse(strip.gameObject.activeSelf, "It would stick out below an open app.");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheOwnerAndTheSignAreBothVisibleWhileThePlayerChoosesASign()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            Transform face = GameObject.Find("Business sign face").transform;
            var turning = UnityEngine.Object.FindFirstObjectByType<FollowCamera>();
            // The board, a little wider and higher. The text hangs just in front of it.
            var board = new Bounds(face.position + Vector3.forward * 0.06f, new Vector3(3.8f, 0.9f, 0.2f));
            foreach (float z in new[] { 2.4f, 4.6f, 5.4f })
            {
                MoveTo(new Vector3(z > 5f ? 1.5f : 0f, 0.1f, z)); // Once from the side of the gate, behind the fence.
                turning.Rotate(z > 5f ? 150f : 0f);
                yield return new WaitForSeconds(0.5f);
                UnityEngine.Object.FindFirstObjectByType<HotelDirector>().ChooseSign();
                yield return new WaitForSeconds(3f); // Until the owner stands before the sign and the camera stands still.
                Assert.IsTrue(panel.IsOpen);
                Vector3 eye = Camera.main.transform.position;
                foreach (float height in new[] { 0.2f, 1f, 1.8f })
                {
                    Vector3 part = owner.transform.position + Vector3.up * height;
                    bool isCovered = board.IntersectRay(new Ray(eye, part - eye), out float metres) && metres < Vector3.Distance(eye, part);
                    Assert.IsFalse(isCovered, $"The sign covers the owner at {height} m, from {z}.");
                }
                Rect frame = OnScreen((RectTransform)GameObject.Find("Choice panel").transform, null);
                Assert.Less(Camera.main.WorldToScreenPoint(owner.transform.position + Vector3.right * 0.4f).x, frame.xMin, "The panel covers the owner at " + z);
                Assert.Less(Camera.main.WorldToScreenPoint(face.position + Vector3.right * 1.9f).x, frame.xMin, "The panel covers the sign at " + z);
                Assert.Less(Camera.main.WorldToViewportPoint(face.position + Vector3.up * 0.4f).y, 0.92f, "The sign is too high at " + z);
                Assert.IsTrue(face.GetComponentInChildren<Canvas>().enabled, "The sign is hidden at " + z);
            }
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheOwnerCleansInsideTheRoomAndComesOutAgain()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            SaveData save = game.ToSave();
            save.rooms[0].state = RoomState.Dirty;
            save.towelsInHands = 2;
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            var door = new Vector3(-4f, 0.1f, 9.5f);
            MoveTo(door);
            yield return null;
            yield return null;
            Transform room = GameObject.Find("Kamar 1").transform;
            var controller = owner.GetComponent<OwnerController>();
            WalkMotion motion = WalkMotion.Of(controller);
            bool IsInside() => room.InverseTransformPoint(owner.transform.position).z > -1.5f;

            Assert.IsTrue(game.StartCleaning(game.Rooms[0]));
            yield return WaitFor(() => IsInside() && motion.Visible == PersonMove.Sweep && HandThings.Shown == 1, 6f, "the owner to sweep inside");
            Assert.AreEqual(game.Rooms[0], game.OwnerRoom, "Going inside isn't walking away.");
            Assert.IsTrue(UnityEngine.Object.FindObjectsByType<RoomRow>(FindObjectsSortMode.None).Any(row => row.Has(room) && row.IsOpen), "The front stays open, so the player can watch.");

            game.CleanRoom(game.Rooms[0]);
            yield return WaitFor(() => !controller.IsSettled, 6f, "the owner to come out");
            Assert.Less(Vector3.Distance(owner.transform.position, door), 0.5f);
            Assert.AreEqual(PersonMove.None, motion.Playing);

            // The player can always walk away in the middle of it.
            save = game.ToSave();
            save.rooms[0].state = RoomState.Dirty;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            MoveTo(door);
            yield return null;
            yield return null;
            controller = owner.GetComponent<OwnerController>();
            Assert.IsTrue(game.StartCleaning(game.Rooms[0]));
            yield return WaitFor(() => IsInsideNow(), 6f, "the owner to go in again");
            controller.TouchMove = Vector2.down;
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(controller.IsSettled);
            Assert.IsFalse(IsInsideNow());
            controller.TouchMove = Vector2.zero;

            bool IsInsideNow() => GameObject.Find("Kamar 1").transform.InverseTransformPoint(owner.transform.position).z > -1.5f;
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheHotelCanBeHeard()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            SaveData save = game.ToSave();
            save.rooms[0].state = RoomState.Dirty;
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            var sounds = UnityEngine.Object.FindFirstObjectByType<GameSounds>();
            MoveTo(new Vector3(-4f, 0.1f, 9.5f));
            yield return null;
            yield return null;
            Assert.IsFalse(sounds.IsSweeping);
            Assert.IsTrue(game.StartCleaning(game.Rooms[0]));
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(sounds.IsSweeping, "The broom.");
            game.CleanRoom(game.Rooms[0]);
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(sounds.IsSweeping);

            Assert.AreEqual(0, sounds.TimesPlayed(SoundKind.Bell));
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 40f, "the first guest");
            Assert.AreEqual(1, sounds.TimesPlayed(SoundKind.Bell), "The bell on the desk.");
            game.AnswerQuestion();
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            Assert.AreEqual(1, sounds.TimesPlayed(SoundKind.Money));

            // Loud, soft, off, and loud again.
            float before = AudioListener.volume;
            Button volume = GameObject.Find("Screen").GetComponentsInChildren<Button>(true).First(button => button.name == "Volume button");
            var heard = new List<float>();
            for (int i = 0; i < 3; i++)
            {
                volume.onClick.Invoke();
                heard.Add(AudioListener.volume);
            }
            CollectionAssert.AreEquivalent(new[] { 1f, 0.4f, 0f }, heard);
            Assert.AreEqual(before, AudioListener.volume);
        }

        /// <summary>The longest things that people say, and the most answers there can be.</summary>
        [UnityTest]
        public IEnumerator AnswersAndSpeechBubblesFitOnTheScreen()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1); // Without a room its card at the top is hidden.
            game.OpenBusiness();
            yield return null;
            GameTexts texts = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Texts;
            var answer = new Choice(texts.Get("assign.room_fan", 8, "Rp120.000"), null);
            var said = Enumerable.Range(0, 4).Select(street => texts.Get("street." + street)).ToList();
            said.Add(texts.Get("sari.greeting", "Rp100.000", "Rp1.250.000"));
            said.Add(texts.Get("return.mother", "1, 3 atau 4"));
            foreach (string words in said)
            {
                foreach (int count in new[] { 1, 4, 5, ChoicePanel.MostChoices })
                {
                    panel.Talk("Bu Ratih \u00b7 2 malam", Portrait.GuestLook1, words, texts.Get("assign.title", texts.Get("length.3")), Enumerable.Repeat(answer, count).ToArray());
                    yield return null;
                    AssertChoicesDontOverlap();
                    Rect answers = OnScreen((RectTransform)GameObject.Find("Choice panel").transform, null);
                    Rect bubble = OnScreen((RectTransform)GameObject.Find("Talk bubble").transform, null);
                    Rect line = OnScreen(WordsOf("Talk words").rectTransform, null);
                    Assert.Less(bubble.xMax, answers.xMin, count + " answers cover: " + words);
                    Assert.IsTrue(bubble.Contains(line.min) && bubble.Contains(line.max), "Outside the bubble: " + words);
                    Assert.LessOrEqual(WordsOf("Talk words").preferredHeight, WordsOf("Talk words").rectTransform.rect.height + 1f, words);
                    Assert.Greater(bubble.yMin, Screen.height * 0.4f, "The bubble hides the people: " + words);
                    Assert.Less(answers.yMax, OnScreen((RectTransform)GameObject.Find("Rooms card").transform, null).yMin, count + " answers are too high.");
                }
            }
            // Offers without a person have their words in the panel, which makes it higher.
            foreach (string words in new[] { texts.Get("upgrade.ask", "Rp12.500.000"), texts.Get("sign.choose_why") })
            {
                panel.Show("Kamar 1", words, answer, answer, answer, answer);
                yield return null;
                Assert.IsNull(GameObject.Find("Talk bubble"), "Nobody says this.");
                AssertChoicesDontOverlap();
                Assert.Less(OnScreen((RectTransform)GameObject.Find("Choice panel").transform, null).yMax, OnScreen((RectTransform)GameObject.Find("Rooms card").transform, null).yMin, words);
            }
        }

        [UnityTest]
        public IEnumerator HintsAndStreetLinesFit()
        {
            yield return Load();
            GameTexts texts = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Texts;
            Text speech = WordsOf("Guest speech");
            speech.text = texts.Get("pakrt.name") + ": \"" + texts.Get("pakrt.welcome") + "\"";
            Assert.LessOrEqual(speech.preferredHeight, speech.rectTransform.rect.height, "Pak RT's first words");
            foreach (string id in new[] { "hint.walk_touch", "hint.walk_keys", "hint.skip" })
            {
                speech.text = texts.Get(id);
                Assert.LessOrEqual(speech.preferredWidth, speech.rectTransform.rect.width, id + " should fit on one line.");
            }

            for (int street = 0; street <= 3; street++)
            {
                string line = texts.Get("street." + street);
                speech.text = texts.Get("pakrt.name") + ": \"" + line + "\"";
                Assert.LessOrEqual(speech.preferredHeight, speech.rectTransform.rect.height, "Street line " + street + " at the bottom");
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator BreakfastOrdersCanBeMatchedOnceADay()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestMoney(1000000);
            Time.timeScale = 4f;
            yield return HostUntilDirty();
            Assert.IsTrue(game.BuyBreakfastDisplay());
            for (int i = 0; i < 2; i++)
            {
                game.CleanRoom(game.Rooms[0]);
                yield return HostUntilDirty();
            }
            Assert.AreEqual(2, game.Level);

            // One in the morning on the next day, with a guest who paid at 00.02. Played, this would depend on chance.
            yield return null;
            SaveData save = game.ToSave();
            int day = game.Clock.Day + 1;
            save.minute = GameClock.StartOfDay(day) + 60;
            save.plannedDay = day;
            save.visitors.Clear();
            save.rooms[0].state = RoomState.Occupied;
            save.stays.Add(new Stay
            {
                number = save.stays.Max(stay => stay.number) + 1, roomNumber = 1, guestNumber = 1, roomPrice = 75000,
                arrivedAt = GameClock.StartOfDay(day) - 60, paidAt = GameClock.StartOfDay(day) + 2, checkOutAt = GameClock.StartOfDay(day) + 9 * 60 + 30
            });
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().enabled = false;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            Assert.IsTrue(game.CanServeOrders);

            // The clock runs while walking, but the night is much longer than that.
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-2.5f, 0f, 7f));
            yield return WalkTo(GameObject.Find("Breakfast spot").transform.position);
            var orders = UnityEngine.Object.FindFirstObjectByType<BreakfastOrderScreen>();
            orders.Open();
            Assert.IsTrue(orders.IsOpen);
            yield return null; // Nothing can be tapped before it has been drawn once.
            yield return null;
            for (int piece = 1; piece <= 4; piece++)
            {
                Assert.IsNotNull(GameObject.Find($"Order piece {piece} picture").GetComponent<RawImage>().texture, "The picture of piece " + piece);
            }
            long balance = game.Wallet.Balance;
            for (int piece = 0; piece < 4; piece++)
            {
                Assert.AreEqual(0, game.OrdersServed);
                orders.TapPiece(piece);
                orders.TapPlace(1 - orders.PlaceFor(piece)); // The wrong tray changes nothing.
                // A tap in the middle of a tray reaches it, also when it already holds something.
                ClickMiddleOf("Order tray " + (orders.PlaceFor(piece) + 1));
            }
            Assert.AreEqual(1, game.OrdersServed);
            Assert.IsFalse(game.CanServeOrders, "Only once a day.");
            Assert.IsTrue(game.Stays.Last().servedBreakfast);
            Assert.AreEqual(balance, game.Wallet.Balance, "It earns nothing by itself.");
            yield return WaitFor(() => !orders.IsOpen, 3f, "the trays to close");
            Assert.IsTrue(owner.ControlsEnabled);
        }

        private static string TopmostAt(string name)
        {
            TapOn((RectTransform)GameObject.Find(name).transform, out List<RaycastResult> hits);
            return hits[0].gameObject.name;
        }

        /// <summary>A tap in the middle of this, and everything under it. The first one is on top.</summary>
        private static PointerEventData TapOn(RectTransform place, out List<RaycastResult> hits)
        {
            var tap = new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, place.TransformPoint(place.rect.center))
            };
            hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(tap, hits);
            Assert.IsNotEmpty(hits, place.name);
            return tap;
        }

        /// <summary>Clicks where a finger would, so anything on top gets the click instead.</summary>
        private static void ClickMiddleOf(string name)
        {
            var place = (RectTransform)GameObject.Find(name).transform;
            PointerEventData tap = TapOn(place, out List<RaycastResult> hits);
            GameObject hit = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
            Assert.AreEqual(place.gameObject, hit, "The tap landed on " + hits[0].gameObject.name);
            ExecuteEvents.Execute(hit, tap, ExecuteEvents.pointerClickHandler);
        }

        [UnityTest]
        public IEnumerator PhoneHeadersFit()
        {
            yield return Load();
            GameTexts texts = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Texts;
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Skills);
            Text line = WordsOf("Phone clock");
            var headers = new[]
            {
                texts.Get("rating.effect.1"), texts.Get("rating.effect.2"), texts.Get("rating.effect.3"), texts.Get("rating.effect.4"),
                texts.Get("stock.laundry", 20, 20), texts.Get("phone.washing", 6)
            };
            foreach (string header in headers)
            {
                line.text = header;
                Assert.LessOrEqual(line.preferredWidth, line.rectTransform.rect.width, header);
            }
            Text title = WordsOf("Phone title");
            title.text = texts.Get("stock.title");
            Assert.LessOrEqual(title.preferredWidth, title.rectTransform.rect.width, title.text);
        }

        /// <summary>The smallest sizes are explained in ScreenGenerator.</summary>
        [UnityTest]
        public IEnumerator WordsAndButtonsAreLargeEnoughForAPhone()
        {
            yield return Load();
            Transform screen = GameObject.Find("Screen").transform;
            foreach (Text words in screen.GetComponentsInChildren<Text>(true))
            {
                Assert.GreaterOrEqual(words.fontSize, 40, words.name);
            }
            foreach (Button button in screen.GetComponentsInChildren<Button>(true))
            {
                // It is as high as its list, which is empty now. TheScreenOpensThePhoneAndTheTimeCanRunTwiceAsFast measures it.
                if (button.name == "Order note" && !button.gameObject.activeInHierarchy) continue;
                Rect size = ((RectTransform)button.transform).rect;
                Assert.GreaterOrEqual(Mathf.Min(size.width, size.height), 119.9f, button.name);
            }
            foreach (MatchPiece piece in screen.GetComponentsInChildren<MatchPiece>(true))
            {
                Rect size = ((RectTransform)piece.transform).rect;
                Assert.GreaterOrEqual(Mathf.Min(size.width, size.height), 119.9f, piece.name);
            }
        }

        [UnityTest]
        public IEnumerator NothingCoversTheTitleOnThePauseScreen()
        {
            yield return Load();
            Text title = GameObject.Find("Screen").GetComponentsInChildren<Text>(true).First(item => item.name == "Title name");
            Rect words = OnScreen(title.rectTransform, null);
            float width = title.preferredWidth * title.rectTransform.lossyScale.x;
            words = new Rect(words.center.x - width / 2f, words.y, width, words.height);
            var others = new Dictionary<string, Rect>();
            // Also the ones that only show on a phone or while asking.
            foreach (Button button in title.transform.parent.GetComponentsInChildren<Button>(true))
            {
                Rect place = OnScreen((RectTransform)button.transform, null);
                Assert.IsFalse(place.Overlaps(words), button.name + " covers the title.");
                foreach (var other in others) Assert.IsFalse(place.Overlaps(other.Value), button.name + " covers " + other.Key);
                others[button.name] = place;
            }
            Assert.GreaterOrEqual(others.Count, 5);
        }

        private static Text WordsOf(string name) => GameObject.Find(name).GetComponent<Text>();

        [UnityTest]
        public IEnumerator KamarTwoGrowsWithEveryStage()
        {
            yield return Load();
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            game.TidyLand();
            director.Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "Kamar 1 to be finished");
            game.OpenBusiness();
            game.Wallet.AddTestMoney(1000000);

            Room room = game.Rooms[1];
            Assert.IsNull(GameObject.Find("Kamar 2 foundation"));
            yield return BuildStage(director, room);
            Assert.IsNotNull(GameObject.Find("Kamar 2 foundation"));
            Assert.IsNull(GameObject.Find("Kamar 2 bare walls"));
            yield return BuildStage(director, room);
            Assert.IsNotNull(GameObject.Find("Kamar 2 bare walls"));
            Assert.IsFalse(room.IsBuilt);
            yield return BuildStage(director, room);
            Assert.IsTrue(room.IsBuilt);
            Assert.IsNotNull(GameObject.Find("Kamar 2 finished"));
            Assert.IsNull(GameObject.Find("Kamar 2 bare walls"), "The finished room replaces the bare walls.");
        }

        [UnityTest]
        public IEnumerator TheGameSaysClearlyThatAStarIsReady()
        {
            yield return Load();
            PrepareForStar();
            Assert.IsTrue(game.CanAskForStar);
            // The words of the strip can still be from something else that happened in the preparation.
            yield return WaitFor(() => GameObject.Find("Speech strip") != null && WordsOf("Guest speech").text.Contains("Syarat Bintang 1 sudah lengkap"), 60f, "the message about the star");
            Assert.IsNotNull(GameObject.Find("Phone button new"));
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            string mark = $"Phone app {(int)PhoneApp.Level + 1} new";
            Assert.AreEqual("Siap!", GameObject.Find(mark).GetComponentInChildren<Text>().text);
            phone.Close();

            Assert.IsTrue(game.AskForStar());
            foreach (PhoneApp app in game.Apps.ToList()) game.SeeApp(app);
            yield return null;
            Assert.IsNull(GameObject.Find("Phone button new"));
            phone.Open();
            Assert.IsNull(GameObject.Find(mark));
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheFirstStarOpensTheLandAndKamarThreeCanBeReached()
        {
            yield return Load();
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            PrepareForStar();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Fence west"));
            Assert.IsNull(GameObject.Find("Side land open"));
            Assert.IsNull(GameObject.Find("Kamar 3 site"));

            Assert.IsTrue(game.AskForStar());
            yield return null;
            Assert.IsNull(GameObject.Find("Fence west"), "The old fence goes.");
            Assert.IsNotNull(GameObject.Find("Side land open"));
            Assert.IsNotNull(GameObject.Find("Kamar 3 site"));

            Room third = game.Rooms[2];
            for (int stage = 1; stage <= 3; stage++) yield return BuildStage(director, third);
            Assert.IsTrue(third.IsBuilt);
            yield return null;
            Vector3 door = GameObject.Find("Point door 3").transform.position;
            var path = new UnityEngine.AI.NavMeshPath();
            foreach (string from in new[] { "Point door 1", "Point Sari room 2" })
            {
                UnityEngine.AI.NavMesh.CalculatePath(GameObject.Find(from).transform.position, door, UnityEngine.AI.NavMesh.AllAreas, path);
                Assert.AreEqual(UnityEngine.AI.NavMeshPathStatus.PathComplete, path.status, "Guests and Sari can walk to Kamar 3.");
            }

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-2.5f, 0f, 7f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.9f));
            yield return WalkTo(new Vector3(-8f, 0f, 9.7f));

            SaveData save = game.ToSave();
            save.rooms[2].state = RoomState.Dirty; // A room that needs the player shows its sign from far away too.
            SaveFile.Write(save);
            yield return Reopen();
            yield return WalkTo(new Vector3(0f, 0f, 3f)); // Through the gate, and around the canopy.
            yield return WalkTo(new Vector3(-2.5f, 0f, 7f));

            // From every side, the sign of the room stays out from under the goal. It may fade out instead, which takes a moment.
            var turning = UnityEngine.Object.FindFirstObjectByType<FollowCamera>();
            var goal = (RectTransform)GameObject.Find("Goal strip").transform;
            var sign = (RectTransform)GameObject.Find("Kamar 3 marker canvas").transform;
            int timesShown = 0;
            foreach (Vector3 place in new[] { new Vector3(-4f, 0f, 9.9f), new Vector3(-2.5f, 0f, 7f), new Vector3(0f, 0f, 3f), Vector3.zero })
            {
                yield return WalkTo(place);
                owner.TouchMove = Vector2.zero;
                yield return new WaitForSeconds(0.5f);
                for (int i = 0; i < 24; i++)
                {
                    turning.Rotate(15f);
                    yield return new WaitForSeconds(0.35f);
                    if (!IsShown(sign.GetComponent<Canvas>())) continue;
                    timesShown++;
                    Assert.IsFalse(OnScreen(goal, null).Overlaps(OnScreen(sign, Camera.main)), $"The goal covers the sign from {place}, turned {turning.Turn}.");
                }
            }

            Assert.Greater(timesShown, 10, "The sign only fades out when something is in its way.");

            // Where a new player starts, looking at the hotel, every room can be told apart. Most telling at 16:9.
            turning.FaceNorth();
            yield return new WaitForSeconds(0.5f);
            foreach (int number in new[] { 1, 2 })
            {
                var other = (RectTransform)GameObject.Find($"Kamar {number} marker canvas").transform;
                if (!IsShown(sign.GetComponent<Canvas>()) || !IsShown(other.GetComponent<Canvas>())) continue;
                Assert.IsFalse(OnScreen(other, Camera.main).Overlaps(OnScreen(sign, Camera.main)), $"The signs of Kamar {number} and Kamar 3 overlap.");
            }
        }

        /// <summary>Two rooms with everything that the first star asks for.</summary>
        private void PrepareForStar()
        {
            game.AddTestMoney(12000000);
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            FinishRoom(2);
            game.AddTestStays(12);
            foreach (Room room in game.Rooms.Take(2))
            {
                game.BuyMattress(room);
                game.BuyFan(room);
            }
            game.BuyBreakfastDisplay();
            game.BuyCanopy();
        }

        private void FinishRoom(int number)
        {
            Room room = game.Rooms[number - 1];
            while (!room.IsBuilt)
            {
                Assert.IsTrue(game.StartBuilding(room), "Kamar " + number);
                game.FinishBuilding(room);
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator KamarFourStandsOnLandThatThePlayerBuysAtTheFence()
        {
            yield return Load();
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            PrepareForStar();
            game.AskForStar();
            yield return null;
            Assert.IsNull(GameObject.Find("West land sign"), "Not before three rooms are open.");
            FinishRoom(3);
            yield return null;
            Assert.IsNotNull(GameObject.Find("West land sign"));
            Assert.IsNotNull(GameObject.Find("Side fence west"));
            Assert.IsNull(GameObject.Find("Kamar 4 site"));

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-2.5f, 0f, 7f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.9f));
            yield return WalkTo(new Vector3(-9.6f, 0f, 9.6f));
            yield return Buy();
            Assert.IsTrue(game.HasWestLand);
            yield return null;
            Assert.IsNull(GameObject.Find("Side fence west"));
            Assert.IsNull(GameObject.Find("West land sign"));
            Assert.IsNotNull(GameObject.Find("West land open"));
            Assert.IsNotNull(GameObject.Find("Kamar 4 site"));

            Room fourth = game.Rooms[3];
            yield return BuildStage(director, fourth);
            Assert.IsNotNull(GameObject.Find("Kamar 4 foundation"));
            yield return BuildStage(director, fourth);
            yield return BuildStage(director, fourth);
            Assert.IsTrue(fourth.IsBuilt);
            Assert.IsNotNull(GameObject.Find("Kamar 4 finished"));
            yield return null;
            var path = new UnityEngine.AI.NavMeshPath();
            foreach (string[] walk in new[] { new[] { "Point table", "Point door 4" }, new[] { "Point Sari waiting", "Point Sari room 4" } })
            {
                UnityEngine.AI.NavMesh.CalculatePath(GameObject.Find(walk[0]).transform.position, GameObject.Find(walk[1]).transform.position, UnityEngine.AI.NavMesh.AllAreas, path);
                Assert.AreEqual(UnityEngine.AI.NavMeshPathStatus.PathComplete, path.status, "Nothing blocks the way to " + walk[1]);
            }
            yield return WalkTo(new Vector3(-12f, 0f, 9.7f));
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AtTheDoorThePlayerChoosesBetweenAnAcAndABathroom()
        {
            yield return Load();
            PrepareForStar();
            game.AskForStar();
            yield return null;
            Assert.IsNull(GameObject.Find("Kamar 1 bathroom"));
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Press();
            Assert.IsTrue(panel.IsOpen);
            StringAssert.StartsWith("AC", WordsOnChoice(1));
            StringAssert.Contains("Rp900.000", WordsOnChoice(2));
            StringAssert.Contains("+Rp25.000", WordsOnChoice(2));
            panel.Choose(1);
            Assert.IsTrue(game.Rooms[0].Has(RoomExtras.Bathroom));
            yield return null;
            Assert.IsNotNull(GameObject.Find("Kamar 1 bathroom"));
            Assert.IsNotNull(GameObject.Find("Kamar 1 water tank"));
            Assert.IsNull(GameObject.Find("Kamar 2 bathroom"));

            // An AC and a spring bed are left, so there is still a choice.
            yield return Press();
            Assert.IsTrue(panel.IsOpen);
            StringAssert.StartsWith("Spring bed", WordsOnChoice(2));
            Assert.IsNull(GameObject.Find("Kamar 1 spring bed"));
            // The finished model takes the place of the simple shape, and disappears together with it.
            Assert.IsNotNull(GameObject.Find("Kamar 1 new mattress model"));
            Assert.IsNull(GameObject.Find("Kamar 1 old mattress model"));
            Assert.IsFalse(GameObject.Find("Kamar 1 new mattress").GetComponent<Renderer>().enabled);
            Assert.IsFalse(GameObject.Find("Kamar 1 bed").GetComponent<Renderer>().enabled);
            panel.Choose(1);
            yield return null;
            Assert.IsNotNull(GameObject.Find("Kamar 1 spring bed"));
            Assert.IsNull(GameObject.Find("Kamar 1 new mattress"));
            Assert.IsNull(GameObject.Find("Kamar 1 new mattress model"));
            Assert.IsNotNull(GameObject.Find("Kamar 1 bed model"), "The spring bed stands on the same frame.");
            Assert.IsNull(GameObject.Find("Kamar 1 premium bed"));

            // Only the AC is left, so the button buys it without a panel.
            yield return Buy();
            Assert.IsTrue(game.Rooms[0].HasAc);
            Assert.IsFalse(panel.IsOpen);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ThePremiumBedReplacesTheSpringBedAndAllThreeChoicesFit()
        {
            yield return Load();
            PrepareForStar();
            game.AskForStar();
            yield return null;
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Press();
            Assert.IsTrue(panel.IsOpen);
            StringAssert.StartsWith("Spring bed", WordsOnChoice(3));
            StringAssert.Contains("Rp750.000", WordsOnChoice(3));
            StringAssert.Contains("+Rp20.000", WordsOnChoice(3));
            StringAssert.StartsWith("Nanti", WordsOnChoice(4));
            AssertChoicesDontOverlap();
            panel.Choose(2);
            Assert.AreEqual(RoomExtras.SpringBed, game.Rooms[0].Bed);
            yield return null; // The game saves itself at the end of the frame, which would replace the save below.

            SaveData save = game.ToSave();
            save.stars = 2;
            SaveFile.Write(save);
            yield return Reopen();
            Assert.IsNotNull(GameObject.Find("Kamar 1 spring bed"));
            game.AddTestMoney(2000000);
            Assert.IsTrue(game.BuyBed(game.Rooms[0]));
            yield return null;
            Assert.IsNotNull(GameObject.Find("Kamar 1 premium bed"));
            Assert.IsNull(GameObject.Find("Kamar 1 spring bed"));

            // The room turns modern together with its bed, and the player's own furniture takes the place of the new pieces.
            foreach (string item in new[] { "floor model", "wall model", "plant model" }) Assert.IsNotNull(GameObject.Find("Kamar 1 modern " + item), item);
            Assert.IsNotNull(GameObject.Find("Kamar 1 armchair model"));
            foreach (string item in new[] { "bed model", "back window model", "chair model" }) Assert.IsNull(GameObject.Find("Kamar 1 " + item), item);
            Assert.IsNull(GameObject.Find("Kamar 2 modern floor model"));
            save = game.ToSave();
            save.rooms[0].furniture = new List<FurnitureKind> { FurnitureKind.None, FurnitureKind.Desk, FurnitureKind.Fridge };
            SaveFile.Write(save);
            yield return Reopen();
            Assert.IsNotNull(GameObject.Find("Kamar 1 place 2 desk"));
            Assert.IsNull(GameObject.Find("Kamar 1 armchair model"));
            Assert.IsNull(GameObject.Find("Kamar 1 modern plant model"));
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator WithFourRoomsEveryAnswerStillHasAPlace()
        {
            TestScene.TakesBookings = true;
            yield return Load();
            PrepareForStar();
            game.AskForStar();
            FinishRoom(3);
            game.BuyWestLand();
            FinishRoom(4);
            yield return ContinueOnQuietDay(12, 9 * 60 - 1);
            game.PassTime(1.5);
            Assert.IsTrue(game.HasBookingToAnswer);

            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Message);
            StringAssert.Contains("Kamar 3", WordsInRow(4));
            StringAssert.StartsWith("Tolak", WordsInRow(5));
            GameObject.Find("Phone older").GetComponent<Button>().onClick.Invoke();
            StringAssert.Contains("Kamar 4", WordsInRow(2));
            StringAssert.StartsWith("Tolak", WordsInRow(3));
            StringAssert.Contains("bintang 1", WordsOf("Phone clock").text);
            phone.OpenApp(PhonePage.Prices);
            StringAssert.Contains("Kamar 4", WordsInRow(4));
            phone.Close();
            game.DeclineBooking();

            Assert.IsTrue(game.HireCleaner());
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().TalkToCleaner();
            panel.Choose(1); // The order.
            StringAssert.Contains("Kamar 4", WordsOnChoice(5));
            Assert.IsNull(GameObject.Find("Choice 6"));
            AssertChoicesDontOverlap();
            panel.Choose(4);
            Assert.AreEqual(4, game.Cleaner.FirstRoom);
            panel.Choose(0);

            SaveData save = game.ToSave();
            save.visitors.Add(save.minute + 5);
            yield return null; // Saving happens at the end of the frame.
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 60f, "a guest");
            Time.timeScale = 1f;
            Guest guest = game.GuestAtTable;
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().ServeGuest();
            if (!guest.HasAgreed) panel.Choose(0);
            StringAssert.Contains("Kamar 4", WordsOnChoice(4));
            StringAssert.StartsWith("Maaf", WordsOnChoice(5));
            AssertChoicesDontOverlap();
            panel.Choose(3);
            Assert.AreEqual(4, guest.Room.Number);
            yield return WaitFor(() => guest.State == GuestState.Staying, 60f, "the guest to reach Kamar 4");
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheSecondFloorGetsStairsAndRoomsThatGuestsUse()
        {
            yield return Load();
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            PrepareForStar();
            game.AddTestMoney(20000000);
            game.AskForStar();
            FinishRoom(3);
            game.BuyWestLand();
            yield return null;
            Assert.IsNull(GameObject.Find("Stairs site"), "Not before four rooms are open.");
            FinishRoom(4);
            yield return null;
            Assert.IsNotNull(GameObject.Find("Stairs site"));

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2.3f, 0f, 5.5f));
            yield return Buy();
            Assert.IsTrue(game.IsUpstairsBeingBuilt);
            yield return WaitFor(() => !game.IsUpstairsBeingBuilt, 8f, "the workers to finish");
            Assert.IsNotNull(GameObject.Find("Upstairs beams"));
            Assert.IsNull(GameObject.Find("Stairs"));
            yield return Buy();
            yield return WaitFor(() => game.HasUpstairs, 8f, "the stairs");
            yield return null;
            Assert.IsNull(GameObject.Find("Upstairs beams"));
            Assert.IsNull(GameObject.Find("Stairs").GetComponent<HideWhenBlocking>(), "The stairs stay in sight.");
            Assert.IsNotNull(GameObject.Find("Kamar 5 site"));
            foreach (int number in new[] { 5, 6 })
            {
                director.Build(game.Rooms[number - 1]);
                yield return WaitFor(() => game.Rooms[number - 1].State != RoomState.Building, 8f, "the walls");
                Assert.IsNotNull(GameObject.Find($"Kamar {number} bare walls"));
                yield return BuildStage(director, game.Rooms[number - 1]);
                Assert.IsNotNull(GameObject.Find($"Kamar {number} finished"));
            }
            yield return null;
            yield return null;

            var path = new UnityEngine.AI.NavMeshPath();
            foreach (string[] walk in new[]
            {
                new[] { "Point table", "Point door 5" }, new[] { "Point table", "Point door 6" }, new[] { "Point arrival", "Point door 5" }, new[] { "Point door 6", "Point toilet" }, new[] { "Point toilet", "Point toilet inside" },
                new[] { "Point Sari waiting", "Point Sari room 5" }, new[] { "Point Sari room 6", "Point Sari room 2" }, new[] { "Point table", "Point door 1" }, new[] { "Point table", "Point door 2" }
            })
            {
                Vector3 to = GameObject.Find(walk[1]).transform.position;
                UnityEngine.AI.NavMesh.CalculatePath(GameObject.Find(walk[0]).transform.position, to, UnityEngine.AI.NavMesh.AllAreas, path);
                Assert.AreEqual(UnityEngine.AI.NavMeshPathStatus.PathComplete, path.status, "Nothing blocks the way to " + walk[1]);
                Assert.Less(Vector3.Distance(path.corners.Last(), to), 0.3f, "The way ends on the right floor at " + walk[1]);
            }

            // One press walks up, and from the gallery both fronts are open.
            Assert.AreEqual("Naik", interactor.Current.ActionLabel);
            yield return Press();
            yield return WaitFor(() => owner.transform.position.y > 2.7f && owner.transform.position.z > 10f, 8f, "the owner to climb the stairs");
            yield return WalkTo(new Vector3(0f, 2.85f, 9.8f));
            StringAssert.StartsWith("Kamar 6", interactor.Current.InfoTitle);
            yield return WalkTo(new Vector3(-4f, 2.85f, 9.8f));
            StringAssert.StartsWith("Kamar 5", interactor.Current.InfoTitle, "And not Kamar 1, which is right below.");
            Assert.AreEqual(2.85f, owner.transform.position.y, 0.15f);
            Assert.IsTrue(GameObject.Find("Terrace upstairs").GetComponent<RoomRow>().IsOpen);
            Assert.IsFalse(GameObject.Find("Terrace").GetComponent<RoomRow>().IsOpen);
            var floor = UnityEngine.Object.FindFirstObjectByType<FloorView>();
            Assert.IsFalse(floor.IsHidden);

            // Straight to the left from the top of the stairs, close to the edge.
            yield return WalkTo(new Vector3(2.3f, 2.85f, 10.3f));
            yield return WalkTo(new Vector3(2.3f, 2.85f, 9.85f));
            yield return WalkTo(new Vector3(0.6f, 2.85f, 9.85f));
            Assert.AreEqual(2.85f, owner.transform.position.y, 0.15f);

            // Down again by joystick. On the terrace the floor above is out of sight.
            yield return WalkTo(new Vector3(2.3f, 2.85f, 10.3f));
            yield return WalkTo(new Vector3(2.3f, 0f, 5.5f));
            Assert.AreEqual(0f, owner.transform.position.y, 0.15f);
            yield return WalkTo(new Vector3(0.6f, 0f, 6.5f));
            yield return WalkTo(new Vector3(-0.5f, 0f, 9.6f));
            yield return null;
            Assert.IsTrue(floor.IsHidden);
            StringAssert.StartsWith("Kamar 2", interactor.Current.InfoTitle);

            // A guest walks all the way up, and the room is still theirs after loading.
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(6) + 9 * 60;
            save.plannedDay = 6;
            save.visitors.Clear();
            save.visitors.Add(save.minute + 5);
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 60f, "a guest");
            Guest guest = game.GuestAtTable;
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().ServeGuest();
            if (!guest.HasAgreed) panel.Choose(0);
            StringAssert.Contains("Kamar 5", WordsOnChoice(5));
            StringAssert.StartsWith("Maaf", WordsOnChoice(7));
            AssertChoicesDontOverlap();
            panel.Choose(4);
            Assert.AreEqual(5, guest.Room.Number);
            GuestActor body = UnityEngine.Object.FindObjectsByType<GuestActor>(FindObjectsSortMode.None).OrderBy(actor => Vector3.Distance(actor.transform.position, new Vector3(4.5f, 0f, 5.5f))).First();
            float highest = 0f;
            yield return WaitFor(() =>
            {
                if (body.IsVisible) highest = Mathf.Max(highest, body.transform.position.y);
                return guest.State == GuestState.Staying;
            }, 80f, "the guest to reach Kamar 5");
            Time.timeScale = 1f;
            Assert.Greater(highest, 2.6f, "The guest really went up the stairs.");
        }

        /// <summary>Six rooms, two stars and much money, in the morning with one guest on the way.</summary>
        private IEnumerator OpenWithSixRooms()
        {
            yield return Load();
            PrepareForStar();
            game.AddTestMoney(60000000);
            game.AskForStar();
            FinishRoom(3);
            game.BuyWestLand();
            FinishRoom(4);
            while (!game.HasUpstairs)
            {
                Assert.IsTrue(game.StartUpstairs());
                game.FinishUpstairs();
            }
            FinishRoom(5);
            FinishRoom(6);
            SaveData save = game.ToSave();
            save.stars = 2;
            save.minute = GameClock.StartOfDay(6) + 9 * 60;
            save.plannedDay = 6;
            save.visitors.Clear();
            save.visitors.Add(save.minute + 60);
            save.stays.ForEach(stay => stay.stars = 5);
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            yield return null;
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator PartsOfTheHotelAreJoinedToDrawLess()
        {
            // Eight rooms with everything in them, because looks that the player didn't choose are never drawn.
            yield return OpenWithSixRooms();
            while (!game.HasLongFloor)
            {
                Assert.IsTrue(game.StartUpstairs());
                game.FinishUpstairs();
            }
            FinishRoom(7);
            FinishRoom(8);
            yield return null;
            SaveData save = game.ToSave();
            foreach (RoomSave room in save.rooms)
            {
                room.hasBetterMattress = room.hasFan = room.hasAc = true;
                room.extras = RoomExtras.Bathroom | RoomExtras.PremiumBed;
                room.furniture = new List<FurnitureKind> { FurnitureKind.Television, FurnitureKind.Wardrobe, FurnitureKind.Plant };
            }
            save.restaurantLevel = 3;
            save.decor = Enumerable.Repeat(1, System.Enum.GetValues(typeof(DecorSlot)).Length).ToList();
            SaveFile.Write(save);
            yield return Reopen();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Kamar 8 premium bed"));
            Assert.IsNotNull(GameObject.Find("Kamar 8 place 3 plant"));

            var joined = UnityEngine.Object.FindFirstObjectByType<JoinedParts>();
            Assert.IsNotNull(joined, "Build Neighbourhood adds it.");
            Renderer[] all = joined.GetComponentsInChildren<Renderer>(true);
            // A part with three colours is drawn three times. A simple shape that is only a shadow takes the place of the shadow of another part.
            int drawn = all.Where(item => item.enabled && item.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly && item.gameObject.activeInHierarchy).Sum(item => item.sharedMaterials.Length);
            // Worked out from the scene: at most about 600 when joined, and more than 1,000 when every part stays on its own.
            Assert.Less(drawn, 700, "Too many parts are drawn at the same time in a full hotel.");
            Assert.IsTrue(all.All(item => item.sharedMaterial != null && item.GetComponent<MeshFilter>().sharedMesh != null));
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator SignsOfRoomsNeverCoverEachOther()
        {
            yield return OpenWithSixRooms();
            while (!game.HasLongFloor)
            {
                Assert.IsTrue(game.StartUpstairs());
                game.FinishUpstairs();
            }
            FinishRoom(7);
            FinishRoom(8);
            // Rooms on both floors that need the player, because only those show from far away.
            yield return null;
            SaveData save = game.ToSave();
            foreach (int number in new[] { 1, 3, 4, 5, 7, 8 }) save.rooms[number - 1].state = RoomState.Dirty;
            SaveFile.Write(save);
            yield return Reopen();

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            foreach (float shape in new[] { 16f / 9f, 20f / 9f })
            {
                Camera.main.aspect = shape;
                foreach (var place in new[] { new Vector3(0f, 0f, 0.5f), new Vector3(-9f, 0f, 0.5f), new Vector3(6f, 0f, 0.5f), new Vector3(0f, 0f, 3f), new Vector3(0f, 0f, 5.5f), new Vector3(4.5f, 0f, 5.4f) })
                {
                    yield return WalkTo(place);
                    yield return new WaitForSeconds(1f); // Until the camera stands still.
                    yield return null;
                    Dictionary<string, Rect> seen = SignsOnScreen();
                    foreach (var one in seen)
                    {
                        foreach (var other in seen.Where(item => string.CompareOrdinal(item.Key, one.Key) > 0))
                        {
                            Assert.IsFalse(one.Value.Overlaps(other.Value), $"{one.Key} and {other.Key}, with the owner at {place}: {one.Value} and {other.Value}");
                        }
                    }
                    Assert.IsTrue(seen.Count >= 2, $"Only {seen.Count} signs from {place}.");
                    if (place.x != 0f || place.z > 1f) continue;
                    foreach (int number in new[] { 1, 5 }) Assert.IsTrue(seen.ContainsKey($"Kamar {number} marker canvas"), $"Kamar {number} needs the player, but doesn't show it at the gate.");
                }
            }
            Camera.main.ResetAspect();

            // Everything is fine again, so the signs far away disappear.
            foreach (Room room in game.Rooms) game.CleanRoom(room);
            Time.timeScale = 1f;
            MoveTo(new Vector3(0f, 0.1f, 0f));
            yield return new WaitForSeconds(2f);
            CollectionAssert.IsEmpty(SignsOnScreen(), "Rooms without a problem are quiet from the street.");
            MoveTo(new Vector3(-4f, 2.95f, 10.2f));
            yield return new WaitForSeconds(2f);
            var upstairs = SignsOnScreen().Keys.ToList();
            CollectionAssert.Contains(upstairs, "Kamar 5 marker canvas", "The room in front of the owner.");
            Assert.IsTrue(upstairs.All(name => name[6] > '4'), "The rooms below are quiet now.");
        }

        private static Dictionary<string, Rect> SignsOnScreen() => UnityEngine.Object.FindObjectsByType<RoomMarker>(FindObjectsSortMode.None)
            .Select(marker => marker.GetComponentInChildren<Canvas>()).Where(IsShown).ToDictionary(sign => sign.name, OnScreen);

        private static bool IsShown(Canvas sign) => sign != null && sign.enabled && sign.GetComponent<CanvasGroup>().alpha > 0.5f;

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator SignsOfRoomsStayCalmWhileTheOwnerTakesSmallSteps()
        {
            yield return OpenWithSixRooms();
            // One room needs the player, because those signs move the furthest.
            SaveData save = game.ToSave();
            save.rooms[2].state = RoomState.Dirty;
            save.rooms[4].state = RoomState.Dirty;
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            StringAssert.Contains("(juga Kamar 5)", Plain(WordsOf("Goal words").text));
            RoomMarker[] markers = UnityEngine.Object.FindObjectsByType<RoomMarker>(FindObjectsSortMode.None);
            // The two places where signs went back and forth before, and the way between them.
            foreach (var place in new[] { new Vector3(-0.1f, 0.1f, 6.9f), new Vector3(-2.2f, 0.1f, -2f), new Vector3(-0.1f, 0.1f, 3f), new Vector3(0f, 0.1f, -0.8f) })
            {
                MoveTo(place);
                yield return new WaitForSeconds(1.5f);
                var shown = markers.ToDictionary(marker => marker, _ => false);
                var changes = markers.ToDictionary(marker => marker, _ => -1); // The first look isn't a change.
                var before = new Dictionary<RoomMarker, Vector2>();
                for (float time = 0f; time < 4f; time += Time.deltaTime)
                {
                    MoveTo(place + Vector3.forward * (0.05f * Mathf.Sin(time * 6f)));
                    yield return null;
                    foreach (RoomMarker marker in markers)
                    {
                        Canvas sign = marker.GetComponentInChildren<Canvas>();
                        bool isShown = IsShown(sign);
                        if (changes[marker] < 0 || isShown != shown[marker]) changes[marker]++;
                        shown[marker] = isShown;
                        Vector2 at = isShown ? (Vector2)Camera.main.WorldToViewportPoint(marker.transform.position) : Vector2.zero;
                        if (isShown && before.TryGetValue(marker, out Vector2 last))
                        {
                            Assert.Less(Vector2.Distance(at, last), 0.03f + 1.2f * Time.deltaTime, $"{marker.name} jumped near {place}.");
                        }
                        if (isShown) before[marker] = at;
                        else before.Remove(marker);
                    }
                }
                foreach (RoomMarker marker in markers) Assert.LessOrEqual(changes[marker], 1, $"{marker.name} came and went near {place}.");
            }
        }

        private void MoveTo(Vector3 place)
        {
            var body = owner.GetComponent<CharacterController>();
            body.enabled = false; // Otherwise it ignores a new position.
            owner.transform.position = place;
            body.enabled = true;
        }

        [UnityTest]
        public IEnumerator AFreeRoomOnlyShowsItsSignFromCloseByAndADirtyOneFromTheStreet()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            var sign = GameObject.Find("Kamar 1 marker canvas").GetComponent<Canvas>();
            Assert.AreEqual(Symbol.Free, SignOfRoom1());
            yield return new WaitForSeconds(1.5f);
            Assert.IsFalse(IsShown(sign), "Nothing has to be done there.");
            MoveTo(new Vector3(-2.5f, 0.1f, 7f));
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(IsShown(sign));

            SaveData save = game.ToSave();
            save.rooms[0].state = RoomState.Dirty;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            MoveTo(new Vector3(0f, 0.1f, 0f));
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(Symbol.Dirty, SignOfRoom1());
            Assert.IsTrue(IsShown(GameObject.Find("Kamar 1 marker canvas").GetComponent<Canvas>()));
        }

        /// <summary>Two states with the same shape would only differ in colour, and not everyone sees colours well.</summary>
        [Test]
        public void EverySymbolHasItsOwnShape()
        {
            var drawings = new Dictionary<string, Symbol>();
            var holder = new GameObject("Icon", typeof(RectTransform));
            var icon = holder.AddComponent<GameIcon>();
            foreach (Symbol symbol in System.Enum.GetValues(typeof(Symbol)))
            {
                if (symbol == Symbol.None) continue;
                icon.Show(symbol);
                string shape = icon.Outline();
                Assert.IsNotEmpty(shape, symbol + " has no drawing.");
                Assert.IsFalse(drawings.ContainsKey(shape), $"{symbol} looks like {(drawings.TryGetValue(shape, out Symbol other) ? other : symbol)}.");
                drawings.Add(shape, symbol);
            }
            UnityEngine.Object.DestroyImmediate(holder);
        }

        private static Rect OnScreen(Canvas sign)
        {
            var corners = new Vector3[4];
            ((RectTransform)sign.transform).GetWorldCorners(corners);
            Vector2 low = Camera.main.WorldToScreenPoint(corners[0]);
            Vector2 high = Camera.main.WorldToScreenPoint(corners[2]);
            return new Rect(low, high - low);
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheLongFloorHoldsKamarSevenAndEight()
        {
            yield return OpenWithSixRooms();
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            Assert.IsNull(GameObject.Find("Long floor"));
            Assert.IsNotNull(GameObject.Find("Long floor site"));
            Assert.IsNotNull(GameObject.Find("Rail west bar"));
            Assert.IsNull(GameObject.Find("Stairs site"), "The stairs are already there.");

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2.3f, 0f, 5.5f));
            yield return Press();
            yield return WaitFor(() => owner.transform.position.y > 2.7f && owner.transform.position.z > 10f, 8f, "the owner to climb the stairs");
            yield return WalkTo(new Vector3(-5.4f, 2.85f, 10.2f));
            Assert.AreEqual("Sambungan Lantai 2", interactor.Current.InfoTitle);
            yield return Buy();
            Assert.IsTrue(game.IsUpstairsBeingBuilt);
            Assert.IsNotNull(GameObject.Find("Long floor scaffolding"));
            Assert.IsNull(GameObject.Find("Stairs scaffolding"));
            yield return WaitFor(() => game.HasLongFloor, 8f, "the longer floor");
            Assert.IsNull(GameObject.Find("Rail west bar"));
            FinishRoom(7);
            FinishRoom(8);
            director.GetComponent<RuntimeNavMesh>().Refresh();
            yield return null;
            yield return null;

            var path = new UnityEngine.AI.NavMeshPath();
            foreach (string[] walk in new[]
            {
                new[] { "Point table", "Point door 7" }, new[] { "Point table", "Point door 8" }, new[] { "Point Sari room 8", "Point Sari room 4" }, new[] { "Point table", "Point door 3" }, new[] { "Point table", "Point door 4" }
            })
            {
                Vector3 to = GameObject.Find(walk[1]).transform.position;
                UnityEngine.AI.NavMesh.CalculatePath(GameObject.Find(walk[0]).transform.position, to, UnityEngine.AI.NavMesh.AllAreas, path);
                Assert.AreEqual(UnityEngine.AI.NavMeshPathStatus.PathComplete, path.status, "Nothing blocks the way to " + walk[1]);
                Assert.Less(Vector3.Distance(path.corners.Last(), to), 0.3f, "The way ends on the right floor at " + walk[1]);
            }

            yield return WalkTo(new Vector3(-8f, 2.85f, 9.8f));
            StringAssert.StartsWith("Kamar 7", interactor.Current.InfoTitle);
            yield return WalkTo(new Vector3(-12f, 2.85f, 9.8f));
            StringAssert.StartsWith("Kamar 8", interactor.Current.InfoTitle);
            Assert.AreEqual(2.85f, owner.transform.position.y, 0.15f);
            Assert.IsTrue(GameObject.Find("Terrace upstairs west").GetComponent<RoomRow>().IsOpen);

            // Eight free rooms and a no all fit.
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 90f, "a guest");
            Time.timeScale = 1f;
            Assert.AreEqual(8, game.Rooms.Count(room => room.State == RoomState.Ready));
            Guest guest = game.GuestAtTable;
            director.ServeGuest();
            if (!guest.HasAgreed) panel.Choose(0);
            StringAssert.StartsWith("Kamar 8", WordsOnChoice(8));
            StringAssert.StartsWith("Maaf", WordsOnChoice(9));
            AssertChoicesDontOverlap();
            panel.Choose(8);

            // The order of the cleaner also has a place for every room.
            Assert.IsTrue(game.HireCleaner());
            director.TalkToCleaner();
            panel.Choose(1);
            StringAssert.Contains("Kamar 8", WordsOnChoice(9));
            AssertChoicesDontOverlap();
            panel.Choose(8);
            Assert.AreEqual(8, game.Cleaner.FirstRoom);
        }

        /// <summary>Four rooms with one star and little money. Kamar 4 has nothing extra yet.</summary>
        private IEnumerator OpenWithPlainKamarFour(System.Action<SaveData> change)
        {
            yield return Load();
            PrepareForStar();
            game.AddTestMoney(20000000);
            game.AskForStar();
            FinishRoom(3);
            game.BuyMattress(game.Rooms[2]);
            game.BuyFan(game.Rooms[2]);
            game.BuyWestLand();
            FinishRoom(4);
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(6) + 10 * 60;
            save.plannedDay = 6;
            save.visitors.Clear();
            save.transactions.Add(new Transaction { id = save.transactions.Max(item => item.id) + 1, minute = save.minute, amount = 100000 - save.balance, kind = TransactionKind.TestMoney });
            save.balance = 100000;
            change(save);
            Assert.IsNull(save.FindProblem());
            yield return null; // Saving happens at the end of the frame.
            SaveFile.Write(save);
            yield return Reopen();
            yield return null;
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator PakRtBringsAnOlderGameTheMoneyOfTheFamilyOnce()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            SaveData save = game.ToSave();
            Transaction opening = save.transactions.First(item => item.kind == TransactionKind.OpeningBalance);
            opening.amount -= game.FamilyHelp;
            save.balance -= game.FamilyHelp;
            Assert.IsNull(save.FindProblem());
            yield return null; // Saving happens at the end of the frame.
            SaveFile.Write(save);
            yield return Reopen();
            yield return null;
            Assert.IsTrue(panel.IsOpen);
            StringAssert.Contains("Rp950.000", WordsOf("Talk words").text);
            Assert.AreEqual(save.balance + 950000, game.Wallet.Balance);
            panel.Choose(0);
            Assert.IsFalse(panel.IsOpen);
            yield return Reopen();
            yield return null;
            Assert.IsFalse(panel.IsOpen, "It comes only once.");
            Assert.AreEqual(save.balance + 950000, game.Wallet.Balance);
        }

        /// <summary>Letters that don't fit on a board disappear without an error. This also covers signs that are still switched off.</summary>
        [UnityTest]
        public IEnumerator TheWordsOnEverySignFitOnItsBoard()
        {
            yield return Load();
            int signs = 0;
            foreach (Text words in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Transform board = words.transform.parent;
                if (board == null || words.name != board.name + " words" || !board.TryGetComponent(out Canvas canvas) || canvas.renderMode != RenderMode.WorldSpace || words.resizeTextForBestFit) continue;
                signs++;
                Vector2 size = ((RectTransform)board).sizeDelta;
                TextGenerationSettings settings = words.GetGenerationSettings(size);
                settings.scaleFactor = 1f; // A sign that is switched off has no scale of its own yet.
                settings.updateBounds = false;
                Assert.LessOrEqual(words.cachedTextGeneratorForLayout.GetPreferredHeight(words.text, settings), size.y, $"{words.name}: \"{words.text}\" is too high.");
                settings.horizontalOverflow = HorizontalWrapMode.Overflow;
                Assert.LessOrEqual(words.cachedTextGeneratorForLayout.GetPreferredWidth(words.text, settings), size.x, $"{words.name}: \"{words.text}\" is too wide.");
            }
            Assert.GreaterOrEqual(signs, 12, "All signs were looked at.");
        }

        /// <summary>Such as "Kamar 4" alone below a long line.</summary>
        private static void AssertNoShortLine(Text words)
        {
            Canvas.ForceUpdateCanvases();
            IList<UILineInfo> lines = words.cachedTextGenerator.lines;
            Assert.Greater(lines.Count, 1);
            for (int i = 0; i < lines.Count; i++)
            {
                int end = i + 1 < lines.Count ? lines[i + 1].startCharIdx : words.text.Length;
                string line = Plain(words.text.Substring(lines[i].startCharIdx, end - lines[i].startCharIdx)).Trim();
                Assert.GreaterOrEqual(line.Split(' ').Length, 3, $"\"{line}\" stands alone.");
            }
        }

        private static string Plain(string words) => words.Replace('\u00A0', ' ');

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator KamarFourHasItsOwnGoalAndTheBathroomIsInThePriceAndOnTheReceipt()
        {
            yield return OpenWithPlainKamarFour(save =>
            {
                save.visitors.Add(save.minute + 90);
                save.papers = 1; // For the shopping list.
            });
            Time.timeScale = 1f;
            Assert.AreEqual("Kumpulkan Rp350.000 buat kasur empuk Kamar 4\nAtau Bangku tunggu, Rp150.000", Plain(WordsOf("Goal words").text));
            AssertNoShortLine(WordsOf("Goal words"));
            game.AddTestMoney(5000000);
            yield return null;
            Assert.AreEqual("Uangmu cukup! Pasang kasur empuk di Kamar 4\nAtau pasang Bangku tunggu lewat Hias", Plain(WordsOf("Goal words").text));
            AssertNoShortLine(WordsOf("Goal words"));
            Assert.IsNotNull(GameObject.Find("Order note"), "Together with the longest goal, the shopping list has to move down.");
            yield return null;
            AssertCardsApart();

            Room fourth = game.Rooms[3];
            Assert.IsTrue(game.BuyMattress(fourth) && game.BuyFan(fourth) && game.Buy(fourth, UpgradeKind.Bathroom));
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 90f, "a guest");
            Time.timeScale = 1f;
            Guest guest = game.GuestAtTable;
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().ServeGuest();
            if (!guest.HasAgreed) panel.Choose(0);
            Assert.AreEqual(25000, game.PriceFor(guest, fourth) - game.PriceFor(guest, game.Rooms[0]));
            StringAssert.StartsWith("Kamar 4", Plain(WordsOnChoice(4)));
            StringAssert.Contains(Rupiah.Format(game.PriceFor(guest, fourth)), WordsOnChoice(4));
            panel.Choose(3);
            Assert.IsNotNull(guest.Stay);
            Assert.AreEqual(4, guest.Stay.roomNumber);
            Assert.AreEqual(game.RoomPrice(fourth), guest.Stay.roomPrice);

            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.History);
            StringAssert.StartsWith("Keuangan", WordsInRow(1));
            phone.Tap(0);
            StringAssert.StartsWith("Untung bersih", WordsInRow(1));
            Assert.IsNotNull(GameObject.Find("Phone older"), "The details are on the second page.");
            phone.Back();
            phone.Tap(1); // The payment that just came in.
            StringAssert.Contains(Rupiah.Format(game.RoomPrice(fourth)), WordsOf("Phone receipt values").text);
            phone.Close();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestOfKamarFourGoesOutAndComesBackAndNeverCrossesTheBathroomWalls()
        {
            yield return OpenWithPlainKamarFour(save =>
            {
                foreach (RoomSave room in save.rooms.Take(4)) room.extras |= RoomExtras.Bathroom;
                save.rooms[3].state = RoomState.Occupied;
                save.stays.Add(new Stay
                {
                    number = save.stays.Max(stay => stay.number) + 1, roomNumber = 4, guestNumber = 1, arrivedAt = save.minute - 60, paidAt = save.minute - 30,
                    checkOutAt = save.minute + 22 * 60, roomPrice = 75000, hadBathroom = true
                });
            });
            Guest guest = game.GuestIn(game.Rooms[3]);
            for (int number = 1; number <= 4; number++)
            {
                string name = "Kamar " + number;
                Transform floor = GameObject.Find(name + " bathroom tiles").transform;
                var tiles = new Bounds(floor.position, floor.lossyScale);
                tiles.Expand(new Vector3(0.4f, 5f, 0.4f)); // Half a person around the walls.
                Vector3[] places = new[] { "bed", "back", "door" }.Select(place => GameObject.Find(name + " place " + place).transform.position).ToArray();
                for (int i = 0; i < places.Length; i++)
                {
                    Vector3 from = places[i], to = places[(i + 1) % places.Length];
                    for (int step = 0; step <= 20; step++) Assert.IsFalse(tiles.Contains(Vector3.Lerp(from, to, step / 20f)), $"The guest of {name} walks through the bathroom.");
                }
            }

            var inside = GameObject.Find("Kamar 4").GetComponent<RoomGuest>();
            yield return WaitFor(() => inside.IsAsleep || inside.IsAwakeInside, 5f, "the guest to be in the room");
            yield return WaitFor(() => !inside.IsAsleep && !inside.IsAwakeInside, 90f, "the guest to go out");
            Assert.AreEqual(GuestState.Staying, guest.State);
            yield return WaitFor(() => inside.IsAsleep || inside.IsAwakeInside, 90f, "the guest to come back");
            Assert.AreEqual(GuestState.Staying, guest.State);
            Assert.AreEqual(RoomState.Occupied, game.Rooms[3].State);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheFoodStallGrowsAndTheThirdStarShowsAtTheReception()
        {
            yield return OpenWithSixRooms();
            Assert.IsNotNull(GameObject.Find("Restaurant site"));
            Assert.IsNull(GameObject.Find("Restaurant level 1"));
            Assert.IsNull(GameObject.Find("Breakfast big display"));
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(0f, 0f, 6f));
            yield return WalkTo(new Vector3(0.6f, 0f, 9.9f));
            yield return WalkTo(new Vector3(2.7f, 0f, 10.6f));
            yield return WalkTo(new Vector3(2.7f, 0f, 12.4f));
            Assert.AreEqual("Gerobak Makan", interactor.Current.InfoTitle);
            yield return Buy();
            Assert.AreEqual(1, game.RestaurantLevel);
            yield return null;
            Assert.IsNotNull(GameObject.Find("Restaurant level 1"));
            Assert.IsNull(GameObject.Find("Restaurant site"));
            Assert.IsNull(GameObject.Find("Restaurant level 2"));
            yield return Buy();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Restaurant level 2"));
            Assert.IsNotNull(GameObject.Find("Restaurant board"));
            Assert.AreEqual("", interactor.Current.ActionLabel, "The last level needs a third star.");
            Assert.IsNull(GameObject.Find("Restaurant diners 1"));

            Assert.IsNull(GameObject.Find("Parking style 2"));
            Assert.IsTrue(game.Decorate(DecorSlot.Parking, 2));
            Assert.IsNotNull(GameObject.Find("Parking style 2"));

            SaveData save = game.ToSave();
            save.stars = 3;
            save.decor[(int)DecorSlot.Reception] = save.decor[(int)DecorSlot.LongDisplay] = 1;
            save.restaurantLevel = 3;
            save.minute = GameClock.StartOfDay(6) + 18 * 60 + 5;
            save.visitors.Clear();
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Restaurant diners 2"), "People eat here in the evening.");
            Assert.IsNotNull(GameObject.Find("Restaurant big board"));
            Assert.IsNull(GameObject.Find("Restaurant board"), "One name is enough.");
            Assert.IsNull(GameObject.Find("Restaurant text"));
            Assert.IsNotNull(GameObject.Find("Star 3 look"));
            StringAssert.Contains("★★★", WordsOf("Business sign text words").text);
            Assert.IsNotNull(GameObject.Find("Parking style 2"));

            Assert.IsNotNull(GameObject.Find("Breakfast big display"), "The player chose the longer breakfast display.");
            Assert.IsNull(GameObject.Find("Breakfast display"));
            Assert.IsNotNull(GameObject.Find("Breakfast big portion 12"), "The display always looks full.");
            var path = new UnityEngine.AI.NavMeshPath();
            UnityEngine.AI.NavMesh.CalculatePath(GameObject.Find("Point table").transform.position, GameObject.Find("Point toilet").transform.position, UnityEngine.AI.NavMesh.AllAreas, path);
            Assert.AreEqual(UnityEngine.AI.NavMeshPathStatus.PathComplete, path.status, "Guests can still walk to the toilet.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheSecondStarShowsAtTheGateAndInThePhone()
        {
            yield return Load();
            PrepareForStar();
            game.AddTestMoney(20000000);
            game.AskForStar();
            FinishRoom(3);
            game.BuyWestLand();
            FinishRoom(4);
            foreach (Room room in game.Rooms.Take(4))
            {
                game.BuyMattress(room);
                game.BuyFan(room);
            }
            yield return null;
            StringAssert.Contains("kamar mandi", Plain(WordsOf("Goal words").text));
            game.Buy(game.Rooms[0], UpgradeKind.Bathroom);
            game.Buy(game.Rooms[1], UpgradeKind.Bathroom);
            SaveData save = game.ToSave();
            foreach (Stay stay in save.stays) stay.stars = 5;
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            Assert.IsNull(GameObject.Find("Star 2 look"));
            StringAssert.StartsWith("Syarat Bintang 2 lengkap", Plain(WordsOf("Goal words").text));
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Level);
            StringAssert.StartsWith("Penilaian Bintang 2", WordsInRow(1), "It is on the first page.");
            phone.Tap(0);
            Assert.AreEqual(2, game.Stars);
            yield return null;
            Assert.IsNull(GameObject.Find("Star 2 look"), "Nothing comes by itself.");
            Assert.IsTrue(game.Decorate(DecorSlot.Entrance, 1));
            Assert.IsNotNull(GameObject.Find("Star 2 look"));
            StringAssert.Contains("★★", WordsOf("Business sign text words").text);
            Assert.IsTrue(game.DoOfficesSendGuests);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator HelpersAreHiredWithThePhoneAndWorkWhereThePlayerSeesThem()
        {
            yield return Load();
            PrepareForStar();
            game.AddTestMoney(20000000);
            game.AskForStar();
            FinishRoom(3);
            game.BuyWestLand();
            FinishRoom(4);
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Skills);
            StringAssert.StartsWith("Juragan", WordsInRow(1));
            StringAssert.StartsWith("Dimas", WordsInRow(3));
            phone.Tap(2);
            Assert.IsFalse(game.IsHired(HelperRole.Receptionist), "The first tap only asks.");
            phone.Tap(2);
            Assert.IsTrue(game.IsHired(HelperRole.Receptionist));
            phone.Tap(0);
            StringAssert.Contains("Level", WordsInRow(1));
            phone.Back();
            StringAssert.StartsWith("Pak Joko", WordsInRow(4));
            phone.Close();
            Assert.IsNull(GameObject.Find("Receptionist"));

            SaveData save = game.ToSave();
            foreach (Helper helper in save.helpers) helper.paidDay = 3;
            save.minute = GameClock.StartOfDay(3) + 9 * 60;
            save.visitors.Clear();
            save.visitors.Add(save.minute + 5);
            save.plannedDay = 3;
            yield return null; // Saving happens at the end of the frame.
            SaveFile.Write(save);
            yield return Reopen();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Receptionist"));
            Assert.IsNull(GameObject.Find("Technician"));
            Assert.IsNotNull(GameObject.Find("Receptionist model"));
            Assert.IsNull(GameObject.Find("Receptionist uniform model"));
            int stays = game.Stays.Count;
            Time.timeScale = 4f;
            yield return WaitFor(() => game.Stays.Count > stays, 90f, "the receptionist to serve a guest");
            Time.timeScale = 1f;
            Assert.AreEqual(1, game.DoneToday(HelperRole.Receptionist));

            yield return null;
            save = game.ToSave();
            save.stars = 2;
            SaveFile.Write(save);
            yield return Reopen();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Receptionist model"), "He keeps his batik until the player chooses.");
            Assert.IsTrue(game.Decorate(DecorSlot.Uniform, 1));
            yield return null;
            Assert.IsNotNull(GameObject.Find("Receptionist uniform model"));
            Assert.IsNull(GameObject.Find("Receptionist model"));
        }

        /// <summary>The first free place is the yard: one tap puts it there, and another one takes it away.</summary>
        private void CheckFreeDecor(PhoneScreen phone)
        {
            long money = game.Wallet.Balance;
            phone.OpenApp(PhonePage.Decor);
            GameObject.Find("Phone older").GetComponent<Button>().onClick.Invoke();
            StringAssert.StartsWith("Halaman", WordsInRow(4));
            phone.Tap(3);
            phone.Tap(2);
            Assert.AreEqual(2, game.StyleOf(DecorSlot.Yard));
            StringAssert.StartsWith("Lepas", WordsInRow(4));
            phone.Tap(3);
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Yard));
            Assert.AreEqual(money, game.Wallet.Balance);
        }

        [UnityTest]
        public IEnumerator DecorationIsChosenWithThePhoneAndShownInTheHotel()
        {
            yield return Load();
            PrepareForStar();
            game.AddTestMoney(20000000);
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            Assert.IsNull(GameObject.Find("Phone decor button"), "It comes with the first star.");
            phone.Close();
            game.AskForStar();
            phone.Open();
            Rect decor = OnScreen((RectTransform)GameObject.Find("Phone decor button").transform, null);
            Rect closing = OnScreen((RectTransform)GameObject.Find("Phone home close").transform, null);
            Assert.IsFalse(decor.Overlaps(closing));
            Assert.AreEqual(OnScreen((RectTransform)GameObject.Find("Phone home").transform, null).center.x, 0.5f * (decor.xMin + closing.xMax), 2f, "Together in the middle.");

            phone.OpenApp(PhonePage.Decor);
            StringAssert.StartsWith("Taman depan", WordsInRow(1));
            Assert.IsNull(GameObject.Find("Bench style 2"));
            phone.Tap(1);
            StringAssert.StartsWith("Kayu", WordsInRow(2));
            phone.Tap(2);
            Assert.AreEqual(0, game.StyleOf(DecorSlot.Bench), "The first tap only asks.");
            phone.Tap(2);
            Assert.AreEqual(2, game.StyleOf(DecorSlot.Bench));
            CheckFreeDecor(phone);
            Assert.IsNotNull(GameObject.Find("Bench style 2"));
            Assert.IsNull(GameObject.Find("Bench style 1"));
            phone.Back();
            StringAssert.StartsWith("Taman depan", WordsInRow(1));
            phone.Close();

            // The walls of a room are joined into one when the game starts.
            Material Wall(string id)
            {
                Transform part = GameObject.Find(id).transform;
                if (part.TryGetComponent(out Renderer own)) return own.sharedMaterial;
                Transform joined = null;
                while (joined == null)
                {
                    part = part.parent;
                    joined = part.Find("Joined Wall");
                }
                return joined.GetComponent<Renderer>().sharedMaterial;
            }
            Material before = Wall("Kamar 1 wall west");
            Material neighbour = Wall("House walls");
            Assert.IsTrue(game.Decorate(DecorSlot.Paint, 2));
            Assert.AreNotEqual(before, Wall("Kamar 1 wall west"));
            Assert.AreEqual(Wall("Kamar 1 wall west"), Wall("Toilet walls"));
            Assert.AreEqual(neighbour, Wall("House walls"), "The neighbours keep their colour.");

            yield return null; // Saving happens at the end of the frame.
            yield return Reopen();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Bench style 2"));
            Assert.AreNotEqual(before, Wall("Kamar 1 wall west"), "The colour is still there after loading.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestWhoCantSleepWalksToAnotherRoom()
        {
            TestScene.HasTroubles = true;
            yield return Load();
            PrepareForTrouble();
            yield return OpenWithTrouble(TroubleKind.Noise, 19);
            yield return WaitFor(() => game.Trouble.Kind == TroubleKind.Noise, 10f, "the noise");
            yield return null;
            StringAssert.StartsWith("Ada tamu berisik", Plain(WordsOf("Goal words").text));
            int old = game.Trouble.RoomNumber;
            GameObject.Find("Phone button").GetComponent<Button>().onClick.Invoke();
            StringAssert.Contains("Kamar " + old, WordsInRow(1));
            StringAssert.Contains("Kamar 3", WordsInRow(3));
            UnityEngine.Object.FindFirstObjectByType<PhoneScreen>().Tap(2);
            Assert.AreEqual(TroubleKind.None, game.Trouble.Kind);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[old - 1].State);
            Assert.AreEqual(RoomState.Occupied, game.Rooms[2].State);
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.History);
            Assert.IsTrue(Enumerable.Range(1, 3).Any(row => WordsInRow(row).StartsWith("Kamar 3")), "The history names the new room, like the receipt.");
            phone.Close();
            var inside = GameObject.Find("Kamar 3").GetComponent<RoomGuest>();
            var oldInside = GameObject.Find("Kamar " + old).GetComponent<RoomGuest>();
            Time.timeScale = 4f;
            yield return WaitFor(() => inside.IsAsleep || inside.IsAwakeInside, 40f, "the guest to be in the other room");
            Time.timeScale = 1f;
            Assert.IsFalse(oldInside.IsAsleep || oldInside.IsAwakeInside);
        }

        /// <summary>Three rooms and one star.</summary>
        private void PrepareForTrouble()
        {
            PrepareForStar();
            game.AddTestMoney(20000000);
            game.AskForStar();
            FinishRoom(3);
        }

        /// <summary>Continues on day 4 with guests in Kamar 1 and Kamar 2 who paid, and with this trouble in two minutes.</summary>
        private IEnumerator OpenWithTrouble(TroubleKind kind, int hour, System.Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(4) + hour * 60;
            save.plannedDay = 4;
            save.visitors.Clear();
            for (int i = 0; i < 3; i++) save.rooms[i].state = i < 2 ? RoomState.Occupied : RoomState.Ready;
            save.stays.RemoveAll(stay => !stay.HasLeft);
            for (int i = 0; i < 2; i++)
            {
                var stay = new Stay
                {
                    number = save.stays.Max(one => one.number) + 1, roomNumber = i + 1, guestNumber = i + 1, arrivedAt = save.minute - 60, paidAt = save.minute - 30,
                    checkOutAt = save.minute + 14 * 60, roomPrice = 75000
                };
                save.stays.Add(stay);
                save.transactions.RemoveAll(item => item.stayNumber == stay.number);
                save.transactions.Add(new Transaction { id = save.transactions.Max(item => item.id) + 1, minute = stay.paidAt, amount = 75000, kind = TransactionKind.RoomPayment, roomNumber = i + 1, stayNumber = stay.number });
            }
            save.balance = save.transactions.Sum(item => item.amount);
            save.trouble = new TroubleSave { nextAt = save.minute + 2, nextKind = kind };
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            yield return null; // Saving happens at the end of the frame.
            SaveFile.Write(save);
            yield return Reopen();
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator WaterWifiAndNoiseAreSolvedWithThePhone()
        {
            TestScene.HasTroubles = true;
            yield return Load();
            PrepareForTrouble();
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            foreach (var (kind, hour, row, words, cost) in new[]
            {
                (TroubleKind.Water, 10, 2, "Pesan satu tangki air", 25000), (TroubleKind.Wifi, 10, 2, "Nyalakan ulang WiFi", 0),
                (TroubleKind.Noise, 19, 2, "Minta Kamar", 0), (TroubleKind.Noise, 19, 4, "Beri ganti rugi", 15000)
            })
            {
                // Someone who had a chat with the owner always listens.
                yield return OpenWithTrouble(kind, hour, save => save.stays.Where(stay => !stay.HasLeft).ToList().ForEach(stay => stay.chattedAt = stay.paidAt));
                yield return WaitFor(() => game.Trouble.Kind == kind, 10f, "the trouble " + kind);
                Time.timeScale = 1f;
                phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
                GameObject.Find("Phone button").GetComponent<Button>().onClick.Invoke();
                StringAssert.StartsWith(words, WordsInRow(row));
                long before = game.Wallet.Balance;
                phone.Tap(row - 1);
                Assert.AreEqual(TroubleKind.None, game.Trouble.Kind, words);
                Assert.AreEqual(before - cost, game.Wallet.Balance, words);
                Assert.IsFalse(phone.IsOpen, "The phone closes when it is over.");
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator PakJokoRepairsAFanWhereThePlayerSeesHim()
        {
            yield return Load();
            PrepareForTrouble();
            yield return OpenWithTrouble(TroubleKind.None, 10, save =>
            {
                save.brokenFanRoom = 1;
                save.fanBrokenAt = save.minute;
                save.helpers.Add(new Helper { role = HelperRole.Technician, isHired = true, paidDay = 4 });
            });
            Assert.IsFalse(game.HasWorkingFan(game.Rooms[0]));
            yield return WaitFor(() => GameObject.Find("Technician") != null, 60f, "Pak Joko to come");
            yield return WaitFor(() => game.HasWorkingFan(game.Rooms[0]), 60f, "Pak Joko to finish");
            yield return null;
            Assert.IsNull(GameObject.Find("Technician"), "He goes when it is done.");
            Assert.AreEqual(1, game.DoneToday(HelperRole.Technician));
            Assert.IsFalse(game.Wallet.Transactions.Any(item => item.kind == TransactionKind.Technician), "His wage covers it.");
        }

        private static string WordsInRow(int row) => GameObject.Find("Phone row " + row).GetComponentInChildren<Text>().text;

        private static string WordsOnChoice(int number) => GameObject.Find("Choice " + number).GetComponentInChildren<Text>().text;

        /// <summary>Every answer has its own place, inside the panel and below the words.</summary>
        private static void AssertChoicesDontOverlap()
        {
            Canvas.ForceUpdateCanvases();
            Rect frame = OnScreen((RectTransform)GameObject.Find("Choice panel").transform, null);
            var places = Enumerable.Range(1, ChoicePanel.MostChoices).Select(i => GameObject.Find("Choice " + i)).Where(item => item != null).Select(item => OnScreen((RectTransform)item.transform, null)).ToList();
            foreach (string words in new[] { "Choice title", "Choice body" })
            {
                if (GameObject.Find(words) != null) places.Add(OnScreen(WordsOf(words).rectTransform, null));
            }
            for (int i = 0; i < places.Count; i++)
            {
                Assert.IsTrue(frame.Contains(places[i].min) && frame.Contains(places[i].max), "Place " + i + " is outside the panel.");
                for (int other = 0; other < i; other++) Assert.IsFalse(places[i].Overlaps(places[other]), $"Places {other} and {i} overlap.");
            }
        }

        /// <summary>No card or button of the main screen lies on another one.</summary>
        private static void AssertCardsApart()
        {
            string[] parts = { "Money card", "Clock card", "Speed button", "Skip button", "Goal strip", "Rooms card", "Order note", "Pause button", "Joystick", "Phone button", "Action button" };
            RectTransform[] shown = parts.Select(GameObject.Find).Where(item => item != null).Select(item => (RectTransform)item.transform).ToArray();
            for (int i = 0; i < shown.Length; i++)
            {
                for (int j = 0; j < i; j++) Assert.IsFalse(OnScreen(shown[i], null).Overlaps(OnScreen(shown[j], null)), $"{shown[i].name} covers {shown[j].name}.");
            }
        }

        /// <summary>Every row stays inside its card, and its name doesn't reach the amount.</summary>
        private static void AssertListFits(string list, string card)
        {
            Canvas.ForceUpdateCanvases();
            Rect frame = OnScreen((RectTransform)GameObject.Find(card).transform, null);
            for (int i = 1; GameObject.Find(list + " " + i) != null; i++)
            {
                var row = (RectTransform)GameObject.Find(list + " " + i).transform;
                Rect place = OnScreen(row, null);
                Assert.IsTrue(frame.Contains(place.min) && frame.Contains(place.max), list + " " + i + " sticks out.");
                Text name = WordsOf(list + " " + i + " name");
                float used = name.rectTransform.anchoredPosition.x + name.preferredWidth + WordsOf(list + " " + i + " amount").preferredWidth;
                // Rows in the hands are exactly this wide, apart from rounding.
                Assert.LessOrEqual(used, row.rect.width - 20f + 0.1f, name.text + " needs more room.");
            }
        }

        /// <summary>The part of the screen that something covers, in pixels, a little smaller because of rounding.</summary>
        private static Rect OnScreen(RectTransform item, Camera view)
        {
            var corners = new Vector3[4];
            item.GetWorldCorners(corners);
            Vector3 low = view == null ? corners[0] : view.WorldToScreenPoint(corners[0]);
            Vector3 high = view == null ? corners[2] : view.WorldToScreenPoint(corners[2]);
            bool isVisible = view == null || low.z > 0f && (low.x + high.x) * 0.5f > 0f;
            return isVisible ? Rect.MinMaxRect(low.x + 2f, low.y + 2f, high.x - 2f, high.y - 2f) : Rect.zero;
        }

        private static IEnumerator BuildStage(HotelDirector director, Room room)
        {
            director.Build(room);
            Assert.AreEqual(RoomState.Building, room.State);
            yield return WaitFor(() => room.State != RoomState.Building, 8f, "the workers to finish");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestPaysStaysAndLeavesAndTheRoomIsCleaned()
        {
            yield return Load();
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            game.TidyLand();
            director.Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            float openedAt = Time.time;

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2f, 0f, 7.8f));
            yield return WalkTo(new Vector3(4.5f, 0f, 7.8f));
            yield return WaitFor(() => game.GuestAtTable != null, 40f, "the guest to reach the table");
            yield return Press();
            panel.Choose(0); // Kamar 1. The guest pays at once.
            Assert.IsFalse(panel.IsOpen);
            Assert.AreEqual(RoomState.Reserved, game.Rooms[0].State);
            Assert.AreEqual(1075000, game.Wallet.Balance);

            Time.timeScale = 4f;
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Occupied, 40f, "the guest to reach the room");
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Dirty, 40f, "the guest to leave the room");
            yield return WaitFor(() => game.Guests.Count == 0, 50f, "the guest to leave the street");
            Time.timeScale = 1f;

            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Press();
            Assert.IsTrue(game.IsOwnerWorking, "One tap is enough.");
            yield return new WaitForSeconds(2f);
            Assert.IsTrue(game.IsOwnerWorking);
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            Assert.IsFalse(game.IsOwnerWorking, "Walking away stops the work.");
            double done = game.CleaningProgress(game.Rooms[0]);
            Assert.That(done, Is.InRange(0.2, 0.6));
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(done, game.CleaningProgress(game.Rooms[0]));
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State);

            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Press();
            Assert.IsTrue(game.IsOwnerWorking, "One tap also continues.");
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            Assert.IsFalse(owner.ControlsEnabled);
            phone.OpenApp(PhonePage.Skills);
            StringAssert.Contains("0/30", WordsOf("Phone row 1 words").text);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 9f, "the room to be cleaned while the phone is open");
            yield return null;
            yield return null;
            Assert.IsTrue(phone.IsOpen);
            StringAssert.Contains("10/30", WordsOf("Phone row 1 words").text);
            phone.Close();
            Assert.IsTrue(owner.ControlsEnabled);
            Assert.AreEqual(10, game.XpOf(Worker.Owner, Skill.Cleaning));

            Assert.AreEqual(1075000 + game.Stays[0].tip, game.Wallet.Balance);
            yield return WaitFor(() => game.GuestAtTable != null, 40f, "a second guest");
            Debug.Log($"Pace: {Time.time - openedAt:0} game seconds from opening until the second guest is at the table.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ClosingAndReopeningLosesNothing()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return Reopen();
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
            game.OpenBusiness();

            yield return WaitFor(() => game.GuestAtTable != null, 40f, "the guest to reach the table");
            yield return Reopen();
            Assert.AreEqual(0, game.Guests.Count);
            Assert.AreEqual(1000000, game.Wallet.Balance);

            yield return WaitFor(() => game.GuestAtTable != null, 40f, "a new guest to reach the table");
            game.AnswerQuestion();
            game.AssignRoom(game.Rooms[0]);
            Assert.IsTrue(game.CollectPayment());
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Occupied, 40f, "the guest to reach the room");
            yield return Reopen();
            Assert.AreEqual(RoomState.Occupied, game.Rooms[0].State);
            Assert.AreEqual(1075000, game.Wallet.Balance);

            yield return WaitFor(() => game.Rooms[0].State == RoomState.Dirty, 40f, "the guest to leave the room");
            yield return Reopen();
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State);
            Assert.AreEqual(1075000 + game.Stays[0].tip, game.Wallet.Balance);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ASecondGuestStaysUntilTheNextMorning()
        {
            yield return Load();
            Assert.AreEqual(GameClock.StartMinute, game.Clock.Minute);
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            Assert.AreEqual(GameClock.StartMinute, game.Clock.Minute, "The clock waits for the opening.");
            game.OpenBusiness();
            Time.timeScale = 4f;

            for (int guest = 1; guest <= 2; guest++)
            {
                yield return WaitFor(() => game.GuestAtTable != null, 60f, "guest " + guest);
                if (game.GuestAtTable.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
                else game.AnswerQuestion();
                game.AssignRoom(game.Rooms[0]);
                Assert.IsTrue(game.CollectPayment());
                yield return WaitFor(() => game.Rooms[0].State == RoomState.Occupied, 40f, "the guest to reach the room");
                yield return WaitFor(() =>
                {
                    CloseRecap();
                    BringTowel(); // Only does something when the guest asked.
                    game.StartSkipping();
                    return game.Rooms[0].State == RoomState.Dirty;
                }, 90f, "the guest to check out");
                game.CleanRoom(game.Rooms[0]);
            }

            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            long balance = game.Wallet.Balance;
            long minute = game.Clock.Minute;
            phone.OpenApp(PhonePage.History);
            for (int i = 0; i < 5; i++)
            {
                phone.Tap(i); // Opens a receipt, if this row has one.
                phone.Back();
                if (!phone.IsOpen) phone.Open();
                phone.OpenApp(PhonePage.History);
            }
            Assert.AreEqual(balance, game.Wallet.Balance, "Looking costs nothing.");
            yield return new WaitForSeconds(3f);
            Assert.Greater(game.Clock.Minute, minute, "The time goes on while the phone is open.");
            phone.Close();
            Assert.IsTrue(owner.ControlsEnabled);

            Assert.AreEqual(2, game.Clock.Day);
            Assert.AreEqual(2, game.ReviewCount);
            Assert.AreEqual(2, game.Stays[1].number);
            Assert.AreNotEqual(TowelState.Never, game.Stays[1].Towel);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheBreakfastDisplayIsBoughtAndSellsInTheMorning()
        {
            yield return Load();
            game.AddTestMoney(1000000);
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            Assert.IsNull(GameObject.Find("Breakfast site"), "The display waits for the first guest.");

            yield return WaitFor(() => game.GuestAtTable != null, 40f, "the guest to reach the table");
            game.AnswerQuestion();
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            Assert.IsNotNull(GameObject.Find("Breakfast site"));

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(0f, 0f, 6.2f));
            yield return WalkTo(GameObject.Find("Breakfast spot").transform.position);
            yield return Buy();
            Assert.IsTrue(game.HasBreakfastDisplay);
            Assert.IsNotNull(GameObject.Find("Breakfast display"));
            Assert.IsNull(GameObject.Find("Breakfast site"));

            Time.timeScale = 4f;
            yield return WaitFor(() =>
            {
                CloseRecap();
                game.CleanRoom(game.Rooms[0]);
                if (game.GuestAtTable != null)
                {
                    if (game.GuestAtTable.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
                    else game.AnswerQuestion();
                    game.AssignRoom(game.Rooms[0]);
                    game.CollectPayment();
                }
                BringTowel();
                game.StartSkipping();
                return game.Mornings.Any(morning => morning.day == 2);
            }, 200f, "the next morning");
            Assert.IsNotNull(GameObject.Find("Breakfast portion 1"), "The display always looks full, also after the sale.");
            int sold = game.Mornings.Last().buyers;
            Assert.Greater(sold, 0);
            Assert.AreEqual(sold * 15000, game.Wallet.Transactions.Last(item => item.kind == TransactionKind.BreakfastSales).amount);
            Assert.AreEqual(sold * 9000, game.SummaryOf(2).FoodCost);

            // The next morning the owner cooks. The display still stands next to the owner.
            yield return WaitFor(() =>
            {
                CloseRecap();
                HostGuest();
                game.CleanRoom(game.Rooms[0]);
                game.StartSkipping();
                return game.CanCookBreakfast;
            }, 200f, "the third day");
            Time.timeScale = 1f;
            yield return null;
            CloseRecap();
            yield return null;
            yield return null;
            Assert.IsNotNull(GameObject.Find("Breakfast portion 1"));
            var info = (RectTransform)GameObject.Find("Safe area").transform.Find("Info panel"); // A message can hide it for a moment.
            Text about = info.Find("Info body").GetComponent<Text>();
            StringAssert.Contains("09.00", about.text);
            Assert.LessOrEqual(about.preferredHeight - about.rectTransform.anchoredPosition.y, info.rect.height, "The words fall out of the card.");
            yield return Press();
            Assert.IsTrue(game.IsOwnerCooking, "One tap is enough.");
            yield return WaitFor(() => game.IsBreakfastCooked, 12f, "the breakfast to be ready");
            Assert.AreEqual(10, game.XpOf(Worker.Owner, Skill.Cooking));
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheBedIsMadeAfterCleaning()
        {
            TestScene.MakesBeds = true;
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            Time.timeScale = 4f;
            yield return HostUntilDirty();
            Time.timeScale = 1f;

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            var sheet = UnityEngine.Object.FindFirstObjectByType<TidySheetScreen>();
            sheet.Open();
            Assert.IsFalse(sheet.IsOpen, "The room is cleaned first.");
            yield return Press();
            yield return WaitFor(() => sheet.IsOpen, 12f, "the bed to show when the room is clean");
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State);
            sheet.TapPlace(0);
            sheet.TapPiece(0);
            sheet.TapPlace(1);
            sheet.TapPlace(0);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State, "One corner is still loose.");
            sheet.WorkNormally(); // Later.
            Assert.IsTrue(owner.ControlsEnabled);
            Assert.IsTrue(game.CanTidySheet(game.Rooms[0]));

            yield return Reopen();
            Time.timeScale = 1f;
            Assert.IsTrue(game.CanTidySheet(game.Rooms[0]), "The bed still waits.");
            sheet = UnityEngine.Object.FindFirstObjectByType<TidySheetScreen>();
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Press();
            Assert.IsTrue(sheet.IsOpen);
            long minute = game.Clock.Minute;
            sheet.MovePiece(0, Vector2.zero);
            sheet.DropPiece(0); // Too far away. Nothing is lost.
            sheet.MovePiece(0, new Vector2(310f, 150f));
            sheet.DropPiece(0);
            sheet.TapPiece(1);
            sheet.TapPlace(1);
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
            Assert.AreEqual(minute, game.Clock.Minute);
            Assert.AreEqual(1, game.TidySheets);
            yield return WaitFor(() => !sheet.IsOpen, 3f, "the bed to close");
            Assert.IsTrue(owner.ControlsEnabled);
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator ThreeStaysReachLevelTwoAndOfferTheTerrace()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Level);
            phone.Back();
            Assert.IsTrue(phone.IsOpen, "Back from the level page shows the first page.");
            phone.Close();

            Time.timeScale = 4f;
            for (int i = 0; i < 3; i++)
            {
                Assert.IsNull(GameObject.Find("Level 2 look"));
                yield return HostUntilDirty();
                game.CleanRoom(game.Rooms[0]);
            }
            Assert.AreEqual(2, game.Level);
            Assert.IsNotNull(GameObject.Find("Level 2 look"));
            Assert.IsNull(GameObject.Find("Level 3 look"));

            // Level 2 also offers the terrace.
            Time.timeScale = 1f;
            game.AddTestMoney(1000000);
            Assert.IsNotNull(GameObject.Find("Canopy site"));
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2f, 0f, 7.8f));
            yield return WalkTo(new Vector3(4.8f, 0f, 9.3f));
            yield return Buy();
            yield return null;
            Assert.IsTrue(game.HasCanopy);
            Assert.IsNotNull(GameObject.Find("Canopy"));
            Assert.IsNull(GameObject.Find("Canopy site"));
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator SariIsHiredInTheYardAndCleansARoom()
        {
            yield return Load();
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            game.TidyLand();
            director.Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestMoney(1200000);
            Assert.IsNull(GameObject.Find("Sari corner"));
            for (int i = 0; i < 3; i++)
            {
                director.Build(game.Rooms[1]);
                yield return WaitFor(() => game.Rooms[1].State != RoomState.Building, 8f, "a step of Kamar 2");
            }
            game.AddTestStays(12);
            Assert.AreEqual(4, game.Level);
            Assert.IsNotNull(GameObject.Find("Sari corner"));

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2f, 0f, 8f));
            // Out of reach of the reception. A guest who waits there comes first, also when Sari is closer.
            yield return WalkTo(new Vector3(6.3f, 0f, 8.6f));
            var sari = UnityEngine.Object.FindFirstObjectByType<CleanerSpot>();
            yield return WaitFor(() => interactor.Current == sari && sari.ActionLabel != "", 30f, "Sari to reach her corner");
            yield return Press();
            Assert.IsTrue(panel.IsOpen);
            panel.Choose(1); // Not now.
            Assert.IsFalse(panel.IsOpen);
            Assert.IsFalse(game.IsCleanerLookingForWork);
            yield return null;
            yield return null;
            Assert.AreEqual("", sari.ActionLabel, "She goes home, and nobody talks to an empty corner.");
            Assert.AreEqual("", sari.InfoTitle, "No second window with the offer stays.");

            // She can still be hired later.
            director.TalkToCleaner();
            panel.Choose(0); // Hire her.
            Assert.IsTrue(game.Cleaner.IsHired);
            panel.Choose(0); // Close her answer.
            Assert.IsFalse(panel.IsOpen);

            // She goes home until her first morning. Kamar 2 comes first.
            director.TalkToCleaner();
            panel.Choose(1);
            Assert.IsTrue(panel.IsOpen);
            panel.Choose(2);
            Assert.AreEqual(2, game.Cleaner.FirstRoom);
            panel.Choose(0);
            Assert.IsFalse(panel.IsOpen);

            Time.timeScale = 4f;
            yield return WaitFor(() =>
            {
                HostGuest();
                game.StartSkipping();
                return game.Cleaner.RoomsCleaned > 0;
            }, 160f, "Sari to clean a room");
            Assert.AreEqual(TransactionKind.Wage, game.Wallet.Transactions.Last(item => item.amount == -game.CleanerWage).kind);
            Assert.IsNotNull(GameObject.Find("Sari body"), "She is in the yard while she works.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestAsksForAFanAndTheOwnerRepairsOne()
        {
            var economy = UnityEditor.AssetDatabase.LoadAssetAtPath<EconomyConfig>("Assets/_Game/Data/EconomyConfig.asset");
            float usualWish = economy.fanWishChance, usualBargain = economy.bargainChance;
            economy.fanWishChance = 1f; // Only until the scene has read it.
            economy.bargainChance = 0f;
            try
            {
                IEnumerator load = Load();
                while (load.MoveNext()) yield return load.Current;
            }
            finally
            {
                economy.fanWishChance = usualWish;
                economy.bargainChance = usualBargain;
            }
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.AddTestMoney(1000000);
            game.OpenBusiness();
            game.BuyMattress(game.Rooms[0]);
            Assert.IsNull(GameObject.Find("Kamar 1 fan"), "Nobody has bought a fan yet.");

            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 60f, "a guest");
            Time.timeScale = 1f;
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2f, 0f, 7.8f));
            yield return WalkTo(new Vector3(4.5f, 0f, 7.8f));
            yield return Press();
            StringAssert.Contains("kipas", WordsOf("Talk words").text);
            panel.Choose(1); // No fan, but a discount.
            panel.Choose(0); // Kamar 1.
            Assert.AreEqual(90000, game.Stays[0].Total);

            // The same guest, but in a room with a fan that has just broken.
            Time.timeScale = 4f;
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Occupied, 40f, "the guest to reach the room");
            SaveData save = game.ToSave();
            save.rooms[0].hasFan = true;
            save.brokenFanRoom = 1;
            save.fanBrokenAt = save.minute;
            save.stays[0].hadFan = true;
            save.stays[0].checkOutAt = save.minute + 1000;
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().enabled = false;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            Assert.IsNotNull(GameObject.Find("Kamar 1 fan"));
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Press();
            Assert.IsTrue(panel.IsOpen, "The door asks who repairs it.");
            StringAssert.Contains("20", GameObject.Find("Choice 1").GetComponentInChildren<Text>().text);
            panel.Choose(0); // The owner does it.
            Assert.IsTrue(game.IsOwnerRepairing);
            Time.timeScale = 4f;
            yield return WaitFor(() => game.HasWorkingFan(game.Rooms[0]), 25f, "the owner to repair the fan");
            Assert.AreEqual(20, game.XpOf(Worker.Owner, Skill.Repair));
            Assert.IsFalse(game.Stays[0].fanFailed);

            // The same again with an AC in the place of the fan.
            save = game.ToSave();
            save.rooms[0].hasAc = true;
            save.brokenFanRoom = 1;
            save.fanBrokenAt = save.minute;
            save.stays[0].checkOutAt = save.minute + 1000;
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().enabled = false;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            Assert.IsNull(GameObject.Find("Kamar 1 fan"));
            Assert.IsNotNull(GameObject.Find("Kamar 1 AC"));
            Assert.IsNotNull(GameObject.Find("Kamar 1 AC machine"));
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return Press();
            StringAssert.Contains("AC", WordsOf("Choice body").text);
            StringAssert.Contains("30", GameObject.Find("Choice 1").GetComponentInChildren<Text>().text);
            panel.Choose(1); // The technician does it.
            Assert.AreEqual(1, game.Wallet.Transactions.Count(item => item.kind == TransactionKind.Technician));
            Assert.Greater(game.Fans.TechnicianDoneAt, game.Clock.Minute);
        }

        /// <summary>The wrap-up at midnight stops the clock until the player closes it.</summary>
        private static void CloseRecap() => UnityEngine.Object.FindFirstObjectByType<DayRecap>().Close();

        /// <summary>From the storage straight to Kamar 1, if the guest there asked for a towel.</summary>
        private void BringTowel()
        {
            if (game.MustVisitStorage) game.UseStorage();
            game.BringTowel(game.Rooms[0]);
        }

        /// <summary>Serves the guest at the table, and brings the towel if someone waits for it.</summary>
        private void HostGuest()
        {
            CloseRecap();
            if (game.GuestAtTable != null)
            {
                if (game.GuestAtTable.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
                else game.AnswerQuestion();
                game.AssignRoom(game.Rooms.FirstOrDefault(room => room.State == RoomState.Ready) ?? game.Rooms[0]);
                game.CollectPayment();
            }
            BringTowel();
        }

        private IEnumerator HostUntilDirty()
        {
            yield return WaitFor(() =>
            {
                HostGuest();
                game.StartSkipping();
                return game.Rooms[0].State == RoomState.Dirty;
            }, 120f, "the room to be used");
        }

        [UnityTest]
        public IEnumerator ThePhoneTurnsThePagesOfTheHistory()
        {
            yield return Load();
            for (int i = 1; i <= 7; i++) game.AddTestMoney(i);
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.History);
            Assert.AreEqual("+Rp7", ValueInRow(1));
            Assert.AreEqual("+Rp3", ValueInRow(5));
            Assert.IsNull(GameObject.Find("Phone newer"));
            GameObject.Find("Phone older").GetComponent<Button>().onClick.Invoke();
            Assert.AreEqual("+Rp2", ValueInRow(1));
            Assert.IsNull(GameObject.Find("Phone row 4"), "Seven times test money and the first balance are eight rows.");
            Assert.IsNull(GameObject.Find("Phone older"));
            phone.Back();
            phone.Close();
            Assert.IsTrue(owner.ControlsEnabled);
        }

        [UnityTest]
        public IEnumerator EveryPictureOnThePhoneOpensItsApp()
        {
            yield return Load();
            SaveData save = game.ToSave();
            save.apps = Enum.GetValues(typeof(PhoneApp)).Cast<PhoneApp>().ToList();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().enabled = false;
            SaveFile.Write(save);
            yield return Reopen();
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Phone home"));
            Assert.IsNull(GameObject.Find("Phone title"));
            for (int i = 1; i <= 9; i++)
            {
                Text name = WordsOf($"Phone app {i} name");
                Assert.LessOrEqual(name.preferredWidth, name.rectTransform.rect.width, name.text);
                GameObject.Find("Phone app " + i).GetComponent<Button>().onClick.Invoke();
                Assert.IsNull(GameObject.Find("Phone home"));
                Assert.IsNotNull(GameObject.Find("Phone app picture"));
                phone.Back();
                Assert.IsNotNull(GameObject.Find("Phone home"));
            }
            phone.OpenApp(PhonePage.Prices);
            phone.Tap(0); // The hotel has no rooms yet, so its name is the only line.
            Assert.IsFalse(phone.IsOpen);
            var names = UnityEngine.Object.FindFirstObjectByType<HotelNameScreen>();
            Assert.IsTrue(names.IsOpen);
            string before = game.HotelName;
            names.Confirm();
            Assert.AreEqual(before, game.HotelName, "Without typing, the name stays the same.");
            Assert.IsTrue(owner.ControlsEnabled);
        }

        [UnityTest]
        public IEnumerator NewAppsAppearOnThePhoneOneAfterTheOther()
        {
            yield return Load();
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Phone app 1"));
            Assert.IsNotNull(GameObject.Find("Phone app 5"));
            foreach (int other in new[] { 2, 3, 4, 6, 7, 8, 9 }) Assert.IsNull(GameObject.Find("Phone app " + other));
            var second = (RectTransform)GameObject.Find("Phone app 5").transform;
            Vector2 place = second.anchoredPosition;
            phone.Close();

            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            game.AddTestStays(1);
            yield return null;
            Assert.IsNotNull(GameObject.Find("Phone button new"));
            phone.Open();
            yield return null;
            Assert.AreEqual(place, second.anchoredPosition, "The apps that were there don't move.");
            Assert.IsNotNull(GameObject.Find("Phone app 2 new"));
            Assert.AreEqual("Baru", GameObject.Find("Phone app 2 new").GetComponentInChildren<Text>().text);
            Assert.IsNotNull(GameObject.Find("Phone app 7 new"));
            GameObject.Find("Phone app 2").GetComponent<Button>().onClick.Invoke();
            phone.Back();
            Assert.IsNull(GameObject.Find("Phone app 2 new"));
            GameObject.Find("Phone app 7").GetComponent<Button>().onClick.Invoke();
            phone.Close();
            yield return null;
            Assert.IsNull(GameObject.Find("Phone button new"));
        }

        [UnityTest]
        public IEnumerator ARegularCustomerIsChosenInTheShop()
        {
            yield return Load();
            game.AddTestMoney(5000000);
            game.TidyLand();
            for (int i = 0; i < 4; i++)
            {
                if (i == 1) game.OpenBusiness();
                Room room = game.Rooms[i == 0 ? 0 : 1];
                game.StartBuilding(room);
                game.FinishBuilding(room);
            }
            game.AddTestStays(12);
            Assert.AreEqual(4, game.Level);
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Stock);
            phone.Tap(1); // The wholesaler, below Bu Sri.
            Assert.AreEqual(-1, game.Stock.Regular, "The first tap only chooses.");
            phone.Tap(1);
            Assert.AreEqual(1, game.Stock.Regular);
            StringAssert.DoesNotContain("Langganan", WordsOf("Phone row 1 words").text, "Afterwards it stands at the end.");
            const int auto = 5; // The last row of the first page.
            StringAssert.StartsWith("Belanja otomatis", WordsInRow(auto));
            Assert.AreEqual("Mati", ValueInRow(auto));
            phone.Tap(auto - 1);
            Assert.AreEqual("Nyala", ValueInRow(auto));
            Assert.IsTrue(game.OrdersAutomatically);
            phone.Close();
        }

        [UnityTest]
        public IEnumerator TheFirstStarIsEarnedInThePhoneAndShowsOnTheSign()
        {
            yield return Load();
            game.AddTestMoney(9000000);
            game.TidyLand();
            for (int i = 0; i < 4; i++)
            {
                if (i == 1) game.OpenBusiness();
                Room room = game.Rooms[i == 0 ? 0 : 1];
                game.StartBuilding(room);
                game.FinishBuilding(room);
            }
            game.AddTestStays(12);
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Level);
            phone.Tap(4);
            Assert.AreEqual(0, game.Stars, "Something is still missing.");
            phone.Close();
            yield return null;
            StringAssert.DoesNotContain("★", WordsOf("Business sign text words").text);

            foreach (Room room in game.Rooms.Take(2))
            {
                Assert.IsTrue(game.BuyMattress(room));
                Assert.IsTrue(game.BuyFan(room));
            }
            Assert.IsTrue(game.BuyBreakfastDisplay());
            Assert.IsTrue(game.BuyCanopy());
            phone.Open();
            phone.OpenApp(PhonePage.Level);
            phone.Tap(0); // It comes first now that it can be asked for.
            Assert.AreEqual(1, game.Stars);
            Assert.IsFalse(phone.IsOpen, "The player sees the sign and the news.");
            StringAssert.Contains("★", WordsOf("Business sign text words").text);
        }

        [UnityTest]
        public IEnumerator OnlyAWatchedAdBringsTheDelivery()
        {
            yield return Load();
            game.AddTestMoney(1000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(8);
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 0));
            int before = game.Stock.AmountOf(StockItem.Soap);
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            var ads = UnityEngine.Object.FindFirstObjectByType<AdScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Stock);
            StringAssert.StartsWith("Sabun", WordsOf("Phone row 2 words").text, "The ad doesn't move the items.");
            phone.Tap(4); // Below three items and the bigger storage.
            Assert.IsTrue(ads.IsOpen);
            yield return null;
            Assert.AreEqual("Ad screen", TopmostAt("Phone row 2"), "Nothing behind the ad can be tapped.");
            ads.Close();
            Assert.AreEqual(before, game.Stock.AmountOf(StockItem.Soap), "Closing early gives nothing.");
            phone.Tap(4);
            yield return new WaitForSecondsRealtime(5.5f);
            Assert.AreEqual(before, game.Stock.AmountOf(StockItem.Soap));
            ads.Close();
            Assert.AreEqual(before + 2, game.Stock.AmountOf(StockItem.Soap));
            phone.Close();
            Assert.IsTrue(owner.ControlsEnabled);
        }

        [UnityTest]
        public IEnumerator TheBankAppMovesMoney()
        {
            yield return Load();
            game.AddTestMoney(1000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(8);
            Assert.AreEqual(3, game.Level);
            long before = game.Wallet.Balance;
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Bank);
            phone.Tap(2);
            phone.Tap(2);
            Assert.AreEqual("Rp200.000", ValueInRow(1));
            Assert.AreEqual(before - 200000, game.Wallet.Balance);
            phone.Tap(4);
            Assert.AreEqual("Rp0", ValueInRow(1));
            Assert.AreEqual(before, game.Wallet.Balance);
            phone.Close();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ThePhoneKeepsTheStoriesOfGuests()
        {
            TestScene.EverybodyRests = true;
            yield return Load();
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(2);

            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Reviews);
            StringAssert.DoesNotContain("Cerita tamu", WordsInRow(2), "Nobody told anything yet.");
            phone.Close();

            game.Stays[0].toldStory = true;
            phone.Open();
            phone.OpenApp(PhonePage.Reviews);
            StringAssert.StartsWith("Cerita tamu", WordsInRow(2));
            Assert.AreEqual("1/36", ValueInRow(2));
            phone.Tap(1);
            StringAssert.StartsWith("Bu Ratih", WordsInRow(1));
            Assert.AreEqual("1/3", ValueInRow(1));
            Assert.IsNull(GameObject.Find("Phone row 2"), "Only who told something.");
            phone.Tap(0);
            StringAssert.Contains("cucu pertama", WordsInRow(1));
            StringAssert.Contains("belum selesai", WordsInRow(2));
            phone.Back();
            StringAssert.StartsWith("Bu Ratih", WordsInRow(1));
            phone.Back();
            StringAssert.StartsWith("Keluhan minggu ini", WordsInRow(1));
            phone.Close();
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ThePlayerSetsAPriceSaysNoAndReadsAReview()
        {
            TestScene.EverybodyRests = true;
            yield return Load();
            Text speech = WordsOf("Guest speech"); // Without words it is switched off and can't be found.
            game.AddTestMoney(5000000);
            game.TidyLand();
            foreach (Room room in game.Rooms.Take(2))
            {
                game.StartBuilding(room);
                game.FinishBuilding(room);
                if (room.Number == 1) game.OpenBusiness();
            }
            while (!game.Rooms[1].IsBuilt && game.StartBuilding(game.Rooms[1])) game.FinishBuilding(game.Rooms[1]);
            game.AddTestStays(1);

            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Prices);
            phone.Tap(0); // Kamar 1.
            phone.Tap(1); // Dearer.
            Assert.AreEqual("Rp80.000", ValueInRow(1));
            phone.Tap(3);
            Assert.AreEqual(0, game.Rooms[0].PriceChange);
            phone.Tap(2); // Cheaper.
            Assert.AreEqual(70000, game.RoomPrice(game.Rooms[0]));
            phone.Back();
            Assert.AreEqual("Rp70.000", ValueInRow(1));
            phone.Back();
            phone.OpenApp(PhonePage.Reviews);
            StringAssert.StartsWith("Keluhan minggu ini", WordsInRow(1));
            Assert.AreEqual("Lihat", ValueInRow(1));
            phone.Tap(0);
            StringAssert.StartsWith("1 ulasan", WordsInRow(1));
            StringAssert.StartsWith("Kasur tipis: 1 tamu (Kamar 1)", WordsInRow(2));
            phone.Back();
            phone.Tap(1); // The only review, below the complaints.
            StringAssert.Contains("Suka: ", GameObject.Find("Phone row 2").GetComponentInChildren<Text>().text);
            phone.Back();
            phone.Close();

            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 60f, "a guest");
            Time.timeScale = 1f;
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2f, 0f, 7.8f));
            yield return WalkTo(new Vector3(4.5f, 0f, 7.8f));
            yield return Press();
            StringAssert.Contains("istirahat", WordsOf("Choice title").text);
            StringAssert.Contains("Rp40.000", GameObject.Find("Choice 1").GetComponentInChildren<Text>().text);
            Assert.IsNull(GameObject.Find("Choice 4"));
            panel.Choose(2); // Sorry, no.
            Assert.AreEqual(MissedReason.Declined, game.Missed.Last().reason);
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
            GameTexts texts = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Texts;
            string[] answers = Enumerable.Range(1, texts.CountLines("say.declined")).Select(line => texts.Get("say.declined." + line)).ToArray();
            yield return WaitFor(() => answers.Any(speech.text.Contains), 1f, "the guest's answer");

            panel.Show("Empat", "", new Choice("1", null), new Choice("2", null), new Choice("3", null), new Choice("4", null));
            Assert.IsNotNull(GameObject.Find("Choice 4"), "Three rooms and a no need four buttons.");
            Color ColourOf(int number) => GameObject.Find("Choice " + number).GetComponent<Button>().targetGraphic.color;
            for (int i = 1; i <= 4; i++) Assert.AreEqual(Color.white, ColourOf(i), "Nothing is chosen yet.");
            var mouse = new PointerEventData(EventSystem.current);
            ExecuteEvents.Execute(GameObject.Find("Choice 3"), mouse, ExecuteEvents.pointerEnterHandler);
            Assert.AreNotEqual(Color.white, ColourOf(3), "The answer under the mouse has the colour.");
            Assert.AreEqual(Color.white, ColourOf(1));
            ExecuteEvents.Execute(GameObject.Find("Choice 3"), mouse, ExecuteEvents.pointerExitHandler);
            Assert.AreEqual(Color.white, ColourOf(3));
            panel.Choose(3);
            Assert.IsFalse(panel.IsOpen);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestComesOutsideAndHasAChat()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestStays(1); // So this guest stays for a whole night.
            Assert.IsNull(GameObject.Find("Kamar 1 sleeping guest"));
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 60f, "a guest");
            if (game.GuestAtTable.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
            else game.AnswerQuestion();
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Occupied, 40f, "the guest to reach the room");
            yield return null;
            Assert.IsNotNull(GameObject.Find("Kamar 1 sleeping guest"), "Everyone goes to bed first.");
            Assert.AreEqual(0.52f, GameObject.Find("Kamar 1 sleeper body").GetComponent<Renderer>().bounds.min.y, 0.03f, "On the thin mattress, not above it.");
            Assert.AreEqual(Symbol.Occupied, SignOfRoom1());

            Guest guest = game.GuestIn(game.Rooms[0]);
            yield return WaitFor(() =>
            {
                BringTowel(); // Only does something when the guest asked.
                return UnityEngine.Object.FindObjectsByType<ChatSpot>(FindObjectsSortMode.None).Any(spot => spot.ActionLabel == "Ngobrol");
            }, 90f, "the guest to come outside");
            Assert.IsNull(GameObject.Find("Kamar 1 awake guest"), "One guest is in one place.");
            yield return null;
            Assert.IsNull(GameObject.Find("Kamar 1 sleeping guest"));
            Assert.AreEqual(Symbol.Occupied, SignOfRoom1(), "The room is still taken.");
            ChatSpot chat = UnityEngine.Object.FindObjectsByType<ChatSpot>(FindObjectsSortMode.None).First(spot => spot.ActionLabel == "Ngobrol");
            StringAssert.Contains("Kamar 1", chat.InfoBody);
            chat.Act();
            Assert.IsFalse(game.CanChatWith(guest));

            game.StartSkipping();
            yield return null;
            yield return WaitFor(() => GameObject.Find("Kamar 1 awake guest") != null || GameObject.Find("Kamar 1 sleeping guest") != null, 2f, "the guest to be in again while the time runs fast");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestFreshensUpInTheBathroomAfterTheFirstRest()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestStays(1); // So this guest stays for a whole night.
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 60f, "a guest");
            if (game.GuestAtTable.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
            else game.AnswerQuestion();
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Occupied, 40f, "the guest to reach the room");
            long movedInAt = game.Clock.Minute;

            var bathroom = UnityEngine.Object.FindFirstObjectByType<BathroomFixtures>();
            yield return WaitFor(() =>
            {
                BringTowel(); // Only does something when the guest asked.
                return bathroom.IsUsed(BathroomUse.Toilet) || bathroom.IsUsed(BathroomUse.Shower);
            }, 90f, "the guest to use the toilet or the shower");
            Assert.GreaterOrEqual(game.Clock.Minute - movedInAt, 120, "Not soon after moving in: everyone rests first.");
            Assert.IsTrue(bathroom.HasGuest, "Nobody else comes in now.");
            yield return WaitFor(() => bathroom.IsDoorClosed, 2f, "the door to close");
            foreach (BathroomSpot spot in UnityEngine.Object.FindObjectsByType<BathroomSpot>(FindObjectsSortMode.None)) Assert.IsFalse(spot.CanAct, spot.name);
            yield return WaitFor(() => bathroom.IsUsed(BathroomUse.Sink), 20f, "the guest to wash their hands");
            yield return WaitFor(() => !bathroom.HasGuest, 20f, "the bathroom to be free again");
            yield return WaitFor(() => !bathroom.IsDoorClosed, 2f, "the door to open");
            yield return WaitFor(() => GameObject.Find("Kamar 1 sleeping guest") != null, 60f, "the guest to go back to bed");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheBathroomDoorClosesBehindEitherOwner()
        {
            foreach (OwnerLook look in new[] { OwnerLook.Girl, OwnerLook.Boy })
            {
                yield return Load();
                game.TidyLand(); // The bathroom comes with the tidy land.
                FinishRoom(1);
                game.OpenBusiness();
                SaveData save = game.ToSave();
                save.ownerLook = look;
                yield return null;
                SaveFile.Write(save);
                yield return Reopen();
                Time.timeScale = 1f;
                var bathroom = UnityEngine.Object.FindFirstObjectByType<BathroomFixtures>();
                Assert.IsFalse(bathroom.IsDoorClosed, look.ToString());
                MoveTo(bathroom.transform.TransformPoint(new Vector3(0.5f, 0.1f, -0.1f)));
                yield return WaitFor(() => bathroom.IsDoorClosed, 3f, "the door to close behind " + look);
                MoveTo(bathroom.transform.TransformPoint(new Vector3(2.2f, 0.1f, -0.1f)));
                yield return WaitFor(() => !bathroom.IsDoorClosed, 3f, "the door to open for " + look);
            }
        }

        [UnityTest]
        public IEnumerator EveryRoomSignKnowsWhenItsRoomIsOpen()
        {
            yield return Load();
            RoomRow[] rows = UnityEngine.Object.FindObjectsByType<RoomRow>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 1; i <= game.Rooms.Count; i++)
            {
                // The rooms upstairs are switched off until there is a floor for them, and Find skips those.
                Transform room = UnityEngine.Object.FindObjectsByType<RoomView>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single(view => view.name == "Kamar " + i).transform;
                Assert.AreEqual(1, rows.Count(row => row.Has(room)), room.name);
            }
        }

        /// <summary>From the message on the phone, the day before the wedding, to the result in the wrap-up.</summary>
        [UnityTest]
        public IEnumerator ARoomCanBeBookedByPhoneForTheWedding()
        {
            const int wedding = 13;
            TestScene.TakesBookings = true;
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestStays(4);
            yield return ContinueOnQuietDay(wedding - 1, 9 * 60 - 1);
            StringAssert.Contains("hajatan", UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Texts.EventName(game.NextEventNumber));
            game.PassTime(1.5);
            Assert.IsTrue(game.HasBookingToAnswer);
            yield return null;
            Button phoneButton = GameObject.Find("Phone button").GetComponent<Button>();
            Assert.IsNull(GameObject.Find("Phone button icon"), "The words need its place.");
            StringAssert.StartsWith("Pesan", phoneButton.GetComponentInChildren<Text>().text);
            phoneButton.onClick.Invoke();
            Assert.AreEqual("Pesan", WordsOf("Phone title").text);
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            StringAssert.Contains("bintang 1", WordsOf("Phone clock").text, "What a broken promise costs.");
            phone.Tap(1); // The message, and then Kamar 1.
            Assert.IsTrue(game.HasBookedGuest);
            phone.Back();
            Text line = WordsOf("Phone home line");
            StringAssert.Contains("Pesanan: besok 14.00", line.text);
            Assert.LessOrEqual(line.preferredHeight, line.rectTransform.rect.height);
            phone.Close();

            yield return ContinueOnQuietDay(wedding, 14 * 60 - 1);
            Assert.AreEqual(Symbol.Reserved, SignOfRoom1());
            StringAssert.Contains("disimpan", Plain(WordsOf("Goal words").text));
            yield return WaitFor(() => game.GuestAtTable != null, 40f, "the booked guest");
            Assert.IsTrue(game.GuestAtTable.IsBooked);
            Time.timeScale = 1f;
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().ServeGuest();
            panel.Choose(0); // Kamar 1. There is no way to say no.
            Assert.AreEqual(BookingState.Kept, game.Booking.state);

            yield return ContinueOnQuietDay(wedding, 23 * 60 + 59);
            yield return WaitFor(() => UnityEngine.Object.FindFirstObjectByType<DayRecap>().IsOpen, 10f, "midnight");
            Text extra = WordsOf("Recap extra");
            StringAssert.StartsWith("Pesanan beres", extra.text);
            Assert.LessOrEqual(extra.preferredHeight, extra.rectTransform.rect.height);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheBookedGuestWaitsAtTheGateUntilTheRoomIsClean()
        {
            const int wedding = 13;
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestStays(4);
            var booking = new Booking { day = wedding, guestNumber = 1, state = BookingState.Accepted, roomNumber = 1, price = 75000 };
            yield return ContinueOnQuietDay(wedding, 13 * 60 + 39, booking);
            yield return WaitFor(() => game.IsBookedGuestWaiting, 20f, "14.00");
            yield return WaitFor(IsSomeoneBesideTheGate, 5f, "the booked guest at the gate");
            Assert.IsTrue(game.CleanRoom(game.Rooms[0]));
            yield return WaitFor(() => game.GuestAtTable != null, 30f, "the booked guest at the table");
            Assert.IsTrue(game.GuestAtTable.IsBooked);
            Assert.IsFalse(IsSomeoneBesideTheGate(), "It is the same person.");

            yield return ContinueOnQuietDay(wedding, 14 * 60 + 5, booking);
            yield return WaitFor(IsSomeoneBesideTheGate, 5f, "the booked guest after loading");
            yield return WaitFor(() => game.Booking.state == BookingState.Broken, 20f, "14.30");
            yield return WaitFor(() => !IsSomeoneBesideTheGate(), 10f, "the guest to leave");
        }

        private static bool IsSomeoneBesideTheGate()
        {
            Vector3 place = GameObject.Find("Point booked guest").transform.position;
            return UnityEngine.Object.FindObjectsByType<GuestActor>(FindObjectsSortMode.None).Any(actor => Vector3.Distance(actor.transform.position, place) < 0.5f);
        }

        /// <summary>Saves, and continues at another time of a day on which nobody comes by themselves. With a booking, Kamar 1 is dirty.</summary>
        private IEnumerator ContinueOnQuietDay(int day, int minuteOfDay, Booking dirtyRoomFor = null)
        {
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(day) + minuteOfDay;
            save.plannedDay = day;
            save.visitors.Clear();
            if (dirtyRoomFor != null)
            {
                save.booking = dirtyRoomFor;
                save.rooms[0].state = RoomState.Dirty;
            }
            yield return null; // Saving happens at the end of the frame.
            SaveFile.Write(save);
            yield return Reopen();
        }

        private static Symbol SignOfRoom1() => SignOf(1).Icon;

        private static RoomMarker SignOf(int number) => GameObject.Find($"Kamar {number} marker").GetComponent<RoomMarker>();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator ATidyYardAndAnInvitationBringAGuest()
        {
            TestScene.HasPeopleInStreet = true;
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestStays(2);
            yield return null;
            Assert.IsNull(GameObject.Find("Leaves 1"));
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(2) + 6 * 60 - 1;
            save.plannedDay = 2; // And nobody comes today by themselves.
            save.visitors.Clear();
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            yield return WaitFor(() => GameObject.Find("Leaves 1") != null, 5f, "the leaves to fall");
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(0.6f, 0f, 6.2f));
            interactor.PressButton();
            yield return WaitFor(() => !game.HasLeaves(1), 4f, "the leaves to be swept");
            interactor.ReleaseButton();
            game.Sweep(0);
            game.Sweep(2);
            Assert.IsTrue(game.IsYardTidy);

            Assert.IsTrue(game.BuyMattress(game.Rooms[0]), "Otherwise the goal is to buy it.");
            game.PassTime(150);
            yield return WaitFor(() => Plain(WordsOf("Goal words").text).StartsWith("Kamar kosong"), 2f, "the goal to follow the time");
            InviteSpot passerby = null;
            yield return WaitFor(() =>
            {
                passerby = UnityEngine.Object.FindObjectsByType<InviteSpot>(FindObjectsSortMode.None).FirstOrDefault(spot => spot.ActionLabel != "");
                return passerby != null;
            }, 40f, "someone in the street");
            Vector3 place = passerby.transform.position;
            passerby.Act();
            Assert.IsTrue(passerby.IsAccepted);
            Assert.IsFalse(game.CanInvite, "One guest at a time.");
            yield return null;
            yield return null;
            Assert.AreEqual(1, game.Guests.Count);
            Assert.Less(Vector3.Distance(place, passerby.transform.position), 1f, "The guest comes from where they were asked.");
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 40f, "the guest to reach the table");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator AVehicleBringsTheOrderAndTheOwnerFetchesIt()
        {
            TestScene.BoxesWaitAtGate = true;
            yield return Load();
            game.AddTestMoney(1000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(2);
            yield return null;
            Assert.IsNull(GameObject.Find("Delivery motorbike"));
            int before = game.Stock.AmountOf(StockItem.Soap);
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 0));
            game.PassTime(52);
            yield return WaitFor(() => GameObject.Find("Delivery motorbike") != null, 3f, "the courier to drive up");
            yield return WaitFor(() => game.Stock.HasBoxesAtGate, 8f, "the boxes at the gate");
            yield return null;
            Assert.IsNotNull(GameObject.Find("Delivered box 1"));
            Assert.Less(Vector3.Distance(GameObject.Find("Delivery motorbike").transform.position, GameObject.Find("Point delivery gate").transform.position), 4f);
            Assert.AreEqual(before, game.Stock.AmountOf(StockItem.Soap));
            Vector3 stop = GameObject.Find("Point delivery gate").transform.position;
            yield return WaitFor(() => Vector3.Distance(GameObject.Find("Delivery motorbike").transform.position, stop) < 0.05f, 4f, "the courier to stop");
            yield return new WaitForSeconds(2f);
            Assert.Less(Vector3.Distance(GameObject.Find("Delivery motorbike").transform.position, stop), 0.05f, "It stays for a moment.");
            if (game.CanGuestArrive) game.GuestReachesTable(game.GuestArrives());
            yield return WaitFor(() => game.GuestAtTable != null, 25f, "a guest at the table");
            yield return WalkTo(new Vector3(-0.8f, 0f, 2.2f));
            Assert.AreEqual("Ambil Barang", interactor.Current.ActionLabel, "Also while a guest waits.");
            yield return Press();
            Assert.AreEqual(before + 2, game.Stock.AmountOf(StockItem.Soap));
            Assert.IsNull(GameObject.Find("Delivered box 1"));
            yield return WaitFor(() => GameObject.Find("Delivery motorbike") == null, 25f, "the courier to leave");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheCameraShowsTheVehicleFromTheYard()
        {
            yield return Load();
            game.AddTestMoney(1000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(2);
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(0f, 0f, 6.5f));
            var view = UnityEngine.Object.FindFirstObjectByType<FollowCamera>();
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 1)); // The truck is the largest.
            game.PassTime(game.Stock.NextDueAt - game.Clock.Minute - 8);
            CloseRecap();
            yield return WaitFor(() => view.IsGlancing, 8f, "the camera to look at the truck");
            yield return new WaitForSeconds(2f);
            Vector3 truck = Camera.main.WorldToViewportPoint(GameObject.Find("Delivery truck").transform.position);
            Vector3 person = Camera.main.WorldToViewportPoint(owner.transform.position + Vector3.up);
            Assert.That(truck.y, Is.InRange(0f, 1f), "The truck is on the screen.");
            Assert.That(person.y, Is.InRange(0f, 1f), "So is the owner.");

            owner.TouchMove = Vector2.up;
            yield return null;
            yield return null;
            yield return null;
            Assert.IsFalse(view.IsGlancing, "Walking always ends it.");
            owner.TouchMove = Vector2.zero;
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator ATiredGuestSleepsLongAndTheSignKnowsEveryPlace()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestStays(1); // So this guest stays for a whole night.
            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 60f, "a guest");
            if (game.GuestAtTable.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
            else game.AnswerQuestion();
            game.GuestAtTable.IsTired = true;
            game.AssignRoom(game.Rooms[0]);
            game.CollectPayment();
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Occupied, 40f, "the guest to reach the room");
            Time.timeScale = 1f;
            long paidAt = game.GuestIn(game.Rooms[0]).Stay.paidAt;
            Assert.Less(GameClock.MinuteOfDayOf(paidAt), 16 * 60, "The test needs the rest of the day.");
            int stepsAwake = 0;
            while (game.Clock.Minute < paidAt + 280)
            {
                game.PassTime(10);
                BringTowel();
                yield return null;
                yield return null;
                if (GameObject.Find("Kamar 1 sleeping guest") == null) stepsAwake++;
            }
            Assert.LessOrEqual(stepsAwake, 4, "Getting up for a towel takes at most half an hour, and doesn't end the sleep.");
            Assert.IsNotNull(GameObject.Find("Kamar 1 sleeping guest"));

            var inside = GameObject.Find("Kamar 1").GetComponent<RoomGuest>();
            for (int i = 0; i < 4; i++)
            {
                inside.GoOut((Outing)(i + 1));
                yield return null;
                yield return null;
                Assert.AreEqual(Symbol.Occupied, SignOfRoom1());
            }
            inside.Sleep();

            game.PassTime(paidAt + 301 - game.Clock.Minute);
            yield return null;
            yield return null;
            Assert.IsNull(GameObject.Find("Kamar 1 sleeping guest"), "Five hours are enough.");
        }

        private static string ValueInRow(int row) => GameObject.Find($"Phone row {row} value").GetComponent<Text>().text;

        [UnityTest]
        public IEnumerator ThePlayerChoosesWhoToBe()
        {
            yield return Load();
            Assert.AreEqual(OwnerLook.Girl, game.OwnerLook, "The first one is already chosen, so one tap is enough.");
            Assert.IsNotNull(GameObject.Find("Owner look model 1"));
            Assert.IsNull(GameObject.Find("Owner look model 2"));
            Assert.IsNull(GameObject.Find("Owner body"), "The simple shape is gone.");
            Assert.Less(Vector3.Angle(GameObject.Find("Owner look model 1").transform.forward, owner.transform.forward), 1f);

            // An older save has no choice yet: the game asks once, after Lanjutkan.
            game.TidyLand();
            SaveData old = game.ToSave();
            old.ownerLook = OwnerLook.NotChosen;
            yield return null;
            SaveFile.Write(old);
            yield return TestScene.LoadAgain();
            FindParts();
            UnityEngine.Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            var screen = UnityEngine.Object.FindFirstObjectByType<OwnerChoiceScreen>();
            Assert.IsTrue(screen.IsOpen);
            Assert.IsFalse(owner.ControlsEnabled);
            Assert.IsNotNull(GameObject.Find("Owner look 1 frame"));
            GameObject.Find("Owner look 2 picture").GetComponent<Button>().onClick.Invoke();
            Assert.IsNull(GameObject.Find("Owner look 1 frame"));
            Assert.IsNotNull(GameObject.Find("Owner look 2 frame"));
            screen.Confirm();
            Assert.IsFalse(screen.IsOpen);
            Assert.IsFalse(UnityEngine.Object.FindFirstObjectByType<HotelNameScreen>().IsOpen, "The hotel already has a name.");
            Assert.IsTrue(owner.ControlsEnabled);
            Assert.AreEqual(OwnerLook.Boy, game.OwnerLook);
            Assert.IsNotNull(GameObject.Find("Owner look model 2"));
            Assert.IsNull(GameObject.Find("Owner look model 1"));

            yield return Reopen();
            Assert.IsFalse(UnityEngine.Object.FindFirstObjectByType<OwnerChoiceScreen>().IsOpen, "It asks only once.");
            Assert.AreEqual(OwnerLook.Boy, game.OwnerLook);
        }

        [UnityTest]
        public IEnumerator GuestsLookLikeTheirNames()
        {
            yield return Load();
            game.TidyLand();
            game.AddTestMoney(20000000);
            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            director.Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            RoomGuest inside = UnityEngine.Object.FindObjectsByType<RoomGuest>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(room => room.name == "Kamar 1");
            GuestActor body = director.TakeActor(null, true);
            foreach (bool isWoman in new[] { true, false, true }) // The same body is used again by the next guest.
            {
                string file = isWoman ? "Character_Guest_02" : "Character_Guest_01";
                body.StartVisit(isWoman);
                Assert.AreEqual(isWoman, body.IsWoman);
                body.Appear(GameObject.Find("Point arrival").transform);
                inside.WakeUp(body.Shirt);
                yield return null;
                yield return null;
                Assert.AreEqual(file, MeshIn(body.transform, "Guest model"));
                Assert.IsFalse(body.transform.Find("Guest body").GetComponent<Renderer>().enabled, "The simple shape is hidden.");
                Assert.AreEqual(file + "_Sit", MeshIn(inside.transform, "Kamar 1 guest sitting model"));
                inside.Sleep(body.Shirt);
                yield return null;
                yield return null;
                Assert.AreEqual(file + "_Sleep", MeshIn(inside.transform, "Kamar 1 sleeper model"));
                inside.Hide();
            }
            body.EndVisit();
        }

        /// <summary>A guest's look can change while the game runs. Then someone on a stool must not stand up.</summary>
        [UnityTest]
        public IEnumerator EveryGuestKeepsTheirPoseInOtherClothes()
        {
            yield return Load();
            int checkedGuests = 0;
            foreach (GuestLook look in UnityEngine.Object.FindObjectsByType<GuestLook>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string pose = look.name.StartsWith("Restaurant diners 2") || look.name.StartsWith("Restaurant diners 3") || look.name.EndsWith("sitting model") ? "_Sit"
                    : look.name.EndsWith("sleeper model") ? "_Sleep"
                    : look.name.StartsWith("Kamar") ? "_Room" : "";
                foreach (string field in new[] { "man", "woman" })
                {
                    var mesh = (Mesh)typeof(GuestLook).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(look);
                    Assert.AreEqual((field == "man" ? "Character_Guest_01" : "Character_Guest_02") + pose, mesh.name, look.name);
                }
                checkedGuests++;
            }
            Assert.Greater(checkedGuests, 20);
        }

        [UnityTest]
        public IEnumerator FacesStandBesideThePeople()
        {
            yield return OpenWithSixRooms();
            var panel = UnityEngine.Object.FindFirstObjectByType<ChoicePanel>();
            panel.Talk("Sari", Portrait.Sari, "Halo", "Jawab", new Choice("Oke", null));
            var face = GameObject.Find("Talk face").GetComponent<RawImage>();
            Assert.AreEqual(0.5f, face.uvRect.x, "Sari is the third face in the first row.");
            Assert.AreEqual(0.75f, face.uvRect.y);
            Assert.IsNull(GameObject.Find("Talk portrait icon"));
            panel.Talk("Seseorang", Portrait.None, "Halo", "Jawab", new Choice("Oke", null));
            Assert.IsNull(GameObject.Find("Talk face"));
            Assert.IsNotNull(GameObject.Find("Talk portrait icon"));
            panel.Choose(0);

            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Skills);
            Assert.IsNotNull(GameObject.Find("Phone row 1 face"));
            Assert.IsNotNull(GameObject.Find("Phone row 2 face"));
            Assert.IsNull(GameObject.Find("Phone row 1 picture"), "The face is the picture.");
            phone.OpenApp(PhonePage.History);
            Assert.IsNull(GameObject.Find("Phone row 1 face"));
            Assert.IsNotNull(GameObject.Find("Phone row 1 picture"));
            phone.Close();
        }

        private static string MeshIn(Transform parent, string id) =>
            parent.GetComponentsInChildren<GuestLook>().Single(look => look.name == id).GetComponent<MeshFilter>().sharedMesh.name;

        [UnityTest]
        public IEnumerator TheOwnerWalksWithThePhone()
        {
            yield return OpenWithSixRooms();
            MoveTo(new Vector3(0f, 0.1f, 0f));
            yield return null;
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            Vector3 from = owner.transform.position;
            owner.TouchMove = Vector2.right;
            yield return new WaitForSeconds(0.5f);
            owner.TouchMove = Vector2.zero;
            Assert.Greater(Vector3.Distance(owner.transform.position, from), 0.5f, "The phone doesn't stop the owner.");
            Assert.IsTrue(phone.IsOpen);
            Assert.IsFalse(owner.ControlsEnabled, "The action button waits until the phone is closed.");

            // A screen that needs the player's whole attention puts the phone away.
            UnityEngine.Object.FindFirstObjectByType<ChoicePanel>().Show("Pilih", "", new Choice("Satu", () => { }), new Choice("Dua", () => { }));
            yield return null;
            yield return null;
            Assert.IsFalse(phone.IsOpen);
            Assert.IsFalse(owner.CanWalk);
        }

        [UnityTest]
        public IEnumerator EveryPanelCanBeClosedWithoutChoosing()
        {
            yield return Load();
            var panel = UnityEngine.Object.FindFirstObjectByType<ChoicePanel>();
            bool isChosen = false, isCancelled = false;
            panel.Show("Pilih", "", new Choice("Satu", () => isChosen = true), new Choice("Dua", () => isChosen = true));
            panel.WhenCancelled(() => isCancelled = true);
            GameObject.Find("Choice cancel").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(panel.IsOpen);
            Assert.IsFalse(isChosen);
            Assert.IsTrue(isCancelled);
            Assert.IsTrue(owner.ControlsEnabled);
            panel.Show("Kabar", "", new Choice("Oke", null));
            Assert.IsNull(GameObject.Find("Choice cancel"), "The only answer closes it already.");
            panel.Choose(0);

            var naming = UnityEngine.Object.FindFirstObjectByType<HotelNameScreen>();
            string name = game.HotelName;
            naming.Open();
            UnityEngine.Object.FindFirstObjectByType<InputField>().text = "Nama lain";
            GameObject.Find("Name cancel button").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(naming.IsOpen);
            Assert.AreEqual(name, game.HotelName, "Batal keeps the old name.");
            Assert.IsTrue(owner.ControlsEnabled);
        }

        [UnityTest]
        public IEnumerator TheHotelGetsItsOwnNameOnTheBanner()
        {
            yield return Load();
            var screen = UnityEngine.Object.FindFirstObjectByType<HotelNameScreen>();
            Assert.IsFalse(screen.IsOpen);
            Assert.AreEqual("Penginapan Melati", game.HotelName);
            Assert.IsTrue(owner.ControlsEnabled);

            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            yield return null;
            Assert.AreEqual("Penginapan Melati", WordsOf("Business sign text words").text);

            // A save without a name: the game asks once, after Lanjutkan.
            SaveData old = game.ToSave();
            old.hotelName = "";
            yield return null;
            SaveFile.Write(old);
            yield return TestScene.LoadAgain();
            FindParts();
            screen = UnityEngine.Object.FindFirstObjectByType<HotelNameScreen>();
            UnityEngine.Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            Assert.IsTrue(screen.IsOpen);
            Assert.IsNull(GameObject.Find("Name cancel button"), "A hotel without a name has nothing to go back to.");
            Assert.IsFalse(owner.ControlsEnabled);
            var field = UnityEngine.Object.FindFirstObjectByType<InputField>();
            field.text = "  ";
            Assert.IsFalse(GameObject.Find("Name start button").GetComponent<Button>().interactable);
            screen.Confirm();
            Assert.IsTrue(screen.IsOpen, "A hotel needs a name.");
            field.text = "Wisma Uji";
            screen.Confirm();
            Assert.IsFalse(screen.IsOpen);
            Assert.IsTrue(owner.ControlsEnabled);
            yield return null;
            Assert.AreEqual("Wisma Uji", WordsOf("Business sign text words").text);
        }

        [UnityTest]
        public IEnumerator TheRecapShowsWhereTheProfitCameFrom()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.PassTime(GameClock.MinutesPerDay);
            yield return null;

            var recap = UnityEngine.Object.FindFirstObjectByType<DayRecap>();
            Assert.IsTrue(recap.IsOpen);
            Assert.IsFalse(owner.ControlsEnabled);
            DaySummary day = game.SummaryOf(1);
            Assert.AreEqual(4000000, day.Purchases);
            StringAssert.Contains(Rupiah.Format(day.Profit), WordsOf("Recap profit").text);
            foreach (string column in new[] { "income", "cost" })
            {
                int words = WordsOf($"Recap {column} words").text.Split('\n').Length;
                Assert.AreEqual(words, WordsOf($"Recap {column} values").text.Split('\n').Length, "Each word needs one amount.");
            }
            Assert.AreEqual("Pemasukan", WordsOf("Recap income total words").text);
            Assert.AreEqual(Rupiah.Format(day.Income), WordsOf("Recap income total").text);
            Assert.AreEqual(Rupiah.Format(day.Income - day.Profit), WordsOf("Recap cost total").text);
            foreach (string name in new[] { "title", "profit", "comparison", "income total words", "income total", "cost total words", "cost total", "income words", "cost words", "cost values", "guests", "extra" })
            {
                Text text = WordsOf("Recap " + name);
                Assert.LessOrEqual(text.preferredHeight, text.rectTransform.rect.height, "Recap " + name + " should fit.");
            }
            recap.Close();
            Assert.IsFalse(recap.IsOpen);
            Assert.IsTrue(owner.ControlsEnabled);
        }

        [UnityTest]
        public IEnumerator ThreeWiresRepairAPlainFan()
        {
            yield return StandAtABrokenFan();
            var wires = UnityEngine.Object.FindFirstObjectByType<WireGame>();
            Assert.IsNotNull(GameObject.Find("Wire button"));
            long before = game.Wallet.Balance;
            wires.Open();
            Assert.IsTrue(wires.IsOpen);
            GameObject.Find("Wire cancel").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(wires.IsOpen, "The cross leaves the fan broken.");
            wires.Open();
            Assert.IsTrue(wires.IsOpen);
            yield return null; // Nothing can be tapped before it has been drawn once.
            yield return null;
            for (int piece = 0; piece < 3; piece++)
            {
                Assert.IsTrue(game.IsFanBroken(game.Rooms[0]));
                wires.TapPiece(piece);
                wires.TapPlace((wires.PlaceFor(piece) + 1) % 3); // The wrong colour changes nothing.
                ClickMiddleOf("Wire place " + (wires.PlaceFor(piece) + 1));
            }
            Assert.IsTrue(game.HasWorkingFan(game.Rooms[0]));
            Assert.AreEqual(before, game.Wallet.Balance);
            yield return WaitFor(() => !wires.IsOpen, 3f, "the wires to close");
            Assert.IsNull(GameObject.Find("Wire button"));
            Assert.IsTrue(owner.ControlsEnabled);
        }

        [UnityTest]
        public IEnumerator TheTechnicianTakesTheWiresAway()
        {
            yield return StandAtABrokenFan();
            Assert.IsNotNull(GameObject.Find("Wire button"));
            Assert.IsTrue(game.CallTechnician(game.Rooms[0]));
            yield return null;
            yield return null;
            Assert.IsNull(GameObject.Find("Wire button"));
        }

        /// <summary>Kamar 1 is empty and has a fan, not an AC, that is broken. The owner stands at its door.</summary>
        private IEnumerator StandAtABrokenFan()
        {
            yield return Load();
            game.AddTestMoney(1000000);
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestStays(2);
            yield return null;
            SaveData save = game.ToSave();
            save.rooms[0].hasBetterMattress = true;
            save.rooms[0].hasFan = true;
            save.brokenFanRoom = 1;
            save.fanBrokenAt = save.minute;
            save.visitors.Clear();
            Assert.IsNull(save.FindProblem());
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            FindParts();
            UnityEngine.Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            yield return null;
        }

        /// <summary>One room, three dirty sheets and one clean sheet. The owner stands at the machine.</summary>
        private IEnumerator StandAtTheLaundry()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            Assert.IsNull(GameObject.Find("Storage"), "The first guests need no storage.");
            game.AddTestStays(2);
            yield return null;
            SaveData save = game.ToSave();
            save.dirtySheets = 3;
            save.sheets = 1;
            save.visitors.Clear();
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            FindParts();
            UnityEngine.Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-2f, 0f, 9.3f));
        }

        [UnityTest]
        public IEnumerator SortingTheLaundryStartsTheMachine()
        {
            yield return StandAtTheLaundry();
            var laundry = UnityEngine.Object.FindFirstObjectByType<LaundryGame>();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Laundry button"));
            laundry.Open();
            Assert.IsTrue(laundry.IsOpen);
            yield return null; // Nothing can be tapped before it has been drawn once.
            yield return null;
            for (int piece = 0; piece < 4; piece++)
            {
                Assert.IsFalse(game.Laundry.IsRunning);
                laundry.TapPiece(piece);
                laundry.TapPlace(1 - laundry.PlaceFor(piece)); // The wrong basket changes nothing.
                ClickMiddleOf("Laundry place " + (laundry.PlaceFor(piece) + 1));
            }
            Assert.AreEqual(3, game.Laundry.InMachine);
            yield return WaitFor(() => !laundry.IsOpen, 3f, "the baskets to close");
            Assert.IsTrue(owner.ControlsEnabled);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheOwnerCarriesATowelFromTheStorageAndTheOldSheetBack()
        {
            yield return StandAtTheLaundry();
            SaveData save = game.ToSave();
            long now = save.minute;
            save.papers = 1;
            save.soaps = 5;
            save.rooms[0].state = RoomState.Occupied;
            save.stays.Add(new Stay
            {
                number = save.stays.Max(stay => stay.number) + 1, guestNumber = 90, roomNumber = 1, arrivedAt = now - 60, paidAt = now - 50,
                checkOutAt = now + 1200, roomPrice = 75000, towelAskedAt = now, towelDueAt = now + 60
            });
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            StringAssert.StartsWith("Ambil handuk di gudang", Plain(WordsOf("Goal words").text));
            Assert.AreEqual("Storage spot", UnityEngine.Object.FindFirstObjectByType<GoalArrow>().Target.name);

            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            Assert.AreEqual("Antar Handuk", interactor.Current.ActionLabel);
            Assert.IsFalse(interactor.Current.CanAct, "The hands are empty.");
            StringAssert.Contains("gudang", interactor.Current.InfoBody);

            yield return WalkTo(new Vector3(-2f, 0f, 9.3f));
            Assert.AreEqual("Ambil Handuk", interactor.Current.ActionLabel);
            Assert.AreEqual(Symbol.Towel, GameObject.Find("Action icon").GetComponent<GameIcon>().Kind);
            Assert.IsNotNull(GameObject.Find("Storage list 5"), "Towels, sheets, dirty sheets, soap and paper.");
            Assert.IsNull(GameObject.Find("Storage list 6"), "No breakfast and no drinks yet.");
            Assert.AreEqual("Handuk", WordsOf("Storage list 1 name").text);
            Assert.AreEqual("ada", WordsOf("Storage list 1 amount").text);
            Assert.AreEqual("Tisu", WordsOf("Storage list 5 name").text);
            Assert.AreEqual("sisa 1", WordsOf("Storage list 5 amount").text);
            Assert.AreEqual("5", WordsOf("Storage list 4 amount").text);
            AssertListFits("Storage list", "Info panel");
            Assert.AreNotEqual(GameObject.Find("Storage list 4").GetComponent<RoundedShape>().color, GameObject.Find("Storage list 5").GetComponent<RoundedShape>().color, "Paper runs low, soap doesn't.");
            Assert.IsNull(GameObject.Find("Carried towel 1"));
            Assert.IsNull(GameObject.Find("Hand card"));
            // An important message leaves the pictures visible.
            UnityEngine.Object.FindFirstObjectByType<GameScreen>().PakRtSays("Halo");
            yield return WaitFor(() => GameObject.Find("Speech strip") != null, 6f, "Pak RT to say something");
            yield return null;
            Assert.IsNotNull(GameObject.Find("Storage list"));
            Assert.IsFalse(OnScreen((RectTransform)GameObject.Find("Speech strip").transform, null).Overlaps(OnScreen((RectTransform)GameObject.Find("Info panel").transform, null)), "Above the storage.");
            yield return Press();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Carried towel 1"));
            Assert.IsNull(GameObject.Find("Carried towel 2"));
            
            yield return WalkTo(new Vector3(-4f, 0f, 9.5f));
            Assert.AreEqual("1 handuk ke Kamar 1", WordsOf("Hand list 1 name").text, "What it is and where it goes.");
            AssertListFits("Hand list", "Hand card");
            Assert.IsNull(GameObject.Find("Storage list"), "Only at the storage.");
            yield return Press();
            Assert.AreEqual(TowelState.OnTime, game.Stays.Last().Towel);
            yield return null;
            Assert.IsNull(GameObject.Find("Carried towel 1"));
            Assert.IsNull(GameObject.Find("Hand card"), "The hands are empty again.");
        }

        [UnityTest]
        public IEnumerator EverythingInTheHandsIsInTheList()
        {
            yield return StandAtTheLaundry();
            SaveData save = game.ToSave();
            save.towelsInHands = 2;
            save.papersInHands = 1;
            save.sheetsInHands = 1;
            save.carriesOrderTo = 1;
            save.hasBreakfastDisplay = true;
            save.hasCanopy = true;
            Assert.IsNull(save.FindProblem());
            yield return null;
            SaveFile.Write(save);
            yield return Reopen();
            Assert.IsNotNull(GameObject.Find("Hand list 4"), "Towels, paper, an order and a dirty sheet.");
            StringAssert.Contains("seprai kotor", WordsOf("Hand list 4 name").text);
            AssertListFits("Hand list", "Hand card");
            // On a computer it is switched off, so GameObject.Find would miss it.
            RectTransform stick = GameObject.Find("Screen").GetComponentsInChildren<RectTransform>(true).First(item => item.name == "Joystick");
            Rect card = OnScreen((RectTransform)GameObject.Find("Hand card").transform, null);
            Assert.IsFalse(card.Overlaps(OnScreen(stick, null)));
            Assert.IsFalse(card.Overlaps(OnScreen((RectTransform)GameObject.Find("Safe area").transform.Find("Speed button"), null)));
            bool isVeryWide = Screen.width > 1.9f * Screen.height;
            if (!isVeryWide) Assert.IsNotNull(GameObject.Find("Hand title"), "There is room for the title.");

            // The longest list of the storage is higher than where the hands begin.
            MoveTo(new Vector3(-2f, 0.1f, 9.3f));
            yield return WaitFor(() => GameObject.Find("Storage list 7") != null, 2f, "the storage");
            yield return WaitFor(() => GameObject.Find("Hand list 4") != null, 15f, "messages above the storage to go");
            Rect storage = OnScreen((RectTransform)GameObject.Find("Info panel").transform, null);
            for (int i = 1; i <= 4; i++) Assert.IsFalse(OnScreen((RectTransform)GameObject.Find("Hand list " + i).transform, null).Overlaps(storage), "The storage covers row " + i);
            if (!isVeryWide) Assert.IsFalse(OnScreen((RectTransform)GameObject.Find("Hand card").transform, null).Overlaps(storage), "The storage covers the hands.");
        }

        [UnityTest]
        public IEnumerator DirtySheetsAreWashedAtTheMachine()
        {
            yield return StandAtTheLaundry();
            Assert.IsNotNull(GameObject.Find("Storage"));
            Assert.IsNotNull(GameObject.Find("Dirty sheet 3"));
            Assert.IsNull(GameObject.Find("Dirty sheet 4"));
            Assert.IsNull(GameObject.Find("Clean sheet 2"));
            yield return Press();
            Assert.IsTrue(game.IsOwnerWashing);
            yield return WaitFor(() => game.Laundry.IsRunning, 10f, "the machine to be loaded");
            Assert.AreEqual(3, game.Laundry.InMachine);
            Assert.IsNull(GameObject.Find("Dirty sheet 1"));
            game.PassTime(31);
            yield return null;
            Assert.AreEqual(4, game.Stock.AmountOf(StockItem.Sheet));
            Assert.IsNotNull(GameObject.Find("Clean sheet 4"));

            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Stock);
            phone.Tap(0); // Sheets.
            Assert.AreEqual("Rp60.000", ValueInRow(2), "The courier is the fastest, so it comes first.");
            long before = game.Wallet.Balance;
            phone.Tap(1);
            Assert.AreEqual(before, game.Wallet.Balance, "The first tap only chooses.");
            phone.Tap(1);
            Assert.AreEqual(before - 60000, game.Wallet.Balance);
            Assert.AreEqual(2, game.Stock.OnTheWay(StockItem.Sheet));
        }

        [UnityTest]
        public IEnumerator MainBaruReplacesTheOldSaveStraightAway()
        {
            yield return Load();
            game.TidyLand();
            yield return null;
            yield return TestScene.LoadAgain();
            FindParts();
            var title = UnityEngine.Object.FindFirstObjectByType<TitleScreen>();
            title.PressLower();
            title.PressLower(); // Tapping twice asks and then cancels.
            title.PressErase();
            yield return null;
            Assert.IsTrue(game.IsLandTidy, "Nothing was confirmed yet.");

            HotelDirector.IgnoreSaveOnNextLoad(); // What the last button does after the question.
            yield return TestScene.LoadAgain();
            yield return Reopen();
            Assert.IsFalse(game.IsLandTidy, "The old game should not come back.");
            Assert.AreEqual(5000000, game.Wallet.Balance);
        }

        /// <summary>Closes and opens the game, then taps Lanjutkan. Time runs four times faster afterwards.</summary>
        private IEnumerator Reopen()
        {
            yield return null; // Saving happens at the end of the frame.
            yield return TestScene.LoadAgain();
            FindParts();
            var title = UnityEngine.Object.FindFirstObjectByType<TitleScreen>();
            Assert.IsTrue(title.IsOpen);
            title.PressUpper();
            Assert.IsFalse(title.IsOpen);
            Time.timeScale = 4f;
        }

        [UnityTest]
        [Timeout(90000)]
        public IEnumerator TheScreenOpensThePhoneAndTheTimeCanRunTwiceAsFast()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            game.AddTestStays(6);
            yield return null;
            SaveData save = game.ToSave();
            save.plannedDay = 2;
            save.visitors.Clear();
            save.minute = GameClock.StartOfDay(2) + 9 * 60;
            save.hadPayingGuest = true;
            save.hasStock = true;
            save.sheets = 5;
            save.soaps = 5;
            save.papers = 1;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            yield return null;

            Assert.AreEqual("Perlu dibeli", WordsOf("Order title words").text);
            Assert.AreEqual("Tisu", WordsOf("Order list 1 name").text);
            Assert.AreEqual("sisa 1", WordsOf("Order list 1 amount").text);
            AssertListFits("Order list", "Order note");
            Assert.IsNull(GameObject.Find("Order list 2"), "The note is at its smallest with one thing.");
            Assert.GreaterOrEqual(((RectTransform)GameObject.Find("Order note").transform).rect.height, 119.9f, "Large enough for a finger.");
            AssertCardsApart();

            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            foreach (string tap in new[] { "Money tap", "Rooms tap", "Rating tap", "Order note" })
            {
                Assert.IsFalse(phone.IsOpen);
                ClickMiddleOf(tap);
                Assert.IsTrue(phone.IsOpen, tap);
                Assert.IsFalse(owner.ControlsEnabled);
                phone.Close();
                yield return null;
            }

            var director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            float usual = director.MinutesPerSecond;
            ClickMiddleOf("Speed button");
            Assert.AreEqual(2f * usual, director.MinutesPerSecond, 0.001f);
            ClickMiddleOf("Speed button");
            Assert.AreEqual(usual, director.MinutesPerSecond, 0.001f);

            // Something waits for the owner, so the time runs normally.
            ClickMiddleOf("Speed button");
            yield return null;
            save = game.ToSave();
            save.rooms[0].state = RoomState.Dirty;
            SaveFile.Write(save);
            yield return Reopen();
            director = UnityEngine.Object.FindFirstObjectByType<HotelDirector>();
            director.WantsDoubleSpeed = true;
            Assert.AreEqual(usual, director.MinutesPerSecond, 0.001f);
            yield return null;
            var mark = GameObject.Find("Speed mark").GetComponent<RoundedShape>();
            Assert.AreEqual("2x", WordsOf("Speed 2").text);
            Assert.AreEqual(WordsOf("Speed 2").rectTransform.anchoredPosition, mark.rectTransform.anchoredPosition);
            Assert.Greater(mark.color.b, 0.6f, "Grey instead of yellow, because the time runs normally now.");
        }

        /// <summary>Longer labels get a wider button. None of them needs smaller letters, also with the key in front on a computer.</summary>
        [UnityTest]
        public IEnumerator EveryLabelFitsOnTheActionButton()
        {
            yield return Load();
            GameTexts texts = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Texts;
            var look = UnityEngine.Object.FindFirstObjectByType<ActionButtonLook>(FindObjectsInactive.Include);
            Text words = look.GetComponentInChildren<Text>(true);
            string[] ids = { "serve", "clean", "cook", "cooking", "clean_room", "wash", "washing", "storage.1", "storage.2", "storage.3", "storage.4", "clean_on", "cleaning", "mattress",
                "fan", "ac", "bathroom", "bed", "upgrade", "repairing", "towel", "sheet", "paper", "breakfast", "canopy", "land", "up", "again", "give_order", "talk", "chat", "tea", "invite",
                "sweep", "boxes", "build", "tidy", "open" };
            foreach (string id in ids)
            {
                foreach (Symbol picture in new[] { Symbol.None, Symbol.Review })
                {
                    string label = texts.Get("action." + id, 88);
                    look.Show("[E] " + label, picture);
                    Assert.IsFalse(words.resizeTextForBestFit, label);
                    look.Show(label, picture);
                    Assert.IsFalse(words.resizeTextForBestFit, label);
                }
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheOwnerBringsAnOrderFromTheWarungToANeighbour()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            game.AddTestStays(4);
            yield return null;
            SaveData save = game.ToSave();
            save.plannedDay = 2; // Day 2 starts at the pink house.
            save.visitors.Clear();
            save.minute = GameClock.StartOfDay(2) + 16 * 60 + 5;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;

            yield return WalkTo(new Vector3(0f, 0f, 2.5f));
            yield return WalkTo(new Vector3(-11.6f, 0f, 2.9f));
            Assert.IsNotNull(GameObject.Find("Bu Sri body"));
            Assert.IsNull(GameObject.Find("Carried order"));
            yield return Press();
            Assert.IsTrue(panel.IsOpen);
            AssertChoicesDontOverlap();
            int place = game.NextOrderPlace;
            panel.Choose(0);
            Assert.AreEqual(place, game.CarriesOrderTo);
            yield return null;
            Assert.IsNotNull(GameObject.Find("Carried order"), "The bag is in the owner's hand.");
            Transform customer = GameObject.Find("Order place " + place).transform;
            Assert.IsNotNull(GameObject.Find("Order customer " + place), "They wait outside.");
            Assert.AreEqual(customer, UnityEngine.Object.FindFirstObjectByType<GoalArrow>().Target);

            long before = game.Wallet.Balance;
            long pay = game.WarungOrderPay;
            yield return WalkTo(customer.position + Vector3.back * 0.9f); // Straight at the post of the gateway, and around it.
            yield return Press();
            Assert.AreEqual(0, game.CarriesOrderTo);
            Assert.AreEqual(before + pay, game.Wallet.Balance);
            yield return null;
            Assert.IsNull(GameObject.Find("Carried order"));
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator TheGoalRemindsOfTheWarungWhileSoapIsLow()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            game.AddTestStays(4);
            yield return null;
            SaveData save = game.ToSave();
            save.plannedDay = 2;
            save.visitors.Clear();
            save.rooms[0].hasBetterMattress = true;
            save.soaps = 0;
            save.minute = GameClock.StartOfDay(2) + 15 * 60 + 30;
            SaveFile.Write(save);
            yield return Reopen();
            yield return null;
            Assert.IsTrue(game.IsStockLow);
            StringAssert.StartsWith("Sabun atau seprai menipis", Plain(WordsOf("Goal words").text));
            StringAssert.DoesNotContain("Bu Sri", Plain(WordsOf("Goal words").text));
            yield return WaitFor(() => game.CanTakeOrder, 30f, "Bu Sri's orders");
            yield return null;
            StringAssert.Contains("Bu Sri juga punya pesanan", Plain(WordsOf("Goal words").text));
        }

        [UnityTest]
        public IEnumerator ThePhoneShowsWhatIsLockedAndWhatItNeeds()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Level);
            phone.Tap(3); // The reward of the next level.
            Assert.AreEqual("Segera terbuka", WordsOf("Phone title").text);
            StringAssert.StartsWith("Rekening bank", WordsInRow(1));
            Assert.AreEqual("Level 1/3", WordsOf("Phone row 1 value").text);
            phone.Back();
            Assert.AreEqual("Level usaha", WordsOf("Phone title").text);
            phone.OpenApp(PhonePage.Skills);
            StringAssert.StartsWith("Sari", WordsInRow(5));
            phone.Close();
        }

        [UnityTest]
        public IEnumerator ThePlayerChoosesFurnitureAndWhereItStands()
        {
            yield return Load();
            game.TidyLand();
            FinishRoom(1);
            game.OpenBusiness();
            game.AddTestStays(1);
            game.AddTestMoney(1000000);
            Room room = game.Rooms[0];
            var phone = UnityEngine.Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Prices);
            phone.Tap(0);
            StringAssert.StartsWith("Atur perabot", WordsInRow(5));
            phone.Tap(4);
            phone.Tap(1); // The place at the back wall.
            StringAssert.StartsWith("Tanaman hias", WordsInRow(1));
            phone.Tap(0);
            Assert.AreEqual(FurnitureKind.None, room.FurnitureAt(0), "The first tap only asks.");
            phone.Tap(0);
            Assert.AreEqual(FurnitureKind.Plant, room.FurnitureAt(0));
            yield return null;
            Assert.IsNotNull(GameObject.Find("Kamar 1 place 1 plant"));
            Assert.IsNull(GameObject.Find("Kamar 1 place 1 desk"));
            Assert.AreEqual("Tanaman hias", ValueInRow(2));

            phone.Tap(3); // The place at the door.
            phone.Tap(0);
            Assert.AreEqual(FurnitureKind.Plant, room.FurnitureAt(2));
            yield return null;
            Assert.IsNull(GameObject.Find("Kamar 1 place 1 plant"));
            Assert.IsNotNull(GameObject.Find("Kamar 1 place 3 plant"));

            Assert.IsNotNull(GameObject.Find("Kamar 1 chair model"));
            Assert.IsNull(GameObject.Find("Kamar 1 sandals model"), "Nobody is in.");
            phone.Tap(2); // The place in the middle, where the chair stands.
            phone.Tap(0);
            Assert.AreEqual(FurnitureKind.Plant, room.FurnitureAt(1));
            yield return null;
            Assert.IsNull(GameObject.Find("Kamar 1 chair model"), "It makes room for furniture.");
            phone.Close();
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator LewatiWorksWhileSariCleans()
        {
            yield return Load();
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestMoney(100000);

            // Just before 08.00 on day 2, with a dirty room and Sari hired.
            yield return null;
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(2) + Cleaner.StartsWork - 1;
            save.plannedDay = 2;
            save.visitors.Clear();
            save.cleanerHired = true;
            save.rooms[0].state = RoomState.Dirty;
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().enabled = false;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            yield return WaitFor(() => game.IsCleanerCleaning, 5f, "Sari to start");
            yield return null;
            yield return null;
            ClickMiddleOf("Skip button");
            Assert.IsTrue(game.IsSkipping);
            yield return WaitFor(() => game.Cleaner.RoomsCleaned == 1, 3f, "Sari to finish while the time runs fast");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator SariSweepsTheYard()
        {
            yield return Load();
            game.TidyLand();
            game.AddTestMoney(5000000);
            FinishRoom(1);
            game.OpenBusiness();
            FinishRoom(2);
            game.AddTestStays(12);
            Assert.GreaterOrEqual(game.Level, LevelGoal.CleanerLevel);
            yield return null;
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(2) + Cleaner.StartsWork - 1;
            save.plannedDay = 2;
            save.visitors.Clear();
            save.cleanerHired = true;
            save.leavesDay = 2;
            save.leaves = new List<int> { 0, 1, 2 };
            var skills = new WorkerSkills { worker = Worker.Sari };
            skills.xp[(int)Skill.Cleaning] = game.XpForLevel(HotelGame.LevelForTowels);
            save.workers.Add(skills);
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().enabled = false;
            SaveFile.Write(save);
            yield return Reopen();
            Time.timeScale = 1f;
            yield return WaitFor(() => GameObject.Find("Sari") != null, 10f, "Sari to come at 08.00");
            Transform sari = GameObject.Find("Sari").transform;
            bool wasBesidePile = false;
            bool didSweep = false;
            float limit = Time.time + 55f;
            while (!game.IsYardTidy && Time.time < limit)
            {
                int pile = game.PileOfCleaner;
                if (pile >= 0)
                {
                    Vector3 away = sari.position - GameObject.Find("Point Sari leaves " + (pile + 1)).transform.position;
                    away.y = 0f;
                    wasBesidePile |= away.magnitude < 0.6f;
                    didSweep |= WalkMotion.Of(sari).Visible == PersonMove.Sweep;
                }
                yield return null;
            }
            Assert.IsTrue(game.IsYardTidy);
            Assert.IsTrue(wasBesidePile, "Her body never reached a pile.");
            Assert.IsTrue(didSweep, "She never showed the broom.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AHappyGuestComesBackAndGetsARoomInTwoTaps()
        {
            var economy = UnityEditor.AssetDatabase.LoadAssetAtPath<EconomyConfig>("Assets/_Game/Data/EconomyConfig.asset");
            float usualChance = economy.returnChance;
            economy.returnChance = 1f; // Only until the scene has read it.
            try
            {
                IEnumerator load = Load();
                while (load.MoveNext()) yield return load.Current;
            }
            finally
            {
                economy.returnChance = usualChance;
            }
            game.TidyLand();
            UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Build(game.Rooms[0]);
            yield return WaitFor(() => game.Rooms[0].State == RoomState.Ready, 8f, "the room to be finished");
            game.OpenBusiness();
            game.AddTestStays(1);
            game.PassTime(5 * GameClock.MinutesPerDay + 60);
            CloseRecap();

            Time.timeScale = 4f;
            yield return WaitFor(() => game.GuestAtTable != null, 60f, "the guest to come back");
            Time.timeScale = 1f;
            Assert.IsNotNull(game.GuestAtTable.LastStay);
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(2f, 0f, 7.8f));
            yield return WalkTo(new Vector3(4.5f, 0f, 7.8f));
            yield return Press();
            Assert.IsTrue(panel.IsOpen);
            StringAssert.StartsWith("Bu Ratih", WordsOf("Talk name").text);
            StringAssert.Contains("handuk", WordsOf("Talk words").text);
            panel.Choose(0); // Kamar 1.
            Assert.AreEqual(2, game.Stays.Count);
            Assert.AreEqual(game.Stays[0].guestNumber, game.Stays[1].guestNumber);
        }

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        /// <summary>Spending money takes two separate presses.</summary>
        private IEnumerator Buy()
        {
            long before = game.Wallet.Balance;
            // The same time for every frame. A slow computer would otherwise turn a quick double tap into two calm presses.
            Time.captureDeltaTime = 0.02f;
            yield return Press();
            yield return Press();
            Time.captureDeltaTime = 0f;
            Assert.AreEqual(before, game.Wallet.Balance, "One quick double tap should not buy anything.");
            Assert.IsTrue(interactor.IsAskingAgain);
            yield return new WaitForSeconds(0.5f);
            yield return Press();
            Assert.Less(game.Wallet.Balance, before);
        }

        private IEnumerator Press()
        {
            interactor.PressButton();
            yield return null;
            yield return null;
            interactor.ReleaseButton();
        }

        private IEnumerator WalkTo(Vector3 target)
        {
            float giveUpAt = Time.time + 10f;
            yield return WaitFor(() =>
            {
                Assert.Less(Time.time, giveUpAt, "The owner is stuck at " + owner.transform.position + " on the way to " + target);
                Vector3 offset = target - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                bool arrived = direction.magnitude < 0.2f;
                owner.TouchMove = arrived ? Vector2.zero : direction.normalized;
                return arrived;
            }, 11f, "the owner to reach " + target);
            yield return null; // Gives the interactor a frame to notice where the owner is.
            yield return null;
        }

        private static IEnumerator WaitFor(Func<bool> condition, float seconds, string what)
        {
            float giveUpAt = Time.time + seconds;
            while (!condition())
            {
                Assert.Less(Time.time, giveUpAt, "Waited too long for " + what);
                yield return null;
            }
        }
    }
}
#endif
