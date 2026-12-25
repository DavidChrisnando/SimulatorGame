"""Makes the FBX files of Kamar 1 for Unity from Jiliani's Kamar_01.blend. It only reads the .blend and never saves it.

    blender --background --factory-startup --python export_kamar_01.py -- PATH/Kamar_01.blend OUTPUT_FOLDER

Objects that always appear together become one file, and all colours go into one small picture, Room_Palette.png, because
a phone draws every colour of an object separately. The shapes, sizes and colours stay as they are.
Walls and roof tiles keep their own material, so the paint that the player buys and a new roof colour still work.
The files are turned so that in Unity X stays east and the door side faces Z minus, with rotation 0 and scale 1. That
is why "Apply Transform" is on here, unlike the settings for people in docs/ART_STYLE.md.
"""
import math
import sys
from pathlib import Path

import bpy
import bmesh
from mathutils import Matrix, Vector

BED = Vector((-0.9, 0.7, 0.05))
ON_BED = Vector((-0.9, 0.7, 0.4))
FAN = Vector((1.2, 1.3, 0.05))
ROOM = Vector()  # The middle of the floor
OWN = None  # The pivot that the object has in the .blend
# File: its pivot in the room, the objects of the .blend in it, and sometimes the only colour to take from them.
FILES = {
    "Furniture_BedFrame_01": (BED, ["Furniture_BedFrame_01"]),
    "Furniture_Mattress_Old": (ON_BED, ["Furniture_Mattress_Old", "Furniture_Pillow_Old", "Furniture_Blanket_Old"]),
    "Furniture_Mattress_New": (ON_BED, ["Furniture_Mattress_New", "Furniture_Pillow_New", "Furniture_Blanket_New"]),
    "Prop_Fan_01": (FAN, ["Prop_Fan_01"]),
    "Prop_Fan_Blades_01": (OWN, ["Prop_Fan_Blades_01"]),  # Turns around its own pivot, the hub.
    "Prop_Mess_01": (ROOM, ["Prop_Mess_Blanket", "Prop_Mess_Litter"]),
    "Room_Door": (OWN, ["Room_Door"]),
    "Room_Roof": (ROOM, ["Room_Roof"]),
    # The vents are in two files, because only the light part gets the paint that the player buys for the walls.
    "Room_Vents_Dark": (ROOM, ["Room_Vents_Door"], "Gelap"),
    "Room_Vents_Blocks": (ROOM, ["Room_Vents_Door"], "Krem Kapur"),
    # The walls in the game have the same shape, so only their skirting is needed.
    "Room_Skirting": (ROOM, ["Room_Walls"], "Kayu Tua"),
    "Room_Window_01": (OWN, ["Room_Window_01", "Prop_RollerBlind_01"]),
    "Furniture_Chair_Plastic_01": (OWN, ["Furniture_Chair_Plastic_01"]),
    "Prop_Sandals_01": (OWN, ["Prop_Sandals_01"]),
}


OWN_MATERIAL = {"Krem Kapur", "Genteng"}  # For a file that has nothing else.
PALETTE = "Room colours"  # The name that NeighbourhoodGenerator looks for.
CELLS = 4  # In each direction
CELL_PIXELS = 8


class Palette:
    """One picture with a square for each colour. Every face takes its colour from the middle of a square."""

    def __init__(self):
        self.colours = []
        self.material = bpy.data.materials.new(PALETTE)

    def cell_of(self, material):
        """The place of this colour, counted from the bottom left."""
        shader = next(node for node in material.node_tree.nodes if node.type == "BSDF_PRINCIPLED")
        linear = shader.inputs["Base Color"].default_value
        colour = tuple(12.92 * c if c <= 0.0031308 else 1.055 * c ** (1 / 2.4) - 0.055 for c in linear[:3])
        if colour not in self.colours:
            self.colours.append(colour)
        index = self.colours.index(colour)
        assert index < CELLS * CELLS, "The picture has no place left. Make CELLS larger."
        return index

    def paint(self, mesh):
        cells = [self.cell_of(material) for material in mesh.materials]
        layer = mesh.uv_layers.new(name="UVMap")
        for face in mesh.polygons:
            cell = cells[face.material_index]
            for corner in face.loop_indices:
                layer.data[corner].uv = ((cell % CELLS + 0.5) / CELLS, (cell // CELLS + 0.5) / CELLS)
            face.material_index = 0
        mesh.materials.clear()
        mesh.materials.append(self.material)

    def save(self, path):
        side = CELLS * CELL_PIXELS
        image = bpy.data.images.new("Room_Palette", side, side)
        pixels = []
        for y in range(side):
            for x in range(side):
                cell = y // CELL_PIXELS * CELLS + x // CELL_PIXELS
                pixels += (*(self.colours[cell] if cell < len(self.colours) else (1, 1, 1)), 1)
        image.pixels = pixels
        image.filepath_raw = str(path)
        image.file_format = "PNG"
        image.save()


def keep_only(mesh, colour):
    """Takes away everything with another material."""
    index = [m.name for m in mesh.materials].index(colour)
    edit = bmesh.new()
    edit.from_mesh(mesh)
    bmesh.ops.delete(edit, geom=[face for face in edit.faces if face.material_index != index], context="FACES")
    for face in edit.faces:
        face.material_index = 0
    edit.to_mesh(mesh)
    edit.free()
    kept = mesh.materials[index]
    mesh.materials.clear()
    mesh.materials.append(kept)


def main():
    source, folder = sys.argv[sys.argv.index("--") + 1:]
    bpy.ops.wm.open_mainfile(filepath=str(Path(source).resolve()))
    scene = bpy.data.scenes.new("Export")
    scene.unit_settings.system, scene.unit_settings.scale_length = "METRIC", 1
    bpy.context.window.scene = scene
    palette = Palette()
    for name, (pivot, parts, *colour) in FILES.items():
        copies = []
        for part in parts:
            original = bpy.data.objects[part]
            copy = original.copy()
            copy.data = original.data.copy()
            if colour:
                keep_only(copy.data, colour[0])
            copy.data.transform(Matrix.Rotation(math.pi, 4, "Z") @ Matrix.Translation(-(original.location if pivot is OWN else pivot)) @ original.matrix_basis)
            copy.matrix_basis = Matrix.Identity(4)
            scene.collection.objects.link(copy)
            copies.append(copy)
        bpy.ops.object.select_all(action="DESELECT")
        for copy in copies:
            copy.select_set(True)
        bpy.context.view_layer.objects.active = copies[0]
        if len(copies) > 1:
            bpy.ops.object.join()
        model = bpy.context.view_layer.objects.active
        for item in bpy.data.objects:
            if item is not model and item.name == name:
                item.name = name + " original"
        model.name = model.data.name = name
        if not {material.name for material in model.data.materials} <= OWN_MATERIAL:
            palette.paint(model.data)
        bpy.ops.export_scene.fbx(
            filepath=str(Path(folder).resolve() / f"{name}.fbx"), use_selection=True, object_types={"MESH"},
            global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
            axis_forward="-Z", axis_up="Y", use_space_transform=True, bake_space_transform=True,
            use_mesh_modifiers=True, mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
        model.data.calc_loop_triangles()
        print("EXPORTED", name, len(model.data.loop_triangles), "triangles", [m.name for m in model.data.materials])
        scene.collection.objects.unlink(model)
    palette.save(Path(folder).resolve() / "Room_Palette.png")


main()
