using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace SliceALot.Game
{
    /// <summary>
    /// Mouse: the left button moves the knife, the right one rotates the cheese. While one is held, the other does nothing.
    /// Coordinates are screen pixels. Every event of the mouse counts, not only where it is in each frame: in a browser at 30 frames
    /// per second a quick swipe is already inside the cheese in the frame after the press, and such a swipe does not cut.
    /// </summary>
    public sealed class KnifeInput : MonoBehaviour
    {
        enum Drag { None, Rotate, Knife }

        Drag _drag;
        Vector2 _last;
        // What the mouse did since the last frame, in order.
        readonly List<(Vector2 position, bool left, bool right)> _moments = new();
        bool _waitsForRelease;

        public event Action<Vector2> Rotated;
        public event Action<Vector2> StrokeStarted;
        public event Action<Vector2> StrokeMoved;
        /// <summary>The button was released or the knife was taken away.</summary>
        public event Action StrokeEnded;

        /// <summary>The next cut needs a new press: a hand still swinging after a cut must not cut again.</summary>
        public void WaitForRelease() => _waitsForRelease = true;

        void OnEnable()
        {
            // Otherwise a press and the movement after it become one event within a frame, and the swipe starts where the movement ended.
            InputSystem.settings.disableRedundantEventsMerging = true;
            InputSystem.onEvent += Remember;
        }

        void OnDisable()
        {
            InputSystem.onEvent -= Remember;
            _moments.Clear();
            End();
        }

        void Remember(InputEventPtr happened, InputDevice device)
        {
            if (device is not Mouse mouse || mouse != Mouse.current || InputState.currentUpdateType == InputUpdateType.Editor) return;
            if (!happened.IsA<StateEvent>() && !happened.IsA<DeltaStateEvent>()) return;
            _moments.Add((In(mouse.position), In(mouse.leftButton) >= 0.5f, In(mouse.rightButton) >= 0.5f));

            T In<T>(InputControl<T> control) where T : struct => control.ReadValueFromEvent(happened, out T value) ? value : control.ReadValue();
        }

        void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            _moments.Add((mouse.position.ReadValue(), mouse.leftButton.isPressed, mouse.rightButton.isPressed));
            // A finished cut turns this component off in the middle of the list, and OnDisable empties it.
            for (int i = 0; i < _moments.Count; i++) Take(_moments[i].position, _moments[i].left, _moments[i].right);
            _moments.Clear();
        }

        void Take(Vector2 position, bool left, bool right)
        {
            if (_waitsForRelease && left) return;
            _waitsForRelease = false;

            if (_drag == Drag.None)
            {
                // Do not wait for a new press: the button may have been held down while the camera was still moving.
                if (left) _drag = Drag.Knife;
                else if (right) _drag = Drag.Rotate;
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

            if (!(_drag == Drag.Rotate ? right : left)) End();
        }

        void End()
        {
            bool knife = _drag == Drag.Knife;
            _drag = Drag.None;
            if (knife) StrokeEnded?.Invoke();
        }
    }
}
