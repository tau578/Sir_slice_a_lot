"""Sculpts the knife for a cut left, its dent in the counter, the two mice, the signs of movement and the price tag of the points. Exports SM_Hints.fbx.
Look: docs/art/hints-and-cuts.md, the tag: docs/art/leaderboard.md. The clay is that of sculpt_letters.py, next to this file.

blender -b --factory-startup -P sculpt_hints.py -- <path of the fbx> [<path of a picture to check>]

One unit is 100 points of a 1920 x 1080 screen. Zero is the middle of the thing and, in depth, the counter it sticks to.
"""
import bpy, math, os, sys
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sculpt_letters import apply

# The cream and the red are those of the letters and the button in the light of the game: docs/art/clay-lettering.md.
CREAM, RED, STEEL, MUSTARD, DARK, DENT, EDGE = [[int(c[i:i + 2], 16) / 255 for i in (1, 3, 5)] for c in
                                                ("#FFDF9C", "#B83A30", "#E2E0DA", "#D79A3A", "#5A2A1C", "#4A2013", "#B9683F")]


def bend(a, b, c, n=9):
    """A curve from a to c that leans towards b."""
    return [tuple(a[i] * (1 - k) ** 2 + 2 * b[i] * k * (1 - k) + c[i] * k * k for i in (0, 1)) for k in (j / (n - 1) for j in range(n))]


BLADE = [(-0.10, -0.14)] + bend((-0.11, 0.34), (-0.09, 0.58), (0.08, 0.68)) + bend((0.088, 0.67), (0.12, 0.40), (0.11, -0.14))


def add(kind):
    data = bpy.data.curves.new("c", "CURVE")
    data.dimensions = kind
    thing = bpy.data.objects.new("c", data)
    bpy.context.collection.objects.link(thing)
    return thing, data


def points(data, outline, closed):
    line = data.splines.new("POLY")
    line.points.add(len(outline) - 1)
    for p, (x, y) in zip(line.points, outline):
        p.co = (x, y, 0, 1)
    line.use_cyclic_u = closed


def slab(outline, low, high, edge):
    thing, data = add("2D")
    points(data, outline, True)
    data.fill_mode, data.extrude, data.bevel_depth, data.offset, data.bevel_resolution = "BOTH", max((high - low) / 2 - edge, 0.001), edge, -edge, 4
    thing.location.z = (low + high) / 2
    return thing


def rope(path, radius, z):
    thing, data = add("3D")
    points(data, path, False)
    data.bevel_depth, data.bevel_resolution, data.use_fill_caps = radius, 5, True
    thing.location.z = z
    things = [thing]
    for x, y in (path[0], path[-1]):
        bpy.ops.mesh.primitive_uv_sphere_add(radius=radius, location=(x, y, z), segments=20, ring_count=12)
        things.append(bpy.context.object)
    return join(things)


def join(things):
    bpy.ops.object.select_all(action="DESELECT")
    for thing in things:
        thing.select_set(True)
        bpy.context.view_layer.objects.active = thing
    bpy.ops.object.convert(target="MESH")
    if len(things) > 1:
        bpy.ops.object.join()
    return bpy.context.object


def box(w, h, r, x=0, y=0, n=9):
    return [(x + sx * (w / 2 - r) + r * math.cos(a), y + sy * (h / 2 - r) + r * math.sin(a))
            for sx, sy, start in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)) for a in (math.radians(start + 90 * i / (n - 1)) for i in range(n))]


def keep(outline, inside, cross):
    """The part of an outline on one side of a straight line."""
    out = []
    for a, b in zip(outline, outline[1:] + outline[:1]):
        if inside(a):
            out.append(a)
        if inside(a) != inside(b):
            out.append(cross(a, b))
    return out


def side(axis, at, sign):
    def cross(a, b):
        k = (at - a[axis]) / (b[axis] - a[axis])
        return tuple(a[i] + (b[i] - a[i]) * k for i in (0, 1))
    return lambda outline: keep(outline, lambda p: sign * (p[axis] - at) > 0, cross)


