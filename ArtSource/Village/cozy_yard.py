"""Builds nine modern objects for a cosier yard in Hotel Juragan, and a picture of a small yard without and with them.

    blender --background --factory-startup --python cozy_yard.py -- OUTPUT_FOLDER KAMAR_01.PY [passes | white | touches | models]

It writes one .blend for each object, before.png and after.png. With "passes" it writes the parts of the picture instead,
which light_match.py uses to compare the game's light with this one. With "touches" it only writes touches.png, with a few Indonesian touches. With "models" it writes only the .blend files. With "white" it only writes white.png, the same yard with white walls and a dark roof. Metres. Each pivot is the middle of the base, except for
the window and the door (middle of the lower edge, on the wall, looking south) and the hanging lamp (where it hangs from).
"""
import math
import random
import sys
from pathlib import Path

import bpy  # Before bmesh, which only exists once Blender is loaded.
import bmesh
from mathutils import Matrix, Vector

given = sys.argv[sys.argv.index("--") + 1:]
folder = Path(given[0]).resolve()
room = {"__name__": "kamar_01"}
exec(Path(given[1]).read_text().rsplit("\nmain()", 1)[0], room)
Part, group = room["Part"], room["group"]
room["COLOURS"].update({"Kaca Susu": "FFF0CC", "Daun": "59A45C", "Kembang Sepatu": "E86A7C",
                        "Emas Lembut": "B98A3A", "Kayu Terang": "C79A62",
                        "Ubin Terang": "D8D4CA", "Ubin Sela": "A9A396", "Halaman": "A9744A", "Bambu": "CDB06C", "Atap Gelap": "50555B"})


def turned(part, outline, slot, sides=12, at=(0, 0, 0)):
    """A shape turned on a wheel: pairs of radius and height, from the bottom to the top."""
    shape = bmesh.new()
    rings = [[shape.verts.new((r * math.cos(math.tau * i / sides), r * math.sin(math.tau * i / sides), z)) for i in range(sides)] for r, z in outline]
    for low, high in zip(rings, rings[1:]):
        for i in range(sides):
            shape.faces.new((low[i], low[(i + 1) % sides], high[(i + 1) % sides], high[i]))
    shape.faces.new(rings[0][::-1])
    shape.faces.new(rings[-1])
    for face in shape.faces:
        face.material_index = slot
    part._join(shape, Matrix.Translation(at))


def limb(part, start, end, thick, thin, slot, sides=6):
    start, end = Vector(start), Vector(end)
    shape = bmesh.new()
    bmesh.ops.create_cone(shape, cap_ends=True, segments=sides, radius1=thick, radius2=thin, depth=(end - start).length)
    for face in shape.faces:
        face.material_index = slot
    part._join(shape, Matrix.Translation((start + end) / 2) @ (end - start).to_track_quat("Z", "Y").to_matrix().to_4x4())


def flower(part, at, size, facing, slot, middle):
    """Five petals that point outwards and a small middle."""
    shape = bmesh.new()
    centre = shape.verts.new((0, 0, 0.2 * size))
    rim = [shape.verts.new(((size if i % 2 else 0.45 * size) * math.cos(math.tau * i / 10), (size if i % 2 else 0.45 * size) * math.sin(math.tau * i / 10), 0.35 * size if i % 2 else 0.1 * size)) for i in range(10)]
    for i in range(10):
        shape.faces.new((centre, rim[i], rim[(i + 1) % 10])).material_index = slot
    turn = Matrix.Translation(at) @ Vector(facing).to_track_quat("Z", "Y").to_matrix().to_4x4()
    part._join(shape, turn)
    dot = bmesh.new()
    bmesh.ops.create_cone(dot, cap_ends=True, segments=5, radius1=0.24 * size, radius2=0.1 * size, depth=0.3 * size)
    for face in dot.faces:
        face.material_index = middle
    part._join(dot, turn @ Matrix.Translation((0, 0, 0.32 * size)))


