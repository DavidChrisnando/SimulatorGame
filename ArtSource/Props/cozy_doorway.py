"""Builds the porch lantern, the plant pot and the door mat for Hotel Juragan in Blender 5.3, and a look test of Kamar 1 at noon and in the evening.

    blender --background --factory-startup --python cozy_doorway.py -- OUTPUT_FOLDER KAMAR_01.PY [OWNER.BLEND]

It writes Prop_PorchLantern_01.blend, Prop_TerracePot_01.blend, Prop_DoorMat_01.blend and the pictures noon.png, evening-plain.png and evening.png.
Metres. The pivot of the lantern is the middle of its wall mount, on the wall. It points south, away from the wall.
"""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

sys.path.insert(0, str(Path(__file__).resolve().parent))
from terrace_pot import pot

folder, room_script, *people = (Path(given).resolve() for given in sys.argv[sys.argv.index("--") + 1:])
room = {"__name__": "kamar_01"}
exec(room_script.read_text().rsplit("\nmain()", 1)[0], room)
Part, group, material, linear = room["Part"], room["group"], room["material"], room["linear"]
room["COLOURS"].update({"Perunggu Tua": "4B382B", "Kaca Susu": "FFF0CC"})

POT_PLACE = Vector((-1.5, -2.3, 0.02))
DOOR_SIDE = Vector((-0.78, -1.95, 1.62))


def lantern(where, at=(0, 0, 0)):
    part = Part("Prop_PorchLantern_01", "Perunggu Tua", "Kaca Susu")
    part.box((0, -0.0075, -0.07), (0.07, 0.015, 0.14), 0, 0.004)          # Wall plate.
    part.box((0, -0.05, 0.025), (0.022, 0.09, 0.022))                      # Arm.
    y = -0.09
    part.tube((0, y, 0.055), 0.018, 0.03, 0, 0.008, 8)                     # Knob.
    part.tube((0, y, 0.0), 0.128, 0.06, 0, 0.02, 4, (0, 0, 45))            # Roof of the lantern.
    part.box((0, y, -0.012), (0.182, 0.176, 0.014), 0, 0.004)
    part.box((0, y, -0.195), (0.115, 0.115, 0.185), 1, 0.012)              # Frosted bulb.
    for x in (-0.067, 0.067):
        for side in (-0.067, 0.067):
            part.box((x, y + side, -0.205), (0.016, 0.016, 0.197))
    part.box((0, y, -0.222), (0.16, 0.16, 0.022), 0, 0.005)
    part.tube((0, y, -0.24), 0.02, 0.02, 0, 0.045, 8)
    return part.place(where, at)


def light(evening, lit):
    scene = bpy.context.scene
    sun = bpy.data.objects["Sun"]
    back = next(node for node in scene.world.node_tree.nodes if node.type == "BACKGROUND")
    if evening:
        sun.data.energy, sun.data.color, sun.data.angle = 3.0, (1, 0.6, 0.36), math.radians(8)
        sun.rotation_euler = (math.radians(62), 0, math.radians(-58))
        back.inputs["Color"].default_value, back.inputs["Strength"].default_value = (0.5, 0.45, 0.78, 1), 0.62
    else:
        back.inputs["Color"].default_value, back.inputs["Strength"].default_value = (0.62, 0.68, 0.75, 1), 0.75
        sun.data.energy, sun.data.color, sun.data.angle = 2.6, (1, 0.95, 0.86), math.radians(4)
        sun.rotation_euler = (math.radians(38), math.radians(-24), 0)
    glass = next(node for node in material("Kaca Susu").node_tree.nodes if node.type == "BSDF_PRINCIPLED")
    glass.inputs["Emission Color"].default_value = (1, 0.55, 0.14, 1)
    glass.inputs["Emission Strength"].default_value = 0.75 if lit else 0
    bpy.data.objects["Lantern light"].hide_render = not lit


def door_mat(part):
    """A woven mat. The dark strips lie a little higher than the straw. The pivot is the middle of its base."""
    part.box((0, 0, 0), (0.72, 0.42, 0.011), 0)
    for y in (-0.19, 0.19):
        part.box((0, y, 0), (0.72, 0.04, 0.015), 1)
    for x in (-0.34, 0.34):
        part.box((x, 0, 0), (0.04, 0.34, 0.015), 1)
    for i in range(9):  # Bands of straw across the mat.
        part.box((-0.272 + 0.068 * i, 0, 0.009), (0.022, 0.34, 0.004), 1)
    return part


def save(item):
    item.data.calc_loop_triangles()
    print("ASSET", item.name, len(item.data.loop_triangles), "triangles", [round(v, 3) for v in item.dimensions])
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / f"{item.name}.blend"))


def main():
    for item in list(bpy.data.objects):
        bpy.data.objects.remove(item)
    asset = lantern(group("Lantern"))
    save(asset)
    bpy.data.objects.remove(asset)
    plant = pot(Part("Prop_TerracePot_01", "Genteng", "Hijau Botol")).place(group("Pot"), smooth=True)
    save(plant)
    bpy.data.objects.remove(plant)
    mat = door_mat(Part("Prop_DoorMat_01", "Kasur Lama", "Kayu Tua")).place(group("Mat"))
    save(mat)
    bpy.data.objects.remove(mat)
    asset = lantern(group("Lantern in the picture"))
    plant = pot(Part("Prop_TerracePot_01", "Genteng", "Hijau Botol")).place(group("Pot in the picture"), smooth=True)
    mat = door_mat(Part("Prop_DoorMat_01", "Kasur Lama", "Kayu Tua")).place(group("Mat in the picture"))

    room["build_room"]()
    room["build_bed"]()
    room["build_mattresses"]()
    room["build_view"]()
    asset.location, plant.location, mat.location = DOOR_SIDE, POT_PLACE, (0, -2.22, 0.02)
    lamp = bpy.data.objects.new("Lantern light", bpy.data.lights.new("Lantern light", "POINT"))
    lamp.data.energy, lamp.data.color, lamp.data.shadow_soft_size = 20, (1, 0.6, 0.3), 0.15
    lamp.location = DOOR_SIDE + Vector((0.1, -0.7, -0.25))
    bpy.context.scene.collection.objects.link(lamp)
    for blend in people:
        with bpy.data.libraries.load(str(blend)) as (source, target):
            target.objects = [blend.stem]
        person = target.objects[0]
        bpy.context.scene.collection.objects.link(person)
        person.location, person.rotation_euler = (1.42, -3.15, 0.02), (0, 0, math.radians(-35))

    # The angle of the game's camera, but closer, so the doorway can be judged.
    camera, down = bpy.context.scene.camera, math.radians(38)
    camera.location = Vector((0, -2.1, 0.95)) + 6.2 * Vector((0, -math.cos(down), math.sin(down)))
    bpy.context.scene.render.resolution_x, bpy.context.scene.render.resolution_y = 1600, 900
    for name, evening, lit, shown in (("noon", False, False, True), ("evening-plain", True, False, False), ("evening", True, True, True)):
        asset.hide_render = plant.hide_render = mat.hide_render = not shown
        light(evening, lit)
        bpy.context.scene.render.filepath = str(folder / f"{name}.png")
        bpy.ops.render.render(write_still=True)


main()
