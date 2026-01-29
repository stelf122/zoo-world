using UnityEngine;
using ZooWorld.Common;

namespace ZooWorld.Features.Movement
{
    public class LinearMovement : IMovementBehaviour
    {
        private readonly IRandomService _randomService;
        private readonly Rigidbody _rigidbody;
        private readonly LinearMovementConfig _config;

        private Vector3 _direction;

        public LinearMovement(Rigidbody rigidbody, LinearMovementConfig config, IRandomService randomService)
        {
            _rigidbody = rigidbody;
            _config = config;
            _randomService = randomService;
            _direction = GetRandomDirection();
        }
        
        public void Tick(float deltaTime)
        {
            _rigidbody.linearVelocity = new Vector3(
                _direction.x * _config.DistancePerSecond,
                _rigidbody.linearVelocity.y,
                _direction.z * _config.DistancePerSecond);
        }

        public void SetMoveDirection(Vector3 moveDirection)
        {
            _direction = moveDirection;
        }

        private Vector3 GetRandomDirection()
        {
            var x = _randomService.Range(-1f, 1f);
            var z = _randomService.Range(-1f, 1f);
            var direction = new Vector3(x, 0f, z);
            return direction.normalized;
        }
    }
}