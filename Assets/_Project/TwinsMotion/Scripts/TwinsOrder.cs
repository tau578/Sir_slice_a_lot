using System;
using System.Collections.Generic;
using SliceALot.Core;
using SliceALot.Game;
using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>
    /// A test of the agreed motion: order 1 from the falling cheese to the "next" button. One clock, 12 steps per second,
    /// moves the twins, the knife, the scale and the lettering. The cheese alone moves smoothly, by the same clock with fractions;
    /// on a pan it goes with the pan.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class TwinsOrder : MonoBehaviour
    {
        enum Part { Landing, Inspection, Weighing, Leaving }

        // Frames of docs/art/animation.md. The storyboard "from the cut to the scale" starts 2 frames after the knife is out;
        // the scale stands on the counter on its frame 18, and from there the frames of the scale are counted.
        const int KnifeOut = 2, ScaleDown = 18, Stopped = 38, Silence = 6, LeaveTime = 12;
        const float FallTime = 2.6f;
        const float KnifeSize = 0.82f, GloveSize = 0.8f, OnPan = 0.92f;

        static readonly double[] Halves = { 1, 1 };
        static readonly float[] CrumbSpeed = { -0.5f, 0.42f, -0.16f, 0.75f }, CrumbJump = { 1.5f, 1.9f, 1.1f, 1.2f };
        static readonly Quaternion CutGrip = Film.Basis(new(0.93f, 0.1f, -0.36f), new(-0.36f, 0.56f, -0.75f));
        static readonly Quaternion ShowGrip = Film.Basis(new(0.9f, -0.2f, 0.42f), new(0.2f, 0.95f, 0.1f));

        [SerializeField] SwipeBoard board;
        [SerializeField] Lettering lettering;
        [SerializeField] TwinPuppet[] twins;
        [SerializeField] SirHand knifeHand;
        [Tooltip("Left and right; poses: holds, open"), SerializeField] SirHand[] scaleHands;
        [SerializeField] ClayScale scale;
        [SerializeField] ClaySausage[] threads;
        [SerializeField] Transform[] crumbs;

        [Header("Cheese")]
        [SerializeField] CheeseShape shape = CheeseShape.Default;
        [Tooltip("Number of the first cheese; 0 is random"), SerializeField] int firstSeed;

        [Header("Reaction: nobody has agreed on these limits yet")]
        [Tooltip("Below this error the twins nod"), SerializeField] float evenBelow = 0.02f;
        [Tooltip("Below this error they quarrel over the piece, above it one despairs"), SerializeField] float slightBelow = 0.08f;

        readonly List<(CheesePiece piece, float height)> _loose = new();
        readonly Vector3[] _threadLeft = new Vector3[3], _threadRight = new Vector3[3];
        readonly Flight[] _flights = new Flight[2];
        Part _part;
        Vector3 _exit;
        int _frame, _waiting, _seed;
        float _clock, _answer;
        double _leftShare, _rightShare, _error;
        Verdict _verdict;

        sealed class Flight
        {
            public CheesePiece Piece;
            public int Side;
            public Vector3 Start, Away;
            public Quaternion From, To;
        }

        /// <summary>For checks from outside: what is going on and on which step.</summary>
        public string Where => $"{_part} {_frame} {board.State}";

        void Awake() => _seed = firstSeed != 0 ? firstSeed : Environment.TickCount & 0xFFFFFF;

        void OnEnable() => lettering.NextClicked += Next;

        void OnDisable() => lettering.NextClicked -= Next;

        void Start()
        {
            Land();
            Show();
        }

        void Update()
        {
            // After a long frame the film does not hurry to catch up.
            float frames = Mathf.Min(Time.deltaTime, 0.25f) * Film.FramesPerSecond;
            _clock += frames;
            while (_clock >= 1f)
            {
                _clock -= 1f;
                _frame++;
                _waiting++;
                board.Step();
                Show();
                lettering.Step();
            }
            ShowCheese(_frame + _clock, frames);
        }

        void Next()
        {
            if (_part != Part.Weighing) return;
            lettering.SquashResult();
            (_part, _frame) = (Part.Leaving, 0);
        }

        void Show()
        {
            if (_part == Part.Leaving && _frame >= LeaveTime)
            {
                _seed++;
                Land();
            }
            if (_part == Part.Landing && _frame >= 6)
            {
                board.Lift(1.9f, 1f);
                board.GiveKnife();
                (_part, _frame) = (Part.Inspection, 0);
            }
            if (_part == Part.Inspection && board.State == SwipeBoard.Blade.Through) CutThrough();

            switch (_part)
            {
                case Part.Landing: ShowLanding(); break;
                case Part.Inspection: ShowInspection(); break;
                case Part.Weighing: ShowWeighing(_frame - KnifeOut); break;
                case Part.Leaving: ShowLeaving(); break;
            }
        }

        // ---------- the cheese: on every frame of the screen ----------

        /// <param name="frame">As _frame, with a fraction.</param>
        /// <param name="passed">Frames since the last call.</param>
        void ShowCheese(float frame, float passed)
        {
            if (_part == Part.Landing) Fall(frame);
            else if (_part == Part.Inspection) board.Show(passed);
            else if (_part == Part.Weighing)
            {
                foreach (Flight flight in _flights) Fly(flight, frame - KnifeOut);
                foreach ((CheesePiece piece, float height) in _loose) Drop(piece, height, frame);
                ShowThreads(frame);
                ShowCrumbs(frame);
            }
        }

        void Fall(float frame)
        {
            if (frame < FallTime)
            {
                float fallen = frame / FallTime;
                board.Lift(Mathf.Lerp(5.4f, 1.9f, fallen * fallen), 1f + 0.05f * Mathf.Sin(fallen * Mathf.PI));
                return;
            }
            // Flattened by the blow, it wobbles and calms down; the bottom stays where it is.
            float after = frame - FallTime, flat = 0.26f * Mathf.Exp(-0.9f * after) * Mathf.Sin(1.9f * after);
            board.Lift(1.9f - 1.75f * flat, 1f - flat);
        }

        // ---------- the cheese falls in ----------

        void Land()
        {
            (_part, _frame, _waiting) = (Part.Landing, 0, 0);
            _loose.Clear();
            board.Place(CheeseGenerator.Create(_seed, shape), Order.Cheese);
            lettering.ShowTask(5);
            scale.Hide();
            knifeHand.Hide();
            foreach (SirHand hand in scaleHands) hand.Hide();
            foreach (ClaySausage thread in threads) thread.Hide();
            foreach (Transform crumb in crumbs) crumb.gameObject.SetActive(false);
        }

        void ShowLanding()
        {
            foreach (TwinPuppet twin in twins) twin.Show(TwinPoses.Waiting(twin.Side, _waiting));
        }

        // ---------- turning, aiming, cutting ----------

        void ShowInspection()
        {
            SwipeBoard.Blade state = board.State;
            int steps = board.Steps;
            Vector3 knife = board.Knife;
            if (state != SwipeBoard.Blade.Away) lettering.HideHints();
            foreach (TwinPuppet twin in twins)
                twin.Show(state switch
                {
                    SwipeBoard.Blade.Ready => TwinPoses.WatchKnife(twin.Side, knife),
                    SwipeBoard.Blade.Touching or SwipeBoard.Blade.Inside => TwinPoses.Strain(twin.Side, knife, _frame),
                    SwipeBoard.Blade.Cancelled => steps < 4 ? TwinPoses.Strain(twin.Side, knife, _frame) : TwinPoses.Relief(twin.Side, 0),
                    _ => steps < 14 ? TwinPoses.Relief(twin.Side, steps) : TwinPoses.Waiting(twin.Side, _waiting)
                });

            switch (state)
            {
                case SwipeBoard.Blade.Ready:
                    HoldKnife(Vector3.Lerp(new(5.6f, 2.6f, 3f), GripAt(knife), Film.Key(steps, (0, 0.3f), (1, 0.5f), (2, 0.8f), (4, 1f))),
                        Film.Key(steps, (0, 0.15f), (1, 0.6f), (2, 1f)));
                    break;
                case SwipeBoard.Blade.Touching or SwipeBoard.Blade.Inside:
                    HoldKnife(GripAt(knife), 1f);
                    break;
                case SwipeBoard.Blade.Cancelled when steps < 7:
                    // Two tugs, then the knife jerks out the way it came in.
                    Vector3 back = (board.Entry - knife).normalized;
                    if (back == Vector3.zero) back = Vector3.up;
                    Vector3 tugged = GripAt(knife + back * Film.Key(steps, (0, 0f), (1, 0.08f), (2, 0.02f), (3, 0.18f), (4, 0.5f), (5, 1.4f)));
                    HoldKnife(Vector3.Lerp(tugged, new(5.8f, 3.4f, 3.2f), Film.Key(steps, (4, 0f), (5, 0.3f), (6, 0.8f))), 1f);
                    break;
                case SwipeBoard.Blade.Away when steps < 3 && board.HasPath:
                    HoldKnife(Vector3.Lerp(GripAt(knife), new(5.8f, 1.4f, 3.2f), Film.Key(steps, (0, 0.1f), (1, 0.4f), (2, 0.8f))), 1f);
                    break;
                default:
                    knifeHand.Hide();
                    break;
            }
        }

        // The middle of the blade's edge is at the point; the glove is lower and to the right.
        static Vector3 GripAt(Vector3 edge) => edge - CutGrip * new Vector3(-0.36f, 1.75f, -0.52f) * KnifeSize;

        void HoldKnife(Vector3 position, float turned) => knifeHand.Show(position, Quaternion.Slerp(ShowGrip, CutGrip, turned), KnifeSize, 0,
            new(Mathf.Max(6.4f, position.x + 3.2f), position.y * 0.45f - 3.4f, 5.4f));

        // ---------- from the cut to the reaction ----------

        void CutThrough()
        {
            (_part, _frame) = (Part.Weighing, 0);
            _exit = board.Knife;

            // The two largest pieces go to the pans, as in the prototype.
            var bySize = new List<CheesePiece>(board.Pieces);
            bySize.Sort((a, b) => b.Solid.Volume().CompareTo(a.Solid.Volume()));
            CheesePiece left = bySize[0], right = bySize[1];
            if (left.transform.position.x > right.transform.position.x) (left, right) = (right, left);
            _flights[0] = Plan(left, -1);
            _flights[1] = Plan(right, 1);
            foreach (CheesePiece piece in bySize.GetRange(2, bySize.Count - 2)) _loose.Add((piece, piece.transform.localPosition.y));

            for (int i = 0; i < threads.Length; i++)
            {
                Vector3 point = transform.TransformPoint(Film.Place(board.OnCut(0.25f + 0.25f * i)));
                _threadLeft[i] = left.transform.InverseTransformPoint(point);
                _threadRight[i] = right.transform.InverseTransformPoint(point);
            }

            double total = 0;
            var volumes = new List<double>();
            foreach (CheesePiece piece in bySize)
            {
                volumes.Add(piece.Solid.Volume());
                total += volumes[^1];
            }
            _leftShare = left.Solid.Volume() / total;
            _rightShare = right.Solid.Volume() / total;
            _error = FairShare.Error(volumes, Halves);
            _verdict = _error < evenBelow ? Verdict.Even : _error < slightBelow ? Verdict.Slight : Verdict.Big;
            var difference = (float)(_rightShare - _leftShare);
            _answer = Mathf.Sign(difference) * Mathf.Min(0.17f, 0.17f * Mathf.Sqrt(Mathf.Abs(difference) / 0.2f));
            Debug.Log($"[Motion test] cheese={_seed} shares={Texts.Percent(_leftShare)}/{Texts.Percent(_rightShare)} " +
                      $"error={Texts.Percent(_error)} reaction={_verdict}");
        }

        static Flight Plan(CheesePiece piece, int side)
        {
            Quaternion from = piece.transform.localRotation;
            List<Vector3> cuts = piece.Solid.CutNormals;
            // As in the storyboard: the left piece shows its cut to the player, the right one lies on it.
            Vector3 face = Film.Place(side < 0 ? new(0.5f, 0.16f, 0.85f) : new(-0.1f, -0.98f, 0.05f)).normalized;
            Vector3 away = Film.Place(from * piece.Away);
            away.z = 0f;
            return new Flight
            {
                Piece = piece,
                Side = side,
                From = from,
                To = cuts.Count == 0 ? from : Quaternion.FromToRotation(from * cuts[^1], face) * from,
                Start = Film.Place(piece.transform.localPosition),
                Away = away.magnitude < 0.2f ? Vector3.right * side : away.normalized
            };
        }

        /// <param name="f">Frames of the storyboard "from the cut to the scale".</param>
        void ShowWeighing(int f)
        {
            int swing = f - ScaleDown, reaction = swing - Stopped;
            if (_frame == 3) lettering.SquashTask();
            if (_frame == 4) lettering.BreakDash();
            if (reaction == Silence) lettering.ShowResult(_leftShare, _rightShare, _error);

            float tilt = f is >= 12 and < ScaleDown ? f % 4 < 2 ? 0.012f : -0.012f : Tilt(swing);
            float up = Film.Key(f, (5, -4f), (7, -3.1f), (9, -1.9f), (11, -0.6f), (12, 0.1f), (13, 0.42f), (14, 0.5f), (15, 0.45f), (16, 0.28f), (17, 0.1f), (18, 0f));
            float near = Film.Key(f, (5, 2.5f), (11, 2.3f), (12, 2f), (13, 1.6f), (14, 1.1f), (15, 0.65f), (16, 0.3f), (17, 0.1f), (18, 0f));
            if (f >= 6) scale.Show(tilt, up, near);
            ShowScaleHands(f, up, near);

            if (_frame < 5) HoldKnife(Vector3.Lerp(GripAt(_exit), new(3.6f, -2.9f, 3.4f), Film.Key(_frame, (2, 0f), (3, 0.3f), (4, 0.75f))), 1f);
            else knifeHand.Hide();

            foreach (TwinPuppet twin in twins)
            {
                int side = twin.Side;
                twin.Show(_frame < 4 ? TwinPoses.Gape(side)
                    : f < 4 ? TwinPoses.WatchKnife(side, new(0f, 1.7f))
                    : swing < 8 ? TwinPoses.Stroll(side, Film.Soft(f, 7, 19), f)
                    : reaction < 0 ? TwinPoses.FollowScale(side, swing, tilt)
                    // The laugh goes on for a while; everybody else keeps the last pose.
                    : TwinPoses.React(side, Mathf.Min(reaction, _verdict == Verdict.Big ? 77 : 41), _verdict, _leftShare < _rightShare));
            }
        }

        // The same swing for every result: it does not give the answer away before the end.
        float Tilt(int swing) => _answer * Film.Soft(swing, 9, 24) + Film.Swing(swing,
            (7, 0f), (10, -0.11f), (14, 0.15f), (18, -0.12f), (22, 0.09f), (26, -0.06f), (30, 0.035f), (34, -0.018f), (38, 0f));

        Vector3 OnThePan(Flight flight)
        {
            Transform pan = flight.Side < 0 ? scale.LeftPan : scale.RightPan;
            Vector3 p = Film.Place(transform.InverseTransformPoint(pan.position));
            p.y += 0.05f + flight.Piece.DepthBelowPivot(flight.To) * board.Size * OnPan;
            return p;
        }

        void Fly(Flight flight, float f)
        {
            int side = flight.Side;
            float g = f + KnifeOut;
            float open = Film.Curve(g, (0, 0.03f), (2, 0.03f), (3, 0.07f), (4, 0.1f), (5, 0.15f), (6, 0.21f), (7, 0.29f), (8, 0.4f), (9, 0.54f), (10, 0.7f),
                (12, 1.05f), (14, 1.42f), (16, 1.74f), (18, 1.95f), (20, 2.05f));
            // First away from the cut, wherever it goes, then each to its own side.
            Vector3 apart = flight.Start + flight.Away * open + Vector3.up * Film.Swing(g, (0, 0f), (1, 0.06f), (2.2f, -0.03f), (3.4f, 0f));
            var aside = new Vector3(side * open, Film.Curve(g, (5, 1.86f), (8, 1.84f), (12, 1.98f), (16, 2.2f), (20, 2.32f)), Mathf.Lerp(1f, 1.45f, Film.Soft(g, 8, 18)));
            Vector3 p = Vector3.Lerp(apart, aside, Film.Soft(g, 5, 14));

            if (f > 12f)
            {
                // Until the scale stands still the piece aims at the place where its pan will be.
                Vector3 rest = OnThePan(flight);
                if (f < ScaleDown) rest = new Vector3(side * 2.05f, 0.7f + flight.Piece.DepthBelowPivot(flight.To) * board.Size * OnPan, 0.75f);
                var above = new Vector3(rest.x, rest.y + (side < 0 ? 0.85f : 1.35f), 1.45f);
                p = Vector3.Lerp(p, above, Film.Soft(f, 12, 20));
                p = Vector3.Lerp(p, rest, Film.Soft(f, 18, side < 0 ? 25 : 26));
            }
            Transform piece = flight.Piece.transform;
            piece.SetLocalPositionAndRotation(Film.Place(p), Quaternion.Slerp(flight.From, flight.To, Film.Soft(f, 8, 20)));
            piece.localScale = Vector3.one * (board.Size * Mathf.Lerp(1f, OnPan, Film.Soft(f, 8, 25)));
        }

        // A curved line can cut off more than two pieces: the small ones fall on the counter.
        void Drop(CheesePiece piece, float height, float g)
        {
            Transform t = piece.transform;
            Vector3 p = t.localPosition;
            p.y = Mathf.Max(0.17f + piece.DepthBelowPivot(t.localRotation) * board.Size, height - 0.045f * g * g);
            t.localPosition = p;
        }

        void ShowThreads(float g)
        {
            for (int i = 0; i < threads.Length; i++)
            {
                int snaps = 7 + 2 * i;
                if (g < 2f || g >= snaps)
                {
                    threads[i].Hide();
                    continue;
                }
                Vector3 a = Film.Place(transform.InverseTransformPoint(_flights[0].Piece.transform.TransformPoint(_threadLeft[i])));
                Vector3 b = Film.Place(transform.InverseTransformPoint(_flights[1].Piece.transform.TransformPoint(_threadRight[i])));
                // Thinner and thinner until it snaps.
                float radius = 0.055f * Mathf.Min(1f, g - 1.5f) * Mathf.Max(0.12f, 1f - Mathf.Max(0f, g - 3f) / (snaps - 3f));
                threads[i].Show(a, (a + b) / 2f + Vector3.down * (0.025f * Mathf.Max(0f, g - 3f)), b, radius * 1.7f, radius * 0.75f, radius * 1.7f);
            }
        }

        void ShowCrumbs(float g)
        {
            float t = (g + 0.5f) / Film.FramesPerSecond;
            for (int i = 0; i < crumbs.Length; i++)
            {
                float y = _exit.y + CrumbJump[i] * t * 1.6f - 5.5f * t * t;
                crumbs[i].gameObject.SetActive(y > 0.2f && g < 12f);
                crumbs[i].localPosition = Film.Place(new(_exit.x + CrumbSpeed[i] * t * 3.4f + 0.05f * i, y, _exit.z + 0.1f * i));
            }
        }

        // The hands bring the scale over the front edge of the counter, let go and leave downwards.
        void ShowScaleHands(int f, float up, float near)
        {
            float gone = Film.Soft(f, 19, 24);
            for (int i = 0; i < scaleHands.Length; i++)
            {
                if (f is < 6 or >= 25)
                {
                    scaleHands[i].Hide();
                    continue;
                }
                int e = i == 0 ? -1 : 1;
                var p = new Vector3(e * Mathf.Lerp(0.72f, 2.3f, gone * 1.6f), Mathf.Lerp(0.42f + up, -2.4f, gone * gone), Mathf.Lerp(1f + near, 3.6f, gone));
                Quaternion q = Film.About(Vector3.forward, e * 0.25f) * Film.About(Vector3.up, e * -0.3f);
                scaleHands[i].Show(p, q, GloveSize, gone > 0.25f ? 1 : 0, new(e * 1.9f, -3.4f, 6.8f));
            }
        }

        // ---------- the same twins again: the transition between customers is not in this test ----------

        void ShowLeaving()
        {
            scale.Show(_answer, Film.Key(_frame, (0, 0f), (2, -0.15f), (8, -4f)), Film.Key(_frame, (0, 0f), (2, 1.6f), (4, 2.3f)));
            foreach (Flight flight in _flights) flight.Piece.transform.localPosition = Film.Place(OnThePan(flight));
            foreach (TwinPuppet twin in twins) twin.Show(TwinPoses.Stroll(twin.Side, 1f - Film.Soft(_frame, 1, LeaveTime), 12));
        }
    }
}
