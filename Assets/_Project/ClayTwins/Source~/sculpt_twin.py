"""Sculpts one clay twin and exports it as SM_Twin.fbx. Both twins use the same model.

blender -b --factory-startup --python-exit-code 1 -P sculpt_twin.py -- <out.fbx> [<preview.png>]

The proportions come from the approved sketch (frame 0 of transition.json, now only in the git history).
Sketch axes: x right, y up, z towards the viewer. Every part is a closed quad mesh with its own pivot.
Vertex colour: RGB is the clay colour in sRGB, alpha is the kind (0 clay, 1 eye). UV0.x is how open the point is to light.
"""
import sys
import bpy
import bmesh
import numpy as np

SCALE = 2.0  # sketch units to metres in the game
JUMPER, SKIN, NOSE = 0x5B3A5E, 0xE9A27C, 0xD98B6A
HAIR, RED, EYE, DARK = 0x7A3E22, 0xD8452E, 0xF6F0E2, 0x2A1A24


def rgb(value):
    return np.array([value >> 16 & 255, value >> 8 & 255, value & 255]) / 255.0


# ---------- lumps: each returns the distance from points (n, 3) to its surface ----------

def ball(centre, size):
    c, s = np.array(centre, float), np.array(size, float)

    def distance(p):
        q = (p - c) / s
        a = np.linalg.norm(q, axis=1)
        return a * (a - 1) / np.maximum(np.linalg.norm(q / s, axis=1), 1e-4)
    return distance, c - s, c + s


def sausage(points, radii):
    """A bent sausage through the points; the radius changes from point to point."""
    pts, rad = np.array(points, float), np.array(radii, float)

    def distance(p):
        best = np.full(len(p), 1e3)
        for a, b, ra, rb in zip(pts, pts[1:], rad, rad[1:]):
            ab = b - a
            t = np.clip((p - a) @ ab / (ab @ ab), 0, 1)
            best = np.minimum(best, np.linalg.norm(p - a - t[:, None] * ab, axis=1) - (ra + (rb - ra) * t))
        return best
    r = rad.max()
    return distance, pts.min(0) - r, pts.max(0) + r


def ring(centre, axis, radius, thickness, stretch=(1, 1, 1)):
    c, n, s = np.array(centre, float), np.array(axis, float), np.array(stretch, float)
    n = n / np.linalg.norm(n)

    def distance(p):
        q = (p - c) / s
        h = q @ n
        flat = np.linalg.norm(q - h[:, None] * n, axis=1)
        return (np.hypot(flat - radius, h) - thickness) * s.min()
    r = (radius + thickness) * s
    return distance, c - r, c + r


def wobble(p):
    """A slight unevenness of the whole figure, so that nothing is perfectly straight."""
    x, y, z = p.T
    return p + np.stack([0.022 * np.sin(y * 2.7) + 0.007 * np.sin(z * 9 + 2),
                         0.022 * np.sin(z * 2.7 + 1) + 0.007 * np.sin(x * 9),
                         0.022 * np.sin(x * 2.7 + 2) + 0.007 * np.sin(y * 9 + 1)], 1)


class Part:
    """Lumps that melt into one piece of clay."""

    def __init__(self, name, pivot, cell):
        self.name, self.pivot, self.cell, self.lumps = name, np.array(pivot, float), cell, []

    def add(self, lump, colour, blend=0.03):
        self.lumps.append((*lump, rgb(colour), blend))
        return self

    def distance(self, p):
        q = wobble(p)
        result = np.full(len(p), 1e3)
        for f, _, _, _, k in self.lumps:
            d = f(q)
            h = np.maximum(k - np.abs(result - d), 0) / k
            result = np.minimum(result, d) - h * h * k * 0.25
        return result

    def colour(self, p):
        q = wobble(p)
        w = np.stack([np.exp(-np.maximum(f(q), 0) / 0.012) + 1e-9 for f, *_ in self.lumps], 1)
        w /= w.sum(1, keepdims=True)
        return w @ np.array([lump[3] for lump in self.lumps])