def window():
    """One large pane with a slim dark frame and light curtains, like in the modern room."""
    part = Part("Prop_ModernWindow_01", "Arang", "Langit", "Seprai")
    part.box((0, -0.01, 0), (1.6, 0.02, 1.35), 1)
    for side in (-1, 1):
        for i in range(3):
            part.box((side * (0.7 - 0.09 * i), -0.03, 0.04), (0.08, 0.025, 1.27), 2, 0.008)      # Folds of the curtain.
        part.box((side * 0.8, -0.035, 0), (0.05, 0.07, 1.35))
    part.box((0.14, -0.035, 0.03), (0.04, 0.05, 1.29))                                            # Off the middle, like a sliding window.
    for z in (0, 1.3):
        part.box((0, -0.035, z), (1.65, 0.075, 0.05))
    return part.place(group("Window"))


def small_window():
    """The same window, narrow enough for the wall beside the door of a room in the game."""
    part = Part("Prop_ModernWindow_02", "Arang", "Langit", "Seprai")
    part.box((0, -0.01, 0), (1.0, 0.02, 1.2), 1)
    for side in (-1, 1):
        for i in range(2):
            part.box((side * (0.42 - 0.09 * i), -0.03, 0.04), (0.08, 0.025, 1.12), 2, 0.008)
        part.box((side * 0.5, -0.035, 0), (0.05, 0.07, 1.2))
    for z in (0, 1.15):
        part.box((0, -0.035, z), (1.05, 0.075, 0.05))
    return part.place(group("Small window"))


def door():
    """Light wood in upright strips, a dark frame, a long gold handle and a narrow pane."""
    part = Part("Prop_ModernDoor_01", "Kayu Terang", "Arang", "Emas Lembut", "Langit")
    part.box((0, -0.03, 0), (1.1, 0.06, 2.12), 1)
    for i in range(7):
        part.box((-0.41 + 0.105 * i, -0.075, 0.03), (0.097, 0.03, 2.02), 0, 0.006)
    part.box((0.395, -0.065, 0.03), (0.16, 0.02, 2.02), 3)
    part.box((0.25, -0.13, 0.72), (0.03, 0.03, 0.8), 2, 0.006)
    for z in (0.8, 1.42):
        part.box((0.25, -0.105, z), (0.025, 0.05, 0.025), 2)
    return part.place(group("Door"))


def leaf(part, base, turn, length, lean, width, slot):
    """A broad blade that bends outwards."""
    shape, rows = bmesh.new(), []
    for t, wide in ((0, 0.12), (0.35, 0.8), (0.65, 1), (0.88, 0.6), (1, 0.05)):
        out, up = length * lean * t ** 1.5, length * (t - 0.35 * lean * t * t)
        rows.append([[shape.verts.new((out, side * wide * width / 2, up + abs(side) * wide * width * 0.14 - lift)) for side in (-1, 0, 1)] for lift in (0, 0.008)])
    for (top, low), (top2, low2) in zip(rows, rows[1:]):
        for i in (0, 1):
            shape.faces.new((top[i], top2[i], top2[i + 1], top[i + 1]))
            shape.faces.new((low[i + 1], low2[i + 1], low2[i], low[i]))
    for face in shape.faces:
        face.material_index = slot
    part._join(shape, Matrix.Translation(base) @ Matrix.Rotation(turn, 4, "Z"))


def planter():
    """A tall white pot that gets narrower towards the floor, with large leaves."""
    part = Part("Prop_TallPlanter_01", "Seprai", "Gelap", "Hijau Botol")
    turned(part, ((0.15, 0), (0.24, 0.62), (0.24, 0.66), (0.205, 0.66), (0.2, 0.6)), 0, 20)
    part.tube((0, 0, 0.59), 0.2, 0.02, 1, None, 20)
    for i in range(9):
        leaf(part, (0, 0, 0.6), math.tau * i * 0.382, 0.62 + 0.08 * (i % 3), 0.25 + 0.28 * (i % 3), 0.2, 2)
    return part.place(group("Planter"), smooth=True)


