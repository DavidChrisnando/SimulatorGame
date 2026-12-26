"""Builds the picture behind the title screen of Hotel Juragan in Blender 5.3: the small hotel in the evening.

    blender --background --factory-startup --python title_evening.py -- OUTPUT.PNG WIDTH MODELS...

MODELS are the .blend files of both owners, two guests, the porch lantern, the terrace pot and the broad-leaf plant.
The right third stays quiet, because the title and the buttons go there.
"""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

picture, width, *blends = sys.argv[sys.argv.index("--") + 1:]
room = {"__name__": "kamar_01"}
exec((Path(__file__).resolve().parent / "kamar_01.py").read_text().rsplit("\nmain()", 1)[0], room)
Part, group, material = room["Part"], room["group"], room["material"]
room["COLOURS"].update({
    "Jendela": "FFD88A", "Lampu Hangat": "FFE2A0", "Bukit": "5B5F86", "Bukit Jauh": "8A7C9E", "Daun Malam": "3C6B57", "Batang": "7A5A45",
    "Halaman": "A88E6B", "Emas Lembut": "B98A3A", "Arang": "3A3D40", "Paving Malam": "B9A08C", "Rumput": "5C7A4C"})
WALL = 0.0  # The front of the hotel.


def glow(name, colour, strength):
    shader = next(node for node in material(name).node_tree.nodes if node.type == "BSDF_PRINCIPLED")
    shader.inputs["Emission Color"].default_value, shader.inputs["Emission Strength"].default_value = (*colour, 1), strength


def lamp(kind, at, energy, colour, size=0.15, turn=None):
    light = bpy.data.objects.new("Light", bpy.data.lights.new("Light", kind))
    light.data.energy, light.data.color, light.location = energy, colour, at
    if kind == "SUN":
        light.data.angle, light.rotation_euler = size, turn
    else:
        light.data.shadow_soft_size = size
    bpy.context.scene.collection.objects.link(light)


def model(stem, at, turn=0.0, size=1.0):
    """Puts one of the finished models in the picture."""
    blend = next(blend for blend in blends if Path(blend).stem == stem)
    with bpy.data.libraries.load(str(Path(blend).resolve())) as (_, target):
        target.objects = [stem]
    item = target.objects[0]
    bpy.context.scene.collection.objects.link(item)
    item.location, item.rotation_euler, item.scale = at, (0, 0, math.radians(turn)), (size,) * 3


def hotel(where):
    house = Part("House", "Krem Kapur", "Kayu Tua", "Genteng", "Seprai", "Jendela", "Emas Lembut")
    house.box((0, WALL + 1.6, 0), (8.6, 3.2, 2.75))
    house.box((0, WALL - 0.02, 0), (8.64, 0.06, 0.32), 1)
    for x in (-2.2, 2.2):
        house.box((x + 0.9, WALL - 0.03, 0), (1.12, 0.08, 2.2), 1)
        house.box((x + 0.9, WALL - 0.075, 0.3), (0.78, 0.03, 0.7), 1, 0.01)
        house.box((x + 0.9, WALL - 0.075, 1.15), (0.78, 0.03, 0.85), 1, 0.01)
        house.box((x + 1.32, WALL - 0.11, 1.0), (0.05, 0.06, 0.17), 5)
        house.box((x - 0.95, WALL - 0.03, 0.85), (1.6, 0.08, 1.2), 3)
        house.box((x - 0.95, WALL - 0.06, 0.93), (1.44, 0.05, 1.04), 4)
        house.box((x - 0.95, WALL - 0.09, 0.93), (0.05, 0.04, 1.04), 3)
        house.box((x - 0.95, WALL - 0.09, 1.5), (1.44, 0.04, 0.05), 3)
        house.box((x - 0.95, WALL - 0.12, 0.79), (1.76, 0.2, 0.06), 3)
    for x in (-4.15, 0, 4.15):  # The posts of the veranda.
        house.box((x, WALL - 1.55, 0), (0.13, 0.13, 2.5), 1)
    house.box((0, WALL - 1.55, 2.42), (8.6, 0.13, 0.14), 1)
    house.place(where)
    roof = Part("Roof", "Genteng")
    roof.box((0, 0, 0), (9.6, 5.3, 0.14))
    for i in range(25):
        roof.box((-4.68 + 0.39 * i, 0, 0.13), (0.12, 5.3, 0.07))
    item = roof.place(where, (0, WALL + 0.55, 3.35))
    item.rotation_euler = (math.radians(22), 0, 0)


