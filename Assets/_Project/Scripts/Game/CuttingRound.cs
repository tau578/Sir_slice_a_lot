using System;
using System.Collections;
using System.Collections.Generic;
using SliceALot.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>One attempt: inspection, cut, scale, result, new shape.</summary>
    public sealed class CuttingRound : MonoBehaviour
    {
        static readonly double[] Halves = { 1, 1 };

        [Header("Scene")]
        [SerializeField] Camera view;
        [SerializeField] Transform cheeseAnchor;
        [SerializeField] Transform crumbPlace;
        [SerializeField] KnifeInput knife;
        [SerializeField] CutLine cutLine;
        [SerializeField] PanScale scale;
        [SerializeField] Hud hud;
        [SerializeField] CinemachineCamera inspectCamera;
        [SerializeField] CinemachineCamera weighCamera;
        [SerializeField] Material rind;
        [SerializeField] Material flesh;

        [Header("Shape")]
        [SerializeField] CheeseShape shape = CheeseShape.Default;
        [Tooltip("Number of the first shape; 0 is random"), SerializeField] int firstSeed;

        [Header("Inspection")]
        [Tooltip("Rotation in degrees when the mouse is dragged by the height of the screen"), SerializeField] float degreesPerScreen = 300f;

        [Header("Knife")]
        [Tooltip("Tail of the trail until the knife enters the cheese; the screen height is 0.63"), SerializeField] float tailLength = 0.2f;
        [Tooltip("If the smaller piece is below this share, the knife only grazed the edge and there is no cut"), SerializeField] float minimumShare = 0.02f;

        [Header("Time, seconds")]
        [SerializeField] float splitTime = 0.35f;
        [SerializeField] float splitHold = 0.35f;
        [SerializeField] float travelTime = 0.8f;
        [SerializeField] float weighTime = 2.4f;
        [SerializeField] float splitDistance = 0.3f;

        readonly List<CheesePiece> _pieces = new();
        CheesePiece _cheese;
        CinemachineBrain _brain;
        KnifeStroke _stroke;
        Viewpoint _viewpoint;
        int _seed, _attempt;
        float _startedAt;

        void Awake()
        {
            _seed = firstSeed != 0 ? firstSeed : Environment.TickCount & 0xFFFFFF;
            _brain = view.GetComponent<CinemachineBrain>();
        }

        void OnEnable()
        {
            knife.Rotated += Rotate;
            knife.StrokeStarted += StartStroke;
            knife.StrokeMoved += MoveStroke;
            knife.StrokeEnded += EndStroke;
            hud.AgainClicked += NextCheese;
        }

        void OnDisable()
        {
            knife.Rotated -= Rotate;
            knife.StrokeStarted -= StartStroke;
            knife.StrokeMoved -= MoveStroke;
            knife.StrokeEnded -= EndStroke;
            hud.AgainClicked -= NextCheese;
        }

        void Start() => StartRound();

        void NextCheese()
        {
            _seed++;
            StartRound();
        }

        void StartRound()
        {
            foreach (CheesePiece piece in _pieces) Destroy(piece.gameObject);
            _pieces.Clear();

            _attempt++;
            _startedAt = Time.time;
            cheeseAnchor.rotation = Quaternion.identity;
            _cheese = CheesePiece.Create("Cheese", CheeseGenerator.Create(_seed, shape), rind, flesh);
            _cheese.transform.SetParent(cheeseAnchor, false);

            scale.Clear();
            inspectCamera.Priority = 10;
            weighCamera.Priority = 0;
            hud.ShowInspect();
            StartCoroutine(GiveKnife());
        }

        // The silhouette is computed at the start of a swipe, so the camera must have stopped by then.
        IEnumerator GiveKnife()
        {
            knife.enabled = false;
            // The camera move does not start at once, so checking IsBlending alone is not enough.
            while (!ReferenceEquals(_brain.ActiveVirtualCamera, inspectCamera) || _brain.IsBlending) yield return null;
            knife.enabled = true;
        }

        void Rotate(Vector2 pixels)
        {
            Vector2 degrees = pixels * (degreesPerScreen / Screen.height);
            cheeseAnchor.Rotate(view.transform.up, -degrees.x, Space.World);
            cheeseAnchor.Rotate(view.transform.right, degrees.y, Space.World);
        }

        void StartStroke(Vector2 screen)
        {
            Transform t = _cheese.transform;
            _viewpoint = new Viewpoint(t.InverseTransformPoint(view.transform.position),
                Quaternion.Inverse(t.rotation) * view.transform.rotation);
            var silhouette = new Silhouette(_cheese.Solid, _viewpoint);
            _stroke = new KnifeStroke(ViewPoint(screen), tailLength, silhouette.Contains);
        }

        void MoveStroke(Vector2 screen)
        {
            Vector2 target = ViewPoint(screen);
            while (_stroke.MoveTo(target, out List<Vector2> line))
                if (TryCut(line)) return;
            cutLine.Show(_stroke.Trail(), _stroke.TrimmedLength);
        }

        void EndStroke()
        {
            _stroke = null;
            cutLine.Hide();
        }

        Vector2 ViewPoint(Vector2 screen)
        {
            Vector3 d = view.transform.InverseTransformDirection(view.ScreenPointToRay(screen).direction);
            return new Vector2(d.x, d.y) / d.z;
        }

        bool TryCut(List<Vector2> line)
        {
            List<Solid> left = new(), right = new();
            SolidSlicer.Cut(_cheese.Solid, _viewpoint, line, left, right);
            if (left.Count == 0 || right.Count == 0 || IsScratch(left, right)) return false;

            float inspectTime = Time.time - _startedAt;
            knife.enabled = false;
            hud.ShowNothing();
            Transform t = _cheese.transform;
            // The left piece's cut faces away from it, so the piece itself moves the opposite way.
            Vector3 toLeft = t.rotation * -left[0].CutNormals[^1];
            foreach (Solid solid in left) _pieces.Add(Separate(solid, t));
            foreach (Solid solid in right) _pieces.Add(Separate(solid, t));
            Destroy(_cheese.gameObject);
            StartCoroutine(Weigh(toLeft, left.Count, inspectTime));
            return true;
        }

        bool IsScratch(List<Solid> left, List<Solid> right)
        {
            double leftVolume = 0, rightVolume = 0;
            foreach (Solid solid in left) leftVolume += solid.Volume();
            foreach (Solid solid in right) rightVolume += solid.Volume();
            return Math.Min(leftVolume, rightVolume) < minimumShare * (leftVolume + rightVolume);
        }

        CheesePiece Separate(Solid solid, Transform source)
        {
            Vector3 center = solid.Centroid();
            solid.Transform(-center, 1f);
            CheesePiece piece = CheesePiece.Create("Piece", solid, rind, flesh);
            piece.transform.SetPositionAndRotation(source.TransformPoint(center), source.rotation);
            return piece;
        }

        IEnumerator Weigh(Vector3 toLeft, int leftCount, float inspectTime)
        {
            var from = new Vector3[_pieces.Count];
            for (int i = 0; i < from.Length; i++) from[i] = _pieces[i].transform.position;
            yield return Animate(splitTime, k =>
            {
                for (int i = 0; i < _pieces.Count; i++)
                    _pieces[i].transform.position = from[i] + toLeft * ((i < leftCount ? k : -k) * splitDistance);
            });
            yield return new WaitForSeconds(splitHold);

            // The two largest pieces go to the pans; the rest are crumbs.
            var bySize = new List<CheesePiece>(_pieces);
            bySize.Sort((a, b) => b.Solid.Volume().CompareTo(a.Solid.Volume()));
            CheesePiece left = bySize[0], right = bySize[1];
            if (left.transform.position.x > right.transform.position.x) (left, right) = (right, left);

            inspectCamera.Priority = 0;
            weighCamera.Priority = 10;
            var moves = new List<Move> { new(left, scale.LeftPan, Vector3.zero), new(right, scale.RightPan, Vector3.zero) };
            for (int i = 2; i < bySize.Count; i++)
                moves.Add(new Move(bySize[i], crumbPlace, Vector3.right * ((i - 2) * 0.5f)));
            yield return Animate(travelTime, k =>
            {
                foreach (Move move in moves) move.Apply(k);
            });
            foreach (Move move in moves) move.Finish();

            double total = 0;
            var volumes = new List<double>();
            foreach (CheesePiece piece in _pieces)
            {
                volumes.Add(piece.Solid.Volume());
                total += volumes[^1];
            }
            double leftShare = left.Solid.Volume() / total, rightShare = right.Solid.Volume() / total;
            double error = FairShare.Error(volumes, Halves);
            scale.Weigh((float)leftShare, (float)rightShare);
            yield return new WaitForSeconds(weighTime);

            hud.ShowResult(leftShare, rightShare, error);
            Debug.Log($"[Playtest] attempt={_attempt} shape={_seed} shares={Texts.Percent(leftShare)}/{Texts.Percent(rightShare)} " +
                      $"error={Texts.Percent(error)} pieces={_pieces.Count} inspection={inspectTime:0.0}s");
        }

        static IEnumerator Animate(float duration, Action<float> apply)
        {
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                apply(Mathf.SmoothStep(0f, 1f, time / duration));
                yield return null;
            }
            apply(1f);
        }

        /// <summary>Moves a piece onto its support, cut side down.</summary>
        sealed class Move
        {
            readonly Transform _piece, _support;
            readonly Vector3 _from, _offset;
            readonly Quaternion _fromRotation, _toRotation;

            public Move(CheesePiece piece, Transform support, Vector3 offset)
            {
                _piece = piece.transform;
                _support = support;
                _from = _piece.position;
                _fromRotation = _piece.rotation;
                Vector3 cut = _fromRotation * piece.Solid.CutNormals[^1];
                _toRotation = Quaternion.FromToRotation(cut, Vector3.down) * _fromRotation;
                _offset = offset + Vector3.up * piece.DepthBelowPivot(_toRotation);
            }

            public void Apply(float k)
            {
                _piece.SetPositionAndRotation(
                    Vector3.Lerp(_from, _support.position + _offset, k),
                    Quaternion.Slerp(_fromRotation, _toRotation, k));
            }

            public void Finish() => _piece.SetParent(_support, true);
        }
    }
}