def pendant():
    """A round milk glass lamp on a thin cord."""
    part = Part("Prop_PendantLamp_01", "Arang", "Kaca Susu", "Emas Lembut")
    part.tube((0, 0, -0.02), 0.05, 0.02, 0, None, 12)
    part.tube((0, 0, -0.2), 0.007, 0.19, 0, None, 5)
    part.tube((0, 0, -0.245), 0.055, 0.05, 2, 0.04, 12)
    globe = [(0.155 * math.sin(math.pi * k / 8), -0.385 - 0.155 * math.cos(math.pi * k / 8)) for k in range(1, 8)]
    turned(part, globe, 1, 16)
    return part.place(group("Pendant"), smooth=True)


def lamp():
    """A slim dark post with a strip of light under its flat top."""
    part = Part("Prop_PostLamp_01", "Arang", "Kaca Susu")
    part.box((0, 0, 0), (0.2, 0.2, 0.025), 0, 0.006)
    part.box((0, 0, 0.025), (0.12, 0.12, 0.68), 0, 0.01)
    part.box((0, 0, 0.705), (0.095, 0.095, 0.15), 1)
    part.box((0, 0, 0.855), (0.14, 0.14, 0.04), 0, 0.01)
    return part.place(group("Lamp"))


def frangipani():
    """Kamboja: a pale forked trunk, and long leaves in stars at the ends of its branches with white flowers in them."""
    part = Part("Prop_Frangipani_01", "Kasur Lama", "Daun", "Seprai", "Kuning Papan")
    chance = random.Random(4)
    limb(part, (0, 0, 0), (0.05, 0, 0.75), 0.12, 0.085, 0, 8)
    tips = []
    for i in range(3):
        turn = math.tau * i / 3 + 0.4
        fork = Vector((0.05 + 0.42 * math.cos(turn), 0.42 * math.sin(turn), 1.25 + 0.12 * i))
        limb(part, (0.05, 0, 0.72), fork, 0.075, 0.055, 0, 6)
        for side in (-0.65, 0.65):
            tip = fork + Vector((0.38 * math.cos(turn + side), 0.38 * math.sin(turn + side), 0.36 + 0.1 * chance.random()))
            limb(part, fork - Vector((0, 0, 0.02)), tip, 0.052, 0.036, 0, 5)
            tips.append(tip)
    for tip in tips:
        start = chance.random() * math.tau
        for k in range(9):
            turn, lift = start + math.tau * k / 9, (0.1, 0.24, 0.36)[k % 3]
            length = 0.46 + 0.08 * chance.random()
            shape = bmesh.new()
            rows = []
            for t, wide in ((0, 0.02), (0.35, 0.075), (0.72, 0.085), (1, 0.01)):
                out, up = length * t, lift * t - 0.2 * t * t
                rows.append([shape.verts.new((out, y * wide, up + abs(y) * wide * 0.35)) for y in (-1, 0, 1)])
            for a, b in zip(rows, rows[1:]):
                for j in (0, 1):
                    shape.faces.new((a[j], b[j], b[j + 1], a[j + 1]))
            for face in shape.faces:
                face.material_index = 1
            part._join(shape, Matrix.Translation(tip) @ Matrix.Rotation(turn, 4, "Z"))
        for k in range(3):
            turn = start + math.tau * k / 3
            away = Vector((0.55 * math.cos(turn), 0.55 * math.sin(turn), 1))
            flower(part, tip + Vector((0.09 * math.cos(turn), 0.09 * math.sin(turn), 0.11)), 0.085, away, 2, 3)
    return part.place(group("Frangipani"))


def bush():
    """A long white planter with a clipped hedge and hibiscus flowers."""
    part = Part("Prop_HedgePlanter_01", "Seprai", "Daun", "Kembang Sepatu", "Kuning Papan")
    part.box((0, 0, 0), (1.5, 0.42, 0.4), 0, 0.02)
    part.box((0, 0, 0.36), (1.4, 0.33, 0.36), 1, 0.07, (0, 0, 0), 2)
    chance = random.Random(8)
    for i in range(8):
        x = -0.6 + 0.172 * i + chance.uniform(-0.03, 0.03)
        if i % 3 == 1:
            flower(part, (x, chance.uniform(-0.08, 0.08), 0.725), 0.085, (0, -0.2, 1), 2, 3)
        else:
            flower(part, (x, -0.17, 0.5 + 0.12 * chance.random()), 0.085, (0, -1, 0.35), 2, 3)
    return part.place(group("Hedge"))