def lights_on_a_string(where):
    part = Part("String lights", "Arang", "Lampu Hangat")
    ends = [(-4.15, 2.36), (0, 2.36), (4.15, 2.36)]
    for (x0, z0), (x1, z1) in zip(ends, ends[1:]):
        points = [Vector((x0 + (x1 - x0) * t / 8, WALL - 1.66, z0 - 0.34 * (1 - (t / 4 - 1) ** 2))) for t in range(9)]
        for a, b in zip(points, points[1:]):
            part.box(((a.x + b.x) / 2, a.y, (a.z + b.z) / 2), (b.x - a.x, 0.014, 0.014))
        for point in points[1:-1]:
            part.ball(tuple(point - Vector((0, 0, 0.06))), 0.055, 1)
    part.place(where, (0, 0, 0))


def palm(where, at, height, turn):
    trunk = Part("Trunk", "Batang")
    for i in range(6):
        trunk.tube((0.012 * i * i, 0, height * i / 6), 0.17 - 0.012 * i, height / 6 + 0.04, 0, 0.13 - 0.01 * i, 8)
    trunk.place(where, at)
    for i in range(9):
        leaf = Part("Leaf", "Daun Malam")
        x, z, slope = 0.0, 0.0, -25 + 18 * (i % 2)
        for wide in (0.22, 0.4, 0.42, 0.32, 0.16):
            down = math.radians(slope)
            for side in (-1, 1):  # Two halves, folded like a roof.
                leaf.box((x + 0.2 * math.cos(down), side * wide * 0.22, z - 0.2 * math.sin(down)), (0.46, wide / 2, 0.03), 0, 0, (side * -28, slope, 0))
            x, z, slope = x + 0.4 * math.cos(down), z - 0.4 * math.sin(down), slope + 21
        item = leaf.place(where, tuple(Vector(at) + Vector((0.3, 0, height))))
        item.rotation_euler = (0, 0, math.radians(turn + 40 * i))


def around(where):
    Part("Yard", "Halaman").box((0, -1, -0.12), (60, 9, 0.1)).place(where)
    Part("Grass", "Rumput").box((0, 15, -0.14), (90, 26, 0.1)).place(where)
    floor = Part("Veranda", "Paving Malam")
    floor.box((0, WALL - 0.9, -0.02), (9.0, 1.8, 0.12), 0, 0.02)
    for i in range(7):
        floor.box((3.1 - 0.12 * (i % 2), WALL - 2.35 - 0.62 * i, -0.02), (1.15, 0.5, 0.05), 0, 0.02)
    floor.place(where)
    hills = Part("Hills", "Bukit", "Bukit Jauh")
    for x, y, r, colour in ((-24, 52, 13, 1), (-4, 56, 15, 1), (20, 54, 12, 1), (36, 52, 14, 1), (-15, 40, 8, 0), (12, 42, 7, 0), (28, 40, 9, 0)):
        hills.tube((x, y, -1), r, r * 0.62, colour, r * 0.12, 9)
    hills.place(where)
    trees = Part("Trees", "Daun Malam", "Batang")
    for x, y, r in ((-9.2, 5, 1.1), (-7.0, 7, 1.0), (7.6, 7.5, 0.95), (9.6, 6.5, 0.8), (12.4, 8, 1.1), (15.0, 7, 0.9)):
        trees.tube((x, y, 0), 0.16, 2.6, 1, 0.12, 7)
        for dx, dz, share in ((0, 0.4, 1), (-0.75, 0.0, 0.7), (0.7, 0.1, 0.75)):
            trees.ball((x + dx * r * 0.8, y, 1.7 + r * 0.6 + dz), r * share, 0)
    trees.place(where, smooth=False)
    fence = Part("Fence", "Kayu Tua")
    for start, end in ((5.0, 16.0), (-16.0, -5.0)):
        for i in range(int((end - start) / 0.42)):
            fence.box((start + 0.42 * i, 1.2, 0), (0.3, 0.05, 0.85 + 0.06 * (i % 2)))
        fence.box(((start + end) / 2, 1.25, 0.55), (end - start, 0.05, 0.09))
    fence.place(where)


