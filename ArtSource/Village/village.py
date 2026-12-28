"""Builds the surroundings of the hotel for Hotel Juragan: the street, the rice fields (Sawah) and the square (Lapangan) and the market (Pasar).

    blender --background --factory-startup --python village.py -- OUTPUT_FOLDER KAMAR_01.PY COZY_YARD.PY ART_FOLDER VIEW [VIEW ...]

VIEW is map, street, fields, square, market, kids or fish; each writes one picture. Add "draft" for quick small ones, and
"light" for the pieces as they go into the game, with fewer triangles. "models" writes a .blend of each market piece instead. Places are the same as in the
game: metres, x goes east and y north (z in Unity), and the middle of the street in front of the hotel is 0, 0.
"""
import math
import random
import sys
from pathlib import Path

import bpy  # Before bmesh, which only exists once Blender is loaded.
import bmesh
from mathutils import Matrix, Vector

given = sys.argv[sys.argv.index("--") + 1:]
folder, art = Path(given[0]).resolve(), Path(given[3])
look = {"__name__": "cozy_yard"}
exec(Path(given[2]).read_text().rsplit("\nmain()", 1)[0], look)
Part, limb, turned, room = look["Part"], look["limb"], look["turned"], look["room"]
room["COLOURS"].update({
    "Rumput": "86B25C", "Rumput Muda": "A3C46C", "Padi": "8CC152", "Padi Tua": "D9BE55", "Air": "7FBFD0", "Lumpur": "8C6B4A",
    "Pematang": "B08A5C", "Aspal": "8A8C8E", "Garis": "F2EBD6", "Trotoar": "CFC8BA", "Pasir": "D9C39A", "Daun Tua": "3F7F4B",
    "Merah": "D9483B", "Kopi": "6B4A33", "Dinding Biru": "BFD7DC", "Dinding Persik": "F0CDB0", "Dinding Hijau": "CADBC0", "Kain": "E9A23B", "Kulit": "C68F65", "Kulit Terang": "DDAE86", "Rambut": "2E2623", "Ikan": "9DB4C0", "Ikan Merah": "E0705E", "Perut Ikan": "E6EDF0", "Es": "E4F1F6", "Ungu": "8D6BB0"})
scene = bpy.context.scene
LIGHT = "light" in given or "models" in given
FONT = Path(__file__).with_name("Baloo2-Bold.ttf")                                    # Without it Blender uses its own letters.
FRONT = Matrix.Rotation(math.pi, 4, "Z")


def store():
    return room["group"]("Models")


def put(item, x, y, turn=0.0, size=1.0, z=0.0):
    copy = item.copy()
    scene.collection.objects.link(copy)
    copy.location, copy.rotation_euler, copy.scale = (x, y, z), (0, 0, math.radians(turn)), (size,) * 3
    copy.hide_render = False
    return copy


def faces(part, polygons, slot):
    shape = bmesh.new()
    for polygon in polygons:
        shape.faces.new([shape.verts.new(p) for p in polygon])
    for face in shape.faces:
        face.material_index = slot
    part._join(shape, Matrix())


def roof(part, wide, deep, low, high, slot, y=0.0, x0=0.0):
    """Two slopes with rows of round clay tiles. The ridge runs from west to east."""
    half = deep / 2
    length = math.hypot(half, high - low)
    rows, columns = max(3, round(length / 0.42)), round(wide / 0.3)
    step = length / rows
    if LIGHT:                                                                        # Fewer, larger tiles with three sides that anyone sees.
        rows, columns = max(2, round(length / 0.95)), round(wide / 0.46)
        step = length / rows
    shape = bmesh.new()
    for side in (-1, 1):
        base = Matrix.Translation((x0, y, 0)) @ (Matrix() if side < 0 else FRONT)
        slope = math.atan2(high - low, half)
        plane = base @ Matrix.Translation((0, -half, low)) @ Matrix.Rotation(slope, 4, "X")
        # A thin slab and not a single face, or Blender can't tell which side is up and the game shows nothing between the tiles.
        top, under = ([shape.verts.new(plane @ Vector((x, t, h))) for x, t in ((-wide / 2, 0), (wide / 2, 0), (wide / 2, length), (-wide / 2, length))] for h in (0, -0.04))
        shape.faces.new(top)
        shape.faces.new(under[::-1])
        for k in range(4):
            shape.faces.new((under[k], under[(k + 1) % 4], top[(k + 1) % 4], top[k]))
        for row in range(rows):
            for i in range(columns):
                x, at = -wide / 2 + (i + 0.5) * wide / columns, row * step
                if LIGHT:
                    low_, high_ = ([shape.verts.new(plane @ Vector((x + a, t, h))) for a, h in ((-0.2, 0), (-0.11, up), (0.11, up), (0.2, 0))] for t, up in ((at - 0.03, 0.12), (at + step, 0.09)))
                    for k in range(3):
                        shape.faces.new((low_[k], low_[k + 1], high_[k + 1], high_[k]))
                    if row == 0:
                        shape.faces.new(low_[::-1])
                    continue
                rings = []
                for t, r in ((at - 0.03, 0.105), (at + step, 0.085)):
                    rings.append([shape.verts.new(plane @ Vector((x + r * math.cos(a), t, 0.015 + r * math.sin(a)))) for a in (0, math.pi / 4, math.pi / 2, 3 * math.pi / 4, math.pi)])
                for k in range(4):
                    shape.faces.new((rings[0][k], rings[0][k + 1], rings[1][k + 1], rings[1][k]))
                shape.faces.new(rings[0][::-1])
    for face in shape.faces:
        face.material_index = slot
    part._join(shape, Matrix())
    limb(part, (x0 - wide / 2 - 0.05, y, high + 0.05), (x0 + wide / 2 + 0.05, y, high + 0.05), 0.13, 0.13, slot, 8)


# ----- Buildings. Each looks south, and its pivot is the middle of its walls. -----

def house(name, wall, wide=6.2, deep=4.6, roster=True):
    """A neighbour's house in the hotel's look: light walls, wooden posts on stone feet, a clay roof and slim dark windows."""
    p = Part(name, wall, "Kayu Tua", "Genteng", "Semen", "Arang", "Langit", "Kayu Terang", "Seprai", "Hijau Botol")
    front, porch = -deep / 2, -deep / 2 - 1.7
    p.box((0, porch / 2 + front / 2 - 0.05, 0), (wide + 0.3, 1.9, 0.16), 3)
    p.box((0, 0, 0), (wide, deep, 2.75), 0)
    p.box((0, front - 0.01, 0.16), (wide + 0.02, 0.05, 0.3), 1)
    for x in (-wide / 2 + 0.2, 0.42, wide / 2 - 0.2):
        p.box((x, porch + 0.2, 0.16), (0.32, 0.32, 0.22), 3, 0.03)
        p.box((x, porch + 0.2, 0.3), (0.15, 0.15, 2.15), 1)
    p.box((0, porch + 0.2, 2.38), (wide, 0.12, 0.14), 1)
    for x, w in ((wide * 0.29, 1.7),) + (() if roster else ((-wide * 0.38, 0.8),)):
        p.box((x, front - 0.02, 0.8), (w, 0.08, 1.4), 4)
        p.box((x, front - 0.05, 0.86), (w - 0.12, 0.05, 1.28), 5)
        p.box((x, front - 0.08, 0.86), (0.05, 0.04, 1.28), 4)
        for side in (-1, 1):
            p.box((x + side * (w / 2 - 0.2), front - 0.07, 0.86), (0.24, 0.03, 1.28), 7)
    for side in (-1, 1):                                                              # A window in each side wall.
        p.box((side * wide / 2, 0.2, 0.9), (0.08, 1.4, 1.2), 4)
        p.box((side * (wide / 2 + 0.03), 0.2, 0.96), (0.06, 1.28, 1.08), 5)
    p.box((-wide * 0.14, front - 0.03, 0.16), (1.12, 0.08, 2.12), 4)
    for i in range(6):
        p.box((-wide * 0.14 - 0.42 + 0.168 * i, front - 0.08, 0.2), (0.155, 0.05, 2.02), 6)
    p.box((wide * 0.29, front - 0.45, 0.16), (1.5, 0.42, 0.4), 6, 0.02)               # A bench under the window.
    low, middle = 2.42, (porch + deep / 2) / 2
    roof(p, wide + 0.9, deep + 1.7 + 0.9, low, low + 1.75, 2, middle)
    for side in (-1, 1):                                                              # The walls under the roof.
        x = side * wide / 2
        faces(p, [((x, deep / 2, 2.6), (x, front, 2.7), (x, middle, low + 1.6))], 0)
    return p.place(store())


def hotel():
    """Eight rooms side by side is what the player may have at three stars. Here four, with the reception beside the gate."""
    p = Part("Hotel", "Seprai", "Kayu Tua", "Genteng", "Semen", "Arang", "Langit", "Kayu Terang", "Emas Lembut", "Kaca Susu")
    p.box((-2, 13, 0), (17, 3.8, 2.8), 0)
    p.box((-2, 10.3, 0), (17.4, 1.9, 0.14), 3)
    for i in range(4):
        x = -8 + 4 * i
        p.box((x, 11.08, 0.14), (1.12, 0.08, 2.12), 4)
        for k in range(6):
            p.box((x - 0.42 + 0.168 * k, 11.03, 0.18), (0.155, 0.05, 2.02), 6)
        p.box((x + 1.7, 11.08, 0.8), (1.6, 0.08, 1.35), 4)
        p.box((x + 1.7, 11.05, 0.86), (1.48, 0.06, 1.23), 5)
        p.box((x + 1.7, 11.02, 0.86), (0.05, 0.05, 1.23), 4)
    for i in range(5):
        x = -10.3 + 4.15 * i
        p.box((x, 9.55, 0.14), (0.34, 0.34, 0.22), 3, 0.03)
        p.box((x, 9.55, 0.3), (0.15, 0.15, 2.15), 1)
    p.box((-2, 9.55, 2.38), (17, 0.12, 0.14), 1)
    roof(p, 18, 6.6, 2.42, 4.3, 2, 12.2)
    p.box((4.4, 6.9, 0), (3, 2.2, 0.12), 3)                                          # The reception.
    p.box((4.4, 7.9, 0), (3, 0.2, 2.6), 0)
    p.box((4.4, 6.5, 0.12), (2.0, 0.6, 1.0), 6, 0.03)
    p.box((4.4, 6.5, 1.12), (2.2, 0.75, 0.07), 0, 0.02)
    for x in (3.1, 5.7):
        p.box((x, 5.95, 0.12), (0.13, 0.13, 2.3), 1)
    roof(p, 3.6, 3.0, 2.4, 3.3, 2, 6.9, 4.4)
    for x in (-1.75, 1.75):                                                          # The gate with the name.
        p.box((x, 4.3, 0), (0.4, 0.4, 2.7), 0, 0.03)
    p.box((0, 4.3, 2.7), (4.3, 0.55, 0.14), 4, 0.02)
    p.box((0, 4.2, 2.02), (3.0, 0.1, 0.6), 4, 0.02)
    p.box((0, 4.14, 2.1), (2.8, 0.04, 0.44), 0)
    for west, east in ((-7.4, -1.95), (1.95, 7)):                                    # A low white wall with wood on top.
        p.box(((west + east) / 2, 4.3, 0), (east - west, 0.24, 0.55), 0, 0.02)
        for i in range(int((east - west) / 0.22)):
            p.box((west + 0.15 + 0.22 * i, 4.3, 0.55), (0.12, 0.06, 0.5), 6)
    return p.place(store())


