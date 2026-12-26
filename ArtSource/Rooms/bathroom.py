"""Builds the shared bathroom for Hotel Juragan in Blender 5.3 (Room_Bathroom_01): everything except the painted walls.

    blender --background --factory-startup --python bathroom.py -- OUTPUT_FOLDER
Metres. The origin is the middle of the floor. The street side (low wall) looks along -Y, and the door is in the east (X plus).
The walls are made in Unity, so they change with the paint that the player buys. Here they are only for the picture.
"""
import math
import sys
from pathlib import Path

import bpy
import bmesh
from mathutils import Matrix, Vector

NAME = "Room_Bathroom_01"
COLOURS = {"Seprai": "F7F4EC", "Hijau Botol": "3F7D5E", "Ubin Krem": "F1E3C2", "Langit": "A9D6EA", "Kayu Tua": "8A5E3C", "Arang": "3A3D40",
           "Emas Lembut": "B98A3A", "Genteng": "B5573B", "Kasur Lama": "CFC3A6"}
WIDE, DEEP = 2.5, 2.7  # The outside of the walls
# Middle of the bottom, size: back, west, street side, and the east wall in front of and behind the door
WALLS = [((0, 1.3, 0), (2.5, .1, 1.95)), ((-1.2, 0, 0), (.1, 2.5, 1.95)), ((0, -1.3, 0), (2.5, .1, .8)), ((1.2, .78, 0), (.1, .94, 1.95)), ((1.2, -.9, 0), (.1, .7, .8))]


class Building:
    def __init__(self):
        self.mesh = bmesh.new()

    def add(self, make, colour, matrix=Matrix(), flat=True):
        before = set(self.mesh.faces)
        make(self.mesh, matrix)
        for face in set(self.mesh.faces) - before:
            face.material_index = list(COLOURS).index(colour)
            face.smooth = not flat

    def box(self, at, size, colour, soft=0.0, turn=0.0):
        """A box on the given middle of its bottom. "soft" rounds its edges a little."""
        def make(mesh, matrix):
            verts = bmesh.ops.create_cube(mesh, size=1)["verts"]
            bmesh.ops.transform(mesh, matrix=Matrix.Diagonal((*size, 1)), verts=verts)
            if soft:
                edges = list({edge for vert in verts for edge in vert.link_edges})
                verts = list({v for v in verts if v.is_valid} | set(bmesh.ops.bevel(mesh, geom=edges, offset=soft, segments=1, affect="EDGES")["verts"]))
                verts = [v for v in verts if v.is_valid]
            bmesh.ops.transform(mesh, matrix=Matrix.Translation(Vector(at) + Vector((0, 0, size[2] / 2))) @ Matrix.Rotation(math.radians(turn), 4, "Z"), verts=verts)
        self.add(make, colour)

    def turned(self, at, profile, colour, sides=12, deep=1.0, axis="Z", closed=True):
        """A round shape from (radius, height) pairs. "axis" says where its height points. Without closed ends the pairs go all the way round, as for a ring."""
        rings = [[Vector((math.cos(math.tau * (i + .5) / sides) * r, math.sin(math.tau * (i + .5) / sides) * r * deep, z)) for i in range(sides)] for r, z in profile]
        turn = {"Z": Matrix(), "Y": Matrix.Rotation(math.radians(90), 4, "X"), "X": Matrix.Rotation(math.radians(90), 4, "Y")}[axis]

        def make(mesh, matrix):
            made = [[mesh.verts.new(Vector(at) + turn @ p) for p in ring] for ring in rings]
            if not closed:
                made.append(made[0])
            for low, high in zip(made, made[1:]):
                for i in range(sides):
                    mesh.faces.new((low[i], low[(i + 1) % sides], high[(i + 1) % sides], high[i]))
            if closed:
                mesh.faces.new(made[0][::-1])
                mesh.faces.new(made[-1])
        self.add(make, colour, flat=False)

    def leaf(self, at, turn, up, long, wide, colour="Hijau Botol"):
        a, out = math.radians(turn), Vector((math.cos(math.radians(turn)), math.sin(math.radians(turn)), 0))
        side = Vector((-math.sin(a), math.cos(a), 0)) * wide
        start = Vector(at)
        middle, tip = start + out * long * .5 + Vector((0, 0, up)), start + out * long + Vector((0, 0, up * .75))

        def make(mesh, matrix):
            p = [mesh.verts.new(q) for q in (start, middle + side, tip, middle - side, middle + Vector((0, 0, .03)), middle - Vector((0, 0, .012)))]
            for face in ((0, 3, 4), (3, 2, 4), (2, 1, 4), (1, 0, 4), (3, 0, 5), (2, 3, 5), (1, 2, 5), (0, 1, 5)):
                mesh.faces.new([p[i] for i in face])
        self.add(make, colour)


