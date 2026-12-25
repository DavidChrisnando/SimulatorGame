"""Builds the modern room for Hotel Juragan in Blender 5.3. Jiliani's idea for the later hotel, in the same size as Kamar 1.

Run it from a terminal, next to kamar_01.py, whose tools it uses:
    blender --background --factory-startup --python kamar_modern.py -- BLEND_FOLDER PREVIEW_FOLDER
It writes Kamar_Modern.blend and one preview, by default next to this file. It clears the open scene, so start from an empty file.

Metres. X goes east, Y goes north, Z goes up. The origin is the middle of the floor, and the door side faces south.
The bed stands in the same place as in Kamar 1 and has the same new mattress, pillows and blanket.
"""
import math
import sys
from pathlib import Path

import bpy

HERE = Path(__file__).resolve().parent
# The shapes, colours, new mattress, terrace, light and camera of Kamar 1, without building it.
exec((HERE / "kamar_01.py").read_text(encoding="utf-8").replace("\n\nmain()\n", "\n"))

COLOURS.update({
    "Putih Hangat": "F4F0E6",
    "Kayu Muda": "D0A878",
    "Kayu Muda 2": "C59A68",
    "Emas": "C9A24B",
    "Lampu": "FFE3A8",
})
GLOW = {"Lampu": 2.5}  # Gives light in Blender. In Unity this needs an emission colour.
KEEP = {"Furniture_Mattress_New", "Furniture_Pillow_New", "Furniture_Blanket_New", "Prop_Sandals_01"}


def build_shell():
    """White walls, a wooden floor, a slatted wall with warm light behind the bed, and a wide window with curtains."""
    room = group("Modern room")
    floor = Part("Modern_Floor", "Kayu Muda", "Kayu Muda 2")
    floor.box((0, 0, 0), (3.88, 3.88, 0.03), 1)
    for i in range(13):
        floor.box((-1.8 + i * 0.3, 0, 0.03), (0.285, 3.86, 0.02), i % 2)
    floor.place(room)
    walls = Part("Modern_Walls", "Putih Hangat")
    walls.box((-1.9, 0, 0), (0.1, 3.9, 2.5)).box((1.9, 0, 0), (0.1, 3.9, 2.5)).box((0, 1.9, 0), (3.7, 0.1, 2.5)).place(room)

    panel = Part("Modern_SlatWall", "Arang", "Kayu Muda")
    panel.box((0, 0, 0), (1.76, 0.02, 1.62))
    for i in range(16):
        panel.box((-0.825 + i * 0.11, -0.025, 0), (0.065, 0.035, 1.62), 1)
    panel.place(room, (-0.95, 1.835, FLOOR))
    Part("Modern_WallLight", "Lampu").box((0, 0, 0), (1.76, 0.05, 0.04)).place(room, (-0.95, 1.82, FLOOR + 1.63))

    window = Part("Modern_Window", "Arang", "Langit")
    window.box((0, 0, 0), (1.3, 0.03, 1.0), 1)
    for x in (-0.65, 0, 0.65):
        window.box((x, -0.02, 0), (0.045, 0.05, 1.0))
    window.box((0, -0.018, 0), (1.34, 0.046, 0.045)).box((0, -0.018, 0.96), (1.34, 0.046, 0.045))
    window.place(room, (0.98, 1.85, 0.68))
    curtains = Part("Modern_Curtains", "Seprai", "Emas")
    for x in (-0.71, -0.63, -0.55, 0.56, 0.64, 0.72):
        curtains.box((x, 0, 0), (0.085, 0.035, 1.64), 0, 0.012)
    curtains.box((0, 0, 1.65), (1.6, 0.03, 0.03), 1).place(room, (0.99, 1.76, 0.08))


