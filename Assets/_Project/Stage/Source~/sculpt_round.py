"""Sculpts the figures that the pieces of the round customer (order 7) grow into on the scales. Look: docs/art/neverhood.md.

blender -b --factory-startup --python-exit-code 1 -P sculpt_round.py -- <path of SM_RoundFigure.fbx> [<path of a picture to check>]

A figure is one body out of five poses and one head out of six faces; the neck ends in the pivot of the head. He stands on zero.
Axes here: x right, y up, z towards the viewer. Colours and UV are those of ClayPart.shader: RGB is the clay in sRGB, alpha is
the kind (0 clay, 1 eye), UV0.x is how open the point is to light. The colours repeat the ones in ItemPaint.cs.
The lump he is cut from is made by RoundOne.cs.
"""
import math
import sys
import bmesh
import bpy
import numpy as np

SKIN, VEST, LIPS, BUTTON, HAIR = 0xEBCB9C, 0xE0761C, 0xC93422, 0x73389A, 0x3B2018
EYE, DARK, TOOTH = 0xF6F0E2, 0x2A1A24, 0xF3ECDA
NECK = (0.0, 2.02, 0.0)
V = lambda *a: np.array(a, float)
unit = lambda v: v / np.linalg.norm(v)


# ---------- lumps: the distance to the surface and the box around it ----------

def ball(c, s):
    c, s = V(*c), V(*s)

    def d(p):
        q = (p - c) / s
        a = np.linalg.norm(q, axis=1)
        return a * (a - 1) / np.maximum(np.linalg.norm(q / s, axis=1), 1e-4)
    return d, c - s, c + s


def lid(c, r, height, tilt):
    """A ball with everything below a plane cut off."""
    f, low, high = ball(c, (r, r, r))
    c = V(*c)
    return (lambda p: np.maximum(f(p), height + tilt * (p - c)[:, 0] - (p - c)[:, 1])), low, high


def smooth(points, k=6):
    p = np.array(points, float)
    if len(p) < 3:
        return p
    q = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]])
    out = [.5 * (2 * q[i] + (q[i + 1] - q[i - 1]) * t + (2 * q[i - 1] - 5 * q[i] + 4 * q[i + 1] - q[i + 2]) * t * t
                 + (3 * q[i] - q[i - 1] - 3 * q[i + 1] + q[i + 2]) * t ** 3) for i in range(1, len(q) - 2) for t in np.arange(k) / k]
    return np.array(out + [p[-1]])


def rope(points, radii, k=6):
    pts, radii = smooth(points, k), np.atleast_1d(radii).astype(float)
    rad = np.interp(np.linspace(0, 1, len(pts)), np.linspace(0, 1, len(radii)), radii) if len(radii) > 1 else np.full(len(pts), radii[0])

    def d(p):
        best = np.full(len(p), 1e3)
        for a, b, ra, rb in zip(pts, pts[1:], rad, rad[1:]):
            ab = b - a
            t = np.clip((p - a) @ ab / max(ab @ ab, 1e-9), 0, 1)
            best = np.minimum(best, np.linalg.norm(p - a - t[:, None] * ab, axis=1) - (ra + (rb - ra) * t))
        return best
    return d, pts.min(0) - rad.max(), pts.max(0) + rad.max()


def brick(c, s, r=.02):
    c, s = V(*c), V(*s)

    def d(p):
        q = np.abs(p - c) - (s - r)
        return np.linalg.norm(np.maximum(q, 0), axis=1) + np.minimum(q.max(1), 0) - r
    return d, c - s, c + s


def coin(c, n, radius, half, r=.025):
    c, n = V(*c), unit(V(*n))

    def d(p):
        h = (p - c) @ n
        a = np.stack([np.linalg.norm(p - c - h[:, None] * n, axis=1) - radius + r, np.abs(h) - half + r], 1)
        return np.linalg.norm(np.maximum(a, 0), axis=1) + np.minimum(a.max(1), 0) - r
    return d, c - radius - half, c + radius + half


# The cells of the parts are written as they were in the mock-up; the game needs about half the vertices.
COARSER = 1.4