def gradient(part, p, e):
    return np.stack([part.distance(p + d) - part.distance(p - d) for d in np.eye(3) * e], 1) / (2 * e)


def openness(world, p, n):
    """Folds and places under other parts are darker."""
    result, weight = np.ones(len(p)), 1.0
    for i in range(1, 6):
        h = 0.03 * i * i + 0.02
        near = np.min([part.distance(p + n * h) for part in world], axis=0)
        result -= weight * np.maximum(h - near, 0) * 1.25
        weight *= 0.72
    return np.clip(result, 0.12, 1)


def close_pinches(f, tiny):
    """Fills grid corners where the clay would touch itself only along an edge or at a point: such a mesh is not closed."""
    while True:
        inside, fill = f < 0, np.zeros(f.shape, bool)
        offsets = [o for o in np.ndindex(2, 2, 2)]
        view = lambda a, o: a[tuple(slice(o[i], a.shape[i] - 1 + o[i]) for i in range(3))]
        for axis in range(3):  # two diagonal corners of one square
            u, w = [i for i in range(3) if i != axis]
            cut = lambda a, i, j: a[tuple(slice(None) if k == axis else slice(i, a.shape[k] - 1 + i) if k == u
                                          else slice(j, a.shape[k] - 1 + j) for k in range(3))]
            for i in (0, 1):
                cut(fill, 0, i)[...] |= ~cut(inside, 0, i) & ~cut(inside, 1, 1 - i) & cut(inside, 0, 1 - i) & cut(inside, 1, i)
        number = sum(view(inside, o).astype(int) for o in offsets)
        for o in offsets[:4]:  # two opposite corners of one cell, both filled or both empty
            far = tuple(1 - i for i in o)
            view(fill, (o[0], o[1], far[2]))[...] |= (number == 2) & view(inside, o) & view(inside, far)
            view(fill, o)[...] |= (number == 6) & ~view(inside, o) & ~view(inside, far)
        if not fill.any():
            return f
        f = np.where(fill & ~inside, -tiny, f)


def contour(part):
    """Surface nets: one vertex per cell the surface crosses, only quads."""
    c = part.cell
    low = np.min([l[1] for l in part.lumps], 0) - 0.08 - 2 * c
    high = np.max([l[2] for l in part.lumps], 0) + 0.08 + 2 * c
    n = np.ceil((high - low) / c).astype(int) + 1
    grid = np.stack(np.meshgrid(*[np.arange(k) for k in n], indexing="ij"), -1)
    f = part.distance((low + grid * c).reshape(-1, 3)).reshape(n)
    f = close_pinches(f, c * 0.05)
    inside = f < 0

    corner = lambda a, i, j, k: a[i:a.shape[0] - 1 + i, j:a.shape[1] - 1 + j, k:a.shape[2] - 1 + k]
    total, count = np.zeros((*(n - 1), 3)), np.zeros(n - 1)
    for axis in range(3):
        for u in (0, 1):
            for w in (0, 1):
                start = [0, 0, 0]
                start[(axis + 1) % 3], start[(axis + 2) % 3] = u, w
                end = list(start)
                end[axis] = 1
                a, b = corner(f, *start), corner(f, *end)
                cross = (a < 0) != (b < 0)
                t = np.where(cross, a / np.where(cross, a - b, 1), 0)
                point = np.array(start, float) + t[..., None] * (np.array(end) - np.array(start))
                total += point * cross[..., None]
                count += cross
    used = count > 0
    index = np.full(n - 1, -1)
    index[used] = np.arange(used.sum())
    p = low + (np.argwhere(used) + total[used] / count[used][:, None]) * c
    # One step onto the true surface, then the normal from the field.
    g = gradient(part, p, c * 0.25)
    p -= g * np.clip(part.distance(p) / np.maximum((g * g).sum(1), 0.1), -c * 0.5, c * 0.5)[:, None]

    faces = []
    for axis in range(3):
        other = [(axis + 1) % 3, (axis + 2) % 3]
        a = np.take(inside, range(n[axis] - 1), axis)
        b = np.take(inside, range(1, n[axis]), axis)
        for cell in np.argwhere(a != b):
            quad = []
            for du, dw in ((-1, -1), (0, -1), (0, 0), (-1, 0)):
                q = cell.copy()
                q[other[0]] += du
                q[other[1]] += dw
                quad.append(index[tuple(q)])
            faces.append(quad if a[tuple(cell)] else quad[::-1])
    return p, np.array(faces)