def build_furniture():
    furniture = group("Modern furniture")
    bed = Part("Furniture_BedFrame_Modern", "Kayu Muda", "Arang")
    bed.box((0, 0, 0), (1.3, 1.9, 0.12), 1).box((0, 0, 0.12), (1.6, 2.16, 0.23), 0, 0.02).place(furniture, BED)
    head = Part("Furniture_Headboard_Modern", "Hijau Botol")
    for i in range(4):
        head.box((-0.6 + i * 0.4, 0, 0), (0.395, 0.1, 0.66), 0, 0.03, segments=2)
    head.place(furniture, (-0.9, 1.755, 0.4))

    table = Part("Furniture_Table_Modern", "Kayu Muda", "Arang")
    table.box((0, 0, 0.2), (0.36, 0.34, 0.24), 0, 0.015).box((0, -0.175, 0.31), (0.34, 0.012, 0.015), 1)
    for x in (-0.14, 0.14):
        for y in (-0.13, 0.13):
            table.box((x, y, 0), (0.025, 0.025, 0.2), 1)
    table.place(furniture, (0.14, 1.6, FLOOR))
    lamp = Part("Prop_Lamp_Modern", "Lampu", "Emas")
    lamp.tube((0, 0, 0), 0.075, 0.03, 1).tube((0, 0, 0.03), 0.014, 0.12, 1, None, 8).ball((0, 0, 0.13), 0.12, 0)
    lamp.place(furniture, (0.14, 1.6, FLOOR + 0.44), True)

    rug = Part("Prop_Rug_Modern", "Seprai", "Hijau Botol")
    rug.tube((0, 0, 0), 0.72, 0.012, 1, None, 28).tube((0, 0, 0.004), 0.64, 0.014, 0, None, 28).place(furniture, (0.62, 0, FLOOR))
    chair = Part("Furniture_Chair_Modern", "Kursi Biru", "Kayu Muda")
    for x, y in ((-0.2, -0.18), (0.2, -0.18), (-0.2, 0.18), (0.2, 0.18)):
        chair.tube((x, y, 0), 0.018, 0.36, 1, 0.024, 6, (y / 0.18 * 10, -x / 0.2 * 10, 0))
    chair.box((0, 0, 0.35), (0.56, 0.52, 0.12), 0, 0.045, segments=2).box((0, 0.24, 0.42), (0.56, 0.12, 0.42), 0, 0.045, (-10, 0, 0), 2)
    for x in (-0.27, 0.27):
        chair.box((x, 0.02, 0.42), (0.09, 0.46, 0.18), 0, 0.035, segments=2)
    chair.place(furniture, (1.33, 0, FLOOR), True).rotation_euler.z = math.radians(-70)

    fan = Part("Prop_Fan_Modern", "Seprai", "Arang")
    fan.tube((0, 0, 0), 0.16, 0.04, 1, None, 16).box((0, 0, 0.04), (0.2, 0.2, 0.92), 0, 0.05, segments=2).box((0, -0.1, 0.14), (0.09, 0.012, 0.72), 1)
    fan.place(furniture, (1.55, 1.42, FLOOR), True)
    plant = Part("Prop_Plant_Modern", "Hijau Botol", "Seprai")
    plant.tube((0, 0, 0), 0.13, 0.28, 1, 0.17, 12)
    for i in range(9):
        turn, lean, reach = i * 137, 22 + i % 3 * 18, 0.1 + i % 3 * 0.09
        plant.cushion((math.sin(math.radians(turn)) * reach, -math.cos(math.radians(turn)) * reach, 0.42 + (2 - i % 3) * 0.11),
                      (0.15, 0.03, 0.36), 0, (lean, 0, turn), 6, 4)
    plant.place(furniture, (1.55, -1.5, FLOOR))


def take_from_kamar_01():
    """Keeps the new mattress with its pillows and blanket, the terrace and the sandals, and removes the rest of Kamar 1."""
    build_room()
    build_bed()
    build_mattresses()
    for item in list(bpy.data.objects):
        if item.name not in KEEP and not item.name.startswith("Terrace"):
            bpy.data.objects.remove(item)
    for collection in list(bpy.data.collections):
        if not collection.objects:
            bpy.data.collections.remove(collection)


def main_modern():
    given = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [HERE]
    folder, previews = Path(given[0]).resolve(), Path(given[-1]).resolve()
    for item in list(bpy.data.objects):
        bpy.data.objects.remove(item)
    for collection in list(bpy.data.collections):
        bpy.data.collections.remove(collection)
    take_from_kamar_01()
    build_shell()
    build_furniture()
    build_view()
    for name, strength in GLOW.items():
        shader = next(node for node in bpy.data.materials[name].node_tree.nodes if node.type == "BSDF_PRINCIPLED")
        shader.inputs["Emission Color"].default_value = shader.inputs["Base Color"].default_value
        shader.inputs["Emission Strength"].default_value = strength
    report()
    bpy.data.orphans_purge(do_recursive=True)
    bpy.context.preferences.filepaths.save_version = 0  # No .blend1 copy beside the file.
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / "Kamar_Modern.blend"))
    bpy.context.scene.render.filepath = str(previews / "modern-room.png")
    bpy.ops.render.render(write_still=True)


main_modern()
