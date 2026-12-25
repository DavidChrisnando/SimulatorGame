"""Makes the small round portraits for the phone and the speech bubbles from the finished FBX files of Jiliani's characters.

    blender --background --factory-startup --python portraits.py -- FOLDER_WITH_THE_CHARACTERS PATH/Portraits.png

All of them go into one picture of 4 x 4 squares, in the order of Portrait in Portraits.cs, from the top left to the bottom right.
"""
import sys
from pathlib import Path

import bpy
import numpy as np
from mathutils import Vector

CELLS, SIDE = 4, 128
SMOOTH = 2  # Each portrait is drawn larger and then made smaller.
YELLOW, INK = (0xF0, 0xC6, 0x4A), (0x2B, 0x2F, 0x36)
RIM = 4  # Pixels of the dark ring
HEAD = 0.86  # Metres that fit in the picture, from the shoulders to above the hair
# The FBX file and the picture with its colours.
PEOPLE = [
    ("Owner_01", "Owner_Palette"), ("Owner_02", "Owner_Palette"), ("Sari_01", "Sari_01_Palette"), ("BuSri_01", "BuSri_01_Palette"),
    ("PakRT_01", "PakRT_01_Palette"), ("PakJoko_01", "PakJoko_01_Palette"), ("Dimas_01", "Dimas_01_Palette"), ("Dimas_02", "Dimas_02_Palette"),
    *[(f"Guest_0{body}", f"Guest_0{body}_Look_{look}") for body in (1, 2) for look in (1, 2, 3, 4)],
]


def draw(folder, model, picture, path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(folder / f"Character_{model}.fbx"))
    (item,) = [item for item in bpy.data.objects if item.type == "MESH"]
    material = bpy.data.materials.new("Clothes")
    material.use_nodes = True
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = next(node for node in nodes if node.type == "BSDF_PRINCIPLED")
    shader.inputs["Roughness"].default_value = 0.8
    colours = nodes.new("ShaderNodeTexImage")
    colours.image = bpy.data.images.load(str(folder / f"Character_{picture}.png"))
    colours.interpolation = "Closest"
    links.new(colours.outputs["Color"], shader.inputs["Base Color"])
    item.data.materials.clear()
    item.data.materials.append(material)

    scene = bpy.context.scene
    top = max((item.matrix_world @ v.co).z for v in item.data.vertices)
    camera = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
    camera.data.type, camera.data.ortho_scale = "ORTHO", HEAD
    camera.location = (0.5, -3, top - HEAD * 0.5 + 0.19)
    camera.rotation_euler = (Vector((0, 0, top - HEAD * 0.5 + 0.06)) - camera.location).to_track_quat("-Z", "Y").to_euler()
    scene.collection.objects.link(camera)
    scene.camera = camera
    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy, sun.data.angle = 2.6, 0.5
    sun.rotation_euler = (0.9, 0.15, -0.6)
    scene.collection.objects.link(sun)
    scene.world = bpy.data.worlds.new("World")
    scene.world.use_nodes = True
    scene.world.node_tree.nodes["Background"].inputs["Color"].default_value = (0.75, 0.75, 0.8, 1)
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 32
    scene.view_settings.view_transform = "Standard"
    scene.render.film_transparent = True
    scene.render.resolution_x = scene.render.resolution_y = SIDE * SMOOTH
    scene.render.image_settings.file_format, scene.render.image_settings.color_mode = "PNG", "RGBA"
    scene.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)
    side = SIDE * SMOOTH
    return np.array(bpy.data.images.load(str(path)).pixels[:]).reshape(side, side, 4)


def in_circle(person):
    side = SIDE * SMOOTH
    y, x = np.mgrid[0:side, 0:side] + 0.5 - side / 2
    away = np.hypot(x, y)
    colour = np.array(YELLOW) / 255 * (1 - person[..., 3:]) + person[..., :3] * person[..., 3:]
    colour[away > side / 2 - RIM * SMOOTH] = np.array(INK) / 255
    whole = np.dstack([colour, away <= side / 2 - SMOOTH])
    return whole.reshape(SIDE, SMOOTH, SIDE, SMOOTH, 4).mean(axis=(1, 3))


def main():
    folder, target = (Path(given).resolve() for given in sys.argv[sys.argv.index("--") + 1:])
    all_of_them = np.zeros((CELLS * SIDE, CELLS * SIDE, 4))
    all_of_them[..., :3] = np.array(INK) / 255
    for place, person in enumerate(PEOPLE):
        if person is None:
            continue
        x, y = place % CELLS * SIDE, (CELLS - 1 - place // CELLS) * SIDE  # Blender counts from the bottom.
        all_of_them[y:y + SIDE, x:x + SIDE] = in_circle(draw(folder, *person, target.with_suffix(".part.png")))
    target.with_suffix(".part.png").unlink()
    picture = bpy.data.images.new("Portraits", CELLS * SIDE, CELLS * SIDE, alpha=True)
    picture.pixels = all_of_them.ravel().tolist()
    picture.filepath_raw, picture.file_format = str(target), "PNG"
    picture.save()


main()
