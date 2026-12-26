using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// Makes a shape with fewer triangles that lies almost in the same place. It takes the edge that matters least and pulls its two
    /// ends together, again and again. Colours get lost, so the result is only good for a shadow. Only sums, without files.
    /// </summary>
    public sealed class SimplerShape
    {
        private const float SamePlace = 0.0002f; // Metres. Points that Blender's export keeps apart only because of their colour.
        private const float LeastTurn = 0.3f;    // A triangle may not turn over while it changes. 1 is no turn at all.
        private const double Never = double.MaxValue;

        public readonly List<Vector3> Points = new List<Vector3>();
        public readonly List<int> Corners = new List<int>();

        /// <summary>
        /// How far each point lies from the flat faces around it: the sum of the squares, for each square metre of them. Ten numbers,
        /// because the same place on both sides of the sum needs them only once, and the area.
        /// </summary>
        private struct Distance
        {
            private double xx, xy, xz, xd, yy, yz, yd, zz, zd, dd, area;

            public void AddPlane(double x, double y, double z, double d, double weight)
            {
                xx += weight * x * x; xy += weight * x * y; xz += weight * x * z; xd += weight * x * d;
                yy += weight * y * y; yz += weight * y * z; yd += weight * y * d;
                zz += weight * z * z; zd += weight * z * d; dd += weight * d * d;
                area += weight;
            }

            public void Add(in Distance other)
            {
                xx += other.xx; xy += other.xy; xz += other.xz; xd += other.xd;
                yy += other.yy; yz += other.yz; yd += other.yd;
                zz += other.zz; zd += other.zd; dd += other.dd;
                area += other.area;
            }

            /// <summary>In square metres, as an average, so a small and a large face count in the same way.</summary>
            public double At(Vector3 p)
            {
                double sum = xx * p.x * p.x + yy * p.y * p.y + zz * p.z * p.z + dd
                    + 2 * (xy * p.x * p.y + xz * p.x * p.z + yz * p.y * p.z + xd * p.x + yd * p.y + zd * p.z);
                return area > 0 ? System.Math.Max(0, sum / area) : 0;
            }
        }

        private readonly List<Distance> distances = new List<Distance>();
        private readonly List<HashSet<int>> around = new List<HashSet<int>>(); // The triangles at each point.
        private readonly List<bool> isGone = new List<bool>(); // For each triangle.
        private int left;

        private SimplerShape() { }

        /// <summary>
        /// Stops at this many triangles, or earlier if the shape would move by more than "farthest" metres. Separate pieces smaller
        /// than "smallest" metres are left out, such as buttons and eyes.
        /// </summary>
        public static SimplerShape Of(IReadOnlyList<Vector3> points, IReadOnlyList<int> corners, int triangles, float farthest, float smallest)
        {
            var shape = new SimplerShape();
            shape.Read(points, corners);
            shape.LeaveOutPieces(smallest);
            shape.Measure();
            shape.Reduce(triangles, (double)farthest * farthest);
            shape.TidyUp();
            return shape;
        }

        private void Read(IReadOnlyList<Vector3> points, IReadOnlyList<int> corners)
        {
            var known = new Dictionary<(long, long, long), int>();
            var place = new int[points.Count];
            for (int i = 0; i < place.Length; i++)
            {
                Vector3 p = points[i];
                var key = (Step(p.x), Step(p.y), Step(p.z));
                if (!known.TryGetValue(key, out place[i]))
                {
                    known.Add(key, place[i] = Points.Count);
                    Points.Add(p);
                }
            }
            for (int i = 0; i + 2 < corners.Count; i += 3)
            {
                int a = place[corners[i]], b = place[corners[i + 1]], c = place[corners[i + 2]];
                if (a != b && b != c && c != a) Corners.AddRange(new[] { a, b, c });
            }

            long Step(float value) => (long)System.Math.Round(value / SamePlace);
        }

        private void LeaveOutPieces(float smallest)
        {
            int[] piece = Enumerable.Range(0, Points.Count).ToArray();
            for (int i = 0; i < Corners.Count; i += 3)
            {
                piece[First(Corners[i + 1])] = First(Corners[i]);
                piece[First(Corners[i + 2])] = First(Corners[i]);
            }
            var from = new Dictionary<int, Vector3>();
            var to = new Dictionary<int, Vector3>();
            for (int i = 0; i < Points.Count; i++)
            {
                int first = First(i);
                Vector3 p = Points[i];
                if (!from.TryGetValue(first, out Vector3 low)) { low = p; to[first] = p; }
                Vector3 high = to[first];
                from[first] = new Vector3(System.Math.Min(low.x, p.x), System.Math.Min(low.y, p.y), System.Math.Min(low.z, p.z));
                to[first] = new Vector3(System.Math.Max(high.x, p.x), System.Math.Max(high.y, p.y), System.Math.Max(high.z, p.z));
            }
            int[] all = Corners.ToArray();
            Corners.Clear();
            for (int i = 0; i < all.Length; i += 3)
            {
                Vector3 size = to[First(all[i])] - from[First(all[i])];
                if (System.Math.Max(size.x, System.Math.Max(size.y, size.z)) < smallest) continue;
                Corners.AddRange(new[] { all[i], all[i + 1], all[i + 2] });
            }

            int First(int point)
            {
                while (piece[point] != point) point = piece[point] = piece[piece[point]];
                return point;
            }
        }

        private void Measure()
        {
            foreach (Vector3 _ in Points)
            {
                distances.Add(new Distance());
                around.Add(new HashSet<int>());
            }
            var sides = new Dictionary<(int, int), int>(); // How many triangles share this edge.
            var sheets = new HashSet<(int, int, int)>(); // A leaf or a cloth has the same triangle twice, once for each side.
            left = Corners.Count / 3;
            for (int t = 0; t < left; t++)
            {
                isGone.Add(false);
                Vector3 across = Across(t, -1, default);
                double length = System.Math.Sqrt(across.sqrMagnitude);
                int low = System.Math.Min(Corners[t * 3], System.Math.Min(Corners[t * 3 + 1], Corners[t * 3 + 2]));
                int high = System.Math.Max(Corners[t * 3], System.Math.Max(Corners[t * 3 + 1], Corners[t * 3 + 2]));
                bool isNew = sheets.Add((low, Corners[t * 3] + Corners[t * 3 + 1] + Corners[t * 3 + 2] - low - high, high));
                for (int i = 0; i < 3; i++)
                {
                    int a = Corners[t * 3 + i], b = Corners[t * 3 + (i + 1) % 3];
                    around[a].Add(t);
                    (int, int) edge = a < b ? (a, b) : (b, a);
                    if (isNew) sides[edge] = sides.TryGetValue(edge, out int count) ? count + 1 : 1;
                    if (length > 0) AddPlane(a, across, length, length * 0.5);
                }
            }
            // An open edge, such as the end of a sleeve or the edge of a leaf, stays where it is.
            for (int t = 0; t < left; t++)
            {
                Vector3 across = Across(t, -1, default);
                for (int i = 0; i < 3; i++)
                {
                    int a = Corners[t * 3 + i], b = Corners[t * 3 + (i + 1) % 3];
                    if (sides[a < b ? (a, b) : (b, a)] != 1) continue;
                    Vector3 way = Points[b] - Points[a];
                    Vector3 outwards = Vector3.Cross(way * 100f, across * 100f); // Tiny numbers would become nothing.
                    double length = System.Math.Sqrt(outwards.sqrMagnitude);
                    if (length <= 0) continue;
                    AddPlane(a, outwards, length, way.sqrMagnitude);
                    AddPlane(b, outwards, length, way.sqrMagnitude);
                }
            }
        }

        private void AddPlane(int point, Vector3 across, double length, double weight)
        {
            double x = across.x / length, y = across.y / length, z = across.z / length;
            Vector3 p = Points[point];
            Distance distance = distances[point];
            distance.AddPlane(x, y, z, -(x * p.x + y * p.y + z * p.z), weight);
            distances[point] = distance;
        }

        /// <summary>At a right angle to this triangle, twice as long as its area. One of its points can be somewhere else for a moment.</summary>
        private Vector3 Across(int triangle, int moved, Vector3 to)
        {
            int i = triangle * 3;
            Vector3 a = Corners[i] == moved ? to : Points[Corners[i]];
            Vector3 b = Corners[i + 1] == moved ? to : Points[Corners[i + 1]];
            Vector3 c = Corners[i + 2] == moved ? to : Points[Corners[i + 2]];
            return Vector3.Cross(b - a, c - a);
        }

        private void Reduce(int triangles, double most)
        {
            // The cheapest edge first. An edge that changed gets a new number, and the old line in the list is skipped.
            var queue = new SortedSet<(double cost, int a, int b)>();
            var costs = new Dictionary<(int, int), double>();
            for (int i = 0; i < Points.Count; i++) Update(i);
            while (left > triangles && queue.Count > 0)
            {
                (double cost, int a, int b) best = queue.Min;
                queue.Remove(best);
                costs.Remove((best.a, best.b));
                if (best.cost > most) return;
                HashSet<int> besideB = Neighbours(best.b);
                if (!TryJoin(best.a, best.b)) continue; // It comes back when something beside it changes.
                foreach (int next in besideB) Forget(best.b, next); // That point is gone.
                Update(best.a);
            }

            void Update(int point)
            {
                foreach (int next in Neighbours(point))
                {
                    Forget(point, next);
                    (int a, int b) edge = point < next ? (point, next) : (next, point);
                    double cost = CostOf(edge.a, edge.b, out _);
                    if (cost == Never) continue;
                    costs[edge] = cost;
                    queue.Add((cost, edge.a, edge.b));
                }
            }

            void Forget(int point, int next)
            {
                (int a, int b) edge = point < next ? (point, next) : (next, point);
                if (!costs.TryGetValue(edge, out double old)) return;
                queue.Remove((old, edge.a, edge.b));
                costs.Remove(edge);
            }
        }

        private HashSet<int> Neighbours(int point)
        {
            var found = new HashSet<int>();
            foreach (int t in around[point])
            {
                for (int i = 0; i < 3; i++) found.Add(Corners[t * 3 + i]);
            }
            found.Remove(point);
            return found;
        }

        /// <summary>The best of a few places between the two ends.</summary>
        private double CostOf(int a, int b, out Vector3 place)
        {
            Distance both = distances[a];
            both.Add(distances[b]);
            double least = Never;
            place = Points[a];
            for (int i = 0; i <= 4; i++)
            {
                Vector3 there = Points[a] + (Points[b] - Points[a]) * (i * 0.25f);
                double cost = both.At(there);
                if (cost >= least) continue;
                least = cost;
                place = there;
            }
            return least + (Points[b] - Points[a]).sqrMagnitude * 1e-5; // Of two equal edges, the shorter one.
        }

        /// <summary>Pulls b into a. Returns false if the surface would fold.</summary>
        private bool TryJoin(int a, int b)
        {
            CostOf(a, b, out Vector3 place);
            HashSet<int> shared = Neighbours(a);
            shared.IntersectWith(Neighbours(b));
            if (shared.Count > 2) return false;
            foreach (int point in new[] { a, b })
            {
                foreach (int t in around[point])
                {
                    if (around[point == a ? b : a].Contains(t)) continue; // It disappears.
                    Vector3 before = Across(t, -1, default) * 1000f, after = Across(t, point, place) * 1000f;
                    double size = System.Math.Sqrt((double)before.sqrMagnitude * after.sqrMagnitude);
                    if (Vector3.Dot(before, after) < LeastTurn * size || after.sqrMagnitude <= 0f) return false;
                }
            }

            Points[a] = place;
            Distance both = distances[a];
            both.Add(distances[b]);
            distances[a] = both;
            foreach (int t in around[b].ToArray())
            {
                if (around[a].Contains(t))
                {
                    isGone[t] = true;
                    left--;
                    for (int i = 0; i < 3; i++) if (Corners[t * 3 + i] != b) around[Corners[t * 3 + i]].Remove(t);
                    continue;
                }
                for (int i = 0; i < 3; i++) if (Corners[t * 3 + i] == b) Corners[t * 3 + i] = a;
                around[a].Add(t);
            }
            around[b].Clear();
            return true;
        }

        private void TidyUp()
        {
            var place = new Dictionary<int, int>();
            var points = new List<Vector3>();
            var corners = new List<int>();
            for (int i = 0; i < Corners.Count; i++)
            {
                if (isGone[i / 3]) continue;
                if (!place.TryGetValue(Corners[i], out int next))
                {
                    place.Add(Corners[i], next = points.Count);
                    points.Add(Points[Corners[i]]);
                }
                corners.Add(next);
            }
            Points.Clear();
            Points.AddRange(points);
            Corners.Clear();
            Corners.AddRange(corners);
        }
    }
}