def sky():
    world = bpy.data.worlds.new("Evening")
    world.use_nodes = True
    bpy.context.scene.world = world
    nodes, links = world.node_tree.nodes, world.node_tree.links
    back = next(node for node in nodes if node.type == "BACKGROUND")
    back.inputs["Strength"].default_value = 0.8
    place, split, ramp = nodes.new("ShaderNodeTexCoord"), nodes.new("ShaderNodeSeparateXYZ"), nodes.new("ShaderNodeValToRGB")
    links.new(place.outputs["Generated"], split.inputs[0])
    links.new(split.outputs["Z"], ramp.inputs[0])
    links.new(ramp.outputs[0], back.inputs["Color"])
    stops = ramp.color_ramp.elements
    stops[0].position, stops[0].color = 0.0, (1, 0.55, 0.28, 1)
    stops[1].position, stops[1].color = 0.5, (0.14, 0.13, 0.36, 1)
    for position, colour in ((0.12, (0.93, 0.42, 0.36, 1)), (0.26, (0.45, 0.27, 0.5, 1))):
        stops.new(position).color = colour


def main():
    for item in list(bpy.data.objects):
        bpy.data.objects.remove(item)
    place = group("Title")
    around(place)
    hotel(place)
    lights_on_a_string(place)
    palm(place, (-6.1, 1.9, 0), 4.6, 10)
    palm(place, (5.9, 3.0, 0), 5.2, 55)
    glow("Jendela", (1, 0.62, 0.22), 1.0)
    glow("Lampu Hangat", (1, 0.66, 0.28), 3.0)
    for x in (-2.05, 2.35):
        model("Prop_PorchLantern_01", (x, WALL, 1.72), size=1.25)
        lamp("POINT", (x + 0.1, WALL - 0.75, 1.55), 32, (1, 0.62, 0.3))
    glow("Kaca Susu", (1, 0.6, 0.2), 1.5)
    model("Prop_TerracePot_01", (-4.35, WALL - 0.45, 0.1), 0, 1.15)
    model("Prop_TerracePot_01", (0.35, WALL - 0.4, 0.1), 80, 1.0)
    for at, turn, size in (((-5.4, -0.9, 0), 20, 1.0), ((4.9, -0.3, 0), 100, 1.0)):
        model("Prop_BroadLeafPlant_01", at, turn, size)
    model("Character_Owner_02", (-1.95, WALL - 2.75, 0), 6)
    model("Character_Owner_01", (-0.85, WALL - 2.9, 0), -4)
    model("Character_Guest_01", (2.05, WALL - 3.0, 0), -48)
    model("Character_Guest_02", (3.1, WALL - 2.7, 0), -38)

    lamp("SUN", (0, 0, 9), 1.5, (1, 0.62, 0.42), math.radians(8), (math.radians(58), 0, math.radians(38)))
    sky()
    camera = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
    bpy.context.scene.collection.objects.link(camera)
    camera.data.lens, camera.location = 35, (3.1, -13.5, 2.6)
    camera.rotation_euler = (Vector((3.1, 0, 2.0)) - camera.location).to_track_quat("-Z", "Y").to_euler()
    render = bpy.context.scene
    render.camera, render.render.engine, render.cycles.samples, render.cycles.use_denoising = camera, "CYCLES", 32, True
    render.view_settings.view_transform = "Standard"
    render.render.resolution_x, render.render.resolution_y = int(width), int(width) * 9 // 20
    render.render.filepath = str(Path(picture).resolve())
    bpy.ops.render.render(write_still=True)


main()
