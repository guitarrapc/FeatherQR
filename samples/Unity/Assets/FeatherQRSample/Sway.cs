using UnityEngine;

namespace FeatherQRSample
{
    /// <summary>
    /// Turns the object back and forth about the rotation it starts with, so the screen reader has a symbol in motion to follow.
    /// Turning it off puts the object back at that rotation.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Sway : MonoBehaviour
    {
        [Tooltip("The largest turn about each axis, in degrees.")]
        [SerializeField] private Vector3 amplitude = new Vector3(0, 12, 0);
        [Tooltip("Seconds for one swing there and back.")]
        [SerializeField] private float period = 8f;

        private Quaternion _rest;
        private float _time;

        /// <summary>The rotation the object swings about. <see cref="DragTurn"/> moves it.</summary>
        public Quaternion Rest
        {
            get => _rest;
            set
            {
                _rest = value;
                if (!enabled)
                    transform.localRotation = value;
            }
        }

        private void Awake() => _rest = transform.localRotation;

        private void OnDisable() => transform.localRotation = _rest;

        private void Update()
        {
            _time += Time.deltaTime;
            transform.localRotation = _rest * Quaternion.Euler(amplitude * Mathf.Sin(_time * 2 * Mathf.PI / period));
        }
    }
}
