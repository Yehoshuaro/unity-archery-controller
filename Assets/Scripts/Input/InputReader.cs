using UnityEngine;

namespace Archery
{
    public class InputReader : MonoBehaviour
    {
        [System.Serializable]
        public class AxisBindings
        {
            public string forward = "Vertical";
            public string strafe = "Horizontal";
            public string sprint = "Sprint";
            public string aim = "Fire2";
        }

        [SerializeField] private AxisBindings _bindings = new AxisBindings();

        public Vector2 Move { get; private set; }
        public bool Sprint { get; private set; }
        public bool AimHeld { get; private set; }
        public bool AimReleased { get; private set; }

        private void Update()
        {
            Move = new Vector2(
                Input.GetAxis(_bindings.strafe),
                Input.GetAxis(_bindings.forward));

            Sprint = Input.GetButton(_bindings.sprint);
            AimHeld = Input.GetButton(_bindings.aim);
            AimReleased = Input.GetButtonUp(_bindings.aim);
        }
    }
}
