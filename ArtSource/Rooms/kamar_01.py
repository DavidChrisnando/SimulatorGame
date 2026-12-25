"""Builds Kamar 1 for Hotel Juragan in Blender 5.3: one bed frame, two mattresses, a fan, a chair and the mess.

Run it in Blender's Scripting tab, or from a terminal:
    blender --background --factory-startup --python kamar_01.py -- BLEND_FOLDER PREVIEW_FOLDER
It writes Kamar_01.blend and one preview for each state, by default in the same folder. It clears the open scene, so start from an empty file.

Metres. X goes east, Y goes north, Z goes up. The origin is the middle of the floor, and the door faces south.
"""
import math
import random
import sys
from pathlib import Path

import bpy  # Before bmesh, which only exists once Blender is loaded.
import bmesh
from mathutils import Matrix, Vector

COLOURS = {
    "Krem Kapur": "EBDCB5",
    "Semen": "BDB7AB",
    "Kayu Tua": "8A5E3C",
    "Genteng": "B5573A",
    "Kursi Biru": "2F7FB8",
    "Hijau Botol": "3F7D5E",
    "Kuning Papan": "F0C64A",
    "Seprai": "F7F4EC",
    "Kasur Lama": "CFC3A6",
    "Kusam": "7C7360",
    "Gelap": "4A3A2C",
    "Tanah": "A9B183",
    "Langit": "A9D6EA",
    "Arang": "3A3D40",
}
FLOOR = 0.05
BED = Vector((-0.9, 0.7, FLOOR))
MATTRESS = Vector((-0.9, 0.7, 0.4))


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

    def sheet(self, width, length, height_at, thickness, slot=0, columns=10, rows=10, matrix=Matrix()):
        """A cloth. "height_at" gives the height for x and y."""
        part = bmesh.new()
        layers = []
        for lift in (thickness, 0):
            layers.append([[part.verts.new((x, y, height_at(x, y) + lift))
                            for x in (width * (i / columns - 0.5) for i in range(columns + 1))]
                           for y in (length * (j / rows - 0.5) for j in range(rows + 1))])
        top, bottom = layers
        for j in range(rows):
            for i in range(columns):
                part.faces.new((top[j][i], top[j][i + 1], top[j + 1][i + 1], top[j + 1][i]))
                part.faces.new((bottom[j][i], bottom[j + 1][i], bottom[j + 1][i + 1], bottom[j][i + 1]))
        rim = [(0, i) for i in range(columns)] + [(j, columns) for j in range(rows)] + [(rows, i) for i in range(columns, 0, -1)] + [(j, 0) for j in range(rows, 0, -1)]
        for index, (j, i) in enumerate(rim):
            j2, i2 = rim[(index + 1) % len(rim)]
            part.faces.new((bottom[j][i], bottom[j2][i2], top[j2][i2], top[j][i]))
        for face in part.faces:
            face.material_index = slot
        return self._join(part, matrix)

    def ball(self, at, radius, slot=0, roughness=0.0, seed=1):
        part = bmesh.new()
        bmesh.ops.create_icosphere(part, subdivisions=2 if radius > 0.2 else 1, radius=radius)
        chance = random.Random(seed)
        for vert in part.verts:
            vert.co *= 1 + chance.uniform(-roughness, roughness)
        return self._merge(part, at, radius * 0.9, (0, 0, 0), slot)

    def ring(self, at, radius, thickness, slot=0, sides=20, turn=(0, 0, 0)):
        part = bmesh.new()
        loops = []
        for i in range(sides):
            angle = math.tau * i / sides
            outwards = Vector((math.cos(angle), math.sin(angle), 0))
            loops.append([part.verts.new(outwards * (radius + thickness * a) + Vector((0, 0, thickness * b))) for a, b in ((1, 0), (0, 1), (-1, 0), (0, -1))])
        for i in range(sides):
            for k in range(4):
                a, b = loops[i], loops[(i + 1) % sides]
                part.faces.new((a[k], b[k], b[(k + 1) % 4], a[(k + 1) % 4]))
        return self._merge(part, at, 0, turn, slot)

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


