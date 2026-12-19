using System;
using System.Collections.Generic;
using SliceALot.Core;
using SliceALot.Game;
using SliceALot.TwinsMotion;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SliceALot.Stage
{
    /// <summary>
    /// The whole game in the agreed look: nine orders, the Moon and the list of errors. One clock, 12 steps per second, moves the
    /// customers, the scales, the words and the cut pieces; the whole item and the sawing hand move smoothly by the same clock.
    /// The motion is the one of docs/art/animation.md, spread from two pieces to as many as there are customers.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class Day : MonoBehaviour
    {
        enum Part { Landing, Inspection, Weighing, Leaving, Moon, Final }

        // Frames of the storyboard "from the cut to the scale": it starts 2 frames after the knife is out; the scale stands on
        // the counter on its frame 18, and from there the frames of the scale are counted.
        const int KnifeOut = 2, ScaleDown = 18, Stopped = 38, Silence = 6, LeaveTime = 14, Rise = 9, MoonHangs = 24;
        // The customers' line before the item falls: how long it stays, with the small words below it too, and how long it is squashed.
        const int Line = 26, LongLine = 38, LineGone = 3;
        const float OutOfSight = 60f, FallTime = 2.6f, GloveSize = 0.8f, OnPlate = 0.92f, Opened = 2.05f, ScaleDepth = 0.75f, Counter = 0.28f, OnBoard = 0.42f;
        // The scales stand closer to the camera than the customers, so they stand closer together too.
        const float ScaleSpacing = 0.765f;
        // How far apart the four figures of the round one stand, and the size of the one that got a fair share.
        const float RoundSpacing = 1.75f, FigureSize = 0.58f;
        const double NotPlayed = -1;
        // Where the Moon and the mouse are beside the receipt, and how much smaller the Moon is there.
        const float MoonSmaller = 0.7f;
        // More voices at once are noise.
        const int MostVoices = 3;
        // Degrees after which the player knows that the item turns.
        const float TurnLearned = 15f;

        static readonly Vector3 MoonMiddle = new(0f, 1.9f, 1f), MoonAside = new(-2.3f, 2.62f, 0.6f), MouseAside = new(2.96f, 0.95f, -1.3f);
        static readonly float[] CrumbSpeed = { -0.5f, 0.42f, -0.16f, 0.75f }, CrumbJump = { 1.5f, 1.9f, 1.1f, 1.2f };

        [SerializeField] SwipeBoard board;
        [SerializeField] CounterText text;
        [SerializeField] MainMenu menu;
        [SerializeField] FinalScreen final;
        [SerializeField] TimeOfDay time;
        [SerializeField] Shelves shelves;
        [SerializeField] DaySounds sounds;
        [SerializeField] CustomerGroup[] groups;
        [Tooltip("Left and right; poses: holds, open"), SerializeField] SirHand[] scaleHands;
        [SerializeField] ClayDial[] dials;
        [Tooltip("Put away when the scales come"), SerializeField] Transform cuttingBoard;
        [SerializeField] ClaySausage[] threads;
        [SerializeField] Transform[] crumbs;

        [Header("Materials")]
        [SerializeField] Material cheeseRind;
        [SerializeField] Material cheeseFlesh;
        [Tooltip("Vertex colours: everything that is not cheese"), SerializeField] Material clay;
        [Tooltip("The same for the nugget"), SerializeField] Material gold;
        [Tooltip("Darkens the counter and never the customers"), SerializeField] Material counterShadow;
        [Tooltip("For the round one: made for an eye of radius 0.18, with the centre of the eye as its own"), SerializeField] GameObject pupil;
        [Tooltip("For the buttons of the round one: radius 1, flat towards the viewer"), SerializeField] GameObject buttonHole;
        [Tooltip("What his pieces grow into"), SerializeField] RoundFigure figure;

        [Header("Playing")]
        [Tooltip("Order to begin with: 1 to 9 after the main menu, 10 is the epilogue. In Play Mode press 1 to 9 or 0"), Range(1, 10), SerializeField] int firstOrder = 1;
        [Tooltip("Number of the first set of shapes; 0 is random"), SerializeField] int firstSeed;

        [Header("Reaction: decision 58")]
        [Tooltip("Below this error everybody nods"), SerializeField] float evenBelow = 0.05f;
        [Tooltip("Below this error they quarrel over a piece, above it one despairs"), SerializeField] float slightBelow = 0.15f;

        readonly double[] _errors = new double[Order.All.Length];
        readonly List<Flight> _flights = new();
        readonly List<CheesePiece> _loose = new();
        readonly List<RoundFigure> _grown = new();
        readonly Vector3[] _threadLeft = new Vector3[3], _threadRight = new Vector3[3];
        // The customers' lines already said in this game, by step.
        readonly Dictionary<int, List<int>> _said = new();
        Part _part;
        CustomerGroup _group;
        Material _clay, _gold;
        Vector3 _exit, _boardPlace, _boardGone;
        // The step on which the item falls: later than 0 if the customers say something first.
        int _fall;
        int _index, _frame, _waiting, _seed, _cutsShown, _strokes;
        float _clock, _timeFrom, _timeTo, _cutTime;
        double[] _shares, _fair;
        double _error;
        bool _missing, _opened, _cheers;
        // Nobody has turned the item since order 1: the hint comes once more in order 2.
        bool _mustLearnToTurn;

        /// <summary>A piece on its way to its scale.</summary>
        sealed class Flight
        {
            public CheesePiece Piece;
            public int Person;
            public Vector3 Start, Away;
            public Quaternion From, To;
            public float Size, Depth;
        }

        Order Current => Order.All[_index];
        // Not the same shape in two orders of one game.
        int Shape => _seed * Order.All.Length + _index;
        int People => Current.Shares.Length;
        bool IsCheese => Current.Item is ItemKind.EvenCheese or ItemKind.CrookedCheese;

        /// <summary>For checks from outside: what is going on and on which step.</summary>
        public string Where => $"{_index + 1} {Current.Id} {_part} {_frame} {board.State}";
        public double LastError => _error;

        void Awake()
        {
            _seed = firstSeed != 0 ? firstSeed : Environment.TickCount & 0xFFFF;
            _boardPlace = cuttingBoard.localPosition;
            Array.Fill(_errors, NotPlayed);
        }

        void OnEnable()
        {
            text.NextClicked += Next;
            menu.Finished += StartGame;
            final.AgainClicked += Again;
            final.MenuClicked += BackToMenu;
            board.PieceMade += Dress;
        }

        void OnDisable()
        {
            text.NextClicked -= Next;
            menu.Finished -= StartGame;
            final.AgainClicked -= Again;
            final.MenuClicked -= BackToMenu;
            board.PieceMade -= Dress;
        }

        void Start()
        {
            _clay = time.Copy(clay);
            _gold = time.Copy(gold);
            if (firstOrder > 1)
            {
                _timeTo = TimeOf(firstOrder - 1);
                Begin(firstOrder - 1);
                Show();
                return;
            }
            OpenMenu();
        }

        void OpenMenu()
        {
            // The morning comes while the cheese of order 1 falls.
            _timeTo = TimeOfDay.Dawn;
            Prepare(0);
            menu.Open(_group.Customers);
        }

        void StartGame()
        {
            Begin(0);
            Show();
        }

        void Update()
        {
            Keyboard keyboard = Keyboard.current;
            for (int i = 0; keyboard != null && i < Order.All.Length; i++)
                if (keyboard[Key.Digit1 + i].wasPressedThisFrame)
                {
                    if (menu.IsOpen) menu.Close();
                    Begin(i);
                }
            if (menu.IsOpen) return;

            // After a long frame the film does not hurry to catch up.
            float frames = Mathf.Min(Time.deltaTime, 0.25f) * Film.FramesPerSecond;
            _clock += frames;
            while (_clock >= 1f)
            {
                _clock -= 1f;
                _frame++;
                _waiting++;
                board.Step();
                Show();
                text.Step();
                final.Step();
                if (text.Landed) sounds.Letter();
                if (final.Stamps) sounds.Press();
            }
            if (_part == Part.Landing)
            {
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) CutTheLineShort();
                Fall(_frame + _clock);
            }
            // After the cut the hand still has to leave.
            else board.Show(frames, _clock);
            SoundTheMotion();
        }

        void Next()
        {
            if (_part != Part.Weighing) return;
            sounds.Press();
            text.SquashResult();
            (_part, _frame) = (Part.Leaving, 0);
        }

        void Again()
        {
            ForgetTheGame();
            Begin(0);
            sounds.Press();
        }

        void BackToMenu()
        {
            ForgetTheGame();
            sounds.Hush();
            OpenMenu();
            sounds.Press();
        }

        // The next one has other shapes. The best games stay.
        void ForgetTheGame()
        {
            _seed++;
            _said.Clear();
            Array.Fill(_errors, NotPlayed);
        }

        // Morning, day and evening last three orders each, then the night comes.
        static float TimeOf(int index) => Mathf.Min(index / 3, 3);

        void Begin(int index)
        {
            (_part, _frame, _waiting) = (Part.Landing, 0, 0);
            (_timeFrom, _timeTo) = (_timeTo, TimeOf(index));
            Prepare(index);
            (_missing, _opened, _cutsShown, _strokes, _cutTime) = (false, false, Current.Cuts, 0, 0f);
            sounds.Hush();
            sounds.MusicOpen();

            if (IsCheese) board.Use(cheeseRind, cheeseFlesh);
            else if (Current.Item == ItemKind.Nugget) board.Use(_gold, _gold);
            else board.Use(_clay, _clay);
            board.Clear();
            board.Place(ItemGenerator.Create(Current.Item, Shape), Current.View, Current.Cuts, People);

            _fall = !text.ShowIntro(Current.Id, 5) ? 0 : Texts.Has(Current.Id + ".introBelow") ? LongLine : Line;
            Fall(0f);
            if (_fall == 0) SayTheTask();
        }

        // The stage as it is before the order: the right customers, the shelves of that hour, nothing on the counter.
        void Prepare(int index)
        {
            _index = index;
            _flights.Clear();
            _loose.Clear();
            foreach (RoundFigure each in _grown) Destroy(each.gameObject);
            _grown.Clear();

            _group = null;
            foreach (CustomerGroup each in groups)
            {
                bool comes = each.Order == Current.Id;
                each.gameObject.SetActive(comes);
                if (comes) _group = each;
            }
            shelves.Show(index);
            shelves.Hang(People < 6);
            PutBoardAway(0f);
            foreach (ClayDial dial in dials) dial.Hide();
            foreach (SirHand hand in scaleHands) hand.Hide();
            foreach (ClaySausage thread in threads) thread.Hide();
            foreach (Transform crumb in crumbs) crumb.gameObject.SetActive(false);
            text.Clear();
            final.Hide();
        }

        // Whoever plays again has read it already. The customers still have to come up.
        void CutTheLineShort()
        {
            int soonest = Mathf.Max(_frame, Rise) + 1 + LineGone;
            if (soonest < _fall) _fall = soonest;
        }

        // The words land after the item.
        void SayTheTask()
        {
            if (_index == 0) _mustLearnToTurn = true;
            text.ShowTask(Current.Id, Current.Cuts, 6, _index == 0, _mustLearnToTurn && _index < 2);
            if (_group != null && Current.IsWeighed && !Array.TrueForAll(Current.Shares, s => s == Current.Shares[0]))
            {
                var places = new List<Vector3>();
                foreach (Customer each in _group.Customers) places.Add(OnStage(new Vector3(each.Place(0f).x, Counter, 1.2f)));
                text.ShowShares(Fractions(Current.Shares), places, 14);
            }
        }

        // Colours for what is not cheese, and a shadow that stays on the counter.
        void Dress(CheesePiece piece)
        {
            if (!IsCheese) ItemPaint.Paint(piece, Current.Item, Shape, _clay.GetFloat("_ClayScale"));
            if (Current.Item == ItemKind.RoundOne) PutDots(piece);
            CounterShadow.Cast(piece, counterShadow);
        }

        // The pupils and the holes of the buttons go on the piece that has their place. A dot cut in two stays on both.
        void PutDots(CheesePiece piece)
        {
            void Put(GameObject dot, Vector3 surface, Vector3 place, Quaternion turn, float size)
            {
                const float near = 0.1f;
                if (!piece.Solid.Positions.Exists(p => (p - surface).sqrMagnitude < near * near)) return;
                Transform made = Instantiate(dot, piece.transform).transform;
                made.gameObject.SetActive(true);
                made.SetLocalPositionAndRotation(place - piece.Center, turn);
                made.localScale = Vector3.one * size;
            }

            foreach ((Vector3 centre, float radius) in RoundOne.Eyes(Shape)) Put(pupil, centre + Vector3.back * radius, centre, Quaternion.identity, radius / 0.18f);
            foreach ((Vector3 place, Vector3 outward, float radius) in RoundOne.ButtonHoles(Shape)) Put(buttonHole, place, place, Quaternion.FromToRotation(Vector3.back, outward), radius);
        }

        // ---------- one step ----------

        void Show()
        {
            if (_part == Part.Leaving && _frame >= LeaveTime) Begin(_index + 1);
            if (_part == Part.Landing && _frame >= _fall + Rise)
            {
                board.Lift(1.9f, 1f);
                board.GiveKnife();
                sounds.MusicWhileCutting();
                (_part, _frame) = (Part.Inspection, 0);
            }
            if (_part == Part.Inspection) FollowTheCut();
            if (_part == Part.Moon && _frame >= MoonHangs) EndGame();
            time.Show(Mathf.Lerp(_timeFrom, _timeTo, Film.Soft(_part == Part.Landing ? _frame : Rise, 0, Rise)));

            switch (_part)
            {
                case Part.Landing: ShowLanding(); break;
                case Part.Inspection: ShowInspection(); break;
                case Part.Weighing: ShowWeighing(_frame - KnifeOut); break;
                case Part.Leaving: ShowLeaving(); break;
                default: ShowMoon(); break;
            }
        }

        void FollowTheCut()
        {
            bool closing = board.State == SwipeBoard.Blade.Closing, through = board.State == SwipeBoard.Blade.Through;
            // Each hint goes when its action is done; with the item cut it is too late for both.
            bool cut = board.State is not (SwipeBoard.Blade.Away or SwipeBoard.Blade.Marking);
            if (board.Turned > TurnLearned) _mustLearnToTurn = false;
            if (cut) text.HideCutHint();
            if (cut || !_mustLearnToTurn) text.HideTurnHint();
            if ((closing || through) && _cutsShown != board.CutsLeft) text.PullKnife(_cutsShown = board.CutsLeft);
            if ((closing || through) && !_opened) sounds.Unstick();
            _opened = closing || through;
            // Said again after every cut that did not help.
            bool missing = closing && board.CutsLeft == 0;
            if (missing && !_missing)
            {
                text.ShowMissing(board.PieceCount, People);
                sounds.Say(DaySounds.Mood.Sad, VoiceOf(0), 0.5f, 0.3f);
            }
            _missing = missing;
            if (through) CutThrough();
        }

        // ---------- the item falls in, the customers come up ----------

        void Fall(float frame)
        {
            // The round one is the customer himself: he falls first and then speaks.
            if (Current.Item != ItemKind.RoundOne) frame -= _fall;
            if (frame < 0f)
            {
                board.Lift(OutOfSight, 1f);
                return;
            }
            if (frame < FallTime)
            {
                float fallen = frame / FallTime;
                board.Lift(Mathf.Lerp(5.4f, 1.9f, fallen * fallen), 1f + 0.05f * Mathf.Sin(fallen * Mathf.PI));
                return;
            }
            // Flattened by the blow, it wobbles and calms down; the bottom stays where it is.
            float after = frame - FallTime, flat = 0.26f * Mathf.Exp(-0.9f * after) * Mathf.Sin(1.9f * after);
            board.Lift(1.9f - 1.75f * flat, 1f - flat);
        }

        void ShowLanding()
        {
            bool himself = Current.Item == ItemKind.RoundOne;
            if (_frame == (himself ? 0 : _fall) + Mathf.CeilToInt(FallTime)) sounds.Land();
            if (_fall > 0)
            {
                if (_frame == Rise - 1) sounds.Say(DaySounds.Mood.Talk, VoiceOf(0), 0.5f);
                if (_frame == _fall - LineGone) text.SquashTask();
                if (_frame == _fall) SayTheTask();
            }
            // Somebody says the order; the words are on the counter.
            if (_frame == _fall + Rise - 1 && (_group != null || himself)) sounds.Say(DaySounds.Mood.Talk, VoiceOf(0), 0.5f);
            Everybody((c, _) => Waiting(c), 0f, 1f - Film.Soft(_frame, 0, Rise - 1));
        }

        void Everybody(Func<Customer, int, TwinPose> pose, float middle, float sunk = 0f)
        {
            if (_group == null) return;
            _group.ShowBody(sunk);
            for (int i = 0; i < _group.Customers.Count; i++) _group.Customers[i].Show(pose(_group.Customers[i], i), middle, sunk);
        }

        TwinPose Waiting(Customer c) => Stances.Waiting(c.Stance, c.Side, _waiting + c.Shift);

        // ---------- turning, marking, cutting ----------

        void ShowInspection()
        {
            int steps = board.Steps;
            Vector3 knife = board.Knife;
            Everybody((c, _) =>
            {
                TwinPose p = board.State switch
                {
                    SwipeBoard.Blade.Marking => TwinPoses.WatchKnife(c.Side, knife),
                    SwipeBoard.Blade.Cutting => TwinPoses.Strain(c.Side, knife, _frame),
                    SwipeBoard.Blade.Closing => TwinPoses.Gape(c.Side),
                    _ => steps < 14 ? TwinPoses.Relief(c.Side, steps) : Waiting(c)
                };
                // The twins' gaze is counted from their own places.
                if (board.State is SwipeBoard.Blade.Marking or SwipeBoard.Blade.Cutting) p.Look = c.GazeTo(knife, 0f);
                return p;
            }, 0f);
        }

        // ---------- from the cut to the scales ----------

        void CutThrough()
        {
            _cutTime = _waiting / Film.FramesPerSecond;
            _exit = board.Cut.Point(board.Cut.Length);
            (_part, _frame) = (Current.IsWeighed ? Part.Weighing : Part.Moon, 0);
            // The one left if the pieces were not enough.
            text.PullKnife(0);
            var pieces = new List<CheesePiece>(board.Pieces);
            // Equal shares are handed out from left to right, so that the pieces do not cross in the air.
            pieces.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            if (!Current.IsWeighed)
            {
                foreach (CheesePiece piece in pieces) _flights.Add(Plan(piece, -1, 1f));
                sounds.MusicOpen();
                sounds.MoonApart();
                return;
            }
            sounds.MusicWhileWeighing();

            var volumes = new List<double>();
            double total = 0, owed = 0;
            foreach (CheesePiece piece in pieces)
            {
                volumes.Add(piece.Solid.Volume());
                total += volumes[^1];
            }
            foreach (double share in Current.Shares) owed += share;
            int[] given = FairShare.Assign(volumes, Current.Shares);
            FairShare.SortEqualShares(given, Current.Shares);
            _shares = new double[People];
            _fair = new double[People];
            float widest = 0f;
            for (int i = 0; i < People; i++)
            {
                _fair[i] = Current.Shares[i] / owed;
                if (given[i] < 0) continue;
                _shares[i] = volumes[given[i]] / total;
                widest = Mathf.Max(widest, 2f * pieces[given[i]].HalfWidth(Laid(pieces[given[i]])));
            }

            // One size for all: otherwise the pieces could not be compared by eye.
            float size = Mathf.Min(board.Size * OnPlate, 2.1f * ClayDial.PlateRadius * DialSize / widest);
            for (int i = 0; i < People; i++)
                if (given[i] >= 0) _flights.Add(Plan(pieces[given[i]], i, size));
            for (int i = 0; i < pieces.Count; i++)
                if (Array.IndexOf(given, i) < 0) _loose.Add(pieces[i]);

            _error = _errors[_index] = FairShare.Error(volumes, Current.Shares);
            if (Current.Item == ItemKind.RoundOne) GrowAll();
            if (HasThreads)
                for (int i = 0; i < threads.Length; i++)
                {
                    Vector3 point = OnStage(board.OnCut(0.25f + 0.25f * i));
                    _threadLeft[i] = _flights[0].Piece.transform.InverseTransformPoint(point);
                    _threadRight[i] = _flights[1].Piece.transform.InverseTransformPoint(point);
                }

            Debug.Log($"[Playtest] order={_index + 1} {Current.Id} shape={Shape} shares={string.Join("/", Array.ConvertAll(_shares, Texts.Percent))} " +
                      $"error={Texts.Percent(_error)} pieces={pieces.Count} time={_cutTime:0.0}s");
        }

        Flight Plan(CheesePiece piece, int person, float size)
        {
            Quaternion from = piece.transform.localRotation, to = Laid(piece);
            Vector3 away = Film.Place(from * piece.Away), start = Film.Place(piece.transform.localPosition);
            away.z = 0f;
            return new Flight
            {
                Piece = piece, Person = person, From = from, To = to, Start = start, Size = size, Depth = piece.DepthBelowPivot(to),
                Away = away.magnitude < 0.2f ? Vector3.right * (start.x < 0f ? -1f : 1f) : away.normalized
            };
        }

        // How a piece lies on its scale. A lump lies on its cut, an island or a blanket stays the right way up.
        Quaternion Laid(CheesePiece piece)
        {
            Quaternion from = piece.transform.localRotation;
            List<Vector3> cuts = piece.Solid.CutNormals;
            if (!Current.LiesOnCut) return Quaternion.Slerp(Quaternion.identity, Current.View, Current.Item == ItemKind.Island ? 0.4f : 0.7f);
            if (cuts.Count == 0) return from;
            Vector3 face = Film.Place(new(-0.1f, -0.98f, 0.05f)).normalized;
            return Quaternion.FromToRotation(from * cuts[^1], face) * from;
        }

        float DialSize => People switch { <= 3 => 0.96f, 4 => 0.82f, _ => 0.6f };

        // The places of the customers behind the scales are in the scene; a customer who is cut himself has none.
        Vector3 DialPlace(int person)
        {
            float x = _group != null ? _group.Customers[person].Place(1f).x : (person - (People - 1) * 0.5f) * RoundSpacing;
            return new Vector3(x * ScaleSpacing, Counter, ScaleDepth);
        }

        /// <param name="f">Frames of the storyboard "from the cut to the scale".</param>
        void ShowWeighing(int f)
        {
            int swing = f - ScaleDown, reaction = swing - Stopped;
            if (_frame == 3) text.SquashTask();
            // The pieces land on two steps, see Fly.
            if (f is 25 or 26) sounds.TouchScale();
            if (reaction == 0) sounds.Gulp();
            if (reaction == Silence)
            {
                ShowResult();
                sounds.MusicOpen();
                Speak();
            }

            float up = Film.Key(f, (5, -4f), (7, -3.1f), (9, -1.9f), (11, -0.6f), (12, 0.1f), (13, 0.42f), (14, 0.5f), (15, 0.45f), (16, 0.28f), (17, 0.1f), (18, 0f));
            float near = Film.Key(f, (5, 2.5f), (11, 2.3f), (12, 2f), (13, 1.6f), (14, 1.1f), (15, 0.65f), (16, 0.3f), (17, 0.1f), (18, 0f));
            if (f >= 6) ShowScales(up, near, swing);
            _boardGone = cuttingBoard.localPosition - _boardPlace;
            PutBoardAway(Film.Soft(f, 2, 9));
            ShowScaleHands(f, up, near);
            foreach (Flight flight in _flights) Fly(flight, f);
            foreach (CheesePiece piece in _loose) Drop(piece, f);
            ShowThreads(_frame);
            ShowCrumbs(_frame);
            ShowGrown(swing, reaction, true);

            float middle = Film.Soft(f, 7, 19);
            Everybody((c, i) =>
            {
                if (_frame < 4) return TwinPoses.Gape(c.Side);
                if (f < 4) return TwinPoses.WatchKnife(c.Side, new(0f, 1.7f));
                if (swing < 8) return TwinPoses.Stroll(c.Side, middle, f);
                if (reaction >= 0) return React(c, i, reaction);
                TwinPose p = TwinPoses.FollowScale(c.Side, swing, 0f);
                // Everybody stares at their own needle.
                p.Look = new Vector2(Mathf.Sin(swing * 0.9f + i) * (swing < 30 ? 0.25f : 0.05f), -0.85f);
                return p;
            }, middle);
        }

        // The same swing for every result: it does not give the answer away before the end.
        static float Wobble(float swing) => Film.Swing(swing,
            (7, 0f), (10, -0.11f), (14, 0.15f), (18, -0.12f), (22, 0.09f), (26, -0.06f), (30, 0.035f), (34, -0.018f), (38, 0f));

        void ShowScales(float up, float near, int swing)
        {
            for (int i = 0; i < People; i++)
            {
                // The swings are shifted by a step, so that the neighbours do not go together; all end by the same frame.
                int own = swing >= Stopped ? swing : swing - i % 3;
                float empty = (float)Dial.Angle(0, _fair[i]), answer = (float)Dial.Angle(_shares[i], _fair[i]);
                float angle = Mathf.Lerp(empty, answer, Film.Soft(own, 7, 16)) + Wobble(own) * (i % 2 == 0 ? 230f : -230f);
                float pressed = _shares[i] > 0 ? Film.Key(own, (6, 0f), (8, 0.07f), (10, 0.02f), (12, 0.04f)) : 0f;
                dials[i].Show(DialPlace(i) + new Vector3(0f, up, near), DialSize, angle, pressed);
            }
        }

        // Every scale stands on the counter itself, not on the board.
        void PutBoardAway(float gone)
        {
            cuttingBoard.localPosition = _boardPlace + Film.Place(new Vector3(0f, -3f * gone * gone, 2.6f * gone));
            cuttingBoard.gameObject.SetActive(gone < 1f);
        }

        // Where the centre of a piece is when it lies on its scale.
        Vector3 Rest(Flight flight, bool settled)
        {
            // Until the scale stands still the piece aims at the place where its plate will be.
            Vector3 p = settled ? Film.Place(transform.InverseTransformPoint(dials[flight.Person].Plate.position)) : ClayDial.PlateAt(DialPlace(flight.Person), DialSize);
            return p + Vector3.up * (0.05f + flight.Depth * flight.Size);
        }

        void Fly(Flight flight, int f)
        {
            int g = f + KnifeOut;
            Vector3 rest = Rest(flight, f >= ScaleDown);
            float open = Film.Key(g, (0, 0.03f), (2, 0.03f), (3, 0.07f), (4, 0.1f), (5, 0.15f), (6, 0.21f), (7, 0.29f), (8, 0.4f), (9, 0.54f), (10, 0.7f),
                (12, 1.05f), (14, 1.42f), (16, 1.74f), (18, 1.95f), (20, 2.05f));
            // First away from the cut, wherever it goes, then each to its own place.
            Vector3 apart = flight.Start + flight.Away * open + Vector3.up * Film.Key(g, (0, 0.1f), (1, -0.04f), (2, 0.02f), (3, 0f));
            var aside = new Vector3(Mathf.Lerp(flight.Start.x, rest.x, open / Opened), Film.Key(g, (5, 1.86f), (8, 1.84f), (12, 1.98f), (16, 2.2f), (20, 2.32f)),
                Mathf.Lerp(1f, 1.45f, Film.Soft(g, 8, 18)));
            Vector3 p = Vector3.Lerp(apart, aside, Film.Soft(g, 5, 14));
            if (f > 12)
            {
                bool first = flight.Person % 2 == 0;
                var above = new Vector3(rest.x, rest.y + (first ? 0.85f : 1.35f), 1.45f);
                p = Vector3.Lerp(p, above, Film.Soft(f, 12, 20));
                p = Vector3.Lerp(p, rest, Film.Soft(f, 18, first ? 25 : 26));
            }
            Transform piece = flight.Piece.transform;
            piece.SetLocalPositionAndRotation(Film.Place(p), Quaternion.Slerp(flight.From, flight.To, Film.Soft(f, 8, 20)));
            piece.localScale = Vector3.one * Mathf.Lerp(board.Size, flight.Size, Film.Soft(f, 8, 25));
        }

        // Extra pieces go to nobody: they fall on the cutting board and leave with it.
        void Drop(CheesePiece piece, int f)
        {
            Transform t = piece.transform;
            Vector3 p = t.localPosition, gone = cuttingBoard.localPosition - _boardPlace;
            if (f < 2) p.y = Mathf.Max(OnBoard + piece.DepthBelowPivot(t.localRotation) * board.Size, p.y - 0.35f * (f + KnifeOut));
            else p += gone - _boardGone;
            t.localPosition = p;
            piece.gameObject.SetActive(cuttingBoard.gameObject.activeSelf);
        }

        bool HasThreads => IsCheese && _flights.Count == 2;

        void ShowThreads(int g)
        {
            if (HasThreads && g == 3) sounds.Stretch();
            for (int i = 0; i < threads.Length; i++)
            {
                int snaps = 7 + 2 * i;
                if (HasThreads && g == snaps) sounds.Snap(i);
                if (!HasThreads || g < 3 || g >= snaps)
                {
                    threads[i].Hide();
                    continue;
                }
                Vector3 a = Film.Place(transform.InverseTransformPoint(_flights[0].Piece.transform.TransformPoint(_threadLeft[i])));
                Vector3 b = Film.Place(transform.InverseTransformPoint(_flights[1].Piece.transform.TransformPoint(_threadRight[i])));
                float radius = 0.055f * Mathf.Max(0.3f, 1f - (g - 3f) / (snaps - 2f));
                threads[i].Show(a, (a + b) / 2f + Vector3.down * (0.025f * (g - 3)), b, radius * 1.7f, radius * 0.75f, radius * 1.7f);
            }
        }

        void ShowCrumbs(int g)
        {
            float t = (g + 1) / Film.FramesPerSecond;
            for (int i = 0; i < crumbs.Length; i++)
            {
                float y = _exit.y + CrumbJump[i] * t * 1.6f - 5.5f * t * t;
                crumbs[i].gameObject.SetActive(IsCheese && y > Counter && g < 12);
                crumbs[i].localPosition = Film.Place(new(_exit.x + CrumbSpeed[i] * t * 3.4f + 0.05f * i, y, _exit.z + 0.1f * i));
            }
        }

        // The hands bring the scales over the front edge of the counter, let go and leave downwards.
        void ShowScaleHands(int f, float up, float near)
        {
            float gone = Film.Soft(f, 19, 24), reach = Mathf.Abs(DialPlace(People - 1).x) + 0.75f * DialSize;
            for (int i = 0; i < scaleHands.Length; i++)
            {
                if (f is < 6 or >= 25)
                {
                    scaleHands[i].Hide();
                    continue;
                }
                int e = i == 0 ? -1 : 1;
                var p = new Vector3(e * Mathf.Lerp(reach, reach + 1.58f, gone * 1.6f), Mathf.Lerp(0.5f + up, -2.4f, gone * gone), Mathf.Lerp(1f + near, 3.6f, gone));
                Quaternion q = Film.About(Vector3.forward, e * 0.25f) * Film.About(Vector3.up, e * -0.3f);
                scaleHands[i].Show(p, q, GloveSize, gone > 0.25f ? 1 : 0, new(e * (reach + 1.2f), -3.4f, 6.8f));
            }
        }

        // ---------- order 7: every piece grows into a figure of its own size ----------

        void GrowAll()
        {
            foreach (Flight _ in _flights) _grown.Add(Instantiate(figure, transform));
        }

        void ShowGrown(int swing, int reaction, bool moves)
        {
            for (int i = 0; i < _grown.Count; i++)
            {
                Flight flight = _flights[i];
                int n = swing - 11 - i;
                if (n < 0) continue;
                if (n == 0) sounds.Pop();
                flight.Piece.gameObject.SetActive(false);
                _grown[i].gameObject.SetActive(true);
                // A ball, a pancake, too tall, himself.
                Vector3 squash = n == 0 ? new(0.9f, 0.45f, 0.9f) : n == 1 ? new(1.2f, 0.55f, 1.2f) : n == 2 ? new(0.88f, 1.14f, 0.88f) : Vector3.one;
                (RoundFigure.Pose pose, RoundFigure.Face face) = (RoundFigure.Pose.Hang, RoundFigure.Face.Bored);
                float lean = 0f, hop = 0f;
                if (reaction >= Silence)
                {
                    (pose, face) = MoodOf(flight.Person);
                    if (moves)
                    {
                        if (reaction == Silence) squash = new(1.06f, 0.9f, 1.06f);
                        bool beat = (reaction / 3 + i) % 2 == 0;
                        lean = face == RoundFigure.Face.Pout ? -4f : beat ? 3f : -3f;
                        if (_error < evenBelow && beat) hop = 0.07f;
                    }
                }
                // The volumes are to each other as the shares are.
                float size = FigureSize * Mathf.Pow((float)(_shares[flight.Person] / _fair[flight.Person]), 1f / 3f);
                Vector3 plate = Film.Place(transform.InverseTransformPoint(dials[flight.Person].Plate.position));
                Transform t = _grown[i].transform;
                t.SetLocalPositionAndRotation(Film.Place(plate + Vector3.up * (0.03f + hop)), Quaternion.Euler(0f, 0f, lean));
                t.localScale = squash * size;
                _grown[i].Show(pose, face, -2f * lean);
            }
        }

        // Equal ones all behave in their own way; otherwise it goes by the share.
        (RoundFigure.Pose, RoundFigure.Face) MoodOf(int person)
        {
            if (_error < evenBelow)
                return (person % 4) switch
                {
                    0 => (RoundFigure.Pose.Wave, RoundFigure.Face.Talk),
                    1 => (RoundFigure.Pose.Hips, RoundFigure.Face.Smug),
                    2 => (RoundFigure.Pose.Protest, RoundFigure.Face.Angry),
                    _ => (RoundFigure.Pose.Think, RoundFigure.Face.Bored)
                };
            int larger = 0;
            for (int i = 0; i < People; i++)
                if (_shares[i] > _shares[person] || (_shares[i] == _shares[person] && i < person)) larger++;
            return larger == 0 ? (RoundFigure.Pose.Hips, RoundFigure.Face.Smug)
                : larger == People - 1 ? (RoundFigure.Pose.Hang, RoundFigure.Face.Pout)
                : larger == 1 ? (RoundFigure.Pose.Protest, RoundFigure.Face.Angry) : (RoundFigure.Pose.Think, RoundFigure.Face.Envy);
        }

        // ---------- the reaction and the words ----------

        TwinPose React(Customer c, int person, int frame)
        {
            if (frame < Silence) return TwinPoses.Still(c.Side);
            Verdict verdict = _error < evenBelow ? Verdict.Even : _error < slightBelow ? Verdict.Slight : Verdict.Big;
            if (verdict == Verdict.Even) return TwinPoses.React(c.Side, Mathf.Min(frame, 41), verdict, true);
            double difference = _shares[person] - _fair[person];
            float rival = _group.Customers[Rival(person)].Place(1f).x, me = c.Place(1f).x;
            // Whoever got about the right piece looks on.
            if (Math.Abs(difference) < _error * 0.3)
            {
                TwinPose watches = TwinPoses.Still(c.Side);
                watches.Look = c.GazeTo(new Vector2(rival, 2.4f), 1f);
                watches.HeadYaw = watches.Look.x * 0.3f;
                return watches;
            }
            // The twins' poses: whoever has less stands to the left of whoever has more, or everything is mirrored.
            bool poor = difference < 0, rivalOnTheRight = rival > me;
            TwinPose p = TwinPoses.React(rivalOnTheRight ? -1 : 1, Mathf.Min(frame, verdict == Verdict.Big && !poor ? 77 : 41), verdict, poor == rivalOnTheRight);
            // Behind a scale nobody sinks: his own piece would hide him.
            if (p.Dy < 0f) p.Dy *= 0.25f;
            // The poses come from the two pans, where the piece was at the twin's side; here it is right in front.
            if (verdict == Verdict.Slight && !poor && frame >= 13)
            {
                float slap = frame is >= 23 and < 27 ? 0.08f : 0f;
                p.Dx *= 0.3f;
                p.Left = new(new(-0.42f, -1.15f + slap, 1.35f), new(-0.95f, -1.3f, 0.6f));
                p.Right = new(new(0.42f, -1.15f + slap, 1.35f), new(0.95f, -1.3f, 0.6f));
            }
            return p;
        }

        // Those whose shares are the furthest from fair speak up, one after another.
        void Speak()
        {
            var people = new List<int>();
            for (int i = 0; i < People; i++) people.Add(i);
            people.Sort((a, b) => Math.Abs(_shares[b] - _fair[b]).CompareTo(Math.Abs(_shares[a] - _fair[a])));
            for (int i = 0; i < Mathf.Min(People, MostVoices); i++)
            {
                int person = people[i];
                DaySounds.Mood mood = _error < evenBelow ? DaySounds.Mood.Glad : _error < slightBelow ? DaySounds.Mood.Talk
                    : _shares[person] < _fair[person] ? DaySounds.Mood.Sad : DaySounds.Mood.Glad;
                sounds.Say(mood, VoiceOf(person), 0.6f, 0.15f + 0.4f * i);
            }
        }

        // Neighbours of one size still sound different. The round one is cut himself: his copies speak higher than anybody.
        float VoiceOf(int person) => (_group != null ? _group.Customers[person].Voice : 1.35f) * (1f + 0.08f * (person % 3 - 1));

        // What does not wait for a step of the film: the strokes of the saw and the whistle of the swing.
        void SoundTheMotion()
        {
            int strokes = board.State == SwipeBoard.Blade.Cutting && board.Cut != null ? board.Cut.Strokes : 0;
            if (strokes > _strokes) sounds.Saw();
            _strokes = strokes;
            float swing = _part == Part.Weighing ? _frame + _clock - KnifeOut - ScaleDown : 0f;
            sounds.Swing(Wobble(swing) / 0.15f, Mathf.Min(swing - 7f, (Stopped - swing) / (Stopped - 7f)));
        }

        // For the poor the one who got the most too much, for the lucky the one who got the least.
        int Rival(int person)
        {
            int rival = person == 0 ? People - 1 : 0;
            double sign = _shares[person] < _fair[person] ? 1 : -1;
            for (int i = 0; i < People; i++)
                if (i != person && sign * (_shares[i] - _fair[i]) > sign * (_shares[rival] - _fair[rival])) rival = i;
            return rival;
        }

        void ShowResult()
        {
            var places = new List<Vector3>();
            for (int i = 0; i < People; i++) places.Add(OnStage(DialPlace(i)));
            int step = ErrorStep.Of(_error);
            text.ShowResult(_shares, places, _error, step, LineFor(step));
        }

        // A line is not repeated while its step still has an unused one.
        int LineFor(int step)
        {
            if (!_said.TryGetValue(step, out List<int> said)) _said.Add(step, said = new List<int>());
            if (said.Count == Texts.VerdictCount(step)) said.Clear();
            int line = UnityEngine.Random.Range(0, Texts.VerdictCount(step));
            while (said.Contains(line)) line = (line + 1) % Texts.VerdictCount(step);
            said.Add(line);
            return line;
        }

        // ---------- the customers leave: until there is a transition, they sink behind the counter ----------

        void ShowLeaving()
        {
            float up = Film.Key(_frame, (0, 0f), (2, -0.15f), (8, -4f)), near = Film.Key(_frame, (0, 0f), (2, 1.6f), (4, 2.3f));
            for (int i = 0; i < People; i++)
                dials[i].Show(DialPlace(i) + new Vector3(0f, up, near), DialSize, (float)Dial.Angle(_shares[i], _fair[i]), 0.04f);
            PutBoardAway(1f - Film.Soft(_frame, 6, LeaveTime - 1));
            foreach (Flight flight in _flights) flight.Piece.transform.localPosition = Film.Place(Rest(flight, true));
            foreach (CheesePiece piece in _loose) piece.transform.localPosition += Film.Place(new Vector3(0f, -0.1f * _frame, 0.5f));
            ShowGrown(100, Silence, false);
            if (_frame == 5) shelves.Show(_index + 1);
            Everybody((c, _) => TwinPoses.Stroll(c.Side, 1f, 24), 1f, Film.Soft(_frame, 3, LeaveTime - 1));
        }

        // ---------- the epilogue: nobody weighs the Moon ----------

        void ShowMoon()
        {
            // The pieces drift apart and hang in the air.
            float open = _part == Part.Final ? 0.42f : 0.42f * Film.Soft(_frame, 0, 16), sway = 0.02f * Mathf.Sin(_waiting * 0.35f);
            // At the end the receipt takes the middle: the Moon goes to the left of it, the mouse to the right.
            float aside = _part == Part.Final ? Film.Soft(_frame, 0, 12) : 0f;
            if (_part == Part.Moon && _frame == 3) text.SquashTask();
            foreach (Flight flight in _flights)
            {
                Vector3 p = flight.Start + flight.Away * open;
                flight.Piece.transform.localPosition = Film.Place(Vector3.Lerp(p, MoonAside + (p - MoonMiddle) * MoonSmaller, aside) + Vector3.up * sway);
                flight.Piece.transform.localScale = Vector3.one * (board.Size * Mathf.Lerp(1f, MoonSmaller, aside));
            }
            if (_part == Part.Moon)
            {
                Everybody((c, _) => _frame < 8 ? TwinPoses.Gape(c.Side) : Waiting(c), 0f);
                return;
            }
            Customer mouse = _group.Customers[0];
            TwinPose pose = Waiting(mouse);
            (pose.Look, pose.HeadYaw, pose.Mood) = (new(-0.9f, 0.15f), -0.3f, 1);
            if (_cheers && _frame > 12)
            {
                float high = _frame % 4 < 2 ? 0.12f : 0f;
                pose.Grin = 0.95f;
                pose.Dy = high;
                pose.Left = new(new(-1.05f, -0.55f + high, 0.6f), new(-1f, -1.2f, 0.35f));
                pose.Right = new(new(1.05f, -0.55f + high, 0.6f), new(1f, -1.2f, 0.35f));
            }
            mouse.Stand(pose, Vector3.Lerp(mouse.Place(0f), MouseAside, aside), 0.6f);
        }

        void EndGame()
        {
            (_part, _frame) = (Part.Final, 0);
            var errors = new List<(string, double)>();
            for (int i = 0; i < Order.All.Length; i++)
                if (Order.All[i].IsWeighed) errors.Add((Order.All[i].Id, _errors[i]));
            int total = 0;
            foreach ((string _, double error) in errors) total += error < 0 ? 0 : Points.Of(error);
            // A game with a skipped order is not a game.
            bool whole = errors.TrueForAll(e => e.Item2 >= 0);
            (BestGames best, int place, bool record) = whole ? Records.Add(total) : (Records.Best, -1, false);
            _cheers = place == 0;
            final.Show(errors, total, best, place, record);
            Debug.Log($"[Playtest] game over, set={_seed} errors={string.Join(" ", errors.ConvertAll(e => e.Item2 < 0 ? "-" : Texts.Percent(e.Item2)))}");
        }

        // ---------- helpers ----------

        Vector3 OnStage(Vector3 point) => transform.TransformPoint(Film.Place(point));

        static string[] Fractions(double[] shares)
        {
            int whole = 0;
            foreach (double share in shares) whole += (int)share;
            return Array.ConvertAll(shares, share =>
            {
                int part = (int)share, common = part;
                while (whole % common != 0 || part % common != 0) common--;
                return $"{part / common}/{whole / common}";
            });
        }
    }
}
