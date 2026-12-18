using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.TwinsMotion
{
    /// <summary>
    /// The Sir saws along the line the player has marked. This is only the picture of the knife: the cheese is already cut
    /// along the same line, so nothing here can change the shares. The blade always lies along the line.
    /// Mock-up units and seconds. The numbers come from the mock-up Sergei chose, see docs/art/animation.md.
    /// </summary>
    public sealed class SawCut
    {
        // Seconds before the blade goes in: it flies in, then presses. In the cheese: Base + PerUnit * length, longer with turns.
        const float Approach = 0.19f, Press = 0.08f, Base = 0.35f, PerUnit = 0.26f, Longest = 1.5f;
        // How much a turn slows the hand down, and its speed at the two ends compared with the middle.
        const float Brake = 0.4f, EnterSpeed = 0.6f, LeaveSpeed = 1.5f;
        const float StrokesPerSecond = 4.5f, StrokeLength = 0.52f, StrokeRock = 5f * Mathf.Deg2Rad;
        const float WindUp = 0.25f, FollowThrough = 0.7f, CheeseGives = 0.05f, Bank = 0.04f;
        const float HandStays = 0.13f, HandLeaves = 0.3f;
        // At ease the blade points up and to the left. A line has two directions: the one closer to this is taken.
        const float AtEase = 125f * Mathf.Deg2Rad;
        const int Parts = 160;

        static readonly Vector3 Away = new(5.4f, 0.2f, 4.6f), Gone = new(5.6f, -2.6f, 5f);
        static readonly Quaternion AwayGrip = Film.Basis(new(0.9f, -0.2f, 0.42f), new(0.2f, 0.95f, 0.1f));

        readonly Vector3 _eye;
        readonly IReadOnlyList<Vector3> _line;
        readonly float[] _length, _time = new float[Parts + 1], _motion = new float[Parts + 1], _angle = new float[Parts + 1];
        readonly bool _push;
        float[] _dive = new float[Parts + 1];
        float _in, _now, _lag, _lagSpeed, _bank, _bankSpeed, _before;

        /// <param name="line">On the surface of the cheese; both ends are outside its silhouette.</param>
        public SawCut(IReadOnlyList<Vector3> line, Vector3 eye)
        {
            _line = line;
            _eye = eye;
            _length = new float[line.Count];
            for (int i = 1; i < line.Count; i++) _length[i] = _length[i - 1] + (line[i] - line[i - 1]).magnitude;

            // The blade is straight, so it follows the chord of the line, and a sharp corner becomes a quick turn.
            for (int i = 0; i <= Parts; i++)
            {
                Vector3 chord = Point(At(i) + 0.2f) - Point(At(i) - 0.2f);
                _motion[i] = Mathf.Atan2(chord.y, chord.x);
                if (i > 0) _motion[i] = _motion[i - 1] + Wrap(_motion[i] - _motion[i - 1]);
            }
            _push = ChooseGrip();
            PlanDive();
            PlanTime();
            _before = _angle[0];
        }

        public float Length => _length[^1];
        /// <summary>When the knife is out of the cheese.</summary>
        public float Out { get; private set; }
        /// <summary>How much of the line is cut.</summary>
        public float Way { get; private set; }
        /// <summary>How many times the saw has been pushed so far.</summary>
        public int Strokes => _now < Approach + Press ? 0 : 1 + (int)(Mathf.Max(0f, Mathf.Min(_now, Out - 0.1f) - Approach - Press) * StrokesPerSecond);
        /// <summary>The hand has left the frame.</summary>
        public bool IsOver => _now >= Out + HandStays + HandLeaves;

        public Vector3 Position { get; private set; } = Away;
        public Quaternion Rotation { get; private set; } = AwayGrip;
        /// <summary>How far the blade is turned round its own axis, so that the player sees its side. The glove does not follow this.</summary>
        public float Turn { get; private set; }
        /// <summary>The cheese gives way under the knife.</summary>
        public Vector3 CheeseShift { get; private set; }

        /// <summary>Makes the knife come out exactly on a step of the film, at most 1/24 s earlier or later.</summary>
        /// <param name="clock">The fraction of the present step.</param>
        /// <returns>In how many steps.</returns>
        public int FitSteps(float clock)
        {
            int steps = Mathf.RoundToInt(Out * Film.FramesPerSecond + clock);
            float exit = (steps - clock) / Film.FramesPerSecond, stretch = (exit - Approach - Press) / _in;
            for (int i = 0; i <= Parts; i++) _time[i] *= stretch;
            _in *= stretch;
            Out = exit;
            return steps;
        }

        /// <summary>A point of the line. Before and after it, a point on its straight continuation.</summary>
        public Vector3 Point(float way) => Point(_line, way);

        /// <summary>The same place on another line with the same number of points.</summary>
        public Vector3 Point(IReadOnlyList<Vector3> line, float way)
        {
            int last = line.Count - 1;
            if (way <= 0f) return line[0] + (line[Mathf.Min(6, last)] - line[0]).normalized * way;
            if (way >= Length) return line[last] + (line[last] - line[Mathf.Max(0, last - 6)]).normalized * (way - Length);
            int a = IndexAt(way);
            return Vector3.Lerp(line[a], line[a + 1], Mathf.InverseLerp(_length[a], _length[a + 1], way));
        }

        /// <summary>The last point of the line before this place.</summary>
        public int IndexAt(float way)
        {
            int a = 0, b = _length.Length - 1;
            while (b - a > 1)
            {
                int middle = (a + b) / 2;
                if (_length[middle] <= way) a = middle;
                else b = middle;
            }
            return a;
        }

        /// <param name="dt">Short, up to 1/200 s: there are springs inside.</param>
        public void Advance(float dt)
        {
            _now += dt;
            float entry = Approach + Press, after = _now - Out;
            Way = WayAt(_now - entry);
            float done = Way / Length, at = Mathf.Min(Parts, done * Parts);
            float angle = Planned(_angle, at), motion = Planned(_motion, at);
            float rate = (angle - _before) / dt;
            _before = angle;
            // It leans into a turn and comes a little late, never more than 8 degrees off the line.
            const float late = 8f * Mathf.Deg2Rad, lean = 26f * Mathf.Deg2Rad;
            Film.Spring(ref _lag, ref _lagSpeed, Mathf.Clamp(-rate * Bank * 0.35f, -late, late), 7f, 0.6f, dt);
            Film.Spring(ref _bank, ref _bankSpeed, Mathf.Clamp(rate * Bank, -lean, lean), 5f, 0.5f, dt);

            Vector3 point = Point(Way), go = new(Mathf.Cos(motion), Mathf.Sin(motion));
            float pitch = Mathf.Max((_push ? 38f : 50f) * Mathf.Deg2Rad, Planned(_dive, at));
            // Which place of the blade is at the line. Pulled, it goes from the handle to the tip; pushed, the other way.
            float place = 2f + (done - 0.5f) * (_push ? -0.385f : 0.385f);
            if (_now >= entry)
            {
                float wave = (_now - entry) * 2f * Mathf.PI * StrokesPerSecond, fade = after < 0f ? 1f : Mathf.Exp(-after / 0.05f);
                place += Mathf.Sin(wave) * StrokeLength * fade;
                pitch += Mathf.Cos(wave) * StrokeRock * fade;
            }
            float give = after < 0f
                ? Mathf.SmoothStep(0f, 1f, (_now - Approach) / Press) * (1f - 0.35f * Mathf.SmoothStep(0f, 1f, done * 2f))
                : Mathf.Exp(-after / 0.06f) * Mathf.Cos(after * 34f) * 0.65f;
            CheeseShift = go * (CheeseGives * give);
            point += CheeseShift;
            if (after > 0f)
            {
                // The knife jerks out. Pushed, it takes the hand over the cheese; on the way down it passes in front of the counter.
                float follow = FollowThrough * (1f - Mathf.Exp(-after / 0.085f));
                point += go * follow;
                point.z += follow * (_push ? 1.2f : 0.35f) + Mathf.Max(0f, -go.y) * Mathf.SmoothStep(0f, 1f, after / 0.14f) * 1.3f;
                pitch -= Mathf.SmoothStep(0f, 1f, after / 0.16f) * (_push ? 10f : 24f) * Mathf.Deg2Rad;
            }

            (Vector3 position, Quaternion rotation, float turn) = Blade(point, angle + _lag, pitch, _bank, place);
            if (_now < entry) (position, rotation, turn) = FlyIn(position, rotation, turn, angle, go, pitch, place);
            float gone = Mathf.Clamp01((after - HandStays) / HandLeaves);
            gone = gone * gone * (2f - gone);
            Position = Vector3.Lerp(position, Gone, gone);
            Rotation = Quaternion.Slerp(rotation, AwayGrip, gone * 0.6f);
            Turn = turn * (1f - gone * 0.6f);
        }

        // From the right, a little back before the blow, then into the cheese.
        (Vector3, Quaternion, float) FlyIn(Vector3 position, Quaternion rotation, float turn, float angle, Vector3 go, float pitch, float place)
        {
            float flown = _now / (Approach * 0.8f), near = 1f - Mathf.Pow(1f - Mathf.Clamp01(flown), 2.2f), turned = Mathf.SmoothStep(0f, 1f, flown);
            (Vector3 ready, Quaternion raised, _) = Blade(Point(0f) - go * WindUp + new Vector3(0f, 0f, 0.55f), angle, pitch - 20f * Mathf.Deg2Rad, 0f, place);
            Vector3 p = Vector3.Lerp(Away, ready, near) + new Vector3(0f, 0f, Mathf.Sin(near * Mathf.PI) * 0.5f);
            float blow = Mathf.Pow(Mathf.InverseLerp(Approach * 0.72f, Approach + Press, _now), 1.6f);
            return (Vector3.Lerp(p, position, blow), Quaternion.Slerp(Quaternion.Slerp(AwayGrip, raised, turned), rotation, blow), turn * Mathf.Max(blow, turned));
        }

        // The blade stands on the ray from the eye and on the line, so it never moves flat side first.
        (Vector3 position, Quaternion rotation, float turn) Blade(Vector3 point, float angle, float pitch, float bank, float place)
        {
            Vector3 ray = (point - _eye).normalized, along = new(Mathf.Cos(angle), Mathf.Sin(angle));
            along = (along - ray * Vector3.Dot(along, ray)).normalized;
            Quaternion rotation = Film.Basis(Vector3.Cross(ray, along), along * Mathf.Cos(pitch) + ray * Mathf.Sin(pitch));
            // The player sees the side that faces the light, from the upper left.
            float lit = Mathf.Clamp((0.4f * Mathf.Sin(angle) + 0.8f * Mathf.Cos(angle) + 0.6f) * 3f, -1f, 1f);
            float turn = bank + 24f * Mathf.Deg2Rad * lit;
            rotation *= Film.About(Vector3.up, turn);
            return (point - rotation * new Vector3(-0.36f, place, -0.27f) * KnifeHand.Size, rotation, turn);
        }

        // ---------- the plan: the whole line is known before the cut ----------

        float At(int part) => part * Length / Parts;

        static float Planned(float[] plan, float at)
        {
            int i = Mathf.Min(Parts - 1, (int)at);
            return Mathf.Lerp(plan[i], plan[i + 1], at - i);
        }

        static float Wrap(float angle) => Mathf.Atan2(Mathf.Sin(angle), Mathf.Cos(angle));

        // One grip for the whole line, the one that bends the hand least. Returns true if the tip goes first.
        bool ChooseGrip()
        {
            float best = float.PositiveInfinity;
            var chosen = 0;
            for (int half = -4; half <= 4; half++)
            {
                var worst = 0f;
                foreach (float motion in _motion) worst = Mathf.Max(worst, Mathf.Abs(motion + half * Mathf.PI - AtEase));
                if (worst < best) (best, chosen) = (worst, half);
            }
            for (int i = 0; i <= Parts; i++) _angle[i] = _motion[i] + chosen * Mathf.PI;
            return chosen % 2 == 0;
        }

        // Where the surface falls away the blade dives more steeply, or its tip would look out of the rind.
        void PlanDive()
        {
            for (int i = 0; i <= Parts; i++)
            {
                Vector3 here = Point(At(i));
                var slope = 0f;
                for (float ahead = 0.25f; ahead <= 1.65f; ahead += 0.1f)
                {
                    Vector3 there = Point(Mathf.Clamp(At(i) + (_push ? ahead : -ahead), 0f, Length));
                    float run = new Vector2(there.x - here.x, there.y - here.y).magnitude;
                    if (run > 0.2f) slope = Mathf.Max(slope, Mathf.Atan2(here.z - there.z, run));
                }
                _dive[i] = Mathf.Min(slope + 20f * Mathf.Deg2Rad, 68f * Mathf.Deg2Rad);
            }
            _dive = Film.Smooth(_dive, 40);
        }

        void PlanTime()
        {
            var slow = new float[Parts + 1];
            for (int i = 0; i <= Parts; i++)
            {
                float done = i / (float)Parts;
                float bend = Mathf.Abs(_motion[Mathf.Min(Parts, i + 3)] - _motion[Mathf.Max(0, i - 3)]) / At(6);
                float speed = Mathf.Lerp(EnterSpeed, 1f, Mathf.SmoothStep(0f, 1f, done / 0.3f)) * Mathf.Lerp(1f, LeaveSpeed, Mathf.SmoothStep(0f, 1f, (done - 0.78f) / 0.22f));
                slow[i] = (1f + Brake * Mathf.Pow(bend, 0.9f)) / speed;
                if (i > 0) _time[i] = _time[i - 1] + (slow[i] + slow[i - 1]) / 2f;
            }
            float all = _time[Parts];
            _in = Mathf.Min((Base + PerUnit * Length) * Mathf.Pow(all / Parts, 0.8f), Longest);
            for (int i = 0; i <= Parts; i++) _time[i] *= _in / all;
            Out = Approach + Press + _in;
        }

        float WayAt(float time)
        {
            if (time <= 0f) return 0f;
            if (time >= _in) return Length;
            var i = 1;
            while (_time[i] < time) i++;
            return (i - 1 + Mathf.InverseLerp(_time[i - 1], _time[i], time)) * Length / Parts;
        }
    }
}