def build_room():
    room = group("Room")
    Part("Room_Floor", "Semen").box((0, 0, 0), (3.88, 3.88, FLOOR)).place(room)
    walls = Part("Room_Walls", "Krem Kapur", "Kayu Tua")
    walls.box((-1.9, 0, 0), (0.1, 3.9, 2.5)).box((1.9, 0, 0), (0.1, 3.9, 2.5)).box((0, 1.9, 0), (3.7, 0.1, 2.5))
    # A thin wooden skirting shows where the wall meets the floor from far away.
    walls.box((-1.835, -0.02, FLOOR), (0.03, 3.8, 0.1), 1).box((1.835, -0.02, FLOOR), (0.03, 3.8, 0.1), 1).box((0, 1.835, FLOOR), (3.64, 0.03, 0.1), 1)
    walls.place(room)
    build_window(room)

    front = group("Roof and front (hidden in the game while the player is near)")
    wall = Part("Room_Front", "Krem Kapur")
    wall.box((-1.175, -1.9, 0), (1.35, 0.1, 2.5)).box((1.175, -1.9, 0), (1.35, 0.1, 2.5)).box((0, -1.9, 2.1), (1, 0.1, 0.4)).place(front)
    vents(Part("Room_Vents_Door", "Gelap", "Krem Kapur"), -1.955, 2.18).place(front)
    door = Part("Room_Door", "Kayu Tua", "Kuning Papan")
    door.box((0, 0, 0), (1, 0.06, 2.1)).box((0, -0.035, 0.25), (0.7, 0.02, 0.7)).box((0, -0.035, 1.15), (0.7, 0.02, 0.7)).box((0.38, -0.05, 1), (0.05, 0.06, 0.14), 1)
    door.place(front, (0, -1.9, 0))
    roof = Part("Room_Roof", "Genteng")
    roof.box((0, -0.3, 2.5), (3.96, 4.6, 0.1))
    for i in range(12):
        roof.box((-1.815 + i * 0.33, -0.3, 2.6), (0.14, 4.6, 0.05))
    roof.place(front)

    outside = group("Terrace")
    Part("Terrace_Floor", "Semen").box((0, -2.74, -0.04), (3.9, 1.62, 0.06)).place(outside)
    sandals = Part("Prop_Sandals_01", "Kursi Biru", "Seprai")
    for x, turn in ((-0.09, 6), (0.12, -10)):
        sandals.box((x, 0, 0), (0.12, 0.29, 0.035), 0, 0.012, (0, 0, turn))
        for side in (-1, 1):  # The strap is a V, as on rubber sandals.
            sandals.box((x + side * 0.03, 0.04, 0.03), (0.022, 0.13, 0.02), 1, 0, (0, 0, turn + side * 24))
    sandals.place(outside, (0.85, -2.2, 0.02))
    return front


def build_window(room):
    """A wide window with a slim dark frame and a white roller blind. It ends below 1.75 metres, so an AC still fits above it."""
    at = (0.27, 1.85, 0.72)
    window = Part("Room_Window_01", "Arang", "Langit")
    window.box((0, 0, 0), (1.4, 0.03, 0.98), 1)
    for x in (-0.7, 0.7):
        window.box((x, -0.025, 0), (0.05, 0.06, 0.98))
    window.box((0.12, -0.025, 0.02), (0.045, 0.05, 0.94))  # Off the middle, like a sliding window.
    window.box((0, -0.024, 0), (1.44, 0.056, 0.05)).box((0, -0.024, 0.94), (1.44, 0.056, 0.05))
    window.place(room, at)
    blind = Part("Prop_RollerBlind_01", "Seprai", "Arang")
    blind.box((0, -0.07, 0.72), (1.32, 0.015, 0.24)).box((0, -0.075, 0.7), (1.32, 0.025, 0.025), 1)
    blind.box((0, -0.075, 0.94), (1.44, 0.07, 0.08), 0, 0.015).place(room, at)


def vents(part, y, z):
    """Loster: a row of ventilation blocks with a diamond in each."""
    part.box((0, y, z), (0.96, 0.02, 0.24))
    for i in range(4):
        x = -0.36 + i * 0.24
        part.box((x, y - 0.012 * (1 if y > 0 else 1), z + 0.055), (0.13, 0.02, 0.13), 1, 0, (0, 45, 0))
    for i in range(5):
        part.box((-0.48 + i * 0.24, y - 0.012, z), (0.035, 0.03, 0.24), 1)
    return part


