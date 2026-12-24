"""Builds the modern room of Hotel Juragan (T-30) in Blender 5.3, with every piece as a separate object.

Run it from a terminal:
    blender --background --factory-startup --python kamar_modern_01.py -- BLEND_FOLDER PICTURE_FOLDER
It writes Kamar_Modern_01.blend and one picture, by default next to this file. It clears the open scene, so start from an empty file.

Metres. X goes east, Y goes north, Z goes up. The origin is the middle of the floor and the door faces south.
The room has the size of Kamar 1, and its bed stands in the same place. Each pivot is at the base centre, and furniture faces south.
The tools, camera and light are the same as in kamar_01.py on pull request 6.
"""
import math
import random
import sys
from pathlib import Path

import bpy  # Before bmesh, which only exists once Blender is loaded.
import bmesh
from mathutils import Matrix, Vector

COLOURS = {
    "Putih Hangat": "F4F0E6",
    "Kayu Muda": "D0A878",
    "Kayu Muda 2": "C59A68",
    "Arang": "3A3D40",
    "Hijau Botol": "3F7D5E",
    "Seprai": "F7F4EC",
    "Kursi Biru": "2F7FB8",
    "Langit": "A9D6EA",
    "Emas": "C9A24B",
    "Lampu": "FFE3A8",
    "Semen": "BDB7AB",  # Only for the terrace in the picture
    "Tanah": "A9B183",  # Only for the ground in the picture
}
GLOW = {"Lampu": 2.5}  # A bright colour, not a real light. In Unity it needs an emission colour.
FLOOR = 0.05
BED = Vector((-0.9, 0.7, FLOOR))
BEDDING = Vector((-0.9, 0.7, 0.4))


def linear(value):
    return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4


def material(name):
    found = bpy.data.materials.get(name)
    if found:
        return found
    made = bpy.data.materials.new(name)
    made.use_nodes = True
    code = COLOURS[name]
    rgb = [linear(int(code[i:i + 2], 16) / 255) for i in (0, 2, 4)]
    shader = next(node for node in made.node_tree.nodes if node.type == "BSDF_PRINCIPLED")
    shader.inputs["Base Color"].default_value = (*rgb, 1)
    shader.inputs["Roughness"].default_value = 0.85
    if name in GLOW:
        shader.inputs["Emission Color"].default_value = (*rgb, 1)
        shader.inputs["Emission Strength"].default_value = GLOW[name]
    made.diffuse_color = (*rgb, 1)
    return made


class Part:
    """Collects simple shapes into one object. Coordinates are relative to its pivot, at the middle of its base."""

    def __init__(self, name, *materials):
        self.name = name
        self.materials = materials
        self.mesh = bmesh.new()

    def _finish(self, new, slot, matrix):
        bmesh.ops.transform(self.mesh, matrix=matrix, verts=list({v for f in new for v in f.verts}))
        for face in new:
            face.material_index = slot
        return self

    def box(self, at, size, slot=0, bevel=0.0, turn=(0, 0, 0), segments=1):
        """A box standing on "at"."""
        part = bmesh.new()
        bmesh.ops.create_cube(part, size=1)
        bmesh.ops.scale(part, vec=size, verts=part.verts)
        if bevel:
            bmesh.ops.bevel(part, geom=part.edges[:], offset=bevel, segments=segments, profile=0.5, affect="EDGES")
        return self._merge(part, at, size[2] / 2, turn, slot)

    def tube(self, at, radius, height, slot=0, top=None, sides=12, turn=(0, 0, 0)):
        part = bmesh.new()
        bmesh.ops.create_cone(part, cap_ends=True, segments=sides, radius1=radius, radius2=radius if top is None else top, depth=height)
        return self._merge(part, at, height / 2, turn, slot)

    def cushion(self, at, size, slot=0, turn=(0, 0, 0), columns=14, rows=6):
        """A pillow: a rounded box that gets thinner towards its corners."""
        part = bmesh.new()
        bmesh.ops.create_uvsphere(part, u_segments=columns, v_segments=rows, radius=1)
        for vert in part.verts:
            x, y, z = vert.co
            flat = max(math.hypot(x, y), 1e-6)
            square = flat / max(abs(x), abs(y), 1e-6)
            squeeze = 1 + (square - 1) * 0.75
            vert.co = Vector((x * squeeze * size[0] / 2, y * squeeze * size[1] / 2, z * size[2] / 2))
        return self._merge(part, at, size[2] / 2, turn, slot)

    def ball(self, at, radius, slot=0, roughness=0.0, seed=1):
        part = bmesh.new()
        bmesh.ops.create_icosphere(part, subdivisions=2 if radius > 0.2 else 1, radius=radius)
        chance = random.Random(seed)
        for vert in part.verts:
            vert.co *= 1 + chance.uniform(-roughness, roughness)
        return self._merge(part, at, radius * 0.9, (0, 0, 0), slot)

    def _merge(self, part, at, lift, turn, slot):
        for face in part.faces:
            face.material_index = slot
        rotation = Matrix.Rotation(math.radians(turn[2]), 4, "Z") @ Matrix.Rotation(math.radians(turn[1]), 4, "Y") @ Matrix.Rotation(math.radians(turn[0]), 4, "X")
        return self._join(part, Matrix.Translation(Vector(at) + Vector((0, 0, lift))) @ rotation)

    def _join(self, part, matrix):
        bmesh.ops.transform(part, matrix=matrix, verts=part.verts)
        copy = bpy.data.meshes.new("part")
        part.to_mesh(copy)
        part.free()
        self.mesh.from_mesh(copy)
        bpy.data.meshes.remove(copy)
        return self

    def place(self, group, at=(0, 0, 0), smooth=False):
        bmesh.ops.recalc_face_normals(self.mesh, faces=self.mesh.faces[:])
        data = bpy.data.meshes.new(self.name)
        self.mesh.to_mesh(data)
        self.mesh.free()
        for name in self.materials:
            data.materials.append(material(name))
        item = bpy.data.objects.new(self.name, data)
        item.location = at
        group.objects.link(item)
        if smooth:
            data.shade_auto_smooth(angle=math.radians(40)) if hasattr(data, "shade_auto_smooth") else data.shade_smooth()
        return item


