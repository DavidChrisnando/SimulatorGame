using System;
using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.EditorTools
{
    /// <summary>
    /// All soft lights of the evening in one shape, so a phone draws them in one go: light from the windows of the neighbours, pools
    /// below the street lamps, and a halo around every lamp. EveningLights.shader says what the numbers mean.
    /// </summary>
    public sealed class EveningShapes
    {
        private const float Patch = 0f, Halo = 1f, HaloOfLamp = 2f;
        private const float OnGround = 0.075f; // Above the paths and the edges of the street.
        private const float OnPorch = 0.21f;
        private const int Lamps = 11; // LampLights shows no more than these.

        /// <summary>The windows of Pak RT's house, as HouseShapes makes them.</summary>
        private static readonly (Vector3 middle, float turn, float width)[] PakRt =
        {
            (new Vector3(14.75f, 1.5f, 4f), 0f, 1.1f), (new Vector3(10f, 1.48f, 6.4f), 90f, 0.9f), (new Vector3(10f, 1.48f, 8.7f), 90f, 0.9f), (new Vector3(16f, 1.48f, 7.4f), 270f, 0.9f)
        };

        public readonly List<Vector3> Places = new List<Vector3>();
        public readonly List<Vector4> Corners = new List<Vector4>();
        public readonly List<Vector4> Kinds = new List<Vector4>();

        public static EveningShapes Make()
        {
            var shape = new EveningShapes();
            List<(Vector3 middle, float turn, float width, bool hasPorch)> windows = KampungShapes.LitWindows();
            foreach ((Vector3 middle, float turn, float width) in PakRt)
            {
                // Their glass is a part of the house, so the light comes in front of it.
                shape.Add(Patch, middle + Turned(0f, -0.07f, turn), Turned(width * 0.5f, 0f, turn), Vector3.up * 0.5f, 0.75f, 0.85f, true);
                windows.Add((middle, turn, width, false));
            }
            foreach ((Vector3 middle, float turn, float width, bool hasPorch) in windows)
            {
                Vector3 across = Turned(1f, 0f, turn), ahead = Turned(0f, -1f, turn);
                Vector3 foot = new Vector3(middle.x, 0f, middle.z);
                // Around the window, on its shutters and the wall.
                shape.Add(Patch, middle + ahead * 0.13f, across * (width * 0.5f + 0.75f), Vector3.up * 1.05f, 0.16f, 0.1f, true);
                if (hasPorch) shape.Add(Patch, foot + ahead * 0.78f + Vector3.up * OnPorch, across * (width * 0.5f + 0.45f), ahead * 0.72f, 0.3f, 0.3f, true);
                // It begins below the wall, so it is brightest close to the window.
                float near = hasPorch ? 0.9f : -0.9f, length = hasPorch ? 2.7f : 3.4f;
                shape.Add(Patch, foot + ahead * (near + length * 0.5f) + Vector3.up * OnGround, across * (width * 0.5f + 0.9f), ahead * (length * 0.5f), hasPorch ? 0.2f : 0.28f, 0.1f, true);
            }
            foreach (Vector3 lamp in KampungShapes.StreetLamps)
            {
                var ground = new Vector3(lamp.x, OnGround, lamp.z);
                shape.Add(Patch, ground, Vector3.right * 3.6f, Vector3.forward * 3f, 0.4f, 0f, false);
                shape.Round(Halo, lamp, 0.75f, 0.75f, 0);
            }
            for (int lamp = 0; lamp < Lamps; lamp++) shape.Round(HaloOfLamp, default, 0f, 1f, lamp);
            return shape;
        }

        /// <summary>A flat patch. "right" and "up" go from its middle to its sides.</summary>
        private void Add(float kind, Vector3 middle, Vector3 right, Vector3 up, float strength, float even, bool goesOut)
        {
            for (int corner = 0; corner < 4; corner++)
            {
                float x = corner % 2 * 2 - 1, y = corner / 2 * 2 - 1;
                Places.Add(middle + right * x + up * y);
                Corners.Add(new Vector4(x, y, strength, even));
                Kinds.Add(new Vector4(kind, 0f, goesOut ? 1f : 0f, 0f));
            }
        }

        /// <summary>All four corners at the same place. The shader moves them apart.</summary>
        private void Round(float kind, Vector3 middle, float wide, float strength, int lamp)
        {
            for (int corner = 0; corner < 4; corner++)
            {
                Places.Add(middle);
                Corners.Add(new Vector4(corner % 2 * 2 - 1, corner / 2 * 2 - 1, strength, 0f));
                Kinds.Add(new Vector4(kind, wide, 0f, lamp));
            }
        }

        /// <summary>The same turn as SolidShape.At.</summary>
        private static Vector3 Turned(float x, float z, float degrees)
        {
            float cos = (float)Math.Cos(degrees * Math.PI / 180), sin = (float)Math.Sin(degrees * Math.PI / 180);
            return new Vector3(x * cos + z * sin, 0f, z * cos - x * sin);
        }
    }
}