def paving():
    """Two by two metres of large light tiles. Its edges fit onto another copy of itself."""
    part = Part("Ground_LargeTiles_01", "Ubin Terang", "Ubin Sela")
    part.box((0, 0, 0), (2, 2, 0.02), 1)
    for x in (-0.5, 0.5):
        for y in (-0.5, 0.5):
            part.box((x, y, 0.01), (0.965, 0.965, 0.03), 0, 0.008)
    return part.place(group("Paving"))


def rattan_lamp():
    """A woven bamboo shade around a warm bulb."""
    part = Part("Prop_RattanLamp_01", "Arang", "Bambu", "Kaca Susu", "Kayu Tua")
    part.tube((0, 0, -0.18), 0.007, 0.18, 0, None, 5)
    outline = ((0.05, -0.18), (0.15, -0.24), (0.215, -0.35), (0.225, -0.43))
    for i in range(18):
        x, y = math.cos(math.tau * i / 18), math.sin(math.tau * i / 18)
        for (r, z), (r2, z2) in zip(outline, outline[1:]):
            limb(part, (x * r, y * r, z), (x * r2, y * r2, z2), 0.019, 0.019, 1, 4)
    for r, z in (outline[0], outline[2], outline[3]):
        part.ring((0, 0, z), r, 0.016, 3, 18)
    part.ball((0, 0, -0.4), 0.1, 2)
    return part.place(group("Rattan"))


def pattern_tiles():
    """Tegel kunci: a strip of four patterned tiles for the edge of a terrace, 1.6 by 0.4 metres."""
    part = Part("Ground_PatternTiles_01", "Seprai", "Genteng", "Hijau Botol", "Emas Lembut")
    part.box((0, 0, 0), (1.6, 0.4, 0.012), 0)
    for i in range(4):
        x = -0.6 + 0.4 * i
        for k in range(4):                                                            # Four petals, like kawung batik.
            shape = bmesh.new()
            points = ((0.02, 0), (0.09, 0.04), (0.17, 0.0), (0.09, -0.04))
            shape.faces.new([shape.verts.new((a, b, 0.0135)) for a, b in points[::-1]]).material_index = 1
            part._join(shape, Matrix.Translation((x, 0, 0)) @ Matrix.Rotation(math.pi * (0.25 + k / 2), 4, "Z"))
            shape = bmesh.new()
            shape.faces.new([shape.verts.new((a, b, 0.0135)) for a, b in ((0.2, 0.085), (0.2, -0.085), (0.115, 0))]).material_index = 2
            part._join(shape, Matrix.Translation((x, 0, 0)) @ Matrix.Rotation(math.pi * k / 2, 4, "Z"))
        part.box((x, 0, 0.012), (0.035, 0.035, 0.002), 3, 0, (0, 0, 45))
    return part.place(group("Pattern"))


def breeze_blocks():
    """Roster: an upright panel of open blocks with a flower in each, 0.6 by 1.5 metres."""
    part = Part("Prop_BreezeBlocks_01", "Genteng", "Gelap")
    part.box((0, -0.006, 0), (0.6, 0.012, 1.5), 1)
    for x in (-0.29, 0, 0.29):
        part.box((x, -0.04, 0), (0.035, 0.08, 1.5), 0)
    for k in range(6):
        part.box((0, -0.04, 0.2933 * k), (0.6, 0.08, 0.035), 0)
    for column in (-0.145, 0.145):
        for k in range(5):
            for turn in (45, -45):
                part.box((column, -0.03, 0.165 + 0.2933 * k - 0.15), (0.035, 0.05, 0.3), 0, 0, (0, turn, 0))
            part.box((column, -0.035, 0.12 + 0.2933 * k), (0.09, 0.06, 0.09), 0, 0, (0, 45, 0))
    return part.place(group("Roster"))


TOUCHES = (rattan_lamp, pattern_tiles, breeze_blocks)
BUILDERS = (window, small_window, door, planter, pendant, lamp, frangipani, bush, paving)


