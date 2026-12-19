using System;
using System.Collections.Generic;
using SliceALot.Core;
using SliceALot.Game;
using SliceALot.TwinsMotion;
using UnityEngine;
using UnityEngine.Rendering;

namespace SliceALot.Stage
{
    /// <summary>
    /// The main menu, docs/art/main-menu.md: the title stands on the counter as cheese, the twins are behind it, and the first cut
    /// through the title starts the game. The same clock as the day has: 12 steps per second. Nothing here is scored.
    /// </summary>
    [DefaultExecutionOrder(90)]
    public sealed class MainMenu : MonoBehaviour
    {
        enum Part { Closed, Title, Cut, ToBoard, Board, FromBoard }

        // Steps: the twins come up, stare at the cut, pull the halves, look at them, leave; the board comes down.
        const int Rise = 8, Stare = 5, Pulled = 15, Pleased = 46, Gone = 56, Swap = 10;
        // The title from the mock-up, in mock-up units: the width, the size of the font, where it stands.
        const float Widest = 6.3f, Largest = 1.3f, Ground = 0.24f, Depth = 1.25f, Middle = 0.36f, Shrunk = 0.93f;
        // The height of the twins' heads over the letters.
        const float LetterTop = 0.72f, Above = 1.62f, Apart = 1.75f, ApartAfter = 1.95f, Behind = -1.3f;
        // How far the halves go aside, how they turn, how far forward the upper one falls when the cut is level.
        const float Gap = 0.3f, Yaw = 0.2f, Roll = 0.045f, Forward = 0.6f;
        // The field of view of the mock-ups: a pixel of a 1280 x 720 screen is this far in a ray.
        const float Pixel = 1f / (720f * 2.02f);

        static readonly Vector2 HintFrom = new(22f, -58f), HintTo = new(-18f, -278f);
        static readonly Vector3 CheesePlace = new(2.75f, 0.95f, 0.5f);

        [SerializeField] SwipeBoard board;
        [SerializeField] MenuText text;
        [SerializeField] TimeOfDay time;
        [SerializeField] DaySounds sounds;
        [Tooltip("Shows where to cut"), SerializeField] CutLine hint;
        [SerializeField] Transform[] crumbs;
        [Tooltip("The title stands on the counter itself"), SerializeField] Transform cuttingBoard;
        [Header("The wheel beside the Wall of Fame")]
        [SerializeField] Material cheeseRind;
        [SerializeField] Material cheeseFlesh;
        [SerializeField] Material counterShadow;

        readonly Dictionary<string, TitleWord> _words = new();
        readonly List<Half> _halves = new();
        readonly List<Vector2> _hintLine = new();
        IReadOnlyList<Customer> _twins;
        CheesePiece _cheese;
        TitleWord _word;
        Part _part;
        int _frame, _waiting, _strokes, _lucky;
        float _clock;

        /// <summary>The pieces one of the twins gets. They move as one.</summary>
        sealed class Half
        {
            public readonly List<(Transform piece, Vector3 place)> Pieces = new();
            public int Side;
            public double Volume;
            // The point it turns about, and the lowest point of the turned half.
            public Vector3 Pivot;
            public float Lowest;
        }

        /// <summary>The title is cut and the twins have left: order 1 may begin.</summary>
        public event Action Finished;

        public bool IsOpen => _part != Part.Closed;

        /// <summary>For checks from outside.</summary>
        public string Where => $"{_part} {_frame} {board.State}";

        float Size => _word.Size;

        void Awake()
        {
            for (int i = 0; i <= 72; i++) _hintLine.Add(Vector2.Lerp(HintFrom, HintTo, i / 72f) * Pixel);
        }

        void OnEnable()
        {
            Texts.Changed += OnLanguage;
            text.BoardClicked += ShowBoard;
            text.BackClicked += LeaveBoard;
        }

        void OnDisable()
        {
            Texts.Changed -= OnLanguage;
            text.BoardClicked -= ShowBoard;
            text.BackClicked -= LeaveBoard;
        }

        void OnDestroy()
        {
            if (_cheese != null) Destroy(_cheese.gameObject);
        }

        /// <param name="twins">Left and right.</param>
        public void Open(IReadOnlyList<Customer> twins)
        {
            _twins = twins;
            time.Show(TimeOfDay.Dawn);
            foreach (Transform crumb in crumbs) crumb.gameObject.SetActive(false);
            cuttingBoard.gameObject.SetActive(false);
            Stand();
            text.Open();
            sounds.MusicOpen();
            Enter(Part.Title);
            _waiting = 0;
            Show();
        }