def warung():
    p = Part("Warung", "Dinding Persik", "Kayu Tua", "Genteng", "Semen", "Arang", "Kayu Terang", "Merah", "Seprai", "Kain", "Hijau Botol")
    p.box((0, 0, 0), (5, 3, 2.6), 0)
    p.box((0, -2.1, 0), (5.2, 1.4, 0.14), 3)
    p.box((0, -1.5, 0.9), (3.6, 0.06, 1.3), 4)
    p.box((0, -1.75, 0.14), (3.8, 0.55, 0.85), 5, 0.02)
    for i in range(9):
        p.tube((-1.6 + 0.4 * i, -1.75, 0.99), 0.1, 0.26, (6, 8, 9, 7)[i % 4], None, 8)
    for i in range(12):                                                              # A striped awning.
        p.box((-2.42 + 0.44 * i, -2.15, 2.2), (0.44, 1.45, 0.05), (6, 7)[i % 2], 0, (14, 0, 0))
    for x in (-2.4, 2.4):
        p.box((x, -2.7, 0.14), (0.1, 0.1, 2.0), 1)
    roof(p, 5.7, 3.9, 2.55, 3.9, 2, 0)
    return p.place(store())


def pendopo():
    """The village hall: an open floor under a joglo roof."""
    p = Part("Prop_Pendopo_01", "Semen", "Kayu Tua", "Genteng", "Ubin Terang", "Genteng", "Emas Lembut", "Kayu Terang")
    p.box((0, 0, 0), (7.4, 6.2, 0.22), 0)
    p.box((0, 0, 0.22), (6.8, 5.6, 0.2), 3)
    p.box((0, -3.35, 0), (2, 0.6, 0.12), 0)
    for x in (-3.1, -1.1, 1.1, 3.1):
        for y in (-2.5, 2.5):
            p.box((x, y, 0.42), (0.34, 0.34, 0.2), 0, 0.03)
            p.box((x, y, 0.6), (0.17, 0.17, 2.0), 1)
    for x in (-1.3, 1.3):
        for y in (-1, 1):
            p.box((x, y, 0.42), (0.22, 0.22, 3), 1)
    for y in (-2.5, 2.5):
        p.box((0, y, 2.5), (6.6, 0.16, 0.18), 1)
    for x in (-3.1, 3.1):
        p.box((x, 0, 2.5), (0.16, 5.2, 0.18), 1)
    top = roof_of(p)
    rings = ((4.1, 3.5, 2.5), (1.9, 1.5, 3.35), (1.15, 0.15, 4.75))                   # Low outside and steep in the middle.
    for (x, y, z), (x2, y2, z2) in zip(rings, rings[1:]):
        for turn in range(4):
            wide, deep, wide2, deep2 = (x, y, x2, y2) if turn % 2 == 0 else (y, x, y2, x2)
            slope(top, wide, deep, z, wide2, deep2, z2, turn * 90, 2)
    limb(top, (-1.25, 0, 4.78), (1.25, 0, 4.78), 0.13, 0.13, 4, 8)
    for x in (-1.25, 1.25):
        top.ball((x, 0, 4.75), 0.18, 5)
    for x in (-2, 2):
        p.box((x, 1.7, 0.42), (1.5, 0.45, 0.45), 6, 0.02)
    return finish(p, top)


def slope(p, wide, deep, z, wide2, deep2, z2, turn, slot):
    """One side of a roof that gets narrower towards the top, with tiles in columns."""
    base = Matrix.Rotation(math.radians(turn), 4, "Z")
    shape = bmesh.new()
    a, b, c, d = Vector((-wide, -deep, z)), Vector((wide, -deep, z)), Vector((wide2, -deep2, z2)), Vector((-wide2, -deep2, z2))
    shape.faces.new([shape.verts.new(base @ v) for v in (a, b, c, d)])
    up = (d + c) / 2 - (a + b) / 2
    out = Vector((1, 0, 0)).cross(up).normalized()
    count = max(2, round(2 * wide / 0.32))
    rows = max(2, round(up.length / 0.42))
    if LIGHT:
        count, rows = max(2, round(2 * wide / 0.5)), max(1, round(up.length / 1.0))
    for row in range(rows):
        t, t2 = row / rows, (row + 1) / rows
        for i in range(count):
            x = -wide + (i + 0.5) * 2 * wide / count
            if abs(x) > wide + (wide2 - wide) * t2 - 0.02:
                continue
            rings = []
            if LIGHT:                                                                 # Three sides, like in roof().
                low, high = ([shape.verts.new(base @ (Vector((x + e, -deep, z)) + up * s + out * h)) for e, h in ((-0.2, 0.01), (-0.11, rise), (0.11, rise), (0.2, 0.01))] for s, rise in ((t - 0.02, 0.12), (t2, 0.09)))
                for k in range(3):
                    shape.faces.new((low[k], low[k + 1], high[k + 1], high[k]))
                if row == 0:
                    shape.faces.new(low[::-1])
                continue
            for s, r in ((t - 0.02, 0.105), (t2, 0.085)):
                at = Vector((x, -deep, z)) + up * s
                rings.append([shape.verts.new(base @ (at + Vector((r * math.cos(g), 0, 0)) + out * (0.015 + r * math.sin(g)))) for g in (0, math.pi / 4, math.pi / 2, 3 * math.pi / 4, math.pi)])
            for k in range(4):
                shape.faces.new((rings[0][k], rings[0][k + 1], rings[1][k + 1], rings[1][k]))
            shape.faces.new(rings[0][::-1])
    for face in shape.faces:
        face.material_index = slot
    p._join(shape, Matrix())
    for side in (-1, 1):
        limb(p, base @ Vector((side * wide, -deep, z + 0.04)), base @ Vector((side * wide2, -deep2, z2 + 0.04)), 0.09, 0.09, slot, 6)


def saung():
    """A bamboo hut on legs to sit in, beside the rice."""
    p = Part("Prop_Saung_01", "Bambu", "Kayu Tua", "Genteng", "Kain", "Hijau Botol", "Seprai")
    for x in (-1.2, 1.2):
        for y in (-0.95, 0.95):
            limb(p, (x, y, 0), (x, y, 2.35), 0.075, 0.065, 1, 8)
    p.box((0, 0, 0.5), (2.8, 2.3, 0.1), 1)
    for i in range(12):
        p.box((-1.28 + 0.232 * i, 0, 0.6), (0.2, 2.3, 0.04), 0, 0.01)
    for y in (0.95,):
        for z in (0.95, 1.2):
            limb(p, (-1.2, y, z), (1.2, y, z), 0.035, 0.035, 0, 6)
    for x in (-1.2, 1.2):
        limb(p, (x, -0.95, 1.1), (x, 0.95, 1.1), 0.035, 0.035, 0, 6)
    p.box((0, 0.1, 0.64), (0.9, 0.6, 0.26), 1, 0.02)
    for x, s in ((-0.75, 3), (0.75, 4)):
        p.cushion((x, 0.1, 0.64), (0.5, 0.5, 0.16), s)
    p.tube((0.15, 0.1, 0.9), 0.06, 0.12, 5, None, 10)
    p.box((0, -1.35, 0.2), (0.8, 0.35, 0.06), 0)
    roof(p, 3.5, 3.2, 2.2, 3.15, 2, 0)
    return p.place(store())


def cart(name, colour, sign):
    """A food cart with wheels, an awning and glass jars."""
    p = Part(name, "Kayu Terang", colour, "Seprai", "Arang", "Langit", sign, "Kuning Papan", "Kaca Susu")
    p.box((0, 0, 0.45), (1.7, 0.8, 0.62), 1, 0.03)
    p.box((0, 0, 1.07), (1.86, 0.95, 0.06), 0, 0.01)
    p.box((-0.3, 0.05, 1.13), (0.95, 0.55, 0.5), 4, 0.01)
    p.box((-0.3, 0.05, 1.63), (1.0, 0.6, 0.04), 0)
    for i in range(3):
        p.ball((-0.6 + 0.3 * i, -0.3, 1.16), 0.07, 6)
    p.tube((0.55, 0, 1.13), 0.2, 0.32, 3, None, 14)
    for x in (-0.55, 0.55):
        for y in (-0.42, 0.42):
            p.tube((x, y + 0.03, 0.28), 0.28, 0.06, 3, None, 16, (90, 0, 0))
            p.tube((x, y + (0.045 if y > 0 else -0.045), 0.28), 0.1, 0.05, 6, None, 10, (90, 0, 0))
    for x in (-0.85, 0.85):
        for y in (-0.4, 0.4):
            p.box((x, y, 1.1), (0.05, 0.05, 1.05), 0)
    for i in range(7):
        p.box((-0.93 + 0.31 * i, -0.1, 2.12), (0.31, 1.5, 0.05), (1, 2)[i % 2], 0, (9, 0, 0))
        p.box((-0.93 + 0.31 * i, -0.84, 1.84), (0.31, 0.03, 0.2), (1, 2)[i % 2])
    p.box((0, -0.42, 0.62), (1.2, 0.03, 0.3), 5, 0.01)
    p.ball((0, -0.6, 1.72), 0.08, 7)
    return p.place(store())


def table():
    p = Part("Prop_StallTable_01", "Kayu Terang", "Arang", "Kuning Papan", "Merah")
    p.box((0, 0, 0.7), (1.5, 0.7, 0.06), 0, 0.02)
    for x in (-0.6, 0.6):
        p.box((x, 0, 0), (0.08, 0.5, 0.7), 1)
    for x, y, s in ((-0.45, -0.7, 3), (0.45, -0.7, 2), (-0.45, 0.7, 2), (0.45, 0.7, 3)):
        p.tube((x, y, 0), 0.2, 0.44, s, 0.16, 12)
    p.tube((0.1, 0.05, 0.76), 0.05, 0.16, 3, None, 8)
    return p.place(store())