# ---------- the twin ----------

def twin():
    head_pivot = (0, 1.78, 0)
    body = Part("SM_Twin_Body", (0, 0, 0), 0.07)
    body.add(ball((0, 0.67, -0.05), (0.78, 1.15, 0.50)), JUMPER)
    body.add(ball((0, 1.37, 0), (0.60, 0.50, 0.42)), JUMPER, 0.25)
    body.add(ring((0, 1.74, 0.0), (0, 1, 0.08), 0.215, 0.065), JUMPER, 0.05)
    for s in (-1, 1):
        body.add(sausage([(s * 0.50, 1.30, 0.0), (s * 1.02, 0.72, 0.26), (s * 0.66, 0.46, 0.80)], [0.20, 0.19, 0.145]), JUMPER, 0.12)
        body.add(ring((s * 0.655, 0.455, 0.82), (-s * 0.5, -0.32, 0.8), 0.125, 0.055), JUMPER, 0.04)

    hands = []
    for s, side in ((-1, "L"), (1, "R")):
        hand = Part(f"SM_Twin_Hand_{side}", (s * 0.65, 0.45, 0.84), 0.036)
        hand.add(ball((s * 0.62, 0.42, 0.97), (0.185, 0.135, 0.20)), SKIN)
        for i, x in enumerate((-0.115, 0.0, 0.115)):
            hand.add(sausage([(s * 0.62 + x, 0.42, 1.06), (s * 0.62 + x * 1.15, 0.385, 1.19), (s * 0.62 + x * 1.2, 0.30, 1.235)],
                             [0.070, 0.068, 0.060]), SKIN, 0.03)
        hand.add(sausage([(s * 0.50, 0.42, 0.95), (s * 0.395, 0.36, 1.05)], [0.066, 0.058]), SKIN, 0.05)
        hands.append(hand)

    head = Part("SM_Twin_Head", head_pivot, 0.05)
    head.add(sausage([(0, 1.66, 0), (0, 1.98, 0)], [0.20, 0.21]), SKIN, 0.10)
    head.add(ball((0, 2.50, 0), (0.46, 0.52, 0.44)), SKIN, 0.06)
    head.add(ball((0, 2.14, 0.06), (0.46, 0.34, 0.42)), SKIN, 0.20)
    for s in (-1, 1):
        head.add(ring((s * 0.515, 2.36, -0.02), (s * 0.9, 0, 0.45), 0.085, 0.052, (1, 1.35, 1)), SKIN, 0.05)
        head.add(ball((s * 0.47, 2.36, -0.03), (0.06, 0.12, 0.07)), SKIN, 0.05)
    nose = Part("SM_Twin_Nose", (0, 2.32, 0.42), 0.04)
    nose.add(ball((0, 2.30, 0.50), (0.125, 0.15, 0.175)), NOSE)

    hair = Part("SM_Twin_Hair", head_pivot, 0.038)
    hair.add(ball((0, 2.76, -0.16), (0.43, 0.35, 0.35)), HAIR)
    hair.add(ball((0, 2.48, -0.24), (0.42, 0.32, 0.25)), HAIR, 0.12)
    # Curls: rolled rings laid over the head in rows from the crown down. Angle 0 is the forehead: the lower rows
    # leave the face open. The unevenness is the same every time.
    jitter = np.random.default_rng(3)
    rows = [(3.07, -0.10, 0.11, 0, 3), (3.00, -0.10, 0.29, 0, 8), (2.87, -0.13, 0.42, 60, 8), (2.67, -0.14, 0.45, 80, 7), (2.49, -0.16, 0.43, 105, 6), (2.31, -0.17, 0.37, 125, 5)]
    for row, (height, depth, reach, open_angle, number) in enumerate(rows):
        for i in range(number):
            if open_angle == 0:
                a = 2 * np.pi * (i + 0.5 * (row % 2)) / number
            else:
                a = np.radians(open_angle + (360 - 2 * open_angle) * i / (number - 1))
            a += jitter.uniform(-0.06, 0.06)
            c = np.array([np.sin(a) * reach, height, depth + np.cos(a) * reach * 0.92]) + jitter.uniform(-0.015, 0.015, 3)
            out = c - (0, 2.60, -0.10)
            hair.add(ring(c, out + jitter.uniform(-0.1, 0.1, 3), 0.088 + jitter.uniform(-0.008, 0.008), 0.054), HAIR, 0.025)

    bow = Part("SM_Twin_Bow", (0, 1.64, 0.40), 0.032)
    for s in (-1, 1):
        bow.add(sausage([(s * 0.05, 1.64, 0.43), (s * 0.23, 1.665, 0.41)], [0.05, 0.105]), RED, 0.04)
    bow.add(ball((0, 1.64, 0.46), (0.07, 0.078, 0.065)), RED, 0.015)

    def press(x, y, sink):
        """The point of the face in front of (x, y), pressed into it: thin details must not hang in the air."""
        z = np.linspace(0.9, 0, 400)
        d = head.distance(np.stack([np.full(400, x), np.full(400, y), z], 1))
        return x, y, z[np.argmax(d < 0)] - sink

    brows = []
    for s, side in ((-1, "L"), (1, "R")):
        # The brow lies on the forehead right above the eye.
        points = [press(s * x, y, -0.012) for x, y in ((0.07, 2.825), (0.17, 2.85), (0.27, 2.80))]
        brows.append(Part(f"SM_Twin_Brow_{side}", points[1], 0.027).add(sausage(points, [0.046, 0.052, 0.036]), HAIR))

    # Two mouths to swap: the sad one is not the happy one upside down, or it would sink into the chin.
    mouths = []
    for name, middle, bend in (("SM_Twin_Mouth_Happy", 2.165, -1), ("SM_Twin_Mouth_Sad", 1.955, 1)):
        points = [press(0.18 * np.sin(t), middle + bend * 0.155 * np.cos(t), -0.010) for t in np.linspace(-1.05, 1.05, 9)]
        mouths.append(Part(name, points[4], 0.021).add(
            sausage(points, [0.026, 0.031, 0.033, 0.034, 0.034, 0.034, 0.033, 0.031, 0.026]), DARK))
    return [body, *hands, head, nose, hair, bow, *brows, *mouths]


