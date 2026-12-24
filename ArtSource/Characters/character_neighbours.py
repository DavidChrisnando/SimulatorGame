"""Builds three neighbours for Hotel Juragan in Blender 5.3: Pak RT, Bu Sri and Sari.

Run it from a terminal, next to character_owner.py, whose tools it uses:
    blender --background --factory-startup --python character_neighbours.py -- OUTPUT_FOLDER
For each of them it writes the .blend, the .fbx and the picture with their colours, by default next to this file.

Metres. The feet are at the origin and the face looks along -Y (Numpad 1). One mesh and one material each. No bones yet.
Feet, knees, elbows and hands are in the same places as on the owner, before each person gets their own height.
The dots on Pak RT's shirt and the flowers on Bu Sri's blouse are in the picture, so they add no triangles.
"""
import math
import sys
from pathlib import Path

sys.dont_write_bytecode = True  # No __pycache__ folder beside the art files
sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy
import numpy as np
from mathutils import Matrix, Vector

import character_owner as tools

HEAD, PATTERN = tools.HEAD, tools.BATIK
face_point, lock, mirrored = tools.face_point, tools.lock, tools.mirrored
FACE = {"Eye": "241E1C", "White": "FFFDF7", "Lips": "9A4A3C", "Cheeks": "D98268"}


def legs(m, colour):
    for x in (-1, 1):
        m.tube(mirrored(tools.LEG, x), (.074, .082, .084, .096), colour, 10)


def shoes(m, colour):
    for x in (-1, 1):
        m.egg((x * .096, -.035, .05), (.14, .245, .1), colour, 10, 5)


def arms(m, colour, long):
    """Sleeves to the wrist or to just above the elbow, away from the body."""
    for x in (-1, 1):
        shoulder = [(x * .105, 0, .92), (x * .165, 0, .902), (x * .225, 0, .85)]
        if long:
            m.tube(shoulder + [(x * .278, -.004, .75), (x * .3, -.016, .68), (x * .34, -.043, .545)], (.045, .064, .073, .066, .062, .054), colour, 10)
            m.tube([(x * .335, -.04, .56), (x * .345, -.046, .515)], (.038, .038), "Skin", 8)
        else:
            m.tube(shoulder + [(x * .27, -.003, .765), (x * .276, -.004, .752)], (.05, .07, .08, .08, .06), colour, 10)
            m.tube(mirrored(tools.ARM[1:4], x) + [(x * .343, -.045, .525)], (.05, .05, .05, .045), "Skin", 8)
        m.egg((x * .347, -.048, .495), (.104, .104, .124), "Skin", 8, 6)


def face(m, ears=True):
    """The head, the neck and the ears."""
    m.tube([(0, 0, .93), (0, 0, 1.08)], (.07, .07), "Skin", 10)
    m.head(0)
    for x in (-1, 1) if ears else ():
        m.egg((x * tools.SIZE.x * .49, 0, HEAD.z - .015), (.07, .09, .12), "Skin", 8, 5)


def nose(m, wide, high):
    m.egg(face_point(0, -.05, .012), (wide, .062, high), "Skin", 8, 6)


def smile(m, z, wide, curve):
    m.tube([face_point(wide * t, z + curve * t * t, .003) for t in (-1, -.6, -.2, .2, .6, 1)], (.007, .009, .0095, .0095, .009, .007), "Lips", 5)


def eyebrow(m, x, middle, up, half, slope, thick):
    """A positive slope lifts the outer end."""
    m.tube([face_point(x * (middle - half), up - slope, .005), face_point(x * middle, up + .012, .006), face_point(x * (middle + half), up + slope, .004)],
           (thick, thick * 1.2, thick * .75), "Hair", 6)


def cheeks(m, middle):
    for x in (-1, 1):
        m.egg(face_point(x * middle, -.075, -.006), (.075, .02, .045), "Cheeks", 8, 4)


def cap(m, wide, up, back):
    size = tools.SIZE
    m.egg(HEAD + Vector((0, back, up)), (size.x * wide, size.y * wide, size.z * wide * .98), "Hair", 22, 12)


def wave(m, points, radii):
    """A lock of hair that runs from front to back over the head without twisting."""
    points, rings = tools.smooth(points, 3), []
    radii = [v.x for v in tools.smooth([(size, 0, 0) for size in radii], 3)]
    for i, p in enumerate(points):
        along = points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)]
        out = Vector((0, along.z, -along.y)).normalized()
        rings.append([p + (Vector((math.cos(math.tau * k / 6), 0, 0)) + out * math.sin(math.tau * k / 6) * .75) * radii[i] for k in range(6)])
    m.rings(rings, "Hair")