# ----- The market and the warungs -----

def words(text, at, high, colour="Seprai", turn=0.0):
    """Letters that stand upright and look south."""
    data = bpy.data.curves.new(text, "FONT")
    data.body, data.size, data.align_x, data.align_y, data.extrude = text, high, "CENTER", "CENTER", 0.01
    if len(given) and FONT.exists():
        data.font = bpy.data.fonts.load(str(FONT), check_existing=True)
    item = bpy.data.objects.new(text, data)
    data.materials.append(room["material"](colour))
    item.location, item.rotation_euler = at, (math.pi / 2, 0, math.radians(turn))
    scene.collection.objects.link(item)


def open_ring(p, at, low, high, tall, slot, sides):
    """The outside of a basket or a tub, without the bottom that nobody sees."""
    shape = bmesh.new()
    rings = [[shape.verts.new((r * math.cos(math.tau * i / sides), r * math.sin(math.tau * i / sides), z)) for i in range(sides)] for r, z in ((low, 0), (high, tall))]
    for i in range(sides):
        shape.faces.new((rings[0][i], rings[0][(i + 1) % sides], rings[1][(i + 1) % sides], rings[1][i]))
    for face in shape.faces:
        face.material_index = slot
    p._join(shape, Matrix.Translation(at))


def gem(p, at, radius, slot, seed=0):
    """A small round thing with only 16 triangles: six sides and a top."""
    shape = bmesh.new()
    ring = [shape.verts.new((radius * math.cos(math.tau * i / 6 + seed), radius * math.sin(math.tau * i / 6 + seed), 0)) for i in range(6)]
    upper = [shape.verts.new((0.6 * radius * math.cos(math.tau * i / 6 + seed), 0.6 * radius * math.sin(math.tau * i / 6 + seed), 0.75 * radius)) for i in range(6)]
    for i in range(6):
        shape.faces.new((ring[i], ring[(i + 1) % 6], upper[(i + 1) % 6], upper[i]))
    shape.faces.new(upper)
    for face in shape.faces:
        face.material_index = slot
    p._join(shape, Matrix.Translation(at))


def basket(p, x, y, z, slot, seed, wood):
    """A round basket full of vegetables or fruit."""
    chance = random.Random(seed)
    if LIGHT:
        open_ring(p, (x, y, z), 0.19, 0.27, 0.16, wood, 8)
        for i in range(5):
            a, r = math.tau * i / 4 + seed, 0 if i == 4 else 0.13
            gem(p, (x + r * math.cos(a), y + r * math.sin(a), z + 0.16 + (0.07 if i == 4 else 0)), 0.125 + 0.015 * chance.random(), slot, i)
        return
    p.tube((x, y, z), 0.2, 0.16, wood, 0.26, 12)
    for i in range(7):
        a, r = math.tau * i / 6, 0 if i == 6 else 0.15
        p.ball((x + r * math.cos(a), y + r * math.sin(a), z + 0.13 + (0.06 if i == 6 else 0)), 0.085 + 0.015 * chance.random(), slot)


def roof_of(p):
    """What covers people under it is a model of its own in the game, which goes away without the rest. In the pictures it is one thing."""
    return Part(p.name + "_Roof", *p.materials) if "models" in given else p


def finish(p, top):
    if top is not p:
        top.place(store())
    return p.place(store())


def stall(name, cloth, goods):
    """A market stall: a wooden table with baskets under a cloth on bamboo poles."""
    p = Part(name, "Kayu Terang", "Bambu", cloth, "Seprai", *goods)
    top = roof_of(p)
    p.box((0, 0, 0), (2.3, 1.1, 0.72), 0, 0.02)
    p.box((0, -0.1, 0.72), (2.5, 1.4, 0.06), 0, 0.01)
    p.box((0, -0.58, 0.3), (2.3, 0.04, 0.42), 2)
    for i in range(4):
        for j in range(2):
            basket(p, -0.9 + 0.6 * i, -0.42 + 0.55 * j, 0.78, 4 + (i + 2 * j) % len(goods), 7 * i + j, 1)
    # The cloth hangs behind the table, above the seller, and is highest in front. So their face can be seen from the road.
    for x in (-1.25, 1.25):
        limb(p, (x, 0.48, 0), (x, 0.48, 2.5), 0.04, 0.035, 1)
        limb(p, (x, 1.6, 0), (x, 1.6, 2.24), 0.04, 0.035, 1)
    top.sheet(2.9, 1.4, lambda x, y: -0.22 * y - 0.08 * math.cos(math.pi * x / 1.45), 0.03, 2, 6 if LIGHT else 8, 1 if LIGHT else 6, Matrix.Translation((0, 1.05, 2.4)))
    for x in (-0.95, 0, 0.95):                                                       # Pale stripes on the cloth.
        top.sheet(0.3, 1.42, lambda a, y, x=x: -0.22 * y - 0.08 * math.cos(math.pi * (x + a) / 1.45) + 0.012, 0.03, 3, 2, 1 if LIGHT else 6, Matrix.Translation((x, 1.05, 2.4)))
    return finish(p, top)