def build():
    b = Building()
    # Floor with light tiles and dark ones between, and a lower-looking corner for the shower
    b.box((0, 0, 0), (2.4, 2.6, .05), "Kasur Lama")
    for i in range(5):
        for k in range(5):
            x, y = -.92 + i * .46, -1.02 + k * .5
            if not (x < -.2 and y > .2):
                b.box((x, y, .045), (.43, .47, .016), "Seprai" if (i + k) % 2 else "Langit")
    b.box((-.7, .78, .045), (.92, .92, .02), "Arang")
    for i in range(3):
        b.box((-1.0 + i * .3, .78, .06), (.26, .88, .012), "Kasur Lama")

    # Warm cream on the inside of every wall. The outside keeps the paint that the player buys.
    b.box((.46, 1.245, .05), (1.38, .012, 1.88), "Ubin Krem")
    b.box((-1.145, -.5, .05), (.012, 1.5, 1.88), "Ubin Krem")
    b.box((1.145, .78, .05), (.012, .93, 1.88), "Ubin Krem")
    b.box((1.145, -.9, .05), (.012, .7, .74), "Ubin Krem")
    b.box((0, -1.245, .05), (2.28, .012, .74), "Ubin Krem")
    # Cream tiles, with one gold row, behind the shower, up to the height of a person
    for i in range(4):
        for k in range(7):
            b.box((-1.035 + i * .235, 1.235, .1 + k * .24), (.225, .03, .23), "Emas Lembut" if k == 5 else "Ubin Krem")
        for k in range(7):
            b.box((-1.135, 1.1 - i * .235, .1 + k * .24), (.03, .225, .23), "Emas Lembut" if k == 5 else "Ubin Krem")
    # Shower: pipe, mixer, rain head and hand shower
    b.box((-.7, 1.2, .95), (.035, .035, .9), "Emas Lembut")
    b.box((-.7, 1.02, 1.82), (.035, .4, .035), "Emas Lembut")
    b.turned((-.7, .85, 1.76), [(.17, 0), (.17, .025), (.04, .05)], "Emas Lembut", 12)
    b.box((-.7, 1.185, .95), (.26, .07, .07), "Emas Lembut", .012)
    b.box((-.47, 1.18, 1.1), (.05, .05, .3), "Emas Lembut", .012)
    # A shelf with shampoo and soap
    b.box((-1.06, .62, 1.05), (.13, .42, .03), "Kayu Tua")
    b.turned((-1.06, .5, 1.08), [(.04, 0), (.04, .15), (.018, .17), (.018, .21)], "Genteng", 8)
    b.turned((-1.06, .62, 1.08), [(.04, 0), (.04, .13), (.018, .15), (.018, .19)], "Langit", 8)
    b.box((-1.06, .74, 1.08), (.07, .1, .05), "Seprai", .012)
    # Glass beside the shower, as a frame with a low pane so the inside stays visible
    b.box((-.22, .78, .06), (.03, .92, .75), "Langit")
    b.box((-.22, .78, .81), (.045, .94, .035), "Arang")
    b.box((-.22, .31, .06), (.045, .045, 1.75), "Arang")

    # Toilet
    b.box((.17, 1.13, .36), (.44, .2, .48), "Seprai", .03)
    b.turned((.17, .8, .05), [(.13, 0), (.13, .12), (.2, .26), (.215, .32), (.15, .32), (.12, .2)], "Seprai", 14, 1.28)  # Open, so the water shows.
    b.turned((.17, .8, .37), [(.225, 0), (.225, .035), (.15, .035), (.15, 0)], "Kayu Tua", 14, 1.28, closed=False)  # The seat.
    b.turned((.17, 1.02, .64), [(.205, 0), (.205, .03)], "Kayu Tua", 14, 1.15, "Y")  # The lid, up against the tank.
    b.box((.17, .45, .18), (.44, .25, .045), "Kayu Tua", .01)  # A low stool, so the feet of guests don't hang in the air.
    for x in (.0, .34):
        b.box((x, .45, .06), (.04, .21, .125), "Kayu Tua")
    b.box((.17, 1.13, .84), (.09, .06, .02), "Emas Lembut")  # The button.
    b.turned((.5, 1.17, .72), [(.055, 0), (.055, .12)], "Seprai", 10, 1, "X")  # Paper
    b.box((.56, 1.21, .8), (.17, .06, .02), "Emas Lembut")

    # Sink on a wooden cupboard, with a round mirror and a small lamp
    b.box((.86, 1.04, .1), (.5, .4, .62), "Kayu Tua", .015)
    b.box((.86, .835, .2), (.02, .012, .42), "Arang")
    b.box((.86, 1.03, .72), (.56, .44, .05), "Seprai", .015)
    b.turned((.86, .99, .77), [(.12, 0), (.19, .1), (.17, .1), (.1, .03)], "Seprai", 14)
    b.box((.86, 1.2, .77), (.035, .035, .22), "Emas Lembut")
    b.box((.86, 1.14, .97), (.03, .14, .03), "Emas Lembut")
    b.turned((.86, 1.245, 1.38), [(.23, 0), (.23, .03)], "Emas Lembut", 18, 1, "Y")
    b.turned((.86, 1.212, 1.38), [(.2, 0), (.2, .008)], "Langit", 18, 1, "Y")

    # West side near the street: towels on a rail, a bench with folded ones, a laundry basket and a plant
    b.box((-1.1, -.42, 1.35), (.05, .8, .035), "Emas Lembut")
    b.box((-1.08, -.6, .85), (.05, .3, .53), "Seprai", .012)
    b.box((-1.08, -.24, .95), (.05, .3, .43), "Genteng", .012)
    b.box((-.95, -.42, .36), (.36, .85, .05), "Kayu Tua", .01)
    for y in (-.78, -.06):
        b.box((-.95, y, .05), (.32, .06, .32), "Kayu Tua")
    for i, colour in enumerate(("Seprai", "Genteng", "Seprai")):
        b.box((-.95, -.25, .41 + i * .08), (.27, .36, .075), colour, .015)
    b.turned((-.95, -.62, .41), [(.1, 0), (.13, .14), (.13, .17)], "Emas Lembut", 10)
    b.turned((-.88, -.96, .05), [(.12, 0), (.17, .28), (.145, .28), (.14, .24)], "Genteng", 10)
    for i in range(9):
        b.leaf((-.88, -.96, .3), i * 40 + (20 if i % 2 else 0), .34 - i % 3 * .09, .22 + i % 2 * .03, .065)

    # Door to the yard, open against the outside of the wall, and a mat
    b.box((1.2, .3, .05), (.12, .06, 1.95), "Kayu Tua")
    b.box((1.2, -.54, .05), (.12, .06, 1.95), "Kayu Tua")
    b.box((1.2, -.12, 1.95), (.14, .96, .09), "Kayu Tua")
    b.box((1.3, .74, .07), (.045, .76, 1.75), "Kayu Tua", .008)
    b.box((1.335, 1.02, .9), (.03, .04, .16), "Emas Lembut")
    b.box((.62, -.35, .06), (.42, .62, .025), "Genteng", .008)
    b.box((.62, -.35, .08), (.34, .54, .012), "Seprai")

    # A narrow tiled roof along the back, and wooden caps on the walls
    for row in range(3):
        b.box((0, 1.38 - row * .17, 2.09 - row * .045), (2.72, .2, .06), "Genteng", .012)
    b.box((0, .93, 1.93), (2.6, .06, .08), "Kayu Tua")
    b.box((0, -1.3, .8), (2.58, .16, .05), "Kayu Tua", .01)
    b.box((1.2, -.9, .8), (.16, .7, .05), "Kayu Tua", .01)
    b.box((-1.2, -.18, 1.95), (.16, 2.3, .05), "Kayu Tua", .01)
    # The board for the word on the street side
    b.box((0, -1.37, .2), (1.45, .04, .44), "Kayu Tua", .01)

    bmesh.ops.recalc_face_normals(b.mesh, faces=b.mesh.faces)
    data = bpy.data.meshes.new(NAME)
    b.mesh.to_mesh(data)
    for name, code in COLOURS.items():
        material = bpy.data.materials.new(name)
        material.use_nodes = True
        rgb = [((int(code[k:k + 2], 16) / 255 + .055) / 1.055) ** 2.4 for k in (0, 2, 4)]
        shader = material.node_tree.nodes["Principled BSDF"]
        shader.inputs["Base Color"].default_value = (*rgb, 1)
        shader.inputs["Roughness"].default_value = .8
        material.diffuse_color = (*rgb, 1)
        data.materials.append(material)
    item = bpy.data.objects.new(NAME, data)
    bpy.context.scene.collection.objects.link(item)
    data.calc_loop_triangles()
    print("BATHROOM", len(data.loop_triangles), [round(v, 2) for v in item.dimensions])
    return item


if __name__ == "__main__":
    folder = Path(sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else Path(__file__).parent
    bpy.ops.wm.read_factory_settings(use_empty=True)
    build()
    bpy.ops.wm.save_as_mainfile(filepath=str(folder.resolve() / f"{NAME}.blend"))
