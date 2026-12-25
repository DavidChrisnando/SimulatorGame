"""Builds the two people the player can hire in Hotel Juragan, in Blender 5.3: Dimas and Pak Joko.
Dimas has two looks: a batik shirt (Character_Dimas_01), and a hotel uniform as a later upgrade (Character_Dimas_02).

Run it from a terminal, next to character_owner.py and character_neighbours.py, whose tools it uses:
    blender --background --factory-startup --python character_staff.py -- OUTPUT_FOLDER
For each look it writes the .blend, the .fbx and the picture with their colours, by default next to this file.

Metres. The feet are at the origin and the face looks along -Y (Numpad 1). One mesh and one material each. No bones yet.
Feet, knees, elbows and hands are in the same places as on the owner, before each person gets their own height.
The waistcoat, the straps and the batik are in the picture, so they add no triangles.
"""
import math
import sys
from pathlib import Path

sys.dont_write_bytecode = True  # No __pycache__ folder beside the art files
sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy
import numpy as np
from mathutils import Matrix, Vector

import character_neighbours as people
import character_owner as tools

HEAD, PATTERN, SLEEVE = tools.HEAD, tools.BATIK, tools.SLEEVE
face_point, lock = tools.face_point, tools.lock


def torso(m, wide=1.0, belly=0.0):
    m.turned([(.17 * wide, .445), (.2 * wide + belly, .475), (.203 * wide + belly, .54), (.198 * wide + belly * .8, .68), (.192 * wide, .82), (.158 * wide, .925), (.1, .985)], PATTERN, 16, .84)


def eyes(m, middle, wide, high):
    for x in (-1, 1):
        m.egg(face_point(x * middle, 0, -.004), (wide, .03, high), "Eye", 10, 6)
        m.egg(face_point(x * middle + .011, high * .24, .011), (.018, .012, .018), "White", 6, 4)


def side_parting(m):
    """Neat hair, combed to one side."""
    z = HEAD.z
    people.cap(m, 1.05, .055, .045)
    lock(m, [(.13, -.1, z + .25), (.03, -.2, z + .2), (-.11, -.19, z + .15), (-.215, -.09, z + .08)], (.03, .06, .056, .014), 3, 8)
    lock(m, [(.12, -.09, z + .255), (.175, -.15, z + .17), (.225, -.07, z + .08)], (.03, .05, .014), 3, 8)


