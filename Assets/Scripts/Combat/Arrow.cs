using UnityEngine;

namespace Archery
{
    [RequireComponent(typeof(Rigidbody))]
    public class Arrow : MonoBehaviour
    {
        [SerializeField] private float _lifeTime = 8f;
        [SerializeField] private string _ignoreTag = "Player";

        private Rigidbody _rigidbody;
        private Collider _collider;
        private bool _embedded;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
        }

        public void Launch(Vector3 velocity)
        {
            _embedded = false;
            _rigidbody.isKinematic = false;
            _rigidbody.useGravity = true;
            _rigidbody.velocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            _rigidbody.AddForce(velocity, ForceMode.Impulse);

            Destroy(gameObject, _lifeTime);
        }

        private void FixedUpdate()
        {
            if (_embedded)
                return;

            if (_rigidbody.velocity.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(_rigidbody.velocity);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_embedded || collision.gameObject.CompareTag(_ignoreTag))
                return;

            Embed(collision.transform);
        }

        private void Embed(Transform surface)
        {
            _embedded = true;
            _rigidbody.isKinematic = true;
            _rigidbody.useGravity = false;

            if (_collider != null)
                _collider.isTrigger = true;

            transform.SetParent(surface, true);
        }
    }
}
