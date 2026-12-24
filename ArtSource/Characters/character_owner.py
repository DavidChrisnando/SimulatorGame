"""Builds the hotel owner for Hotel Juragan in Blender 5.3: a girl (Character_Owner_01) and a boy (Character_Owner_02).

Run it in Blender's Scripting tab, or from a terminal:
    blender --background --factory-startup --python character_owner.py -- OUTPUT_FOLDER
For each of them it writes the .blend and the .fbx, and one picture for both, by default next to this file.
It clears the open scene, so start from an empty file.

Metres. The feet are at the origin and the face looks along -Y (Numpad 1). One mesh and one material:
every face takes its colour from one picture, which both share and which also holds the batik pattern. No bones yet, but the knees and
elbows have an extra ring so they can bend later. Feet, knees, elbows and hands are in the same places on both,
so they can share animations.
"""
import math
import sys
from pathlib import Path

import bpy  # Before bmesh, which only exists once Blender is loaded.
import bmesh
import numpy as np
from mathutils import Matrix, Vector

GIRL, BOY = "Character_Owner_01", "Character_Owner_02"
SCALE = 1.65 / 1.6078  # Makes both about 1.65 m tall.
COLOURS = {
    "Skin": "DBA67C",
    "Hair": "2B2626",
    "Blazer": "74304A",
    "Blazer Dark": "5E253B",
    "Shirt": "F7F5F0",  # Putih Hotel
    "Trousers": "17324D",  # Biru Malam
    "Shoes": "4B3022",
    "Coral": "F2705B",  # Koral Juragan
    "Gold": "F0C64A",  # Kuning Papan
    "Eye": "241E1C",
    "Lips": "9A4A3C",
    "Cheeks": "D98268",
    "Heels": "3E1626",
}
BATIK, SLEEVE = -1, -2  # Faces that show the batik pattern instead of one colour
TEXTURE, CELL = 512, 32  # The bottom row of the picture has one square of 32 pixels for each colour.
PATTERN = (64, 288)  # The rows of the picture with the batik pattern
HEAD = Vector((0, 0, 1.27))
SIZE = Vector((0.515, 0.46, 0.52))


class Model:
    def __init__(self):
        self.mesh = bmesh.new()
        self.colour = self.mesh.faces.layers.int.new("colour")

    def _add(self, points, faces, colour):
        verts = [self.mesh.verts.new(p) for p in points]
        for face in faces:
            made = self.mesh.faces.new([verts[i] for i in face])
            made[self.colour] = colour if isinstance(colour, int) else list(COLOURS).index(colour)
            made.smooth = True

    def rings(self, rings, colour):
        """Joins rings of points into one closed shape."""
        n = len(rings[0])
        faces = [tuple(range(n))[::-1], tuple(range((len(rings) - 1) * n, len(rings) * n))]
        for r in range(len(rings) - 1):
            faces += [(r * n + i, r * n + (i + 1) % n, (r + 1) * n + (i + 1) % n, (r + 1) * n + i) for i in range(n)]
        self._add([p for ring in rings for p in ring], faces, colour)

    def egg(self, at, size, colour, sides=10, rows=6):
        rings = []
        for r in range(1, rows):
            angle = math.pi * r / rows
            rings.append([Vector(at) + Vector((math.cos(math.tau * i / sides) * math.sin(angle) * size[0] / 2,
                                               math.sin(math.tau * i / sides) * math.sin(angle) * size[1] / 2,
                                               -math.cos(angle) * size[2] / 2)) for i in range(sides)])
        n, points = sides, [p for ring in rings for p in ring]
        points += [Vector(at) - Vector((0, 0, size[2] / 2)), Vector(at) + Vector((0, 0, size[2] / 2))]
        faces = [(r * n + i, r * n + (i + 1) % n, (r + 1) * n + (i + 1) % n, (r + 1) * n + i) for r in range(rows - 2) for i in range(n)]
        faces += [(len(points) - 2, (i + 1) % n, i) for i in range(n)]
        faces += [((rows - 2) * n + i, (rows - 2) * n + (i + 1) % n, len(points) - 1) for i in range(n)]
        self._add(points, faces, colour)

    def head(self, jaw):
        """The head. "jaw" makes the lower half wider and squarer."""
        start = len(self.mesh.verts)
        self.egg(HEAD, SIZE, "Skin", 20, 12)
        self.mesh.verts.ensure_lookup_table()
        for vert in self.mesh.verts[start:]:
            low = max(0, min(1, (HEAD.z - .02 - vert.co.z) / (SIZE.z * .36)))
            vert.co.x *= 1 + jaw * low
            vert.co.y *= 1 + jaw * .45 * low

    def turned(self, profile, colour, sides=14, deep=0.8, wide=1.0, shift=0.0):
        """A shape turned around the Z axis, from (radius, height) pairs."""
        self.rings([[Vector((math.cos(math.tau * i / sides) * r * wide, math.sin(math.tau * i / sides) * r * deep + shift, z))
                     for i in range(sides)] for r, z in profile], colour)

    def tube(self, points, radii, colour, sides=8, flat=1.0):
        """A tube through the points. "flat" squeezes it from front to back."""
        points, rings = [Vector(p) for p in points], []
        for i, p in enumerate(points):
            along = (points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)]).normalized()
            side = along.cross(Vector((0, 1, 0)) if abs(along.y) < 0.9 else Vector((0, 0, 1))).normalized()
            front = along.cross(side)
            rings.append([p + (side * math.cos(math.tau * k / sides) + front * math.sin(math.tau * k / sides) * flat) * radii[i] for k in range(sides)])
        self.rings(rings, colour)


