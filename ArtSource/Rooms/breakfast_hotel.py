"""Builds the upgraded breakfast display of the bigger hotel in Blender 5.3, next to breakfast.py and bathroom.py.

    blender --background --factory-startup --python breakfast_hotel.py -- OUTPUT_FOLDER
Furniture_Etalase_02 is 3.5 metres wide with its lamps, with twelve dishes and a corner for tea and coffee. It is as deep as Furniture_Etalase_01.
Prop_Breakfast_Hotel_01 to 12 are the dishes in the order of PLACES: the eight of breakfast.py and four new ones, on white plates with a gold rim.
"""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

sys.path.insert(0, str(Path(__file__).resolve().parent))
import breakfast
from bathroom import Building, COLOURS

COLOURS.update({"Gelap": "4A3A2C", "Kaca Susu": "FFF0CC"})


HALF = 1.65
PLACES = [(-1.445 + i % 6 * .47, -.17 if i < 6 else .13, .927 if i < 6 else 1.28) for i in range(12)]


def case():
    b = Building()
    # Dark base with warm wooden slats and gold lines, and a thick pale stone top
    b.box((0, 0, 0), (3.1, .6, .08), "Arang")
    b.box((0, 0, .08), (3.2, .7, .76), "Gelap")
    for i in range(20):
        b.box((-1.52 + i * .16, -.36, .14), (.1, .035, .64), "Kayu Tua")
    for z in (.09, .79):
        b.box((0, -.365, z), (3.24, .045, .035), "Emas Lembut")
    for x in (-1.6, 1.6):
        b.box((x, 0, .14), (.03, .66, .64), "Kayu Tua")
    b.box((0, 0, .84), (HALF * 2 + .04, .84, .08), "Seprai", .015)
    # Two steps for the dishes: a low gold tray in front, and a stone shelf on gold posts
    b.box((-.27, -.17, .915), (2.76, .36, .012), "Emas Lembut")
    b.box((-.27, .13, 1.235), (2.78, .38, .045), "Seprai")
    b.box((-.27, -.065, 1.225), (2.78, .02, .055), "Emas Lembut")
    for x in (-1.64, 1.1):
        for y in (-.03, .29):
            b.turned((x, y, .92), [(.018, 0), (.018, .33)], "Emas Lembut", 6)
    # A dark back wall with wooden panels, a gold frame and a header for the word
    b.box((0, .35, .92), (3.2, .04, .8), "Arang")
    for i in range(5):
        b.box((-1.27 + i * .635, .325, 1.34), (.58, .02, .3), "Kayu Tua")
    b.box((0, .33, 1.68), (3.26, .1, .32), "Arang")
    for z in (1.665, 1.99):
        b.box((0, .33, z), (3.3, .12, .025), "Emas Lembut")
    # A round lamp and a small plant at both ends of the header
    for x in (-HALF, HALF):
        b.turned((x, .33, .92), [(.022, 0), (.022, 1.16)], "Emas Lembut", 6)
        b.turned((x, .33, 2.07), [(.05, 0), (.105, .05), (.12, .11), (.105, .17), (.05, .215)], "Kaca Susu", 10)
        b.turned((x, .33, 2.05), [(.055, 0), (.055, .03)], "Emas Lembut", 8)
    for x in (-1.33, 1.33):
        b.turned((x, .33, 2.01), [(.05, 0), (.07, .09)], "Seprai", 10)
        for i in range(6):
            b.leaf((x, .33, 2.09), i * 60, .14 - i % 3 * .035, .17, .035)
    # Tea and coffee at the east end: a gold urn, a jar of tea and cups
    b.turned((1.27, .13, .92), [(.09, 0), (.075, .05), (.12, .09), (.125, .3), (.09, .36), (.025, .38), (.03, .42)], "Emas Lembut", 12)
    b.box((1.27, -.02, 1.02), (.03, .07, .03), "Arang")
    b.turned((1.52, .13, .92), [(.08, 0), (.08, .05)], "Kayu Tua", 10)
    b.turned((1.52, .13, .97), [(.09, 0), (.1, .03), (.1, .19)], "Genteng", 10)
    b.turned((1.52, .13, 1.16), [(.1, 0), (.1, .06), (.06, .085)], "Seprai", 10)
    b.box((1.52, .015, 1.0), (.03, .06, .03), "Emas Lembut")
    for x, y, high in ((1.22, -.2, 2), (1.38, -.22, 1), (1.54, -.2, 2)):
        for i in range(high):
            b.turned((x, y, .92 + i * .045), [(.035, 0), (.055, .06)], "Seprai", 8)
    return b


def plate(b, wide=.19):
    """White with a gold rim."""
    b.turned((0, 0, 0), [(wide * .6, 0), (wide * 1.02, .03), (wide * 1.02, .036)], "Emas Lembut", 14, .82)
    b.turned((0, 0, .012), [(wide * .6, 0), (wide * .92, .029)], "Seprai", 14, .82)


def leaf_plate(b, wide=.19):
    plate(b)
    b.turned((0, 0, .025), [(wide * .5, 0), (wide * .74, .022)], "Hijau Botol", 7, .8)


