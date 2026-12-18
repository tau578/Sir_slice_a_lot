"""Sculpts the parts that the twins' model lacks for motion: a torso without arms, hands with separate fingers, mouths,
eyelids, the Sir's plump glove in three poses, the knife and the two-pan scale. Exports them as SM_TwinsMotion.fbx.

blender -b --factory-startup --python-exit-code 1 -P sculpt_motion.py -- <out.fbx>

The tools and the proportions come from ClayTwins/Source~/sculpt_twin.py; the glove, the knife and the scale repeat the approved
mock-ups of docs/art/animation.md. Same axes and units: x right, y up, z towards the viewer, 2 m per unit.
"""
import os
import sys

TWIN = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "ClayTwins", "Source~", "sculpt_twin.py")
with open(TWIN, encoding="utf-8") as file:
    exec(file.read().rsplit("\nmain()", 1)[0])  # everything but the run itself

CREAM, SEAM, CUFF, STEEL, MUSTARD, PLUM, PINK = 0xF3DFB4, 0xB99A63, 0xF6F0E2, 0xC9CBD2, 0xC98F2B, 0x5B3A5E, 0xD9596A


def disc(centre, radius, half, rounding):
    """A flat round plate with soft edges, lying on its side."""
    c = np.array(centre, float)

    def distance(p):
        q = p - c
        a, b = np.hypot(q[:, 0], q[:, 2]) - radius + rounding, np.abs(q[:, 1]) - half + rounding
        return np.hypot(np.maximum(a, 0), np.maximum(b, 0)) + np.minimum(np.maximum(a, b), 0) - rounding
    size = np.array([radius, half, radius])
    return distance, c - size, c + size


def twin_parts():
    torso = Part("SM_Motion_Torso", (0, 0, 0), 0.07)
    torso.add(ball((0, 0.67, -0.05), (0.78, 1.15, 0.50)), JUMPER)
    torso.add(ball((0, 1.37, 0), (0.60, 0.50, 0.42)), JUMPER, 0.25)
    torso.add(ring((0, 1.74, 0.0), (0, 1, 0.08), 0.215, 0.065), JUMPER, 0.05)
    # At the scale the twins stand taller: the body must reach below the counter.
    torso.add(sausage([(0, 0.5, -0.05), (0, -0.7, -0.05)], [0.5, 0.55]), JUMPER, 0.3)

    # The hand is modelled around its own centre. Fingers are apart because the left twin drums with them.
    parts = [torso]
    for s, side in ((-1, "L"), (1, "R")):
        palm = Part(f"SM_Motion_Palm_{side}", (0, 0, 0), 0.034)
        palm.add(ball((0, 0, 0.03), (0.185, 0.135, 0.20)), SKIN)
        palm.add(sausage([(-s * 0.12, 0, 0), (-s * 0.22, -0.05, 0.09)], [0.066, 0.058]), SKIN, 0.05)
        parts.append(palm)
    finger = Part("SM_Motion_Finger", (0, 0, 0.08), 0.030)
    finger.add(sausage([(0, 0, 0.09), (0, -0.03, 0.22), (0, -0.10, 0.265)], [0.070, 0.068, 0.060]), SKIN)
    parts.append(finger)

    scream = Part("SM_Motion_Mouth_Round", (0, 2.01, 0.45), 0.022).add(ball((0, 2.01, 0.445), (0.13, 0.15, 0.06)), DARK)
    grin = Part("SM_Motion_Mouth_Grin", (0, 2.06, 0.43), 0.022)
    grin.add(ball((0, 2.06, 0.43), (0.21, 0.17, 0.075)), DARK)
    grin.add(ball((0, 1.965, 0.465), (0.11, 0.055, 0.05)), PINK, 0.004)
    grin.add(ball((0, 2.18, 0.425), (0.25, 0.105, 0.085)), SKIN, 0.004)
    grin.add(sausage([(-0.1, 2.065, 0.475), (0.1, 2.065, 0.475)], [0.028, 0.028]), EYE, 0.004)
    flat = Part("SM_Motion_Mouth_Flat", (0, 2.03, 0.46), 0.021)
    flat.add(sausage([(-0.14, 2.015, 0.445), (0, 2.03, 0.472), (0.14, 2.045, 0.445)], [0.028, 0.033, 0.028]), DARK)
    tongue = Part("SM_Motion_Tongue", (0.06, 2.07, 0.50), 0.022).add(ball((0.06, 2.07, 0.50), (0.07, 0.06, 0.05)), PINK)
    parts += [scream, grin, flat, tongue]

    for s, side, r in ((-1, "L", 0.185), (1, "R", 0.168)):
        eye = (s * 0.172, 2.56, 0.36)
        shut = Part(f"SM_Motion_Blink_{side}", eye, 0.030)
        shut.add(ball(eye, (r * 1.04, r * 1.1, r * 1.04)), SKIN)
        shut.add(sausage([(eye[0] - 0.11, 2.535, 0.36 + r * 0.84), (eye[0], 2.515, 0.36 + r * 1.02), (eye[0] + 0.11, 2.535, 0.36 + r * 0.84)], [0.022] * 3), DARK, 0.004)
        parts += [shut, Part(f"SM_Motion_Lid_{side}", eye, 0.030).add(ball(eye, (0.2, 0.14, 0.19)), SKIN)]
    return parts


