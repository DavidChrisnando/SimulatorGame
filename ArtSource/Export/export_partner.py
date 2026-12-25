"""Makes the FBX files of Jiliani's characters and spring bed for Unity from the .blend files, and copies the pictures.

    blender --background --factory-startup --python export_partner.py -- OUTPUT_FOLDER BLEND [BLEND ...]

Uses the same settings as export_owner.py. It never changes the .blend files.
"""
import math
import shutil
import sys
from pathlib import Path

import bpy
from mathutils import Matrix


def main():
    folder, *blends = (Path(given).resolve() for given in sys.argv[sys.argv.index("--") + 1:])
    for blend in blends:
        name = blend.stem
        bpy.ops.wm.open_mainfile(filepath=str(blend))
        bpy.ops.object.select_all(action="DESELECT")
        item = bpy.data.objects[name]
        if name.startswith(("Furniture_", "Prop_", "Room_")):
            # A person looks along Z plus in Unity, but the headboard of a bed has to point there, and the front of a room away from it.
            item.data.transform(Matrix.Rotation(math.pi, 4, "Z"))
        item.select_set(True)
        bpy.context.view_layer.objects.active = item
        bpy.ops.export_scene.fbx(
            filepath=str(folder / f"{name}.fbx"), use_selection=True, object_types={"MESH"},
            global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
            axis_forward="-Z", axis_up="Y", use_space_transform=True, bake_space_transform=True,
            use_mesh_modifiers=True, mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
        low, high = ([round(edge(v.co[i] for v in item.data.vertices), 3) for i in range(3)] for edge in (min, max))
        print("EXPORTED", name, low, high, [m.name for m in item.data.materials])
        palette = blend.with_name(f"{name}_Palette.png")
        if palette.exists():
            shutil.copy(palette, folder)


main()