def bowl(b):
    b.turned((0, 0, 0), [(.08, 0), (.165, .1), (.17, .115)], "Emas Lembut", 12, .9)


def soto_ayam(b):
    """Yellow chicken soup with egg, glass noodles and lime."""
    bowl(b)
    b.turned((0, 0, .1), [(.155, 0), (.15, .012)], "Kuning Papan", 12, .9)
    for x, y in ((-.06, -.05), (.03, -.075)):
        b.turned((x, y, .108), [(.045, 0), (.035, .022)], "Seprai", 8)
        b.turned((x, y, .13), [(.022, 0), (.018, .008)], "Emas Lembut", 7)
    for i in range(4):
        b.box((-.02 + i * .03, .045 + i % 2 * .02, .108), (.09, .016, .02), "Seprai", 0, i * 35)
    b.box((.09, .0, .108), (.05, .03, .03), "Hijau Botol", .006, 30)


def roti_bakar(b):
    """Toast with chocolate."""
    plate(b)
    for x, y, z, turn in ((-.05, .025, .04, 12), (.055, -.015, .055, -8), (0, -.03, .1, 20)):
        b.box((x, y, z), (.15, .13, .035), "Emas Lembut", .008, turn)
        b.box((x, y, z + .035), (.115, .095, .008), "Gelap", 0, turn)


def donat(b):
    """Doughnuts with chocolate."""
    plate(b)
    for x, y, z in ((-.075, .03, .04), (.075, .025, .04), (0, -.055, .055)):
        for colour, up, rings in (("Emas Lembut", 0, ((.024, .012), (.055, 0), (.078, .02), (.024, .034))), ("Gelap", .026, ((.026, .006), (.076, .0), (.062, .02), (.03, .02)))):
            def ring(mesh, matrix, rings=rings, up=up):
                made = [[mesh.verts.new((x + math.cos(math.tau * i / 7) * r, y + math.sin(math.tau * i / 7) * r, z + up + h)) for i in range(7)] for r, h in rings]
                for low, high in zip(made, made[1:] + made[:1]):
                    for i in range(7):
                        mesh.faces.new((low[i], low[(i + 1) % 7], high[(i + 1) % 7], high[i]))
            b.add(ring, colour, flat=False)


def buah_potong(b):
    """Watermelon, melon and pineapple."""
    plate(b)
    for i, (x, y, turn) in enumerate(((-.09, .035, 15), (-.03, .05, 5), (.03, .055, -5))):
        def slice_(mesh, matrix, high, wide, thick, x=x, y=y, turn=turn):
            a = math.radians(turn)
            points = [(-wide, 0), (wide, 0), (0, high)]
            sides = [[mesh.verts.new(Vector((x + math.cos(a) * u - math.sin(a) * v, y + math.sin(a) * u + math.cos(a) * v, .065 + z))) for u, z in points] for v in (-thick, thick)]
            mesh.faces.new(sides[0])
            mesh.faces.new(sides[1][::-1])
            for k in range(3):
                mesh.faces.new((sides[0][k], sides[1][k], sides[1][(k + 1) % 3], sides[0][(k + 1) % 3]))
        b.add(lambda mesh, matrix: slice_(mesh, matrix, .13, .062, .016), "Genteng")
        b.box((x, y, .04), (.13, .034, .025), "Hijau Botol", 0, turn)
    for i, (x, y) in enumerate(((.06, -.045), (.105, -.01), (.1, -.065))):
        b.box((x, y, .04), (.05, .045, .045), "Kuning Papan", .006, i * 30)
    for i, (x, y) in enumerate(((-.07, -.055), (-.02, -.075), (-.035, -.03))):
        b.box((x, y, .04), (.045, .045, .045), "Ubin Krem", .008, i * 25)


old = breakfast
DISHES = [old.nasi_kuning, old.nasi_uduk, old.bubur_ayam, soto_ayam, old.mi_goreng, roti_bakar,
          old.lemper, old.kue_lapis, old.klepon, old.gorengan, donat, buah_potong]


def dish(number):
    """The dishes of breakfast.py get these plates too."""
    before = breakfast.plate, breakfast.leaf_plate
    breakfast.plate, breakfast.leaf_plate = plate, leaf_plate
    try:
        b = Building()
        DISHES[number](b)
    finally:
        breakfast.plate, breakfast.leaf_plate = before
    names = list(COLOURS)
    for face in b.mesh.faces:  # The blue bowl turns gold
        if face.material_index == names.index("Kursi Biru"):
            face.material_index = names.index("Emas Lembut")
    return b


if __name__ == "__main__":
    folder = Path(sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else Path(__file__).parent
    models = [("Furniture_Etalase_02", case)] + [(f"Prop_Breakfast_Hotel_{i + 1:02}", lambda i=i: dish(i)) for i in range(len(DISHES))]
    for name, make in models:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        breakfast.finish(make(), name)
        bpy.ops.wm.save_as_mainfile(filepath=str(folder.resolve() / f"{name}.blend"))
