using System;
using System.Collections.Generic;
using SliceALot.Core;
using SliceALot.Game;
using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>
    /// The cheese in front of the player. First the line is marked, with the rules of the grey prototype; the moment it leaves
    /// the cheese, the geometry is cut and the Sir saws along it. The cheese opens when his knife is out. With several cuts the
    /// pieces open for a moment, close again and stay in place with a thin seam until the last one.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public sealed class SwipeBoard : MonoBehaviour
    {
        public enum Blade
        {
            /// <summary>The button is not held.</summary>
            Away,
            /// <summary>The player is marking the line. There is no hand yet.</summary>
            Marking,
            /// <summary>The line is ready and the hand follows it.</summary>
            Cutting,
            /// <summary>The knife is out, but there are cuts to come: the pieces open for a moment and close again.</summary>
            Closing,
            /// <summary>The knife is out after the last cut and the cheese is open.</summary>
            Through
        }

        static readonly Vector3 Middle = new(0f, 1.9f, 1f);
        // How far the pieces stand apart on each step of Closing; the last number stays until the next cut.
        static readonly float[] Closing = { 0.04f, 0.09f, 0.12f, 0.12f, 0.1f, 0.06f, 0.03f, Seam };
        const float Seam = 0.012f;

        [Header("Scene")]
        [SerializeField] Camera view;
        [Tooltip("Mock-up units: 2 m each"), SerializeField] Transform stage;
        [Tooltip("Flattens when the cheese falls; the anchor is inside"), SerializeField] Transform squash;
        [SerializeField] Transform anchor;
        [SerializeField] KnifeInput knife;
        [SerializeField] KnifeHand hand;
        [SerializeField] CutLine cutLine;
        [Tooltip("The gap behind the blade"), SerializeField] LineRenderer gap;
        [SerializeField] Material rind;
        [SerializeField] Material flesh;

        [Header("Numbers")]
        [Tooltip("Size of the cheese in mock-up units"), SerializeField] float size = 0.85f;
        [Tooltip("Rotation in degrees when the mouse is dragged by the height of the screen"), SerializeField] float degreesPerScreen = 300f;
        [Tooltip("Tail of the trail until the line enters the cheese; the screen height is 0.5"), SerializeField] float tailLength = 0.16f;
        [SerializeField] float minimumShare = 0.02f;

        readonly List<CheesePiece> _pieces = new();
        // The marked line, every KnifeStroke.Step: view points, and the same points a little in front of the cheese.
        readonly List<Vector2> _line = new();
        readonly List<Vector3> _above = new();
        Carving _carving;
        KnifeStroke _stroke;
        Viewpoint _viewpoint;
        Quaternion _aim = Quaternion.identity;
        Vector2 _mouse;
        float _front, _dashesBefore;
        // Steps until the knife is out; zero until the film has given the cut its first frame.
        int _stepsLeft, _customers;
        float _spread;
        // Where the item is, in mock-up units, how large, and whether the right button turns it.
        Vector3 _centre = Middle;
        float _size = 1f;
        bool _turns = true;
        Solid _outline;

        public Blade State { get; private set; }
        /// <summary>Steps since the button was pressed or released.</summary>
        public int Steps { get; private set; }
        /// <summary>How many degrees the player has turned the item, there and back.</summary>
        public float Turned { get; private set; }
        public IReadOnlyList<CheesePiece> Pieces => _pieces;
        /// <summary>The item before any cut.</summary>
        public Solid Whole => _carving.Whole;
        public float Size => _size;
        /// <summary>Planned cuts still to be made. At zero the cutting goes on if somebody would get no piece.</summary>
        public int CutsLeft { get; private set; }
        /// <summary>Pieces that can be given to a customer: crumbs do not count.</summary>
        public int PieceCount { get; private set; }
        /// <summary>The planned cuts are made and there is a piece for every customer.</summary>
        public bool IsDone => CutsLeft == 0 && PieceCount >= _customers;
        /// <summary>A new piece is on the screen: for items that need colours or a shadow of their own.</summary>
        public event Action<CheesePiece> PieceMade;
        /// <summary>The hand at work; null until a line is ready.</summary>
        public SawCut Cut { get; private set; }

        /// <summary>The knife, or the end of the line while it is being marked. Mock-up units.</summary>
        public Vector3 Knife => Cut?.Point(Cut.Way) ?? At(_mouse, Mathf.Lerp(_centre.z, _front, 0.8f));

        /// <summary>A point on the line of the cut, 0 is where the knife went in.</summary>
        public Vector3 OnCut(float way) => At(_line[Mathf.RoundToInt(way * (_line.Count - 1))], Mathf.Lerp(_centre.z, _front, 0.55f));

        /// <summary>Whether the last cut left this piece to the left of its line, as the knife went.</summary>
        public bool IsLeft(CheesePiece piece) => _carving.IsLeft(piece.Solid);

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

        /// <summary>Other materials than the cheese's, for the next Place.</summary>
        public void Use(Material outside, Material inside) => (rind, flesh) = (outside, inside);

        /// <param name="cuts">How many cuts are planned: fewer are never enough.</param>
        /// <param name="customers">After the planned cuts the cutting goes on until each of them has a piece.</param>
        public void Place(Solid solid, Quaternion rotation, int cuts = 1, int customers = 0)
        {
            (_centre, _size, _turns, _outline) = (Middle, size, true, solid);
            Put(solid, rotation, cuts, customers);
        }

        /// <summary>The title of the game: it stands still, and one cut divides it.</summary>
        /// <param name="outline">The knife is inside it between the letters too.</param>
        /// <param name="centre">In mock-up units; the letters are in them already.</param>
        public void PlaceTitle(Solid letters, Solid outline, Vector3 centre)
        {
            (_centre, _size, _turns, _outline) = (centre, 1f, false, outline);
            Put(letters, Quaternion.identity, 1, 0);
            Lift(centre.y, 1f);
        }

        void Put(Solid solid, Quaternion rotation, int cuts, int customers)
        {
            knife.enabled = false;
            hand.Hide();
            RemovePieces();
            Cut = null;
            State = Blade.Away;
            Steps = 1000;
            Turned = 0f;
            gap.enabled = false;

            _carving = new Carving(solid);
            (CutsLeft, PieceCount, _customers, _spread) = (cuts, 1, customers, 0f);
            anchor.localRotation = _aim = rotation;
            anchor.localScale = Vector3.one * _size;
            ShowPieces();
        }

        /// <summary>Empties the counter.</summary>
        public void Clear()
        {
            knife.enabled = false;
            hand.Hide();
            gap.enabled = false;
            cutLine.Hide();
            Cut = null;
            State = Blade.Away;
            RemovePieces();
        }

        public void GiveKnife() => knife.enabled = true;
        public void TakeKnife() => knife.enabled = false;

        /// <param name="height">Of the centre of the cheese, in mock-up units.</param>
        public void Lift(float height, float flat)
        {
            squash.localPosition = Film.Place(new Vector3(_centre.x, height, _centre.z));
            squash.localScale = new Vector3(1f, flat, 1f);
        }

        // ---------- marking: the rules of the grey prototype ----------

        void Rotate(Vector2 pixels)
        {
            if (State != Blade.Away || !_turns) return;
            Vector2 degrees = pixels * (degreesPerScreen / Screen.height);
            Turned += degrees.magnitude;
            _aim = Quaternion.AngleAxis(degrees.y, view.transform.right) * Quaternion.AngleAxis(-degrees.x, view.transform.up) * _aim;
            anchor.localRotation = _aim;
        }

        void StartStroke(Vector2 screen)
        {
            Quaternion toCheese = Quaternion.Inverse(_aim);
            Vector3 centre = stage.TransformPoint(Film.Place(_centre));
            _viewpoint = new Viewpoint(toCheese * (view.transform.position - centre) / (_size * stage.lossyScale.x), toCheese * view.transform.rotation);
            _mouse = ViewPoint(screen);
            // The hand may still be leaving after the previous cut.
            Cut = null;
            hand.Hide();
            _stroke = new KnifeStroke(_mouse, tailLength, new Silhouette(_outline, _viewpoint).Contains);
            float nearest = 0f;
            foreach (Vector3 p in _carving.Whole.Positions) nearest = Mathf.Max(nearest, -(_aim * p).z);
            _front = _centre.z + nearest * _size;
            Steps = 0;
            State = Blade.Marking;
        }

        void MoveStroke(Vector2 screen)
        {
            if (_stroke == null) return;
            _mouse = ViewPoint(screen);
            while (_stroke.MoveTo(_mouse, out List<Vector2> line))
            {
                if (!_carving.Cut(_viewpoint, line, minimumShare)) continue;
                CutsLeft = Mathf.Max(0, CutsLeft - 1);
                PieceCount = _carving.CountPieces(minimumShare);
                StartCut(line);
                return;
            }
            cutLine.Show(_stroke.Trail(), _stroke.TrimmedLength);
        }

        void EndStroke()
        {
            _stroke = null;
            if (State != Blade.Marking) return;
            cutLine.Hide();
            Steps = 0;
            State = Blade.Away;
        }

        // ---------- cutting: the shares are already decided, the rest is a picture ----------

        void StartCut(List<Vector2> line)
        {
            float marked = _stroke.TrimmedLength + (_stroke.Trail().Count - 1) * KnifeStroke.Step;
            Resample(line);
            _dashesBefore = marked - (_line.Count - 1) * KnifeStroke.Step;

            var relief = new Relief(_carving.Whole, _viewpoint);
            float[] real = _line.ConvertAll(relief.Depth).ToArray();
            // The ends are outside the silhouette: there the depth of the nearest point of the cheese is taken.
            int first = Array.FindIndex(real, float.IsFinite);
            for (int i = 0; i < real.Length; i++)
                if (!float.IsFinite(real[i])) real[i] = real[i < first ? first : i - 1];
            // Without falling into the eyes of the cheese.
            float[] even = Film.Smooth(real, 60);
            var surface = new Vector3[real.Length];
            _above.Clear();
            for (int i = 0; i < real.Length; i++)
            {
                surface[i] = OnStage(_line[i], even[i]);
                _above.Add(stage.TransformPoint(Film.Place(OnStage(_line[i], Mathf.Min(even[i], real[i]) - 0.13f / _size))));
            }
            Cut = new SawCut(surface, Film.Place(stage.InverseTransformPoint(view.transform.position)));
            _stepsLeft = 0;
            State = Blade.Cutting;
            knife.WaitForRelease();
            knife.enabled = false;
            ShowDashes();
        }

        // Equal steps, as in the trail: the hand and the dashes count on them.
        void Resample(List<Vector2> line)
        {
            _line.Clear();
            _line.Add(line[0]);
            for (int i = 1; i < line.Count;)
            {
                Vector2 way = line[i] - _line[^1];
                if (way.magnitude < KnifeStroke.Step) i++;
                else _line.Add(_line[^1] + way.normalized * KnifeStroke.Step);
            }
        }

        /// <summary>One step of the film.</summary>
        public void Step()
        {
            Steps++;
            if (State == Blade.Cutting && _stepsLeft > 0 && --_stepsLeft == 0) Open();
            else if (State == Blade.Closing) Close();
        }

        /// <summary>The hand and the cheese under it, on every frame of the screen.</summary>
        /// <param name="frames">How much time has passed, in frames of 1/12 of a second.</param>
        /// <param name="clock">The fraction of the present step.</param>
        public void Show(float frames, float clock)
        {
            if (Cut == null) return;
            if (State == Blade.Cutting && _stepsLeft == 0)
            {
                _stepsLeft = Cut.FitSteps(clock);
                return;
            }
            hand.Follow(Cut, frames / Film.FramesPerSecond);
            if (State != Blade.Cutting) return;
            squash.localPosition = Film.Place(_centre + Cut.CheeseShift);
            ShowDashes();
            ShowGap();
        }

        void Open()
        {
            Steps = 0;
            gap.enabled = false;
            cutLine.Hide();
            squash.localPosition = Film.Place(_centre);
            ShowPieces();
            if (!IsDone)
            {
                State = Blade.Closing;
                Close();
                return;
            }
            State = Blade.Through;
            foreach (CheesePiece piece in _pieces)
            {
                Transform t = piece.transform;
                t.SetParent(stage, false);
                t.localRotation = _aim;
                t.localScale = Vector3.one * _size;
                t.localPosition = Film.Place(_centre) + _aim * (piece.Center + piece.Away * _spread) * _size;
            }
        }

        void Close()
        {
            Spread(Closing[Mathf.Min(Steps, Closing.Length - 1)]);
            if (Steps < Closing.Length - 1) return;
            Steps = 1000;
            State = Blade.Away;
            GiveKnife();
        }

        // A piece the knife did not touch stays the same.
        void ShowPieces()
        {
            var solids = new HashSet<Solid>(_carving.Pieces);
            for (int i = _pieces.Count - 1; i >= 0; i--)
            {
                if (solids.Remove(_pieces[i].Solid)) continue;
                Destroy(_pieces[i].gameObject);
                _pieces.RemoveAt(i);
            }
            foreach (Solid solid in solids)
            {
                CheesePiece piece = CheesePiece.Create("Piece", solid, rind, flesh);
                piece.transform.SetParent(anchor, false);
                _pieces.Add(piece);
                PieceMade?.Invoke(piece);
            }
            Spread(_spread);
        }

        void Spread(float distance)
        {
            _spread = distance;
            foreach (CheesePiece piece in _pieces) piece.transform.localPosition = piece.Center + piece.Away * distance;
        }

        void RemovePieces()
        {
            foreach (CheesePiece piece in _pieces) Destroy(piece.gameObject);
            _pieces.Clear();
        }

        // Only what is still ahead of the knife.
        void ShowDashes()
        {
            int from = Cut.IndexAt(Cut.Way), left = _line.Count - from;
            cutLine.Show(_line.GetRange(from, left), _dashesBefore + from * KnifeStroke.Step, _above.GetRange(from, left));
        }

        void ShowGap()
        {
            const int points = 24;
            gap.enabled = Cut.Way > 0.03f;
            if (!gap.enabled) return;
            gap.positionCount = points;
            for (int i = 0; i < points; i++) gap.SetPosition(i, Cut.Point(_above, Cut.Way * i / (points - 1)));
            // As wide as the pieces stand apart when it opens, and it takes half a unit behind the blade to get there.
            gap.widthMultiplier = 0.12f;
            var width = new Keyframe[7];
            for (int i = 0; i < width.Length; i++)
            {
                float at = i / (width.Length - 1f);
                width[i] = new Keyframe(at, Mathf.Pow(Mathf.Clamp01((1f - at) * Cut.Way / 0.5f), 0.6f));
            }
            gap.widthCurve = new AnimationCurve(width);
        }

        // ---------- coordinates ----------

        Vector2 ViewPoint(Vector2 screen)
        {
            Vector3 d = view.transform.InverseTransformDirection(view.ScreenPointToRay(screen).direction);
            return new Vector2(d.x, d.y) / d.z;
        }

        // A view point at a depth counted in the cheese's own units, as Viewpoint counts it.
        Vector3 OnStage(Vector2 point, float depth) => _centre + Film.Place(_aim * _viewpoint.PointAt(point, depth) * _size);

        // A view point at a given z. Both in mock-up units.
        Vector3 At(Vector2 point, float z)
        {
            Vector3 eye = Film.Place(stage.InverseTransformPoint(view.transform.position));
            Vector3 way = Film.Place(stage.InverseTransformDirection(view.transform.TransformDirection(new Vector3(point.x, point.y, 1f))));
            return eye + way * ((z - eye.z) / way.z);
        }
    }
}
