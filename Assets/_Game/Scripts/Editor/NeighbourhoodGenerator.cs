using System.IO;
using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Builds the street, the empty plot and the neighbours from simple shapes, following
    /// the layout in docs/V0_1_SPEC.md. It is safe to run again: see SceneBuilder for how it protects changes made by hand.
    /// </summary>
    public static class NeighbourhoodGenerator
    {
        public const string ScenePath = "Assets/_Game/Scenes/Neighbourhood.unity";
        private const string MaterialFolder = "Assets/_Game/Art/Placeholder";
        private const string DataFolder = "Assets/_Game/Data";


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
            BuildGroundAndLight(builder);
            BuildStreet(builder);
            BuildPlot(builder);
            BuildNeighbours(builder);
            BuildEdges(builder);
            BuildOwnerAndCamera(builder);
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

        private static void BuildGroundAndLight(SceneBuilder b)
        {
            b.Box("Ground", null, new Vector3(0f, -1f, 0f), new Vector3(140f, 1f, 140f), Colour("Ground", 0.45f, 0.55f, 0.35f));
            b.Ensure("Sun", null,
                () =>
                {
                    var holder = new GameObject();
                    var sun = holder.AddComponent<Light>();
                    sun.type = LightType.Directional;
                    sun.intensity = 1.2f;
                    sun.shadows = LightShadows.Hard;
                    return holder;
                },
                item => item.transform.localRotation = Quaternion.Euler(50f, 30f, 0f));
        }

        private static void BuildStreet(SceneBuilder b)
        {
            Transform street = b.Group("Street");
            // Thin slabs without colliders: the owner walks on the ground just below them.
            b.Box("Asphalt", street, Vector3.zero, new Vector3(60f, 0.02f, 5f), Colour("Asphalt", 0.35f, 0.35f, 0.37f), false);
            b.Box("Verge", street, new Vector3(0f, 0f, 3.25f), new Vector3(60f, 0.03f, 1.5f), Colour("Path", 0.6f, 0.58f, 0.55f), false);
            Gapura(b, street, "Gapura west", -19f);
            Gapura(b, street, "Gapura east", 19f);
            for (int i = 0; i < 8; i++)
            {
                b.Shape("Bush " + (i + 1), street, PrimitiveType.Sphere, new Vector3(-17.5f + i * 5f, 0.2f, -3.8f),
                    new Vector3(1.1f, 0.8f, 0.9f), Colour("Leaves", 0.25f, 0.45f, 0.22f), false);
            }
        }

        /// <summary>The gateway at each end of a kampung street. Guests walk through the middle.</summary>
        private static void Gapura(SceneBuilder b, Transform parent, string id, float x)
        {
            Material brick = Colour("Brick", 0.66f, 0.33f, 0.24f);
            Transform gate = b.Group(id, parent, new Vector3(x, 0f, 0f));
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(gate));
            b.Box(id + " south post", gate, new Vector3(0f, 0f, -2.9f), new Vector3(0.7f, 3.4f, 0.7f), brick);
            b.Box(id + " north post", gate, new Vector3(0f, 0f, 2.9f), new Vector3(0.7f, 3.4f, 0.7f), brick);
            b.Box(id + " beam", gate, new Vector3(0f, 3.4f, 0f), new Vector3(0.8f, 0.4f, 7f), brick);
        }

        private static void BuildPlot(SceneBuilder b)
        {
            Material fence = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material weeds = Colour("Weeds", 0.42f, 0.5f, 0.18f);
            Material rubbish = Colour("Rubbish", 0.4f, 0.36f, 0.25f);

            Transform plot = b.Group("Plot");
            b.Box("Plot soil", plot, new Vector3(0f, 0f, 9.5f), new Vector3(14f, 0.02f, 11f), Colour("Soil", 0.6f, 0.48f, 0.34f), false);
            // The 3 metre opening in the front is the gate.
            b.Box("Fence front west", plot, new Vector3(-4.25f, 0f, 4f), new Vector3(5.5f, 0.9f, 0.12f), fence);
            b.Box("Fence front east", plot, new Vector3(4.25f, 0f, 4f), new Vector3(5.5f, 0.9f, 0.12f), fence);
            b.Box("Fence west", plot, new Vector3(-7f, 0f, 9.5f), new Vector3(0.12f, 0.9f, 11f), fence);
            b.Box("Fence east", plot, new Vector3(7f, 0f, 9.5f), new Vector3(0.12f, 0.9f, 11f), fence);
            b.Box("Fence back", plot, new Vector3(0f, 0f, 15f), new Vector3(14f, 0.9f, 0.12f), fence);

            // Disappears when the player buys the land.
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

            Transform sale = b.Group("Sale sign", plot, new Vector3(-2.6f, 0f, 3.7f));
            b.Box("Sale sign post", sale, Vector3.zero, new Vector3(0.12f, 1.2f, 0.12f), fence, false);
            b.Box("Sale sign board", sale, new Vector3(0f, 1.1f, 0f), new Vector3(2f, 0.9f, 0.08f), Colour("Sheet", 0.93f, 0.92f, 0.88f), false);
            Transform face = b.Group("Sale sign face", sale, new Vector3(0f, 1.55f, -0.06f));
            ScreenGenerator.SignText(b, "Sale sign text", face, new Vector2(1.9f, 0.85f), "TANAH\nDIJUAL", 0.34f);
        }

        private static void BuildNeighbours(SceneBuilder b)
        {
            Material wall = Colour("Wall", 0.72f, 0.82f, 0.76f);
            Material roof = Colour("Roof", 0.62f, 0.29f, 0.2f);
            Material wood = Colour("Wood", 0.5f, 0.33f, 0.2f);
            Material accent = Colour("Accent", 0.15f, 0.55f, 0.65f);

            Transform warung = b.Group("Warung Bu Sri", null, new Vector3(-13f, 0f, 6f));
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(warung));
            b.Box("Warung walls", warung, new Vector3(0f, 0f, 0.4f), new Vector3(6f, 2.6f, 3.2f), Colour("Warung wall", 0.9f, 0.76f, 0.42f));
            b.Box("Warung roof", warung, new Vector3(0f, 2.6f, 0f), new Vector3(6.6f, 0.2f, 4.4f), roof);
            b.Box("Warung counter", warung, new Vector3(0f, 0f, -1.5f), new Vector3(3.4f, 1f, 0.6f), wood);
            b.Box("Warung board", warung, new Vector3(0f, 2.8f, -2.1f), new Vector3(4.4f, 0.8f, 0.08f), accent);
            Transform warungFace = b.Group("Warung board face", warung, new Vector3(0f, 3.2f, -2.16f));
            ScreenGenerator.SignText(b, "Warung text", warungFace, new Vector2(4.3f, 0.75f), "WARUNG BU SRI", 0.45f);

            Transform house = b.Group("Pak RT house", null, new Vector3(13f, 0f, 7f));
            SceneBuilder.Need<HideWhenBlocking>(ObjectOf(house));
            b.Box("House walls", house, Vector3.zero, new Vector3(6f, 2.8f, 6f), wall);
            b.Box("House roof", house, new Vector3(0f, 2.8f, 0f), new Vector3(6.8f, 0.25f, 6.8f), roof);
            b.Box("House roof top", house, new Vector3(0f, 3.05f, 0f), new Vector3(4.2f, 0.6f, 4.2f), roof);
            b.Box("House door", house, new Vector3(-1.2f, 0f, -3.02f), new Vector3(1f, 2.1f, 0.06f), wood, false);
            b.Box("House window", house, new Vector3(1.2f, 1f, -3.02f), new Vector3(1.4f, 1f, 0.06f), accent, false);

            Transform pakRt = b.Group("Pak RT", null, new Vector3(2f, 0f, 3f), 180f);
            Person(b, pakRt, "Pak RT", Colour("Pak RT shirt", 0.55f, 0.35f, 0.2f));
            GameObject pakRtObject = ObjectOf(pakRt);
            if (pakRtObject != null && pakRtObject.GetComponent<CapsuleCollider>() == null)
            {
                var body = SceneBuilder.Need<CapsuleCollider>(pakRtObject);
                body.center = new Vector3(0f, 0.9f, 0f);
                body.height = 1.8f;
                body.radius = 0.3f;
            }
        }

        /// <summary>Invisible walls that keep the owner on the street and the plot.</summary>
        private static void BuildEdges(SceneBuilder b)
        {
            Transform edges = b.Group("Invisible walls");
            Edge(b, edges, "Edge west", new Vector3(-20.5f, 0f, 0f), new Vector3(1f, 3f, 12f));
            Edge(b, edges, "Edge east", new Vector3(20.5f, 0f, 0f), new Vector3(1f, 3f, 12f));
            Edge(b, edges, "Edge south", new Vector3(0f, 0f, -3f), new Vector3(42f, 3f, 1f));
            Edge(b, edges, "Edge north west", new Vector3(-13.75f, 0f, 4.5f), new Vector3(13.5f, 3f, 1f));
            Edge(b, edges, "Edge north east", new Vector3(13.75f, 0f, 4.5f), new Vector3(13.5f, 3f, 1f));
        }

        private static void Edge(SceneBuilder b, Transform parent, string id, Vector3 bottomCentre, Vector3 size)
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
                    item.transform.localPosition = bottomCentre + Vector3.up * (size.y * 0.5f);
                    item.transform.localScale = size;
                });
        }

        private static void BuildOwnerAndCamera(SceneBuilder b)
        {
            GameObject owner = b.Ensure("Owner", null, CreateOwner, item => SceneBuilder.Place(item, new Vector3(0f, 0.05f, 0f)));
            Transform ownerBody = owner != null ? owner.transform : null;
            Person(b, ownerBody, "Owner", Colour("Accent", 0.15f, 0.55f, 0.65f));

            GameObject view = b.Ensure("Follow camera", null, CreateCamera, item =>
            {
                // Roughly where the camera starts, so the Game view looks right before pressing Play.
                item.transform.localPosition = new Vector3(0f, 11.1f, -9.9f);
                item.transform.localRotation = Quaternion.Euler(45f, 0f, 0f);
            });

            var config = Data<WalkAndCameraConfig>("WalkAndCameraConfig");
            var ownerScript = SceneBuilder.Need<OwnerController>(owner);
            var followCamera = SceneBuilder.Need<FollowCamera>(view);
            b.Connect(ownerScript, "config", config);
            b.Connect(ownerScript, "followCamera", followCamera);
            b.Connect(followCamera, "config", config);
            b.Connect(followCamera, "target", ownerBody);

            ScreenGenerator.Build(b, ownerScript, followCamera);
        }

        /// <summary>A placeholder body until the partner's character models exist. The cap shows which way it faces.</summary>
        private static void Person(SceneBuilder b, Transform parent, string id, Material shirt)
        {
            b.Shape(id + " body", parent, PrimitiveType.Capsule, new Vector3(0f, 0.7f, 0f), new Vector3(0.55f, 0.7f, 0.45f), shirt, false);
            b.Shape(id + " head", parent, PrimitiveType.Sphere, new Vector3(0f, 1.55f, 0f), new Vector3(0.42f, 0.46f, 0.42f), Colour("Skin", 0.72f, 0.52f, 0.38f), false);
            b.Shape(id + " cap", parent, PrimitiveType.Cube, new Vector3(0f, 1.72f, 0.1f), new Vector3(0.36f, 0.08f, 0.5f), Colour("Asphalt", 0.35f, 0.35f, 0.37f), false);
        }

        private static GameObject ObjectOf(Transform item) => item != null ? item.gameObject : null;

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