def glove(name, a1, a2, fan, t1, t2):
    """The Sir's right hand, approved on 2026-12-18: three thick fingers, a thumb, stitching, a rolled white cuff."""
    hand = Part(name, (0, 0, 0), 0.042)
    hand.add(ball((0, 0, 0), (0.40, 0.46, 0.25)), CREAM)
    hand.add(ball((0.30, -0.04, 0), (0.28, 0.33, 0.23)), CREAM, 0.14)
    for y, r, l1, l2 in ((0.30, 0.17, 0.30, 0.22), (-0.02, 0.18, 0.34, 0.25), (-0.33, 0.16, 0.28, 0.20)):
        t, b = fan * y / 0.3, a1 + a2
        knuckle = np.array([-0.28, y, 0.05])
        middle = knuckle + [-np.cos(a1) * l1, t * l1, -np.sin(a1) * l1]
        hand.add(sausage([knuckle, middle, middle + [-np.cos(b) * l2, t * l2, -np.sin(b) * l2]], [r * 1.04, r, r * 0.96]), CREAM, 0.06)
    b = np.array([-0.02, 0.28, 0.1])
    u = b + [-np.sin(t1) * 0.32, np.cos(t1) * 0.32, -0.03]
    v = u + [-np.sin(t1 + t2) * 0.25, np.cos(t1 + t2) * 0.25, -0.1]
    hand.add(sausage([(0.16, 0.02, 0.06), b, u, v], [0.205, 0.18, 0.165, 0.152]), CREAM, 0.10)
    depth = lambda x, y: 0.25 * np.sqrt(1 - (x / 0.4) ** 2 - (y / 0.46) ** 2) + 0.03
    for y in (0.2, 0, -0.2):
        hand.add(sausage([(0.1, y * 0.85, depth(0.1, y * 0.85)), (-0.17, y * 1.1, depth(-0.17, y * 1.1))], [0.03, 0.03]), SEAM, 0.004)
    hand.add(ring((0.62, -0.06, 0), (1, -0.1, 0), 0.21, 0.115), CUFF, 0.02)
    return hand


def knife_handle():
    x, z = -0.36, -0.2
    handle = Part("SM_Motion_Knife_Handle", (0, 0, 0), 0.034)
    handle.add(sausage([(x, -0.62, z), (x, 0.55, z)], [0.135, 0.13]), RED)
    handle.add(ball((x, -0.72, z), (0.17, 0.13, 0.18)), RED, 0.05)
    handle.add(disc((x, 0.66, z), 0.17, 0.05, 0.03), MUSTARD, 0.01)
    return handle


