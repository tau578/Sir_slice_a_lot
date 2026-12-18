using System.Collections.Generic;
using SliceALot.Core;
using SliceALot.Game;
using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>
    /// The cheese in front of the player. The mouse is read every frame and the cut follows its real path; only the picture
    /// is stepped. The picture of the knife may lag one or two steps behind a fast swipe.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public sealed class SwipeBoard : MonoBehaviour
    {
        public enum Blade
        {
            /// <summary>The button is not held.</summary>
            Away,
            /// <summary>The knife is at the cursor, outside the cheese.</summary>
            Ready,
            /// <summary>It presses on the cheese and has not gone in yet.</summary>
            Touching,
            Inside,
            /// <summary>The button was released inside: the cheese closes behind the knife.</summary>
            Cancelled,
            /// <summary>The cheese is cut.</summary>
            Through
        }

        const float PathStep = 0.004f;

        [Header("Scene")]
        [SerializeField] Camera view;
        [Tooltip("Mock-up units: 2 m each"), SerializeField] Transform stage;
        [Tooltip("Flattens under the knife; the anchor is inside"), SerializeField] Transform squash;
        [SerializeField] Transform anchor;
        [SerializeField] KnifeInput knife;
        [SerializeField] CutLine cutLine;
        [Tooltip("The gap behind the blade"), SerializeField] LineRenderer gap;
        [SerializeField] Material rind;
        [SerializeField] Material flesh;

        [Header("Numbers")]
        [Tooltip("Size of the cheese in mock-up units"), SerializeField] float size = 0.85f;
        [Tooltip("Rotation in degrees when the mouse is dragged by the height of the screen"), SerializeField] float degreesPerScreen = 300f;
        [Tooltip("Tail of the trail until the knife enters the cheese; the screen height is 0.5"), SerializeField] float tailLength = 0.16f;
        [SerializeField] float minimumShare = 0.02f;

        readonly List<CheesePiece> _pieces = new();
        readonly List<Vector2> _path = new();
        Carving _carving;
        KnifeStroke _stroke;
        Silhouette _silhouette;
        Viewpoint _viewpoint;
        Quaternion _aim = Quaternion.identity;
        // Indexes in the path: where the knife went in, what the picture shows, where the mouse was a step ago.
        int _entry = -1, _shown, _before;
        int _touched, _sinceCut, _sinceCancel;
        float _front, _turnClock;
        bool _held, _isCut;

        public Blade State { get; private set; }
        /// <summary>Steps since the button was pressed or released.</summary>
        public int Steps { get; private set; }
        /// <summary>Turning: steps per second, or 0 for a smooth picture. Only to compare; 12 is agreed.</summary>
        public int TurnRate { get; set; } = 12;
        public IReadOnlyList<CheesePiece> Pieces => _pieces;
        public float Size => size;
        public bool HasPath => _path.Count > 0;

        /// <summary>Where the picture of the blade is, in mock-up units.</summary>
        public Vector3 Knife => HasPath ? At(_path[Mathf.Min(_shown, _path.Count - 1)], KnifeDepth) : Vector3.zero;
        public Vector3 Entry => _entry < 0 ? Knife : At(_path[_entry], KnifeDepth);
        float KnifeDepth => Mathf.Lerp(1f, _front, 0.8f);

        /// <summary>A point on the line of the cut, 0 is where the knife went in.</summary>
        public Vector3 OnCut(float way) =>
            At(_path[Mathf.RoundToInt(Mathf.Lerp(Mathf.Max(0, _entry), _path.Count - 1, way))], Mathf.Lerp(1f, _front, 0.55f));

        void OnEnable()
        {
            knife.Rotated += Rotate;
            knife.StrokeStarted += StartStroke;
            knife.StrokeMoved += MoveStroke;
            knife.StrokeEnded += EndStroke;
        }

        void OnDisable()
        {
            knife.Rotated -= Rotate;
            knife.StrokeStarted -= StartStroke;
            knife.StrokeMoved -= MoveStroke;
            knife.StrokeEnded -= EndStroke;
        }

        public void Place(Solid solid, Quaternion rotation)
        {
            knife.enabled = false;
            RemovePieces();
            _path.Clear();
            _held = _isCut = false;
            _entry = -1;
            State = Blade.Away;
            Steps = 1000;
            gap.enabled = false;

            _carving = new Carving(solid);
            anchor.localRotation = _aim = rotation;
            anchor.localScale = Vector3.one * size;
            CheesePiece whole = CheesePiece.Create("Cheese", solid, rind, flesh);
            whole.transform.SetParent(anchor, false);
            whole.transform.localPosition = whole.Center;
            _pieces.Add(whole);
        }

        public void GiveKnife() => knife.enabled = true;

        /// <param name="height">Of the centre of the cheese, in mock-up units.</param>
        public void Lift(float height, float flat)
        {
            squash.localPosition = Film.Place(new Vector3(0f, height, 1f));
            squash.localScale = new Vector3(1f, flat, 1f);
        }

        void Update()
        {
            if (TurnRate == 12) return;
            _turnClock += Time.deltaTime;
            if (TurnRate > 0 && _turnClock < 1f / TurnRate) return;
            _turnClock = 0f;
            ShowTurn();
        }

        void ShowTurn()
        {
            if (!_held && !_isCut) anchor.localRotation = _aim;
        }

        void Rotate(Vector2 pixels)
        {
            Vector2 degrees = pixels * (degreesPerScreen / Screen.height);
            _aim = Quaternion.AngleAxis(degrees.y, view.transform.right) * Quaternion.AngleAxis(-degrees.x, view.transform.up) * _aim;
        }

        void StartStroke(Vector2 screen)
        {
            // The player aims at what is on the screen, so the cheese stays as it is shown, not where the mouse has turned it.
            _aim = anchor.localRotation;
            Quaternion toCheese = Quaternion.Inverse(_aim);
            Vector3 centre = stage.TransformPoint(Film.Place(new Vector3(0f, 1.9f, 1f)));
            _viewpoint = new Viewpoint(toCheese * (view.transform.position - centre) / (size * stage.lossyScale.x), toCheese * view.transform.rotation);
            _silhouette = new Silhouette(_carving.Whole, _viewpoint);
            _stroke = new KnifeStroke(ViewPoint(screen), tailLength, _silhouette.Contains);
            float nearest = 0f;
            foreach (Vector3 p in _carving.Whole.Positions) nearest = Mathf.Max(nearest, -(_aim * p).z);
            _front = 1f + nearest * size;

            _path.Clear();
            _path.Add(ViewPoint(screen));
            _held = true;
            _entry = -1;
            _shown = _before = _touched = Steps = 0;
            State = Blade.Ready;
        }

        void MoveStroke(Vector2 screen)
        {
            if (_stroke == null) return;
            Vector2 target = ViewPoint(screen);
            while (_stroke.MoveTo(target, out List<Vector2> line))
            {
                if (!_carving.Cut(_viewpoint, line, minimumShare)) continue;
                Follow(line[^1]);
                _isCut = true;
                _sinceCut = 0;
                knife.WaitForRelease();
                knife.enabled = false;
                return;
            }
            Follow(target);
        }

        // The path of the mouse in equal steps, for the picture.
        void Follow(Vector2 target)
        {
            while (true)
            {
                Vector2 last = _path[^1], way = target - last;
                if (way.magnitude < PathStep) return;
                Vector2 next = last + way.normalized * PathStep;
                bool was = _silhouette.Contains(last), inside = _silhouette.Contains(next);
                _path.Add(next);
                if (inside && !was && _entry < 0) (_entry, _touched) = (_path.Count - 1, 0);
            }
        }

        void EndStroke()
        {
            _stroke = null;
            cutLine.Hide();
            if (_isCut || !_held) return;
            _held = false;
            Steps = 0;
            State = _entry >= 0 && _silhouette.Contains(_path[^1]) ? Blade.Cancelled : Blade.Away;
            _sinceCancel = 0;
            if (State == Blade.Away) gap.enabled = false;
        }

        /// <summary>One step of the film.</summary>
        public void Step()
        {
            Steps++;
            if (State == Blade.Through) return;
            if (State == Blade.Cancelled) StepBack();
            else if (_held || _isCut) StepKnife();
            else if (TurnRate == 12) ShowTurn();
        }

        // The button was released inside the cheese.
        void StepBack()
        {
            int c = _sinceCancel++;
            Lift(1.9f, Film.Key(c, (0, 1f), (1, 0.96f), (2, 1.04f), (3, 1.1f), (4, 0.93f), (5, 1.05f), (6, 0.98f), (7, 1f)));
            ShowGap(Film.Key(c, (0, 1f), (3, 0.6f), (4, 0f)));
            if (c >= 7) State = Blade.Away;
        }

        void StepKnife()
        {
            int mouse = _before;
            _before = _path.Count - 1;
            // It has only grazed the edge and is outside again.
            if (!_isCut && _entry >= 0 && !_silhouette.Contains(_path[^1])) _entry = -1;
            if (_entry < 0 && !_isCut)
            {
                State = Blade.Ready;
                _shown = _path.Count - 1;
                Lift(1.9f, 1f);
                gap.enabled = false;
            }
            else if (++_touched <= (_isCut ? 1 : 2))
            {
                State = Blade.Touching;
                _shown = _entry;
                Lift(1.9f, _touched == 1 && !_isCut ? 0.92f : 0.86f);
            }
            else
            {
                State = Blade.Inside;
                // While the line is being aimed the cheese is not flattened any more: what is seen is what is cut.
                Lift(1.9f, 1f);
                if (!_isCut) _shown = Mathf.Max(_shown, mouse, _entry);
                else if (_sinceCut++ == 0) _shown = (Mathf.Max(_shown, _entry) + _path.Count - 1) / 2;
                else
                {
                    Open();
                    return;
                }
                ShowGap(1f);
            }
            if (_stroke != null) cutLine.Show(_stroke.Trail(), _stroke.TrimmedLength);
        }

        // The geometry was cut when the mouse left the cheese; now the knife on the screen is out too.
        void Open()
        {
            _shown = _path.Count - 1;
            _held = false;
            State = Blade.Through;
            Steps = 0;
            gap.enabled = false;
            RemovePieces();
            foreach (Solid solid in _carving.Pieces)
            {
                CheesePiece piece = CheesePiece.Create("Piece", solid, rind, flesh);
                Transform t = piece.transform;
                t.SetParent(stage, false);
                t.localRotation = _aim;
                t.localScale = Vector3.one * size;
                t.localPosition = squash.localPosition + _aim * piece.Center * size;
                _pieces.Add(piece);
            }
        }

        void RemovePieces()
        {
            foreach (CheesePiece piece in _pieces) Destroy(piece.gameObject);
            _pieces.Clear();
        }

        void ShowGap(float open)
        {
            const int points = 24;
            int count = _shown - _entry;
            gap.enabled = open > 0f && count > 2;
            if (!gap.enabled) return;
            gap.positionCount = points;
            gap.widthMultiplier = 0.17f * open;
            for (int i = 0; i < points; i++)
                gap.SetPosition(i, stage.TransformPoint(Film.Place(At(_path[_entry + count * i / (points - 1)], _front + 0.04f))));
        }

        Vector2 ViewPoint(Vector2 screen)
        {
            Vector3 d = view.transform.InverseTransformDirection(view.ScreenPointToRay(screen).direction);
            return new Vector2(d.x, d.y) / d.z;
        }

        // A view point at a given depth, in mock-up units.
        Vector3 At(Vector2 point, float depth)
        {
            Vector3 eye = Film.Place(stage.InverseTransformPoint(view.transform.position));
            Vector3 way = Film.Place(stage.InverseTransformDirection(view.transform.TransformDirection(new Vector3(point.x, point.y, 1f))));
            return eye + way * ((depth - eye.z) / way.z);
        }
    }
}
