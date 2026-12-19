using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.TwinsMotion
{
    /// <summary>A line modelled from lumps of clay: every letter is a ball, a pancake, a letter too tall, a letter, one step each.</summary>
    public sealed class ClayLine
    {
        public const int Never = int.MaxValue / 2;

        readonly VisualElement _root;
        readonly List<VisualElement> _letters = new();
        readonly int _lettersPerStep;
        readonly bool _flows;
        int _in = Never, _out = Never;

        /// <param name="flows">Placed by its parent; otherwise the middle of the line is at its left and top.</param>
        public ClayLine(VisualElement root, int lettersPerStep, bool flows = false)
        {
            (_root, _lettersPerStep, _flows) = (root, lettersPerStep, flows);
            if (!flows) ClayPose.KeepCentred(root);
        }

        public VisualElement Root => _root;

        /// <param name="at">The step on which the first letters land.</param>
        public void Write(string text, int at)
        {
            _letters.Clear();
            Spell(_root, text, _letters);
            (_in, _out) = (at, Never);
        }

        /// <summary>Puts every letter into an element of its own, side by side.</summary>
        /// <param name="letters">Gets the letters without the spaces, if given.</param>
        public static void Spell(VisualElement root, string text, List<VisualElement> letters = null)
        {
            root.Clear();
            foreach (char c in text)
            {
                VisualElement letter = Add(root, new VisualElement(), "letter");
                Add(letter, new Label(c.ToString()), "glyph");
                Add(letter, new VisualElement(), "ball").style.opacity = 0f;
                if (char.IsWhiteSpace(c)) letter.AddToClassList("space");
                else letters?.Add(letter);
            }
        }

        /// <summary>Other words in the same line, with nothing moulded again.</summary>
        public void Replace(string text)
        {
            (int was, int until) = (_in, _out);
            Write(text, was);
            _out = until;
        }

        public void Squash(int at) => _out = Mathf.Min(_out, at);

        public void Hide() => (_in, _out) = (Never, Never);

        /// <summary>Some letter hits the counter on this step.</summary>
        public bool Lands(int frame) => frame > _in && frame < _out && (frame - _in - 1) * _lettersPerStep < _letters.Count;

        public void Pose(int frame)
        {
            for (int i = 0; i < _letters.Count; i++) Mould(_letters[i], frame - _in - i / _lettersPerStep);
            // Squashed into the counter in three steps.
            int gone = frame - _out;
            ClayPose.Set(_root, frame >= _in && gone < 3,
                gone < 0 ? Vector2.one : gone == 0 ? new(1.04f, 0.72f) : gone == 1 ? new(1.1f, 0.3f) : new(1.14f, 0.1f), gone < 1 ? 0f : gone == 1 ? 22f : 34f, _flows);
        }

        static VisualElement Add(VisualElement parent, VisualElement child, string look)
        {
            child.pickingMode = PickingMode.Ignore;
            child.AddToClassList(look);
            parent.Add(child);
            return child;
        }

        static void Mould(VisualElement letter, int n)
        {
            VisualElement glyph = letter[0], ball = letter[1];
            glyph.style.opacity = n >= 2 ? 1f : 0f;
            glyph.style.scale = n == 2 ? ClayPose.Size(0.92f, 1.14f) : ClayPose.Size(1f, 1f);
            ball.style.opacity = n is 0 or 1 ? 1f : 0f;
            ball.style.scale = n == 1 ? ClayPose.Size(1.45f, 0.5f) : ClayPose.Size(1f, 1f);
            ball.style.translate = new Translate(0f, n == 1 ? 18f : 0f);
        }
    }
}
