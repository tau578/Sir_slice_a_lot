using System;
using System.Collections;
using System.Collections.Generic;
using SliceALot.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>The first prototype: one cheese, one cut in half, the scale, the result, a new shape.</summary>
    public sealed class CuttingRound : MonoBehaviour
    {
        static readonly double[] Halves = { 1, 1 };

        [Header("Scene")]
        [SerializeField] CuttingBoard board;
        [SerializeField] Transform crumbPlace;
        [SerializeField] PanScale scale;
        [SerializeField] Hud hud;
        [SerializeField] CinemachineCamera inspectCamera;
        [SerializeField] CinemachineCamera weighCamera;

        [Header("Shape")]
        [SerializeField] CheeseShape shape = CheeseShape.Default;
        [Tooltip("Number of the first shape; 0 is random"), SerializeField] int firstSeed;

        [Header("Time, seconds")]
        [SerializeField] float travelTime = 0.8f;
        [SerializeField] float weighTime = 2.4f;

        int _seed, _attempt;
        float _startedAt, _inspectTime;

        void Awake() => _seed = firstSeed != 0 ? firstSeed : Environment.TickCount & 0xFFFFFF;

        void OnEnable()
        {
            board.CutMade += OnCut;
            board.Finished += OnFinished;
            hud.AgainClicked += NextCheese;
        }

        void OnDisable()
        {
            board.CutMade -= OnCut;
            board.Finished -= OnFinished;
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
            _attempt++;
            _startedAt = Time.time;
            board.Place(CheeseGenerator.Create(_seed, shape), Quaternion.identity, 1);
            scale.Clear();
            inspectCamera.Priority = 10;
            weighCamera.Priority = 0;
            hud.ShowInspect();
        }

        void OnCut(int cutsLeft)
        {
            _inspectTime = Time.time - _startedAt;
            hud.ShowNothing();
        }

        void OnFinished() => StartCoroutine(Weigh());

        IEnumerator Weigh()
        {
            // The two largest pieces go to the pans; the rest are crumbs.
            var bySize = new List<CheesePiece>(board.Pieces);
            bySize.Sort((a, b) => b.Solid.Volume().CompareTo(a.Solid.Volume()));
            CheesePiece left = bySize[0], right = bySize[1];
            if (left.transform.position.x > right.transform.position.x) (left, right) = (right, left);

            inspectCamera.Priority = 0;
            weighCamera.Priority = 10;
            var moves = new List<Carry>
            {
                new(left, scale.LeftPan, Vector3.zero, Carry.CutSideDown(left)),
                new(right, scale.RightPan, Vector3.zero, Carry.CutSideDown(right))
            };
            for (int i = 2; i < bySize.Count; i++)
                moves.Add(new Carry(bySize[i], crumbPlace, Vector3.right * ((i - 2) * 0.5f), Carry.CutSideDown(bySize[i])));
            yield return Tween.Run(travelTime, k =>
            {
                foreach (Carry move in moves) move.Apply(k);
            });
            foreach (Carry move in moves) move.Finish();

            double total = 0;
            var volumes = new List<double>();
            foreach (CheesePiece piece in bySize)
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
                      $"error={Texts.Percent(error)} pieces={bySize.Count} inspection={_inspectTime:0.0}s");
        }
    }
}