def build_bed():
    """The frame is 1.50 x 2.10 x 0.35 metres, with its top at 0.40. It stays the same for both mattresses."""
    furniture = group("Furniture")
    frame = Part("Furniture_BedFrame_01", "Kayu Tua", "Gelap")
    for x in (-0.69, 0.69):
        frame.box((x, -0.99, 0), (0.12, 0.12, 0.35), 0, 0.015)
        frame.box((x, 0.99, 0), (0.12, 0.12, 0.35), 0, 0.015)
        frame.box((x * 1.03, 0, 0.14), (0.07, 1.9, 0.21), 0, 0.015)
    frame.box((0, -1.0, 0.14), (1.3, 0.08, 0.21), 0, 0.015).box((0, 1.0, 0.14), (1.3, 0.08, 0.21), 0, 0.015)
    frame.box((0, 0, 0.28), (1.36, 1.94, 0.05), 1)
    frame.place(furniture, BED)

    chair = Part("Furniture_Chair_Plastic_01", "Kursi Biru")
    for x, y in ((-0.19, -0.18), (0.19, -0.18), (-0.19, 0.18), (0.19, 0.18)):
        chair.tube((x, y, 0), 0.032, 0.44, 0, 0.026, 6, (y / 0.18 * 5, -x / 0.19 * 5, 0))
    chair.box((0, 0, 0.42), (0.46, 0.44, 0.05), 0, 0.02)
    for x in (-0.2, -0.067, 0.067, 0.2):
        chair.box((x, 0.21, 0.45), (0.075, 0.035, 0.36), 0, 0, (-8, 0, 0))
    chair.box((0, 0.24, 0.78), (0.48, 0.05, 0.11), 0, 0.02, (-8, 0, 0))
    item = chair.place(furniture, (1.38, -0.35, FLOOR))
    item.rotation_euler.z = math.radians(-78)

    fan = group("Fan")
    stand = Part("Prop_Fan_01", "Seprai", "Kursi Biru")
    stand.tube((0, 0, 0), 0.24, 0.06, 1, 0.2, 16).tube((0, 0, 0.05), 0.03, 0.95, 0, None, 8)
    stand.box((0, 0.1, 1.0), (0.16, 0.2, 0.18), 1, 0.03)
    for radius in (0.36, 0.2):
        stand.ring((0, -0.09, 1.1), radius, 0.016, 0, 20 if radius > 0.3 else 12, (90, 0, 0))
    for i in range(6):
        angle = 60 * i
        stand.box((math.sin(math.radians(angle)) * 0.18, -0.09, 1.1 + math.cos(math.radians(angle)) * 0.18 - 0.18), (0.012, 0.012, 0.36), 0, 0, (0, angle, 0))
    stand.place(fan, (1.2, 1.3, FLOOR))
    blades = Part("Prop_Fan_Blades_01", "Kursi Biru")
    for i in range(3):
        angle = 120 * i
        blades.box((math.sin(math.radians(angle)) * 0.17, 0, math.cos(math.radians(angle)) * 0.17 - 0.14), (0.17, 0.02, 0.28), 0, 0.009, (0, angle, 14))
    blades.box((0, 0, -0.05), (0.1, 0.06, 0.1), 0, 0.02).place(fan, (1.2, 1.24, FLOOR + 1.1))


def build_mattresses():
    old = group("Old mattress")
    # Kasur kapuk: thin, a little sunken in the middle, with the well-known stripes.
    sag = lambda x, y: -0.028 * math.exp(-((x / 0.42) ** 2 + ((y + 0.1) / 0.62) ** 2))
    thin = Part("Furniture_Mattress_Old", "Kasur Lama", "Kusam")
    stripes = 7
    width = 1.40 / (stripes * 2 + 1)
    for i in range(stripes * 2 + 1):
        x0 = -0.7 + width * (i + 0.5)
        thin.sheet(width, 2.0, lambda x, y, x0=x0: sag(x + x0, y), 0.115, i % 2, 1, 8, Matrix.Translation((x0, 0, 0)))
    thin.place(old, MATTRESS)
    flat = Part("Furniture_Pillow_Old", "Kasur Lama")
    flat.cushion((0, 0, 0), (0.62, 0.36, 0.1), 0, (0, 0, 5)).place(old, MATTRESS + Vector((0, 0.72, 0.105)), True)
    small = Part("Furniture_Blanket_Old", "Hijau Botol")
    small.box((0, 0, 0), (0.62, 0.34, 0.035), 0, 0.012).box((0.01, 0.01, 0.033), (0.58, 0.31, 0.03), 0, 0.012).place(old, MATTRESS + Vector((0.1, -0.68, 0.108)))

    new = group("New mattress")
    # 1.48 x 2.08 x 0.30 metres: more than twice as high, so its edge is visible from far away.
    thick = Part("Furniture_Mattress_New", "Seprai", "Hijau Botol")
    thick.box((0, 0, 0), (1.48, 2.08, 0.30), 0, 0.07, segments=3)
    for z in (0.075, 0.215):  # Piping around the edge.
        for x in (-0.74, 0.74):
            thick.box((x, 0, z), (0.02, 1.92, 0.02), 1)
        for y in (-1.04, 1.04):
            thick.box((0, y, z), (1.32, 0.02, 0.02), 1)
    thick.place(new, MATTRESS, True)
    pillows = Part("Furniture_Pillow_New", "Seprai")
    pillows.cushion((-0.36, 0, 0), (0.62, 0.42, 0.2), 0, (12, 0, 0)).cushion((0.36, 0, 0), (0.62, 0.42, 0.2), 0, (12, 0, 0))
    pillows.place(new, MATTRESS + Vector((0, 0.74, 0.285)), True)
    throw = Part("Furniture_Blanket_New", "Hijau Botol", "Seprai")
    throw.box((0, 0, 0.12), (1.56, 0.62, 0.205), 0, 0.03, segments=2)
    throw.box((0, 0.34, 0.27), (1.55, 0.14, 0.07), 1, 0.025, segments=2)
    throw.place(new, MATTRESS + Vector((0, -0.5, 0)))


