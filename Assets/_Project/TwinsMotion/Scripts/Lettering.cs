using System;
using SliceALot.Game;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.TwinsMotion
{
    /// <summary>The words on the counter in the test scene of order 1.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class Lettering : MonoBehaviour
    {
        ClayLine _task, _left, _right;
        ClayLump _cutHint, _turnHint, _error;
        ClayDash _dash;
        ClayButton _next;
        Button _button;
        int _frame;

        public event Action NextClicked;

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _task = new ClayLine(root.Q("task"), 2);
            _left = new ClayLine(root.Q("left"), 9);
            _right = new ClayLine(root.Q("right"), 9);
            _cutHint = new ClayLump(root.Q<Label>("hint-cut"));
            _turnHint = new ClayLump(root.Q<Label>("hint-turn"));
            _error = new ClayLump(root.Q<Label>("error"));
            _dash = new ClayDash(root.Q("dash"));
            _button = root.Q<Button>("next");
            _next = new ClayButton(_button);
            _button.clicked += OnNext;
            Pose();
        }

        void OnDisable() => _button.clicked -= OnNext;

        void OnNext() => NextClicked?.Invoke();

        /// <param name="delay">Steps until the first letters land.</param>
        public void ShowTask(int delay)
        {
            _task.Write(Texts.Get("twins.task"), _frame + delay);
            _dash.Show(_frame + delay + 8);
            _cutHint.Show(Texts.Get("hint.cut"), _frame + delay + 11);
            _turnHint.Show(Texts.Get("hint.turn"), _frame + delay + 12);
        }

        public void HideHints()
        {
            _cutHint.Squash(_frame);
            _turnHint.Squash(_frame + 1);
        }

        public void BreakDash() => _dash.Break(_frame);
        public void SquashTask() => _task.Squash(_frame);

        public void ShowResult(double left, double right, double error)
        {
            _left.Write(Texts.Percent(left), _frame);
            _right.Write(Texts.Percent(right), _frame + 3);
            _error.Show(string.Format(Texts.Get("off"), Texts.Percent(error)), _frame + 7);
            _next.Show(Texts.Get("nextPlease"), _frame + 11);
        }

        public void SquashResult()
        {
            _left.Squash(_frame);
            _right.Squash(_frame);
            _error.Squash(_frame);
            _next.Squash(_frame);
        }

        /// <summary>One step of the film.</summary>
        public void Step()
        {
            _frame++;
            Pose();
        }

        void Pose()
        {
            foreach (ClayLine line in new[] { _task, _left, _right }) line.Pose(_frame);
            foreach (ClayLump lump in new[] { _cutHint, _turnHint, _error }) lump.Pose(_frame);
            _dash.Pose(_frame);
            _next.Pose(_frame);
        }
    }
}
