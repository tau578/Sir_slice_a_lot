using System;
using System.Collections;
using System.Collections.Generic;
using SliceALot.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>
    /// The item in front of the player: rotation, the knife, the cuts. Until the last cut the pieces stay
    /// together and rotate as one item.
    /// </summary>
    public sealed class CuttingBoard : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField] Camera view;
        [SerializeField] Transform anchor;
        [SerializeField] KnifeInput knife;
        [SerializeField] CutLine cutLine;
        [SerializeField] CinemachineCamera inspectCamera;
        [SerializeField] Material rind;
        [SerializeField] Material flesh;
        [Tooltip("The outside of a cheese: rind and the walls of the eyes"), SerializeField] Material cheeseRind;
        [Tooltip("The cut of a cheese"), SerializeField] Material cheeseFlesh;

        [Header("Inspection")]
        [Tooltip("Rotation in degrees when the mouse is dragged by the height of the screen"), SerializeField] float degreesPerScreen = 300f;

        [Header("Knife")]
        [Tooltip("Tail of the trail until the knife enters the item; the screen height is 0.63"), SerializeField] float tailLength = 0.2f;
        [Tooltip("If less than this share would be cut off, the knife only grazed the edge and there is no cut. A smaller piece is a crumb and does not count as a piece for a customer"), SerializeField] float minimumShare = 0.02f;

        [Header("Pieces moving apart")]
        [Tooltip("Seconds"), SerializeField] float splitTime = 0.35f;
        [Tooltip("Seconds"), SerializeField] float splitHold = 0.35f;
        [SerializeField] float splitDistance = 0.3f;
        [Tooltip("How far the pieces open after a cut that is not the last"), SerializeField] float openDistance = 0.12f;
        [Tooltip("The seam that stays between the pieces until the last cut"), SerializeField] float seam = 0.012f;

        readonly List<CheesePiece> _pieces = new();
        CinemachineBrain _brain;
        Carving _carving;
        KnifeStroke _stroke;
        Viewpoint _viewpoint;
        int _customers;
        float _spread;

        public event Action CutMade;
        /// <summary>The last cut is made and the pieces have moved apart.</summary>
        public event Action Finished;

        public IReadOnlyList<CheesePiece> Pieces => _pieces;

        /// <summary>Planned cuts still to be made. At zero the cutting goes on if somebody would get no piece.</summary>
        public int CutsLeft { get; private set; }
        /// <summary>Pieces that can be given to a customer: crumbs do not count.</summary>
        public int PieceCount { get; private set; }
        /// <summary>The planned cuts are made and there is a piece for every customer.</summary>
        public bool IsDone => CutsLeft == 0 && PieceCount >= _customers;

        void Awake() => _brain = view.GetComponent<CinemachineBrain>();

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

        /// <summary>Replaces the previous item and all its pieces, wherever they are now.</summary>
        /// <param name="cuts">How many cuts are planned: fewer are never enough.</param>
        /// <param name="customers">After the planned cuts the cutting goes on until each of them has a piece.</param>
        public void Place(Solid solid, Quaternion rotation, int cuts, int customers = 0)
        {
            StopAllCoroutines();
            knife.enabled = false;
            foreach (CheesePiece piece in _pieces) Destroy(piece.gameObject);
            _pieces.Clear();

            anchor.rotation = rotation;
            _carving = new Carving(solid);
            CutsLeft = cuts;
            PieceCount = 1;
            _customers = customers;
            _spread = 0f;
            ShowPieces();
            StartCoroutine(GiveKnife());
        }

        // The silhouette is computed at the start of a swipe, so the camera must have stopped by then.
        IEnumerator GiveKnife()
        {
            // The camera move does not start at once, so checking IsBlending alone is not enough.
            while (!ReferenceEquals(_brain.ActiveVirtualCamera, inspectCamera) || _brain.IsBlending) yield return null;
            knife.enabled = true;
        }

        void Rotate(Vector2 pixels)
        {
            Vector2 degrees = pixels * (degreesPerScreen / Screen.height);
            anchor.Rotate(view.transform.up, -degrees.x, Space.World);
            anchor.Rotate(view.transform.right, degrees.y, Space.World);
        }

        void StartStroke(Vector2 screen)
        {
            _viewpoint = new Viewpoint(anchor.InverseTransformPoint(view.transform.position),
                Quaternion.Inverse(anchor.rotation) * view.transform.rotation);
            // The seams do not count as outside: the knife must cross the whole item, not one piece.
            var silhouette = new Silhouette(_carving.Whole, _viewpoint);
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
            if (!_carving.Cut(_viewpoint, line, minimumShare)) return false;
            CutsLeft = Mathf.Max(0, CutsLeft - 1);
            PieceCount = _carving.CountPieces(minimumShare);
            knife.enabled = false;
            knife.WaitForRelease();
            ShowPieces();
            StartCoroutine(IsDone ? MoveApart() : Open());
            CutMade?.Invoke();
            return true;
        }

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
                bool cheese = solid.Body != null;
                CheesePiece piece = CheesePiece.Create("Piece", solid, cheese ? cheeseRind : rind, cheese ? cheeseFlesh : flesh);
                piece.transform.SetParent(anchor, false);
                _pieces.Add(piece);
            }
            Spread(_spread);
        }

        void Spread(float distance)
        {
            _spread = distance;
            foreach (CheesePiece piece in _pieces) piece.transform.localPosition = piece.Center + piece.Away * distance;
        }

        IEnumerator Open()
        {
            float from = _spread;
            yield return Tween.Run(splitTime * 0.5f, k => Spread(Mathf.Lerp(from, openDistance, k)));
            yield return Tween.Run(splitTime * 0.5f, k => Spread(Mathf.Lerp(openDistance, seam, k)));
            knife.enabled = true;
        }

        IEnumerator MoveApart()
        {
            float from = _spread;
            yield return Tween.Run(splitTime, k => Spread(Mathf.Lerp(from, splitDistance, k)));
            yield return new WaitForSeconds(splitHold);
            Finished?.Invoke();
        }
    }
}
