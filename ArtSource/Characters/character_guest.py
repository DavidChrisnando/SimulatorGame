"""Builds the first guest for Hotel Juragan in Blender 5.3: Mas Bagus, a traveller with a backpack (Character_Guest_01).

Run it from a terminal, next to character_owner.py, whose tools it uses:
    blender --background --factory-startup --python character_guest.py -- OUTPUT_FOLDER
It writes the .blend, the .fbx and the picture with his colours, by default next to this file.

Metres. The feet are at the origin and the face looks along -Y (Numpad 1). One mesh and one material. No bones yet.
Knees, elbows and hands are in the same places as on the owner, before he is made a little taller.
"""
import math
import random
import sys
from pathlib import Path

sys.dont_write_bytecode = True  # No __pycache__ folder beside the art files
sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy
import bmesh
import numpy as np
from mathutils import Matrix, Vector

import character_owner as tools

NAME = "Character_Guest_01"
TALLER = 1.04
tools.COLOURS = {
    "Skin": "B37D54",
    "Hair": "26211F",
    "Jacket": "6E5AA6",
    "Jacket Dark": "594890",
    "Shirt": "EFE3C8",
    "Trousers": "6B6F75",
    "Shoes": "4B3022",
    "Pack": "C8553D",
    "Pack Dark": "A34330",
    "Straps": "5A3B2A",
    "Eye": "241E1C",
    "White": "FFFDF7",
    "Lips": "8A4236",
    "Gold": "F0C64A",
}
tools.SIZE = Vector((.49, .46, .545))
HEAD, SIZE, face_point = tools.HEAD, tools.SIZE, tools.face_point


def block(m, at, size, colour, sides=12, soft=.72):
    """A box with round corners, for the backpack."""
    x, y, z = at
    rings = []
    for up, wide in ((0, soft), (.07, .94), (.2, 1), (.8, 1), (.93, .94), (1, soft)):
        ring = []
        for i in range(sides):
            a = math.tau * (i + .5) / sides
            c, s = math.cos(a), math.sin(a)
            ring.append(Vector((x + math.copysign(abs(c) ** .5, c) * size[0] / 2 * wide,
                                y + math.copysign(abs(s) ** .5, s) * size[1] / 2 * wide, z + up * size[2])))
        rings.append(ring)
    m.rings(rings, colour)


def strap(m, points, wide=.024, thick=.009):
    """A flat strap that keeps its width from side to side while it goes over the shoulder."""
    points, rings = tools.smooth(points, 2), []
    for i, p in enumerate(points):
        along = points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)]
        out = Vector((0, along.z, -along.y)).normalized()
        rings.append([p + Vector((a * wide, 0, 0)) + out * b * thick for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))])
    m.rings(rings, "Straps")


def clothes(m):
    """An open jacket over a cream shirt, trousers and a backpack."""
    for x in (-1, 1):
        m.tube(tools.mirrored(tools.LEG, x), (.074, .082, .084, .096), "Trousers", 10)
        m.egg((x * .096, -.035, .05), (.145, .255, .1), "Shoes", 10, 5)
        m.tube([(x * .11, 0, .92), (x * .165, 0, .9), (x * .225, 0, .85), (x * .278, -.004, .75), (x * .3, -.016, .68), (x * .338, -.042, .55)],
               (.045, .064, .074, .067, .063, .055), "Jacket", 10)
        m.tube([(x * .332, -.038, .572), (x * .341, -.044, .538)], (.06, .058), "Jacket Dark", 10)
        m.tube([(x * .335, -.04, .56), (x * .345, -.046, .515)], (.04, .04), "Skin", 8)
        m.egg((x * .347, -.048, .495), (.106, .106, .127), "Skin", 8, 6)
    m.turned([(.17, .44), (.203, .465), (.192, .6), (.194, .74), (.198, .84), (.172, .925), (.1, .985)], "Jacket", 16)
    m.turned([(.17, .45), (.198, .475), (.196, .6), (.199, .74), (.2, .84), (.165, .935), (.1, .985)], "Shirt", 16, .82, .47, -.02)
    m.turned([(.125, .935), (.118, 1.0), (.095, 1.005)], "Jacket Dark", 14, .82, 1, .026)  # The collar
    for x in (-1, 1):  # The edges of the open jacket
        m.tube([(x * .1, -.035, .972), (x * .1, -.1, .95), (x * .085, -.16, .87), (x * .078, -.17, .74), (x * .08, -.17, .6), (x * .088, -.17, .47)],
               (.026, .03, .02, .017, .017, .015), "Jacket Dark", 6, .7)
        # Straps over the shoulders
        strap(m, [(x * .128, -.142, .6), (x * .132, -.158, .74), (x * .132, -.152, .85), (x * .128, -.1, .945), (x * .122, 0, .972), (x * .12, .09, .935), (x * .12, .17, .84)])
    block(m, (0, .255, .5), (.33, .2, .43), "Pack")
    block(m, (0, .262, .8), (.345, .225, .15), "Pack Dark")
    block(m, (0, .365, .55), (.22, .07, .19), "Straps", 8)
    m.egg((0, .378, .845), (.05, .03, .05), "Gold", 6, 4)