def smooth(points, steps):
    """A curve through the points, for hair."""
    p = [Vector(q) for q in points]
    p, out = [p[0]] + p + [p[-1]], []
    for a, b, c, d in zip(p, p[1:], p[2:], p[3:]):
        for k in range(steps):
            t = k / steps
            out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return out + [p[-1]]


def face_point(x, z, out=0.0):
    """A point on the front of the head."""
    depth = math.sqrt(max(0, 1 - (x / (SIZE.x / 2)) ** 2 - (z / (SIZE.z / 2)) ** 2))
    return HEAD + Vector((x, -SIZE.y / 2 * depth - out, z))


def lock(model, points, radii, steps=3, sides=8):
    radius = [v.x for v in smooth([(r, 0, 0) for r in radii], steps)]
    model.tube(smooth(points, steps), radius, "Hair", sides, 0.7)


def flower(model, at, size, sideways):
    for i in range(5):
        a = math.tau * i / 5
        offset = Vector((0, math.cos(a), math.sin(a))) if sideways else Vector((math.cos(a), 0, math.sin(a)))
        shape = (0.6, 1.0, 1.0) if sideways else (1.0, 0.6, 1.0)
        model.egg(Vector(at) + offset * size * 0.42, [size * 0.62 * s for s in shape], "Coral", 6, 4)
    model.egg(Vector(at) + (Vector((size * 0.2, 0, 0)) if sideways else Vector((0, size * 0.2, 0))), (size * 0.4,) * 3, "Gold", 6, 4)


LEG = [(.092, 0, .05), (.09, 0, .29), (.09, 0, .33), (.085, 0, .56)]
ARM = [(.125, 0, .925), (.185, 0, .895), (.275, -.005, .74), (.29, -.01, .71), (.335, -.04, .56)]


def mirrored(points, x):
    return [(px * x, y, z) for px, y, z in points]


def dress(m):
    """A knee-length batik dress with puffed sleeves, a white collar and a coral belt."""
    for x in (-1, 1):
        m.tube(mirrored(LEG, x), (.05, .058, .06, .07), "Skin", 8)
        # Shoes with a small heel
        m.tube([(x * .094, -.155, .028), (x * .094, -.12, .034), (x * .093, -.05, .05), (x * .092, .02, .075), (x * .092, .065, .085)], (.03, .052, .056, .056, .04), "Heels", 10, .72)
        m.tube([(x * .092, .045, 0), (x * .092, .035, .07)], (.02, .036), "Heels", 8)
        m.tube(mirrored(ARM[1:4] + [(.343, -.045, .525)], x), (.05, .046, .045, .042), "Skin", 8)
        m.tube([(x * .12, 0, .93), (x * .175, 0, .915), (x * .225, 0, .845), (x * .252, -.002, .785), (x * .258, -.003, .772)], (.05, .078, .09, .074, .05), SLEEVE, 8)
        m.tube([(x * .252, -.002, .786), (x * .262, -.004, .764)], (.07, .068), "Shirt", 8)
        m.egg((x * .056, -.112, .94), (.125, .05, .075), "Shirt", 10, 5)  # Rounded collar
    m.turned([(.2, .36), (.272, .33), (.268, .37), (.235, .5), (.19, .625), (.165, .67), (.172, .76), (.168, .87), (.12, .955), (.07, .985)], BATIK, 16, .84)
    m.turned([(.25, .322), (.279, .322), (.277, .348), (.25, .348)], "Shirt", 16, .84)
    m.turned([(.15, .628), (.186, .632), (.178, .682), (.15, .686)], "Coral", 16, .84)
    m.egg((0, -.157, .657), (.06, .03, .055), "Gold", 8, 5)
    for z, y in ((.75, -.146), (.83, -.144)):
        m.egg((0, y, z), (.028, .02, .028), "Gold", 6, 4)
    m.turned([(.098, .95), (.094, .985)], "Shirt", 12, .86, 1, .01)


