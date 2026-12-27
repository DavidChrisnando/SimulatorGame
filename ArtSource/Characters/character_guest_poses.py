"""Builds Mas Bagus for the room of a guest: Character_Guest_01_Sit, Character_Guest_01_Sleep and Character_Guest_01_Room.

Run it next to character_guest.py and character_owner.py:
    blender --background --factory-startup --python character_guest_poses.py -- OUTPUT_FOLDER
Both use the same picture as Character_Guest_01, so all jacket colours work. None carries the backpack.

Sit: the origin is the middle of the seat, and the face looks along -Y, like the standing guest. Eight guests can sit at once, so
these are lighter: round shapes have fewer sides, and what nobody can see is left out.
Sleep: on his back under a blanket. The origin is under the middle of the head, on the pillow. The head points to -Y.
Room: standing, with the origin between the feet, like the standing guest.
"""
import importlib
import math
import sys
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
import bpy
import bmesh
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree

# With the word "woman" after the folder, the same poses for Mbak Nia: Character_Guest_02_Sit and so on.
guest = importlib.import_module("character_guest_woman" if "woman" in sys.argv else "character_guest")

tools = guest.tools
SEAT = .355
BACK_OF_HEAD = .27
MATTRESS = .46


def without(m, *colours):
    """Removes the parts in these colours."""
    unwanted = [list(tools.COLOURS).index(colour) for colour in colours]
    bmesh.ops.delete(m.mesh, geom=[f for f in m.mesh.faces if f[m.colour] in unwanted], context="FACES")


class LightModel(tools.Model):
    """The same shapes with fewer sides and rings. Tubes keep all their rings, so joints stay where they are, and the clothes round the body stay as they were."""
    SIDES = {24: 14, 20: 14, 16: 12, 14: 10, 12: 10, 10: 8, 8: 6, 6: 5, 5: 4}
    ROWS = {12: 8, 10: 7, 8: 6, 6: 5, 5: 4}

    def egg(self, at, size, colour, sides=10, rows=6):
        super().egg(at, size, colour, self.SIDES.get(sides, sides), self.ROWS.get(rows, rows))

    def tube(self, points, radii, colour, sides=8, flat=1.0):
        super().tube(points, radii, colour, self.SIDES.get(sides, sides), flat)


def leave_out_hidden(m, directions=200):
    """Removes the faces that can't be seen from any side, such as those inside the clothes and under the hair."""
    bmesh.ops.triangulate(m.mesh, faces=m.mesh.faces)  # A bent face would hide itself.
    bmesh.ops.recalc_face_normals(m.mesh, faces=m.mesh.faces)
    m.mesh.faces.ensure_lookup_table()
    tree, ways, hidden = BVHTree.FromBMesh(m.mesh), [], []
    for i in range(directions):  # Spread evenly over a ball
        z, a = 1 - 2 * (i + .5) / directions, i * 2.39996
        ways.append(Vector((math.cos(a) * math.sqrt(1 - z * z), math.sin(a) * math.sqrt(1 - z * z), z)))
    for face in m.mesh.faces:
        a, b, c = (v.co for v in face.verts)
        points = [(a * i + b * k + c * (7 - i - k)) / 7 for i in (.1, 1, 2, 3, 4, 5, 6) for k in (.1, 1, 2, 3, 4, 5, 6) if i + k < 7]
        # Both sides, because Blender can turn a face the wrong way where a shape crosses itself, as in the shoulder
        if not any(tree.ray_cast(p + up * .0002, way)[0] is None for up in (face.normal, -face.normal) for way in ways if way.dot(up) > .02 for p in points):
            hidden.append(face)
    bmesh.ops.delete(m.mesh, geom=hidden, context="FACES")


def body(kind=tools.Model):
    m = kind()
    guest.clothes(m)
    without(m, "Pack", "Pack Dark", "Straps", "Gold")
    return m


def standing():
    m = body()
    guest.head(m)
    guest.curls(m)
    return m


def leg(m, points, radii, sides=10):
    """A bent trouser leg. Every ring keeps the same side along X, so the knee doesn't twist."""
    points, rings = [Vector(p) for p in points], []
    for i, p in enumerate(points):
        along = (points[min(i + 1, len(points) - 1)] - points[max(i - 1, 0)]).normalized()
        front = along.cross(Vector((1, 0, 0))).normalized()
        rings.append([p + (Vector((1, 0, 0)) * math.cos(math.tau * k / sides) + front * math.sin(math.tau * k / sides)) * radii[i] for k in range(sides)])
    m.rings(rings, "Trousers")


def arms(m):
    """The separate parts at the sides: sleeves, cuffs and hands, each as a list of points."""
    waiting, found = set(m.mesh.verts), []
    while waiting:
        part, edge = set(), [waiting.pop()]
        while edge:
            vert = edge.pop()
            part.add(vert)
            edge += [other for link in vert.link_edges for other in [link.other_vert(vert)] if other in waiting]
            waiting -= set(edge)
        if abs(sum(v.co.x for v in part) / len(part)) > .2:
            found.append(list(part))
    return found


