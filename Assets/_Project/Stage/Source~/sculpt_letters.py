"""Sculpts the clay letters, the ball they are made from, the lump of a button and the string round it. Exports SM_Letters.fbx.
Look: docs/art/clay-lettering.md, variant A. Outlines: Rubik Black, SIL OFL 1.1, from Assets/_Project/Fonts.

blender -b --factory-startup -P sculpt_letters.py -- <path of the fbx> [<path of a picture to check>]

Names: "L 0041" is the letter with this code, "B 0041" the dark plate behind it, then "Ball", "Lump", "String".
One unit is the size of the font; for Lump and String it is the height of the button. Zero is the middle of the capitals, of the
advance and, in depth, the surface the letter sticks to. The letters stand straight: the game leans them.
"""
import bpy, math, random, sys, os
import numpy as np
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
FONT = os.environ.get("RUBIK", os.path.join(HERE, "..", "..", "Fonts", "Rubik-Black.ttf"))
RUSSIAN = "".join(chr(c) for c in range(0x410, 0x450)) + "Ёё"
LATIN = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
NUMBERS = "0123456789.,%"
CHARACTERS = RUSSIAN + LATIN + NUMBERS + "/?!-–':"
# The result label is the only one with a dark plate.
PLATES = NUMBERS + "точноfair"
# Depth of the straight part, rounding, how much the outline shrinks before it is rounded; smoothing and dents.
EXTRUDE, ROUND, SHRINK, PASSES, DENT = 0.075, 0.085, -0.076, 16, 0.055
VOXEL = 0.016
# The shader wants the numbers of the colour as they are written. The light of the game is cooler and brighter than that of the mock-ups, so
# the cream is warmer here: on the screen it comes out as the agreed #F3DFB4.
CREAM, INK = [[int(c[i:i + 2], 16) / 255 for i in (1, 3, 5)] for c in ("#FFDF9C", "#2A1A24")]


def curve_size(font):
    """Blender's own unit against the size of the font: a capital of Rubik is 0.7 high."""
    low, high = bounds(font, "Н")
    return 0.7 / (high.y - low.y)


def bounds(font, text):
    data = bpy.data.curves.new("t", "FONT")
    data.font, data.body = font, text
    thing = bpy.data.objects.new("t", data)
    bpy.context.collection.objects.link(thing)
    bpy.context.view_layer.update()
    low, high = Vector(thing.bound_box[0]), Vector(thing.bound_box[6])
    bpy.data.objects.remove(thing)
    return low, high


def advance(font, c):
    low, high = bounds(font, "Н" + c + "Н")
    low2, high2 = bounds(font, "НН")
    return (high.x - low.x) - (high2.x - low2.x)


