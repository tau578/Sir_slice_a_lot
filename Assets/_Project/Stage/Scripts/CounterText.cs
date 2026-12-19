using System;
using System.Collections.Generic;
using SliceALot.Core;
using SliceALot.Game;
using SliceALot.TwinsMotion;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>The words on the front of the counter: the task, the cuts left, the shares; and the result label in the middle of the screen. See docs/art/ui.md.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class CounterText : MonoBehaviour
    {
        const int MostCuts = 3, MostPeople = 6;
        // The task with its dashes must fit between the marks of the approved layout, in points of a 1920 x 1080 screen.
        const float TaskWidth = 1050f, LargestTask = 84f, TaskWithSmallWords = 62f, SmallestTask = 45f, LetterWidth = 0.66f, DashWidth = 34f;

        // The bit of receipt: how far below its place it starts, and where it lies when the percentages take the whole counter, in mock-up units.
        const float SlipRise = -0.95f;
        static readonly Vector2 SlipAside = new(1.35f, -0.58f);

        [SerializeField] Camera view;
        [Tooltip("The bit of receipt after every order"), SerializeField] Transform slip;

        readonly ClayDash[] _dashes = new ClayDash[MostCuts];
        readonly ClayLine[] _shares = new ClayLine[MostPeople], _results = new ClayLine[MostPeople];
        // Only the planned cuts take a place in the line, so that it stays in the middle.
        readonly VisualElement[] _slots = new VisualElement[MostCuts];
        VisualElement _screen;
        Label _slipPoints;
        Button _nextButton;
        ClayPaper _slip;
        ClayLine _task;
        ClayLump _above, _below, _cutHint, _turnHint, _accuracy, _exact, _verdict;
        ClayLump[] _lumps;
        ClayButton _next;
        // Say the same words again in the other language.
        Action _sayTask, _sayResult;
        int _frame, _cuts, _slipIn = ClayLine.Never, _slipOut = ClayLine.Never;
        bool _small, _slipBeside;

        public event Action NextClicked;
        /// <summary>Something has hit the counter on the last step.</summary>
        public bool Landed { get; private set; }

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("screen");
            _task = new ClayLine(root.Q("task"), 2, true);
            _above = new ClayLump(root.Q<Label>("above"));
            _below = new ClayLump(root.Q<Label>("below"));
            _cutHint = new ClayLump(root.Q<Label>("hint-cut"));
            _turnHint = new ClayLump(root.Q<Label>("hint-turn"));
            _accuracy = new ClayLump(root.Q<Label>("accuracy"));
            _exact = new ClayLump(root.Q<Label>("exact"));
            _verdict = new ClayLump(root.Q<Label>("verdict"));
            _lumps = new[] { _above, _below, _cutHint, _turnHint, _accuracy, _exact, _verdict };
            _nextButton = root.Q<Button>("next");
            _next = new ClayButton(_nextButton);
            _slipPoints = root.Q<Label>("slip-points");
            _slip ??= new ClayPaper(slip, root.Q("slip"));

            VisualElement dashes = root.Q("dashes"), labels = root.Q("labels");
            for (int i = 0; i < MostCuts; i++)
            {
                VisualElement dash = Dash(dashes);
                _slots[i] = dash.parent;
                _dashes[i] = new ClayDash(dash, true);
            }
            for (int i = 0; i < MostPeople; i++)
            {
                _shares[i] = new ClayLine(Make(labels, "line", "share"), 9);
                _results[i] = new ClayLine(Make(labels, "line", "result"), 9);
            }
            _nextButton.clicked += OnNext;
            Texts.Changed += SayAgain;
            Clear();
        }

        void OnDisable()
        {
            _nextButton.clicked -= OnNext;
            Texts.Changed -= SayAgain;
        }

        void OnNext() => NextClicked?.Invoke();

        void SayAgain()
        {
            _sayTask?.Invoke();
            _sayResult?.Invoke();
            Pose();
        }

        /// <summary>An empty counter.</summary>
        public void Clear()
        {
            _task.Hide();
            foreach (ClayLump lump in _lumps) lump.Hide();
            foreach (ClayDash dash in _dashes) dash.Hide();
            foreach (ClayLine line in _shares) line.Hide();
            foreach (ClayLine line in _results) line.Hide();
            _next.Hide();
            (_slipIn, _slipOut) = (ClayLine.Never, ClayLine.Never);
            _sayTask = _sayResult = null;
            Pose();
        }

        /// <summary>What the customers say before their item falls. False if they have nothing to say.</summary>
        /// <param name="delay">Steps until the first letters land.</param>
        public bool ShowIntro(string order, int delay)
        {
            string line = order + ".intro", below = order + ".introBelow";
            if (!Texts.Has(line)) return false;
            (_cuts, _small) = (0, Texts.Has(below));
            // With its margin too, or the line would not be in the middle.
            _slots[0].parent.style.display = DisplayStyle.None;
            _task.Write("", _frame + delay);
            if (_small) _below.Show("", _frame + delay + 12);
            _sayTask = () =>
            {
                WriteTask(Texts.Get(line));
                if (Texts.Has(below)) _below.Text = Texts.Get(below);
            };
            _sayTask();
            return true;
        }

        /// <param name="delay">Steps until the first letters land.</param>
        public void ShowTask(string order, int cuts, int delay, bool hints)
        {
            int at = _frame + delay;
            string above = order + ".above", below = order + ".below";
            _cuts = cuts;
            _small = Texts.Has(above) || Texts.Has(below);
            _task.Write("", at);
            if (Texts.Has(above)) _above.Show("", at);
            if (Texts.Has(below)) _below.Show("", at + 8);
            _slots[0].parent.style.display = DisplayStyle.Flex;
            for (int i = 0; i < MostCuts; i++) _slots[i].style.display = i < cuts ? DisplayStyle.Flex : DisplayStyle.None;
            for (int i = 0; i < cuts; i++) _dashes[i].Show(at + 8 + i);
            if (hints)
            {
                _cutHint.Show("", at + 11);
                _turnHint.Show("", at + 12);
            }
            _sayTask = () =>
            {
                WriteTask(Texts.Get(order + ".task"));
                if (Texts.Has(above)) _above.Text = Texts.Get(above);
                if (Texts.Has(below)) _below.Text = Texts.Get(below);
                _cutHint.Text = Texts.Get("hint.cut");
                _turnHint.Text = Texts.Get("hint.turn");
            };
            _sayTask();
        }

        void WriteTask(string text)
        {
            float room = TaskWidth - DashWidth * (_cuts + 1);
            _task.Root.style.fontSize = Mathf.Clamp(room / (LetterWidth * text.Length), SmallestTask, _small ? TaskWithSmallWords : LargestTask);
            _task.Replace(text);
        }

        /// <summary>The share owed in front of every customer, when the shares differ.</summary>
        public void ShowShares(IReadOnlyList<string> fractions, IReadOnlyList<Vector3> places, int delay)
        {
            for (int i = 0; i < fractions.Count; i++)
            {
                Stand(_shares[i], places[i]);
                _shares[i].Write(fractions[i], _frame + delay + i);
            }
        }

        public void HideHints()
        {
            _cutHint.Squash(_frame);
            _turnHint.Squash(_frame + 1);
        }

        /// <param name="left">Planned cuts left after this one.</param>
        public void BreakDash(int left) => _dashes[left].Break(_frame);

        /// <summary>The planned cuts are made, but somebody would leave with nothing.</summary>
        public void ShowMissing(int pieces, int people)
        {
            _above.Squash(_frame);
            (_cuts, _small) = (1, true);
            _task.Write("", _frame);
            _below.Show("", _frame + 6);
            _dashes[0].Show(_frame + 8);
            _sayTask = () =>
            {
                WriteTask(Texts.Get("notEnough"));
                _below.Text = Texts.PiecesOf(pieces, people);
            };
            _sayTask();
        }

        public void SquashTask()
        {
            _task.Squash(_frame);
            _above.Squash(_frame);
            _below.Squash(_frame);
            foreach (ClayLine line in _shares) line.Squash(_frame);
        }

        /// <param name="step">See ErrorStep.</param>
        /// <param name="line">Number of the customers' line inside its step.</param>
        /// <param name="onPans">Two shares far apart; otherwise the middle of the counter is taken.</param>
        public void ShowResult(IReadOnlyList<double> shares, IReadOnlyList<Vector3> places, double error, int step, int line, bool onPans)
        {
            int people = shares.Count, last = 0;
            _screen.EnableInClassList("many", !onPans);
            float size = onPans ? 72f : people switch { <= 3 => 72f, 4 => 66f, _ => 46f };
            for (int i = 0; i < people; i++)
            {
                Stand(_results[i], places[i]);
                _results[i].Root.style.fontSize = size;
                last = people > 2 ? i : 3 * i;
                _results[i].Write("", _frame + last);
            }
            _accuracy.Show("", _frame + last + 4);
            _exact.Show("", _frame + last + 6);
            (_slipIn, _slipOut, _slipBeside) = (_frame + last + 8, ClayLine.Never, !onPans);
            _verdict.Show("", _frame + last + 9);
            _next.Show("", _frame + last + 12);
            _sayResult = () =>
            {
                for (int i = 0; i < people; i++) _results[i].Replace(Texts.Percent(shares[i]));
                _accuracy.Text = Texts.Accuracy(error);
                _exact.Text = Texts.Get("exact");
                _slipPoints.text = Texts.PointsOf(Points.Of(error));
                _verdict.Text = Texts.Verdict(step, line);
                _next.Text = Texts.Get("nextPlease");
            };
            _sayResult();
        }

        public void SquashResult()
        {
            foreach (ClayLine line in _results) line.Squash(_frame);
            _accuracy.Squash(_frame);
            _exact.Squash(_frame);
            _slipOut = _frame;
            _verdict.Squash(_frame);
            _next.Squash(_frame);
        }

        /// <summary>One step of the film.</summary>
        public void Step()
        {
            _frame++;
            Pose();
            Landed = _task.Lands(_frame) || Array.Exists(_lumps, l => l.Lands(_frame)) || Array.Exists(_shares, l => l.Lands(_frame)) || Array.Exists(_results, l => l.Lands(_frame));
        }

        void Pose()
        {
            _task.Pose(_frame);
            _next.Pose(_frame);
            foreach (ClayLump lump in _lumps) lump.Pose(_frame);
            PoseSlip();
            foreach (ClayDash dash in _dashes) dash.Pose(_frame);
            foreach (ClayLine line in _shares) line.Pose(_frame);
            foreach (ClayLine line in _results) line.Pose(_frame);
        }

        // It comes from below the counter and goes back there.
        void PoseSlip()
        {
            float up = Film.Soft(_frame, _slipIn, _slipIn + 3) - Film.Soft(_frame, _slipOut, _slipOut + 3);
            if (up <= 0f) _slip.Hide();
            else _slip.Show((_slipBeside ? SlipAside : Vector2.zero) + new Vector2(0f, SlipRise * (1f - up)));
        }

        // Under a thing in the scene.
        void Stand(ClayLine line, Vector3 place) =>
            line.Root.style.left = RuntimePanelUtils.CameraTransformWorldToPanel(_screen.panel, place, view).x;

        static VisualElement Dash(VisualElement parent)
        {
            VisualElement dash = Make(Make(parent, "dash-slot"), "dash");
            Make(dash, "dash-part");
            Make(dash, "dash-part");
            return dash;
        }

        static VisualElement Make(VisualElement parent, params string[] looks)
        {
            var made = new VisualElement { pickingMode = PickingMode.Ignore };
            foreach (string look in looks) made.AddToClassList(look);
            parent.Add(made);
            return made;
        }
    }
}
