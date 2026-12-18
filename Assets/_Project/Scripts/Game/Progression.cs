using System;
using System.Collections;
using System.Collections.Generic;
using SliceALot.Core;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SliceALot.Game
{
    /// <summary>The whole game in a row: ten orders, the epilogue, the list of errors.</summary>
    public sealed class Progression : MonoBehaviour
    {
        const double NotPlayed = -1;

        [Header("Scene")]
        [SerializeField] CuttingBoard board;
        [SerializeField] PanScale scale;
        [Tooltip("One for each customer when the order is not in half"), SerializeField] KitchenScale kitchenScale;
        [Tooltip("The middle of the row of pieces"), SerializeField] Transform row;
        [SerializeField] Transform crumbPlace;
        [SerializeField] ProgressionHud hud;
        [SerializeField] CinemachineCamera inspectCamera;
        [SerializeField] CinemachineCamera weighCamera;
        [SerializeField] CinemachineCamera rowCamera;

        [Header("Start")]
        [Tooltip("Order to begin with: 1 to 10, 11 is the epilogue. In Play Mode press 1 to 9, 0 or minus"), Range(1, 11), SerializeField] int firstOrder = 1;
        [Tooltip("Number of the first set of shapes; 0 is random"), SerializeField] int firstSeed;

        [Header("Time, seconds")]
        [SerializeField] float travelTime = 0.8f;
        [SerializeField] float weighTime = 2.4f;
        [Tooltip("How long the cut Moon hangs before the list"), SerializeField] float epilogueTime = 2f;

        [Header("Layout")]
        [Tooltip("Width for all the kitchen scales in a row"), SerializeField] float rowWidth = 11f;
        [Tooltip("Widest piece that fits a pan"), SerializeField] float panWidth = 2.8f;
        [Tooltip("Largest size of a kitchen scale: with few customers there is room for more"), SerializeField] float largestScale = 1.5f;
        [Tooltip("Labels are in front of the pans, towards the camera"), SerializeField] float labelOffset = 1.5f;
        [Tooltip("Labels are in front of the kitchen scales"), SerializeField] float rowLabelOffset = 0.7f;

        readonly double[] _errors = new double[Order.All.Length];
        readonly List<KitchenScale> _kitchenScales = new();
        int _index, _seed;
        float _startedAt, _cutTime;

        Order Current => Order.All[_index];

        // Crooked cheeses must differ from each other within one game.
        int Shape => _seed * Order.All.Length + _index;

        void Awake()
        {
            _seed = firstSeed != 0 ? firstSeed : Environment.TickCount & 0xFFFFFF;
            Array.Fill(_errors, NotPlayed);
        }

        void OnEnable()
        {
            board.CutMade += OnCut;
            board.Finished += OnFinished;
            hud.NextClicked += Next;
            hud.AgainClicked += Again;
        }

        void OnDisable()
        {
            board.CutMade -= OnCut;
            board.Finished -= OnFinished;
            hud.NextClicked -= Next;
            hud.AgainClicked -= Again;
        }

        void Start() => Begin(firstOrder - 1);

        void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            for (int i = 0; i < Order.All.Length; i++)
                if (keyboard[i < 10 ? Key.Digit1 + i : Key.Minus].wasPressedThisFrame) Begin(i);
        }

        void Next() => Begin(_index + 1);

        void Again()
        {
            _seed++;
            Array.Fill(_errors, NotPlayed);
            Begin(0);
        }

        void Begin(int index)
        {
            StopAllCoroutines();
            _index = index;
            _startedAt = Time.time;
            board.Place(ItemGenerator.Create(Current.Item, Shape), Current.View, Current.Cuts, Current.Shares.Length);
            // After Place: it removes the pieces that lie on the plates.
            foreach (KitchenScale each in _kitchenScales) Destroy(each.gameObject);
            _kitchenScales.Clear();
            scale.gameObject.SetActive(Current.IsHalves);
            scale.Clear();
            LookThrough(inspectCamera);
            hud.ShowOrder(Current, index);
            hud.ShowCutting(board.CutsLeft, board.PieceCount);
        }

        void LookThrough(CinemachineCamera chosen)
        {
            foreach (CinemachineCamera each in new[] { inspectCamera, weighCamera, rowCamera })
                each.Priority = each == chosen ? 10 : 0;
        }

        void OnCut()
        {
            _cutTime = Time.time - _startedAt;
            if (board.IsDone) hud.ShowNothing();
            else hud.ShowCutting(board.CutsLeft, board.PieceCount);
        }

        void OnFinished() => StartCoroutine(Current.IsWeighed ? Weigh() : EndGame());

        IEnumerator EndGame()
        {
            yield return new WaitForSeconds(epilogueTime);
            var errors = new List<double>();
            var line = new List<string>();
            for (int i = 0; i < Order.All.Length; i++)
            {
                if (!Order.All[i].IsWeighed) continue;
                errors.Add(_errors[i]);
                line.Add(_errors[i] < 0 ? "-" : Texts.Percent(_errors[i]));
            }
            hud.ShowSummary(errors);
            Debug.Log($"[Playtest] game over, set={_seed} errors={string.Join(" ", line)}");
        }

        IEnumerator Weigh()
        {
            Order order = Current;
            // Equal shares are handed out from left to right, so that the pieces do not cross in the air.
            var pieces = new List<CheesePiece>(board.Pieces);
            pieces.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            var volumes = new List<double>();
            double total = 0, owed = 0;
            foreach (CheesePiece piece in pieces)
            {
                volumes.Add(piece.Solid.Volume());
                total += volumes[^1];
            }
            foreach (double share in order.Shares) owed += share;
            int[] given = FairShare.Assign(volumes, order.Shares);
            SortEqualShares(given, order.Shares);

            var crumbs = new List<int>();
            for (int i = 0; i < pieces.Count; i++)
                if (Array.IndexOf(given, i) < 0) crumbs.Add(i);

            bool onPans = order.IsHalves;
            int places = onPans ? 2 : order.Shares.Length + (crumbs.Count > 0 ? 1 : 0);
            float step = rowWidth / Mathf.Max(places, 3);
            float widest = 0f;
            foreach (CheesePiece piece in pieces) widest = Mathf.Max(widest, 2f * piece.HalfWidth(Laid(piece)));
            // One scale for all: otherwise the pieces could not be compared by eye.
            float scaleSize = Mathf.Min(largestScale, step / (kitchenScale.PlateWidth * 1.05f));
            float size = Mathf.Min(1f, (onPans ? panWidth : kitchenScale.PlateWidth * scaleSize) / widest);

            var moves = new List<Carry>();
            var tags = new List<ShareTag>();
            for (int i = 0; i < order.Shares.Length; i++)
            {
                double fair = order.Shares[i] / owed;
                Transform support = onPans ? i == 0 ? scale.LeftPan : scale.RightPan : AddKitchenScale(i, fair).Plate;
                if (given[i] >= 0) moves.Add(new Carry(pieces[given[i]], support, Vector3.zero, Laid(pieces[given[i]]), size));
                Vector3 label = onPans ? new Vector3(support.position.x, row.position.y, support.position.z) : row.position + PlaceInRow(i);
                tags.Add(new ShareTag(order.People[i], given[i] < 0 ? 0 : volumes[given[i]] / total, fair,
                    label + Vector3.back * (onPans ? labelOffset : rowLabelOffset)));
            }
            if (crumbs.Count > 0)
            {
                Transform support = onPans ? crumbPlace : row;
                Vector3 middle = onPans ? Vector3.zero : PlaceInRow(places - 1);
                double share = 0;
                for (int i = 0; i < crumbs.Count; i++)
                {
                    CheesePiece crumb = pieces[crumbs[i]];
                    Vector3 offset = middle + Vector3.right * ((i - (crumbs.Count - 1) * 0.5f) * 0.4f);
                    moves.Add(new Carry(crumb, support, offset, Laid(crumb), size));
                    share += volumes[crumbs[i]] / total;
                }
                tags.Add(new ShareTag("crumbs", share, 0, support.position + middle + Vector3.back * (onPans ? 0.3f : rowLabelOffset)));
            }

            LookThrough(onPans ? weighCamera : rowCamera);
            yield return Tween.Run(travelTime, k =>
            {
                foreach (Carry move in moves) move.Apply(k);
            });
            foreach (Carry move in moves) move.Finish();
            if (onPans) scale.Weigh((float)tags[0].Share, (float)tags[1].Share);
            for (int i = 0; i < _kitchenScales.Count; i++) _kitchenScales[i].Weigh(tags[i].Share);
            yield return new WaitForSeconds(weighTime);

            double error = FairShare.Error(volumes, order.Shares);
            _errors[_index] = error;
            hud.ShowResult(tags, error);
            var shares = new List<string>();
            foreach (ShareTag tag in tags) shares.Add(Texts.Percent(tag.Share));
            Debug.Log($"[Playtest] order={_index + 1} {order.Id} shape={Shape} shares={string.Join("/", shares)} " +
                      $"error={Texts.Percent(error)} pieces={pieces.Count} time={_cutTime:0.0}s");

            KitchenScale AddKitchenScale(int place, double fair)
            {
                KitchenScale added = Instantiate(kitchenScale, row.position + PlaceInRow(place), Quaternion.identity);
                added.transform.localScale = Vector3.one * scaleSize;
                added.Clear(fair);
                _kitchenScales.Add(added);
                return added;
            }

            Vector3 PlaceInRow(int place) => Vector3.right * ((place - (places - 1) * 0.5f) * step);
            Quaternion Laid(CheesePiece piece) => order.LiesOnCut ? Carry.CutSideDown(piece) : Quaternion.identity;
        }

        // The pieces are numbered from left to right: people owed the same get them in that order.
        static void SortEqualShares(int[] given, double[] shares)
        {
            for (int i = 0; i < given.Length; i++)
                for (int j = i + 1; j < given.Length; j++)
                    if (shares[i] == shares[j] && given[j] >= 0 && given[j] < given[i])
                        (given[i], given[j]) = (given[j], given[i]);
        }
    }
}