def pak_rt():
    """The neighbourhood head: a blue shirt with cream dots, combed-back hair and half-rim glasses."""
    m = tools.Model()
    legs(m, "Trousers")
    shoes(m, "Shoes")
    arms(m, "Shirt", False)
    m.turned([(.17, .445), (.225, .475), (.236, .54), (.228, .68), (.204, .82), (.165, .925), (.1, .985)], PATTERN, 16, .84)
    m.turned([(.1, .955), (.094, .992)], "Shirt", 12, .86)
    face(m)
    eye = .09
    for x in (-1, 1):
        m.egg(face_point(x * eye, -.002, -.004), (.06, .03, .046), "Eye", 10, 6)
        m.egg(face_point(x * eye + .01, .012, .011), (.016, .012, .014), "White", 6, 4)
        eyebrow(m, x, eye, .088, .046, -.005, .0125)
        # Glasses with a dark bar on top and thin gold rims below
        m.tube([face_point(x * (eye - .064), .036, .03), face_point(x * eye, .038, .032), face_point(x * (eye + .064), .036, .03)], (.0095,) * 3, "Hair", 5)
        m.tube([face_point(x * (eye + a), b, .03) for a, b in ((-.06, .034), (-.058, -.02), (-.034, -.042), (.032, -.042), (.057, -.02), (.06, .034))], (.006,) * 6, "Gold", 4)
        m.tube([face_point(x * (eye + .062), .036, .03), (x * tools.SIZE.x * .5, -.02, HEAD.z + .03)], (.007, .007), "Hair", 4)
    m.tube([face_point(-.028, .034, .031), face_point(.028, .034, .031)], (.007, .007), "Hair", 4)
    nose(m, .084, .062)
    smile(m, -.142, .055, .012)
    cap(m, 1.05, .06, .05)
    z = HEAD.z
    for i in range(7):  # Combed back in waves
        x = -.15 + i * .05
        drop = x * x * 2.6
        wave(m, [face_point(x, .215 - 3 * x * x, -.01), (x, -.09, z + .325 - drop), (x * .92, .06, z + .345 - drop), (x * .78, .2, z + .28 - drop), (x * .6, .28, z + .13)], (.02, .038, .04, .036, .012))
    return m


def bu_sri():
    """Runs the warung: a red blouse with white flowers, a long brown skirt, short hair and a wide smile."""
    m = tools.Model()
    for x in (-1, 1):
        m.tube([(x * .092, 0, .05), (x * .09, 0, .2)], (.045, .05), "Skin", 8)
    shoes(m, "Shoes")
    # Rings at the knees, so the skirt can move later
    m.turned([(.205, .095), (.243, .105), (.235, .29), (.23, .33), (.2, .5), (.17, .56)], "Skirt", 18, .86)
    arms(m, "Blouse", False)
    m.turned([(.19, .455), (.238, .475), (.25, .54), (.24, .68), (.208, .82), (.165, .925), (.1, .985)], PATTERN, 16, .84)
    face(m)
    for x in (-1, 1):  # Eyes closed in a smile
        m.tube([face_point(x * .1 + a, b, .004) for a, b in ((-.04, -.01), (-.021, .013), (0, .02), (.021, .013), (.04, -.01))], (.007, .0095, .0105, .0095, .007), "Eye", 6)
        eyebrow(m, x, .1, .074, .038, -.003, .0085)
    cheeks(m, .148)
    nose(m, .076, .052)
    m.egg(face_point(0, -.13, -.006), (.094, .03, .056), "Lips", 12, 6)
    m.egg(face_point(0, -.116, .004), (.068, .022, .018), "White", 8, 4)
    cap(m, 1.08, .05, .04)
    side, z = tools.SIZE.x, HEAD.z
    m.egg((0, .075, z - .11), (side * 1.04, .4, .36), "Hair", 18, 8)  # The bob covers the ears and the neck
    for x in (-1, 1):  # Parted in the middle, and just over the ears
        lock(m, [(x * .02, -.13, z + .25), (x * .13, -.19, z + .185), (x * side * .47, -.1, z + .08), (x * side * .52, -.035, z - .05), (x * side * .47, -.025, z - .17)], (.03, .056, .06, .066, .014), 3, 8)
    return m


def sari():
    """Offers to help in the hotel: a pink headscarf, round glasses, a yellow top and green trousers."""
    m = tools.Model()
    legs(m, "Trousers")
    shoes(m, "Shoes")
    arms(m, "Top", True)
    m.turned([(.15, .445), (.19, .47), (.192, .54), (.186, .68), (.178, .82), (.15, .925), (.09, .985)], "Top", 16, .84)
    face(m, False)
    size, eye = tools.SIZE, .09
    for x in (-1, 1):
        m.egg(face_point(x * eye, -.004, -.004), (.06, .03, .076), "Eye", 10, 6)
        m.egg(face_point(x * eye + .011, .014, .011), (.018, .012, .018), "White", 6, 4)
        eyebrow(m, x, eye, .083, .036, -.004, .0075)
        m.tube([face_point(x * eye, -.004, .03) + Vector((math.cos(math.tau * i / 16) * .066, 0, math.sin(math.tau * i / 16) * .066)) for i in range(17)], (.0078,) * 17, "Glasses", 5)
        m.tube([face_point(x * eye, -.004, .03) + Vector((x * .066, 0, .01)), face_point(x * .2, .008, .012)], (.0065, .0065), "Glasses", 4)
    m.tube([face_point(-.026, .008, .032), face_point(.026, .008, .032)], (.007, .007), "Glasses", 4)
    cheeks(m, .135)
    nose(m, .048, .042)
    smile(m, -.128, .05, .024)
    # The scarf leaves the face free, covers the hair, ears and neck, and lies over the shoulders
    middle, scarf = HEAD + Vector((0, .06, .012)), Vector((size.x * 1.2, size.y * 1.2, size.z * 1.16))
    m.egg(middle, scarf, "Scarf", 24, 14)
    edge = []
    for i in range(25):  # A soft edge around the face
        x, z = math.cos(math.tau * i / 24) * .204, math.sin(math.tau * i / 24) * .196 - .004
        depth = math.sqrt(1 - (x / (scarf.x / 2)) ** 2 - ((HEAD.z + z - middle.z) / (scarf.z / 2)) ** 2)
        edge.append((x, min(face_point(x, z).y, middle.y - scarf.y / 2 * depth), HEAD.z + z))
    m.tube(edge, (.021,) * 25, "Scarf", 6)
    m.turned([(.25, .79), (.272, .795), (.26, .86), (.22, .97), (.2, 1.06), (.16, 1.12)], "Scarf", 20, .88, 1, .016)
    return m