def group(name):
    made = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(made)
    return made


def build_shell():
    room = group("Modern room")
    floor = Part("Room_Floor_Modern", "Kayu Muda", "Kayu Muda 2")
    floor.box((0, 0, 0), (3.88, 3.88, 0.03), 1)
    for i in range(13):
        floor.box((-1.8 + i * 0.3, 0, 0.03), (0.285, 3.86, 0.02), i % 2)
    floor.place(room)
    walls = Part("Room_Walls_Modern", "Putih Hangat")
    walls.box((-1.9, 0, 0), (0.1, 3.9, 2.5)).box((1.9, 0, 0), (0.1, 3.9, 2.5)).box((0, 1.9, 0), (3.7, 0.1, 2.5)).place(room)

    panel = Part("Room_WallPanel_Modern", "Arang", "Kayu Muda")
    panel.box((0, 0, 0), (1.76, 0.02, 1.62))
    for i in range(16):
        panel.box((-0.825 + i * 0.11, -0.025, 0), (0.065, 0.035, 1.62), 1)
    panel.place(room, (-0.95, 1.835, FLOOR))
    Part("Room_WallLight_Modern", "Lampu").box((0, 0, 0), (1.76, 0.05, 0.04)).place(room, (-0.95, 1.82, FLOOR + 1.63))

    window = Part("Room_Window_Modern", "Arang", "Langit")
    window.box((0, 0, 0), (1.3, 0.03, 0.96), 1)
    for x in (-0.65, 0, 0.65):
        window.box((x, -0.02, 0), (0.045, 0.05, 0.96))
    window.box((0, -0.018, 0), (1.34, 0.046, 0.045)).box((0, -0.018, 0.92), (1.34, 0.046, 0.045))
    window.place(room, (0.98, 1.85, 0.68))
    # The rod ends at 1.72 metres, because the AC in the game starts at 1.75.
    curtains = Part("Prop_Curtains_Modern", "Seprai", "Emas")
    for i, x in enumerate((-0.71, -0.63, -0.55, 0.55, 0.63, 0.71)):
        curtains.box((x, -0.012 * (i % 2), 0), (0.085, 0.035, 1.61), 0, 0.012)
    curtains.box((0, 0, 1.61), (1.6, 0.03, 0.03), 1).place(room, (0.99, 1.76, 0.08))

    front = group("Front (hidden in the game while the player is near)")
    wall = Part("Room_Front_Modern", "Putih Hangat")
    wall.box((-1.175, 0, 0), (1.35, 0.1, 2.5)).box((1.175, 0, 0), (1.35, 0.1, 2.5)).box((0, 0, 2.1), (1, 0.1, 0.4)).place(front, (0, -1.9, 0))
    front.hide_render = True
    return room


