"""Gives finished FBX files of furniture and props the shared picture Room_Palette.png in place of a material for each colour.

    blender --background --factory-startup --python share_colours.py -- PATH/Room_Palette.png FBX [FBX ...]

A phone draws every material of an object separately, so a tray of food with six colours costs six times as much. The
shapes, sizes and colours stay as they are. New colours go into the empty squares of the picture. Run export_kamar_01.py
first if Kamar 1 changes, because it writes the picture again with only its own colours.
"""
import sys
from pathlib import Path

import bpy
import numpy as np

CELLS, CELL_PIXELS = 4, 8  # As in export_kamar_01.py
PALETTE = "Room colours"  # The name that NeighbourhoodGenerator looks for.
EMPTY = "FFFFFF"
COLOURS = {
    "Kayu Tua": "8A5E3C", "Gelap": "4A3A2C", "Kasur Lama": "CFC3A6", "Kusam": "7C7360", "Seprai": "F7F4EC",
    "Hijau Botol": "3F7D5E", "Kursi Biru": "2F7FB8", "Kuning Papan": "F0C64A", "Arang": "3A3D40", "Langit": "A9D6EA",
    "Genteng": "B5573A", "Emas Lembut": "B98A3A", "Perunggu Tua": "4B382B", "Kaca Susu": "FFF0CC", "Ubin Krem": "F1E3C2",
}
OWN_MATERIAL = {("Prop_PorchLantern_01", "Kaca Susu")}  # The glass shines in the evening.


def read(picture):
    image = bpy.data.images.load(str(picture))
    side = CELLS * CELL_PIXELS
    pixels = np.array(image.pixels[:]).reshape(side, side, 4)
    middles = [pixels[c // CELLS * CELL_PIXELS + CELL_PIXELS // 2, c % CELLS * CELL_PIXELS + CELL_PIXELS // 2, :3] for c in range(CELLS * CELLS)]
    return ["".join(f"{round(value * 255):02X}" for value in middle) for middle in middles]


def save(picture, cells):
    side = CELLS * CELL_PIXELS
    image = bpy.data.images.new("Room_Palette", side, side)
    pixels = np.ones((side, side, 4))
    for cell, code in enumerate(cells):
        y, x = cell // CELLS * CELL_PIXELS, cell % CELLS * CELL_PIXELS
        pixels[y:y + CELL_PIXELS, x:x + CELL_PIXELS, :3] = [int(code[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    image.pixels = pixels.ravel().tolist()
    image.filepath_raw = str(picture)
    image.file_format = "PNG"
    image.save()


def cell_of(code, cells):
    if code not in cells:
        assert EMPTY in cells, "The picture has no place left. Make CELLS larger here and in export_kamar_01.py."
        cells[cells.index(EMPTY)] = code
    return cells.index(code)


def paint(name, mesh, cells):
    names = [material.name for material in mesh.materials]
    own = [colour for colour in names if (name, colour) in OWN_MATERIAL]
    while mesh.uv_layers:
        mesh.uv_layers.remove(mesh.uv_layers[0])
    layer = mesh.uv_layers.new(name="UVMap")
    slots = []
    for face in mesh.polygons:
        colour = names[face.material_index]
        slots.append(1 + own.index(colour) if colour in own else 0)
        cell = cell_of(COLOURS[colour], cells)
        for corner in face.loop_indices:
            layer.data[corner].uv = ((cell % CELLS + 0.5) / CELLS, (cell // CELLS + 0.5) / CELLS)
    kept = [bpy.data.materials[colour] for colour in own]
    mesh.materials.clear()
    for material in [bpy.data.materials.new(PALETTE), *kept]:
        mesh.materials.append(material)
    mesh.polygons.foreach_set("material_index", slots)


def main():
    picture, *files = (Path(given).resolve() for given in sys.argv[sys.argv.index("--") + 1:])
    cells = read(picture)
    for file in files:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.fbx(filepath=str(file))
        (item,) = [item for item in bpy.data.objects if item.type == "MESH"]
        if PALETTE in [material.name for material in item.data.materials]:
            print("SKIPPED", file.name)
            continue
        item.data.transform(item.matrix_world)
        item.parent, item.matrix_basis = None, item.matrix_basis.Identity(4)
        paint(file.stem, item.data, cells)
        bpy.ops.object.select_all(action="DESELECT")
        item.select_set(True)
        bpy.context.view_layer.objects.active = item
        bpy.ops.export_scene.fbx(
            filepath=str(file), use_selection=True, object_types={"MESH"},
            global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
            axis_forward="-Z", axis_up="Y", use_space_transform=True, bake_space_transform=True,
            use_mesh_modifiers=True, mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
        print("PAINTED", file.name, [material.name for material in item.data.materials])
    save(picture, cells)
    print("COLOURS", cells)


main()