def tool_belt(m, wide, belly):
    r = .2 * wide + belly
    m.turned([(r + .004, .475), (r + .018, .48), (r + .018, .53), (r + .004, .535)], "Belt", 16, .84)
    m.egg((0, -(r + .018) * .84, .505), (.07, .025, .055), "Metal", 8, 4)
    for x in (-1, 1):  # Pouches on the hips
        m.rings([[Vector((x * (r + .03) + a * .035 * s, .03 + b * .07 * s, z)) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for z, s in ((.4, .8), (.43, 1), (.52, 1))], "Belt")
    back = (r + .03) * .84
    # A hammer and a wrench at the back, where the player sees them
    m.tube([(.1, back, .4), (.1, back, .6)], (.014, .014), "Handle", 6)
    m.tube([(.05, back, .615), (.155, back, .615)], (.024, .024), "Metal", 6)
    m.tube([(-.1, back, .42), (-.1, back, .6)], (.013, .015), "Metal", 6)
    for x in (-.03, .03):
        m.tube([(-.1, back, .59), (-.1 + x, back, .615), (-.1 + x * .9, back, .65)], (.014, .016, .01), "Metal", 5)


def moustache(m):
    for x in (-1, 1):
        m.tube([face_point(x * .004, -.092, .012), face_point(x * .045, -.092, .014), face_point(x * .085, -.112, .006)], (.018, .02, .006), "Hair", 6)


# What the picture shows on the body. x is the distance from the front in metres, or from the back, and z is the height.

def waistcoat(x, z, back):
    """A waistcoat over a white shirt, with gold buttons."""
    neck = ~back & (np.abs(x) < (z - .68) * .42)
    button = np.zeros_like(back)
    for at in (.53, .59, .65):
        button |= ~back & (np.hypot(x, z - at) < .0125)
    return [(neck, "White"), (~back & (np.abs(x) < .0025) & (z < .68), "Dark"), (button, "Gold"), (z < .472, "Gold"),
            (~back & (np.abs(x - .1) < .034) & (np.abs(z - .775) < .012), "Gold"), (back & (np.abs(z - .6) < .014), "Dark")]


def batik_shirt(x, z, back):
    """A batik shirt with kawung flowers. The same pattern is on the sleeves."""
    p, q = x / .093 % 1 - .5, z / .1 % 1 - .5
    a, b = (np.abs(p) + np.abs(q)) / math.sqrt(2), (np.abs(p) - np.abs(q)) / math.sqrt(2)
    return [(((a - .34) / .25) ** 2 + (b / .125) ** 2 < 1, "Gold"), (p ** 2 + q ** 2 < .008, "White")]


def overalls(x, z, back):
    """Overalls with a bib and two straps, over a work shirt."""
    bib = (np.abs(x) < .105) & (z < .84)
    strap = np.abs(np.abs(x) - (.085 + (z - .84) * .1)) < .021
    pocket = ~back & (np.abs(x) < .055) & (z > .7) & (z < .775)
    return [((z < .69) | bib | strap, "Overalls"), (pocket, "Dark"), (~back & (np.hypot(np.abs(x) - .085, z - .825) < .014), "Gold")]


def dimas_uniform():
    """The later upgrade: a waistcoat, a bow tie and a bellboy cap."""
    m = tools.Model()
    people.legs(m, "Trousers")
    people.shoes(m, "Shoes")
    people.arms(m, "White", True)
    torso(m)
    people.face(m)
    eyes(m, .09, .058, .074)
    for x in (-1, 1):
        people.eyebrow(m, x, .09, .078, .04, -.003, .0095)
        m.egg((x * .038, -.142, .925), (.075, .035, .055), "Coral", 8, 5)  # Bow tie
    m.egg((0, -.152, .925), (.028, .03, .032), "Coral", 6, 4)
    people.nose(m, .06, .05)
    people.smile(m, -.13, .066, .028)
    side_parting(m)
    # A round bellboy cap with a gold band
    z = HEAD.z
    m.turned([(.166, z + .215), (.176, z + .22), (.18, z + .25)], "Gold", 18, 1, 1, .035)
    m.turned([(.172, z + .245), (.178, z + .25), (.182, z + .33), (.165, z + .345)], "Uniform", 18, 1, 1, .035)
    m.egg((0, .035, z + .35), (.045, .045, .035), "Gold", 8, 4)
    return m


def dimas_batik():
    """How the player first hires him: tidy, in a batik shirt with a name badge."""
    m = tools.Model()
    people.legs(m, "Trousers")
    people.shoes(m, "Shoes")
    people.arms(m, SLEEVE, False)
    torso(m)
    # The strip with the buttons, and a white name badge
    strip = ((.166, .455), (.2, .475), (.203, .54), (.198, .68), (.192, .82), (.158, .925))
    m.rings([[Vector((x, -r * .84 + y, z)) for x, y in ((-.017, .01), (.017, .01), (.017, -.006), (-.017, -.006))] for r, z in strip], "Dark")
    m.rings([[Vector((.1 + x, -.143 + y, z)) for x, y in ((-.036, .02), (.036, .035), (.036, .01), (-.036, -.008))] for z in (.745, .785)], "White")
    for x in (-1, 1):
        m.tube([(x * .085, -.01, .985), (x * .075, -.09, .965), (x * .02, -.145, .905)], (.022, .032, .012), "Uniform", 6, .6)
    people.face(m)
    eyes(m, .09, .058, .074)
    for x in (-1, 1):
        people.eyebrow(m, x, .09, .078, .04, -.003, .0095)
    people.nose(m, .06, .05)
    people.smile(m, -.13, .066, .028)
    side_parting(m)
    return m


def pak_joko():
    """The technician: overalls, a work cap and a tool belt."""
    m = tools.Model()
    people.legs(m, "Trousers")
    people.shoes(m, "Shoes")
    people.arms(m, "Shirt", False)
    torso(m, 1.08, .012)
    tool_belt(m, 1.08, .012)
    people.face(m)
    eyes(m, .092, .054, .062)
    for x in (-1, 1):
        people.eyebrow(m, x, .092, .076, .044, -.004, .0135)
    people.nose(m, .084, .068)
    moustache(m)
    people.smile(m, -.158, .046, .024)
    people.cap(m, 1.025, .035, .05)
    z = HEAD.z + .02  # A work cap
    m.turned([(.255, z + .1), (.263, z + .105), (.26, z + .18), (.215, z + .27), (.12, z + .315), (.03, z + .322)], "Shirt", 20, .97, 1, .03)
    m.egg((0, -.255, z + .115), (.34, .26, .035), "Shirt", 14, 4)
    m.egg((0, .03, z + .325), (.04, .04, .025), "Overalls", 6, 4)
    return m


DIMAS = {"Skin": "D0986D", "Hair": "26211F", "Uniform": "2F8F8A", "Dark": "1F6663", "Gold": "F0C64A", "Coral": "F2705B", "Trousers": "2C3148", "Shoes": "4B3022"}
JOKO = {"Skin": "B9855A", "Hair": "8D8983", "Belt": "6A4128", "Handle": "C98F4E", "Metal": "B9BEC4", "Gold": "F0C64A", "Shoes": "4B3022"}
PEOPLE = {
    "Character_Dimas_01": dict(build=dimas_batik, taller=1.02, size=(.485, .46, .53), pattern=("Uniform", batik_shirt), colours=DIMAS),
    "Character_Dimas_02": dict(build=dimas_uniform, taller=1.02, size=(.485, .46, .53), pattern=("Uniform", waistcoat), colours=DIMAS),
    "Character_PakJoko_01": dict(build=pak_joko, taller=1.0, size=(.51, .46, .53), pattern=("Shirt", overalls), colours={
        **JOKO, "Shirt": "E9A23B", "Overalls": "35507A", "Trousers": "35507A", "Dark": "28405F"}),
}


def on_body(draw):
    """Turns the picture's coordinates into metres on the body."""
    def drawn(p, q):
        x, z = (p - .5) * 1.3, .33 + q * .66
        back = np.abs(x) > .325
        return draw(np.where(back, x - np.sign(x) * .65, x), z, back)
    return drawn


def main():
    folder = tools.output_folder(__file__)
    for name, person in PEOPLE.items():
        tools.empty_file()
        tools.COLOURS, tools.SIZE = {**person["colours"], **people.FACE}, Vector(person["size"])
        model = person["build"]()
        base, draw = person["pattern"]
        image = people.paint(name, (base, on_body(draw), 1, 1), folder)
        made = tools.finish(model, name, image)
        made.data.transform(Matrix.Scale(person["taller"], 4))  # After the pattern is in place
        made.data.update()
        tools.save(made, folder)


if __name__ == "__main__":
    main()
