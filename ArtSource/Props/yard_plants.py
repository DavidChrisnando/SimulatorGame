"""Builds the two plants of the hotel yard (T-36) for Hotel Juragan, and a picture of both beside the owner's height.

    blender --background --factory-startup --python yard_plants.py -- OUTPUT_FOLDER KAMAR_01.PY TERRACE_POT_FOLDER

It writes Prop_BroadLeafPlant_01.blend, Prop_GroundCover_01.blend and yard-plants.png. Metres. The pivots are the middle of the base.
"""
import math
import random
import sys
from pathlib import Path

import bpy
import bmesh
from mathutils import Matrix, Vector

folder, room_script, pot_folder = (Path(given).resolve() for given in sys.argv[sys.argv.index("--") + 1:])
sys.path.insert(0, str(pot_folder))
from terrace_pot import pot

room = {"__name__": "kamar_01"}
exec(room_script.read_text().rsplit("\nmain()", 1)[0], room)
Part, group = room["Part"], room["group"]

# Turn in degrees, length of the blade, height where it leaves the stem, how far it bends over, width.
BANANA_LEAVES = ((-100, 0.92, 0.4, 2.0, 0.33), (-35, 0.88, 0.46, 1.7, 0.31), (28, 0.94, 0.4, 2.05, 0.33),
                 (92, 0.86, 0.48, 1.45, 0.31), (152, 0.92, 0.42, 1.95, 0.33), (212, 0.88, 0.46, 1.75, 0.31))
YOUNG_LEAVES = ((-130, 0.42, 0.16, 1.5, 0.19), (-10, 0.4, 0.17, 1.6, 0.18), (110, 0.44, 0.18, 1.2, 0.18))


def tube(part, points, radii, sides, colour):
    shape = bmesh.new()
    rings = [[shape.verts.new(Vector(at) + Vector((r * math.cos(math.tau * i / sides), r * math.sin(math.tau * i / sides), 0))) for i in range(sides)]
             for at, r in zip(points, radii)]
    for low, high in zip(rings, rings[1:]):
        for i in range(sides):
            shape.faces.new((low[i], low[(i + 1) % sides], high[(i + 1) % sides], high[i]))
    shape.faces.new(rings[0][::-1])
    shape.faces.new(rings[-1])
    for face in shape.faces:
        face.material_index = colour if face.calc_center_median().z < 0.24 else 0
    part._join(shape, Matrix())


def blade(part, turn, start, length, rise, bend, width, widths=(0.12, 0.85, 1.0, 0.8, 0.1), thick=0.012, colour=0, at=(0, 0, 0)):
    """A broad leaf that goes up and bends over, with a fold in the middle. It has two sides, so it is seen from below too."""
    shape, rows = bmesh.new(), []
    for step, part_of_width in enumerate(widths):
        t = step / (len(widths) - 1)
        angle = math.radians(rise) - bend * t
        # The middle line is the sum of short steps along the bending angle.
        out = up = 0.0
        for i in range(int(t * 40)):
            a = math.radians(rise) - bend * i / 40
            out += math.cos(a) * length / 40
            up += math.sin(a) * length / 40
        half = width / 2 * part_of_width
        across = Vector((-math.sin(angle), 0, math.cos(angle)))
        middle = Vector((start[0] + out, 0, start[1] + up))
        rows.append([[shape.verts.new(middle + Vector((0, side * half, 0)) + across * (abs(side) * 0.22 * half - low * thick)) for side in (-1, 0, 1)] for low in (0, 1)])
    for (top, low), (top2, low2) in zip(rows, rows[1:]):
        for i in (0, 1):
            shape.faces.new((top[i], top2[i], top2[i + 1], top[i + 1]))
            shape.faces.new((low[i + 1], low2[i + 1], low2[i], low[i]))
        shape.faces.new((low[0], low2[0], top2[0], top[0]))
        shape.faces.new((top[2], top2[2], low2[2], low[2]))
    top, low = rows[-1]  # Closes the tip. The other end is inside the stem.
    for i in (0, 1):
        shape.faces.new((low[i], low[i + 1], top[i + 1], top[i]))
    bmesh.ops.recalc_face_normals(shape, faces=shape.faces)
    for face in shape.faces:
        face.material_index = colour
    part._join(shape, Matrix.Translation(at) @ Matrix.Rotation(math.radians(turn), 4, "Z"))


def broad_leaf(part):
    """A young banana plant with a small one beside it. Big leaves rise from a short stem and hang over. Material 0 is leaf, 1 is the dry foot of the stem."""
    tube(part, ((0, 0, 0), (0.01, 0, 0.24), (0, 0, 0.56)), (0.115, 0.09, 0.055), 8, 1)
    for turn, length, height, bend, width in BANANA_LEAVES:
        blade(part, turn, (0.02, height), length, 80, bend, width)
    young = (0.22, -0.13, 0)
    tube(part, (young, (young[0], young[1], 0.23)), (0.05, 0.03), 5, 0)
    for turn, length, height, bend, width in YOUNG_LEAVES:
        blade(part, turn, (0.01, height), length, 76, bend, width, (0.15, 1.0, 0.85, 0.1), at=young)
    return part


