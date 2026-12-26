using UnityEditor;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Simpler balls for small things such as flowers, leaves and lamps. Unity's own ball has 768 triangles at every size.
    /// These are never more than about 7 mm away from it, which is under 2 pixels where the camera is closest.
    /// </summary>
    public static class SmallBall
    {
        private const string Folder = "Assets/_Game/Art/Placeholder";
        private const string TinyName = "Tiny ball"; // 80 triangles
        private const string SmallName = "Small ball"; // 196 triangles
        private const float TinyUpTo = 0.2f; // Metres, the longest side.
        private const float SmallUpTo = 0.5f; // Metres, the middle side, because a long thin leaf also needs few triangles.

        private static Mesh unityBall;

        public static Mesh Tiny => Load(TinyName, 8, 6);
        public static Mesh Small => Load(SmallName, 14, 8);

        /// <summary>Gives a ball the simplest mesh that still looks round at this size. A mesh that someone chose by hand stays.</summary>
        public static void Fit(MeshFilter ball, Vector3 size)
        {
            if (!IsOne(ball.sharedMesh) && ball.sharedMesh != UnityBall()) return;
            float longest = Mathf.Max(size.x, size.y, size.z);
            float middle = size.x + size.y + size.z - longest - Mathf.Min(size.x, size.y, size.z);
            Mesh wanted = longest <= TinyUpTo ? Tiny : middle <= SmallUpTo ? Small : UnityBall();
            if (ball.sharedMesh != wanted) ball.sharedMesh = wanted;
        }

        public static bool IsOne(Mesh mesh) => mesh != null && (mesh.name == TinyName || mesh.name == SmallName);

        /// <summary>A ball with a diameter of 1, like Unity's, from this many corners around it and steps from bottom to top.</summary>
        public static Mesh Make(int around, int steps)
        {
            int row = around + 1; // The first corner comes twice, because the picture on the ball starts and ends there.
            var points = new Vector3[row * (steps + 1)];
            var normals = new Vector3[points.Length];
            var places = new Vector2[points.Length];
            var triangles = new int[around * (steps - 1) * 6];
            int next = 0;
            for (int step = 0; step <= steps; step++)
            {
                float height = Mathf.PI * step / steps;
                for (int corner = 0; corner <= around; corner++)
                {
                    int i = step * row + corner;
                    float turn = 2f * Mathf.PI * (corner % around) / around;
                    normals[i] = new Vector3(Mathf.Sin(height) * Mathf.Cos(turn), -Mathf.Cos(height), Mathf.Sin(height) * Mathf.Sin(turn));
                    points[i] = normals[i] * 0.5f;
                    places[i] = new Vector2((float)corner / around, (float)step / steps);
                    if (step == steps || corner == around) continue;
                    // At the bottom and the top, one of the two triangles would have no size.
                    if (step > 0) Add(i, i + row, i + 1);
                    if (step < steps - 1) Add(i + 1, i + row, i + row + 1);
                }
            }
            return new Mesh { vertices = points, normals = normals, uv = places, triangles = triangles };

            void Add(int a, int b, int c)
            {
                triangles[next++] = a;
                triangles[next++] = b;
                triangles[next++] = c;
            }
        }

        /// <summary>Made once, like the colours. From then on the file is used.</summary>
        private static Mesh Load(string name, int around, int steps)
        {
            string path = $"{Folder}/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null) return mesh;
            mesh = Make(around, steps);
            mesh.name = name;
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static Mesh UnityBall()
        {
            if (unityBall != null) return unityBall;
            GameObject example = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            unityBall = example.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(example);
            return unityBall;
        }
    }
}