def suit(m):
    """An open-necked shirt under a blazer with long sleeves, and trousers."""
    for x in (-1, 1):
        # Legs, with a ring at the knee, and shoes
        m.tube(mirrored(LEG, x), (.076, .084, .086, .098), "Trousers", 10)
        m.egg((x * .096, -.035, .05), (.145, .255, .1), "Shoes", 10, 5)
        # Arms away from the body, with a ring at the elbow, and sleeves down to the wrist
        m.tube([(x * .11, 0, .92), (x * .165, 0, .9), (x * .225, 0, .85), (x * .278, -.004, .75), (x * .3, -.016, .68), (x * .342, -.045, .538)], (.045, .066, .077, .07, .066, .058), "Blazer", 10)
        m.tube([(x * .335, -.04, .56), (x * .345, -.046, .515)], (.04, .04), "Skin", 8)
    # A little wider at the shoulders than at the waist
    m.turned([(.17, .44), (.2, .465), (.188, .6), (.196, .74), (.203, .84), (.175, .925), (.1, .985)], "Blazer", 16)
    m.turned([(.15, .6), (.172, .64), (.2, .76), (.212, .84), (.16, .945), (.11, .975)], "Shirt", 24, .82, .48, -.012)
    m.tube([(0, -.075, .985), (0, -.138, .93), (0, -.178, .855)], (.05, .042, .006), "Skin", 8, .5)
    for x in (-1, 1):
        m.tube([(x * .12, -.05, .985), (x * .125, -.14, .9), (x * .098, -.183, .79), (x * .02, -.165, .59)], (.024, .042, .04, .01), "Blazer Dark", 6, .45)
        m.tube([(x * .09, .01, .985), (x * .088, -.06, .985), (x * .068, -.135, .935), (x * .036, -.17, .865)], (.024, .03, .032, .008), "Shirt", 6, .5)
    for z, y in ((.78, -.178), (.69, -.166)):
        m.egg((0, y, z), (.02, .014, .02), "Blazer Dark", 6, 4)
    m.egg((0, -.158, .565), (.036, .026, .036), "Gold", 8, 4)


def girl_hair(m):
    """Hair up in a konde, a low bun, with a gold hairpin and coral flowers that the player sees from behind."""
    top = HEAD.z
    m.egg(HEAD + Vector((0, .045, .06)), (SIZE.x * 1.05, SIZE.y * 1.07, SIZE.z * 1.03), "Hair", 24, 12)
    # Swept back from a middle parting, the same on both sides, over the top of the ears
    for x in (-1, 1):
        lock(m, [(x * .012, -.1, top + .275), (x * .085, -.18, top + .215), (x * .185, -.145, top + .135), (x * .247, -.03, top + .08), (x * .19, .15, top + .05)], (.02, .046, .05, .046, .03))
    for x in (-1, 1):
        m.tube([face_point(x * .062, .038, .008), face_point(x * .095, .046, .009), face_point(x * .128, .03, .009), face_point(x * .147, .042, .012)], (.004, .0075, .007, .003), "Eye", 5)
        m.egg((x * (SIZE.x * .5 + .012), -.012, top - .1), (.038, .038, .05), "Gold", 6, 4)
    # The konde: a wide bun with a coil around it
    bun = Vector((0, .305, top + .0))
    m.egg(bun, (.33, .22, .29), "Hair", 12, 8)
    m.tube([bun + Vector((math.cos(a) * .12, .035 + .012 * math.sin(a * 2), math.sin(a) * .1)) for a in [math.tau * i / 10 for i in range(11)]], [.036] * 11, "Hair", 6)
    m.tube([bun + Vector((-.21, .03, .115)), bun + Vector((.19, .05, -.09))], (.011, .008), "Gold", 6)
    m.egg(bun + Vector((-.22, .03, .12)), (.05, .05, .05), "Gold", 8, 6)
    flower(m, bun + Vector((.13, .07, .115)), .13, False)
    flower(m, (SIZE.x * .5 + .012, -.045, top + .14), .135, True)


