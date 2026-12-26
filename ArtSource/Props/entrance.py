"""Builds the hotel sign at the gate and the reception desk of Hotel Juragan in Blender 5.3, and pictures of both.

    blender --background --factory-startup --python entrance.py -- OUTPUT_FOLDER STYLE [OWNER.BLEND]

STYLE is ukir, bilah or kawung. It writes Prop_HotelSign_01.blend, Furniture_Reception_01.blend, far.png and near.png.
Metres. The front is -Y. The pivot of the sign is on the ground in the middle of the opening, and that of the desk is the middle of its base.
"""
import math
import sys
from pathlib import Path

import bpy
import bmesh  # After bpy, which brings it along.
from mathutils import Vector

folder, style, *people = sys.argv[sys.argv.index("--") + 1:]
folder = Path(folder).resolve()
folder.mkdir(parents=True, exist_ok=True)
room = {"__name__": "kamar_01"}
exec((Path(__file__).resolve().parents[1] / "Rooms" / "kamar_01.py").read_text().rsplit("\nmain()", 1)[0], room)
Part, group, material = room["Part"], room["group"], room["material"]
room["COLOURS"].update({"Emas Lembut": "B98A3A", "Papan": "268CA6", "Aspal": "6A6A6E", "Paving": "BDB7AB", "Lampu": "FFE68C"})

POST = 1.65      # From the middle of the opening to the middle of each post.
BOARD = (3.6, 0.08, 0.8)
LOW = 2.4        # The lower edge of the board.


def shape(part, outline, deep, at, slot=0, side=1):
    """An outline of (x, z) pairs as a flat piece, "deep" thick. With side -1 it is mirrored."""
    made = bmesh.new()
    front = [made.verts.new((x * side, -deep / 2, z)) for x, z in outline]
    back = [made.verts.new((x * side, deep / 2, z)) for x, z in outline]
    made.faces.new(front)
    made.faces.new(back[::-1])
    for i in range(len(front)):
        j = (i + 1) % len(front)
        made.faces.new((front[j], front[i], back[i], back[j]))
    return part._merge(made, at, 0, (0, 0, 0), slot)


def bracket(size, steps=5):
    """A corner piece with a hollow curve, from the post outwards."""
    curve = [(size - math.sin(math.pi / 2 * i / steps) * size * 0.86, -size * 1.15 + size * 1.0 * (1 - math.cos(math.pi / 2 * (1 - i / steps)) * 1.0) * 1.0) for i in range(steps + 1)]
    return [(0, 0), (size, 0)] + [(x, -0.05 - (size * 1.1) * (i / steps) ** 1.7) for i, (x, _) in enumerate(curve)] + [(0, -0.05 - size * 1.1)]


def posts():
    second = {"ukir": "Semen", "bilah": "Arang", "kawung": "Krem Kapur"}[style]
    part = Part("Posts", "Kayu Tua", second)
    for side in (-1, 1):
        x = side * POST
        if style == "ukir":  # A round-shouldered Javanese pillar on a stone foot.
            part.box((x, 0, 0), (0.3, 0.3, 0.1), 1, 0.012).tube((x, 0, 0.1), 0.2, 0.14, 1, 0.135, 4, (0, 0, 45))
            part.box((x, 0, 0.24), (0.15, 0.15, 2.16), 0, 0.012)
            for z in (0.62, 1.95):
                part.box((x, 0, z), (0.2, 0.2, 0.05))
            part.tube((x, 0, 1.2), 0.1, 0.11, 0, 0.15, 4, (0, 0, 45)).tube((x, 0, 1.31), 0.15, 0.11, 0, 0.1, 4, (0, 0, 45))
        elif style == "bilah":  # A wooden plank between two slim dark posts.
            for away in (-0.105, 0.105):
                part.box((x + away, 0, 0), (0.045, 0.13, 2.4), 1)
            part.box((x, 0, 0), (0.17, 0.075, 2.4))
            for z in (0.75, 1.5):
                part.box((x, 0, z), (0.17, 0.09, 0.03), 1)
            part.box((x, 0, 0), (0.28, 0.24, 0.08), 1, 0.01)
        else:  # A plastered pillar as high as the fence, and a wooden post on top.
            part.box((x, 0, 0), (0.32, 0.32, 1.02), 1, 0.01).box((x, 0, 1.02), (0.36, 0.36, 0.06), 0, 0.012)
            part.box((x, 0, 1.08), (0.13, 0.13, 1.32), 0, 0.01)
            diamond = [(0, -0.12), (0.085, 0), (0, 0.12), (-0.085, 0)]
            for z in (0.33, 0.67):
                shape(part, diamond, 0.03, (x, -0.165, z))
        if style != "bilah":
            inner = 0.075 if style == "ukir" else 0.07
            shape(part, bracket(0.3), 0.06, (x - side * inner, 0, 2.29), side=-side)
    if style == "bilah":
        part.box((0, 0, 2.24), (3.56, 0.06, 0.05), 1)
    return part


