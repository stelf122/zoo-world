using UnityEngine;
using Zenject;
using ZooWorld.Features.Animals;

namespace ZooWorld.Features.Camera
{
    public class StayInCameraBounds : MonoBehaviour
    {
        [SerializeField]
        private float _margin = 0.5f;
        [SerializeField]
        private float _planeY = 0f;

        private ICameraBounds _bounds;
        private Animal _animal;
        private bool _reversed;

        [Inject]
        private void InjectDependencies(ICameraBounds bounds)
        {
            _bounds = bounds;
        }

        private void Awake()
        {
            _animal = GetComponent<Animal>();
        }

        private void FixedUpdate()
        {
            var rect = _bounds.GetWorldRect(_planeY);

            Vector3 pos = transform.position;

            bool hitLeft = pos.x < rect.xMin + _margin;
            bool hitRight = pos.x > rect.xMax - _margin;
            bool hitBottom = pos.z < rect.yMin + _margin;
            bool hitTop = pos.z > rect.yMax - _margin;

            if (!(hitLeft || hitRight || hitBottom || hitTop))
            {
                _reversed = false;
                return;
            }

            if (_reversed)
            {
                return;
            }

            Vector3 linearVelocity = _animal.Rigidbody.linearVelocity;
            linearVelocity.y = 0f;

            Vector3 dir = linearVelocity.sqrMagnitude > 0.0001f ? linearVelocity.normalized : transform.forward;
            Vector3 normal = Vector3.zero;

            if (hitLeft)
            {
                normal += Vector3.right;
            }

            if (hitRight)
            {
                normal += Vector3.left;
            }

            if (hitBottom)
            {
                normal += Vector3.forward;
            }

            if (hitTop)
            {
                normal += Vector3.back;
            }

            normal.y = 0f;
            
            if (normal.sqrMagnitude < 0.0001f)
            {
                normal = -dir;
            }

            Vector3 reflected = Vector3.Reflect(dir, normal.normalized);
            reflected.y = 0f;

            _reversed = true;
            _animal.SetMoveDirection(reflected);
        }
    }
}