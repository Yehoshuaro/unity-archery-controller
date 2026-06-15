using UnityEngine;

namespace Archery
{
    public class CameraRig : MonoBehaviour
    {
        [SerializeField] private Camera[] _cameras;
        [SerializeField] private KeyCode _cycleKey = KeyCode.V;

        private int _activeIndex;

        public Camera ActiveCamera =>
            _cameras != null && _cameras.Length > 0 ? _cameras[_activeIndex] : Camera.main;

        private void Start() => Activate(0);

        private void Update()
        {
            if (_cameras == null || _cameras.Length == 0)
                return;

            if (Input.GetKeyDown(_cycleKey))
                Activate((_activeIndex + 1) % _cameras.Length);

            for (int i = 0; i < _cameras.Length && i < 9; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                    Activate(i);
            }
        }

        private void Activate(int index)
        {
            _activeIndex = index;

            for (int i = 0; i < _cameras.Length; i++)
            {
                if (_cameras[i] != null)
                    _cameras[i].gameObject.SetActive(i == index);
            }
        }
    }
}