class Part:
    """Lumps of one colour that grow together into one closed mesh."""

    def __init__(self, colour, cell, kind=0., wobble=1.):
        self.colour, self.cell, self.kind, self.wobble, self.lumps = colour, cell * COARSER, kind, wobble, []

    def add(self, lump, blend=.03):
        self.lumps.append((*lump, blend))
        return self

    def distance(self, p):
        x, y, z = p.T
        q = p + self.wobble * np.stack([.016 * np.sin(y * 2.7) + .008 * np.sin(z * 8 + 2), .016 * np.sin(z * 2.7 + 1) + .008 * np.sin(x * 8),
                                        .016 * np.sin(x * 2.7 + 2) + .008 * np.sin(y * 8 + 1)], 1)
        all_ = np.full(len(p), 1e3)
        for f, _, _, k in self.lumps:
            d = f(q)
            h = np.maximum(k - np.abs(all_ - d), 0) / k
            all_ = np.minimum(all_, d) - h * h * k * .25
        return all_

    def slope(self, p, e=.01):
        g = np.stack([self.distance(p + d) - self.distance(p - d) for d in np.eye(3) * e], 1)
        return g / np.maximum(np.linalg.norm(g, axis=1, keepdims=True), 1e-9)

    def mesh(self):
        """Surface nets: one vertex per cell that the surface crosses, only quads."""
        c = self.cell
        low = np.min([l[1] for l in self.lumps], 0) - .05 - 2 * c
        n = np.ceil((np.max([l[2] for l in self.lumps], 0) + .05 + 2 * c - low) / c).astype(int) + 1
        grid = np.stack(np.meshgrid(*[np.arange(k) for k in n], indexing="ij"), -1).reshape(-1, 3)
        f = np.concatenate([self.distance(low + b * c) for b in np.array_split(grid, len(grid) // 400000 + 1)]).reshape(n)
        inside, total, count = f < 0, np.zeros((*(n - 1), 3)), np.zeros(n - 1)
        corner = lambda a, o: a[tuple(slice(o[i], a.shape[i] - 1 + o[i]) for i in range(3))]
        for axis in range(3):
            for u in (0, 1):
                for w in (0, 1):
                    s = [0, 0, 0]
                    s[(axis + 1) % 3], s[(axis + 2) % 3] = u, w
                    e = list(s)
                    e[axis] = 1
                    a, b = corner(f, s), corner(f, e)
                    cross = (a < 0) != (b < 0)
                    t = np.where(cross, a / np.where(cross, a - b, 1), 0)
                    total += (np.array(s, float) + t[..., None] * (np.array(e) - np.array(s))) * cross[..., None]
                    count += cross
        used = count > 0
        index = np.full(n - 1, -1)
        index[used] = np.arange(used.sum())
        points = low + (np.argwhere(used) + total[used] / count[used][:, None]) * c
        faces = []
        for axis in range(3):
            one, two = (axis + 1) % 3, (axis + 2) % 3
            a, b = np.take(inside, range(n[axis] - 1), axis), np.take(inside, range(1, n[axis]), axis)
            cells = np.argwhere(a != b)
            quad = []
            for du, dw in ((-1, -1), (0, -1), (0, 0), (-1, 0)):
                q = cells.copy()
                q[:, one] += du
                q[:, two] += dw
                quad.append(index[tuple(q.T)])
            quad = np.stack(quad, 1)
            back = ~a[tuple(cells.T)]
            quad[back] = quad[back][:, ::-1]
            faces.append(quad)
        return points, np.vstack(faces)


# ---------- the body ----------

# The right side: the elbow and the wrist from the shoulder, where the hand points and where its thumb does.
ARMS = {
    "hang": ((.22, -.42, .02), (.17, -.86, .1), (0, -1, .1), (-1, 0, .3)),
    "hip": ((.42, -.34, -.02), (.1, -.62, .24), (-1, -.35, .25), (0, 1, .2)),
    "head": ((.46, .02, .05), (.26, .5, .12), (-.45, 1, 0), (-1, -.4, .3)),
    "up": ((.36, -.2, .1), (.36, .3, .2), (.1, 1, 0), (-1, .1, 0))}
BODIES = {"Hang": ("hang", "hang"), "Hips": ("hip", "hip"), "Protest": ("hip", "up"), "Think": ("head", "hang"), "Wave": ("up", "hang")}


def hand(part, at, along, thumb, size, curl):
    at, a, s = V(*at), unit(V(*along)), V(*thumb)
    s = unit(s - a * (s @ a))
    n = np.cross(a, s)
    n = n if n[2] > 0 else -n
    part.add(rope([at - a * .02 * size, at + a * .11 * size], [.115 * size, .135 * size]), .04)
    for i in (-1, 0, 1):
        b = at + a * .17 * size + s * i * .088 * size
        part.add(rope([b, b + (a * .13 + s * i * .022) * size, b + (a * (.24 - .09 * curl) + s * i * .03 - n * curl * .12) * size], np.array([.056, .055, .048]) * size), .02)
    part.add(rope([at + s * .08 * size, at + (s * .18 + a * .07) * size, at + (s * .2 + a * .17) * size], np.array([.055, .054, .046]) * size), .03)


def body(left, right):
    vest = Part(VEST, .042).add(ball((0, 1.08, 0), (.44, .46, .36))).add(ball((0, 1.42, 0), (.58, .27, .34)), .22)
    parts = [vest, Part(SKIN, .036).add(rope([(0, 1.6, 0), (0, 2.12, 0)], [.15, .13]))]
    for s in (-1, 1):
        leg = Part(SKIN, .036, wobble=.5).add(rope([(s * .2, .78, 0), (s * .42, .43, .06), (s * .4, .14, 0)], [.094, .085, .098]))
        leg.add(ball((s * .455, .11, .176), (.22, .143, .396)), .08).add(ball((s * .5, .121, .363), (.264, .143, .22)), .08)
        parts.append(leg)
    for s, pose in ((-1, left), (1, right)):
        m = V(s, 1, 1)
        e, w, a, t = (V(*q) * m for q in ARMS[pose])
        shoulder = V(.56, 1.46, 0) * m
        arm = Part(SKIN, .032, wobble=.5).add(rope([shoulder - V(s * .08, 0, 0), shoulder + e * .45 + V(s * .04, .03, 0), shoulder + e, shoulder + (e + w) / 2 + V(0, 0, .03), shoulder + w],
                                                   [.098, .085, .081, .085, .094]))
        hand(arm, shoulder + w, a, t, 1.18, .25 if pose == "hip" else 0.)
        parts.append(arm)
    for x in (-.18, .18):
        for y in (1.42, 1.12):
            parts += button(vest, x, y, .115)
    return parts


def button(on, x, y, r):
    z = np.linspace(1.2, 0, 600)
    p = V(x, y, z[np.argmax(on.distance(np.stack([np.full(600, x), np.full(600, y), z], 1)) < 0)])
    n = on.slope(p[None], .06)[0]
    p, u = p + n * .02, unit(np.cross((0, 1, 0), n))
    v, turn = np.cross(n, u), np.linspace(0, 2 * np.pi, 17)
    yield Part(BUTTON, .024, wobble=.3).add(coin(p, n, r, .05)).add(rope([p + n * .045 + (u * math.cos(a) + v * math.sin(a)) * r * .86 for a in turn], .03, 1), .02)
    for s in (-1, 1):
        yield Part(DARK, .014, wobble=0.).add(ball(p + n * .05 + u * s * r * .32, (.02, .02, .03)))


# ---------- the head ----------

# How far the lids are down, left and right; the gaze; how far the corners of the mouth are up; how far it is open; teeth in a row.
FACES = {
    "Bored": dict(lid=(.62, .34), look=(.05, -.12), bend=-.06, open_=0, teeth=1),
    "Smug": dict(lid=(.7, .6), look=(-.45, -.3), bend=.14, open_=0, teeth=1),
    "Angry": dict(lid=(.3, .3), look=(.5, .05), bend=-.03, open_=.12, teeth=6),
    "Pout": dict(lid=(0, 0), look=(.45, .5), bend=-.16, open_=0, teeth=0),
    "Envy": dict(lid=(0, .25), look=(-.55, .35), bend=-.1, open_=.085, teeth=5),
    "Talk": dict(lid=(.15, 0), look=(.5, .1), bend=.12, open_=.13, teeth=6)}


def eye(c, r, look, down, tilt):
    c = V(*c)
    yield Part(EYE, .034, 1., 0.).add(ball(c, (r, r, r)))
    d = unit(V(*look, math.sqrt(1 - look[0] ** 2 - look[1] ** 2)))
    u = unit(np.cross((0, 1, 0), d))
    # Flat on the eye: a ball that is only wide would stand out of it when he looks aside.
    yield Part(DARK, .01, 1., 0.).add(coin(c + d * r * .97, d, r * .3, r * .09, r * .08))
    if down > 0:
        height, around = r * (.75 - 1.1 * down), np.linspace(-1, 1, 9) * 1.35
        far = math.sqrt(max((r + .02) ** 2 - height ** 2, .001))
        yield Part(SKIN, .03, wobble=.4).add(lid(c, r + .05, height, tilt)).add(
            rope([c + V(math.sin(a) * far, height + math.sin(a) * far * tilt, math.cos(a) * far) for a in around], [.02, .045, .05, .045, .02], 2), .03)


def mouth(c, bend, open_, teeth, width=.6, bow=.3, fat=.115):
    c, x = V(*c), np.linspace(-1, 1, 11)

    def line(up):
        return [c + V(t * width, bend * t * t + (1 if up else -1) * (open_ + fat * (.8 if up else 1.)) * (1 - t ** 4) - up * fat * .42 * math.exp(-(t / .17) ** 2),
                      -bow * t * t + (0 if up else fat * .3)) for t in x]
    thick = np.array([.62, .8, .95, 1, .92, 1, .95, .8, .62]) * fat
    yield Part(LIPS, .028, wobble=.5).add(rope(line(True), thick, 2)).add(rope(line(False), thick * 1.25, 2), .004)
    if teeth == 1:
        yield Part(TOOTH, .024, wobble=.3).add(brick(c + V(width * .3, bend * .1 - fat * .55, -bow * .1 + fat * 1.25), (.075, .105, .05)))
    if open_ == 0:
        return
    yield Part(DARK, .04, wobble=0.).add(rope([c + V(t * width * .86, bend * t * t, -bow * t * t - .05 - open_ * .75 * (1 - t * t)) for t in x],
                                             [.02, open_ * .95, open_ + .05, open_ * .95, .02], 2))
    for i in range(teeth):
        t = ((i + .5) / teeth * 2 - 1) * .74
        high = open_ * (1 - t ** 4)
        for s in (1, -1):
            yield Part(TOOTH, .022, wobble=.3).add(brick(c + V(t * width, bend * t * t + s * high * .5, -bow * t * t + .035), (width * .73 / teeth, high * .5, .05)))


def head(lid, look, bend, open_, teeth):
    h = 2.44
    skull = Part(SKIN, .044, wobble=.7).add(ball((0, h, 0), (.66, .47, .46))).add(ball((0, h + .2, -.02), (.5, .42, .42)), .15)
    hair = Part(HAIR, .032, wobble=.5)
    for points in (((-.2, .44), (-.3, .66), (-.5, .76)), ((-.02, .46), (-.03, .84), (.1, 1.04)), ((.2, .44), (.3, .62), (.33, .78))):
        hair.add(rope([(x, h + y, -.02) for x, y in points], [.085, .08, .095]), .01)
    return [skull, hair, *eye((-.24, h + .2, .36), .29, look, lid[0], -.05), *eye((.27, h + .2, .37), .2, look, lid[1], .1),
            *mouth((0, h - .25, .5), bend, open_, teeth)]


# ---------- Blender ----------

def rgb(value):
    return np.array([value >> 16 & 255, value >> 8 & 255, value & 255]) / 255.


def openness(parts, p, n):
    """Folds and places under other parts are darker."""
    result, weight = np.ones(len(p)), 1.
    for i in range(1, 6):
        h = .03 * i * i + .02
        near = np.min([part.distance(p + n * h) for part in parts], axis=0)
        result -= weight * np.maximum(h - near, 0) * 1.25
        weight *= .72
    return np.clip(result, .12, 1)


def build(name, parts, pivot):
    points, faces, colours, light, start = [], [], [], [], 0
    big = [part for part in parts if part.cell > .025 * COARSER]
    for part in parts:
        p, f = part.mesh()
        n = part.slope(p)
        points.append(p)
        faces.append(f + start)
        light.append(openness(big, p, n))
        colours.append(np.tile([*rgb(part.colour), part.kind], (len(p), 1)))
        start += len(p)
    p, f, colour, light = np.vstack(points) - V(*pivot), np.vstack(faces), np.vstack(colours), np.concatenate(light)
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(np.stack([p[:, 0], -p[:, 2], p[:, 1]], 1).tolist(), [], f.tolist())
    if mesh.validate(verbose=True):
        raise SystemExit(f"{name}: the mesh had to be repaired")
    loops = np.empty(len(mesh.loops), int)
    mesh.loops.foreach_get("vertex_index", loops)
    mesh.color_attributes.new("Col", "FLOAT_COLOR", "CORNER").data.foreach_set("color", colour[loops].astype(np.float32).ravel())
    mesh.uv_layers.new(name="Light").data.foreach_set("uv", np.stack([light, np.zeros(len(p))], 1)[loops].astype(np.float32).ravel())
    mesh.shade_smooth()
    thing = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(thing)
    bm = bmesh.new()
    bm.from_mesh(mesh)
    # Where two fingers touch along an edge. Nobody cuts these figures, so it does no harm.
    pinched = sum(not e.is_manifold for e in bm.edges)
    print(f"PART {name}: {len(p)} vertices, {2 * len(f)} triangles, pinched edges {pinched}, volume {bm.calc_volume(signed=True):.3f}")
    bm.free()
    return thing


def picture(path, things):
    """Every body and every head side by side, in their own colours and without the game's light."""
    scene = bpy.context.scene
    clay = bpy.data.materials.new("clay")
    clay.use_nodes = True
    tree = clay.node_tree
    colour, gamma = tree.nodes.new("ShaderNodeVertexColor"), tree.nodes.new("ShaderNodeGamma")
    colour.layer_name, gamma.inputs["Gamma"].default_value = "Col", 2.2
    tree.links.new(colour.outputs[0], gamma.inputs[0])
    tree.links.new(gamma.outputs[0], tree.nodes["Principled BSDF"].inputs["Base Color"])
    for i, thing in enumerate(things):
        thing.data.materials.append(clay)
        copy = i % len(BODIES)
        thing.location = ((i - 2) * 2.1, 0, 0) if i < len(BODIES) else ((i - len(BODIES) - 2) * 2.1, 0, NECK[1])
    things[-1].location = (3 * 2.1, 0, NECK[1])
    sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN"))
    sun.data.energy, sun.rotation_euler = 3, (math.radians(50), 0, math.radians(-30))
    camera = bpy.data.objects.new("camera", bpy.data.cameras.new("camera"))
    camera.data.type, camera.data.ortho_scale = "ORTHO", 13.5
    camera.location, camera.rotation_euler = (1.05, -20, 1.8), (math.pi / 2, 0, 0)
    for thing in (sun, camera):
        scene.collection.objects.link(thing)
    scene.camera, scene.render.engine = camera, "CYCLES"
    scene.cycles.samples, scene.cycles.use_denoising, scene.view_settings.view_transform = 32, True, "Standard"
    world = scene.world or bpy.data.worlds.new("world")
    scene.world, world.use_nodes = world, True
    world.node_tree.nodes["Background"].inputs[1].default_value = .6
    scene.render.resolution_x, scene.render.resolution_y, scene.render.filepath = 1800, 620, path
    bpy.ops.render.render(write_still=True)


def main():
    args = sys.argv[sys.argv.index("--") + 1:]
    for thing in list(bpy.data.objects):
        bpy.data.objects.remove(thing)
    things = [build(f"SM_Round_Body_{name}", body(*pose), (0, 0, 0)) for name, pose in BODIES.items()]
    things += [build(f"SM_Round_Head_{name}", head(**face), NECK) for name, face in FACES.items()]
    # A hole of a button on the lump: the game scales it.
    hole = build("SM_Round_Hole", [Part(DARK, .15, wobble=0.).add(ball((0, 0, 0), (1, 1, .6)))], (0, 0, 0))
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.fbx(filepath=args[0], use_selection=True, object_types={"MESH"}, global_scale=1., apply_unit_scale=True,
                             apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                             mesh_smooth_type="OFF", colors_type="LINEAR", bake_anim=False)
    if len(args) > 1:
        hole.hide_render = True
        picture(args[1], things)


main()