def boy_hair(m):
    """Short sides and hair brushed up at the front, with a coral head cloth (iket) that is tied at the back."""
    top = HEAD.z
    m.egg(HEAD + Vector((0, .05, .05)), (SIZE.x * 1.03, SIZE.y * 1.04, SIZE.z * 1.0), "Hair", 24, 12)
    for points, radii in (
        ([(.17, -.12, top + .15), (.13, -.19, top + .21), (.03, -.13, top + .275), (-.05, .08, top + .275)], (.02, .06, .075, .02)),
        ([(.1, -.17, top + .17), (.03, -.215, top + .225), (-.07, -.13, top + .275), (-.13, .08, top + .24)], (.02, .06, .072, .02)),
        ([(.0, -.19, top + .16), (-.08, -.2, top + .21), (-.17, -.1, top + .235), (-.2, .08, top + .17)], (.02, .055, .062, .02)),
    ):
        lock(m, points, radii, 4, 10)
    for x in (-1, 1):  # Sideburns
        m.egg((x * .243, -.062, top + .015), (.03, .06, .11), "Hair", 8, 6)
    # The cloth goes round the head, higher at the front than at the back
    count, rings = 24, []
    for lift, out in ((-.036, 1.0), (-.03, 1.035), (.03, 1.035), (.036, 1.0)):
        ring = []
        for i in range(count):
            a = math.tau * i / count
            x, y = math.cos(a), math.sin(a)
            z = .1 - .055 * y + lift
            wide = math.sqrt(max(.1, 1 - ((z - .055) / (SIZE.z * .51)) ** 2))
            ring.append(HEAD + Vector((x * SIZE.x * .525 * wide * out, .045 + y * SIZE.y * .53 * wide * out, z)))
        rings.append(ring)
    m.rings(rings, "Coral")
    back = Vector((0, .3, top + .045))
    m.egg(back + Vector((0, .008, 0)), (.075, .06, .075), "Coral", 8, 6)
    for x, drop in ((-1, .2), (1, .15)):
        m.tube([back, back + Vector((x * .035, .012, -.07)), back + Vector((x * .05, 0, -drop))], (.02, .03, .034), "Coral", 6, .35)


def build(who):
    girl = who == GIRL
    m = Model()
    (dress if girl else suit)(m)
    for x in (-1, 1):
        hand = 1 if girl else 1.06
        m.egg((x * .347, -.048, .495), (.1 * hand, .1 * hand, .12 * hand), "Skin", 8, 6)
        m.egg((x * SIZE.x * .49, 0, HEAD.z - .015), (.07, .09, .12), "Skin", 8, 5)
    neck = .064 if girl else .074
    m.tube([(0, 0, .93), (0, 0, 1.08)], (neck, neck), "Skin", 10)
    # Head and face
    m.head(0 if girl else .09)
    for x in (-1, 1):
        m.egg(face_point(x * .093, 0, -.004), (.06, .03, .078 if girl else .072), "Shirt", 10, 6)
        m.egg(face_point(x * .09, -.003, .006), (.042, .026, .058 if girl else .056), "Eye", 8, 6)
        m.egg(face_point(x * .093 + .01, .017, .019), (.017, .012, .017), "Shirt", 6, 4)
        if girl:
            m.tube([face_point(x * .053, .079, .005), face_point(x * .093, .091, .006), face_point(x * .133, .073, .004)], (.0075, .0085, .006), "Hair", 5)
            m.egg(face_point(x * .138, -.075, -.006), (.075, .02, .045), "Cheeks", 8, 4)
        else:  # Fuller and straighter eyebrows than the girl
            m.tube([face_point(x * .05, .082, .005), face_point(x * .095, .094, .007), face_point(x * .14, .08, .004)], (.0095, .012, .007), "Hair", 6)
    m.egg(face_point(0, -.045, .012), (.062, .06, .045) if girl else (.064, .063, .052), "Skin", 8, 6)
    m.tube([face_point(.062 * t, -.128 + .02 * t * t, .003) if girl else face_point(.06 * t, -.132 + .02 * t * t + .003 * t, .01) for t in (-1, -.6, -.2, .2, .6, 1)], (.007, .009, .0095, .0095, .009, .007), "Lips", 5)
    (girl_hair if girl else boy_hair)(m)
    return m