def yard(new):
    """A piece of the yard in front of Kamar 1 and 2, seen like in the game."""
    white = "white" in given                                                          # White walls, dark roof and slim dark posts.
    touches = "touches" in given                                                      # The modern yard with a few Indonesian touches.
    house = Part("House", *(("Seprai", "Kayu Tua", "Genteng") if touches else ("Seprai", "Arang", "Atap Gelap") if white else ("Krem Kapur", "Kayu Tua", "Genteng")), "Semen", "Kursi Biru", "Halaman", "Tanah")
    house.box((0, 0, -0.1), (30, 30, 0.1), 5)
    house.box((0, 3, 0), (9, 2.2, 0.12), 3)
    house.box((0, 5, 0), (9, 2, 3), 0)
    house.box((0, 3.985, 0.12), (9, 0.03, 0.22), 1)
    if not new:
        for x in (-2.6, 1.6):
            house.box((x, 3.96, 0.12), (1.06, 0.08, 2.1), 1, 0.01)
            house.box((x, 3.93, 0.2), (0.82, 0.06, 1.9), 1, 0.02)
            house.ball((x + 0.32, 3.88, 1.1), 0.04, 5)
    for x in (-4.3, -0.5, 4.3):
        house.box((x, 2.75, 0.1), (*((0.09,) * 2 if white else (0.14,) * 2), 2.38), 1, 0.01)
    house.box((0, 4.0, 2.8), (9.4, 3.1, 0.1), 2, 0, (17, 0, 0))
    if touches:
        for x in (-4.3, -0.5, 4.3):
            house.box((x, 2.75, 0.12), (0.3, 0.3, 0.2), 3, 0.03)                      # Umpak, the stone foot of a wooden post.
            for side in (-1, 1):
                if abs(x + side * 0.3) < 4.4:
                    house.box((x + side * 0.17, 2.75, 1.98), (0.07, 0.07, 0.44), 1, 0, (0, side * 45, 0))
    house.box((0, 2.75, 2.3), (9.0, 0.1, 0.1), 1)
    if touches:                                                                      # Rows of round clay tiles, each a little over the next.
        down = Matrix.Translation((0, 4.0, 2.86)) @ Matrix.Rotation(math.radians(17), 4, "X")
        for row in range(8):
            for i in range(38):
                shape = bmesh.new()
                bmesh.ops.create_cone(shape, cap_ends=True, segments=8, radius1=0.085, radius2=0.068, depth=0.43)
                for face in shape.faces:
                    face.material_index = 2
                house._join(shape, down @ Matrix.Translation((-4.625 + 0.25 * i, -1.36 + 0.385 * row, 0.03)) @ Matrix.Rotation(math.radians(-93), 4, "X"))
    else:
        for i in range(32):
            house.box((-4.65 + 0.3 * i, 4.0, 2.88), (0.11, 3.1, 0.06), 2, 0.02, (17, 0, 0))
    house.place(group("House"))
    made = [builder() for builder in BUILDERS]
    if not new:
        for item in made:
            item.hide_render = True
        return
    w, small, d, pot, hanging, l, tree, hedge, tiles = made
    w.location, d.location, pot.location, hanging.location = (-0.95, 3.98, 0.75), (-2.8, 3.98, 0.12), (-3.75, 3.4, 0.12), (-0.1, 3.2, 2.2)
    l.location, tree.location, hedge.location, tiles.location = (-1.75, 1.4, 0), (4.0, 0.4, 0), (-3.0, 1.5, 0), (0.6, 0.8, 0)

    small.hide_render = True                                                          # Only for the game.

    def again(item, at, turn=0.0, size=1.0):
        copy = item.copy()
        bpy.context.scene.collection.objects.link(copy)
        copy.location, copy.rotation_euler, copy.scale = at, (0, 0, turn), (size,) * 3

    again(w, (3.2, 3.98, 0.75))
    again(d, (1.4, 3.98, 0.12))
    again(pot, (0.45, 3.4, 0.12), 1.0)
    again(hanging, (-2.8, 3.2, 2.2))
    again(hanging, (2.4, 3.2, 2.2))
    again(l, (1.75, 1.4, 0))
    again(hedge, (3.0, 1.5, 0))
    for x in range(-2, 2):
        for y in range(3):
            if (x, y) != (0, 0):
                again(tiles, (0.6 + 2 * x, 0.8 - 2 * y, 0))
    if touches:
        add_touches([item for item in bpy.data.objects if item.name.startswith("Prop_PendantLamp_01")])


