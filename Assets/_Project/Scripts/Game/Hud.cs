using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Game
{
    /// <summary>Labels over the scene. Layout is in Hud.uxml, the look in Hud.uss, the wording in Texts.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class Hud : MonoBehaviour
    {
        const string Hidden = "hidden";

        VisualElement _inspect, _result;
        Label _task, _hint, _left, _right, _error;
        Button _again, _language;
        double _leftShare, _rightShare, _errorShare;

        public event Action AgainClicked;

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _inspect = root.Q("inspect");
            _result = root.Q("result");
            _task = root.Q<Label>("task");
            _hint = root.Q<Label>("hint");
            _left = root.Q<Label>("left");
            _right = root.Q<Label>("right");
            _error = root.Q<Label>("error");
            _again = root.Q<Button>("again");
            _language = root.Q<Button>("language");
            _again.clicked += OnAgain;
            _language.clicked += SwitchLanguage;
            Texts.Changed += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            _again.clicked -= OnAgain;
            _language.clicked -= SwitchLanguage;
            Texts.Changed -= Refresh;
        }

        public void ShowInspect() => Show(_inspect);

        public void ShowNothing() => Show(null);

        public void ShowResult(double left, double right, double error)
        {
            (_leftShare, _rightShare, _errorShare) = (left, right, error);
            Refresh();
            Show(_result);
        }

        void Show(VisualElement panel)
        {
            _inspect.EnableInClassList(Hidden, panel != _inspect);
            _result.EnableInClassList(Hidden, panel != _result);
        }

        void Refresh()
        {
            _task.text = Texts.Get("task");
            _hint.text = Texts.Get("hint");
            _again.text = Texts.Get("again");
            _language.text = Texts.Get("language");
            _left.text = Texts.Percent(_leftShare);
            _right.text = Texts.Percent(_rightShare);
            _error.text = string.Format(Texts.Get("error"), Texts.Percent(_errorShare));
        }

        void OnAgain() => AgainClicked?.Invoke();

        static void SwitchLanguage() => Texts.Russian = !Texts.Russian;
    }
}
