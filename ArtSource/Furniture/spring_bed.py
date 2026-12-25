"""Builds the spring bed (T-32) for Hotel Juragan in Blender 5.3: mattress, pillows, blanket and headboard in one object.

Run it from a terminal:
    blender --background --factory-startup --python spring_bed.py -- OUTPUT_FOLDER
It writes Furniture_SpringBed_01.blend, by default next to this file. It clears the open scene, so start from an empty file.

Metres. The pivot is the middle of the mattress's underside, so it sits on the bed frame of Kamar 1. The headboard is on the +Y side.
"""
import math
import sys
from pathlib import Path

import bpy  # Before bmesh, which only exists once Blender is loaded.
import bmesh
from mathutils import Matrix, Vector

COLOURS = {"Seprai": "F7F4EC", "Emas Lembut": "B98A3A"}  # White bedding, and the colour of the headboard and blanket


def linear(value):
    return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4


def material(name):
    found = bpy.data.materials.get(name)
    if found:
        return found
    made = bpy.data.materials.new(name)
    made.use_nodes = True
    code = COLOURS[name]
    rgb = [linear(int(code[i:i + 2], 16) / 255) for i in (0, 2, 4)]
    shader = next(node for node in made.node_tree.nodes if node.type == "BSDF_PRINCIPLED")
    shader.inputs["Base Color"].default_value = (*rgb, 1)
    shader.inputs["Roughness"].default_value = 0.85
    made.diffuse_color = (*rgb, 1)
    return made


class Part:
    """Collects simple shapes into one object. Coordinates are relative to its pivot, at the middle of its base."""

    def __init__(self, name, *materials):
        self.name = name
        self.materials = materials
        self.mesh = bmesh.new()

    def box(self, at, size, slot=0, bevel=0.0, turn=(0, 0, 0), segments=1):
        """A box standing on "at"."""
        part = bmesh.new()
        bmesh.ops.create_cube(part, size=1)
        bmesh.ops.scale(part, vec=size, verts=part.verts)
        if bevel:
            bmesh.ops.bevel(part, geom=part.edges[:], offset=bevel, segments=segments, profile=0.5, affect="EDGES")
        return self._merge(part, at, size[2] / 2, turn, slot)

    def cushion(self, at, size, slot=0, turn=(0, 0, 0), columns=14, rows=6):
        """A pillow: a rounded box that gets thinner towards its corners."""
        part = bmesh.new()
        bmesh.ops.create_uvsphere(part, u_segments=columns, v_segments=rows, radius=1)
        for vert in part.verts:
            x, y, z = vert.co
            flat = max(math.hypot(x, y), 1e-6)
            square = flat / max(abs(x), abs(y), 1e-6)
            squeeze = 1 + (square - 1) * 0.75
            vert.co = Vector((x * squeeze * size[0] / 2, y * squeeze * size[1] / 2, z * size[2] / 2))
        return self._merge(part, at, size[2] / 2, turn, slot)

    def _merge(self, part, at, lift, turn, slot):
        for face in part.faces:
            face.material_index = slot
        rotation = Matrix.Rotation(math.radians(turn[2]), 4, "Z") @ Matrix.Rotation(math.radians(turn[1]), 4, "Y") @ Matrix.Rotation(math.radians(turn[0]), 4, "X")
        return self._join(part, Matrix.Translation(Vector(at) + Vector((0, 0, lift))) @ rotation)

    def _join(self, part, matrix):
        bmesh.ops.transform(part, matrix=matrix, verts=part.verts)
        copy = bpy.data.meshes.new("part")
        part.to_mesh(copy)
        part.free()
        self.mesh.from_mesh(copy)
        bpy.data.meshes.remove(copy)
        return self

    def place(self):
        bmesh.ops.recalc_face_normals(self.mesh, faces=self.mesh.faces[:])
        data = bpy.data.meshes.new(self.name)
        self.mesh.to_mesh(data)
        self.mesh.free()
        for name in self.materials:
            data.materials.append(material(name))
        item = bpy.data.objects.new(self.name, data)
        bpy.context.scene.collection.objects.link(item)
        for face in data.polygons:
            face.use_smooth = True
        data.set_sharp_from_angle(angle=math.radians(40))
        return item


def build():
    bed = Part("Furniture_SpringBed_01", "Seprai", "Emas Lembut")
    # Two layers: a high mattress with a soft top. With 0.38 metres it is higher than the thick mattress (0.30).
    bed.box((0, 0, 0), (1.48, 2.08, 0.28), 0, 0.05, segments=2).box((0, 0, 0.26), (1.44, 2.04, 0.12), 0, 0.045, segments=2)
    for x in (-0.74, 0.74):  # Piping between the layers
        bed.box((x, 0, 0.13), (0.02, 1.96, 0.03), 1)
    bed.box((0, -1.04, 0.05), (1.36, 0.02, 0.03), 1)
    # The headboard: five soft channels that rise to the middle
    for i, height in enumerate((0.8, 0.93, 1.0, 0.93, 0.8)):
        bed.box((-0.62 + i * 0.31, 1.085, 0), (0.312, 0.1, height), 1, 0.045, segments=2)
    # The blanket hangs over both sides and the foot, with a white fold and two stripes
    bed.box((0, -0.5, 0.11), (1.55, 1.13, 0.31), 1, 0.05, segments=2).box((0, 0.08, 0.345), (1.555, 0.2, 0.085), 0, 0.03)
    for y in (-0.72, -0.62):
        bed.box((0, y, 0.414), (1.43, 0.035, 0.012))
    for x in (-0.36, 0.36):
        bed.cushion((x, 0.76, 0.36), (0.66, 0.44, 0.22), 0, (16, 0, 0))
        bed.cushion((x * 0.62, 0.42, 0.36), (0.4, 0.36, 0.17), 1, (34, 0, 0), 14, 5)
    return bed.place()


def main():
    folder = Path(sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else Path(__file__).parent
    bpy.ops.wm.read_factory_settings(use_empty=True)
    units = bpy.context.scene.unit_settings
    units.system, units.scale_length = "METRIC", 1
    bed = build()
    bed.data.calc_loop_triangles()
    low = min(corner[2] for corner in bed.bound_box)
    print(bed.name, len(bed.data.loop_triangles), "triangles,", len(bed.data.materials), "materials,", [round(v, 3) for v in bed.dimensions], "metres, lowest point", round(low, 3))
    bpy.context.preferences.filepaths.save_version = 0  # No .blend1 copy beside the file.
    bpy.ops.wm.save_as_mainfile(filepath=str(folder.resolve() / f"{bed.name}.blend"))


if __name__ == "__main__":
    main()