def add_touches(pendants):
    lamp_, tiles, blocks = (builder() for builder in TOUCHES)
    scene = bpy.context.scene

    def put(item, at):
        copy = item.copy()
        scene.collection.objects.link(copy)
        copy.location = at

    for old in pendants:
        old.hide_render = True
        put(lamp_, old.location)
    for i in range(5):
        put(tiles, (-3.2 + 1.6 * i, 2.2, 0.12))
    for x in (-3.95, 0.3):
        put(blocks, (x, 3.98, 0.4))
    for item in (lamp_, tiles, blocks):
        item.hide_render = True


def light(scene):
    world = bpy.data.worlds.new("Day")
    world.use_nodes = True
    scene.world = world
    back = next(node for node in world.node_tree.nodes if node.type == "BACKGROUND")
    back.inputs["Color"].default_value, back.inputs["Strength"].default_value = (0.62, 0.68, 0.75, 1), 0.75
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy, sun.data.color, sun.data.angle = 2.6, (1, 0.95, 0.86), math.radians(4)
    high, turn = math.radians(46), math.radians(34)                                   # The game's sun at 15.30.
    sun.rotation_euler = Vector((math.cos(high) * math.sin(turn), math.cos(high) * math.cos(turn), -math.sin(high))).to_track_quat("-Z", "Y").to_euler()
    scene.collection.objects.link(sun)
    camera = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
    scene.collection.objects.link(camera)
    scene.camera = camera
    look, down = Vector((-0.1, 1.6, 0.8)), math.radians(27)
    camera.location = look + 11 * Vector((0, -math.cos(down), math.sin(down)))
    camera.rotation_euler = (look - camera.location).to_track_quat("-Z", "Y").to_euler()
    camera.data.lens = 40
    scene.render.engine = "CYCLES"
    scene.cycles.samples, scene.cycles.use_denoising = 32, True
    scene.render.resolution_x, scene.render.resolution_y = 1280, 720
    scene.view_settings.view_transform = "Standard"


def clear():
    for item in list(bpy.data.objects):
        bpy.data.objects.remove(item)


def main():
    clear()
    passes = "passes" in given
    plain = "white" in given or "touches" in given
    if not passes and not plain:
        for builder in BUILDERS + TOUCHES:
            item = builder()
            item.data.calc_loop_triangles()
            print("ASSET", item.name, len(item.data.loop_triangles), "triangles", [round(v, 2) for v in item.dimensions], flush=True)
            bpy.ops.wm.save_as_mainfile(filepath=str(folder / f"{item.name}.blend"), check_existing=False)
            clear()
    if "models" in given:
        return
    scene = bpy.context.scene
    light(scene)
    keep = set(bpy.data.objects)
    for name, new in (("before", False), ("after", True)):
        if plain and not new:
            continue
        for item in set(bpy.data.objects) - keep:
            bpy.data.objects.remove(item)
        yard(new)
        if passes:
            layer = scene.view_layers[0]
            layer.use_pass_normal = layer.use_pass_position = layer.use_pass_diffuse_color = layer.use_pass_shadow = True
            layer.use_pass_diffuse_direct = True
            scene.render.image_settings.media_type = "MULTI_LAYER_IMAGE"
            scene.render.resolution_percentage = 100
        scene.render.filepath = str(folder / (given[2] if plain else name))
        bpy.ops.render.render(write_still=True)
        if passes:                                                                    # Once more with only a white sun: its light and its shadow.
            back = next(node for node in scene.world.node_tree.nodes if node.type == "BACKGROUND")
            sun = bpy.data.objects["Sun"].data
            back.inputs["Strength"].default_value, sun.energy, sun.color = 0, math.pi, (1, 1, 1)
            scene.render.filepath = str(folder / f"{name}-sun")
            bpy.ops.render.render(write_still=True)
            back.inputs["Strength"].default_value, sun.energy, sun.color = 0.75, 2.6, (1, 0.95, 0.86)


main()
