using UnityEngine;
using UnityEngine.EventSystems;

namespace FeatherQRSample
{
    /// <summary>
    /// Turns a world object when the picture of it in a card is dragged: left and right about the vertical axis, up and down about the horizontal one.
    /// A double click puts it back. The turn stays within limits, so the camera always sees the symbol's front.
    /// </summary>
    public sealed class DragTurn : MonoBehaviour, IDragHandler, IPointerClickHandler
    {
        private const float DegreesPerPixel = 0.4f;
        // How far the front may turn from facing the camera. Past 90 degrees the camera sees the back.
        private const float MaxYaw = 60;
        private const float MaxPitch = 45;

        private Transform _target;
        private Sway _sway;
        private Quaternion _start;
        private Vector2 _startAngles;
        private float _yaw;
        private float _pitch;

        /// <summary>Takes the target's current rotation as the one a double click returns to.</summary>
        public void Attach(Transform target)
        {
            _target = target;
            _sway = target.GetComponent<Sway>();
            _start = _sway != null ? _sway.Rest : target.localRotation;
            var euler = _start.eulerAngles;
            _startAngles = new Vector2(Mathf.DeltaAngle(0, euler.y), Mathf.DeltaAngle(0, euler.x));
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_target == null)
                return;
            // The camera looks along +Z, so a drag to the right turns the front to the right.
            // The limits count from facing the camera, not from the starting angle.
            _yaw = Mathf.Clamp(_yaw - eventData.delta.x * DegreesPerPixel, -MaxYaw - _startAngles.x, MaxYaw - _startAngles.x);
            _pitch = Mathf.Clamp(_pitch + eventData.delta.y * DegreesPerPixel, -MaxPitch - _startAngles.y, MaxPitch - _startAngles.y);
            Apply();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_target == null || eventData.clickCount < 2 || eventData.dragging)
                return;
            _yaw = _pitch = 0;
            Apply();
        }

        // About the world's axes, so the drag direction does not depend on how far the object has turned.
        private void Apply()
        {
            var rotation = Quaternion.AngleAxis(_yaw, Vector3.up) * Quaternion.AngleAxis(_pitch, Vector3.right) * _start;
            if (_sway != null)
                _sway.Rest = rotation;
            else
                _target.localRotation = rotation;
        }
    }
}