def head(m):
    m.tube([(0, 0, .93), (0, 0, 1.08)], (.072, .072), "Skin", 10)
    m.head(0)
    for x in (-1, 1):
        m.egg((x * SIZE.x * .49, 0, HEAD.z - .015), (.07, .09, .12), "Skin", 8, 5)
        m.egg(face_point(x * .084, .008, -.004), (.056, .03, .07), "Eye", 10, 6)
        m.egg(face_point(x * .084 + .01, .024, .011), (.016, .012, .016), "White", 6, 4)
        # Thick eyebrows
        m.tube([face_point(x * .04, .088, .005), face_point(x * .084, .1, .007), face_point(x * .13, .08, .004)], (.013, .0155, .009), "Hair", 6)
    m.egg(face_point(0, -.046, .014), (.08, .068, .068), "Skin", 8, 6)
    m.tube([face_point(.07 * t, -.138 + .026 * t * t, .003) for t in (-1, -.6, -.2, .2, .6, 1)], (.007, .0095, .0105, .0105, .0095, .007), "Lips", 5)


def curls(m):
    m.egg(HEAD + Vector((0, .05, .045)), (SIZE.x * 1.03, SIZE.y * 1.03, SIZE.z), "Hair", 16, 8)
    rnd = random.Random(4)
    count = 35
    for i in range(count):  # Spread evenly over the top and the back of the head
        a, z = i * 2.39996, .12 + .86 * i / count
        around = math.sqrt(1 - z * z)
        x, y = math.cos(a) * around, math.sin(a) * around
        if y < -.45 and z < .5:
            continue
        size = .145 + rnd.random() * .035
        m.egg(HEAD + Vector((x * SIZE.x * .51, y * SIZE.y * .52 + .012, z * SIZE.z * .52)), (size, size, size * .95), "Hair", 6, 4)
    for i in range(7):
        a = math.radians(24 + i * 22)
        m.egg(HEAD + Vector((math.cos(a) * SIZE.x * .48, math.sin(a) * SIZE.y * .5, -.03)), (.13, .13, .13), "Hair", 6, 4)


def build():
    m = tools.Model()
    clothes(m)
    head(m)
    curls(m)
    bmesh.ops.transform(m.mesh, matrix=Matrix.Scale(TALLER, 4), verts=m.mesh.verts)
    return m


def paint(folder):
    """The picture with one square for each colour."""
    pixels = np.ones((tools.TEXTURE, tools.TEXTURE, 4), dtype=np.float32)
    for i, code in enumerate(tools.COLOURS.values()):
        pixels[:tools.CELL, i * tools.CELL:(i + 1) * tools.CELL, :3] = [int(code[k:k + 2], 16) / 255 for k in (0, 2, 4)]
    image = bpy.data.images.new(f"{NAME}_Palette", tools.TEXTURE, tools.TEXTURE)
    image.pixels.foreach_set(pixels.ravel())
    image.filepath_raw = str(folder / f"{NAME}_Palette.png")
    image.file_format = "PNG"
    image.save()
    return image


if __name__ == "__main__":
    folder = tools.output_folder(__file__)
    tools.empty_file()
    tools.save(tools.finish(build(), NAME, paint(folder)), folder)
