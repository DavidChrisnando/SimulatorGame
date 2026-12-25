"""Makes the FBX files of the modern room for Unity from Jiliani's Kamar_Modern_01.blend. It only reads the .blend and never saves it.

    blender --background --factory-startup --python export_kamar_modern.py -- PATH/Kamar_Modern_01.blend PATH/Room_Palette.png OUTPUT_FOLDER

Objects that always appear together become one file. All colours are in the shared picture Room_Palette.png. Its last
square holds the four colours that only this room has, each in a quarter of it, so the older models stay as they are.
Run this again after export_kamar_01.py and share_colours.py, because they write the picture without these quarters.
The walls, the front and the AC aren't exported, because the room in the game already has them.
"""
import math
import sys
from pathlib import Path

import bpy
import numpy as np
from mathutils import Matrix, Vector

CELLS, CELL_PIXELS = 4, 8  # As in export_kamar_01.py
PALETTE = "Room colours"  # The name that NeighbourhoodGenerator looks for.
SHARED = {"Arang": "3A3D40", "Hijau Botol": "3F7D5E", "Seprai": "F7F4EC", "Kursi Biru": "2F7FB8", "Langit": "A9D6EA"}
QUARTERS = {"Kayu Muda": "D0A878", "Kayu Muda 2": "C59A68", "Emas": "C9A24B", "Lampu": "FFE3A8"}
ROOM, ON_BED = Vector(), Vector((-0.9, 0.7, 0.4))
OWN = None  # The pivot that the object has in the .blend
FILES = {
    "Room_Modern_Floor": (ROOM, ["Room_Floor_Modern", "Prop_Rug_Modern"]),
    "Room_Modern_Wall": (ROOM, ["Room_WallPanel_Modern", "Room_WallLight_Modern", "Room_Window_Modern", "Prop_Curtains_Modern"]),
    "Furniture_Bed_Modern": (ON_BED, ["Furniture_Bed_Modern", "Furniture_Bedding_Modern", "Furniture_Bedside_Modern", "Prop_Lamp_Modern"]),
    "Furniture_Armchair_01": (OWN, ["Furniture_Armchair_01"]),
    "Prop_Plant_Modern": (OWN, ["Prop_Plant_Modern"]),
}


def rgb(code):
    return [int(code[i:i + 2], 16) / 255 for i in (0, 2, 4)]


def middle_of(cell, quarter=None):
    """Where a colour is in the picture, from 0 to 1. Cells and quarters count from the bottom left."""
    x, y = cell % CELLS + 0.5, cell // CELLS + 0.5
    if quarter is not None:
        x, y = x - 0.25 + quarter % 2 * 0.5, y - 0.25 + quarter // 2 * 0.5
    return x / CELLS, y / CELLS


def colours_in(picture):
    """Adds the four quarters to the picture and returns the place of every colour."""
    image = bpy.data.images.load(str(picture))
    side, last, half = CELLS * CELL_PIXELS, CELLS * CELLS - 1, CELL_PIXELS // 2
    pixels = np.array(image.pixels[:]).reshape(side, side, 4)
    places = {}
    for name, code in SHARED.items():
        found = [cell for cell in range(last) if np.allclose(pixels[int(middle_of(cell)[1] * side), int(middle_of(cell)[0] * side), :3], rgb(code), atol=0.003)]
        assert found, f"{name} is not in the picture. Run share_colours.py first."
        places[name] = middle_of(found[0])
    corner = side - CELL_PIXELS
    old = pixels[corner:, corner:, :3].copy()
    for quarter, (name, code) in enumerate(QUARTERS.items()):
        y, x = corner + quarter // 2 * half, corner + quarter % 2 * half
        is_free = np.allclose(old[quarter // 2 * half, quarter % 2 * half], 1) or np.allclose(old[quarter // 2 * half, quarter % 2 * half], rgb(code), atol=0.003)
        assert is_free, "The last square is used by another colour."
        pixels[y:y + half, x:x + half, :3] = rgb(code)
        places[name] = middle_of(last, quarter)
    made = bpy.data.images.new("Room_Palette", side, side)
    made.pixels = pixels.ravel().tolist()
    made.filepath_raw, made.file_format = str(picture), "PNG"
    made.save()
    return places


def flatten(mesh):
    """The room in the game has a floor up to 0.05. The planks lie just above it, and also the dark gaps between them."""
    for vert in mesh.vertices:
        z = vert.co.z
        vert.co.z = 0.04 if z < 0.01 else 0.052 + (z - 0.03) * 0.2


def main():
    source, picture, folder = (Path(given).resolve() for given in sys.argv[sys.argv.index("--") + 1:])
    bpy.ops.wm.open_mainfile(filepath=str(source))
    places = colours_in(picture)
    shared = bpy.data.materials.new(PALETTE)
    for file, (pivot, names) in FILES.items():
        parts = [bpy.data.objects[name] for name in names]
        pivot = parts[0].location.copy() if pivot is OWN else pivot
        for part in parts:
            mesh = part.data
            mesh.transform(part.matrix_world)
            if part.name == "Room_Floor_Modern":
                flatten(mesh)
            elif part.name == "Prop_Rug_Modern":
                mesh.transform(Matrix.Translation((0, 0, 0.006)))
            # Turned like Kamar 1, so in Unity X stays east and the door side faces Z minus.
            mesh.transform(Matrix.Rotation(math.pi, 4, "Z") @ Matrix.Translation(-pivot))
            part.matrix_world = Matrix.Identity(4)
            colours = [material.name for material in mesh.materials]
            while mesh.uv_layers:
                mesh.uv_layers.remove(mesh.uv_layers[0])
            layer = mesh.uv_layers.new(name="UVMap")
            for face in mesh.polygons:
                for corner in face.loop_indices:
                    layer.data[corner].uv = places[colours[face.material_index]]
                face.material_index = 0
            mesh.materials.clear()
            mesh.materials.append(shared)
        bpy.ops.object.select_all(action="DESELECT")
        for part in parts:
            part.select_set(True)
        bpy.context.view_layer.objects.active = parts[0]
        if len(parts) > 1:
            bpy.ops.object.join()
        item = parts[0]
        # The old name of an object may be the name of another file.
        item.name = item.data.name = file
        bpy.ops.export_scene.fbx(
            filepath=str(folder / f"{file}.fbx"), use_selection=True, object_types={"MESH"},
            global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
            axis_forward="-Z", axis_up="Y", use_space_transform=True, bake_space_transform=True,
            use_mesh_modifiers=True, mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
        item.data.calc_loop_triangles()
        # In Unity, X is the other way round here and Z is minus Y.
        low = [min(v) for v in zip(*[(-p.co.x, p.co.z, -p.co.y) for p in item.data.vertices])]
        high = [max(v) for v in zip(*[(-p.co.x, p.co.z, -p.co.y) for p in item.data.vertices])]
        print("EXPORTED", file, len(item.data.loop_triangles), [round(v, 3) for v in low], [round(v, 3) for v in high])


main()
