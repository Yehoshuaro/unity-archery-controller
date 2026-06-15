using UnityEngine;

namespace Archery
{
    public class Bow : MonoBehaviour
    {
        [System.Serializable]
        public class ArrowSettings
        {
            public Arrow arrowPrefab;
            public Transform spawnPoint;
            public Transform nockedArrow;
            public float launchForce = 100f;
        }

        [System.Serializable]
        public class StringSettings
        {
            public Transform bowString;
            public Transform restPosition;
            public Transform restParent;
            public Transform drawPosition;
        }

        [System.Serializable]
        public class EquipSettings
        {
            public Transform equipSlot;
            public Transform holsterSlot;
        }

        [SerializeField] private ArrowSettings _arrow = new ArrowSettings();
        [SerializeField] private StringSettings _string = new StringSettings();
        [SerializeField] private EquipSettings _equip = new EquipSettings();
        [SerializeField] private GameObject _crosshairPrefab;

        private GameObject _crosshair;
        private Camera _camera;

        private void Awake() => _camera = Camera.main;

        public void NockArrow()
        {
            if (_arrow.nockedArrow != null)
                _arrow.nockedArrow.gameObject.SetActive(true);
        }

        public void DrawString()
        {
            if (_string.bowString == null || _string.drawPosition == null)
                return;

            _string.bowString.position = _string.drawPosition.position;
            _string.bowString.SetParent(_string.drawPosition, true);
        }

        public void ReleaseString()
        {
            if (_string.bowString == null || _string.restPosition == null)
                return;

            _string.bowString.position = _string.restPosition.position;
            _string.bowString.SetParent(_string.restParent, true);
        }

        public void Equip() => SnapTo(_equip.equipSlot);

        public void Holster() => SnapTo(_equip.holsterSlot);

        public void ShowCrosshair(Vector3 worldPoint)
        {
            if (_crosshairPrefab == null)
                return;

            if (_crosshair == null)
                _crosshair = Instantiate(_crosshairPrefab);

            _crosshair.transform.position = worldPoint;

            if (_camera != null)
                _crosshair.transform.LookAt(_camera.transform);
        }

        public void HideCrosshair()
        {
            if (_crosshair != null)
            {
                Destroy(_crosshair);
                _crosshair = null;
            }
        }

        public void Fire(Vector3 targetPoint)
        {
            if (_arrow.arrowPrefab == null || _arrow.spawnPoint == null)
                return;

            Vector3 origin = _arrow.spawnPoint.position;
            Vector3 direction = (targetPoint - origin).normalized;

            Arrow instance = Instantiate(_arrow.arrowPrefab, origin, Quaternion.LookRotation(direction));
            instance.Launch(direction * _arrow.launchForce);
        }

        private void SnapTo(Transform slot)
        {
            if (slot == null)
                return;

            transform.SetParent(slot, false);
            transform.SetPositionAndRotation(slot.position, slot.rotation);
        }
    }
}
