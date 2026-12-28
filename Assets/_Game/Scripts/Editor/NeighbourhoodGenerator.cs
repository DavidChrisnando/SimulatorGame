using System.Collections.Generic;
using System.IO;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Builds the street, the empty plot and the neighbours from simple shapes, following
    /// the layout in docs/V0_1_SPEC.md. It is safe to run again: see SceneBuilder for how it protects changes made by hand.
    /// </summary>
    public static partial class NeighbourhoodGenerator
    {
        public const string ScenePath = "Assets/_Game/Scenes/Neighbourhood.unity";
        private const string MaterialFolder = "Assets/_Game/Art/Placeholder";
        internal const string CharacterFolder = "Assets/_Game/Art/Characters";
        /// <summary>In the order of OwnerLook.</summary>
        internal static readonly string[] OwnerModels = { "Character_Owner_01", "Character_Owner_02" };
        private const string RoomModelFolder = "Assets/_Game/Art/Rooms";
        private const string DataFolder = "Assets/_Game/Data";

        private static readonly Color DarkInk = new Color(0.12f, 0.1f, 0.1f);


        [MenuItem("Hotel Juragan/Build Neighbourhood")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Stop Play mode before building the hotel.");
                return;
            }
            if (!OpenScene()) return;

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName("Build hotel");
            int undoGroup = Undo.GetCurrentGroup();

            var builder = new SceneBuilder(FindOrCreateRoot());
            GameObject sun = BuildGroundAndLight(builder);
            BuildStreet(builder);
            HotelDirector director = BuildDirector(builder);
            BuildPlot(builder, director);
            HideWhenBlocking front1 = BuildRoom(builder, director, 1, -4f);
            HideWhenBlocking front2 = BuildRoom(builder, director, 2, 0f);
            HideWhenBlocking front3 = BuildRoom(builder, director, 3, -8f);
            HideWhenBlocking front4 = BuildRoom(builder, director, 4, -12f);
            Transform upstairs = BuildUpstairs(builder, director, out HideWhenBlocking beams);
            HideWhenBlocking front5 = BuildRoom(builder, director, 5, -4f, upstairs);
            HideWhenBlocking front6 = BuildRoom(builder, director, 6, 0f, upstairs);
            HideWhenBlocking front7 = BuildRoom(builder, director, 7, -8f, upstairs);
            HideWhenBlocking front8 = BuildRoom(builder, director, 8, -12f, upstairs);
            BuildNeighbours(builder, director);
            Transform kampung = BuildKampung(builder, director);
            BuildGoalArrow(builder, director);
            BuildEdges(builder);
            Transform owner = BuildOwnerAndCamera(builder, director);
            BuildGuests(builder, director, owner);
            BuildCleaner(builder, director);
            BuildTeam(builder, director);
            BuildCat(builder, director);
            BuildMoments(builder, director);
            BuildQuests(builder, director);
            BuildDeliveries(builder, director);
            BuildEarlyThings(builder, director);
            BuildDecor(builder, director);
            BuildVillage(builder, director, kampung);
            BuildMarket(builder, director, kampung);
            BuildSquare(builder, director, kampung);
            var dayLight = SceneBuilder.Need<DayLight>(sun);
            builder.Connect(dayLight, "director", director);
            builder.Connect(dayLight, "view", Camera.main);
            BuildLampLights(builder, director, sun, owner);
            BuildRain(builder, director, sun, owner);
            BuildSky(builder, sun);
            BuildEveningLights(builder, director);
            BuildSmallLife(builder, director);
            BuildLivingThings(builder, director);

            var row = SceneBuilder.Need<RoomRow>(ObjectOf(builder.Group("Terrace", null, new Vector3(-2f, 0f, 9.75f))));
            builder.Connect(row, "owner", owner);
            builder.Connect(row, "fronts", front1, front2, beams);
            // The rooms on the land in the west open together, because they are far from Kamar 2.
            var westRow = SceneBuilder.Need<RoomRow>(ObjectOf(builder.Group("Terrace west", null, new Vector3(-9.5f, 0f, 9.75f))));
            builder.Connect(westRow, "owner", owner);
            builder.Connect(westRow, "fronts", front3, front4);
            var upperRow = SceneBuilder.Need<RoomRow>(ObjectOf(builder.Group("Terrace upstairs", null, new Vector3(-2f, Floors.Height, 10.1f))));
            builder.Connect(upperRow, "owner", owner);
            builder.Connect(upperRow, "fronts", front5, front6);
            var upperWestRow = SceneBuilder.Need<RoomRow>(ObjectOf(builder.Group("Terrace upstairs west", null, new Vector3(-9.5f, Floors.Height, 10.1f))));
            builder.Connect(upperWestRow, "owner", owner);
            builder.Connect(upperWestRow, "fronts", front7, front8);
            OpenToiletRoof(builder, owner);
            var floor = SceneBuilder.Need<FloorView>(ObjectOf(upstairs));
            builder.Connect(floor, "owner", owner);
            builder.Connect(floor, "below", row);
            builder.Connect(floor, "belowWest", westRow);
            builder.Connect(floor, "longFloor", builder.Find("Long floor"));
            BuildStairsSpots(builder, director, owner);
            UseCozyLight();
            if (owner != null) BuildWalk(builder, owner.gameObject);

            Object[] signs = new[] { "Business sign text", "Toilet sign text" }.Select(builder.Find).Where(item => item != null)
                .Select(item => (Object)item.transform).ToArray();
            GameObject goalStrip = builder.Find("Goal strip");
            foreach (DoorMarker marker in Object.FindObjectsByType<DoorMarker>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                builder.Connect(marker, "signs", signs);
                if (goalStrip != null) builder.Connect(marker, "goalStrip", goalStrip.transform);
            }
            GameObject rubbish = builder.Find("Plot rubbish"); // Each piece shrinks on its own.
            builder.ListJoinedParts(rubbish != null ? rubbish.transform : null, kampung, Of(builder.Find("Market")), Of(builder.Find("Square"))); // The kampung stays in sides, so what is out of the picture isn't drawn.
            builder.Connect(Object.FindFirstObjectByType<JoinedParts>(), "shadows", ThingShadows());
            builder.Report();

            Undo.CollapseUndoOperations(undoGroup);
            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            PutFirstInBuild();
        }

        /// <summary>The first scene in this list is what a phone opens. Main Baru also needs the scene to be in it.</summary>
        private static void PutFirstInBuild()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            if (scenes.Length > 0 && scenes[0].path == ScenePath && scenes[0].enabled) return;
            var ordered = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
            // The others stay in the list but are switched off, so test scenes don't end up on a phone.
            ordered.AddRange(scenes.Where(item => item.path != ScenePath).Select(item => new EditorBuildSettingsScene(item.path, false)));
            EditorBuildSettings.scenes = ordered.ToArray();
            Debug.Log("Neighbourhood is now the first scene in the build.");
        }

        private static bool OpenScene()
        {
            if (SceneManager.GetActiveScene().path == ScenePath) return true;

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (!SceneManager.GetSceneAt(i).isDirty) continue;
                Debug.LogError("The open scene has unsaved changes. Save it first, then build the hotel again.");
                return false;
            }

            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
                return true;
            }

            EnsureFolder(Path.GetDirectoryName(ScenePath));
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // One flat colour lights the shadows evenly without a slow lighting bake.
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.58f);
            return EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static GeneratedRoot FindOrCreateRoot()
        {
            foreach (GameObject item in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                var found = item.GetComponent<GeneratedRoot>();
                if (found != null) return found;
            }
            var holder = new GameObject("Neighbourhood (generated)");
            Undo.RegisterCreatedObjectUndo(holder, "Build hotel");
            return holder.AddComponent<GeneratedRoot>();
        }

        // Measurements are in metres. X runs along the street and Z goes north.
        // The camera starts south of the owner, so nothing tall belongs south of the street.

        private static GameObject BuildGroundAndLight(SceneBuilder b)
        {
            b.Box("Ground", null, new Vector3(20f, -1f, 0f), new Vector3(180f, 1f, 140f), Colour("Ground", 0.45f, 0.55f, 0.35f));
            return b.Ensure("Sun", null,
                () =>
                {
                    var holder = new GameObject();
                    var sun = holder.AddComponent<Light>();
                    sun.type = LightType.Directional;
                    sun.intensity = 1.2f;
                    return holder;
                },
                item =>
                {
                    item.transform.localRotation = Quaternion.Euler(50f, 30f, 0f);
                    // Here and not above, so a scene that already has a sun gets it too.
                    item.GetComponent<Light>().shadows = LightShadows.Soft;
                });
        }

        private static HotelDirector BuildDirector(SceneBuilder b)
        {
            var director = SceneBuilder.Need<HotelDirector>(ObjectOf(b.Group("Game systems")));
            b.Connect(director, "economy", Data<EconomyConfig>("EconomyConfig"));
            b.Connect(director, "texts", TextFile());
            return director;
        }

        private static TextAsset TextFile() => AssetDatabase.LoadAssetAtPath<TextAsset>(DataFolder + "/Texts.txt");

        private static string Words(string id) => new GameTexts(TextFile().text).Get(id);

        private static void BuildPlot(SceneBuilder b, HotelDirector director)
        {
            Material fence = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material weeds = Colour("Weeds", 0.42f, 0.5f, 0.18f);
            Material rubbish = Colour("Rubbish", 0.4f, 0.36f, 0.25f);

            Transform plot = b.Group("Plot");
            b.Box("Plot soil", plot, new Vector3(0f, 0f, 9.5f), new Vector3(14f, 0.02f, 11f), Colour("Soil", 0.6f, 0.48f, 0.34f), false);
            // The 3 metre opening in the front is the gate.
            b.Box("Fence front west", plot, new Vector3(-4.25f, 0f, 4f), new Vector3(5.5f, 0.9f, 0.12f), fence);
            b.Box("Fence front east", plot, new Vector3(4.25f, 0f, 4f), new Vector3(5.5f, 0.9f, 0.12f), fence);
            GameObject westFence = b.Box("Fence west", plot, new Vector3(-7f, 0f, 11f), new Vector3(0.12f, 0.9f, 8f), fence);
            b.Box("Fence west front", plot, new Vector3(-7f, 0f, 5.5f), new Vector3(0.12f, 0.9f, 3f), fence); // Between us and the grass beside the warung.
            BuildSideLand(b, plot, director, westFence, fence);
            b.Box("Fence east", plot, new Vector3(7f, 0f, 9.5f), new Vector3(0.12f, 0.9f, 11f), fence);
            b.Box("Fence back", plot, new Vector3(0f, 0f, 15f), new Vector3(14f, 0.9f, 0.12f), fence);

            // Disappears when the player tidies the land.
            Transform mess = b.Group("Plot rubbish", plot);
            var weedSpots = new[]
            {
                new Vector2(-5.5f, 6f), new Vector2(-3f, 9f), new Vector2(-5f, 13f), new Vector2(0.5f, 13.5f),
                new Vector2(2f, 8f), new Vector2(5.5f, 12f), new Vector2(5f, 5.5f)
            };
            for (int i = 0; i < weedSpots.Length; i++)
            {
                b.Shape("Weeds " + (i + 1), mess, PrimitiveType.Sphere, new Vector3(weedSpots[i].x, 0.15f, weedSpots[i].y),
                    new Vector3(1f, 0.7f, 0.8f), weeds, false);
            }
            b.Shape("Rubbish box", mess, PrimitiveType.Cube, new Vector3(-1.5f, 0.25f, 11f), new Vector3(0.6f, 0.5f, 0.5f), rubbish, false, new Vector3(0f, 25f, 8f));
            b.Shape("Rubbish bag 1", mess, PrimitiveType.Sphere, new Vector3(3.6f, 0.25f, 10f), new Vector3(0.6f, 0.55f, 0.6f), Colour("Asphalt", 0.35f, 0.35f, 0.37f), false);
            b.Shape("Rubbish bag 2", mess, PrimitiveType.Sphere, new Vector3(4.1f, 0.2f, 9.6f), new Vector3(0.5f, 0.45f, 0.5f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            b.Shape("Old tyre", mess, PrimitiveType.Cylinder, new Vector3(-4f, 0.1f, 7.5f), new Vector3(0.8f, 0.1f, 0.8f), Colour("Asphalt", 0.35f, 0.35f, 0.37f), false);

            b.Connect(SceneBuilder.Need<TidyLandSpot>(ObjectOf(b.Group("Tidy land spot", plot, new Vector3(0f, 0f, 6.5f)))), "director", director);
            b.Retire("Sale sign"); // The land belongs to the family now.

            Transform reception = b.Group("Reception", plot, new Vector3(4.5f, 0f, 6.5f));
            b.Box("Reception table", reception, Vector3.zero, new Vector3(1.8f, 0.9f, 0.7f), fence);
            b.Box("Guest book", reception, new Vector3(-0.4f, 0.9f, 0f), new Vector3(0.4f, 0.05f, 0.3f), Colour("Accent", 0.15f, 0.55f, 0.65f), false);
            ReceptionRoof(b, reception);

            // The player can serve from any side of the table, but guests stand on its south side.
            Transform receptionSpot = b.Group("Reception spot", plot, new Vector3(4.5f, 0f, 6.7f));
            b.Connect(SceneBuilder.Need<ReceptionSpot>(ObjectOf(receptionSpot)), "director", director);

            BuildBreakfast(b, plot, director);
            BuildCanopy(b, plot, director);
            BuildRestaurant(b, plot, director);
            BuildToilet(b, plot, director);
            BuildStorage(b, plot, director);

            Transform sign = b.Group("Business sign", plot, new Vector3(0f, 0f, 4f));
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(sign));
            b.Box("Business sign west post", sign, new Vector3(-1.65f, 0f, 0f), new Vector3(0.14f, 2.4f, 0.14f), fence);
            b.Box("Business sign east post", sign, new Vector3(1.65f, 0f, 0f), new Vector3(0.14f, 2.4f, 0.14f), fence);
            var boardSize = new Vector3(3.6f, 0.8f, 0.08f);
            GameObject seaBoard = b.Box("Business sign board", sign, new Vector3(0f, 2.4f, 0f), boardSize, Colour("Accent", 0.15f, 0.55f, 0.65f));
            GameObject woodBoard = b.Box("Business sign board wood", sign, new Vector3(0f, 2.4f, 0f), boardSize, Colour("Sign wood", 0.36f, 0.22f, 0.12f), false);
            GameObject whiteBoard = b.Box("Business sign board white", sign, new Vector3(0f, 2.4f, 0f), boardSize, Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            BuildLevelLooks(b, sign, director);
            Transform signFace = b.Group("Business sign face", sign, new Vector3(0f, 2.8f, -0.06f));
            ScreenGenerator.SignText(b, "Business sign text", signFace, new Vector2(3.5f, 0.75f), Words("sign.business"), 0.5f, Color.white);
            GameObject signText = b.Find("Business sign text");
            var nameSign = SceneBuilder.Need<HotelNameSign>(signText);
            b.Connect(nameSign, "director", director);
            b.Connect(nameSign, "words", signText != null ? signText.GetComponentInChildren<UnityEngine.UI.Text>(true) : null);
            b.Connect(nameSign, "boards", seaBoard, woodBoard, whiteBoard);
            BuildEarlyLooks(b, plot, director);

            // The longer breakfast display needs the place of this palm.
            GameObject breakfastSpot = b.Find("Breakfast spot"), palm = b.Find("Star 2 palm west");
            if (breakfastSpot != null && palm != null) b.Connect(breakfastSpot.GetComponent<BreakfastSpot>(), "besideBigDisplay", palm);

            var plotView = SceneBuilder.Need<PlotView>(ObjectOf(plot));
            b.Connect(plotView, "director", director);
            b.Connect(plotView, "rubbish", ObjectOf(mess));
            b.Connect(plotView, "reception", ObjectOf(reception));
            b.Connect(plotView, "businessSign", ObjectOf(sign));

            BuildGarden(b, plot, director);
            BuildYard(b, plot, director);
            BuildLeaves(b, plot, director);

            Transform gate = b.Group("Gate spot", null, new Vector3(0f, 0f, 4f));
            b.Connect(SceneBuilder.Need<BusinessSignSpot>(ObjectOf(gate)), "director", director);
        }

        /// <summary>What the sign gets at each business level: a gold frame at level 2, and a row of lamps at level 3.</summary>
        private static void BuildLevelLooks(SceneBuilder b, Transform sign, HotelDirector director)
        {
            Material gold = Colour("Gold", 0.85f, 0.65f, 0.2f);
            Transform frame = b.Group("Level 2 look", sign, Vector3.zero);
            b.Box("Sign frame top", frame, new Vector3(0f, 3.2f, 0f), new Vector3(3.8f, 0.1f, 0.14f), gold, false);
            b.Box("Sign frame bottom", frame, new Vector3(0f, 2.3f, 0f), new Vector3(3.8f, 0.1f, 0.14f), gold, false);
            b.Box("Sign frame west", frame, new Vector3(-1.85f, 2.4f, 0f), new Vector3(0.1f, 0.8f, 0.14f), gold, false);
            b.Box("Sign frame east", frame, new Vector3(1.85f, 2.4f, 0f), new Vector3(0.1f, 0.8f, 0.14f), gold, false);

            Transform lamps = b.Group("Level 3 look", sign, Vector3.zero);
            Material lamp = Colour("Lamp", 1f, 0.9f, 0.55f);
            for (int i = 0; i < 7; i++)
            {
                b.Shape("Sign lamp " + (i + 1), lamps, PrimitiveType.Sphere, new Vector3(-1.5f + 0.5f * i, 3.4f, 0f), Vector3.one * 0.22f, lamp, false);
            }
            var nightLamps = SceneBuilder.Need<NightLamps>(ObjectOf(lamps));
            b.Connect(nightLamps, "director", director);
            b.Connect(nightLamps, "off", lamp);
            b.Connect(nightLamps, "lit", Colour("Lamp lit", 1f, 0.85f, 0.45f, "Unlit"));
            var looks = SceneBuilder.Need<LevelLooks>(ObjectOf(sign));
            b.Connect(looks, "director", director);
            b.Connect(looks, "looks", ObjectOf(frame), ObjectOf(lamps));

            Transform stars = b.Group("Star looks", sign != null ? sign.parent : null, new Vector3(0f, 0f, 4f)); // Not on the sign, which hides near the camera.
            // On the pavement and just inside the gate, higher than the carpet, which ends at 3.5 cm. Not on the sign either, or the
            // light would disappear while the owner walks through it.
            b.Retire("Sign lamps light ground");
            GroundGlow(b, nightLamps, "Gate light ground", stars, new Vector3(0f, 0.06f, 0f), new Vector2(5f, 3f));
            Transform second = b.Group("Star 2 look", stars);
            b.Box("Star 2 carpet", second, new Vector3(0f, 0f, 1.35f), new Vector3(1.4f, 0.035f, 2.5f), Colour("Carpet", 0.7f, 0.15f, 0.18f), false);
            for (int side = -1; side <= 1; side += 2)
            {
                string id = side < 0 ? "Star 2 palm west" : "Star 2 palm east";
                Transform palm = b.Group(id, second, new Vector3(side * 1.6f, 0f, 0.5f)); // Its leaves end before the longer breakfast display.
                b.Shape(id + " pot", palm, PrimitiveType.Cylinder, new Vector3(0f, 0.22f, 0f), new Vector3(0.5f, 0.22f, 0.5f), gold, false);
                b.Shape(id + " trunk", palm, PrimitiveType.Cylinder, new Vector3(0f, 0.85f, 0f), new Vector3(0.12f, 0.45f, 0.12f), Colour("Wood", 0.5f, 0.33f, 0.2f), false);
                for (int i = 0; i < 6; i++)
                {
                    Vector3 way = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * 0.36f;
                    b.Shape($"{id} leaf {i + 1}", palm, PrimitiveType.Sphere, new Vector3(way.x, 1.32f, way.z), new Vector3(0.2f, 0.06f, 0.85f), Colour("Leaves", 0.25f, 0.45f, 0.22f), false, new Vector3(22f, i * 60f, 0f));
                }
            }
            var starLooks = SceneBuilder.Need<StarLooks>(ObjectOf(stars));
            b.Connect(starLooks, "director", director);
            b.Connect(starLooks, "looks", ObjectOf(second), ObjectOf(BigReception(b, stars, gold)));
            b.Connect(starLooks, "walkableArea", SceneBuilder.Need<RuntimeNavMesh>(director != null ? director.gameObject : null));

            b.Retire("Hotel star"); // It stands before the name now, where the street can see it too.
        }

        /// <summary>The third star turns the table into a real reception: a dark desk with a gold star, a wall with keys behind it, and flowers.</summary>
        private static Transform BigReception(SceneBuilder b, Transform stars, Material gold)
        {
            Material wood = Colour("Dark wood", 0.33f, 0.2f, 0.13f);
            Transform look = b.Group("Star 3 look", stars, new Vector3(4.5f, 0f, 2.5f)); // At the reception table.
            b.Box("Star 3 desk front", look, new Vector3(0f, 0f, -0.38f), new Vector3(2f, 0.98f, 0.06f), wood, false);
            b.Box("Star 3 desk top", look, new Vector3(0f, 0.9f, 0f), new Vector3(2.1f, 0.05f, 0.86f), Colour("Marble", 0.92f, 0.91f, 0.88f), false);
            b.Box("Star 3 desk strip", look, new Vector3(0f, 0.12f, -0.42f), new Vector3(2f, 0.06f, 0.03f), gold, false);
            for (int i = 0; i < 2; i++) // Two squares on top of each other make a star.
            {
                b.Shape("Star 3 desk star " + (i + 1), look, PrimitiveType.Cube, new Vector3(0f, 0.55f, -0.42f), new Vector3(0.3f, 0.3f, 0.03f), gold, false, new Vector3(0f, 0f, i * 45f));
            }
            b.Shape("Star 3 bell", look, PrimitiveType.Sphere, new Vector3(0.45f, 0.98f, -0.1f), new Vector3(0.16f, 0.12f, 0.16f), gold, false);
            b.Box("Star 3 wall", look, new Vector3(-0.1f, 0f, 1.35f), new Vector3(2.4f, 2.1f, 0.1f), wood);
            b.Box("Star 3 wall top", look, new Vector3(-0.1f, 2.1f, 1.35f), new Vector3(2.5f, 0.08f, 0.16f), gold, false);
            for (int i = 0; i < 8; i++)
            {
                b.Box("Star 3 key " + (i + 1), look, new Vector3(-0.85f + i % 4 * 0.5f, i < 4 ? 1.25f : 0.95f, 1.28f), new Vector3(0.1f, 0.16f, 0.03f), gold, false);
            }
            Transform face = b.Group("Star 3 wall face", look, new Vector3(-0.1f, 1.78f, 1.28f));
            ScreenGenerator.SignText(b, "Reception text", face, new Vector2(2.2f, 0.45f), Words("sign.reception"), 0.32f, Color.white);
            b.Shape("Star 3 vase", look, PrimitiveType.Cylinder, new Vector3(-0.85f, 1.05f, 0.1f), new Vector3(0.14f, 0.1f, 0.14f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            b.Shape("Star 3 flowers", look, PrimitiveType.Sphere, new Vector3(-0.85f, 1.28f, 0.1f), new Vector3(0.34f, 0.3f, 0.34f), Colour("Flower red", 0.85f, 0.2f, 0.22f), false);
            return look;
        }

        /// <summary>The land for Kamar 3, west of Kamar 1 and behind the warung. South of it is only grass.</summary>
        private static void BuildSideLand(SceneBuilder b, Transform plot, HotelDirector director, GameObject oldFence, Material fence)
        {
            Transform place = b.Group("Side land", plot);
            Transform open = b.Group("Side land open", place);
            b.Box("Side land soil", open, new Vector3(-8.6f, 0f, 11.95f), new Vector3(3.2f, 0.02f, 6.1f), Colour("Soil", 0.6f, 0.48f, 0.34f), false);
            b.Box("Side fence south east", open, new Vector3(-7f, 0f, 7.95f), new Vector3(0.12f, 0.9f, 1.9f), fence);
            b.Box("Side fence front", open, new Vector3(-8.6f, 0f, 8.9f), new Vector3(3.2f, 0.9f, 0.12f), fence);
            b.Box("Side fence west", open, new Vector3(-10.2f, 0f, 11.95f), new Vector3(0.12f, 0.9f, 6.1f), fence);
            b.Box("Side fence back", open, new Vector3(-8.6f, 0f, 15f), new Vector3(3.2f, 0.9f, 0.12f), fence);
            var land = SceneBuilder.Need<SideLand>(ObjectOf(place));
            b.Connect(land, "director", director);
            b.Connect(land, "closed", oldFence);
            b.Connect(land, "open", ObjectOf(open));
            b.SetNumber(land, "roomNumber", 3);
            BuildWestLand(b, plot, director, oldFence: b.Find("Side fence west"), fence);
        }

        /// <summary>The land for Kamar 4, behind the warung. The player buys it at the fence beside Kamar 3.</summary>
        private static void BuildWestLand(SceneBuilder b, Transform plot, HotelDirector director, GameObject oldFence, Material fence)
        {
            Transform place = b.Group("West land", plot);
            Transform open = b.Group("West land open", place);
            b.Box("West land soil", open, new Vector3(-12.2f, 0f, 11.95f), new Vector3(4f, 0.02f, 6.1f), Colour("Soil", 0.6f, 0.48f, 0.34f), false);
            b.Box("West fence front", open, new Vector3(-12.2f, 0f, 8.9f), new Vector3(4f, 0.9f, 0.12f), fence);
            b.Box("West fence west", open, new Vector3(-14.2f, 0f, 11.95f), new Vector3(0.12f, 0.9f, 6.1f), fence);
            b.Box("West fence back", open, new Vector3(-12.2f, 0f, 15f), new Vector3(4f, 0.9f, 0.12f), fence);
            var land = SceneBuilder.Need<SideLand>(ObjectOf(place));
            b.Connect(land, "director", director);
            b.Connect(land, "closed", oldFence);
            b.Connect(land, "open", ObjectOf(open));
            b.SetNumber(land, "roomNumber", 4);

            Transform sale = b.Group("West land sign", place, new Vector3(-11.4f, 0f, 10.6f));
            b.Box("West land sign post", sale, Vector3.zero, new Vector3(0.12f, 1.8f, 0.12f), fence, false); // High enough to see it over the roof of the warung.
            b.Box("West land sign board", sale, new Vector3(0f, 1.7f, 0f), new Vector3(1.9f, 1.1f, 0.08f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            Transform face = b.Group("West land sign face", sale, new Vector3(0f, 2.25f, -0.06f));
            ScreenGenerator.SignText(b, "West land sign text", face, new Vector2(1.8f, 1.05f), Words("sign.sale"), 0.42f, DarkInk);
            var spot = SceneBuilder.Need<LandSpot>(ObjectOf(b.Group("West land spot", place, new Vector3(-9.8f, 0f, 9.5f))));
            b.Connect(spot, "director", director);
            b.Connect(spot, "saleSign", ObjectOf(sale));
        }

        /// <summary>Ten pots of jasmine on the fence, so the pavement stays free for people. The game shows one for each milestone of the land.</summary>
        private static void BuildGarden(SceneBuilder b, Transform plot, HotelDirector director)
        {
            Transform garden = b.Group("Land garden", plot, new Vector3(0f, 0.9f, 4f));
            // From the gate outwards, leaving the front of the breakfast display free.
            var places = new[] { 2.3f, -6.7f, 3f, 3.7f, 4.4f, 5.1f, 5.8f, 6.5f, -6f, -5.3f };
            var pots = new Object[places.Length];
            for (int i = 0; i < places.Length; i++)
            {
                string id = "Jasmine " + (i + 1);
                Transform pot = b.Group(id, garden, new Vector3(places[i], 0f, 0f));
                b.Shape(id + " pot", pot, PrimitiveType.Cylinder, new Vector3(0f, 0.16f, 0f), new Vector3(0.36f, 0.16f, 0.36f), Colour("Brick", 0.66f, 0.33f, 0.24f), false);
                b.Shape(id + " leaves", pot, PrimitiveType.Sphere, new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 0.45f, 0.5f), Colour("Leaves", 0.25f, 0.45f, 0.22f), false);
                b.Shape(id + " flower 1", pot, PrimitiveType.Sphere, new Vector3(-0.12f, 0.66f, -0.14f), new Vector3(0.12f, 0.1f, 0.12f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
                b.Shape(id + " flower 2", pot, PrimitiveType.Sphere, new Vector3(0.14f, 0.58f, -0.18f), new Vector3(0.12f, 0.1f, 0.12f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
                b.Shape(id + " flower 3", pot, PrimitiveType.Sphere, new Vector3(0.02f, 0.72f, 0.05f), new Vector3(0.12f, 0.1f, 0.12f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
                pots[i] = ObjectOf(pot);
            }
            var view = SceneBuilder.Need<LandGarden>(ObjectOf(garden));
            b.Connect(view, "director", director);
            b.Connect(view, "pots", pots);
        }

        /// <summary>
        /// Grey stones and Jiliani's pots. The pots stand at the edges, beside the ways that people walk. The soil stays visible along
        /// the fences and in front of the rooms, where the player can buy a terrace floor.
        /// </summary>
        private static void BuildYard(SceneBuilder b, Transform plot, HotelDirector director)
        {
            const string pot = "Prop_TerracePot_01";
            if (RoomModel(pot) == null) return;
            Material[] stone = { PictureColours("Paving", Paving.LoadColours()) };
            Transform yard = b.Group("Yard", plot);
            // Saved stones are used again, so they got another name when the bathroom moved into the yard.
            GameObject path = b.Model("Yard path", yard, Vector3.zero, Paving.Load("Yard path past the bathroom",
                Rect.MinMaxRect(-1f, 4f, 1f, 7.2f), // From the gate
                Rect.MinMaxRect(-3.2f, 6f, -1f, 7.2f), // behind the breakfast table
                Rect.MinMaxRect(-4.2f, 5.2f, -3.2f, 7.2f), // to the bathroom,
                Rect.MinMaxRect(-4.8f, 7.2f, -3.2f, 9.2f), // to Kamar 1,
                Rect.MinMaxRect(1f, 5.2f, 5.6f, 6f)), stone, false); // and to the reception.
            GameObject paving = b.Model("Yard paving", yard, Vector3.zero, Paving.Load("Yard paving past the bathroom",
                Rect.MinMaxRect(-1.4f, 4f, 1.4f, 5.6f), // The gate
                Rect.MinMaxRect(-4.2f, 5.2f, 1.5f, 7.2f), // The middle, up to the bathroom
                Rect.MinMaxRect(-6.8f, 7.2f, 1.5f, 9.2f), // and behind it
                Rect.MinMaxRect(1.4f, 4.8f, 6.2f, 6f), // In front of the reception
                Rect.MinMaxRect(5.7f, 6f, 6.3f, 8f), // Beside it
                Rect.MinMaxRect(3.2f, 8f, 6.3f, 9.6f)), stone, false); // Behind it, up to the canopy

            GameObject first = Pots("Yard plants 1", new Vector2(3.6f, 4.55f), new Vector2(4.5f, 4.55f), new Vector2(5.4f, 4.55f));
            GameObject more = Pots("Yard plants 2", new Vector2(6.65f, 7f), new Vector2(6.65f, 8.75f), new Vector2(6.65f, 9.42f),
                new Vector2(3.4f, 9.5f), new Vector2(3.4f, 8.85f));

            BuildYardPlants(b, more != null ? more.transform : null);

            var view = SceneBuilder.Need<YardView>(ObjectOf(yard));
            b.Connect(view, "director", director);
            b.Connect(view, "path", path);
            b.Connect(view, "paving", paving);
            b.Connect(view, "firstPlants", first);
            b.Connect(view, "morePlants", more);
            b.Connect(view, "walkableArea", SceneBuilder.Need<RuntimeNavMesh>(director != null ? director.gameObject : null));

            GameObject Pots(string id, params Vector2[] places)
            {
                Transform group = b.Group(id, yard);
                for (int i = 0; i < places.Length; i++)
                {
                    var place = new Vector3(places[i].x, 0.02f, places[i].y);
                    PlaceRoomModel(b, pot, $"{id} pot {i + 1}", group, place);
                    Solid(b, $"{id} pot {i + 1} body", group, place + Vector3.up * 0.3f, new Vector3(0.5f, 0.6f, 0.5f));
                }
                return ObjectOf(group);
            }
        }

        /// <summary>
        /// Jiliani's banana plants and flower beds, which come with all eight pots.
        /// </summary>
        private static void BuildYardPlants(SceneBuilder b, Transform more)
        {
            const string banana = "Prop_BroadLeafPlant_01";
            const string flowers = "Prop_GroundCover_01";
            b.Retire("Yard banana 2 place"); // It grew beside the breakfast display, which stands there itself now.
            if (more == null || RoomModel(banana) == null || RoomModel(flowers) == null) return;

            // Along the wall of Kamar 2, on the side of the way to the food stall.
            PlaceRoomModel(b, flowers, "Yard flowers 1", b.Group("Yard flowers 1 place", more, new Vector3(2.3f, 0.02f, 10.7f), 90f), Vector3.zero, false);
            PlaceRoomModel(b, flowers, "Yard flowers 2", b.Group("Yard flowers 2 place", more, new Vector3(2.3f, 0.02f, 11.75f), 270f), Vector3.zero, false);
            Banana("Yard banana 1", more, new Vector3(6.35f, 0.02f, 4.42f)); // In the corner, clear of the bench.
            Banana("Yard banana 3", more, new Vector3(-8.3f, 0.02f, 6f)); // On the grass beside the warung, where the bathroom was.

            void Banana(string id, Transform parent, Vector3 place)
            {
                PlaceRoomModel(b, banana, id, parent, place);
                Solid(b, id + " body", parent, place + Vector3.up * 0.3f, new Vector3(0.34f, 0.6f, 0.34f)); // Only the stem. Leaves give way.
            }
        }

        /// <summary>Three piles of leaves, away from the places where the owner does other things.</summary>
        private static void BuildLeaves(SceneBuilder b, Transform plot, HotelDirector director)
        {
            var places = new[] { new Vector3(-1.5f, 0f, 7.2f), new Vector3(0.9f, 0f, 6.8f), new Vector3(-3.7f, 0f, 7.6f) };
            for (int i = 0; i < places.Length; i++)
            {
                string id = "Leaves " + (i + 1);
                Transform spot = b.Group(id + " spot", plot, places[i]);
                Transform pile = b.Group(id, spot);
                for (int leaf = 0; leaf < 7; leaf++)
                {
                    // Spread in a circle, each turned differently, so they don't look like one block.
                    Vector3 place = Quaternion.Euler(0f, leaf * 51f, 0f) * new Vector3(0.14f + leaf % 3 * 0.17f, 0.04f + leaf % 2 * 0.03f, 0f);
                    Material colour = leaf % 2 == 0 ? Colour("Dry leaves", 0.72f, 0.45f, 0.16f) : Colour("Weeds", 0.42f, 0.5f, 0.18f);
                    b.Shape(id + " leaf " + (leaf + 1), pile, PrimitiveType.Cube, place, new Vector3(0.26f, 0.03f, 0.16f), colour, false, new Vector3(leaf * 7f % 15f, leaf * 73f, 8f));
                }
                var sweep = SceneBuilder.Need<LeafSpot>(ObjectOf(spot));
                b.Connect(sweep, "director", director);
                b.Connect(sweep, "leaves", ObjectOf(pile));
                b.SetNumber(sweep, "number", i + 1);
            }
        }

        /// <summary>A roof on four posts with a bench, on the free ground east of the rooms.</summary>
        private static void BuildCanopy(SceneBuilder b, Transform plot, HotelDirector director)
        {
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Transform place = b.Group("Canopy place", plot, new Vector3(4.8f, 0f, 11.2f));

            Transform site = b.Group("Canopy site", place);
            b.Box("Canopy site ground", site, Vector3.zero, new Vector3(3.2f, 0.04f, 2.6f), Colour("Path", 0.6f, 0.58f, 0.55f), false);

            Transform canopy = b.Group("Canopy", place);
            b.Box("Canopy floor", canopy, Vector3.zero, new Vector3(3.2f, 0.05f, 2.6f), Colour("Path", 0.6f, 0.58f, 0.55f), false);
            b.Box("Canopy post 1", canopy, new Vector3(-1.5f, 0f, -1.2f), new Vector3(0.12f, 2.3f, 0.12f), wood);
            b.Box("Canopy post 2", canopy, new Vector3(1.5f, 0f, -1.2f), new Vector3(0.12f, 2.3f, 0.12f), wood);
            b.Box("Canopy post 3", canopy, new Vector3(-1.5f, 0f, 1.2f), new Vector3(0.12f, 2.3f, 0.12f), wood);
            b.Box("Canopy post 4", canopy, new Vector3(1.5f, 0f, 1.2f), new Vector3(0.12f, 2.3f, 0.12f), wood);
            // The front is the high side, so the camera sees the people below it.
            GameObject roof = b.Shape("Canopy roof", canopy, PrimitiveType.Cube, new Vector3(0f, 2.45f, 0.35f), new Vector3(3.5f, 0.08f, 2.1f),
                Colour("Brick", 0.66f, 0.33f, 0.24f), true, new Vector3(10f, 0f, 0f));
            SceneBuilder.Need<HideWhenBlocking>(roof);
            b.Box("Canopy bench", canopy, new Vector3(0f, 0f, 0.9f), new Vector3(2.6f, 0.45f, 0.45f), wood);

            Transform neighbours = b.Group("Canopy neighbours", canopy);
            Person(b, b.Group("Neighbour 1", neighbours, new Vector3(-0.9f, 0f, 0.35f), 180f), "Neighbour 1", Colour("Guest shirt 4", 0.35f, 0.6f, 0.4f));
            Person(b, b.Group("Neighbour 2", neighbours, new Vector3(-0.2f, 0f, 0.35f), 160f), "Neighbour 2", GuestShirts[6]);
            Transform waiting = b.Group("Canopy waiting guest", canopy, new Vector3(0.8f, 0f, 0.35f), 180f);
            Person(b, waiting, "Waiting guest", Colour("Guest shirt 2", 0.55f, 0.4f, 0.7f));

            var spot = SceneBuilder.Need<CanopySpot>(ObjectOf(b.Group("Canopy spot", plot, new Vector3(4.8f, 0f, 9.3f))));
            b.Connect(spot, "director", director);
            b.Connect(spot, "canopy", ObjectOf(canopy));
            b.Connect(spot, "site", ObjectOf(site));
            b.Connect(spot, "neighbours", ObjectOf(neighbours));
            b.Connect(spot, "waitingGuest", ObjectOf(waiting));
        }

        /// <summary>
        /// The food stall behind the canopy, with a way along Kamar 2 to reach it. First a counter with a cook, then a tent with tables
        /// under the canopy, and then a big sign with lanterns.
        /// </summary>
        private static void BuildRestaurant(SceneBuilder b, Transform plot, HotelDirector director)
        {
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material red = Colour("Flower red", 0.85f, 0.2f, 0.22f);
            Material white = Colour("Sheet", 0.93f, 0.92f, 0.88f);
            Transform place = b.Group("Restaurant place", plot, new Vector3(4.9f, 0f, 14f));

            Transform site = b.Group("Restaurant site", place);
            b.Box("Restaurant site ground", site, Vector3.zero, new Vector3(3.4f, 0.04f, 1.4f), Colour("Path", 0.6f, 0.58f, 0.55f), false);

            // Level 1: a cart with a pot, plates and a roof. The counter only stops people. What they see is one model.
            Transform cart = b.Group("Restaurant level 1", place);
            b.Box("Restaurant counter", cart, new Vector3(0f, 0f, -0.35f), new Vector3(2.8f, 0.95f, 0.5f), wood);
            Transform cartRoof = b.Group("Restaurant roof", cart);
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(cartRoof));
            CartLooks(b, cart, cartRoof);
            GameObject board = b.Box("Restaurant board", cartRoof, new Vector3(0f, 2.45f, -0.7f), new Vector3(1.9f, 0.5f, 0.06f), red, false);
            Transform face = b.Group("Restaurant board face", cartRoof, new Vector3(0f, 2.7f, -0.75f));
            ScreenGenerator.SignText(b, "Restaurant text", face, new Vector2(1.8f, 0.45f), Words("sign.restaurant"), 0.34f, Color.white);
            Transform cook = b.Group("Restaurant cook", cart, new Vector3(-0.6f, 0f, 0.25f), 180f);
            Person(b, cook, "Restaurant cook", white, white);

            // Level 2: tables with stools under the canopy.
            Transform tent = b.Group("Restaurant level 2", place);
            for (int i = 0; i < 2; i++)
            {
                string id = "Restaurant table " + (i + 1);
                Transform table = b.Group(id, tent, new Vector3(i == 0 ? -1f : 0.8f, 0f, -3.3f));
                b.Box(id + " top", table, new Vector3(0f, 0.68f, 0f), new Vector3(0.85f, 0.05f, 0.6f), red, false);
                b.Box(id + " foot", table, Vector3.zero, new Vector3(0.5f, 0.68f, 0.3f), wood);
                b.Shape(id + " stool west", table, PrimitiveType.Cylinder, new Vector3(-0.62f, 0.2f, 0f), new Vector3(0.32f, 0.2f, 0.32f), white, false);
                b.Shape(id + " stool east", table, PrimitiveType.Cylinder, new Vector3(0.62f, 0.2f, 0f), new Vector3(0.32f, 0.2f, 0.32f), white, false);
            }

            // Level 3: a high sign that the street can see, lanterns and a fridge.
            Transform house = b.Group("Restaurant level 3", place);
            Transform top = b.Group("Restaurant big sign", house);
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(top));
            b.Box("Restaurant big board", top, new Vector3(0f, 3.05f, -0.4f), new Vector3(3.3f, 0.75f, 0.08f), Colour("Dark wood", 0.33f, 0.2f, 0.13f), false);
            b.Box("Restaurant big frame", top, new Vector3(0f, 3f, -0.4f), new Vector3(3.4f, 0.06f, 0.12f), Colour("Gold", 0.85f, 0.65f, 0.2f), false);
            Transform bigFace = b.Group("Restaurant big face", top, new Vector3(0f, 3.43f, -0.46f));
            ScreenGenerator.SignText(b, "Restaurant big text", bigFace, new Vector2(3.2f, 0.65f), Words("sign.restaurant_big"), 0.4f, Color.white);
            Transform lanterns = b.Group("Restaurant lanterns", house);
            Material off = Colour("Lantern", 0.8f, 0.2f, 0.15f);
            for (int i = 0; i < 5; i++)
            {
                b.Shape("Restaurant lantern " + (i + 1), lanterns, PrimitiveType.Sphere, new Vector3(-1.4f + i * 0.7f, 2.05f, -0.8f), new Vector3(0.26f, 0.3f, 0.26f), off, false);
            }
            var lamps = SceneBuilder.Need<NightLamps>(ObjectOf(lanterns));
            b.Connect(lamps, "director", director);
            b.Connect(lamps, "off", off);
            b.Connect(lamps, "lit", Colour("Lantern lit", 1f, 0.36f, 0.22f, "Unlit"));
            // In front of the counter, higher than the floors under the canopy, which end at 6.5 cm.
            GroundGlow(b, lamps, "Restaurant lanterns light ground", lanterns, new Vector3(0f, 0.08f, -1.25f), new Vector2(3.6f, 1.7f));
            b.Box("Restaurant fridge", house, new Vector3(1.55f, 0f, 0.4f), new Vector3(0.6f, 1.7f, 0.55f), Colour("Accent", 0.15f, 0.55f, 0.65f));
            b.Box("Restaurant fridge glass", house, new Vector3(1.55f, 0.35f, 0.11f), new Vector3(0.48f, 1.2f, 0.03f), Colour("Tiles", 0.55f, 0.78f, 0.85f), false);

            var diners = new[]
            {
                Diners(b, place, 1, new Vector3(0.1f, 0f, -0.95f), new Vector3(0.95f, 0f, -0.95f), 0f, 0f),
                Diners(b, place, 2, new Vector3(-1.62f, -0.28f, -3.3f), new Vector3(0.18f, -0.28f, -3.3f), 90f, 90f), // On the stools.
                Diners(b, place, 3, new Vector3(-0.38f, -0.28f, -3.3f), new Vector3(1.42f, -0.28f, -3.3f), 270f, 270f)
            };
            var spot = SceneBuilder.Need<RestaurantSpot>(ObjectOf(b.Group("Restaurant spot", plot, new Vector3(2.7f, 0f, 12.7f))));
            b.Connect(spot, "director", director);
            b.Connect(spot, "site", ObjectOf(site));
            b.Connect(spot, "levels", ObjectOf(cart), ObjectOf(tent), ObjectOf(house));
            b.Connect(spot, "smallSign", board, ObjectOf(face));
            b.Connect(spot, "diners", diners.Select(group => (Object)ObjectOf(group)).ToArray());
        }

        private static Transform Diners(SceneBuilder b, Transform place, int level, Vector3 first, Vector3 second, float firstTurn, float secondTurn)
        {
            string id = "Restaurant diners " + level;
            Transform group = b.Group(id, place);
            var shirts = new[] { Colour("Guest shirt 1", 0.85f, 0.45f, 0.3f), Colour("Guest shirt 2", 0.55f, 0.4f, 0.7f), Colour("Guest shirt 3", 0.9f, 0.75f, 0.3f), Colour("Guest shirt 4", 0.35f, 0.6f, 0.4f) };
            Diner(b, b.Group(id + " a", group, first, firstTurn), id + " a", shirts[level % 4]);
            Diner(b, b.Group(id + " b", group, second, secondTurn), id + " b", GuestShirts[FirstWoman + level % 4]);
            return group;
        }

        /// <summary>The first two stand at the cart. The others sit on the stools, where the simple shape stands below the ground.</summary>
        private static void Diner(SceneBuilder b, Transform place, string id, Material shirt)
        {
            const float stoolHeight = 0.4f;
            bool sits = place != null && place.localPosition.y < 0f && CharacterFile(SittingFile) != null;
            Person(b, place, id, shirt, null, sits ? SittingFile : GuestFile, sits ? stoolHeight - place.localPosition.y : 0f);
        }

        /// <summary>A shelf with sheets, a basket and a washing machine, against the wall between the two doors.</summary>
        private static void BuildStorage(SceneBuilder b, Transform plot, HotelDirector director)
        {
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material sheet = Colour("Sheet", 0.93f, 0.92f, 0.88f);
            Material metal = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Transform place = b.Group("Storage place", plot, new Vector3(-2f, 0f, 10.62f));
            Transform furniture = b.Group("Storage", place);

            b.Box("Storage shelf west", furniture, new Vector3(-0.95f, 0f, 0f), new Vector3(0.06f, 1.3f, 0.45f), wood);
            b.Box("Storage shelf east", furniture, new Vector3(-0.15f, 0f, 0f), new Vector3(0.06f, 1.3f, 0.45f), wood);
            for (int i = 0; i < 3; i++)
            {
                b.Box("Storage board " + (i + 1), furniture, new Vector3(-0.55f, 0.1f + i * 0.58f, 0f), new Vector3(0.8f, 0.05f, 0.45f), wood, false);
            }
            var clean = new Object[6];
            for (int i = 0; i < clean.Length; i++)
            {
                // Two piles of three, on the middle and the upper board.
                clean[i] = b.Box("Clean sheet " + (i + 1), furniture, new Vector3(-0.55f, (i < 3 ? 0.73f : 1.31f) + i % 3 * 0.11f, -0.02f), new Vector3(0.6f, 0.1f, 0.36f), sheet, false);
            }

            b.Box("Washing machine", furniture, new Vector3(0.3f, 0f, 0f), new Vector3(0.6f, 0.85f, 0.5f), sheet);
            b.Shape("Washing machine ring", furniture, PrimitiveType.Cylinder, new Vector3(0.3f, 0.42f, -0.26f), new Vector3(0.44f, 0.02f, 0.44f), metal, false, new Vector3(90f, 0f, 0f));
            Transform drum = b.Group("Washing machine drum", furniture, new Vector3(0.3f, 0.42f, -0.29f));
            b.Box("Washing machine cloth 1", drum, new Vector3(0.05f, -0.13f, 0f), new Vector3(0.16f, 0.1f, 0.02f), Colour("Accent", 0.15f, 0.55f, 0.65f), false);
            b.Box("Washing machine cloth 2", drum, new Vector3(-0.07f, 0.03f, 0f), new Vector3(0.12f, 0.1f, 0.02f), sheet, false);

            b.Shape("Laundry basket", furniture, PrimitiveType.Cylinder, new Vector3(0.95f, 0.2f, -0.05f), new Vector3(0.5f, 0.2f, 0.5f), Colour("Warung wall", 0.9f, 0.76f, 0.42f), false);
            var dirty = new Object[4];
            for (int i = 0; i < dirty.Length; i++)
            {
                dirty[i] = b.Shape("Dirty sheet " + (i + 1), furniture, PrimitiveType.Sphere, new Vector3(0.88f + i % 2 * 0.14f, 0.42f + i * 0.09f, -0.1f + i % 3 * 0.06f), new Vector3(0.38f, 0.2f, 0.34f), Colour("Rubbish", 0.4f, 0.36f, 0.25f), false);
            }

            // The lowest board has the toilet paper and the soap.
            var papers = new Object[3];
            var soaps = new Object[3];
            for (int i = 0; i < papers.Length; i++)
            {
                papers[i] = b.Shape("Storage paper " + (i + 1), furniture, PrimitiveType.Cylinder, new Vector3(-0.83f + i * 0.14f, 0.24f, -0.06f), new Vector3(0.13f, 0.08f, 0.13f), sheet, false);
                soaps[i] = b.Box("Storage soap " + (i + 1), furniture, new Vector3(-0.42f + i * 0.1f, 0.15f, -0.06f), new Vector3(0.07f, 0.24f, 0.1f), Colour("Soap", 0.3f, 0.7f, 0.45f), false);
                b.Box("Storage towel " + (i + 1), furniture, new Vector3(0.3f, 0.85f + i * 0.08f, 0f), new Vector3(0.46f, 0.075f, 0.34f), Colour("Towel", 0.35f, 0.65f, 0.85f), false);
            }

            var spot = SceneBuilder.Need<StorageSpot>(ObjectOf(b.Group("Storage spot", place, new Vector3(0f, 0f, -1.12f))));
            b.Connect(spot, "director", director);
            b.Connect(spot, "furniture", ObjectOf(furniture));
            b.Connect(spot, "cleanSheets", clean);
            b.Connect(spot, "dirtySheets", dirty);
            b.Connect(spot, "papers", papers);
            b.Connect(spot, "soaps", soaps);
            b.Connect(spot, "drum", SceneBuilder.Need<Spin>(ObjectOf(drum)));
        }

        /// <summary>
        /// The middle of the shared bathroom, which is 2.5 by 2.7 metres. Its lamp, the tap at its corner and the places of the guests
        /// follow from this one number. The breakfast display, the daybed, the paving and the lamps of the yard keep clear of it.
        /// </summary>
        private static readonly Vector3 ToiletPlace = new Vector3(-5.65f, 0f, 5.6f);

        /// <summary>
        /// Jiliani's bathroom, in the front west corner of the yard, with its door in the east. Its roof lifts off while
        /// the owner is there, so the inside is visible then. The walls are made here, because their outside changes with the paint that the player buys.
        /// Until the first star it looks old and simple.
        /// </summary>
        private static void BuildToilet(SceneBuilder b, Transform plot, HotelDirector director)
        {
            Material wall = Colour("Wall", 0.92f, 0.86f, 0.71f);
            Transform place = b.Group("Toilet place", plot, ToiletPlace);
            Transform building = b.Group("Toilet", place);
            // The walls towards the street and the door are low, so the inside can always be seen. An older version hid the whole building.
            if (building != null && building.TryGetComponent(out HideWhenBlocking hides)) Undo.DestroyObjectImmediate(hides);
            b.Retire("Toilet roof"); // The first toilet was a closed box.
            b.Retire("Toilet door");
            b.Box("Toilet walls", building, new Vector3(0f, 0f, 1.3f), new Vector3(2.5f, 1.95f, 0.1f), wall);
            b.Box("Toilet wall west", building, new Vector3(-1.2f, 0f, 0f), new Vector3(0.1f, 1.95f, 2.5f), wall);
            b.Box("Toilet wall street", building, new Vector3(0f, 0f, -1.3f), new Vector3(2.5f, 0.8f, 0.1f), wall);
            // Not solid up to the door, or the opening would be too narrow for the guests. Invisible walls stand further back.
            b.Box("Toilet wall behind door", building, new Vector3(1.2f, 0f, 0.78f), new Vector3(0.1f, 1.95f, 0.94f), wall, false);
            b.Box("Toilet wall before door", building, new Vector3(1.2f, 0f, -0.9f), new Vector3(0.1f, 0.8f, 0.7f), wall, false);
            Solid(b, "Toilet solid behind door", building, new Vector3(1.2f, 1f, 0.85f), new Vector3(0.1f, 2f, 0.8f));
            Solid(b, "Toilet solid before door", building, new Vector3(1.2f, 1f, -0.98f), new Vector3(0.1f, 2f, 0.54f));
            Solid(b, "Toilet solid sink", building, new Vector3(0.55f, 0.5f, 0.9f), new Vector3(1.2f, 1f, 0.7f));
            Solid(b, "Toilet solid glass", building, new Vector3(-0.22f, 1f, 0.85f), new Vector3(0.06f, 2f, 0.8f)); // Shorter than the glass, so guests can walk past the bench into the shower.
            Solid(b, "Toilet solid bench", building, new Vector3(-0.98f, 0.5f, -0.67f), new Vector3(0.34f, 1f, 1.06f));
            Transform simple = BuildSimpleToilet(b, building);
            GameObject model = RoomModel(BathroomFile) == null ? null : PlaceRoomModel(b, BathroomFile, "Toilet bathroom model", building, Vector3.zero);
            if (RoomModel(BathroomFile) != null) BuildFixtures(b, building, director);

            // It would hide the owner on the daybed behind it, so it disappears like a roof while they are there. The camera only finds
            // this invisible wall when it looks from there, so the bathroom stays visible for someone inside or at its door.
            Solid(b, "Toilet hides owner", building, new Vector3(0f, 1.3f, 1.3f), new Vector3(2.5f, 2.6f, 0.1f));
            b.Connect(SceneBuilder.Need<HideWhenBlocking>(b.Find("Toilet hides owner")), "hides", building);

            // On the fence, because that covers the board on the wall for everyone in the street. Between the jasmine and the bougainvillea.
            b.Box("Toilet sign board", building, new Vector3(0.15f, 0.42f, -1.675f), new Vector3(0.8f, 0.34f, 0.03f), Colour("Sign wood", 0.36f, 0.22f, 0.12f), false);
            Transform face = b.Group("Toilet sign face", building, new Vector3(0.15f, 0.59f, -1.7f));
            ScreenGenerator.SignText(b, "Toilet sign text", face, new Vector2(1.3f, 0.35f), Words("sign.toilet"), 0.19f, Color.white);
            ScreenGenerator.DoorSign<ToiletMarker>(b, director, place, "Toilet marker", new Vector3(1.1f, 3.4f, -0.1f), 1.2f); // Above the roof.

            b.Retire("Toilet fence"); // It closed the yard until the bathroom was there. Now the fence always goes on to the front.

            var spot = SceneBuilder.Need<ToiletSpot>(ObjectOf(b.Group("Toilet spot", place, new Vector3(1.75f, 0f, -0.1f))));
            b.Connect(spot, "director", director);
            b.Connect(spot, "building", ObjectOf(building));
            BuildToiletRoof(b, place, spot);
            if (model == null) return; // Then the simple one stays.
            b.Connect(spot, "simpleLook", ObjectOf(simple));
            b.Connect(spot, "betterLook", model);
        }

        /// <summary>
        /// Beside the building and not in it: the building hides as a whole for someone right behind it, and two switches for the same
        /// roof would undo each other. The walls always stay for someone at the door or inside.
        /// </summary>
        private static void BuildToiletRoof(SceneBuilder b, Transform place, ToiletSpot spot)
        {
            Transform roof = b.Group("Bathroom roof", place);
            if (roof == null) return;
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(roof));
            GameObject usual = SolidModel(b, "Bathroom roof model", roof, SolidShape.Load("Bathroom roof", HouseShapes.BathroomRoof));
            GameObject simple = SolidModel(b, "Bathroom simple roof model", roof, SolidShape.Load("Early bathroom roof", EarlyShapes.BathroomRoof));
            // Only so that the camera notices it. It is high above everybody.
            const float slope = 28f;
            Solid(b, "Bathroom roof cover front", roof, new Vector3(0f, 2.62f, -0.81f), new Vector3(2.9f, 0.06f, 1.8f), new Vector3(-slope, 0f, 0f));
            Solid(b, "Bathroom roof cover back", roof, new Vector3(0f, 2.62f, 0.81f), new Vector3(2.9f, 0.06f, 1.8f), new Vector3(slope, 0f, 0f));
            b.Connect(spot, "roof", ObjectOf(roof));
            b.Connect(spot, "betterRoof", usual);
            b.Connect(spot, "simpleRoof", simple);
        }

        /// <summary>The roof lifts off while the owner is inside, at the door or a step around them.</summary>
        private static void OpenToiletRoof(SceneBuilder b, Transform owner)
        {
            GameObject roof = b.Find("Bathroom roof");
            Transform place = b.Group("Bathroom opening", null, ToiletPlace + new Vector3(0.75f, 0f, 0f));
            if (roof == null || place == null || place.TryGetComponent(out RoomRow _)) return; // Whoever changed its size by hand keeps it.
            var opening = SceneBuilder.Need<RoomRow>(ObjectOf(place));
            b.Connect(opening, "owner", owner);
            b.Connect(opening, "fronts", new Object[] { roof.GetComponent<HideWhenBlocking>() });
            var fields = new SerializedObject(opening);
            fields.FindProperty("terraceSize").vector2Value = new Vector2(4.4f, 3.4f);
            fields.ApplyModifiedProperties();
        }

        /// <summary>
        /// The bathroom before the first star: bare brick, a squat toilet, a tub of water with a dipper, and buckets. Everything stands
        /// where Jiliani's model has its own things, so the same invisible walls, places and door fit both. About 900 triangles.
        /// </summary>
        private static Transform BuildSimpleToilet(SceneBuilder b, Transform building)
        {
            Material brick = Colour("Brick", 0.66f, 0.33f, 0.24f);
            Material concrete = Colour("Concrete", 0.68f, 0.67f, 0.64f);
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material metal = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Material white = Colour("Sheet", 0.93f, 0.92f, 0.88f);
            Material water = Colour("Langit", 0.66f, 0.84f, 0.92f);
            Material blue = Colour("Accent", 0.15f, 0.55f, 0.65f);
            Material yellow = Colour("Flower yellow", 0.98f, 0.8f, 0.2f);
            Transform look = b.Group("Toilet simple look", building);

            // One centimetre around the painted walls, so only the brick shows.
            Brick("back", new Vector3(0f, 0f, 1.3f), new Vector3(2.5f, 1.95f, 0.1f));
            Brick("west", new Vector3(-1.2f, 0f, 0f), new Vector3(0.1f, 1.95f, 2.5f));
            Brick("street", new Vector3(0f, 0f, -1.3f), new Vector3(2.5f, 0.8f, 0.1f));
            Brick("behind door", new Vector3(1.2f, 0f, 0.78f), new Vector3(0.1f, 1.95f, 0.94f));
            Brick("before door", new Vector3(1.2f, 0f, -0.9f), new Vector3(0.1f, 0.8f, 0.7f));
            Part("floor", Vector3.zero, new Vector3(2.4f, 0.05f, 2.6f), concrete);
            Part("plaster", new Vector3(0f, 0.05f, 1.23f), new Vector3(2.26f, 1f, 0.014f), concrete);
            Part("door post 1", new Vector3(1.2f, 0.05f, 0.3f), new Vector3(0.14f, 1.95f, 0.06f), wood);
            Part("door post 2", new Vector3(1.2f, 0.05f, -0.54f), new Vector3(0.14f, 1.95f, 0.06f), wood);
            Part("door beam", new Vector3(1.2f, 1.95f, -0.12f), new Vector3(0.16f, 0.09f, 0.96f), wood);
            // A sheet of zinc along the back, like the small roof of the model.
            b.Shape("Toilet simple roof", look, PrimitiveType.Cube, new Vector3(0f, 2.045f, 1.2f), new Vector3(2.7f, 0.03f, 0.5f), metal, false, new Vector3(-14f, 0f, 0f));

            // The squat toilet, on a step.
            Part("step", new Vector3(0.48f, 0.05f, 0.87f), new Vector3(1.32f, 0.17f, 0.74f), concrete);
            Part("pan", new Vector3(0.17f, 0.22f, 0.82f), new Vector3(0.36f, 0.035f, 0.56f), white);
            Part("pan hole", new Vector3(0.17f, 0.253f, 0.8f), new Vector3(0.13f, 0.006f, 0.34f), Colour("Asphalt", 0.35f, 0.35f, 0.37f));
            Part("pan foot 1", new Vector3(0.05f, 0.25f, 0.8f), new Vector3(0.07f, 0.03f, 0.2f), white);
            Part("pan foot 2", new Vector3(0.29f, 0.25f, 0.8f), new Vector3(0.07f, 0.03f, 0.2f), white);
            b.Shape("Toilet simple paper", look, PrimitiveType.Cylinder, new Vector3(0.5f, 0.75f, 1.16f), new Vector3(0.11f, 0.05f, 0.11f), white, false, new Vector3(0f, 0f, 90f));
            Part("paper board", new Vector3(0.5f, 0.81f, 1.18f), new Vector3(0.14f, 0.02f, 0.1f), wood);

            // The tap above a bucket. The drops of BuildFixtures fall just as far as its water.
            Part("tap pipe", new Vector3(0.86f, 0.22f, 1.205f), new Vector3(0.04f, 0.83f, 0.04f), metal);
            Part("tap spout", new Vector3(0.86f, 0.99f, 1.14f), new Vector3(0.035f, 0.035f, 0.17f), metal);
            Part("tap nose", new Vector3(0.86f, 0.95f, 1.07f), new Vector3(0.035f, 0.05f, 0.035f), metal);
            Part("tap handle", new Vector3(0.86f, 1.025f, 1.1f), new Vector3(0.09f, 0.02f, 0.02f), blue);
            Part("bucket stand", new Vector3(0.86f, 0.22f, 1.04f), new Vector3(0.36f, 0.26f, 0.32f), concrete);
            Bucket("bucket 1", new Vector3(0.86f, 0.48f, 1.05f), 0.26f, 0.26f, blue);

            // Where people wash themselves: a low wall, a post for the curtain, and a bucket with a dipper.
            Part("low wall", new Vector3(-0.22f, 0.05f, 0.78f), new Vector3(0.09f, 1f, 0.9f), concrete);
            Part("curtain post", new Vector3(-0.22f, 0.05f, 0.3f), new Vector3(0.06f, 1.82f, 0.06f), wood);
            Bucket("bucket 2", new Vector3(-1f, 0.05f, 1.08f), 0.24f, 0.32f, Colour("Flower red", 0.85f, 0.2f, 0.22f));
            Dipper("dipper 1", new Vector3(-0.98f, 0.39f, 1.05f));

            // The tub, where the model has a bench.
            Part("tub side 1", new Vector3(-0.815f, 0.05f, -0.675f), new Vector3(0.05f, 0.55f, 0.95f), concrete);
            Part("tub side 2", new Vector3(-0.985f, 0.05f, -1.125f), new Vector3(0.29f, 0.55f, 0.05f), concrete);
            Part("tub side 3", new Vector3(-0.985f, 0.05f, -0.225f), new Vector3(0.29f, 0.55f, 0.05f), concrete);
            Part("tub water", new Vector3(-0.985f, 0.05f, -0.675f), new Vector3(0.29f, 0.47f, 0.85f), water);
            Dipper("dipper 2", new Vector3(-1.02f, 0.54f, -0.5f));
            Part("towel", new Vector3(-1.125f, 0.9f, 0f), new Vector3(0.025f, 0.5f, 0.28f), Colour("Towel", 0.35f, 0.65f, 0.85f));
            return look;

            void Part(string id, Vector3 bottomCentre, Vector3 size, Material material) => b.Box("Toilet simple " + id, look, bottomCentre, size, material, false);

            void Brick(string id, Vector3 bottomCentre, Vector3 size) => Part("wall " + id, bottomCentre, size + new Vector3(0.02f, 0.01f, 0.02f), brick);

            void Bucket(string id, Vector3 foot, float width, float height, Material material)
            {
                // A cylinder is twice as high as its size says.
                b.Shape("Toilet simple " + id, look, PrimitiveType.Cylinder, foot + Vector3.up * (height * 0.5f), new Vector3(width, height * 0.5f, width), material, false);
                b.Shape("Toilet simple " + id + " water", look, PrimitiveType.Cylinder, foot + Vector3.up * height, new Vector3(width - 0.04f, 0.004f, width - 0.04f), water, false);
            }

            void Dipper(string id, Vector3 middle)
            {
                b.Shape("Toilet simple " + id, look, PrimitiveType.Cylinder, middle, new Vector3(0.12f, 0.03f, 0.12f), yellow, false);
                b.Shape("Toilet simple " + id + " handle", look, PrimitiveType.Cube, middle + new Vector3(0.1f, 0.015f, 0f), new Vector3(0.14f, 0.015f, 0.025f), yellow, false);
            }
        }

        /// <summary>
        /// What makes the toilet, the sink and the shower of Room_Bathroom_01 work: water, steam, a curtain, and a place for the owner
        /// at each of them. All of it is hidden until someone uses it, except the open curtain.
        /// </summary>
        private static void BuildFixtures(SceneBuilder b, Transform building, HotelDirector director)
        {
            Material water = Colour("Langit", 0.66f, 0.84f, 0.92f);
            Material white = Colour("Seprai", 0.97f, 0.96f, 0.93f);
            var fixtures = SceneBuilder.Need<BathroomFixtures>(ObjectOf(building));
            Transform place = b.Group("Bathroom fixtures", building);
            b.Connect(fixtures, "seat", b.Group("Bathroom seat", place, new Vector3(0.17f, 0.415f, 0.76f), 180f));

            Transform flush = b.Group("Bathroom flush", place, new Vector3(0.17f, 0.31f, 0.8f));
            b.Shape("Bathroom flush water", flush, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.27f, 0.005f, 0.27f), water, false);
            for (int i = 0; i < 3; i++)
            {
                b.Shape("Bathroom flush foam " + (i + 1), flush, PrimitiveType.Cube, Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0.07f, 0.008f, 0f),
                    new Vector3(0.1f, 0.006f, 0.025f), white, false, new Vector3(0f, i * 120f + 35f, 0f));
            }
            b.Connect(fixtures, "flushWater", flush);

            // Hangs just outside the frame of Room_Bathroom_01. Without a turn it is closed.
            Transform door = b.Group("Bathroom door", place, new Vector3(1.3f, 0.07f, 0.28f));
            Material leaf = Colour("Kayu Tua", 0.54f, 0.37f, 0.24f);
            Material gold = Colour("Emas Lembut", 0.73f, 0.54f, 0.23f);
            b.Box("Bathroom door leaf", door, new Vector3(-0.012f, 0f, -0.4f), new Vector3(0.045f, 1.86f, 0.8f), leaf, false);
            b.Box("Bathroom door handle", door, new Vector3(-0.012f, 0.83f, -0.72f), new Vector3(0.11f, 0.16f, 0.04f), gold, false);
            b.Connect(fixtures, "door", door);

            var tap = new Object[4];
            for (int i = 0; i < tap.Length; i++) tap[i] = Of(b.Shape("Bathroom tap drop " + (i + 1), place, PrimitiveType.Cube, new Vector3(0.86f, 0.95f, 1.07f), new Vector3(0.02f, 0.06f, 0.02f), water, false));
            b.Connect(fixtures, "tapDrops", tap);

            var shower = new Object[16];
            for (int i = 0; i < shower.Length; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 137.5f, 0f) * Vector3.forward * (0.15f * Mathf.Sqrt((i + 0.5f) / shower.Length));
                shower[i] = Of(b.Shape("Bathroom shower drop " + (i + 1), place, PrimitiveType.Cube, new Vector3(-0.7f, 1.72f, 0.85f) + way, new Vector3(0.014f, 0.14f, 0.014f), water, false));
            }
            b.Connect(fixtures, "showerDrops", shower);

            var steam = new Object[6];
            for (int i = 0; i < steam.Length; i++)
            {
                steam[i] = Of(b.Shape("Bathroom steam " + (i + 1), place, PrimitiveType.Sphere, new Vector3(-0.98f + i % 3 * 0.28f, 1.5f, 0.55f + i % 2 * 0.3f), Vector3.one * (0.09f + i % 3 * 0.02f), white, false));
            }
            b.Connect(fixtures, "steamPuffs", steam);

            b.Box("Bathroom curtain rail", place, new Vector3(-0.69f, 1.84f, 0.26f), new Vector3(0.92f, 0.025f, 0.025f), Colour("Emas Lembut", 0.73f, 0.54f, 0.23f), false);
            var folds = new Object[10];
            for (int i = 0; i < folds.Length; i++)
            {
                bool even = i % 2 == 0;
                folds[i] = Of(b.Box("Bathroom curtain fold " + (i + 1), place, new Vector3(-1.09f + i * 0.089f, 0.2f, even ? 0.25f : 0.275f), new Vector3(0.095f, 1.64f, 0.02f), even ? white : water, false));
            }
            b.Connect(fixtures, "folds", folds);

            var spots = new[] { new Vector3(0.1f, 0f, 0.5f), new Vector3(0.86f, 0f, 0.5f), new Vector3(-0.7f, 0f, 0.7f) };
            for (int i = 0; i < spots.Length; i++)
            {
                var spot = SceneBuilder.Need<BathroomSpot>(ObjectOf(b.Group("Bathroom spot " + (i + 1), place, spots[i])));
                b.Connect(spot, "director", director);
                b.Connect(spot, "fixtures", fixtures);
                b.SetNumber(spot, "number", i + 1);
                if (i == 2) b.Connect(spot, "standsAt", b.Group("Bathroom shower place", place, new Vector3(-0.7f, 0f, 0.95f)));
            }
        }

        /// <summary>What a room looks like between its steps: a foundation, then bare brick walls on top of it. Upstairs there are only the walls.</summary>
        private static Object[] BuildStages(SceneBuilder b, string name, Transform room, bool needsFoundation)
        {
            Material concrete = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Material brick = Colour("Brick", 0.66f, 0.33f, 0.24f);
            if (!needsFoundation) return new Object[] { ObjectOf(BareWalls(b, name, room, brick, 0f)) };
            Transform foundation = b.Group(name + " foundation", room);
            b.Box(name + " slab", foundation, Vector3.zero, new Vector3(3.9f, 0.05f, 3.9f), Colour("Floor", 0.74f, 0.72f, 0.67f));
            b.Box(name + " footing west", foundation, new Vector3(-1.9f, 0f, 0f), new Vector3(0.16f, 0.3f, 3.9f), concrete);
            b.Box(name + " footing east", foundation, new Vector3(1.9f, 0f, 0f), new Vector3(0.16f, 0.3f, 3.9f), concrete);
            b.Box(name + " footing back", foundation, new Vector3(0f, 0f, 1.9f), new Vector3(3.7f, 0.3f, 0.16f), concrete);
            b.Box(name + " brick pile", foundation, new Vector3(0.9f, 0.05f, 0.6f), new Vector3(0.9f, 0.4f, 0.5f), brick);
            return new Object[] { ObjectOf(foundation), ObjectOf(BareWalls(b, name, room, brick, 0.3f)) };
        }

        private static Transform BareWalls(SceneBuilder b, string name, Transform room, Material brick, float bottom)
        {
            float height = 2.5f - bottom;
            Transform walls = b.Group(name + " bare walls", room);
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(walls));
            b.Box(name + " bare wall west", walls, new Vector3(-1.9f, bottom, 0f), new Vector3(0.1f, height, 3.9f), brick);
            b.Box(name + " bare wall east", walls, new Vector3(1.9f, bottom, 0f), new Vector3(0.1f, height, 3.9f), brick);
            b.Box(name + " bare wall back", walls, new Vector3(0f, bottom, 1.9f), new Vector3(3.7f, height, 0.1f), brick);
            return walls;
        }

        /// <summary>
        /// A table with a glass case along the fence, between the bathroom and the gate, where neighbours can reach it from the street.
        /// Behind it the way to the door of the bathroom stays free.
        /// </summary>
        private static void BuildBreakfast(SceneBuilder b, Transform plot, HotelDirector director)
        {
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material food = Colour("Warung wall", 0.9f, 0.76f, 0.42f);
            Transform place = b.Group("Breakfast", plot, new Vector3(-3.3f, 0f, 4.6f));

            Transform site = b.Group("Breakfast site", place);
            b.Box("Breakfast site ground", site, Vector3.zero, new Vector3(2f, 0.04f, 1f), Colour("Path", 0.6f, 0.58f, 0.55f), false);

            Transform display = b.Group("Breakfast display", place);
            b.Box("Breakfast table", display, Vector3.zero, new Vector3(2f, 0.85f, 0.8f), wood);
            b.Box("Breakfast shelf", display, new Vector3(0f, 1.2f, 0.1f), new Vector3(1.8f, 0.04f, 0.5f), Colour("Metal", 0.55f, 0.57f, 0.6f), false);
            b.Box("Breakfast shelf west leg", display, new Vector3(-0.88f, 0.85f, 0.1f), new Vector3(0.05f, 0.35f, 0.5f), wood, false);
            b.Box("Breakfast shelf east leg", display, new Vector3(0.88f, 0.85f, 0.1f), new Vector3(0.05f, 0.35f, 0.5f), wood, false);
            if (RoomModel("Furniture_Etalase_01") != null)
            {
                PlaceRoomModel(b, "Furniture_Etalase_01", "Breakfast display model", display, Vector3.zero);
                HideShapes(b, "Breakfast table", "Breakfast shelf", "Breakfast shelf west leg", "Breakfast shelf east leg"); // The table stays solid.
            }
            const int dishes = 8;
            for (int i = 0; i < dishes; i++)
            {
                // Four on the table and four on the shelf.
                bool upper = i >= 4;
                var position = new Vector3(-0.66f + i % 4 * 0.44f, upper ? 1.3f : 0.93f, upper ? 0.1f : -0.18f);
                string dish = $"Prop_Breakfast_{i + 1:00}";
                if (RoomModel(dish) != null)
                {
                    position = new Vector3(-0.69f + i % 4 * 0.46f, upper ? 1.285f : 0.925f, upper ? 0.12f : -0.17f);
                    Portion(b, dish, "Breakfast portion " + (i + 1), display, position);
                    DishName(b, "Breakfast name " + (i + 1), "breakfast.dish." + (i + 1), display, new Vector3(position.x, upper ? 1.135f : 0.775f, upper ? -0.095f : -0.425f),
                        Colour("Seprai", 0.97f, 0.96f, 0.93f), DarkInk);
                    continue;
                }
                b.Shape("Breakfast portion " + (i + 1), display, PrimitiveType.Sphere, position, new Vector3(0.3f, 0.2f, 0.26f), food, false);
            }

            // Behind its east half, so its button doesn't get in the way of the one at the bathroom.
            var spot = SceneBuilder.Need<BreakfastSpot>(ObjectOf(b.Group("Breakfast spot", place, new Vector3(0.8f, 0f, 0.95f))));
            b.Connect(spot, "director", director);
            b.Connect(spot, "display", ObjectOf(display));
            b.Connect(spot, "site", ObjectOf(site));
            SmallWords(b, display, "Breakfast name ", dishes);
            BuildBigBreakfast(b, place, spot, director);
        }

        /// <summary>The words on the name cards disappear while they are too far away to read.</summary>
        private static void SmallWords(SceneBuilder b, Transform display, string id, int count)
        {
            Object[] words = Enumerable.Range(1, count).Select(number => b.Find(id + number + " text")).Where(item => item != null)
                .Select(item => (Object)item.GetComponent<Canvas>()).ToArray();
            if (words.Length > 0) b.Connect(SceneBuilder.Need<SmallPrint>(ObjectOf(display)), "words", words);
        }

        /// <summary>The longer display that replaces the first one with the third star. Without its models the first one stays.</summary>
        private static void BuildBigBreakfast(SceneBuilder b, Transform place, BreakfastSpot spot, HotelDirector director)
        {
            const int dishes = 12;
            string Dish(int number) => $"Prop_Breakfast_Hotel_{number:00}";
            if (RoomModel("Furniture_Etalase_02") == null || Enumerable.Range(1, dishes).Any(number => RoomModel(Dish(number)) == null)) return;

            Material card = Colour("Arang", 0.23f, 0.24f, 0.25f);
            // Made for 3.3 metres. Between the bathroom and the gate is place for 2.75, so all of it is a little smaller. It stands on a
            // step, or the fence would cover the names of the dishes.
            const float scale = 0.83f, step = 0.08f;
            Transform display = Of(b.Ensure("Breakfast big display", place, () => new GameObject(), item =>
            {
                SceneBuilder.Place(item, new Vector3(0.4f, step, 0.05f));
                item.transform.localScale = Vector3.one * scale;
            }));
            b.Box("Breakfast big step", display, new Vector3(0f, -step / scale, 0f), new Vector3(3.2f, step / scale, 0.7f), Colour("Concrete", 0.68f, 0.67f, 0.64f), false);
            b.Box("Breakfast big table", display, Vector3.zero, new Vector3(3.3f, 0.92f, 0.8f), Colour("Wood", 0.5f, 0.33f, 0.2f));
            PlaceRoomModel(b, "Furniture_Etalase_02", "Breakfast big display model", display, Vector3.zero);
            HideShapes(b, "Breakfast big table"); // It stays solid.
            Transform face = b.Group("Breakfast big face", display, new Vector3(0f, 1.84f, 0.27f));
            ScreenGenerator.SignText(b, "Breakfast big text", face, new Vector2(3f, 0.3f), Words("sign.breakfast_big"), 0.24f, new Color(0.96f, 0.78f, 0.38f));

            // Six on the counter and six on the shelf, at the PLACES of breakfast_hotel.py.
            for (int i = 0; i < dishes; i++)
            {
                bool upper = i >= 6;
                float x = -1.445f + i % 6 * 0.47f;
                Portion(b, Dish(i + 1), "Breakfast big portion " + (i + 1), display, new Vector3(x, upper ? 1.28f : 0.927f, upper ? 0.13f : -0.17f));
                DishName(b, "Breakfast big name " + (i + 1), "breakfast.big." + (i + 1), display, new Vector3(x, upper ? 1.135f : 0.775f, upper ? -0.095f : -0.425f), card, Color.white);
            }
            DishName(b, "Breakfast big name 13", "breakfast.big.13", display, new Vector3(1.38f, 0.775f, -0.425f), card, Color.white);

            SmallWords(b, display, "Breakfast big name ", dishes + 1);

            b.Connect(spot, "bigDisplay", ObjectOf(display));
            b.Connect(spot, "walkableArea", SceneBuilder.Need<RuntimeNavMesh>(director != null ? director.gameObject : null));
        }

        /// <summary>A card with the name of a dish, on the front edge of the counter or the shelf.</summary>
        private static void DishName(SceneBuilder b, string id, string words, Transform display, Vector3 bottomCentre, Material card, Color ink)
        {
            const float scale = 0.2f; // The letters are made large and then shrunk, or they would be blurred.
            var size = new Vector2(0.33f, 0.15f);
            b.Box(id + " card", display, bottomCentre, new Vector3(size.x, size.y, 0.015f), card, false);
            Vector3 front = bottomCentre + new Vector3(0f, size.y * 0.5f, -0.012f);
            GameObject face = b.Ensure(id + " face", display, () => new GameObject(), item =>
            {
                SceneBuilder.Place(item, front);
                item.transform.localScale = Vector3.one * scale;
            });
            if (face != null) ScreenGenerator.SignText(b, id + " text", face.transform, size / scale, Words(words), 0.062f / scale, ink);
        }

        /// <summary>One of the breakfast dishes. Older scenes have a simple shape with this name, which turns into the model.</summary>
        private static GameObject Portion(SceneBuilder b, string file, string id, Transform parent, Vector3 position)
        {
            GameObject model = RoomModel(file);
            Mesh mesh = model.GetComponentInChildren<MeshFilter>().sharedMesh;
            Material[] materials = model.GetComponentInChildren<MeshRenderer>().sharedMaterials.Select(ModelColour).ToArray();
            return b.Ensure(id, parent, () => new GameObject(id, typeof(MeshFilter), typeof(MeshRenderer)), item =>
            {
                SceneBuilder.Place(item, position);
                item.transform.localScale = Vector3.one;
                item.GetComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = item.GetComponent<MeshRenderer>();
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // It would only fall on the shelf inside the display.
            });
        }

        /// <summary>
        /// The second floor above Kamar 1 and Kamar 2, step by step: columns and beams, then the stairs, the floor and its gallery.
        /// Returns the part that holds the rooms upstairs.
        /// </summary>
        private static Transform BuildUpstairs(SceneBuilder b, HotelDirector director, out HideWhenBlocking beamsHide)
        {
            const float top = Floors.Height;
            const float under = 2.65f; // The top of the roofs below.
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material concrete = Colour("Concrete", 0.68f, 0.67f, 0.64f);
            Material tiles = Colour("Floor", 0.74f, 0.72f, 0.67f);
            Material metal = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Transform place = b.Group("Upstairs");

            // Where the stairs will stand.
            Transform site = b.Group("Stairs site", place);
            b.Box("Stairs site ground", site, new Vector3(2.3f, 0f, 7.9f), new Vector3(1.4f, 0.04f, 3.6f), Colour("Path", 0.6f, 0.58f, 0.55f), false);
            Transform sign = b.Group("Stairs sign", site, new Vector3(2.3f, 0f, 6.6f));
            b.Box("Stairs sign post", sign, Vector3.zero, new Vector3(0.1f, 0.9f, 0.1f), wood, false);
            b.Box("Stairs sign board", sign, new Vector3(0f, 0.8f, 0f), new Vector3(1.3f, 0.75f, 0.07f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            Transform face = b.Group("Stairs sign face", sign, new Vector3(0f, 1.17f, -0.05f));
            ScreenGenerator.SignText(b, "Stairs sign text", face, new Vector2(1.2f, 0.7f), Words("sign.upstairs"), 0.26f, DarkInk);

            Transform scaffolding = b.Group("Stairs scaffolding", place);
            for (int i = 0; i < 4; i++)
            {
                b.Box("Stairs pole " + (i + 1), scaffolding, new Vector3(i % 2 == 0 ? 1.65f : 2.95f, 0f, i < 2 ? 6.2f : 9.7f), new Vector3(0.1f, 3.6f, 0.1f), wood, false);
            }
            b.Box("Stairs plank low", scaffolding, new Vector3(2.3f, 1.4f, 7.95f), new Vector3(0.5f, 0.08f, 3.7f), wood, false);
            b.Box("Stairs plank high", scaffolding, new Vector3(2.3f, 2.7f, 9.5f), new Vector3(1.5f, 0.08f, 0.5f), wood, false);
            for (int i = 0; i < 10; i++)
            {
                float size = 0.3f + i % 3 * 0.1f;
                GameObject puff = b.Shape("Stairs dust " + (i + 1), scaffolding, PrimitiveType.Sphere, new Vector3(-5.2f + i * 0.85f, 2.6f + i * 7 % 5 * 0.2f, 9.8f + i % 2 * 0.6f), new Vector3(size * 1.3f, size, size), Colour("Dust", 0.85f, 0.79f, 0.68f), false);
                SceneBuilder.Need<Pulse>(puff);
            }
            // Keeps everyone out while the workers are busy, so nobody stands where the stairs will be.
            Solid(b, "Stairs closed", scaffolding, new Vector3(2.3f, 1f, 7.9f), new Vector3(1.4f, 2f, 3.6f));

            Transform columns = b.Group("Upstairs columns", place);
            var spots = new[] { new Vector2(-5.9f, 9.35f), new Vector2(1.45f, 9.35f), new Vector2(-6f, 15f), new Vector2(-2f, 15f), new Vector2(2f, 15f) };
            for (int i = 0; i < spots.Length; i++)
            {
                b.Box("Upstairs column " + (i + 1), columns, new Vector3(spots[i].x, 0f, spots[i].y), new Vector3(0.2f, under, 0.2f), concrete);
            }

            Transform beams = b.Group("Upstairs beams", place, new Vector3(-2f, under, 0f));
            beamsHide = SceneBuilder.Need<HideWhenBlocking>(ObjectOf(beams));
            b.Box("Upstairs beam gallery", beams, new Vector3(-0.2f, -0.2f, 9.35f), new Vector3(7.6f, 0.2f, 0.2f), concrete, false);
            b.Box("Upstairs beam front", beams, new Vector3(0f, 0f, 10.55f), new Vector3(8f, 0.2f, 0.2f), concrete, false);
            b.Box("Upstairs beam back", beams, new Vector3(0f, 0f, 14.9f), new Vector3(8f, 0.2f, 0.2f), concrete, false);
            for (int i = 0; i < 3; i++)
            {
                b.Box("Upstairs beam " + (i + 1), beams, new Vector3(-3.9f + i * 3.9f, 0f, 12.7f), new Vector3(0.2f, 0.2f, 4.2f), concrete, false);
                // Steel bars that stick out, as on every house that will get another floor.
                b.Box($"Upstairs bar {i + 1} front", beams, new Vector3(-3.9f + i * 3.9f, 0.2f, 10.55f), new Vector3(0.05f, 0.7f, 0.05f), metal, false);
                b.Box($"Upstairs bar {i + 1} back", beams, new Vector3(-3.9f + i * 3.9f, 0.2f, 14.9f), new Vector3(0.05f, 0.7f, 0.05f), metal, false);
            }

            Transform stairs = b.Group("Stairs", place);
            BuildStairs(b, stairs, concrete, wood);

            // Three parts, because the stairs end in a corner of the gallery.
            Transform floor = b.Group("Upper floor", place, new Vector3(0f, top, 0f));
            b.Box("Upper floor slab", floor, new Vector3(-2f, under - top, 12.375f), new Vector3(8f, top - under, 5.35f), tiles);
            b.Box("Upper floor gallery", floor, new Vector3(-2.225f, under - top, 9.45f), new Vector3(7.55f, top - under, 0.5f), tiles);
            b.Box("Upper floor landing", floor, new Vector3(2.525f, under - top, 10.375f), new Vector3(1.05f, top - under, 1.35f), tiles);
            Rail(b, floor, "Rail front", new Vector3(-6f, 0f, 9.24f), new Vector3(1.6f, 0f, 9.24f), wood);
            Rail(b, floor, "Rail west", new Vector3(-5.96f, 0f, 9.24f), new Vector3(-5.96f, 0f, 11.05f), wood);
            // A short rail stood between the stairs and the gallery, just where people turn left.
            foreach (string part in new[] { "bar", "low bar", "post 1", "post 2", "wall" }) b.Retire("Rail stairs " + part);
            Rail(b, floor, "Rail east", new Vector3(3f, 0f, 9.7f), new Vector3(3f, 0f, 11f), wood);
            Rail(b, floor, "Rail back", new Vector3(2f, 0f, 11f), new Vector3(3f, 0f, 11f), wood);

            LongFloor(b, place, floor, concrete, tiles, wood, out Transform longFloor, out Transform longSite, out Transform longScaffolding);

            var view = SceneBuilder.Need<UpstairsView>(ObjectOf(place));
            b.Connect(view, "longFloor", ObjectOf(longFloor));
            b.Connect(view, "longSite", ObjectOf(longSite));
            b.Connect(view, "longScaffolding", ObjectOf(longScaffolding));
            b.Connect(view, "closedEnd", new[] { "bar", "low bar", "post 1", "post 2", "wall" }.Select(part => b.Find("Rail west " + part)).Where(part => part != null).ToArray<Object>());
            b.Connect(view, "director", director);
            b.Connect(view, "site", ObjectOf(site));
            b.Connect(view, "scaffolding", ObjectOf(scaffolding));
            b.Connect(view, "columns", ObjectOf(columns));
            b.Connect(view, "beams", ObjectOf(beams));
            b.Connect(view, "stairs", ObjectOf(stairs));
            b.Connect(view, "floor", ObjectOf(floor));
            b.Connect(SceneBuilder.Need<UpstairsSpot>(ObjectOf(b.Group("Stairs spot", place, new Vector3(2.3f, 0f, 5.6f)))), "director", director);
            var longSpot = SceneBuilder.Need<UpstairsSpot>(ObjectOf(b.Group("Long floor spot", floor, new Vector3(-5.4f, 0f, 10.4f))));
            b.Connect(longSpot, "director", director);
            b.SetNumber(longSpot, "part", 1);
            return floor;
        }

        /// <summary>The floor above Kamar 3 and Kamar 4, for Kamar 7 and Kamar 8. Everything on it hides together with the rest of the upper floor.</summary>
        private static void LongFloor(SceneBuilder b, Transform place, Transform upperFloor, Material concrete, Material tiles, Material wood,
            out Transform floor, out Transform site, out Transform scaffolding)
        {
            const float top = Floors.Height;
            const float under = 2.65f;
            floor = b.Group("Long floor", upperFloor);
            b.Box("Long floor slab", floor, new Vector3(-10f, under - top, 12.125f), new Vector3(8f, top - under, 5.85f), tiles);
            Rail(b, floor, "Rail long front", new Vector3(-14f, 0f, 9.24f), new Vector3(-6.05f, 0f, 9.24f), wood);
            Rail(b, floor, "Rail long west", new Vector3(-13.96f, 0f, 9.24f), new Vector3(-13.96f, 0f, 11.05f), wood);
            var spots = new[] { new Vector2(-10f, 9.35f), new Vector2(-13.85f, 9.35f), new Vector2(-10f, 15f), new Vector2(-14f, 15f) };
            for (int i = 0; i < spots.Length; i++)
            {
                b.Box("Long floor column " + (i + 1), floor, new Vector3(spots[i].x, -top, spots[i].y), new Vector3(0.2f, under, 0.2f), concrete);
            }

            site = b.Group("Long floor site", upperFloor, new Vector3(-5.9f, 0f, 10.7f));
            b.Box("Long floor sign board", site, new Vector3(0.05f, 0.95f, 0f), new Vector3(1.2f, 0.7f, 0.07f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            b.Box("Long floor sign post", site, new Vector3(0.05f, 0f, 0.02f), new Vector3(0.1f, 1f, 0.1f), wood, false);
            Transform face = b.Group("Long floor sign face", site, new Vector3(0.05f, 1.3f, -0.05f));
            ScreenGenerator.SignText(b, "Long floor sign text", face, new Vector2(1.1f, 0.65f), Words("sign.long_floor"), 0.22f, DarkInk);

            scaffolding = b.Group("Long floor scaffolding", place);
            for (int i = 0; i < 6; i++)
            {
                b.Box("Long floor pole " + (i + 1), scaffolding, new Vector3(-13.9f + i % 3 * 3.9f, 0f, i < 3 ? 9.3f : 14.9f), new Vector3(0.1f, 3.6f, 0.1f), wood, false);
            }
            b.Box("Long floor plank", scaffolding, new Vector3(-10f, 2.7f, 9.5f), new Vector3(8f, 0.08f, 0.5f), wood, false);
            for (int i = 0; i < 10; i++)
            {
                float size = 0.3f + i % 3 * 0.1f;
                GameObject puff = b.Shape("Long floor dust " + (i + 1), scaffolding, PrimitiveType.Sphere, new Vector3(-13.8f + i * 0.85f, 2.9f + i * 7 % 5 * 0.2f, 9.8f + i % 2 * 0.6f), new Vector3(size * 1.3f, size, size), Colour("Dust", 0.85f, 0.79f, 0.68f), false);
                SceneBuilder.Need<Pulse>(puff);
            }
        }

        /// <summary>
        /// The stairs rise north, from z 6.1 to the gallery at z 9.7. People walk on an invisible slope through the middle of the steps,
        /// which is smoother than real steps.
        /// </summary>
        private static void BuildStairs(SceneBuilder b, Transform stairs, Material concrete, Material wood)
        {
            const int steps = 10;
            const float x = 2.3f;
            const float width = 1.4f;
            const float start = 6.1f;
            const float length = 3.6f;
            const float rise = Floors.Height;
            StayInSight(stairs); // Someone behind them shows between the open steps.
            for (int i = 0; i < steps; i++)
            {
                b.Box("Stairs step " + (i + 1), stairs, new Vector3(x, (i + 1) * rise / steps - 0.1f, start + (i + 0.5f) * length / steps), new Vector3(width - 0.1f, 0.1f, length / steps), concrete, false);
            }

            float slope = Mathf.Atan2(rise, length) * Mathf.Rad2Deg;
            float way = Mathf.Sqrt(rise * rise + length * length);
            var turn = new Vector3(-slope, 0f, 0f);
            Vector3 up = Quaternion.Euler(turn) * Vector3.up;
            Vector3 along = Quaternion.Euler(turn) * Vector3.forward;
            const float wallHeight = 0.9f;
            const float openEnd = 0.46f; // The gallery begins at z 9.24.
            float lean = wallHeight * rise / length;
            var middle = new Vector3(x, rise * 0.5f, start + length * 0.5f);
            Solid(b, "Stairs slope", stairs, middle - up * 0.1f, new Vector3(width, 0.2f, way), turn);
            for (int side = -1; side <= 1; side += 2)
            {
                string id = side < 0 ? "Stairs west" : "Stairs east";
                Vector3 edge = middle + Vector3.right * (side * (width * 0.5f - 0.03f));
                // The wall leans forward with the slope. It starts higher up, so it never stands in front of the first step, where it would stop someone who walks past.
                // In the west both the wall and the handrail end where the gallery begins, so people can turn left there.
                float cut = side < 0 ? openEnd * way / length : 0f;
                Solid(b, id + " wall", stairs, edge + up * wallHeight * 0.5f + along * (lean - cut) * 0.5f, new Vector3(0.06f, wallHeight, way - lean - cut), turn);
                b.Shape(id + " beam", stairs, PrimitiveType.Cube, edge - up * 0.12f, new Vector3(0.08f, 0.24f, way), wood, false, turn);
                b.Shape(id + " handrail", stairs, PrimitiveType.Cube, edge + Vector3.up * 0.9f - along * cut * 0.5f, new Vector3(0.07f, 0.07f, way - cut), wood, false, turn);
                for (int i = 0; i < 4; i++)
                {
                    float part = (i + 0.4f) / 4f;
                    b.Box($"{id} post {i + 1}", stairs, new Vector3(edge.x, part * rise, start + part * length), new Vector3(0.05f, 0.9f, 0.05f), wood, false);
                }
            }
        }

        /// <summary>Takes away the hiding that an earlier version gave to this part.</summary>
        private static void StayInSight(Transform part)
        {
            if (part != null && part.TryGetComponent(out HideWhenBlocking hides)) Undo.DestroyObjectImmediate(hides);
        }

        /// <summary>One at the foot of the stairs and one at the top. Each walks the owner to the other end.</summary>
        private static void BuildStairsSpots(SceneBuilder b, HotelDirector director, Transform owner)
        {
            Transform stairs = b.Find("Stairs")?.transform;
            Transform foot = b.Group("Stairs up", stairs, new Vector3(2.3f, 0f, 5.6f));
            Transform top = b.Group("Stairs down", stairs, new Vector3(1.8f, Floors.Height, 10.35f));
            Transform corner = b.Group("Point stairs corner", stairs, new Vector3(2.3f, Floors.Height, 10.3f));
            var walker = owner != null ? owner.GetComponent<OwnerController>() : null;
            var up = SceneBuilder.Need<StairsSpot>(ObjectOf(foot));
            b.Connect(up, "director", director);
            b.Connect(up, "owner", walker);
            b.Connect(up, "way", foot, corner, top);
            var down = SceneBuilder.Need<StairsSpot>(ObjectOf(top));
            b.Connect(down, "director", director);
            b.Connect(down, "owner", walker);
            b.Connect(down, "way", top, corner, foot);
        }

        /// <summary>An open handrail along one side, with an invisible wall in it. The camera sees the people behind it.</summary>
        private static void Rail(SceneBuilder b, Transform parent, string id, Vector3 from, Vector3 to, Material material)
        {
            const float height = 0.9f;
            Vector3 way = to - from;
            Vector3 middle = (from + to) * 0.5f;
            Vector3 size = new Vector3(Mathf.Max(0.06f, way.x), 0.06f, Mathf.Max(0.06f, way.z));
            b.Box(id + " bar", parent, middle + Vector3.up * height, size, material, false);
            b.Box(id + " low bar", parent, middle + Vector3.up * height * 0.5f, size, material, false);
            int posts = Mathf.Max(1, Mathf.RoundToInt(way.magnitude / 1.3f));
            for (int i = 0; i <= posts; i++)
            {
                b.Box($"{id} post {i + 1}", parent, from + way * i / posts, new Vector3(0.06f, height, 0.06f), material, false);
            }
            Solid(b, id + " wall", parent, middle + Vector3.up * 0.5f, new Vector3(size.x, 1f, size.z));
        }

        /// <summary>From wall to wall, and from the floor to the roof. What is in here is in the shade anyway.</summary>
        private static readonly Vector3 InsideOfRoom = new Vector3(3.8f, 2.5f, 3.8f);

        /// <summary>One room of 4 by 4 metres with its door facing the street. Returns the part that hides to show the inside.</summary>
        private static HideWhenBlocking BuildRoom(SceneBuilder b, HotelDirector director, int number, float x, Transform upstairs = null)
        {
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material wall = Colour("Wall", 0.92f, 0.86f, 0.71f);
            Material sheet = Colour("Sheet", 0.93f, 0.92f, 0.88f);
            Material roof = Colour("Roof", 0.71f, 0.34f, 0.23f);
            string name = "Kamar " + number;
            Transform room = b.Group(name, upstairs, new Vector3(x, 0f, 13f));

            // A marked piece of ground, shown while the room is for sale.
            Transform site = b.Group(name + " site", room);
            b.Box(name + " site ground", site, Vector3.zero, new Vector3(3.8f, 0.04f, 3.8f), Colour("Path", 0.6f, 0.58f, 0.55f), false);
            for (int i = 0; i < 4; i++)
            {
                b.Box($"{name} peg {i + 1}", site, new Vector3(i % 2 == 0 ? -1.9f : 1.9f, 0f, i < 2 ? -1.9f : 1.9f), new Vector3(0.1f, 0.5f, 0.1f), wood, false);
            }

            Transform scaffolding = b.Group(name + " scaffolding", room);
            for (int i = 0; i < 4; i++)
            {
                b.Box($"{name} pole {i + 1}", scaffolding, new Vector3(i % 2 == 0 ? -1.8f : 1.8f, 0f, i < 2 ? -1.8f : 1.8f), new Vector3(0.1f, 2.8f, 0.1f), wood);
            }
            // Many small, pale puffs along the front look like dust. A few big ones look like balls.
            for (int i = 0; i < 10; i++)
            {
                float size = 0.3f + i % 3 * 0.1f;
                GameObject puff = b.Shape($"{name} dust {i + 1}", scaffolding, PrimitiveType.Sphere, new Vector3(-1.8f + i * 0.4f, 0.2f + i * 7 % 5 * 0.25f, -1.6f + i % 2 * 0.7f), new Vector3(size * 1.3f, size, size), Colour("Dust", 0.85f, 0.79f, 0.68f), false);
                SceneBuilder.Need<Pulse>(puff);
            }
            b.Box(name + " plank front", scaffolding, new Vector3(0f, 1.3f, -1.8f), new Vector3(3.8f, 0.08f, 0.4f), wood);
            b.Box(name + " plank back", scaffolding, new Vector3(0f, 2.1f, 1.8f), new Vector3(3.8f, 0.08f, 0.4f), wood);

            // Slightly narrower than 4 metres, so the walls of two rooms don't overlap and flicker.
            Transform finished = b.Group(name + " finished", room);
            b.Indoors(finished, room, InsideOfRoom);
            b.Box(name + " floor", finished, Vector3.zero, new Vector3(3.9f, 0.05f, 3.9f), Colour("Floor", 0.74f, 0.72f, 0.67f));
            Transform walls = b.Group(name + " walls", finished);
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(walls));
            b.Box(name + " wall west", walls, new Vector3(-1.9f, 0f, 0f), new Vector3(0.1f, 2.5f, 3.9f), wall);
            b.Box(name + " wall east", walls, new Vector3(1.9f, 0f, 0f), new Vector3(0.1f, 2.5f, 3.9f), wall);
            b.Box(name + " wall back", walls, new Vector3(0f, 0f, 1.9f), new Vector3(3.7f, 2.5f, 0.1f), wall);

            Transform front = b.Group(name + " roof and front", finished);
            var frontHides = SceneBuilder.Need<HideWhenBlocking>(ObjectOf(front));
            b.Box(name + " front west", front, new Vector3(-1.175f, 0f, -1.9f), new Vector3(1.35f, 2.5f, 0.1f), wall);
            b.Box(name + " front east", front, new Vector3(1.175f, 0f, -1.9f), new Vector3(1.35f, 2.5f, 0.1f), wall);
            b.Box(name + " above door", front, new Vector3(0f, 2.1f, -1.9f), new Vector3(1f, 0.4f, 0.1f), wall);
            GameObject door = b.Box(name + " door", front, new Vector3(0f, 0f, -1.9f), new Vector3(1f, 2.1f, 0.06f), wood);
            GameObject flatRoof = b.Box(name + " roof", front, new Vector3(0f, 2.5f, -0.3f), new Vector3(3.96f, 0.15f, 4.6f), roof);

            // Fills the slit between the front walls of Kamar 3 and Kamar 1.
            if (number == 3 || number == 4 || number >= 7) b.Box(name + " corner post", front, new Vector3(2f, 0f, -1.9f), new Vector3(0.1f, 2.5f, 0.08f), wall);

            GameObject bed = b.Box(name + " bed", finished, new Vector3(-0.9f, 0.05f, 0.7f), new Vector3(1.5f, 0.35f, 2.1f), wood);
            GameObject oldMattress = b.Box(name + " old mattress", finished, new Vector3(-0.9f, 0.4f, 0.7f), new Vector3(1.4f, 0.12f, 2f), sheet, false);
            GameObject pillow = b.Box(name + " pillow", finished, new Vector3(-0.9f, 0.52f, 1.45f), new Vector3(0.8f, 0.12f, 0.4f), sheet, false);
            GameObject newMattress = b.Box(name + " new mattress", finished, new Vector3(-0.9f, 0.4f, 0.7f), new Vector3(1.48f, 0.3f, 2.08f), Colour("Accent", 0.15f, 0.55f, 0.65f), false);

            Transform mess = b.Group(name + " mess", finished);
            Material rubbish = Colour("Rubbish", 0.4f, 0.36f, 0.25f);
            b.Shape(name + " messy blanket", mess, PrimitiveType.Cube, new Vector3(-0.5f, 0.68f, 0.3f), new Vector3(1.2f, 0.12f, 1.1f), rubbish, false, new Vector3(4f, 25f, 6f));
            b.Shape(name + " rubbish 1", mess, PrimitiveType.Cube, new Vector3(0.7f, 0.15f, -0.6f), new Vector3(0.3f, 0.2f, 0.25f), rubbish, false, new Vector3(0f, 20f, 0f));
            b.Shape(name + " rubbish 2", mess, PrimitiveType.Sphere, new Vector3(1.2f, 0.15f, 0.1f), new Vector3(0.25f, 0.22f, 0.25f), sheet, false);
            b.Shape(name + " rubbish 3", mess, PrimitiveType.Sphere, new Vector3(0.2f, 0.14f, -1.1f), new Vector3(0.22f, 0.2f, 0.22f), sheet, false);

            Transform sleeper = b.Group(name + " sleeping guest", finished);
            b.Shape(name + " sleeper body", sleeper, PrimitiveType.Capsule, new Vector3(-0.9f, 0.78f, 0.45f), new Vector3(0.6f, 0.7f, 0.35f), sheet, false, new Vector3(90f, 0f, 0f));
            b.Shape(name + " sleeper head", sleeper, PrimitiveType.Sphere, new Vector3(-0.9f, 0.86f, 1.4f), new Vector3(0.38f, 0.34f, 0.4f), Colour("Skin", 0.72f, 0.52f, 0.38f), false);
            GameObject fan = Fan(b, finished, name + " fan", new Vector3(1.2f, 0.05f, 1.3f));
            GameObject acInside = AcInside(b, finished, name + " AC", new Vector3(0.9f, 1.75f, 1.72f));
            GameObject acOutside = AcOutside(b, front, name + " AC machine", new Vector3(1.3f, 1.55f, -2.1f));

            var stages = number == 1 ? new Object[0] : BuildStages(b, name, room, upstairs == null);
            var view = SceneBuilder.Need<RoomView>(ObjectOf(room));
            b.Connect(view, "director", director);
            b.SetNumber(view, "roomNumber", number);
            b.Connect(view, "site", ObjectOf(site));
            b.Connect(view, "scaffolding", ObjectOf(scaffolding));
            b.Connect(view, "finished", ObjectOf(finished));
            if (stages.Length > 0) b.Connect(view, "stages", stages);
            b.Connect(view, "oldMattress", oldMattress);
            b.Connect(view, "newMattress", newMattress);
            b.Connect(view, "betterBeds", SpringBed(b, finished, name), PremiumBed(b, finished, name));
            b.Connect(view, "fan", fan);
            b.Connect(view, "ac", new Object[] { acInside, acOutside });
            b.Connect(view, "bathroom", Bathroom(b, finished, name), WaterTank(b, front, name));
            b.Connect(view, "mess", ObjectOf(mess));
            b.Connect(view, "sleeper", ObjectOf(sleeper));
            b.Connect(view, "furniture", Furniture(b, finished, name));
            Object[] models = RoomModels(b, finished, name);
            if (models.Length > 0)
            {
                b.Connect(view, "simpleShapes", bed, oldMattress, newMattress, fan, ObjectOf(mess));
                b.Connect(view, "models", models);
            }
            bool hasShell = RoomShell(b, finished, walls, front, name, view);
            var replaced = new List<Object>();
            if (models.Length > 0) replaced.Add(pillow);
            if (hasShell) replaced.AddRange(new[] { door, flatRoof });
            if (replaced.Count > 0) b.Connect(view, "replaced", replaced.ToArray());
            if (models.Length > 0 && hasShell) ModernRoom(b, finished, walls, name, view);
            if (number == 1) CosyDoorway(b, director, finished, front, name);
            BuildRoomGuest(b, name, room, sleeper, view);
            var marker = ScreenGenerator.DoorSign<RoomMarker>(b, director, room, name + " marker", new Vector3(0f, 3.4f, -2.2f));
            b.SetNumber(marker, "roomNumber", number);

            var spot = SceneBuilder.Need<RoomSpot>(ObjectOf(b.Group(name + " spot", room, new Vector3(0f, 0f, -3.5f))));
            b.Connect(spot, "director", director);
            b.SetNumber(spot, "roomNumber", number);
            return frontHides;
        }

        /// <summary>The guest inside while awake, and the places in the room where they go: the bed, the back wall and the door.</summary>
        private static void BuildRoomGuest(SceneBuilder b, string name, Transform room, Transform sleeper, RoomView view)
        {
            bool hasPoses = CharacterFile(SittingFile) != null && CharacterFile(SleepingFile) != null;
            Vector3 bedEdge = hasPoses ? new Vector3(-0.33f, 0.52f, 0.2f) : new Vector3(-0.1f, -0.25f, 0.2f);
            Material firstShirt = Colour("Guest shirt 1", 0.85f, 0.45f, 0.3f);
            Transform awake = b.Group(name + " awake guest", room, bedEdge, 90f);
            b.Indoors(awake, room, InsideOfRoom); // Only shown in a finished room, and never walks outside it.
            Person(b, awake, name + " guest", firstShirt, null, CharacterFile(RoomFile) != null ? RoomFile : GuestFile);
            GameObject newspaper = b.Shape(name + " newspaper", awake, PrimitiveType.Cube, hasPoses ? new Vector3(0f, 0.4f, 0.4f) : new Vector3(0f, 1.05f, 0.42f), new Vector3(0.5f, 0.36f, 0.02f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false, new Vector3(hasPoses ? -10f : -20f, 0f, 0f));

            Transform places = b.Group(name + " guest places", room);
            // The simple shape can't bend. On the edge of the bed its legs disappear below the floor, which looks like sitting.
            Transform bed = b.Group(name + " place bed", places, bedEdge, 90f);
            Transform back = b.Group(name + " place back", places, new Vector3(0.65f, 0.05f, 0.6f), 200f);
            Transform door = b.Group(name + " place door", places, new Vector3(0.95f, 0.05f, -1.2f), 180f);

            var guest = SceneBuilder.Need<RoomGuest>(ObjectOf(room));
            GameObject body = b.Find(name + " guest body");
            b.Connect(guest, "sleeper", ObjectOf(sleeper));
            b.Connect(guest, "awake", awake);
            b.Connect(guest, "shirt", body != null ? body.GetComponent<Renderer>() : null);
            b.Connect(guest, "places", bed, back, door);
            b.Connect(guest, "newspaper", newspaper);

            if (!hasPoses) return;
            GameObject sitting = GuestModel(b, awake, name + " guest", firstShirt, SittingFile, name + " guest sitting model");
            GameObject sleeping = GuestModel(b, sleeper, name + " guest", firstShirt, SleepingFile, name + " sleeper model");
            GameObject standing = b.Find(name + " guest model");
            if (sitting == null || sleeping == null || standing == null) return;
            HideShapes(b, name + " sleeper body", name + " sleeper head");
            b.Connect(guest, "bedside", b.Group(name + " place bedside", places, new Vector3(0.15f, 0.05f, 0.2f), 90f));
            b.Connect(guest, "standingModel", standing);
            b.Connect(guest, "sittingModel", sitting);
            b.Connect(view, "sleepingModel", sleeping.transform);
            b.Connect(view, "bedEdge", bed);
        }

        /// <summary>
        /// Jiliani's lantern, plant pot and door mat. The lantern hides together with the front of the room, and only its glass
        /// lights up in the evening. Kept clear of the curtain window, the AC machine and the way to the door.
        /// </summary>
        private static void CosyDoorway(SceneBuilder b, HotelDirector director, Transform finished, Transform front, string room)
        {
            string[] files = { "Prop_PorchLantern_01", "Prop_TerracePot_01", "Prop_DoorMat_01" };
            if (files.Any(file => RoomModel(file) == null)) return;

            GameObject lantern = PlaceRoomModel(b, files[0], room + " porch lantern", front, new Vector3(-0.61f, 1.62f, -1.95f), false);
            var lamp = SceneBuilder.Need<NightLamps>(lantern);
            b.Connect(lamp, "director", director);
            b.Connect(lamp, "off", Colour("Kaca Susu", 1f, 0.94f, 0.8f));
            b.Connect(lamp, "lit", Colour("Kaca Susu lit", 1f, 0.85f, 0.5f, "Unlit"));
            LampGlow(b, lamp, room);
            // High enough for every terrace floor.
            GameObject pot = PlaceRoomModel(b, files[1], room + " terrace pot", finished, new Vector3(-1.5f, 0.03f, -2.35f));
            GameObject mat = PlaceRoomModel(b, files[2], room + " door mat", finished, new Vector3(0f, 0.04f, -2.22f), false);
            // The player chooses these three together. A simple hotel starts without them.
            DecorLooks view = Looks(b, director, DecorSlot.Doorway, b.Group("Decor doorway", finished));
            b.Connect(view, "shared", lantern, pot, mat);
        }

        /// <summary>Light of the lantern on the wall and the step.</summary>
        private static void LampGlow(SceneBuilder b, NightLamps lamp, string room)
        {
            Material light = LightMaterial("Lamp glow");
            if (lamp == null || light == null) return; // No lamp means that someone deleted the lantern.

            // Measured from the lantern, which hangs 1.62 metres high. The wall patch is just in front of the door leaf and behind the
            // front of the curtain window. The step patch is 6 cm above the ground: the terrace floors end at 3.5 cm and the mat at 5.5 cm.
            GameObject wall = LightPatch(b, room + " lantern light wall", lamp.transform, new Vector3(0.03f, -0.07f, -0.037f), Vector3.zero, new Vector2(0.7f, 0.7f), light);
            GameObject step = LightPatch(b, room + " lantern light step", lamp.transform, new Vector3(0.21f, -1.56f, -0.615f), new Vector3(90f, 0f, 0f), new Vector2(1.6f, 1.2f), light);
            b.Connect(lamp, "glow", wall, step);
        }

        /// <summary>One soft patch of light on the ground for a whole row of lamps.</summary>
        private static void GroundGlow(SceneBuilder b, NightLamps lamps, string id, Transform parent, Vector3 position, Vector2 size)
        {
            Material light = LightMaterial("Lamp glow");
            if (lamps == null || light == null) return;
            GameObject patch = LightPatch(b, id, parent, position, new Vector3(90f, 0f, 0f), size, light);
            b.Connect(lamps, "glow", patch);
            b.Replace(lamps, "glow.Array.data[0]", patch); // In case the list still has a patch from an older version.
        }

        /// <summary>
        /// A flat patch of light without a real light. Inside its lamps, it hides and disappears with them. Switched off in
        /// the scene, because NightLamps only shows it while they are lit.
        /// </summary>
        private static GameObject LightPatch(SceneBuilder b, string id, Transform parent, Vector3 position, Vector3 rotation, Vector2 size, Material light)
        {
            // Not b.Shape: it would give this a shadow.
            return b.Ensure(id, parent,
                () =>
                {
                    GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    Object.DestroyImmediate(quad.GetComponent<Collider>());
                    quad.GetComponent<Renderer>().receiveShadows = false;
                    quad.SetActive(false);
                    return quad;
                },
                item =>
                {
                    item.transform.localPosition = position;
                    item.transform.localRotation = Quaternion.Euler(rotation);
                    item.transform.localScale = new Vector3(size.x, size.y, 1f);
                    var renderer = item.GetComponent<Renderer>();
                    renderer.sharedMaterial = light;
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                });
        }

        private static Material LightMaterial(string name)
        {
            string path = $"Assets/_Game/Art/Lighting/{name}.mat";
            var light = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (light == null) Debug.LogWarning($"Some lamps light nothing around them, because {path} is missing.");
            return light;
        }

        /// <summary>A standing fan. The round guard and tilted blades keep it from looking like a cross.</summary>
        private static GameObject Fan(SceneBuilder b, Transform parent, string id, Vector3 position)
        {
            Material metal = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Material blade = Colour("Accent", 0.15f, 0.55f, 0.65f);
            Transform fan = b.Group(id, parent, position);
            b.Box(id + " base", fan, Vector3.zero, new Vector3(0.45f, 0.06f, 0.45f), metal, false);
            b.Box(id + " pole", fan, Vector3.zero, new Vector3(0.06f, 1f, 0.06f), metal, false);
            b.Shape(id + " guard", fan, PrimitiveType.Cylinder, new Vector3(0f, 1.1f, 0f), new Vector3(0.75f, 0.03f, 0.75f), metal, false, new Vector3(90f, 0f, 0f));
            Transform blades = b.Group(id + " blades", fan, new Vector3(0f, 1.1f, -0.06f));
            for (int i = 0; i < 3; i++)
            {
                // Three blades, a third of a circle apart.
                float angle = i * 120f;
                Vector3 outwards = Quaternion.Euler(0f, 0f, angle) * Vector3.up * 0.17f;
                b.Shape($"{id} blade {i + 1}", blades, PrimitiveType.Sphere, outwards, new Vector3(0.18f, 0.3f, 0.03f), blade, false, new Vector3(0f, 0f, angle));
            }
            SceneBuilder.Need<Spin>(ObjectOf(blades));
            return ObjectOf(fan);
        }

        /// <summary>The long white part on the wall inside, with a dark slit where the cold air comes out.</summary>
        private static GameObject AcInside(SceneBuilder b, Transform parent, string id, Vector3 position)
        {
            Transform ac = b.Group(id, parent, position);
            b.Box(id + " body", ac, Vector3.zero, new Vector3(1.1f, 0.36f, 0.26f), Colour("AC white", 0.94f, 0.95f, 0.96f), false);
            b.Box(id + " slit", ac, new Vector3(0f, 0.05f, -0.14f), new Vector3(0.95f, 0.07f, 0.02f), Colour("Metal", 0.55f, 0.57f, 0.6f), false);
            return ObjectOf(ac);
        }

        /// <summary>The machine on the wall outside. It also shows from the street which rooms have an AC.</summary>
        private static GameObject AcOutside(SceneBuilder b, Transform parent, string id, Vector3 position)
        {
            Transform ac = b.Group(id, parent, position);
            b.Box(id + " body", ac, Vector3.zero, new Vector3(0.75f, 0.55f, 0.3f), Colour("AC white", 0.94f, 0.95f, 0.96f), false);
            b.Shape(id + " grille", ac, PrimitiveType.Cylinder, new Vector3(0f, 0.28f, -0.15f), new Vector3(0.44f, 0.015f, 0.44f), Colour("Metal", 0.55f, 0.57f, 0.6f), false, new Vector3(90f, 0f, 0f));
            return ObjectOf(ac);
        }

        /// <summary>
        /// Jiliani's models for the bed, both mattresses, the fan and the mess, in the order of RoomView. Without their files the
        /// list is empty, and the room keeps its simple shapes. ArtSource/Export makes the files.
        /// </summary>
        private static Object[] RoomModels(SceneBuilder b, Transform finished, string room)
        {
            string[] files = { "Furniture_BedFrame_01", "Furniture_Mattress_Old", "Furniture_Mattress_New", "Prop_Fan_01", "Prop_Fan_Blades_01", "Prop_Mess_01" };
            if (RoomPalette == null || files.Any(file => RoomModel(file) == null)) return new Object[0];

            GameObject Model(int file, string id, Transform parent, Vector3 position, bool hasShadow = true)
            {
                return PlaceRoomModel(b, files[file], id, parent, position, hasShadow);
            }

            var onBed = new Vector3(-0.9f, 0.4f, 0.7f);
            GameObject frame = Model(0, room + " bed model", finished, new Vector3(-0.9f, 0.05f, 0.7f));
            GameObject oldMattress = Model(1, room + " old mattress model", finished, onBed);
            GameObject newMattress = Model(2, room + " new mattress model", finished, onBed);
            Transform fan = b.Group(room + " fan model", finished, new Vector3(1.2f, 0.05f, 1.3f));
            Model(3, room + " fan model stand", fan, Vector3.zero);
            GameObject blades = Model(4, room + " fan model blades", fan, new Vector3(0f, 1.1f, -0.06f), false);
            SceneBuilder.Need<Spin>(blades);
            GameObject mess = Model(5, room + " mess model", finished, Vector3.zero, false);
            return new Object[] { frame, oldMattress, newMattress, ObjectOf(fan), mess };
        }

        /// <summary>
        /// The rest of Jiliani's Kamar 1: door, roof tiles, vents, skirting, back window, chair and sandals. The walls keep their
        /// simple shape, which is the same as Jiliani's. Returns false without the files.
        /// </summary>
        private static bool RoomShell(SceneBuilder b, Transform finished, Transform walls, Transform front, string room, RoomView view)
        {
            string[] files = { "Room_Door", "Room_Roof", "Room_Vents_Dark", "Room_Vents_Blocks", "Room_Skirting", "Room_Window_01", "Furniture_Chair_Plastic_01", "Prop_Sandals_01" };
            if (RoomPalette == null || files.Any(file => RoomModel(file) == null)) return false;

            PlaceRoomModel(b, files[0], room + " door model", front, new Vector3(0f, 0f, -1.9f));
            PlaceRoomModel(b, files[1], room + " roof model", front, Vector3.zero);
            PlaceRoomModel(b, files[2], room + " vents model", front, Vector3.zero, false);
            // With a shadow like the wall, so the game can join both.
            PlaceRoomModel(b, files[3], room + " vent blocks model", front, Vector3.zero);
            PlaceRoomModel(b, files[4], room + " skirting model", walls, Vector3.zero, false);
            // Further east than in Jiliani's room, where the headboards of the better beds would cover a part of it.
            PlaceRoomModel(b, files[5], room + " back window model", walls, new Vector3(0.8f, 0.72f, 1.85f), false);
            b.Connect(view, "chair", PlaceRoomModel(b, files[6], room + " chair model", finished, new Vector3(1.48f, 0.05f, -0.35f)));
            // A little closer to the door than in Jiliani's room, because the storage stands next to Kamar 1. High enough for every terrace floor.
            b.Connect(view, "sandals", PlaceRoomModel(b, files[7], room + " sandals model", finished, new Vector3(0.72f, 0.05f, -2.2f), false));
            return true;
        }

        private static Texture RoomPalette => AssetDatabase.LoadAssetAtPath<Texture>(RoomModelFolder + "/Room_Palette.png");

        private static GameObject RoomModel(string file)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{RoomModelFolder}/{file}.fbx");
            return model != null && model.GetComponentInChildren<MeshFilter>() != null ? model : null;
        }

        private static GameObject PlaceRoomModel(SceneBuilder b, string file, string id, Transform parent, Vector3 position, bool hasShadow = true)
        {
            GameObject model = RoomModel(file);
            Material[] materials = model.GetComponentInChildren<MeshRenderer>().sharedMaterials.Select(ModelColour).ToArray();
            return b.Model(id, parent, position, model.GetComponentInChildren<MeshFilter>().sharedMesh, materials, hasShadow);
        }

        /// <summary>The game's own material for a model. Almost all of them share one with a small picture of every colour.</summary>
        private static Material ModelColour(Material inFile)
        {
            string name = inFile != null ? inFile.name : "";
            if (name == "Krem Kapur") return Colour("Wall", 0.92f, 0.86f, 0.71f); // Changes with the paint that the player buys.
            if (name == "Genteng") return Colour("Roof", 0.71f, 0.34f, 0.23f);
            if (name == "Kaca Susu") return Colour(name, 1f, 0.94f, 0.8f); // The glass of the lantern, which shines in the evening.
            if (name == "Village colours") return PictureColours(name, AssetDatabase.LoadAssetAtPath<Texture>(RoomModelFolder + "/Village_Palette.png"));
            if (name != "Room colours") Debug.LogWarning($"A model has the material '{name}', which the game doesn't know. Export it with ArtSource/Export, or its colours are wrong.");
            return PictureColours("Room colours", RoomPalette);
        }

        /// <summary>Jiliani's spring bed in soft gold, on the same wooden bed as the first two mattresses. Without its file it is made of boxes.</summary>
        private static GameObject SpringBed(SceneBuilder b, Transform finished, string room)
        {
            string id = room + " spring bed";
            Transform bed = b.Group(id, finished, new Vector3(-0.9f, 0.4f, 0.7f));
            b.Box(id + " mattress", bed, Vector3.zero, new Vector3(1.5f, 0.28f, 2.1f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            b.Box(id + " pillow", bed, new Vector3(0f, 0.28f, 0.78f), new Vector3(1f, 0.1f, 0.4f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            b.Box(id + " blanket", bed, new Vector3(0f, 0.01f, -0.4f), new Vector3(1.56f, 0.3f, 1.32f), Colour("Blanket green", 0.35f, 0.58f, 0.42f), false);
            b.Box(id + " headboard", bed, new Vector3(0f, -0.35f, 1.1f), new Vector3(1.6f, 1.1f, 0.08f), Colour("Wood", 0.5f, 0.33f, 0.2f), false);
            if (RoomModel("Furniture_SpringBed_01") != null && PlaceRoomModel(b, "Furniture_SpringBed_01", id + " model", bed, Vector3.zero) != null)
            {
                HideShapes(b, id + " mattress", id + " pillow", id + " blanket", id + " headboard");
            }
            return ObjectOf(bed);
        }

        /// <summary>
        /// Jiliani's modern room, which the player gets together with the best bed: a wooden floor with a rug, a wall panel, a window with
        /// curtains, an armchair and a plant. The bed itself is in PremiumBed. Without its files the room stays as it is.
        /// </summary>
        private static void ModernRoom(SceneBuilder b, Transform finished, Transform walls, string room, RoomView view)
        {
            string[] files = { "Room_Modern_Floor", "Room_Modern_Wall", "Furniture_Armchair_01", "Prop_Plant_Modern", ModernBedFile };
            if (files.Any(file => RoomModel(file) == null)) return;

            GameObject floor = PlaceRoomModel(b, files[0], room + " modern floor model", finished, Vector3.zero, false);
            GameObject wall = PlaceRoomModel(b, files[1], room + " modern wall model", walls, Vector3.zero, false);
            b.Connect(view, "modern", floor, wall);
            b.Connect(view, "beforeModern", b.Find(room + " bed model"), b.Find(room + " back window model"));
            // Further from the back wall than in Jiliani's room, so it doesn't stand in furniture at the first marked place.
            b.Connect(view, "armchair", PlaceRoomModel(b, files[2], room + " armchair model", finished, new Vector3(1.45f, 0.05f, -0.45f)));
            b.Connect(view, "modernPlant", PlaceRoomModel(b, files[3], room + " modern plant model", finished, new Vector3(1.5f, 0.05f, -1.48f)));
        }

        /// <summary>
        /// The best bed, with a small table and a lamp beside it. Jiliani's modern bed also has its own frame. Without its file it is
        /// made of boxes: darker than the spring bed, with a high headboard and gold, so the best room can be recognised from above.
        /// </summary>
        private static GameObject PremiumBed(SceneBuilder b, Transform finished, string room)
        {
            string id = room + " premium bed";
            Material gold = Colour("Gold", 0.85f, 0.65f, 0.2f);
            Material red = Colour("Bed red", 0.5f, 0.12f, 0.16f);
            Transform bed = b.Group(id, finished, new Vector3(-0.9f, 0.4f, 0.7f));
            b.Box(id + " mattress", bed, Vector3.zero, new Vector3(1.56f, 0.29f, 2.1f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            b.Box(id + " pillow 1", bed, new Vector3(-0.38f, 0.29f, 0.78f), new Vector3(0.62f, 0.12f, 0.4f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            b.Box(id + " pillow 2", bed, new Vector3(0.38f, 0.29f, 0.78f), new Vector3(0.62f, 0.12f, 0.4f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            b.Box(id + " blanket", bed, new Vector3(0f, 0.02f, -0.35f), new Vector3(1.62f, 0.3f, 1.42f), red, false);
            b.Box(id + " runner", bed, new Vector3(0f, 0.03f, -0.7f), new Vector3(1.64f, 0.31f, 0.35f), gold, false);
            b.Box(id + " headboard", bed, new Vector3(0f, -0.35f, 1.1f), new Vector3(1.8f, 1.5f, 0.08f), red, false);
            b.Box(id + " headboard edge", bed, new Vector3(0f, 1.15f, 1.1f), new Vector3(1.86f, 0.07f, 0.1f), gold, false);
            b.Box(id + " table", bed, new Vector3(1.05f, -0.35f, 0.9f), new Vector3(0.36f, 0.5f, 0.36f), Colour("Wood", 0.5f, 0.33f, 0.2f), false);
            b.Shape(id + " lamp", bed, PrimitiveType.Cylinder, new Vector3(1.05f, 0.33f, 0.9f), new Vector3(0.22f, 0.15f, 0.22f), gold, false);
            if (RoomPalette != null && RoomModel(ModernBedFile) != null && PlaceRoomModel(b, ModernBedFile, id + " model", bed, Vector3.zero) != null)
            {
                HideShapes(b, new[] { "mattress", "pillow 1", "pillow 2", "blanket", "runner", "headboard", "headboard edge", "table", "lamp" }.Select(part => id + " " + part).ToArray());
            }
            return ObjectOf(bed);
        }

        /// <summary>
        /// A bathroom in the corner beside the door, 1.3 by 1.4 metres. Its walls are low, so the shower and the toilet can be seen
        /// from above while the front of the room is hidden.
        /// </summary>
        private static GameObject Bathroom(SceneBuilder b, Transform finished, string room)
        {
            string id = room + " bathroom";
            Material wall = Colour("Wall", 0.92f, 0.86f, 0.71f);
            Material white = Colour("Sheet", 0.93f, 0.92f, 0.88f);
            Material metal = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Transform bathroom = b.Group(id, finished, new Vector3(-1.2f, 0.05f, -1.15f));
            b.Box(id + " tiles", bathroom, Vector3.zero, new Vector3(1.3f, 0.03f, 1.4f), Colour("Tiles", 0.55f, 0.78f, 0.85f), false);
            b.Box(id + " wall back", bathroom, new Vector3(0f, 0f, 0.7f), new Vector3(1.36f, 1.3f, 0.06f), wall, false);
            b.Box(id + " wall side 1", bathroom, new Vector3(0.65f, 0f, 0.5f), new Vector3(0.06f, 1.3f, 0.35f), wall, false);
            b.Box(id + " wall side 2", bathroom, new Vector3(0.65f, 0f, -0.52f), new Vector3(0.06f, 1.3f, 0.36f), wall, false);
            b.Box(id + " door", bathroom, new Vector3(0.65f, 0f, -0.01f), new Vector3(0.04f, 1.2f, 0.66f), Colour("Accent", 0.15f, 0.55f, 0.65f), false);
            b.Box(id + " toilet tank", bathroom, new Vector3(-0.3f, 0f, 0.56f), new Vector3(0.42f, 0.75f, 0.18f), white, false);
            b.Shape(id + " toilet bowl", bathroom, PrimitiveType.Cylinder, new Vector3(-0.3f, 0.2f, 0.26f), new Vector3(0.4f, 0.2f, 0.46f), white, false);
            b.Box(id + " shower pipe", bathroom, new Vector3(-0.58f, 0f, -0.35f), new Vector3(0.05f, 1.9f, 0.05f), metal, false);
            b.Box(id + " shower arm", bathroom, new Vector3(-0.42f, 1.86f, -0.35f), new Vector3(0.36f, 0.05f, 0.05f), metal, false);
            b.Shape(id + " shower head", bathroom, PrimitiveType.Cylinder, new Vector3(-0.25f, 1.82f, -0.35f), new Vector3(0.24f, 0.03f, 0.24f), metal, false);
            return ObjectOf(bathroom);
        }

        /// <summary>
        /// Every piece in every place along the east wall. All of them are at most half a metre deep, so guests can walk past.
        /// They look to the west. To replace one, put another model in its group and keep the group.
        /// </summary>
        private static Object[] Furniture(SceneBuilder b, Transform finished, string room)
        {
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material light = Colour("Furniture wood", 0.72f, 0.52f, 0.32f);
            Material dark = Colour("Screen", 0.1f, 0.12f, 0.15f);
            Material white = Colour("AC white", 0.94f, 0.95f, 0.96f);
            Material metal = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Material leaf = Colour("Leaf", 0.25f, 0.55f, 0.25f);
            Material pot = Colour("Pot", 0.75f, 0.4f, 0.25f);
            var all = new List<Object>();
            for (int place = 0; place < HotelGame.FurniturePlaces; place++)
            {
                string at = $"{room} place {place + 1}";
                Transform spot = b.Group(at + " furniture", finished, new Vector3(1.58f, 0.05f, 0.45f - 0.95f * place));

                Transform desk = b.Group(at + " desk", spot);
                b.Box(at + " desk top", desk, new Vector3(0f, 0.68f, 0f), new Vector3(0.5f, 0.05f, 0.85f), light, false);
                b.Box(at + " desk side 1", desk, new Vector3(0f, 0f, 0.38f), new Vector3(0.46f, 0.68f, 0.05f), light, false);
                b.Box(at + " desk side 2", desk, new Vector3(0f, 0f, -0.38f), new Vector3(0.46f, 0.68f, 0.05f), light, false);
                b.Box(at + " desk stool", desk, new Vector3(-0.08f, 0f, 0f), new Vector3(0.34f, 0.42f, 0.34f), wood, false);

                // Near the door it stands on a stool, because the storage shelf would hide it in Kamar 1.
                float stool = place == HotelGame.FurniturePlaces - 1 ? 0.45f : 0f;
                Transform plant = b.Group(at + " plant", spot, new Vector3(0f, stool, 0f));
                if (stool > 0f) b.Box(at + " plant stool", plant, new Vector3(0f, -stool, 0f), new Vector3(0.36f, stool, 0.36f), wood, false);
                b.Shape(at + " plant pot", plant, PrimitiveType.Cylinder, new Vector3(0f, 0.2f, 0f), new Vector3(0.36f, 0.2f, 0.36f), pot, false);
                b.Shape(at + " plant leaves 1", plant, PrimitiveType.Sphere, new Vector3(0f, 0.68f, 0f), new Vector3(0.46f, 0.7f, 0.5f), leaf, false);
                b.Shape(at + " plant leaves 2", plant, PrimitiveType.Sphere, new Vector3(0.02f, 1.05f, 0.05f), new Vector3(0.3f, 0.45f, 0.32f), leaf, false);

                Transform wardrobe = b.Group(at + " wardrobe", spot);
                b.Box(at + " wardrobe body", wardrobe, Vector3.zero, new Vector3(0.48f, 1.75f, 0.85f), wood, false);
                b.Box(at + " wardrobe door 1", wardrobe, new Vector3(-0.25f, 0.1f, 0.2f), new Vector3(0.03f, 1.55f, 0.37f), light, false);
                b.Box(at + " wardrobe door 2", wardrobe, new Vector3(-0.25f, 0.1f, -0.2f), new Vector3(0.03f, 1.55f, 0.37f), light, false);

                Transform television = b.Group(at + " television", spot);
                b.Box(at + " television cupboard", television, Vector3.zero, new Vector3(0.45f, 0.5f, 0.85f), light, false);
                b.Box(at + " television foot", television, new Vector3(0f, 0.5f, 0f), new Vector3(0.14f, 0.08f, 0.3f), metal, false);
                b.Box(at + " television screen", television, new Vector3(0f, 0.58f, 0f), new Vector3(0.06f, 0.5f, 0.82f), dark, false);

                Transform fridge = b.Group(at + " fridge", spot);
                b.Box(at + " fridge body", fridge, Vector3.zero, new Vector3(0.48f, 1.05f, 0.55f), white, false);
                b.Box(at + " fridge line", fridge, new Vector3(-0.245f, 0.68f, 0f), new Vector3(0.01f, 0.02f, 0.55f), metal, false);
                b.Box(at + " fridge handle", fridge, new Vector3(-0.26f, 0.42f, 0.2f), new Vector3(0.03f, 0.2f, 0.03f), metal, false);

                // In the order of FurnitureKind.
                foreach (Transform piece in new[] { desk, plant, wardrobe, television, fridge }) all.Add(ObjectOf(piece));
            }
            return all.ToArray();
        }

        /// <summary>An orange water tank on the roof, so the street can see that this room has a bathroom. It hides together with the roof.</summary>
        private static GameObject WaterTank(SceneBuilder b, Transform roof, string room)
        {
            string id = room + " water tank";
            Transform tank = b.Group(id, roof, new Vector3(-1.1f, 2.65f, 0.9f));
            b.Box(id + " stand", tank, Vector3.zero, new Vector3(0.9f, 0.12f, 0.9f), Colour("Metal", 0.55f, 0.57f, 0.6f), false);
            b.Shape(id + " body", tank, PrimitiveType.Cylinder, new Vector3(0f, 0.5f, 0f), new Vector3(0.8f, 0.38f, 0.8f), Colour("Water tank", 0.95f, 0.5f, 0.15f), false);
            b.Shape(id + " lid", tank, PrimitiveType.Cylinder, new Vector3(0f, 0.92f, 0f), new Vector3(0.4f, 0.05f, 0.4f), Colour("Water tank", 0.95f, 0.5f, 0.15f), false);
            return ObjectOf(tank);
        }

        // Decoration

        /// <summary>
        /// Seven fixed places with three looks each. They are all in the scene from the start, and the game shows the chosen one.
        /// To replace a look, put another model in its group and keep the group.
        /// </summary>
        private static void BuildDecor(SceneBuilder b, HotelDirector director)
        {
            Transform decor = b.Group("Decor");
            FlowerBoxes(b, director, decor);
            WaitingBench(b, director, decor);
            YardLamps(b, director, decor);
            TerraceFloor(b, director, decor);
            RoadSign(b, director, decor);
            Parking(b, director, decor);

            // Kamar 1, 2 and so on, as long as there are more.
            var rooms = new List<Transform>();
            for (int number = 1; b.Find("Kamar " + number) != null; number++) rooms.Add(b.Find("Kamar " + number).transform);
            GameObject plot = b.Find("Plot");
            var walls = SceneBuilder.Need<DecorPaint>(ObjectOf(b.Group("Decor paint", decor)));
            b.Connect(walls, "director", director);
            b.SetNumber(walls, "place", (int)DecorSlot.Paint + 1);
            b.Connect(walls, "original", Colour("Wall", 0.92f, 0.86f, 0.71f));
            b.Connect(walls, "styles", Colour("Wall cream", 0.95f, 0.87f, 0.68f), Colour("Wall blue", 0.55f, 0.74f, 0.88f), Colour("Wall pink", 0.93f, 0.7f, 0.68f), Colour("Wall mint", 0.72f, 0.82f, 0.76f));
            b.Connect(walls, "places", rooms.Select(room => (Object)room).Prepend(plot != null ? plot.transform : null).ToArray()); // New rooms come at the end of a list.

            Material cloth = Colour("Curtain", 0.3f, 0.55f, 0.38f);
            var curtains = SceneBuilder.Need<DecorPaint>(ObjectOf(b.Group("Decor curtains", decor)));
            b.Connect(curtains, "director", director);
            b.SetNumber(curtains, "place", (int)DecorSlot.Curtains + 1);
            b.Connect(curtains, "original", cloth);
            b.Connect(curtains, "styles", cloth, Colour("Curtain cream", 0.93f, 0.86f, 0.7f), Colour("Curtain red", 0.55f, 0.14f, 0.18f));
            b.Connect(curtains, "places", rooms.Select(room => (Object)room).ToArray());
            b.Connect(curtains, "added", rooms.Select(room => (Object)CurtainWindow(b, director, room, cloth)).ToArray());
        }

        private static DecorLooks Looks(SceneBuilder b, HotelDirector director, DecorSlot slot, Transform place, params Transform[] looks)
        {
            var view = SceneBuilder.Need<DecorLooks>(ObjectOf(place));
            b.Connect(view, "director", director);
            b.SetNumber(view, "place", (int)slot + 1);
            b.Connect(view, "looks", looks.Select(look => (Object)ObjectOf(look)).ToArray());
            return view;
        }

        /// <summary>Boxes on top of the front fence, so nobody has to walk around them.</summary>
        private static void FlowerBoxes(SceneBuilder b, HotelDirector director, Transform decor)
        {
            Transform place = b.Group("Decor garden", decor, new Vector3(0f, 0.9f, 4f));
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material leaves = Colour("Leaves", 0.25f, 0.45f, 0.22f);
            var flowers = new[] { Colour("Flower red", 0.85f, 0.2f, 0.22f), Colour("Flower yellow", 0.98f, 0.8f, 0.2f), null };
            var spots = new[] { 2.4f, 3.5f, 4.6f, 5.7f, 6.5f, -5.4f, -6.5f }; // Not in front of the breakfast table.
            var looks = new Transform[flowers.Length];
            for (int style = 0; style < looks.Length; style++)
            {
                looks[style] = b.Group("Garden style " + (style + 1), place);
                for (int i = 0; i < spots.Length; i++)
                {
                    string id = $"Garden {style + 1} box {i + 1}";
                    Transform box = b.Group(id, looks[style], new Vector3(spots[i], 0f, 0f));
                    b.Box(id + " wood", box, Vector3.zero, new Vector3(0.7f, 0.16f, 0.26f), wood, false);
                    if (flowers[style] == null)
                    {
                        b.Box(id + " hedge", box, new Vector3(0f, 0.14f, 0f), new Vector3(0.68f, 0.34f, 0.24f), leaves, false);
                        continue;
                    }
                    b.Shape(id + " leaves", box, PrimitiveType.Sphere, new Vector3(0f, 0.2f, 0f), new Vector3(0.72f, 0.24f, 0.32f), leaves, false);
                    for (int flower = 0; flower < 3; flower++)
                    {
                        b.Shape($"{id} flower {flower + 1}", box, PrimitiveType.Sphere, new Vector3(-0.22f + 0.22f * flower, 0.32f, flower % 2 * -0.06f), new Vector3(0.17f, 0.14f, 0.17f), flowers[style], false);
                    }
                }
            }
            Looks(b, director, DecorSlot.Garden, place, looks);
        }

        /// <summary>Against the east fence, beside the reception.</summary>
        private static void WaitingBench(SceneBuilder b, HotelDirector director, Transform decor)
        {
            Transform place = b.Group("Decor bench", decor, new Vector3(6.55f, 0f, 5.6f));
            var materials = new[] { Colour("Wood", 0.5f, 0.33f, 0.2f), Colour("Sheet", 0.93f, 0.92f, 0.88f), Colour("Bamboo", 0.85f, 0.72f, 0.4f) };
            var looks = new Transform[materials.Length];
            for (int style = 0; style < looks.Length; style++)
            {
                string id = "Bench " + (style + 1);
                looks[style] = b.Group("Bench style " + (style + 1), place);
                b.Box(id + " seat", looks[style], new Vector3(0f, 0.36f, 0f), new Vector3(0.45f, 0.08f, 1.6f), materials[style]);
                for (int leg = 0; leg < 2; leg++)
                {
                    b.Box($"{id} leg {leg + 1}", looks[style], new Vector3(0f, 0f, leg == 0 ? -0.65f : 0.65f), new Vector3(0.4f, 0.36f, 0.08f), materials[style]);
                }
                for (int bar = 0; bar <= style; bar++) // One wide board, or two or three thin ones.
                {
                    b.Box($"{id} back {bar + 1}", looks[style], new Vector3(0.2f, 0.5f + bar * 0.36f / (style + 1), 0f), new Vector3(0.05f, 0.24f / (style + 1), 1.6f), materials[style], false);
                }
            }
            var view = Looks(b, director, DecorSlot.Bench, place, looks);
            b.Connect(view, "walkableArea", SceneBuilder.Need<RuntimeNavMesh>(director != null ? director.gameObject : null));
        }

        /// <summary>
        /// Lamps on short posts, away from the paths of the guests. The first one stands outside against the fence, because the longer
        /// breakfast display reaches the gate and people need the pavement, and the last one between the bathroom and the daybed.
        /// </summary>
        private static void YardLamps(SceneBuilder b, HotelDirector director, Transform decor)
        {
            Transform place = b.Group("Decor lights", decor);
            var spots = new[] { new Vector3(-1.9f, 0f, 3.9f), new Vector3(1.95f, 0f, 4.35f), new Vector3(-1.3f, 0f, 6.1f), new Vector3(3.35f, 0f, 8.2f), new Vector3(-5.2f, 0f, 7.35f) };
            var posts = new[] { Colour("Metal", 0.55f, 0.57f, 0.6f), Colour("Wood", 0.5f, 0.33f, 0.2f), Colour("Bamboo", 0.85f, 0.72f, 0.4f) };
            var off = new[] { Colour("Lamp", 1f, 0.9f, 0.55f), Colour("Lantern", 0.8f, 0.2f, 0.15f), Colour("Torch", 0.95f, 0.6f, 0.2f) };
            var lit = new[] { Colour("Lamp lit", 1f, 0.85f, 0.45f, "Unlit"), Colour("Lantern lit", 1f, 0.36f, 0.22f, "Unlit"), Colour("Torch lit", 1f, 0.65f, 0.15f, "Unlit") };
            var heights = new[] { 0.7f, 1.5f, 1.3f };
            var sizes = new[] { new Vector3(0.26f, 0.26f, 0.26f), new Vector3(0.38f, 0.32f, 0.38f), new Vector3(0.18f, 0.34f, 0.18f) };
            var looks = new Transform[posts.Length];
            for (int style = 0; style < looks.Length; style++)
            {
                looks[style] = b.Group("Lights style " + (style + 1), place);
                Transform bulbs = b.Group($"Lights {style + 1} bulbs", looks[style]);
                for (int i = 0; i < spots.Length; i++)
                {
                    string id = $"Lights {style + 1} lamp {i + 1}";
                    b.Box(id + " post", looks[style], spots[i], new Vector3(0.09f, heights[style], 0.09f), posts[style], false);
                    b.Shape(id, bulbs, PrimitiveType.Sphere, spots[i] + Vector3.up * (heights[style] + sizes[style].y * 0.4f), sizes[style], off[style], false);
                }
                var lamps = SceneBuilder.Need<NightLamps>(ObjectOf(bulbs));
                b.Connect(lamps, "director", director);
                b.Connect(lamps, "off", off[style]);
                b.Connect(lamps, "lit", lit[style]);
            }
            Looks(b, director, DecorSlot.Lights, place, looks);
        }

        /// <summary>In front of Kamar 1 and 2, and under the canopy. Flat, so everyone walks over it.</summary>
        private static void TerraceFloor(SceneBuilder b, HotelDirector director, Transform decor)
        {
            Transform place = b.Group("Decor terrace", decor);
            var floors = new[] { Colour("Key tiles", 0.86f, 0.8f, 0.68f), Colour("Deck", 0.6f, 0.4f, 0.25f), Colour("Stone", 0.62f, 0.62f, 0.6f) };
            var details = new[] { Colour("Key tiles dark", 0.6f, 0.25f, 0.2f), Colour("Wood", 0.5f, 0.33f, 0.2f), Colour("Stone light", 0.76f, 0.75f, 0.72f) };
            var looks = new Transform[floors.Length];
            for (int style = 0; style < looks.Length; style++)
            {
                string id = "Terrace " + (style + 1);
                looks[style] = b.Group("Terrace style " + (style + 1), place);
                b.Box(id + " rooms", looks[style], new Vector3(-2.3f, 0f, 10.2f), new Vector3(7.4f, 0.03f, 1.6f), floors[style], false);
                b.Box(id + " canopy", looks[style], new Vector3(4.8f, 0f, 11.2f), new Vector3(3.24f, 0.06f, 2.64f), floors[style], false);
                for (int i = 0; i < 14; i++)
                {
                    bool isCanopy = i >= 9;
                    Vector3 spot = isCanopy ? new Vector3(3.6f + (i - 9) * 0.6f, 0.05f, 11.2f) : new Vector3(-5.6f + i * 0.82f, 0.02f, 10.2f);
                    float depth = isCanopy ? 2.64f : 1.6f;
                    // Diamonds, the gaps between the boards, or stones of different sizes.
                    Vector3 size = style == 0 ? new Vector3(0.4f, 0.03f, 0.4f) : style == 1 ? new Vector3(0.04f, 0.03f, depth) : new Vector3(0.5f - i % 3 * 0.08f, 0.03f, 0.55f - i % 2 * 0.15f);
                    if (style == 2) spot.z += (i % 2 - 0.5f) * depth * 0.45f;
                    b.Shape($"{id} detail {i + 1}", looks[style], PrimitiveType.Cube, spot, size, details[style], false, new Vector3(0f, style == 0 ? 45f : style == 2 ? i * 35f : 0f, 0f));
                }
            }
            Looks(b, director, DecorSlot.Terrace, place, looks);
        }

        /// <summary>
        /// Against the fence near the east corner of the land, with its board above the heads of the people on the pavement. Further
        /// east it would be cut off for someone at the gate.
        /// </summary>
        private static void RoadSign(SceneBuilder b, HotelDirector director, Transform decor)
        {
            Transform place = b.Group("Decor road sign", decor, new Vector3(6.5f, 0f, 3.8f));
            var boards = new[] { Colour("Wood", 0.5f, 0.33f, 0.2f), Colour("Accent", 0.15f, 0.55f, 0.65f), Colour("Flower red", 0.85f, 0.2f, 0.22f) };
            var looks = new Transform[boards.Length];
            for (int style = 0; style < looks.Length; style++)
            {
                string id = "Road sign " + (style + 1);
                looks[style] = b.Group("Road sign style " + (style + 1), place);
                b.Box(id + " post", looks[style], Vector3.zero, new Vector3(0.12f, 1.85f, 0.12f), style == 0 ? Colour("Wood", 0.5f, 0.33f, 0.2f) : Colour("Metal", 0.55f, 0.57f, 0.6f), false);
                b.Box(id + " board", looks[style], new Vector3(0f, 1.75f, 0f), new Vector3(1.7f, 0.8f, 0.08f), boards[style], false);
                Transform face = b.Group(id + " face", looks[style], new Vector3(0f, 2.15f, -0.06f));
                ScreenGenerator.SignText(b, id + " text", face, new Vector2(1.6f, 0.75f), Words("sign.road"), 0.3f, Color.white);
            }
            Looks(b, director, DecorSlot.RoadSign, place, looks);
        }

        /// <summary>
        /// On the strip between the east fence and the house of Pak RT. An invisible wall keeps people off it, so the vehicles aren't solid.
        /// </summary>
        private static void Parking(SceneBuilder b, HotelDirector director, Transform decor)
        {
            Transform place = b.Group("Decor parking", decor, new Vector3(8.3f, 0f, 8.2f));
            var grounds = new[] { Colour("Asphalt", 0.35f, 0.35f, 0.37f), Colour("Brick", 0.66f, 0.33f, 0.24f), Colour("Parking grass", 0.42f, 0.58f, 0.3f) };
            Material white = Colour("Sheet", 0.93f, 0.92f, 0.88f);
            var looks = new Transform[grounds.Length];
            for (int style = 0; style < looks.Length; style++)
            {
                string id = "Parking " + (style + 1);
                Transform look = looks[style] = b.Group("Parking style " + (style + 1), place);
                b.Box(id + " ground", look, Vector3.zero, new Vector3(2.3f, 0.03f, 8.2f), grounds[style], false);
                for (int i = 0; i < 4; i++)
                {
                    // White lines, or a row of stepping stones in the grass.
                    Vector3 size = style == 2 ? new Vector3(0.6f, 0.03f, 0.6f) : new Vector3(2.1f, 0.03f, 0.08f);
                    b.Box($"{id} line {i + 1}", look, new Vector3(0f, 0.02f, -3.2f + i * 2.1f), size, white, false);
                }
                b.Box(id + " post", look, new Vector3(0.95f, 0f, -3.95f), new Vector3(0.08f, 1.7f, 0.08f), Colour("Metal", 0.55f, 0.57f, 0.6f), false);
                b.Box(id + " board", look, new Vector3(0.95f, 1.55f, -3.98f), new Vector3(0.55f, 0.55f, 0.06f), Colour("Parking blue", 0.12f, 0.35f, 0.75f), false);
                Transform face = b.Group(id + " face", look, new Vector3(0.95f, 1.83f, -4.03f));
                ScreenGenerator.SignText(b, id + " text", face, new Vector2(0.5f, 0.5f), Words("sign.parking"), 0.4f, Color.white);
                Transform car = b.Group(id + " car", look, new Vector3(0f, 0.03f, 0.9f), 270f); // Its front points to the street.
                ParkedCar(b, car, id + " car", style);
                for (int i = 0; i < 2; i++)
                {
                    string bike = $"{id} motorbike {i + 1}";
                    ParkedMotorbike(b, b.Group(bike, look, new Vector3(-0.5f + i * 0.9f, 0.03f, -2.1f), 270f), bike, (style + i + 1) % looks.Length);
                }
            }
            Looks(b, director, DecorSlot.Parking, place, looks);
        }

        /// <summary>
        /// A window beside the door. It hides together with the front of the room. In the evening it looks lit from inside until 23.00:
        /// the glass shines, and one patch of light in front of it does the same for curtains of every colour.
        /// </summary>
        private static GameObject CurtainWindow(SceneBuilder b, HotelDirector director, Transform room, Material cloth)
        {
            GameObject front = b.Find(room.name + " roof and front");
            string id = room.name + " window";
            Transform window = b.Group(id, front != null ? front.transform : room, new Vector3(-1.175f, 1f, -1.97f));
            b.Box(id + " frame", window, Vector3.zero, new Vector3(0.9f, 0.9f, 0.05f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            Material glass = Colour("Tiles", 0.55f, 0.78f, 0.85f);
            b.Box(id + " glass", window, new Vector3(0f, 0.06f, -0.02f), new Vector3(0.78f, 0.78f, 0.05f), glass, false);
            b.Box(id + " curtain 1", window, new Vector3(-0.26f, 0.06f, -0.04f), new Vector3(0.27f, 0.78f, 0.05f), cloth, false);
            b.Box(id + " curtain 2", window, new Vector3(0.26f, 0.06f, -0.04f), new Vector3(0.27f, 0.78f, 0.05f), cloth, false);

            var lamp = SceneBuilder.Need<NightLamps>(ObjectOf(window));
            b.Connect(lamp, "director", director);
            b.Connect(lamp, "off", glass);
            b.Connect(lamp, "lit", Colour("Window lit", 0.76f, 0.54f, 0.26f, "Unlit")); // Not brighter, because the patch comes on top.
            b.SetNumber(lamp, "bedtime", 23);
            Material light = LightMaterial("Window glow");
            // 2 cm in front of the curtains, which end at 6.5 cm. The lantern's patch on the wall is 7 cm further back.
            if (window != null && light != null) b.Connect(lamp, "glow", LightPatch(b, id + " light", window, new Vector3(0f, 0.45f, -0.085f), Vector3.zero, new Vector2(1f, 1f), light));
            return ObjectOf(window);
        }

        private static void BuildNeighbours(SceneBuilder b, HotelDirector director)
        {
            Material wall = Colour("Wall", 0.92f, 0.86f, 0.71f);
            Material roof = Colour("Roof", 0.71f, 0.34f, 0.23f);
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material accent = Colour("Accent", 0.15f, 0.55f, 0.65f);

            Transform warung = b.Group("Warung Bu Sri", null, new Vector3(-13f, 0f, 6f));
            StayInSight(warung);
            b.Box("Warung walls", warung, new Vector3(0f, 0f, 0.4f), new Vector3(6f, 2.6f, 3.2f), Colour("Warung wall", 0.9f, 0.76f, 0.42f));
            b.Box("Warung roof", warung, new Vector3(0f, 2.6f, 0f), new Vector3(6.6f, 0.2f, 4.4f), roof);
            b.Box("Warung counter", warung, new Vector3(0f, 0f, -1.5f), new Vector3(3.4f, 1f, 0.6f), wood);
            b.Box("Warung board", warung, new Vector3(0f, 2.8f, -2.1f), new Vector3(4.4f, 0.8f, 0.08f), accent);
            WarungLooks(b, warung);
            Transform warungFace = b.Group("Warung board face", warung, new Vector3(0f, 3.2f, -2.16f));
            ScreenGenerator.SignText(b, "Warung text", warungFace, new Vector2(4.3f, 0.75f), Words("sign.warung"), 0.5f, Color.white);

            Transform buSri = b.Group("Bu Sri", null, new Vector3(-10.8f, 0f, 4.4f), 200f);
            Person(b, buSri, "Bu Sri", Colour("Bu Sri dress", 0.75f, 0.3f, 0.45f), Colour("Bu Sri headscarf", 0.98f, 0.85f, 0.55f));
            var talk = SceneBuilder.Need<WarungSpot>(ObjectOf(b.Group("Warung spot", null, new Vector3(-11.6f, 0f, 3.2f))));
            b.Connect(talk, "director", director);
            b.Connect(talk, "buSri", ObjectOf(buSri));

            // In the order of warung.place in Texts.txt.
            var waiting = new[] { new Vector3(11.8f, 0f, 3.2f), new Vector3(27.6f, 0f, 3.3f), new Vector3(-28.6f, 0f, 3.3f) };
            var shirts = new[] { Colour("Flower red", 0.85f, 0.2f, 0.22f), Colour("Accent", 0.15f, 0.55f, 0.65f), Colour("Towel", 0.35f, 0.65f, 0.85f) };
            for (int i = 0; i < HotelGame.OrderPlaces; i++)
            {
                Transform place = b.Group("Order place " + (i + 1), null, waiting[i], 180f);
                Transform customer = b.Group("Order customer " + (i + 1), place);
                Person(b, customer, "Order customer " + (i + 1), shirts[i]);
                var spot = SceneBuilder.Need<OrderSpot>(ObjectOf(place));
                if (spot != null) spot.Use(i + 1);
                b.Connect(spot, "director", director);
                b.Connect(spot, "customer", ObjectOf(customer));
            }

            Transform house = b.Group("Pak RT house", null, new Vector3(13f, 0f, 7f));
            StayInSight(house);
            b.Box("House walls", house, Vector3.zero, new Vector3(6f, 2.8f, 6f), wall);
            b.Box("House roof", house, new Vector3(0f, 2.8f, 0f), new Vector3(6.8f, 0.25f, 6.8f), roof);
            b.Box("House roof top", house, new Vector3(0f, 3.05f, 0f), new Vector3(4.2f, 0.6f, 4.2f), roof);
            HouseLooks(b, house);

            Transform pakRt = b.Group("Pak RT", null, new Vector3(2f, 0f, 3f), 180f);
            Person(b, pakRt, "Pak RT", Colour("Pak RT white shirt", 0.95f, 0.94f, 0.9f));
            GameObject pakRtObject = ObjectOf(pakRt);
            b.Connect(SceneBuilder.Need<PakRtSpot>(pakRtObject), "director", director);
            if (pakRtObject != null && pakRtObject.GetComponent<CapsuleCollider>() == null)
            {
                var body = SceneBuilder.Need<CapsuleCollider>(pakRtObject);
                body.center = new Vector3(0f, 0.9f, 0f);
                body.height = 1.8f;
                body.radius = 0.3f;
            }
        }

        /// <summary>An arrow made of two boxes. It has no colliders, and it is bright at night too.</summary>
        private static void BuildGoalArrow(SceneBuilder b, HotelDirector director)
        {
            Transform holder = b.Group("Goal arrow");
            Transform arrow = b.Group("Goal arrow shape", holder);
            Material bright = Colour("Goal arrow", 1f, 0.8f, 0.15f, "Unlit");
            b.Shape("Goal arrow stem", arrow, PrimitiveType.Cube, new Vector3(0f, 0.45f, 0f), new Vector3(0.2f, 0.5f, 0.12f), bright, false);
            b.Shape("Goal arrow head", arrow, PrimitiveType.Cube, Vector3.zero, new Vector3(0.42f, 0.42f, 0.12f), bright, false, new Vector3(0f, 0f, 45f));

            var goal = SceneBuilder.Need<GoalArrow>(ObjectOf(holder));
            b.Connect(goal, "director", director);
            b.Connect(goal, "arrow", ObjectOf(arrow));
            b.Connect(goal, "land", TransformOf("Tidy land spot"));
            b.Connect(goal, "firstRoom", TransformOf("Kamar 1 spot"));
            // Higher than the others, so the arrow stays above the business sign.
            b.Connect(goal, "gate", b.Group("Point gate arrow", null, new Vector3(0f, 1.4f, 4f)));
            b.Connect(goal, "reception", TransformOf("Reception spot"));
            b.Connect(goal, "laundry", TransformOf("Storage spot"));
            b.Connect(goal, "customers", Enumerable.Range(1, HotelGame.OrderPlaces).Select(number => (Object)TransformOf("Order place " + number)).ToArray());
        }

        /// <summary>An object made earlier in this run, or null if it isn't there or is switched off.</summary>
        private static Transform TransformOf(string id)
        {
            GameObject found = GameObject.Find(id);
            return found != null ? found.transform : null;
        }

        /// <summary>Where people come from and go to, on the road of earth past the invisible walls. The owner can't get closer than ten metres.</summary>
        private static Transform StreetPoint(SceneBuilder b, Transform points, string id, int side)
        {
            Transform point = b.Group(id, points, new Vector3(40f * side, 0f, 2.1f), side < 0 ? 270f : 90f);
            SceneBuilder.Need<StreetEnd>(ObjectOf(point));
            return point;
        }

        private static void BuildGuests(SceneBuilder b, HotelDirector director, Transform owner)
        {
            // Places guests walk to. Each one faces the way a guest should turn on arrival.
            Transform points = b.Group("Guest points");
            Transform arrival = StreetPoint(b, points, "Point arrival", 1);
            Transform table = b.Group("Point table", points, new Vector3(4.5f, 0f, 5.5f));
            Transform door1 = b.Group("Point door 1", points, new Vector3(-4f, 0f, 10.4f));
            Transform door2 = b.Group("Point door 2", points, new Vector3(0f, 0f, 10.4f));
            Transform door3 = b.Group("Point door 3", points, new Vector3(-8f, 0f, 10.4f));
            Transform door4 = b.Group("Point door 4", points, new Vector3(-12f, 0f, 10.4f));
            Transform door5 = b.Group("Point door 5", points, new Vector3(-4f, Floors.Height, 10.4f));
            Transform door6 = b.Group("Point door 6", points, new Vector3(0f, Floors.Height, 10.4f));
            Transform door7 = b.Group("Point door 7", points, new Vector3(-8f, Floors.Height, 10.4f));
            Transform door8 = b.Group("Point door 8", points, new Vector3(-12f, Floors.Height, 10.4f));

            GameObject guest = b.Ensure("Guest", null, CreateGuest, item => SceneBuilder.Place(item, new Vector3(19f, 0f, 0f)));
            Person(b, guest != null ? guest.transform : null, "Guest", Colour("Guest shirt 1", 0.85f, 0.45f, 0.3f));
            var actor = SceneBuilder.Need<GuestActor>(guest);
            Transform shirt = guest != null ? guest.transform.Find("Guest body") : null;
            b.Connect(actor, "shirt", shirt != null ? shirt.GetComponent<Renderer>() : null);
            b.Connect(actor, "shirtChoices", GuestShirts);

            var walkable = SceneBuilder.Need<RuntimeNavMesh>(director != null ? director.gameObject : null);
            // The owner and every vehicle. Otherwise a room built while one drives past leaves a hole in the street.
            b.Connect(walkable, "ignored", owner, b.Group("Deliveries"), b.Group("Animals and traffic"));
            b.Connect(walkable, "onlyForOwner", TransformOf("Edge west"), TransformOf("Edge east"));
            b.Connect(SceneBuilder.Need<QuietStreet>(director != null ? director.gameObject : null), "director", director);
            b.Connect(director, "walkableArea", walkable);
            b.Connect(director, "guestTemplate", actor);
            b.Connect(director, "arrivalPoint", arrival);
            b.Connect(director, "tablePoint", table);
            b.Connect(director, "doorPoints", door1, door2, door3, door4, door5, door6, door7, door8);

            b.Connect(SceneBuilder.Need<ChatSpot>(guest), "director", director);
            b.Connect(SceneBuilder.Need<InviteSpot>(guest), "director", director);
            var street = SceneBuilder.Need<StreetLife>(director != null ? director.gameObject : null);
            b.Connect(street, "director", director);
            b.Connect(street, "ends", StreetPoint(b, points, "Point street west", -1), StreetPoint(b, points, "Point street east", 1));
            BuildShelter(b, director, TransformOf("Point street west"), TransformOf("Point street east"));
            BuildGatherings(b, director, TransformOf("Point street west"), TransformOf("Point street east"));
            BuildHandThings(b);
            Transform toilet = b.Group("Point toilet", points, ToiletPlace + new Vector3(1.95f, 0f, -0.1f), 270f);
            Transform sink = b.Group("Point toilet inside", points, ToiletPlace + new Vector3(0.6f, 0f, 0.05f));
            Transform yard1 = b.Group("Point yard 1", points, new Vector3(0.7f, 0f, 8.2f), 200f);
            Transform yard2 = b.Group("Point yard 2", points, new Vector3(-2.6f, 0f, 7f), 90f);
            Transform verge = b.Group("Point street", points, new Vector3(8.5f, 0f, 2.6f), 220f);
            Transform warung = b.Group("Point warung", points, new Vector3(-12.2f, 0f, 3.1f));
            var life = SceneBuilder.Need<GuestLife>(director != null ? director.gameObject : null);
            b.Connect(life, "director", director);
            b.Connect(life, "gathering", director != null ? director.GetComponent<StreetGathering>() : null);
            b.Connect(life, "insides", Enumerable.Range(1, RoomPlan.Count).Select(number => b.Find("Kamar " + number)).Where(item => item != null)
                .Select(item => (Object)item.GetComponent<RoomGuest>()).ToArray());
            b.Connect(life, "doors", door1, door2, door3, door4, door5, door6, door7, door8);
            b.Connect(life, "toiletDoor", toilet);
            if (RoomModel(BathroomFile) != null) b.Connect(life, "toiletInside", sink);
            GameObject bathroom = b.Find("Toilet");
            if (bathroom != null && bathroom.TryGetComponent(out BathroomFixtures fixtures))
            {
                b.Connect(life, "bathroom", fixtures);
                b.Connect(life, "toiletPlace", b.Group("Point toilet seat", points, ToiletPlace + new Vector3(0.17f, 0f, 0f), 180f));
                b.Connect(life, "showerPlace", b.Group("Point toilet shower", points, ToiletPlace + new Vector3(-0.7f, 0f, 0.8f), 180f));
            }
            GameObject guestModel = b.Find("Guest model");
            MeshFilter manSits = CharacterFile(SittingFile), womanSits = CharacterFile(WomanFile(SittingFile));
            if (guestModel != null && guestModel.TryGetComponent(out GuestLook guestLook) && manSits != null && womanSits != null)
            {
                b.Replace(guestLook, "manSitting", BodyMesh(SittingFile));
                b.Replace(guestLook, "womanSitting", BodyMesh(WomanFile(SittingFile)));
            }
            b.Connect(life, "airPlaces", yard1, yard2, verge);
            b.Connect(life, "warung", warung);
            b.Connect(life, "town", arrival);
            b.Connect(director, "guestLife", life);
        }

        /// <summary>The receptionist and the technician. They look like guests until they get their own models.</summary>
        private static void BuildTeam(SceneBuilder b, HotelDirector director)
        {
            Transform team = b.Group("Team");
            Transform receptionist = b.Group("Receptionist", team, new Vector3(5f, 0f, 7.15f), 180f);
            Person(b, receptionist, "Receptionist", Colour("Receptionist shirt", 0.55f, 0.16f, 0.22f));
            Transform technician = b.Group("Technician", team, new Vector3(-3.2f, 0f, 10.4f));
            Person(b, technician, "Technician", Colour("Technician shirt", 0.2f, 0.32f, 0.55f), Colour("Technician cap", 0.95f, 0.65f, 0.12f));
            b.Shape("Technician toolbox", technician, PrimitiveType.Cube, new Vector3(0.42f, 0.14f, 0.1f), new Vector3(0.24f, 0.26f, 0.44f), Colour("Technician cap", 0.95f, 0.65f, 0.12f), false);

            var view = SceneBuilder.Need<TeamView>(ObjectOf(team));
            b.Connect(view, "director", director);
            b.Connect(view, "receptionist", ObjectOf(receptionist));
            GameObject batik = b.Find("Receptionist model");
            GameObject uniform = batik == null ? null : CharacterModel(b, receptionist, "Receptionist", UniformFile, Clothes(UniformFile, UniformFile + "_Palette"), "Receptionist uniform model");
            if (uniform != null)
            {
                b.Connect(view, "batik", batik);
                b.Connect(view, "uniform", uniform);
            }
            b.Connect(view, "technician", technician);
            b.Connect(view, "doors", Enumerable.Range(1, RoomPlan.Count).Select(number => (Object)TransformOf("Point Sari room " + number)).ToArray());
        }

        /// <summary>Sari and her corner with a broom and a bucket, against the east fence. She looks like a guest until she gets her own model.</summary>
        private static void BuildCleaner(SceneBuilder b, HotelDirector director)
        {
            Transform place = b.Group("Sari place", null, new Vector3(6f, 0f, 8f));
            Transform corner = b.Group("Sari corner", place);
            b.Shape("Sari broom stick", corner, PrimitiveType.Cylinder, new Vector3(0.72f, 0.75f, 0.5f), new Vector3(0.05f, 0.65f, 0.05f), Colour("Wood", 0.5f, 0.33f, 0.2f), false, new Vector3(0f, 0f, -8f));
            b.Shape("Sari broom brush", corner, PrimitiveType.Cube, new Vector3(0.62f, 0.12f, 0.5f), new Vector3(0.34f, 0.24f, 0.12f), Colour("Warung wall", 0.9f, 0.76f, 0.42f), false);
            b.Shape("Sari bucket", corner, PrimitiveType.Cylinder, new Vector3(0.6f, 0.18f, 0f), new Vector3(0.38f, 0.18f, 0.38f), Colour("Accent", 0.15f, 0.55f, 0.65f), false);

            var spot = SceneBuilder.Need<CleanerSpot>(ObjectOf(place));
            b.Connect(spot, "director", director);
            b.Connect(spot, "corner", ObjectOf(corner));

            Transform points = b.Group("Sari points");
            Transform home = b.Group("Point Sari home", points, new Vector3(-9f, 0f, 1f), 90f);
            Transform waiting = b.Group("Point Sari waiting", points, new Vector3(6f, 0f, 8f), 200f);
            Transform room1 = b.Group("Point Sari room 1", points, new Vector3(-3.1f, 0f, 10.4f));
            Transform room2 = b.Group("Point Sari room 2", points, new Vector3(0.9f, 0f, 10.4f));
            Transform room3 = b.Group("Point Sari room 3", points, new Vector3(-7.1f, 0f, 10.4f));
            Transform room4 = b.Group("Point Sari room 4", points, new Vector3(-11.1f, 0f, 10.4f));
            Transform room5 = b.Group("Point Sari room 5", points, new Vector3(-3.1f, Floors.Height, 10.4f));
            Transform room6 = b.Group("Point Sari room 6", points, new Vector3(0.9f, Floors.Height, 10.4f));
            Transform room7 = b.Group("Point Sari room 7", points, new Vector3(-7.1f, Floors.Height, 10.4f));
            Transform room8 = b.Group("Point Sari room 8", points, new Vector3(-11.1f, Floors.Height, 10.4f));

            // Behind each pile, so the leaves stay visible.
            Transform leaves1 = b.Group("Point Sari leaves 1", points, new Vector3(-1.5f, 0f, 7.9f), 180f);
            Transform leaves2 = b.Group("Point Sari leaves 2", points, new Vector3(0.9f, 0f, 7.5f), 180f);
            Transform leaves3 = b.Group("Point Sari leaves 3", points, new Vector3(-3.7f, 0f, 8.3f), 180f);

            GameObject sari = b.Ensure("Sari", null, CreateGuest, item => SceneBuilder.Place(item, new Vector3(-9f, 0f, 1f)));
            Person(b, sari != null ? sari.transform : null, "Sari", Colour("Sari shirt", 0.2f, 0.62f, 0.62f), Colour("Sari headscarf", 0.93f, 0.55f, 0.6f));

            var view = SceneBuilder.Need<CleanerView>(ObjectOf(place));
            b.Connect(view, "director", director);
            b.Connect(view, "body", SceneBuilder.Need<GuestActor>(sari));
            b.Connect(view, "home", home);
            b.Connect(view, "waitingPlace", waiting);
            b.Connect(view, "roomPlaces", room1, room2, room3, room4, room5, room6, room7, room8);
            b.Connect(view, "rooms", Enumerable.Range(1, 8).Select(number => (Object)b.Find("Kamar " + number).transform).ToArray());
            b.Connect(view, "leafPlaces", leaves1, leaves2, leaves3);
        }

        /// <summary>
        /// A motorbike, a truck and a small car, which drive east on the near side of the street and stop just before the gate,
        /// and the place at the gate for the boxes. The vehicles are solid for the owner, and guests walk around them.
        /// </summary>
        private static void BuildDeliveries(SceneBuilder b, HotelDirector director)
        {
            Transform place = b.Group("Deliveries");
            Transform start = b.Group("Point delivery start", place, new Vector3(-28f, 0f, 1.6f));
            Transform gate = b.Group("Point delivery gate", place, new Vector3(-3.4f, 0f, 1.6f));
            Transform end = b.Group("Point delivery end", place, new Vector3(28f, 0f, 1.6f));

            Transform motorbike = Motorbike(b, place, start.localPosition);
            Transform truck = b.Group("Delivery truck", place, start.localPosition);
            DeliveryTruck(b, truck);
            Transform car = b.Group("Delivery car", place, start.localPosition);
            DeliveryCar(b, car);

            var view = SceneBuilder.Need<DeliveryView>(ObjectOf(place));
            b.Connect(view, "director", director);
            b.Connect(view, "vehicles", motorbike, truck, car);
            b.Connect(view, "others", Of(b.Find("Sari")));
            Transform[] vehicles = { motorbike, truck, car };
            for (int i = 0; i < vehicles.Length; i++) MakeSolid(b, vehicles[i], DeliveryView.SizeOf(i));
            b.Connect(view, "start", start);
            b.Connect(view, "gate", gate);
            b.Connect(view, "end", end);

            Transform spot = b.Group("Box spot", place, new Vector3(-1f, 0f, 2.9f));
            Material carton = Colour("Carton", 0.76f, 0.58f, 0.36f);
            var boxes = new Object[]
            {
                b.Box("Delivered box 1", spot, new Vector3(-0.25f, 0f, 0f), new Vector3(0.5f, 0.42f, 0.45f), carton, false),
                b.Box("Delivered box 2", spot, new Vector3(0.32f, 0f, 0.05f), new Vector3(0.45f, 0.36f, 0.4f), carton, false),
                b.Box("Delivered box 3", spot, new Vector3(-0.1f, 0.42f, 0.02f), new Vector3(0.42f, 0.34f, 0.38f), carton, false)
            };
            var action = SceneBuilder.Need<BoxSpot>(ObjectOf(spot));
            b.Connect(action, "director", director);
            b.Connect(action, "boxes", boxes);
        }

        /// <summary>A courier on a motorbike with a box on the back. The front points west.</summary>
        private static Transform Motorbike(SceneBuilder b, Transform parent, Vector3 position)
        {
            const string id = "Delivery motorbike";
            Transform bike = b.Group(id, parent, position);
            Material red = Colour("Roof", 0.71f, 0.34f, 0.23f);
            DeliveryMotorbike(b, bike);
            // Lower than someone who stands, so the rider seems to sit.
            Transform rider = b.Group(id + " rider", bike, new Vector3(0f, 0.12f, 0f), 270f);
            Person(b, rider, id + " rider", Colour("Guest shirt 4", 0.35f, 0.6f, 0.4f), red);
            return bike;
        }

        private static GameObject CreateGuest()
        {
            var guest = new GameObject();
            guest.SetActive(false);
            var agent = guest.AddComponent<NavMeshAgent>();
            agent.radius = 0.3f;
            agent.height = 1.8f;
            agent.speed = 2f;
            agent.angularSpeed = 480f;
            agent.acceleration = 12f;
            return guest;
        }

        /// <summary>Invisible walls that keep the owner on the street, up to 9 metres past its gateways, on the plot and on the market.</summary>
        private static void BuildEdges(SceneBuilder b)
        {
            Transform edges = b.Group("Invisible walls");
            Edge(b, edges, "Edge west", new Vector3(-29.8f, 0f, 0f), new Vector3(1f, 3f, 12f));
            Edge(b, edges, "Edge east", new Vector3(29.8f, 0f, 0f), new Vector3(1f, 3f, 12f));
            // The one in the east goes away when the market opens, see AreaGate. Its far walls follow here.
            const float west = KampungShapes.MarketWest, end = KampungShapes.MarketEast + 0.3f, back = KampungShapes.MarketNorth;
            // In the south the lane to the square starts between two walls. AreaGate opens the one in its mouth.
            const float lane = KampungShapes.LaneSide, wide = KampungShapes.SquareSide, top = KampungShapes.SquareNorth, bottom = KampungShapes.SquareSouth;
            Edge(b, edges, "Edge south", new Vector3((-30.3f - lane) * 0.5f, 0f, -3f), new Vector3(30.3f - lane, 3f, 1f));
            Edge(b, edges, "Edge south east", new Vector3((end + 0.5f + lane) * 0.5f, 0f, -3f), new Vector3(end + 0.5f - lane, 3f, 1f));
            Edge(b, edges, "Edge south lane", new Vector3(0f, 0f, -3f), new Vector3(lane * 2f, 3f, 1f));
            foreach (int half in new[] { -1, 1 })
            {
                string name = half < 0 ? "west" : "east";
                Edge(b, edges, "Lane edge " + name, new Vector3(half * (lane + 0.5f), 0f, (top - 3f) * 0.5f), new Vector3(1f, 3f, -3f - top));
                Edge(b, edges, "Square edge north " + name, new Vector3(half * (lane + wide) * 0.5f, 0f, top + 0.5f), new Vector3(wide - lane, 3f, 1f));
                Edge(b, edges, "Square edge " + name, new Vector3(half * (wide + 0.5f), 0f, (top + bottom) * 0.5f), new Vector3(1f, 3f, top - bottom + 2f));
            }
            Edge(b, edges, "Square edge south", new Vector3(0f, 0f, bottom - 0.5f), new Vector3(wide * 2f, 3f, 1f));
            Edge(b, edges, "Market edge road", new Vector3((30.3f + west) * 0.5f, 0f, 4.5f), new Vector3(west - 30.3f, 3f, 1f));
            Edge(b, edges, "Market edge west", new Vector3(west - 0.5f, 0f, (5f + back) * 0.5f), new Vector3(1f, 3f, back - 5f));
            Edge(b, edges, "Market edge north", new Vector3((west + end) * 0.5f, 0f, back + 0.5f), new Vector3(end - west + 2f, 3f, 1f));
            Edge(b, edges, "Market edge east", new Vector3(end + 0.5f, 0f, (back - 3f) * 0.5f), new Vector3(1f, 3f, back + 4f));
            // Between these two on each side is the mouth of the path behind the hotel, which AreaGate opens.
            const float inner = KampungShapes.PathInner, outer = KampungShapes.PathOuter, south = KampungShapes.PathSouth, north = KampungShapes.PathNorth;
            foreach (int side in new[] { -1, 1 })
            {
                string name = side < 0 ? "west" : "east";
                Edge(b, edges, "Edge north " + name, new Vector3(side * (7f + inner) * 0.5f, 0f, 4.5f), new Vector3(inner - 7f, 3f, 1f));
                Edge(b, edges, "Edge north far " + name, new Vector3(side * (outer + 30.3f) * 0.5f, 0f, 4.5f), new Vector3(30.3f - outer, 3f, 1f));
                Edge(b, edges, "Path edge " + name, new Vector3(side * (outer + 0.5f), 0f, (4f + north) * 0.5f + 0.5f), new Vector3(1f, 3f, north - 3f));
                Edge(b, edges, "Path edge inner " + name, new Vector3(side * (inner - 0.5f), 0f, (5f + south) * 0.5f), new Vector3(1f, 3f, south - 5f));
            }
            Edge(b, edges, "Path edge south", new Vector3(0f, 0f, south - 0.5f), new Vector3(inner * 2f, 3f, 1f));
            Edge(b, edges, "Path edge north", new Vector3(0f, 0f, north + 0.5f), new Vector3(outer * 2f, 3f, 1f));
        }

        private static void Edge(SceneBuilder b, Transform parent, string id, Vector3 bottomCentre, Vector3 size)
        {
            Solid(b, id, parent, bottomCentre + Vector3.up * (size.y * 0.5f), size);
        }

        /// <summary>Something that can't be seen but stops people. The position is its middle.</summary>
        private static void Solid(SceneBuilder b, string id, Transform parent, Vector3 centre, Vector3 size, Vector3 rotation = default)
        {
            b.Ensure(id, parent,
                () =>
                {
                    var holder = new GameObject();
                    holder.AddComponent<BoxCollider>();
                    return holder;
                },
                item =>
                {
                    item.transform.localPosition = centre;
                    item.transform.localRotation = Quaternion.Euler(rotation);
                    item.transform.localScale = size;
                });
        }

        private static Transform BuildOwnerAndCamera(SceneBuilder b, HotelDirector director)
        {
            GameObject owner = b.Ensure("Owner", null, CreateOwner, item => SceneBuilder.Place(item, new Vector3(0f, 0.05f, 0f)));
            Transform ownerBody = owner != null ? owner.transform : null;
            Person(b, ownerBody, "Owner", Colour("Accent", 0.15f, 0.55f, 0.65f));

            GameObject view = b.Ensure("Follow camera", null, CreateCamera, item =>
            {
                // Roughly where the camera starts, so the Game view looks right before pressing Play.
                item.transform.localPosition = new Vector3(0f, 8f, -8.7f);
                item.transform.localRotation = Quaternion.Euler(38f, 0f, 0f);
            });

            var config = Data<WalkAndCameraConfig>("WalkAndCameraConfig");
            var ownerScript = SceneBuilder.Need<OwnerController>(owner);
            var followCamera = SceneBuilder.Need<FollowCamera>(view);
            SceneBuilder.Need<ClosedRooms>(view);
            b.Connect(ownerScript, "config", config);
            b.Connect(director, "owner", ownerScript);
            b.Connect(ownerScript, "followCamera", followCamera);
            b.Connect(followCamera, "config", config);
            b.Connect(followCamera, "target", ownerBody);
            GameObject sign = b.Find("Business sign");
            b.Connect(followCamera, "businessSign", sign != null ? sign.GetComponent<HideWhenBlocking>() : null);

            SceneBuilder.Need<OwnerInteractor>(owner);
            SceneBuilder.Need<OwnerBump>(owner);
            BuildOwnerLooks(b, owner, director);
            BuildHands(b, ownerBody, director);
            ScreenGenerator.Build(b, director, ownerScript, followCamera, b.Group("Money popup spot", null, new Vector3(4.5f, 1.8f, 6.5f)),
                SceneBuilder.Need<GoalArrow>(b.Find("Goal arrow")));
            return ownerBody;
        }

        /// <summary>A placeholder body until the partner's character models exist. The cap shows which way it faces.</summary>
        private static void Person(SceneBuilder b, Transform parent, string id, Material shirt, Material cap = null, string pose = GuestFile, float height = 0f)
        {
            b.Shape(id + " body", parent, PrimitiveType.Capsule, new Vector3(0f, 0.7f, 0f), new Vector3(0.55f, 0.7f, 0.45f), shirt, false);
            b.Shape(id + " head", parent, PrimitiveType.Sphere, new Vector3(0f, 1.55f, 0f), new Vector3(0.42f, 0.46f, 0.42f), Colour("Skin", 0.72f, 0.52f, 0.38f), false);
            b.Shape(id + " cap", parent, PrimitiveType.Cube, new Vector3(0f, 1.72f, 0.1f), new Vector3(0.36f, 0.08f, 0.5f), cap != null ? cap : Colour("Asphalt", 0.35f, 0.35f, 0.37f), false);

            if (CharacterModels.TryGetValue(id, out string file)) CharacterModel(b, parent, id, file, Clothes(file, file + "_Palette"));
            else if (cap == null && id != "Owner") GuestModel(b, parent, id, shirt, pose, id + " model", height);
        }

        /// <summary>Who has a model of their own. Without its file a person keeps the simple shapes.</summary>
        private static readonly Dictionary<string, string> CharacterModels = new Dictionary<string, string>
        {
            { "Sari", "Character_Sari_01" }, { "Bu Sri", "Character_BuSri_01" }, { "Pak RT", "Character_PakRT_01" },
            { "Receptionist", "Character_Dimas_01" }, { "Technician", "Character_PakJoko_01" },
        };

        private const string ModernBedFile = "Furniture_Bed_Modern";
        private const string UniformFile = "Character_Dimas_02"; // The same body as Character_Dimas_01.
        private const string BathroomFile = "Room_Bathroom_01";
        private const string GuestFile = "Character_Guest_01";
        private const string RoomFile = "Character_Guest_01_Room"; // Without the backpack.
        private const string SittingFile = "Character_Guest_01_Sit"; // The origin is the seat.
        private const string SleepingFile = "Character_Guest_01_Sleep"; // The origin is under the head.

        /// <summary>The place of the first woman in GuestShirts. The shirt also decides between the two bodies.</summary>
        private const int FirstWoman = GuestActor.FirstWoman;

        /// <summary>The file with the same pose for a woman.</summary>
        private static string WomanFile(string file) => file.Replace(GuestFile, "Character_Guest_02");

        /// <summary>The shirts that have a matching picture: Character_Guest_01_Look_1 and so on for men, and then the same of 02 for women.</summary>
        private static Material[] GuestShirts => new[]
        {
            Colour("Guest shirt 1", 0.85f, 0.45f, 0.3f), Colour("Guest shirt 2", 0.55f, 0.4f, 0.7f),
            Colour("Guest shirt 3", 0.9f, 0.75f, 0.3f), Colour("Guest shirt 4", 0.35f, 0.6f, 0.4f),
            Colour("Guest shirt 5", 0.18f, 0.55f, 0.53f), Colour("Guest shirt 6", 0.85f, 0.55f, 0.6f),
            Colour("Guest shirt 7", 0.91f, 0.6f, 0.29f), Colour("Guest shirt 8", 0.29f, 0.4f, 0.6f)
        };

        /// <summary>
        /// Everyone without a model of their own looks like Mas Bagus or Mbak Nia, in a jacket that matches the shirt. The file gives the pose.
        /// </summary>
        private static GameObject GuestModel(SceneBuilder b, Transform parent, string id, Material shirt, string file, string modelId, float height = 0f)
        {
            Material[] shirts = GuestShirts;
            Material[] looks = shirts.Select((_, i) =>
            {
                string body = i < FirstWoman ? GuestFile : WomanFile(GuestFile);
                int number = i < FirstWoman ? i + 1 : i - FirstWoman + 1;
                return Clothes(body + " look " + number, body + "_Look_" + number);
            }).ToArray();
            MeshFilter man = CharacterFile(file), woman = CharacterFile(WomanFile(file));
            if (man == null || woman == null || looks.Any(look => look == null)) return null;
            int index = System.Array.IndexOf(shirts, shirt);
            // Other shirts, such as those of the customers who wait for an order, always get the same look.
            if (index < 0) index = id[id.Length - 1] % 2 * FirstWoman + id[id.Length - 1] % 4;
            GameObject model = CharacterModel(b, parent, id, index < FirstWoman ? file : WomanFile(file), looks[index], modelId, height);
            GameObject body = b.Find(id + " body");
            if (model == null || body == null) return model;
            var look = SceneBuilder.Need<GuestLook>(model);
            b.Connect(look, "shirt", body.GetComponent<Renderer>());
            b.Connect(look, "shirts", shirts);
            b.Connect(look, "looks", looks);
            // Scenes built before 26 December have the standing guest here for everyone.
            b.Replace(look, "man", BodyMesh(file));
            b.Replace(look, "woman", BodyMesh(WomanFile(file)));
            return model;
        }

        /// <summary>
        /// Puts a model in place of the simple shapes. The shapes stay, but invisible, because scripts and tests look for them.
        /// </summary>
        private static GameObject CharacterModel(SceneBuilder b, Transform parent, string id, string file, Material clothes, string modelId = null, float height = 0f)
        {
            MeshFilter mesh = CharacterFile(file);
            if (parent == null || mesh == null || clothes == null) return null;
            GameObject model = b.Model(modelId ?? id + " model", parent, Vector3.up * height, BodyMesh(file), new[] { clothes });
            if (model != null) HideShapes(b, id + " body", id + " head", id + " cap");
            return model;
        }

        private static void HideShapes(SceneBuilder b, params string[] ids)
        {
            foreach (string id in ids)
            {
                GameObject shape = b.Find(id);
                if (shape == null || !shape.TryGetComponent(out Renderer renderer) || !renderer.enabled) continue;
                renderer.enabled = false;
                EditorUtility.SetDirty(renderer);
            }
        }

        /// <summary>A material with the picture of a character, or null without that picture.</summary>
        private static Material Clothes(string name, string picture)
        {
            var palette = AssetDatabase.LoadAssetAtPath<Texture>($"{CharacterFolder}/{picture}.png");
            if (palette == null) return null;
            Material clothes = Colour(name + " colours", 1f, 1f, 1f);
            if (clothes.GetTexture("_BaseMap") == null)
            {
                clothes.SetTexture("_BaseMap", palette);
                EditorUtility.SetDirty(clothes);
            }
            return clothes;
        }

        internal static bool HasOwnerModels => OwnerModels.All(file => CharacterFile(file) != null) && OwnerPalette != null;

        private static Texture OwnerPalette => AssetDatabase.LoadAssetAtPath<Texture>(CharacterFolder + "/Character_Owner_Palette.png");

        private static MeshFilter CharacterFile(string file)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{CharacterFolder}/{file}.fbx");
            return model != null ? model.GetComponentInChildren<MeshFilter>() : null;
        }

        /// <summary>Jiliani's girl and boy. Without their files the owner keeps the simple shapes.</summary>
        private static void BuildOwnerLooks(SceneBuilder b, GameObject owner, HotelDirector director)
        {
            if (owner == null || !HasOwnerModels) return;
            // One picture with every colour, so both share one material.
            Material clothes = PictureColours("Owner colours", OwnerPalette);
            // Unity keeps a small gap between a character and the ground, so the shoes stand a little lower than the owner itself.
            var feet = new Vector3(0f, -0.05f, 0f);
            var looks = OwnerModels.Select((file, i) => (Object)b.Model("Owner look model " + (i + 1), owner.transform, feet, CharacterFile(file).sharedMesh, new[] { clothes })).ToArray();
            var view = SceneBuilder.Need<OwnerLookView>(owner);
            b.Connect(view, "director", director);
            b.Connect(view, "looks", looks);
            b.Connect(view, "simpleShapes", b.Find("Owner body"), b.Find("Owner head"), b.Find("Owner cap"));
        }

        /// <summary>Placeholders for everything the owner can carry, in front of the chest and over the left arm.</summary>
        private static void BuildHands(SceneBuilder b, Transform owner, HotelDirector director)
        {
            // Jiliani's owners are smaller than the simple shapes, so they hold things lower and closer.
            Transform hands = b.Group("Owner hands", owner, HasOwnerModels ? new Vector3(0f, 0.68f, 0.4f) : new Vector3(0f, 0.95f, 0.36f));
            var towels = new Object[HotelGame.HandSpace];
            var papers = new Object[HotelGame.HandSpace];
            var dirty = new Object[HotelGame.HandSpace];
            for (int i = 0; i < HotelGame.HandSpace; i++)
            {
                towels[i] = b.Box("Carried towel " + (i + 1), hands, new Vector3(0.1f, i * 0.1f, 0f), new Vector3(0.4f, 0.09f, 0.28f), Colour("Towel", 0.35f, 0.65f, 0.85f), false);
                papers[i] = b.Shape("Carried paper " + (i + 1), hands, PrimitiveType.Cylinder, new Vector3(-0.22f, 0.1f + i * 0.17f, 0f), new Vector3(0.18f, 0.08f, 0.18f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
                dirty[i] = b.Shape("Carried dirty sheet " + (i + 1), hands, PrimitiveType.Sphere, new Vector3(-0.42f, 0.05f + i * 0.13f, -0.24f), new Vector3(0.36f, 0.24f, 0.44f), Colour("Rubbish", 0.4f, 0.36f, 0.25f), false);
            }
            var view = SceneBuilder.Need<HandsView>(ObjectOf(hands));
            b.Connect(view, "director", director);
            b.Connect(view, "towels", towels);
            b.Connect(view, "papers", papers);
            b.Connect(view, "dirtySheets", dirty);
            b.Connect(view, "order", b.Box("Carried order", hands, new Vector3(0.44f, -0.2f, -0.24f), new Vector3(0.24f, 0.3f, 0.2f), Colour("Bag", 0.92f, 0.35f, 0.3f), false));
        }

        private static GameObject ObjectOf(Transform item) => item != null ? item.gameObject : null;

        private static Transform Of(GameObject item) => item != null ? item.transform : null;

        private static GameObject CreateOwner()
        {
            var owner = new GameObject();
            var body = owner.AddComponent<CharacterController>();
            body.center = new Vector3(0f, 0.9f, 0f);
            body.height = 1.75f;
            body.radius = 0.3f;
            body.stepOffset = 0.3f;
            return owner;
        }

        private static GameObject CreateCamera()
        {
            var holder = new GameObject { tag = "MainCamera" };
            var camera = holder.AddComponent<Camera>();
            camera.fieldOfView = 40f;
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 120f;
            holder.AddComponent<AudioListener>();
            return holder;
        }

        // Existing materials and data are only loaded, so colours and prices changed by hand stay.

        /// <param name="shader">Only for something that isn't lit like the rest, such as "Unlit" for a lamp that is on.</param>
        private static Material Colour(string name, float r, float g, float b, string shader = null)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            EnsureFolder(MaterialFolder);
            material = new Material(shader == null ? UsualShader() : Shader.Find("Universal Render Pipeline/" + shader));
            material.SetColor("_BaseColor", new Color(r, g, b));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        /// <summary>A material that takes its colours from a picture.</summary>
        private static Material PictureColours(string name, Texture picture)
        {
            Material material = Colour(name, 1f, 1f, 1f);
            if (material.GetTexture("_BaseMap") == null)
            {
                material.SetTexture("_BaseMap", picture);
                EditorUtility.SetDirty(material);
            }
            return material;
        }

        internal static T Data<T>(string name) where T : ScriptableObject
        {
            string path = $"{DataFolder}/{name}.asset";
            var data = AssetDatabase.LoadAssetAtPath<T>(path);
            if (data != null) return data;

            EnsureFolder(DataFolder);
            data = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(data, path);
            return data;
        }

        private static void EnsureFolder(string path)
        {
            path = path.Replace('\\', '/');
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