# ---------- Blender ----------

def to_blender(p):
    return np.stack([p[:, 0], -p[:, 2], p[:, 1]], 1)


def build(name, pivot, p, faces, colour, kind, light):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata((to_blender(p - np.array(pivot)) * SCALE).tolist(), [], [[int(i) for i in f] for f in faces])
    mesh.validate(verbose=True)
    layer = mesh.color_attributes.new("Col", "FLOAT_COLOR", "CORNER")
    uv = mesh.uv_layers.new(name="Light")
    loops = np.empty(len(mesh.loops), int)
    mesh.loops.foreach_get("vertex_index", loops)
    rgba = np.concatenate([np.broadcast_to(colour, (len(p), 3)), np.full((len(p), 1), kind)], 1)
    layer.data.foreach_set("color", rgba[loops].astype(np.float32).ravel())
    uv.data.foreach_set("uv", np.stack([light, np.zeros(len(p))], 1)[loops].astype(np.float32).ravel())
    mesh.shade_smooth()
    thing = bpy.data.objects.new(name, mesh)
    thing.location = to_blender(np.array([pivot], float))[0] * SCALE
    bpy.context.collection.objects.link(thing)
    return thing


def eye_parts():
    """Eyes are smooth balls. The pupil's pivot is the centre of the eye: turn it to move the gaze."""
    for s, side, r in ((-1, "L", 0.185), (1, "R", 0.168)):
        centre = np.array([s * 0.172, 2.56, 0.36])
        yield f"SM_Twin_Eye_{side}", centre, centre, np.array([r, r * 1.06, r]), EYE
        yield f"SM_Twin_Pupil_{side}", centre, centre + (0, 0, r * 0.93), np.array([0.066, 0.072, 0.034]), DARK


