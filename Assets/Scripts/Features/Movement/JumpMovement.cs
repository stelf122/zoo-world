using UnityEngine;
using ZooWorld.Common;

namespace ZooWorld.Features.Movement
{
    public class JumpMovement : IMovementBehaviour
    {
        private IRandomService _randomService;
        
        private readonly Rigidbody _rigidbody;
        private readonly JumpMovementConfig _config;
        
        private Vector3 _direction;
        private float _timer;
        
        public JumpMovement(Rigidbody rigidbody, JumpMovementConfig config, IRandomService randomService)
        {
            _rigidbody = rigidbody;
            _config = config;
            _randomService = randomService;
            _direction = GetRandomDirection();
        }
        
        public void Tick(float deltaTime)
        {
            _timer += deltaTime;
            if (_timer < _config.JumpFrequencySeconds) return;

            _timer = 0f;

            var speed = _config.JumpDistance / _config.JumpDuration;
            
            _rigidbody.linearVelocity = new Vector3(
                _direction.x * speed,
                _rigidbody.linearVelocity.y,
                _direction.z * speed);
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