def dots(p, q):
    """Cream ovals in rows that skip a step. p and q count the ovals across and the rows up."""
    p = p + .5 * (np.floor(q) % 2)
    return [(((p % 1 - .5) / .185) ** 2 + ((q % 1 - .5) / .27) ** 2 < 1, "Dots")]


def flowers(p, q):
    """White flowers with five petals and a yellow heart, each turned a little differently."""
    row = np.floor(q)
    p = p + .5 * (row % 2)
    x, y = (p % 1 - .5) * 1.0, (q % 1 - .5) * .82
    turn = np.arctan2(y, x) + (np.floor(p) % 8 * 1.3 + row * 2.1)
    far = np.hypot(x, y)
    return [(far < .2 + .085 * np.cos(turn * 5), "White"), (far < .085, "Gold")]


PEOPLE = {
    "Character_PakRT_01": dict(build=pak_rt, taller=1.0, size=(.48, .46, .556), pattern=("Shirt", dots, 10, 7), colours={
        "Skin": "C08A5E", "Hair": "26211F", "Shirt": "3E6C93", "Dots": "EFE3C8", "Trousers": "34302E", "Shoes": "4B3022", "Gold": "EDBE3C"}),
    "Character_BuSri_01": dict(build=bu_sri, taller=.94, size=(.545, .46, .52), pattern=("Blouse", flowers, 8, 5), colours={
        "Skin": "DBA67C", "Hair": "26211F", "Blouse": "C23A3F", "Skirt": "4B3022", "Shoes": "C8553D", "Gold": "EDBE3C"}),
    "Character_Sari_01": dict(build=sari, taller=.95, size=(.48, .46, .494), pattern=None, colours={
        "Skin": "D0986D", "Hair": "4B3022", "Scarf": "E79AA8", "Top": "EDBE3C", "Trousers": "3F7D5E", "Glasses": "C8553D", "Shoes": "4B3022"}),
}


def paint(name, pattern, folder):
    """The picture with one square for each colour, and the pattern of the clothes above them."""
    def rgb(colour):
        code = tools.COLOURS[colour]
        return [int(code[k:k + 2], 16) / 255 for k in (0, 2, 4)]

    size = tools.TEXTURE
    pixels = np.ones((size, size, 4), dtype=np.float32)
    for i, colour in enumerate(tools.COLOURS):
        pixels[:tools.CELL, i * tools.CELL:(i + 1) * tools.CELL, :3] = rgb(colour)
    if pattern:
        base, draw, across, up = pattern
        fine, (low, high) = 3, tools.PATTERN  # Drawn three times as large and then averaged, for soft edges
        y, x = np.mgrid[0:(high - low) * fine, 0:size * fine]
        cloth = np.empty((*x.shape, 3), dtype=np.float32)
        cloth[:] = rgb(base)
        for where, colour in draw(x / (size * fine) * across, y / ((high - low) * fine) * up):
            cloth[where] = rgb(colour)
        pixels[low:high, :, :3] = cloth.reshape(high - low, fine, size, fine, 3).mean((1, 3))
    image = bpy.data.images.new(f"{name}_Palette", size, size)
    image.pixels.foreach_set(pixels.ravel())
    image.filepath_raw = str(folder / f"{name}_Palette.png")
    image.file_format = "PNG"
    image.save()
    return image


def main():
    folder = tools.output_folder(__file__)
    for name, person in PEOPLE.items():
        tools.empty_file()
        tools.COLOURS, tools.SIZE = {**person["colours"], **FACE}, Vector(person["size"])
        model = person["build"]()
        image = paint(name, person["pattern"], folder)
        made = tools.finish(model, name, image)
        made.data.transform(Matrix.Scale(person["taller"], 4))  # After the pattern is in place
        made.data.update()
        tools.save(made, folder)


if __name__ == "__main__":
    main()