def paint(folder):
    """The picture with every colour, and a kawung batik pattern in gold and coral on maroon."""
    def rgb(code):
        return np.array([int(code[i:i + 2], 16) / 255 for i in (0, 2, 4)])

    pixels = np.ones((TEXTURE, TEXTURE, 4))
    for i, code in enumerate(COLOURS.values()):
        pixels[:CELL, i * CELL:(i + 1) * CELL, :3] = rgb(code)
    fine = 3  # Drawn three times as large and then averaged, for soft edges
    rows, across, down = PATTERN[1] - PATTERN[0], 14, 6
    y, x = np.mgrid[0:rows * fine, 0:TEXTURE * fine]
    p, q = x / (TEXTURE * fine) * across % 1 - .5, y / (rows * fine) * down % 1 - .5
    cloth = np.empty((*p.shape, 3))
    cloth[:] = rgb(COLOURS["Blazer"])
    # Four petals around the middle of each square
    a, b = (np.abs(p) + np.abs(q)) / math.sqrt(2), (np.abs(p) - np.abs(q)) / math.sqrt(2)
    petal = ((a - .34) / .25) ** 2 + (b / .125) ** 2
    cloth[petal < 1] = rgb("E2B877")
    cloth[petal < .22] = rgb(COLOURS["Blazer"])
    cloth[p ** 2 + q ** 2 < .055 ** 2] = rgb(COLOURS["Coral"])
    pixels[PATTERN[0]:PATTERN[1], :, :3] = cloth.reshape(rows, fine, TEXTURE, fine, 3).mean((1, 3))
    image = bpy.data.images.new("Character_Owner_Palette", TEXTURE, TEXTURE)
    image.pixels.foreach_set(pixels.astype(np.float32).ravel())
    image.filepath_raw = str(folder / "Character_Owner_Palette.png")
    image.file_format = "PNG"
    image.save()
    return image


def batik_uv(point, middle, kind):
    """Wraps the pattern around the body or a sleeve, with the seam at the back."""
    centre = 0 if kind == BATIK else math.copysign(.205 * SCALE, middle.x)
    turn = math.atan2(point.x - centre, -point.y) / math.tau
    face = math.atan2(middle.x - centre, -middle.y) / math.tau
    turn += round(face - turn)
    across = (.5 + turn) if kind == BATIK else (.5 + turn * 5 / 14)
    height = min(1, max(0, (point.z / SCALE - .33) / .66))
    return max(0, min(1, across)), (PATTERN[0] + 2 + height * (PATTERN[1] - PATTERN[0] - 4)) / TEXTURE


def finish(model, name, image):
    bm = model.mesh
    low = min(v.co.z for v in bm.verts)
    bmesh.ops.transform(bm, matrix=Matrix.Scale(SCALE, 4) @ Matrix.Translation((0, 0, -low)), verts=bm.verts)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    uv = bm.loops.layers.uv.new("UVMap")
    for face in bm.faces:
        index = face[model.colour]
        middle = face.calc_center_median()
        for loop in face.loops:
            loop[uv].uv = batik_uv(loop.vert.co, middle, index) if index < 0 else ((index + .5) * CELL / TEXTURE, .5 * CELL / TEXTURE)
    for edge in bm.edges:
        edge.smooth = len(edge.link_faces) == 2 and edge.calc_face_angle(0) < math.radians(50)
    bm.faces.layers.int.remove(model.colour)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    material = bpy.data.materials.new(name)
    material.use_nodes = True
    nodes = material.node_tree.nodes
    shader = next(node for node in nodes if node.type == "BSDF_PRINCIPLED")
    shader.inputs["Roughness"].default_value = .85
    picture = nodes.new("ShaderNodeTexImage")
    picture.image, picture.location = image, (-320, 280)
    material.node_tree.links.new(picture.outputs["Color"], shader.inputs["Base Color"])
    mesh.materials.append(material)
    owner = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(owner)
    return owner


def save(model, folder):
    """Writes the .blend, with the picture inside it, and the .fbx with the settings from ART_STYLE.md."""
    name = model.name
    bpy.context.view_layer.objects.active = model
    model.select_set(True)
    model.data.calc_loop_triangles()
    print(name, len(model.data.loop_triangles), "triangles,", [round(v, 3) for v in model.dimensions], "metres")
    bpy.ops.export_scene.fbx(
        filepath=str(folder / f"{name}.fbx"), use_selection=True, object_types={"MESH", "ARMATURE"},
        global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z", axis_up="Y", use_space_transform=True, bake_space_transform=False,
        use_mesh_modifiers=True, mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    for image in bpy.data.images:
        if image.source == "FILE" or image.is_dirty:
            image.pack()
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / f"{name}.blend"))


def output_folder(script):
    """The folder after "--", or the folder of the script."""
    folder = Path(sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else Path(script).parent
    folder = folder.resolve()
    folder.mkdir(parents=True, exist_ok=True)
    return folder


def empty_file():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    units = bpy.context.scene.unit_settings
    units.system, units.scale_length = "METRIC", 1


def main():
    folder = output_folder(__file__)
    for name in (GIRL, BOY):
        empty_file()
        save(finish(build(name), name, paint(folder)), folder)


if __name__ == "__main__":
    main()