def clay(thing, colour, seed, voxel=0.012, passes=6, dent=0.05, size=0.45, few=0.16):
    """One lump of one colour. Alpha 0 means clay. "Light" is dark at the foot, where a thing meets the counter."""
    thing = apply(thing, "part", voxel, passes, dent, size, seed, few)
    mesh = thing.data
    p = np.empty(len(mesh.vertices) * 3, np.float32)
    mesh.vertices.foreach_get("co", p)
    z = p.reshape(-1, 3)[:, 2]
    loops = np.empty(len(mesh.loops), np.int32)
    mesh.loops.foreach_get("vertex_index", loops)
    light = np.clip(0.62 + 0.38 * (z - z.min()) / 0.08, 0, 1)
    mesh.color_attributes.new("Col", "FLOAT_COLOR", "CORNER").data.foreach_set("color", np.tile(np.float32((*colour, 0)), len(loops)))
    mesh.uv_layers.new(name="Light").data.foreach_set("uv", np.stack([light, np.zeros(len(light), np.float32)], 1)[loops].astype(np.float32).ravel())
    return thing


def knife():
    return [clay(slab(BLADE, 0.04, 0.17, 0.045), STEEL, 1, passes=3, dent=0.015, few=0.2),
            clay(rope([(0, -0.27), (0, -0.55)], 0.105, 0.11), RED, 2), clay(rope([(-0.11, -0.155), (0.11, -0.155)], 0.05, 0.12), MUSTARD, 3, few=0.3)]


def dent():
    """Nothing can be pressed into the counter itself, so this is a dark flat shape with a lit lower edge."""
    whole = lambda x, y, z: join([slab([(a + x, b + y) for a, b in BLADE], z, z + 0.012, 0.004), slab(box(0.21, 0.48, 0.10, x, y - 0.41), z, z + 0.012, 0.004),
                                  slab(box(0.31, 0.10, 0.05, x, y - 0.155), z, z + 0.012, 0.004)])
    flat = dict(voxel=0.008, passes=1, dent=0, few=0.08)
    return [clay(whole(0.016, -0.016, 0), EDGE, 1, **flat), clay(whole(0, 0, 0.008), DENT, 1, **flat)]


def mouse(pressed):
    body = box(0.66, 0.92, 0.31)
    parts = [clay(slab(box(0.64, 0.90, 0.30), 0, 0.08, 0.03), DARK, 5), clay(slab(side(1, 0.02, -1)(body), 0, 0.27, 0.12), CREAM, 6)]
    for sign in (-1, 1):
        down = sign == pressed
        parts.append(clay(slab(side(0, 0.022 * sign, sign)(side(1, 0.065, 1)(body)), 0, 0.17 if down else 0.25, 0.07 if down else 0.10), RED if down else CREAM, 8 + sign))
    return parts + [clay(rope([(0, 0.14), (0, 0.27)], 0.05, 0.22), DARK, 11, few=0.3)]


def trail():
    return [clay(rope([(x - 0.045, y - 0.085), (x + 0.045, y + 0.085)], 0.046, 0.06), CREAM, 12 + i, few=0.3) for i, (x, y) in enumerate(((-0.16, -0.32), (0, 0), (0.16, 0.32)))]


def arrow():
    turn = [(0.24 * math.cos(a), 0.24 * math.sin(a)) for a in np.radians(np.linspace(130, -80, 24))]
    return [clay(join([rope(turn, 0.046, 0.06), slab([(0.07, -0.07), (0.05, -0.41), (-0.23, -0.24)], 0.01, 0.12, 0.035)]), CREAM, 16, few=0.25)]


def tag():
    """A price tag: pointed on the left, with a hole in a red ring. As thick as the lump of a button, so that the letters stand on both alike."""
    corner = lambda x, y, start, turn: [(x + 0.2 * math.cos(a), y + 0.2 * math.sin(a)) for a in np.radians(np.linspace(start, start + turn, 7))]
    tip = [(-1.60, 0.07), (-1.61, 0), (-1.60, -0.07)]
    plate = join([slab(corner(1.40, -0.16, -90, 90) + corner(1.40, 0.16, 0, 90) + corner(-1.24, 0.16, 90, 50) + tip + corner(-1.24, -0.16, 220, 50), 0, 0.40, 0.13)])
    bpy.ops.mesh.primitive_cylinder_add(radius=0.075, depth=2, location=(-1.28, 0, 0))
    drill = bpy.context.object
    cut = plate.modifiers.new("b", "BOOLEAN")
    cut.object, cut.operation = drill, "DIFFERENCE"
    bpy.context.view_layer.objects.active = plate
    bpy.ops.object.modifier_apply(modifier="b")
    bpy.data.objects.remove(drill)
    ring = [(-1.28 + 0.12 * math.cos(a), 0.12 * math.sin(a)) for a in np.linspace(0, 2 * math.pi, 25)]
    return [clay(plate, CREAM, 21, voxel=0.016, passes=8, size=0.7, few=0.16), clay(rope(ring, 0.04, 0.39), RED, 22, few=0.3)]


