using System;
using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Finds the triangles of a model that the camera can ever see. It always looks down, from every side, so nobody sees the
    /// underside of a guest who sits, the neck inside the shirt or the legs inside the trousers. Only for models that keep their
    /// pose and never tilt. It takes flat pictures from many directions and looks what is in front. Only sums, without files.
    /// </summary>
    public static class SeenSides
    {
        // The lower edge of the picture is steeper than the camera and the upper edge flatter: 8 to 75 degrees. This is a bit more.
        private static readonly float[] Heights = { 4f, 8f, 13f, 19f, 26f, 34f, 43f, 53f, 64f, 76f, 89f };
        private const int Around = 72; // Directions around it at eye level. Fewer from above, where they are closer together.
        private const float Dot = 0.004f; // Metres.
        private const float Close = 0.004f; // Metres. Whatever is this little behind the front still counts as seen.

        /// <summary>For each triangle, whether it is ever in front.</summary>
        public static bool[] Of(IReadOnlyList<Vector3> points, IReadOnlyList<int> corners)
        {
            var seen = new bool[corners.Count / 3];
            foreach (float height in Heights)
            {
                double up = height * Math.PI / 180;
                int turns = Math.Max(1, (int)Math.Round(Around * Math.Cos(up)));
                for (int i = 0; i < turns; i++) Look(points, corners, (i + 0.37) / turns * 2 * Math.PI, up, seen);
            }
            return seen;
        }

        private static void Look(IReadOnlyList<Vector3> points, IReadOnlyList<int> corners, double turn, double height, bool[] seen)
        {
            // Towards the camera, to its left and to its top.
            var near = new Vector3((float)(Math.Cos(height) * Math.Sin(turn)), (float)Math.Sin(height), (float)(Math.Cos(height) * Math.Cos(turn)));
            var left = new Vector3((float)Math.Cos(turn), 0f, -(float)Math.Sin(turn));
            Vector3 top = Vector3.Cross(near, left);
            var flat = new Vector3[points.Count];
            float west = float.MaxValue, south = float.MaxValue, east = float.MinValue, north = float.MinValue;
            for (int i = 0; i < flat.Length; i++)
            {
                Vector3 p = points[i];
                flat[i] = new Vector3(Vector3.Dot(p, left) / Dot, Vector3.Dot(p, top) / Dot, Vector3.Dot(p, near));
                west = Math.Min(west, flat[i].x);
                east = Math.Max(east, flat[i].x);
                south = Math.Min(south, flat[i].y);
                north = Math.Max(north, flat[i].y);
            }
            int width = (int)(east - west) + 3, depth = (int)(north - south) + 3;
            for (int i = 0; i < flat.Length; i++) flat[i] = new Vector3(flat[i].x - west + 1f, flat[i].y - south + 1f, flat[i].z);
            var front = new float[width * depth];
            Array.Fill(front, float.MinValue);
            var who = new int[width * depth]; // Which triangle is in front there, counted from 1.

            for (int t = 0; t < seen.Length; t++)
            {
                Vector3 a = flat[corners[t * 3]], b = flat[corners[t * 3 + 1]], c = flat[corners[t * 3 + 2]];
                float area = Area(a, b, c);
                if (area <= 0f) continue; // It shows its back, which isn't drawn.
                int y1 = (int)Math.Min(Math.Max(a.y, Math.Max(b.y, c.y)), depth - 1), x1 = (int)Math.Min(Math.Max(a.x, Math.Max(b.x, c.x)), width - 1);
                for (int y = (int)Math.Min(a.y, Math.Min(b.y, c.y)); y <= y1; y++)
                {
                    for (int x = (int)Math.Min(a.x, Math.Min(b.x, c.x)); x <= x1; x++)
                    {
                        var dot = new Vector3(x + 0.5f, y + 0.5f, 0f);
                        float forB = Area(a, dot, c) / area, forC = Area(a, b, dot) / area;
                        if (forB < 0f || forC < 0f || forB + forC > 1f) continue;
                        float place = a.z + forB * (b.z - a.z) + forC * (c.z - a.z);
                        if (place <= front[y * width + x]) continue;
                        front[y * width + x] = place;
                        who[y * width + x] = t + 1;
                    }
                }
            }

            foreach (int t in who)
            {
                if (t > 0) seen[t - 1] = true;
            }

            // Small ones can lie between the dots.
            for (int t = 0; t < seen.Length; t++)
            {
                if (seen[t]) continue;
                Vector3 a = flat[corners[t * 3]], b = flat[corners[t * 3 + 1]], c = flat[corners[t * 3 + 2]];
                if (Area(a, b, c) <= 0f) continue;
                // Its corners, the middles of its sides and its own middle, and in larger triangles more places between them.
                float longest = (float)Math.Sqrt(Math.Max(Side(a, b), Math.Max(Side(b, c), Side(c, a))));
                int steps = Math.Max(3, Math.Min(16, (int)(longest / 2f)));
                for (int i = 0; i <= steps && !seen[t]; i++)
                {
                    for (int j = 0; j <= steps - i; j++)
                    {
                        // Pulled in a little, so a corner doesn't count for the triangle beside it.
                        float forB = 0.02f + 0.94f * i / steps, forC = 0.02f + 0.94f * j / steps;
                        Vector3 p = a + (b - a) * forB + (c - a) * forC;
                        if (p.z < front[(int)p.y * width + (int)p.x] - Close) continue;
                        seen[t] = true;
                        break;
                    }
                }
            }
        }

        /// <summary>Twice the area. Above 0 for a side that is drawn: its corners go round like the hands of a clock, and this picture is mirrored.</summary>
        private static float Area(Vector3 a, Vector3 b, Vector3 c) => (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y);

        private static float Side(Vector3 a, Vector3 b) => (a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y);
    }
}