def ground_cover(part):
    """A low bed of 1.0 by 0.45 metres: soft green cushions with yellow flowers. Material 0 is leaf, 1 is flower."""
    dice = random.Random(6)
    cushions = ((-0.33, 0.03, 0.17, 0.13), (-0.08, -0.06, 0.18, 0.16), (0.17, 0.05, 0.19, 0.14), (0.37, -0.03, 0.13, 0.11), (-0.12, 0.1, 0.14, 0.13))
    for x, y, wide, high in cushions:
        shape = bmesh.new()
        sides = 9
        rings = [[shape.verts.new((x + wide * r * math.cos(math.tau * (i + turn) / sides) * dice.uniform(0.9, 1.08), y + wide * r * math.sin(math.tau * (i + turn) / sides) * dice.uniform(0.9, 1.08), high * z))
                  for i in range(sides)] for r, z, turn in ((0.95, 0, 0), (1, 0.45, 0), (0.62, 0.88, 0.5))]
        top = shape.verts.new((x, y, high))
        for low, up in zip(rings, rings[1:]):
            for i in range(sides):
                shape.faces.new((low[i], low[(i + 1) % sides], up[(i + 1) % sides], up[i]))
        for i in range(sides):
            shape.faces.new((rings[-1][i], rings[-1][(i + 1) % sides], top))
        part._join(shape, Matrix())
    for x, y, wide, high in cushions:  # Three flowers on every cushion.
        for i in range(3):
            turn, out = math.tau * (i / 3 + dice.uniform(-0.08, 0.08)), wide * 0.55
            flower(part, Vector((x + out * math.cos(turn), y + out * math.sin(turn), high * 0.95)), dice.uniform(0.042, 0.052))
    return part


def flower(part, at, size):
    """A little star with five petals, a flat cone that opens to the sky."""
    shape = bmesh.new()
    middle = shape.verts.new((0, 0, 0))
    rim = [shape.verts.new((size * (1 if i % 2 else 0.66) * math.cos(math.tau * i / 10), size * (1 if i % 2 else 0.66) * math.sin(math.tau * i / 10), 0.018)) for i in range(10)]
    for i in range(10):
        shape.faces.new((middle, rim[i], rim[(i + 1) % 10])).material_index = 1
    part._join(shape, Matrix.Translation(at))


def save(item):
    mesh = item.data
    mesh.calc_loop_triangles()
    print("ASSET", item.name, len(mesh.loop_triangles), "triangles", [round(v, 3) for v in item.dimensions], [m.name for m in mesh.materials], "lowest", round(min(v.co.z for v in mesh.vertices), 4))
    for screen in bpy.data.screens:  # Blender remembers folders of this computer, which nobody else needs.
        for area in screen.areas:
            for space in area.spaces:
                if space.type == "FILE_BROWSER" and space.params:
                    space.params.directory = b""
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / f"{item.name}.blend"))


def main():
    bpy.context.preferences.filepaths.save_version = 0
    for item in list(bpy.data.objects):
        bpy.data.objects.remove(item)
    makers = (("Prop_BroadLeafPlant_01", broad_leaf, ("Hijau Botol", "Kayu Tua")), ("Prop_GroundCover_01", ground_cover, ("Hijau Botol", "Kuning Papan")))
    for name, make, colours in makers:
        item = make(Part(name, *colours)).place(group(name), smooth=False)
        save(item)
        bpy.data.objects.remove(item)

    for name, make, colours, spots in ((*makers[0], ((-1.05, 0.45, 0), (1.8, 0.6, 50))), (*makers[1], ((-0.1, -0.1, 0), (1.0, -0.1, 180), (2.1, -0.1, 0)))):
        for x, y, turn in spots:
            item = make(Part(name, *colours)).place(group("Picture"), smooth=False)
            item.location, item.rotation_euler = (x, y, 0), (0, 0, math.radians(turn))
    item = pot(Part("Prop_TerracePot_01", "Genteng", "Hijau Botol")).place(group("Picture"), smooth=True)
    item.location = (0.35, 0.6, 0)
    ground = Part("Ground", "Ubin", "Tanah")
    for i in range(12):
        for j in range(3):
            ground.box((-2.75 + 0.5 * i, -1.35 + 0.5 * j, -0.04), (0.47, 0.47, 0.045), 0, 0.01)
    ground.box((0, 0, -0.08), (9, 9, 0.05), 1)
    ground.place(group("Picture"))

    scene = bpy.context.scene
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy, sun.data.color, sun.data.angle = 3.2, (1, 0.93, 0.82), math.radians(5)
    sun.rotation_euler = (math.radians(42), math.radians(-28), 0)
    scene.collection.objects.link(sun)
    scene.world = bpy.data.worlds.new("Sky")
    scene.world.use_nodes = True
    scene.world.node_tree.nodes["Background"].inputs["Color"].default_value = (0.65, 0.72, 0.8, 1)
    scene.world.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.8
    camera = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
    camera.data.lens = 50
    down = math.radians(32)
    camera.location = Vector((0.45, 0, 0.45)) + 6.4 * Vector((0, -math.cos(down), math.sin(down)))
    camera.rotation_euler = (math.radians(90) - down, 0, 0)
    scene.collection.objects.link(camera)
    scene.camera = camera
    scene.render.engine = "CYCLES"
    scene.cycles.samples, scene.cycles.use_denoising = 48, True
    scene.view_settings.view_transform = "Standard"
    scene.render.resolution_x, scene.render.resolution_y = 1600, 900
    scene.render.filepath = str(folder / "yard-plants.png")
    bpy.ops.render.render(write_still=True)


room["COLOURS"].update({"Ubin": "BDB7AB", "Tanah": "9A7B5C"})
main()