def main(args):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    made = []
    for name, parts in (("Knife", knife), ("Dent", dent), ("Mouse Left", lambda: mouse(-1)), ("Mouse Right", lambda: mouse(1)), ("Trail", trail), ("Arrow", arrow), ("Tag", tag)):
        thing = join(parts())
        thing.name = thing.data.name = name
        made.append(thing)
        print("SCULPTED", name, len(thing.data.vertices), "vertices", tuple(round(v, 2) for v in thing.dimensions))
    if len(args) > 1:
        picture(made, args[1])
    for thing in made:
        thing.location = (0, 0, 0)
        p = np.empty(len(thing.data.vertices) * 3, np.float32)
        thing.data.vertices.foreach_get("co", p)
        p = p.reshape(-1, 3)
        # Flat on the table here, upright in the game.
        thing.data.vertices.foreach_set("co", np.stack([p[:, 0], -p[:, 2], p[:, 1]], 1).astype(np.float32).ravel())
        thing.data.update()
        thing.select_set(True)
    bpy.ops.export_scene.fbx(filepath=args[0], use_selection=True, object_types={"MESH"}, global_scale=1.0, apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL",
                             axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="OFF", colors_type="LINEAR", bake_anim=False)


def picture(made, path):
    scene = bpy.context.scene
    look = bpy.data.materials.new("m")
    look.use_nodes = True
    nodes, links = look.node_tree.nodes, look.node_tree.links
    colour, power, shine = nodes.new("ShaderNodeVertexColor"), nodes.new("ShaderNodeGamma"), nodes["Principled BSDF"]
    colour.layer_name, power.inputs[1].default_value = "Col", 2.2
    links.new(colour.outputs[0], power.inputs[0])
    links.new(power.outputs[0], shine.inputs["Base Color"])
    shine.inputs["Roughness"].default_value = 0.62
    for i, thing in enumerate(made):
        thing.location = (i * 0.95 - 2.9 + (1.1 if i == 6 else 0), 0, 0)
        thing.data.materials.append(look)
    bpy.ops.mesh.primitive_plane_add(size=20)
    wood = bpy.data.materials.new("w")
    wood.use_nodes = True
    wood.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.38, 0.12, 0.04, 1)
    table = bpy.context.object
    table.data.materials.append(wood)
    sun = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN"))
    sun.data.energy, sun.data.angle = 3.1, 0.12
    from mathutils import Vector
    sun.rotation_euler = Vector((0.62, -0.95, -1.15)).to_track_quat("-Z", "Y").to_euler()
    eye = bpy.data.objects.new("e", bpy.data.cameras.new("e"))
    eye.data.type, eye.data.ortho_scale, eye.location = "ORTHO", 9, (0.9, 0, 10)
    for thing in (sun, eye):
        scene.collection.objects.link(thing)
    scene.camera = eye
    scene.world = bpy.data.worlds.new("w")
    scene.world.use_nodes = True
    scene.world.node_tree.nodes["Background"].inputs[0].default_value = (0.34, 0.35, 0.38, 1)
    scene.render.engine, scene.cycles.samples, scene.view_settings.view_transform = "CYCLES", 32, "Standard"
    scene.render.resolution_x, scene.render.resolution_y, scene.render.filepath = 1500, 450, path
    bpy.ops.render.render(write_still=True)
    bpy.data.objects.remove(table)
    for thing in made:
        thing.data.materials.clear()


if __name__ == "__main__":
    main(sys.argv[sys.argv.index("--") + 1:])
