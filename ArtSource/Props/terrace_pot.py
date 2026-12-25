"""The plant pot beside the door of Kamar 1. The pivot is the middle of its base. Used by cozy_doorway.py."""
import math

import bmesh
from mathutils import Matrix, Vector

# Turn in degrees, length, how far it leans out, width.
LEAVES = ((-105, 0.4, 0.72, 0.21), (-45, 0.42, 0.62, 0.22), (15, 0.4, 0.75, 0.2), (80, 0.42, 0.55, 0.21), (145, 0.41, 0.72, 0.22), (205, 0.42, 0.6, 0.21))


def pot(part):
    """Part has two materials: 0 for clay and 1 for leaves."""
    outline = ((0.115, 0), (0.165, 0.07), (0.185, 0.16), (0.15, 0.27), (0.175, 0.285), (0.175, 0.32), (0.14, 0.32), (0.135, 0.29))
    shape, sides = bmesh.new(), 12
    rings = [[shape.verts.new((r * math.cos(math.tau * i / sides), r * math.sin(math.tau * i / sides), z)) for i in range(sides)] for r, z in outline]
    for low, high in zip(rings, rings[1:]):
        for i in range(sides):
            shape.faces.new((low[i], low[(i + 1) % sides], high[(i + 1) % sides], high[i]))
    shape.faces.new(rings[0][::-1])
    shape.faces.new(rings[-1]).material_index = 1  # Moss instead of soil, so two materials are enough.
    part._join(shape, Matrix())
    for turn, length, lean, width in LEAVES:
        leaf(part, turn, length, lean, width)
    return part


def leaf(part, turn, length, lean, width):
    """A stem and a broad blade with a fold in the middle, thick enough to be seen from both sides."""
    shape = bmesh.new()
    widths = (0.05, 0.3, 1.0, 0.85, 0.06)
    rows = []
    for step, part_of_width in enumerate(widths):
        t = step / (len(widths) - 1)
        out = 0.02 + length * lean * (t ** 1.4)
        up = 0.27 + length * (1.02 * t - 0.42 * lean * t * t)
        half = width / 2 * part_of_width
        fold = 0.28 * half
        rows.append([[shape.verts.new((out, side * half, up + abs(side) * fold - lift)) for side in (-1, 0, 1)] for lift in (0, 0.008)])
    for (top, low), (top2, low2) in zip(rows, rows[1:]):
        for i in (0, 1):
            shape.faces.new((top[i], top2[i], top2[i + 1], top[i + 1]))
            shape.faces.new((low[i + 1], low2[i + 1], low2[i], low[i]))
        shape.faces.new((low[0], low2[0], top2[0], top[0]))
        shape.faces.new((top[2], top2[2], low2[2], low[2]))
    for face in shape.faces:
        face.material_index = 1
    part._join(shape, Matrix.Rotation(math.radians(turn), 4, "Z"))
