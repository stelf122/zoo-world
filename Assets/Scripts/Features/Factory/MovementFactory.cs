using UnityEngine;
using Zenject;
using ZooWorld.Common;
using ZooWorld.Features.Movement;

namespace ZooWorld.Features.Factory
{
    public class MovementFactory
    {
        private IRandomService _randomService;

        [Inject]
        private void InjectDependencies(IRandomService randomService)
        {
            _randomService = randomService;
        }
        
        public IMovementBehaviour Create(MovementConfig movementConfig, Rigidbody rigidbody)
        {
            switch (movementConfig)
            {
                case LinearMovementConfig linearMovementConfig:
                    return new LinearMovement(rigidbody, linearMovementConfig, _randomService);
                case JumpMovementConfig jumpMovementConfig:
                    return new JumpMovement(rigidbody, jumpMovementConfig, _randomService);
                default:
                    Debug.LogError("MovementFactory: Unknown movement config");
                    return null;
            }
        }
    }
}