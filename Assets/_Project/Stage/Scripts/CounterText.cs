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
        // In order 2 the mouse that turns stands beside a long Russian line.
        const float WidthBesideMouse = 930f;
        // The task with its knives must fit between the marks of the approved layout, in points of a 1920 x 1080 screen.
        const float TaskWidth = 1050f, LargestTask = 84f, TaskWithSmallWords = 62f, SmallestTask = 45f, LetterWidth = 0.66f;
        // Before the place of the first knife, and from one to the next: docs/art/hints-and-cuts.md, the same in Counter.uss.
        const float KnivesGap = 14f, KnifeWidth = 58f;

        // The bit of receipt: how far below its place it starts, and how far from the middle it lies: the percentages are there. In mock-up units.
        const float SlipRise = -0.95f;
        static readonly Vector2 SlipAside = new(1.35f, -0.58f);

        [SerializeField] Camera view;
        [Tooltip("The bit of receipt after every order"), SerializeField] Transform slip;

        readonly ClayKnife[] _knives = new ClayKnife[MostCuts];
        readonly ClayLine[] _shares = new ClayLine[MostPeople], _results = new ClayLine[MostPeople];
        VisualElement _screen, _knivesRow;
        Label _slipPoints, _cutWord, _turnWord;
        Button _nextButton;
        ClayPaper _slip;
        ClayLine _task;
        ClayLump _above, _below, _cutHint, _turnHint, _accuracy, _exact, _verdict;
        ClayLump[] _lumps;
        ClayButton _next;
        // Say the same words again in the other language.
        Action _sayTask, _sayResult;
        float _width = TaskWidth;
        int _frame, _cuts, _slipIn = ClayLine.Never, _slipOut = ClayLine.Never;
        bool _small;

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
            _cutHint = new ClayLump(root.Q("hint-cut"));
            _turnHint = new ClayLump(root.Q("hint-turn"));
            _cutWord = root.Q<Label>("cut-word");
            _turnWord = root.Q<Label>("turn-word");
            _accuracy = new ClayLump(root.Q("accuracy"));
            _exact = new ClayLump(root.Q("exact"));
            _verdict = new ClayLump(root.Q<Label>("verdict"));
            _lumps = new[] { _above, _below, _cutHint, _turnHint, _accuracy, _exact, _verdict };
            _nextButton = root.Q<Button>("next");
            _next = new ClayButton(_nextButton);
            _slipPoints = root.Q<Label>("slip-points");
            _slip ??= new ClayPaper(slip, root.Q("slip"));

            _knivesRow = root.Q("knives");
            VisualElement labels = root.Q("labels");
            for (int i = 0; i < MostCuts; i++) _knives[i] = new ClayKnife(_knivesRow, i);
            for (int i = 0; i < MostPeople; i++)
            {
                _shares[i] = new ClayLine(Make(labels, "line", "share", "clay"), 9);
                _results[i] = new ClayLine(Make(labels, "line", "result", "clay"), 9);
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
            _knivesRow.RemoveFromClassList("under-shares");
            foreach (ClayLump lump in _lumps) lump.Hide();
            foreach (ClayKnife knife in _knives) knife.Hide();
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
            _small = Texts.Has(below);
            MakeRoom(0, TaskWidth);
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
        /// <param name="cutHint">Show the mouse that cuts.</param>
        /// <param name="turnHint">Show the mouse that turns the item.</param>
        public void ShowTask(string order, int cuts, int delay, bool cutHint, bool turnHint)
        {
            int at = _frame + delay;
            string above = order + ".above", below = order + ".below";
            MakeRoom(cuts, turnHint && !cutHint ? WidthBesideMouse : TaskWidth);
            _small = Texts.Has(above) || Texts.Has(below);
            _task.Write("", at);
            if (Texts.Has(above)) _above.Show("", at);
            if (Texts.Has(below)) _below.Show("", at + 8);
            for (int i = 0; i < cuts; i++) _knives[i].Show(at + 8 + i);
            if (cutHint) _cutHint.Show(at + 11);
            if (turnHint) _turnHint.Show(at + 12);
            _sayTask = () =>
            {
                WriteTask(Texts.Get(order + ".task"));
                if (Texts.Has(above)) _above.Text = Texts.Get(above);
                if (Texts.Has(below)) _below.Text = Texts.Get(below);
                _cutWord.text = Texts.Get("hint.cut");
                _turnWord.text = Texts.Get("hint.turn");
            };
            _sayTask();
        }

        // Only the planned cuts take a place in the line, so that it stays in the middle.
        void MakeRoom(int cuts, float width)
        {
            (_cuts, _width) = (cuts, width);
            // With its margins too, or a line without knives would not be in the middle.
            _knivesRow.style.display = cuts > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            for (int i = 0; i < MostCuts; i++) _knives[i].Slot.style.display = i < cuts ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void WriteTask(string text)
        {
            float room = _cuts == 0 ? _width : _width - KnivesGap - KnifeWidth * _cuts;
            _task.Root.style.fontSize = Mathf.Clamp(room / (LetterWidth * text.Length), SmallestTask, _small ? TaskWithSmallWords : LargestTask);
            _task.Root.EnableInClassList("over-small", _small);
            _task.Replace(text);
        }

        /// <summary>The share owed in front of every customer, when the shares differ.</summary>
        public void ShowShares(IReadOnlyList<string> fractions, IReadOnlyList<Vector3> places, int delay)
        {
            _knivesRow.AddToClassList("under-shares");
            for (int i = 0; i < fractions.Count; i++)
            {
                Stand(_shares[i], places[i]);
                _shares[i].Write(fractions[i], _frame + delay + i);
            }
        }

        public void HideCutHint() => _cutHint.Squash(_frame);
        public void HideTurnHint() => _turnHint.Squash(_frame);

        /// <param name="left">Planned cuts left after this one.</param>
        public void PullKnife(int left) => _knives[left].Pull(_frame);

        /// <summary>The planned cuts are made, but somebody would leave with nothing.</summary>
        public void ShowMissing(int pieces, int people)
        {
            _above.Squash(_frame);
            _small = true;
            // The dents go with the old task.
            foreach (ClayKnife knife in _knives) knife.Hide();
            MakeRoom(1, TaskWidth);
            _task.Write("", _frame);
            _below.Show("", _frame + 6);
            _knives[0].Show(_frame + 8);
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
            foreach (ClayKnife knife in _knives) knife.Squash(_frame);
            foreach (ClayLine line in _shares) line.Squash(_frame);
        }

        /// <param name="step">See ErrorStep.</param>
        /// <param name="line">Number of the customers' line inside its step.</param>
        public void ShowResult(IReadOnlyList<double> shares, IReadOnlyList<Vector3> places, double error, int step, int line)
        {
            int people = shares.Count, last = 0;
            float size = people switch { <= 3 => 72f, 4 => 66f, _ => 46f };
            for (int i = 0; i < people; i++)
            {
                Stand(_results[i], places[i]);
                _results[i].Root.style.fontSize = size;
                last = people > 2 ? i : 3 * i;
                _results[i].Write("", _frame + last);
            }
            _accuracy.Show("", _frame + last + 4);
            _exact.Show("", _frame + last + 6);
            (_slipIn, _slipOut) = (_frame + last + 8, ClayLine.Never);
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
            foreach (ClayKnife knife in _knives) knife.Pose(_frame);
            foreach (ClayLine line in _shares) line.Pose(_frame);
            foreach (ClayLine line in _results) line.Pose(_frame);
        }

        // It comes from below the counter and goes back there.
        void PoseSlip()
        {
            float up = Film.Soft(_frame, _slipIn, _slipIn + 3) - Film.Soft(_frame, _slipOut, _slipOut + 3);
            if (up <= 0f) _slip.Hide();
            else _slip.Show(SlipAside + new Vector2(0f, SlipRise * (1f - up)));
        }

        // Under a thing in the scene.
        void Stand(ClayLine line, Vector3 place) =>
            line.Root.style.left = RuntimePanelUtils.CameraTransformWorldToPanel(_screen.panel, place, view).x;

        static VisualElement Make(VisualElement parent, params string[] looks)
        {
            var made = new VisualElement { pickingMode = PickingMode.Ignore };
            foreach (string look in looks) made.AddToClassList(look);
            parent.Add(made);
            return made;
        }
    }
}