def arms_forward(m):
    """Turns both arms at the shoulder, so the hands can hold a newspaper."""
    shoulder = Vector((0, 0, .885))
    for vert in (v for part in arms(m) for v in part):
        # The top of the sleeve stays in the shoulder, and the hands come together a little.
        share = max(0, min(1, (.93 - vert.co.z) / .1))
        vert.co = shoulder + Matrix.Rotation(math.radians(-62) * share, 3, "X") @ (vert.co - shoulder)
        vert.co.x -= math.copysign(.1, vert.co.x) * max(0, min(1, (-.05 - vert.co.y) / .3))


def sitting():
    m = body(LightModel)
    without(m, "Trousers", "Shoes")
    for x in (-1, 1):
        leg(m, [(x * .085, .05, .455), (x * .095, -.1, .452), (x * .1, -.2, .447), (x * .1, -.255, .425), (x * .1, -.28, .375), (x * .1, -.282, .3), (x * .1, -.275, .215)],
            (.1, .097, .093, .092, .088, .08, .078), 8)
        m.egg((x * .1, -.305, .225), (.145, .255, .1), "Shoes", 10, 5)
    arms_forward(m)
    guest.head(m)
    guest.curls(m)
    leave_out_hidden(m)
    return m


def lower(z):
    """The head lies high on the pillow, and the body slopes down from the neck to the mattress."""
    return .2 * max(0, min(1, (.95 - z) / .4))


def sleeping():
    m = body()
    without(m, "Trousers", "Shoes")
    bmesh.ops.delete(m.mesh, geom=[v for part in arms(m) for v in part], context="VERTS")  # Under the blanket
    for vert in m.mesh.verts:
        # Flatter than when he stands, so the blanket can lie low
        flat = .5 * max(0, min(1, (.97 - vert.co.z) / .1))
        vert.co.y += (.16 - vert.co.y) * flat + lower(vert.co.z)
    guest.head(m)
    without(m, "Eye", "White")
    for x in (-1, 1):  # Closed eyes
        m.tube([tools.face_point(x * .084 + .034 * t, .002 - .016 * (1 - t * t), .004) for t in (-1, -.5, 0, .5, 1)], (.004, .0065, .0075, .0065, .004), "Eye", 5)
    guest.curls(m)
    # A pillow of his own, because the first two mattresses have none
    m.egg((0, .345, tools.HEAD.z + .02), (.78, .22, .5), "White", 12, 8)
    rings = []
    for z, wide, high in ((-.1, .22, .03), (-.08, .32, .1), (-.02, .38, .15), (.1, .4, .175), (.35, .41, .2), (.52, .42, .4), (.7, .42, .45), (.84, .4, .48)):
        # From the mattress up to "high", in a soft curve. The edge lies a little outside the body.
        curve = [math.pi * i / 12 for i in range(13)]
        rings.append([Vector((wide * math.cos(a), MATTRESS - .03 - high * math.sin(a) ** .8, z)) for a in curve]
                     + [Vector((-wide - .03, MATTRESS, z)), Vector((wide + .03, MATTRESS, z))])
    m.rings(rings, "Shirt")
    fold = [[Vector((p.x * s, MATTRESS + (p.y - MATTRESS) * s, z)) for p in rings[-1]] for z, s in ((.77, 1.03), (.78, 1.06), (.86, 1.06), (.87, 1.03))]
    m.rings(fold, "White")
    return m


def main():
    folder = tools.output_folder(__file__)
    lie_down = Matrix(((-1, 0, 0, 0), (0, 0, -1, 0), (0, -1, 0, 0), (0, 0, 0, 1)))
    head = Vector((0, BACK_OF_HEAD, tools.HEAD.z))
    for pose, build, place in (("Sit", sitting, Matrix.Translation((0, 0, -SEAT))), ("Sleep", sleeping, lie_down @ Matrix.Translation(-head)), ("Room", standing, None)):
        tools.empty_file()
        image = guest.paint(folder)
        m = build()
        low = min(v.co.z for v in m.mesh.verts)
        model = tools.finish(m, f"{guest.NAME}_{pose}", image)  # Puts the lowest point on the ground.
        if place is None:
            place = Matrix.Translation((0, 0, -low))
        size = Matrix.Scale(guest.TALLER, 4)
        model.data.transform(size @ place @ Matrix.Translation((0, 0, low)) @ Matrix.Scale(1 / tools.SCALE, 4))
        model.data.calc_loop_triangles()
        print("POSE", model.name, len(model.data.loop_triangles), [round(v, 3) for v in model.dimensions])
        bpy.ops.wm.save_as_mainfile(filepath=str(folder / f"{model.name}.blend"))


if __name__ == "__main__":
    main()
