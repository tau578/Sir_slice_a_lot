using System;
using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Core
{
    /// <summary>
    /// След ножа в координатах вида. Разрез готов, когда нож вошёл в силуэт снаружи и вышел
    /// с другой стороны. Пока нож снаружи, за ним остаётся только короткий хвост.
    /// </summary>
    public sealed class KnifeStroke
    {
        /// <summary>Расстояние между точками следа.</summary>
        public const float Step = 0.003f;

        // Сглаживание прячет дрожь руки и углы между кадрами быстрого взмаха.
        const int SmoothingPasses = 40;
        // Для разреза хватает каждой третьей точки: сетка сыра всё равно крупнее.
        const int CutStride = 3;

        readonly Func<Vector2, bool> _inside;
        readonly int _tailCount;
        readonly List<Vector2> _points = new();
        bool _wasInside;
        // Первая точка внутри силуэта; меньше нуля, пока нож не вошёл снаружи.
        int _entry = -1;

        public KnifeStroke(Vector2 start, float tailLength, Func<Vector2, bool> inside)
        {
            _inside = inside;
            _tailCount = Mathf.Max(2, Mathf.CeilToInt(tailLength / Step));
            _points.Add(start);
            _wasInside = inside(start);
        }

        /// <summary>Длина хвоста, который уже исчез: по ней штрихи стоят на месте.</summary>
        public float TrimmedLength { get; private set; }

        /// <summary>Сглаженный след: и на экране, и для разреза он один и тот же.</summary>
        public List<Vector2> Trail()
        {
            var points = new List<Vector2>(_points);
            for (int pass = 0; pass < SmoothingPasses; pass++)
            {
                Vector2 previous = points[0];
                for (int i = 1; i + 1 < points.Count; i++)
                {
                    Vector2 current = points[i];
                    points[i] = (previous + 2f * current + points[i + 1]) * 0.25f;
                    previous = current;
                }
            }
            return points;
        }

        /// <summary>
        /// Ведёт нож к точке равными шагами. Как только пройден весь силуэт, останавливается и
        /// отдаёт линию разреза; оба её конца снаружи. Чтобы вести дальше, вызвать ещё раз.
        /// </summary>
        public bool MoveTo(Vector2 target, out List<Vector2> cut)
        {
            cut = null;
            while (true)
            {
                Vector2 last = _points[^1], way = target - last;
                float distance = way.magnitude;
                if (distance < Step) return false;

                Vector2 point = last + way * (Step / distance);
                bool inside = _inside(point);
                _points.Add(point);
                if (inside && !_wasInside) _entry = _points.Count - 1;
                bool crossed = !inside && _wasInside && _entry >= 0;
                _wasInside = inside;
                if (crossed)
                {
                    cut = CutLine();
                    _entry = -1;
                }
                Trim();
                if (crossed) return true;
            }
        }

        List<Vector2> CutLine()
        {
            List<Vector2> trail = Trail();
            // Крайние точки берём без сглаживания: они точно снаружи.
            var line = new List<Vector2> { _points[_entry - 1] };
            for (int i = _entry; i + 1 < trail.Count; i += CutStride) line.Add(trail[i]);
            line.Add(_points[^1]);
            RemoveLoops(line);
            return line;
        }

        void Trim()
        {
            int extra = _points.Count - _tailCount;
            if (_entry >= 0 || extra <= 0) return;
            _points.RemoveRange(0, extra);
            TrimmedLength += extra * Step;
        }

        /// <summary>Линия, которая пересекает сама себя, вырезала бы пробку. Петли выбрасываем.</summary>
        public static void RemoveLoops(List<Vector2> line)
        {
            for (int i = 0; i + 3 < line.Count; i++)
                for (int j = line.Count - 2; j >= i + 2; j--)
                {
                    Vector2 a = line[i], b = line[i + 1], c = line[j], d = line[j + 1];
                    double sc = Plane2D.Side(a, b, c), sd = Plane2D.Side(a, b, d);
                    if (sc > 0 == sd > 0 || Plane2D.Side(c, d, a) > 0 == Plane2D.Side(c, d, b) > 0) continue;
                    Vector2 crossing = Vector2.Lerp(c, d, (float)(sc / (sc - sd)));
                    line.RemoveRange(i + 1, j - i);
                    line.Insert(i + 1, crossing);
                    break;
                }
        }
    }
}
