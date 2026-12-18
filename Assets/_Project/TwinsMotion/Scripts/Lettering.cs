using System;
using System.Collections.Generic;
using SliceALot.Game;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.TwinsMotion
{
    /// <summary>
    /// Lines modelled from lumps of clay: every letter is a ball, a pancake, a letter too tall, a letter, one step each.
    /// The button answers to the mouse at once and does not wait for the steps.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class Lettering : MonoBehaviour
    {
        const int Never = int.MaxValue / 2;

        sealed class Line
        {
            public VisualElement Root;
            public readonly List<VisualElement> Letters = new();
            public int LettersPerStep, In = Never, Out = Never;
        }

        sealed class Lump
        {
            public Label Root;
            public int In = Never, Out = Never;
        }

        Line[] _lines;
        Lump[] _lumps;
        Line _task, _left, _right;
        Lump _cutHint, _turnHint, _error;
        VisualElement _dash, _dashA, _dashB;
        int _dashIn = Never, _dashBreak = Never, _nextIn = Never, _nextOut = Never, _frame;
        Button _next, _turn;

        public event Action NextClicked;
        public event Action TurnClicked;

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _task = new Line { Root = root.Q("task"), LettersPerStep = 2 };
            _left = new Line { Root = root.Q("left"), LettersPerStep = 9 };
            _right = new Line { Root = root.Q("right"), LettersPerStep = 9 };
            _lines = new[] { _task, _left, _right };
            _cutHint = new Lump { Root = root.Q<Label>("hint-cut") };
            _turnHint = new Lump { Root = root.Q<Label>("hint-turn") };
            _error = new Lump { Root = root.Q<Label>("error") };
            _lumps = new[] { _cutHint, _turnHint, _error };
            _dash = root.Q("dash");
            _dashA = root.Q("dash-a");
            _dashB = root.Q("dash-b");
            _next = root.Q<Button>("next");
            _turn = root.Q<Button>("turn");
            _next.clicked += OnNext;
            _turn.clicked += OnTurn;
            ShowRate(12);
            Pose();
        }

        void OnDisable()
        {
            _next.clicked -= OnNext;
            _turn.clicked -= OnTurn;
        }

        void OnNext() => NextClicked?.Invoke();
        void OnTurn() => TurnClicked?.Invoke();

        /// <param name="delay">Steps until the first letters land.</param>
        public void ShowTask(int delay)
        {
            Write(_task, Texts.Get("twins.task"), delay);
            (_dashIn, _dashBreak) = (_frame + delay + 8, Never);
            _cutHint.Root.text = Texts.Get("hint.cut");
            _turnHint.Root.text = Texts.Get("hint.turn");
            (_cutHint.In, _cutHint.Out) = (_frame + delay + 11, Never);
            (_turnHint.In, _turnHint.Out) = (_frame + delay + 12, Never);
        }

        public void HideHints()
        {
            _cutHint.Out = Mathf.Min(_cutHint.Out, _frame);
            _turnHint.Out = Mathf.Min(_turnHint.Out, _frame + 1);
        }

        public void BreakDash() => _dashBreak = _frame;
        public void SquashTask() => _task.Out = _frame;

        public void ShowResult(double left, double right, double error)
        {
            Write(_left, Texts.Percent(left), 0);
            Write(_right, Texts.Percent(right), 3);
            _error.Root.text = string.Format(Texts.Get("off"), Texts.Percent(error));
            (_error.In, _error.Out) = (_frame + 7, Never);
            _next.text = Texts.Get("nextPlease");
            (_nextIn, _nextOut) = (_frame + 11, Never);
        }

        public void SquashResult() => _left.Out = _right.Out = _error.Out = _nextOut = _frame;

        /// <param name="rate">Steps per second, 0 is smooth.</param>
        public void ShowRate(int rate) =>
            _turn.text = string.Format(Texts.Get("test.turn"), rate == 0 ? Texts.Get("test.smooth") : rate.ToString());

        /// <summary>One step of the film.</summary>
        public void Step()
        {
            _frame++;
            Pose();
        }

        void Write(Line line, string text, int delay)
        {
            line.Root.Clear();
            line.Letters.Clear();
            foreach (char c in text)
            {
                VisualElement letter = Add(line.Root, new VisualElement(), "letter");
                Add(letter, new Label(c.ToString()), "glyph");
                VisualElement ball = Add(letter, new VisualElement(), "ball");
                if (char.IsWhiteSpace(c)) letter.AddToClassList("space");
                else line.Letters.Add(letter);
            }
            (line.In, line.Out) = (_frame + delay, Never);
        }

        static VisualElement Add(VisualElement parent, VisualElement child, string look)
        {
            child.pickingMode = PickingMode.Ignore;
            child.AddToClassList(look);
            parent.Add(child);
            return child;
        }

        void Pose()
        {
            foreach (Line line in _lines)
            {
                for (int i = 0; i < line.Letters.Count; i++) Mould(line.Letters[i], _frame - line.In - i / line.LettersPerStep);
                Squash(line.Root, _frame - line.In, _frame - line.Out);
            }
            foreach (Lump lump in _lumps)
            {
                int n = _frame - lump.In, gone = _frame - lump.Out;
                Set(lump.Root, n >= 0 && gone < 1, gone == 0 ? new(1.1f, 0.4f) : n == 0 ? new(1.12f, 0.6f) : n == 1 ? new(0.96f, 1.08f) : Vector2.one, 0f);
            }

            int pressed = _frame - _dashIn, broken = _frame - _dashBreak;
            Set(_dash, pressed >= 0 && broken < 4, pressed == 0 ? new(1.8f, 0.45f) : pressed == 1 ? new(0.85f, 1.2f) : Vector2.one, 0f);
            float angle = Film.Hold(broken, 0f, (0, 10f), (1, 35f), (2, 60f), (3, 80f)), fall = Film.Hold(broken, 0f, (1, 8f), (2, 28f), (3, 60f));
            Break(_dashA, angle, fall);
            Break(_dashB, -angle, fall);

            int made = _frame - _nextIn, left = _frame - _nextOut;
            _next.style.display = made >= 0 && left < 3 ? DisplayStyle.Flex : DisplayStyle.None;
            _next.EnableInClassList("blank", made < 2 || left >= 1);
            _next.pickingMode = left < 0 ? PickingMode.Position : PickingMode.Ignore;
            // Once the button is made, its size belongs to the style sheet: that is how it answers at once.
            _next.style.scale = left == 0 ? Size(1.05f, 0.7f) : left == 1 ? Size(1.1f, 0.3f) : left >= 2 ? Size(0.5f, 0.16f)
                : made == 0 ? Size(0.28f, 1f) : made == 1 ? Size(1.12f, 0.6f) : made == 2 ? Size(0.95f, 1.12f) : new StyleScale(StyleKeyword.Null);
        }

        static StyleScale Size(float x, float y) => new(new Scale(new Vector2(x, y)));

        static void Break(VisualElement part, float angle, float fall)
        {
            part.style.rotate = new Rotate(angle);
            part.style.translate = new Translate(angle * 0.2f, fall);
        }

        static void Mould(VisualElement letter, int n)
        {
            VisualElement glyph = letter[0], ball = letter[1];
            glyph.style.opacity = n >= 2 ? 1f : 0f;
            glyph.style.scale = n == 2 ? Size(0.92f, 1.14f) : Size(1f, 1f);
            ball.style.opacity = n is 0 or 1 ? 1f : 0f;
            ball.style.scale = n == 1 ? Size(1.45f, 0.5f) : Size(1f, 1f);
            ball.style.translate = new Translate(0f, n == 1 ? 18f : 0f);
        }

        // Squashed into the counter in three steps.
        static void Squash(VisualElement line, int since, int gone) => Set(line, since >= 0 && gone < 3,
            gone < 0 ? Vector2.one : gone == 0 ? new(1.04f, 0.72f) : gone == 1 ? new(1.1f, 0.3f) : new(1.14f, 0.1f), gone < 1 ? 0f : gone == 1 ? 22f : 34f);

        static void Set(VisualElement e, bool visible, Vector2 scale, float down)
        {
            e.style.opacity = visible ? 1f : 0f;
            e.style.scale = Size(scale.x, scale.y);
            e.style.translate = new Translate(new Length(-50f, LengthUnit.Percent), new Length(-50f + down, LengthUnit.Percent));
        }
    }
}