def ball_mesh(size, around=20, rings=12):
    p, faces = [(0, 1, 0)], []
    for j in range(1, rings):
        f = np.pi * j / rings
        p += [(np.sin(f) * np.sin(t), np.cos(f), np.sin(f) * np.cos(t)) for t in 2 * np.pi * np.arange(around) / around]
    p.append((0, -1, 0))
    row = lambda j, i: 1 + (j - 1) * around + i % around
    for i in range(around):
        faces.append((0, row(1, i), row(1, i + 1)))
        faces.append((len(p) - 1, row(rings - 1, i + 1), row(rings - 1, i)))
        for j in range(1, rings - 1):
            faces.append((row(j, i), row(j + 1, i), row(j + 1, i + 1), row(j, i + 1)))
    unit = np.array(p)
    normal = unit / size
    return unit * size, normal / np.linalg.norm(normal, axis=1, keepdims=True), faces


def check(thing):
    """The rules from the 3d-modeling skill: closed, no n-gons, nothing loose, normals outwards, clean transforms."""
    bm = bmesh.new()
    bm.from_mesh(thing.data)
    problems = [text for text, bad in {
        "n-gons": any(len(f.verts) > 4 for f in bm.faces),
        "open or non-manifold edges": any(not e.is_manifold for e in bm.edges),
        "non-manifold vertices": any(not v.is_manifold for v in bm.verts),
        "inside out": bm.calc_volume(signed=True) <= 0,
        "unapplied transform": tuple(thing.scale) != (1, 1, 1) or tuple(thing.rotation_euler) != (0, 0, 0),
    }.items() if bad]
    triangles = sum(len(f.verts) - 2 for f in bm.faces)
    bm.free()
    return problems, triangles


def main():
    args = sys.argv[sys.argv.index("--") + 1:]
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    parts, things = twin(), []
    for part in parts:
        p, faces = contour(part)
        n = gradient(part, p, part.cell * 0.25)
        n /= np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-6)
        things.append(build(part.name, part.pivot, p, faces, part.colour(p), 0.0, openness([q for q in parts if "Mouth" not in q.name or q is part], p, n)))
    for name, pivot, centre, size, colour in eye_parts():
        p, n, faces = ball_mesh(size)
        things.append(build(name, pivot, p + centre, faces, rgb(colour), 1.0, openness(parts, p + centre, n)))

    failed, vertices, triangles = False, 0, 0
    for thing in things:
        problems, count = check(thing)
        failed |= bool(problems)
        vertices += len(thing.data.vertices)
        triangles += count
        print(f"PART {thing.name}: {len(thing.data.vertices)} vertices, {count} triangles {problems or 'ok'}")
    print(f"TOTAL {vertices} vertices, {triangles} triangles")
    if failed:
        raise SystemExit("The model has errors, nothing is exported")

    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.fbx(filepath=args[0], use_selection=True, object_types={"MESH"}, global_scale=1.0,
                             apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=True, mesh_smooth_type="OFF", colors_type="LINEAR", bake_anim=False)


main()
