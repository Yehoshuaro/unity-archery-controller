using UnityEngine;

namespace Archery
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerLocomotion : MonoBehaviour
    {
        [System.Serializable]
        public class AnimatorParameters
        {
            public string forward = "forward";
            public string strafe = "strafe";
            public string sprint = "sprint";
            public string aim = "aim";
            public string pull = "pull";
            public string fire = "fire";
        }

        [SerializeField] private Animator _animator;
        [SerializeField] private AnimatorParameters _parameters = new AnimatorParameters();
        [SerializeField] private float _smoothing = 10f;

        private int _forwardId;
        private int _strafeId;
        private int _sprintId;
        private int _aimId;
        private int _pullId;
        private int _fireId;

        private float _forward;
        private float _strafe;

        private void Awake()
        {
            if (_animator == null)
                _animator = GetComponentInChildren<Animator>();

            _forwardId = Animator.StringToHash(_parameters.forward);
            _strafeId = Animator.StringToHash(_parameters.strafe);
            _sprintId = Animator.StringToHash(_parameters.sprint);
            _aimId = Animator.StringToHash(_parameters.aim);
            _pullId = Animator.StringToHash(_parameters.pull);
            _fireId = Animator.StringToHash(_parameters.fire);
        }

        public void SetMovement(Vector2 move)
        {
            _strafe = Mathf.Lerp(_strafe, move.x, _smoothing * Time.deltaTime);
            _forward = Mathf.Lerp(_forward, move.y, _smoothing * Time.deltaTime);

            _animator.SetFloat(_strafeId, _strafe);
            _animator.SetFloat(_forwardId, _forward);
        }

        public void SetSprint(bool sprinting) => _animator.SetBool(_sprintId, sprinting);

        public void SetAiming(bool aiming) => _animator.SetBool(_aimId, aiming);

        public void SetDrawing(bool drawing) => _animator.SetBool(_pullId, drawing);

        public void TriggerRelease() => _animator.SetTrigger(_fireId);
    }
}
