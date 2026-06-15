using UnityEngine;

namespace Archery
{
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] private Transform _cameraPivot;
        [SerializeField] private Transform _yawTarget;

        [Header("Sensitivity")]
        [SerializeField] private float _sensitivity = 35f;
        [SerializeField] private bool _invertY;

        [Header("Pitch Limits")]
        [SerializeField] private float _minPitch = -60f;
        [SerializeField] private float _maxPitch = 60f;

        [Header("Cursor")]
        [SerializeField] private bool _lockCursor = true;

        private float _pitch;
        private float _yaw;
        private bool _orbitYaw;

        private void Start()
        {
            if (_lockCursor)
                Cursor.lockState = CursorLockMode.Locked;

            _orbitYaw = _yawTarget == null;

            if (_cameraPivot != null)
            {
                Vector3 angles = _cameraPivot.localEulerAngles;
                _pitch = angles.x;
                _yaw = angles.y;
            }
        }

        private void Update()
        {
            float mouseX = Input.GetAxis("Mouse X") * _sensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * _sensitivity * Time.deltaTime;

            if (_invertY)
                mouseY = -mouseY;

            _pitch = Mathf.Clamp(_pitch - mouseY, _minPitch, _maxPitch);
            _yaw += mouseX;

            if (_orbitYaw)
            {
                if (_cameraPivot != null)
                    _cameraPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
            }
            else
            {
                if (_cameraPivot != null)
                    _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

                _yawTarget.Rotate(Vector3.up * mouseX);
            }
        }
    }
}