def build_bed(room):
    bed = Part("Furniture_Bed_Modern", "Kayu Muda", "Hijau Botol")
    bed.box((0, 0, 0), (1.3, 1.9, 0.12)).box((0, 0, 0.12), (1.6, 2.16, 0.23), 0, 0.02)
    for i in range(4):
        bed.box((-0.6 + i * 0.4, 1.055, 0.35), (0.395, 0.1, 0.66), 1, 0.03, segments=2)
    bed.place(room, BED)

    bedding = Part("Furniture_Bedding_Modern", "Seprai", "Hijau Botol")
    bedding.box((0, 0, 0), (1.48, 2.08, 0.30), 0, 0.07, segments=3)
    for z in (0.075, 0.215):  # Piping around the edge.
        for x in (-0.74, 0.74):
            bedding.box((x, 0, z), (0.02, 1.92, 0.02), 1)
        for y in (-1.04, 1.04):
            bedding.box((0, y, z), (1.32, 0.02, 0.02), 1)
    bedding.cushion((-0.36, 0.74, 0.285), (0.62, 0.42, 0.2), 0, (12, 0, 0)).cushion((0.36, 0.74, 0.285), (0.62, 0.42, 0.2), 0, (12, 0, 0))
    bedding.box((0, -0.5, 0.12), (1.56, 0.62, 0.205), 1, 0.03, segments=2).box((0, -0.16, 0.27), (1.55, 0.14, 0.07), 0, 0.025, segments=2)
    bedding.place(room, BEDDING, True)


def armchair():
    """0.65 metres wide, so it also fits in the simple room."""
    chair = Part("Furniture_Armchair_01", "Kursi Biru", "Kayu Muda")
    for x, y in ((-0.2, -0.18), (0.2, -0.18), (-0.2, 0.18), (0.2, 0.18)):
        chair.tube((x, y, 0), 0.018, 0.36, 1, 0.024, 6, (y / 0.18 * 10, -x / 0.2 * 10, 0))
    chair.box((0, 0, 0.35), (0.56, 0.52, 0.12), 0, 0.045, segments=2).box((0, 0.24, 0.42), (0.56, 0.12, 0.42), 0, 0.045, (-10, 0, 0), 2)
    chair.box((0, -0.03, 0.44), (0.44, 0.42, 0.08), 0, 0.03, segments=2)
    for x in (-0.28, 0.28):
        chair.box((x, 0.02, 0.4), (0.09, 0.48, 0.2), 0, 0.035, segments=2)
    return chair


def purifier():
    """A low white air purifier with an open dark top, so nobody mistakes it for a fan or the AC."""
    device = Part("Prop_Purifier_01", "Seprai", "Arang")
    device.box((0, 0, 0), (0.36, 0.22, 0.03), 1).box((0, 0, 0.03), (0.44, 0.28, 0.46), 0, 0.06, segments=2)
    for i in range(4):
        device.box((0, -0.141, 0.12 + i * 0.05), (0.28, 0.012, 0.018), 1)
    device.box((0, 0, 0.485), (0.3, 0.15, 0.012), 1)
    for y in (-0.04, 0, 0.04):
        device.box((0, y, 0.495), (0.3, 0.014, 0.012))
    return device


def air_conditioner():
    """A slim wall AC, 1.10 metres wide like the one in David's game. Its pivot is at the bottom centre."""
    device = Part("Prop_AC_Modern", "Seprai", "Arang")
    device.box((0, 0, 0), (1.1, 0.24, 0.32), 0, 0.045, segments=2)
    device.box((0, -0.118, 0.055), (0.96, 0.02, 0.045), 1).box((0, -0.121, 0.115), (1.0, 0.012, 0.01), 1)
    device.box((0, 0, 0.312), (0.92, 0.12, 0.012), 1)
    return device


def centre_pivots():
    """Moves each pivot to the base centre without moving the object itself."""
    for item in bpy.data.objects:
        if item.type != "MESH" or not item.name.startswith(("Furniture_", "Prop_")):
            continue
        corners = [Vector(corner) for corner in item.bound_box]
        shift = Vector([(min(c[i] for c in corners) + max(c[i] for c in corners)) / 2 for i in range(2)] + [min(c.z for c in corners)])
        item.data.transform(Matrix.Translation(-shift))
        item.location += item.rotation_euler.to_matrix() @ shift


