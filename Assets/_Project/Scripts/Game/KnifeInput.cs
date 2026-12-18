using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SliceALot.Game
{
    /// <summary>
    /// Mouse: the left button moves the knife, the right one rotates the cheese. While one is held, the other does nothing.
    /// Coordinates are screen pixels.
    /// </summary>
    public sealed class KnifeInput : MonoBehaviour
    {
        enum Drag { None, Rotate, Knife }

        Drag _drag;
        Vector2 _last;
        bool _waitsForRelease;

        public event Action<Vector2> Rotated;
        public event Action<Vector2> StrokeStarted;
        public event Action<Vector2> StrokeMoved;
        /// <summary>The button was released or the knife was taken away.</summary>
        public event Action StrokeEnded;

        /// <summary>The next cut needs a new press: a hand still swinging after a cut must not cut again.</summary>
        public void WaitForRelease() => _waitsForRelease = true;

        void OnDisable() => End();

        void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            Vector2 position = mouse.position.ReadValue();
            if (_waitsForRelease && mouse.leftButton.isPressed) return;
            _waitsForRelease = false;

            if (_drag == Drag.None)
            {
                // Do not wait for a new press: the button may have been held down while the camera was still moving.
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
