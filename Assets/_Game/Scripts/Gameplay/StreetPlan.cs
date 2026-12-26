using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.Gameplay
{
    /// <summary>What the ground of a street is, for people on foot. The numbers are areas of the NavMesh, and 0 to 2 belong to Unity.</summary>
    public enum StreetGround { Pavement = 3, RoadEdge = 4, Road = 5, Gutter = 6 }

    /// <summary>One straight piece of a street, seen from above.</summary>
    public readonly struct StreetStrip
    {
        public readonly StreetGround Ground;
        public readonly Rect Area; // x and z.
        public readonly bool RunsNorth; // Otherwise it runs east.
        public readonly float LowLane, HighLane; // Where people walk, on the two sides. Only for a pavement and the edge of a road.

        public StreetStrip(StreetGround ground, bool runsNorth, float from, float to, float low, float high, float lowLane = 0f, float highLane = 0f)
        {
            Ground = ground;
            RunsNorth = runsNorth;
            Area = runsNorth ? Rect.MinMaxRect(low, from, high, to) : Rect.MinMaxRect(from, low, to, high);
            LowLane = lowLane;
            HighLane = highLane;
        }

        /// <summary>Across the street, in metres.</summary>
        public float Across(Vector3 point) => RunsNorth ? point.x : point.z;

        public float Along(Vector3 point) => RunsNorth ? point.z : point.x;

        public Vector3 Point(float along, float across) => RunsNorth ? new Vector3(across, 0f, along) : new Vector3(along, 0f, across);

        /// <summary>People keep to the right, so those who meet pass each other.</summary>
        public float LaneFor(float along) => along > 0f == RunsNorth ? HighLane : LowLane;

        public bool Contains(Vector3 point) => Area.Contains(new Vector2(point.x, point.z));
    }

    /// <summary>
    /// The one list of all pavements, roads and gutters for people on foot. A new street only needs its lines here: the walkable
    /// area, the lanes and the crossings follow from it. What isn't in the list is ordinary ground.
    /// Pieces shouldn't overlap. Where they do, Unity takes the later one of StreetGround.
    /// </summary>
    public static class StreetPlan
    {
        // StreetShapes draws them at the same places: in front of the gate, the warung, the parking place, the house of Pak RT, the
        // pink house, the workshop and both ends of the path behind the hotel. At the gateways the slabs are wider than the posts, because people go round the post there.
        public static readonly Vector2[] Bridges =
        {
            new Vector2(-29.5f, -27.7f), new Vector2(-24.4f, -21.6f), new Vector2(-20.6f, -17.4f), new Vector2(-13.2f, -11.2f), new Vector2(-1.7f, 1.7f), new Vector2(7.4f, 9.3f),
            new Vector2(11.2f, 12.4f), new Vector2(17.4f, 20.6f), new Vector2(21.6f, 24.4f), new Vector2(26.4f, 28.8f)
        };

        private const float StreetEnds = 30f; // From here on it is a road of earth without a pavement or a gutter.
        private const float WorldEnds = 42f;
        private const float North = 2.5f, South = -2.5f; // The edges of the asphalt.
        private const float EdgeWidth = 1.1f;
        private const float GutterEnds = 2.96f;
        private const float Fences = 4f;

        private static readonly StreetStrip[] strips = Make();

        public static IReadOnlyList<StreetStrip> Strips => strips;

        private static StreetStrip[] Make()
        {
            var list = new List<StreetStrip>
            {
                // The main street. A body is 60 cm wide, so on the pavement there is room for two lanes just under half a metre apart.
                new StreetStrip(StreetGround.Pavement, false, -StreetEnds, StreetEnds, GutterEnds, Fences, 3.07f, 3.55f),
                new StreetStrip(StreetGround.RoadEdge, false, -StreetEnds, StreetEnds, North - EdgeWidth, North, 1.75f, 2.2f),
                new StreetStrip(StreetGround.Road, false, -StreetEnds, StreetEnds, South, North - EdgeWidth),
                // On the earth its north side is the way for people, and that is ordinary ground.
                new StreetStrip(StreetGround.Road, false, -WorldEnds, -StreetEnds, South, North - EdgeWidth),
                new StreetStrip(StreetGround.Road, false, StreetEnds, WorldEnds, South, North - EdgeWidth)
            };
            float from = -StreetEnds;
            foreach (Vector2 bridge in Bridges)
            {
                list.Add(new StreetStrip(StreetGround.Gutter, false, from, bridge.x, North, GutterEnds));
                from = bridge.y;
            }
            list.Add(new StreetStrip(StreetGround.Gutter, false, from, StreetEnds, North, GutterEnds));
            return list.ToArray();
        }

        /// <summary>Tells the walkable area what kind of ground is where. It adds no ground by itself.</summary>
        public static void AddTo(List<NavMeshBuildSource> sources)
        {
            foreach (StreetStrip strip in strips)
            {
                sources.Add(new NavMeshBuildSource
                {
                    shape = NavMeshBuildSourceShape.ModifierBox,
                    transform = Matrix4x4.Translate(new Vector3(strip.Area.center.x, 0f, strip.Area.center.y)),
                    size = new Vector3(strip.Area.width, 1f, strip.Area.height),
                    area = (int)strip.Ground
                });
            }
        }

        /// <summary>The piece of street at this place. False on ordinary ground.</summary>
        public static bool TryFind(Vector3 place, out StreetStrip found)
        {
            foreach (StreetStrip strip in strips)
            {
                if (!strip.Contains(place)) continue;
                found = strip;
                return true;
            }
            found = default;
            return false;
        }

        /// <summary>The pavement beside this place on a road or a bridge.</summary>
        public static bool TryFindPavement(Vector3 place, out StreetStrip found)
        {
            found = default;
            float closest = SameStreet;
            foreach (StreetStrip strip in strips)
            {
                if (strip.Ground != StreetGround.Pavement) continue;
                float along = strip.Along(place);
                if (along < (strip.RunsNorth ? strip.Area.yMin : strip.Area.xMin) || along > (strip.RunsNorth ? strip.Area.yMax : strip.Area.xMax)) continue;
                float away = Mathf.Min(Mathf.Abs(strip.Across(place) - strip.LowLane), Mathf.Abs(strip.Across(place) - strip.HighLane));
                if (away >= closest) continue;
                closest = away;
                found = strip;
            }
            return closest < SameStreet;
        }

        /// <summary>
        /// The two kerbs for someone who has to get to the other side of a road, straight opposite each other. People use
        /// the pavement as long as they can, so they cross late, or at once if only the other side has one. False for a walk that crosses nothing.
        /// </summary>
        public static bool MustCross(Vector3 from, Vector3 to, out Vector3 kerb, out Vector3 opposite)
        {
            kerb = opposite = default;
            foreach (StreetStrip road in strips)
            {
                if (road.Ground != StreetGround.Road) continue;
                float low = road.RunsNorth ? road.Area.xMin : road.Area.yMin, high = road.RunsNorth ? road.Area.xMax : road.Area.yMax;
                float middle = (low + high) * 0.5f;
                float start = road.RunsNorth ? road.Area.yMin : road.Area.xMin, end = road.RunsNorth ? road.Area.yMax : road.Area.xMax;
                float at = road.Along(to);
                if (at < start || at > end) continue;
                float first = road.Across(from), last = road.Across(to);
                if (Mathf.Max(first, last) < high || Mathf.Min(first, last) > middle) continue; // Both on one side, or one only stands at the edge.
                if (Mathf.Min(road.Along(from), at) > end || Mathf.Max(road.Along(from), at) < start) continue;
                bool startsHigh = first > last;
                float side = startsHigh ? 1f : -1f;
                if (!TryFindPavement(road.Point(road.Along(from), (startsHigh ? high : low) + side), out _)) at = Mathf.Clamp(road.Along(from), start, end);
                at = NearBridge(road, at);
                Vector3 upper = Kerb(road, at, high, 1f), lower = Kerb(road, at, low, -1f);
                kerb = startsHigh ? upper : lower;
                opposite = startsHigh ? lower : upper;
                return true;
            }
            return false;
        }

        private const float SameStreet = 3f; // Metres. A pavement further away belongs to something else.
        private const float KerbFrom = 0.4f;

        /// <summary>On the pavement if there is one on this side, and otherwise at the very edge. A body has to fit in front of what stands there.</summary>
        private static Vector3 Kerb(StreetStrip road, float along, float edge, float side)
        {
            if (TryFindPavement(road.Point(along, edge + side), out StreetStrip pavement)) return pavement.Point(along, side > 0f ? pavement.LowLane : pavement.HighLane);
            return road.Point(along, edge - side * KerbFrom);
        }

        /// <summary>The closest place where the gutter is covered. The same place if there is no gutter.</summary>
        private static float NearBridge(StreetStrip road, float along)
        {
            foreach (StreetStrip strip in strips)
            {
                if (strip.Ground != StreetGround.Gutter || strip.RunsNorth != road.RunsNorth) continue;
                float start = strip.RunsNorth ? strip.Area.yMin : strip.Area.xMin, end = strip.RunsNorth ? strip.Area.yMax : strip.Area.xMax;
                if (along <= start || along >= end) continue;
                const float step = 0.5f; // Not at the very corner of the slab.
                bool canGoBack = start > -StreetEnds, canGoOn = end < StreetEnds;
                return canGoBack && (!canGoOn || along - start < end - along) ? start - step : end + step;
            }
            return along;
        }
    }
}