def apply(thing, name, voxel, passes, dent, size, seed, keep):
    """A lump out of a rough shape: one skin, smoothed, dented, with few triangles."""
    bpy.ops.object.select_all(action="DESELECT")
    thing.select_set(True)
    bpy.context.view_layer.objects.active = thing
    if thing.type != "MESH":
        bpy.ops.object.convert(target="MESH")
        thing = bpy.context.object
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    m = thing.modifiers.new("r", "REMESH")
    m.mode, m.voxel_size = "VOXEL", voxel
    if passes:
        m = thing.modifiers.new("s", "SMOOTH")
        m.factor, m.iterations = 0.5, passes
    if dent:
        clouds = bpy.data.textures.new("d", "CLOUDS")
        clouds.noise_scale, clouds.noise_depth = 0.30 * size, 1
        place = bpy.data.objects.new("e", None)
        place.location = (seed * 3.7, seed * 1.3, seed * 2.1)
        bpy.context.collection.objects.link(place)
        m = thing.modifiers.new("d", "DISPLACE")
        m.texture, m.texture_coords, m.texture_coords_object, m.strength, m.mid_level = clouds, "OBJECT", place, dent * size, 0.5
    bpy.context.view_layer.update()
    mesh = bpy.data.meshes.new_from_object(thing.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(thing)
    # The back is never seen.
    import bmesh
    b = bmesh.new()
    b.from_mesh(mesh)
    low = min(v.co.z for v in b.verts)
    bmesh.ops.delete(b, geom=[f for f in b.faces if f.normal.z < -0.75 and f.calc_center_median().z < low + 0.12 * size], context="FACES")
    b.to_mesh(mesh)
    b.free()
    thing = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(thing)
    bpy.context.view_layer.objects.active = thing
    thing.select_set(True)
    m = thing.modifiers.new("q", "DECIMATE")
    m.ratio = keep
    bpy.ops.object.modifier_apply(modifier="q")
    thing.data.polygons.foreach_set("use_smooth", np.ones(len(thing.data.polygons), bool))
    return thing


def letter(font, unit, c, seed):
    data = bpy.data.curves.new("g", "FONT")
    data.font, data.body, data.resolution_u = font, c, 8
    data.offset, data.extrude, data.bevel_depth, data.bevel_resolution = SHRINK / unit, EXTRUDE / unit, ROUND / unit, 5
    thing = bpy.data.objects.new("g", data)
    bpy.context.collection.objects.link(thing)
    thing.scale = (unit,) * 3
    thing.location = (-advance(font, c) * unit / 2, -0.35, (EXTRUDE + ROUND) * 0.8)
    return apply(thing, "L %04X" % ord(c), VOXEL, PASSES, DENT, 1.0, seed, 0.15 if c in NUMBERS else 0.11)


def plate(font, unit, c, seed, grow):
    data = bpy.data.curves.new("g", "FONT")
    data.font, data.body, data.resolution_u = font, c, 6
    data.offset, data.extrude, data.bevel_depth, data.bevel_resolution = grow / unit, 0.03 / unit, 0.02 / unit, 2
    thing = bpy.data.objects.new("g", data)
    bpy.context.collection.objects.link(thing)
    thing.scale = (unit,) * 3
    thing.location = (-advance(font, c) * unit / 2, -0.35, -0.05)
    return apply(thing, "B %04X" % ord(c), VOXEL, 0, 0, 1.0, seed, 0.07)


def rounded(w, h, r, wobble, seed, n=6):
    """A rectangle with round corners, as uneven as a hand makes it."""
    rng, points = random.Random(seed), []
    for side in (1, -1):
        for corner in (-1, 1):
            for i in range(n):
                a = math.radians(90 * (i / (n - 1) + (corner - 1) / 2) + (0 if side > 0 else 180))
                points.append((side * (w / 2 - r) + r * math.cos(a), side * corner * (h / 2 - r) + r * math.sin(a)))
        steps = int((w - 2 * r) / 0.5)
        for i in range(1, steps):
            points.append((side * (w / 2 - r) * (1 - 2 * i / steps), side * h / 2))
    return [(x + rng.uniform(-wobble, wobble), y + rng.uniform(-wobble, wobble)) for x, y in points]


WIDTH = 4.8  # of the button in its heights; the game stretches the middle


def lump():
    data = bpy.data.curves.new("s", "CURVE")
    data.dimensions = "2D"
    line = data.splines.new("POLY")
    points = rounded(WIDTH, 1.0, 0.4, 0.016, 3)
    line.points.add(len(points) - 1)
    for p, (x, y) in zip(line.points, points):
        p.co = (x, y, 0, 1)
    line.use_cyclic_u, data.fill_mode = True, "BOTH"
    thick, edge = 0.58, 0.26
    data.extrude, data.bevel_depth, data.offset, data.bevel_resolution = thick / 2 - edge, edge, -edge, 5
    thing = bpy.data.objects.new("s", data)
    bpy.context.collection.objects.link(thing)
    thing.location.z = thick / 2
    return apply(thing, "Lump", 0.022, 12, 0.045, 1.0, 3, 0.14)


def string():
    data = bpy.data.curves.new("r", "CURVE")
    data.dimensions, data.twist_mode = "3D", "Z_UP"
    line = data.splines.new("POLY")
    points = rounded(WIDTH + 0.28, 1.28, 0.52, 0.012, 8, 9)
    line.points.add(len(points) - 1)
    rng = random.Random(5)
    for p, (x, y) in zip(line.points, points):
        p.co, p.radius = (x, y, 0, 1), 1 + rng.uniform(-0.07, 0.07)
    line.use_cyclic_u, data.bevel_depth, data.bevel_resolution = True, 0.062, 4
    thing = bpy.data.objects.new("r", data)
    bpy.context.collection.objects.link(thing)
    thing.location.z = 0.06
    return apply(thing, "String", 0.014, 4, 0.06, 0.25, 4, 0.12)


def ball():
    bpy.ops.mesh.primitive_uv_sphere_add(radius=0.27, location=(0, 0, 0.2))
    return apply(bpy.context.object, "Ball", 0.03, 2, 0.05, 1.0, 9, 0.3)


def paint(thing):
    """Colours the thing and stands it up. Alpha 0 means clay. "Light" says how open a point is: dark at the foot, where it meets the counter."""
    mesh = thing.data
    colour = INK if thing.name.startswith("B ") else CREAM
    p = np.empty(len(mesh.vertices) * 3, np.float32)
    mesh.vertices.foreach_get("co", p)
    p = p.reshape(-1, 3)
    loops = np.empty(len(mesh.loops), np.int32)
    mesh.loops.foreach_get("vertex_index", loops)
    z = p[:, 2]
    light = np.clip(0.62 + 0.38 * (z - z.min()) / 0.12, 0, 1)
    mesh.color_attributes.new("Col", "FLOAT_COLOR", "CORNER").data.foreach_set("color", np.tile(np.float32((*colour, 0)), len(loops)))
    mesh.uv_layers.new(name="Light").data.foreach_set("uv", np.stack([light, np.zeros(len(light), np.float32)], 1)[loops].astype(np.float32).ravel())
    # Flat on the table here, upright in the game.
    mesh.vertices.foreach_set("co", np.stack([p[:, 0], -z, p[:, 1]], 1).astype(np.float32).ravel())
    mesh.update()


def main(args):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    font = bpy.data.fonts.load(FONT)
    unit = curve_size(font)
    things = [letter(font, unit, c, 1 + i % 23) for i, c in enumerate(CHARACTERS)]
    things += [plate(font, unit, c, 1, 0.055 if c in NUMBERS else 0.075) for c in PLATES]
    things += [ball(), lump(), string()]
    for thing in things:
        paint(thing)
    empty = [t.name for t in things if len(t.data.polygons) < 40]
    if empty:
        raise SystemExit("Nothing came out of " + ", ".join(empty))
    counts = [len(t.data.vertices) for t in things]
    print("SCULPTED", len(things), "meshes,", sum(counts), "vertices, the largest", max(counts))
    bpy.ops.object.select_all(action="DESELECT")
    for thing in things:
        thing.select_set(True)
    bpy.ops.export_scene.fbx(filepath=args[0], use_selection=True, object_types={"MESH"}, global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL",
                             axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="OFF", colors_type="LINEAR", bake_anim=False)
    if len(args) > 1:
        bpy.ops.wm.save_as_mainfile(filepath=args[1])


# sculpt_hints.py takes the clay from here.
if __name__ == "__main__":
    main(sys.argv[sys.argv.index("--") + 1:])