        public void Close()
        {
            hint.Hide();
            text.Close();
            cuttingBoard.gameObject.SetActive(true);
            if (_cheese != null) _cheese.gameObject.SetActive(false);
            foreach (Transform crumb in crumbs) crumb.gameObject.SetActive(false);
            _halves.Clear();
            _part = Part.Closed;
        }

        void Enter(Part part) => (_part, _frame, _strokes) = (part, 0, 0);

        // The word of the present language, whole.
        void Stand()
        {
            string title = Texts.Get("title").ToUpperInvariant();
            if (!_words.TryGetValue(title, out _word)) _words.Add(title, _word = TitleWord.Create(title, Widest, Largest));
            board.Use(cheeseRind, cheeseFlesh);
            board.Clear();
            board.PlaceTitle(_word.Solid, _word.Outline, Centre(0f));
        }

        Vector3 Centre(float up) => new(0f, Ground + Middle * Size + up, Depth);

        void OnLanguage()
        {
            if (_part is Part.Title or Part.Board) Stand();
            if (_part == Part.Board) board.Clear();
        }

        void ShowBoard()
        {
            if (_part != Part.Title || board.State != SwipeBoard.Blade.Away) return;
            sounds.Press();
            board.TakeKnife();
            hint.Hide();
            text.HideLinks();
            if (_cheese == null) _cheese = Wheel();
            Enter(Part.ToBoard);
        }

        void LeaveBoard()
        {
            if (_part != Part.Board) return;
            sounds.Press();
            text.SquashBack();
            Stand();
            Enter(Part.FromBoard);
            Show();
        }

        CheesePiece Wheel()
        {
            CheesePiece piece = CheesePiece.Create("Cheese beside the Board", ItemGenerator.Create(ItemKind.EvenCheese, 1), cheeseRind, cheeseFlesh);
            piece.transform.SetParent(transform, false);
            piece.transform.localRotation = Quaternion.Euler(-12f, 23f, 0f);
            piece.transform.localScale = Vector3.one * 0.62f;
            CounterShadow.Cast(piece, counterShadow);
            return piece;
        }

        void Update()
        {
            if (!IsOpen) return;
            if (_part == Part.Title && board.State == SwipeBoard.Blade.Away)
            {
                // A click on a link is not a swipe.
                if (_waiting < Rise || text.IsOverLink) board.TakeKnife();
                else board.GiveKnife();
            }
            float frames = Mathf.Min(Time.deltaTime, 0.25f) * Film.FramesPerSecond;
            _clock += frames;
            while (_clock >= 1f && IsOpen)
            {
                _clock -= 1f;
                _frame++;
                _waiting++;
                board.Step();
                Show();
                text.Step();
            }
            if (!IsOpen) return;
            board.Show(frames, _clock);
            int strokes = board.State == SwipeBoard.Blade.Cutting && board.Cut != null ? board.Cut.Strokes : 0;
            if (strokes > _strokes) sounds.Saw();
            _strokes = strokes;
        }

        void Show()
        {
            switch (_part)
            {
                case Part.Title: ShowTitle(); break;
                case Part.Cut: ShowCut(); break;
                default: ShowWall(); break;
            }
        }

        // ---------- the whole title ----------

        void ShowTitle()
        {
            if (board.State == SwipeBoard.Blade.Through)
            {
                Divide();
                return;
            }
            if (board.State == SwipeBoard.Blade.Away && _waiting >= Rise) hint.Show(_hintLine, 0f);
            else hint.Hide();
            if (board.State == SwipeBoard.Blade.Cutting) text.HideLinks();
            float sunk = 1f - Film.Soft(_waiting, 0, Rise);
            Vector3 knife = board.Knife;
            foreach (Customer twin in _twins)
            {
                TwinPose p = board.State switch
                {
                    SwipeBoard.Blade.Marking => TwinPoses.WatchKnife(twin.Side, knife),
                    SwipeBoard.Blade.Cutting => TwinPoses.Strain(twin.Side, knife, _frame),
                    _ => Calm(twin.Side)
                };
                Vector3 at = Head(twin.Side, Apart);
                if (board.State != SwipeBoard.Blade.Away) p.Look = new Vector2(Mathf.Clamp((knife.x - at.x) * 0.36f, -0.95f, 0.95f), Mathf.Clamp((knife.y - at.y) * 0.6f, -0.9f, 0.85f));
                p.Rest.x = 0.5f;
                twin.Stand(p, at, 1f, sunk);
            }
        }

        Vector3 Head(int side, float x) => new(side * x, Ground + LetterTop * Size + Above, Behind);

