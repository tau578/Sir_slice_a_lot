using System;
using System.Collections.Generic;
using SliceALot.Core;
using SliceALot.Game;
using SliceALot.TwinsMotion;
using UnityEngine;
using UnityEngine.UIElements;

namespace SliceALot.Stage
{
    /// <summary>The words of the main menu and of the Wall of Fame: docs/art/main-menu.md and docs/art/leaderboard.md.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class MenuText : MonoBehaviour
    {
        [SerializeField] Transform board;

        VisualElement _screen, _row, _rows, _words;
        Label _title, _empty;
        Button _boardLink, _language, _sound, _palette, _backButton;
        ClayLump _hint;
        ClayButton _back, _boardCaption, _languageCaption;
        ClayPaper _wall;
        int _frame;

        public event Action BoardClicked, BackClicked;

        /// <summary>The mouse is on something that can be pressed.</summary>
        public bool IsOverLink { get; private set; }

        void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("menu");
            _row = root.Q("links");
            _boardLink = root.Q<Button>("board-link");
            _language = root.Q<Button>("language");
            _sound = root.Q<Button>("sound");
            _palette = root.Q<Button>("palette");
            _hint = new ClayLump(root.Q("start"));
            _words = root.Q("start-words");
            _title = root.Q<Label>("board-title");
            _rows = root.Q("board-rows");
            _empty = root.Q<Label>("board-empty");
            _backButton = root.Q<Button>("back");
            _back = new ClayButton(_backButton);
            (_boardCaption, _languageCaption) = (new ClayButton(_boardLink), new ClayButton(_language));
            _wall ??= new ClayPaper(board, root.Q("board"));

            foreach (Button each in new[] { _boardLink, _language, _sound, _palette, _backButton })
            {
                each.RegisterCallback<PointerEnterEvent>(_ => IsOverLink = true);
                each.RegisterCallback<PointerLeaveEvent>(_ => IsOverLink = false);
            }
            _boardLink.clicked += OnBoard;
            _backButton.clicked += OnBack;
            _language.clicked += SwitchLanguage;
            _sound.clicked += SwitchSound;
            _palette.clicked += Palette.Next;
            Texts.Changed += Say;
            Palette.Changed += _palette.MarkDirtyRepaint;
        }

        void OnDisable()
        {
            _boardLink.clicked -= OnBoard;
            _backButton.clicked -= OnBack;
            _language.clicked -= SwitchLanguage;
            _sound.clicked -= SwitchSound;
            _palette.clicked -= Palette.Next;
            Texts.Changed -= Say;
            Palette.Changed -= _palette.MarkDirtyRepaint;
        }

        void OnBoard() => BoardClicked?.Invoke();
        void OnBack() => BackClicked?.Invoke();
        static void SwitchLanguage() => Texts.Russian = !Texts.Russian;

        void SwitchSound()
        {
            SoundSwitch.On = !SoundSwitch.On;
            _sound.MarkDirtyRepaint();
        }

        public void Open()
        {
            _screen.style.display = DisplayStyle.Flex;
            _back.Hide();
            _wall.Hide();
            Say();
            ShowLinks();
        }

        public void Close()
        {
            _screen.style.display = DisplayStyle.None;
            _wall.Hide();
        }

        public void ShowLinks()
        {
            _row.style.display = DisplayStyle.Flex;
            _languageCaption.Text = Texts.Get("language");
            _hint.Show(_frame + 2);
        }

        public void HideLinks()
        {
            _row.style.display = DisplayStyle.None;
            IsOverLink = false;
            _hint.Squash(_frame);
        }

        public void ShowBack() => _back.Show(Texts.Get("back"), _frame);
        public void SquashBack() => _back.Squash(_frame);

        /// <param name="up">How far above its place the board hangs, in mock-up units.</param>
        public void Hang(float up) => _wall.Show(up);
        public void TakeDown() => _wall.Hide();

        void Say()
        {
            _languageCaption.Text = Texts.Get("language");
            _boardCaption.Text = _title.text = Texts.Get("fame");
            ClayLine.Spell(_words, Texts.Get("menu.start"));
            _back.Text = Texts.Get("back");
            _empty.text = Texts.Get("fame.empty");
            IReadOnlyList<(int points, DateTime date)> games = Records.Best.Games;
            _empty.style.display = games.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            _rows.EnableInClassList("close", games.Count == 0);
            _rows.Clear();
            for (int i = 0; i < BestGames.Places; i++)
            {
                bool played = i < games.Count;
                Rows.Add(_rows, "fame-row", (i + 1).ToString(), played ? Texts.Date(games[i].date) : "", played ? Texts.Number(games[i].points) : "–").EnableInClassList("none", !played);
            }
        }

        /// <summary>One step of the film.</summary>
        public void Step()
        {
            _frame++;
            _hint.Pose(_frame);
            _back.Pose(_frame);
        }
    }
}
