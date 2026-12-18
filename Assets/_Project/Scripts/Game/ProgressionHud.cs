using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Game
{
    /// <summary>Labels for the progression. Layout is in Progression.uxml, the look in the .uss files, the wording in Texts.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class ProgressionHud : MonoBehaviour
    {
        const string Hidden = "hidden";

        [SerializeField] Camera view;

        VisualElement _header, _cutting, _result, _summary, _tags, _errors;
        Label _number, _who, _ask, _cuts, _hint, _error, _summaryTitle;
        Button _next, _again, _language;

        Order _order;
        int _index, _cutsLeft, _pieces;
        double _errorShare;
        IReadOnlyList<ShareTag> _shareTags = Array.Empty<ShareTag>();
        IReadOnlyList<double> _allErrors = Array.Empty<double>();

        public event Action NextClicked;
        public event Action AgainClicked;

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _header = root.Q("header");
            _cutting = root.Q("cutting");
            _result = root.Q("result");
            _summary = root.Q("summary");
            _tags = root.Q("tags");
            _errors = root.Q("errors");
            _number = root.Q<Label>("number");
            _who = root.Q<Label>("who");
            _ask = root.Q<Label>("ask");
            _cuts = root.Q<Label>("cuts");
            _hint = root.Q<Label>("hint");
            _error = root.Q<Label>("error");
            _summaryTitle = root.Q<Label>("summary-title");
            _next = root.Q<Button>("next");
            _again = root.Q<Button>("again");
            _language = root.Q<Button>("language");
            _next.clicked += OnNext;
            _again.clicked += OnAgain;
            _language.clicked += SwitchLanguage;
            Texts.Changed += Refresh;
        }

        void OnDisable()
        {
            _next.clicked -= OnNext;
            _again.clicked -= OnAgain;
            _language.clicked -= SwitchLanguage;
            Texts.Changed -= Refresh;
        }

        public void ShowOrder(Order order, int index)
        {
            _order = order;
            _index = index;
            _shareTags = Array.Empty<ShareTag>();
        }

        /// <param name="cutsLeft">Zero means that the planned cuts are made, but there are not enough pieces.</param>
        /// <param name="pieces">Without crumbs.</param>
        public void ShowCutting(int cutsLeft, int pieces)
        {
            _cutsLeft = cutsLeft;
            _pieces = pieces;
            Show(_cutting);
        }

        public void ShowNothing() => Show(null);

        public void ShowResult(IReadOnlyList<ShareTag> tags, double error)
        {
            _shareTags = tags;
            _errorShare = error;
            Show(_result);
        }

        /// <param name="errors">One per weighed order; a negative one means the order was skipped.</param>
        public void ShowSummary(IReadOnlyList<double> errors)
        {
            _allErrors = errors;
            Show(_summary);
        }

        void Show(VisualElement panel)
        {
            _header.EnableInClassList(Hidden, panel == _summary);
            foreach (VisualElement each in new[] { _cutting, _result, _summary }) each.EnableInClassList(Hidden, each != panel);
            Refresh();
        }

        void Refresh()
        {
            if (_order == null) return;
            _number.text = _order.IsWeighed
                ? string.Format(Texts.Get("number"), _index + 1, Array.FindAll(Order.All, order => order.IsWeighed).Length)
                : Texts.Get("epilogue");
            _who.text = Texts.Get(_order.Id + ".who");
            _ask.text = Texts.Get(_order.Id + ".ask");
            string progress = !_order.IsWeighed ? "cuts" : _cutsLeft > 0 ? "cutsAndPieces" : "fewPieces";
            _cuts.text = string.Format(Texts.Get(progress), _cutsLeft, _pieces, _order.Shares.Length);
            _hint.text = Texts.Get("swipe");
            _error.text = string.Format(Texts.Get("error"), Texts.Percent(_errorShare));
            _next.text = Texts.Get("next");
            _again.text = Texts.Get("again");
            _language.text = Texts.Get("language");
            _summaryTitle.text = Texts.Get("summary");
            RefreshTags();
            RefreshErrors();
        }

        void RefreshTags()
        {
            _tags.Clear();
            foreach (ShareTag tag in _shareTags)
            {
                var element = new VisualElement { pickingMode = PickingMode.Ignore };
                element.AddToClassList("tag");
                element.Add(Line(Texts.Get(tag.Person), "tag-person"));
                element.Add(Line(Texts.Percent(tag.Share), "tag-share"));
                if (tag.Fair > 0) element.Add(Line(string.Format(Texts.Get("fair"), Texts.Percent(tag.Fair)), "tag-fair"));
                Vector2 position = RuntimePanelUtils.CameraTransformWorldToPanel(_tags.panel, tag.Position, view);
                element.style.left = position.x;
                element.style.top = position.y;
                _tags.Add(element);
            }
        }

        void RefreshErrors()
        {
            _errors.Clear();
            for (int i = 0; i < _allErrors.Count; i++)
            {
                var line = new VisualElement { pickingMode = PickingMode.Ignore };
                line.AddToClassList("error-line");
                line.Add(Line($"{i + 1}. {Texts.Get(Order.All[i].Id + ".who")}", "error-text"));
                line.Add(Line(_allErrors[i] < 0 ? "–" : Texts.Percent(_allErrors[i]), "error-text"));
                _errors.Add(line);
            }
        }

        static Label Line(string text, string style)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(style);
            return label;
        }

        void OnNext() => NextClicked?.Invoke();

        void OnAgain() => AgainClicked?.Invoke();

        static void SwitchLanguage() => Texts.Russian = !Texts.Russian;
    }
}
