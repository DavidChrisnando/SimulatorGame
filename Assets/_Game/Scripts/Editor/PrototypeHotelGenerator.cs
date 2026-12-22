using System.IO;
using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Builds the prototype hotel from simple shapes in its own scene. It is safe to run
    /// again: see SceneBuilder for how it protects changes made by hand.
    /// </summary>
    public static class PrototypeHotelGenerator
    {
        public const string ScenePath = "Assets/_Game/Scenes/HotelPrototype.unity";
        private const string MaterialFolder = "Assets/_Game/Art/Placeholder";
        private const string DataFolder = "Assets/_Game/Data";

        private const float WallHeight = 3f;
        private const float WallThickness = 0.2f;
        private const float DoorHeight = 2.1f;

        [MenuItem("Hotel Juragan/Build Prototype Hotel")]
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
            BuildSurroundings(builder);
            BuildWalls(builder);
            BuildGame(builder);
            builder.Report();

            Undo.CollapseUndoOperations(undoGroup);
            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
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
            // One flat colour lights the rooms evenly without a slow lighting bake.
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
            var holder = new GameObject("Hotel (generated)");
            Undo.RegisterCreatedObjectUndo(holder, "Build hotel");
            return holder.AddComponent<GeneratedRoot>();
        }

        // Measurements are in metres. The front of the hotel is at z = 0 and the back at z = 8.
        // The lobby is on the left (x from -5 to 1) and the bedroom on the right (x from 1 to 5).

        private static void BuildSurroundings(SceneBuilder b)
        {
            Transform outside = b.Group("Outside");
            // Slightly lower than the hotel floor, so the two surfaces don't flicker.
            b.Box("Ground", outside, new Vector3(0f, -1.05f, 0f), new Vector3(40f, 1f, 40f), Colour("Ground", 0.45f, 0.55f, 0.35f));
            b.Box("Path", outside, new Vector3(-2f, -0.1f, -5.1f), new Vector3(2f, 0.08f, 10f), Colour("Path", 0.6f, 0.58f, 0.55f), false);
            b.Ensure("Sun", outside,
                () =>
                {
                    var holder = new GameObject();
                    var sun = holder.AddComponent<Light>();
                    sun.type = LightType.Directional;
                    sun.intensity = 1f;
                    sun.shadows = LightShadows.Hard;
                    return holder;
                },
                item => item.transform.localRotation = Quaternion.Euler(50f, 30f, 0f));
        }

        private static void BuildWalls(SceneBuilder b)
        {
            Transform building = b.Group("Building");
            Material floor = Colour("Floor", 0.78f, 0.72f, 0.62f);
            Material roof = Colour("Roof", 0.62f, 0.29f, 0.2f);

            b.Box("Floor", building, new Vector3(0f, -0.1f, 4f), new Vector3(10f, 0.1f, 8f), floor);
            b.Box("Roof", building, new Vector3(0f, WallHeight, 4f), new Vector3(11f, 0.2f, 9f), roof);

            WallAlongZ(b, building, "Wall left", -5f, 0f, 8f);
            WallAlongZ(b, building, "Wall right", 5f, 0f, 8f);
            WallAlongX(b, building, "Wall back", 8f, -5f, 5f);

            WallAlongX(b, building, "Wall front left", 0f, -5f, -2.8f);
            WallAlongX(b, building, "Wall front right", 0f, -1.2f, 5f);
            WallAlongX(b, building, "Wall above entrance", 0f, -2.8f, -1.2f, DoorHeight);

            WallAlongZ(b, building, "Wall bedroom front", 1f, 0f, 2.4f);
            WallAlongZ(b, building, "Wall bedroom back", 1f, 3.6f, 8f);
            WallAlongZ(b, building, "Wall above bedroom door", 1f, 2.4f, 3.6f, DoorHeight);

            RoomLight(b, building, "Lobby light", new Vector3(-2f, 2.6f, 4f));
            RoomLight(b, building, "Bedroom light", new Vector3(3f, 2.6f, 4f));
        }

        private static void WallAlongX(SceneBuilder b, Transform parent, string id, float z, float fromX, float toX, float bottom = 0f)
        {
            b.Box(id, parent, new Vector3((fromX + toX) * 0.5f, bottom, z),
                new Vector3(toX - fromX, WallHeight - bottom, WallThickness), Colour("Wall", 0.72f, 0.82f, 0.76f));
        }

        private static void WallAlongZ(SceneBuilder b, Transform parent, string id, float x, float fromZ, float toZ, float bottom = 0f)
        {
            b.Box(id, parent, new Vector3(x, bottom, (fromZ + toZ) * 0.5f),
                new Vector3(WallThickness, WallHeight - bottom, toZ - fromZ), Colour("Wall", 0.72f, 0.82f, 0.76f));
        }

        private static void RoomLight(SceneBuilder b, Transform parent, string id, Vector3 position)
        {
            b.Ensure(id, parent,
                () =>
                {
                    var holder = new GameObject();
                    var bulb = holder.AddComponent<Light>();
                    // Shines down only. A light that shines in all directions burns a bright patch into the ceiling.
                    bulb.type = LightType.Spot;
                    bulb.spotAngle = 150f;
                    bulb.innerSpotAngle = 60f;
                    bulb.range = 8f;
                    bulb.intensity = 4f;
                    bulb.color = new Color(1f, 0.93f, 0.8f);
                    bulb.shadows = LightShadows.None;
                    return holder;
                },
                item =>
                {
                    item.transform.localPosition = position;
                    item.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                });
        }

        private static void BuildGame(SceneBuilder b)
        {
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material white = Colour("Sheet", 0.93f, 0.92f, 0.88f);
            Material rubbish = Colour("Rubbish", 0.4f, 0.36f, 0.25f);
            Material metal = Colour("Metal", 0.55f, 0.57f, 0.6f);
            Material accent = Colour("Accent", 0.15f, 0.55f, 0.65f);
            Material skin = Colour("Skin", 0.72f, 0.52f, 0.38f);

            // Places the guest walks to. They face the way the guest should turn on arrival.
            Transform points = b.Group("Guest points");
            Transform outsidePoint = b.Group("Point outside", points, new Vector3(-2f, 0f, -9f));
            Transform receptionPoint = b.Group("Point reception", points, new Vector3(-2f, 0f, 4.3f));
            Transform roomPoint = b.Group("Point bedroom", points, new Vector3(2.4f, 0f, 6f), 180f);

            Transform reception = b.Group("Reception");
            GameObject desk = b.Box("Reception desk", reception, new Vector3(-2f, 0f, 5.5f), new Vector3(2.4f, 1.1f, 0.7f), wood);
            GameObject board = b.Box("Upgrade board", reception, new Vector3(-4f, 1.1f, 7.85f), new Vector3(1.4f, 1f, 0.08f), accent);

            Transform bedroom = b.Group("Bedroom 1");
            GameObject bed = b.Box("Bed", bedroom, new Vector3(3.9f, 0f, 6.6f), new Vector3(1.5f, 0.5f, 2.1f), wood);
            Transform cleanLook = b.Group("Clean look", bedroom);
            b.Box("Tidy sheet", cleanLook, new Vector3(3.9f, 0.5f, 6.4f), new Vector3(1.4f, 0.08f, 1.6f), white, false);
            b.Box("Tidy pillow", cleanLook, new Vector3(3.9f, 0.5f, 7.35f), new Vector3(0.8f, 0.15f, 0.4f), white, false);
            Transform dirtyLook = b.Group("Dirty look", bedroom);
            b.Shape("Messy sheet", dirtyLook, PrimitiveType.Cube, new Vector3(3.7f, 0.55f, 6.3f), new Vector3(1.3f, 0.1f, 1.2f), rubbish, false, new Vector3(4f, 25f, 6f));
            b.Shape("Fallen pillow", dirtyLook, PrimitiveType.Cube, new Vector3(2.7f, 0.1f, 7f), new Vector3(0.8f, 0.15f, 0.4f), white, false, new Vector3(0f, 50f, 0f));
            b.Shape("Rubbish 1", dirtyLook, PrimitiveType.Cube, new Vector3(2.9f, 0.08f, 4.9f), new Vector3(0.2f, 0.16f, 0.2f), rubbish, false, new Vector3(0f, 20f, 0f));
            b.Shape("Rubbish 2", dirtyLook, PrimitiveType.Sphere, new Vector3(3.4f, 0.09f, 4.5f), new Vector3(0.18f, 0.18f, 0.18f), white, false);
            GameObject oldFan = Fan(b, bedroom, "Old fan", 0.7f, rubbish, false);
            GameObject newFan = Fan(b, bedroom, "New fan", 1.3f, accent, true);

            GameObject guest = b.Ensure("Guest", null, CreateGuest, item => SceneBuilder.Place(item, new Vector3(-2f, 0f, -9f)));
            Transform guestBody = guest != null ? guest.transform : null;
            b.Shape("Guest body", guestBody, PrimitiveType.Capsule, new Vector3(0f, 0.75f, 0f), new Vector3(0.5f, 0.75f, 0.5f), accent, false);
            b.Shape("Guest head", guestBody, PrimitiveType.Sphere, new Vector3(0f, 1.6f, 0f), new Vector3(0.32f, 0.36f, 0.32f), skin, false);

            // The door turns around its hinge, so the hinge sits at one side of the opening.
            Transform door = b.Group("Bedroom door", null, new Vector3(1f, 0f, 3f));
            Transform hinge = b.Group("Door hinge", door, new Vector3(0f, 0f, -0.58f));
            b.Box("Door panel", hinge, new Vector3(0f, 0.02f, 0.58f), new Vector3(0.06f, DoorHeight - 0.02f, 1.14f), wood);
            b.Shape("Door handle", hinge, PrimitiveType.Sphere, new Vector3(0f, 1f, 1.02f), new Vector3(0.2f, 0.08f, 0.08f), metal, false);

            // The player starts behind the desk, looking at the entrance.
            GameObject player = b.Ensure("Player", null, CreatePlayer, item => SceneBuilder.Place(item, new Vector3(-2f, 0.05f, 6.8f), 180f));
            Transform playerBody = player != null ? player.transform : null;
            GameObject view = b.Ensure("Player camera", playerBody, CreateCamera, item => SceneBuilder.Place(item, new Vector3(0f, 1.6f, 0f)));

            Transform systems = b.Group("Game systems");
            GameObject systemsObject = systems != null ? systems.gameObject : null;
            var director = SceneBuilder.Need<HotelDirector>(systemsObject);
            var guestActor = SceneBuilder.Need<GuestActor>(guest);
            b.Connect(director, "economy", Data<EconomyConfig>("EconomyConfig"));
            b.Connect(director, "dialogue", Data<GuestDialogue>("GuestDialogue"));
            b.Connect(director, "guest", guestActor);
            b.Connect(director, "outsidePoint", outsidePoint);
            b.Connect(director, "receptionPoint", receptionPoint);
            b.Connect(director, "roomPoint", roomPoint);

            b.Connect(SceneBuilder.Need<RuntimeNavMesh>(systemsObject), "ignored", guestBody, playerBody, door);
            b.Connect(SceneBuilder.Need<ServeGuestInteractable>(desk), "director", director);
            b.Connect(SceneBuilder.Need<ServeGuestInteractable>(guest), "director", director);
            b.Connect(SceneBuilder.Need<UpgradeBoard>(board), "director", director);

            var room = SceneBuilder.Need<Bedroom>(bed);
            b.Connect(room, "director", director);
            b.Connect(room, "cleanLook", ObjectOf(cleanLook));
            b.Connect(room, "dirtyLook", ObjectOf(dirtyLook));
            b.Connect(room, "oldFan", oldFan);
            b.Connect(room, "newFan", newFan);

            var doorScript = SceneBuilder.Need<Door>(ObjectOf(door));
            b.Connect(doorScript, "hinge", hinge);
            b.Connect(doorScript, "guest", guestBody);

            var playerScript = SceneBuilder.Need<PlayerController>(player);
            var interactor = SceneBuilder.Need<PlayerInteractor>(view);
            b.Connect(playerScript, "view", view != null ? view.transform : null);
            b.Connect(playerScript, "interactor", interactor);

            PrototypeHudGenerator.Build(b, director, playerScript, interactor);
        }

        private static GameObject ObjectOf(Transform item) => item != null ? item.gameObject : null;

        private static GameObject Fan(SceneBuilder b, Transform parent, string id, float height, Material material, bool works)
        {
            Transform fan = b.Group(id, parent, new Vector3(1.7f, 0f, 7.4f), 150f);
            b.Box(id + " base", fan, Vector3.zero, new Vector3(0.4f, 0.06f, 0.4f), material, false);
            b.Box(id + " pole", fan, Vector3.zero, new Vector3(0.06f, height, 0.06f), material, false);
            Transform blades = b.Group(id + " blades", fan, new Vector3(0f, height, 0.08f));
            b.Shape(id + " blade 1", blades, PrimitiveType.Cube, Vector3.zero, new Vector3(0.55f, 0.12f, 0.02f), material, false);
            b.Shape(id + " blade 2", blades, PrimitiveType.Cube, Vector3.zero, new Vector3(0.12f, 0.55f, 0.02f), material, false);
            // The old fan is broken, so only the new one turns.
            if (works) SceneBuilder.Need<Spin>(ObjectOf(blades));
            return ObjectOf(fan);
        }

        private static GameObject CreateGuest()
        {
            var guest = new GameObject();
            guest.SetActive(false);
            // A trigger lets the player look at the guest without ever being trapped behind them.
            var body = guest.AddComponent<CapsuleCollider>();
            body.isTrigger = true;
            body.center = new Vector3(0f, 0.9f, 0f);
            body.height = 1.8f;
            body.radius = 0.3f;
            var agent = guest.AddComponent<NavMeshAgent>();
            agent.radius = 0.3f;
            agent.height = 1.8f;
            agent.speed = 1.8f;
            agent.angularSpeed = 360f;
            return guest;
        }

        private static GameObject CreatePlayer()
        {
            var player = new GameObject();
            var body = player.AddComponent<CharacterController>();
            body.center = new Vector3(0f, 0.9f, 0f);
            body.height = 1.75f;
            body.radius = 0.25f;
            body.stepOffset = 0.3f;
            return player;
        }

        private static GameObject CreateCamera()
        {
            var holder = new GameObject { tag = "MainCamera" };
            var camera = holder.AddComponent<Camera>();
            camera.fieldOfView = 65f;
            // Close enough that walls don't disappear when the player stands against them.
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 100f;
            holder.AddComponent<AudioListener>();
            return holder;
        }

        // Existing materials and data are only loaded, so colours and prices changed by hand stay.

        private static Material Colour(string name, float r, float g, float b)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            EnsureFolder(MaterialFolder);
            material = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
            material.SetColor("_BaseColor", new Color(r, g, b));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static T Data<T>(string name) where T : ScriptableObject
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
