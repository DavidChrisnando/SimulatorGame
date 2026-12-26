using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Counts in Play mode which things need the most triangles in the picture of now, also for their shadows. The totals of
    /// Unity itself stand below it. The groups are an estimate, because Unity doesn't say which things it left out.
    /// </summary>
    public static class TriangleReport
    {
        private const string Menu = "Hotel Juragan/Test/Count triangles in the picture";
        private const string PhonePipeline = "Assets/Settings/Mobile_RPAsset.asset";
        private const int MostNames = 15;

        public static readonly string[] Groups = { "People outside", "People in rooms", "Rooms", "Yard", "Village", "Street", "Life", "Rain", "Other" };

        /// <summary>One group, or one thing.</summary>
        public sealed class Line
        {
            public string Name;
            public long Picture;
            public long Shadow;
            public int Things;
            public long Total => Picture + Shadow;
        }

        [MenuItem(Menu)]
        private static void Write()
        {
            string text = Text(Camera.main);
            string file = Path.Combine(Application.temporaryCachePath, "Triangles.txt");
            File.WriteAllText(file, text);
            Debug.Log(text + "\nAlso in " + file);
        }

        [MenuItem(Menu, true)]
        private static bool CanWrite() => Application.isPlaying && Game != null && Camera.main != null;

        private static HotelGame Game
        {
            get
            {
                var director = Object.FindFirstObjectByType<HotelDirector>();
                return director != null ? director.Game : null;
            }
        }

        public static string Text(Camera camera)
        {
            var things = new List<Line>();
            List<Line> groups = Count(camera, things);
            long picture = groups.Sum(group => group.Picture), shadow = groups.Sum(group => group.Shadow);
            var text = new StringBuilder();
            string moment = Game != null ? $"day {Game.Clock.Day}, {Game.Clock.MinuteOfDay / 60:00}.{Game.Clock.MinuteOfDay % 60:00}, " : "";
            text.AppendLine($"Triangles, {moment}shadows up to {ShadowDistance()} m");
            text.AppendLine($"{"Group",-18}{"Things",8}{"Picture",10}{"Shadow",10}{"Total",10}{"Share",8}");
            foreach (Line group in groups.OrderByDescending(group => group.Total)) Add(text, group, picture + shadow);
            Add(text, new Line { Name = "Together", Things = groups.Sum(group => group.Things), Picture = picture, Shadow = shadow }, picture + shadow);
            // What Unity really drew. It is of the last picture of the Game view, with the words on the screen and with the sky.
            text.AppendLine($"Unity itself: {UnityStats.triangles} triangles, {UnityStats.batches} batches, {UnityStats.shadowCasters} shadow casters");
            text.AppendLine("The most:");
            foreach (Line thing in things.OrderByDescending(thing => thing.Total).Take(MostNames)) text.AppendLine($"{thing.Total,8}  {thing.Things} x {thing.Name}");
            return text.ToString();
        }

        private static void Add(StringBuilder text, Line line, long all) =>
            text.AppendLine($"{line.Name,-18}{line.Things,8}{line.Picture,10}{line.Shadow,10}{line.Total,10}{(all > 0 ? 100.0 * line.Total / all : 0),7:0.0}%");

        /// <summary>The groups, and in the list each mesh with everything that uses it.</summary>
        public static List<Line> Count(Camera camera, List<Line> things = null)
        {
            Plane[] picture = GeometryUtility.CalculateFrustumPlanes(camera);
            Plane[] near = ShadowPlanes(camera, picture);
            Light sun = RenderSettings.sun != null ? RenderSettings.sun
                : Object.FindObjectsByType<Light>(FindObjectsSortMode.None).FirstOrDefault(light => light.type == LightType.Directional);
            bool hasShadows = sun != null && sun.isActiveAndEnabled && sun.shadows != LightShadows.None;
            List<Line> groups = Groups.Select(name => new Line { Name = name }).ToList();
            var byMesh = new Dictionary<Mesh, Line>();
            foreach (MeshRenderer item in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (!item.enabled || item.forceRenderingOff || (camera.cullingMask & (1 << item.gameObject.layer)) == 0) continue;
                Mesh mesh = item.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                if (mesh == null) continue;
                bool isSeen = item.shadowCastingMode != ShadowCastingMode.ShadowsOnly && GeometryUtility.TestPlanesAABB(picture, item.bounds);
                bool isShadow = hasShadows && item.shadowCastingMode != ShadowCastingMode.Off && ReachesPicture(item.bounds, near, sun.transform.forward);
                if (!isSeen && !isShadow) continue;
                long triangles = Triangles(mesh);
                if (!byMesh.TryGetValue(mesh, out Line thing))
                {
                    // Joined parts say only their colour, so the object they belong to helps.
                    string name = mesh.name.StartsWith("Joined ") && item.transform.parent != null ? item.transform.parent.name + ": " + mesh.name : mesh.name;
                    byMesh.Add(mesh, thing = new Line { Name = name });
                }
                string wanted = GroupOf(item.transform);
                foreach (Line line in new[] { groups.First(group => group.Name == wanted), thing })
                {
                    line.Things++;
                    if (isSeen) line.Picture += triangles;
                    if (isShadow) line.Shadow += triangles;
                }
            }
            things?.AddRange(byMesh.Values);
            return groups;
        }

        private static long Triangles(Mesh mesh)
        {
            long corners = 0;
            for (int part = 0; part < mesh.subMeshCount; part++) corners += mesh.GetIndexCount(part);
            return corners / 3;
        }

        /// <summary>The picture, but only as far away as shadows are drawn.</summary>
        private static Plane[] ShadowPlanes(Camera camera, Plane[] picture)
        {
            Plane[] near = (Plane[])picture.Clone();
            Vector3 forward = camera.transform.forward;
            near[5] = new Plane(-forward, camera.transform.position + forward * ShadowDistance());
            return near;
        }

        /// <summary>Something beside the picture can still throw its shadow into it.</summary>
        private static bool ReachesPicture(Bounds bounds, Plane[] near, Vector3 sun)
        {
            for (float way = 0f; way < 40f; way += 0.5f)
            {
                var moved = new Bounds(bounds.center + sun * way, bounds.size);
                if (moved.max.y < -0.2f) return false; // Under the ground.
                if (GeometryUtility.TestPlanesAABB(near, moved)) return true;
            }
            return false;
        }

        private static float ShadowDistance()
        {
            var settings = GraphicsSettings.currentRenderPipeline != null ? GraphicsSettings.currentRenderPipeline
                : AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(PhonePipeline);
            SerializedProperty distance = settings != null ? new SerializedObject(settings).FindProperty("m_ShadowDistance") : null;
            return distance != null ? distance.floatValue : 40f;
        }

        public static string GroupOf(Transform item)
        {
            string path = "";
            bool isPerson = false;
            for (Transform part = item; part != null; part = part.parent)
            {
                if (part.GetComponent<GeneratedRoot>() != null) break;
                isPerson |= part.GetComponent<WalkMotion>() != null;
                path = part.name + "/" + path;
            }
            bool isRoom = path.StartsWith("Kamar ") || path.Contains("/Kamar ");
            if (isPerson) return isRoom ? "People in rooms" : "People outside";
            if (isRoom) return "Rooms";
            switch (path.Split('/')[0])
            {
                case "Plot":
                case "Decor":
                case "Upstairs": return "Yard";
                case "Kampung": return "Village";
                case "Street": return "Street";
                case "Rain": return "Rain";
                case "Life":
                case "Cat":
                case "Small life":
                case "Animals and traffic": return "Life";
            }
            return path.StartsWith("Warung") || path.StartsWith("House") || path.StartsWith("Neighbour") ? "Village" : "Other";
        }
    }
}
