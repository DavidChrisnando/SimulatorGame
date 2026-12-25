"""Builds the breakfast display for Hotel Juragan in Blender 5.3, with the helpers of bathroom.py beside it.

    blender --background --factory-startup --python breakfast.py -- OUTPUT_FOLDER
Furniture_Etalase_01 is the glass case on its cupboard. Prop_Breakfast_01 to 08 are eight dishes. The game hides each one when it is sold.
Metres. The origin is the middle of the bottom. Customers stand on the street side (-Y); the owner stands behind it.
"""
import math
import sys
from pathlib import Path

import bpy
import bmesh
from mathutils import Matrix, Vector

sys.path.insert(0, str(Path(__file__).resolve().parent))
from bathroom import Building, COLOURS

COLOURS.update({"Kuning Papan": "F0C64A", "Kursi Biru": "2F7FB8"})
LOW, HIGH = .925, 1.285  # The heights where portions stand: on the bottom of the case and on its shelf


def case():
    b = Building()
    # Cupboard: warm wood, with cream panels on the street side and doors for the owner
    b.box((0, 0, 0), (1.86, .62, .08), "Arang")
    b.box((0, 0, .08), (1.96, .72, .78), "Kayu Tua", .015)
    for x in (-.63, 0, .63):
        b.box((x, -.365, .17), (.56, .02, .6), "Seprai", .008)
        b.box((x, .365, .17), (.56, .02, .6), "Seprai", .008)
        b.box((x + .2, .385, .42), (.03, .02, .14), "Emas Lembut")
    b.box((0, 0, .86), (2.06, .82, .06), "Seprai", .015)
    # Glass case with a gold frame. The front is low and the sides slope, so nothing crosses the food in the game's view.
    for x in (-.97, .97):
        b.box((x, .33, .92), (.04, .04, .72), "Emas Lembut")
        b.box((x, -.33, .92), (.032, .032, .1), "Emas Lembut")

        def side(mesh, matrix, x=x):
            low, high = [[mesh.verts.new((x + u, y, z)) for u, y, z in ring] for ring in (
                ((-.018, -.35, 1.0), (.018, -.35, 1.0), (.018, -.35, 1.04), (-.018, -.35, 1.04)),
                ((-.018, .33, 1.58), (.018, .33, 1.58), (.018, .33, 1.62), (-.018, .33, 1.62)))]
            mesh.faces.new(low)
            mesh.faces.new(high[::-1])
            for k in range(4):
                mesh.faces.new((low[k], high[k], high[(k + 1) % 4], low[(k + 1) % 4]))
        b.add(side, "Emas Lembut")
    b.box((0, .33, 1.6), (1.9, .04, .04), "Emas Lembut")
    b.box((0, .33, .92), (1.9, .02, .68), "Langit")
    b.box((0, .13, 1.25), (1.9, .38, .03), "Seprai")
    b.box((0, -.07, 1.25), (1.9, .02, .035), "Emas Lembut")
    b.box((0, -.34, .92), (1.9, .015, .06), "Langit")
    # Striped awning over the back half only, so the food stays visible from the game's camera above
    for x in (-.9, .9):
        b.box((x, .39, .9), (.05, .05, 1.13), "Kayu Tua")
    for i in range(9):
        x, colour = -.96 + i * .24, "Genteng" if i % 2 == 0 else "Seprai"
        def slope(mesh, matrix, x=x):
            p = [mesh.verts.new(q) for q in ((x - .12, .47, 2.1), (x + .12, .47, 2.1), (x + .12, -.06, 1.92), (x - .12, -.06, 1.92),
                                             (x - .12, .47, 2.06), (x + .12, .47, 2.06), (x + .12, -.06, 1.88), (x - .12, -.06, 1.88))]
            for face in ((0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (3, 7, 4, 0)):
                mesh.faces.new([p[k] for k in face])
        b.add(slope, colour)

        def flap(mesh, matrix, x=x):
            """The wavy edge: flat, and rounded below."""
            edge = [(x - .12, 1.92), (x - .12, 1.83), (x - .085, 1.785), (x, 1.765), (x + .085, 1.785), (x + .12, 1.83), (x + .12, 1.92)]
            front = [mesh.verts.new((u, -.075, z)) for u, z in edge]
            back = [mesh.verts.new((u, -.055, z)) for u, z in edge]
            mesh.faces.new(front)
            mesh.faces.new(back[::-1])
            for k in range(len(edge)):
                mesh.faces.new((front[k], back[k], back[(k + 1) % len(edge)], front[(k + 1) % len(edge)]))
        b.add(flap, colour)
    return b


def leaf_plate(b, wide=.19):
    b.turned((0, 0, 0), [(wide * .8, 0), (wide, .04)], "Hijau Botol", 8, .8)


def plate(b, wide=.185):
    b.turned((0, 0, 0), [(wide * .6, 0), (wide, .035), (wide * .9, .04)], "Langit", 12, .82)


def nasi_kuning(b):
    """Yellow rice with egg and sambal on a banana leaf."""
    leaf_plate(b)
    b.turned((0, 0, .03), [(.13, 0), (.115, .06), (.065, .12), (.015, .15)], "Kuning Papan", 9, .8)
    b.box((.09, -.08, .05), (.09, .06, .04), "Seprai", .01, 25)
    b.box((-.08, -.085, .05), (.07, .055, .04), "Genteng", .01, -20)


def bubur_ayam(b):
    """Rice porridge with chicken, spring onion and a cracker, in a bowl."""
    b.turned((0, 0, 0), [(.08, 0), (.165, .1), (.17, .115)], "Kursi Biru", 12, .9)
    b.turned((0, 0, .1), [(.155, 0), (.15, .02), (.08, .032)], "Seprai", 12, .9)
    for i, (x, y) in enumerate(((-.05, -.02), (.0, -.06), (.02, .02), (-.03, .05))):
        b.box((x, y, .125), (.06, .025, .025), "Emas Lembut", 0, i * 50)
    for i, (x, y) in enumerate(((.05, -.07), (.075, -.02), (-.085, -.05), (.04, .07))):
        b.box((x, y, .122), (.025, .025, .02), "Hijau Botol", 0, i * 35)
    b.turned((.1, .05, .15), [(.055, 0), (.055, .014)], "Ubin Krem", 9, 1, "Y")


def mi_goreng(b):
    """Fried noodles with a fried egg on top."""
    plate(b)
    for i in range(7):
        a = math.tau * i / 7
        b.turned((math.cos(a) * .07, math.sin(a) * .055, .03 + i % 2 * .012), [(.06, 0), (.07, .025), (.045, .055)], "Emas Lembut" if i % 2 else "Kayu Tua", 7)
    b.turned((0, 0, .06), [(.07, 0), (.05, .04)], "Emas Lembut", 8)
    b.turned((0, -.02, .1), [(.095, 0), (.09, .012)], "Seprai", 9, .85)
    b.turned((.01, -.025, .11), [(.04, 0), (.03, .022)], "Kuning Papan", 8)
    b.box((-.11, -.075, .07), (.06, .025, .02), "Genteng", 0, 40)


def nasi_uduk(b):
    """White rice with tempeh, a slice of cucumber and sambal."""
    leaf_plate(b)
    b.turned((-.04, .02, .03), [(.1, 0), (.1, .05), (.06, .09), (.02, .1)], "Seprai", 9)
    for i in range(3):
        b.box((.085, -.06 + i * .055, .04 + i * .008), (.09, .05, .03), "Kayu Tua", .006, 12)
    b.turned((-.075, -.09, .05), [(.035, 0), (.035, .012)], "Hijau Botol", 8)
    b.turned((-.005, -.1, .05), [(.035, 0), (.022, .02)], "Genteng", 7)


def lemper(b):
    """Sticky rice rolls in banana leaf."""
    plate(b)
    for x, y, z in ((-.075, 0, .075), (.02, 0, .075), (-.028, 0, .15)):
        b.turned((x, .09, z), [(.03, 0), (.042, .02), (.042, .16), (.03, .18)], "Hijau Botol", 8, 1, "Y")
        b.turned((x, -.085, z), [(.028, 0), (.028, .012)], "Seprai", 8, 1, "Y")
    b.box((.115, 0, .04), (.035, .13, .05), "Seprai", .01, 8)


def kue_lapis(b):
    """Layer cake in red, white and green."""
    plate(b)
    for x, y, turn in ((-.08, .02, 8), (.075, .035, -10), (0, -.075, 3)):
        for i, colour in enumerate(("Genteng", "Seprai", "Hijau Botol", "Seprai", "Genteng")):
            b.box((x, y, .037 + i * .022), (.11, .085, .022), colour, 0, turn)


def klepon(b):
    """Green rice balls with grated coconut."""
    plate(b)
    for i, (x, y, z) in enumerate(((-.08, -.04, .03), (0, -.06, .03), (.08, -.035, .03), (-.045, .04, .03), (.045, .04, .03), (0, -.01, .095))):
        b.turned((x, y, z), [(.018, 0), (.042, .02), (.044, .045), (.02, .075)], "Hijau Botol", 6)
        b.box((x, y, z + .07), (.034, .022, .012), "Seprai", 0, i * 40)
        b.box((x + .02, y - .032, z + .04), (.022, .014, .014), "Seprai", 0, i * 25)


def gorengan(b):
    """Fried snacks: tofu, banana and a chilli."""
    plate(b)
    for i, (x, y, z, turn) in enumerate(((-.08, -.02, .035, 20), (.03, -.06, .035, -15), (.075, .04, .035, 35), (-.03, .055, .035, 5), (0, 0, .095, 40))):
        b.box((x, y, z), (.1, .075, .06), "Emas Lembut" if i % 2 == 0 else "Kuning Papan", .018, turn)
    b.box((-.02, -.115, .045), (.09, .02, .02), "Hijau Botol", .004, 10)
    b.box((.09, -.075, .06), (.08, .02, .02), "Genteng", .004, -30)


DISHES = [nasi_kuning, bubur_ayam, mi_goreng, nasi_uduk, lemper, kue_lapis, klepon, gorengan]


def dish(number):
    b = Building()
    DISHES[number](b)
    return b


def finish(b, name):
    bmesh.ops.recalc_face_normals(b.mesh, faces=b.mesh.faces)
    data = bpy.data.meshes.new(name)
    b.mesh.to_mesh(data)
    for colour, code in COLOURS.items():
        material = bpy.data.materials.get(colour)
        if material is None:
            material = bpy.data.materials.new(colour)
            material.use_nodes = True
            rgb = [((int(code[k:k + 2], 16) / 255 + .055) / 1.055) ** 2.4 for k in (0, 2, 4)]
            shader = material.node_tree.nodes["Principled BSDF"]
            shader.inputs["Base Color"].default_value = (*rgb, 1)
            shader.inputs["Roughness"].default_value = .8
            material.diffuse_color = (*rgb, 1)
        data.materials.append(material)
    item = bpy.data.objects.new(name, data)
    bpy.context.scene.collection.objects.link(item)
    # Only the colours that are used, so Unity makes no empty parts
    used = sorted({face.material_index for face in data.polygons})
    names = [data.materials[i] for i in used]
    order = [used.index(face.material_index) for face in data.polygons]
    data.materials.clear()
    for material in names:
        data.materials.append(material)
    data.polygons.foreach_set("material_index", order)
    data.calc_loop_triangles()
    print("MODEL", name, len(data.loop_triangles), len(used), [round(v, 2) for v in item.dimensions])
    return item


PORTIONS = [(-.69 + i % 4 * .46, -.17 if i < 4 else .12, LOW if i < 4 else HIGH) for i in range(8)]

if __name__ == "__main__":
    folder = Path(sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else Path(__file__).parent
    models = [("Furniture_Etalase_01", case)] + [(f"Prop_Breakfast_{i + 1:02}", lambda i=i: dish(i)) for i in range(len(DISHES))]
    for name, make in models:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        finish(make(), name)
        bpy.ops.wm.save_as_mainfile(filepath=str(folder.resolve() / f"{name}.blend"))