        // Both look at the cheese between them, one glad, the other doubtful; from time to time at each other.
        TwinPose Calm(int side)
        {
            int f = (_waiting + (side > 0 ? 3 : 0)) % 84;
            TwinPose p = TwinPose.Standing(side, 0f);
            bool glance = side < 0 ? f is >= 50 and < 62 : f is >= 56 and < 72;
            p.HeadShift = new Vector3(0f, f % 12 < 6 ? 0f : 0.022f, 0f);
            p.Look = glance ? new(-side * 0.95f, 0.05f) : new(-side * 0.62f, -0.75f);
            p.HeadYaw = -side * (glance ? 0.28f : 0.18f);
            p.Blink = f is 30 or 31 or 74 or 75;
            (p.Mood, p.BrowTilt) = side < 0 ? (1, -0.2f) : (0, 0.35f);
            if (side < 0) p.BrowRight = 0.04f;
            else p.BrowLeft = 0.04f;
            return p;
        }

        // ---------- the cut title: each twin pulls his half to himself ----------

        void Divide()
        {
            hint.Hide();
            text.HideLinks();
            sounds.Unstick();
            Vector3 origin = Centre(0f), cut = board.OnCut(0.5f);
            _halves.Clear();
            var halves = new[] { new Half(), new Half() };
            var sums = new double[2];
            foreach (CheesePiece piece in board.Pieces)
            {
                int which = board.IsLeft(piece) ? 0 : 1;
                double volume = piece.Solid.Volume();
                halves[which].Volume += volume;
                sums[which] += volume * piece.Center.x;
                halves[which].Pieces.Add((piece.transform, piece.Center));
            }
            // The player may have led the knife either way: the half further to the left goes to the left twin.
            double left = sums[0] / Math.Max(halves[0].Volume, 1e-9), right = sums[1] / Math.Max(halves[1].Volume, 1e-9);
            (halves[0].Side, halves[1].Side) = left < right ? (-1, 1) : (1, -1);
            foreach (Half half in halves)
            {
                half.Pivot = new Vector3(cut.x, -Middle * Size, 0f);
                half.Lowest = float.PositiveInfinity;
                foreach (CheesePiece piece in board.Pieces)
                    if (board.IsLeft(piece) == (half == halves[0]))
                        foreach (Vector3 p in piece.Solid.Positions) half.Lowest = Mathf.Min(half.Lowest, p.y + origin.y);
                _halves.Add(half);
            }
            // Nobody says whose half is bigger, but the faces know.
            _lucky = halves[0].Volume >= halves[1].Volume ? halves[0].Side : halves[1].Side;
            PlaceCrumbs(cut.x);
            Enter(Part.Cut);
            ShowCut();
        }

        void PlaceCrumbs(float x)
        {
            Vector3[] places = { new(-0.12f, 0f, 1.6f), new(0.14f, 0f, 1.74f), new(0.3f, 0f, 1.66f), new(-0.3f, 0f, 1.72f) };
            for (int i = 0; i < crumbs.Length; i++)
            {
                crumbs[i].gameObject.SetActive(i < places.Length);
                if (i < places.Length) crumbs[i].localPosition = Film.Place(places[i] + new Vector3(x, Ground + 0.04f, 0f));
            }
        }

        void ShowCut()
        {
            if (_frame >= Gone)
            {
                board.Clear();
                Close();
                Finished?.Invoke();
                return;
            }
            if (_frame == Stare) sounds.Stretch();
            if (_frame == Pulled + 2) sounds.Say(DaySounds.Mood.Glad, _twins[_lucky < 0 ? 0 : 1].Voice, 0.5f);
            if (_frame == Pulled + 12) sounds.Say(DaySounds.Mood.Sad, _twins[_lucky < 0 ? 1 : 0].Voice * 1.06f, 0.5f);
            float pull = Film.Soft(_frame, Stare, Pulled), leave = Film.Soft(_frame, Pleased, Gone - 1);
            foreach (Half half in _halves) Move(half, pull, leave);
            foreach (Transform crumb in crumbs) crumb.gameObject.SetActive(_frame >= 2 && leave < 0.4f);
            foreach (Customer twin in _twins)
            {
                TwinPose p = _frame < Stare ? TwinPoses.Gape(twin.Side) : _frame < Pulled ? Pull(twin.Side, pull) : twin.Side == _lucky ? Happy() : Envious();
                twin.Stand(p, Head(twin.Side, Mathf.Lerp(Apart, ApartAfter, pull)), 1f, leave);
            }
        }

