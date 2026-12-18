using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SliceALot.Game
{
    /// <summary>
    /// Мышь: левая кнопка ведёт нож, правая вращает сыр. Пока зажата одна, другая не действует.
    /// Координаты экранные, в пикселях.
    /// </summary>
    public sealed class KnifeInput : MonoBehaviour
    {
        enum Drag { None, Rotate, Knife }

        Drag _drag;
        Vector2 _last;

        public event Action<Vector2> Rotated;
        public event Action<Vector2> StrokeStarted;
        public event Action<Vector2> StrokeMoved;
        /// <summary>Кнопку отпустили или нож убрали.</summary>
        public event Action StrokeEnded;

        void OnDisable() => End();

        void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            Vector2 position = mouse.position.ReadValue();

            if (_drag == Drag.None)
            {
                // Не ждём нового нажатия: кнопку могли зажать, пока камера ещё ехала.
                if (mouse.leftButton.isPressed) _drag = Drag.Knife;
                else if (mouse.rightButton.isPressed) _drag = Drag.Rotate;
                else return;
                _last = position;
                if (_drag == Drag.Knife) StrokeStarted?.Invoke(position);
                return;
            }

            if (position != _last)
            {
                Vector2 delta = position - _last;
                _last = position;
                if (_drag == Drag.Rotate) Rotated?.Invoke(delta);
                else StrokeMoved?.Invoke(position);
            }

            bool held = _drag == Drag.Rotate ? mouse.rightButton.isPressed : mouse.leftButton.isPressed;
            if (!held) End();
        }

        void End()
        {
            bool knife = _drag == Drag.Knife;
            _drag = Drag.None;
            if (knife) StrokeEnded?.Invoke();
        }
    }
}
