"""Builds the woman guest for Hotel Juragan in Blender 5.3: Mbak Nia, a traveller with a shoulder bag (Character_Guest_02).

Run it next to character_guest.py and character_owner.py, whose tools it uses:
    blender --background --factory-startup --python character_guest_woman.py -- OUTPUT_FOLDER
Her picture has the same colours in the same places as the one of Mas Bagus. Same size and joints too, so she can share his poses.
"""
import math
import sys
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy
import bmesh
from mathutils import Matrix, Vector

import character_guest as man

tools = man.tools
NAME = man.NAME = "Character_Guest_02"
TALLER = 1.01
tools.COLOURS.update({"Skin": "CF9A70", "Hair": "33231F", "Jacket": "2F8C86", "Jacket Dark": "23706B", "Shirt": "F6EFE0", "Trousers": "C9A27A",
                      "Shoes": "8A4B3A", "Pack": "B5533C", "Pack Dark": "8F3F2D", "Lips": "B4524A"})
tools.SIZE = Vector((.51, .46, .53))
man.SIZE = tools.SIZE
paint = man.paint
HEAD, SIZE, face_point = tools.HEAD, tools.SIZE, tools.face_point


def clothes(m):
    """A long open cardigan over a cream blouse, loose trousers and a small bag at the hip."""
    for x in (-1, 1):
        m.tube(tools.mirrored(tools.LEG, x), (.082, .086, .086, .096), "Trousers", 10)
        m.egg((x * .094, -.03, .043), (.125, .235, .086), "Shoes", 10, 5)
        m.tube([(x * .1, 0, .92), (x * .15, 0, .9), (x * .21, 0, .85), (x * .268, -.004, .75), (x * .294, -.016, .68), (x * .336, -.042, .55)],
               (.04, .055, .063, .057, .056, .064), "Jacket", 10)
        m.tube([(x * .332, -.038, .568), (x * .34, -.044, .54)], (.067, .067), "Jacket Dark", 10)
        m.tube([(x * .335, -.04, .56), (x * .345, -.046, .515)], (.035, .035), "Skin", 8)
        m.egg((x * .347, -.048, .495), (.096, .096, .116), "Skin", 8, 6)
    m.turned([(.2, .425), (.226, .44), (.2, .56), (.166, .68), (.176, .78), (.18, .85), (.152, .925), (.09, .985)], "Jacket", 16)
    m.turned([(.19, .432), (.216, .45), (.2, .56), (.17, .68), (.184, .78), (.182, .85), (.145, .935), (.09, .985)], "Shirt", 16, .84, .5, -.02)
    for x in (-1, 1):  # The edges of the cardigan
        m.tube([(x * .085, -.02, .97), (x * .098, -.1, .93), (x * .092, -.15, .85), (x * .088, -.158, .76), (x * .088, -.148, .67), (x * .1, -.175, .55), (x * .11, -.192, .445)],
               (.018, .021, .016, .014, .014, .014, .013), "Jacket Dark", 6, .7)
    man.strap(m, [(-.13, -.02, .955), (-.09, -.125, .92), (0, -.182, .8), (.1, -.185, .66), (.2, -.12, .56), (.232, -.02, .52)], .015, .008)
    man.strap(m, [(-.13, -.02, .955), (-.1, .12, .9), (0, .17, .78), (.12, .165, .64), (.21, .09, .55), (.232, -.02, .52)], .015, .008)
    man.block(m, (.262, -.015, .35), (.105, .21, .19), "Pack")
    man.block(m, (.272, -.015, .45), (.11, .222, .075), "Pack Dark")
    m.egg((.33, -.015, .47), (.026, .036, .036), "Gold", 6, 4)


def head(m):
    m.tube([(0, 0, .93), (0, 0, 1.08)], (.062, .062), "Skin", 10)
    m.head(0)
    for x in (-1, 1):
        m.egg((x * SIZE.x * .49, 0, HEAD.z - .02), (.06, .08, .11), "Skin", 8, 5)
        m.egg(face_point(x * .09, .002, -.004), (.062, .03, .08), "Eye", 10, 6)
        m.egg(face_point(x * .09 + .011, .022, .012), (.018, .012, .018), "White", 6, 4)
        m.tube([face_point(x * .062, .042, .007), face_point(x * .095, .05, .008), face_point(x * .128, .032, .008), face_point(x * .146, .042, .011)], (.004, .0075, .007, .003), "Eye", 5)
        m.tube([face_point(x * .05, .085, .005), face_point(x * .092, .097, .006), face_point(x * .134, .078, .004)], (.007, .0085, .0055), "Hair", 5)
    m.egg(face_point(0, -.045, .011), (.058, .054, .044), "Skin", 8, 6)
    m.tube([face_point(.06 * t, -.13 + .022 * t * t, .003) for t in (-1, -.6, -.2, .2, .6, 1)], (.007, .0098, .0108, .0108, .0098, .007), "Lips", 5)


def hair(m):
    """To the shoulders, with a side parting."""
    top = HEAD.z
    m.egg(HEAD + Vector((0, .05, .05)), (SIZE.x * 1.07, SIZE.y * 1.07, SIZE.z * 1.03), "Hair", 20, 10)
    # The back, down to the shoulders and turned in a little at the end
    m.rings([[Vector((math.cos(a) * w, .12 + math.sin(a) * d, z)) for a in (math.tau * i / 16 for i in range(16))]
             for w, d, z in ((.17, .05, top - .35), (.24, .085, top - .33), (.268, .115, top - .24), (.274, .14, top - .1), (.265, .15, top + .05))], "Hair")
    for x, start in ((-1, -.07), (1, -.07)):
        tools.lock(m, [(start, -.1, top + .285), (start * .6 + x * .1, -.16, top + .22), (x * .205, -.135, top + .11), (x * .258, -.06, top - .03), (x * .262, .0, top - .18), (x * .232, .03, top - .31)],
                   (.02, .058, .064, .068, .066, .035))
    tools.lock(m, [(-.07, -.1, top + .28), (.05, -.2, top + .2), (.15, -.2, top + .135), (.235, -.13, top + .07)], (.02, .042, .04, .02))
    m.tube([(.205, -.215, top + .12), (.262, -.15, top + .085)], (.013, .013), "Gold", 6)  # A hair clip


curls = hair  # The name that the poses use


def build():
    m = tools.Model()
    clothes(m)
    head(m)
    hair(m)
    bmesh.ops.transform(m.mesh, matrix=Matrix.Scale(TALLER, 4), verts=m.mesh.verts)
    return m


if __name__ == "__main__":
    folder = tools.output_folder(__file__)
    tools.empty_file()
    model = tools.finish(build(), NAME, paint(folder))
    model.data.calc_loop_triangles()
    print("WOMAN", len(model.data.loop_triangles), [round(v, 3) for v in model.dimensions])
    bpy.ops.wm.save_as_mainfile(filepath=str(folder / f"{NAME}.blend"))
