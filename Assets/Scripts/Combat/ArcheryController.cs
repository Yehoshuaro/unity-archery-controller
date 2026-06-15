using UnityEngine;

namespace Archery
{
    [RequireComponent(typeof(InputReader))]
    [RequireComponent(typeof(PlayerLocomotion))]
    public class ArcheryController : MonoBehaviour
    {
        private enum AimState
        {
            Idle,
            Aiming,
            Drawn
        }

        [SerializeField] private Bow _bow;
        [SerializeField] private CameraRig _cameraRig;

        [Header("Aiming")]
        [SerializeField] private LayerMask _aimMask = ~0;
        [SerializeField] private float _aimRange = 500f;
        [SerializeField] private float _drawDuration = 1f;
        [SerializeField] private float _fallbackDistance = 300f;

        private InputReader _input;
        private PlayerLocomotion _locomotion;

        private AimState _state = AimState.Idle;
        private float _aimStartTime;
        private Vector3 _targetPoint;

        private void Awake()
        {
            _input = GetComponent<InputReader>();
            _locomotion = GetComponent<PlayerLocomotion>();
        }

        private void Update()
        {
            HandleMovement();
            HandleAiming();
        }

        private void HandleMovement()
        {
            _locomotion.SetMovement(_input.Move);
            _locomotion.SetSprint(_input.Sprint);
        }

        private void HandleAiming()
        {
            _locomotion.SetAiming(_input.AimHeld);

            if (_input.AimHeld)
            {
                if (_state == AimState.Idle)
                    BeginAim();

                UpdateTargetPoint();
                _bow.ShowCrosshair(_targetPoint);

                if (_state == AimState.Aiming && Time.time - _aimStartTime >= _drawDuration)
                    Draw();
            }

            if (_input.AimReleased)
                ReleaseAim();
        }

        private void BeginAim()
        {
            _state = AimState.Aiming;
            _aimStartTime = Time.time;
            _bow.NockArrow();
        }

        private void Draw()
        {
            _state = AimState.Drawn;
            _locomotion.SetDrawing(true);
            _bow.DrawString();
        }

        private void ReleaseAim()
        {
            if (_state == AimState.Drawn)
            {
                _locomotion.TriggerRelease();
                _bow.Fire(_targetPoint);
            }

            _state = AimState.Idle;
            _locomotion.SetDrawing(false);
            _bow.ReleaseString();
            _bow.HideCrosshair();
        }

        private void UpdateTargetPoint()
        {
            Camera camera = _cameraRig != null ? _cameraRig.ActiveCamera : Camera.main;
            if (camera == null)
                return;

            Ray ray = camera.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f));

            _targetPoint = Physics.Raycast(ray, out RaycastHit hit, _aimRange, _aimMask)
                ? hit.point
                : ray.GetPoint(_fallbackDistance);
        }
    }
}
