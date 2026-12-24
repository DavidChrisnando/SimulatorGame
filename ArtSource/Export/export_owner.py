"""Makes the FBX files of both owners for Unity from Jiliani's .blend files, and copies their shared picture. It never changes them.

    blender --background --factory-startup --python export_owner.py -- FOLDER_WITH_THE_BLENDS OUTPUT_FOLDER

In Unity a person looks along Z plus, with rotation 0 and scale 1. For that "Apply Transform" is on.
It is for models without bones. With bones, use the settings in docs/ART_STYLE.md.
"""
import shutil
import sys
from pathlib import Path

import bpy


def main():
    source, folder = (Path(given).resolve() for given in sys.argv[sys.argv.index("--") + 1:])
    for name in ("Character_Owner_01", "Character_Owner_02"):
        bpy.ops.wm.open_mainfile(filepath=str(source / f"{name}.blend"))
        bpy.ops.object.select_all(action="DESELECT")
        bpy.data.objects[name].select_set(True)
        bpy.context.view_layer.objects.active = bpy.data.objects[name]
        bpy.ops.export_scene.fbx(
            filepath=str(folder / f"{name}.fbx"), use_selection=True, object_types={"MESH"},
            global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
            axis_forward="-Z", axis_up="Y", use_space_transform=True, bake_space_transform=True,
            use_mesh_modifiers=True, mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    shutil.copy(source / "Character_Owner_Palette.png", folder)


main()
