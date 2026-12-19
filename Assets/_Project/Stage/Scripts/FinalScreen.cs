using System;
using System.Collections.Generic;
using SliceALot.Core;
using SliceALot.Game;
using SliceALot.TwinsMotion;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>The end of the game: the receipt, the best games beside it, the credits under the Moon. See docs/art/leaderboard.md.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class FinalScreen : MonoBehaviour
    {
        // Steps: the receipt comes out, then the credits, the board, the stamp, the buttons.
        const int ReceiptFrom = 4, ReceiptTo = 18, CreditsFrom = 16, CreditsTo = 22, BoardFrom = 18, BoardTo = 25, Stamped = 30, Button = 33;
        // How far away they start, and how far the red strip goes for one line of the board, in mock-up units.
        const float ReceiptAway = 4.4f, CreditsAway = -1.8f, BoardAway = 3.2f, Line = 0.3045f;

        [SerializeField] Transform receipt;
        [SerializeField] Transform credits;
        [SerializeField] Transform board;
        [Tooltip("The red strip under this game; inside the board"), SerializeField] Transform strip;

        VisualElement _screen, _rows, _boardRows;
        Label _title, _accurate, _points, _moon, _free, _total, _sum, _most, _bye, _stamp, _fame, _author, _font, _music;
        Button _againButton, _menuButton;
        ClayButton _again, _menu;
        ClayPaper _receipt, _credits, _board;
        Vector3 _stripPlace;
        Action _say;
        int _frame;
        bool _record;

        public event Action AgainClicked, MenuClicked;

        /// <summary>The stamp hits the receipt on this step.</summary>
        public bool Stamps => _say != null && _record && _frame == Stamped;

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            Label Find(string name) => root.Q<Label>(name);
            _screen = root.Q("final");
            _rows = root.Q("receipt-rows");
            _boardRows = root.Q("best-rows");
            (_title, _accurate, _points) = (Find("receipt-title"), Find("receipt-accurate"), Find("receipt-points"));
            (_moon, _free, _total, _sum) = (Find("receipt-moon"), Find("receipt-free"), Find("receipt-total"), Find("receipt-sum"));
            (_most, _bye, _stamp, _fame) = (Find("receipt-most"), Find("receipt-bye"), Find("stamp"), Find("best-title"));
            (_author, _font, _music) = (Find("credits-author"), Find("credits-font"), Find("credits-music"));
            _againButton = root.Q<Button>("again");
            _again = new ClayButton(_againButton);
            _menuButton = root.Q<Button>("to-menu");
            _menu = new ClayButton(_menuButton);
            if (_receipt == null) _stripPlace = strip.localPosition;
            _receipt ??= new ClayPaper(receipt, root.Q("receipt"));
            _credits ??= new ClayPaper(credits, root.Q("credits"));
            _board ??= new ClayPaper(board, root.Q("best"));
            _againButton.clicked += OnAgain;
            _menuButton.clicked += OnMenu;
            Texts.Changed += Say;
            Hide();
        }

        void OnDisable()
        {
            _againButton.clicked -= OnAgain;
            _menuButton.clicked -= OnMenu;
            Texts.Changed -= Say;
        }

        void OnAgain() => AgainClicked?.Invoke();
        void OnMenu() => MenuClicked?.Invoke();
        void Say() => _say?.Invoke();

        public void Hide()
        {
            _say = null;
            _screen.style.display = DisplayStyle.None;
            _receipt.Hide();
            _credits.Hide();
            _board.Hide();
        }

        /// <param name="errors">By order; below zero if it was not played.</param>
        /// <param name="place">Of this game among the best ones, or -1.</param>
        public void Show(IReadOnlyList<(string order, double error)> errors, int total, BestGames best, int place, bool record)
        {
            (_frame, _record) = (0, record);
            _screen.style.display = DisplayStyle.Flex;
            strip.gameObject.SetActive(place >= 0);
            strip.localPosition = _stripPlace + Vector3.down * (Line * place);
            _again.Show("", Button);
            _menu.Show("", Button + 1);
            _say = () =>
            {
                _title.text = Texts.Get("title");
                _accurate.text = Texts.Get("exact");
                _points.text = Texts.Get("points");
                _rows.Clear();
                foreach ((string order, double error) in errors)
                    Rows.Add(_rows, "receipt-row", Texts.Get(order + ".line"), error < 0 ? "–" : Texts.Accuracy(error), error < 0 ? "–" : Texts.Number(Points.Of(error)));
                (_moon.text, _free.text) = (Texts.Get("moon.line"), Texts.Get("free"));
                (_total.text, _sum.text) = (Texts.Get("total"), Texts.Number(total));
                _most.text = string.Format(Texts.Get("most"), Texts.Number(Points.Most * errors.Count));
                _bye.text = Texts.Get("bye");
                _stamp.text = Texts.Get("record");
                _fame.text = Texts.Get("fame");
                _boardRows.Clear();
                for (int i = 0; i < BestGames.Places; i++)
                    Rows.Add(_boardRows, "best-row", (i + 1).ToString(), i < best.Games.Count ? Texts.Number(best.Games[i].points) : "–").EnableInClassList("now", i == place);
                (_author.text, _font.text, _music.text) = (Texts.Get("credits.author"), Texts.Get("credits.font"), Texts.MusicCredit);
                _again.Text = Texts.Get("again");
                _menu.Text = Texts.Get("toMenu");
            };
            _say();
            Pose();
        }

        /// <summary>One step of the film.</summary>
        public void Step()
        {
            if (_say == null) return;
            _frame++;
            Pose();
        }

        void Pose()
        {
            // The till prints in jerks.
            float printed = Mathf.Clamp01((_frame - ReceiptFrom) / (float)(ReceiptTo - ReceiptFrom));
            _receipt.Show(ReceiptAway * (1f - printed) + (printed is > 0f and < 1f && _frame % 2 == 0 ? 0.06f : 0f));
            _credits.Show(CreditsAway * (1f - Film.Soft(_frame, CreditsFrom, CreditsTo)));
            float late = Mathf.Max(0f, _frame - BoardTo);
            _board.Show(BoardAway * (1f - Film.Soft(_frame, BoardFrom, BoardTo)) + 0.1f * Mathf.Exp(-0.5f * late) * Mathf.Sin(1.6f * late));
            bool stamped = _record && _frame >= Stamped;
            _stamp.style.visibility = stamped ? Visibility.Visible : Visibility.Hidden;
            float press = _frame == Stamped ? 1.5f : _frame == Stamped + 1 ? 0.94f : 1f;
            _stamp.style.scale = new Scale(new Vector2(press, press));
            _again.Pose(_frame);
            _menu.Pose(_frame);
        }
    }
}
