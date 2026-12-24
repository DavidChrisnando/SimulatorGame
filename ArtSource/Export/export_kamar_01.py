"""Makes the FBX files of Kamar 1 for Unity from Jiliani's Kamar_01.blend. It only reads the .blend and never saves it.

    blender --background --factory-startup --python export_kamar_01.py -- PATH/Kamar_01.blend OUTPUT_FOLDER

Objects that always appear together become one file, because a phone draws one object with two materials faster than
three objects. The shapes, sizes and materials stay as they are.
The files are turned so that in Unity X stays east and the door side faces Z minus, with rotation 0 and scale 1. That
is why "Apply Transform" is on here, unlike the settings for people in docs/ART_STYLE.md.
"""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Matrix, Vector

BED = Vector((-0.9, 0.7, 0.05))
ON_BED = Vector((-0.9, 0.7, 0.4))
FAN = Vector((1.2, 1.3, 0.05))
# File: its pivot in the room, and the objects of the .blend in it.
FILES = {
    "Furniture_BedFrame_01": (BED, ["Furniture_BedFrame_01"]),
    "Furniture_Mattress_Old": (ON_BED, ["Furniture_Mattress_Old", "Furniture_Pillow_Old", "Furniture_Blanket_Old"]),
    "Furniture_Mattress_New": (ON_BED, ["Furniture_Mattress_New", "Furniture_Pillow_New", "Furniture_Blanket_New"]),
    "Prop_Fan_01": (FAN, ["Prop_Fan_01"]),
    "Prop_Fan_Blades_01": (None, ["Prop_Fan_Blades_01"]),  # Turns around its own pivot, the hub.
    "Prop_Mess_01": (Vector(), ["Prop_Mess_Blanket", "Prop_Mess_Litter"]),
}


def main():
    source, folder = sys.argv[sys.argv.index("--") + 1:]
    bpy.ops.wm.open_mainfile(filepath=str(Path(source).resolve()))
    scene = bpy.data.scenes.new("Export")
    scene.unit_settings.system, scene.unit_settings.scale_length = "METRIC", 1
    bpy.context.window.scene = scene
    for name, (pivot, parts) in FILES.items():
        copies = []
        for part in parts:
            original = bpy.data.objects[part]
            copy = original.copy()
            copy.data = original.data.copy()
            copy.data.transform(Matrix.Rotation(math.pi, 4, "Z") @ Matrix.Translation(-(pivot or original.location)) @ original.matrix_basis)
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
        bpy.ops.export_scene.fbx(
            filepath=str(Path(folder).resolve() / f"{name}.fbx"), use_selection=True, object_types={"MESH"},
            global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
            axis_forward="-Z", axis_up="Y", use_space_transform=True, bake_space_transform=True,
            use_mesh_modifiers=True, mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
        model.data.calc_loop_triangles()
        print("EXPORTED", name, len(model.data.loop_triangles), "triangles", [m.name for m in model.data.materials])
        scene.collection.objects.unlink(model)


main()