def build_mess():
    """One group on top of everything, so hiding it shows the clean room. The blanket fits both mattresses."""
    mess = group("Mess")
    def crumple(x, y):
        folds = 0.045 * math.sin(8 * x + 3 * y) * math.cos(6 * y - 2 * x) + 0.025 * math.sin(15 * x - 5 * y)
        over_the_edge = max(0, x - 0.42)
        return folds - over_the_edge * 1.6

    blanket = Part("Prop_Mess_Blanket", "Genteng")
    blanket.sheet(1.25, 1.2, crumple, 0.05, 0, 14, 12, Matrix.Rotation(math.radians(20), 4, "Z"))
    blanket.place(mess, (-0.7, 0.3, 0.7), True)
    litter = Part("Prop_Mess_Litter", "Seprai", "Kuning Papan")
    litter.ball((0.15, -1.1, 0), 0.11, 0, 0.25, 2).ball((1.0, -0.95, 0), 0.09, 0, 0.25, 5).ball((0.35, 0.15, 0), 0.08, 0, 0.25, 8)
    litter.box((0.72, 0.3, 0), (0.24, 0.17, 0.05), 1, 0.015, (0, 0, 35)).box((-0.75, -1.15, 0), (0.26, 0.18, 0.05), 1, 0.015, (0, 0, -20))
    litter.tube((0.55, -0.45, 0.07), 0.075, 0.17, 1, 0.055, 10, (0, 90, 25))
    litter.place(mess, (0, 0, FLOOR))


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

    ground = Part("Preview ground", "Tanah").box((0, 0, -0.1), (60, 60, 0.05))
    ground.place(group("Preview only"))
    scene.view_settings.view_transform = "Standard"
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 48
    scene.cycles.use_denoising = True
    scene.render.resolution_x, scene.render.resolution_y = 1920, 1080


STATES = {
    "01-starter": {"New mattress", "Mess"},
    "02-dirty": {"New mattress"},
    "03-upgraded": {"Old mattress", "Mess"},
}


def show(state):
    hidden = STATES[state]
    for collection in bpy.context.scene.collection.children:
        collection.hide_render = collection.hide_viewport = collection.name in hidden or collection.name.startswith("Roof")


def report():
    for item in sorted((o for o in bpy.data.objects if o.type == "MESH" and not o.name.startswith("Preview")), key=lambda o: o.name):
        item.data.calc_loop_triangles()
        size = " x ".join(f"{value:.2f}" for value in item.dimensions)
        print(f"ASSET {item.name:28} {len(item.data.loop_triangles):5} triangles  {len(item.data.materials)} materials  {size} m")


def main():
    given = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [bpy.path.abspath("//") or "."]
    folder, previews = Path(given[0]).resolve(), Path(given[-1]).resolve()
    for item in list(bpy.data.objects):
        bpy.data.objects.remove(item)
    for collection in list(bpy.data.collections):
        bpy.data.collections.remove(collection)
    build_room()
    build_bed()
    build_mattresses()
    build_mess()
    build_view()
    report()
    show("01-starter")
    bpy.context.preferences.filepaths.save_version = 0  # No .blend1 copy beside the file.
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / "Kamar_01.blend"))
    for state in STATES:
        show(state)
        bpy.context.scene.render.filepath = str(previews / f"{state}.png")
        bpy.ops.render.render(write_still=True)


main()
