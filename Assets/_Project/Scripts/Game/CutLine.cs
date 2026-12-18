using System.Collections.Generic;
using UnityEngine;

namespace SliceALot.Game
{
    /// <summary>Штриховой след ножа. Точки приходят в координатах вида: наклон луча на единицу глубины.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class CutLine : MonoBehaviour
    {
        static readonly int DashTiling = Shader.PropertyToID("_BaseMap_ST");
        // LineRenderer молча выбрасывает точки, которые стоят слишком близко: без прореживания следа не видно.
        const int Stride = 3;

        [SerializeField] Camera view;
        [Tooltip("Расстояние от камеры: линия должна быть ближе сыра."), SerializeField] float depth = 1f;
        [Tooltip("Штрих вместе с промежутком; высота экрана равна 0,63"), SerializeField] float dashPeriod = 0.022f;

        LineRenderer _line;
        MaterialPropertyBlock _properties;

        void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.textureMode = LineTextureMode.Stretch;
            _properties = new MaterialPropertyBlock();
            Hide();
        }

        /// <param name="trimmed">Длина исчезнувшего хвоста: без неё штрихи ползли бы вслед за ножом.</param>
        public void Show(IReadOnlyList<Vector2> points, float trimmed)
        {
            float length = 0f, start = 0f;
            Vector2 previous = default;
            int count = (points.Count - 1) / Stride + 1;
            _line.positionCount = count;
            for (int i = 0; i < count; i++)
            {
                // Отсчёт от ножа: конец следа всегда под курсором.
                Vector2 p = points[points.Count - 1 - (count - 1 - i) * Stride];
                if (i > 0) length += (p - previous).magnitude;
                else start = (p - points[0]).magnitude;
                previous = p;
                _line.SetPosition(i, view.transform.TransformPoint(new Vector3(p.x, p.y, 1f) * depth));
            }
            _properties.SetVector(DashTiling, new Vector4(length / dashPeriod, 1f, Mathf.Repeat((trimmed + start) / dashPeriod, 1f), 0f));
            _line.SetPropertyBlock(_properties);
            _line.enabled = count > 1;
        }

        public void Hide() => _line.enabled = false;
    }
}