def build_furniture(room):
    table = Part("Furniture_Bedside_Modern", "Kayu Muda", "Arang")
    table.box((0, 0, 0.2), (0.36, 0.34, 0.24), 0, 0.015).box((0, -0.175, 0.31), (0.34, 0.012, 0.015), 1)
    for x in (-0.14, 0.14):
        for y in (-0.13, 0.13):
            table.box((x, y, 0), (0.025, 0.025, 0.2), 1)
    table.place(room, (0.14, 1.6, FLOOR))
    lamp = Part("Prop_Lamp_Modern", "Lampu", "Emas")
    lamp.tube((0, 0, 0), 0.075, 0.03, 1).tube((0, 0, 0.03), 0.014, 0.12, 1, None, 8).cushion((0, 0, 0.12), (0.21, 0.21, 0.21), 0, (0, 0, 0), 12, 8)
    lamp.place(room, (0.14, 1.6, FLOOR + 0.44), True)

    rug = Part("Prop_Rug_Modern", "Seprai", "Hijau Botol")
    rug.tube((0, 0, 0), 0.72, 0.012, 1, None, 28).tube((0, 0, 0.004), 0.64, 0.014, 0, None, 28).place(room, (0.62, 0, FLOOR))
    armchair().place(room, (1.3, 0, FLOOR), True).rotation_euler.z = math.radians(-70)
    purifier().place(room, (1.5, 1.25, FLOOR), True)
    air_conditioner().place(room, (0.98, 1.725, 1.76), True)

    plant = Part("Prop_Plant_Modern", "Hijau Botol", "Seprai")
    plant.tube((0, 0, 0), 0.13, 0.28, 1, 0.17, 12)
    for i in range(9):
        turn, lean, reach = i * 137, 22 + i % 3 * 18, 0.1 + i % 3 * 0.09
        plant.cushion((math.sin(math.radians(turn)) * reach, -math.cos(math.radians(turn)) * reach, 0.42 + (2 - i % 3) * 0.11),
                      (0.15, 0.03, 0.36), 0, (lean, 0, turn), 6, 4)
    plant.place(room, (1.5, -1.5, FLOOR))


def build_view():
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1
    # The game's camera: 11 metres away, looking down 38 degrees, with a height of view of 40 degrees.
    focus, down = Vector((0, -0.55, 0.5)), math.radians(38)
    camera = bpy.data.objects.new("Game camera", bpy.data.cameras.new("Game camera"))
    camera.data.sensor_fit = "VERTICAL"
    camera.data.angle = math.radians(40)
    camera.location = focus + 11 * Vector((0, -math.cos(down), math.sin(down)))
    camera.rotation_euler = (math.pi / 2 - down, 0, 0)
    scene.collection.objects.link(camera)
    scene.camera = camera

    sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    sun.data.energy = 2.6
    sun.data.angle = math.radians(4)
    sun.data.color = (1, 0.95, 0.86)
    sun.rotation_euler = (math.radians(38), math.radians(-24), 0)
    scene.collection.objects.link(sun)
    scene.world = scene.world or bpy.data.worlds.new("World")
    scene.world.use_nodes = True
    back = next(node for node in scene.world.node_tree.nodes if node.type == "BACKGROUND")
    back.inputs["Color"].default_value = (0.62, 0.68, 0.75, 1)
    back.inputs["Strength"].default_value = 0.75

    preview = group("Preview only")
    Part("Preview ground", "Tanah").box((0, 0, -0.1), (60, 60, 0.05)).place(preview)
    Part("Preview terrace", "Semen").box((0, -2.74, -0.04), (3.9, 1.62, 0.06)).place(preview)
    scene.view_settings.view_transform = "Standard"
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 48
    scene.cycles.use_denoising = True
    scene.render.resolution_x, scene.render.resolution_y = 1920, 1080


def report():
    for item in sorted((o for o in bpy.data.objects if o.type == "MESH" and not o.name.startswith("Preview")), key=lambda o: o.name):
        item.data.calc_loop_triangles()
        size = " x ".join(f"{value:.2f}" for value in item.dimensions)
        print(f"ASSET {item.name:26} {len(item.data.loop_triangles):5} triangles  {len(item.data.materials)} materials  {size} m  scale {tuple(item.scale)}")


def main():
    given = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [Path(__file__).resolve().parent]
    folder, pictures = Path(given[0]).resolve(), Path(given[-1]).resolve()
    for item in list(bpy.data.objects):
        bpy.data.objects.remove(item)
    for collection in list(bpy.data.collections):
        bpy.data.collections.remove(collection)
    room = build_shell()
    build_bed(room)
    build_furniture(room)
    centre_pivots()
    build_view()
    report()
    bpy.data.orphans_purge(do_recursive=True)
    bpy.context.preferences.filepaths.save_version = 0  # No .blend1 copy beside the file.
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / "Kamar_Modern_01.blend"))
    bpy.context.scene.render.filepath = str(pictures / "modern-room.png")
    bpy.ops.render.render(write_still=True)


if __name__ == "__main__":
    main()