def market_hall():
    """Los pasar: a long open hall with white posts, a raised middle roof and tiled counters."""
    p = Part("Prop_MarketHall_01", "Seprai", "Kayu Tua", "Genteng", "Semen", "Ubin Terang", "Hijau Botol", "Arang", "Kain", "Merah", "Daun", "Bambu", "Kuning Papan", "Es", "Ikan", "Perut Ikan", "Ikan Merah")
    top = roof_of(p)
    p.box((0, 0, 0), (17, 7, 0.18), 3)
    p.box((0, 0, 0.18), (16.5, 6.5, 0.03), 4)
    for i in range(6):
        for y in (-3, 3):
            x = -7.75 + 3.1 * i
            p.box((x, y, 0.18), (0.4, 0.4, 0.75), 2, 0.02)
            p.box((x, y, 0.9), (0.26, 0.26, 1.75), 0)
    for y in (-3, 3):
        top.box((0, y, 2.6), (16.2, 0.2, 0.2), 1)
    for i in range(5):                                                               # A counter between every two posts.
        x = -6.2 + 3.1 * i
        p.box((x, -1.9, 0.2), (2.3, 0.9, 0.8), 0, 0.02)
        p.box((x, -2.36, 0.3), (2.3, 0.03, 0.5), 5)
        p.box((x, -1.9, 1.0), (2.45, 1.05, 0.06), 4, 0.01)
        if i in (1, 3):                                                              # Fish on ice.
            p.box((x, -1.95, 1.06), (2.3, 0.9, 0.08), 12, 0.02)
            for k in range(0, 8, 2 if LIGHT else 1):
                fish(p, Vector((x - 0.85 + 0.56 * (k % 4), -2.12 + 0.36 * (k // 4), 1.19)), 0.5, 25, 15 if k % 3 == 1 else 13, 14, 6)
            continue
        for k in range(3):
            basket(p, x - 0.72 + 0.72 * k, -2.0, 1.06, (7, 8, 9, 11)[(i + k) % 4], i * 5 + k, 10)
    p.box((0, 2.9, 0.2), (16, 0.15, 0.85), 0)                                         # Low, so it never covers whoever is inside.
    roof(top, 17.6, 8.2, 2.65, 4.3, 2, 0)
    top.box((0, 0, 3.7), (7, 2.2, 1.1), 0)                                              # The raised middle, with openings for air.
    for i in range(9):
        top.box((-2.8 + 0.7 * i, -1.1, 4.2), (0.45, 0.04, 0.4), 6)
    roof(top, 7.8, 3.6, 4.75, 5.6, 2, 0)
    return finish(p, top)


def small_warung(name, wall, cloth):
    """A small place to eat: an open front with a counter, stools and a striped edge below the roof."""
    p = Part(name, wall, "Kayu Tua", "Genteng", "Semen", "Arang", "Kayu Terang", cloth, "Seprai", "Kuning Papan", "Kaca Susu", "Merah")
    p.box((0, 0, 0), (4.4, 3, 2.6), 0)
    p.box((0, -2.2, 0), (4.8, 1.6, 0.14), 3)
    p.box((0, -1.5, 0.95), (3.4, 0.06, 1.3), 4)
    # Between the wall and the counter is room for whoever cooks.
    p.box((0, -2.3, 0.14), (3.6, 0.5, 0.86), 5, 0.02)
    p.box((0, -2.3, 1.0), (3.75, 0.62, 0.05), 7, 0.01)
    p.box((-0.95, -2.28, 1.05), (1.2, 0.4, 0.42), 9, 0.01)
    p.tube((0.75, -2.25, 1.05), 0.16, 0.26, 4, None, 12)
    for i in range(3):
        p.tube((1.15 + 0.22 * i, -2.35, 1.05), 0.055, 0.12, (10, 7, 8)[i], None, 8)
    for i in range(4):
        p.tube((-1.3 + 0.87 * i, -2.78, 0.14), 0.19, 0.5, (8, 10)[i % 2], 0.15, 12)
    for i in range(10):
        p.box((-2.03 + 0.45 * i, -1.99, 2.3), (0.45, 0.04, 0.27), (6, 7)[i % 2])     # Only a short striped edge, so the cook can be seen.
    roof(p, 5.1, 3.9, 2.55, 3.8, 2, 0)
    return p.place(store())


def market_paving():
    """The floor of the market with its joints, 25 by 18.4 metres."""
    p = Part("Ground_MarketPaving_01", "Ubin Terang", "Ubin Sela", "Semen")
    faces(p, [((-12.5, -9.2, 0.04), (12.5, -9.2, 0.04), (12.5, 9.2, 0.04), (-12.5, 9.2, 0.04))], 1)
    columns, rows, joint = 12, 9, 0.03
    wide, deep = 25 / columns, 18.4 / rows
    for i in range(columns):
        for j in range(rows):
            x, y = -12.5 + i * wide, -9.2 + j * deep
            corners = ((x + joint, y + joint), (x + wide - joint, y + joint), (x + wide - joint, y + deep - joint), (x + joint, y + deep - joint))
            faces(p, [[(a, b, 0.05) for a, b in corners]], 2 if (i * 5 + j * 3) % 11 == 0 else 0)
    return p.place(store())


def crates():
    p = Part("Prop_Crates_01", "Kayu Terang", "Merah", "Daun", "Kain")
    for x, y, z, s in ((0, 0, 0, 1), (0.72, 0.05, 0, 3), (0.32, 0.02, 0.4, 2)):
        p.box((x, y, z), (0.62, 0.45, 0.36), 0, 0.01)
        for i in range(6):
            p.ball((x - 0.2 + 0.2 * (i % 3), y - 0.1 + 0.2 * (i // 3), z + 0.33), 0.1, s)
    return p.place(store())


def becak():
    """A becak: two wheels and a seat with a hood in front, and the driver's saddle behind."""
    p = Part("Prop_Becak_01", "Merah", "Kuning Papan", "Arang", "Kursi Biru", "Seprai")
    for y in (-0.5, 0.5):
        p.ring((-0.35, y, 0.33), 0.32, 0.04, 2, 18, (90, 0, 0))
        p.tube((-0.35, y + 0.03, 0.33), 0.05, 0.06, 4, None, 8, (90, 0, 0))
    p.ring((1.15, 0, 0.33), 0.32, 0.04, 2, 18, (90, 0, 0))
    p.box((-0.4, 0, 0.35), (0.85, 0.9, 0.35), 0, 0.04)
    p.box((-0.3, 0, 0.7), (0.55, 0.82, 0.12), 3, 0.03)
    p.box((-0.02, 0, 0.7), (0.1, 0.86, 0.6), 0, 0.03)
    p.box((-0.3, 0, 1.55), (0.9, 0.98, 0.06), 1, 0.02, (0, 8, 0))
    for y in (-0.42, 0.42):
        limb(p, (0, y, 0.8), (0, y, 1.56), 0.02, 0.02, 2)
        limb(p, (-0.66, y, 0.6), (-0.68, y, 1.6), 0.02, 0.02, 2)
    limb(p, (0.0, 0, 0.55), (1.15, 0, 0.33), 0.035, 0.035, 0)
    limb(p, (0.8, 0, 0.4), (0.75, 0, 0.92), 0.03, 0.03, 0)
    p.cushion((0.78, 0, 0.9), (0.32, 0.2, 0.1), 2)
    return p.place(store())


def flowerbed():
    p = Part("Plant_Flowers_01", "Daun", "Kembang Sepatu", "Kuning Papan", "Seprai", "Rumput Muda")
    chance = random.Random(9)
    for i in range(16):
        x, y = chance.uniform(-1.1, 1.1), chance.uniform(-0.35, 0.35)
        p.ball((x, y, 0.0), chance.uniform(0.13, 0.19), (0, 4)[i % 2], 0.1, i)
        look["flower"](p, (x, y - 0.05, chance.uniform(0.2, 0.3)), 0.1, (0, -0.4, 1), 1 + i % 3, 2 if i % 3 != 1 else 3)
    return p.place(store())


# ----- Children and fish -----

def kid(name, skin, hair, shirt, trousers, arms=((20, 15), (-20, 15)), legs=((0, 0), (0, 0)), lean=0, long_hair=False, lift=0.0):
    """A child of about 1.15 metres in the style of the other characters, looking south. Angles are in degrees: arms are
    (forwards, outwards) and legs are (hip forwards, knee back), first for the left side of the picture."""
    p = Part(name, skin, hair, shirt, trousers, "Arang", "Seprai", "Merah")
    tip = Matrix.Translation((0, 0, 0.42 + lift)) @ Matrix.Rotation(math.radians(lean), 4, "X")

    def at(x, y, z):
        return tip @ Vector((x, y, z))

    for side, (hip, knee) in zip((-1, 1), legs or ()):
        a, b = math.radians(hip), math.radians(hip - knee)
        start = Vector((side * 0.085, 0, 0.44 + lift))
        middle = start + 0.21 * Vector((0, -math.sin(a), -math.cos(a)))
        end = middle + 0.19 * Vector((0, -math.sin(b), -math.cos(b)))
        limb(p, start, middle, 0.088, 0.08, 3, 10)
        limb(p, middle, end, 0.052, 0.045, 0, 8)
        p.cushion(end + Vector((0, -0.035 * math.cos(b), -0.035)), (0.11, 0.19, 0.075), 6)
    chest = bmesh.new()
    rings = [[chest.verts.new(at(rx * math.cos(math.tau * i / 14), ry * math.sin(math.tau * i / 14), z)) for i in range(14)] for rx, ry, z in ((0.16, 0.12, -0.03), (0.185, 0.14, 0.03), (0.175, 0.13, 0.2), (0.12, 0.09, 0.32), (0.06, 0.05, 0.35))]
    for low, high in zip(rings, rings[1:]):
        for i in range(14):
            chest.faces.new((low[i], low[(i + 1) % 14], high[(i + 1) % 14], high[i]))
    chest.faces.new(rings[0][::-1])
    chest.faces.new(rings[-1])
    for face in chest.faces:
        face.material_index = 2
    p._join(chest, Matrix())
    for side, (ahead, out) in zip((-1, 1), arms):
        a, o = math.radians(ahead), math.radians(out)
        way = Vector((side * math.sin(o), -math.sin(a) * math.cos(o), -math.cos(a) * math.cos(o)))
        way = tip.to_3x3() @ way
        shoulder = at(side * 0.13, 0, 0.27)
        limb(p, shoulder, shoulder + way * 0.14, 0.066, 0.062, 2, 9)
        limb(p, shoulder + way * 0.13, shoulder + way * 0.29, 0.04, 0.036, 0, 8)
        ball(p, shoulder + way * 0.31, 0.05, 0)
    limb(p, at(0, 0, 0.32), at(0, 0, 0.42), 0.055, 0.055, 0, 8)
    ball(p, at(0, 0, 0.57), 0.215, 0, 2 if LIGHT else 3)                              # The head, large like on the others.
    for side in (-1, 1):
        ball(p, at(side * 0.21, 0.01, 0.55), 0.045, 0, 1 if LIGHT else 2)
        ball(p, at(side * 0.075, -0.195, 0.575), 0.032, 4, 1 if LIGHT else 2)
        ball(p, at(side * 0.068, -0.222, 0.588), 0.01, 5, 0 if LIGHT else 2)
    ball(p, at(0, -0.215, 0.525), 0.024, 0, 1 if LIGHT else 2)
    smile = [at(0.055 * math.cos(math.pi * (1 + k / 6)), -0.2, 0.485 + 0.028 * math.sin(math.pi * (1 + k / 6))) for k in range(7)]
    for a, b in zip(smile, smile[1:]):
        limb(p, a, b, 0.008, 0.008, 6, 5)
    cap = bmesh.new()                                                                # Hair: the upper and back part of a larger ball.
    bmesh.ops.create_uvsphere(cap, u_segments=18, v_segments=12, radius=0.238)
    gone = [v for v in cap.verts if v.co.z < (0.1 if v.co.y < -0.06 else 0.02 if v.co.y < 0.04 else -0.1)]
    bmesh.ops.delete(cap, geom=gone, context="VERTS")
    for face in cap.faces:
        face.material_index = 1
    p._join(cap, tip @ Matrix.Translation((0, 0.012, 0.58)))
    if long_hair:
        for side in (-1, 1):                                                          # Two bunches with red ties.
            ball(p, at(side * 0.225, 0.06, 0.66), 0.035, 6)
            limb(p, at(side * 0.24, 0.06, 0.66), at(side * 0.31, 0.09, 0.46), 0.06, 0.028, 1, 8)
    else:
        for k in range(6):
            limb(p, at(-0.13 + 0.052 * k, -0.14, 0.72 + 0.02 * (k % 2)), at(-0.145 + 0.058 * k, -0.2, 0.66), 0.045, 0.012, 1, 6)
    return p.place(store(), smooth=True)


def kid_leg(name, skin, trousers):
    """One leg of a child for the game, which swings it. Its place is the hip, 0.44 metres high."""
    p = Part(name + "_Leg", skin, trousers, "Merah")
    limb(p, Vector((0, 0, 0.02)), Vector((0, 0, -0.21)), 0.088, 0.08, 1, 8)
    limb(p, Vector((0, 0, -0.21)), Vector((0, 0, -0.4)), 0.052, 0.045, 0, 6)
    p.cushion((0, -0.035, -0.44), (0.11, 0.19, 0.075), 2)
    return p.place(store(), smooth=True)


# Name, skin, hair, shirt, trousers, arms and long hair: three play football, two turn the rope for the sixth, and one has a kite.
KIDS = (("Character_Kid_01", "Kulit", "Rambut", "Merah", "Arang", ((-40, 35), (45, 40)), False), ("Character_Kid_02", "Kulit Terang", "Rambut", "Kursi Biru", "Seprai", ((-50, 25), (50, 25)), False),
        ("Character_Kid_03", "Kulit", "Rambut", "Kuning Papan", "Kursi Biru", ((25, 70), (25, 70)), False), ("Character_Kid_04", "Kulit Terang", "Rambut", "Kembang Sepatu", "Ungu", ((35, 12), (35, 40)), True),
        ("Character_Kid_05", "Kulit", "Rambut", "Hijau Botol", "Kain", ((35, 12), (35, 40)), False), ("Character_Kid_06", "Kulit", "Kopi", "Kain", "Merah", ((-20, 75), (-20, 75)), True),
        ("Character_Kid_07", "Kulit Terang", "Rambut", "Ungu", "Arang", ((150, 10), (115, 10)), False))


def kid_pieces():
    for name, skin, hair, shirt, trousers, arms, long_hair in KIDS:
        kid(name, skin, hair, shirt, trousers, arms, None, 0, long_hair)
        kid_leg(name, skin, trousers)


def square_ground():
    """The lapangan with its field, and the lane to it from the street. The place is the middle of the square."""
    p = Part("Ground_Square_01", "Pasir", "Ubin Terang", "Rumput Muda", "Garis", "Semen")

    def flat(x, y, wide, deep, z, slot):                                              # Not a single face, or Blender can't tell which side is up.
        p.box((x, y, z - 0.03), (wide, deep, 0.03), slot)

    flat(0, 14.6, 2.4, 18, 0.045, 0)                                                  # The lane.
    for side in (-1, 1):
        flat(side * 1.27, 14.6, 0.16, 18, 0.05, 4)
    flat(0, 0, 25.6, 12.6, 0.05, 0)
    for y in (-6.2, 6.0):
        flat(0, y, 27, 1.1, 0.06, 1)
    for x in (-12.95, 12.95):
        flat(x, -0.1, 1.1, 11.2, 0.06, 1)
    flat(2.2, -0.9, 11, 6.6, 0.065, 2)
    for x, y, wide, deep in ((2.2, 2.3, 10.8, 0.08), (2.2, -4.1, 10.8, 0.08), (-3.2, -0.9, 0.08, 6.4), (7.6, -0.9, 0.08, 6.4), (2.2, -0.9, 0.08, 6.4)):
        flat(x, y, wide, deep, 0.08, 3)
    for i in range(20):                                                               # The circle in the middle.
        a = math.tau * (i + 0.5) / 20
        p.box((2.2 + 1.1 * math.cos(a), -0.9 + 1.1 * math.sin(a), 0.05), (0.08, 0.36, 0.03), 3, 0, (0, 0, math.degrees(a)))
    return p.place(store())


def ball(p, at, radius, slot, fine=2):
    shape = bmesh.new()
    bmesh.ops.create_icosphere(shape, subdivisions=fine, radius=radius)
    for face in shape.faces:
        face.material_index = slot
    p._join(shape, Matrix.Translation(at))


def football():
    p = Part("Prop_Football_01", "Seprai", "Arang")
    ball(p, Vector((0, 0, 0.14)), 0.14, 0, 2 if LIGHT else 3)
    for v in ((0, -0.8, 0.6), (0.85, 0, 0.5), (-0.85, 0, 0.5), (0, 0.6, 0.8), (0.5, -0.7, -0.4), (-0.5, -0.7, -0.3)):
        ball(p, Vector((0, 0, 0.14)) + Vector(v).normalized() * 0.112, 0.036, 1, 1)
    item = p.place(store(), smooth=True)
    if "models" in given:                                                            # In the game it rolls around its middle.
        item.data.transform(Matrix.Translation((0, 0, -0.14)))
    return item


def rope():
    """A skipping rope held by two children, 2.6 metres apart."""
    p = Part("Prop_SkippingRope_01", "Merah")
    points = [Vector((-1.12 + 0.14 * i, 0, 0.62 - 0.56 * math.sin(math.pi * i / 16))) for i in range(17)]
    for a, b in zip(points, points[1:]):
        limb(p, a, b, 0.018, 0.018, 0, 6)
    item = p.place(store())
    if "models" in given:                                                            # In the game it turns around the line between the hands.
        item.data.transform(Matrix.Translation((0, 0, -0.62)))
    return item


def kite():
    p = Part("Prop_Kite_01", "Merah", "Kuning Papan", "Kayu Terang", "Seprai")
    faces(p, [((0, 0, 0.6), (-0.45, 0, 0.12), (0, 0, 0.12))], 0)
    faces(p, [((0, 0, 0.6), (0, 0, 0.12), (0.45, 0, 0.12))], 1)
    faces(p, [((0, 0, -0.6), (0, 0, 0.12), (-0.45, 0, 0.12))], 1)
    faces(p, [((0, 0, -0.6), (0.45, 0, 0.12), (0, 0, 0.12))], 0)
    limb(p, (0, 0.01, -0.6), (0, 0.01, 0.6), 0.012, 0.012, 2, 5)
    limb(p, (-0.45, 0.01, 0.12), (0.45, 0.01, 0.12), 0.012, 0.012, 2, 5)
    for i in range(6):
        p.box((0.05 * math.sin(i * 1.4), 0, -0.78 - 0.16 * i), (0.14, 0.02, 0.07), (0, 1, 3)[i % 3], 0, (0, 25 * (-1) ** i, 0))
    return p.place(store())


def fish(p, at, size, turn, top, belly, dark, tilt=0.0):
    """One whole fish on its side: a round body, a tail, fins and an eye."""
    turned_ = Matrix.Translation(at) @ Matrix.Rotation(math.radians(tilt), 4, "X") @ Matrix.Rotation(math.radians(turn), 4, "Z") @ Matrix.Scale(size, 4)
    body = bmesh.new()
    bmesh.ops.create_uvsphere(body, u_segments=6 if LIGHT else 12, v_segments=4 if LIGHT else 8, radius=1)
    for v in body.verts:
        x = v.co.x
        v.co = Vector((x * 0.42, v.co.y * (0.17 - 0.05 * x), v.co.z * 0.075))
    for face in body.faces:
        face.material_index = belly if face.calc_center_median().y < -0.05 else top
    p._join(body, turned_)
    fins = bmesh.new()
    for shape in (((0.36, 0, 0.01), (0.58, 0.17, 0.01), (0.52, 0, 0.01), (0.58, -0.17, 0.01)), ((-0.1, 0.14, 0.01), (0.02, 0.24, 0.01), (0.2, 0.11, 0.01)), ((-0.05, 0.0, 0.08), (0.1, -0.05, 0.085), (0.08, 0.04, 0.085))):
        fins.faces.new([fins.verts.new(v) for v in shape]).material_index = top if len(shape) == 4 else dark
    p._join(fins, turned_)
    if LIGHT:
        faces(p, [[turned_ @ Vector((-0.29 + a, 0.03 + b, 0.075)) for a, b in ((-0.025, 0), (0, -0.025), (0.025, 0), (0, 0.025))]], dark)
        return
    ball(p, turned_ @ Vector((-0.29, 0.03, 0.055)), 0.028 * size, dark, 1)


def fish_stall():
    """Fresh fish on ice, sloping towards the customer, with a tub of live fish, a basket of prawns and a scale."""
    p = Part("Prop_FishStall_01", "Kayu Terang", "Bambu", "Kursi Biru", "Seprai", "Es", "Ikan", "Perut Ikan", "Ikan Merah", "Arang", "Air", "Kain")
    top = roof_of(p)
    p.box((0, 0.1, 0), (2.7, 0.9, 0.7), 0, 0.02)
    p.box((0, -0.36, 0.12), (2.7, 0.05, 0.5), 2)
    slant, middle = 16, Vector((0, -0.18, 0.84))
    p.box((0, -0.18, 0.74), (2.8, 1.25, 0.14), 3, 0.02, (slant, 0, 0))
    p.box((0, -0.18, 0.82), (2.66, 1.12, 0.08), 4, 0.02, (slant, 0, 0))
    chance = random.Random(2)
    for i in range(14 if LIGHT else 46):                                             # Crushed ice.
        x, y = chance.uniform(-1.28, 1.28), chance.uniform(-0.5, 0.5)
        p.box((x, -0.18 + y * 0.96, 0.885 + y * 0.28), (0.08, 0.07, 0.05), 4, 0, (chance.uniform(0, 60), chance.uniform(0, 60), chance.uniform(0, 90)))
    for row, y in enumerate((-0.36, 0.0, 0.36)):
        for i in range(5):
            x = -1.04 + 0.52 * i + (0.08 if row == 1 else 0)
            red = (i + row) % 3 == 1
            fish(p, Vector((x, -0.18 + y * 0.96, 0.95 + y * 0.28)), 0.52, chance.uniform(-12, 12) + 25, 7 if red else 5, 6, 8, slant)
    for x in (-1.45, 1.45):
        limb(p, (x, 0.55, 0), (x, 0.55, 2.5), 0.04, 0.035, 1)
        limb(p, (x, 1.7, 0), (x, 1.7, 2.24), 0.04, 0.035, 1)
    for i in range(7):                                                               # The awning is behind the table, so the fish and the seller can be seen.
        top.box((-1.35 + 0.45 * i, 1.15, 2.36), (0.45, 1.4, 0.05), (2, 3)[i % 2], 0, (-12, 0, 0))
    p.tube((1.75, -0.75, 0), 0.4, 0.34, 2, 0.46, 18)                                  # Live fish in a tub.
    p.tube((1.75, -0.75, 0.3), 0.41, 0.03, 9, None, 18)
    for a in (0.4, 2.2, 4.3):
        fish(p, Vector((1.75 + 0.18 * math.cos(a), -0.75 + 0.18 * math.sin(a), 0.345)), 0.4, math.degrees(a) + 90, 10, 6, 8)
    p.tube((-1.75, -0.7, 0), 0.26, 0.3, 1, 0.34, 14)                                  # Prawns in a basket.
    for i in range(16):
        a, d = chance.uniform(0, math.tau), chance.uniform(0, 0.24)
        x, y = -1.75 + d * math.cos(a), -0.7 + d * math.sin(a)
        limb(p, (x, y, 0.31), (x + 0.09 * math.cos(a * 3), y + 0.09 * math.sin(a * 3), 0.35), 0.032, 0.015, 7, 6)
    limb(p, (1.25, 0.46, 2.45), (1.25, 0.46, 1.72), 0.01, 0.01, 8, 5)                      # A hanging scale.
    p.tube((1.25, 0.48, 1.58), 0.13, 0.05, 3, None, 16, (90, 0, 0))
    p.tube((1.25, 0.46, 1.4), 0.05, 0.05, 8, 0.17, 14)
    return finish(p, top)


def cover(name, *places):
    """Blue cloth over the goods after closing time. Each place is x, y, the height it starts at, and its size."""
    p = Part(name, "Kursi Biru", "Seprai")
    for x, y, z, wide, deep, high in places:
        p.box((x, y, z), (wide, deep, high), 0, 0.07)
        for side in (-0.3, 0.3):                                                     # Two ropes.
            p.box((x + side * wide, y, z - 0.01), (0.035, deep + 0.03, high + 0.03), 1, 0.03)
    return p.place(store())


# ----- Green -----

def crown(p, at, size, slot, seed, blobs=7):
    chance = random.Random(seed)
    p.ball((at[0], at[1], at[2]), size * 0.72, slot, 0.07, seed)
    for i in range(blobs):
        a = math.tau * i / blobs + chance.uniform(-0.2, 0.2)
        r = size * chance.uniform(0.5, 0.68)
        p.ball((at[0] + r * math.cos(a), at[1] + r * math.sin(a), at[2] + size * chance.uniform(-0.25, 0.3)), size * chance.uniform(0.4, 0.55), slot + (i % 3 == 0), 0.09, seed + i)


def tree():
    p = Part("Plant_Tree_01", "Kopi", "Daun", "Rumput")
    limb(p, (0, 0, 0), (0.08, 0, 1.6), 0.2, 0.13, 0, 8)
    for a in (0.3, 2.4, 4.4):
        limb(p, (0.08, 0, 1.4), (0.08 + 0.7 * math.cos(a), 0.7 * math.sin(a), 2.3), 0.1, 0.06, 0, 6)
    crown(p, (0.05, 0, 2.5), 1.45, 1, 3)
    return p.place(store(), smooth=False)


def banyan():
    """Beringin: the old tree of the square, with hanging roots and a white ring to sit on."""
    p = Part("Plant_Banyan_01", "Kopi", "Daun Tua", "Daun", "Seprai", "Kayu Terang", "Pasir")
    p.tube((0, 0, 0), 2.1, 0.42, 3, None, 24)
    p.tube((0, 0, 0.42), 2.2, 0.08, 4, None, 24)
    p.tube((0, 0, 0.5), 1.6, 0.02, 5, None, 24)
    limb(p, (0, 0, 0.3), (0, 0, 2.6), 0.62, 0.42, 0, 10)
    for i in range(7):
        a = math.tau * i / 7
        limb(p, (0.95 * math.cos(a), 0.95 * math.sin(a), 0.45), (0.25 * math.cos(a), 0.25 * math.sin(a), 2.0), 0.13, 0.2, 0, 6)
        limb(p, (0, 0, 2.3), (1.7 * math.cos(a), 1.7 * math.sin(a), 3.6), 0.24, 0.1, 0, 6)
    chance = random.Random(5)
    for i in range(16):
        a, r = chance.uniform(0, math.tau), chance.uniform(1.1, 2.4)
        limb(p, (r * math.cos(a), r * math.sin(a), chance.uniform(1.6, 2.2)), (r * math.cos(a), r * math.sin(a), 3.6), 0.02, 0.035, 0, 4)
    top = roof_of(p)
    crown(top, (0, 0, 4.2), 2.9, 1, 21, 11)
    return finish(p, top)


def palm():
    p = Part("Plant_Palm_01", "Kasur Lama", "Daun", "Kopi")
    points = [Vector((0.05 * k * k, 0, 1.1 * k)) for k in range(6)]
    for i, (a, b) in enumerate(zip(points, points[1:])):
        limb(p, a, b, 0.17 - 0.015 * i, 0.15 - 0.015 * i, 0, 8)
    top = points[-1]
    for i in range(9):
        look["leaf"](p, top, math.tau * i / 9, 2.3, 0.95 if i % 2 else 0.8, 0.55, 1)
    for a in (0, 2, 4):
        p.ball(top + Vector((0.2 * math.cos(a), 0.2 * math.sin(a), -0.25)), 0.13, 2)
    return p.place(store())


def banana():
    p = Part("Plant_Banana_01", "Rumput Muda", "Daun")
    for x, y, h in ((0, 0, 1.5), (0.5, 0.3, 1.1), (-0.4, 0.35, 0.9)):
        limb(p, (x, y, 0), (x, y, h), 0.12, 0.08, 0, 8)
        for i in range(6):
            look["leaf"](p, (x, y, h - 0.05), math.tau * i / 6 + x, 1.25, 0.55 + 0.15 * (i % 2), 0.42, 1)
    return p.place(store())


def rice(name, wide, deep, ripe=False, water=False):
    """One field: a bank around it, water, and tufts of rice in rows."""
    p = Part(name, "Pematang", "Air", "Padi", "Padi Tua", "Rumput")
    p.box((0, 0, 0), (wide, deep, 0.1), 1)
    for y in (-deep / 2, deep / 2):
        p.box((0, y, 0), (wide + 0.5, 0.5, 0.24), 0, 0.05)
        p.box((0, y, 0.2), (wide + 0.3, 0.32, 0.06), 4, 0.02)
    for x in (-wide / 2, wide / 2):
        p.box((x, 0, 0), (0.5, deep + 0.48, 0.23), 0, 0.05)
        p.box((x, 0, 0.2), (0.32, deep + 0.28, 0.05), 4, 0.02)
    chance = random.Random(name)
    shape = bmesh.new()
    gap, tall = (0.62, 0.34) if water else (0.4, 0.62)
    for i in range(int((wide - 0.9) / gap) + 1):
        for j in range(int((deep - 0.9) / gap) + 1):
            x, y = -wide / 2 + 0.45 + gap * i + chance.uniform(-0.04, 0.04), -deep / 2 + 0.45 + gap * j + chance.uniform(-0.04, 0.04)
            for k in range(5):
                a, h = math.tau * k / 5 + i, tall * chance.uniform(0.85, 1.15)
                w, lean = 0.055, 0.17 if water else 0.2
                foot = Vector((x, y, 0.08))
                side = Vector((-math.sin(a), math.cos(a), 0)) * w
                tip = foot + Vector((math.cos(a) * lean, math.sin(a) * lean, h))
                shape.faces.new([shape.verts.new(v) for v in (foot - side, foot + side, tip + side * 0.3, tip - side * 0.3)]).material_index = 3 if ripe and k % 5 < 3 else 2
    p._join(shape, Matrix())
    return p.place(store())


def scarecrow():
    p = Part("Prop_Scarecrow_01", "Kayu Tua", "Merah", "Bambu", "Kain", "Arang")
    limb(p, (0, 0, 0), (0, 0, 1.6), 0.04, 0.04, 0)
    limb(p, (-0.75, 0, 1.2), (0.75, 0, 1.2), 0.035, 0.035, 0)
    p.box((0, 0, 0.7), (0.45, 0.2, 0.62), 1, 0.05)
    for s in (-1, 1):
        p.box((s * 0.42, 0, 1.08), (0.45, 0.17, 0.2), 1, 0.04)
    p.ball((0, 0, 1.55), 0.19, 3)
    p.tube((0, 0, 1.64), 0.42, 0.24, 2, 0.03, 14)
    for s in (-1, 1):
        p.ball((s * 0.07, -0.17, 1.57), 0.025, 4)
    return p.place(store())


def duck():
    p = Part("Prop_Duck_01", "Seprai", "Kain", "Arang")
    p.cushion((0, 0, 0.05), (0.22, 0.42, 0.2), 0)
    limb(p, (0, -0.14, 0.18), (0, -0.17, 0.34), 0.05, 0.04, 0)
    p.ball((0, -0.18, 0.33), 0.065, 0)
    p.box((0, -0.27, 0.35), (0.06, 0.1, 0.025), 1)
    return p.place(store())


def flag():
    p = Part("Prop_Flagpole_01", "Seprai", "Merah", "Arang")
    p.tube((0, 0, 0), 1.0, 0.18, 0, None, 20)
    p.tube((0, 0, 0.18), 0.6, 0.18, 0, None, 20)
    limb(p, (0, 0, 0.3), (0, 0, 6), 0.055, 0.04, 2, 8)
    for z, s in ((5.45, 1), (5.0, 0)):
        p.box((0.75, 0, z), (1.42, 0.03, 0.45), s)
    return p.place(store())


def goal():
    p = Part("Prop_Goal_01", "Seprai", "Garis")
    for x in (-1.3, 1.3):
        limb(p, (x, 0, 0), (x, 0, 1.5), 0.05, 0.05, 0, 8)
        limb(p, (x, 0, 1.5), (x, 0.7, 0), 0.03, 0.03, 0, 6)
    limb(p, (-1.35, 0, 1.5), (1.35, 0, 1.5), 0.05, 0.05, 0, 8)
    for i in range(9):
        limb(p, (-1.3 + 0.325 * i, 0, 1.5), (-1.3 + 0.325 * i, 0.7, 0), 0.008, 0.008, 1, 4)
    for i in range(1, 5):
        t = i / 5
        limb(p, (-1.3, 0.7 * t, 1.5 - 1.5 * t), (1.3, 0.7 * t, 1.5 - 1.5 * t), 0.008, 0.008, 1, 4)
    return p.place(store())


def bridge():
    p = Part("Prop_PlankBridge_01", "Kayu Terang", "Kayu Tua")
    for i in range(9):
        p.box((0, -0.96 + 0.24 * i, 0.16), (1.7, 0.21, 0.07), 0, 0.01)
    for x in (-0.8, 0.8):
        limb(p, (x, -1.05, 0.8), (x, 1.05, 0.8), 0.04, 0.04, 1)
        for y in (-0.95, 0.95):
            limb(p, (x, y, 0), (x, y, 0.85), 0.055, 0.055, 1)
    return p.place(store())


def bench():
    p = Part("Prop_Bench_01", "Kayu Terang", "Arang")
    for y in (-0.14, 0, 0.14):
        p.box((0, y, 0.42), (1.6, 0.12, 0.05), 0, 0.01)
    for z in (0.62, 0.78):
        p.box((0, 0.24, z), (1.6, 0.05, 0.12), 0, 0.01)
    for x in (-0.6, 0.6):
        p.box((x, 0, 0), (0.06, 0.42, 0.42), 1)
        p.box((x, 0.24, 0.4), (0.06, 0.05, 0.5), 1)
    return p.place(store())


def gapura():
    """The gateway of the kampung in the new look: white posts with a brick foot, a small clay roof and a name board."""
    p = Part("Prop_Gapura_01", "Seprai", "Genteng", "Kayu Tua", "Arang", "Emas Lembut")
    for y in (-3.3, 3.3):
        p.box((0, y, 0), (0.85, 0.85, 0.75), 1, 0.03)
        p.box((0, y, 0.75), (0.62, 0.62, 2.7), 0, 0.03)
        p.box((0, y, 2.6), (0.7, 0.7, 0.12), 4)
    p.box((0, 0, 3.4), (0.3, 7.4, 0.24), 2)
    p.box((0, 0, 3.64), (0.16, 4.2, 0.62), 3, 0.02)
    return p.place(store())


def fishpond():
    p = Part("Ground_FishPond_01", "Semen", "Air", "Kain", "Daun")
    p.box((0, 0, 0), (5.4, 4, 0.3), 0, 0.05)
    p.box((0, 0, 0.2), (4.8, 3.4, 0.12), 1)
    chance = random.Random(3)
    for i in range(7):
        p.cushion((chance.uniform(-2, 2), chance.uniform(-1.3, 1.3), 0.3), (0.12, 0.42, 0.05), 2, (0, 0, chance.uniform(0, 360)))
    for i in range(8):
        p.tube((chance.choice((-1, 1)) * chance.uniform(1.3, 2.1), chance.uniform(-1.4, 1.4), 0.32 + 0.002 * i), 0.2, 0.012, 3, None, 9)
    return p.place(store())


# ----- The ground -----

def strip(p, points, wide, z, slot):
    """A flat path along points."""
    left, right = [], []
    for i, point in enumerate(points):
        before, after = Vector(points[max(0, i - 1)]), Vector(points[min(len(points) - 1, i + 1)])
        way = (after - before).normalized()
        side = Vector((-way.y, way.x)) * wide / 2
        left.append(Vector(point) + side)
        right.append(Vector(point) - side)
    faces(p, [((*right[i], z), (*right[i + 1], z), (*left[i + 1], z), (*left[i], z)) for i in range(len(points) - 1)], slot)


def curve(points, parts=8):
    """A smooth line through points."""
    line = []
    for i in range(len(points) - 1):
        a, b, c, d = (Vector(points[max(0, min(len(points) - 1, i + k))]) for k in (-1, 0, 1, 2))
        for t in (j / parts for j in range(parts)):
            line.append(tuple(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)))
    return line + [tuple(points[-1])]


def ground():
    p = Part("Ground", "Rumput", "Rumput Muda", "Aspal", "Garis", "Trotoar", "Pasir", "Air", "Ubin Terang", "Ubin Sela", "Pematang", "Halaman")
    p.box((10, -2, -0.3), (190, 130, 0.3), 0)
    chance = random.Random(12)
    for i in range(60):
        x, y = chance.uniform(-46, 46), chance.uniform(-40, 34)
        if abs(y) > 7:                                                               # Not under the street.
            p.tube((x, y, -0.05), chance.uniform(1, 2.6), 0.055 + 0.0004 * i, 1, None, 9)
    p.box((10, 0, 0), (190, 5, 0.03), 2)
    for i in range(-28, 36):
        p.box((3 * i, 0, 0.03), (1.3, 0.12, 0.004), 3)
    for y in (3.35, -3.1):                                                           # Pavements with a pale edge.
        p.box((10, y, 0), (190, 1.35 if y > 0 else 1.0, 0.09), 4)
        for i in range(-56, 70):
            p.box((1.5 * i, y, 0.09), (0.03, 1.3 if y > 0 else 0.95, 0.003), 8)
    p.box((-2, 7, 0), (17.5, 6, 0.025), 8)                                           # The yard of the hotel.
    for i in range(12):
        for j in range(4):
            p.box((-9.75 + 1.42 * i, 4.9 + 1.42 * j, 0.01), (1.38, 1.38, 0.03), 7, 0.006)
    for x in (-23, 23):                                                              # The path behind the hotel.
        strip(p, curve([(x, 4), (x * 0.985, 9), (x * 1.01, 14), (x, 19)]), 2.2, 0.035, 5)
        strip(p, curve([(x, -3.4), (x * 0.96, -6), (x * 0.78, -8.4), (x * 0.4, -8.9), (0, -8.6)]), 2.0, 0.035, 5)
    strip(p, curve([(-23, 19), (-12, 19.4), (0, 19), (12, 19.5), (23, 19)]), 2.2, 0.04, 5)
    strip(p, [(0, -3.4), (0, -20)], 2.6, 0.045, 5)                                    # The lane to the square.
    p.box((0, -26.5, 0), (25.5, 12.5, 0.05), 5, 0.02)                                 # The square: swept sand with a paved edge.
    for y in (-20.4, -32.6):
        p.box((0, y, 0), (26.5, 1.1, 0.08), 7)
    for x in (-12.9, 12.9):
        p.box((x, -26.5, 0), (1.1, 13.3, 0.07), 7)
    p.box((2.2, -27.4, 0.04), (11, 6.6, 0.02), 1)                                     # The football field.
    for a, s in (((2.2, -24.2), (10.8, 0.08)), ((2.2, -30.6), (10.8, 0.08)), ((-3.2, -27.4), (0.08, 6.4)), ((7.6, -27.4), (0.08, 6.4)), ((2.2, -27.4), (0.08, 6.4))):
        p.box((*a, 0.055), (*s, 0.01), 3)
    p.ring((2.2, -27.4, 0.06), 1.1, 0.04, 3, 24)
    p.box((57, 13.2, 0), (25, 18.4, 0.05), 7, 0.02)                                   # The market place.
    for i in range(1, 12):
        p.box((44.5 + 25 / 12 * i, 13.2, 0.05), (0.04, 18.3, 0.003), 8)
    for i in range(1, 9):
        p.box((57, 4 + 18.4 / 9 * i, 0.05), (24.9, 0.04, 0.003), 8)
    for side in (-1, 1):                                                             # The water channel of the fields, and a bank to walk on.
        strip(p, [(side * 15.2, -11), (side * 15.2, -36)], 0.9, 0.05, 6)
        for e in (-0.6, 0.6):
            p.box((side * 15.2 + e, -23.5, 0), (0.28, 25, 0.18), 9, 0.03)
        strip(p, [(side * 13.2, -20.4), (side * 40, -20.4)], 1.7, 0.06, 5)
        strip(p, curve([(side * 22.2, -6.2), (side * 27, -5.7), (side * 41, -5.6)]), 1.7, 0.04, 5)
    return p.place(store())


def people(name, file):
    with bpy.data.libraries.load(str(art / file)) as (source, target):
        target.objects = [name]
    return target.objects[0]


def village():
    m = {
        "blue": house("House_Blue", "Dinding Biru"), "peach": house("House_Peach", "Dinding Persik", 6.4, 4.4, False), "green": house("House_Green", "Dinding Hijau"),
        "white": house("House_White", "Seprai", 6.0, 4.6, False), "tree": tree(), "palm": palm(), "banana": banana(), "bench": bench(), "lamp": look["lamp"](),
        "hedge": look["bush"](), "pot": look["planter"](), "kamboja": look["frangipani"](), "young": rice("Field_Young", 9.4, 5.6, water=True), "grown": rice("Field_Grown", 9.4, 5.6),
        "ripe": rice("Field_Ripe", 9.4, 5.6, True), "duck": duck(), "saung": saung(), "table": table(), "scarecrow": scarecrow(), "goal": goal(), "bridge": bridge(),
        "bakso": cart("Prop_FoodCart_01", "Hijau Botol", "Kuning Papan"), "es": cart("Prop_FoodCart_02", "Merah", "Seprai"), "sate": cart("Prop_FoodCart_03", "Kursi Biru", "Kain")}
    m.update({"veg": stall("Prop_MarketStall_01", "Hijau Botol", ("Daun", "Kain", "Merah")), "fruit": stall("Prop_MarketStall_02", "Kain", ("Kuning Papan", "Merah", "Rumput")),
              "spice": stall("Prop_MarketStall_03", "Kursi Biru", ("Kuning Papan", "Genteng", "Kopi")), "crates": crates(), "becak": becak(), "fish": fish_stall(), "flowers": flowerbed()})
    for item in m.values():
        item.hide_render = True
    ground()
    hotel()
    w = warung()
    w.location = (-10.9, 7.3, 0)
    pen, tree_, pole, pond = pendopo(), banyan(), flag(), fishpond()
    pen.location, tree_.location, pole.location, pond.location = (-9.0, -23.6, 0.05), (9.9, -22.6, 0.05), (0, -21.6, 0.05), (20.6, -24.6, 0)
    gate = gapura()
    gate.location = (-19.5, 0, 0)
    put(gate, 19.5, 0)

    # The street and behind the hotel.
    for kind, x, y, turn in (("peach", -30, 11, 0), ("blue", 13.4, 8.6, 0), ("green", 29.5, 11, 0), ("white", -15.5, 26, 3), ("green", -1, 26.6, -3), ("peach", 13, 26, 2),
                             ("white", -38.5, 11, 2), ("blue", 38, 11, -2), ("green", -9.5, -13.6, 0), ("peach", 9.5, -13.6, 0)):
        put(m[kind], x, y, turn)
    for x in (-34, -26.5, 9, 17.8, 26, 33.6):
        put(m["hedge"], x, 5.2, 0, 1.0)
    for x in (-27, -14.6, -5, 5, 16.4, 26.6, -36, 36):
        put(m["lamp"], x, 3.85, 0, 1.25, 0.09)
    for x in (-16.6, 9.8, 24.6):
        put(m["bench"], x, 4.4)
    for x, y in ((-12, -10.3), (12, -10.3), (-6.6, -10.3), (6.6, -10.3)):
        put(m["hedge"], x, y, 0, 0.9)
    for x, y in ((-3.1, 5.2), (3.0, 5.2)):
        put(m["pot"], x, y, x * 30)
    for x, y in ((6.6, 9.7), (-19.5, 7), (19.8, 6.2), (-4, -12.6), (4, -12.4)):
        put(m["kamboja"], x, y, x * 20, 1.15)
    for x, y, s in ((-22, 27, 1.5), (-7.6, 30, 1.6), (6.4, 30.6, 1.7), (20.6, 28, 1.5), (-34, 20, 1.6), (33, 20, 1.6), (-28, 24, 1.4), (27, 25, 1.4), (-42, 18, 1.5), (41.6, 21, 1.5),
                    (18.4, 13.6, 1.1), (-19.4, 14.6, 1.1), (-41, 4.9, 1.0), (-17.6, -13, 1.1), (17.4, -12.6, 1.1)):
        put(m["tree"], x, y, x * 13, s)
    for i in range(21):
        put(m["tree"], -48 + 6.4 * i, 37 + 2 * (i % 2), 50 * i, 1.7 + 0.2 * (i % 3))
    for x, y in ((-24.5, 31), (3, 33.5), (24, 32), (-43, -4.8), (43.5, -9), (-42.6, -20), (42.8, -23)):
        put(m["palm"], x, y, x * 7)
    for x, y in ((-14.8, 13.4), (8.6, 24.6), (-21.4, 23), (18.6, 23.4)):
        put(m["banana"], x, y, x * 11)

    # Sawah, on both sides of the square.
    for side in (-1, 1):
        for i, x in enumerate((21.6, 32.2)):
            for j, y in enumerate((-10.6, -16.8, -24.8, -31)):
                if side > 0 and i == 0 and j >= 2:
                    continue
                kind = ("grown", "young", "ripe", "grown", "ripe", "grown", "young", "ripe")[(i * 4 + j + (side > 0) * 3) % 8]
                put(m[kind], side * x, y)
        put(m["bridge"], side * 15.2, -20.4, 90)
        put(m["tree"], side * 40.5, -14, 40, 1.2)
    put(m["saung"], 25.4, -23.4)
    put(m["banana"], 17.6, -30.5, 30)
    put(m["bench"], 20.6, -27.3, 180)
    put(m["scarecrow"], -20, -16, 15)
    put(m["scarecrow"], 33.4, -25.4, -20)
    for x, y, t in ((-24.0, -20.3, 80), (-24.7, -20.5, 95), (-25.4, -20.2, 85), (-26.1, -20.45, 90), (21.2, -20.6, 260), (21.9, -20.3, 275)):
        put(m["duck"], x, y, t, 1.25, 0.06)

    # Pasar, east of the workshop, with two warungs at the street.
    hall, eat, coffee = market_hall(), small_warung("Prop_Warung_02", "Dinding Persik", "Merah"), small_warung("Prop_Warung_03", "Dinding Hijau", "Hijau Botol")
    hall.location, eat.location, coffee.location = (57, 18, 0.05), (47.6, 8.4, 0.05), (66.4, 8.4, 0.05)
    for kind, x, y in (("veg", 53.0, 11.6), ("fruit", 57.0, 11.6), ("spice", 61.0, 11.6), ("fruit", 53.0, 7.4), ("fish", 57.0, 7.6), ("veg", 61.0, 7.4)):
        put(m[kind], x, y, 0, 1, 0.05)
    for x, y, t in ((51.0, 7.2, 10), (63.0, 11.2, -15), (47.0, 13.6, 30), (66.4, 13.4, 200)):
        put(m["crates"], x, y, t, 1, 0.05)
    put(m["becak"], 51.2, 3.0 - 1.4, 0)
    put(m["becak"], 63.6, 1.6, 0)
    put(m["table"], 44.9 + 1.4, 5.0 + 0.2, 0, 0.9, 0.05)
    put(m["table"], 67.4, 5.2, 0, 0.9, 0.05)
    for x in (51, 55, 59, 63):
        put(m["lamp"], x, 4.6, 0, 1.25, 0.05)
    for x, y, s in ((43.4, 24, 1.6), (70.8, 23, 1.6), (71.5, 12, 1.4), (43.2, 14.4, 1.2), (75, 6, 1.4)):
        put(m["tree"], x, y, x * 9, s)
    for text, x, y, z, high, wide in (("PASAR", 57, 13.75, 2.8, 0.95, 4.6), ("WARUNG MAKAN", 47.6, 6.2, 2.62, 0.48, 3.9), ("WARUNG KOPI", 66.4, 6.2, 2.62, 0.48, 3.6), ("WARUNG BU SRI", -10.9, 5.15, 2.62, 0.48, 4.0)):
        board = Part("Sign " + text, "Kayu Tua", "Hijau Botol")
        board.box((0, 0, 0), (wide, 0.08, high * 1.45), 0, 0.02)
        board.box((0, -0.03, 0.06), (wide - 0.14, 0.08, high * 1.45 - 0.12), 1, 0.02)
        board.place(scene.collection, (x, y, z))
        words(text, (x, y - 0.09, z + high * 0.68), high)
    words("HOTEL JURAGAN", (0, 4.1, 2.32), 0.34, "Arang")

    for i in range(18):                                                              # Fruit trees where the map ends in the south-east.
        put(m["tree"], 48 + 5.2 * (i % 6) + (i // 6) % 2 * 2.4, -13 - 7 * (i // 6), 47 * i, 0.95 + 0.1 * (i % 3))

    # Low flowers across the street, so nothing gets between the owner and the camera.
    for x in (-15, -11, -5, 5, 10, 14.6, -31, -35, 31, 36, 46, 52, 62, 68):
        put(m["flowers"], x, -4.4, 0, 1.25)
    for x in (-8, 7.6):
        put(m["bench"], x, -4.5, 180)

    # Lapangan.
    put(m["goal"], -3.3, -27.4, 90, 1.0, 0.05)
    put(m["goal"], 7.7, -27.4, 270, 1.0, 0.05)
    for kind, x, y in (("bakso", 3.0, -21.2), ("es", 5.6, -21.2), ("sate", -3.6, -21.4)):
        put(m[kind], x, y, 0, 1.0, 0.08)
    put(m["table"], 11.0, -26.8, 90, 1, 0.05)
    put(m["table"], 11.0, -29.6, 90, 1, 0.05)
    for x in (-10.2, -7.4):
        put(m["bench"], x, -31.6, 180, 1, 0.05)
    for x in (-11.6, -1.6, 1.6, 12.2):
        put(m["lamp"], x, -20.2, 0, 1.25, 0.08)
    for x in (-10.4, -4, 4, 10.4):
        put(m["hedge"], x, -33.6, 0, 0.9)

    # Children on the square: football, a skipping rope and a kite.
    run = ((-50, 25), (50, 25))
    children = [
        (kid("Character_Kid_01", "Kulit", "Rambut", "Merah", "Arang", ((-40, 35), (45, 40)), ((-25, 25), (62, 12)), -8), 1.2, -26.6, 62),
        (kid("Character_Kid_02", "Kulit Terang", "Rambut", "Kursi Biru", "Seprai", run, ((45, 20), (-28, 55)), 9), 4.4, -28.6, 262),
        (kid("Character_Kid_03", "Kulit", "Rambut", "Kuning Papan", "Kursi Biru", ((25, 95), (25, 95)), ((14, 28), (14, 28))), 7.1, -27.4, 270),
        (kid("Character_Kid_04", "Kulit Terang", "Rambut", "Kembang Sepatu", "Ungu", ((35, 12), (35, 40)), long_hair=True), -7.6, -28.9, 90),
        (kid("Character_Kid_05", "Kulit", "Rambut", "Hijau Botol", "Kain", ((35, 12), (35, 40))), -5.0, -28.9, 270),
        (kid("Character_Kid_06", "Kulit", "Kopi", "Kain", "Merah", ((-20, 75), (-20, 75)), ((38, 85), (38, 85)), long_hair=True, lift=0.3), -6.3, -28.9, 0),
        (kid("Character_Kid_07", "Kulit Terang", "Rambut", "Ungu", "Arang", ((150, 10), (115, 10)), ((14, 0), (-14, 10)), -6), -1.6, -31.3, 205)]
    for item, x, y, turn in children:
        put(item, x, y, turn, 1.0, 0.06)
        item.hide_render = True
    ball_, rope_, kite_ = football(), rope(), kite()
    ball_.location, rope_.location, kite_.location = (2.15, -26.1, 0.3), (-6.3, -28.9, 0.06), (-1.0, -26.2, 3.1)
    kite_.rotation_euler, kite_.scale = (math.radians(-35), math.radians(18), 0), (1.25,) * 3
    line = Part("Prop_KiteLine_01", "Seprai")
    hand, high = Vector((-1.5, -31.0, 1.1)), Vector((-1.0, -26.2, 3.1))
    points = [hand.lerp(high, i / 10) - Vector((0, 0, 0.35 * math.sin(math.pi * i / 10))) for i in range(11)]
    for a, b in zip(points, points[1:]):
        limb(line, a, b, 0.012, 0.012, 0, 4)
    line.place(store())

    # People, so the size is clear.
    everyone = [("Character_Owner_01", "owner/Character_Owner_01.blend", 0.6, -18.8, 180), ("Character_BuSri_01", "neighbours/Character_BuSri_01.blend", -10.9, 4.2, 0), ("Character_PakRT_01", "neighbours/Character_PakRT_01.blend", 10.6, 3.5, 30),
                ("Character_BuTini_01", "tini-and-ujang/Character_BuTini_01.blend", 4.2, -22.6, 160), ("Character_MasUjang_01", "tini-and-ujang/Character_MasUjang_01.blend", 23.0, -20.5, -60),
                ("Character_Guest_01", "first-guest/Character_Guest_01.blend", -2.4, -22.9, 150), ("Character_Guest_02", "woman-guest/Character_Guest_02.blend", 5.4, -22.5, 200),
                ("Character_PakJoko_01", "staff/Character_PakJoko_01.blend", -22.4, -20.4, 60),
                ("Character_Sari_01", "neighbours/Character_Sari_01.blend", 55.0, 9.4, 150), ("Character_Dimas_01", "staff/Character_Dimas_01.blend", 59.4, 5.3, 170)]
    for name, file, x, y, turn in everyone:
        put(people(name, file), x, y, turn, 1.0, 0.06)
    return m


def models():
    """One .blend for each piece of the market and the square. Each pivot is the middle of the base, and the front looks south."""
    things = (market_hall, market_paving, fish_stall, crates, becak, table, lambda: stall("Prop_MarketStall_01", "Hijau Botol", ("Daun", "Kain", "Merah")),
              lambda: stall("Prop_MarketStall_02", "Kain", ("Kuning Papan", "Merah", "Rumput")), lambda: stall("Prop_MarketStall_03", "Kursi Biru", ("Kuning Papan", "Genteng", "Kopi")),
              lambda: small_warung("Prop_Warung_02", "Dinding Persik", "Merah"), lambda: small_warung("Prop_Warung_03", "Dinding Hijau", "Hijau Botol"))
    things += (lambda: cover("Prop_MarketCover_01", (0, -0.1, 0.7, 2.6, 1.5, 0.42)), lambda: cover("Prop_FishCover_01", (0, -0.16, 0.6, 2.92, 1.4, 0.6)),
               lambda: cover("Prop_HallCover_01", *((-6.2 + 3.1 * i, -1.9, 1.02, 2.5, 1.14, 0.46) for i in range(5))))
    things += (square_ground, pendopo, banyan, flag, goal, bench, lambda: cart("Prop_FoodCart_01", "Hijau Botol", "Kuning Papan"), lambda: cart("Prop_FoodCart_02", "Merah", "Seprai"),
               lambda: cart("Prop_FoodCart_03", "Kursi Biru", "Kain"), kid_pieces, football, rope, kite)
    if "square" in given:                                                            # Only the lapangan.
        things = things[-13:]
    for thing in things:
        look["clear"]()
        thing()
        for name in [item.name for item in bpy.data.objects if item.type == "MESH"]:
            look["clear"]()
            thing()
            for other in [item for item in bpy.data.objects if item.name != name]:
                bpy.data.objects.remove(other)
            item = bpy.data.objects[name]
            item.data.calc_loop_triangles()
            print("MODEL", item.name, len(item.data.loop_triangles), "triangles", [round(v, 2) for v in item.dimensions], flush=True)
            bpy.ops.wm.save_as_mainfile(filepath=str(folder / f"{item.name}.blend"), check_existing=False)


VIEWS = {                                                                            # Where it looks, metres away, degrees down, lens, width and height.
    "kids": ((-1.2, -26.9, 0.9), 14.5, 28, 32, 1600, 900), "fish": ((57, 7.4, 0.9), 8, 30, 32, 1600, 900), "map": ((13, -2.2, 0), 100, 56, 32, 1920, 1080), "market": ((57, 9.6, 0.8), 27, 33, 32, 1600, 900), "street": ((1.5, 3.5, 0.6), 27, 33, 32, 1600, 900),
    "fields": ((24.6, -21.6, 0.4), 19, 33, 32, 1600, 900), "square": ((0.4, -24.4, 0.6), 24, 33, 32, 1600, 900)}


def picture(name):
    at, away, down, lens, wide, high = VIEWS[name]
    at, down = Vector(at), math.radians(down)
    camera = scene.camera
    camera.location = at + away * Vector((0, -math.cos(down), math.sin(down)))
    camera.rotation_euler = (at - camera.location).to_track_quat("-Z", "Y").to_euler()
    camera.data.lens, camera.data.clip_end = lens, 400
    draft = "draft" in given
    scene.cycles.samples = 12 if draft else 40
    scene.render.resolution_x, scene.render.resolution_y, scene.render.resolution_percentage = wide, high, 50 if draft else 100
    scene.render.filepath = str(folder / f"{name}.png")
    bpy.ops.render.render(write_still=True)
    print("PICTURE", name, flush=True)


def main():
    if "models" in given:
        return models()
    look["clear"]()
    look["light"](scene)
    village()
    for name in VIEWS:
        if name in given:
            picture(name)


main()
