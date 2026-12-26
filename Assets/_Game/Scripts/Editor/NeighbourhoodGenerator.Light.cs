using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>The game's own shader for almost everything, and the places from where lamps shine.</summary>
    public static partial class NeighbourhoodGenerator
    {
        private const string LightFolder = "Assets/_Game/Art/Lighting";
        private const string UnityShader = "Universal Render Pipeline/Simple Lit"; // What every material had before.
        private const int Rooms = 8;

        private static readonly Color WarmLight = new Color(1f, 0.66f, 0.3f);

        // How strongly each kind of ground or wall shows its soft marks: patches, grass, plaster and soil, and then slow waves.
        // What isn't here stays smooth. Change it on the material itself, because Build Neighbourhood sets it only once.
        private static readonly Dictionary<string, (Vector4 marks, float waves)> Surfaces = new Dictionary<string, (Vector4, float)>
        {
            { "Ground", (new Vector4(0.12f, 0.42f, 0f, 0f), 0.16f) },
            { "Parking grass", (new Vector4(0.12f, 0.42f, 0f, 0f), 0.1f) },
            { "Leaves", (new Vector4(0.2f, 0.35f, 0f, 0f), 0f) },
            { "Soil", (new Vector4(0.1f, 0f, 0.06f, 0.38f), 0.12f) },
            { "Path", (new Vector4(0.12f, 0f, 0.14f, 0.1f), 0.07f) },
            { "Street colours", (new Vector4(0.1f, 0f, 0.12f, 0.08f), 0.05f) },
            { "Asphalt", (new Vector4(0.12f, 0f, 0.16f, 0.22f), 0.08f) },
            { "Paving", (new Vector4(0.14f, 0f, 0.12f, 0f), 0.08f) },
            { "Stone", (new Vector4(0.12f, 0f, 0.14f, 0f), 0.05f) },
            { "Key tiles", (new Vector4(0.08f, 0f, 0.06f, 0f), 0.04f) },
            { "Deck", (new Vector4(0.1f, 0f, 0.16f, 0f), 0.04f) },
            { "Concrete", (new Vector4(0.08f, 0f, 0.1f, 0f), 0.03f) },
            { "Floor", (new Vector4(0.05f, 0f, 0.06f, 0f), 0.03f) },
            { "Wall", (new Vector4(0.07f, 0f, 0.06f, 0f), 0.025f) },
            { "Wall cream", (new Vector4(0.07f, 0f, 0.06f, 0f), 0.025f) },
            { "Wall blue", (new Vector4(0.07f, 0f, 0.06f, 0f), 0.025f) },
            { "Wall pink", (new Vector4(0.07f, 0f, 0.06f, 0f), 0.025f) },
            { "Wall mint", (new Vector4(0.07f, 0f, 0.06f, 0f), 0.025f) },
            { "Warung wall", (new Vector4(0.07f, 0f, 0.06f, 0f), 0.03f) },
            { "Roof", (new Vector4(0.12f, 0f, 0.16f, 0f), 0.05f) },
            { "Brick", (new Vector4(0.12f, 0f, 0.16f, 0f), 0f) },
            { "Wood", (new Vector4(0.1f, 0f, 0.16f, 0f), 0f) },
            { "Dark wood", (new Vector4(0.08f, 0f, 0.14f, 0f), 0f) }
        };

        /// <summary>For new materials. Without the file of the game's own shader they get Unity's.</summary>
        private static Shader UsualShader()
        {
            Shader cozy = CozyShader();
            return cozy != null ? cozy : Shader.Find(UnityShader);
        }

        private static Shader CozyShader() => AssetDatabase.LoadAssetAtPath<Shader>(LightFolder + "/CozyLit.shader");

        /// <summary>
        /// Gives the game's materials its own shader, once. Their colours and pictures stay, because both shaders use the same
        /// names. Materials with any other shader were chosen on purpose, such as lit lamps, and are left alone.
        /// </summary>
        private static void UseCozyLight()
        {
            Shader cozy = CozyShader();
            var marks = AssetDatabase.LoadAssetAtPath<Texture>(LightFolder + "/Cozy surface.png");
            if (cozy == null || marks == null)
            {
                Debug.LogWarning("The shader or the picture for the light is missing in " + LightFolder + ". The materials stay as they are.");
                return;
            }
            int changed = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { MaterialFolder }))
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (material.shader.name == UnityShader) material.shader = cozy;
                if (material.shader != cozy || material.GetTexture("_SurfaceMap") != null) continue; // Done before.

                material.SetTexture("_SurfaceMap", marks);
                if (Surfaces.TryGetValue(material.name, out (Vector4 marks, float waves) surface))
                {
                    material.SetVector("_SurfaceAmount", surface.marks);
                    material.SetFloat("_SurfaceWaves", surface.waves);
                }
                bool isPerson = material.name == "Owner colours" || material.name.StartsWith("Character_");
                if (isPerson) material.SetFloat("_Rim", 0.5f);
                EditorUtility.SetDirty(material);
                changed++;
            }
            if (changed == 0) return;
            AssetDatabase.SaveAssets();
            Debug.Log($"{changed} materials now use the game's own shader, Cozy Lit.");
        }

        /// <summary>From where lamps light their surroundings, and a simple bulb for places that had no lamp yet.</summary>
        private static void BuildLampLights(SceneBuilder b, HotelDirector director, GameObject sun, Transform owner)
        {
            var lights = SceneBuilder.Need<LampLights>(sun);
            b.Connect(lights, "dayLight", sun != null ? sun.GetComponent<DayLight>() : null);
            b.Connect(lights, "owner", owner);

            for (int number = 1; number <= Rooms; number++)
            {
                string room = "Kamar " + number;
                Transform front = Of(b.Find(room + " roof and front"));
                Transform finished = Of(b.Find(room + " finished"));
                if (front == null || finished == null) continue;
                // Under the edge of the roof, above the door. It hides together with the front.
                NightLamps bulb = Bulb(b, director, room + " bulb", front, new Vector3(0f, 2.41f, -2.3f));
                LightFrom(b, room + " bulb light", bulb, finished, new Vector3(0f, 2.15f, -2.65f), WarmLight, 4.6f, 1f, LampLight.Shines.WhileLampShows);
                // While the front is hidden, the light inside the room takes over.
                LightFrom(b, room + " light inside", bulb, finished, new Vector3(0f, 2f, -0.4f), WarmLight, 4.6f, 0.8f, LampLight.Shines.WhileFrontIsOpen);
            }

            Transform reception = Of(b.Find("Reception"));
            if (reception != null)
            {
                NightLamps desk = Bulb(b, director, "Reception lamp", reception, new Vector3(0.7f, 1.02f, 0.15f));
                LightFrom(b, "Reception lamp light", desk, reception, new Vector3(0.6f, 1.6f, -0.2f), WarmLight, 4.2f, 1f, LampLight.Shines.WhileLampShows);
            }

            // Low on the back wall, because the toilet has no ceiling and everyone looks into it from above.
            Transform toilet = Of(b.Find("Toilet"));
            if (toilet != null)
            {
                NightLamps bulb = Bulb(b, director, "Toilet lamp", toilet, new Vector3(0.95f, 1.78f, 1.14f));
                LightFrom(b, "Toilet lamp light", bulb, toilet, new Vector3(0.3f, 1.7f, 0.2f), WarmLight, 3.6f, 0.9f, LampLight.Shines.WhileLampShows);
            }

            // Under the roof of the food cart. It also stands for the lanterns that come later, and reaches the tables.
            Transform cart = Of(b.Find("Restaurant level 1"));
            if (cart != null)
            {
                NightLamps bulb = Bulb(b, director, "Restaurant bulb", cart, new Vector3(0.75f, 2.12f, -0.62f));
                LightFrom(b, "Restaurant bulb light", bulb, cart, new Vector3(0f, 1.95f, -1.5f), new Color(1f, 0.6f, 0.32f), 4.8f, 1.2f, LampLight.Shines.WhileLampShows);
            }

            // Bu Sri keeps a lamp on under her roof, so the street isn't dark on that side.
            Transform warung = Of(b.Find("Warung Bu Sri"));
            if (warung != null)
            {
                NightLamps bulb = Bulb(b, director, "Warung bulb", warung, new Vector3(1.1f, 2.45f, -1.7f));
                LightFrom(b, "Warung bulb light", bulb, warung, new Vector3(0.4f, 2.2f, -2.4f), WarmLight, 4.4f, 1f, LampLight.Shines.WhileLampShows);
            }

            // One light for a whole row of small lamps, because only the twelve nearest ones fit in the picture.
            LightFrom(b, "Sign lamps light", Lamps(b, "Level 3 look"), Of(b.Find("Level 3 look")), new Vector3(0f, 3.1f, -0.5f), new Color(1f, 0.74f, 0.42f), 5f, 1.1f, LampLight.Shines.Always);
            LightFrom(b, "Kamar 1 porch lantern light", Lamps(b, "Kamar 1 porch lantern"), Of(b.Find("Kamar 1 porch lantern")), new Vector3(0.03f, 0f, -0.4f), WarmLight, 3f, 0.5f, LampLight.Shines.WhileLampShows);

            // The three kinds of lamps for the yard: white bulbs, red lanterns and torches.
            var colours = new[] { WarmLight, new Color(1f, 0.52f, 0.3f), new Color(1f, 0.6f, 0.25f) };
            for (int style = 1; style <= colours.Length; style++)
            {
                NightLamps bulbs = Lamps(b, $"Lights {style} bulbs");
                for (int i = 1; b.Find($"Lights {style} lamp {i}") != null; i++)
                {
                    GameObject lamp = b.Find($"Lights {style} lamp {i}");
                    LightFrom(b, lamp.name + " light", bulbs, lamp.transform.parent, lamp.transform.localPosition + Vector3.up * 0.15f, colours[style - 1], 3.2f, 0.9f, LampLight.Shines.WhileLampShows);
                }
            }
        }

        /// <summary>The drops, which are one shape, and the places that stay dry because a roof is above them.</summary>
        private static void BuildRain(SceneBuilder b, HotelDirector director, GameObject sun, Transform owner)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(LightFolder + "/Rain.mat");
            if (material == null)
            {
                Debug.LogWarning($"Rain can't be seen, because {LightFolder}/Rain.mat is missing.");
                return;
            }
            GameObject drops = b.Model("Rain", null, Vector3.zero, RainShape(), new[] { material }, false);
            var look = SceneBuilder.Need<RainLook>(sun);
            b.Connect(look, "director", director);
            b.Connect(look, "dayLight", sun != null ? sun.GetComponent<DayLight>() : null);
            b.Connect(look, "view", Camera.main);
            b.Connect(look, "owner", owner);
            b.Connect(look, "drops", drops != null ? drops.GetComponent<Renderer>() : null);

            // Each one a little below its roof, so the roof itself gets wet.
            for (int number = 1; number <= Rooms; number++)
            {
                string room = "Kamar " + number;
                Cover(b, room, b.Find(room + " finished"), new Vector3(0f, 2.4f, -0.3f), new Vector2(4f, 4.6f));
            }
            Cover(b, "Upper floor", b.Find("Upper floor"), new Vector3(-2f, -0.3f, 12.1f), new Vector2(8f, 5.8f));
            Cover(b, "Long floor", b.Find("Long floor"), new Vector3(-10f, -0.3f, 12.1f), new Vector2(8f, 5.8f));
            Cover(b, "Canopy", b.Find("Canopy"), new Vector3(0f, 2.2f, 0.35f), new Vector2(3.5f, 2.1f));
            Cover(b, "Restaurant", b.Find("Restaurant level 1"), new Vector3(0f, 2.2f, 0f), new Vector2(3.4f, 1.5f));
            // It has no roof, only because the player has to see inside. Nobody likes rain in the shower.
            Cover(b, "Toilet", b.Find("Toilet"), new Vector3(0f, 2.3f, 0f), new Vector2(2.4f, 2.6f));
            Cover(b, "Warung", b.Find("Warung Bu Sri"), new Vector3(0f, 2.5f, 0f), new Vector2(6.5f, 4.4f));
            Cover(b, "House", b.Find("Pak RT house"), new Vector3(0f, 2.7f, 0f), new Vector2(6.75f, 6.8f));
            Cover(b, "Pink house", b.Find("Kampung"), new Vector3(-30f, 2.4f, 10.9f), new Vector2(7f, 6.6f));
            Cover(b, "House north west", b.Find("Kampung"), new Vector3(-15.5f, 2.4f, 25.3f), new Vector2(7.2f, 6.6f));
            Cover(b, "House north middle", b.Find("Kampung"), new Vector3(-1f, 2.4f, 25.9f), new Vector2(6.8f, 6.8f));
            Cover(b, "House north east", b.Find("Kampung"), new Vector3(13f, 2.4f, 25.3f), new Vector2(7.4f, 6.6f));
            Cover(b, "Clinic", b.Find("Kampung"), new Vector3(18.7f, 2.3f, 7.9f), new Vector2(3.8f, 4.8f));
            Cover(b, "Workshop", b.Find("Kampung"), new Vector3(28.8f, 2.5f, 10.4f), new Vector2(6.7f, 5.4f));
            Cover(b, "Reception", b.Find("Reception"), new Vector3(0f, 2.5f, 0.8f), new Vector2(2.5f, 1f));
            Cover(b, "Pos ronda", b.Find("Street"), new Vector3(-8.2f, 1.2f, -4.4f), new Vector2(2f, 1.4f));
        }

        /// <summary>Soft light in the evening on the ground and around lamps, in one draw. It goes on and off with the lamps of the hotel.</summary>
        private static void BuildEveningLights(SceneBuilder b, HotelDirector director)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(LightFolder + "/Evening lights.mat");
            Transform group = b.Group("Evening lights");
            if (material == null || group == null)
            {
                if (material == null) Debug.LogWarning($"Lamps have no halo, because {LightFolder}/Evening lights.mat is missing.");
                return;
            }
            GameObject model = b.Model("Evening lights model", group, Vector3.zero, EveningShape(), new[] { material }, false);
            var lamps = SceneBuilder.Need<NightLamps>(ObjectOf(group));
            b.Connect(lamps, "director", director);
            b.Connect(lamps, "glow", model);
        }

        /// <summary>Made once. From then on the file is used, so delete it after changing EveningShapes.</summary>
        private static Mesh EveningShape()
        {
            string path = LightFolder + "/Evening lights shape with clinic.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;

            EveningShapes shape = EveningShapes.Make();
            var triangles = new List<int>();
            for (int first = 0; first < shape.Places.Count; first += 4) triangles.AddRange(new[] { first, first + 2, first + 1, first + 1, first + 2, first + 3 });
            mesh = new Mesh { name = "Evening lights shape with clinic" };
            mesh.SetVertices(shape.Places);
            mesh.SetUVs(0, shape.Corners);
            mesh.SetUVs(1, shape.Kinds);
            mesh.SetTriangles(triangles, 0);
            // The halos follow the lamps near the owner, so Unity can't know where they are.
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 200f);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        /// <summary>The sky with its clouds and the haze far away. The scene's own settings stay as they are.</summary>
        private static void BuildSky(SceneBuilder b, GameObject sun)
        {
            var look = SceneBuilder.Need<SkyLook>(sun);
            b.Connect(look, "dayLight", sun != null ? sun.GetComponent<DayLight>() : null);
            b.Connect(look, "view", Camera.main);
            var sky = AssetDatabase.LoadAssetAtPath<Material>(LightFolder + "/Sky.mat");
            if (sky != null) b.Connect(look, "sky", sky);
            else Debug.LogWarning($"The sky stays plain, because {LightFolder}/Sky.mat is missing.");
        }

        private static void Cover(SceneBuilder b, string name, GameObject building, Vector3 position, Vector2 size)
        {
            if (building == null) return;
            b.Ensure(name + " stays dry", building.transform,
                () =>
                {
                    var place = new GameObject();
                    var cover = new SerializedObject(place.AddComponent<RainCover>());
                    cover.FindProperty("size").vector2Value = size;
                    cover.ApplyModifiedPropertiesWithoutUndo();
                    return place;
                },
                item => SceneBuilder.Place(item, position));
        }

        /// <summary>Made once. From then on the file is used, so delete it after changing these numbers.</summary>
        private static Mesh RainShape()
        {
            const int falling = 2000;
            const int splashes = 600;
            string path = LightFolder + "/Rain drops.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;

            var chance = new System.Random(7); // Always the same drops.
            float Next() => (float)chance.NextDouble();
            var seeds = new List<Vector3>();
            var corners = new List<Vector4>();
            var triangles = new List<int>();
            for (int i = 0; i < falling + splashes; i++)
            {
                // One triangle for each drop, large enough for the square that CozyDropShape fills. The same place at
                // all three corners, and the shader moves them apart.
                var seed = new Vector3(Next(), Next(), Next());
                float kind = i < falling ? 0f : 1f;
                float number = Next();
                int first = seeds.Count;
                foreach (Vector2 corner in new[] { new Vector2(-1f, -1f), new Vector2(-1f, 3f), new Vector2(3f, -1f) })
                {
                    seeds.Add(seed);
                    corners.Add(new Vector4(corner.x, corner.y, kind, number));
                }
                triangles.AddRange(new[] { first, first + 1, first + 2 });
            }
            mesh = new Mesh { name = "Rain drops" };
            mesh.SetVertices(seeds);
            mesh.SetUVs(0, corners);
            mesh.SetTriangles(triangles, 0);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static NightLamps Lamps(SceneBuilder b, string id)
        {
            GameObject lamps = b.Find(id);
            return lamps != null ? lamps.GetComponent<NightLamps>() : null;
        }

        /// <summary>A bare bulb that is on from evening to morning.</summary>
        private static NightLamps Bulb(SceneBuilder b, HotelDirector director, string id, Transform parent, Vector3 position)
        {
            Transform place = b.Group(id, parent, position);
            Material off = Colour("Lamp", 1f, 0.9f, 0.55f);
            b.Shape(id + " glass", place, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.15f, 0.17f, 0.15f), off, false);
            var lamps = SceneBuilder.Need<NightLamps>(ObjectOf(place));
            b.Connect(lamps, "director", director);
            b.Connect(lamps, "off", off);
            b.Connect(lamps, "lit", Colour("Lamp lit", 1f, 0.85f, 0.45f, "Unlit"));
            return lamps;
        }

        /// <summary>Only the position is updated later, so the colour, reach and strength can be changed by hand.</summary>
        private static void LightFrom(SceneBuilder b, string id, NightLamps lamps, Transform parent, Vector3 position, Color colour, float metres, float strength, LampLight.Shines shines)
        {
            if (lamps == null || parent == null) return;
            b.Ensure(id, parent,
                () =>
                {
                    var place = new GameObject();
                    var light = new SerializedObject(place.AddComponent<LampLight>());
                    light.FindProperty("lamps").objectReferenceValue = lamps;
                    light.FindProperty("colour").colorValue = colour;
                    light.FindProperty("metres").floatValue = metres;
                    light.FindProperty("strength").floatValue = strength;
                    light.FindProperty("shines").enumValueIndex = (int)shines;
                    light.ApplyModifiedPropertiesWithoutUndo();
                    return place;
                },
                item => SceneBuilder.Place(item, position));
        }
    }
}
