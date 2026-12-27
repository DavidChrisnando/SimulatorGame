"""Builds two neighbours for Hotel Juragan in Blender 5.3: Bu Tini at the pink house and Mas Ujang at the workshop.

Run it from a terminal, next to character_neighbours.py, whose tools it uses:
    blender --background --factory-startup --python character_street.py -- OUTPUT_FOLDER
For each of them it writes the .blend, the .fbx and the picture with their colours.

Metres. The same size, pivot and direction as Bu Sri. One mesh and one material each, at most 2,500 triangles.
"""
import math
import sys
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy  # First, because it brings mathutils along.
import numpy as np
from mathutils import Vector

import character_neighbours as people

tools = people.tools
HEAD, PATTERN = tools.HEAD, tools.BATIK
face_point = tools.face_point


class Light(tools.Model):
    """The same shapes with fewer sides. Sixteen stay, because the pattern meets at a corner in the middle of the back."""
    SIDES = {24: 16, 22: 14, 20: 16, 18: 12, 10: 8, 8: 6, 6: 5, 5: 4}
    ROWS = {14: 9, 12: 9, 8: 6, 6: 5, 5: 4}

    def egg(self, at, size, colour, sides=10, rows=6):
        super().egg(at, size, colour, self.SIDES.get(sides, sides), self.ROWS.get(rows, rows))

    def turned(self, profile, colour, sides=14, *more):
        super().turned(profile, colour, self.SIDES.get(sides, sides), *more)

    def tube(self, points, radii, colour, sides=8, flat=1.0):
        super().tube(points, radii, colour, self.SIDES.get(sides, sides), flat)


def bu_tini():
    """A grandmother: a purple house dress with cream leaves, grey hair in a low bun and gold earrings."""
    m = Light()
    for x in (-1, 1):
        m.tube([(x * .092, 0, .05), (x * .09, 0, .3)], (.045, .052), "Skin", 8)
    people.shoes(m, "Shoes")
    people.arms(m, "Dress", False)
    # A wide house dress (daster) to the shins, with rings at the knees
    m.turned([(.24, .215), (.268, .22), (.262, .29), (.258, .34), (.25, .5), (.243, .64), (.212, .81), (.165, .925), (.1, .985)], PATTERN, 16, .84)
    m.turned([(.25, .2), (.278, .2), (.274, .232), (.25, .232)], "Leaves", 16, .84)
    people.face(m)
    side, z = tools.SIZE.x, HEAD.z
    for x in (-1, 1):
        m.egg(face_point(x * .095, -.004, -.004), (.052, .03, .058), "Eye", 10, 6)
        m.egg(face_point(x * .095 + .01, .01, .011), (.016, .012, .016), "White", 6, 4)
        people.eyebrow(m, x, .097, .078, .036, -.01, .008)
        m.tube([face_point(x * a, b, .002) for a, b in ((.142, .012), (.163, .02), (.18, .032))], (.004, .005, .003), "Lines", 5)  # Laughter lines
        m.egg((x * (side * .5 + .014), -.012, z - .095), (.036, .036, .046), "Gold", 6, 4)
    people.cheeks(m, .148)
    people.nose(m, .07, .05)
    people.smile(m, -.128, .068, .03)
    m.egg(HEAD + Vector((0, .05, .055)), (side * 1.05, tools.SIZE.y * 1.06, tools.SIZE.z * 1.03), "Hair", 20, 12)
    for x in (-1, 1):  # Combed back from a parting at one side
        start = -.05
        tools.lock(m, [(start + x * .012, -.1, z + .255), (start * .5 + x * .1, -.178, z + .19), (x * .2, -.14, z + .11), (x * side * .5, -.03, z + .05), (x * .19, .16, z + .0)], (.02, .046, .05, .045, .03), 2, 8)
    bun = Vector((0, .295, z - .05))
    m.egg(bun, (.23, .18, .21), "Hair", 10, 8)
    m.tube([bun + Vector((-.15, .03, .07)), bun + Vector((.15, .045, -.05))], (.011, .009), "Shoes", 6)
    return m