def board():
    part = Part("Board", "Papan")
    return part.box((0, 0, LOW), BOARD, 0, 0.012)


def frame():
    part = Part("Frame", "Emas Lembut")
    for z in (LOW - 0.1, LOW + 0.8):
        part.box((0, 0, z), (3.8, 0.14, 0.1))
    for side in (-1, 1):
        part.box((side * 1.85, 0, LOW), (0.1, 0.14, 0.8))
        for z in (LOW - 0.05, LOW + 0.85):  # A small knob on each corner.
            shape(part, [(0, -0.1), (0.1, 0), (0, 0.1), (-0.1, 0)], 0.19, (side * 1.85, 0, z))
    return part


def lamps():
    part = Part("Lamps", "Emas Lembut", "Lampu")
    for i in range(7):
        x = -1.5 + 0.5 * i
        part.tube((x, 0, 3.3), 0.055, 0.05, 0, 0.08, 4, (0, 0, 45))
        part.ball((x, 0, 3.35), 0.095, 1)
    return part


def desk():
    second = {"ukir": "Kasur Lama", "bilah": "Seprai", "kawung": "Krem Kapur"}[style]
    part = Part("Furniture_Reception_01", "Kayu Tua", second)
    top = 1 if style == "bilah" else 0
    part.box((0, 0, 0.84), (1.8, 0.7, 0.06), top, 0.012)
    part.box((0, 0.02, 0), (1.66, 0.56, 0.08), 0)
    if style == "ukir":  # Woven rattan in a wooden frame.
        part.box((0, 0.01, 0.08), (1.64, 0.5, 0.76), 1)
        for x in (-0.8, -0.27, 0.27, 0.8):
            part.box((x, 0.01, 0.08), (0.08, 0.58, 0.76), 0, 0.008)
        for z in (0.08, 0.76):
            part.box((0, 0.01, z), (1.6, 0.55, 0.08))
        for middle in (-0.535, 0, 0.535):
            for i in range(4):
                part.box((middle - 0.165 + 0.11 * i, -0.245, 0.16), (0.03, 0.016, 0.6))
            for i in range(4):
                part.box((middle, -0.243, 0.22 + 0.14 * i), (0.44, 0.012, 0.03))
    elif style == "bilah":  # Upright slats, and a white top that comes down on one side.
        part.box((0, 0.03, 0.08), (1.6, 0.52, 0.76), 0)
        for i in range(15):
            part.box((-0.77 + 0.11 * i, -0.25, 0.08), (0.065, 0.05, 0.76))
        part.box((0.87, 0, 0), (0.06, 0.7, 0.84), 1)
        part.box((-0.87, 0, 0), (0.06, 0.7, 0.84), 1)
    else:  # Plaster with a kawung pattern: four petals round a small square.
        part.box((0, 0.01, 0.08), (1.64, 0.56, 0.76), 1, 0.01)
        for x in (-0.82, 0.82):
            part.box((x, 0.01, 0), (0.09, 0.62, 0.84), 0, 0.01)
        for middle in (-0.5, 0, 0.5):
            for i in range(4):
                turn = math.radians(45 + 90 * i)
                outline = [(0.035, 0), (0.1, 0.062), (0.17, 0.062), (0.235, 0), (0.17, -0.062), (0.1, -0.062)]
                turned = [(a * math.cos(turn) - c * math.sin(turn), a * math.sin(turn) + c * math.cos(turn)) for a, c in outline]
                shape(part, turned, 0.024, (middle, -0.277, 0.47))
            shape(part, [(0, -0.035), (0.035, 0), (0, 0.035), (-0.035, 0)], 0.024, (middle, -0.277, 0.47))
    return part