        void Move(Half half, float pull, float leave)
        {
            float size = Mathf.Lerp(1f, Shrunk, pull), gap = Mathf.Lerp(0.05f * Mathf.Min(1f, _frame * 0.5f), Gap, pull);
            Quaternion turn = Film.Turn(Film.Euler(0f, half.Side * Yaw * pull, half.Side * Roll * pull));
            // A half that was on top comes down in front of the other one.
            float high = half.Lowest - Ground > 0.12f ? half.Lowest - Ground : 0f, fall = Mathf.Min(1f, _frame * _frame / 25f);
            Vector3 pivot = Centre(0f) + new Vector3(half.Pivot.x + half.Side * gap, half.Pivot.y - high * fall, high > 0f ? Forward * Mathf.Min(1f, _frame / 4f) : 0f);
            // Off the counter to the twins' side.
            pivot += new Vector3(half.Side * 0.5f * leave, 1.1f * Mathf.Sin(leave * Mathf.PI * 0.9f) - 3.2f * leave * leave, -2.6f * leave);
            foreach ((Transform piece, Vector3 place) in half.Pieces)
            {
                piece.SetLocalPositionAndRotation(Film.Place(pivot) + turn * (place - half.Pivot) * size, turn);
                piece.localScale = Vector3.one * size;
            }
        }

        // Hands on the half, the whole body goes back with it.
        TwinPose Pull(int side, float pull)
        {
            TwinPose p = TwinPose.Standing(side, 0f);
            p.Look = new(-side * 0.5f, -0.85f);
            p.Lean = -side * Mathf.Lerp(0.14f, 0.02f, pull);
            p.HeadPitch = 0.1f;
            p.BrowTilt = -0.5f;
            p.Eyes = 1.12f;
            p.Mood = 0;
            float shake = _frame % 2 == 0 ? 0.03f : 0f;
            p.Left = new(new(-0.5f, -1.75f + shake, 1.75f), new(-1.05f, -1.75f, 0.8f));
            p.Right = new(new(0.5f, -1.75f + shake, 1.75f), new(1.05f, -1.75f, 0.8f));
            return p;
        }

        TwinPose Happy()
        {
            // As the left one; the other is his mirror.
            TwinPose p = TwinPose.Standing(-1, 0f);
            bool nods = _frame is >= 24 and < 27 or >= 30 and < 33;
            (p.Mood, p.BrowTilt, p.Look, p.HeadYaw, p.Lean) = (1, -0.25f, new(-0.15f, -0.95f), 0.1f, 0.05f);
            p.BrowLeft = p.BrowRight = 0.05f;
            p.HeadPitch = nods ? 0.16f : 0.06f;
            p.Rest.x = 0.55f;
            return _lucky < 0 ? p : p.Mirrored();
        }

        TwinPose Envious()
        {
            TwinPose p = TwinPose.Standing(1, 0f);
            // First his own half, then his brother's.
            bool own = _frame < Pulled + 6;
            (p.Mood, p.BrowTilt, p.Look, p.HeadYaw, p.Lean) = own ? (0, 0.1f, new Vector2(0.15f, -0.95f), -0.08f, 0f) : (-1, 0.42f, new Vector2(-0.9f, -0.35f), -0.35f, 0.1f);
            p.Dy = 0.03f;
            p.BrowLeft = 0.04f;
            p.Blink = _frame is Pulled + 6;
            p.Rest.x = 0.55f;
            return _lucky < 0 ? p : p.Mirrored();
        }

        // ---------- the Wall of Fame ----------

        void ShowWall()
        {
            float there = _part == Part.Board ? 1f : Film.Soft(_frame, 0, Swap - 1);
            if (_part == Part.FromBoard) there = 1f - there;
            // It swings once on its ropes when it stops.
            float late = _part == Part.ToBoard || _part == Part.Board ? _frame + (_part == Part.Board ? Swap : 0) - (Swap - 1) : -1f;
            float bounce = late >= 0f ? 0.12f * Mathf.Exp(-0.5f * late) * Mathf.Sin(1.6f * late) : 0f;
            text.Hang(4.2f * (1f - there) + bounce);
            board.Lift(Centre(0f).y + 5f * there, 1f);
            foreach (Customer twin in _twins) twin.Stand(Calm(twin.Side), Head(twin.Side, Apart), 1f, there);
            _cheese.gameObject.SetActive(there > 0f);
            _cheese.transform.localPosition = Film.Place(CheesePlace + Vector3.up * (4f * (1f - there) * (1f - there)));
            if (_frame < Swap) return;
            if (_part == Part.ToBoard)
            {
                board.Clear();
                text.ShowBack();
                sounds.Land();
                Enter(Part.Board);
            }
            else if (_part == Part.FromBoard)
            {
                text.TakeDown();
                text.ShowLinks();
                _cheese.gameObject.SetActive(false);
                sounds.Land();
                Enter(Part.Title);
            }
        }
    }
}