def mas_ujang():
    """The mechanic: an orange shirt with a dark stripe, a red cloth over his shoulder, spiky hair and oil on his hands."""
    m = Light()
    people.legs(m, "Trousers")
    for x in (-1, 1):  # Sandals
        m.egg((x * .096, -.035, .035), (.14, .245, .06), "Sandals", 10, 5)
        m.egg((x * .096, -.045, .065), (.1, .19, .06), "Skin", 8, 5)
        m.tube([(x * .096 - .06, -.06, .06), (x * .096, -.075, .1), (x * .096 + .06, -.06, .06)], (.014, .017, .014), "Sandals", 5)
        m.tube([(x * .285, -.01, .73), (x * .3, -.016, .68)], (.052, .052), "Skin", 8)
    people.arms(m, "Shirt", False)
    m.turned([(.17, .445), (.205, .47), (.208, .54), (.202, .68), (.196, .82), (.165, .925), (.1, .985)], PATTERN, 16, .84)
    m.turned([(.1, .955), (.094, .992)], "Trousers", 12, .86)
    for x in (-1, 1):  # Oil: a dark glove-like stain on the fingers and a smudge on the arm
        m.egg((x * .348, -.052, .468), (.1, .1, .08), "Oil", 8, 6)
        m.egg((x * .322, -.075, .6), (.036, .04, .05), "Oil", 6, 5)
    # A cloth over the left shoulder
    m.tube([(.115, -.185, .68), (.12, -.185, .78), (.125, -.15, .905), (.13, -.02, .965), (.13, .13, .92), (.125, .185, .8), (.12, .19, .7)], (.05, .052, .055, .058, .055, .052, .05), "Cloth", 6, .3)
    people.face(m)
    eye = .09
    for x in (-1, 1):
        m.egg(face_point(x * eye, -.002, -.004), (.056, .03, .066), "Eye", 10, 6)
        m.egg(face_point(x * eye + .01, .014, .011), (.017, .012, .016), "White", 6, 4)
        people.eyebrow(m, x, eye, .088, .044, .004, .0125)
    people.nose(m, .068, .054)
    # A wide grin
    m.egg(face_point(0, -.128, -.008), (.116, .03, .056), "Lips", 10, 5)
    m.egg(face_point(0, -.114, .003), (.09, .022, .022), "White", 8, 4)
    m.egg(face_point(0, -.206, -.012), (.05, .036, .04), "Hair", 6, 5)  # A small beard on the chin
    m.egg(face_point(.165, -.075, -.006), (.06, .016, .03), "Oil", 6, 4)
    people.cap(m, 1.04, .06, .05)
    z = HEAD.z
    for x, lean, tall in ((-.17, -.05, .06), (-.09, -.03, .095), (-.005, .015, .11), (.08, .03, .095), (.165, .05, .06)):  # Spikes, brushed up
        m.tube([(x, -.13, z + .19 - x * x * 2), (x + lean * .4, -.165, z + .235 + tall * .4 - x * x * 2), (x + lean, -.13, z + .25 + tall - x * x * 2)], (.062, .05, .008), "Hair", 6)
    for x, lean, tall in ((-.12, -.03, .05), (0, 0, .07), (.12, .03, .05)):
        m.tube([(x, .0, z + .23 - x * x * 2), (x + lean, -.01, z + .27 + tall - x * x * 2)], (.075, .012), "Hair", 6)
    return m


def leaves(p, q):
    """Cream leaves in pairs, in rows that skip a step."""
    p = p + .5 * (np.floor(q) % 2)
    x, y = p % 1 - .5, q % 1 - .5
    found = np.zeros_like(x, dtype=bool)
    for side in (-1, 1):
        a = side * .75
        u, v = (x - side * .15) * np.cos(a) - y * np.sin(a), (x - side * .15) * np.sin(a) + y * np.cos(a)
        found |= (np.abs(v) < .3) & (np.abs(u) < .13 * (1 - (v / .3) ** 2))
    return [(found, "Leaves"), (np.hypot(x, (y + .24) * .9) < .06, "Gold")]


def stripe(p, q):
    """One wide stripe across the chest, and oil lower down."""
    return [((q > .56) & (q < .74), "Trousers"), (((p - .8) / .05) ** 2 + ((q - .25) / .09) ** 2 < 1, "Oil"), (((p - .855) / .025) ** 2 + ((q - .37) / .04) ** 2 < 1, "Oil")]


PEOPLE = {
    "Character_BuTini_01": dict(build=bu_tini, taller=.92, size=(.52, .46, .51), pattern=("Dress", leaves, 8, 7), colours={
        "Skin": "CE9A70", "Hair": "B9B4AE", "Dress": "8A5A9E", "Leaves": "F1E3C2", "Shoes": "7A4A35", "Gold": "EDBE3C", "Lines": "A97650"}),
    "Character_MasUjang_01": dict(build=mas_ujang, taller=1.0, size=(.48, .46, .53), pattern=("Shirt", stripe, 1, 1), colours={
        "Skin": "B98157", "Hair": "26211F", "Shirt": "E8853A", "Trousers": "3D4A5C", "Sandals": "4B3022", "Cloth": "C23A3F", "Oil": "3A3431"}),
}

if __name__ == "__main__":
    people.PEOPLE = PEOPLE
    people.main()