def count(item):
    item.data.calc_loop_triangles()
    print("ASSET", style, item.name, len(item.data.loop_triangles), "triangles", [round(v, 3) for v in item.dimensions], len(item.data.materials), "materials")


def save(name, made):
    for item in made:
        count(item)
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / f"{name}.blend"), compress=True)
    for item in made:
        bpy.data.objects.remove(item)


def scene():
    """The gate with simple boxes round it, seen as in the game."""
    around = group("Around")
    Part("Street", "Aspal").box((0, -7.5, -0.12), (30, 9, 0.1)).place(around)
    Part("Pavement", "Paving").box((0, -1.6, -0.1), (30, 3, 0.1)).place(around)
    Part("Yard", "Kasur Lama").box((0, 5, -0.1), (30, 10.2, 0.1)).place(around)
    fence = Part("Fence", "Kayu Tua")
    for side in (-1, 1):
        fence.box((side * 4.25, 0, 0), (5.5, 0.12, 0.9))
    fence.place(around)
    Part("Rooms", "Krem Kapur").box((0, 8, 0), (13, 0.2, 2.6)).place(around)
    Part("Skirting", "Kayu Tua").box((0, 7.88, 0), (13, 0.05, 0.25)).place(around)
    sign = group("Sign")
    for piece in (posts(), board(), frame(), lamps()):
        piece.place(sign)
    desk().place(sign, (4.5, 2.5, 0))
    words = bpy.data.curves.new("Name", "FONT")
    words.body, words.size, words.align_x, words.align_y = "Penginapan Melati", 0.4, "CENTER", "CENTER"
    words.materials.append(material("Seprai"))
    name = bpy.data.objects.new("Name", words)
    name.location, name.rotation_euler = (0, -0.05, LOW + 0.4), (math.radians(90), 0, 0)
    sign.objects.link(name)
    for number, blend in enumerate(people):
        with bpy.data.libraries.load(str(Path(blend).resolve())) as (source, target):
            target.objects = [Path(blend).stem]
        person = target.objects[0]
        bpy.context.scene.collection.objects.link(person)
        person.location, person.rotation_euler = (-0.55, -1.2, 0), (0, 0, math.radians(20))

    world = bpy.data.worlds.new("Day")
    world.use_nodes = True
    bpy.context.scene.world = world
    back = next(node for node in world.node_tree.nodes if node.type == "BACKGROUND")
    back.inputs["Color"].default_value, back.inputs["Strength"].default_value = (0.62, 0.68, 0.75, 1), 0.75
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy, sun.data.color, sun.data.angle, sun.rotation_euler = 2.6, (1, 0.95, 0.86), math.radians(4), (math.radians(42), math.radians(-24), 0)
    bpy.context.scene.collection.objects.link(sun)
    camera = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
    bpy.context.scene.collection.objects.link(camera)
    render = bpy.context.scene
    render.camera = camera
    render.render.engine, render.cycles.samples, render.cycles.use_denoising = "CYCLES", 24, True
    render.view_settings.view_transform = "Standard"
    render.render.resolution_x, render.render.resolution_y = 1280, 720
    for picture, look, distance, down, lens in (("far", (1.7, 0.8, 1.25), 15, 30, 55), ("near", (4.4, 2.2, 0.55), 4.6, 24, 45)):
        angle = math.radians(down)
        camera.data.lens = lens
        camera.location = Vector(look) + distance * Vector((0.0 if picture == "far" else -0.25, -math.cos(angle), math.sin(angle)))
        camera.rotation_euler = (Vector(look) - camera.location).to_track_quat("-Z", "Y").to_euler()
        if picture == "near":  # The fence would stand in front of the desk.
            for item in around.objects:
                item.hide_render = item.name == "Fence"
        render.render.filepath = str(folder / f"{picture}.png")
        bpy.ops.render.render(write_still=True)


def main():
    for item in list(bpy.data.objects):
        bpy.data.objects.remove(item)
    models = group("Model")
    save("Prop_HotelSign_01", [piece.place(models) for piece in (posts(), board(), frame(), lamps())])
    save("Furniture_Reception_01", [desk().place(models)])
    scene()


main()