def blade():
    """A flat tube: the spine is straight, the edge curves up to the tip. The edge looks away from the viewer's hand, along -z."""
    x, spine, width, start, end, around, rows = -0.36, -0.02, 0.50, 0.62, 3.5, 10, 26
    p, n, faces = [], [], []
    for i in range(rows):
        k = i / (rows - 1)
        y = start + (end - start) * k
        w = width * np.sqrt(max(1 - max(0, (k - 0.62) / 0.38) ** 2.2, 0.0004))
        for j in range(around):
            a = 2 * np.pi * j / around
            p.append((x + 0.028 * np.cos(a) * min(1, w / 0.2), y, spine - w / 2 + np.sin(a) * w / 2))
            n.append((np.cos(a), 0, 0.1 * np.sin(a)))
    ring_at = lambda i, j: i * around + j % around
    for i in range(rows - 1):
        for j in range(around):
            faces.append((ring_at(i, j), ring_at(i, j + 1), ring_at(i + 1, j + 1), ring_at(i + 1, j)))
    for i, turn in ((0, 1), (rows - 1, -1)):
        middle = len(p)
        p.append(tuple(np.mean([p[ring_at(i, j)] for j in range(around)], 0)))
        n.append((0, -turn, 0))
        faces += [((middle, ring_at(i, j + 1), ring_at(i, j)) if turn > 0 else (middle, ring_at(i, j), ring_at(i, j + 1))) for j in range(around)]
    p, n = np.array(p), np.array(n, float)
    # Outwards: the faces must be wound the same way as in the other parts.
    a, b, c = (p[faces[0][i]] for i in (0, 1, 2))
    if np.dot(np.cross(b - a, c - a), n[faces[0][0]]) < 0:
        faces = [f[::-1] for f in faces]
    return p, n / np.linalg.norm(n, axis=1, keepdims=True), faces


def scale_parts():
    stand = Part("SM_Motion_Scale_Stand", (0, 0, 0), 0.042)
    stand.add(disc((0, 0.08, 0), 0.52, 0.08, 0.06), PLUM)
    stand.add(ball((0, 0.22, 0), (0.22, 0.16, 0.22)), PLUM, 0.15)
    stand.add(sausage([(0, 0.2, 0), (0.05, 1.2, 0), (0, 2.0, 0)], [0.11, 0.09, 0.08]), PLUM, 0.1)
    beam = Part("SM_Motion_Scale_Beam", (0, 2.0, 0), 0.036)
    beam.add(sausage([(-2.05, 1.95, 0), (0, 2.0, 0), (2.05, 1.95, 0)], [0.06, 0.09, 0.06]), PLUM)
    for s in (-1, 1):
        beam.add(ball((s * 2.05, 1.95, 0), (0.09, 0.09, 0.09)), PLUM, 0.03)
    beam.add(ball((0, 2.1, 0), (0.15, 0.15, 0.15)), RED, 0.02)
    pan = Part("SM_Motion_Scale_Pan", (0, 0, 0), 0.042)
    pan.add(disc((0, 0, 0), 1.0, 0.035, 0.03), PLUM)
    pan.add(ring((0, 0.05, 0), (0, 1, 0), 1.0, 0.05), PLUM, 0.04)
    return [stand, beam, pan]


def motion():
    args = sys.argv[sys.argv.index("--") + 1:]
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    parts = twin_parts() + [glove("SM_Motion_Glove_Grip", 0.95, 1.25, 0.04, 1.15, 0.95), glove("SM_Motion_Glove_Hold", 0.40, 0.55, 0.10, 0.55, 0.50),
                            glove("SM_Motion_Glove_Open", -0.12, 0.25, 0.50, 0.15, 0.10), knife_handle()] + scale_parts()
    things = []
    for part in parts:
        p, faces = contour(part)
        n = gradient(part, p, part.cell * 0.25)
        n /= np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-6)
        things.append(build(part.name, part.pivot, p, faces, part.colour(p), 0.0, openness([part], p, n)))
    p, n, faces = blade()
    things.append(build("SM_Motion_Knife_Blade", (0, 0, 0), p, faces, rgb(STEEL), 0.0, np.ones(len(p))))

    failed, vertices = False, 0
    for thing in things:
        problems, count = check(thing)
        failed |= bool(problems)
        vertices += len(thing.data.vertices)
        print(f"PART {thing.name}: {len(thing.data.vertices)} vertices, {count} triangles {problems or 'ok'}")
    print(f"TOTAL {vertices} vertices")
    if failed:
        raise SystemExit("The model has errors, nothing is exported")
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.fbx(filepath=args[0], use_selection=True, object_types={"MESH"}, global_scale=1.0,
                             apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=True, mesh_smooth_type="OFF", colors_type="LINEAR", bake_anim=False)


motion()
